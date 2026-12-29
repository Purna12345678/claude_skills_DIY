# 07 — Backend Patterns and Distributed Systems: The Mentor's Guide

> Continues [`06-aspnetcore-guide.md`](./06-aspnetcore-guide.md). Guide 06 teaches you to build **one good service**. This one is about what happens when many requests, many instances and many services touch the same data.
> **Lab:** [`07-patterns-lab.cs`](./07-patterns-lab.cs) runs the patterns against a real SQL Server. Every result marked **Measured** comes from it. Run it with `dotnet run 07-patterns-lab.cs`, or a single demo with `dotnet run 07-patterns-lab.cs -- 3`.
> Reference date: **2026-12-28**, .NET 11, EF Core 11, SQL Server LocalDB. Short snippets outside the lab are illustrations and were not compiled. ⚠️ marks product facts that change; check them before you decide.

## How to use this guide

One example runs through everything: a shop with **Order**, **Inventory** and **Payment**. Four questions run through it too. Ask them in every design and every review:

1. **What if this happens twice?** (retries, double clicks, redelivered messages)
2. **What if two of these happen at once?** (races)
3. **What if we stop halfway?** (crash, timeout, deployment)
4. **How would we find out?** (logs, metrics, reconciliation)

Nearly every pattern below answers one of them. If you can't say which question a pattern answers in your system, you don't need it yet.

**Priority:** ★ learn first · ☆ learn when you work with several services · · know that it exists.

## Table of contents

