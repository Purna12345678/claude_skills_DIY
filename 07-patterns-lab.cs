// Companion to 07-backend-patterns-and-distributed-systems.md
// Run:  dotnet run 07-patterns-lab.cs          (needs the .NET 11 SDK and SQL Server LocalDB)
//       dotnet run 07-patterns-lab.cs -- 1 3   (only demos 1 and 3)
// It creates a database called PatternsLab07 and deletes it at the end.
// Use another server by setting LAB_SQL to a connection string. The database it names is DELETED: use a new name.
#:package Microsoft.EntityFrameworkCore.SqlServer@11.0.*
#:package Polly.Core@8.*
#:property TargetFramework=net11.0
#:property PublishAot=false

using System.Collections.Concurrent;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Polly;
using Polly.CircuitBreaker;

var cs = Environment.GetEnvironmentVariable("LAB_SQL")
    ?? @"Server=(localdb)\MSSQLLocalDB;Database=PatternsLab07;Integrated Security=true;TrustServerCertificate=true";
LabDb NewDb() => new(new DbContextOptionsBuilder<LabDb>().UseSqlServer(cs).Options);

await using (var db = NewDb())
{
    await db.Database.EnsureDeletedAsync();
    await db.Database.EnsureCreatedAsync();
    await db.Database.ExecuteSqlRawAsync("ALTER DATABASE CURRENT SET ALLOW_SNAPSHOT_ISOLATION ON");
}
try
{
    Func<Task>[] demos = [LastLaptop, IdempotentOrder, Deadlock, Isolation, OutboxAndInbox, TwoDispatchers, Saga, Index, Breaker];
    var chosen = args.Length > 0 ? args.Select(int.Parse) : Enumerable.Range(1, demos.Length);
    foreach (var number in chosen) await demos[number - 1]();
}
finally
{
    await using var db = NewDb();
    await db.Database.EnsureDeletedAsync();
}

void Title(string s) => Console.WriteLine($"\n== {s}");

async Task<int> AddProduct(int stock)
{
    await using var db = NewDb();
    var p = new Product { Name = "Laptop", Stock = stock };
    db.Add(p);
    await db.SaveChangesAsync();
    return p.Id;
}

// ---------------------------------------------------------------- 1. race condition, four ways
async Task LastLaptop()
{
    Title("1. 20 buyers, 5 laptops");
    var retries = 0;

    async Task<bool> Naive(int id, int customer)
    {
        await using var db = NewDb();
        var stock = await db.Products.Where(p => p.Id == id).Select(p => p.Stock).SingleAsync();
        if (stock < 1) return false;
        await Task.Delay(50);                                             // any real work between check and act
        await db.Products.Where(p => p.Id == id).ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, stock - 1));
        db.Add(new Order { ProductId = id, CustomerId = customer });
        await db.SaveChangesAsync();
        return true;
    }

    async Task<bool> Atomic(int id, int customer)
    {
        await using var db = NewDb();
        await using var tx = await db.Database.BeginTransactionAsync();
        var rows = await db.Products.Where(p => p.Id == id && p.Stock >= 1)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - 1));
        if (rows == 0) return false;                                      // disposing rolls back
        db.Add(new Order { ProductId = id, CustomerId = customer });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    async Task<bool> Optimistic(int id, int customer)
    {
        while (true)
        {
            await using var db = NewDb();                                 // fresh context, fresh read
            var product = await db.Products.SingleAsync(p => p.Id == id);
            if (product.Stock < 1) return false;
            product.Stock--;
            db.Add(new Order { ProductId = id, CustomerId = customer });
            try { await db.SaveChangesAsync(); return true; }
            catch (DbUpdateConcurrencyException) { Interlocked.Increment(ref retries); }
        }
    }

    async Task<bool> Pessimistic(int id, int customer)
    {
        await using var db = NewDb();
        await using var tx = await db.Database.BeginTransactionAsync();
        var product = await db.Products
            .FromSql($"SELECT * FROM Products WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}").SingleAsync();
        if (product.Stock < 1) return false;
        product.Stock--;
        db.Add(new Order { ProductId = id, CustomerId = customer });
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return true;
    }

    foreach (var (name, buy) in new (string, Func<int, int, Task<bool>>)[]
        { ("naive", Naive), ("atomic", Atomic), ("optimistic", Optimistic), ("pessimistic", Pessimistic) })
    {
        var id = await AddProduct(5);
        var results = await Task.WhenAll(Enumerable.Range(1, 20).Select(c => Task.Run(() => buy(id, c))));
        await using var db = NewDb();
        var stock = await db.Products.Where(p => p.Id == id).Select(p => p.Stock).SingleAsync();
        var orders = await db.Orders.CountAsync(o => o.ProductId == id);
        Console.WriteLine($"{name,-12} orders: {orders,2}  stock left: {stock}  told yes: {results.Count(r => r)}"
            + (name == "optimistic" ? $"  conflicts retried: {retries}" : ""));
    }
}

