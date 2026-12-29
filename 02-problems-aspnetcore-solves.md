# The Problems ASP.NET Core Solves, and Can We Do Without It?

> Prerequisite: [01-why-dotnet-and-frameworks.md](./01-why-dotnet-and-frameworks.md)
> Runnable companion: [02-mini-framework.cs](./02-mini-framework.cs). Start it with `dotnet run 02-mini-framework.cs` and open http://localhost:5055.

**Short answer: yes, you can build a web backend without a framework.**
ASP.NET Core is written in C#, so anything it does, you can do by hand.
The real question is **how much work it takes, and when that work stops being worth it.**

---

## Table of Contents

- [Part 1: The Problems the Framework Solves](#part-1-the-problems-the-framework-solves)
  1. [Finding the right code for a URL (routing)](#problem-1-finding-the-right-code-for-a-url-routing)
  2. [Turning text into typed values (binding and validation)](#problem-2-turning-text-into-typed-values-binding-and-validation)
  3. [Creating and sharing objects (dependency injection)](#problem-3-creating-and-sharing-objects-dependency-injection)
  4. [Work that every request needs (middleware)](#problem-4-work-that-every-request-needs-middleware)
  5. [Talking to a database](#problem-5-talking-to-a-database)
  6. [Security](#problem-6-security)
  7. [Different settings per environment](#problem-7-different-settings-per-environment)
  8. [Knowing what happened (logging)](#problem-8-knowing-what-happened-logging)
  9. [Serving many users at once](#problem-9-serving-many-users-at-once)
  10. [Testing, teams and speed of building](#problem-10-testing-teams-and-speed-of-building)
- [Part 2: Can We Do Without It?](#part-2-can-we-do-without-it)
- [Part 3: When to Use Which](#part-3-when-to-use-which)
- [Part 4: Thinking Like an Experienced Developer](#part-4-thinking-like-an-experienced-developer)
  - [Follow the request](#skill-1-follow-the-request) (debugging)
  - [Failures that hide until production](#skill-2-failures-that-hide-until-production)
  - [The reviewer's eye](#skill-3-the-reviewers-eye)
  - [Deciding with trade-offs](#skill-4-deciding-with-trade-offs)
  - [Check yourself](#check-yourself)
- [Summary](#summary)
- [Exercises](#exercises)

---

# Part 1: The Problems the Framework Solves

For each problem: **what it is → how you'd handle it without a framework → why that hurts → what the framework does instead.**

---

## Problem 1: Finding the Right Code for a URL (Routing)

### The problem
A request arrives as text: `GET /api/orders/42`. Some piece of your code has to run.

### Without a framework

```csharp
var path = request.Url!.AbsolutePath;
var method = request.HttpMethod;

if (method == "GET" && path == "/api/orders")
    ListOrders();
else if (method == "GET" && path.StartsWith("/api/orders/"))
{
    var text = path["/api/orders/".Length..];
    if (int.TryParse(text, out var id)) GetOrder(id);
    else NotFound();
}
else if (method == "POST" && path == "/api/orders")
    CreateOrder();
// ...and so on for every endpoint
```

### Why it hurts

- `/api/orders/42/items` also starts with `/api/orders/`, so **order matters** and mistakes are silent.
- Easy to forget: trailing slashes, upper/lower case, URL-encoded characters, and `405 Method Not Allowed` instead of `404`.
- One giant file that every developer edits.

### What the framework does

```csharp
app.MapGet("/api/orders", () => ListOrders());
app.MapGet("/api/orders/{id:int}", (int id) => GetOrder(id));
app.MapPost("/api/orders", (NewOrder order) => CreateOrder(order));
```

You declare **what** each URL means. The router chooses the most specific match, whatever order you register them in.

---

## Problem 2: Turning Text into Typed Values (Binding and Validation)

### The problem
HTTP carries text and bytes. Your code wants an `int`, a `DateOnly`, an `Order`.

### Without a framework

```csharp
if (!int.TryParse(query["page"], out var page)) page = 1;

NewOrder? order;
try { order = JsonSerializer.Deserialize<NewOrder>(body, JsonSerializerOptions.Web); }
catch (JsonException) { return BadRequest("Invalid JSON"); }

if (order is null) return BadRequest("Body required");
if (string.IsNullOrWhiteSpace(order.Product)) return BadRequest("Product is required");
if (order.Quantity is < 1 or > 100) return BadRequest("Quantity must be 1 to 100");
```

### Why it hurts

- More lines of checking than of business logic, repeated in each endpoint.
- Every developer invents another error format, so clients can't handle errors in one way.
- Forget one check and bad data reaches your database.

### What the framework does

```csharp
builder.Services.AddValidation();   // built in since .NET 10

app.MapPost("/api/orders", (NewOrder order) => TypedResults.Ok(order));

public record NewOrder(
    [property: Required] string Product,
    [property: Range(1, 100)] int Quantity);
```

Rules sit next to the data. A bad request never reaches your handler, and the client gets `400` with a standard error body that names each wrong field.

---

## Problem 3: Creating and Sharing Objects (Dependency Injection)

### The problem
An `OrderService` needs a repository, which needs a database connection, which needs configuration. Who creates all that?

### Without a framework

```csharp
class OrderService
{
    private readonly SqlOrderRepository _repo =
        new SqlOrderRepository(new SqlConnection("Server=prod;..."));
    private readonly SmtpEmailSender _email = new SmtpEmailSender("smtp.internal");
}
```

### Why it hurts

- **You can't test it** without a real database and mail server.
- **You can't change it.** Swapping SMTP for another provider means editing every class that says `new SmtpEmailSender`.
- **Nobody owns the lifetime.** When is the connection closed? Is it shared between two users by accident?

### What the framework does

```csharp
class OrderService(IOrderRepository repo, IEmailSender email) { /* ... */ }

builder.Services.AddScoped<IOrderRepository, SqlOrderRepository>();
builder.Services.AddSingleton<IEmailSender, SmtpEmailSender>();
builder.Services.AddScoped<OrderService>();
```

A class **asks** for what it needs. The container builds the whole tree and disposes it at the right time.

| Lifetime | One instance per... | Typical use |
|---|---|---|
| **Singleton** | application | caches, configuration, thread-safe clients |
| **Scoped** | request | `DbContext`, the current user |
| **Transient** | each time it's asked for | small stateless helpers |

> ⚠️ Classic bug: a singleton that holds a scoped object keeps it alive forever and shares it between users. This is called a **captive dependency**.

> ⭐ **This is the idea the rest of ASP.NET Core is built on.** Logging, configuration, EF Core and authentication all reach your code through DI.

---

## Problem 4: Work That Every Request Needs (Middleware)

### The problem
Logging, error handling, authentication, compression and CORS apply to **all** endpoints.

### Without a framework

```csharp
void GetOrder(HttpListenerContext ctx)
{
    var timer = Stopwatch.StartNew();
    try
    {
        if (!IsLoggedIn(ctx)) { ctx.Response.StatusCode = 401; return; }
        // ...one line of real work...
    }
    catch (Exception ex) { Log(ex); ctx.Response.StatusCode = 500; }
    finally { Log($"took {timer.ElapsedMilliseconds} ms"); }
}
// ...and the same wrapper in every other handler
```

### Why it hurts

With 40 endpoints there are 40 copies. The one where somebody forgot the login check is a **security hole**, and nothing tells you about it.

### What the framework does

Each concern is one step in a pipeline. A step can act before and after the rest, or stop the request early:

```
request  ─►  errors ─► logging ─► authentication ─► authorization ─► endpoint
response ◄─  errors ◄─ logging ◄─ authentication ◄─ authorization ◄─────┘
```

```csharp
app.UseExceptionHandler();
app.UseAuthentication();
app.UseAuthorization();

app.Use(async (context, next) =>
{
    var timer = Stopwatch.StartNew();
    await next(context);
    app.Logger.LogInformation("{Path} took {Ms} ms", context.Request.Path, timer.ElapsedMilliseconds);
});
```

**Order is meaning here.** Error handling goes first because it can only catch what runs *inside* it.

---

## Problem 5: Talking to a Database

### The problem
Tables and rows on one side, classes and objects on the other.

### Without a framework

```csharp
using var conn = new SqlConnection(connectionString);
conn.Open();
using var cmd = new SqlCommand(
    "SELECT Id, Name, City FROM Customers WHERE City = '" + city + "'", conn);   // ❌ never do this
using var reader = cmd.ExecuteReader();
var list = new List<Customer>();
while (reader.Read())
    list.Add(new Customer(reader.GetInt32(0), reader.GetString(1), reader.GetString(2)));
```

### Why it hurts

- **SQL injection.** If `city` is `' OR 1=1 --`, the query returns every customer. Parameters (`@city`) fix it, but you must remember them every time.
- Column names and positions are strings. Rename a column and you find out at run time.
- Every insert, update and relationship needs its own mapping code.
- The database schema and the code drift apart.

### What the framework does

```csharp
var list = await db.Customers
    .Where(c => c.City == city)      // becomes a parameter, not pasted text
    .ToListAsync();
```

EF Core turns checked C# into parameterised SQL, tracks changes, and generates **migrations** from your classes.

> EF Core is a separate library, not part of ASP.NET Core. It still writes SQL, so you still need to **know** SQL to spot a slow query. **Dapper** is a popular middle ground: you write the SQL, it does the mapping.

---

## Problem 6: Security

### Without a framework
You would hand-write all of this:

| Threat | What you must do by hand | ASP.NET Core |
|---|---|---|
| **XSS** (script injection) | Escape every value put into HTML | Razor escapes `@value` automatically |
| **CSRF** (forged requests) | Generate and check a secret token for each form | Antiforgery support |
| **Stolen passwords** | Salted, slow hashing | ASP.NET Core Identity |
| **Forged tokens** | Verify signature, issuer, audience, expiry | `AddJwtBearer()` |
| **Forged cookies** | Encrypt and sign, rotate keys | Data Protection |
| **Unauthorised access** | An `if` in every handler | `.RequireAuthorization()` |
| **Overload** | Count requests per client | Rate-limiting middleware |

### Why it hurts

Security code can look correct, pass its tests, and still be wrong. **Don't write your own cryptography or login system**, even if you skip the rest of the framework.

---

## Problem 7: Different Settings per Environment

### Without a framework

```csharp
var conn = "Server=localhost;Database=Shop;...";   // change this before deploying!!
```

Somebody forgets to change it. Or the production password gets committed to Git, where it stays in the history after you delete it.

### What the framework does

Settings come from several layers, and **later layers override earlier ones**:

```
appsettings.json
  → appsettings.{Environment}.json
    → user secrets (Development only)
      → environment variables
        → command-line arguments      (wins)
```

```csharp
var conn = builder.Configuration.GetConnectionString("Shop");
```

The same build runs everywhere, and only the environment differs. Secrets stay out of the source code.

---

## Problem 8: Knowing What Happened (Logging)

### Without a framework

```csharp
Console.WriteLine("Order " + id + " failed for customer " + customerId);
```

No time, no severity, no way to switch it off, and no way to ask "show me every failure for customer 7".

### What the framework does

```csharp
logger.LogWarning("Order {OrderId} failed for {CustomerId}", id, customerId);
```

The placeholders are kept as **named data**, not only text, so a log system can search `CustomerId = 7`. You choose levels per category in configuration, and the same call can go to the console, a file or a cloud service.

> Use placeholders, not `$"..."`. Interpolation turns the names into plain text before the logger ever sees them.

---

## Problem 9: Serving Many Users at Once

### Without a framework

```csharp
while (true)
{
    var ctx = listener.GetContext();   // wait for a request
    Handle(ctx);                       // everybody else waits until this finishes
}
```

One slow database call blocks **every** user. To fix it you need concurrency, limits, timeouts, HTTP/2, HTTPS, and a graceful shutdown that lets running requests finish.

### What the framework does

**Kestrel** provides all of that. Your part is to use `async` all the way down and to avoid sharing mutable state between requests.

---

## Problem 10: Testing, Teams and Speed of Building

- **Testing:** `WebApplicationFactory` runs your real app in memory, so tests send real requests without opening a port.
- **Conventions:** a new developer knows what `Program.cs`, `appsettings.json` and `AddScoped` mean on day one.
- **Documentation from code:** OpenAPI is generated from your endpoints.
- **An ecosystem:** health checks, caching, background jobs, SignalR, and thousands of NuGet packages that plug into the same DI container.

> This is an **organizational** benefit as much as a technical one, and it's a big reason companies use frameworks.

---

# Part 2: Can We Do Without It?

**Yes, at three levels.**

## Level 1: No Server Code at All

| Need | Alternative |
|---|---|
| A blog or documentation site | Static files on a CDN |
| A contact form | A hosted form service |
| Simple data storage and login | A backend-as-a-service |
| A nightly job | A console app and a scheduler |

If nothing needs to be computed per request, don't run a server.

## Level 2: Only the Base Library

`HttpListener` is included in .NET, and a tiny server is short:

```csharp
using System.Net;
using System.Text;

using var listener = new HttpListener();
listener.Prefixes.Add("http://localhost:5056/");
listener.Start();
while (true)
{
    var ctx = await listener.GetContextAsync();
    await ctx.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes("pong"));
    ctx.Response.Close();
}
```

That's fine for a local tool or for learning. For production, note that `HttpListener` gets little new development and Microsoft points to Kestrel instead.

## Level 3: Build a Small Framework Yourself (try this to learn)

The full version is in [02-mini-framework.cs](./02-mini-framework.cs). It has **no ASP.NET Core in it**, yet the app code looks familiar:

```csharp
var services = new MiniServices();
services.AddSingleton<TodoStore, TodoStore>();
services.AddTransient<IGreeter, FriendlyGreeter>();

var app = new MiniApp(services);
app.Use(async (ctx, next) => { /* before */ await next(); /* after */ });
app.MapGet("/hello/{name}", (string name, IGreeter greeter) => greeter.Greet(name));
await app.RunAsync("http://localhost:5055/");
```

### The three tricks behind it

**1. A DI container is a dictionary plus recursion.** Look at the constructor, create each parameter, call the constructor:

```csharp
private object Create(Type impl, Dictionary<Type, object> scope)
{
    var ctor = impl.GetConstructors().Single();
    var args = ctor.GetParameters().Select(p => Resolve(p.ParameterType, scope)).ToArray();
    return ctor.Invoke(args);
}
```

**2. A middleware pipeline is a function that calls the next function:**

```csharp
private Task RunPipeline(MiniContext ctx, int index) =>
    index < _middleware.Count
        ? _middleware[index](ctx, () => RunPipeline(ctx, index + 1))
        : RouteAsync(ctx);
```

**3. Binding is asking each parameter where it can come from:** the route? A registered service? Otherwise, the JSON body.

### What each piece corresponds to

| Our mini-framework | ASP.NET Core |
|---|---|
| `MiniServices` | `IServiceCollection` / `IServiceProvider` |
| `ctx.Scope` dictionary | `HttpContext.RequestServices` |
| `app.Use(...)` | The same `app.Use(...)` |
| `TryMatch` | Endpoint routing (which uses a precompiled matcher, not a loop) |
| `BindAsync` with reflection | `RequestDelegateFactory`, or generated code |
| `IResult`, `Results.Json` | `IResult`, `Results` / `TypedResults` |
| `Page.Render` + `Esc()` | Razor views with automatic escaping |
| `HttpListener` | Kestrel |

### Where it breaks down

| You try to... | What goes wrong | What you'd need |
|---|---|---|
| Write an `async` handler | The `Task` object itself gets serialized, not its result | Awaiting unknown task types |
| Read `?page=2` | Not supported; the framework looks for a JSON body instead | More binding sources |
| Use a scoped service in a singleton | Silently captured forever | Scope validation |
| Register an `IDisposable` service | Never disposed | Lifetime tracking |
| Make A need B and B need A | Stack overflow, and the app dies | Cycle detection |
| Upload a very large body | No limit is enforced | Request size limits |
| Press Ctrl+C under load | Running requests are cut off | Graceful shutdown |
| Add HTTPS, HTTP/2, login | Weeks of work | **An established framework** |

> **Every serious "no framework" backend ends up growing its own framework**, usually a less tested one.

---

# Part 3: When to Use Which

| Situation | Recommendation | Why |
|---|---|---|
| Static content | No server | Cheapest, fastest, nothing to break |
| Scheduled job, command-line tool | Console app | There is no HTTP involved |
| Long-running background work | Worker service (generic host) | DI, config and logging without the web part |
| Small or medium API, microservice | **Minimal APIs** | Little ceremony, fast |
| Large API, team used to MVC | **Controllers** | Familiar structure and conventions |
| Server-rendered pages and forms | **Razor Pages / MVC** | Simple, good for SEO |
| Interactive UI from a C# team | **Blazor** | One language everywhere |
| Internal service-to-service calls | **gRPC** | Typed contracts, compact messages |
| **Learning** | **The mini-framework first, then the real one** | You'll understand what it does, and debug it when it fails |

### A quick decision guide

```
Does something need to run on a server?
├── No  → static site or client-only app
└── Yes → Is it triggered by HTTP?
          ├── No  → console app or worker service
          └── Yes → Does it return pages or data?
                    ├── Pages → Razor Pages / MVC, or Blazor if highly interactive
                    └── Data  → Minimal APIs (or controllers, if the team prefers them)
```

---

# Part 4: Thinking Like an Experienced Developer

Knowing the features gets you started. These skills are what make you reliable.

---

## Skill 1: Follow the Request

When something is wrong, beginners change code until it works. Experienced developers first ask **"how far did the request get?"** The status code usually tells you:

```
client ─► network ─► Kestrel ─► middleware ─► routing ─► auth ─► binding ─► validation ─► YOUR CODE ─► database
```

| What you see | How far it got | Look at |
|---|---|---|
| Connection refused | Never reached the app | Is it running? Right port? Container mapping? |
| Timeout | Reached something, no answer | Blocked threads, slow query, an outgoing call without a timeout |
| `404` | Routing failed, or your code returned it | URL, HTTP method, route constraint. Put a log line in the handler to tell the two apart |
| `405` | Path matched, method didn't | `GET` vs `POST` |
| `415` | Binding | Missing `Content-Type: application/json` |
| `401` | Authentication | Token missing, expired, wrong issuer or audience |
| `403` | Authorization | You're known, but not allowed |
| `400` | Binding or validation | Read the response body, it names the field |
| `500` | Your code or below | The **log**, not the browser |
| `200` with wrong data | Your logic or query | A failing test that reproduces it |

### The method

1. **Reproduce it** with the smallest request you can (`curl -i ...`). If you can't reproduce it, collect more information before you change anything.
2. **Read** the log and the whole stack trace.
3. **Halve the problem.** Does the handler start? Is the data correct *before* the database call? Each answer removes half of the possibilities.
4. **Form one hypothesis** and test only that. Changing three things at once teaches you nothing.
5. **Fix the cause**, then add a test that fails without your fix.
6. **Ask what would have caught it earlier**: a type, a test, a log line, an alert?

---

## Skill 2: Failures That Hide Until Production

These pass on your laptop because you're one user with a small database.

### Case A: Prices belong to somebody else's cart

**Symptom.** Now and then a user sees another user's data. Nobody can reproduce it.

```csharp
builder.Services.AddScoped<Cart>();
builder.Services.AddSingleton<PriceService>();

class PriceService(Cart cart) { /* ... */ }    // singleton holds a scoped object
```

**Cause.** The captive dependency from Problem 3. `PriceService` is created once and keeps the first `Cart` it receives, for everybody.

**The surprising part** is that the same code behaves differently per environment:

```
Development:  AggregateException: ... Cannot consume scoped service 'Cart' from singleton 'PriceService'.
Production:   no error
```

The check runs only in Development by default. If your service is registered only in Production configuration, you'll never see the error.

**Fix.** Make `PriceService` scoped, or pass the cart as a method argument.
**Prevent.** Turn the check on everywhere:

```csharp
builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = true; o.ValidateOnBuild = true; });
```

### Case B: The server is slow, but the CPU is idle

**Symptom.** Under load every endpoint becomes slow, even trivial ones. CPU usage is low.

```csharp
app.MapGet("/block", () => { Thread.Sleep(1000); return "ok"; });              // holds a thread
app.MapGet("/wait", async () => { await Task.Delay(1000); return "ok"; });     // releases it
```

In one run on an 8-core laptop, 150 simultaneous requests finished in about **3 seconds** with `/wait` and about **7 seconds** with `/block`. The machine was busy with other work, so take the direction from this, not the exact numbers.

**Cause.** *Thread-pool starvation.* All threads are waiting, so no thread is left to do work. .NET adds threads gradually, so the queue grows faster than the pool. In real code the culprit is rarely `Thread.Sleep`; it's `.Result`, `.Wait()` or a synchronous database call.

**Diagnose.** `dotnet-counters monitor -n YourApp`: a growing thread count and a growing thread-pool queue with low CPU is the signature.
**Fix.** `async` all the way down.
**Principle.** *Low CPU and high latency means waiting. Find out what everyone is waiting for.*

### Case C: Fast with 10 rows, unusable with 10,000

```csharp
var orders = await db.Orders.ToListAsync();
foreach (var order in orders)
    order.Customer = await db.Customers.FindAsync(order.CustomerId);   // up to one query per order
```

**Cause.** The **N+1 problem**: one query for the list, then one more for each customer that isn't loaded yet.
**Diagnose.** Log the SQL in Development and *count the statements per request*.
**Fix.** Ask for what you need in one query, with `Include` or a `Select` projection, plus paging.
**Principle.** *A call inside a loop deserves a second look when it leaves the process.* This is true for databases, HTTP and files, in any language.

---

## Skill 3: The Reviewer's Eye

This endpoint works in a demo. Find as many problems as you can before you read on.

```csharp
app.MapPost("/orders/{id}/pay", async (int id, IOrders orders, IPayments payments) =>
{
    try
    {
        var order = orders.FindAsync(id, default).Result;
        await payments.ChargeAsync(order!.Total, "", default);
        return Results.Ok("paid");
    }
    catch (Exception ex)
    {
        return Results.Ok("error: " + ex.Message);
    }
});
```

<details>
<summary><strong>What a senior reviewer would say</strong></summary>

1. **It can charge twice.** The user double-clicks, or the network drops and the client retries. Nothing remembers that the order was paid. This is the most serious one, because it costs real money.
2. **Failure is reported as `200 OK`.** Clients, monitoring and retry logic all believe it succeeded. Calling it for a missing order really does return `200` with *"Object reference not set to an instance of an object."*
3. **The internal message goes to the caller**, which can leak details.
4. **Nothing is logged**, so you can't investigate the failure that you've just hidden.
5. **`.Result` blocks a thread** (Case B).
6. **`order!` hides a real possibility.** The `!` says "trust me", and here it's wrong: the order may not exist.
7. **No cancellation.** The work continues after the client has gone.

Notice the order. Good reviewers start with **money, data and security**, then correctness, then performance, and style last.

</details>

An improved version:

```csharp
app.MapPost("/orders/{id:int}/pay", async (
    int id, IOrders orders, IPayments payments, ILogger<Program> logger, CancellationToken ct) =>
{
    var order = await orders.FindAsync(id, ct);
    if (order is null) return Results.NotFound();
    if (order.IsPaid) return Results.NoContent();

    // The key lets the payment provider recognise a repeated request and charge only once.
    await payments.ChargeAsync(order.Total, idempotencyKey: $"order-{order.Id}", ct);
    await orders.MarkPaidAsync(order.Id, ct);

    logger.LogInformation("Order {OrderId} paid", order.Id);
    return Results.NoContent();
});
```

There's no `try/catch`: unexpected errors go to the exception middleware, which logs them and returns a clean `500`.

**Now think one step further.** What if the process dies *between* `ChargeAsync` and `MarkPaidAsync`? The customer has paid, but our database says they haven't. The `if (order.IsPaid)` check can't help. The **idempotency key** can: a retry sends the same key, the provider doesn't charge again, and we get another chance to mark the order as paid. This only works if the provider supports such keys, so check that before you rely on it.

And who retries if the user never comes back? A background job that compares unpaid orders with the provider's records. That's the real difference between code that works and code you can **depend on**: someone asked what happens when it stops halfway.

---

## Skill 4: Deciding with Trade-offs

There's rarely a best choice, only one that fits. A short written decision keeps a team honest:

```
Decision:   Use Minimal APIs for the orders service
Context:    Small team, 12 endpoints, no server-rendered pages
Options:    Minimal APIs / Controllers
Chosen:     Minimal APIs: less ceremony
We accept:  We must agree on our own folder structure
Revisit if: We pass about 50 endpoints, or need MVC-only features
```

Three questions settle most debates:

1. **How hard is it to undo?** Decide quickly on things that are easy to change (a helper library). Slow down for things that aren't (a public API, a database schema, how you identify users).
2. **Do we have this problem now?** Preparing for a million users when you have a hundred costs you today and usually guesses wrong.
3. **Who will maintain it?** A clever solution that one person understands is a risk.

### Topics on which good developers disagree

| Question | One side | Other side |
|---|---|---|
| Repository layer over EF Core? | Hides EF, easy to swap in tests | `DbContext` already is one; an extra layer hides useful features |
| Mocks or a real database in tests? | Fast, isolated | Mocks can pass while the real query fails |
| An interface for every class? | Consistent, mockable | Noise when there's only ever one implementation |
| Microservices? | Teams deploy independently | Network failures and operations cost; start with one well-structured app |

When you hear a strong opinion here, ask **"in what situation is that true?"** That question is worth more than either answer.

---

## Check Yourself

1. An endpoint returns `404`, but you're sure that the route exists. Name three possible causes.
2. Why should exception handling be the first middleware?
3. Is it safe to retry a failed `GET`? A failed `POST`?
4. "It works on my machine." List four differences between your machine and production that matter.
5. A colleague fixes a crash with `order?.Total ?? 0`. What do you ask?
6. When is copy-pasting better than sharing code?

<details>
<summary><strong>Reasoned answers</strong></summary>

1. A route constraint rejected the value (`{id:int}` with `abc`); a path prefix is missing behind a reverse proxy; an old build is deployed; or your own handler returned `NotFound()` because the *data* doesn't exist. The last one is easy to miss, which is why a log line in the handler helps.
2. Middleware is nested. It can only catch exceptions from what runs inside it, so it has to be the outermost.
3. `GET` should be safe, because it isn't supposed to change anything. `POST` isn't safe by default: the first attempt may have succeeded and only the *response* was lost. Use an idempotency key, or an operation that gives the same result when it's repeated.
4. Amount of data; number of simultaneous users; configuration and secrets; network delay and failures between services; operating system (case-sensitive file names on Linux); time zone and culture settings.
5. "Why can the order be null here?" and "Is zero a *correct* total, or did we just turn a visible crash into a wrong invoice?" A crash gets reported; wrong data spreads quietly.
6. When two pieces look alike today but change for **different reasons**. Shared code couples its users together. Wait until you've seen it about three times and know what's really common.

</details>

---

## Summary

> **ASP.NET Core mainly solves one problem: everything between "bytes arrived" and "your business logic runs".**
> **You can do without it**, and for scripts, jobs and static sites you *should*.
> For a real web backend you'd end up rebuilding it, with fewer eyes on the security parts.

| # | Problem | Without a framework | With ASP.NET Core |
|---|---|---|---|
| 1 | Routing | `if` / `else` on strings | `MapGet("/orders/{id:int}")` |
| 2 | Binding, validation | Parse and check by hand | Typed parameters, attributes |
| 3 | Object creation | `new` everywhere | Dependency injection |
| 4 | Cross-cutting work | Copy-paste in each handler | Middleware |
| 5 | Database | SQL strings, manual mapping | EF Core (separate library) |
| 6 | Security | Easy to get subtly wrong | Tested building blocks |
| 7 | Settings | Hard-coded values | Layered configuration |
| 8 | Logging | `Console.WriteLine` | Structured `ILogger` |
| 9 | Many users | Your own server loop | Kestrel |
| 10 | Tests and teams | Everyone's own style | Shared conventions |

---

## Exercises

1. **Run the mini-framework** and call `/hello/Ada`, `/api/todos/99`, `/api/todos/abc` and `/nope`. Predict each status code first.
2. **Call `/whoami` twice.** Why is `sameInstance` true, but the `id` different on each call? Change `AddScoped` to `AddTransient`, then to `AddSingleton`, and predict the result before you run it.
3. **Open `/boom`.** The client sees "Server error" and the console shows the details. Why is that split important?
4. **Swap the two `app.Use(...)` blocks.** Which one now runs outermost? What would happen to an exception thrown by the logging step in each order?
5. **See XSS happen.** Make `Esc()` return `s` unchanged, add the todo `<img src=x onerror=alert('hacked')>`, and reload. Then put it back.
6. **Add `MapPut`** and an endpoint that changes a todo's text.
7. **Add query-string binding**, so `/api/todos?done=true` filters the list. Where in `BindAsync` does it belong?
8. **Stretch goal:** support `async` handlers. Notice how quickly this becomes framework-like code.

<details>
<summary><strong>Answers and hints</strong></summary>

1. `200`, `404`, `400`, `404`. `abc` matches the route pattern but can't become an `int`, so our framework says `400`. In ASP.NET Core, a `{id:int}` constraint would give `404` instead, because the route itself doesn't match.
2. Scoped means one instance per request: both parameters get the same object, and the next request gets a new one. Transient gives `sameInstance: false`. Singleton gives `true` and the same `id` every time.
3. Error details help attackers (connection strings, file paths, versions). Users need a polite message; developers need the log.
4. The first one registered is outermost. With error handling first, it also catches failures in the logging step. With logging first, such a failure escapes to the last-resort `catch` in `HandleAsync`, and the client gets an empty response.
5. The browser treats the todo text as HTML and runs the script. Escaping turns `<` into `&lt;`, so it's shown as text.
6. Copy `MapDelete` with `"PUT"`, then:

   ```csharp
   app.MapPut("/api/todos/{id}", (int id, NewTodo body, TodoStore store) =>
       store.Rename(id, body.Text) ? Results.NoContent() : Results.NotFound());
   ```

   `Rename` can copy the retry loop from `Toggle`, using `old with { Text = text }`.
7. After the route check and the service check, before the JSON body. Read `ctx.Request.QueryString[p.Name]`, and only treat **simple** types (`int`, `string`, `bool`...) as query values. Handle `bool?` with `Nullable.GetUnderlyingType`, because `Convert.ChangeType` can't convert to nullable types.
8. After `DynamicInvoke`, check `if (result is Task task)`, then `await task`, then read its `Result` property by reflection when the handler returns `Task<T>`. A plain `Task` has no useful result, so return an empty response for it.

</details>

---

*Next: [03-feature-evolution-stage-by-stage.md](./03-feature-evolution-stage-by-stage.md), how the platform arrived at these answers.*