0. [Coverage map: where each topic lives](#0-coverage-map-where-each-topic-lives)
1. [Transactions and concurrency](#1-transactions-and-concurrency)
2. [Duplicates and idempotency](#2-duplicates-and-idempotency)
3. [Database design and performance](#3-database-design-and-performance)
4. [Messaging](#4-messaging)
5. [Consistency across services](#5-consistency-across-services)
6. [Reliability](#6-reliability)
7. [Scalability](#7-scalability)
8. [Architecture](#8-architecture)
9. [Security: the missing pieces](#9-security-the-missing-pieces)
10. [Delivery and testing](#10-delivery-and-testing)
11. [Practice](#11-practice)
12. [Capstone and roadmap](#12-capstone-and-roadmap)
13. [Cheat sheet](#13-cheat-sheet)

---

# 0. Coverage map: where each topic lives

Use this as a checklist. Topics that guide 06 already teaches are linked, not repeated.

| Area | Already taught elsewhere | Taught here |
|---|---|---|
| **Requests** | [Validation](./06-aspnetcore-guide.md#210-validation), [rate limiting](./06-aspnetcore-guide.md#312-rate-limiting), [idempotent HTTP methods](./06-aspnetcore-guide.md#103-idempotency-design-for-sent-twice), [pagination](./06-aspnetcore-guide.md#104-pagination-pick-by-how-the-data-is-used), [errors](./06-aspnetcore-guide.md#211-error-handling-and-problemdetails), [middleware](./06-aspnetcore-guide.md#27-middleware-and-ordering), [versioning](./06-aspnetcore-guide.md#42-api-versioning), [gRPC](./06-aspnetcore-guide.md#413-grpc-an-overview), ETag and 202 (06, exercises 14 and 15), [debounce](../js/07-frontend-patterns-roadmap.md#1-debounce) | Idempotency keys under concurrency, deduplication, webhooks (§2) |
| **Database** | [Tracking, N+1](./06-aspnetcore-guide.md#31-ef-core-querying-tracking-projections-and-n1), [optimistic tokens](./06-aspnetcore-guide.md#32-ef-core-concurrency-and-transactions), [expand/contract migrations](./06-aspnetcore-guide.md#213-relationships-and-migrations) | ACID, races, pessimistic locks, deadlocks, isolation, MVCC (§1); normalization, indexes, plans, pooling, NoSQL (§3) |
| **.NET concurrency** | [Lifetimes](./06-aspnetcore-guide.md#26-dependency-injection-and-lifetimes), [async and cancellation](./06-aspnetcore-guide.md#214-async-and-cancellationtoken-in-a-web-app), [thread pool starvation](./06-aspnetcore-guide.md#82-the-api-freezes-but-the-cpu-is-idle), [background services and channels](./06-aspnetcore-guide.md#310-background-services), locks and `Interlocked` ([04](./04-csharp-modern-syntax.md)) | Distributed locks, leader election (§7) |
| **Messaging** | — | All of it (§4) |
| **Distributed patterns** | [Strangler Fig](./03-feature-evolution-stage-by-stage.md#l6-the-strangler-fig-replace-a-running-system-piece-by-piece) | CAP, eventual consistency, outbox, inbox, Saga, 2PC, CQRS, event sourcing (§5) |
| **Reliability** | [Timeouts, retry, breaker with `HttpClient`](./06-aspnetcore-guide.md#39-calling-other-services-httpclientfactory-and-resilience), [health checks](./06-aspnetcore-guide.md#313-health-checks) | Retry storms, bulkhead, load shedding, degradation, HA, failover, RTO/RPO, SLO, reconciliation (§6) |
| **Scale** | [Output cache, `HybridCache`, stampede](./06-aspnetcore-guide.md#311-caching-output-cache-and-hybridcache), [performance](./06-aspnetcore-guide.md#46-performance) | Scaling, load balancing, cache patterns, replication, sharding, CDN, autoscaling (§7) |
| **Observability** | [Logging](./06-aspnetcore-guide.md#29-logging), [OpenTelemetry, tracing](./06-aspnetcore-guide.md#48-observability-with-opentelemetry) | SLI/SLO/SLA (§6), tracing over a queue (§4) |
| **Security** | [JWT](./06-aspnetcore-guide.md#35-jwt-bearer-authentication), [cookies, CSRF](./06-aspnetcore-guide.md#36-cookies-and-aspnet-core-identity), [policies, ownership](./06-aspnetcore-guide.md#37-authorization-policies), [CORS](./06-aspnetcore-guide.md#38-cors), [checklist with injection, XSS, secrets](./06-aspnetcore-guide.md#411-security-checklist) | OAuth/OIDC flow, refresh rotation, RBAC vs ABAC, hashing vs encryption, audit (§9) |
| **Testing, delivery** | [Integration tests](./06-aspnetcore-guide.md#315-integration-testing-with-webapplicationfactory), [what to test](./06-aspnetcore-guide.md#11-what-to-test-and-why), [Docker](./06-aspnetcore-guide.md#410-docker-and-deployment) | CI/CD, blue-green, canary, feature flags, contract and load tests (§10) |

---

# 1. Transactions and concurrency

## 1.1 ACID, without the slogans ★

| Letter | Promise | What it does **not** promise |
|---|---|---|
| **Atomicity** | All statements in the transaction, or none | Anything about the email or HTTP call you made meanwhile |
| **Consistency** | Constraints hold at commit | That *your* rules hold, unless you expressed them as constraints or guarded them |
| **Isolation** | Concurrent transactions don't disturb each other… | …completely. That depends on the **level** (§1.6), and the default is weaker than most people think |
| **Durability** | Committed means it survives a crash | That a replica already has it, or that your backup does |

The dangerous assumption is "it's in a transaction, so it's safe". A transaction gives you *all or nothing*. It does not by itself give you *one at a time*.

## 1.2 The race condition ★

Five laptops, twenty buyers. This code looks fine and passes every test that uses one user:

```csharp
var stock = await db.Products.Where(p => p.Id == id).Select(p => p.Stock).SingleAsync();
if (stock < 1) return false;                       // check
await Task.Delay(50);                              // any real work
await db.Products.Where(p => p.Id == id)
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, stock - 1));      // act, on old information
```

**Measured** (lab demo 1), 20 parallel buyers and 5 in stock:

| Approach | Orders accepted | Stock afterwards |
|---|---|---|
| Naive check-then-act | **20** | **4** |
| Atomic update | 5 | 0 |
| Optimistic with retry | 5 | 0 (51 conflicts retried) |
| Pessimistic lock | 5 | 0 |

Look at the second column of the naive row. Everyone read 5 and wrote 4, so the stock figure even looks *healthy*. Nobody is alerted. The warehouse finds out.

This shape is called **check-then-act**, and it's everywhere: "is the username free?", "has the coupon been used?", "is there already a payment?". The gap between check and act is where the bug lives. Making the gap shorter makes the bug rarer, which is worse: now it only happens on your busiest day.

There are three ways to close the gap.

## 1.3 Atomic conditional update ★ (the default choice)

Let the database check and act in one statement:

```csharp
await using var tx = await db.Database.BeginTransactionAsync(ct);
var rows = await db.Products
    .Where(p => p.Id == id && p.Stock >= quantity)
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - quantity), ct);
if (rows == 0) return OutOfStock();                // someone else was first; disposing tx rolls back

db.Orders.Add(new Order { ProductId = id, CustomerId = customerId });
await db.SaveChangesAsync(ct);
await tx.CommitAsync(ct);
```

`p => p.Stock - quantity` is computed by the database from the *current* value. `stock - 1` was computed by you from an *old* one. That difference is the whole fix.

**Always read `rows`.** Ignoring it turns "sold out" into "order confirmed".

Add a safety net as well: `CHECK (Stock >= 0)`. The code is the plan; the constraint is the guarantee, also for the script somebody runs by hand next year.

## 1.4 Optimistic or pessimistic? ★

| | Optimistic (version token) | Pessimistic (`UPDLOCK`) |
|---|---|---|
| Idea | "Conflicts are rare. Detect them at save time." | "Conflicts are common. Queue up first." |
| Cost when nobody conflicts | Almost none | A lock and a wait for everyone else |
| Cost under contention | Wasted work and retries (51 for 20 buyers above) | Waiting, and deadlock risk |
| Works across user think time | ✅ The user edits for 10 minutes | ❌ Never hold a lock while a person thinks |
| Typical use | Editing forms, documents, orders | Short, hot, multi-step calculations |

The optimistic token is in [06 §3.2](./06-aspnetcore-guide.md#32-ef-core-concurrency-and-transactions). When you retry, retry **the whole unit** with a new `DbContext` and a fresh read. Saving the same stale entity again only fails again.

The pessimistic version. EF Core has no API for it, so you write the hint yourself:

```csharp
await using var tx = await db.Database.BeginTransactionAsync(ct);          // no transaction = lock gone at once
var product = await db.Products
    .FromSql($"SELECT * FROM Products WITH (UPDLOCK, ROWLOCK) WHERE Id = {id}")
    .SingleAsync(ct);
```

In PostgreSQL this is `SELECT … FOR UPDATE`.

**How to choose:** can it be one conditional `UPDATE`? Do that. Does a person edit it? Optimistic. Do you need to read, calculate over several rows, and write, on something hot? Pessimistic, briefly.

## 1.5 Deadlocks ★

Transaction 1 holds A and wants B. Transaction 2 holds B and wants A. Neither can continue, so SQL Server picks a victim and kills it with **error 1205**.

**Measured** (demo 3): opposite order gives `error 1205, ok`. The same order gives `ok, ok`.

**Fixes, in order of value:**
1. **Touch rows in the same order everywhere**, for example sorted by product id before you reserve an order's lines.
2. **Keep transactions short.** No HTTP calls inside.
3. **Index the `WHERE` columns.** Without an index an update inspects, and may lock, far more rows than it changes.
4. **Retry the whole transaction.** A 1205 is transient: the victim was rolled back completely, so repeating it is safe. `EnableRetryOnFailure()` treats 1205 as transient; mind the execution-strategy pitfall in 06 §3.2.

**In production:** don't guess. SQL Server's built-in `system_health` session keeps recent deadlock graphs. They name both statements and both locks.

Don't confuse this with the *thread* deadlock from `.Result` ([06 §8.2](./06-aspnetcore-guide.md#82-the-api-freezes-but-the-cpu-is-idle)). Same idea, different resource, different tools.

## 1.6 Isolation levels ★

Isolation levels are easier if you learn the *anomalies* first:

| Anomaly | What you see | In the shop |
|---|---|---|
| Dirty read | Data that was never committed | You ship an order that was rolled back |
| Non-repeatable read | The same row changes between two reads | The price differs between total and invoice |
| Phantom | New rows match the same query | The count and the list disagree |
| Lost update | Your write erases another | The naive stock example |
| Write skew | Two correct decisions, together wrong | Below |

| Level (SQL Server) | Dirty | Non-repeatable | Phantom | Write skew |
|---|---|---|---|---|
| Read Uncommitted (`NOLOCK`) | possible | possible | possible | possible |
| **Read Committed** (default) | — | possible | possible | possible |
| Repeatable Read | — | — | possible | possible, through phantoms |
| Snapshot | — | — | — | **possible** |
| Serializable | — | — | — | — |

**MVCC.** With row versioning, a reader sees the last committed version instead of waiting for the writer. PostgreSQL always works that way. SQL Server does it for Read Committed when `READ_COMMITTED_SNAPSHOT` is on. **Measured** (demo 4): a database *created by EF Core* has it **on**. A database made with a plain `CREATE DATABASE` on a server has it off by default, so your laptop and your production server may behave differently. Check it:

```sql
SELECT name, is_read_committed_snapshot_on FROM sys.databases;
```

**Measured:** the same query twice in one transaction, while someone else changes the row. Read Committed: `5, then 1`. Snapshot: `5, then 5`.

**Write skew**, the one that surprises experienced people. The rule is "at least one doctor stays on call". Ada and Grace both check (two on call, fine) and both leave. They changed *different* rows, so there's no conflict to detect.

- **Measured,** Snapshot: `ok, ok`, and **0 doctors on call**.
- **Measured,** Serializable: `error 1205, ok`, and 1 on call.

In a shop: "a customer's open orders may not exceed the credit limit". Two orders at once are each fine, and together they aren't. Fixes: Serializable plus retry, or make both transactions touch **one common row** (the customer), so that they do conflict.

**Mentor tips.**
- Don't raise the level for the whole application. Fix the specific operation, usually with a conditional update or a constraint.
- `NOLOCK` isn't a performance switch. It can return uncommitted rows, skip rows, or read them twice. If readers block, you want row versioning.
- Higher levels don't remove errors. They turn *silent wrong data* into *loud errors you must retry*. That's a good trade, if you retry.

---

# 2. Duplicates and idempotency

[06 §10.3](./06-aspnetcore-guide.md#103-idempotency-design-for-sent-twice) explains why everything gets called twice. Here is how to survive it under concurrency.

## 2.1 Layers, and what each one really does ★

| Layer | Stops | Doesn't stop |
|---|---|---|
| Debounce, disabled button | An impatient finger | Refresh, second tab, network retry, a script |
| Rate limit | Floods | Two requests, which is all it takes |
| "Does it already exist?" query | Repeats seconds apart | Repeats at the same moment (check-then-act!) |
| **Unique constraint** | **All of them** | Nothing, as long as the key is right |

Only the last one is protection. The others are courtesy.

## 2.2 An idempotency key that survives a race ★

```csharp
b.Entity<Order>().HasIndex(o => new { o.CustomerId, o.IdempotencyKey }).IsUnique()
    .HasFilter("[IdempotencyKey] IS NOT NULL");
```

```csharp
if (await Find(db) is { } known) return known;            // fast path only, not the protection
try
{
    await using var tx = await db.Database.BeginTransactionAsync(ct);
    db.Add(order);                                        // carries CustomerId + IdempotencyKey
    await db.SaveChangesAsync(ct);                        // the unique index decides who is first
    await ReserveStock(db, ct);
    await tx.CommitAsync(ct);
    return order.Id;
}
catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
{
    return await FindWithFreshContext();                  // someone was first: give the same answer
}
```

**Measured** (demo 2): the same request 10 times at once gives 10 answers, **1 order id**, and stock reduced by 1.

**Why it works.** The key and the effect are in *one transaction*. A second insert with the same key waits for the first one to finish: it fails if the first commits, and continues if the first rolls back. If you store the key in Redis and the order in SQL, you're back to two systems that can disagree.

**Details that matter:**
- The **client** creates the key, once per *intention*: when the checkout page opens, not on each click.
- Scope it to the user, or one customer can read another's result.
- Same key, different body? Reject it with 422. Store a hash of the body.
- Decide how long keys live, and write it in your API docs.
- If the effect is in *another* system (a payment provider), pass the key on. Your constraint can't protect their database.

## 2.3 Deduplication and webhooks ☆

*Idempotent* means repeating has no extra effect. *Deduplication* means you recognise the repeat and drop it. Prefer natural idempotency ("set status to Paid") and deduplicate where you can't get it ("add 10 points").

A **webhook** is someone else's retry loop aimed at your API. The recipe:

1. **Verify the signature** over the *raw* body with a constant-time comparison (`CryptographicOperations.FixedTimeEquals`). Reject old timestamps, or a captured request can be replayed.
2. **Store the event** with the provider's event id under a unique constraint.
3. **Answer 200 quickly**, also for a duplicate. Work inside the request leads to timeouts, which lead to more retries.
4. **Process it in the background.**
5. **Don't trust the order.** "Refunded" may arrive before "paid". When in doubt, fetch the current state from the provider's API.

---

# 3. Database design and performance

## 3.1 Normalization, and when to break it ★

**The idea in one sentence:** each fact is stored once, so it can't contradict itself.

| Form | Rule | Violation |
|---|---|---|
| 1NF | One value per cell | `Products = "laptop,mouse"` |
| 2NF | Depends on the *whole* key | `ProductName` in `OrderLines(OrderId, ProductId)` |
| 3NF | Depends on *nothing but* the key | `CustomerCity` in `Orders` |

**Denormalize on purpose, for one of two reasons:**

1. **It's a different fact.** `OrderLine.UnitPrice` looks like a copy of `Product.Price`. It isn't: it's *the price at the time of purchase*. Leaving it out is the bug: a price change would rewrite old invoices.
2. **Reads need it, and you measured that.** Then write down which copy is the truth and what repairs the other.

## 3.2 Indexes ★

An index is a sorted copy of some columns. A phone book sorted by (last name, first name) finds "Lovelace" at once and is useless for "everyone called Ada". That's the **leftmost prefix** rule, and it explains most index questions.

**Measured** (demo 8): pages read for one customer's 20 latest of 50,000 orders:

| Index | Logical reads |
|---|---|
| none | 406 |
| `(CreatedAt, CustomerId)` | 77 |
| `(CustomerId, CreatedAt)` | 50 |
| `(CustomerId, CreatedAt) INCLUDE (Status)` | **2** |

- **Equality columns first, then the range or sort column.** The wrong order still helped a bit, which is how bad indexes survive reviews.
- From 50 to 2: without `INCLUDE`, each of the 20 rows needs a **key lookup** in the table to fetch `Status`. With it, the index is **covering**.
- "No index" grows with the table. The last row barely does.

```csharp
b.Entity<Order>().HasIndex(o => new { o.CustomerId, o.CreatedAt }).IncludeProperties(o => new { o.Status });
```

**The price:** every index slows down writes and takes space. Ten indexes on a hot table is a smell. SQL Server's `sys.dm_db_index_usage_stats` shows which ones nobody reads.

**Conditions that can't seek:** `WHERE YEAR(CreatedAt) = 2026` (use a range), `LIKE '%phone'`, and comparing a `varchar` column with an `nvarchar` parameter, which is what EF sends unless you configure `.IsUnicode(false)`.

## 3.3 Reading an execution plan ★

1. Get the SQL: EF's log or `ToQueryString()`.
2. Run it with the **actual** plan and `SET STATISTICS IO ON`.
3. Look for, in this order: a **scan** where you expected a seek; a big gap between **estimated and actual rows** (old statistics, or a plan built for another parameter); **key lookups** executed thousands of times; a **sort** or hash that spills to disk.
4. Change one thing. Compare *logical reads*, not milliseconds: reads are repeatable, time depends on what else the machine is doing.

A query that's slow only in the application and fast in your SQL tool is often **parameter sniffing** (a plan cached for an untypical value) or different session settings. Query Store shows whether one query has several plans.

## 3.4 Connection pooling ★

Opening a connection is expensive, so ADO.NET keeps them. `Dispose` returns a connection to the pool. SqlClient's default maximum is **100 per connection string, per process**.

*"Timeout expired… prior to obtaining a connection from the pool"* doesn't mean "raise the maximum". Look for connections held too long: an HTTP call inside a transaction, a missing `await using`, one slow query, or blocked threads.

**Do the sum:** 20 pods × 100 = 2,000 possible connections. Autoscaling the API can take down the database.

## 3.5 SQL or NoSQL? ☆

| Kind | Example | Good at | You give up |
|---|---|---|---|
| Relational | SQL Server, PostgreSQL | Relations, constraints, questions you didn't foresee | Easy horizontal write scaling |
| Document | MongoDB, Cosmos DB | A whole aggregate in one read, varying shape | Cheap joins and cross-document rules |
| Key-value | Redis, DynamoDB | Very fast access by key | Queries on anything else |
| Wide-column | Cassandra | Huge write volumes | Flexible queries |
| Search | Elasticsearch | Full text, facets | Being the source of truth |

In NoSQL you design from the **queries** to the tables. In SQL you design from the **facts**. For a new business application, choose relational unless you can name the access pattern it can't serve. Both big ones also store JSON.

---

# 4. Messaging

## 4.1 Why put a queue in between? ★

Without a queue, checkout calls Inventory, Email and Analytics, and is only up when *all of them* are. Three dependencies at 99.9 % give about 99.7 %. With a queue, Order records "it happened" and the others catch up.

**You gain** independence, buffering of peaks, and new consumers without changing the producer. **You pay** with delay, duplicates, disorder, and a harder "where is my order?". If the user needs the answer *now*, use a call.

| Word | Meaning |
|---|---|
| Producer / consumer | Sends / processes messages |
| **Command** | "`ReserveStock`": one receiver, may be refused |
| **Event** | "`OrderPlaced`": a fact in the past tense, any number of receivers, can't be refused |
| Queue | Each message goes to **one** of the competing consumers |
| Publish/subscribe | Each **subscriber** gets its own copy |
| Event-driven architecture | Services react to each other's events |

Name an event `SendEmail` and you've disguised a command: the producer now knows what the consumer does.

## 4.2 Delivery guarantees and acknowledgement ★

A consumer tells the broker "done" with an **ack**. *When* it does so decides everything:

| | Ack before the work | Ack after the work |
|---|---|---|
| Crash in between | Message **lost** | Message **delivered again** |
| Name | At-most-once | At-least-once |
| For | Metrics, live positions | Anything about money or stock |

"Exactly-once **delivery**" isn't available between two systems that can fail separately. What you can have is exactly-once **effect** = at-least-once delivery + an idempotent consumer. When a product advertises "exactly once", ask "inside which boundary?". Kafka's guarantee, for example, covers Kafka-to-Kafka processing, not the email you send.

A consumer in RabbitMQ's .NET client (v7 style) ⚠️:

```csharp
await channel.BasicQosAsync(prefetchSize: 0, prefetchCount: 20, global: false);   // back-pressure
consumer.ReceivedAsync += async (_, ea) =>
{
    try
    {
        await handler.HandleAsync(ea.Body, ct);                  // idempotent, see §5.3
        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Message {Id} failed", ea.BasicProperties.MessageId);
        await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: false);     // to the DLQ, if configured
    }
};
await channel.BasicConsumeAsync("inventory.order-placed", autoAck: false, consumer);
```

`autoAck: true` is at-most-once. It's the most expensive boolean in the file.

## 4.3 Retries, poison messages and the dead letter queue ★

- **Transient** (database restarting): retry with growing delays.
- **Permanent** (malformed, unknown product): retrying never helps. This is a **poison message**. With `requeue: true` it goes straight back and burns CPU forever.

So: a few delayed retries, then the **DLQ**, a separate queue for messages that need a person.

**A DLQ without an alert is a bin.** You need an alert at "more than 0", the exception and correlation id stored with the message, an owner, and a tested way to **replay** after the fix. Replay is another reason why consumers must be idempotent.

## 4.4 Ordering ☆

With several consumers, `OrderCancelled` can overtake `OrderPlaced`. You rarely need *global* order. You need order **per order**.

- **Partition by key** (Kafka key, Service Bus session): everything for order 42 is handled in sequence, and different orders run in parallel. A very active key makes a **hot partition**.
- **Or tolerate disorder:** put a version in the message and ignore older ones, or let a state machine refuse impossible steps. That's more robust, because retries and DLQ replays break order anyway.

## 4.5 Back-pressure ☆

If producers are faster than consumers, a queue only *delays* the problem. Watch the **age of the oldest message** rather than the length: "customers wait 9 minutes" is something you can act on. Then add consumers (up to the partition count in Kafka), process in batches, or slow down producers. Always bound in-memory queues ([06 §3.10](./06-aspnetcore-guide.md#310-background-services)).

## 4.6 Contracts and tracing ☆

- An event is a **public API** you can't recall: old messages are still in the queue after your deployment. Add optional fields, never rename or change a meaning, and make consumers ignore unknown fields. For a real break, publish `OrderPlaced.v2` next to v1 for a while.
- **Thin** events (id only) force consumers to call back. **Fat** ones carry data that may be old. A good middle: the id plus the facts *of that moment*.
- Send the trace context (`traceparent`) in the message headers, or your trace ends at the queue.

## 4.7 Which broker? ☆

| | RabbitMQ | Kafka | Azure Service Bus |
|---|---|---|---|
| Model | Broker: a message is removed after the ack | Log: messages stay, consumers keep a position | Managed broker |
| Strength | Flexible routing, work queues | Volume, replay, streams | Sessions, dead-lettering and scheduling built in |
| Replay old events | Not with classic or quorum queues | ✅ | ❌ |
| Weak spot | Long histories | More to operate and learn | Azure only |

**Start smaller:** one application with one database can use an outbox table and a `BackgroundService`, without any broker. Libraries such as MassTransit, Wolverine and Rebus give you retries, outbox and sagas. ⚠️ Check the current licence of whatever you pick: several popular .NET libraries have moved to commercial terms.

---

# 5. Consistency across services

## 5.1 CAP and eventual consistency ★

**CAP:** when the network between nodes is broken (**P**), each node must either refuse to answer (keep **C**onsistency) or answer with possibly old data (keep **A**vailability). "Pick two of three" is misleading: partitions happen whether you pick them or not. When there's no partition, the everyday trade is **latency** against consistency (that extension is called PACELC).

Choose **per operation**, not per company: selling the last laptop needs consistency; showing reviews needs availability.

**Eventual consistency** means that if the writes stop, all copies become equal, *some time later*. Two things to do about it:

1. **Tell the user the truth.** "Order received", then "confirmed". Not a green tick for something you don't know.
2. **Give people their own writes back.** After saving, someone who reloads and sees the old value will save again. Read from the primary for that user for a moment, or show the value you just saved.

Ask the business "what happens if this is 5 seconds old?". The answer is "nothing" surprisingly often. Banks have worked this way for centuries.

## 5.2 The dual-write problem and the outbox ★

```csharp
await db.SaveChangesAsync(ct);
await bus.PublishAsync(new OrderPlaced(order.Id), ct);       // crash before this line: an order nobody ships
```

Swapping the lines gives you the opposite bug: shipping an order that doesn't exist. No order of two separate writes is safe.

**Transactional outbox:** write the message *into the same database, in the same transaction*, and publish it afterwards.

```csharp
db.Orders.Add(order);
db.Outbox.Add(new OutboxMessage { Type = "OrderPlaced", Payload = json });
await db.SaveChangesAsync(ct);                               // both rows, or neither
```

A dispatcher (a `BackgroundService`) reads unsent rows, publishes, and marks them. With several instances, let each one take different rows:

```sql
SELECT TOP (10) * FROM Outbox WITH (UPDLOCK, ROWLOCK, READPAST)
WHERE ProcessedAt IS NULL ORDER BY Id
```

**Measured** (demo 6): two dispatchers at the same time took `10 + 10`, none twice. PostgreSQL's equivalent is `FOR UPDATE SKIP LOCKED`. The price: with parallel dispatchers, global order is gone.

**Pitfalls.** Delete or archive old rows. Add a filtered index on unsent ones. Alert on the *age* of the oldest unsent row. An alternative to polling is change data capture (for example Debezium).

## 5.3 The inbox: the other half ★

The dispatcher can crash *after* publishing and *before* marking. Then it publishes again. The outbox therefore guarantees at-least-once, and the consumer needs its own protection:

```csharp
db.Add(new InboxMessage { MessageId = messageId, Consumer = "shipping" });      // primary key on both columns
db.Add(new Shipment { Note = payload });
try { await db.SaveChangesAsync(ct); }                                          // one transaction
catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 }) { /* seen: just ack */ }
```

**Measured** (demo 5), with a crash in the middle: delivered **2**, shipments **1**, skipped 1.

It's the idempotency key from §2.2 again, with the message id as the key. Many "different" patterns are the same few ideas in new places.

## 5.4 Saga ★

A business transaction over several services, as a chain of **local** transactions. If a later step fails, you run **compensations** for the earlier ones.

```mermaid
flowchart TD
  A[Order: Pending] --> B[Reserve stock]
  B -->|reserved| C[Charge payment]
  B -->|sold out| F[Order: Failed]
  C -->|paid| D[Order: Confirmed]
  C -->|declined| E[Release stock]
  C -->|timeout| U[Unknown: ask the provider, same key]
  U --> C
  E --> F
```

Most drawings leave out the **timeout** arrow, and that's the one that costs money. A timeout isn't "declined". Release the stock then, and you may have charged for a laptop you just sold to someone else.

**A compensation isn't a rollback.** Others have seen the intermediate state. You can't unsend an email; you send a correction. A refund is a second entry in the books, not a deleted first one.

Guard each step with the current state, and repeats become harmless:

```csharp
var moved = await db.Orders.Where(o => o.Id == orderId && o.Status == "StockReserved")
    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, "Failed"), ct);
if (moved == 0) return;                        // already done, or not allowed from here
// release the stock in the same transaction
```

**Measured** (demo 7), payment failed and the compensation message delivered **twice**: `Pending → StockReserved → Failed`, stock back to **1**, not 2.

**Order the steps** so that what can't be undone comes last: reserve, *authorize* the payment, confirm, then *capture* the money, then send the email. Compensations can fail too: they're retried until they succeed, and then a person is told.

| | Orchestration | Choreography |
|---|---|---|
| How | One coordinator tells each service what to do | Each service reacts to events |
| "Where is order 42?" | Look at the coordinator | Search five logs |
| Coupling | The coordinator knows everyone | Nobody knows the whole flow |
| Good for | More than about three steps, money | Short flows, notifications |

Sagas lack the **I** of ACID: others can see half-finished work. That's what `Pending` and "reserved" are for. They're **semantic locks**: business states that say "don't touch, in progress". Give a reservation an expiry, or abandoned checkouts will empty your shop.

## 5.5 Two-phase commit ·

A coordinator asks everyone "can you commit?" and then says "commit". It's truly atomic, but everyone holds locks while waiting, and if the coordinator disappears after the "yes", participants are stuck **in doubt**. Most brokers, SaaS APIs and payment providers don't support it. It has its place between databases inside one organisation. Between services, use a Saga.

## 5.6 CQRS ☆

**Separate the model that changes data from the model that answers questions.** It comes in degrees. Most teams need only the first:

1. **In code:** commands go through entities with rules, queries project straight to DTOs. Same database. You may be doing this already.
2. **Separate read tables or views** for expensive screens.
3. **A separate read store**, fed by events. Now you have eventual consistency, rebuild procedures and more operations work.

CQRS needs neither MediatR nor two databases nor event sourcing. Go to level 3 when reads and writes have *measurably* different needs.

## 5.7 Event sourcing ·

Store the **changes**, and calculate the state from them: `OrderPlaced`, `ItemRemoved`, `Paid`. You get a perfect history and can answer questions you hadn't thought of. You pay with old event formats that live forever, snapshots, separate read models, and a hard conversation about deleting personal data.

It fits where history *is* the business: ledgers, claims, trading. For "we want an audit log", an audit table (§9.4) is enough. And *publishing* events isn't event sourcing; that phrase means the events are your **source of truth**.

---

# 6. Reliability

## 6.1 The vocabulary ★

| Term | Meaning |
|---|---|
| **Fault tolerance** | Keeps working when a part fails |
| **High availability** | Little downtime: redundancy + detection + switching |
| **Failover** | Switching to the standby. An untested failover is a hope |
| **Disaster recovery** | Coming back after losing a site or the data |
| **RTO** | How long may we be down? |
| **RPO** | How much data may we lose? Nightly backups mean up to 24 hours |
| **SLI / SLO / SLA** | The measurement / your target / the contract with penalties |

**A replica is not a backup.** It copies `DELETE FROM Orders` within milliseconds. You need point-in-time restores, and you only have them if you've *practised* one.

**Error budget:** 99.9 % per 30 days allows about 43 minutes of failure. While there's budget left, ship. When it's used up, work on stability. It turns "fast or safe?" from an argument into a number. Measure what the user feels ("checkouts completed within 2 s"), not "CPU below 80 %".

## 6.2 Retries can cause the outage ★

**Which errors?** Retry timeouts, 408, 429, 502, 503, 504, 1205. Don't retry 400, 401, 403, 404, 422: the answer won't change. Respect `Retry-After`.

**Backoff** gives the service time. **Jitter** (randomness) stops a thousand clients from coming back in the same second.

**Retries multiply.** Three layers, each trying 4 times: 4 × 4 × 4 = **64** calls for one click, aimed at a service that's already struggling. That's a **retry storm**. Retry in *one* layer, usually the outermost that can still do something about it.

**Budget your timeouts from the outside in.** If the browser gives up after 10 s, a 30 s timeout behind it works for nobody. Pass the `CancellationToken`.

## 6.3 Circuit breaker, bulkhead, load shedding ★

These three stop a **cascading failure**: one slow dependency fills your threads, connections and memory, until pages that don't even use it die.

**Circuit breaker.** *Closed* (normal) → too many failures → *open* (fail at once) → after a pause *half-open* (one test call) → closed again or open.

```csharp
var pipeline = new ResiliencePipelineBuilder().AddCircuitBreaker(new CircuitBreakerStrategyOptions
{
    FailureRatio = 0.5, MinimumThroughput = 10,
    SamplingDuration = TimeSpan.FromSeconds(10), BreakDuration = TimeSpan.FromSeconds(30),
}).Build();
```

**Measured** (demo 9), 100 calls to a dead service: **10** reached it, **90** failed at once. That helps *them* recover and keeps *you* responsive. Use one breaker per dependency, never one for everything. For `HttpClient`, use the ready-made handler from [06 §3.9](./06-aspnetcore-guide.md#39-calling-other-services-httpclientfactory-and-resilience).

**Bulkhead.** Ship compartments: a maximum number of parallel calls per dependency (Polly's `AddConcurrencyLimiter`). When Recommendations hangs, it can use up 20 slots, not all of them.

**Load shedding.** When you're overloaded, refuse early with 503 and `Retry-After`. Serving 1,000 of 1,500 requests well is better than serving 1,500 requests after their callers have gone. Shed the unimportant first: recommendations before checkout. ASP.NET Core's concurrency limiter ([06 §3.12](./06-aspnetcore-guide.md#312-rate-limiting)) does the basic version.

## 6.4 Graceful degradation ★

Decide *with the product owner, before the incident*, what each page shows when each dependency is down:

| Dependency down | Bad | Better |
|---|---|---|
| Recommendations | Error page | Leave out the block, or show bestsellers |
| Search | Error page | Categories still work |
| Payment | "Something went wrong" | Keep the order as pending, tell the customer |
| **Fraud check** | **Skip it silently** | Accept as "in review" |

The last row is the point: a fallback is a *business decision*. Fallback code also runs rarely, so it's usually broken when you need it. Test it.

## 6.5 Health checks ★

**Liveness** = "restart me if this fails". **Readiness** = "send me no traffic for now". If the database is part of liveness, a database hiccup restarts *every* pod, and you've turned a hiccup into an outage. Details in [06 §3.13](./06-aspnetcore-guide.md#313-health-checks).

## 6.6 Reconciliation: the most underrated pattern ★

Every pattern here lowers the probability of disagreement. None makes it zero. So compare regularly: payments at the provider against orders, reserved stock against open orders, orders "Pending" for more than an hour.

Report differences first, and repair automatically only the kinds you fully understand. A reconciliation job is dull, small, and finds the bugs that all your clever patterns missed.

---

# 7. Scalability

## 7.1 Up, out, and what's really the limit ★

| | Vertical (bigger machine) | Horizontal (more machines) |
|---|---|---|
| Code changes | None | The app must be **stateless** |
| Limit | The biggest machine, and it's still one | Usually the shared database |
| When | Often the cheapest first step, above all for databases | API instances; availability |

**Stateless** doesn't mean "no state". It means that any instance can serve any request. Move out: sessions, uploaded files, in-memory caches that must agree, timers, Data Protection keys ([06 §8.8](./06-aspnetcore-guide.md#88-three-short-ones)).

**Find the bottleneck first.** If the database is at 100 %, more API pods make it *worse*.

**Load balancing:** round robin (simple), least connections (better when durations vary), hashing by key (good for local caches, bad for balance). Sticky sessions hide a state problem and lose data when that instance dies. SignalR is the known exception ([06 §4.4](./06-aspnetcore-guide.md#44-signalr)).

**Autoscaling** reacts in minutes, not seconds: measure, decide, start, warm up. For a sale at noon, scale at 11:45. Consumers should scale on queue age, not CPU. Always set a **maximum**: for the bill, and for the database's connections (§3.4).

## 7.2 Caching patterns ★

| Pattern | How | Watch out |
|---|---|---|
| **Cache-aside** | Look in the cache; on a miss, load and store | The default. The first reader pays |
| Write-through | Write to cache and database together | Two writes again (§5.2) |
| Write-behind | Write to the cache, to the database later | Fast, and can lose data |

**Invalidation.** After a change, **delete** the entry rather than updating it: two parallel updates can finish in the wrong order and leave the old value for good. Commit first, delete second. Even then a slow reader can put an old value back just after your delete, so **always set a TTL** as well: it limits how long any mistake lives.

**Four things that go wrong:** *stampede* (`HybridCache` solves it per instance), *avalanche* (everything expires at once: add jitter to TTLs), *penetration* (requests for ids that don't exist never hit the cache: cache the "not found" briefly), and a *hot key*.

**Never decide from a cache.** Show the stock figure from it, but sell with the conditional update.

**CDN:** a cache near the user for images, scripts and public pages. Put a hash in the file name and cache for a year; then you never have to purge.

## 7.3 Replication and sharding ☆

**Replication** copies the *same* data to more servers. It scales **reads** and helps availability.
- *Synchronous:* no loss on failover, slower writes. *Asynchronous:* fast, but the replica lags and a failover can lose the last writes.
- Reading right after writing may show old data (§5.1). Don't send *all* reads to replicas; choose per query.

**Sharding** puts *different* rows on different servers. It scales **writes** and size, and it hurts:
- The **shard key** is nearly permanent. `CustomerId` keeps a customer's orders together. `CreatedAt` sends all new writes to one shard.
- Queries without the key ask every shard. Transactions, unique constraints and joins across shards are gone.

**Partitioning** divides a table *inside one* server, for example by month, so old data can be dropped quickly. It isn't sharding.

**Try in this order:** fix queries and indexes → cache → bigger machine → read replicas → archive old data → split by domain → shard. Few companies truly reach the end.

## 7.4 Distributed locks and leader election ☆

`lock` works inside one process. With three instances, "only one runs the nightly job" needs something shared: a database lock (`sp_getapplock`), a lease row, a blob lease, Redis, or the platform's scheduler (a Kubernetes CronJob).

**The trap:** a lock with an expiry can expire *while you still believe you hold it*, for example during a long pause. Two workers run. So:

- Locks for **efficiency** ("don't do the work twice"): fine.
- Locks for **correctness** ("never charge twice"): not enough. Use a constraint, or a **fencing token**: a number that grows with each lock, where the storage rejects older ones.

**Leader election** is the same with a renewed lease: one instance leads, and another takes over when renewals stop. Agreement between nodes (**consensus**: Raft, Paxos) needs a **majority**, which is why clusters have 3 or 5 members and why 4 tolerate no more failures than 3. Use it through etcd, ZooKeeper or your database. Don't write it.

---

# 8. Architecture

## 8.1 Monolith, modular monolith, microservices ★

| | Monolith | Modular monolith | Microservices |
|---|---|---|---|
| Deployments | One | One | One per service |
| Boundaries | By discipline, usually lost | Enforced in code | Enforced by the network |
| Order + stock together | One transaction | One transaction | A Saga |
| Solves | Starting quickly | Growing code | **Growing teams**, very different scaling needs |

Microservices are mostly an *organisational* tool. They let teams release without waiting for each other, and charge you everything in §4–§6 for it. If the services must be deployed together or share tables, you have a **distributed monolith**: all of the cost, none of the benefit.

**My advice:** start with a modular monolith. Give each module its own schema, no access to others' tables, and a small public interface. You can extract a module later, when a reason appears. Fixing a wrong boundary is a refactoring in one codebase and a project between services.

## 8.2 DDD: the useful core ☆

- **Ubiquitous language:** code uses the words of the business. If they say "reserve", don't write `UpdateStockFlag`.
- **Bounded context:** a word has one meaning *inside a boundary*. "Product" is a description for Catalog, a quantity for Inventory, a price for Sales. One shared `Product` class for all is how systems grow together.
- **Aggregate:** a group of objects that changes together, through one **root**. `Order` owns its lines, and nobody adds a line behind its back. Rule of thumb: **one transaction, one aggregate**; the rest follows by event.
- **Value object:** `Money(100, "EUR")` instead of a `decimal` ([05 §7.1](./05-csharp-type-system-and-oop-guide.md#71-a-domain-model-that-cant-be-wrong)).

Use the heavier tactics only where the rules are complicated. A settings screen is CRUD, and that's fine.

**Clean Architecture** is one rule: dependencies point **inward**, and the business rules don't know the database or HTTP. It doesn't require four projects and an interface for every class ([06 §3.16](./06-aspnetcore-guide.md#316-organising-a-growing-api)).

## 8.3 At the edges ☆

- **API gateway:** one entrance for routing, TLS, authentication and rate limits (YARP in .NET). Keep business logic out, or it becomes the next monolith. Services still check authorization themselves.
- **BFF** (backend for frontend): one small backend per client type. For browser apps it also keeps tokens out of JavaScript.
- **Database per service:** others ask through the API or listen to events, and keep a local copy of what they need. "Just one join on their table" freezes their schema.
- **REST, gRPC or GraphQL:** REST for public APIs and as the default; gRPC between your own services; GraphQL when many different clients need different slices, if you're ready to limit query cost and solve N+1 on the server.
- **Strangler Fig:** replace an old system piece by piece ([03 §L.6](./03-feature-evolution-stage-by-stage.md#l6-the-strangler-fig-replace-a-running-system-piece-by-piece)).

---

# 9. Security: the missing pieces

## 9.1 OAuth 2.0 and OpenID Connect ★

- **OAuth 2.0** is about **access**: "this app may read my calendar". It produces an *access token* for an API.
- **OpenID Connect** adds **identity**: "this is Ada". It produces an *ID token* for the client application.

Using an access token as proof of login, or sending an ID token to an API, is a classic mistake.

**Authorization code flow with PKCE**, the one to use for users:

1. The app creates a random secret and sends its *hash* with the user to the login server.
2. The user logs in **there**. Your app never sees the password.
3. The browser comes back with a short-lived **code**.
4. The app exchanges code + original secret for tokens. A stolen code is useless without the secret.

For service-to-service calls, use **client credentials** (or managed identities, with no secret at all). The *implicit* and *password* flows are obsolete.

## 9.2 Access and refresh tokens ★

A JWT is valid until it expires; you can't easily take it back. So: **short access tokens** (5–15 minutes) plus a **refresh token** that the server knows and can revoke.

**Rotation:** each refresh returns a *new* refresh token and invalidates the old one. If an old one is used again, someone has a copy: revoke the whole family. Store refresh tokens **hashed**. In the browser, keep them in `HttpOnly`, `Secure`, `SameSite` cookies, not in `localStorage`, where any XSS can read them. Two tabs refreshing at the same moment look like theft. It's a race again, so allow a few seconds of grace.

A JWT is **signed, not encrypted**. Anyone who holds it can read it.

## 9.3 RBAC and its limits ★

**RBAC** answers "may a Manager approve refunds?". It can't answer "may *this* manager approve *this* refund, from their own branch, below €500?". That needs attributes (**ABAC**) or a resource-based policy ([06 §3.7](./06-aspnetcore-guide.md#37-authorization-policies)). If you see roles called `ManagerBerlinUnder500`, you've outgrown pure RBAC.

Check **permissions** in code (`orders.refund`) and map roles to them in one place. Then a new role is data, not a deployment.

## 9.4 Hashing, encryption, audit ★

| | Can be reversed? | For | In .NET |
|---|---|---|---|
| **Password hash** | No, and slow on purpose | Passwords | `PasswordHasher<T>` |
| Fast hash (SHA-256) | No | Integrity, long random tokens. **Never passwords** | `SHA256.HashData` |
| HMAC | No | "Really from the partner" (webhooks) | `HMACSHA256` |
| Encryption | Yes, with the key | Data you must read again | `AesGcm`, Data Protection |

- **In transit:** TLS, also inside your network. **At rest:** disk or database encryption protects against a stolen disk, not against SQL injection, because the database decrypts for whoever asks. For very sensitive columns, encrypt in the application and keep keys in a vault.
- **Encoding isn't encryption.** Base64 is a costume.
- The hard part is **keys**: where they live, who can read them, how you rotate them.

**Audit log:** who, did what, to which record, when, from where, old and new value. Write it *in the same transaction* as the change (an EF `SaveChangesInterceptor` fits well), make it append-only, and keep passwords and card numbers out. It's a different thing from application logs, which are for debugging, may be sampled, and get deleted.

---

# 10. Delivery and testing

## 10.1 CI/CD ★

**CI:** every push is built and tested. **Continuous delivery:** each good build *could* go live. **Continuous deployment:** it does.

```yaml
# .github/workflows/ci.yml
name: ci
on: { push: { branches: [main] }, pull_request: {} }
permissions: { contents: read }
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v4          # ⚠️ check the current major versions
      - uses: actions/setup-dotnet@v4
        with: { dotnet-version: 11.0.x }
      - run: dotnet restore -warnaserror     # NuGet audit findings fail the build here
      - run: dotnet list package --vulnerable --include-transitive
      - run: dotnet build --no-restore -c Release -warnaserror
      - run: dotnet test --no-build -c Release
```

`dotnet list package --vulnerable` only *reports*. What fails the build is `restore -warnaserror`, which turns NuGet's audit warnings (`NU1901`–`NU1904`) into errors.

**Build once, deploy many:** the image you tested is the image you ship. Only configuration differs. If you rebuild for production, you ship something nobody tested. Keep the pipeline under about ten minutes, or people will find ways around it.

## 10.2 Releasing safely ★

| Strategy | How | Going back | Mind |
|---|---|---|---|
| Rolling | Replace instance by instance | Minutes | Old and new run together |
| **Blue-green** | Two environments, switch the traffic | Seconds | The database is shared |
| **Canary** | 5 % of traffic, compare, increase | Seconds, few affected | Needs good metrics and enough traffic |
| **Feature flag** | The code is live but off | Instant, no deployment | Old flags are debt: give them an owner and an end date |

In all of them two versions share one database, so migrations must be **expand/contract** ([06 §2.13](./06-aspnetcore-guide.md#213-relationships-and-migrations)). Code rolls back; data usually doesn't.

Flags separate **deploying** (technical) from **releasing** (business). In .NET, `Microsoft.FeatureManagement` covers most needs. Test both states.

## 10.3 Tests for distributed systems ☆

- **Testcontainers:** real SQL Server, RabbitMQ or Redis in Docker for each test run. The in-memory EF provider has no transactions, no unique constraints and no locks, so it can't fail in any of the ways this guide is about.
- **Contract tests** (Pact, or a shared schema check in CI): the consumer writes down what it needs, and the producer's build fails if it breaks that. They replace most of the slow tests that need every service running.
- **Concurrency tests:** start 20 tasks at once and check the *invariant* ("orders ≤ stock"), not the sequence. The lab is full of them.
- **Fault tests:** a stub that does the work and *then* times out; a message delivered twice; a dependency that hangs.
- **Load tests** (k6, NBomber): realistic data volume, rising load, and look at **p95/p99**. An average of 100 ms can hide one user in a hundred waiting 5 s, and a page that makes 20 calls will meet that 1 % often: 1 − 0.99²⁰ ≈ 18 % of page views. Don't run other heavy work on the machine that measures.

---

# 11. Practice

Answer before you open the solution.

## 11.1 Predict

**1.** Two requests run this at the same time, balance 100, amount 80, Read Committed. What can happen?

```csharp
await using var tx = await db.Database.BeginTransactionAsync();
var a = await db.Accounts.AsNoTracking().SingleAsync(x => x.Id == 1);
if (a.Balance < 80) return;
await db.Accounts.Where(x => x.Id == 1).ExecuteUpdateAsync(s => s.SetProperty(x => x.Balance, x => x.Balance - 80));
await tx.CommitAsync();
```

<details><summary>Answer</summary>

Balance **−60**. The update itself is atomic, but the *check* used an older read, and the transaction doesn't help. Move the check into the `Where` (`x.Balance >= 80`) and look at the row count. Add `CHECK (Balance >= 0)`.
</details>

**2.** The outbox dispatcher marks the row *before* publishing. What changes?

<details><summary>Answer</summary>

It becomes at-most-once. A crash between the two loses the message, silently. Duplicates are visible and can be handled; losses are neither. Publish first, mark second, and use an inbox.
</details>

**3.** An index exists on `(Status, CreatedAt)`. Does it help `WHERE CreatedAt > '2026-12-01'`?

<details><summary>Answer</summary>

Not with a direct seek, because `Status` comes first and isn't in the condition. The database may scan this index (smaller than the table) or do better if there are very few status values. For this query, lead with `CreatedAt`.
</details>

## 11.2 Debug

**4.** After a deployment the queue grows, consumers show 100 % CPU, and the log repeats one exception for one message id.

<details><summary>Answer</summary>

A poison message with `requeue: true`. Now: move that message to the DLQ. Then: limited retries with delay, a DLQ with an alert. Also ask what the deployment changed: probably a contract (§4.6).
</details>

**5.** Payment was down for two minutes. It's healthy again, yet your site stays slow for twenty.

<details><summary>Answer</summary>

A retry storm: clients, gateway and service all retry, without jitter, and the backlog keeps the recovering service overloaded. Retry in one layer, add jitter and a breaker, shed load, and drop work whose caller has gone.
</details>

**6.** Customers report "I changed my address and it changed back". No errors. It started when read replicas were added.

<details><summary>Answer</summary>

The edit form was loaded from a lagging replica, and saving it wrote the old address back. Read what you're about to edit from the primary, and use a concurrency token, so that a stale save becomes a 409.
</details>

## 11.3 Design

**7.** A concert: 10,000 seats, 200,000 people at 10:00. Sketch it.

<details><summary>One good answer</summary>

Let people in at a controlled rate with a waiting room: load shedding with manners. Seats are rows; reserve with a conditional update (`WHERE SeatId = @s AND (Status = 'Free' OR ReservedUntil < now)`) and an expiry of a few minutes. Show the seat map from a cache that's a second old, but never *decide* from it. Payment with a key derived from the reservation. If payment arrives after the expiry, refund automatically. Scale up *before* 10:00. A reconciliation job compares payments with sold seats.
</details>

**8.** A colleague proposes splitting a three-person team's shop into six microservices "for scalability". What do you ask?

<details><summary>One good answer</summary>

What is slow today, and what did the measurement say? Which parts need to scale differently? Who is on call for six services? How will order + stock stay consistent, which is one transaction today? Then offer a modular monolith with several instances: it scales too, and keeps the option open.
</details>

## 11.4 Interview questions, short answers

| Question | The core of a good answer |
|---|---|
| Optimistic vs pessimistic? | Detect vs prevent; depends on contention and on user think time |
| How do you prevent double orders? | Client key + unique constraint in the same transaction as the effect |
| Is exactly-once possible? | Not as delivery; as an *effect*, with idempotency |
| Saga vs 2PC? | Compensation and visible intermediate states vs locks and blocking |
| Why an outbox? | Database and broker can't share a transaction |
| Explain CAP | *During a partition*: refuse or risk stale data, per operation |
| Replication vs sharding? | Same data for reads vs different data for writes |
| Retry vs circuit breaker? | For brief faults vs for lasting ones; used together |
| What causes a deadlock? | Locks taken in different orders; same order, short transactions, retry 1205 |
| Snapshot vs serializable? | Snapshot allows write skew |

---

# 12. Capstone and roadmap

**Build one shop**, and add a problem each week. For every step write the *failing* test first; seeing 20 orders for 5 laptops teaches more than reading about it.

| Week | Build | Proof that it works |
|---|---|---|
| 1 | Orders + stock in one API, SQL Server | 20 parallel buyers, 5 laptops, 5 orders |
| 2 | Idempotency key, payment stub that times out *after* charging | 10 equal requests, 1 order, 1 charge |
| 3 | Indexes for "my orders" with 1 million rows | Logical reads before and after |
| 4 | Outbox + dispatcher + inbox, still one process | Kill it between publish and mark: one shipment |
| 5 | RabbitMQ, retries, DLQ | A poison message lands in the DLQ, others flow |
| 6 | Saga: reserve, pay, confirm or release, expiry | Fail each step in turn: stock is always right |
| 7 | Tracing through the queue, breaker, degradation | One trace shows the whole order; stop Payment, browsing works |
| 8 | Two instances, `HybridCache` + Redis, load test | p95 with one and two instances. What's the bottleneck? |
| 9 | CI, container, canary or flag | A bad version is stopped or switched off in a minute |

**Reading order in this guide:** §1 and §2 now. §3 with your next slow query. §5.2, §5.3 and §6 before you touch a second service. §4 and §5.4 with your first broker. §7 and §8 when you're asked for a design. Event sourcing, consensus and sharding: know them, and hope you don't need them.

**Further reading:** *Designing Data-Intensive Applications* (Kleppmann), the best book on §1, §5 and §7. *Release It!* (Nygard) for §6. *Use The Index, Luke!* (free online) for §3. microservices.io for the pattern catalogue.

---

# 13. Cheat sheet

| Symptom or need | Reach for | Not |
|---|---|---|
| Overselling | Conditional `UPDATE`, check the row count | `if (stock > 0)` |
| Two people edit one record | Version token, 409 | Last write wins |
| Double click, retry | Unique constraint on a client key | Debounce alone |
| Error 1205 | Same lock order, short transactions, retry | A longer timeout |
| Save **and** publish | Outbox | Two `await`s in a row |
| Message arrives twice | Inbox, state guards | "The broker says exactly once" |
| Order + stock + payment | Saga with compensation | One big transaction over HTTP |
| Dependency is slow | Timeout, breaker, bulkhead | More retries |
| Dependency is down | Agreed degradation | An error page |
| Slow query | Plan, then index | A cache first |
| Too many reads | Cache, replica | Sharding |
| "Only one instance may…" | Constraint; a lease for efficiency | `lock` or a `static` |
| Risky release | Flag or canary, expand/contract | Friday evening |
| "Do our systems agree?" | Reconciliation job | Hope |

**Six rules to keep:**

1. A check and an action that aren't one step will be separated by someone.
2. A timeout means "I don't know".
3. Every message arrives at least once. Plan for "at least".
4. If two systems must agree, write to one and let the other follow.
5. The guarantee belongs in the database; everything before it is politeness.
6. The simplest design that survives the four questions wins.