// ---------------------------------------------------------------- 2. idempotency key
async Task IdempotentOrder()
{
    Title("2. The same request, 10 times at once");
    var id = await AddProduct(5);
    var key = Guid.NewGuid().ToString();

    async Task<int> Place()
    {
        await using var db = NewDb();
        if (await Find(db) is { } known) return known;                    // fast path only; not the protection
        try
        {
            await using var tx = await db.Database.BeginTransactionAsync();
            var order = new Order { ProductId = id, CustomerId = 1, IdempotencyKey = key };
            db.Add(order);
            await db.SaveChangesAsync();                                  // the unique index decides who is first
            await db.Products.Where(p => p.Id == id && p.Stock >= 1)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - 1));
            await tx.CommitAsync();
            return order.Id;
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            await using var fresh = NewDb();
            return await Find(fresh) ?? throw new InvalidOperationException("The first attempt rolled back; retry.");
        }
    }
    Task<int?> Find(LabDb db) => db.Orders.Where(o => o.CustomerId == 1 && o.IdempotencyKey == key)
        .Select(o => (int?)o.Id).SingleOrDefaultAsync();

    var ids = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => Task.Run(Place)));
    await using var check = NewDb();
    Console.WriteLine($"answers: {ids.Length}  different order ids: {ids.Distinct().Count()}  "
        + $"stock left: {(await check.Products.SingleAsync(p => p.Id == id)).Stock} of 5");
}

// ---------------------------------------------------------------- 3. deadlock
async Task Deadlock()
{
    Title("3. Deadlock");
    int a = await AddProduct(10), b = await AddProduct(10);

    async Task<string> Move(int first, int second, Func<Task> between)
    {
        try
        {
            await using var db = NewDb();
            await using var tx = await db.Database.BeginTransactionAsync();
            await db.Products.Where(p => p.Id == first).ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - 1));
            await between();
            await db.Products.Where(p => p.Id == second).ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + 1));
            await tx.CommitAsync();
            return "ok";
        }
        catch (Exception ex) when ((ex as SqlException ?? ex.InnerException as SqlException) is { } sql) { return $"error {sql.Number}"; }
    }

    var holding = 0;
    var both = new TaskCompletionSource();
    Task WaitForBoth() { if (Interlocked.Increment(ref holding) == 2) both.SetResult(); return both.Task; }
    var opposite = await Task.WhenAll(Move(a, b, WaitForBoth), Move(b, a, WaitForBoth));
    Console.WriteLine($"opposite order: {string.Join(", ", opposite.Order())}");
    var same = await Task.WhenAll(Move(a, b, () => Task.Delay(50)), Move(a, b, () => Task.Delay(50)));
    Console.WriteLine($"same order:     {string.Join(", ", same)}");
}

// ---------------------------------------------------------------- 4. isolation levels
async Task Isolation()
{
    Title("4. Isolation levels");
    await using (var db = NewDb())
    {
        var rcsi = await db.Database.SqlQuery<bool>($"SELECT is_read_committed_snapshot_on AS Value FROM sys.databases WHERE name = DB_NAME()").SingleAsync();
        Console.WriteLine($"READ_COMMITTED_SNAPSHOT in a database created by EF Core: {(rcsi ? "ON" : "OFF")}");
    }
    foreach (var level in new[] { IsolationLevel.ReadCommitted, IsolationLevel.Snapshot })
    {
        var id = await AddProduct(5);
        await using var reader = NewDb();
        await using var tx = await reader.Database.BeginTransactionAsync(level);
        var first = await reader.Products.Where(p => p.Id == id).Select(p => p.Stock).SingleAsync();
        await using (var writer = NewDb())
            await writer.Products.Where(p => p.Id == id).ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, 1));
        var second = await reader.Products.Where(p => p.Id == id).Select(p => p.Stock).SingleAsync();
        Console.WriteLine($"{level,-14} same query twice in one transaction: {first}, then {second}");
    }
    foreach (var level in new[] { IsolationLevel.Snapshot, IsolationLevel.Serializable })
    {
        await using (var db = NewDb())
        {
            await db.Doctors.ExecuteDeleteAsync();
            db.AddRange(new Doctor { Name = "Ada", OnCall = true }, new Doctor { Name = "Grace", OnCall = true });
            await db.SaveChangesAsync();
        }
        var read = 0;
        var bothRead = new TaskCompletionSource();
        async Task<string> GoOffCall(string name)
        {
            try
            {
                await using var db = NewDb();
                await using var tx = await db.Database.BeginTransactionAsync(level);
                if (await db.Doctors.CountAsync(d => d.OnCall) < 2) return "refused";
                if (Interlocked.Increment(ref read) == 2) bothRead.SetResult();
                await bothRead.Task;
                await db.Doctors.Where(d => d.Name == name).ExecuteUpdateAsync(s => s.SetProperty(d => d.OnCall, false));
                await tx.CommitAsync();
                return "ok";
            }
            catch (Exception ex) when ((ex as SqlException ?? ex.InnerException as SqlException) is { } sql) { return $"error {sql.Number}"; }
        }
        var r = await Task.WhenAll(GoOffCall("Ada"), GoOffCall("Grace"));
        await using var check = NewDb();
        Console.WriteLine($"{level,-14} rule 'one doctor stays on call': {string.Join(", ", r.Order())} -> on call: {await check.Doctors.CountAsync(d => d.OnCall)}");
    }
}

// ---------------------------------------------------------------- 5. outbox + inbox
async Task OutboxAndInbox()
{
    Title("5. Outbox and inbox, with a crash in the middle");
    var broker = new ConcurrentQueue<(Guid Id, string Payload)>();
    await using (var db = NewDb())
    {
        db.Add(new Order { ProductId = 1, CustomerId = 7 });
        db.Add(new OutboxMessage { Type = "OrderPlaced", Payload = "order for customer 7" });
        await db.SaveChangesAsync();                                      // one transaction: both rows or neither
    }

    async Task Dispatch(bool crash)
    {
        await using var db = NewDb();
        foreach (var m in await db.Outbox.Where(m => m.ProcessedAt == null).OrderBy(m => m.Id).ToListAsync())
        {
            broker.Enqueue((m.MessageId, m.Payload));
            if (crash) return;                                            // published, but never marked
            m.ProcessedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
    }
    await Dispatch(crash: true);
    await Dispatch(crash: false);

    var skipped = 0;
    foreach (var (messageId, payload) in broker)
    {
        await using var db = NewDb();
        db.Add(new InboxMessage { MessageId = messageId, Consumer = "shipping" });
        db.Add(new Shipment { Note = payload });
        try { await db.SaveChangesAsync(); }                              // inbox row and effect: one transaction
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) { skipped++; }
    }
    await using var check = NewDb();
    Console.WriteLine($"delivered: {broker.Count}  shipments: {await check.Shipments.CountAsync()}  duplicates skipped: {skipped}");
}

async Task TwoDispatchers()
{
    Title("6. Two dispatchers share one outbox (READPAST)");
    await using (var db = NewDb())
    {
        await db.Outbox.ExecuteDeleteAsync();
        db.AddRange(Enumerable.Range(1, 20).Select(i => new OutboxMessage { Type = "T", Payload = $"{i}" }));
        await db.SaveChangesAsync();
    }
    var holding = 0;
    var both = new TaskCompletionSource();
    async Task<List<long>> Take()
    {
        await using var db = NewDb();
        await using var tx = await db.Database.BeginTransactionAsync();
        var batch = await db.Outbox.FromSql($"""
            SELECT TOP (10) * FROM Outbox WITH (UPDLOCK, ROWLOCK, READPAST)
            WHERE ProcessedAt IS NULL ORDER BY Id
            """).ToListAsync();
        if (Interlocked.Increment(ref holding) == 2) both.SetResult();
        await both.Task;                                                  // both hold their batch at the same time
        foreach (var m in batch) m.ProcessedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return batch.Select(m => m.Id).ToList();
    }
    var r = await Task.WhenAll(Task.Run(Take), Task.Run(Take));
    Console.WriteLine($"batches: {r[0].Count} + {r[1].Count}  taken twice: {r[0].Intersect(r[1]).Count()}");
}

// ---------------------------------------------------------------- 7. saga
async Task Saga()
{
    Title("7. Saga with compensation");
    foreach (var paymentWorks in new[] { true, false })
    {
        var productId = await AddProduct(1);
        int orderId;
        await using (var db = NewDb())
        {
            var o = new Order { ProductId = productId, CustomerId = 1, Status = "Pending" };
            db.Add(o);
            await db.SaveChangesAsync();
            orderId = o.Id;
        }
        var log = new List<string> { "Pending" };

        // Each step is its own local transaction, guarded by the current status, so repeating it is harmless.
        async Task<bool> Step(string from, string to, int stockChange)
        {
            await using var db = NewDb();
            await using var tx = await db.Database.BeginTransactionAsync();
            if (await db.Orders.Where(o => o.Id == orderId && o.Status == from)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, to)) == 0) return false;
            if (stockChange != 0 && await db.Products.Where(p => p.Id == productId && p.Stock + stockChange >= 0)
                    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock + stockChange)) == 0) return false;
            await tx.CommitAsync();
            log.Add(to);
            return true;
        }

        await Step("Pending", "StockReserved", -1);
        if (paymentWorks) await Step("StockReserved", "Confirmed", 0);
        else
        {
            await Step("StockReserved", "Failed", +1);                    // compensate
            await Step("StockReserved", "Failed", +1);                    // the message came twice: nothing happens
        }
        await using var check = NewDb();
        Console.WriteLine($"payment {(paymentWorks ? "ok    " : "failed")}: {string.Join(" -> ", log)}  stock: {(await check.Products.SingleAsync(p => p.Id == productId)).Stock}");
    }
}

// ---------------------------------------------------------------- 8. index
async Task Index()
{
    Title("8. Index: pages read for one customer's 20 latest of 50,000 orders");
    await using var con = new SqlConnection(cs);
    await con.OpenAsync();
    var reads = 0;
    con.InfoMessage += (_, e) => reads += Regex.Matches(e.Message, @"'Orders'.*?logical reads (\d+)").Sum(m => int.Parse(m.Groups[1].Value));
    async Task Run(string sql)
    {
        await using var cmd = new SqlCommand(sql, con) { CommandTimeout = 60 };
        await using var r = await cmd.ExecuteReaderAsync();
        do { while (await r.ReadAsync()) { } } while (await r.NextResultAsync());
    }
    await Run("""
        INSERT INTO Orders (ProductId, CustomerId, Status, CreatedAt)
        SELECT 1, 1000 + value % 500, 'Confirmed', DATEADD(second, value, '2026-01-01') FROM GENERATE_SERIES(1, 50000)
        """);
    const string query = "SELECT TOP (20) Id, CreatedAt, Status FROM Orders WHERE CustomerId = 1234 ORDER BY CreatedAt DESC";
    foreach (var (name, ddl) in new[]
    {
        ("no index", "SELECT 1"),
        ("(CreatedAt, CustomerId)", "CREATE INDEX IX_a ON Orders (CreatedAt, CustomerId)"),
        ("(CustomerId, CreatedAt)", "DROP INDEX IX_a ON Orders; CREATE INDEX IX_b ON Orders (CustomerId, CreatedAt)"),
        ("  + INCLUDE (Status)", "DROP INDEX IX_b ON Orders; CREATE INDEX IX_c ON Orders (CustomerId, CreatedAt) INCLUDE (Status)"),
    })
    {
        await Run(ddl);
        reads = 0;
        await Run("SET STATISTICS IO ON; " + query + "; SET STATISTICS IO OFF;");
        Console.WriteLine($"{name,-26} {reads,6} logical reads");
    }
}

// ---------------------------------------------------------------- 9. circuit breaker
async Task Breaker()
{
    Title("9. Circuit breaker: 100 calls to a dead service");
    int reached = 0, rejected = 0;
    var pipeline = new ResiliencePipelineBuilder().AddCircuitBreaker(new CircuitBreakerStrategyOptions
    {
        FailureRatio = 0.5, MinimumThroughput = 10,
        SamplingDuration = TimeSpan.FromSeconds(10), BreakDuration = TimeSpan.FromSeconds(30),
    }).Build();
    for (var i = 0; i < 100; i++)
        try { await pipeline.ExecuteAsync(_ => { reached++; throw new HttpRequestException("down"); }); }
        catch (BrokenCircuitException) { rejected++; }
        catch (HttpRequestException) { }
    Console.WriteLine($"reached the service: {reached}  failed fast: {rejected}");
}

// ================================================================ model
class LabDb(DbContextOptions<LabDb> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<OutboxMessage> Outbox => Set<OutboxMessage>();
    public DbSet<InboxMessage> Inbox => Set<InboxMessage>();
    public DbSet<Shipment> Shipments => Set<Shipment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Product>().Property(p => p.RowVersion).IsRowVersion();
        b.Entity<Order>().Property(o => o.Status).HasMaxLength(20);
        b.Entity<Order>().HasIndex(o => new { o.CustomerId, o.IdempotencyKey }).IsUnique()
            .HasFilter("[IdempotencyKey] IS NOT NULL");
        b.Entity<Order>().Property(o => o.IdempotencyKey).HasMaxLength(64);
        b.Entity<InboxMessage>().HasKey(m => new { m.MessageId, m.Consumer });
    }
}
class Product { public int Id { get; set; } public string Name { get; set; } = ""; public int Stock { get; set; } public byte[] RowVersion { get; set; } = []; }
class Order
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int CustomerId { get; set; }
    public string Status { get; set; } = "Pending";
    public string? IdempotencyKey { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
class Doctor { public int Id { get; set; } public string Name { get; set; } = ""; public bool OnCall { get; set; } }
class OutboxMessage
{
    public long Id { get; set; }
    public Guid MessageId { get; set; } = Guid.CreateVersion7();
    public string Type { get; set; } = "";
    public string Payload { get; set; } = "";
    public DateTime? ProcessedAt { get; set; }
}
class InboxMessage { public Guid MessageId { get; set; } public string Consumer { get; set; } = ""; }
class Shipment { public int Id { get; set; } public string Note { get; set; } = ""; }
