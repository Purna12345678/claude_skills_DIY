# Scenario-Based Practice Book: ASP.NET Core and EF Core

A self-test workbook of 96 scenario problems in 8 topics on ASP.NET Core, EF Core and PostgreSQL (Npgsql), from beginner to expert. Each scenario gives a realistic situation (often with code), a set of tasks, collapsible hints, and a collapsible full solution with the reasoning, wrong alternatives, trade-offs, common mistakes and a follow-up twist.

This is a general learning document. It is independent of any codebase.

## How to use this book

1. Pick a topic (see the table of contents) or work through scenarios by level (see the level index).
2. Read the **Situation** and attempt the **Your task** questions on paper or in an editor before opening anything. Write your decision and its justification.
3. Open the **Hints** only if stuck. Open **Solution and explanation** to compare, then read why the alternatives fail.
4. Try the **Follow-up twist** without looking, then check it.
5. At the end of each topic, fill in the self-assessment table and revisit the scenarios you could not do blind.

**Reading the levels**

| Level | Meaning | Count |
|---|---|---|
| Beginner | One concept, direct application | 24 |
| Intermediate | Two or three concepts, a real decision | 24 |
| Advanced | Several interacting concepts, subtle failure modes | 24 |
| Expert | Open trade-offs, scale, or incident-style reasoning | 24 |

**Notes on accuracy**

- Code was built and run with `dotnet` and curl in throwaway projects, and EF Core scenarios ran against a throwaway PostgreSQL 18 cluster; each topic notes the versions used and shows real generated SQL or errors where they teach. Timings are approximate and machine-dependent.
- Where a statement comes from documentation rather than a reproduced run, the text says so.
- Library versions move quickly; if a result differs on your machine, check the versions noted in the topic first.

## Table of contents

- [Topic 1: C# language and async pitfalls](#topic-1-c-language-and-async-pitfalls) (12 scenarios)
- [Topic 2: ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration](#topic-2-aspnet-core-pipeline-middleware-dependency-injection-lifetimes-and-configuration) (12 scenarios)
- [Topic 3: API design in controllers and minimal APIs](#topic-3-api-design-in-controllers-and-minimal-apis) (12 scenarios)
- [Topic 4: Authentication, Authorization and API Security](#topic-4-authentication-authorization-and-api-security) (12 scenarios)
- [Topic 5: EF Core queries and performance](#topic-5-ef-core-queries-and-performance) (12 scenarios)
- [Topic 6: EF Core modelling and data integrity](#topic-6-ef-core-modelling-and-data-integrity) (12 scenarios)
- [Topic 7: Architecture and error handling](#topic-7-architecture-and-error-handling) (12 scenarios)
- [Topic 8: Testing and operations](#topic-8-testing-and-operations) (12 scenarios)

## Scenario index by level

### Beginner

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.1](#scenario-11-the-order-that-saved-but-did-not) | The order that "saved" but did not | 1. C# language and async pitfalls |
| [Scenario 1.2](#scenario-12-when-does-the-price-filter-run) | When does the price filter run? | 1. C# language and async pitfalls |
| [Scenario 1.3](#scenario-13-three-buttons-that-all-print-3) | Three buttons that all print 3 | 1. C# language and async pitfalls |
| [Scenario 2.1](#scenario-21-which-line-prints-first) | Which line prints first? | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.2](#scenario-22-the-header-that-arrives-too-late) | The header that arrives too late | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.3](#scenario-23-three-lifetimes-six-services) | Three lifetimes, six services | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 3.1](#scenario-31-the-customer-endpoint-that-returns-everything) | The customer endpoint that returns everything | 3. API design in controllers and minimal APIs |
| [Scenario 3.2](#scenario-32-which-status-code) | Which status code? | 3. API design in controllers and minimal APIs |
| [Scenario 3.3](#scenario-33-predict-the-validation-response) | Predict the validation response | 3. API design in controllers and minimal APIs |
| [Scenario 4.1](#scenario-41-which-status-code-401-or-403) | Which status code: 401 or 403? | 4. Authentication, Authorization and API Security |
| [Scenario 4.2](#scenario-42-the-secure-login-that-hashes-with-sha-256) | The "secure" login that hashes with SHA-256 | 4. Authentication, Authorization and API Security |
| [Scenario 4.3](#scenario-43-the-signing-key-in-the-repository) | The signing key in the repository | 4. Authentication, Authorization and API Security |
| [Scenario 5.1](#scenario-51-the-author-list-that-sends-21-queries) | The author list that sends 21 queries | 5. EF Core queries and performance |
| [Scenario 5.2](#scenario-52-why-is-the-collection-suddenly-full) | Why is the collection suddenly full? | 5. EF Core queries and performance |
| [Scenario 5.3](#scenario-53-include-or-select-for-the-catalogue-page) | Include or Select for the catalogue page? | 5. EF Core queries and performance |
| [Scenario 6.1](#scenario-61-the-bookstore-table-that-stores-everything-as-text) | The bookstore table that stores everything as text | 6. EF Core modelling and data integrity |
| [Scenario 6.2](#scenario-62-delete-the-author-delete-the-publisher) | Delete the author, delete the publisher | 6. EF Core modelling and data integrity |
| [Scenario 6.3](#scenario-63-reordering-an-enum-silently-rewrites-history) | Reordering an enum silently rewrites history | 6. EF Core modelling and data integrity |
| [Scenario 7.1](#scenario-71-who-is-allowed-to-know-about-whom) | Who is allowed to know about whom? | 7. Architecture and error handling |
| [Scenario 7.2](#scenario-72-the-controller-that-catches-everything) | The controller that catches everything | 7. Architecture and error handling |
| [Scenario 7.3](#scenario-73-returning-the-entity-straight-from-the-endpoint) | Returning the entity straight from the endpoint | 7. Architecture and error handling |
| [Scenario 8.1](#scenario-81-the-mock-that-returns-nothing) | The mock that returns nothing | 8. Testing and operations |
| [Scenario 8.2](#scenario-82-the-test-that-cannot-fail) | The test that cannot fail | 8. Testing and operations |
| [Scenario 8.3](#scenario-83-which-log-lines-survive) | Which log lines survive? | 8. Testing and operations |

### Intermediate

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.4](#scenario-14-the-price-lookup-that-hangs-forever) | The price lookup that hangs forever | 1. C# language and async pitfalls |
| [Scenario 1.5](#scenario-15-the-receipt-mailer-that-kills-the-process) | The receipt mailer that kills the process | 1. C# language and async pitfalls |
| [Scenario 1.6](#scenario-16-task-or-valuetask-for-a-cached-title-lookup) | Task or ValueTask for a cached title lookup | 1. C# language and async pitfalls |
| [Scenario 2.4](#scenario-24-works-first-breaks-under-load) | Works first, breaks under load | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.5](#scenario-25-the-setting-that-did-not-change) | The setting that did not change | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.6](#scenario-26-the-notifier-that-never-lets-the-app-start) | The notifier that never lets the app start | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 3.4](#scenario-34-the-registration-form-that-makes-admins) | The registration form that makes admins | 3. API design in controllers and minimal APIs |
| [Scenario 3.5](#scenario-35-paging-two-million-orders) | Paging two million orders | 3. API design in controllers and minimal APIs |
| [Scenario 3.6](#scenario-36-sorting-and-filtering-from-the-query-string) | Sorting and filtering from the query string | 3. API design in controllers and minimal APIs |
| [Scenario 4.4](#scenario-44-reading-other-peoples-orders) | Reading other people's orders | 4. Authentication, Authorization and API Security |
| [Scenario 4.5](#scenario-45-the-user-who-made-themselves-admin) | The user who made themselves admin | 4. Authentication, Authorization and API Security |
| [Scenario 4.6](#scenario-46-roles-that-exist-in-the-token-but-not-in-the-app) | Roles that exist in the token but not in the app | 4. Authentication, Authorization and API Security |
| [Scenario 5.4](#scenario-54-the-helper-method-that-cannot-be-translated) | The helper method that cannot be translated | 5. EF Core queries and performance |
| [Scenario 5.5](#scenario-55-page-3-shows-books-we-already-saw) | Page 3 shows books we already saw | 5. EF Core queries and performance |
| [Scenario 5.6](#scenario-56-predict-the-tracking-behaviour) | Predict the tracking behaviour | 5. EF Core queries and performance |
| [Scenario 6.4](#scenario-64-the-customer-who-cannot-re-register) | The customer who cannot re-register | 6. EF Core modelling and data integrity |
| [Scenario 6.5](#scenario-65-two-clerks-sell-the-last-copies) | Two clerks sell the last copies | 6. EF Core modelling and data integrity |
| [Scenario 6.6](#scenario-66-the-rename-that-deletes-a-column) | The rename that deletes a column | 6. EF Core modelling and data integrity |
| [Scenario 7.4](#scenario-74-exception-or-result) | Exception or Result? | 7. Architecture and error handling |
| [Scenario 7.5](#scenario-75-what-does-the-client-actually-receive) | What does the client actually receive? | 7. Architecture and error handling |
| [Scenario 7.6](#scenario-76-three-services-one-rule) | Three services, one rule | 7. Architecture and error handling |
| [Scenario 8.4](#scenario-84-flaky-integration-tests-on-a-shared-database) | Flaky integration tests on a shared database | 8. Testing and operations |
| [Scenario 8.5](#scenario-85-the-database-blip-that-restarted-every-instance) | The database blip that restarted every instance | 8. Testing and operations |
| [Scenario 8.6](#scenario-86-who-wins-file-environment-variable-or-command-line) | Who wins: file, environment variable or command line? | 8. Testing and operations |

### Advanced

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.7](#scenario-17-the-search-that-keeps-running-after-the-user-left) | The search that keeps running after the user left | 1. C# language and async pitfalls |
| [Scenario 1.8](#scenario-18-taming-null-warnings-in-a-customer-model) | Taming null warnings in a customer model | 1. C# language and async pitfalls |
| [Scenario 1.9](#scenario-19-record-class-or-struct-for-invoices-and-money) | Record, class or struct for invoices and money | 1. C# language and async pitfalls |
| [Scenario 2.7](#scenario-27-twelve-filters-on-one-action) | Twelve filters on one action | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.8](#scenario-28-one-place-for-every-error) | One place for every error | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.9](#scenario-29-invoices-that-silently-never-appear) | Invoices that silently never appear | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 3.7](#scenario-37-every-failure-looks-like-a-500) | Every failure looks like a 500 | 3. API design in controllers and minimal APIs |
| [Scenario 3.8](#scenario-38-the-customer-who-was-charged-twice) | The customer who was charged twice | 3. API design in controllers and minimal APIs |
| [Scenario 3.9](#scenario-39-what-does-accept-applicationxml-return) | What does Accept: application/xml return? | 3. API design in controllers and minimal APIs |
| [Scenario 4.7](#scenario-47-editors-may-only-edit-their-own-documents) | Editors may only edit their own documents | 4. Authentication, Authorization and API Security |
| [Scenario 4.8](#scenario-48-expired-tokens-that-still-work) | Expired tokens that still work | 4. Authentication, Authorization and API Security |
| [Scenario 4.9](#scenario-49-designing-refresh-tokens-that-survive-theft) | Designing refresh tokens that survive theft | 4. Authentication, Authorization and API Security |
| [Scenario 5.7](#scenario-57-the-report-endpoint-that-returns-50000-rows-for-6220-entities) | The report endpoint that returns 50,000 rows for 6,220 entities | 5. EF Core queries and performance |
| [Scenario 5.8](#scenario-58-the-search-box-that-returns-every-row) | The search box that returns every row | 5. EF Core queries and performance |
| [Scenario 5.9](#scenario-59-predict-the-number-of-queries) | Predict the number of queries | 5. EF Core queries and performance |
| [Scenario 6.7](#scenario-67-an-order-without-stock) | An order without stock | 6. EF Core modelling and data integrity |
| [Scenario 6.8](#scenario-68-raise-10000-prices) | Raise 10,000 prices | 6. EF Core modelling and data integrity |
| [Scenario 6.9](#scenario-69-tags-that-refuse-to-save) | Tags that refuse to save | 6. EF Core modelling and data integrity |
| [Scenario 7.7](#scenario-77-the-repositories-that-each-commit) | The repositories that each commit | 7. Architecture and error handling |
| [Scenario 7.8](#scenario-78-keep-the-generic-repository) | Keep the generic repository? | 7. Architecture and error handling |
| [Scenario 7.9](#scenario-79-seven-500s-on-registration-day) | Seven 500s on registration day | 7. Architecture and error handling |
| [Scenario 8.7](#scenario-87-logs-you-cannot-search) | Logs you cannot search | 8. Testing and operations |
| [Scenario 8.8](#scenario-88-testing-code-that-depends-on-the-clock) | Testing code that depends on the clock | 8. Testing and operations |
| [Scenario 8.9](#scenario-89-green-tests-red-production) | Green tests, red production | 8. Testing and operations |

### Expert

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.10](#scenario-110-connections-that-never-come-back) | Connections that never come back | 1. C# language and async pitfalls |
| [Scenario 1.11](#scenario-111-latency-climbs-while-the-cpu-sleeps) | Latency climbs while the CPU sleeps | 1. C# language and async pitfalls |
| [Scenario 1.12](#scenario-112-fetching-8000-covers-without-hammering-the-api) | Fetching 8,000 covers without hammering the API | 1. C# language and async pitfalls |
| [Scenario 2.10](#scenario-210-fine-in-staging-failing-at-0300-in-production) | Fine in staging, failing at 03:00 in production | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.11](#scenario-211-memory-climbs-although-everything-is-disposed) | Memory climbs although everything is disposed | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 2.12](#scenario-212-the-tenant-that-was-always-none) | The tenant that was always "none" | 2. ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration |
| [Scenario 3.10](#scenario-310-renaming-a-field-that-40-apps-depend-on) | Renaming a field that 40 apps depend on | 3. API design in controllers and minimal APIs |
| [Scenario 3.11](#scenario-311-two-clerks-one-price) | Two clerks, one price | 3. API design in controllers and minimal APIs |
| [Scenario 3.12](#scenario-312-moving-to-minimal-apis-and-losing-validation) | Moving to minimal APIs and losing validation | 3. API design in controllers and minimal APIs |
| [Scenario 4.10](#scenario-410-cors-error-in-the-browser-401-in-the-logs) | "CORS error" in the browser, 401 in the logs | 4. Authentication, Authorization and API Security |
| [Scenario 4.11](#scenario-411-throttling-logins-behind-a-reverse-proxy) | Throttling logins behind a reverse proxy | 4. Authentication, Authorization and API Security |
| [Scenario 4.12](#scenario-412-one-token-many-services) | One token, many services | 4. Authentication, Authorization and API Security |
| [Scenario 5.10](#scenario-510-the-daily-invoice-screen-that-scans-half-a-million-rows) | The daily invoice screen that scans half a million rows | 5. EF Core queries and performance |
| [Scenario 5.11](#scenario-511-should-we-compile-this-query) | Should we compile this query? | 5. EF Core queries and performance |
| [Scenario 5.12](#scenario-512-one-paging-helper-for-every-list-endpoint) | One paging helper for every list endpoint | 5. EF Core queries and performance |
| [Scenario 6.10](#scenario-610-soft-delete-you-cannot-forget) | Soft delete you cannot forget | 6. EF Core modelling and data integrity |
| [Scenario 6.11](#scenario-611-twenty-requests-one-new-tag) | Twenty requests, one new tag | 6. EF Core modelling and data integrity |
| [Scenario 6.12](#scenario-612-turning-a-text-column-into-an-integer) | Turning a text column into an integer | 6. EF Core modelling and data integrity |
| [Scenario 7.10](#scenario-710-throw-ex-throw-or-wrap) | throw ex, throw, or wrap? | 7. Architecture and error handling |
| [Scenario 7.11](#scenario-711-the-failed-refund-that-still-committed) | The failed refund that still committed | 7. Architecture and error handling |
| [Scenario 7.12](#scenario-712-layering-that-survives-a-busy-friday) | Layering that survives a busy Friday | 7. Architecture and error handling |
| [Scenario 8.10](#scenario-810-timeouts-after-two-minutes-of-uptime) | Timeouts after two minutes of uptime | 8. Testing and operations |
| [Scenario 8.11](#scenario-811-crash-loop-during-rollout) | Crash loop during rollout | 8. Testing and operations |
| [Scenario 8.12](#scenario-812-the-endpoint-that-got-slower-with-data) | The endpoint that got slower with data | 8. Testing and operations |

## Skills map: which topic fixes which weakness

| If you struggle with | Start with topic |
|---|---|
| async/await, cancellation, LINQ and C# pitfalls | 1 |
| Middleware order, DI lifetimes, configuration | 2 |
| DTOs, validation, ProblemDetails, paging | 3 |
| JWT, roles, policies, ownership checks | 4 |
| N+1, tracking, projection, generated SQL | 5 |
| Modelling, migrations, concurrency, transactions | 6 |
| Layering, repositories, error handling | 7 |
| Unit and integration tests, logging, health checks | 8 |

---

## Topic 1: C# language and async pitfalls

> **What this topic trains:** reading and fixing the C# behaviours that bite in backend code: unawaited tasks, sync-over-async, `async void`, cancellation, deferred LINQ, closures, disposal, nullability and records. Every scenario is a bug, a prediction, a design choice or an incident you must diagnose from a symptom.

*Verified with .NET SDK 11.0.100 building `net10.0`, run on the .NET 10.0.15 runtime (C# 14), console projects. Every output block below is real observed output; timings and byte counts were measured on a dev laptop and are approximate.*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Explain why an unawaited `Task` loses its exception and returns control early, and fix it with `await` or `Task.WhenAll`.
- [ ] Predict when a LINQ query actually runs, and when to materialise it with `ToList()`.
- [ ] Predict what a closure captures in `for`, `foreach` and `Task.Run`.
- [ ] Recognise the classic `.Result` / `.Wait()` deadlock and explain when it can and cannot happen.
- [ ] Explain why `async void` can crash a process and where it is legitimately used.
- [ ] Choose between `Task<T>` and `ValueTask<T>` with a defensible reason and know the `ValueTask` usage rules.
- [ ] Propagate `CancellationToken` end to end, combine tokens with a timeout, and tell timeout from client abort.
- [ ] Use nullable reference types so that warnings guide the design instead of being silenced with `!`.
- [ ] Use records correctly (value equality, `with`, shallow copies, mutable members) and dispose correctly with `using`, `await using` and lazy sequences, and diagnose a resource leak from its symptom.
- [ ] Diagnose thread-pool starvation caused by blocking calls and bound the concurrency of async work.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 1.1 | The order that "saved" but did not | Beginner | unawaited Task, lost exception, Task.WhenAll |
| 1.2 | When does the price filter run? | Beginner | LINQ deferred execution, ToList, multiple enumeration |
| 1.3 | Three buttons that all print 3 | Beginner | closures, loop variable capture, Task.Run |
| 1.4 | The price lookup that hangs forever | Intermediate | .Result deadlock, SynchronizationContext, ConfigureAwait |
| 1.5 | The receipt mailer that kills the process | Intermediate | async void, unhandled exception, incident diagnosis |
| 1.6 | Task or ValueTask for a cached title lookup | Intermediate | Task vs ValueTask, allocations, usage rules |
| 1.7 | The search that keeps running after the user left | Advanced | CancellationToken, linked tokens, timeout vs abort |
| 1.8 | Taming null warnings in a customer model | Advanced | nullable reference types, required, null-forgiving operator |
| 1.9 | Record, class or struct for invoices and money | Advanced | records, value equality, with expression, mutable members |
| 1.10 | Connections that never come back | Expert | IDisposable, IAsyncDisposable, lazy sequences, pool exhaustion |
| 1.11 | Latency climbs while the CPU sleeps | Expert | thread-pool starvation, sync-over-async, load symptoms |
| 1.12 | Fetching 8,000 covers without hammering the API | Expert | Parallel.ForEach with async lambda, SemaphoreSlim, bounded concurrency |

---

### Scenario 1.1: The order that "saved" but did not

**Level:** Beginner
**Concepts:** unawaited Task, lost exception, Task.WhenAll
**Time to attempt:** 5-10 min

**Situation**
You maintain the checkout of an online bookstore. A customer submits a basket of two orders from a shared account; the handler saves both and returns `200 OK`. Support reports about 1 in 300 checkouts return success but the order is missing in the database, and the logs show no error at all. You find this code:

```csharp
static async Task SaveOrderAsync(int id)
{
    await Task.Delay(50);                       // stands in for a database write
    if (id == 2) throw new InvalidOperationException("order 2 rejected");
    Console.WriteLine($"saved {id}");
}

// handler body
SaveOrderAsync(1);
SaveOrderAsync(2);
Console.WriteLine("handler returns 200");
await Task.Delay(200);                          // the process stays alive for other work
Console.WriteLine("done");
```

**Your task**
1. Predict the console output, in order, and say where the exception of order 2 ends up.
2. Explain why the compiler did not stop you, and what the customer sees.
3. DECIDE how to fix it so both saves must succeed before `200` is returned, and justify your choice.

<details>
<summary>Hints (try first without opening)</summary>

- A `Task`-returning method runs synchronously until its first `await` that does not complete immediately, then hands back a `Task` and returns.
- An exception inside an async method is stored in the returned `Task`. Who looks at that `Task` here?
- Look for the compiler warning CS4014.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `SaveOrderAsync(1)` starts, reaches `await Task.Delay(50)`, and returns an incomplete `Task` to the caller, who ignores it. The same happens for order 2. The handler line `handler returns 200` runs immediately, before either save has finished. About 50 ms later the continuations run on the thread pool; order 1 prints, order 2 throws. The exception is captured inside the discarded `Task` object, so nobody observes it. It is silent (unobserved task exceptions no longer crash the process by default in modern .NET).

**Answer:** observed output of the buggy code:

```
handler returns 200
saved 1
done
```

There is no trace of order 2. The customer got `200` while order 2 was rejected. The compiler only emitted warning CS4014 ("Because this call is not awaited..."), which is easy to miss or suppress. Fix: await both and let failures surface.

```csharp
try { await Task.WhenAll(SaveOrderAsync(1), SaveOrderAsync(2)); }
catch (Exception e) { Console.WriteLine("caught: " + e.Message); }
```

Observed:

```
saved 1
caught: order 2 rejected
```

`Task.WhenAll` starts both saves concurrently (about 50 ms total instead of 100 ms) and `await` rethrows the first exception. If you need every exception, keep the `Task` returned by `WhenAll` and read its `Exception.InnerExceptions`.

**Why the alternatives fail:**
- `await SaveOrderAsync(1); await SaveOrderAsync(2);` is correct but sequential; if the two writes are independent you pay the latencies added up, and if order 1 succeeds and order 2 fails you have a half-saved basket either way (see trade-offs).
- Wrapping the unawaited calls in `try/catch` does nothing: the call returns before the exception exists.
- Calling `.Wait()` fixes visibility but blocks a thread (see Scenario 1.4 and 1.11).

**Trade-offs:** `WhenAll` runs the saves concurrently, so a failure of order 2 does not cancel order 1; order 1 may be saved while the request fails. If the basket must be atomic, both writes belong in one database transaction, not two independent tasks.

**Common mistakes:**
- Treating CS4014 as noise, or silencing it with `_ = Task...` without handling the failure.
- Believing `try/catch` around a call protects against what happens after its first `await`.
- Assuming "no error in the log" means "no error".

**Follow-up twist:** the audit log write is deliberately "best effort"; you really do not want to wait for it. What is the minimum you must do? Still handle its failure: start it, but attach a continuation or wrap it in a method that catches and logs everything (and make sure it does not use the request's disposed services). Fire-and-forget is acceptable only when its errors are handled inside it.

</details>

---

### Scenario 1.2: When does the price filter run?

**Level:** Beginner
**Concepts:** LINQ deferred execution, ToList, multiple enumeration
**Time to attempt:** 5-10 min

**Situation**
A junior colleague wrote a quick check for a bookstore price list and asks you to predict what it prints before they run it. The predicate has a side effect (a counter) so you can see exactly when it runs.

```csharp
var calls = 0;
var books = new[] { 5, 12, 20, 8 };
var expensive = books.Where(p => { calls++; return p > 7; });
Console.WriteLine($"calls after Where: {calls}");
Console.WriteLine($"Count: {expensive.Count()}, calls: {calls}");
var first = expensive.First();
Console.WriteLine($"First: {first}, calls: {calls}");

var list = new List<int> { 1, 2, 3 };
var big = list.Where(x => x > 1);
list.Add(10);
Console.WriteLine(string.Join(",", big));
var snap = list.Where(x => x > 1).ToList();
list.Add(20);
Console.WriteLine(string.Join(",", snap));
```

**Your task**
1. Predict all five output lines, including the value of `calls` each time.
2. Explain why `calls` is not 4 after the `First()` line.
3. DECIDE when you would add `.ToList()` to such a query and when you would not; justify.

<details>
<summary>Hints (try first without opening)</summary>

- `Where` returns an object that remembers the source and the predicate; it does not run anything yet.
- Every terminal operation (`Count`, `First`, `foreach`, `ToList`) starts a fresh enumeration.
- `First()` stops as soon as it finds a match.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `Where` is lazy. Creating the query costs nothing and runs nothing (`calls` = 0). `Count()` walks all 4 elements, calling the predicate 4 times. `First()` enumerates again from the start: element 5 fails (call 5), element 12 passes (call 6) and enumeration stops, so the counter ends at 6, not 8. For the second part, the query `big` is evaluated when `string.Join` enumerates it, after `Add(10)`, so it sees `10`. `snap` was materialised before `Add(20)`, so it does not.

**Answer:** observed output:

```
calls after Where: 0
Count: 3, calls: 4
First: 12, calls: 6
2,3,10
2,3,10
```

Use `ToList()` (or `ToArray()`) when you (a) enumerate the result more than once, (b) need a snapshot that later changes to the source must not affect, (c) must evaluate inside a scope that will end (a `using` block, a database context, a lock), or (d) want exceptions from the query to appear at a known place. Do not add it when the result is consumed once, immediately and fully, or when you want `First`/`Any`/`Take` to stop early without paying for a full copy.

**Why the alternatives fail:**
- "calls is 4 after Where, because the predicate runs when you write it": that confuses building a query with running it.
- "First() re-uses the Count() result": there is no cache; each enumeration repeats the work.
- "Always `ToList()` everything": it allocates, defeats early exit, and for database queries pulls rows you did not need.

**Trade-offs:** materialising costs memory (a list of all matches) and the up-front time; staying lazy risks repeated expensive work, surprising "live" views, and errors surfacing far from the query definition.

**Common mistakes:**
- Enumerating the same lazy query twice (for `Any()` then `foreach`) when the source is a database query: two round trips.
- Modifying the source collection while enumerating a query over it (the next `MoveNext` throws `InvalidOperationException: Collection was modified; enumeration operation may not execute.`).
- Putting side effects (counters, logging) inside `Where`/`Select`.

**Follow-up twist:** `var q = db.Books.Where(b => b.Price > 7); if (q.Any()) { foreach (var b in q) ... }` against EF Core: how many queries run? Two. Each terminal operation sends its own SQL; materialise once with `ToListAsync()` (or just use the list's `Count`).

</details>

---

### Scenario 1.3: Three buttons that all print 3

**Level:** Beginner
**Concepts:** closures, loop variable capture, Task.Run
**Time to attempt:** 5-10 min

**Situation**
A ticketing import job starts one background task per venue. A new developer wrote the loop below and sees that every task works on the same venue index, and it is the wrong one. Before the fix, they asked you to predict exactly what each variant prints.

```csharp
var actions = new List<Action>();
for (var i = 0; i < 3; i++) actions.Add(() => Console.Write($"for:{i} "));
foreach (var a in actions) a();

actions.Clear();
foreach (var i in new[] { 0, 1, 2 }) actions.Add(() => Console.Write($"foreach:{i} "));
foreach (var a in actions) a();

var ts = new List<Task<int>>();
for (var i = 0; i < 3; i++) ts.Add(Task.Run(() => { Thread.Sleep(30); return i; }));
Console.WriteLine("bad: " + string.Join(",", ts.Select(t => t.Result)));
```

**Your task**
1. Predict the three output lines.
2. Explain the difference between the `for` and the `foreach` result.
3. Give two different fixes for the `Task.Run` loop and DECIDE which you prefer.

<details>
<summary>Hints (try first without opening)</summary>

- A lambda captures the variable, not the value it had when the lambda was created.
- Where is `i` declared in a `for` header? How many `i` variables exist? And in `foreach`?
- The task body sleeps 30 ms before reading `i`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** in a `for` loop there is one `i` for the whole loop; all three lambdas capture that same variable, which ends at 3 when the loop exits. Since C# 5 a `foreach` iteration variable is a fresh variable per iteration, so each lambda has its own. In the task loop the body reads `i` 30 ms later, after the loop finished, so it sees 3 (the first time through it may even see a mid-loop value, so the result is racy, not just wrong).

**Answer:** observed output:

```
for:3 for:3 for:3 
foreach:0 foreach:1 foreach:2 
bad: 3,3,3
```

Fix A, copy into a loop-local variable:

```csharp
for (var i = 0; i < 3; i++) { var copy = i; ts.Add(Task.Run(() => { Thread.Sleep(30); return copy; })); }
```

Fix B, iterate with `foreach (var venue in Enumerable.Range(0, 3))` or `Select`, which gives each task its own variable. Observed result of fix A: `good: 0,1,2`. Prefer B (or a `Select` projection): the correct behaviour comes from the shape of the code, not from a defensive copy someone may later delete.

**Why the alternatives fail:**
- `Thread.Sleep` or `await Task.Delay` before starting the next task "to let it read i": timing-based, still racy.
- Making `i` a field or static: still one shared variable.
- Passing nothing and hoping the compiler copies: it does not; it captures by reference (via a compiler-generated closure object).

**Trade-offs:** a copy variable costs one extra allocation of a closure object per iteration (negligible here). `foreach`/`Select` are clearer but allocate an enumerator; in a hot loop use a `for` with a copy.

**Common mistakes:**
- Assuming the `foreach` behaviour also applies to `for` (it does not).
- Capturing a mutable object (not just a variable) and mutating it after starting the tasks.
- Using `static` lambdas incorrectly: a `static () => ...` lambda cannot capture at all, which is a handy way to make the compiler prove no capture happens.

**Follow-up twist:** you add `async` lambdas that `await` inside the loop; is the capture problem different? No: same rule, the lambda captures the variable. The `await` just widens the window between start and read, making the bug more likely to show.

</details>

---

### Scenario 1.4: The price lookup that hangs forever

**Level:** Intermediate
**Concepts:** .Result deadlock, SynchronizationContext, ConfigureAwait
**Time to attempt:** 10-20 min

**Situation**
Your team migrates a legacy billing module (classic ASP.NET on .NET Framework, which has a request-bound `SynchronizationContext`; the same happens in WPF and WinForms UI threads) to call a new async pricing client. A developer made the old synchronous method call it like this:

```csharp
static async Task<decimal> GetPriceAsync() { await Task.Delay(50); return 9.99m; }

// legacy synchronous entry point, called on the context's single thread
decimal Price() => GetPriceAsync().Result;
```

In production the page never loads and the request times out after 30 s; CPU is at 0 percent. Locally, in a console test, the same code works. You reproduced it with a 20-line single-thread `SynchronizationContext` (a queue drained by one dedicated thread).

**Your task**
1. Explain precisely why it hangs on a context and not in a plain console app.
2. DECIDE between three fixes: (a) `ConfigureAwait(false)` in `GetPriceAsync`, (b) make `Price` async all the way, (c) `Task.Run(() => GetPriceAsync()).Result`. Rank them and justify.
3. Say whether ASP.NET Core can deadlock this way, and what it suffers from instead.

<details>
<summary>Hints (try first without opening)</summary>

- After `await`, by default the rest of the method is posted back to the captured context.
- Which thread is the caller blocked on? Which thread must run the continuation?
- ASP.NET Core removed the request `SynchronizationContext`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `Price()` runs on the context's only thread and calls `.Result`, which blocks that thread until the task completes. `GetPriceAsync` awaits `Task.Delay`; when the delay ends, the continuation (`return 9.99m`) is posted to the captured context, whose only thread is blocked in `.Result`. Each side waits for the other: a deadlock. In a console app there is no context, so the continuation runs on a thread-pool thread and completes the task.

```
 context thread                        thread pool / timer
 --------------                        --------------------
 Price()
  GetPriceAsync() starts
   await Task.Delay(50) -> returns Task
  .Result  -> BLOCKS here  <---+
                               |      50 ms later: delay done
                               +----- Post(continuation) to context
                                      (queue never drained: thread blocked)
 task never completes  ==> .Result never returns  ==> deadlock
```

**Answer:** observed with the harness (1.5 s timeout to detect the hang):

```
Result with captured context: DEADLOCK (no result after 1.5 s)
Result, callee uses ConfigureAwait(false): 9.99
await all the way: 9.99
```

Ranking:
1. (b) async all the way: `async Task<decimal> PriceAsync() => await GetPriceAsync();` and let every caller await. No blocking, no deadlock, no wasted thread.
2. (a) `ConfigureAwait(false)` in library code (`await Task.Delay(50).ConfigureAwait(false)`): the continuation no longer needs the context, so blocking callers no longer deadlock. It is the right default for general-purpose library code, but it makes the library tolerate a bad caller instead of fixing the caller, and it must be applied on every await in the chain (a single missed one deadlocks again).
3. (c) `Task.Run(...).Result`: works because the inner work starts on the pool without the context, but it hides the problem, burns an extra pool thread while blocking one, and was seen in the wild as a permanent "temporary" fix.

ASP.NET Core has no request `SynchronizationContext`, so this exact deadlock does not occur there; the same `.Result` instead blocks a pool thread per request and causes thread-pool starvation (Scenario 1.11).

**Why the alternatives fail:**
- "Increase the timeout": nothing ever completes, so any timeout just fails later.
- `.Wait()`, `.GetAwaiter().GetResult()` instead of `.Result`: same blocking; only the exception wrapping differs.
- Adding more threads to the context: you changed the model, not the bug (and UI contexts cannot have more).

**Trade-offs:** going async all the way touches every caller up the stack (a large diff in legacy code), while `ConfigureAwait(false)` is a local edit that leaves the blocking in place. Sometimes a transitional `ConfigureAwait(false)` plus a plan to remove the blocking is the pragmatic route.

**Common mistakes:**
- Using `ConfigureAwait(false)` in UI or controller code that needs the context afterward (for example to touch UI elements).
- Believing `ConfigureAwait(false)` is "always required" in ASP.NET Core application code (there is no context to escape).
- Blocking on a task inside a lock or constructor and calling it "fine, it is short".

**Follow-up twist:** the library author used `ConfigureAwait(false)` on all awaits but the deadlock persists. What did they miss? An await in a second library the first one calls (or their own await inside a `using`/`finally`, or inside a lambda) still captures the context. Every await on the path must opt out, which is why "async all the way" is the durable fix.

</details>

---

### Scenario 1.5: The receipt mailer that kills the process

**Level:** Intermediate
**Concepts:** async void, unhandled exception, incident diagnosis
**Time to attempt:** 10-20 min

**Situation**
At 14:07 your invoicing service (one process, about 300 requests per second, behind a load balancer) restarts without any error being logged by your request pipeline. It restarts again at 14:31 and 15:02. The orchestrator reports the process crashed with an unhandled exception, and the only trace is a stack ending in `ThreadPoolWorkQueue.Dispatch()`. The mail relay had short outages at exactly those times. The mailer method looks innocent:

```csharp
static async void SendReceipt(int id)
{
    await Task.Delay(20);                         // stands in for the SMTP call
    throw new InvalidOperationException($"smtp down for {id}");
}

try { SendReceipt(2); Console.WriteLine("async void returned, try/catch saw nothing"); await Task.Delay(500); }
catch (Exception e) { Console.WriteLine("never printed: " + e.Message); }
Console.WriteLine("never reached");
```

**Your task**
1. Explain why the `catch` never runs and why the whole process dies.
2. Fix the mailer so an SMTP outage is logged and does not take the service down, and DECIDE whether the receipt should block the request.
3. Name the one legitimate use of `async void` and how to keep it safe.

<details>
<summary>Hints (try first without opening)</summary>

- What does an `async void` method return to its caller? Is there an object that can hold the exception?
- Where does the runtime rethrow the exception when there is no such object?
- Which kinds of methods are forced to be `void`?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a `Task`-returning async method stores its exception in the `Task`. An `async void` method has no `Task`, so the exception, when it happens after the first `await`, is rethrown on the context that was current when the method started (or on the thread pool if there is none). In ASP.NET Core there is no such context, so it is thrown on a pool thread, where nothing catches it: unhandled exception, process terminates. The caller's `try/catch` had already left its scope when the exception was thrown.

**Answer:** observed output of the buggy code (exit code 127 in this harness; stack trimmed):

```
Task version caught: smtp down for 1
async void returned, try/catch saw nothing
Unhandled exception. System.InvalidOperationException: smtp down for 2
   at D5.SendReceipt(Int32 id) ...
   at System.Threading.Tasks.Task.<>c.<ThrowAsync>b__124_1(Object state)
   at System.Threading.ThreadPoolWorkQueue.Dispatch()
```

("Task version caught" is the same method written as `async Task` and awaited: the exception is caught normally.) The lines `never printed` and `never reached` are never printed.

Fix: return `Task`, and decide who awaits.

```csharp
static async Task SendReceiptAsync(int id, ILogger log)
{
    try { await mailer.SendAsync(id); }
    catch (Exception e) { log.LogError(e, "receipt {Id} failed", id); }   // never throws out
}
```

Decision: do not make the request wait for SMTP. Persist an "unsent receipt" row (or enqueue a message) in the same transaction as the invoice and let a background worker send and retry. The request then depends only on your database, and a mail outage becomes a growing queue instead of an incident. If the product demands the receipt in the response, `await` it inside the handler and return a 502/503-style error on failure.

The legitimate use of `async void` is an event handler whose signature is fixed to `void` (UI events). Keep it safe by having the body do nothing but `try { await RealWorkAsync(); } catch (Exception e) { log; }`.

**Why the alternatives fail:**
- Wrapping the call site in `try/catch`: the exception happens later, elsewhere.
- Subscribing to `AppDomain.UnhandledException` or `TaskScheduler.UnobservedTaskException`: the first only lets you log before death, the second never sees `async void` exceptions at all.
- Using `Task.Run(() => SendReceipt(id))`: wraps the same `async void`; the exception still escapes.

**Trade-offs:** a persistent outbox adds a table, a worker and "at least once" semantics (receipts could be sent twice, so make sending idempotent). Swallowing in a catch-all hides systemic failures unless you also alert on the log.

**Common mistakes:**
- Passing an async lambda to a parameter of type `Action` (it silently becomes `async void`); use `Func<Task>`.
- Catching the exception and ignoring it without logging.
- Thinking `ConfigureAwait` or `Task.Run` changes where an `async void` exception goes in a way that rescues you.

**Follow-up twist:** your test for `SendReceipt` passes in xUnit even though it throws. Why? The test method returned before the exception happened; an `async Task` method would be awaitable and assertable with `Assert.ThrowsAsync`.

</details>

---

### Scenario 1.6: Task or ValueTask for a cached title lookup

**Level:** Intermediate
**Concepts:** Task vs ValueTask, allocations, usage rules
**Time to attempt:** 10-20 min

**Situation**
A bookstore catalogue service has `GetTitle(int id)`, backed by an in-memory dictionary that serves about 95 percent of calls; the other 5 percent go to a database. A teammate wants to change the return type from `Task<string>` to `ValueTask<string>` "because it is faster". You measure the cache-hit path in a console loop of 100,000 calls:

```csharp
static async Task<string> TitleTask(int id)
{
    if (cache.TryGetValue(id, out var t)) return t;
    await Task.Yield(); return "loaded";                  // stands in for the DB
}
static ValueTask<string> TitleVT(int id)
{
    if (cache.TryGetValue(id, out var t)) return new ValueTask<string>(t);
    return new ValueTask<string>(Load(id));
}
```

The service handles about 2,000 requests per second, one `GetTitle` per request. A separate in-process library of yours does 5,000,000 such lookups per second.

**Your task**
1. Using the measurement below, compute the garbage saved per second in each case.
2. DECIDE whether to switch in each case and justify.
3. List the rules a caller must follow with a `ValueTask`.

<details>
<summary>Hints (try first without opening)</summary>

- Compute bytes per call times calls per second times the hit rate.
- A `Task<T>` is a heap object; a completed `ValueTask<T>` can be a plain struct holding the result.
- What happens if you await the same `ValueTask` twice?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** an `async Task<string>` method that completes synchronously still allocates a `Task<string>` object for the result (small cached tasks exist only for a few types and values such as `bool` and small integers). A `ValueTask<string>` wrapping an already-known result allocates nothing. Measured with `GC.GetAllocatedBytesForCurrentThread` over 100,000 cache-hit calls (approximately, .NET 10, Release build, dev laptop):

```
async Task, cache hit: 72.0 bytes/call
ValueTask, cache hit:  0.0 bytes/call
```

(Measure in Release: a Debug build showed about 120 to 128 bytes per call, because in Debug the async state machine is a class and is allocated too.)

**Answer:**
- Service: 2,000 calls/s x 0.95 hit x 72 B = 136,800 B/s, approximately 0.14 MB/s of garbage. Gen0 collections handle this trivially; nobody can see it in a profile. Keep `Task<string>`.
- Library: 5,000,000 x 0.95 x 72 B = 342,000,000 B/s, approximately 342 MB/s. Here the allocation rate is real GC pressure; `ValueTask<string>` is justified, backed by a benchmark of your own, because the API is a public hot path.

Rules for a `ValueTask<T>` caller (from the documentation): await it once; do not await it concurrently from several places; do not read `.Result` or `.GetAwaiter().GetResult()` unless it is already completed; if you need to await twice or combine it (`Task.WhenAll`), convert once with `AsTask()` and use the `Task`. Verified:

```csharp
var t = TitleVT(1).AsTask();
Console.WriteLine(await t + await t);      // DuneDune
```

**Why the alternatives fail:**
- "Always use ValueTask, it is faster": it is a bigger struct (copy cost), has restrictions that cause hard-to-find bugs when violated, and gains nothing when the work is truly asynchronous most of the time.
- "Never use ValueTask": ignores a measurable win on very hot paths where most calls complete synchronously.
- "Cache the `Task<string>` objects in the dictionary instead": also works for a small stable set (it removes the allocation), but it keeps `Task` objects alive, does not handle expiry well, and is more code than the problem deserves at 2,000/s.

**Trade-offs:** `ValueTask<T>` buys zero allocation on the synchronous path at the cost of misuse risk, harder composition and a public API commitment (changing it later is a breaking change).

**Common mistakes:**
- Switching because "async should be fast" without measuring.
- Awaiting a stored `ValueTask` a second time or from two threads (undefined behaviour for pooled-backed instances).
- Returning `ValueTask` from an interface when most implementations always run asynchronously.

**Follow-up twist:** the 5 percent miss path takes 4 ms of database time. Does the allocation saving still matter? On the hit path yes (it is unchanged); but average latency is dominated by misses: 0.05 x 4 ms = 0.2 ms per call versus nanoseconds for hits, so optimise the miss rate and the DB call before the allocation.

</details>

---

### Scenario 1.7: The search that keeps running after the user left

**Level:** Advanced
**Concepts:** CancellationToken, linked tokens, timeout vs abort
**Time to attempt:** 20-40 min

**Situation**
A library catalogue search endpoint calls three layers: controller, service, repository. A heavy query takes 8 to 12 seconds. Users often close the tab after 2 s. The database dashboard shows 40 percent of the running searches have no client attached, and under peak load they delay everyone else. The service must also enforce its own 5 s limit. This is the current code:

```csharp
static async Task<string> SlowSearch(string q, CancellationToken ct) { await Task.Delay(2000, ct); return "results for " + q; }
static async Task<string> Ignores(string q, CancellationToken ct)    { await Task.Delay(300);       return "finished anyway"; }
```

`Ignores` is what the repository layer does: it accepts a token and never uses it. In ASP.NET Core a controller action parameter of type `CancellationToken` is bound to `HttpContext.RequestAborted`.

**Your task**
1. Explain why cancelling the request does not stop the work, using the observed result below.
2. Design the token flow so that both the client abort and a 5 s service timeout stop the work, and the code can tell the two apart.
3. DECIDE what to log and what to return in each case.

<details>
<summary>Hints (try first without opening)</summary>

- Cancellation in .NET is cooperative: it only works if every layer passes the token on.
- `CancellationTokenSource.CreateLinkedTokenSource` combines tokens; `CancelAfter` adds a timeout.
- An `OperationCanceledException` filter `when (...)` can ask which token fired.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `ct` fires, but the repository never observes it: `Task.Delay(300)` has no token. Cancellation is a request, not a kill. The fix is to thread the token through every layer down to the database call (`ToListAsync(ct)`, `ExecuteReaderAsync(ct)`), and to create a linked source for the service's own timeout.

```
  browser  -- closes tab -->  HttpContext.RequestAborted (token A)
                                   |
  controller(ct = A) ----------> service
                                   |  linked = CreateLinkedTokenSource(A)
                                   |  linked.CancelAfter(5 s)   (own timeout)
                                   v
                              repository(linked.Token) --> DB command(linked.Token)

  A fires      -> linked fires, caller.IsCancellationRequested == true  (client gone)
  5 s elapses  -> linked fires, caller.IsCancellationRequested == false (our timeout)
```

**Answer:** observed output (100 ms cancel for the first two, then the linked-token cases):

```
TaskCanceledException after 113 ms
finished anyway after 297 ms (token ignored)
own timeout fired, caller still connected
caller went away
```

The first line shows a token-aware delay stops at about the cancel time (113 ms, not 2000). The second shows an ignorant method running its full 300 ms. Code of the service layer:

```csharp
using var linked = CancellationTokenSource.CreateLinkedTokenSource(callerToken);
linked.CancelAfter(TimeSpan.FromSeconds(5));
try { return await repo.SearchAsync(q, linked.Token); }
catch (OperationCanceledException) when (!callerToken.IsCancellationRequested)
{ log.LogWarning("search timed out"); throw new TimeoutException(...); }       // map to 504
// if callerToken fired: let the OperationCanceledException propagate, log at Debug, no error response is needed
```

Decisions: client abort is normal, not an error: do not log it as one and do not alert on it (the client will not read any response; ASP.NET Core typically ends the request quietly). The service timeout is a real signal: log a warning with the query and elapsed time, return `504`/`503` with a retry hint.

**Why the alternatives fail:**
- `Task.WhenAny(work, Task.Delay(5000))` for a timeout: the timer wins but the work keeps running (the same bug as the ignored token), and the dangling `Delay` is not cancelled.
- Catching `OperationCanceledException` and returning an empty list: hides both cases and caches wrong "no results" answers.
- Passing `CancellationToken.None` in the repository "to be safe": that is exactly the leak.

**Trade-offs:** every method gets an extra parameter (use `CancellationToken ct = default` in public APIs); cancellation mid-transaction needs care, because rolling back is still required and the database may only notice the cancel at the next round trip.

**Common mistakes:**
- Catching `Exception` and swallowing the cancellation, then continuing to do work.
- Forgetting to dispose the `CancellationTokenSource` (it holds a timer when `CancelAfter` is used).
- Checking `TaskCanceledException` only; catch `OperationCanceledException` (the base class) instead.

**Follow-up twist:** a long CPU loop inside the service ignores the token because it has no awaits. How do you make it cancellable? Call `ct.ThrowIfCancellationRequested()` every N iterations; cooperative cancellation needs checkpoints, and `Task.Run(..., ct)` alone only prevents the start.

</details>

---

### Scenario 1.8: Taming null warnings in a customer model

**Level:** Advanced
**Concepts:** nullable reference types, required, null-forgiving operator
**Time to attempt:** 20-40 min

**Situation**
A clinic booking service was migrated to C# with `<Nullable>enable</Nullable>`, and the build now prints three warnings. The team lead says "just add `!` everywhere to get to zero warnings before Friday". One of the call paths is also what crashed in production last week: a lookup by id returned nothing and the next line dereferenced it. This is the code:

```csharp
var repo = new Repo();
var c = repo.Find(7);
Console.WriteLine(Label(new Customer { Name = "Ann" }));
Console.WriteLine(c.Name.Length);

static string Label(Customer c) => c.Name + " / " + c.Phone.Trim();

public class Customer
{
    public string Name { get; set; }
    public string? Phone { get; set; }
}
public class Repo { public Customer? Find(int id) => id == 1 ? new Customer { Name = "Ann" } : null; }
```

**Your task**
1. For each of the three warnings, say what it means and whether it points to a real defect.
2. DECIDE how to remove each warning without `!`, and say when `!` is acceptable.
3. Refactor the code and say how to stop new warnings from creeping back.

<details>
<summary>Hints (try first without opening)</summary>

- `string` and `string?` are different contracts; the compiler tracks null state through the flow.
- C# 11 has a `required` modifier for properties that must be set in an object initialiser.
- Which warnings correspond to values that are really null at run time?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the three warnings from the real build:

```
Program.cs(10,19): warning CS8618: Non-nullable property 'Name' must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring the property as nullable.
Program.cs(4,19): warning CS8602: Dereference of a possibly null reference.
Program.cs(6,53): warning CS8602: Dereference of a possibly null reference.
```

- CS8618 (`Name`): a `Customer` can be created with `Name == null` (`new Customer()`), contradicting the `string` contract. Real design gap.
- CS8602 at line 4 (`c.Name`): `Find` returns `Customer?` and id 7 does not exist; this is the production crash.
- CS8602 at line 6 (`c.Phone.Trim()`): `Phone` is declared nullable, so `Trim()` can throw; real defect for customers without a phone.

Running the unfixed program confirms it:

```
Unhandled exception. System.NullReferenceException: Object reference not set to an instance of an object.
   at Program.<<Main>$>g__Label|0_0(Customer c) ...Program.cs:line 6
```

**Answer:** fixed code (builds with `TreatWarningsAsErrors` on, and prints the lines below):

```csharp
Console.WriteLine(c is null ? "customer 7 not found" : c.Name);
Console.WriteLine(Label(new Customer { Name = "Ann" }));

static string Label(Customer c) => $"{c.Name} / {c.Phone?.Trim() ?? "no phone"}";

public class Customer
{
    public required string Name { get; set; }
    public string? Phone { get; set; }
}
```

```
customer 7 not found
Ann / no phone
```

`required` forces every initialiser to set `Name`, so the non-null promise is real. The `Find` result is checked once, at the boundary. `Phone?.Trim() ?? "no phone"` handles the legitimately absent value. The null-forgiving `!` is acceptable only where you know something the compiler cannot and you can state it in a comment or a test: for example a field assigned by a framework before use, or `dict[key]!` right after a `ContainsKey` check you wrote in the same method. Each `!` is a promise that should survive review.

To keep it clean: set `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` (or `<WarningsAsErrors>nullable</WarningsAsErrors>`) for new code, annotate the public API honestly, and fix in layers: models first, then repositories, then services.

**Why the alternatives fail:**
- `!` everywhere: zero warnings, same crash; you converted compile-time information into a run-time `NullReferenceException`.
- `#nullable disable` file-wide: loses the checks exactly where the bugs were.
- Initialising `Name = null!` or `= ""`: the first lies; the second invents data ("empty name") that later code may treat as valid.

**Trade-offs:** `required` makes object creation stricter (serializers, test builders and EF materialisation may need a parameterless constructor with `[SetsRequiredMembers]` or a different pattern); honest nullability means more explicit branches in code.

**Common mistakes:**
- Assuming nullable reference types change run-time behaviour: they are compile-time analysis only, and values can still be null from deserialisation, reflection or old code.
- Declaring everything `?` to silence CS8618, which pushes the problem to every caller.
- Trusting annotations on data from the outside world (JSON, database) without validation.

**Follow-up twist:** the JSON payload from a partner omits `name`; your model says `required string Name`. What does the deserialiser do? System.Text.Json treats `required` as mandatory and throws a `JsonException` when the property is missing, which is the validation you want at the boundary; with a non-required non-null property it would silently leave `null` in a `string`.

</details>

---

### Scenario 1.9: Record, class or struct for invoices and money

**Level:** Advanced
**Concepts:** records, value equality, with expression, mutable members
**Time to attempt:** 20-40 min

**Situation**
An invoicing module models documents as records so that tests can compare them with `==`. Three bugs were reported in one week: a "copy" of an invoice changed the original's lines; two invoices with identical content did not compare equal; and a mutable record stored in a `HashSet` could not be found again after being edited. You are asked to predict and then choose a design.

```csharp
public record Money(string Currency, decimal Amount);
public record Invoice(string Number, Money Total, List<string> Lines);
public record Mutable { public string Name { get; set; } = ""; }

var a = new Invoice("INV-1", new Money("EUR", 10m), new List<string> { "book" });
var b = a with { Number = "INV-2" };
b.Lines.Add("pen");
Console.WriteLine($"a.Lines = {string.Join(",", a.Lines)}");
var c = new Invoice("INV-1", new Money("EUR", 10m), new List<string> { "book" });
Console.WriteLine($"a == c ? {a == c}");
Console.WriteLine($"Money(10m) == Money(10.0m): {new Money("EUR", 10m) == new Money("EUR", 10.0m)}");
Console.WriteLine(new Money("EUR", 5m));
var set = new HashSet<Mutable>();
var m = new Mutable { Name = "a" };
set.Add(m);
m.Name = "b";
Console.WriteLine($"Contains after mutation: {set.Contains(m)}, Count: {set.Count}");
```

**Your task**
1. Predict the five output lines and explain each surprise.
2. DECIDE which of `record`, `record struct`, `class` fits `Money`, `Invoice` and an EF-tracked entity, and justify each.
3. Make `Invoice` safe against the first two bugs.

<details>
<summary>Hints (try first without opening)</summary>

- Record equality compares members using each member type's `Equals`. What is `List<string>.Equals`?
- `with` makes a shallow copy.
- A hash code that depends on mutable members is a problem for hash-based collections.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `with` copies the record's fields shallowly: `b.Lines` is the same list object as `a.Lines`, so adding to it changes `a`. Equality is generated per member with the member type's equality; `List<string>` uses reference equality, so two lists with equal contents are different, hence `a == c` is false. `decimal` equality ignores trailing zeros, so `10m == 10.0m`. A mutable record's hash code is computed from its current members, so after mutation the entry sits in the wrong bucket.

**Answer:** observed output:

```
a.Lines = book,pen
a == c ? False
Money(10m) == Money(10.0m): True
Money { Currency = EUR, Amount = 5 }
Contains after mutation: False, Count: 1
```

Design decision:
- `Money`: a positional `record` (or `readonly record struct` for a hot path): small, immutable, value semantics are exactly the domain meaning ("10 EUR equals 10 EUR").
- `Invoice`: a record is acceptable if every member is itself immutable or has value equality; replace `List<string>` with `IReadOnlyList<string>` built as an `ImmutableArray<string>` (equality is still by reference for arrays, so compare with `SequenceEqual` in a custom `Equals`), or make `Invoice` a `class` with identity equality on `Number` if the invoice is an entity.
- EF-tracked entity: a `class`. EF tracks identity, mutates properties, and uses reference semantics in the change tracker; value equality on a mutable, tracked object causes the hash-set problem above.

A safe `Invoice` that keeps value equality including the lines:

```csharp
public sealed record Invoice(string Number, Money Total, ImmutableArray<string> Lines)
{
    public bool Equals(Invoice? o) => o is not null && Number == o.Number && Total == o.Total && Lines.SequenceEqual(o.Lines);
    public override int GetHashCode() => HashCode.Combine(Number, Total, Lines.Length);
}
```

(`ImmutableArray<T>` is a struct whose `Equals` compares the underlying array reference, which is why the explicit `Equals` is needed. Verified: `a == c` is `True`, and `a with { Lines = a.Lines.Add("pen") }` yields a new invoice while `a.Lines` stays `book`; the collection literal `["book"]` needs `using System.Collections.Immutable;`.)

**Why the alternatives fail:**
- "Records are deeply immutable": only the compiler-generated positional properties are `init`-only; the members' contents are whatever their types allow.
- "Use `record class` for everything for easy equality": breaks tracked entities and hash keys when members mutate.
- "`record struct` is always cheaper": copying a large struct on every pass costs more than a reference, and the default positional `record struct` is mutable unless declared `readonly`.

**Trade-offs:** immutable models are safe and testable, but "changing" one allocates a new object and requires `with` everywhere; value equality is convenient but makes comparing large graphs expensive (a record containing a long list compares element by element only if you write it so).

**Common mistakes:**
- Putting mutable collections in a record and expecting deep copy or deep equality.
- Using a mutable record as a dictionary key or `HashSet` member.
- Forgetting that record `ToString` prints the members, which can leak sensitive data into logs (`Money { Currency = EUR, Amount = 5 }`).

**Follow-up twist:** you inherit `record Student(...)` into `record GradStudent(...)`: is `student == gradStudent` true when the shared members match? No; records compare their runtime type through the compiler-generated `EqualityContract`, so a base and derived instance are never equal.

</details>

---

### Scenario 1.10: Connections that never come back

**Level:** Expert
**Concepts:** IDisposable, IAsyncDisposable, lazy sequences, pool exhaustion
**Time to attempt:** 20-40 min

**Situation**
A warehouse reporting API starts failing about 10 minutes after each deploy: requests stall for 15 s, then error with "timeout waiting for a connection from the pool". The database server shows about 100 open connections from this service, which matches the driver's default maximum pool size of 100 (Npgsql, from documentation) even though traffic is only 40 requests per second. Another endpoint, after a "cleanup" refactor, fails with `ObjectDisposedException`. A reduced model of both problems, where `Connection.Open` counts live connections:

```csharp
sealed class Connection : IAsyncDisposable, IDisposable
{
    public static int Open;  public bool Closed;
    public Connection() { Interlocked.Increment(ref Open); }
    public IEnumerable<string> Rows() { for (var i = 1; i <= 3; i++) { if (Closed) throw new ObjectDisposedException(nameof(Connection)); yield return "row" + i; } }
    public void Dispose() { if (!Closed) { Closed = true; Interlocked.Decrement(ref Open); } }
    public async ValueTask DisposeAsync() { await Task.Delay(1); Dispose(); }
}
static IEnumerable<string> LoadBad()  { using var c = new Connection(); return c.Rows(); }
static List<string>        LoadGood() { using var c = new Connection(); return c.Rows().ToList(); }
static void Leak() { var c = new Connection(); c.Rows().First(); }
```

**Your task**
1. Explain both failures from the code: why `LoadBad` throws and why `Leak` exhausts the pool.
2. Fix each, and DECIDE between `using`, `await using`, and returning a lazy sequence versus a list.
3. Explain what a finalizer would and would not do here.

<details>
<summary>Hints (try first without opening)</summary>

- When does the body of an iterator method run? When does the `using` block in `LoadBad` end?
- What reclaims a `Connection` that nobody disposed: the garbage collector? Immediately?
- Pool size is a hard limit; a leaked connection is not returned until it is disposed (or, much later, finalised).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `LoadBad` returns the lazy sequence from `c.Rows()` and the `using` ends at `return`, so the connection is disposed before the caller enumerates; the first `MoveNext` hits `Closed` and throws. `Leak` creates a connection and never disposes it: the pool counts it as busy until a finalizer eventually runs, if ever, so the pool fills at the rate of leaking requests: if only a rare branch leaks (for example an early return), 100 leaked connections can take about 10 minutes to accumulate, which matches the symptom. Waiting callers then queue until the pool timeout.

```
  request --> new Connection --> Rows() (lazy) --> First()
                    |                                  |
                    | no Dispose                       v
                    +---> stays "busy" in pool    request ends
  pool: [busy][busy][busy] ... [busy]  100/100  --> request 101 waits 15 s --> timeout
```

**Answer:** observed output of the scenario run:

```
lazy + using: ObjectDisposedException
row1,row2,row3
open connections after 5 leaky calls: 5
inside await using: open=6
after await using: open=5
```

Fixes:
- Materialise before the scope ends (`LoadGood`), or move the `using` to the caller that enumerates, or make the method an iterator itself (`using var c = ...; foreach (var r in c.Rows()) yield return r;` which then disposes when enumeration finishes or is disposed).
- Always dispose: `using var c = new Connection();` (or `await using` when the type implements `IAsyncDisposable` and the work is async: it awaits `DisposeAsync` so the close completes before the next line).

Decision rule: prefer returning a materialised `List`/array from repository methods (results are small and bounded) and use a streaming `IAsyncEnumerable<T>` only with a documented owner of the connection and a bounded result. Use `using` for sync resources, `await using` when the type has `DisposeAsync` or flushes asynchronously (streams, DbContext, DbConnection in modern drivers).

A finalizer can release an unmanaged handle if someone forgot to dispose, but it runs on the GC's schedule (non-deterministic, possibly never before the pool is exhausted) and is not a substitute for `Dispose`; finalizers also delay collection of the object by a cycle. Dispose is the contract.

**Why the alternatives fail:**
- "Let the garbage collector close it": the GC reacts to memory pressure, not to pool exhaustion; the pool can be empty while memory is fine.
- "Raise the pool maximum to 500": delays the failure, pushes the database toward its connection limit, hides the leak.
- Removing `using` from `LoadBad` to stop the exception: converts a loud bug into the silent leak.

**Trade-offs:** materialising holds the whole result in memory (fine for hundreds of rows, not for millions); streaming keeps memory flat but extends the connection's lifetime and couples callers to disposal.

**Common mistakes:**
- Returning `IEnumerable` or `IQueryable` from inside a `using` or after the context is disposed.
- Disposing the same object twice assuming it throws; correct `Dispose` is idempotent (as the `if (!Closed)` guard shows).
- Mixing `using` and storing the object in a field for later use.

**Follow-up twist:** a `using var` declaration at the top of a long method keeps the connection until the method ends, even if the last use is on line 3. How would you shorten the lifetime? Use a block-scoped `using (...) { ... }` (or extract a method) so the connection returns to the pool as soon as the queries finish, before slow non-database work such as calling another service.

</details>

---

### Scenario 1.11: Latency climbs while the CPU sleeps

**Level:** Expert
**Concepts:** thread-pool starvation, sync-over-async, load symptoms
**Time to attempt:** 20-40 min

**Situation**
An ASP.NET Core ticketing API handles 200 requests per second at p50 30 ms. During a sale it gets a burst; within a minute p99 climbs to 8 s, CPU sits at 15 percent, the database is idle, and `ThreadPool.PendingWorkItemCount` (from the runtime counters) keeps growing. Thread count creeps up by about one per second. A code search finds this "helper" used inside the request path in 30 places:

```csharp
static async Task<int> FakeDbAsync() { await Task.Delay(100); return 1; }
static int Blocking() => FakeDbAsync().Result;       // called inside request handlers
static async Task<int> Async() => await FakeDbAsync();
```

You reproduce on a small scale: the pool minimum is 4 threads; send 200 simultaneous requests each doing one 100 ms call, through each style.

**Your task**
1. Explain the symptom (idle CPU, growing queue, slow thread growth) from the code.
2. Interpret the measurement below and compute what the pool would need for the blocking version to finish in about the ideal time.
3. DECIDE the remediation order: what you do during the incident, and what you change in the code.

<details>
<summary>Hints (try first without opening)</summary>

- A blocked thread does no work but is still unavailable.
- Who runs the continuation of `Task.Delay` once the 100 ms ends? Does it need a pool thread too?
- The pool injects threads beyond the minimum slowly, to avoid creating too many.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** each blocking request holds one pool thread for 100 ms doing nothing. With 4 threads available, 200 requests need 200 x 100 ms / 4 = 5,000 ms if no thread is added. The timer that completes the delay also needs a pool thread to run the continuation, which makes it worse because those threads are all busy. The runtime adds threads gradually beyond the minimum (roughly one every half second to second under starvation; from documentation, approximate), so new requests queue behind the blocked ones.

```
 requests --> [ ThreadPool queue: 150 waiting ... ]
                    |
        thread1  thread2  thread3  thread4     (min = 4)
        .Result  .Result  .Result  .Result     <- all blocked, CPU idle
                    ^
   timer fires, needs a thread to complete the Task.Delay continuation
   --> waits in the same queue --> the blocked threads wait for it
   pool injects +1 thread slowly; queue drains slowly; p99 explodes
```

**Answer:** observed (200 requests, 100 ms each, min threads 4; measured on a dev laptop, approximate):

```
sync-over-async, 200 requests, 4 threads: 3244 ms
async all the way, 200 requests, 4 threads: 107 ms
```

The async version completes in about one delay (107 ms) with the same 4 threads because waiting holds no thread. The blocking version took 3244 ms, less than the 5,000 ms worst case because the pool did add some threads while starving. To finish in about 100 ms the blocking version would need 200 threads at once (200 concurrent x 100 ms, each blocked), roughly 200 MB or more of stack address space (about 1 MB per thread by default on Windows, often more on Linux; from documentation, not measured here) and heavy context switching: not a sensible fix.

Incident order: (1) shed load or scale out instances to relieve the pool; (2) as a stopgap raise `ThreadPool.SetMinThreads` (so the pool creates threads without the slow ramp), accepting more memory and switching; (3) the real fix: remove `.Result`/`.Wait()`/`GetAwaiter().GetResult()` from request paths and make the 30 call sites `async`/`await`, with an analyzer rule (for example the VSTHRD002 family from Microsoft.VisualStudio.Threading.Analyzers) to block regressions; (4) add alerts on thread-pool queue length and time spent waiting.

**Why the alternatives fail:**
- "Add CPU/cores": CPU is idle; the pool is out of free threads, not out of compute.
- "Increase the database pool": the database is idle; the requests are not even reaching it fast enough.
- "Wrap the call in `Task.Run(...).Result`": uses two pool threads for one request, worse starvation.

**Trade-offs:** raising min threads is quick but treats the symptom and uses memory; converting to async touches many files and requires every layer below to be genuinely async (a synchronous driver call wrapped in `Task.Run` is only a relocation of the blocking).

**Common mistakes:**
- Reading low CPU as "healthy".
- Fixing only the entry point while a lower layer still blocks.
- Benchmarking with a handful of requests, where the pool's initial threads hide the problem.

**Follow-up twist:** the code uses `await` everywhere, but a lock-protected cache calls `lock (_gate) { ... }` around a 50 ms synchronous disk read. Can that starve the pool too? Yes: threads waiting on the lock are blocked as well; keep work inside locks tiny, or use `SemaphoreSlim.WaitAsync` for async-compatible mutual exclusion.

</details>

---

### Scenario 1.12: Fetching 8,000 covers without hammering the API

**Level:** Expert
**Concepts:** Parallel.ForEach with async lambda, SemaphoreSlim, bounded concurrency
**Time to attempt:** 20-40 min

**Situation**
A nightly job in a bookstore fetches cover images for 8,000 books from a partner API that allows at most 3 concurrent requests and throttles (HTTP 429) above that. The first version used `Parallel.ForEach` with an async lambda "to go faster". The job reports success in seconds, the partner's dashboard shows a burst of 429s, and only some covers were stored by the time the job logged `finished`. A reduced model with 8 ids, each fetch taking 100 ms, tracks in-flight calls:

```csharp
static async Task Fetch(int id)
{
    var n = Interlocked.Increment(ref inFlight);       // peak tracking omitted here
    await Task.Delay(100);
    Interlocked.Decrement(ref inFlight);
    Interlocked.Increment(ref finished);
}

Parallel.ForEach(ids, async id => await Fetch(id));
Console.WriteLine($"bad: ForEach returned, finished={Volatile.Read(ref finished)}");
```

**Your task**
1. Explain why the loop returns before the work is done and why concurrency exceeds the limit.
2. DESIGN a version that never has more than 3 calls in flight and awaits completion; compare `SemaphoreSlim` with `Parallel.ForEachAsync`, and DECIDE which to use for 8,000 items.
3. Compute the expected total time for 8,000 items at 100 ms each with a limit of 3, and for the same limit with 8 items.

<details>
<summary>Hints (try first without opening)</summary>

- Which delegate type does `Parallel.ForEach` take, and what does the compiler do with an `async` lambda assigned to it?
- Bounded concurrency means a gate that tasks must pass before starting work.
- Time = number of waves x time per wave, rounded up.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `Parallel.ForEach` takes an `Action<T>`; an `async` lambda assigned to `Action<T>` becomes `async void`. Each iteration returns as soon as it hits the first real `await`, so the loop thinks it finished immediately, and exceptions would crash the process (Scenario 1.5). Nothing limits the concurrency: all 8 fetches are started at once (`MaxDegreeOfParallelism` bounds threads running the lambda, but the lambda returns right away, so it bounds nothing).

**Answer:** observed output of the buggy version and of two fixes (8 ids, 100 ms each, limit 3; times approximate):

```
bad: ForEach returned, finished=0
bad: later finished=8, peak=8
good: finished=8, peak=3, 329 ms
ForEachAsync: finished=8, peak=3, 347 ms
```

Fix 1, a semaphore gate with `Task.WhenAll`:

```csharp
var sem = new SemaphoreSlim(3);
await Task.WhenAll(ids.Select(async id =>
{
    await sem.WaitAsync();
    try { await Fetch(id); } finally { sem.Release(); }
}));
```

Fix 2, `Parallel.ForEachAsync` (.NET 6 and later):

```csharp
await Parallel.ForEachAsync(ids, new ParallelOptions { MaxDegreeOfParallelism = 3 },
    async (id, ct) => await Fetch(id));
```

Decision for 8,000 items: `Parallel.ForEachAsync`. It creates only 3 worker loops that pull items, instead of creating 8,000 `Task` objects and 8,000 closures that all wait on the semaphore; it also supports a cancellation token and stops on the first exception. Use the semaphore version when you need to gate several different call sites with one shared limit (a single `SemaphoreSlim` shared across the app).

Arithmetic: waves = ceil(8 / 3) = 3 waves x 100 ms = 300 ms (observed 329 and 347 ms with overhead). For 8,000: ceil(8,000 / 3) = 2,667 waves x 100 ms = 266,700 ms, approximately 4.4 minutes; the limit, not the code, sets the time. If the partner allows 6, the time halves to about 2.2 minutes.

**Why the alternatives fail:**
- `Task.WhenAll(ids.Select(Fetch))` with no gate: awaits properly, but starts all 8,000 at once and breaks the partner's limit.
- `foreach (var id in ids) await Fetch(id);`: respects the limit trivially (concurrency 1) but takes 8,000 x 100 ms = 800 s, about 13 minutes.
- `Parallel.ForEach` with `.Wait()` inside the lambda: bounded, but blocks threads (Scenario 1.11).

**Trade-offs:** a fixed limit is simple but ignores the partner's live feedback; a robust job also needs retries with backoff on 429, and idempotent storage so a restart does not redo finished covers.

**Common mistakes:**
- Forgetting `try/finally` around the work, so an exception never releases the semaphore and the job stalls.
- Using `lock` around an `await` (not allowed; use `SemaphoreSlim`).
- Sharing a non-thread-safe object (a `DbContext`, a `List<T>`) among the parallel workers.

**Follow-up twist:** the partner changes its limit to "3 requests per second" rather than 3 concurrent. Is a semaphore still right? No: a concurrency limit caps simultaneous calls, not their rate; with 100 ms calls it would allow about 30 per second. Use a rate limiter (for example `System.Threading.RateLimiting`'s token bucket or fixed window) in front of the call.

</details>

---

**Topic 1 summary: patterns to remember**
- Every `Task` you create must be awaited, returned or handed to something that handles its failure; an ignored task is a silent bug.
- LINQ queries are recipes, not results: each terminal operation runs the recipe again, so materialise once when you reuse, snapshot or leave a scope.
- A lambda captures variables, not values; `foreach` gives a fresh variable per iteration, `for` does not.
- Never block on async code in a request path (`.Result`, `.Wait()`): on a context it deadlocks, on ASP.NET Core it starves the pool; go async all the way.
- Avoid `async void` except for fixed-signature event handlers, and wrap those bodies in a catch-all; use `Func<Task>`, not `Action`, for async delegates.
- Cancellation is cooperative: pass the token to every awaited call, link it with your own timeout, and use a filter to tell timeout from client abort.
- Honest nullable annotations beat `!`; use `required`, check at boundaries, and treat warnings as errors in new code.
- Dispose what you open, as early as possible, and never let a lazy sequence outlive the resource it reads.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Spot an unawaited task, `async void` or `.Result` and name the exact failure it causes | [ ] | [ ] |
| Predict LINQ and closure behaviour (deferred execution, loop capture) | [ ] | [ ] |
| Thread a `CancellationToken` through layers and combine it with a timeout | [ ] | [ ] |
| Diagnose a leak or starvation incident from its symptoms and choose the fix | [ ] | [ ] |


---

## Topic 2: ASP.NET Core Pipeline, Middleware, Dependency Injection Lifetimes and Configuration

> **What this topic trains:** reading and ordering the request pipeline (middleware and filters), choosing and debugging DI lifetimes (captive dependencies, disposal, scopes), using the options pattern and configuration safely, and running work outside the request (hosted services, queues). Every code block below was compiled and run in a throwaway project: .NET SDK 11.0.100 targeting `net10.0`, run on the 10.0.15 runtime (the one place that also ran on 9.0.20 is marked). Output shown is real observed output; the project used Kestrel on a random local port and an in-process `HttpClient`. No database is needed for this topic.

**Skills checklist** (what you should be able to do after this topic)
- [ ] Predict the order in which middleware runs on the way in and on the way out, including short-circuits and `Map` branches.
- [ ] Explain why response headers must be set before the response starts, and use `OnStarting` when a value is only known later.
- [ ] Choose Transient, Scoped or Singleton for a service and state the rule that a consumer must not outlive its dependencies.
- [ ] Recognise a captive dependency from its symptoms, and fix it with `IServiceScopeFactory` or a different design.
- [ ] Choose between `IOptions`, `IOptionsSnapshot` and `IOptionsMonitor`, and make configuration errors fail at startup with `ValidateOnStart`.
- [ ] Write a hosted service that does not block startup, uses a scope per unit of work and survives a failing iteration.
- [ ] Predict the full filter order (authorization, resource, action, exception, result) and place a cross-cutting concern in the right layer.
- [ ] Centralise error handling with `IExceptionHandler` and ProblemDetails instead of per-action try/catch.
- [ ] Explain why work started with `Task.Run` inside a request breaks, and offer a queue-based alternative.
- [ ] Explain how the container tracks `IDisposable` instances and avoid leaks from the root provider.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 2.1 | Which line prints first? | Beginner | middleware order, `next`, short-circuit, `Map` branch |
| 2.2 | The header that arrives too late | Beginner | response started, `OnStarting`, read-only headers |
| 2.3 | Three lifetimes, six services | Beginner | Transient, Scoped, Singleton, lifetime rule |
| 2.4 | Works first, breaks under load | Intermediate | captive dependency, scope validation, `IServiceScopeFactory` |
| 2.5 | The setting that did not change | Intermediate | `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`, reload |
| 2.6 | The notifier that never lets the app start | Intermediate | `BackgroundService`, scope per tick, `PeriodicTimer`, host failure behaviour |
| 2.7 | Twelve filters on one action | Advanced | filter order, filter scopes, exception filters, middleware vs filters |
| 2.8 | One place for every error | Advanced | `IExceptionHandler`, ProblemDetails, refactor try/catch |
| 2.9 | Invoices that silently never appear | Advanced | request lifetime, `Task.Run`, disposed scope, `Channel`, worker |
| 2.10 | Fine in staging, failing at 03:00 in production | Expert | configuration precedence, env var naming, array merge, `ValidateOnStart` |
| 2.11 | Memory climbs although everything is disposed | Expert | container disposal tracking, transient `IDisposable`, root provider |
| 2.12 | The tenant that was always "none" | Expert | conventional middleware vs `IMiddleware`, scoped context, singleton cache |

---

### Scenario 2.1: Which line prints first?

**Level:** Beginner
**Concepts:** middleware order, `next`, short-circuit, `Map` branch, endpoint routing
**Time to attempt:** 5-10 min

**Situation**
You are on a bookstore API and want to log timing around every request. A colleague wrote the pipeline below to experiment, with `L` printing a line to the console. There are three `Use` middlewares (A, B, C), one `Map` branch and one endpoint. Nobody on the team can say, without running it, which lines print for a request to `/hello`, to `/stop`, to `/branch` and to an unknown path. You need this fluency before you add authentication and exception handling later in the pipeline.

```csharp
app.Use(async (ctx, next) => { L("A before"); await next(); L("A after"); });
app.Use(async (ctx, next) =>
{
    L("B before");
    if (ctx.Request.Path == "/stop")
    {
        L("B short-circuits");
        await ctx.Response.WriteAsync("stopped");
        return;
    }
    await next();
    L("B after");
});
app.Map("/branch", b => b.Run(async c => { L("branch Run"); await c.Response.WriteAsync("branch"); }));
app.Use(async (ctx, next) => { L("C before"); await next(); L("C after"); });
app.MapGet("/hello", () => { L("endpoint"); return "hello"; });
```

**Your task**
1. Write down, line by line, what is printed for `GET /hello`, `GET /stop`, `GET /branch` and `GET /missing` (which returns 404).
2. Draw the pipeline as nested boxes and mark where C is skipped and why.
3. DECIDE: you want one middleware that logs every request, including the ones that are short-circuited by another middleware and the 404s. Where do you register it, and why there?

<details>
<summary>Hints (try first without opening)</summary>

- Each middleware is a function wrapped around the next one; code after `await next()` runs in reverse order.
- A middleware that does not call `next` ends the chain: everything registered after it never sees the request.
- `Map` creates a separate branch; the branch does not rejoin the main pipeline.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** treat the pipeline as an onion. The request goes in through A, then B, then whatever comes next; the response comes back out in reverse. `app.Map("/branch", ...)` is a middleware that checks the path: on a match it runs the branch and does not call the rest of the main pipeline, so C never runs for `/branch`. Registration order is execution order for `Use`/`Map`; the endpoint runs at the end of the main pipeline.

**Answer:** observed output (.NET 10.0.15):

```
request /hello      request /stop           request /branch        request /missing
  A before            A before                A before               A before
  B before            B before                B before               B before
  C before            B short-circuits        branch Run             C before
  endpoint            A after                 B after                C after
  C after                                     A after                B after
  B after                                                            A after
  A after
-> 200 hello        -> 200 stopped          -> 200 branch          -> 404 (empty)
```

```
 request ->  [ A [ B [ Map /branch -> branch Run (ends here)
                    [ C [ endpoint ] C ] ] B ] A ]  -> response
```

C is skipped for `/branch` because `Map` handled the request inside its own branch and never called the next middleware. For `/stop`, B wrote the response and returned without `next`, so neither the `Map`, C nor the endpoint ran, but A still printed "A after" because A is outside B.
For the unknown path, the pipeline ran all the way to the end, found no endpoint and the framework produced the 404 on the way back.

The logging middleware goes first (before A). Registered first it wraps everything: short-circuits by later middleware, branches and 404s all pass back through it, so it can log the final status code and elapsed time of every request.

**Why the alternatives fail:**
- Registering the logger after B: requests that B short-circuits (like `/stop`) never reach it, so they are missing from the log.
- Registering it as an endpoint filter or MVC filter: filters only run for matched endpoints; a 404 or an early rejection is invisible.
- Registering it last: it only sees requests that nobody else handled, the opposite of "every request".

**Trade-offs:** the first middleware pays its cost on every request and holds timing across everything inside it, so a slow earlier-registered middleware inflates the measurement. A logger at the very top also cannot tell which branch handled a request from the path: inside a `Map` branch the matched prefix moves to `PathBase` (observed: `Path=/a`, `PathBase=/branch` inside, and the outer middleware sees the original `/branch/a` again after `next`, because `Map` restores both), so log the branch name inside the branch if you need it.

**Common mistakes:**
- Assuming code after `await next()` runs before later middleware.
- Forgetting that a middleware that writes the body and does not call `next` still lets the outer ones run their "after" part.
- Thinking `Map` branches rejoin the pipeline.

**Follow-up twist:** what does the client see if middleware B calls `next` and then also writes "stopped"? The endpoint already wrote and started the response, so B's write appends text after the endpoint's body (the response is 200 with both strings); setting a status code or header there would throw because the response has started (see 2.2).

</details>

---

### Scenario 2.2: The header that arrives too late

**Level:** Beginner
**Concepts:** response started, `OnStarting`, read-only headers, Kestrel
**Time to attempt:** 5-10 min

**Situation**
Your bookstore API has a tiny timing middleware that should add an `X-Elapsed-Ms` header so the front end team can see server time. In local testing the call to `/books` sometimes "just fails" and the client shows `Error while copying content to a stream`. The endpoint itself is trivial and returns a string. Your teammate swears the endpoint code is fine because Swagger shows the body when the middleware is removed. The log shows a single error line for each failing call, and the client never gets a normal HTTP error status.

```csharp
app.Use(async (ctx, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    await next();
    ctx.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
});
app.MapGet("/books", () => "three books");
```

**Your task**
1. Say what exception is thrown, where, and why the client sees a broken response instead of a clean error status.
2. Fix it so the header is present and still contains the elapsed time.
3. DECIDE: setting the header before calling `next` (with a placeholder) versus `OnStarting`: which do you choose and what does the value mean in each case?

<details>
<summary>Hints (try first without opening)</summary>

- When is the status line and the header block sent to the client relative to the endpoint finishing?
- There is a callback on `HttpResponse` that runs just before the first byte of the response is written.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the endpoint writes the body, and the first write starts the response: status line and headers go on the wire and become read-only. Control then returns to the middleware after `await next()`, which tries to add a header. Kestrel throws and the already-started response cannot be turned into a 500, so the client sees a truncated or aborted response.

**Answer:** observed server log:

```
fail: Microsoft.AspNetCore.Server.Kestrel[13]
      An unhandled exception was thrown by the application.
      System.InvalidOperationException: Headers are read-only, response has already started.
```

Client side (HttpClient): `HttpRequestException: Error while copying content to a stream.`

Fix with `OnStarting`, registered before `next`:

```csharp
app.Use(async (ctx, next) =>
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    ctx.Response.OnStarting(() =>
    {
        ctx.Response.Headers["X-Elapsed-Ms"] = sw.ElapsedMilliseconds.ToString();
        return Task.CompletedTask;
    });
    await next();
});
```

Observed: `200`, header present. I choose `OnStarting`: it runs at the last moment before headers are sent, so the value is the time until the response started, and the code is safe whatever the endpoint does.

**Why the alternatives fail:**
- A try/catch around the header assignment hides the error but the header is still never sent.
- Setting a placeholder before `next` and updating it later fails with the same exception once the response has started.
- Buffering the whole response in a `MemoryStream` just to set a header late costs memory and latency for every response and breaks streaming.

**Trade-offs:** the `OnStarting` value is "time to first byte of the response", not total time including body transfer; for streaming endpoints it can be much smaller than the real duration. Total duration requires `OnCompleted`, which can only log, not send headers.

**Common mistakes:**
- Setting `StatusCode` or headers after `await next()` in any middleware.
- Capturing the `HttpContext` in `OnStarting` callbacks and doing slow work in them: they block the response.
- Believing the framework turns every exception into a 500: it cannot once the response has started.

**Follow-up twist:** would `OnCompleted` work for the header? No: `OnCompleted` runs after the response has been sent; use it for logging or metrics, not for headers or status.

</details>

---

### Scenario 2.3: Three lifetimes, six services

**Level:** Beginner
**Concepts:** Transient, Scoped, Singleton, lifetime rule, constructor injection
**Time to attempt:** 5-10 min

**Situation**
You are registering services for an online bookstore API. A request to `GET /` resolves `PricingService` and `ShippingService`, and both take the same three helper classes, each carrying a `Guid` created in its constructor, registered with the three different lifetimes. You are about to also register six real services and you want to make sure you pick the lifetimes with confidence. Handling roughly 40 requests per second, a mistake here will not show up in a single manual test.

```csharp
services.AddTransient<TransientStamp>();
services.AddScoped<ScopedStamp>();
services.AddSingleton<SingletonStamp>();
services.AddScoped<PricingService>();   // ctor(TransientStamp t, ScopedStamp s, SingletonStamp g)
services.AddScoped<ShippingService>();  // same constructor
// endpoint: (PricingService p, ShippingService s) => $"pricing[{p.Show()}] shipping[{s.Show()}]"
```

**Your task**
1. For two consecutive requests, say which of the three Guids (t, s, g) are equal between pricing and shipping within one request, and which change between requests.
2. DECIDE the lifetime of each of these and justify in one sentence: (a) `ICatalogCache` holding an in-memory thread-safe dictionary of books, (b) `CartContext` holding the current user's id and cart, (c) `BookDbContext`, (d) `IsbnFormatter` (pure functions, no state), (e) `InvoiceBuilder` (mutable builder object with `Add...` methods), (f) a typed client wrapping `HttpClient` for a shipping carrier.
3. State the rule about which lifetime may depend on which.

<details>
<summary>Hints (try first without opening)</summary>

- Scoped means "one instance per request" in a web app; transient means "one instance per injection point".
- Ask of each service: does it hold state that belongs to one request, to one operation, or to the whole application?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the container gives one instance per resolution for transient, one per scope (request) for scoped, one per application for singleton. `PricingService` and `ShippingService` are separate scoped instances, but they receive the same scoped and singleton helper and a fresh transient each.

**Answer:** observed output (first four hex digits of each Guid):

```
GET / -> pricing[t=80de s=1b73 g=c493] shipping[t=3062 s=1b73 g=c493]
GET / -> pricing[t=b315 s=a235 g=c493] shipping[t=9795 s=a235 g=c493]
```

- t differs everywhere (a new transient per injection point).
- s is equal within a request and changes between requests.
- g is equal everywhere.

Lifetimes:
- (a) `ICatalogCache`: Singleton, shared state, must be thread-safe.
- (b) `CartContext`: Scoped, belongs to one request.
- (c) `BookDbContext`: Scoped (one unit of work per request; not thread-safe).
- (d) `IsbnFormatter`: Singleton, stateless and thread-safe (Transient would also be correct but wastes allocations).
- (e) `InvoiceBuilder`: Transient, mutable state per use; sharing it would mix invoices.
- (f) the carrier client: register with `AddHttpClient<T>()`, which manages the underlying handlers; the typed client itself is transient.

Rule: a service may depend only on services with a lifetime at least as long as its own: Singleton may use Singleton; Scoped may use Scoped and Singleton; Transient may use anything. A longer-lived service holding a shorter-lived one is a captive dependency (2.4).

**Why the alternatives fail:**
- Making `BookDbContext` Singleton: two concurrent requests would share one context, which is not thread-safe, and its change tracker would grow forever.
- Making `CartContext` Singleton: every user would see the same cart.
- Making `ICatalogCache` Scoped: it would be rebuilt on every request and give no caching at all.

**Trade-offs:** singleton is cheapest but demands thread safety; scoped is safe by default but allocates per request; transient is simplest for stateful helpers but multiplies instances (and, if `IDisposable`, retains them, see 2.11).

**Common mistakes:**
- Choosing Singleton "for performance" without making the class thread-safe.
- Assuming two services in one request share a transient.
- Creating `HttpClient` instances by hand with `new` in a transient service (socket exhaustion); use `IHttpClientFactory`.

**Follow-up twist:** where does "scoped" come from outside a web request, for example in a console job? There is no automatic scope; you create one with `CreateScope()` / `CreateAsyncScope()` yourself, or resolving a scoped service from the root provider will either fail (validation on) or silently behave like a singleton.

</details>

---

### Scenario 2.4: Works first, breaks under load

**Level:** Intermediate
**Concepts:** captive dependency, scope validation, `ValidateOnBuild`, `IServiceScopeFactory`
**Time to attempt:** 10-20 min

**Situation**
You are on call for a ticketing API. `GET /seats/{show}` is served by a singleton `AvailabilityCache` that takes a `BookingDb` (registered scoped, not thread-safe: it throws if two operations overlap, as EF Core's `DbContext` does). In local testing with one browser tab everything passes. In production on release day, with about 60 concurrent requests, roughly 9 in 10 seat lookups return 500 with "A second operation was started on this context instance before a previous operation completed". Restarting the app fixes it for a few minutes. In the developer's machine (`ASPNETCORE_ENVIRONMENT=Development`) the app refuses to start with a different error.

```csharp
services.AddScoped<BookingDb>();
services.AddSingleton<AvailabilityCache>();

public class AvailabilityCache(BookingDb db)
{
    public int Seats(string show) => db.FreeSeats(show);
}
```

**Your task**
1. Explain why one instance of `BookingDb` ends up shared by all requests, and why single-tab testing never shows it.
2. Explain why Development refuses to start and Production does not, and how to make production fail fast too.
3. DECIDE how to fix it: scoped cache, `IServiceScopeFactory` inside the singleton, or caching plain data. Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Where does the container take the dependencies of a singleton from: the request scope or the root?
- Which environments turn on scope validation by default?
- Is the cache valuable because of the object or because of its data?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a singleton is created once, from the root provider. Its constructor needs `BookingDb`, which is scoped; with validation off the container resolves it from the root scope, so that single instance lives as long as the application. Every request then calls the same non-thread-safe object. One request at a time works; overlapping requests collide. This is the "captive dependency".

**Answer:** observed (Production environment, validation off):

```
GET /seats/matinee -> 200 captive db=1fbb request db=d143 seats=12
GET /seats/matinee -> 200 captive db=1fbb request db=90be seats=12
8 parallel requests, status codes: 200,500,500,500,500,500,500,500
```

The cache's database id (1fbb) never changes, while a normally injected `BookingDb` differs per request. The parallel run is timing dependent (approximately one success and the rest failing in that run).

Development enables validation by default (`ValidateScopes` and `ValidateOnBuild` are on only in Development), so `Build()` throws:

```
AggregateException: Some services are not able to be constructed (Error while validating the service
descriptor 'ServiceType: AvailabilityCache Lifetime: Singleton ImplementationType: AvailabilityCache':
Cannot consume scoped service 'BookingDb' from singleton 'AvailabilityCache'.)
```

Force it everywhere (observed to throw `AggregateException` in a Production-named host too):

```csharp
builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = true; o.ValidateOnBuild = true; });
```

Fix: the singleton keeps no `BookingDb`; it opens a scope for each use.

```csharp
public class AvailabilityCache(IServiceScopeFactory scopes)
{
    public int Seats(string show)
    {
        using var scope = scopes.CreateScope();
        return scope.ServiceProvider.GetRequiredService<BookingDb>().FreeSeats(show);
    }
}
```

Observed afterwards: first call 200 and 8 parallel calls all `200`.

```
 ROOT provider (lives as long as the app)
   |-- AvailabilityCache (singleton) ---holds---> BookingDb  <-- CAPTIVE: one instance for all requests
   |
   +-- scope for request 1 --> BookingDb #1
   +-- scope for request 2 --> BookingDb #2     (these are the correct, per-request instances)
```

I choose the scope factory: it keeps the singleton's purpose (one place that knows how to answer) and gives each call its own context. If the cache should actually hold data, hold the data (an immutable dictionary of seats refreshed under a lock) and use a scope only to refresh it.

**Why the alternatives fail:**
- Making the cache Scoped: no longer a cache; each request rebuilds it.
- Injecting `IServiceProvider` and resolving on the root provider: still resolves a root-scoped instance, the same bug in a new place.
- `lock` around every call: serialises all requests through one connection and still shares a long-lived tracker (stale and growing).

**Trade-offs:** a scope per call costs a small allocation and a new context each time; the validation flags cost a little startup time (the container checks every registration at build).

**Common mistakes:**
- Seeing the Development error and silencing it with `ValidateScopes = false`.
- Believing "it passed locally" proves thread safety.
- Resolving scoped services in a singleton's constructor or `Lazy<T>` from the root provider.

**Follow-up twist:** the singleton holds scoped data in a field after the first request even with the scope-factory fix; what is the new risk? Stale data: a cache that never refreshes. The fix is a time or event based refresh, a separate concern from lifetimes.

</details>

---

### Scenario 2.5: The setting that did not change

**Level:** Intermediate
**Concepts:** `IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`, reload on change, singleton consumers
**Time to attempt:** 10-20 min

**Situation**
A library API reads `Loan:MaxLoanDays` from a JSON file loaded with `reloadOnChange: true`. The value is 14. Operations change the file to 21 without restarting, expecting the new loan period to apply at once. The service team uses `IOptions<LoanOptions>` in a singleton `LoanPolicy`, the controller team uses `IOptionsSnapshot<LoanOptions>`, and a new singleton `LoanPolicyMonitor` uses `IOptionsMonitor<LoanOptions>`. After the change, support reports that some screens show 21 days and others still 14, and a developer's attempt to inject `IOptionsSnapshot` into a singleton fails the build in Development.

```csharp
b.Configuration.SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("loan.json", optional: false, reloadOnChange: true);
b.Services.Configure<LoanOptions>(b.Configuration.GetSection("Loan"));
b.Services.AddSingleton<LoanPolicy>();         // ctor(IOptions<LoanOptions> o), reads o.Value.MaxLoanDays
b.Services.AddSingleton<LoanPolicyMonitor>();  // ctor(IOptionsMonitor<LoanOptions> o), reads o.CurrentValue
// endpoint reads IOptions, IOptionsSnapshot, IOptionsMonitor, LoanPolicy, LoanPolicyMonitor
```

**Your task**
1. Predict the value each of the five readers shows after the file changes from 14 to 21 (before and after).
2. Predict how many times an `OnChange` callback registered on the monitor fires for one file save, and state what to do about it.
3. DECIDE which option type each of these should use: a singleton that calls an external service with a timeout read from config, a controller that reads a feature switch per request, and a value that must never change while the process runs.

<details>
<summary>Hints (try first without opening)</summary>

- `IOptions` is a singleton that reads once; `IOptionsSnapshot` is scoped; `IOptionsMonitor` is a singleton that can change.
- A file save on Windows may raise more than one change event.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the three interfaces differ in lifetime and in when they read the configuration. `IOptions<T>` caches the first value forever. `IOptionsSnapshot<T>` is recomputed per scope (request) when the underlying configuration changed. `IOptionsMonitor<T>.CurrentValue` always returns the current value, and is safe in singletons.

**Answer:** observed after waiting 1.5 seconds following the file write:

```
before: IOptions=14 Snapshot=14 Monitor=14 singletonWithIOptions=14 singletonWithMonitor=14
after : IOptions=14 Snapshot=21 Monitor=21 singletonWithIOptions=14 singletonWithMonitor=21
OnChange callbacks fired: 2
```

The singleton using `IOptions` stays at 14 until restart. One save fired the callback twice (a truncating write produces two file system events); handlers must be idempotent or debounced.

Injecting `IOptionsSnapshot` into a singleton in Development fails at build:

```
Cannot consume scoped service 'Microsoft.Extensions.Options.IOptionsSnapshot`1[LoanOptions]'
from singleton 'LoanPolicySnapshot'.
```

Decisions:
- Singleton calling an external service, timeout from config: `IOptionsMonitor<T>`, reading `CurrentValue` at the moment of each call (do not copy the value into a field in the constructor).
- Controller reading a feature switch per request: `IOptionsSnapshot<T>` (consistent for the whole request, even if the file changes mid-request) or `IOptionsMonitor<T>` if no per-request consistency is needed.
- Must never change: `IOptions<T>`, and document it as restart-only.

**Why the alternatives fail:**
- `IOptions` everywhere: simplest but ignores reload, which is exactly the surprise in the situation.
- `IOptionsSnapshot` everywhere: not injectable into singletons and recomputed each request.
- Copying `monitor.CurrentValue.X` into a readonly field: reintroduces the stale value.

**Trade-offs:** monitors give live values but a setting that changes mid-operation can give inconsistent results inside one long operation (read it once at the start of the operation). Reload also means invalid values can arrive at runtime; validate options and keep the previous value on failure.

**Common mistakes:**
- Assuming `reloadOnChange: true` alone makes every consumer see new values.
- Doing heavy work (rebuilding a client) in an `OnChange` handler that may fire twice.
- Relying on file watchers in containers with mounted config maps: from the documentation, file-system watching may need polling (`DOTNET_USE_POLLING_FILE_WATCHER=true`), which was not tested here.

**Follow-up twist:** can a setting that is bound to a constructor-created object (such as an `HttpClient` timeout) pick up a change? Not by itself; the object is already built. You need to rebuild it from the monitor's `OnChange`, or read the value on each use if the type supports it.

</details>

---

### Scenario 2.6: The notifier that never lets the app start

**Level:** Intermediate
**Concepts:** `BackgroundService`, `ExecuteAsync`, scope per tick, `PeriodicTimer`, `BackgroundServiceExceptionBehavior`
**Time to attempt:** 10-20 min

**Situation**
A library API gets a nightly-style "overdue notifier" running every 30 seconds (500 ms in the test below). The developer wrote a `BackgroundService` that takes the scoped `CatalogDb` in its constructor and loops with `Thread.Sleep`. After deployment to a server running .NET 9, the app "starts" but never listens on its port, and the health check fails; the same code on the developer laptop with .NET 10 listens fine. In Development the build throws on the first run. Separately, one night an exception thrown by the job (a transient database error) took the whole API down.

```csharp
public class OverdueNotifierBad(CatalogDb db) : BackgroundService
{
    protected override Task ExecuteAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            Console.WriteLine("pending=" + db.Pending());
            Thread.Sleep(500);
        }
        return Task.CompletedTask;
    }
}
services.AddScoped<CatalogDb>();
services.AddHostedService<OverdueNotifierBad>();
```

**Your task**
1. List every defect in the code (at least three) and what each causes.
2. Rewrite it correctly.
3. DECIDE: when a background job throws, should the whole host stop? State the default and when you would change it.

<details>
<summary>Hints (try first without opening)</summary>

- What runs synchronously before the first `await` of `ExecuteAsync`, and who is waiting for it?
- Hosted services are singletons.
- What is the default `HostOptions.BackgroundServiceExceptionBehavior`?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** three independent defects. (1) A scoped service in a singleton's constructor (captive, see 2.4): Development validation throws, Production silently shares one context forever. (2) A synchronous loop with no `await` before it: the host starts hosted services in sequence and waits for each `StartAsync`, which runs `ExecuteAsync` up to its first `await`. Measured here: on the 9.0.20 runtime `StartAsync` did not return within 2 seconds (blocked), while on 10.0.15 it returned in 58 ms (the newer runtime no longer blocks startup this way). Relying on that change is fragile and the loop still occupies a thread-pool thread permanently and uses `Thread.Sleep`. (3) No error handling: an unhandled exception stops the host.

**Answer:** observed:

```
.NET 9.0.20:  bad: StartAsync finished within 2s? False (elapsed 2070 ms)
.NET 10.0.15: bad: StartAsync finished within 2s? True  (elapsed 58 ms)
Development:  Cannot consume scoped service 'CatalogDb' from singleton 'Microsoft.Extensions.Hosting.IHostedService'.
```

Unhandled exception in a different background service:

```
fail: Microsoft.Extensions.Hosting.Internal.Host[9]  BackgroundService failed
crit: The HostOptions.BackgroundServiceExceptionBehavior is configured to StopHost. A BackgroundService has thrown
      an unhandled exception, and the IHost instance is stopping. ...
ApplicationStopping requested = True
```

Corrected version (observed: `StartAsync` returned in about 24 to 170 ms on both runtimes, work ran on each tick):

```csharp
public class OverdueNotifierGood(IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));
        try
        {
            do
            {
                try
                {
                    await using var scope = scopes.CreateAsyncScope();
                    var db = scope.ServiceProvider.GetRequiredService<CatalogDb>();
                    Console.WriteLine("pending=" + db.Pending());
                }
                catch (Exception e) when (e is not OperationCanceledException)
                {
                    Console.WriteLine("iteration failed, will retry: " + e.Message);
                }
            } while (await timer.WaitForNextTickAsync(ct));
        }
        catch (OperationCanceledException) { }
    }
}
```

On the failure policy: the default is `StopHost` (since .NET 6), which is correct when the job is essential (for example a consumer that keeps data consistent) because an orchestrator will restart the process. I would change it to `Ignore` only if the job is optional and I log the failure with an alert, and in all cases I wrap each iteration in try/catch so one bad tick does not end the loop.

**Why the alternatives fail:**
- Keep the sync loop and add `await Task.Yield()` at the top: starts working, but still holds a thread across `Thread.Sleep`; the timer version is cleaner and cancellable.
- Keep the constructor-injected scoped service and turn off validation: the shared context becomes stale and unsafe.
- Catch exceptions only around `ExecuteAsync` as a whole: the loop dies after the first failure and the job silently stops forever.

**Trade-offs:** `PeriodicTimer` skips ticks if an iteration takes longer than the period (no overlap); a scope per tick costs a small allocation but guarantees fresh data and disposal.

**Common mistakes:**
- Doing long synchronous initialisation before the first `await`.
- Using `while (true)` instead of honouring the stopping token.
- Resolving a scoped service from the root provider in the loop (no scope per tick).

**Follow-up twist:** how do you make sure the loop stops quickly at shutdown? Pass the stopping token to `WaitForNextTickAsync(ct)` and to every awaited call; the host waits up to `HostOptions.ShutdownTimeout` for hosted services to finish before it gives up.

</details>

---

### Scenario 2.7: Twelve filters on one action

**Level:** Advanced
**Concepts:** filter pipeline, filter scopes (global, controller, action), exception filters, middleware vs filters
**Time to attempt:** 10-20 min

**Situation**
A clinic-booking API uses MVC controllers. One action is decorated, its controller is decorated, and a global filter is registered; each of the three is the same class that implements the authorization, resource, action, result and exception filter interfaces and prints its name and stage. A custom middleware also prints before and after `next`. A new developer needs to put an API-version check somewhere so that bad requests are rejected before the (expensive) request body is bound and before the action runs. Another developer claims the exception filter will catch any exception in the whole request, including failures in result formatting and in middleware.

```csharp
services.AddControllers(o => o.Filters.Add(new TraceFilterAttribute("global")));

[ApiController, Route("filters"), TraceFilter("controller")]
public class FilterDemoController : ControllerBase
{
    [HttpGet("ok"), TraceFilter("action")]
    public IActionResult Ok2() { Console.WriteLine("ACTION BODY"); return Ok("fine"); }

    [HttpGet("boom"), TraceFilter("action")]
    public IActionResult Boom() { Console.WriteLine("ACTION BODY"); throw new InvalidOperationException("boom"); }
}
```

**Your task**
1. Predict the exact sequence printed for `GET /filters/ok`.
2. Predict the sequence for `GET /filters/boom` (an unhandled exception, no exception handler middleware): which stages print, in which scope order, and what does not print?
3. DECIDE where to put (a) the API-version check, (b) a request-wide correlation id, (c) mapping of domain exceptions to 404/409. Justify each choice.

<details>
<summary>Hints (try first without opening)</summary>

- Stages run outside-in: authorization, resource, (model binding), action, then results; "Executed" stages unwind in reverse scope order.
- Exception filters see exceptions thrown by the action and action filters, not by every layer.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the MVC filter pipeline is a second onion inside the endpoint, nested inside all middleware. Within one stage, the "before" methods run in the order global, controller, action; the "after" methods run in reverse. Exception filters sit around the action and its action filters and run innermost first.

**Answer:** observed for `/filters/ok`:

```
middleware before
global.Authorization  controller.Authorization  action.Authorization
global.ResourceExecuting  controller.ResourceExecuting  action.ResourceExecuting
global.ActionExecuting    controller.ActionExecuting    action.ActionExecuting
ACTION BODY
action.ActionExecuted     controller.ActionExecuted     global.ActionExecuted
global.ResultExecuting    controller.ResultExecuting    action.ResultExecuting
action.ResultExecuted     controller.ResultExecuted     global.ResultExecuted
action.ResourceExecuted   controller.ResourceExecuted   global.ResourceExecuted
middleware after
```

(One item per line in the real output; grouped here to fit.) For `/filters/boom`:

```
middleware before
(authorization x3, ResourceExecuting x3, ActionExecuting x3)   same as above
ACTION BODY
action.ActionExecuted (sees exception)  controller.ActionExecuted (sees exception)  global.ActionExecuted (sees exception)
action.Exception  controller.Exception  global.Exception
action.ResourceExecuted  controller.ResourceExecuted  global.ResourceExecuted
```

No result filter stages printed (there was no result to execute), and "middleware after" did not print because the exception left MVC unhandled and propagated up through the middleware; the client got a 500.

```
 middleware ->  Authorization  ->  Resource( before ) -> model binding ->
                Action( before ) -> ACTION -> Action( after ) ->
                [exception filters if it threw] -> Result( before ) -> RESULT -> Result( after ) ->
                Resource( after ) -> <- middleware
```

Placement decisions:
- (a) API-version check: a resource filter (or, if it is part of authorization, an authorization filter): resource filters run before model binding, so a bad request is rejected before the body is parsed, and they can short-circuit by setting `context.Result`.
- (b) correlation id: middleware: it must also cover requests that never reach MVC (static files, 404s, minimal API endpoints) and error responses.
- (c) domain exceptions to 404/409: not a filter if you also have minimal APIs or want to cover model-binding and middleware failures; use `IExceptionHandler` (2.8).

**Why the alternatives fail:**
- Version check in an action filter: runs after model binding, so you have already paid for deserialising a large body and validation.
- Correlation id in a filter: invisible to 404s, to endpoints outside MVC and to errors thrown before MVC.
- Relying on an exception filter for everything: from the documentation, it does not handle exceptions in resource or result filters or during result execution, and never sees exceptions from middleware.

**Trade-offs:** filters have access to MVC concepts (action arguments, model state, `ActionDescriptor`) which middleware lacks, but only apply to MVC; middleware is framework-wide but sees only `HttpContext`.

**Common mistakes:**
- Assuming global filters run last; globals are outermost: first before, last after.
- Throwing from a filter's "Executed" method expecting an outer filter to catch it.
- Heavy work in filters that could be a static, cached lookup.

**Follow-up twist:** how do you control the order of two action filters at the same scope? Implement `IOrderedFilter` / set `Order`: lower runs first in "before" methods, and the scope order only breaks ties.

</details>

---

### Scenario 2.8: One place for every error

**Level:** Advanced
**Concepts:** `IExceptionHandler`, ProblemDetails, `UseExceptionHandler`, refactor try/catch, information leakage
**Time to attempt:** 20-40 min

**Situation**
Your bookstore API has 30 actions. Each repeats `try { ... } catch (NotFoundException) { return NotFound(new { error = ... }); } catch (Exception e) { return StatusCode(500, e.Message); }`. The response shapes differ between controllers, a security review found that 500 responses return raw exception messages (one contained a connection string fragment), and the new minimal API endpoints have no error handling at all. You are asked to refactor so that business exceptions map to 404 and 409 with one consistent body, unexpected errors return a safe 500, and nothing leaks.

```csharp
[ApiController, Route("old/books")]
public class OldBooksController(BookStore store) : ControllerBase
{
    [HttpGet("{isbn}")]
    public IActionResult Get(string isbn)
    {
        try { return Ok(store.Get(isbn)); }
        catch (NotFoundException e) { return NotFound(new { error = e.Message }); }
        catch (Exception e) { return StatusCode(500, e.Message); } // leaks internals
    }
}
// domain: store.Get throws NotFoundException; store.Add throws ConflictException on a duplicate ISBN
```

**Your task**
1. Redesign the error handling with one mechanism that also covers minimal API endpoints, and write it.
2. Show the response for a missing book, a duplicate ISBN and an unexpected failure containing a secret.
3. DECIDE: `IExceptionHandler`, an MVC exception filter or a hand-written middleware: which and why?

<details>
<summary>Hints (try first without opening)</summary>

- `AddProblemDetails()` plus `UseExceptionHandler()` already produce a safe 500 body.
- `IExceptionHandler.TryHandleAsync` returns `false` when it does not handle an exception, letting the next handler or the default run.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** error mapping is a cross-cutting concern, so remove it from actions. Domain code throws typed exceptions; one registered handler translates the ones it knows into ProblemDetails with the right status; everything else falls through to the framework's default exception handler, which returns a generic 500 without message or stack trace (outside Development the developer page is not shown).

**Answer:**

```csharp
public class DomainExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (404, "Resource not found"),
            ConflictException => (409, "Conflict"),
            _ => (0, "")
        };
        if (status == 0) return false;          // not ours: default handling gives a safe 500
        ctx.Response.StatusCode = status;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx, Exception = ex,
            ProblemDetails = { Status = status, Title = title, Detail = ex.Message }
        });
    }
}

services.AddProblemDetails();
services.AddExceptionHandler<DomainExceptionHandler>();
app.UseExceptionHandler();                      // early in the pipeline
// actions are now just: [HttpGet("{isbn}")] public Book Get(string isbn) => store.Get(isbn);
```

Observed responses:

```
GET /old/books/999   -> 404 {"error":"Book 999 was not found"}                      (old, ad-hoc shape)
GET /books/999       -> 404 {"type":".../rfc9110#section-15.5.5","title":"Resource not found","status":404,
                             "detail":"Book 999 was not found","traceId":"0HNQF0O06FMIN:00000003"}
GET /minimal/999     -> 404 (same ProblemDetails shape, from a minimal API endpoint)
POST /books (dup)    -> 409 {"title":"Conflict","status":409,"detail":"ISBN 111 already exists",...}
GET /books/crash     -> 500 {"title":"An error occurred while processing your request.","status":500,"traceId":"..."}
```

The crash action threw `connection string password=hunter2 is wrong`; the response contains none of it.

Decision: `IExceptionHandler`. It runs in the exception-handler middleware, so one handler covers controllers, minimal APIs, filters, unexpected binding exceptions and other middleware registered after `UseExceptionHandler`; handlers chain; and the fallthrough gives a safe default.

**Why the alternatives fail:**
- MVC exception filter: only MVC; from the documentation it does not see exceptions from middleware or from resource and result filter stages, so minimal APIs stay unprotected.
- Hand-written middleware with try/catch: works, but you re-implement ProblemDetails writing, content negotiation, the "response already started" check and the diagnostics events that `UseExceptionHandler` already does.
- Keeping try/catch in actions: 30 copies, inconsistent, and leaks on any missed catch.

**Trade-offs:** the detail field contains the exception message, so domain exception messages must be safe to show; throwing exceptions for expected outcomes (not found) is slower than returning results, and is fine at moderate volume but wrong for hot paths where "not found" is common (return a result type instead).

**Common mistakes:**
- Returning `true` for exceptions you did not handle, hiding real bugs.
- Registering `UseExceptionHandler` after other middleware, so their exceptions are uncaught.
- Putting `ex.Message` of unexpected exceptions into `Detail`.

**Follow-up twist:** the response had already started (a streaming action failed mid-body). Can the handler still send a 500? No; the handler cannot change the status or headers of a started response, it can only log and the connection is aborted (the same limitation as in 2.2).

</details>

---

### Scenario 2.9: Invoices that silently never appear

**Level:** Advanced
**Concepts:** request lifetime, `Task.Run`, disposed scope, `Channel<T>`, `BackgroundService`, backpressure
**Time to attempt:** 20-40 min

**Situation**
An order endpoint on a ticketing site takes 40 ms to save the order and then needs to generate an invoice PDF (about 300 ms). To make the response fast the developer fires the invoice step as `Task.Run` and returns 202 Accepted. About 200 orders per minute arrive. Support reports that roughly every order lacks an invoice, but there are no errors in the logs and the endpoint always returns 202. A senior engineer asks you to explain what actually happens and to replace the pattern.

```csharp
services.AddScoped<OrderDb>();
app.MapPost("/orders/{id:int}", (int id, OrderDb db) =>
{
    _ = Task.Run(async () =>
    {
        await Task.Delay(100);                       // render the PDF
        await db.SaveInvoiceAsync(id);               // uses the request's scoped OrderDb
    });
    return Results.Accepted();
});
```

**Your task**
1. Explain precisely why the invoice is not saved and why the log is empty.
2. Replace it with a design that processes the job outside the request correctly, and show the code.
3. DECIDE: in-memory `Channel` plus hosted service, or a durable queue/outbox. State the criterion that decides, using the numbers in the situation.

<details>
<summary>Hints (try first without opening)</summary>

- When does the request scope end, relative to the 100 ms delay?
- What happens to an exception inside a task whose result nobody awaits?
- A background worker must create its own scope.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the request ends (response sent, scope disposed) while the background task is still waiting. The scoped `OrderDb` is disposed with the scope; when the task resumes it uses a disposed object and throws. Nobody awaits or observes that task, so the exception disappears into an unobserved task: no log line and no crash.

**Answer:** with a `try/catch` added only to reveal it, observed:

```
POST /orders/1 -> 202
  background failed: ObjectDisposedException: Cannot access a disposed object.
Object name: 'OrderDb'.
buggy: invoices saved = 0
```

Timeline:

```
t=0ms    request arrives, scope created, OrderDb created
t=1ms    Task.Run starts waiting, endpoint returns 202
t=2ms    response sent, scope disposed  -> OrderDb disposed
t=100ms  task resumes, calls db.SaveInvoiceAsync -> ObjectDisposedException (swallowed, unobserved)
```

Replacement: the request writes a small message into a bounded channel; a hosted service reads it and creates its own scope per job.

```csharp
public record InvoiceJob(int OrderId);

public class InvoiceWorker(Channel<InvoiceJob> channel, IServiceScopeFactory scopes) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        await foreach (var job in channel.Reader.ReadAllAsync(ct))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();
                var db = scope.ServiceProvider.GetRequiredService<OrderDb>();
                await db.SaveInvoiceAsync(job.OrderId);
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                // log and decide: retry, dead-letter, or drop
            }
        }
    }
}

services.AddSingleton(Channel.CreateBounded<InvoiceJob>(new BoundedChannelOptions(100) { FullMode = BoundedChannelFullMode.Wait }));
services.AddHostedService<InvoiceWorker>();
app.MapPost("/orders/{id:int}", async (int id, Channel<InvoiceJob> ch) =>
{
    await ch.Writer.WriteAsync(new InvoiceJob(id));
    return Results.Accepted();
});
```

Observed: `fixed: invoices saved = 1`.

Decision on durability: 200 orders per minute is about 3.3 orders per second, and one sequential worker at about 300 ms per job also handles about 3.3 jobs per second, so it has no headroom: run 3 or 4 workers (for example 4 loops reading the same channel, about 13 jobs per second of capacity) so bursts drain. Throughput is therefore a sizing question, not the deciding one. The criterion is loss tolerance: a bounded in-memory channel loses queued jobs on a crash or deploy. If a lost invoice is unacceptable (it usually is), write the job to the database in the same transaction as the order (outbox) and let the worker drain it; use the in-memory channel only for work that can be regenerated or dropped.

**Why the alternatives fail:**
- Capturing `IServiceProvider` in the task and resolving later: you may get a disposed scope or the root provider (shared, wrong lifetimes).
- `await` the work inside the request: correct but loses the 40 ms response goal and ties up the connection for 340 ms.
- An unbounded channel: if the worker stalls, memory grows without limit; bounded with `Wait` pushes backpressure back to the callers.

**Trade-offs:** the channel adds a component to own (monitoring queue depth, retries, shutdown behaviour); the 202 means "accepted", so the client needs a way to learn the outcome.

**Common mistakes:**
- Capturing `HttpContext` or request-scoped services in work that outlives the request (`HttpContext` is not thread-safe and not valid after completion, from the documentation).
- Forgetting the worker's own try/catch so one bad job kills the loop and, by default, the host (2.6).
- Treating `Task.Run` as "background job infrastructure".

**Follow-up twist:** on shutdown with 80 jobs in the channel, what happens? The host waits up to the shutdown timeout for the worker to stop; unprocessed jobs are lost with an in-memory channel, which is another argument for the outbox.

</details>

---

### Scenario 2.10: Fine in staging, failing at 03:00 in production

**Level:** Expert
**Concepts:** configuration precedence, environment variable naming (`__`), array merging, options validation, `ValidateOnStart`, fail fast
**Time to attempt:** 20-40 min

**Situation**
Your clinic-booking API reads an `Smtp` section (`Host`, `Port`) and a `Cors:Origins` array from `appsettings.json`, where `Host` is intentionally empty and must come from the environment. In Linux containers, operations set `Smtp_Host=mail.example.test` (single underscore) and `Smtp__Port=587`, and the CORS list is overridden with `Cors__Origins__0=https://x.test`. The deployment goes green, health checks pass, and 6 hours later at 03:00 the first reminder email fails with a 500. Also, the client says production allows `b` and `c` origins that should have been removed.

```csharp
public class SmtpOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; } = 25;
}
services.AddOptions<SmtpOptions>().BindConfiguration("Smtp").ValidateDataAnnotations();
// appsettings: Smtp:Host = "", Smtp:Port = 25, Cors:Origins = [a, b, c]
// env: Smtp_Host=mail.example.test  Smtp__Port=587  Cors__Origins__0=https://x.test
// command line: --Smtp:Port=2525
```

**Your task**
1. For `Smtp:Port`, `Smtp:Host` and `Cors:Origins`, state the final values the app ends up with and why.
2. Make the misconfiguration fail at deployment time instead of at 03:00, and show the error operators will see.
3. DECIDE how operators should override the CORS list so exactly the intended origins remain.

<details>
<summary>Hints (try first without opening)</summary>

- Later configuration sources override earlier ones; which comes last: file, environment variables or command line?
- The hierarchy separator in environment variable names must work in shells that do not accept `:`.
- Arrays are flattened into indexed keys `Cors:Origins:0`, `:1`, `:2`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** configuration is a stack of key/value providers; the last provider that defines a key wins. The default order is JSON files, then environment variables, then the command line. Env var names use `__` as the hierarchy separator (`Smtp__Port` maps to `Smtp:Port`); `Smtp_Host` is a different, unused key. Arrays are not replaced as a whole: they are keys with indexes, so an override of one index leaves the others from the lower provider.

**Answer:** observed (in-memory dictionary standing in for `appsettings.json`, then environment variables, then the command line):

```
Smtp:Port    = 2525   (json 25, env 587, command line 2525: command line wins)
Smtp:Host    = ''     (the env var Smtp_Host was ignored: wrong key)
Cors:Origins = [https://x.test, https://b.test, https://c.test]   (index 0 replaced, 1 and 2 kept)
```

Without startup validation the app listens and `/ping` returns 200; the first `.Value` access of the options in `/notify` throws `OptionsValidationException` and returns 500:

```
GET /ping -> 200 ok
POST /notify -> 500
```

Add `ValidateOnStart` (validation runs when the host starts, before it reports ready):

```csharp
services.AddOptions<SmtpOptions>()
    .BindConfiguration("Smtp")
    .ValidateDataAnnotations()
    .ValidateOnStart();
```

Observed: the host fails to start, so the rollout never goes green:

```
OptionsValidationException: DataAnnotation validation failed for 'SmtpOptions' members: 'Host' with the error: 'The Host field is required.'.
```

For CORS: do not patch single indexes. Either provide every index in the override and keep the base file's array no longer than the longest override (for example base has one item and env sets `Cors__Origins__0`, `__1`), or store the allowed origins as one delimited string (`Cors:Origins = "a;b"`) which is replaced atomically and split in code. I choose the single delimited string for values operators override, because it removes the ghost-entries problem. Name the env var key `Smtp__Host`.

**Why the alternatives fail:**
- Validating on first use: the failure moves to the least observable moment.
- A health check that only returns 200: it does not cover configuration unless it validates options.
- Setting `Cors__Origins__1` to an empty string to "delete" an entry: observed result `['a', '', 'c']`: the key exists with an empty value and binds as an empty origin instead of being removed.

**Trade-offs:** fail-fast means a bad config prevents a new version from starting (that is the point; keep the old version running through rolling deployment); validation of external reachability (can we connect to SMTP) should not be done at startup if it makes your service depend on a third party being up.

**Common mistakes:**
- Using `:` in environment variables on Linux.
- Putting secrets in `appsettings.json`; use environment variables or a secret store, and keep the placeholder empty (as here) so a missing value is caught by validation.
- Assuming arrays are replaced, not merged by index.

**Follow-up twist:** two instances of the same options class are needed for the primary and the backup SMTP server. How? Use named options (`Configure<SmtpOptions>("backup", section)` and `IOptionsMonitor<T>.Get("backup")`) or two small option classes; each with its own validation and `ValidateOnStart`.

</details>

---

### Scenario 2.11: Memory climbs although everything is disposed

**Level:** Expert
**Concepts:** container disposal tracking, transient `IDisposable`, root provider vs scope, `ActivatorUtilities`
**Time to attempt:** 20-40 min

**Situation**
A warehouse reporting service runs a singleton `NightlyJob` that, for each of 100,000 shipment lines, resolves a transient `ReportBuilder` from the injected `IServiceProvider` and wraps it in `using` so it is disposed. `ReportBuilder` holds a 1 KB buffer and implements `IDisposable`. Production memory climbs by about 100 MB per run and is only released when the process restarts; a heap dump shows 100,000 `ReportBuilder` instances still reachable, held by the service provider. A code review shows that `Dispose` is called for each one. The team lead claims "the GC must be broken".

```csharp
public class NightlyJob(IServiceProvider root)
{
    public void RunLeaky(int n)
    {
        for (int i = 0; i < n; i++)
        {
            using var r = root.GetRequiredService<ReportBuilder>();   // disposed by us
        }
    }
}
services.AddTransient<ReportBuilder>();
services.AddSingleton<NightlyJob>();
```

**Your task**
1. Explain why disposed objects stay in memory, and what else happens to them when the application shuts down.
2. Show two different fixes and measure them (or state what you would measure).
3. DECIDE which fix is better when the job also needs other registered services injected into `ReportBuilder`.

<details>
<summary>Hints (try first without opening)</summary>

- Who else, besides your `using`, is responsible for disposing instances the container creates?
- What does the container do with instances it creates from the root provider?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the container takes ownership of every `IDisposable` it creates, even transient ones: it keeps a reference in a list so it can dispose them when the scope (or the root provider) is disposed. A scope is released after a request; the root provider lives as long as the application. Instances resolved from the root provider therefore pile up for the application's lifetime, regardless of your own `using`. The GC is fine; the objects are still reachable from the provider's list.

**Answer:** measured on a dev laptop, 100,000 iterations, approximately (heap after a full GC):

```
leaky     heap: 0 MB -> 103 MB, created=100000, Dispose calls=100000, 225 ms
leaky     after root provider disposed: Dispose calls=200000      <- double dispose at shutdown
scoped    heap: 0 MB -> 0 MB,   created=100000, Dispose calls=100000, 105 ms
untracked heap: 0 MB -> 0 MB,   created=100000, Dispose calls=100000, 132 ms
```

Arithmetic check: 1,024 bytes buffer plus array and object headers is about 1.05 KB; 100,000 x 1.05 KB is about 105 MB, in line with 103 MB.

```
 ROOT provider ------ disposables list: [RB#1][RB#2] ... [RB#100000]   (never freed, still referenced)
     ^
     |  GetRequiredService<ReportBuilder>() from root: container stores the instance
 NightlyJob (singleton)

 per-iteration scope ----- list: [RB#n]  -> scope disposed at the end of the loop body -> list released
```

Fix 1, a scope per unit of work (the container then owns disposal and releases the reference when the scope ends):

```csharp
for (int i = 0; i < n; i++)
{
    using var scope = root.CreateScope();
    var r = scope.ServiceProvider.GetRequiredService<ReportBuilder>();
}
```

Fix 2, create it yourself, untracked by the container (it still resolves constructor dependencies for you):

```csharp
for (int i = 0; i < n; i++)
{
    using var r = ActivatorUtilities.CreateInstance<ReportBuilder>(root);
}
```

Decision: scope per unit of work when the builder needs scoped services or you want the container's lifecycle consistently applied (and it is the pattern for background jobs). `ActivatorUtilities` is better when you want an object the container neither tracks nor shares and the class takes only singleton or constructor-provided dependencies, since it creates no scope; with scoped dependencies it would resolve them from the root provider, reintroducing the captive problem.

**Why the alternatives fail:**
- Calling `GC.Collect()`: the objects are reachable, nothing can be collected.
- Removing `IDisposable` to make the leak disappear: you then leak whatever the builder was supposed to release (streams, handles).
- Registering with a factory (`AddTransient(sp => new ReportBuilder())`): the instance is still tracked if it implements `IDisposable`; only creating it outside the container avoids tracking.

**Trade-offs:** a scope per iteration costs a few allocations (roughly 100 to 180 ms for 100,000 across repeated runs here; the timings of the three variants overlap, so treat the differences as noise); `ActivatorUtilities` bypasses lifetime management, so you take responsibility for disposal.

**Common mistakes:**
- Thinking "transient" means "not tracked".
- Using `using` around objects the container also disposes (a double `Dispose` was observed: 200,000 calls for 100,000 objects). `Dispose` must be idempotent.
- Resolving disposables from the root provider in singletons and background loops.

**Follow-up twist:** a Scoped `DbContext` inside an ordinary request does not leak. Why? The request scope is disposed when the request ends, releasing all tracked disposables with it; the leak needs a long-lived owner, the root provider.

</details>

---

### Scenario 2.12: The tenant that was always "none"

**Level:** Expert
**Concepts:** conventional middleware vs `IMiddleware`, middleware constructor vs `InvokeAsync` injection, scoped context, singleton cache, multi-tenancy
**Time to attempt:** 20-40 min

**Situation**
You are adding multi-tenancy to a warehouse API. A middleware reads the `X-Tenant` header and stores the tenant id in a scoped `TenantContext`; endpoints read the context, and a singleton `PriceCache` returns prices per tenant. The developer injected `TenantContext` into the middleware's constructor. In production (about 150 requests per second across 3 tenants) every request is processed as tenant "none" and returns the default price list, while on the developer laptop the application refuses to start. The first hotfix idea is to make the `TenantContext` a singleton so that "both sides see the same object".

```csharp
public class TenantContext { public string TenantId { get; set; } = "none"; }

public class TenantMiddlewareBad(RequestDelegate next, TenantContext tenant)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        tenant.TenantId = ctx.Request.Headers["X-Tenant"].FirstOrDefault() ?? "none";
        await next(ctx);
    }
}
services.AddScoped<TenantContext>();
services.AddSingleton<PriceCache>();
app.UseMiddleware<TenantMiddlewareBad>();
app.MapGet("/price", (TenantContext t, PriceCache c) => $"tenant={t.TenantId} price={c.Get(t.TenantId)}");
```

**Your task**
1. Explain why every request is "none" in production and why Development refuses to start.
2. Fix it in two different ways and compare them.
3. DECIDE: why is making `TenantContext` a singleton the wrong hotfix, and how should the singleton `PriceCache` get the tenant?

<details>
<summary>Hints (try first without opening)</summary>

- When is a conventional middleware's constructor called, and with which provider?
- Which `TenantContext` instance does the endpoint receive, and which one does the middleware write to?
- A singleton should receive request-specific information as a method argument, not as a field.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** conventional middleware is constructed once, when the pipeline is built, using the application's root provider. A scoped service in its constructor is therefore resolved from the root (captive). The middleware writes the tenant into that one root-scoped instance, while each endpoint gets its own fresh request-scoped `TenantContext` whose value is still the default "none". The two sides never share an instance, so the tenant is silently lost. In Development, scope validation turns this into an error.

**Answer:** observed for requests with tenant header `acme`, `globex` and none:

```
buggy, Production:
GET /price -> 200 tenant=none price=12
GET /price -> 200 tenant=none price=12
GET /price -> 200 tenant=none price=12
buggy, Development: InvalidOperationException: Cannot resolve scoped service 'TenantContext' from root provider.
```

Fix A: take scoped services as parameters of `InvokeAsync` (resolved from the request scope on every call):

```csharp
public class TenantMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext ctx, TenantContext tenant)
    {
        tenant.TenantId = ctx.Request.Headers["X-Tenant"].FirstOrDefault() ?? "none";
        await next(ctx);
    }
}
```

Fix B: factory-activated middleware (`IMiddleware`), registered in the container and created per request; constructor injection of scoped services is then valid:

```csharp
public class TenantFactoryMiddleware(TenantContext tenant) : IMiddleware
{
    public async Task InvokeAsync(HttpContext ctx, RequestDelegate next)
    {
        tenant.TenantId = ctx.Request.Headers["X-Tenant"].FirstOrDefault() ?? "none";
        await next(ctx);
    }
}
services.AddTransient<TenantFactoryMiddleware>();    // must be registered
app.UseMiddleware<TenantFactoryMiddleware>();
```

Both observed, with a singleton `PriceCache.Get(string tenantId)`:

```
GET /price -> 200 tenant=acme price=9.5
GET /price -> 200 tenant=globex price=12
GET /price -> 200 tenant=none price=12
```

Decision: fix A as the default (no extra registration, one instance of the middleware, the scoped parameter costs a resolve per request); fix B when you prefer strongly typed constructor injection or want the middleware itself to be replaceable and testable through the container. A singleton `TenantContext` is wrong because a field shared by 150 concurrent requests would hold whichever tenant wrote last: requests would read and cache each other's tenant data, a cross-tenant data leak, which is worse than the current "none". The singleton `PriceCache` takes the tenant as an argument (`Get(tenantId)`), keyed internally, so it holds shared data but no request state.

**Why the alternatives fail:**
- Singleton context: data leak between tenants (worse than the bug).
- `AsyncLocal<string>` as a hidden global: works across `await`, but hides the dependency, is hard to test and easy to get wrong in background work.
- Disabling scope validation to make Development start: makes the dev environment mirror the production bug.

**Trade-offs:** `InvokeAsync` parameter injection is invisible to the container's startup validation (the failure shows at the first request, not at build); `IMiddleware` is an ordinary registered service, so its constructor dependencies are checked like any other registration (from documentation; not tested), but it needs the extra registration (a missing one fails at the first request, as observed above) and is resolved on each request.

**Common mistakes:**
- Putting any per-request service in a conventional middleware's constructor.
- Forgetting to register a type used via `IMiddleware` (observed: the request fails with a 500 at runtime, not at startup).
- Mixing request state into singletons "for convenience".

**Follow-up twist:** the tenant must also be known in a hosted service that processes a tenant's queued jobs. Where does it come from? Not from the HTTP request: carry the tenant id in the job message and set it on a scoped `TenantContext` inside the scope the worker creates for that job.

</details>

---

**Topic 2 summary: patterns to remember**
- Middleware is an onion: registration order is execution order inward, reverse order outward; a middleware that does not call `next` ends the chain for everything registered after it.
- Anything that changes status or headers must happen before the response starts; use `OnStarting` for values only known later, and expect that exceptions after the start cannot become a clean 500.
- A service may only depend on services with an equal or longer lifetime; a singleton holding a scoped service is a captive dependency, and the cure is `IServiceScopeFactory` (a scope per unit of work) or passing request data as arguments.
- Turn on `ValidateScopes` and `ValidateOnBuild` in every environment, not only Development; they turn silent production bugs into startup errors.
- Pick options types by lifetime: `IOptions` for restart-only values, `IOptionsSnapshot` for per-request consistency, `IOptionsMonitor` for singletons that must see changes; always add `ValidateOnStart` so a bad configuration fails the deployment.
- Configuration is a stack of providers (files, environment variables with `__`, command line) where the last wins, and arrays merge by index, so override whole values, not array elements.
- Background work needs its own scope, its own try/catch per iteration and a stopping token; never use `Task.Run` with request-scoped objects, and decide on durability (outbox) when losing work is unacceptable.
- The container owns every `IDisposable` it creates: resolve disposables inside a scope that ends, not from the root provider, and handle cross-cutting errors in one `IExceptionHandler` rather than per action.

**Self-assessment:** rate yourself honestly after attempting the scenarios without opening the solutions.

| Skill | I can do it blind | Need practice |
|---|---|---|
| Predict middleware and filter execution order, including short-circuits and exceptions | [ ] | [ ] |
| Choose DI lifetimes and diagnose a captive dependency or a disposal leak | [ ] | [ ] |
| Pick the right options type and make configuration errors fail at startup | [ ] | [ ] |
| Run background work safely (hosted services, scopes, queues) and centralise error handling | [ ] | [ ] |


---

## Topic 3: API design in controllers and minimal APIs

> **What this topic trains:** designing the HTTP surface of an ASP.NET Core API so it is safe, predictable and evolvable: what you expose (DTOs, not entities), how you reject bad input, how you report errors, and how you handle paging, retries, versions, formats and concurrent edits.
>
> Verified with .NET SDK 10.0.404 (runtime 10.0.15, target `net10.0`), ASP.NET Core 10, EF Core 10.0.4, Npgsql 10.0.3, PostgreSQL 18.7 (throwaway cluster, trust auth). Every request and response shown below as "observed" was produced by a throwaway project run with `dotnet run` and called with `curl`. Response `traceId` fields are trimmed from the output for readability.

**Skills checklist** (what you should be able to do after this topic)
- [ ] Explain why API contracts use request and response DTOs instead of EF entities, and fix a leak and an overposting hole.
- [ ] Choose the right status code (200, 201, 204, 400, 404, 409, 412, 415, 422, 428) for a given outcome and predict what `[ApiController]` does for you.
- [ ] Predict how model binding and DataAnnotations validation behave, including silent defaults on value types and the shape of the 400 body.
- [ ] Build a global error contract with `IExceptionHandler`, `AddProblemDetails` and `UseStatusCodePages`, without leaking internals.
- [ ] Implement paging with a hard page-size cap and a total-count header, and choose between offset and keyset paging.
- [ ] Accept sort and filter parameters without SQL injection by whitelisting.
- [ ] Make a non-idempotent POST safe to retry with an `Idempotency-Key` backed by a unique constraint.
- [ ] Control content negotiation (`Accept`, 406, formatters) and predict the result for a given header.
- [ ] Evolve an API without breaking clients: additive change first, then URL versioning with `Deprecation` and `Sunset` headers.
- [ ] Protect against lost updates with `ETag` and `If-Match`, and keep validation working when moving from controllers to minimal APIs.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 3.1 | The customer endpoint that returns everything | Beginner | DTOs vs entities, data leak, null result becomes 204 |
| 3.2 | Which status code? | Beginner | 201 + Location, 204, 404, 409, 415, 400, idempotent DELETE |
| 3.3 | Predict the validation response | Beginner | `[ApiController]` auto 400, DataAnnotations, silent defaults, `required` |
| 3.4 | The registration form that makes admins | Intermediate | Overposting, request DTOs, record attribute targets |
| 3.5 | Paging two million orders | Intermediate | Page-size cap, X-Total-Count, offset vs keyset |
| 3.6 | Sorting and filtering from the query string | Intermediate | SQL injection through ORDER BY, whitelist, 400 for bad sort |
| 3.7 | Every failure looks like a 500 | Advanced | ProblemDetails, IExceptionHandler, UseStatusCodePages, no leaks |
| 3.8 | The customer who was charged twice | Advanced | Idempotency-Key, unique constraint, replay, 422 |
| 3.9 | What does Accept: application/xml return? | Advanced | Content negotiation, 406, XML formatter, `[Produces]` |
| 3.10 | Renaming a field that 40 apps depend on | Expert | Breaking vs additive change, URL versioning, Sunset header |
| 3.11 | Two clerks, one price | Expert | Optimistic concurrency, ETag, If-Match, 412, 428 |
| 3.12 | Moving to minimal APIs and losing validation | Expert | Minimal API validation, `AddValidation`, regression tests |

---

### Scenario 3.1: The customer endpoint that returns everything

**Level:** Beginner
**Concepts:** DTOs vs entities, data leak, null result becomes 204, `ActionResult<T>`
**Time to attempt:** 5-10 min

**Situation**
You are building the account page of an online bookstore. A teammate wrote the endpoint below in ten minutes and the mobile app already calls it. The `Customer` entity has `Id`, `Email`, `Name`, `PasswordHash` and `IsAdmin`. During a security review a colleague calls `GET /api/bad/customers/1` and pastes the result into the ticket. Another colleague calls `GET /api/bad/customers/99` (a customer that does not exist) and reports that the mobile app shows a blank screen instead of "customer not found". You have 15 minutes to propose the fix.

```csharp
[ApiController, Route("api/bad/customers")]
public class BadCustomersController(ShopDb db) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<Customer?> Get(int id) => await db.Customers.FindAsync(id);
}
```

**Your task**
1. Predict the JSON body for id 1 and the status code for id 99.
2. Name the two distinct problems (one is security, one is protocol) and which line of the design causes each.
3. Decide how to shape the response type and write the fixed action. Justify why you project in the query instead of mapping after loading.

<details>
<summary>Hints (try first without opening)</summary>

- Look at every property on `Customer`. Which ones should a client of an account page ever see?
- What does ASP.NET Core do when an action whose return type is a plain class returns `null`?
- The fixed version needs a return type that can express either "a value" or "404".

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the action returns the EF entity as the HTTP contract. The serializer writes every public property, so whatever is added to the table later is exposed automatically. A `null` return from an action typed as a plain object is written as an empty body with status 204, because the "no content" output formatter handles null.

**Answer:** observed with the real server.

```
GET /api/bad/customers/1   -> 200
{"id":1,"email":"ada@example.com","name":"Ada","passwordHash":"$2b$secret","isAdmin":true}

GET /api/bad/customers/99  -> 204 No Content   (empty body)
```

Problem 1 (security): `passwordHash` and `isAdmin` leave the server. Problem 2 (protocol): "not found" is reported as success with no content, so clients cannot tell it from "found but empty".

Fix: a response DTO, `ActionResult<T>`, and a projection so only three columns are read.

```csharp
public record CustomerResponse(int Id, string Name, string Email);

[ApiController, Route("api/customers")]
public class CustomersController(ShopDb db) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponse>> Get(int id)
    {
        var c = await db.Customers.AsNoTracking().Where(x => x.Id == id)
            .Select(x => new CustomerResponse(x.Id, x.Name, x.Email)).FirstOrDefaultAsync();
        return c is null ? NotFound() : c;
    }
}
```

Observed after the fix: id 1 returns `{"id":1,"name":"Ada","email":"ada@example.com"}` and id 99 returns `404 Not Found`.

**Why the alternatives fail:**
- Adding `[JsonIgnore]` on `PasswordHash`: hides today's secret, but the entity is still the contract. The next sensitive column added to the table leaks by default, and the API shape now changes whenever the schema changes. An allow-list (DTO) is safer than a deny-list.
- Loading the entity and mapping to a DTO afterwards: correct output, but the query still reads (and tracks) the password hash column. The projection reads only what is returned and needs no change tracking.

**Trade-offs:** one extra type per shape, and a mapping line to maintain. Projections cannot call arbitrary C# methods inside the query, so complex formatting happens after `ToListAsync` or in the DTO.

**Common mistakes:**
- Returning `Ok(entity)` and thinking the `ActionResult` wrapper fixed the leak. The wrapper changes status handling, not what gets serialized.
- Returning `null` for "missing" and expecting a 404.
- Using the same DTO for every endpoint, so an admin-only field ends up in the public response.

**Follow-up twist:** the admin screen needs `IsAdmin` too. Do you add it to `CustomerResponse`? No. Create a second type (for example `CustomerAdminResponse`) on an endpoint protected by an admin policy, so a mistake in one audience's response cannot leak into the other.

</details>

---

### Scenario 3.2: Which status code?

**Level:** Beginner
**Concepts:** 201 + Location, 204, 404, 409, 415, 400, idempotent DELETE
**Time to attempt:** 5-10 min

**Situation**
You are writing the integration test expectations for a bookshelf API before running anything. The controller stores books in a dictionary keyed by ISBN. Its only seed row is ISBN `111`. Below is the controller, followed by a sequence of eight requests sent in order. Write down the status code (and the `Location` header where relevant) for each before looking at the answer.

```csharp
[ApiController, Route("api/shelf")]
public class ShelfController : ControllerBase
{
    private static readonly Dictionary<string, ShelfBook> Store = new() { ["111"] = new("111", "Seed") };

    [HttpGet("{isbn}")]
    public ActionResult<ShelfBook> Get(string isbn) => Store.TryGetValue(isbn, out var b) ? b : NotFound();

    [HttpPost]
    public ActionResult<ShelfBook> Create(ShelfBook b)
    {
        if (!Store.TryAdd(b.Isbn, b)) return Conflict();
        return CreatedAtAction(nameof(Get), new { isbn = b.Isbn }, b);
    }

    [HttpPut("{isbn}")]
    public IActionResult Replace(string isbn, ShelfBook b)
    {
        if (!Store.ContainsKey(isbn)) return NotFound();
        Store[isbn] = b with { Isbn = isbn };
        return NoContent();
    }

    [HttpDelete("{isbn}")]
    public IActionResult Delete(string isbn) => Store.Remove(isbn) ? NoContent() : NotFound();
}
public record ShelfBook(string Isbn, string Title);
```

Requests, in order:
1. `POST /api/shelf` with JSON `{"isbn":"222","title":"A"}`
2. the same POST again
3. `PUT /api/shelf/999` with a JSON body
4. `PUT /api/shelf/222` with a JSON body
5. `DELETE /api/shelf/222`
6. `DELETE /api/shelf/222` again
7. `POST /api/shelf` with `Content-Type: text/plain` and body `x`
8. `POST /api/shelf` with `Content-Type: application/json` and body `{bad`

**Your task**
1. Predict the status code for each of the eight requests.
2. A client developer says "DELETE must be idempotent, so request 6 must also return 204". Decide whether you change the controller, and justify.
3. Which two requests never reach your action code, and which framework component answers them?

<details>
<summary>Hints (try first without opening)</summary>

- `CreatedAtAction` builds an absolute `Location` URL from the route of `Get`.
- Requests 7 and 8 never reach your action code. Which part of the framework rejects them?
- Idempotent describes the effect on server state, not whether the response code repeats.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** walk the dictionary state through the sequence. Requests 7 and 8 fail in the input pipeline (formatter selection and JSON parsing) before the action runs.

**Answer:** observed with the real server.

| # | Request | Status | Why |
|---|---|---|---|
| 1 | POST 222 | 201 Created, `Location: http://localhost:5081/api/shelf/222` | `TryAdd` succeeded, `CreatedAtAction` points at the GET route |
| 2 | POST 222 again | 409 Conflict | key already exists |
| 3 | PUT 999 | 404 Not Found | no such resource (this API does not upsert) |
| 4 | PUT 222 | 204 No Content | replaced, nothing useful to return |
| 5 | DELETE 222 | 204 No Content | removed |
| 6 | DELETE 222 | 404 Not Found | already gone |
| 7 | POST text/plain | 415 Unsupported Media Type | no input formatter handles `text/plain` |
| 8 | POST malformed JSON | 400 Bad Request | body cannot be parsed; `[ApiController]` returns it before the action runs |

Decision on request 6: keep 404. Idempotency means that repeating the call leaves the server in the same state (book absent), which is true here. The response code may differ and still be correct, because it reports what that particular call found. A client that wants "make sure it is gone" treats 404 on DELETE as success. Returning 204 for a missing resource would hide typos in the id (`DELETE /api/shelf/22`) that the caller would want to know about.

Requests 7 and 8 are answered before the action runs: request 7 by the input-formatter selection (no formatter for `text/plain`, so 415) and request 8 by the JSON input formatter plus the automatic invalid-model-state 400 that `[ApiController]` adds. Your action code, and any logging inside it, never sees them, so monitor these in middleware or access logs.

**Why the alternatives fail:**
- Answering 200 for request 1: it tells the client "success" but gives no pointer to the new resource. Clients that follow `Location` or read the new id would break.
- Answering 400 for the duplicate in request 2: the body is valid; the conflict is with the current server state, which is what 409 means.

**Trade-offs:** 409 for duplicates needs the check to be atomic. Here `TryAdd` is atomic for the dictionary; with a database you rely on a unique index and catch the violation instead of "read then insert".

**Common mistakes:**
- Returning 200 with `{"success":false}` in the body for failures. Proxies, monitors and client libraries cannot see the failure.
- Using 404 for "the request body is wrong".
- Returning 201 without a `Location`.

**Follow-up twist:** request 4 must also work as "create if missing" (upsert) for a sync client. What changes? Return 201 with `Location` when the key was new and 204 when it replaced an existing book; both are legitimate PUT outcomes.

</details>

---

### Scenario 3.3: Predict the validation response

**Level:** Beginner
**Concepts:** `[ApiController]` automatic 400, DataAnnotations, silent value-type defaults, `required`
**Time to attempt:** 10-20 min

**Situation**
A library's catalogue service lets librarians add books. The request class has a `Range` on price and nothing on the other properties. The project has nullable reference types enabled. The controller just echoes the object back with 200.

```csharp
public class CreateBookRequest
{
    public string Title { get; set; }
    [Range(0.01, 10000)] public decimal Price { get; set; }
    public int Pages { get; set; }
}

[ApiController, Route("api/validate")]
public class ValidateController : ControllerBase
{
    [HttpPost]
    public IActionResult Post(CreateBookRequest r) => Ok(r);
}
```

Four requests are posted with `Content-Type: application/json`:
- A: `{"price":0}`
- B: `{"title":"X","price":5}`
- C: `{"title":"X","price":"abc","pages":"many"}`
- D: `{"title":null,"price":5}`

**Your task**
1. For each request predict the status code and, for 400s, which field names appear in `errors`.
2. Request B is accepted although a book with 0 pages is meaningless. Explain why, and decide how to make `pages` mandatory and at least 1.
3. Request C returns an error key you did not write in the class. Predict it.

<details>
<summary>Hints (try first without opening)</summary>

- With nullable reference types enabled, MVC treats a non-nullable `string` property as required.
- A missing JSON property for an `int` leaves the property at its CLR default.
- Two different mechanisms produce errors: the JSON deserializer (type problems) and the validators (rules).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `[ApiController]` runs model validation before the action and returns a 400 `ValidationProblemDetails` automatically if `ModelState` is invalid. The JSON body is deserialized first; if that fails, validation of the object is skipped for the broken parts.

**Answer:** observed.

- A `{"price":0}`: 400, `errors` contains `Price` ("The field Price must be between 0.01 and 10000.") and `Title` ("The Title field is required."). Both are reported together.
- B `{"title":"X","price":5}`: 200 and the body `{"title":"X","price":5,"pages":0}`. Missing `pages` becomes 0 silently.
- C: 400 with two entries: `"r": ["The r field is required."]` and `"$.price": ["The JSON value could not be converted to System.Decimal. Path: $.price | LineNumber: 0 | BytePositionInLine: 26."]`. The deserializer stops at the first bad value (`price`); `pages` is not reported. The key `r` is the name of the action parameter, because the whole object could not be built.
- D `{"title":null,"price":5}`: 400, `errors` has `Title` required, caused by the non-nullable `string` under nullable context.

Making `pages` mandatory: `int` can never be "missing", so either declare it `required` (the JSON deserializer then rejects a body without it) and add a range, or use `int?` with `[Required]`. Observed with the first approach (`required` plus a range) below:

```csharp
public class CreateBookRequestV2
{
    [Required, StringLength(200)] public required string Title { get; init; }
    [Range(0.01, 10000)] public decimal Price { get; init; }
    [Range(1, 5000)] public required int Pages { get; init; }
}
```

- `{"title":"X","price":5}` gives 400 with `"$": ["JSON deserialization for type 'CreateBookRequestV2' was missing required properties including: 'pages'."]` (plus the `r` entry).
- `{"title":"X","price":5,"pages":0}` gives 400 with `"Pages": ["The field Pages must be between 1 and 5000."]`.
- `{"title":"X","price":5,"pages":300}` gives 200.

**Why the alternatives fail:**
- Adding only `[Required]` to `int Pages`: the property is never null, so `[Required]` can never fail. It looks like a rule and enforces nothing.
- Validating in the action with `if (r.Pages == 0)`: works, but then half the rules live in attributes and half in code, and the error shape differs from the automatic 400.

**Trade-offs:** `required` produces a slightly different error text and key (`$`) than a validator error, so clients that map error keys to form fields need to handle both. `Range(1, ...)` is simpler and keeps one error shape, but cannot tell "missing" from "0".

**Common mistakes:**
- Assuming a missing `int` or `bool` is an error. It is a default.
- Expecting every problem in one response. A type error stops deserialization, so rule errors in the same body may not show until the type error is fixed.
- Disabling the automatic 400 (`SuppressModelStateInvalidFilter`) and forgetting to check `ModelState`.

**Follow-up twist:** a client sends `{"title":"X","price":5,"pages":300,"isbn":"1"}` and `isbn` is not in the class. What happens? It is ignored by default (200). Whether to reject unknown properties is a policy decision; the system JSON serializer ignores them unless you configure otherwise, and Scenario 3.4 shows why ignoring them is safe only if the class has nothing sensitive to bind.

</details>

---

### Scenario 3.4: The registration form that makes admins

**Level:** Intermediate
**Concepts:** overposting (mass assignment), request DTOs, record attribute targets, `CreatedAtAction`
**Time to attempt:** 10-20 min

**Situation**
Your bookstore has a public registration endpoint. A developer binds the EF entity directly to the request body. A tester notices that creating an account with an extra JSON property gives the account admin rights. The entity and endpoint are below.

```csharp
public class Customer
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public string Name { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public bool IsAdmin { get; set; }
}

[HttpPost("bad-register")]
public async Task<IActionResult> BadRegister(Customer c)
{
    db.Customers.Add(c);
    await db.SaveChangesAsync();
    return Created($"/api/customers/{c.Id}", c.Id);
}
```

The request is:

```bash
curl -X POST /api/customers/bad-register -H "Content-Type: application/json" \
  -d '{"name":"Eve","email":"eve@x.com","passwordHash":"x","isAdmin":true}'
```

**Your task**
1. Predict the status code and what is stored in the `Customers` table.
2. Fix the endpoint. Decide between a request DTO, `[Bind]`, or `[JsonIgnore]` on the entity, and justify.
3. A teammate puts validation attributes on the properties of a positional record and gets a runtime error. Write the correct form of the request record.

<details>
<summary>Hints (try first without opening)</summary>

- Model binding fills every public settable property that the JSON contains.
- A request type should contain exactly the fields a caller is allowed to set, and nothing else.
- For a positional record the attributes belong on the constructor parameter.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** binding to the entity means the caller decides which columns to set, including ones the server should own (`IsAdmin`, `PasswordHash`, even `Id`). This is overposting (also called mass assignment).

**Answer:** observed: `201 Created`, and the table afterwards:

```
 Id |      Email      | IsAdmin
----+-----------------+---------
  1 | ada@example.com | t
  2 | eve@x.com       | t
```

Eve is an admin with a client-chosen password hash. Fix with a request DTO whose fields are exactly what the form sends, and let the server set everything else:

```csharp
public record RegisterRequest(
    [Required, StringLength(80)] string Name,
    [Required, EmailAddress] string Email,
    [Required, MinLength(8)] string Password);

[HttpPost]
public async Task<ActionResult<CustomerResponse>> Register(RegisterRequest r)
{
    var c = new Customer { Name = r.Name, Email = r.Email, PasswordHash = "hash:" + r.Password.Length };
    db.Customers.Add(c);
    await db.SaveChangesAsync();
    return CreatedAtAction(nameof(Get), new { id = c.Id }, new CustomerResponse(c.Id, c.Name, c.Email));
}
```

(The hash line is a stand-in: real code calls a password hasher such as `PasswordHasher<T>` and never stores or logs the raw password.)

Observed: posting `{"name":"Eve2","email":"eve2@x.com","password":"longenough","isAdmin":true}` returns 201 with `Location: .../api/customers/2` and the body `{"id":2,"name":"Eve2","email":"eve2@x.com"}`. The table row has `IsAdmin = f`: the extra `isAdmin` property is ignored because the DTO has nowhere to put it. An invalid body returns 400 with `Name`, `Email` and `Password` messages.

Runtime trap observed: the first version of the record used `[property: Required]`. The first request then failed with `System.InvalidOperationException: Record type 'RegisterRequest' has validation metadata defined on property 'Password' that will be ignored. 'Password' is a parameter in the record primary constructor and validation metadata must be associated with the constructor parameter.` That is a 500, and it only appears at runtime when the type is first validated, not at compile time. Put the attribute directly on the parameter, as shown above.

**Why the alternatives fail:**
- `[JsonIgnore]` on `IsAdmin` in the entity: blocks that property for every endpoint, including admin tools that legitimately set it, and the next sensitive column is open again by default (deny-list).
- `[Bind("Name,Email")]`: a per-action allow-list works, but it is a string list that silently drifts when properties are renamed, and applies to MVC model binding, not to JSON body deserialization in the way people expect.

**Trade-offs:** you write a mapping from request to entity. In return the public contract and the table can change independently, and the compiler shows you every place that sets a sensitive field.

**Common mistakes:**
- Using the same DTO for create and update, so "create-only" fields (email, id) become editable.
- Returning the saved entity from the endpoint and leaking the hash after all.
- Checking only `ModelState` and not the business rule: duplicate email must still be a 409 (unique index plus catching the violation).

**Follow-up twist:** PATCH-style partial updates need to tell "field absent" from "field set to null". With a plain DTO both look like `null`. How do you handle it? Use a type that records presence (for example a JSON Patch document or a nullable wrapper such as `Optional<T>`), or accept the simpler PUT with the full representation.

</details>

---

### Scenario 3.5: Paging two million orders

**Level:** Intermediate
**Concepts:** page-size cap, `X-Total-Count`, offset vs keyset paging, stable ordering
**Time to attempt:** 20-40 min

**Situation**
The invoicing API lists orders newest first for two different clients. The admin web grid shows 25 rows, has numbered pages and shows "page 3 of 80,000". A mobile "recent orders" screen scrolls forever. The table has about 2,000,000 rows and receives roughly 100 new orders per minute. Today the endpoint has no cap: `?pageSize=1000000` returns everything and the API server runs out of memory. Support also reports that on the mobile screen the same order sometimes appears twice while scrolling.

**Your task**
1. Add a hard cap and sensible defaults, and return the total count in a header.
2. Calculate roughly how many rows the database must walk past for page 80,000 with `OFFSET`, and explain the duplicate rows on mobile.
3. Decide which paging style each client should use and justify. Write the keyset query and the response shape.

<details>
<summary>Hints (try first without opening)</summary>

- `OFFSET n` does not skip rows for free; they still have to be produced and discarded.
- If a new row is inserted at the top between two requests, what happens to the rows after the boundary?
- A keyset cursor must be a total order: what happens when two orders have the same `CreatedAt`?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** three separate problems: unbounded response size, cost that grows with page number, and instability when data changes between requests.

**Answer:** _(1): cap and header._ Verified against 1,000 seeded orders.

```csharp
[HttpGet]
public async Task<ActionResult<List<OrderDto>>> List(int page = 1, int pageSize = 25)
{
    page = Math.Max(page, 1);
    pageSize = Math.Clamp(pageSize, 1, 100);
    var q = db.Orders.AsNoTracking().OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id);
    Response.Headers["X-Total-Count"] = (await q.CountAsync()).ToString();
    return await q.Skip((page - 1) * pageSize).Take(pageSize)
        .Select(o => new OrderDto(o.Id, o.CustomerEmail, o.Total, o.CreatedAt)).ToListAsync();
}
```

Observed: `?page=2&pageSize=3` returns ids 997, 996, 995 with `X-Total-Count: 1000`; `?pageSize=100000` returns 100 items; `?page=-4&pageSize=2` returns the first page (ids 1000, 999). The `ThenByDescending(o => o.Id)` tiebreaker matters: without it rows with equal `CreatedAt` may swap between pages. EF generates:

```sql
SELECT o."Id", o."CustomerEmail", o."Total", o."CreatedAt"
FROM "Orders" AS o
ORDER BY o."CreatedAt" DESC, o."Id" DESC
LIMIT @p1 OFFSET @p
```

**Answer (2): arithmetic.** Page 80,000 with 25 per page means `OFFSET (80000 - 1) * 25 = 1,999,975`. The database produces about 2,000,000 index entries (or rows) in order and discards all but the last 25, so the cost grows linearly with the page number: page 1 reads about 25 rows, page 80,000 reads about 2,000,000, roughly 80,000 times more. The duplicate on mobile comes from drift: if 3 orders arrive between the first and second request, the last 3 rows of page 1 shift into positions 26-28 and `OFFSET 25` returns them again. At 100 inserts per minute, if 30 seconds pass between two requests (about 50 new rows, which is more than one page), page 2 consists entirely of rows the user has never seen, and the next request (page 3) shows the whole first page again. Deletions cause the opposite: skipped rows.

```
OFFSET paging                        KEYSET paging
(sorted newest first)                (sorted newest first)

 [ new rows inserted here ]           [ new rows inserted here ]
 row 1  <- page 1                      row 1  <- page 1
 ...                                   ...
 row 25                                row 25  = last seen (createdAt, id)
 row 26  <- page 2 starts at          --------------------------
         position 26, so inserts       page 2 = rows strictly "after"
         above shift it: duplicates    the cursor, wherever they are:
 ...                                   WHERE (createdAt, id) < cursor
 row 1,999,975 .. skipped by          Cost: index seek + 25 rows,
 walking 2M entries                   same for every page
```

**Answer (3): decision.** The mobile feed uses keyset paging (cursor), because it only ever moves forward, needs stable results and constant cost. The admin grid with "jump to page 80,000" keeps offset paging, because users really need random page access and a total; keep the cap, and consider limiting the deepest reachable page or encouraging filters (date range) so nobody asks for offset 2 million. The keyset endpoint, observed working:

```csharp
[HttpGet("keyset")]
public async Task<ActionResult<object>> Keyset(DateTime? afterCreatedAt, int? afterId, int pageSize = 25)
{
    pageSize = Math.Clamp(pageSize, 1, 100);
    IQueryable<Order> q = db.Orders.AsNoTracking();
    if (afterCreatedAt is not null && afterId is not null)
    {
        var t = DateTime.SpecifyKind(afterCreatedAt.Value, DateTimeKind.Utc);
        q = q.Where(o => o.CreatedAt < t || (o.CreatedAt == t && o.Id < afterId));
    }
    var items = await q.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
        .Take(pageSize + 1)   // one extra row tells us whether another page exists
        .Select(o => new OrderDto(o.Id, o.CustomerEmail, o.Total, o.CreatedAt)).ToListAsync();
    var hasMore = items.Count > pageSize;
    if (hasMore) items.RemoveAt(items.Count - 1);
    var last = items.LastOrDefault();
    return new { items, next = hasMore && last is not null ? new { afterCreatedAt = last.CreatedAt, afterId = last.Id } : null };
}
```

Observed: first call `?pageSize=2` returns ids 1000 and 999 with `next = {afterCreatedAt: 2026-01-01T05:32:00Z, afterId: 999}`; passing that cursor returns ids 998 and 997. Generated SQL (no OFFSET):

```sql
SELECT o."Id", o."CustomerEmail", o."Total", o."CreatedAt"
FROM "Orders" AS o
WHERE o."CreatedAt" < @t OR (o."CreatedAt" = @t AND o."Id" < @8__locals1_afterId)
ORDER BY o."CreatedAt" DESC, o."Id" DESC
LIMIT @p
```

For this to stay fast an index on `("CreatedAt", "Id")` must exist (the lab created one; PostgreSQL can scan it backwards for the descending order).

**Why the alternatives fail:**
- Only raising the cap or adding caching: does nothing for the linear cost of deep offsets or for drift.
- Using keyset for everything: the admin grid loses "go to page N" and the total page count.
- Cursor on `CreatedAt` alone: rows with the same timestamp are skipped or repeated at the boundary. The `Id` tiebreaker makes the order total.

**Trade-offs:** keyset gives no random access and no total (a `COUNT(*)` on 2M rows is itself a scan, so consider whether the total is worth computing on every request, or cache or approximate it). Cursors must be treated as opaque by clients; sorting by a different column needs its own index and cursor shape.

**Common mistakes:**
- Not clamping `page` and `pageSize`, so `pageSize=-1` or `page=0` yields a negative `OFFSET` and a 500.
- Ordering by a non-unique column only.
- Returning the raw `Id` and timestamp pair as a cursor and letting clients build it by hand; encode it (base64 of JSON) so the format can change.

**Follow-up twist:** the mobile team wants "oldest first" as an option too. What changes in the query? Flip both comparison operators and both sort directions together (`>` with ascending order); the cursor values stay the same, and each sort order needs an index that matches it.

</details>

---

### Scenario 3.6: Sorting and filtering from the query string

**Level:** Intermediate
**Concepts:** SQL injection through `ORDER BY`, whitelist of sortable fields, `ValidationProblem`, parameterized filters
**Time to attempt:** 20-40 min

**Situation**
The bookstore catalogue endpoint accepts `sort`, `minPrice`, `maxPrice` and a title search `q`. A developer could not make `OrderBy(string)` work in EF, so he built the SQL by hand for sorting. The deployed code is below. The security team reports that "the sort parameter is injectable" and the log shows errors from the database in the API response during testing. The table `Books` has three rows (Dune 9.5, Emma 7, Ulysses 12) and the table `Customers` has an admin user.

```csharp
[HttpGet("bad")]
public async Task<List<Book>> Bad(string? sort)
{
    var sql = $"SELECT * FROM \"Books\" ORDER BY {sort ?? "\"Id\""}";
    return await db.Books.FromSqlRaw(sql).AsNoTracking().ToListAsync();
}
```

**Your task**
1. Explain why `FromSqlRaw` with an interpolated `$"..."` string is injectable even though it looks like the safe interpolated form.
2. Show an input to `sort` that lets an outsider learn something about another table without seeing any of that table's data in the response.
3. Redesign the endpoint: which values of `sort` are accepted, what does a bad value return, and how are the filters written? Justify the whitelist over escaping.

<details>
<summary>Hints (try first without opening)</summary>

- `FromSqlRaw` takes a plain string. Which method name signals "I will turn interpolation holes into parameters"?
- Parameters can replace values, never identifiers or keywords such as column names and `DESC`.
- `ORDER BY` accepts an arbitrary expression, including a `CASE` with a subquery.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the string is built in C# by `$""` before `FromSqlRaw` sees it, so the user's text is part of the SQL. Only `FromSqlInterpolated` (or `FromSql` with an interpolated string) turns holes into parameters, and even then a parameter cannot be a column name.

**Answer:** observed against PostgreSQL.

- `sort="Price"` (with the double quotes, URL-encoded as `%22Price%22`) works and returns Emma (7), Dune (9.5), Ulysses (12). The unquoted `sort=Price` that a client would naturally send also fails: PostgreSQL folds unquoted identifiers to lower case, so the SQL `ORDER BY Price` returns a 500 with `42703: column "price" does not exist`. The endpoint only works for callers who already know the quoting rules, which is a hint that the design is wrong.
- `sort=nope` returns a 500 and, in Development, the exception page shows `Npgsql.PostgresException (0x80004005): 42703: column "nope" does not exist`. Internals leak.
- A boolean oracle: `sort=(CASE WHEN (SELECT count(*) FROM "Customers" WHERE "IsAdmin")>0 THEN "Title" ELSE "Price"::text END)` returns the books ordered by title (Dune, Emma, Ulysses). If there were no admin it would order differently, so an attacker learns one yes/no fact per request from the order of the response, without ever seeing the `Customers` data. Repeating this character by character is how blind injection extracts data.
- An error oracle: `sort=1/(SELECT count(*) FROM "Customers" WHERE "Email" LIKE 'z%')` returns a 500 with `22012: division by zero` when no email starts with z.

The redesign uses a whitelist of sortable fields mapped to expressions, plus ordinary parameterized LINQ filters. Observed working:

```csharp
private static readonly Dictionary<string, Expression<Func<Book, object>>> Sortable =
    new(StringComparer.OrdinalIgnoreCase)
    { ["title"] = b => b.Title, ["price"] = b => b.Price, ["id"] = b => b.Id };

[HttpGet]
public async Task<ActionResult<List<Book>>> Good(string? sort, decimal? minPrice, decimal? maxPrice, string? q)
{
    var field = (sort ?? "id").TrimStart('-');   // "-price" means descending
    var desc = sort?.StartsWith('-') == true;
    if (!Sortable.TryGetValue(field, out var key))
        return ValidationProblem(new ValidationProblemDetails(
            new Dictionary<string, string[]> { ["sort"] = [$"Allowed: {string.Join(", ", Sortable.Keys)}"] }));

    IQueryable<Book> query = db.Books.AsNoTracking();
    if (minPrice is not null) query = query.Where(b => b.Price >= minPrice);
    if (maxPrice is not null) query = query.Where(b => b.Price <= maxPrice);
    if (!string.IsNullOrWhiteSpace(q)) query = query.Where(b => EF.Functions.ILike(b.Title, "%" + q + "%"));
    IOrderedQueryable<Book> ordered = desc ? query.OrderByDescending(key) : query.OrderBy(key);
    return await ordered.ThenBy(b => b.Id).Take(100).ToListAsync();
}
```

Observed: `?sort=-price&minPrice=8` returns Ulysses then Dune; `?q=ul` returns Ulysses; `?sort=Price;drop` returns `400` with `{"errors":{"sort":["Allowed: title, price, id"]}}`. The generated SQL is fully parameterized:

```sql
SELECT b."Id", b."Price", b."Title"
FROM "Books" AS b
WHERE b."Price" >= @minPrice AND b."Title" ILIKE @p ESCAPE ''
ORDER BY b."Price" DESC, b."Id"
LIMIT @p3
```

**Why the alternatives fail:**
- Blocking words such as `select` or `;`: deny-lists are bypassed with comments, case, and expressions that need none of those words (the division-by-zero example uses `SELECT` only inside parentheses, which a naive filter might not notice).
- Quoting or escaping the identifier yourself: possible, but one miss is a vulnerability, and users could still sort by any column, such as an internal `CostPrice`.
- `FromSqlInterpolated`: protects values but a column name cannot be a parameter, so `ORDER BY @p` sorts by a constant and silently does nothing.

**Trade-offs:** every new sortable field is a code change, which is the point: the list is part of the public contract and each entry should be backed by an index. A `Take(100)` limit is still needed (see Scenario 3.5).

**Common mistakes:**
- Declaring `query` as `IQueryable<Book>` and then calling `ThenBy` on the result of `OrderBy`. The first version of this code failed to compile with `CS0411: The type arguments for method 'AsyncEnumerable.ThenBy<TSource, TKey>(...)' cannot be inferred`; keep the ordered result in an `IOrderedQueryable<T>` variable.
- Passing `%` and `_` from `q` straight into `ILIKE`: they act as wildcards (a search for `%` returns everything). Escape them if that matters.
- Returning 500 with a database message for a bad `sort`. It is a client error: 400 with the allowed values.

**Follow-up twist:** the front end wants multi-column sort, `sort=-price,title`. How do you keep it safe? Split on commas, validate every item against the same dictionary, cap the number of items (for example 3), and chain `ThenBy` calls; a bad item still produces a single 400.

</details>

---

### Scenario 3.7: Every failure looks like a 500

**Level:** Advanced
**Concepts:** ProblemDetails (RFC 9457 shape), `IExceptionHandler`, `AddProblemDetails`, `UseStatusCodePages`, not leaking internals
**Time to attempt:** 20-40 min

**Situation**
Your ticketing API throws domain exceptions such as `StockException` ("Only 2 seats left, 5 requested") and `NotFoundException`. The production environment returns the same thing for all of them: status 500 with an empty body. The mobile app can only show "Something went wrong" and cannot tell "sold out" (the user should pick fewer seats) from "the service is down" (retry later). Support cannot match a user complaint to a log line. In staging (Development mode) the same errors return a full stack trace as plain text, and a log search shows that one exception message contains `Password=hunter2`. The API also returns an empty 404 for unknown URLs, while the validation errors are JSON.

```csharp
[HttpGet("stock")]   public IActionResult Stock()   => throw new StockException("Only 2 copies of 'Dune' left, 5 requested.");
[HttpGet("boom")]    public IActionResult Boom()    => throw new InvalidOperationException("Password=hunter2 rejected by db01");
[HttpGet("missing")] public IActionResult Missing() => throw new NotFoundException("Order 77 does not exist.");
```

**Your task**
1. Design one error contract for the whole API. What is the body, which status does each exception map to, and what must the body of an unexpected 500 not contain?
2. Decide where the mapping lives: try/catch in each action, an exception filter, or `IExceptionHandler`. Justify.
3. Write the setup so that unknown URLs and bare status codes also return the same JSON shape, and add a way to correlate a user's report with logs.

<details>
<summary>Hints (try first without opening)</summary>

- The standard JSON error type is `application/problem+json` with `type`, `title`, `status`, `detail` and extensions.
- A global component that sits outside MVC also covers minimal API endpoints and failures in other middleware; a filter inside MVC does not.
- The `traceId` already exists on each request; put it in the body and log with it.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** without a handler, an unhandled exception in Production is converted by the framework to a bare 500 with no body. Domain meaning (409, 404) is lost, and the response is not machine-readable. Observed in Production environment, before the fix:

```
GET /api/fail/stock    -> 500, Content-Length: 0
GET /api/fail/boom     -> 500, Content-Length: 0
GET /api/fail/missing  -> 500, Content-Length: 0   (a 404 meant as a 404!)
GET /api/nosuchroute   -> 404, Content-Length: 0
```

**Answer:** the contract is `application/problem+json` for every non-2xx response, with `status`, `title`, a `detail` that is shown only for errors the client is allowed to read (4xx), and a `traceId`. Unexpected 500s get a generic title and no `detail`: no exception message, no stack, no connection string. Mapping: `NotFoundException` to 404, `StockException` to 409, anything else to 500 plus an error-level log entry that includes the exception.

```csharp
public class ApiExceptionHandler(IProblemDetailsService problems, ILogger<ApiExceptionHandler> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (404, "Resource not found"),
            StockException    => (409, "Insufficient stock"),
            _                 => (500, "An unexpected error occurred")
        };
        if (status == 500) log.LogError(ex, "Unhandled exception for {Path}", ctx.Request.Path);
        ctx.Response.StatusCode = status;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx,
            Exception = ex,
            ProblemDetails = { Status = status, Title = title, Detail = status < 500 ? ex.Message : null }
        });
    }
}

// Program.cs
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = c =>
    c.ProblemDetails.Extensions["traceId"] = Activity.Current?.Id ?? c.HttpContext.TraceIdentifier);
builder.Services.AddExceptionHandler<ApiExceptionHandler>();
// ...
app.UseExceptionHandler();   // early in the pipeline
app.UseStatusCodePages();    // bare 404/405/... become problem+json too
```

```
request --> [ExceptionHandler] --> [Routing] --> [MVC action]
               ^   |                                  |
               |   | exception ---------------------- +
               |   v
         IExceptionHandler  --> maps type -> status -> ProblemDetails (JSON)
               |
               +--> log (with traceId) for 500s only

response without a body (404, 405, 502) --> [StatusCodePages] --> ProblemDetails (JSON)
```

Observed after the fix (Production environment):

```
GET /api/fail/stock   -> 409 application/problem+json
 {"type":".../rfc9110#section-15.5.10","title":"Insufficient stock","status":409,"detail":"Only 2 copies of 'Dune' left, 5 requested.","traceId":"00-c4ce..."}
GET /api/fail/boom    -> 500 application/problem+json
 {"type":".../rfc9110#section-15.6.1","title":"An unexpected error occurred","status":500,"traceId":"00-0d73..."}
GET /api/fail/missing -> 404 ... "detail":"Order 77 does not exist."
GET /api/nosuchroute  -> 404 application/problem+json  {"title":"Not Found","status":404,"traceId":"00-7323..."}
```

The 500 body contains no `hunter2`. The server log still contains the full exception (including that message), which is where it belongs; the secret in the message itself is a separate bug (exception messages should not include credentials) that you also file. Support now asks the user for the `traceId` from the response and searches the logs for it.

**Why the alternatives fail:**
- try/catch in every action: duplicated, easy to forget in one action, and it does not cover failures outside actions (binding, routing, other middleware).
- An MVC exception filter: works for controllers only; minimal API endpoints and middleware failures bypass it.
- Turning on the Developer Exception Page everywhere "for debugging": leaks stack traces, paths and messages to any caller.

**Trade-offs:** exception-driven control flow costs more than returning a result for expected business outcomes (a thrown exception is far more expensive than a return value; measure before using it on a hot path). Making `detail` visible for 4xx means exception messages for those types become part of the public contract and must be written for end users, not developers.

**Common mistakes:**
- Calling `UseExceptionHandler` after other middleware, so their exceptions are not caught.
- Returning 200 with an error body.
- Putting `ex.ToString()` or `ex.Message` into `detail` for the generic 500.
- Logging the exception at every layer so one failure produces five log entries.

**Follow-up twist:** the client wants a stable machine-readable error code ("seats_unavailable") besides the human title. Where does it go? In an extension member of the problem object (for example `errorCode`), set by the handler from the exception type; clients branch on `status` and `errorCode`, and `title` and `detail` stay free to change wording.

</details>

---

### Scenario 3.8: The customer who was charged twice

**Level:** Advanced
**Concepts:** idempotency key, unique constraint, request fingerprint, replay, 422, atomic commit
**Time to attempt:** 20-40 min

**Situation**
`POST /api/orders` creates an order. The mobile app uses a flaky 3G connection with a 10-second timeout and retries automatically on timeout. Last week the server committed an order, the response was lost, the app retried, and the customer got two identical orders. Logs show 1 to 2 percent of order requests are retried, and during a promotion of 600 orders per hour that is about 6 to 12 duplicate orders every hour (600 x 1% to 2%). Support refunds them by hand. A second symptom: a double-click on "Pay" sends two requests within 20 milliseconds, both are processed at the same time.

**Your task**
1. Explain why `POST` is not safe to retry as designed, and why a "check if an identical order exists" query before inserting does not solve the double-click case.
2. Design the Idempotency-Key mechanism: who generates the key, what is stored, what happens for (a) a repeat with the same body, (b) the same key with a different body, (c) two simultaneous requests with the same key.
3. Decide how the order and the key are stored so a crash cannot leave one without the other.

<details>
<summary>Hints (try first without opening)</summary>

- Which component can generate a key that survives a retry: the server or the client?
- A database unique constraint is the only arbiter that works across concurrent requests and several API instances.
- If the key row and the order row are written in one transaction, the loser of a race fails on the key row and nothing else is committed.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** an unsafe retry is a protocol problem (the client cannot know if the first attempt succeeded). A "select then insert" duplicate check fails under concurrency: both requests run the select before either inserts, both see nothing, both insert. The arbiter must be an atomic operation in the database.

```
Client                    API                          Database
  | POST + Key K            |                              |
  |------------------------>| BEGIN                        |
  |                         | INSERT order                 |
  |                         | INSERT key K  (PK)  -------->|  committed together
  |      (response lost) X<-| COMMIT <--------------------- |
  | POST + Key K (retry)    |                              |
  |------------------------>| SELECT key K  --> found      |
  |<------ 201 same order --| (header Idempotent-Replayed) |
  |                         |                              |
  | two concurrent K:       |                              |
  | req 1: INSERT key K ------------------------> wins     |
  | req 2: INSERT key K ------------------------> 23505 unique violation, rolls back its order,
  |                         |  then loads K and replays req 1's result                         |
```

**Answer:** the client generates a UUID per user intent ("this payment button press") and sends it as the `Idempotency-Key` header, reusing it on every retry of that intent. The server stores `(key, hash of request body, order id)` with the key as the primary key. Behaviours, all observed:

- No header: `400` problem details "Idempotency-Key header is required".
- First request with key `k-1`: `201` and `Location: .../api/idem/orders/1001`.
- Same key and body again: `201`, the same `Location` (order 1001), plus `Idempotent-Replayed: true`.
- Same key with a different body (`total` 99 instead of 30): `422` "Idempotency-Key was already used with a different request body".
- Eight parallel requests with key `k-par`: all eight returned `201`, and the table contains exactly one order for that customer.

```csharp
[HttpPost]
public async Task<IActionResult> Create([FromHeader(Name = "Idempotency-Key")] string? key, CreateOrderRequest req)
{
    if (string.IsNullOrWhiteSpace(key))
        return Problem(statusCode: 400, title: "Idempotency-Key header is required");

    var hash = Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(req)));
    var saved = await db.Idempotency.Include(r => r.Order).FirstOrDefaultAsync(r => r.Key == key);
    if (saved is not null) return Replay(saved, hash);

    var order = new Order { CustomerEmail = req.CustomerEmail, Total = req.Total, CreatedAt = DateTime.UtcNow };
    db.Idempotency.Add(new IdempotencyRecord { Key = key, RequestHash = hash, Order = order });
    try
    {
        await db.SaveChangesAsync();   // order + key row commit together or not at all
    }
    catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
    {
        db.ChangeTracker.Clear();      // the losing request's pending order is discarded
        saved = await db.Idempotency.Include(r => r.Order).FirstAsync(r => r.Key == key);
        return Replay(saved, hash);
    }
    return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
}

private IActionResult Replay(IdempotencyRecord saved, string hash)
{
    if (saved.RequestHash != hash)
        return Problem(statusCode: 422, title: "Idempotency-Key was already used with a different request body");
    Response.Headers["Idempotent-Replayed"] = "true";
    return CreatedAtAction(nameof(Get), new { id = saved.OrderId }, saved.Order);
}
```

The `SaveChanges` call wraps both inserts in one transaction, so a crash leaves neither or both. In the racing case the second transaction blocks on the unique index entry until the first commits, then fails with SQLSTATE 23505 and its own order insert is rolled back, so no duplicate order exists even for a moment after commit.

**Why the alternatives fail:**
- "Look for an identical order in the last minute": has the race described above, and wrongly blocks a customer who really wants the same book twice.
- Generating the key on the server: the retry is a new request and would get a new key.
- An in-memory `ConcurrentDictionary` of seen keys: lost on restart and not shared between instances, so a retry that lands on another server creates a duplicate.
- Deduplicating by body hash alone (without a key): two intentionally identical purchases would collapse into one.

**Trade-offs:** an extra table that grows (delete rows after about 24 hours with a background job), an extra lookup per POST, and clients must send the header. Storing only the order id and rebuilding the response means a replay shows the current order state rather than a byte-for-byte copy of the first response; storing the full response body fixes that at the cost of more storage.

**Common mistakes:**
- Treating the unique violation as a 500 instead of a replay.
- Not comparing the body hash: a client bug that reuses a key for different data silently returns the wrong order.
- Doing the key check and the insert in separate transactions.

**Follow-up twist:** the order handler also calls an external payment provider. Does the database transaction protect it? No: an external call cannot be rolled back with your transaction. Pass your idempotency key (or a derived one) to the provider so that a retry of your request makes the provider return the first charge instead of charging again, and record the provider's result after the call.

</details>

---

### Scenario 3.9: What does Accept: application/xml return?

**Level:** Advanced
**Concepts:** content negotiation, `Accept` and q-values, `ReturnHttpNotAcceptable`, XML formatter, `[Produces]`
**Time to attempt:** 10-20 min

**Situation**
A partner integrates with your bookstore API using an XML parser. Their requests carry `Accept: application/xml`. Your API was created with `AddControllers()` and nothing else. The partner reports "your API crashes our parser at 3 a.m.", about 400 failed calls per hour. You are asked to predict the behaviour of the API under three configurations and decide which one you ship. The controller returns a list of two books and a second endpoint is decorated with `[Produces("application/json")]`.

```csharp
public record BookDto(int Id, string Title);

[ApiController, Route("api/books")]
public class BooksController : ControllerBase
{
    [HttpGet]
    public List<BookDto> List() => [new(1, "Dune"), new(2, "Emma")];

    [HttpGet("json-only"), Produces("application/json")]
    public List<BookDto> JsonOnly() => [new(1, "Dune")];
}
```

Configurations: (1) default; (2) `options.ReturnHttpNotAcceptable = true`; (3) option 2 plus `AddXmlSerializerFormatters()`.

**Your task**
1. For `GET /api/books` with each of these `Accept` values predict the status and `Content-Type` under configuration 1 and 2: none, `application/xml`, `text/html`, `*/*`, `application/xml, application/json;q=0.5`.
2. Predict what `application/xml` returns under configuration 3 with the record above, and what you must change for XML to work.
3. Decide which configuration to ship and justify. What does `[Produces]` add?

<details>
<summary>Hints (try first without opening)</summary>

- When no formatter matches the `Accept` header, the default behaviour is to fall back to the first formatter that can write the type, not to fail.
- `*/*` and a missing header both mean "anything".
- `XmlSerializer` has requirements for the types it serializes; look at the record's constructors.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** ASP.NET Core selects an output formatter by intersecting the `Accept` list (ordered by q-value, default 1) with formatters able to write the return type. If nothing matches and `ReturnHttpNotAcceptable` is false, it still writes the response with the first writer that can handle the object. The partner receives JSON where it asked for XML, and its XML parser fails.

**Answer:** all observed.

Configuration 1 (default): every request returns `200` with `application/json; charset=utf-8`, including `application/xml` and `text/html`. The `json-only` endpoint with `application/xml` also returns `200` JSON.

Configuration 2 (`ReturnHttpNotAcceptable = true`):

| Accept | Result |
|---|---|
| (none) | 200 application/json |
| `application/xml` | 406 Not Acceptable, empty body |
| `text/html` | 406 |
| `*/*` | 200 application/json |
| `application/xml, application/json;q=0.5` | 200 application/json (the second choice is the only one available) |
| `/json-only` with `application/xml` | 406 |

Configuration 3 with the record `BookDto(int Id, string Title)`: `Accept: application/xml` still returns `406` (with the XML formatter registered, the 406 body is itself `application/problem+xml`, re-checked in this evaluation). The XML formatter exists, but `XmlSerializer` needs a public parameterless constructor and a positional record has none, so the formatter reports it cannot write the type. After changing the DTO to a class with settable properties:

```csharp
public class BookDto { public int Id { get; set; } public string Title { get; set; } = ""; }
```

observed results: none gives JSON; `application/xml` gives `<ArrayOfBookDto xmlns:xsi=... ><BookDto><Id>1</Id><Title>Dune</Title></BookDto>...`; `application/xml, application/json;q=0.5` gives XML; `application/json, application/xml;q=0.9` gives JSON; `application/json;q=0.2, application/xml;q=0.9` gives XML; `text/html` gives 406; `/json-only` with `application/xml` still gives 406 because `[Produces]` restricts that action to JSON.

```
Accept header ----> parse + sort by q ----> for each media type:
                                               is there a formatter that
                                               (a) supports the type and
                                               (b) CanWriteResult for this object?
                          yes --> write it, Content-Type = that type
                          none --> ReturnHttpNotAcceptable ? 406 : fall back to first formatter (JSON)
```

Decision: ship configuration 2 (JSON only, `ReturnHttpNotAcceptable = true`) unless the partner is a contract you want to honour. A clear 406 tells the partner immediately that the API does not speak XML, instead of a successful-looking response in the wrong format. If XML is a real requirement, ship configuration 3 with XML-capable DTO classes.

**Why the alternatives fail:**
- Leaving the default: the failure moves to the client at parse time with a confusing message, and your own monitoring shows only 200s.
- Adding `AddXmlSerializerFormatters()` and keeping records: the partner gets 406 anyway, and only a test that sends the header would catch it.
- Using `[Produces("application/json")]` alone: it fixes the output type for that action but, as seen in configuration 1, it does not by itself produce a 406 for a client that asked for XML; the 406 comes from `ReturnHttpNotAcceptable`.

**Trade-offs:** strict mode breaks clients that send an unusual `Accept` (for example only `text/plain`), so keep `*/*` behaviour and tell integrators. Supporting XML doubles the surface you test (every DTO must serialize in both formats and error bodies differ).

**Common mistakes:**
- Assuming that no matching formatter returns an error.
- Reading the `Content-Type` of the request when negotiating the response. They are independent: `Content-Type` describes what the client sent, `Accept` what it wants back.
- Forgetting that error bodies (`problem+json`) are negotiated too.

**Follow-up twist:** a mobile team asks for CSV on one endpoint. Do you add a global CSV formatter? Prefer a dedicated route or query option (`/orders/export.csv`) returning a `FileResult` for a single-purpose export, rather than adding a formatter that every action then negotiates with.

</details>

---

### Scenario 3.10: Renaming a field that 40 apps depend on

**Level:** Expert
**Concepts:** breaking vs additive change, URL versioning, header and media-type alternatives, `Deprecation` and `Sunset` headers, shared service layer
**Time to attempt:** 20-40 min

**Situation**
Your bookstore's `GET /catalog` returns `{"id":1,"title":"Dune","price":9.5}`. The business now sells in several currencies and wants `price` to become an object: `{"amount":9.5,"currency":"USD"}`. There are 40 partner and mobile clients. Analytics shows that about 15 percent of mobile installs are on app versions that are never updated automatically, and two partners release only twice a year. The backend team proposes: "just change the field, we will tell everybody". You have to propose a plan that keeps old clients working and still lets the new field ship next sprint.

**Your task**
1. Classify these changes as breaking or non-breaking for a JSON client: adding a field, removing a field, renaming a field, changing `price` from a number to an object, adding an enum value, making an optional field required.
2. Decide between: additive change only, URL versioning (`/api/v2/...`), header versioning, or media-type versioning. Justify your choice for this case, and say when your answer would be different.
3. Show the two controllers, how they share logic, and how clients learn that v1 is going away.

<details>
<summary>Hints (try first without opening)</summary>

- A client that deserializes into a fixed type breaks when a number becomes an object, but usually ignores extra fields.
- Can you give new clients what they need without touching what old clients read?
- Versions multiply test and support cost. Which approach creates the fewest versions that need to live at the same time?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** classification first, because it decides whether a new version is needed at all.

**Answer:** _(1)_ adding a field: non-breaking (clients are expected to ignore unknown fields; make that part of your published contract). Removing, renaming: breaking. Changing a type (number to object): breaking. Adding an enum value: breaking for clients that switch exhaustively on known values, so document that enums can grow and clients must have a default branch. Making an optional field required: breaking for request bodies (old clients omit it).

**Answer (2): decision.** First choice: do not version. Add a new field next to the old one (`"price": 9.5` stays, plus `"priceDetail": {"amount":9.5,"currency":"USD"}`). That is non-breaking and ships next sprint; old clients never notice. Version only when the old shape cannot coexist, for instance if `price` must disappear or change meaning. If you must break it, use URL versioning (`/api/v1/catalog`, `/api/v2/catalog`) because: the version is visible in logs, dashboards, rate limits and gateways; it can be tried from a browser or `curl` and cached by URL; and routing needs no custom code. Header or media-type versioning (`Accept: application/vnd.shop.v2+json`) keeps URLs clean and is closer to REST purism, but versions are invisible in logs and links, caches must vary on the header, and clients and testers make more mistakes. Use media-type versioning when the same URL must serve many representation versions to sophisticated clients (public hypermedia APIs).

```
 clients v1 -------> /api/v1/catalog --\
 (old apps)           [CatalogV1Controller]   \
                      adds Deprecation/Sunset   +--> shared domain/service layer
 clients v2 -------> /api/v2/catalog --/            (one set of business rules,
 (new apps)           [CatalogV2Controller]          one database)
                      maps to V2 DTOs
```

**Answer (3):** observed. Two thin controllers with different DTOs over the same data; v1 carries deprecation headers:

```csharp
public record CatalogItemV1(int Id, string Title, decimal Price);
public record Money(decimal Amount, string Currency);
public record CatalogItemV2(int Id, string Title, Money Price);

public class DeprecatedAttribute(string sunset, string successor) : ActionFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext c)
    {
        c.HttpContext.Response.Headers["Deprecation"] = "true";
        c.HttpContext.Response.Headers["Sunset"] = sunset;
        c.HttpContext.Response.Headers["Link"] = $"<{successor}>; rel=\"successor-version\"";
    }
}

[ApiController, Route("api/v1/catalog"), Deprecated("Wed, 31 Mar 2027 00:00:00 GMT", "/api/v2/catalog")]
public class CatalogV1Controller(ShopDb db) : ControllerBase
{
    [HttpGet]
    public async Task<List<CatalogItemV1>> List() =>
        await db.Books.AsNoTracking().OrderBy(b => b.Id).Select(b => new CatalogItemV1(b.Id, b.Title, b.Price)).ToListAsync();
}

[ApiController, Route("api/v2/catalog")]
public class CatalogV2Controller(ShopDb db) : ControllerBase
{
    [HttpGet]
    public async Task<List<CatalogItemV2>> List() =>
        await db.Books.AsNoTracking().OrderBy(b => b.Id).Select(b => new CatalogItemV2(b.Id, b.Title, new Money(b.Price, "USD"))).ToListAsync();
}
```

Observed: `GET /api/v1/catalog` returns `[{"id":1,"title":"Dune","price":9.5},...]` with headers `Deprecation: true`, `Sunset: Wed, 31 Mar 2027 00:00:00 GMT` and `Link: </api/v2/catalog>; rel="successor-version"`. `GET /api/v2/catalog` returns `[{"id":1,"title":"Dune","price":{"amount":9.5,"currency":"USD"}},...]`. (`Sunset` is a documented HTTP header, RFC 8594. The exact value format of `Deprecation` was revised in a later RFC to carry a date instead of `true`; check the current specification before you standardise it. That detail is from documentation, not from this lab.)

You then track v1 traffic per client (route and user agent in the logs), contact the partners who still call v1 as the sunset date nears, and delete the v1 controller after the date.

**Why the alternatives fail:**
- "Change it and notify everyone": 15 percent of mobile installs and two slow partners break on the day of deployment, and some never see the notice.
- A `v1`/`v2` query string (`?api-version=2`) with a default of "latest": clients that do not send it break at the next release. The default must be the oldest supported version, or the version must be required.
- Copying the whole service layer per version: every bug fix then has to be made twice. Only the DTOs and mapping differ between versions.

**Trade-offs:** every live version costs tests, documentation, and monitoring. Fix the policy up front (for example, at most two versions live, 6 to 12 months notice). The additive route avoids all of that but leaves a legacy field forever, so `price` becomes technical debt you can only remove in a later versioned release.

**Common mistakes:**
- Versioning the whole API for one changed endpoint, forcing clients to move everything.
- Changing the meaning of a field without changing its name or type (a silent breaking change that no compiler or schema diff notices).
- Removing a version without telemetry showing that nobody calls it.

**Follow-up twist:** a v1 client also POSTs orders and the order handler now needs a currency. How do you keep v1 POSTs working? The v1 controller supplies a default currency in its mapping to the shared command object; the shared service always works in the new model, and old shapes are translated at the edge.

</details>

---

### Scenario 3.11: Two clerks, one price

**Level:** Expert
**Concepts:** lost update, optimistic concurrency, `ETag`, `If-Match`, 412, 428, PostgreSQL `xmin`
**Time to attempt:** 20-40 min

**Situation**
A warehouse admin screen edits product prices. Two clerks open the same product (price 20) at 09:00. Clerk A sets 25 and saves at 09:02. Clerk B, who still sees 20 on screen, changes the product's price to 15 and saves at 09:05. B's save silently overwrites A's change, and nobody knows A's update ever happened. It happens about twice a month and each time causes wrong prices on the website for a day. The endpoint today is:

```csharp
[HttpPut("{id:int}")]
public async Task<IActionResult> UpdatePrice(int id, UpdatePriceRequest r)
{
    var p = await db.Products.FindAsync(id);
    if (p is null) return NotFound();
    p.Price = r.Price;
    await db.SaveChangesAsync();
    return NoContent();
}
```

**Your task**
1. Explain precisely why this code loses A's update even though EF Core and the database are working correctly.
2. Design the protocol: how does the client prove what version it edited, what does the server return when it does not match, and what happens when the client sends no version at all?
3. Implement it with PostgreSQL. Decide between the `xmin` system column and a dedicated version column, and justify.

<details>
<summary>Hints (try first without opening)</summary>

- Which values does EF put in the `WHERE` clause of the `UPDATE` when no concurrency token is configured?
- HTTP already has validators for "this representation": `ETag` on responses and `If-Match` on requests.
- Checking the version in C# and then saving leaves a gap between the check and the write.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the update is `UPDATE products SET price = 15 WHERE id = 1`. Nothing says "only if the row is still what B read". Two sequential writes both succeed; the second is a last-write-wins overwrite. Server-side `FindAsync` loads the row at 09:05, after A's save, so even a re-read inside the request would not tell B's intent apart from A's.

**Answer:** make the version part of the contract. The GET returns an `ETag` identifying the row version; the PUT must send it back as `If-Match`. The server puts the client's version into the `WHERE` clause of the update, so the check and the write are one atomic statement. Mapping `xmin` (the transaction id that last changed the row) as a row-version concurrency token works in Npgsql:

```csharp
// entity
public uint Version { get; set; }   // mapped to xmin
// DbContext
b.Entity<Product>().Property(p => p.Version).HasColumnName("xmin").HasColumnType("xid").IsRowVersion();
```

```csharp
[HttpGet("{id:int}")]
public async Task<ActionResult<Product>> Get(int id)
{
    var p = await db.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    if (p is null) return NotFound();
    Response.Headers.ETag = ETagOf(p.Version);          // e.g. "798"
    return p;
}

[HttpPut("{id:int}")]
public async Task<IActionResult> UpdatePrice(int id, UpdatePriceRequest r)
{
    if (!Request.Headers.TryGetValue("If-Match", out var ifMatch))
        return Problem(statusCode: 428, title: "If-Match header is required");
    if (!uint.TryParse(ifMatch.ToString().Trim('"'), out var version))
        return Problem(statusCode: 400, title: "Malformed If-Match");

    var p = await db.Products.FindAsync(id);
    if (p is null) return NotFound();
    db.Entry(p).Property(x => x.Version).OriginalValue = version; // compare against what the CLIENT saw
    p.Price = r.Price;
    try { await db.SaveChangesAsync(); }
    catch (DbUpdateConcurrencyException)
    {
        return Problem(statusCode: 412, title: "The product changed since you read it", detail: "Re-fetch and retry.");
    }
    Response.Headers.ETag = ETagOf(p.Version);
    return NoContent();
}
```

Observed sequence (both clerks read `ETag: "798"`):

```
PUT with If-Match: "NOPE"   -> 400 Bad Request
PUT without If-Match         -> 428 Precondition Required
A: PUT price 25, If-Match "798" -> 204 No Content, ETag: "802"
B: PUT price 15, If-Match "798" -> 412 Precondition Failed
   {"title":"The product changed since you read it","status":412,"detail":"Re-fetch and retry."}
GET -> {"id":1,"name":"Desk lamp","price":25,"version":802}
```

A's price survives and B is told to reload. The ETag value is opaque to clients (the jump from 798 to 802 is just transaction ids being consumed); they only echo it back.

```
 Clerk A            Clerk B            API / database
   | GET  -> ETag 798   |                    |
   |                    | GET -> ETag 798    |
   | PUT If-Match 798 --------------------->| UPDATE ... WHERE id=1 AND xmin=798  (1 row)  -> 204, ETag 802
   |                    | PUT If-Match 798 ->| UPDATE ... WHERE id=1 AND xmin=798  (0 rows) -> 412
   |                    | GET -> ETag 802, price 25: B decides again
```

**Why the alternatives fail:**
- Comparing `p.Version == version` in C# and then saving: another transaction can commit between the comparison and the update. The check must be inside the `UPDATE`'s `WHERE`.
- Returning 409 instead of 412: 409 is acceptable for many APIs, but 412 is the status defined for failed preconditions and matches the `If-Match` mechanism, so generic HTTP clients and proxies understand it.
- A row lock (`SELECT ... FOR UPDATE`) held while the clerk edits: the lock would live as long as a human thinks, blocking everyone else and leaking if the browser closes.

**Trade-offs:** `xmin` costs no extra column or migration, but it is PostgreSQL-specific, it changes on any update of the row (even one that writes the same values), and it is not meaningful after a dump and restore (your ETags change, which only invalidates caches). A dedicated integer or GUID version column is portable and under your control; you increment it yourself or by trigger. Making `If-Match` mandatory (428) is stricter and safer; optional `If-Match` keeps old clients working but leaves the hole open for them.

**Common mistakes:**
- Putting the version in the response body only and never sending it back; a client that forgets it then overwrites.
- Replacing the original value with the freshly loaded one (the default behaviour without the `OriginalValue` line), which compares the database to itself and never conflicts.
- Using a timestamp column with second precision as the version: two edits in the same second look equal.

**Follow-up twist:** the product list page is cached by browsers. Can the same ETag also save bandwidth? Yes, for GET: the client sends `If-None-Match` with the stored ETag and the server answers 304 Not Modified with no body if it still matches. The same value serves cache validation on reads and optimistic concurrency on writes.

</details>

---

### Scenario 3.12: Moving to minimal APIs and losing validation

**Level:** Expert
**Concepts:** minimal API validation, `AddValidation`, endpoint filters, regression tests, nullability vs validation
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking service is being migrated from controllers to minimal APIs for startup time and brevity. The booking endpoint was migrated last week. Since then the database shows appointments with an empty patient name and a duration of minus 5 minutes, and a nightly job that computes slot ends crashed with an exception. The request type has DataAnnotations; the old controller returned a 400 for such input. Reviewers say "the DTO is unchanged, so validation must be unchanged". The new code:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
var app = builder.Build();
var appointments = new List<BookAppointment>();

app.MapPost("/api/appointments", (BookAppointment req) =>
{
    appointments.Add(req);
    return Results.Created($"/api/appointments/{appointments.Count}", req);
});

public record BookAppointment(
    [Required, StringLength(80)] string PatientName,
    [Range(1, 480)] int DurationMinutes,
    [EmailAddress] string? ContactEmail);
```

**Your task**
1. Predict the status codes for three posts: `{"patientName":"","durationMinutes":-5,"contactEmail":"nope"}`, `{"patientName":"Ann","durationMinutes":30}`, and `{"durationMinutes":30}`. What ends up in the list?
2. Explain why the attributes stopped working, and choose between: enable the framework's validation support, write an endpoint filter, or validate by hand in each handler. Justify.
3. Describe how you would make sure it never regresses silently.

<details>
<summary>Hints (try first without opening)</summary>

- `[ApiController]` is a controllers feature. Who runs validation in a minimal API?
- Is the attribute metadata still on the type? Is anything reading it?
- What kind of test would have caught this in the pull request?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** controllers get automatic validation from MVC model binding plus `[ApiController]`. Minimal APIs have no such pipeline by default: the parameter is deserialized and passed straight in. The DataAnnotations stay on the type, but nothing evaluates them until you register validation.

**Answer:** observed without validation registered. Request 1 returns `201` with the invalid object echoed back. Request 2 returns `201`. Request 3 (no `patientName`) returns `201` and the stored body has `"patientName":null`, even though the C# type says non-nullable, because the JSON deserializer does not enforce nullability. All three are appended, and the list count is 3.

Fix with the built-in validation (available from .NET 10):

```csharp
builder.Services.AddValidation();   // reads DataAnnotations on endpoint parameters
builder.Services.AddProblemDetails();
```

Observed afterwards:

```
{"patientName":"","durationMinutes":-5,"contactEmail":"nope"} -> 400
 {"title":"One or more validation errors occurred.","status":400,
  "errors":{"PatientName":["The PatientName field is required."],
            "DurationMinutes":["The field DurationMinutes must be between 1 and 480."],
            "ContactEmail":["The ContactEmail field is not a valid e-mail address."]}}
{"patientName":"Ann","durationMinutes":30}   -> 201
{"durationMinutes":30}                       -> 400 {"errors":{"PatientName":["The PatientName field is required."]}}
list count = 1
```

The error body has the same shape as the controller version, so the client does not change.

Decision: use `AddValidation()` because the rules already exist as attributes, it keeps one error shape across controllers and minimal APIs during a gradual migration, and nobody has to remember to call it per endpoint. Choose an endpoint filter (or a library such as FluentValidation wired into a filter) if rules depend on several fields or on services such as the database, which attributes express badly.

```
before:  JSON --> deserialize --> handler (attributes ignored)
after:   JSON --> deserialize --> [validation: DataAnnotations] --invalid--> 400 ProblemDetails
                                              |
                                              +--valid--> handler
```

**Regression protection:** write an integration test with `WebApplicationFactory` that posts the invalid body and asserts 400 and the field names, and one that posts a valid body and asserts 201. These tests would have failed in the migration pull request. Also add a rule to the migration checklist: "for each endpoint, compare status codes and error bodies for invalid input between old and new" (this is the contract that matters, not the DTO).

**Why the alternatives fail:**
- Assuming unchanged DTO means unchanged behaviour: the DTO describes rules, the pipeline enforces them. Moving pipelines moved the enforcement away.
- Validating by hand in each handler (`if (string.IsNullOrEmpty(...)) return Results.BadRequest(...)`): works, but is easy to forget on the next endpoint (the bug just happened) and drifts away from the controller's error format.
- Trusting nullable annotations (`string` without `?`) as validation: observed above, a missing property arrives as `null`.

**Trade-offs:** DataAnnotations express simple per-property rules; complex conditional or cross-field rules, or rules that need a service such as the database, still need a filter or a library. Validation adds some work to every request with a body; measure it if it matters.

**Common mistakes:**
- Writing only a unit test of the handler (it calls the method directly, bypassing binding and validation) instead of an HTTP-level test.
- Putting `[Required]` on a value type such as `int` and thinking it checks for missing input (see Scenario 3.3).
- Fixing the data but not the endpoint: cleaning the bad rows without re-enabling validation means they come back tomorrow.

**Follow-up twist:** half the endpoints are still controllers during the migration, and error bodies must match between them. How do you check? Add one shared test that posts the same invalid payload to a controller endpoint and a minimal endpoint, and asserts identical status and identical set of `errors` keys. Differences in key casing or `traceId` extensions are the usual surprises.

</details>

---

**Topic 3 summary: patterns to remember**
- Never expose or bind EF entities at the API boundary. A response DTO is an allow-list for output, a request DTO is an allow-list for input; both stop leaks and overposting by construction.
- Status codes carry meaning: 201 with `Location` for creation, 204 for success with no body, 400 for malformed input, 404 for a missing resource, 409 and 412 for state conflicts. Never return 200 with an error body, and never turn "not found" into an empty success.
- Validation attributes only work if something runs them (`[ApiController]` in controllers, `AddValidation()` in minimal APIs); value types never fail `[Required]`, so use ranges, `required` or nullable types, and test the 400 over HTTP.
- Use one error contract everywhere: `IExceptionHandler` plus `AddProblemDetails` plus `UseStatusCodePages`, with a `traceId`, domain-friendly 4xx detail, and no internals in a 500.
- Cap everything a client can ask for (`pageSize`, sort fields, filters). Use whitelists for identifiers, parameters for values, and keyset paging when depth or consistency matters.
- Make unsafe operations retry-safe with an idempotency key stored under a unique constraint in the same transaction as the work; make updates safe with `ETag` and `If-Match` checked in the `WHERE` of the update.
- Evolve by adding, not by changing: a new field is free, a renamed or retyped field needs a new version. Prefer URL versioning, share the service layer, announce with `Deprecation` and `Sunset`, and remove versions only after telemetry says they are unused.
- Negotiate on purpose: by default an unmatched `Accept` still gets JSON; turn on 406 if you want a clear failure, and remember that XML needs classes with parameterless constructors.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Replace an entity-returning, entity-binding endpoint with request and response DTOs and correct status codes (3.1-3.4) | [ ] | [ ] |
| Build paging, filtering and sorting that is capped, ordered, and injection-safe (3.5, 3.6) | [ ] | [ ] |
| Set up the global error contract and an idempotent, concurrency-safe write (3.7, 3.8, 3.11) | [ ] | [ ] |
| Predict content negotiation, plan a non-breaking API change, and keep validation when moving to minimal APIs (3.9, 3.10, 3.12) | [ ] | [ ] |


---

## Topic 4: Authentication, Authorization and API Security

> **What this topic trains:** configuring JWT bearer authentication correctly, deciding between roles, policies and resource-based checks, and closing the classic API holes (IDOR, mass assignment, weak hashing, leaked secrets, bad CORS, missing rate limits).
>
> Verified with .NET SDK 11.0.100 targeting `net10.0` (runtime 10.0.15), `Microsoft.AspNetCore.Authentication.JwtBearer` 10.0.15, `Microsoft.Extensions.Identity.Core` 10.0.15, `Microsoft.IdentityModel.JsonWebTokens` 8.19.2. Every outcome shown below was observed by running a throwaway minimal-API lab (real Kestrel host, real HTTP calls); no database is needed for this topic, so the in-memory dictionaries stand in for repositories.

**Skills checklist** (what you should be able to do after this topic)
- [ ] Explain the difference between 401 and 403 and predict which one an endpoint returns.
- [ ] Hash and verify passwords with a slow, salted algorithm and plan for rehashing.
- [ ] Keep signing keys and connection strings out of source control and fail fast when they are missing.
- [ ] Spot and fix an IDOR (broken object-level authorization) in an endpoint.
- [ ] Prevent mass assignment by binding to purpose-built DTOs.
- [ ] Predict how JWT claims map to `User` and `IsInRole`, and configure `MapInboundClaims`, `RoleClaimType` and `NameClaimType` correctly.
- [ ] Choose between roles, policies and resource-based authorization, and write an `AuthorizationHandler<TRequirement, TResource>`.
- [ ] Choose JWT validation settings (issuer, audience, lifetime, `ClockSkew`, algorithms) and explain what each one blocks.
- [ ] Design refresh-token rotation with reuse detection and hashed storage.
- [ ] Order the middleware pipeline correctly for CORS, authentication, authorization and rate limiting, and partition rate limits by the real client address.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 4.1 | Which status code: 401 or 403? | Beginner | Authentication vs authorization, `[Authorize(Roles)]`, status codes |
| 4.2 | The "secure" login that hashes with SHA-256 | Beginner | Password hashing, salt, work factor, `PasswordHasher<T>`, rehash |
| 4.3 | The signing key in the repository | Beginner | Secrets, user-secrets, environment variables, options validation, key length |
| 4.4 | Reading other people's orders | Intermediate | IDOR, ownership filter, 404 vs 403, claim lookup |
| 4.5 | The user who made themselves admin | Intermediate | Mass assignment, over-posting, DTOs |
| 4.6 | Roles that exist in the token but not in the app | Intermediate | Claim mapping, `MapInboundClaims`, `RoleClaimType`, `NameClaimType` |
| 4.7 | Editors may only edit their own documents | Advanced | Roles vs policies vs resource-based authorization, `IAuthorizationService` |
| 4.8 | Expired tokens that still work | Advanced | `ValidateLifetime`, `ClockSkew`, short-lived tokens, revocation trade-offs |
| 4.9 | Designing refresh tokens that survive theft | Advanced | Refresh rotation, token families, reuse detection, hashed storage |
| 4.10 | "CORS error" in the browser, 401 in the logs | Expert | CORS, middleware order, preflight, credentials rule |
| 4.11 | Throttling logins behind a reverse proxy | Expert | Rate limiting, partitioning, forwarded headers, brute force arithmetic |
| 4.12 | One token, many services | Expert | Audience validation, signing algorithm, `alg=none`, token confusion |

---

### Scenario 4.1: Which status code: 401 or 403?

**Level:** Beginner
**Concepts:** authentication vs authorization, `[Authorize(Roles = ...)]`, 401 vs 403, `WWW-Authenticate`
**Time to attempt:** 5-10 min

**Situation**
An online bookstore API exposes `GET /admin/report`, restricted to the `Admin` role. JWT bearer authentication is configured and validates issuer, audience, lifetime and signature. The endpoint is mapped like this:

```csharp
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/admin/report", () => "secret report")
   .RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" });
```

The mobile team calls it four ways: (1) with no `Authorization` header, (2) with the header `Bearer garbage`, (3) with a valid, unexpired token whose role claim is `Customer`, (4) with a valid token whose role claim is `Admin`. The front-end developer wants to show "Please sign in" on one status and "You do not have access" on another.

**Your task**
1. Predict the status code for each of the four calls.
2. Which two of the calls should lead the UI to show "Please sign in", and which should show "You do not have access"?
3. Decide: should the API return 404 instead of 403 for case 3 to hide that the endpoint exists? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- 401 is about "who are you?"; 403 is about "I know who you are, but no".
- Does the garbage token count as "authenticated"?
- Hiding an endpoint with 404 only helps if the URL itself is secret; ask whether it is.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Authentication runs first and builds a `ClaimsPrincipal` from the token. If no valid identity results, the challenge produces 401. If an identity exists but fails the authorization requirement (role), the forbid result produces 403. A token that fails validation (bad format, wrong signature, expired) is the same as no identity.

```
request
  |
  v
UseAuthentication  --- no/invalid token --> principal is anonymous
  |                                              |
  v                                              v
UseAuthorization --- requirement fails? ---+-- anonymous  -> 401 (Challenge)
                                           +-- identified -> 403 (Forbid)
  |
  v (passes)
endpoint -> 200
```

**Answer:** observed output from the lab:

```
no token                           -> 401  WWW-Authenticate: Bearer
garbage token                      -> 401  WWW-Authenticate: Bearer error="invalid_token"
valid, role Customer               -> 403
valid, role Admin                  -> 200 secret report
```

The UI shows "Please sign in" (and routes to login) for cases 1 and 2, "You do not have access" for case 3. Case 4 succeeds. Decision on 404: keep 403 for a role-protected admin route. The route name is not a secret (it is in the front-end bundle and API docs), so 404 gains nothing and makes debugging harder. 404-for-forbidden is worth it only for per-record resources where the existence of the record is itself sensitive (see Scenario 4.4).

**Why the alternatives fail:**
- "Return 403 for everything unauthenticated": the client cannot tell an expired session from a missing permission, so it never redirects to login.
- "Return 401 for a wrong role": 401 tells clients to retry with credentials, so a well-behaved client loops on re-login even though a new token would not help.
- "Return 404 for every denied request": breaks monitoring (real missing routes and real denials look the same) and does not protect a guessable URL.

**Trade-offs:** distinct 401/403 leaks that the route exists, which is acceptable for non-secret routes. It buys correct client behaviour (refresh the token on 401, show an error on 403).

**Common mistakes:**
- Swapping the two codes in custom exception handlers (`UnauthorizedAccessException` mapped to 401 when the user was already authenticated).
- Calling `UseAuthorization()` before `UseAuthentication()` (wrong order): every protected call then returns 401 even with a valid token (re-checked in this review). Leaving both calls out of a `WebApplication` is different: the host adds the authentication middleware itself when authentication services are registered, and a valid token got 200 with only `UseAuthorization()` present.
- Treating a malformed token as a server error (500) instead of letting the middleware produce 401.

**Follow-up twist:** a valid token has no `role` claim at all and the endpoint uses `[Authorize]` without roles. What happens? It returns 200: `[Authorize]` only requires an authenticated user. Only the role requirement adds the 403 path.

</details>

---

### Scenario 4.2: The "secure" login that hashes with SHA-256

**Level:** Beginner
**Concepts:** password hashing, salt, work factor, `PasswordHasher<T>`, rehash on login
**Time to attempt:** 10-20 min

**Situation**
A library-card service stores passwords like this:

```csharp
static string Hash(string password) =>
    Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).ToLower();

// register:  user.PasswordHash = Hash(dto.Password);
// login:     if (user.PasswordHash == Hash(dto.Password)) ...
```

A copy of the `Users` table (12,000 rows) leaks. Two members, Mia and Noah, have the same password. The security reviewer says "this will be cracked in an afternoon". You must replace the scheme without forcing all 12,000 users to reset their passwords on the same day.

**Your task**
1. Name three concrete weaknesses in the code above. Use the output of hashing the same password twice to support one of them.
2. Replace it with ASP.NET Core's `PasswordHasher<TUser>` and show how verification and migration work.
3. Decide how to migrate existing SHA-256 hashes. Justify the approach against "force a reset for everyone".

<details>
<summary>Hints (try first without opening)</summary>

- What two users with the same password look like in the table.
- A fast hash is a feature for file checksums and a bug for passwords.
- At login you briefly hold the plaintext password, which is the only moment you can rehash.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** weaknesses: (1) no salt, so identical passwords give identical hashes and precomputed tables work; (2) SHA-256 is designed to be fast, so an attacker tests huge numbers of guesses per second; (3) no way to raise the cost later because no parameters are stored; (4) the `==` string compare is not constant-time (minor). Observed:

```
sha256(pw) #1: f52fbd32b2b3b86ff88ef6c490628285f482af15ddcb29541f94bcf526a3f6c7
sha256(pw) #2: f52fbd32b2b3b86ff88ef6c490628285f482af15ddcb29541f94bcf526a3f6c7
```

Speed difference (dev laptop, approximate): 5,000 SHA-256 hashes took about 8 ms, so about 625,000 per second per core (5,000 / 0.008 s). All 8-character lowercase passwords are 26^8 = about 2.09 x 10^11 candidates, which is about 334,000 s (roughly 3.9 days) on one core, and minutes on a GPU. The Identity hasher took about 100 ms per verification here (5 verifications in 546 ms, including JIT warm-up), so about 10 guesses per second per core: the same search would need about 2.09 x 10^10 s, roughly 660 years on one core. The cost ratio is about 62,500 times.

**Answer:**

```csharp
using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<object>();     // use your User type in a real app
var user = new object();

string stored = hasher.HashPassword(user, "hunter2");        // salted, versioned, PBKDF2
var result = hasher.VerifyHashedPassword(user, stored, "hunter2");
// PasswordVerificationResult.Success | Failed | SuccessRehashNeeded
```

Observed output (two hashes of the same password differ, parameters are embedded):

```
hasher #1: AQAAAAIAAYagAAAAEA34B4e+trMj4k81SStU5DRr5pK/6RY9rMtxCgxpfAOJTEp3KZCuLVqfmcRUpQ1nYw==
hasher #2: AQAAAAIAAYagAAAAELBRaIdc+pCx9xpG+MK7t8LfpLpfwInLS0m4fTO1JvjESGesIPLzIgzAHoE7wkYr3w==
verify right: Success
verify wrong: Failed
format=1 prf=2 iterations=100000 saltBytes=16 totalBytes=61
old 10k-iteration hash checked by default hasher: SuccessRehashNeeded
```

Decoding the header: format marker 1 (v3), PRF 2 (HMAC-SHA512), 100,000 iterations, 16-byte random salt. (From documentation: current OWASP guidance for PBKDF2-HMAC-SHA512 is 210,000 iterations; raise `PasswordHasherOptions.IterationCount` if you follow it, and existing hashes then verify as `SuccessRehashNeeded`.) Migration without a forced reset (lazy, wrap-and-upgrade):

```csharp
// login
if (user.HashVersion == 0)                         // legacy SHA-256 row
{
    if (user.PasswordHash != LegacySha256(dto.Password)) return Fail();
    user.PasswordHash = hasher.HashPassword(user, dto.Password);   // upgrade now
    user.HashVersion = 1;
}
else
{
    var r = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
    if (r == PasswordVerificationResult.Failed) return Fail();
    if (r == PasswordVerificationResult.SuccessRehashNeeded)
        user.PasswordHash = hasher.HashPassword(user, dto.Password);
}
await db.SaveChangesAsync();
```

For accounts that never log in again, you can also wrap the old hash offline (`PBKDF2(SHA256(pw))`) so the leaked-style hashes become slow immediately, and store a version flag to apply the same wrapping at login. The reviewer's immediate risk (the leaked copy) is only reduced for users who log in or are wrapped, so do the offline wrap first.

**Why the alternatives fail:**
- "Add a salt to SHA-256": fixes the identical-hash problem but not the speed problem; still tens of thousands of times cheaper to attack.
- "Encrypt the passwords with AES": reversible, so whoever steals the table usually steals the key from the same server; hashing is one-way by design.
- "Force everyone to reset today": heavy support load, phishing opportunity ("click to reset"), and users on holiday are locked out; lazy upgrade plus an offline wrap gets the same security faster for active users.

**Trade-offs:** about 100 ms of CPU per login on the server (approximate, hardware dependent). That is the point, but it limits login throughput per core (about 10 per second), so login endpoints need rate limiting (Scenario 4.11) or they become a CPU denial-of-service vector.

**Common mistakes:**
- Rolling your own `Rfc2898DeriveBytes` code with a hard-coded low iteration count or a fixed salt.
- Ignoring `SuccessRehashNeeded`, so the cost never increases.
- Logging the plaintext password during login debugging.

**Follow-up twist:** you also want a server-side "pepper" (a secret mixed in). Is it worth it? It helps only if the database leaks but the application secret does not; keep it in a secret store, never in the same database, and remember that rotating it needs the same lazy-upgrade path.

</details>

---

### Scenario 4.3: The signing key in the repository

**Level:** Beginner
**Concepts:** secrets management, user-secrets, environment variables, options validation, HMAC key length
**Time to attempt:** 10-20 min

**Situation**
A ticketing API signs JWTs with HS256. A junior developer committed this file to a public repository 40 days ago:

```json
{
  "ConnectionStrings": { "Default": "Host=db;Database=tickets;Username=app;Password=Sup3rS3cret!" },
  "Jwt": { "Key": "secret", "Issuer": "https://auth.example.test" }
}
```

Today a security scanner flags it. You also notice that the same code, with the key `"secret"`, was copied into the staging and production deployments. The team lead asks you to (a) contain the incident, (b) make sure this cannot happen again, and (c) make the application refuse to start if the key is missing or silly.

**Your task**
1. List the order of actions for containing the incident. Why is deleting the file from the latest commit not enough?
2. Decide where the key and connection string should live in development, in CI and in production, and how ASP.NET Core reads them.
3. Write startup validation that fails fast on a missing or placeholder key. What does a too-short HS256 key do on its own?

<details>
<summary>Hints (try first without opening)</summary>

- Anyone who cloned the repository in the last 40 days still has the key.
- Configuration providers are layered: later sources override earlier ones.
- Environment variables use `__` for the `:` separator.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the key and database password must be treated as compromised the moment they were public. Anyone with the key can mint tokens with any claims (including `role: Admin`), and anyone with the connection string and network access can read data. History rewriting does not un-leak copies.

**Answer:**

Containment order: (1) rotate the database password and the JWT key first (new key from a cryptographic random generator, at least 32 random bytes); (2) deploy so the new key is live, which invalidates every previously issued token, including forged ones; (3) review logs and data for suspicious tokens or access during the 40 days; (4) only then clean the repository history and add secret scanning. Cleaning first, or deleting the file only in a new commit, achieves nothing because the secret stays in history and in clones.

Where secrets live:

```
dev machine : dotnet user-secrets (stored outside the repo, per user)
CI          : pipeline secret variables injected as environment variables
production  : environment variables or a secret store (vault / cloud secret manager)
repo        : appsettings.json holds placeholders only
```

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "$(openssl rand -base64 48)"
# production, same setting through environment variable (double underscore for the colon):
export Jwt__Key="..."
```

Observed: environment variable `Jwt__Key` is read as `Jwt:Key`, and command-line arguments override both:

```
Jwt:Key from env  : from-environment-variable-0123456789abcdef
Jwt:Issuer from cli: https://auth.example.test
```

Fail-fast validation:

```csharp
builder.Services.AddOptions<JwtSettings>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .Validate(s => Encoding.UTF8.GetByteCount(s.Key ?? "") >= 32 && s.Key != "CHANGE-ME",
              "Jwt:Key must be a real secret of at least 32 bytes")
    .ValidateOnStart();

class JwtSettings { public string? Key { get; set; } }
```

With the placeholder `CHANGE-ME` the host refuses to start:

```
startup: OptionsValidationException: Jwt:Key must be a real secret of at least 32 bytes
```

And the key `"secret"` is rejected by the library itself when signing:

```
short key: ArgumentOutOfRangeException: IDX10653: The encryption algorithm 'HS256' requires a key size of at least '128' bits. Key 'Null', is of size: '48'. (Parameter 'key')
```

(That 128-bit message is only the first check a 6-byte key trips. Re-checked in this review with the same library version: 16, 20 and 31 byte keys are also rejected for HS256, with `IDX10720: ... the key size must be greater than: '256' bits`, and a 32-byte key is accepted. So 32 bytes = 256 bits is the real floor for HS256, which is why the validation above requires it.)

**Why the alternatives fail:**
- "Delete the file and force-push": clones, forks, CI caches and the scanner's own copy keep the secret.
- "Encrypt appsettings.json in the repo": the decryption key then becomes the secret you must protect, same problem one level up.
- "Put the key in a hard-coded constant": it ends up in the compiled assembly, which is also easy to read.

**Trade-offs:** rotating the JWT key logs out every user and breaks in-flight tokens; that is the correct cost of an incident. Supporting two keys during a normal rotation (old for validation, new for signing) avoids forced logouts but needs `IssuerSigningKeys` plus a `kid` header.

**Common mistakes:**
- Putting the real secret in `appsettings.Development.json` because "it is only dev" and committing it.
- Logging the full configuration at startup (secrets appear in log aggregation).
- Using the same key in dev, staging and production, so a dev laptop leak compromises production.

**Follow-up twist:** staging and production must verify each other's tokens during a migration. Use asymmetric signing (RS256/ES256): the issuer keeps the private key, other services get only the public key, so a verifier leak cannot mint tokens.

</details>

---

### Scenario 4.4: Reading other people's orders

**Level:** Intermediate
**Concepts:** IDOR (insecure direct object reference), ownership filter, 404 vs 403, claim lookup
**Time to attempt:** 10-20 min

**Situation**
A bookstore API returns an order by id. Customers are authenticated with JWTs whose subject (`sub`) is the customer id. A support engineer notices in the access log that customer `alice` (id `alice`) called `GET /v1/orders/2`, and order 2 belongs to `bob`. Order ids are sequential integers. The endpoint is:

```csharp
app.MapGet("/v1/orders/{id:int}", (int id) =>
        orders.TryGetValue(id, out var o) ? Results.Ok(o) : Results.NotFound())
   .RequireAuthorization();
```

Authentication is configured with `MapInboundClaims = false` (so `sub` stays `sub`). About 400,000 orders exist and the log shows 3,100 consecutive-id requests from one token in ten minutes.

**Your task**
1. Explain why `RequireAuthorization()` here does not stop this attack and name the vulnerability class.
2. Fix the endpoint so a customer can only read their own orders, and say what it returns for someone else's order.
3. Decide between returning 403 or 404 for another customer's order, and decide whether switching to GUID ids is a sufficient fix.

<details>
<summary>Hints (try first without opening)</summary>

- `RequireAuthorization()` only proves the caller is logged in, not that the row is theirs.
- Where do you get the caller's id from: the URL, the body, or the token?
- Could the ownership check be part of the query itself?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the endpoint is authenticated but not authorized per object. This is IDOR (broken object-level authorization, the top item of the OWASP API Security list). Any logged-in user can enumerate ids. The identity of the owner must come from the validated token and be enforced when the data is fetched.

**Answer:**

```csharp
app.MapGet("/v2/orders/{id:int}", (int id, ClaimsPrincipal user) =>
{
    var me = user.FindFirstValue("sub");
    var o = orders.Values.FirstOrDefault(x => x.Id == id && x.OwnerId == me);
    return o is null ? Results.NotFound() : Results.Ok(o);
}).RequireAuthorization();
```

With EF Core the same rule is part of the SQL, never a post-fetch `if`:

```csharp
var order = await db.Orders
    .Where(o => o.Id == id && o.CustomerId == me)
    .SingleOrDefaultAsync(ct);
```

Observed:

```
v1 alice reads bob's order         -> 200 {"id":2,"ownerId":"bob","total":99.90}
v2 alice reads bob's order         -> 404
v2 alice reads missing order       -> 404
v2 alice reads own order           -> 200 {"id":1,"ownerId":"alice","total":25.00}
```

Decision: return 404 for other people's orders. A 403 confirms "order 2 exists and is someone else's", which still lets an attacker enumerate valid ids and learn volume. With 404, a foreign order and a nonexistent order look identical. GUID ids make guessing infeasible (a random UUID has 122 random bits), but they are not authorization: ids leak through emails, logs, referrer headers and shared links, so the ownership filter stays.

```
GET /orders/2  (token sub=alice)
   |
   +--> v1: SELECT * FROM orders WHERE id = 2            -> bob's row, returned  (BUG)
   +--> v2: SELECT * FROM orders WHERE id = 2
                                  AND customer_id = 'alice' -> no row -> 404
```

**Why the alternatives fail:**
- "Take `customerId` as a query parameter and compare to the token": works only if every call remembers the check; the id from the client is untrusted input and the filter should use the token directly.
- "Hide the ids with GUIDs": reduces guessing but any leaked id still works; defense in depth, not the fix.
- "Check ownership in the front end": the attacker calls the API directly.

**Trade-offs:** one extra predicate per query (negligible with an index on `customer_id, id`). Returning 404 makes some support debugging harder; log the denied attempt server-side (with caller id and requested id) so you keep the signal.

**Common mistakes:**
- Using the wrong claim name. If `MapInboundClaims` is left at its default, `sub` is renamed to `ClaimTypes.NameIdentifier` and `FindFirstValue("sub")` returns null, so every owner comparison fails (Scenario 4.6). We hit this during verification: before setting `MapInboundClaims = false`, the legitimate owner got 404 for their own order.
- Fixing only GET and forgetting PUT, DELETE and nested routes (`/orders/{id}/items`).
- Checking ownership of the parent but not of the child ids supplied in the body.

**Follow-up twist:** admins must read any order. Add the role check next to the ownership check in one place (a policy or a repository method taking `ownerFilter: null` for admins), and log admin reads; do not copy the logic into each endpoint.

</details>

---

### Scenario 4.5: The user who made themselves admin

**Level:** Intermediate
**Concepts:** mass assignment (over-posting), request DTOs, trust boundaries
**Time to attempt:** 10-20 min

**Situation**
A clinic-booking API has a public registration endpoint. A developer binds the request body straight to the persistence model to save code:

```csharp
class AppUser
{
    public string Email { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public bool IsAdmin { get; set; }          // set by an admin console only
}

app.MapPost("/v1/users", (AppUser u) => { users.Add(u); return Results.Ok(u); });
```

A penetration tester registers with this body and then opens the admin console:

```json
{"email":"eve@example.test","displayName":"Eve","isAdmin":true}
```

Of 9,500 registrations last month, 14 have `IsAdmin = true` and nobody can say which were legitimate.

**Your task**
1. Predict what the endpoint returns for the tester's request and what is stored.
2. Fix the endpoint. Which properties may the client control?
3. Decide how to audit the 14 existing admins and how to make this class of bug harder to write again.

<details>
<summary>Hints (try first without opening)</summary>

- The JSON binder fills every public settable property whose name matches.
- A request model should list exactly what the caller is allowed to send.
- Think about a database-level or review-level guard for privileged columns.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** model binding copies any matching JSON property onto the entity, including privileged ones. This is mass assignment (over-posting). The trust boundary is the request body; it must map onto a type that has only client-controlled fields.

**Answer:** observed output of the vulnerable and the fixed endpoints with the same attack body:

```
POST /v1/users {"email":"eve@example.test","displayName":"Eve","isAdmin":true}
   -> 200 {"email":"eve@example.test","displayName":"Eve","isAdmin":true}
POST /v2/users {"email":"eve@example.test","displayName":"Eve","isAdmin":true}
   -> 200 {"email":"eve@example.test","displayName":"Eve"}
stored: eve@example.test admin=True | eve@example.test admin=False
```

Fix:

```csharp
record RegisterDto(string Email, string DisplayName);    // no IsAdmin, no Id

app.MapPost("/v2/users", (RegisterDto d) =>
{
    var u = new AppUser { Email = d.Email, DisplayName = d.DisplayName, IsAdmin = false };
    users.Add(u);
    return Results.Ok(new { u.Email, u.DisplayName });   // response DTO too
});
```

The unknown `isAdmin` property is silently ignored by System.Text.Json (by default). If you want the API to reject unexpected members, enable `UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow` for that DTO or globally, so a probing client gets a 400 instead of silence.

Auditing: the privileged flag should be changed only through a dedicated admin-only command that writes an audit row (who, when, old value, new value). For the 14 existing admins: compare against the admin-console audit trail or the ticket history; any admin without a matching grant is demoted and their sessions revoked; check what those accounts did. Prevention: never use entities as request or response types, review DTO-vs-entity in code review, and add a test that posts `isAdmin: true` to registration and asserts it is stored as false.

**Why the alternatives fail:**
- "Block the word `isAdmin` in a filter": attackers rename (`IsAdmin`, other privileged fields such as `role`, `balance`, `emailVerified`); a deny-list never finishes.
- "Hide the field in the UI": the attacker uses curl.
- "Mark the property `[JsonIgnore]` on the entity": works for this field but couples the persistence model to one serialization rule, and the next privileged field is a new chance to forget; an explicit DTO is allow-list by construction.

**Trade-offs:** more types and mapping code (a few lines each; a mapper library or hand-written mapping both work). You gain a stable API contract independent of the schema.

**Common mistakes:**
- Using a DTO for requests but returning the entity (leaks `PasswordHash` and flags).
- Reusing one DTO for create and update, so an update endpoint accepts fields only allowed at creation.
- Partial update (`PATCH`) handlers that copy every provided property by reflection.

**Follow-up twist:** the same DTO is used for "update my profile" and "admin updates user". Split them: the admin DTO may include `Role`, the self-service DTO must not, and the admin endpoint is protected by a policy independent of the DTO.

</details>

---

### Scenario 4.6: Roles that exist in the token but not in the app

**Level:** Intermediate
**Concepts:** claim mapping, `MapInboundClaims`, `RoleClaimType`, `NameClaimType`, `User.IsInRole`
**Time to attempt:** 10-20 min

**Situation**
An identity provider issues tokens with short claim names: `sub`, `name` and `role`. The payload of the token used by testers is:

```json
{ "sub": "u-42", "name": "Ana", "role": "Admin", "iss": "https://auth.example.test", "aud": "bookstore-api", "exp": 1796060000 }
```

The API is configured with the default JWT bearer settings (only `TokenValidationParameters` for issuer, audience, key). It has these endpoints:

```csharp
app.MapGet("/admin", () => "ok").RequireAuthorization(new AuthorizeAttribute { Roles = "Admin" });
app.MapGet("/whoami", (ClaimsPrincipal u) => new {
    name = u.Identity?.Name,
    nameId = u.FindFirstValue(ClaimTypes.NameIdentifier),
    sub = u.FindFirstValue("sub"),
    isAdmin = u.IsInRole("Admin") });
```

A teammate, to be "explicit", then sets `RoleClaimType = "role"` in `TokenValidationParameters`, and suddenly `GET /admin` returns 403 for the same token.

**Your task**
1. Predict the `/whoami` JSON and the `/admin` status with the default configuration.
2. Explain why adding `RoleClaimType = "role"` makes `/admin` return 403.
3. Decide on one configuration that makes claims behave predictably and write it. Which of the two mapping modes would you choose, and why?

<details>
<summary>Hints (try first without opening)</summary>

- The inbound handler can rename some well-known short claim names to long .NET claim types.
- After renaming, the claim called `role` no longer exists under that name.
- `Identity.Name` reads the claim named by `NameClaimType`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** by default `JwtBearerOptions.MapInboundClaims` is `true`, so the handler rewrites some short JWT claim names: `sub` becomes `ClaimTypes.NameIdentifier`, and `role` becomes `ClaimTypes.Role`. The default `RoleClaimType` is `ClaimTypes.Role`, so with default settings roles "just work" by accident. Setting `RoleClaimType = "role"` makes `IsInRole` look for a claim literally named `role`, which no longer exists after mapping, so every role check fails.

**Answer:** observed with the default configuration:

```
claims seen by server -> ["aud=bookstore-api","iss=https://auth.example.test","exp=...","iat=...","nbf=...",
  "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier=u-42",
  "name=Ana",
  "http://schemas.microsoft.com/ws/2008/06/identity/claims/role=Admin"]
whoami                -> {"name":null,"nameId":"u-42","sub":null,"isAdmin":true}
GET /admin            -> 200 ok
RoleClaimType=role, GET /admin -> 403
```

Note: `name` is NOT renamed, so `User.Identity.Name` is null (the default `NameClaimType` is the long `ClaimTypes.Name`), while `sub` and `role` are renamed. Predictable configuration:

```csharp
.AddJwtBearer(o =>
{
    o.MapInboundClaims = false;                          // keep claim names exactly as in the token
    o.TokenValidationParameters = new TokenValidationParameters
    {
        // issuer, audience, key, lifetime ...
        NameClaimType = "name",
        RoleClaimType = "role"
    };
});
```

Observed with that configuration:

```
claims: ["aud=...","iss=...","exp=...","iat=...","nbf=...","sub=u-42","name=Ana","role=Admin"]
whoami -> {"name":"Ana","sub":"u-42","isAdmin":true}
GET /admin -> 200 ok
```

Choice: `MapInboundClaims = false` plus explicit `NameClaimType` and `RoleClaimType`, because the claim names in code then match the token, the documentation of the identity provider, and what you see when you decode the token. The rest of the code uses `FindFirstValue("sub")` and `IsInRole`.

**Why the alternatives fail:**
- "Keep default mapping and set only `RoleClaimType = "role"`": produces the 403 above, because the mapped name is not `role`.
- "Keep default mapping and read `ClaimTypes.NameIdentifier` everywhere": works but hides the fact that tokens from another provider (already long-named) behave differently; you carry the mapping table in your head.
- "Check `User.Claims.Any(c => c.Value == "Admin")`": ignores claim type, so any claim with the value `Admin` (for example a department) would grant access.

**Trade-offs:** switching an existing app to `MapInboundClaims = false` changes every place that reads `ClaimTypes.NameIdentifier`, so grep for all claim lookups and run the auth tests first. In exchange, claim handling stops depending on an internal rename table.

**Common mistakes:**
- Mixing both styles in one codebase, so `sub` lookups return null in some controllers (the ownership check in Scenario 4.4 then silently denies everyone).
- Assuming `Identity.Name` is filled from `name` or `sub`.
- Roles sent as a JSON array in the token: each array element becomes its own claim, which works with `IsInRole`; a single comma-separated string does not.

**Follow-up twist:** the provider puts roles inside a nested object (`realm_access.roles`). Map them in `OnTokenValidated` (or a claims transformation) into plain `role` claims once, rather than parsing JSON in every handler.

</details>

---

### Scenario 4.7: Editors may only edit their own documents

**Level:** Advanced
**Concepts:** roles vs policies vs resource-based authorization, `IAuthorizationService`, `AuthorizationHandler<TRequirement, TResource>`, 404 vs 403
**Time to attempt:** 20-40 min

**Situation**
A publishing platform has roles `Editor` and `Admin`. The rule: an editor may edit only documents they own; an admin may edit any document. The first version was written with roles only:

```csharp
app.MapPut("/docs/{id:int}", (int id) => ...).RequireAuthorization(new AuthorizeAttribute { Roles = "Editor,Admin" });
```

Any editor can now edit any of the 60,000 documents. The team proposes three fixes: (A) one role per document owner, (B) a named policy `"CanEdit"` using only claims, (C) resource-based authorization that evaluates the loaded document. They also want the check reusable in services that are not controllers.

**Your task**
1. Explain why neither roles (A) nor claims-only policies (B) can express "owns this document".
2. Choose an approach and implement it with `IAuthorizationService`. Show the requirement and handler.
3. Decide the HTTP result for (i) owner, (ii) other editor, (iii) admin, (iv) missing document, and justify the order of "load" and "authorize".

<details>
<summary>Hints (try first without opening)</summary>

- A policy handler running before the endpoint has not loaded the document yet.
- `IAuthorizationService.AuthorizeAsync(user, resource, requirement)` takes the resource.
- Missing documents and forbidden documents should not be distinguishable for the wrong caller (see 4.4), but here the editor role is widely held; weigh it.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** roles and claims are properties of the user only. Ownership is a relation between the user and a specific record, so the decision needs the loaded resource. ASP.NET Core supports this with resource-based authorization: the endpoint loads the resource, then asks `IAuthorizationService`.

```
 request PUT /docs/7
     |
     v
 [authentication]  -> who is the caller? (claims)
     |
     v
 load document 7   -> not found? 404
     |
     v
 AuthorizeAsync(user, doc, DocOwnerRequirement)
     |                       |
     |            handler: Admin role OR sub == doc.OwnerId
     v
 Succeeded -> edit, 200        Failed -> 403
```

**Answer:**

```csharp
record Doc(int Id, string OwnerId, string Title);

class DocOwnerRequirement : IAuthorizationRequirement { }

class DocOwnerHandler : AuthorizationHandler<DocOwnerRequirement, Doc>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext ctx, DocOwnerRequirement req, Doc doc)
    {
        if (ctx.User.IsInRole("Admin") || ctx.User.FindFirstValue("sub") == doc.OwnerId)
            ctx.Succeed(req);
        return Task.CompletedTask;
    }
}

// registration
builder.Services.AddSingleton<IAuthorizationHandler, DocOwnerHandler>();

// endpoint
app.MapPut("/docs/{id:int}", async (int id, IAuthorizationService authz, ClaimsPrincipal user) =>
{
    if (!docs.TryGetValue(id, out var doc)) return Results.NotFound();
    var r = await authz.AuthorizeAsync(user, doc, new DocOwnerRequirement());
    return r.Succeeded ? Results.Ok($"edited {doc.Title}") : Results.Forbid();
}).RequireAuthorization();
```

Observed (roles read from a `role` claim with `MapInboundClaims = false`):

```
alice edits her doc      -> 200 "edited Draft A"
alice edits bob's doc    -> 403
admin edits bob's doc    -> 200 "edited Draft B"
alice edits missing doc  -> 404
```

Decision on results: owner 200, admin 200, other editor 403, missing 404. Here 403 is acceptable because the platform's documents are listed and visible (existence is not a secret); where existence is sensitive (private orders, Scenario 4.4), return 404 for both. Load first, then authorize, because the decision needs the resource. Keep a role-only `RequireAuthorization` on the endpoint as a cheap pre-filter if you want, but never as the only check.

**Why the alternatives fail:**
- "One role per owner" (A): thousands of roles, in the token, stale the moment a document changes owner.
- "Policy with `RequireClaim` only" (B): cannot see the document. A policy can read route values via `HttpContext` and query the database itself, but that duplicates loading, couples the handler to routing and cannot be reused from a service.
- "Check inline with `if (doc.OwnerId != user.Id) return Forbid()` in each action": works until one action forgets; the handler is one tested, shared rule.

**Trade-offs:** the authorization call is explicit in the endpoint, so a forgotten call is a silent hole (it is not enforced by the framework). Mitigate with a test per mutating endpoint ("another editor gets 403") and by pushing the call into a service method that always takes the `ClaimsPrincipal`.

**Common mistakes:**
- Authorizing before loading and using `doc.OwnerId` from the request body (the client controls it).
- Registering the handler as scoped but injecting it into a singleton, or not registering it (the call then fails every request because no handler succeeds).
- Using `Results.Unauthorized()` instead of `Forbid()` for a logged-in user.

**Follow-up twist:** the list endpoint must return only documents the caller may edit, from 60,000 rows. You cannot call the handler per row efficiently; push the same rule into the query (`Where(d => isAdmin || d.OwnerId == me)`) and keep the handler for single-resource operations, with a test that proves the two agree.

</details>

---

### Scenario 4.8: Expired tokens that still work

**Level:** Advanced
**Concepts:** `ValidateLifetime`, `ClockSkew`, short-lived access tokens, revocation trade-offs
**Time to attempt:** 20-40 min

**Situation**
A warehouse API issues 15-minute access tokens. A security test shows that a token captured and replayed 4 minutes after expiry is still accepted. Meanwhile support insists that "log out" must stop a stolen token immediately, and the mobile team says disabling skew caused random 401s on phones with wrong clocks. The current setup is:

```csharp
new TokenValidationParameters
{
    ValidateLifetime = true,      // ClockSkew not set
    // issuer, audience, key ...
}
```

Server and issuer share an NTP-synchronised clock; phones do not (clock drift of one to three minutes is common).

**Your task**
1. Predict the result of presenting a token that expired 60 seconds ago, and one that expired 10 minutes ago, with the current settings and with `ClockSkew = TimeSpan.Zero`.
2. Explain why the replay was accepted and compute the longest time a 15-minute token can be used with the default settings.
3. Decide how to satisfy "logout must stop the token now": which approach, and what does it cost? Justify keeping or reducing `ClockSkew`.

<details>
<summary>Hints (try first without opening)</summary>

- Default `ClockSkew` is a documented 5 minutes, applied to expiry.
- Whose clock does the lifetime check use: the token holder's or the server's?
- A stateless token cannot be recalled without some server-side state.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `ValidateLifetime` compares `exp` against the server clock plus `ClockSkew`; the default skew is 5 minutes, deliberately generous for clock differences between issuer and verifiers. The phones' clocks do not matter for validation (the server checks), they matter only if the client decides locally that the token is expired. So skew can be reduced because the issuer and verifier clocks are synchronised.

**Answer:** observed:

```
-- ClockSkew default (5 min)
expired 60 s ago     -> 200 ok
expired 10 min ago   -> 401  WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '...'"
-- ClockSkew Zero
expired 60 s ago     -> 401  WWW-Authenticate: Bearer error="invalid_token", error_description="The token expired at '...'"
expired 10 min ago   -> 401  ...
```

Longest usable time with defaults: 15 min lifetime + 5 min skew = 20 minutes (a one-third longer window). The "4 minutes after expiry" replay is inside that 5-minute skew. Recommended settings: `ClockSkew = TimeSpan.FromSeconds(30)` (or zero when issuer and API run on synchronised servers), with the phone clocks handled by the client refreshing on 401 rather than trusting its own clock.

For immediate logout, choose by risk:

| Approach | Effect | Cost |
|---|---|---|
| Short access token (5 min) plus refresh token, delete refresh on logout | Stolen access token dies in at most 5 min | One refresh call per 5 min; remaining window is not zero |
| Token `jti` deny-list checked in `OnTokenValidated` | Immediate per-token revocation | A cache/DB lookup per request; list must live as long as the token's remaining life |
| Per-user "tokens valid after" timestamp compared with `iat` | Immediate revoke of all of a user's tokens | A lookup per request (cacheable for seconds) |

Decision: short access tokens (about 10 minutes) with refresh rotation (Scenario 4.9) for normal logout, plus a per-user "valid after" stamp checked from a small in-memory cache for the cases that must be immediate (password change, account disabled, detected theft). A full deny-list for every token is rarely worth it.

```csharp
o.Events = new JwtBearerEvents
{
    OnTokenValidated = async ctx =>
    {
        var userId = ctx.Principal!.FindFirstValue("sub");
        var iat = long.Parse(ctx.Principal.FindFirstValue("iat")!);
        var validAfter = await stamps.GetValidAfterAsync(userId!);   // cached
        if (iat < validAfter) ctx.Fail("token revoked");
    }
};
```

(The `OnTokenValidated` snippet is a design sketch; the lifetime and skew behaviour above is what was measured.)

**Why the alternatives fail:**
- "Disable `ValidateLifetime` and rely on the client": a thief never presents an expired token voluntarily; tokens would live forever.
- "Keep a 5-minute skew and 15-minute token": a replay window of 20 minutes, and a stolen token cannot be revoked by logout.
- "Make tokens 1 minute long with no refresh": constant re-login, and the user-facing cost is far larger than the risk reduced.

**Trade-offs:** revocation reintroduces state to a stateless scheme; each lookup adds latency and a dependency (use a short-lived cache and accept a few seconds of delay). Shorter tokens increase issuer load; for 20,000 active users with 10-minute tokens that is 20,000 / 600 s = about 33 refresh calls per second at steady state, each one cheap compared with a password check.

**Common mistakes:**
- Setting `ClockSkew` to zero on a farm whose servers are not time-synchronised, causing random 401s.
- Putting long lifetimes (days) in access tokens "because refresh is complicated".
- Revoking on logout only in the client (deleting the token locally) and calling it done.

**Follow-up twist:** a user changes their password; existing tokens must stop working. Update the "valid after" stamp to now; any token with `iat` before it fails, and no deny-list entry per token is needed.

</details>

---

### Scenario 4.9: Designing refresh tokens that survive theft

**Level:** Advanced
**Concepts:** refresh-token rotation, token families, reuse detection, hashed storage, grace of design
**Time to attempt:** 20-40 min

**Situation**
A ticketing app issues 10-minute access tokens and a refresh token valid for 14 days so that 250,000 monthly users stay signed in. Today the refresh token is a random string stored in plaintext in a `RefreshTokens` table and can be reused any number of times. A database dump last week exposed the table. Product wants "stay signed in" kept, but security wants: a stolen refresh token must stop working quickly, and the server must notice when a token is stolen.

**Your task**
1. Design the refresh flow: what is stored, in what form, and what happens on each refresh call.
2. Describe what the server does when a refresh token is presented a second time. Walk through a theft scenario step by step.
3. Decide whether to store the refresh token as plaintext, encrypted, or hashed, and which hash. Justify, noting why the password-hashing advice of Scenario 4.2 differs here.

<details>
<summary>Hints (try first without opening)</summary>

- Each refresh issues a brand-new refresh token and marks the old one used.
- If both the thief and the real user hold copies, one of them will present an already-used token.
- A 256-bit random token cannot be brute-forced, which changes which hash is appropriate.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a refresh token is a bearer credential with long life, so treat it like a password: store only a hash, rotate on every use, link every token in a chain to a family, and treat reuse of a used token as evidence of theft.

```
login -> family F1 : T1 (active)

legit refresh:  T1 -> mark T1 used, issue T2 (active)         family F1: T1 used, T2 active

thief has copy of T1:
   thief presents T1 -> T1 already USED -> revoke ALL tokens of F1
   legit user presents T2 -> family revoked -> 401 -> user logs in again
```

**Answer:** a runnable core of the logic:

```csharp
class RefreshService
{
    record Row(string Family, string Hash, string User, bool Used);
    readonly List<Row> rows = new();
    readonly HashSet<string> revoked = new();
    static string H(string t) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(t)));

    public string Issue(string user) => Add(Guid.NewGuid().ToString("N"), user);

    string Add(string family, string user)
    {
        var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));   // 256 random bits
        rows.Add(new Row(family, H(token), user, false));                          // store only the hash
        return token;                                                              // returned once
    }

    public string? Refresh(string token)
    {
        var i = rows.FindIndex(r => r.Hash == H(token));
        if (i < 0) return null;                                  // unknown
        var row = rows[i];
        if (revoked.Contains(row.Family)) return null;           // family already killed
        if (row.Used) { revoked.Add(row.Family); return null; } // REUSE -> revoke family
        rows[i] = row with { Used = true };
        return Add(row.Family, row.User);                        // rotate
    }
}
```

Observed run:

```
issued t1
refresh t1 -> new token t2
refresh t1 again (stolen copy) -> REJECTED, family revoked
refresh t2 (legit client) -> REJECTED
stored values look like: 469532E1E849A6A6... (sha256, 64 hex chars)
```

(A production version stores rows in a table with a unique index on the hash, uses a transaction or an atomic `UPDATE ... SET used = true WHERE hash = @h AND used = false` returning the row count to avoid a race where two concurrent calls both succeed, and records expiry, creation time and client info.)

Decision on storage: a plain fast hash (SHA-256) of the random token, not plaintext and not a slow password hash. Plaintext means the leaked dump is directly usable (the exact problem). Encryption adds a key that must live on the same server. A slow hash is unnecessary: the token has 256 bits of entropy, so brute force is infeasible regardless of hash speed, while the lookup happens on every refresh and benefits from a cheap, indexable hash. Passwords differ because they have low entropy chosen by humans; that is the only reason to pay for a slow hash.

Cost figures (arithmetic): 250,000 users refreshing every 10 minutes at the same time of day would peak at 250,000 / 600 s = about 417 refreshes per second, worst case; typical is far lower because users are not all active.

**Why the alternatives fail:**
- "Non-rotating refresh token, just hashed": a stolen copy works for 14 days and the server never learns of the theft.
- "Rotate but do not track families": the thief and the user race; whoever refreshes first wins, nobody is alerted, and a stolen chain continues quietly.
- "Make the refresh token a long JWT": self-contained means you cannot revoke it without the same server-side table, and it is larger.

**Trade-offs:** reuse detection can log out an honest user when a mobile app retries a refresh after a lost response (two honest calls with the same token). Mitigate with a short grace window (for example 10 seconds) where the previous token is still accepted once and returns the same successor, or client-side serialisation of refresh calls. It also needs a write per refresh and a cleanup job for expired rows.

**Common mistakes:**
- Returning the refresh token in a URL or logging it.
- Not binding refresh to an absolute lifetime (a chain should still end, for example after 30 days, forcing real re-login).
- Checking "used" and marking it in two separate non-atomic steps.

**Follow-up twist:** "log out of all devices". Revoke every family for the user (one `UPDATE ... WHERE user_id = @u`) and set the user's "tokens valid after" stamp from Scenario 4.8 so existing access tokens stop within the cache window.

</details>

---

### Scenario 4.10: "CORS error" in the browser, 401 in the logs

**Level:** Expert
**Concepts:** CORS, middleware order, preflight (OPTIONS), credentials rule, CORS is not authorization
**Time to attempt:** 20-40 min

**Situation**
A bookstore single-page app at `https://shop.example.test` calls an API on another origin with an `Authorization` header. After a refactor to "secure everything" with a fallback policy, the browser console shows "No 'Access-Control-Allow-Origin' header is present" on every call, even though the CORS policy lists the shop origin. The API logs show `OPTIONS /books -> 401` and then no further requests. The pipeline is:

```csharp
builder.Services.AddAuthorization(o =>
    o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());
builder.Services.AddCors(o => o.AddPolicy("spa", p => p
    .WithOrigins("https://shop.example.test")
    .WithHeaders("Authorization", "Content-Type")
    .WithMethods("GET", "POST")));

app.UseAuthentication();
app.UseAuthorization();
app.UseCors("spa");
app.MapGet("/books", () => "books");
```

A colleague proposes `AllowAnyOrigin().AllowCredentials()` "to make it work", and another says CORS protects the API from attackers.

**Your task**
1. Explain why the browser reports a CORS failure while the server reports 401. What is a preflight request and why does it carry no token?
2. Fix the pipeline and state the observed difference.
3. Decide: is the `AllowAnyOrigin().AllowCredentials()` proposal acceptable? Does CORS protect the API from an attacker's script or curl? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- The browser sends an `OPTIONS` request first for non-simple requests; browsers do not attach credentials to it.
- Middleware runs in the order registered; a middleware that ends the request prevents later ones from running.
- Try running the `AllowAnyOrigin` plus `AllowCredentials` combination and see what the framework says.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a request with an `Authorization` header and a different origin is "non-simple", so the browser first sends an unauthenticated preflight `OPTIONS`. With the fallback policy requiring an authenticated user, authorization rejects the preflight with 401 before the CORS middleware ever runs, so no `Access-Control-Allow-*` headers are added; the browser then reports the missing header, not the 401.

```
browser (shop.example.test)             API
   | OPTIONS /books  (no token)   --->   UseAuthentication (anonymous)
   |                                     UseAuthorization  -> 401, request ends
   | <--- 401, no ACAO header            UseCors never runs
   | console: "No Access-Control-Allow-Origin header"
   | (the real GET is never sent)
```

**Answer:** put CORS before authentication and authorization:

```csharp
app.UseCors("spa");
app.UseAuthentication();
app.UseAuthorization();
```

Observed (same project, only the order changed):

```
CORS last    preflight -> 401, Access-Control-Allow-Origin: (missing)
   GET from evil origin, no token -> 401, ACAO header present: False
CORS first   preflight -> 204, Access-Control-Allow-Origin: https://shop.example.test
   GET from evil origin, no token -> 401, ACAO header present: False
```

Now the preflight answers 204 with the allow headers, the browser sends the real call with the token, and authentication then applies normally. A request from a non-allowed origin gets no `Access-Control-Allow-Origin` header (so the browser would block its script from reading the response), and without a token the API still answers 401.

Decision on the proposal: reject it. The framework refuses it at runtime:

```
AnyOrigin+Credentials: InvalidOperationException: The CORS protocol does not allow specifying a wildcard (any) origin and credentials at the same time. Configure the CORS policy by listing individual origins if credentials needs to be supported.
```

The workaround of echoing back whatever `Origin` arrives (a common hack) is worse: it lets any website's script use a visitor's cookies against the API. List exact origins, from configuration per environment. CORS is a browser rule that restricts which web origins may read responses; it is not an API firewall. curl, scripts and server-side attackers ignore it entirely, so every endpoint still needs authentication and authorization (that is why the evil-origin call above still got 401 on its own merit).

**Why the alternatives fail:**
- "`AllowAnyOrigin()` without credentials": acceptable for a truly public read-only API, but not for an API using bearer tokens in a header from known front ends; it removes a useful second barrier for cookie-based setups.
- "Exempt OPTIONS from authorization with `AllowAnonymous`": works for the preflight but is easy to apply too broadly and does not add the CORS headers; the CORS middleware should answer preflights.
- "Disable CORS in the browser": a developer-only trick that fixes nothing for real users.

**Trade-offs:** a CORS-first pipeline answers preflights for every route, even ones the caller cannot access; that is harmless (it reveals only the policy) but adds one cheap response per preflight. Use `SetPreflightMaxAge` to cut repeated preflights (for example 10 minutes), accepting slower policy changes in browsers.

**Common mistakes:**
- Reading the browser's CORS message as the root cause when the network tab shows a 401/500 on the preflight.
- Allowing `http://localhost:3000` in production configuration.
- Trailing slashes or wrong scheme/port in the origin string (origins are matched exactly).

**Follow-up twist:** the app switches to cookie authentication across subdomains. You then also need `AllowCredentials`, the exact origin list, `SameSite` and CSRF protection; the cookie is sent automatically by browsers, which bearer headers are not, so CSRF becomes a concern again.

</details>

---

### Scenario 4.11: Throttling logins behind a reverse proxy

**Level:** Expert
**Concepts:** rate limiting, partitioned limiters, forwarded headers, brute-force arithmetic, trusted proxies
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking API runs behind a load balancer (reverse proxy). `POST /login` is unthrottled and an attacker is trying common passwords: 40 requests per second from rotating addresses, against 2,000 target accounts. Each password check costs about 100 ms of CPU, so on a 4-core server (about 40 checks per second of capacity) the site is slow for everyone. You add a per-IP limiter:

```csharp
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("login", ctx => RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 3, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
});
app.UseRateLimiter();
app.MapPost("/login", ...).RequireRateLimiting("login");
```

After release, legitimate users start getting 429 on their very first attempt.

**Your task**
1. Explain why genuine users are throttled right after the release, and show the observed behaviour for two different clients.
2. Fix it. What must you configure, and what is the security danger of trusting `X-Forwarded-For`?
3. Decide on the partition key(s) and limits for login, with the arithmetic of what an attacker can still try per day per key. Why is per-IP alone insufficient?

<details>
<summary>Hints (try first without opening)</summary>

- What address does the server see on the TCP connection when a proxy sits in front?
- Forwarded-header middleware rewrites `RemoteIpAddress` only for proxies you declare trusted.
- An attacker rotating addresses is not slowed by a per-IP limit; what else identifies the victim?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** behind the proxy every request arrives from the proxy's address, so `RemoteIpAddress` is the same for all users and they all share one bucket of 3 per minute. The real client address is in `X-Forwarded-For`, which `UseForwardedHeaders` translates into `RemoteIpAddress` (before the limiter runs).

**Answer:** the lab sends all requests from loopback (the stand-in for the proxy) with different `X-Forwarded-For` values; limit 3 per minute:

```
-- UseForwardedHeaders: False
client A x4: 200, 200, 200, 429 (Retry-After 60)
client B x1: 429 (Retry-After 60)        <- innocent client throttled by A's traffic
-- UseForwardedHeaders: True
client A x4: 200, 200, 200, 429 (Retry-After 60)
client B x1: 200                          <- separate bucket
```

Fix:

```csharp
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor;
    o.ForwardLimit = 1;                                   // trust one hop
    o.KnownProxies.Add(IPAddress.Parse("10.0.0.5"));      // your load balancer only
});

app.UseForwardedHeaders();      // before the rate limiter, auth and logging
app.UseRateLimiter();
```

Security: `X-Forwarded-For` is a client-writable header. If you trust it from anyone, an attacker sets a fresh fake value on every request and never hits a limit. Only accept it when the connection comes from a declared proxy (`KnownProxies`, or a network range in `KnownIPNetworks`; the older `KnownNetworks` property still compiles on .NET 10 but gives the obsolete warning ASPDEPR005); in the lab the default trust list includes loopback only, which is why the test worked. Also make the proxy overwrite the header rather than append blindly.

Partition keys and arithmetic. Per-IP: 3 per minute x 1,440 minutes = 4,320 attempts per day per IP. An attacker with 1,000 rotating addresses gets 4.32 million attempts per day, which is far more than needed against 2,000 accounts using a list of 100 common passwords (2,000 x 100 = 200,000 attempts). So add a second limiter keyed by the target username (normalised, lower-case): 5 failed attempts per 15 minutes per account gives at most 5 x 96 = 480 attempts per day per account, and a short lock or growing delay. Chain both limits (`PartitionedRateLimiter.CreateChained`) so a request must pass the IP and the account limit. Caveat (from documentation): a rate-limiter policy runs before model binding, so the username is not available from a JSON body without buffering it; in practice the per-account counter is usually checked inside the login handler (or a service it calls) after the body is read, while the per-IP limiter stays in the middleware.

```
request -> [per-IP: 3/min]  -> [per-username: 5/15 min] -> password check (about 100 ms CPU)
              429                      429
```

Capacity check: only requests that pass both limiters reach the roughly 100 ms password check, so the attack of 40 requests per second is cut to what the limits allow and the server's capacity of about 40 checks per second stays available to real users. (The `KnownProxies` setup and `CreateChained` are from documentation; the lab verified the per-IP limiter with and without `UseForwardedHeaders`, using the default loopback trust.)

**Why the alternatives fail:**
- "Global limiter of N requests per second": the attacker consumes the budget and legitimate users are locked out; it is DoS-by-design.
- "Per-IP only": defeated by rotating addresses (credential stuffing), and punishes users behind a shared corporate NAT.
- "Permanently lock the account after 5 failures": lets an attacker lock out any victim on purpose; use time-based throttling and notify the owner.

**Trade-offs:** an in-process limiter is per server instance; with 3 instances behind the balancer the effective limit is 3x unless you share counters (a distributed store) or use sticky routing. Account-based throttling needs care to avoid revealing which usernames exist (return the same response and timing for unknown users).

**Common mistakes:**
- Placing `UseRateLimiter` before `UseForwardedHeaders`, so the limiter still sees the proxy address.
- Trusting forwarded headers from any source (`KnownNetworks.Clear(); KnownProxies.Clear();` copied from a tutorial).
- Returning 429 without `Retry-After`, so clients retry immediately.

**Follow-up twist:** the app is scaled to 6 instances. Counters must be shared (for example in a fast shared store) or the limit is applied at the load balancer or gateway; the per-instance limiter then remains only as a coarse safety net.

</details>

---

### Scenario 4.12: One token, many services

**Level:** Expert
**Concepts:** audience validation, issuer validation, signing algorithm allow-list, `alg=none`, token confusion between services
**Time to attempt:** 20-40 min

**Situation**
A company runs several APIs (`billing-api`, `reports-api`) that trust the same identity provider and the same signing key. A low-privilege customer token is issued with audience `billing-api`. During a review someone notices that `reports-api` is configured with `ValidateAudience = false` "because the audience kept breaking in staging". `reports-api` exposes data that billing customers must never see. The reviewer also asks whether an attacker could forge a token by changing the header to `"alg":"none"` or by signing with their own key.

`reports-api` validation is:

```csharp
new TokenValidationParameters
{
    ValidateIssuer = true,   ValidIssuer = "https://auth.example.test",
    ValidateAudience = false,
    ValidateLifetime = true, ValidateIssuerSigningKey = true,
    IssuerSigningKey = key,
    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 }
}
```

**Your task**
1. Predict the status codes for four calls to `reports-api`: a token minted for `billing-api`, one minted for `reports-api`, one signed with a different key, and an unsigned `alg=none` token. Do it for `ValidateAudience` false and true.
2. Explain the attack enabled by `ValidateAudience = false` and fix the configuration.
3. Decide how to design audiences and scopes for the company: one shared audience, one audience per API, or per-API tokens. Justify.

<details>
<summary>Hints (try first without opening)</summary>

- The audience says who the token is for; signature and issuer say who made it.
- A signature check does not care whether the token was meant for this service.
- `ValidAlgorithms` restricts what the header may claim.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** signature and issuer prove the token is genuine; the audience proves it is intended for this service. With audience validation off, any genuine token from the same issuer is accepted by every service. A customer token for billing becomes a valid token for reports: token confusion (a form of confused-deputy problem).

**Answer:** observed:

```
-- reports-api, ValidateAudience=False
token minted for billing-api  -> 200 reports      <- the hole
token minted for reports-api  -> 200 reports
wrong signing key             -> 401 (invalid_token, signature key not found)
alg=none, no signature        -> 401 (invalid_token, signature invalid)
-- reports-api, ValidateAudience=True
token minted for billing-api  -> 401 (invalid_token, audience invalid)
token minted for reports-api  -> 200 reports
wrong signing key             -> 401
alg=none, no signature        -> 401
```

(The exact `error_description` text varies by library version; the status codes are what matter.) So forging with a different key or with `alg=none` is rejected in both configurations: the bearer handler requires a valid signature by default, and `ValidAlgorithms` restricts the algorithm. The weakness was only the audience. Fix:

```csharp
new TokenValidationParameters
{
    ValidateIssuer = true,   ValidIssuer = "https://auth.example.test",
    ValidateAudience = true, ValidAudience = "reports-api",       // exactly this service
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true, IssuerSigningKey = key,
    ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
    RequireSignedTokens = true       // default true: never accept unsigned tokens
};
```

For the staging problem, fix the cause (the issuer put the wrong `aud`, or staging configuration has a different audience string), by configuring `ValidAudience` per environment rather than disabling validation.

Design decision: one audience per API (each token lists the API it targets), plus scopes or roles for what the caller may do. A single shared audience reintroduces the hole (every service accepts every token). Per-API tokens maximise isolation and are what a gateway or an OAuth token exchange gives you, at the cost of more tokens; a multi-audience token (`aud` as an array) is a middle path for a client that calls both services, issued only to clients that need both.

```
customer token  aud=billing-api  ->  billing-api : accepted
                                 ->  reports-api : 401 (audience)
service token   aud=reports-api  ->  reports-api : accepted
forged tokens (own key / alg=none) -> every service : 401 (signature)
```

**Why the alternatives fail:**
- "Turn audience validation off, check roles inside the handlers": every endpoint must remember the check; one miss leaks data, and role names collide across services.
- "Use a different signing key per service": isolates well but then the issuer needs a key and `kid` handling per audience; audience validation is cheaper and standard.
- "Rely on network segmentation instead": tokens travel across clients and gateways; a token for one service must not be a skeleton key for another.

**Trade-offs:** strict audiences mean clients must request the right audience, and a mismatch becomes a 401 during integration; you gain clear isolation and a smaller blast radius when one token leaks. Symmetric HS256 shared by many services means any service that can verify can also forge; asymmetric signing (RS256/ES256, verifiers hold only the public key) removes that.

**Common mistakes:**
- Disabling a validation flag to "make it work" in one environment and shipping it.
- Accepting multiple algorithms or taking the key type from the token header (algorithm confusion between RS256 and HS256 when a public key is used as an HMAC secret).
- Validating the audience but not the issuer, so a token from another tenant's identity provider is accepted.

**Follow-up twist:** reports-api must call billing-api on behalf of the user. It must not forward the user's token; it should use a token exchange or its own client credentials with `aud=billing-api` and carry the user identity in a claim, so each hop validates its own audience.

</details>

---

**Topic 4 summary: patterns to remember**
- Authentication answers "who are you" (401 when missing or invalid); authorization answers "may you" (403 when identified but denied). Never swap them.
- Enforce ownership in the data access (the query), using the identity from the validated token; the client supplies ids, never the owner. Prefer 404 where existence is sensitive.
- Bind requests to purpose-built DTOs (an allow-list); never bind or return persistence entities.
- Roles and claims describe the user; policies add rules over claims; anything depending on a specific record needs resource-based authorization.
- Keep every JWT validation flag on (issuer, audience, lifetime, signature) and pin the algorithm; tune `ClockSkew` deliberately, and make access tokens short with rotating, hashed refresh tokens.
- Set `MapInboundClaims = false` with explicit `NameClaimType` and `RoleClaimType` so claim names in code match the token.
- Secrets never live in the repository: user-secrets in development, environment variables or a secret store elsewhere, validated at startup; rotate immediately after any leak.
- Pipeline order matters: forwarded headers, CORS, authentication, authorization, rate limiting. CORS is a browser rule, not authentication; limit logins per IP and per account behind a trusted-proxy configuration.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Predict 401 vs 403 and fix IDOR and mass-assignment bugs | [ ] | [ ] |
| Configure JWT validation, claim mapping, and `ClockSkew` correctly | [ ] | [ ] |
| Choose between roles, policies and resource-based checks and implement a handler | [ ] | [ ] |
| Handle secrets, password hashing, refresh rotation, CORS order and rate limiting | [ ] | [ ] |


---

## Topic 5: EF Core queries and performance

> **What this topic trains:** reading the SQL that LINQ turns into, and choosing the query shape (projection, Include, split query, tracking mode, pagination style, raw SQL) that keeps a database round trip small, correct and safe. You practise spotting N+1, client evaluation, cartesian explosions, unstable paging and injection before they reach production.

*Verified with .NET SDK 11.0.100 targeting net10.0 (runtime 10.0.15), EF Core 10.0.x, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4, PostgreSQL 18.7 (throwaway local cluster). Every SQL block and output below is real output from that setup, trimmed for width. Timings are measured on a dev laptop and are approximate. The test data: 20 authors, 1,000 books (50 per author), 5,000 reviews, 200 awards, plus 500,000 invoices for Scenario 5.10.*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Log or print the SQL of any query (`LogTo`, `ToQueryString`) and count how many round trips a code path makes.
- [ ] Recognise N+1 in a loop and replace it with a projection, an `Include`, or one batched query.
- [ ] Choose between `Include` and `Select` projection for a given read.
- [ ] Explain what the change tracker does (identity map, fixup, change detection) and when `AsNoTracking` is correct.
- [ ] Predict what is translated to SQL and what runs in memory, and avoid accidental client evaluation.
- [ ] Page correctly: deterministic ordering, offset versus keyset, count queries.
- [ ] Detect and fix a cartesian explosion with `AsSplitQuery`, and name its trade-offs.
- [ ] Write raw SQL safely (`FromSql`, `ExecuteSql`) and know what cannot be parameterised.
- [ ] Spot non-sargable predicates and confirm the fix with `EXPLAIN`.
- [ ] Decide when a compiled query is worth it and design a reusable paged read helper.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 5.1 | The author list that sends 21 queries | Beginner | N+1, round trips, projection, LogTo |
| 5.2 | Why is the collection suddenly full? | Beginner | Change tracker, relationship fixup, Include, AsNoTracking |
| 5.3 | Include or Select for the catalogue page? | Beginner | Include vs projection, over-fetching, ToQueryString |
| 5.4 | The helper method that cannot be translated | Intermediate | Client evaluation, translation errors, AsEnumerable |
| 5.5 | Page 3 shows books we already saw | Intermediate | Skip/Take, deterministic ordering, keyset pagination |
| 5.6 | Predict the tracking behaviour | Intermediate | Identity resolution, AsNoTracking, SaveChanges, tracking modes |
| 5.7 | The report endpoint that returns 50,000 rows for 6,220 entities | Advanced | Cartesian explosion, AsSplitQuery, MultipleCollectionIncludeWarning |
| 5.8 | The search box that returns every row | Advanced | SQL injection, FromSql vs FromSqlRaw, parameters vs identifiers |
| 5.9 | Predict the number of queries | Advanced | Deferred execution, IEnumerable vs IQueryable, multiple enumeration |
| 5.10 | The daily invoice screen that scans half a million rows | Expert | Non-sargable predicates, EXPLAIN ANALYZE, index use |
| 5.11 | Should we compile this query? | Expert | EF.CompileAsyncQuery, Contains parameterisation, measuring |
| 5.12 | One paging helper for every list endpoint | Expert | Reusable design, IOrderedQueryable, count cost, projection translation |

---

### Scenario 5.1: The author list that sends 21 queries

**Level:** Beginner
**Concepts:** N+1, round trips, projection, LogTo
**Time to attempt:** 5-10 min

**Situation**
You are on call for an online bookstore. The "authors" admin page shows each author with the number of books they have. It is slow on the staging database because the database is in another availability zone, about 8 ms away per round trip. There are 20 authors on the page. A teammate wrote this and says "it is only two lines, EF is fast":

```csharp
var authors = db.Authors.ToList();
foreach (var a in authors)
{
    var count = db.Books.Count(b => b.AuthorId == a.Id);
    rows.Add(new AuthorRow(a.Name, count));
}
```

You turn on query logging and see a long scroll of near-identical `SELECT count(*)` statements.

**Your task**
1. How many database round trips does this code make for 20 authors, and roughly how much time is spent on network latency alone?
2. Rewrite it so the whole page is one round trip.
3. DECIDE: would `Include(a => a.Books)` and then `a.Books.Count` be an acceptable fix? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- One query loads the authors. How many queries does the loop add?
- The page only needs a name and a number. Do you need the books themselves in memory?
- Think about what `Include` transfers versus what a `COUNT` transfers.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** One query loads the authors, then the loop runs one `COUNT` per author. That is the classic N+1: 1 + N queries. We measured it by clearing a list that `LogTo` fills with every executed command.

**Answer:**
Observed: `queries (loop): 21`. Latency alone is 21 x 8 ms = 168 ms, versus 1 x 8 ms = 8 ms for a single query. The fix lets the database do the counting:

```csharp
var rows = await db.Authors
    .OrderBy(a => a.Id)
    .Select(a => new AuthorRow(a.Name, a.Books.Count))
    .ToListAsync();
```

Observed output: `queries (projection): 1`, and the SQL is:

```sql
SELECT a."Name", (
    SELECT count(*)::int
    FROM "Books" AS b
    WHERE a."Id" = b."AuthorId") AS "BookCount"
FROM "Authors" AS a
ORDER BY a."Id"
```

Timeline of the two shapes:

```
N+1:   app -> db: authors            [8ms]
       app -> db: count author 1     [8ms]
       app -> db: count author 2     [8ms]
       ... 18 more ...               [8ms each]
       total round trips: 21

Fixed: app -> db: authors + counts   [8ms]
       total round trips: 1
```

**Why the alternatives fail:**
- `Include(a => a.Books)` and `a.Books.Count` is one query, but it transfers all 1,000 book rows (with their wide `Description` column) just to count them. It is correct but wasteful, and the cost grows with the catalogue, not with the page.
- "Add a cache" hides the symptom and adds invalidation problems; the first request is still 21 round trips.
- Parallelising the 20 counts with `Task.WhenAll` on one `DbContext` throws, because a context is not thread-safe; with several contexts you still pay 21 queries and use 21 connections.

**Trade-offs:** The projection returns a DTO, not entities, so you cannot update the rows from it (that is usually fine for a read page). The correlated subquery is cheap with an index on `Books.AuthorId`; EF creates one by default for foreign keys.

**Common mistakes:**
- Declaring a loop with `await` inside and assuming async makes it "fast"; it only makes each of the 21 waits non-blocking.
- Only testing against a local database where a round trip costs 0.2 ms, so N+1 is invisible.
- Counting in memory after `ToList()` on the whole `Books` table.

**Follow-up twist:** the page also needs "titles of each author's first 3 books". Still one query? Yes: project `Books.OrderBy(b => b.Id).Take(3).Select(b => b.Title).ToList()` inside the `Select`; EF translates it to one statement (observed: a `LEFT JOIN` onto a subquery that numbers each author's books with `ROW_NUMBER() OVER (PARTITION BY "AuthorId" ORDER BY "Id")` and keeps rows 3 or fewer; the exact shape can differ between EF versions, so check with `ToQueryString`).

</details>

---

### Scenario 5.2: Why is the collection suddenly full?

**Level:** Beginner
**Concepts:** Change tracker, relationship fixup, Include, AsNoTracking
**Time to attempt:** 5-10 min

**Situation**
You are learning the change tracker on a bookstore model: `Author` has `List<Book> Books` (initialised to an empty list) and `Book` has `Author? Author`. Author 1 owns 50 books (ids 1 to 50), so the even-id filter below matches 25 of them. You run this and print the numbers. There is no `Include` anywhere and lazy loading is not installed.

```csharp
using var db = NewContext();

var author = db.Authors.First(a => a.Id == 1);
Console.WriteLine("A: " + author.Books.Count);

var evens = db.Books.Where(b => b.AuthorId == 1 && b.Id % 2 == 0).ToList();
Console.WriteLine("B: " + author.Books.Count);

db.Books.Where(b => b.AuthorId == 1).Load();
Console.WriteLine("C: " + author.Books.Count);

// new context, nothing tracked
using var db2 = NewContext();
var a2 = db2.Authors.AsNoTracking().First(a => a.Id == 1);
var b2 = db2.Books.AsNoTracking().Where(b => b.AuthorId == 1).ToList();
Console.WriteLine("D: " + a2.Books.Count);
```

**Your task**
1. Predict A, B, C and D.
2. Explain the mechanism that makes B and C change without a new query on `author`.
3. DECIDE: in an API that returns an author with their books, would you rely on this behaviour instead of `Include`? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A tracked context keeps one instance per key. What does it do when a new entity points at an author it already holds?
- `Load()` executes the query and tracks the results, without returning them.
- Which of the two contexts tracks entities?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Each query that returns tracked entities passes them through the change tracker. The tracker performs relationship fixup: when a `Book` with `AuthorId = 1` arrives and `Author 1` is already tracked, the tracker adds the book to `author.Books` and sets `book.Author`. No-tracking queries skip the tracker, so no fixup happens.

**Answer:** Observed output:

```
A: 0
B: 25
C: 50
D: 0
```

- A: nothing loaded the books and the list initialiser created an empty list (not null, not lazy loaded).
- B: 25 even-id books were tracked, and fixup placed them in `author.Books`.
- C: `Load()` brings the rest; the tracker already holds 25, so the total becomes 50 (no duplicates, identity map).
- D: `AsNoTracking` queries do no fixup, so the second query cannot connect to the first.
- Decision for the API (task 3): do not rely on fixup. Use `Include` or a projection so the response does not depend on what ran earlier in the context.

```
tracked context                      no-tracking
 identity map                         (no map)
 Author#1 <------+                    Author#1   (alone)
   Books: [ ]    | fixup              Book#2     (alone)
 Book#2  --AuthorId=1-->+             Book#4     (alone)
 Book#4  --AuthorId=1-->+
```

**Why the alternatives fail:**
- "A, B, C should all be 0 because nothing included the books": this misses fixup; it is correct only for no-tracking queries.
- "C should be 75 (25 + 50)": the identity map guarantees one instance per primary key, so already-tracked books are reused.
- Relying on fixup in an API is fragile: the result depends on what other code ran earlier in the same context, and on whether the queries are no-tracking.

**Trade-offs:** Fixup is convenient when you deliberately load a graph in several steps (explicit loading), and it keeps memory lower than duplicates. The price is tracker memory and hidden coupling between queries in one context.

**Common mistakes:**
- Seeing `Books.Count == 50` in a unit test and concluding the query "includes" the books, when an earlier query in the same context loaded them.
- Expecting `AsNoTracking` queries to stitch relationships together by foreign key.
- Using one long-lived `DbContext` per application so that fixup silently mixes data from different requests.

**Follow-up twist:** you load all books of author 1 first, then load author 1. Is `books[0].Author` null before and after? Observed: `E: author null? True`, then after loading the author, `F: author null? False, Books 50`. Fixup works in both directions and in either order.

</details>

---

### Scenario 5.3: Include or Select for the catalogue page?

**Level:** Beginner
**Concepts:** Include vs projection, over-fetching, ToQueryString
**Time to attempt:** 5-10 min

**Situation**
The bookstore catalogue endpoint returns one author with their books as `{ name, books: [{ title, price }] }`. The `Books` table has a `Description` column of about 500 characters per row (about 0.5 KB), and each author has 50 books. A junior wrote `db.Authors.Include(a => a.Books).Where(a => a.Id == id)` and then mapped to the response in a loop. The endpoint is read-only and gets about 300 requests per second at peak.

**Your task**
1. Using `ToQueryString`, say which columns each approach selects.
2. Estimate how much data each returns per request for one author.
3. DECIDE: Include or projection for this endpoint? Say when your answer would flip.

<details>
<summary>Hints (try first without opening)</summary>

- `Include` selects all mapped columns of the related entity.
- 50 books x about 0.5 KB is how many KB?
- Ask whether the endpoint ever modifies the entities it loads.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Print both queries with `ToQueryString()` and compare the select lists.

**Answer:** `Include` selects every column:

```sql
SELECT a."Id", a."Name", b."Id", b."AuthorId", b."Description", b."Price", b."PublishedAt", b."Title"
FROM "Authors" AS a
LEFT JOIN "Books" AS b ON a."Id" = b."AuthorId"
WHERE a."Id" = 1
ORDER BY a."Id"
```

A projection selects only what the response uses:

```csharp
var dto = await db.Authors
    .Where(a => a.Id == id)
    .Select(a => new
    {
        a.Name,
        Books = a.Books.OrderBy(b => b.Id).Select(b => new { b.Title, b.Price }).ToList()
    })
    .SingleOrDefaultAsync();
```

```sql
SELECT a."Name", a."Id", b."Title", b."Price", b."Id"
FROM "Authors" AS a
LEFT JOIN "Books" AS b ON a."Id" = b."AuthorId"
WHERE a."Id" = 1
ORDER BY a."Id", b."Id"
```

Size estimate for one author: Include moves 50 x about 0.5 KB = about 25 KB of descriptions we never show, plus the other columns; the projection moves two small columns, a few KB. At 300 requests per second, 25 KB x 300 = about 7.5 MB per second of waste. Additionally, observed: after the projection query `ChangeTracker.Entries().Count()` was 0, because projections into anonymous types or DTOs are not tracked (only entity instances are), so there is no tracker overhead.

```
Include:      DB --[ all columns x 50 rows ]--> EF materialises 51 entities + tracker
Projection:   DB --[ 2 columns x 50 rows   ]--> EF fills DTOs, nothing tracked
```

**Why the alternatives fail:**
- `Include` plus `AsNoTracking` removes tracker cost but still transfers the unused `Description` column.
- Loading with `Include` and mapping with AutoMapper-like code afterwards does the same over-fetching and adds an allocation pass.
- Selecting everything "so we can reuse the entity" couples the endpoint to the table shape: adding a `Notes` text column later silently makes every call heavier.

**Trade-offs:** A projection is one more type or anonymous shape to maintain and is tied to a specific screen. `Include` is the right tool when you load an aggregate in order to change it and save (you need tracked entities with their children).

**Common mistakes:**
- Using `Include` for read-only endpoints by habit.
- Calling `.ToList()` before `.Select(...)`, which loads all columns first and projects in memory.
- Forgetting `OrderBy` inside a nested collection projection, which leaves child order undefined.

**Follow-up twist:** the endpoint now also edits the author's name and saves. Which approach? Load the author tracked without books (`Where(...).SingleAsync()`), change the name, save; you still do not need `Include` unless you modify the books.

</details>

---

### Scenario 5.4: The helper method that cannot be translated

**Level:** Intermediate
**Concepts:** Client evaluation, translation errors, AsEnumerable
**Time to attempt:** 10-20 min

**Situation**
A warehouse-style bookstore service has a small business helper and two call sites. The table has 1,000 rows here, but production has 8 million books.

```csharp
static bool IsBargain(Book b) => b.Price < 10;
static string Label(decimal p) => p < 10 ? "cheap" : "regular";

// call site 1
var bargains = db.Books.Where(b => IsBargain(b)).ToList();

// call site 2
var rows = db.Books
    .Where(b => b.Price < 10)
    .OrderBy(b => b.Id)
    .Select(b => new { b.Title, Tag = Label(b.Price) })
    .Take(3).ToList();

// call site 3 ("fix" proposed in code review)
var n = db.Books.AsEnumerable().Where(IsBargain).Count();
```

**Your task**
1. Predict which call sites run, which throw, and which load the whole table.
2. Why did the framework allow `Label` in site 2 but not `IsBargain` in site 1?
3. DECIDE: how would you fix site 1 while keeping the business rule in one place?

<details>
<summary>Hints (try first without opening)</summary>

- Since EF Core 3.0, unsupported expressions in a filter do not silently run in memory.
- Think about where in the query the method is called: before or after the last `Select`?
- What does `AsEnumerable()` change about everything to its right?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** EF translates the query to SQL. A call to your own method in `Where` cannot be translated, so it throws instead of silently loading everything. The final top-level `Select` is the one place EF can run unsupported code client-side: it fetches the needed columns and applies your method per row after the data arrives.

**Answer:** Observed:

```
InvalidOperationException: The LINQ expression 'DbSet<Book>()
    .Where(b => Scen.IsBargain(b))' could not be translated. Either rewrite the query in a form
    that can be translated, or switch to client evaluation explicitly by inserting a call to
    'AsEnumerable', 'AsAsyncEnumerable', 'ToList', or 'ToListAsync'. ...
final select ok: { Title = Book 1-1, Tag = cheap }
AsEnumerable: matches 167; tracked entities: 1000
```

SQL of site 2 (only the needed columns, filter and limit on the server):

```sql
SELECT b."Title", b."Price"
FROM "Books" AS b
WHERE b."Price" < 10.0
ORDER BY b."Id"
LIMIT @p
```

SQL of site 3 (the entire table, then 1,000 tracked entities; 8 million in production):

```sql
SELECT b."Id", b."AuthorId", b."Description", b."Price", b."PublishedAt", b."Title"
FROM "Books" AS b
```

Fix for site 1: express the rule as an expression, which EF can inline:

```csharp
static readonly Expression<Func<Book, bool>> IsBargainExpr = b => b.Price < 10;

var bargains = db.Books.Where(IsBargainExpr).ToList();
var count = db.Books.Count(IsBargainExpr);   // observed: count(*) with WHERE b."Price" < 10.0, result 167
```

```
db.Books.Where(IsBargain)      -> cannot translate -> exception (good, loud)
db.Books.AsEnumerable()...     -> SELECT * FROM Books -> filter in memory (silent, expensive)
db.Books.Where(IsBargainExpr)  -> SELECT ... WHERE Price < 10.0 (server filters)
```

**Why the alternatives fail:**
- `AsEnumerable()` or `ToList()` before the `Where` compiles and "works" in a test with 1,000 rows, but moves the entire table over the network and tracks every row.
- Copy-pasting `b.Price < 10` into every query duplicates the rule and it drifts over time.
- Marking the method `static` or `pure` changes nothing; EF only translates methods it knows (or ones registered with `HasDbFunction`).

**Trade-offs:** An `Expression<Func<>>` constant is composable with `Where` but not callable like a normal method (compile it with `.Compile()` for in-memory use, accepting a second copy of the rule's delegate). A user-defined database function (`HasDbFunction`) pushes complex logic to the database but ties you to its migration lifecycle.

**Common mistakes:**
- Treating the translation exception as a nuisance and "fixing" it with `ToList()`.
- Believing the final `Select` may call client code freely; it fetches only what the expression needs, but any heavy call there runs once per row.
- Placing client-only logic before `OrderBy` or `Take`, which forces them to run in memory too.

**Follow-up twist:** can you call `Label(b.Price)` inside the `Where` of site 2? No, it throws the same translation error: client evaluation is only tolerated in the outermost projection.

</details>

---

### Scenario 5.5: Page 3 shows books we already saw

**Level:** Intermediate
**Concepts:** Skip/Take, deterministic ordering, keyset pagination
**Time to attempt:** 10-20 min

**Situation**
The catalogue page sorts books by price and shows 100 per page. QA reports that when they walk through all 10 pages of a 1,000-book catalogue, some books appear twice and some never appear. Many books share the same price (prices range from 5 to 44, so ties are common). The query:

```csharp
var page = await db.Books
    .OrderBy(b => b.Price)
    .Skip((pageNumber - 1) * 100)
    .Take(100)
    .ToListAsync();
```

A second endpoint, the "all books" export, has no `OrderBy` at all: `db.Books.Skip(40).Take(10)`. Next quarter the catalogue grows to 5 million rows and users jump to page 40,000 (page size 25).

**Your task**
1. Explain why pages overlap and what EF Core logs for the export endpoint.
2. Fix the ordering bug.
3. DECIDE: offset pagination or keyset pagination for the 5-million-row "next page" scroll? Estimate the work done at page 40,000.

<details>
<summary>Hints (try first without opening)</summary>

- Does SQL guarantee any order among rows with equal sort keys?
- A unique column added at the end of the ordering makes the total order strict.
- How many rows must the database walk past to answer `OFFSET 999975`?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `ORDER BY price` leaves ties in an unspecified order, and each page is a separate query, so the database may order tied rows differently from one query to the next. We tested by walking the 10 pages and counting distinct ids.

**Answer:** Observed:

```
order by Price (ties) 10 pages: total 1000, distinct 978
with tie-breaker: total 1000, distinct 1000
```

So 22 duplicates, meaning 22 books were never shown. (This is observed on this run; an independent re-run on different price data gave 998 distinct of 1,000. The order of ties is not guaranteed either way, which is exactly the bug: it can look fine in testing.) For the export without ordering EF logs a warning:

```
The query uses a row limiting operator ('Skip'/'Take') without an 'OrderBy' operator.
This may lead to unpredictable results. ...
```

and generates `SELECT ... FROM "Books" AS b LIMIT @p1 OFFSET @p` with no `ORDER BY`.

Fix: always end the ordering with a unique key:

```csharp
.OrderBy(b => b.Price).ThenBy(b => b.Id)
```

For the large catalogue, offset pagination costs more as the page number grows. At page 40,000 with 25 per page, `OFFSET` is (40,000 - 1) x 25 = 999,975 rows that the database must produce and discard, then it returns 25. Keyset pagination remembers the last seen `(Price, Id)` and asks for rows after it, which an index on `(Price, Id)` answers by seeking directly:

```csharp
var next = await db.Books.AsNoTracking()
    .Where(b => b.Price > lastPrice || (b.Price == lastPrice && b.Id > lastId))
    .OrderBy(b => b.Price).ThenBy(b => b.Id)
    .Take(25)
    .Select(b => new { b.Id, b.Price })
    .ToListAsync();
```

```sql
SELECT b."Id", b."Price"
FROM "Books" AS b
WHERE b."Price" > @lastPrice OR (b."Price" = @lastPrice AND b."Id" > @lastId)
ORDER BY b."Price", b."Id"
LIMIT @p
```

```
Offset (page 40,000):  [skip 999,975 rows ........][ 25 returned ]
Keyset:                  seek to (Price, Id) via index -> [ 25 returned ]
```

**Why the alternatives fail:**
- `OrderBy(b => b.Price)` alone: tied rows have no defined order, so pages can overlap and miss rows.
- Ordering by a non-unique timestamp is the same bug with a different column.
- Keeping offset pagination and "adding an index on Price" helps the sort but not the discarding of 999,975 rows.

**Trade-offs:** Keyset pagination cannot jump to an arbitrary page number or show "page 37 of 400"; it supports next/previous only, and every sort order needs a matching index and its own comparison predicate. Offset supports jumping, and is fine for small tables or admin screens.

**Common mistakes:**
- Testing paging only on data that happens to have unique sort values.
- Writing keyset as `Where(b => b.Price >= lastPrice && b.Id > lastId)`, which skips rows that have a larger price but a smaller id.
- Mixing sort directions in the keyset predicate and the `OrderBy`.

**Follow-up twist:** product wants "page N of M" and also fast deep paging. What is a pragmatic compromise? Offer jump-to-page only for the first few pages (offset) and keyset "load more" beyond that; or cap the maximum page depth and push users toward search filters.

</details>

---

### Scenario 5.6: Predict the tracking behaviour

**Level:** Intermediate
**Concepts:** Identity resolution, AsNoTracking, SaveChanges, tracking modes
**Time to attempt:** 10-20 min

**Situation**
A teammate argues "`AsNoTracking` is always faster, so I put it on every query, including the ones in the edit screen". Another says the extra `Author` copies from a no-tracking `Include` are harmless. Predict what this prints for author 1 (50 books):

```csharp
// (1)
using (var db = NewContext())
{
    var a  = db.Books.First(b => b.Id == 1);
    var b2 = db.Books.First(b => b.Id == 1);
    var c  = db.Books.AsNoTracking().First(b => b.Id == 1);
    Console.WriteLine($"a==b2 {ReferenceEquals(a, b2)}, a==c {ReferenceEquals(a, c)}, tracked {db.ChangeTracker.Entries().Count()}");
}
// (2) edit screen
using (var db = NewContext())
{
    var c = db.Books.AsNoTracking().First(b => b.Id == 1);
    c.Price += 100;
    Console.WriteLine("SaveChanges returned " + db.SaveChanges());
}
// (3)
using (var db = NewContext())
{
    var list = db.Books.AsNoTracking().Include(b => b.Author).Where(b => b.AuthorId == 1).ToList();
    Console.WriteLine(list.Select(b => b.Author).Distinct().Count());
}
// (4) same as 3 with .AsNoTrackingWithIdentityResolution()
// (5) same as 3 with default tracking: also print db.ChangeTracker.Entries().Count()
```

**Your task**
1. Predict the output of (1) to (5).
2. Explain why (2) is a bug in an edit screen.
3. DECIDE: which tracking mode would you choose for (a) a list page, (b) an edit screen, (c) a report that includes the author on 50 rows and is serialised to JSON? Justify each.

<details>
<summary>Hints (try first without opening)</summary>

- A tracked context keeps one instance per key (identity map).
- A no-tracking query materialises what the row says, row by row.
- `SaveChanges` only sees entities in the tracker.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Tracking mode decides whether EF registers entities in the identity map and snapshot-compares them on save. We run it and compare.

**Answer:** Observed:

```
a==b2 True, a==c False, tracked 1
SaveChanges returned 0
db price unchanged: True
NoTracking distinct Author instances: 50 of 50
NoTrackingWithIdentityResolution distinct: 1 of 50
Tracking distinct: 1, entries 51
```

- (1) The second tracked query returns the same instance for key 1; the no-tracking one is a separate copy and is not counted: only 1 tracked entity.
- (2) The change to a no-tracking entity is invisible to the tracker: `SaveChanges` returns 0 and the database is unchanged, with no error. In an edit screen you must load tracked (or `Attach`/`Update` explicitly).
- (3) Without identity resolution, each of the 50 rows gets its own `Author` object (50 copies of the same author).
- (4) With identity resolution there is a single `Author` shared by all 50 rows, with a temporary map for the duration of the query only (nothing is left in the tracker).
- (5) Default tracking also shares one author and keeps 51 entities (50 books + 1 author) in the tracker.

```
AsNoTracking                  WithIdentityResolution          Tracking
 Book1 -> Author(copy1)        Book1 \                         Book1 \
 Book2 -> Author(copy2)        Book2  >-> Author(one)          Book2  >-> Author(one) + tracker holds 51
 ... 50 copies                 ...   /     no tracker          ...   /
```

Decisions: (a) list page: plain `AsNoTracking` projection, fastest and nothing to save. (b) edit screen: default tracking so changes are detected. (c) the report: `AsNoTrackingWithIdentityResolution`, because 50 copies of the author bloat memory and JSON, while you still do not need the tracker.

**Why the alternatives fail:**
- `AsNoTracking` everywhere: breaks (2) silently.
- Default tracking for the report: works but holds 51 snapshots and does fixup work you never use.
- Plain `AsNoTracking` for the report: correct data but 50 duplicate authors, and a JSON serialiser with `ReferenceHandler.Preserve` may even output `$id` noise or, without it, repeat the author 50 times.

**Trade-offs:** Identity resolution without tracking costs a small per-query dictionary and a little extra time compared with pure no-tracking, in return for fewer objects. Full tracking costs memory proportional to the entities loaded.

**Common mistakes:**
- Adding `AsNoTracking` to queries whose results are later modified and saved.
- Setting `UseQueryTrackingBehavior(NoTracking)` globally and forgetting the write paths need `AsTracking()`.
- Assuming no-tracking returns the same instance when the same row appears twice.

**Follow-up twist:** you keep default tracking but only for the 100 books of an edit page; a background job reuses the same context to load 2 million rows. What goes wrong and what is the fix? The tracker grows to millions of entries (memory, slower `DetectChanges`); use a separate short-lived context with `AsNoTracking` for the job, or call `ChangeTracker.Clear()` between batches.

</details>

---

### Scenario 5.7: The report endpoint that returns 50,000 rows for 6,220 entities

**Level:** Advanced
**Concepts:** Cartesian explosion, AsSplitQuery, MultipleCollectionIncludeWarning
**Time to attempt:** 20-40 min

**Situation**
The "publisher overview" report loads every author with their books, each book's reviews, and the author's awards. It is a dashboard job that runs every minute. The code, and the warning that appears at start-up in the logs, are:

```csharp
var authors = await db.Authors
    .Include(a => a.Books).ThenInclude(b => b.Reviews)
    .Include(a => a.Awards)
    .ToListAsync();
```

```
Compiling a query which loads related collections for more than one collection navigation ...
but no 'QuerySplittingBehavior' has been configured. By default, Entity Framework will use
'QuerySplittingBehavior.SingleQuery', which can potentially result in slow query performance.
```

The warning text above is quoted from the EF Core documentation. The data: 20 authors, 50 books per author (1,000), 5 reviews per book (5,000), 10 awards per author (200). Production has the same shape but 100 times as many authors. The job's duration has grown quadratically-looking with the data, and the database shows a large result set for one statement.

**Your task**
1. How many entities are in the object graph, and how many rows does the single SQL query return? Show the arithmetic.
2. Fix it. How many queries does your fix issue?
3. DECIDE: split query always on, or only here? Name the risks of split queries.

<details>
<summary>Hints (try first without opening)</summary>

- One joined query repeats parent columns for every combination of child rows.
- For one author: reviews x awards, because the two collections are not related to each other.
- A split query issues one statement per included collection.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** In a single query, two sibling collections multiply: for each author the result has (reviews of its books) x (awards) rows, because every review row pairs with every award row. This is a cartesian explosion.

**Answer:**
Entities: 20 + 1,000 + 5,000 + 200 = 6,220. Rows in the single query per author: 250 reviews x 10 awards = 2,500; for 20 authors 2,500 x 20 = 50,000 (we confirmed with `select count(*) from (<the query>) t`: 50000). That is 50,000 / 6,220 = about 8 rows per entity, and it also repeats each book's wide columns for 10 award rows. The row count grows with (reviews x awards) per author, so doubling both quadruples the rows.

Fix:

```csharp
var authors = await db.Authors
    .Include(a => a.Books).ThenInclude(b => b.Reviews)
    .Include(a => a.Awards)
    .AsSplitQuery()
    .ToListAsync();
```

Observed: 4 queries (authors, books, reviews, awards), rows 20 + 1,000 + 5,000 + 200 = 6,220 in total. Generated statements (trimmed):

```sql
SELECT a."Id", a."Name" FROM "Authors" AS a ORDER BY a."Id"

SELECT b."Id", b."AuthorId", ..., a."Id"
FROM "Authors" AS a INNER JOIN "Books" AS b ON a."Id" = b."AuthorId"
ORDER BY a."Id", b."Id"

SELECT r."Id", r."BookId", r."Stars", a."Id", b."Id"
FROM "Authors" AS a
INNER JOIN "Books" AS b ON a."Id" = b."AuthorId"
INNER JOIN "Reviews" AS r ON b."Id" = r."BookId"
ORDER BY a."Id", b."Id"

SELECT a0."Id", a0."AuthorId", a0."Title", a."Id"
FROM "Authors" AS a INNER JOIN "Awards" AS a0 ON a."Id" = a0."AuthorId"
ORDER BY a."Id"
```

Measured on a dev laptop (approximate, includes warm-up, one run): single query about 700-830 ms, split query about 90-130 ms.

```
Single query (per author)       Split query
 reviews (250)                   reviews (250 rows)
    x                            books   (50 rows)
 awards  (10)                    awards  (10 rows)
 = 2,500 rows                    = 310 rows
```

**Why the alternatives fail:**
- Adding an index: the problem is the amount of data returned, not lookup speed.
- Removing `AsTracking` or adding `AsNoTracking`: reduces tracker work but the 50,000 rows still travel.
- Making the database bigger: the row count grows multiplicatively with each additional sibling collection.
- Projecting everything into counts would also work if you only need totals; it is the better answer if the report shows no individual reviews.

**Trade-offs:** Split queries use several round trips (fine for a batch job, noticeable for latency-sensitive calls), and they are not atomic: between statements another transaction may change data, so the graph can be inconsistent unless you wrap the reads in a snapshot or serializable transaction (from documentation; not tested here). Because of a per-statement `ORDER BY` they require deterministic ordering (EF adds primary keys), and `Skip/Take` on the root combined with split queries needs care. A single query remains best for one collection or for small child sets.

**Common mistakes:**
- Turning on `UseQuerySplittingBehavior(SplitQuery)` globally to silence the warning without checking the queries that benefit from one round trip.
- Using split queries and then `Skip/Take` without a stable `OrderBy`.
- Including a collection "just in case" in a shared repository method.

**Follow-up twist:** the same report needs a consistent snapshot while writers are active. What do you do? Run the split query inside a `RepeatableRead` (or `Serializable`) transaction, or accept the single query for that report, trading speed for atomicity.

</details>

---

### Scenario 5.8: The search box that returns every row

**Level:** Advanced
**Concepts:** SQL injection, FromSql vs FromSqlRaw, parameters vs identifiers
**Time to attempt:** 20-40 min

**Situation**
A reporting endpoint in the bookstore uses raw SQL for a legacy query. During a security review the tester sends the search term `x' OR '1'='1` and gets the whole catalogue back. The relevant code:

```csharp
var books = await db.Books
    .FromSqlRaw($"SELECT * FROM \"Books\" WHERE \"Title\" = '{title}'")
    .AsNoTracking()
    .ToListAsync();
```

The compiler also prints `warning EF1002: Method 'FromSqlRaw' inserts interpolated strings directly into the SQL ...`. A second endpoint lets the user pick the sort column: `FromSql($"SELECT * FROM \"Books\" ORDER BY {sortBy}")`. The team assumes the second one is safe because it uses `FromSql`.

**Your task**
1. Explain precisely why the first endpoint returns 1,000 rows.
2. Fix it, and show how the safe version reaches the database.
3. DECIDE: how should the sort column be handled? Does `FromSql` protect it?

<details>
<summary>Hints (try first without opening)</summary>

- The `$` in front of the string builds the final SQL text before EF sees it.
- `FromSql` takes a `FormattableString`; what does EF do with the holes?
- Can a database parameter stand for a column name?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `FromSqlRaw($"...")` receives an already-concatenated string, so the user's text becomes part of the SQL: `WHERE "Title" = 'x' OR '1'='1'` is true for every row. We confirmed: `raw interpolated -> rows 1000`.

**Answer:** Use `FromSql`, which receives the interpolation holes separately and turns them into parameters:

```csharp
var books = await db.Books
    .FromSql($"SELECT * FROM \"Books\" WHERE \"Title\" = {title}")
    .AsNoTracking()
    .ToListAsync();
```

Observed: `FromSql -> rows 0` and the executed command is

```sql
-- Parameters=[p0='?']
SELECT * FROM "Books" WHERE "Title" = @p0
```

The value never becomes SQL text. `FromSqlRaw("... = {0}", title)` with an explicit placeholder is also safe (observed: 0 rows). You can keep composing LINQ on top; EF wraps the raw SQL as a subquery:

```sql
SELECT b."Title"
FROM (
    SELECT * FROM "Books" WHERE "Price" < @p0
) AS b
WHERE b."AuthorId" = 2
ORDER BY b."Id"
LIMIT @p1
```

The sort column is different: a parameter can carry a value but not an identifier. Observed with `sortBy = "Price; DROP TABLE \"Books\""`:

```
ORDER BY param -> no error, ids 2,3,4
```

The statement ran as `ORDER BY @p0`, which sorts by a constant: no injection, but also no sorting, so the endpoint silently returns the first rows in an arbitrary order. The right design is an allow-list mapped to LINQ (or to fixed SQL fragments):

```csharp
var sorts = new Dictionary<string, Expression<Func<Book, object>>>
{
    ["price"] = b => b.Price,
    ["title"] = b => b.Title,
};
if (!sorts.TryGetValue(sortBy.ToLowerInvariant(), out var key)) return BadRequest("Unknown sort");
var page = await db.Books.OrderBy(key).ThenBy(b => b.Id).Take(50).ToListAsync();
```

Other things observed with raw SQL: `ExecuteSql($"UPDATE ... WHERE \"Id\" = {1}")` is parameterised too (affected rows 1), and a query that does not select all columns of the entity fails:

```
InvalidOperationException: The required column 'AuthorId' was not present in the results of a 'FromSql' operation.
```

```
FromSqlRaw($"..{x}..")   text:  ... = 'x' OR '1'='1'      -> attacker controls SQL
FromSql($"..{x}..")      text:  ... = @p0   + value 'x'' OR ''1''=''1' -> just a string to compare
```

**Why the alternatives fail:**
- Escaping quotes by hand (`title.Replace("'", "''")`): fragile (encodings, backslash rules, other contexts) and the bug returns the next time someone forgets.
- Validating "no spaces or quotes": rejects legitimate titles like "Don't Look Back" and is easy to bypass.
- Believing `FromSql` protects identifiers: it protects values only.

**Trade-offs:** Raw SQL gives access to features LINQ cannot express (window functions, CTEs, hints) but ties the query to PostgreSQL syntax and to the exact column list of the entity; the rest of the query then composes as a subquery, which can prevent the planner from using some indexes if the raw part is complex.

**Common mistakes:**
- Using `FromSqlRaw` with `$"..."` and ignoring the EF1002 warning.
- Building `IN (...)` lists by string concatenation instead of `Contains` on a list.
- Using `SELECT *` in raw SQL: it hides which columns the entity needs and fetches ones it does not. Extra columns in the result are ignored, but a mapped column that is missing or renamed in the table only fails at run time (the "required column ... was not present" error above).

**Follow-up twist:** can you pass a table name as a parameter to `ExecuteSql`? No. Choose from a fixed allow-list in code and use `ExecuteSqlRaw` with a constant string; never take identifiers from input.

</details>

---

### Scenario 5.9: Predict the number of queries

**Level:** Advanced
**Concepts:** Deferred execution, IEnumerable vs IQueryable, multiple enumeration
**Time to attempt:** 20-40 min

**Situation**
A reviewer asks you to explain why a reporting method is slow even though the code looks tidy. Study this code (1,000 books, 407 of them with a price below 20) and predict the output:

```csharp
static IEnumerable<Book> Cheap(ShopContext db)  => db.Books.Where(b => b.Price < 20);
static IQueryable<Book>  CheapQ(ShopContext db) => db.Books.Where(b => b.Price < 20);

var minPrice = 10m;
var q = db.Books.Where(b => b.Price < minPrice);
minPrice = 20m;                                   // (1)
var count = q.Count();
var list  = q.ToList();
Console.WriteLine($"count {count}, list {list.Count}");

var c1 = Cheap(db).Count();                       // (2)
var c2 = CheapQ(db).Count();                      // (3)

var mine = CheapQ(db).Where(b => b.AuthorId == 1);   // (4)
foreach (var b in mine) { }
foreach (var b in mine) { }
```

**Your task**
1. What do `count` and `list.Count` print, and how many queries ran for (1)?
2. What SQL does (2) send compared with (3)?
3. How many queries run for (4)? DECIDE how you would restructure a method that needs a collection three times.

<details>
<summary>Hints (try first without opening)</summary>

- A `Where` on `IQueryable` only builds an expression tree. When is the variable `minPrice` read?
- Extension methods are chosen by the static type: `IEnumerable<T>.Count()` is not `IQueryable<T>.Count()`.
- Each enumeration of an `IQueryable` is a new execution.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** LINQ queries are deferred: the expression tree captures the variable `minPrice` (a closure), and the SQL is built and sent when the query is enumerated. Which `Count()` runs depends on the static type of the variable.

**Answer:** Observed:

```
count 407, list 407, queries 2
IEnumerable Count 407, SQL: SELECT b."Id", b."AuthorId", b."Description", b."Price", b."PublishedAt", b."Title" FROM "Books" AS b WHERE b."Price" < 20.0
IQueryable Count 407, SQL: SELECT count(*)::int FROM "Books" AS b WHERE b."Price" < 20.0
two foreach -> queries 2
```

- (1) Both results use 20, not 10: the closure reads `minPrice` at execution time. Two queries ran (`Count()` and `ToList()` are separate executions).
- (2) `Cheap` returns `IEnumerable<Book>`, so `Count()` is the in-memory LINQ one: it downloads all 407 rows (all columns), builds tracked entities, and counts them in C#.
- (3) `CheapQ` keeps `IQueryable<Book>`, so `Count()` becomes `SELECT count(*)`: one number returned.
- (4) Each `foreach` over the `IQueryable` re-executes it: 2 queries.

Restructure: materialise once when you need several passes, and keep `IQueryable` as the return type for composable pieces:

```csharp
var books = await CheapQ(db).Where(b => b.AuthorId == 1).ToListAsync();   // 1 query
var total = books.Sum(b => b.Price);
var any   = books.Any();
var max   = books.Max(b => b.Price);
```

```
IQueryable q                 each terminal call = one SQL round trip
  q.Count()   --> SQL #1
  q.ToList()  --> SQL #2
  foreach q   --> SQL #3
List<T> list = q.ToListAsync()   --> SQL #1, then everything in memory
```

**Why the alternatives fail:**
- Declaring the helper as returning `IEnumerable<T>` "to hide EF": it silently turns every later `Count`, `Any` or `Where` into in-memory work on a full download.
- Calling `ToList()` immediately in the helper: fine for one use, but it blocks callers from adding a filter or a projection on the server.
- Enumerating a query several times because "it is cached": EF does not cache results; only the translated query plan is cached.

**Trade-offs:** Materialising once gives consistency within the method and one round trip, at the cost of loading all rows (not good if you only need a count or a total; then run a dedicated `Count` or `SumAsync`). Returning `IQueryable` from repository methods exposes the query shape to callers, which couples them to EF and makes it easy to forget where it executes.

**Common mistakes:**
- Changing a captured variable after building the query and being surprised.
- Using `Any()` after `ToList()` in a guard and a `Count()` in a log line, doubling the queries.
- Returning `IEnumerable<T>` from a method that wraps a `DbSet` query.

**Follow-up twist:** can a missing `await` produce a similar surprise? Yes: `var t = q.ToListAsync();` without `await` starts the query immediately and gives you a `Task`; if you then use the same `DbContext` for another query before it finishes, EF throws "a second operation was started on this context".

</details>

---

### Scenario 5.10: The daily invoice screen that scans half a million rows

**Level:** Expert
**Concepts:** Non-sargable predicates, EXPLAIN ANALYZE, index use
**Time to attempt:** 20-40 min

**Situation**
The billing screen lists all invoices issued on a chosen day. The table `Invoices` has 500,000 rows (one per minute from 2020-01-01), an index on `IssuedAt` (`timestamptz`), and about 1,440 rows per day. Users complain the screen takes a fraction of a second more with every month of data. The query:

```csharp
var day = new DateTime(2020, 6, 15, 0, 0, 0, DateTimeKind.Utc);
var rows = await db.Invoices
    .Where(i => i.IssuedAt.Date == day.Date)
    .ToListAsync();
```

The developer is certain "the column is indexed, so it must use the index".

**Your task**
1. Show what SQL this produces and what the plan will do. Use `EXPLAIN (ANALYZE)` in your reasoning.
2. Rewrite the filter so the index is usable and give the new plan.
3. DECIDE: when would you add an expression index instead of rewriting the query? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A function applied to the column value means the index on the raw column cannot be searched directly.
- A day is a half-open range `[day, day + 1 day)`.
- Where does rewriting the query not work?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `i.IssuedAt.Date` is translated into a function of the column, so the planner cannot seek the plain index on `IssuedAt`. It must evaluate the function for every row (sequential scan).

**Answer:** Observed SQL:

```sql
-- @day_Date='2020-06-15T00:00:00.0000000Z' (DbType = DateTime)
SELECT i."Id", i."IssuedAt", i."Total"
FROM "Invoices" AS i
WHERE date_trunc('day', i."IssuedAt", 'UTC') = @day_Date
```

Observed plan (`EXPLAIN (ANALYZE, COSTS OFF, TIMING OFF)`, session time zone UTC):

```
Gather (actual rows=1440 loops=1)
  Workers Planned: 2
  ->  Parallel Seq Scan on "Invoices" i (actual rows=480 loops=3)
        Filter: (date_trunc('day', "IssuedAt", 'UTC') = '2020-06-15 00:00:00+00')
        Rows Removed by Filter: 166187
        Buffers: shared hit=3185
Execution Time: 258.427 ms
```

All 500,000 rows are read (3 workers x about 166,000 rows removed plus the 1,440 kept) to return 1,440. Fix: compare the raw column with a range:

```csharp
var from = day;                // 2020-06-15 00:00 UTC
var to   = day.AddDays(1);
var rows = await db.Invoices
    .Where(i => i.IssuedAt >= from && i.IssuedAt < to)
    .ToListAsync();
```

```sql
SELECT i."Id", i."IssuedAt", i."Total"
FROM "Invoices" AS i
WHERE i."IssuedAt" >= @from AND i."IssuedAt" < @to
```

```
Index Scan using "IX_Invoices_IssuedAt" on "Invoices" i (actual rows=1440 loops=1)
  Index Cond: (("IssuedAt" >= '2020-06-15 00:00:00+00') AND ("IssuedAt" < '2020-06-16 00:00:00+00'))
  Buffers: shared hit=16
Execution Time: 0.435 ms
```

Both queries returned 1,440 rows (60 x 24, which we verified through EF). Approximately 258 ms versus 0.4 ms in this run (dev laptop, warm cache, so treat the ratio as indicative, not a promise), and 3,185 buffers versus 16.

```
Non-sargable:  f(IssuedAt) = x   -> for each of 500,000 rows: compute f, compare
Sargable:      IssuedAt in [a, b) -> descend B-tree to a, read 1,440 entries, stop at b
```

**Why the alternatives fail:**
- Adding a second plain index: the planner still cannot use it for `date_trunc(...) = x`.
- `ToList()` first and filtering `.Date` in memory: loads all 500,000 rows.
- Converting the column to `date`: changes the model and loses the time of day that the screen also shows.

**Trade-offs:** The range form also requires care with time zones: "day" must be defined in one explicit zone, and the range converted to UTC instants. An expression index (`CREATE INDEX ... ON "Invoices" (date_trunc('day', "IssuedAt", 'UTC'))`) lets the original predicate be fast, but costs write overhead and only matches that exact expression (including the zone argument), so it is a good answer only when many different queries need the same derived key (for example a "day" grouping).

**Common mistakes:**
- Testing with a small table: with 1,000 rows PostgreSQL scans sequentially either way and both forms look equal.
- Using an inclusive upper bound (`<= day.AddDays(1)`) that also returns midnight of the next day.
- Forgetting `ANALYZE` after bulk loading, so the planner misestimates and chooses a bad plan.

**Follow-up twist:** a search box does `Title.ToLower().Contains(term)`. Is an ordinary B-tree on `Title` helpful? No: a leading-wildcard `LIKE`/`strpos` is not sargable for a B-tree either; you would need a trigram (`pg_trgm`) GIN index or full-text search, and you would call `EF.Functions.ILike` so the expression matches the index.

</details>

---

### Scenario 5.11: Should we compile this query?

**Level:** Expert
**Concepts:** EF.CompileAsyncQuery, Contains parameterisation, measuring
**Time to attempt:** 20-40 min

**Situation**
A hot endpoint, `GET /books/{id}`, runs about 2,000 times per second across the fleet. The CPU profile shows part of the time inside EF Core query compilation. A colleague wants to convert every repository query to `EF.CompileAsyncQuery` "for speed". Another worries that a different query, `ids.Contains(b.Id)` with lists of varying length (1 to 500 ids), fills the query cache with thousands of distinct SQL shapes. You are asked for a data-driven decision.

```csharp
static readonly Func<ShopContext, int, Task<Book?>> ById =
    EF.CompileAsyncQuery((ShopContext c, int id) =>
        c.Books.AsNoTracking().FirstOrDefault(b => b.Id == id));

// usage
var book = await ById(db, 5);

// the other query
var ids = new List<int> { 1, 2, 3 };
var r1 = await db.Books.Where(b => ids.Contains(b.Id)).Select(b => b.Id).ToListAsync();
ids.Add(4);
var r2 = await db.Books.Where(b => ids.Contains(b.Id)).Select(b => b.Id).ToListAsync();
```

**Your task**
1. What does `EF.CompileAsyncQuery` save compared with a normal LINQ query, and what does it not save?
2. Run both queries and say whether the `Contains` query with 3 ids and 4 ids produces different SQL.
3. DECIDE: do you adopt compiled queries broadly, selectively or not at all? State how you would measure.

<details>
<summary>Hints (try first without opening)</summary>

- EF already caches the translated query keyed on the expression shape; parameter values are not part of the key.
- Compare the two logged SQL strings for the `Contains` queries.
- A network round trip to a database is typically much larger than a few microseconds of in-process work.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Normal queries are translated once and cached; later executions hash the expression tree to find the cached plan. A compiled query skips that lookup (and some expression processing) by holding the delegate. It does not reduce the SQL execution, network, or materialisation cost.

**Answer:** Observed SQL (identical for both lists, the ids travel as one array parameter):

```sql
SELECT b."Id"
FROM "Books" AS b
WHERE b."Id" = ANY (@ids)
```

So with the Npgsql provider, `Contains` over a list does not create a new SQL shape per list length: the 3-id and the 4-id query share one cached plan and one prepared form. The cache-pollution fear does not apply here (it can apply with providers or EF versions that expand `IN (1,2,3)` into per-length SQL, so confirm with `ToQueryString`/logs on your versions).

The compiled query produced the expected SQL:

```sql
SELECT b."Id", b."AuthorId", b."Description", b."Price", b."PublishedAt", b."Title"
FROM "Books" AS b
WHERE b."Id" = @id
LIMIT 1
```

Measurement (5,000 calls per round, dev laptop, a shared machine, approximate):

```
round 0: normal 779 us/call, compiled 411 us/call
round 1: normal 429 us/call, compiled 815 us/call
round 2: normal 962 us/call, compiled 772 us/call
```

The two ranges overlap and the order flips between rounds: on this noisy machine the difference is not distinguishable from noise, and each call is dominated by the database round trip, not by EF overhead. That is the point: do not adopt on faith.

Decision: adopt selectively, only for the few queries that (1) a profiler shows spending measurable CPU in query compilation or cache lookup, and (2) are hot and simple. Process: run a benchmark with BenchmarkDotNet (or a controlled load test against a local database), alternating normal and compiled, many iterations, and compare allocations as well as time; accept only if the saving is significant for the endpoint's total latency budget.

```
request latency = network + DB execution + materialisation + EF overhead
                   |_ big _|  |_ big ___|  |_ medium _|     |_ small; compiled queries trim part of this
```

**Why the alternatives fail:**
- "Compile everything": adds code that is harder to read and change, each one with fixed parameter shapes (you cannot compose extra `Where` on it), for a gain that may be below noise.
- "Never compile": ignores that a very hot path with a simple query can profit, and that profiles may show real compile-lookup cost.
- "Replace `Contains(list)` with a manual `OR` chain to avoid cache growth": creates exactly the per-length SQL shapes you wanted to avoid.

**Trade-offs:** Compiled queries are static and limited: shape is fixed, they do not support all LINQ operators, and they take the context as a parameter. They are an optimisation for the in-process part only; if the bottleneck is the database or the network they change nothing.

**Common mistakes:**
- Benchmarking a single run, or the first run that includes JIT and cache warm-up.
- Creating the compiled delegate inside the method on every call (it must be `static readonly`).
- Expecting `FirstOrDefault` on a compiled query to be tracked or not: it follows `AsNoTracking()` in the expression.

**Follow-up twist:** if the real fix is fewer calls, what would you check first for this endpoint? That the page does not call `GET /books/{id}` repeatedly for data a single list call already returned (N+1 over HTTP), and that a response cache or batched endpoint is not cheaper than any query micro-optimisation.

</details>

---

### Scenario 5.12: One paging helper for every list endpoint

**Level:** Expert
**Concepts:** Reusable design, IOrderedQueryable, count cost, projection translation
**Time to attempt:** 20-40 min

**Situation**
Your team has 14 list endpoints (books, orders, customers ...). Each reimplements paging slightly differently: some forget `OrderBy`, some run `Count()` on every page, some load entities and map in memory, and the page size is unbounded on three of them. You are asked to design one helper that makes the correct way the easy way. Requirements: ordering mandatory (compile-time), page size capped at 200, the total count optional (the UI only needs it on the first page), projections translated to SQL with only the selected columns, and no tracking.

A first attempt put the projection before the ordering so the caller could order by the DTO:

```csharp
var result = await db.Books.AsNoTracking()
    .Where(b => b.Price < 20)
    .Select(b => new BookListItem(b.Id, b.Title, b.Price, b.Author!.Name))
    .OrderBy(x => x.Price).ThenBy(x => x.Id)
    .ToPagedAsync(page: 3, pageSize: 25, withTotal: true);   // helper takes IOrderedQueryable<T>
```

It compiled, but at runtime threw an `InvalidOperationException` ("The LINQ expression ... .OrderBy(b => new BookListItem(...).Price) could not be translated").

**Your task**
1. Explain why that failed, and restructure the API so ordering stays on the entity and the projection is applied last.
2. Write the helper and show the SQL it produces for page 3 of a filtered list (25 per page).
3. DECIDE: should the count query run on every request? Justify, and say what you would do for huge tables.

<details>
<summary>Hints (try first without opening)</summary>

- Ordering by a property of an object that was just constructed with a constructor is hard for EF to translate.
- `Select` on an ordered query returns `IQueryable`, not `IOrderedQueryable`, so a helper parameter typed `IOrderedQueryable<T>` cannot take it directly.
- Pass the projection as an `Expression<Func<TSource, TResult>>` parameter.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `OrderBy(x => x.Price)` after a `Select(b => new BookListItem(...))` refers to a member of a constructed record; with a constructor-initialised projection EF cannot reliably map that member back to a column, so translation failed (seen as the exception above). Also, `Select` returns `IQueryable<T>`, so a helper that demands `IOrderedQueryable<T>` can only receive a query ordered after the select. Both problems go away if the caller orders the entity query and gives the helper the projection separately.

**Answer:** Verified helper:

```csharp
public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int? TotalCount);

public static class PagingExtensions
{
    // IOrderedQueryable<TSource>: forgetting OrderBy is a compile error.
    public static async Task<PagedResult<TResult>> ToPagedAsync<TSource, TResult>(
        this IOrderedQueryable<TSource> query, Expression<Func<TSource, TResult>> select,
        int page, int pageSize, bool withTotal, CancellationToken ct = default)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 200);
        int? total = withTotal ? await query.CountAsync(ct) : null;
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).Select(select).ToListAsync(ct);
        return new PagedResult<TResult>(items, page, pageSize, total);
    }
}

public sealed record BookListItem(int Id, string Title, decimal Price, string AuthorName);

var result = await db.Books.AsNoTracking()
    .Where(b => b.Price < 20)
    .OrderBy(b => b.Price).ThenBy(b => b.Id)               // unique tie-breaker
    .ToPagedAsync(b => new BookListItem(b.Id, b.Title, b.Price, b.Author!.Name),
                  page: 3, pageSize: 25, withTotal: true);
```

Observed: `items 25, total 407, first BookListItem { Id = 708, Title = Book 15-8, Price = 5, AuthorName = Author 15 }`, and two statements:

```sql
SELECT count(*)::int
FROM "Books" AS b
WHERE b."Price" < 20.0

SELECT b0."Id", b0."Title", b0."Price", a."Name"
FROM (
    SELECT b."Id", b."AuthorId", b."Price", b."Title"
    FROM "Books" AS b
    WHERE b."Price" < 20.0
    ORDER BY b."Price", b."Id"
    LIMIT @p1 OFFSET @p
) AS b0
INNER JOIN "Authors" AS a ON b0."AuthorId" = a."Id"
ORDER BY b0."Price", b0."Id"
```

Note the count has no `ORDER BY` (EF drops it), and the page is cut before joining the author, so the join runs on 25 rows. Also observed: `pageSize clamped to 200, total null? True, queries 1` for a call asking for 1,000 per page without a total.

```
caller:  Where -> OrderBy(.., Id) --> helper --> [Count?] + Skip/Take --> Select(projection) --> list
                    ^ compile-time: IOrderedQueryable            ^ translated last, only needed columns
```

Count decision: not on every request. The count scans the filtered rows (for 407 rows trivial; for 5 million rows with a selective-less filter it can cost far more than the page itself), so have the client ask for the total only on the first page (`withTotal: page == 1`) and reuse it; for very large tables show "more than 10,000" using `Take(10_001).Count()` or an estimate from statistics instead of an exact total.

**Why the alternatives fail:**
- `Select` before `OrderBy`: the ordering over a constructed object failed to translate in this setup; we re-ran it with an anonymous type (`new { b.Id, b.Price, N = b.Author!.Name }`) and `OrderBy` after the `Select` did translate, so the failure is specific to the constructor call. Even then you would not get compile-time safety on the ordering.
- Returning entities and mapping after `ToPagedAsync`: pulls every column (including `Description`) and tracks entities.
- Letting callers pass `pageSize` unchecked: `?pageSize=1000000` becomes a denial-of-service lever.

**Trade-offs:** The helper hides paging details but cannot express keyset pagination (that needs a different API taking the last key). The ordering is fixed to what the caller supplied before the call, and the projection can only reference what EF can translate. `Count` and the page are two statements, so under concurrent writes the total may not match the page content exactly.

**Common mistakes:**
- Applying `Skip/Take` after the projection and the join, making the join run on all rows first in some shapes.
- Running the count even when the filter makes it equal to the page length.
- Accepting a client-controlled `OrderBy` string without an allow-list (see Scenario 5.8).

**Follow-up twist:** the product wants "export all 5 million rows to CSV". Should it use the helper page by page with offset? No: stream with keyset pagination or `AsAsyncEnumerable()` on a no-tracking projection, so memory stays flat and the cost does not grow per page.

</details>

---

**Topic 5 summary: patterns to remember**
- Count the round trips first: log the SQL, and treat a query inside a loop as an N+1 until proven otherwise; a projection with `Select` usually replaces it with one statement.
- Read-only code should project to what it shows (`Select`) and use no-tracking; load tracked entities with `Include` only when you will modify and save them.
- A `Where` that cannot be translated should throw, never be "fixed" with `AsEnumerable()` or an early `ToList()`; move the rule into an expression the provider understands.
- Two or more sibling collection `Include`s multiply rows; use `AsSplitQuery` (and accept more round trips and weaker consistency) or project counts instead.
- Every `Skip/Take` needs a deterministic `OrderBy` ending in a unique key; use keyset pagination when depth or table size makes the offset cost grow.
- Parameters carry values, never identifiers: use `FromSql`/`ExecuteSql` (interpolated, parameterised), avoid `FromSqlRaw` with `$""`, and map dynamic column choices through an allow-list.
- Keep the return type `IQueryable` until you have decided where to execute, and materialise once if you need several passes.
- Do not wrap columns in functions in filters; compare the raw column with a range, and confirm with `EXPLAIN (ANALYZE)` on realistic data volumes before and after.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Detect N+1 from logged SQL and fix it with a projection or Include | [ ] | [ ] |
| Choose a tracking mode and predict identity and fixup behaviour | [ ] | [ ] |
| Fix cartesian explosions, unstable paging and non-sargable filters | [ ] | [ ] |
| Write raw SQL safely and decide whether a compiled query or helper is worth it | [ ] | [ ] |


---

## Topic 6: EF Core modelling and data integrity

> **What this topic trains:** turning a domain model into a PostgreSQL schema you can trust: explicit mappings, delete behaviours, soft delete, concurrency, transactions, bulk writes, converters, and migrations that do not lose data. Every scenario was checked against a real PostgreSQL server, so the SQL and error messages you see are real.

*Verified with .NET SDK 11.0.100 targeting net10.0 (runtime 10.0.15), EF Core 10.0.0, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0 and PostgreSQL 18.7. Timings are measured on a dev laptop and are approximate.*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Read the DDL EF Core generates for a model and fix weak defaults (`text`, unbounded `numeric`, `timestamptz` for dates) with Fluent API configuration classes.
- [ ] Predict what a delete does for required and optional relationships, with and without the dependents loaded.
- [ ] Choose between int, string and native enum storage for a C# enum and defend the choice.
- [ ] Implement soft delete with a global query filter and keep unique indexes correct with a partial index.
- [ ] Detect lost updates with an optimistic concurrency token (`xmin`) and handle `DbUpdateConcurrencyException` or avoid it with an atomic `UPDATE`.
- [ ] Read a scaffolded migration critically (drop-and-add versus rename) and apply a risky column change safely with expand and contract.
- [ ] Decide when a transaction is needed, and use it correctly with a retrying execution strategy.
- [ ] Choose between tracked `SaveChanges` and `ExecuteUpdate`/`ExecuteDelete`, knowing what the bulk methods skip.
- [ ] Write value converters with value comparers, or prefer native Npgsql array and JSON mappings.
- [ ] Handle unique-violation races (`23505`) with catch-and-reread or `ON CONFLICT`.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 6.1 | The bookstore table that stores everything as text | Beginner | Default conventions, Fluent API, `IEntityTypeConfiguration`, column types |
| 6.2 | Delete the author, delete the publisher | Beginner | Delete behaviours, cascade, ClientSetNull, FK violations |
| 6.3 | Reordering an enum silently rewrites history | Beginner | Enum storage, value conversion to string, check constraints |
| 6.4 | The customer who cannot re-register | Intermediate | Soft delete, global query filter, partial unique index |
| 6.5 | Two clerks sell the last copies | Intermediate | Optimistic concurrency, `xmin`, `DbUpdateConcurrencyException` |
| 6.6 | The rename that deletes a column | Intermediate | Migrations, scaffolding review, `RenameColumn` |
| 6.7 | An order without stock | Advanced | Transactions, `SaveChanges` atomicity, execution strategies |
| 6.8 | Raise 10,000 prices | Advanced | `ExecuteUpdate`, change tracker, bulk trade-offs |
| 6.9 | Tags that refuse to save | Advanced | Value converters, value comparers, Npgsql arrays |
| 6.10 | Soft delete you cannot forget | Expert | `SaveChangesInterceptor`, cascades, bypass paths |
| 6.11 | Twenty requests, one new tag | Expert | Unique violations, get-or-create races, `ON CONFLICT` |
| 6.12 | Turning a text column into an integer | Expert | Type-change migrations, `USING`, expand and contract |

---

### Scenario 6.1: The bookstore table that stores everything as text

**Level:** Beginner
**Concepts:** Default conventions, Fluent API, `IEntityTypeConfiguration`, column types
**Time to attempt:** 5-10 min

**Situation**
You join a bookstore project. The entity below was added with no mapping configuration. The `Books` table will hold about 2 million rows, ISBN-13 values are looked up constantly, and the finance team complains that prices such as 12.345 appear in reports. A reviewer asks what the database actually looks like. You run `Database.GenerateCreateScript()` and get this DDL.

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string? Subtitle { get; set; }
    public string Isbn { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime PublishedAt { get; set; }   // only the date matters
}
```

```sql
CREATE TABLE "Books" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Title" text NOT NULL,
    "Subtitle" text,
    "Isbn" text NOT NULL,
    "Price" numeric NOT NULL,
    "PublishedAt" timestamp with time zone NOT NULL,
    CONSTRAINT "PK_Books" PRIMARY KEY ("Id")
);
```

**Your task**
1. List at least four weaknesses in this schema for a production bookstore.
2. Refactor the configuration into an `IEntityTypeConfiguration<Book>` that fixes them. Decide on a length for `Title` and justify it.
3. What happens when someone inserts a 201-character title after your fix, and where is the error raised?

<details>
<summary>Hints (try first without opening)</summary>

- Look at every column and ask: what is the maximum, what must be unique, what precision does money need.
- `PublishedAt` is a date, not a moment in time.
- A length limit is enforced by the database, not by EF Core.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** EF Core conventions are designed to make a model work, not to make it production-ready. Walk the DDL column by column.
- `Title`, `Subtitle`, `Isbn` are `text`: unbounded, so nothing stops a 5 MB string.
- `Isbn` has no unique index: duplicate books are possible and lookups scan 2 million rows.
- `Price` is `numeric` with no precision or scale, so 12.345 is stored exactly and no rounding rule exists.
- `PublishedAt` is `timestamp with time zone`: a calendar date does not have a time zone, and a `DateTime` with a time part sneaks in.
- The table is named `"Books"` (quoted, mixed case), which forces quoting in every hand-written query. Whether to change that is a team convention choice.

**Answer:**

```csharp
public class BookConfig : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> b)
    {
        b.ToTable("books");
        b.Property(x => x.Title).HasMaxLength(200);
        b.Property(x => x.Subtitle).HasMaxLength(200);
        b.Property(x => x.Isbn).HasMaxLength(13).IsFixedLength();
        b.HasIndex(x => x.Isbn).IsUnique();
        b.Property(x => x.Price).HasPrecision(10, 2);
        b.Property(x => x.PublishedAt).HasColumnType("date");
    }
}
// in the DbContext:
protected override void OnModelCreating(ModelBuilder b) =>
    b.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
```

Real generated DDL after the fix:

```sql
CREATE TABLE books (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Title" character varying(200) NOT NULL,
    "Subtitle" character varying(200),
    "Isbn" character(13) NOT NULL,
    "Price" numeric(10,2) NOT NULL,
    "PublishedAt" date NOT NULL,
    CONSTRAINT "PK_books" PRIMARY KEY ("Id")
);

CREATE UNIQUE INDEX "IX_books_Isbn" ON books ("Isbn");
```

Saving a price of `12.345m` and reading it back gave `12.35` (observed): PostgreSQL rounds to scale 2. Title length 200 is a business decision: the longest real book titles are well under that, and a limit gives the UI a number to validate against. For the length question, the 201-character insert fails at the database:

```
DbUpdateException / 22001: value too long for type character varying(200)
```

Because EF Core does not validate lengths itself, the error appears at `SaveChanges`, so also validate at the API boundary (a 400 is better than a 500).

**Why the alternatives fail:**
- "Use `[MaxLength]` attributes only": works, but mixes persistence concerns into the entity and gets messy for indexes, precision and column types. It is acceptable for small projects; configuration classes scale better.
- "Leave `text`, PostgreSQL has no performance penalty for it": true that `varchar(n)` is not faster, but the limit is still a data-integrity rule; without it bad input is stored silently.
- "Make `Isbn` unique in application code (check before insert)": two simultaneous requests both pass the check. Only a unique index is safe (see Scenario 6.11).

**Trade-offs:** Tight limits mean a migration whenever the rule changes. `character(13)` pads shorter values with spaces, so it suits only truly fixed-length codes; `varchar(13)` is the safer default if you are unsure.

**Common mistakes:**
- Setting `HasMaxLength` and forgetting the API validator, so users see a 500.
- Choosing `float`/`double` for money.
- Putting dozens of mappings in `OnModelCreating` until it is unreadable.

**Follow-up twist:** You add the configuration class but the table still shows `text` columns. Why might that be, and what do you check? The migration was never generated or applied (the model changed, the database did not), or the class is in another assembly that `ApplyConfigurationsFromAssembly` is not scanning. A related trap seen while verifying this topic: the model is cached per `DbContext` type, so a context that behaves differently by constructor argument still reuses the first model built.

</details>

---

### Scenario 6.2: Delete the author, delete the publisher

**Level:** Beginner
**Concepts:** Delete behaviours, cascade, ClientSetNull, FK violations
**Time to attempt:** 5-10 min

**Situation**
A bookstore model has two relationships. `Book.AuthorId` is a non-nullable `int` (a book must have an author). `Book.PublisherId` is a nullable `int?` (self-published books exist). There is no explicit `OnDelete` configuration anywhere. Two books exist, both written by author 1 and both published by publisher 1. A developer writes three snippets, each run on a freshly seeded database. In snippet A and B the entity is created as a stub (`new Author { Id = 1 }`) and attached for deletion without loading its books. In snippet C the publisher is loaded with `Include(p => p.Books)`.

```csharp
// A
db.Authors.Remove(new Author { Id = 1 });
await db.SaveChangesAsync();

// B
db.Publishers.Remove(new Publisher { Id = 1 });
await db.SaveChangesAsync();

// C
var p = await db.Publishers.Include(x => x.Books).SingleAsync();
db.Remove(p);
await db.SaveChangesAsync();
```

**Your task**
1. Predict the outcome of A, B and C (exception, or how many books remain and what their `PublisherId` is).
2. Explain which part of the behaviour lives in the database and which part lives in the change tracker.
3. Decide: should `Book -> Publisher` stay as it is, or become cascade or restrict? Justify for a bookstore that keeps order history.

<details>
<summary>Hints (try first without opening)</summary>

- The default delete behaviour depends on whether the foreign key is required.
- For optional relationships EF Core can only null out dependents it knows about.
- Look at the `ON DELETE` clause in each foreign key.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Defaults: required relationship -> `Cascade`; optional relationship -> `ClientSetNull`. Cascade is also created in the database (`ON DELETE CASCADE`). `ClientSetNull` means EF sets the FK to null on dependents it has tracked, and the database FK has no cascade action (plain `NO ACTION`, which raises an error).

Real DDL for the two foreign keys:

```
CONSTRAINT "FK_Books_Authors_AuthorId" FOREIGN KEY ("AuthorId") REFERENCES "Authors" ("Id") ON DELETE CASCADE,
CONSTRAINT "FK_Books_Publishers_PublisherId" FOREIGN KEY ("PublisherId") REFERENCES "Publishers" ("Id")
```

```
 Delete behaviour      Who acts?                  Dependents not loaded
 -------------------   ------------------------   ----------------------
 Cascade               database (ON DELETE)       deleted by the database
 ClientSetNull         change tracker only        FK violation, error
 SetNull               database (ON DELETE)       FK set to null by DB
 Restrict / NoAction   nobody                     FK violation, error
```

**Answer:** _(observed output)_

```
A) author removed, books not loaded -> books left: 0
B) publisher removed, books not loaded -> DbUpdateException: 23503: update or delete on table "Publishers" violates foreign key constraint "FK_Books_Publishers_PublisherId" on table "Books"
C) publisher removed, books loaded -> books left: 2, with PublisherId null: 2
```

- A: the database cascades; both books vanish even though EF never saw them.
- B: EF knows nothing about the books, so it cannot null them; the database refuses the delete.
- C: EF sees the two tracked books, issues `UPDATE ... SET "PublisherId" = NULL` for each, then deletes the publisher.

Decision: keep `ClientSetNull` only if you always load dependents, which is fragile (the same code behaves differently depending on an `Include`). Better to state the intent: configure `OnDelete(DeleteBehavior.SetNull)` so the database nulls the FK regardless of what is loaded. For a store that keeps history, never cascade from publisher to books; and consider whether author deletion should cascade at all (Scenario 6.4 explains why soft delete usually replaces both).

```csharp
b.HasOne(x => x.Publisher).WithMany(p => p.Books)
 .HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.SetNull);
b.HasOne(x => x.Author).WithMany(a => a.Books)
 .HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
```

**Why the alternatives fail:**
- "Cascade everywhere, it is simplest": one wrong delete wipes the catalogue; cascades are silent and irreversible.
- "Always `Include` the dependents before deleting": loads possibly thousands of rows just to null them and still breaks the day someone forgets.
- "Catch the exception and ignore": hides the integrity rule instead of choosing a policy.

**Trade-offs:** `SetNull` and `Cascade` push work into the database (fast, consistent, but invisible to EF events and interceptors). `Restrict` is the safest and forces the caller to decide, at the cost of more code.

**Common mistakes:**
- Assuming the C# nullable `int?` means the database will null the column by itself.
- Expecting cascade in the database to also update already-tracked entities in memory.
- Testing deletes only with loaded graphs, so production (stub deletes) behaves differently.

**Follow-up twist:** What changes if `AuthorId` were `int?` and you ran snippet A? The default becomes `ClientSetNull`, so A would throw the same 23503 error as B. Required versus optional flips the default from silent cascade to hard failure.

</details>

---

### Scenario 6.3: Reordering an enum silently rewrites history

**Level:** Beginner
**Concepts:** Enum storage, value conversion to string, check constraints
**Time to attempt:** 5-10 min

**Situation**
An order has a status stored as an enum. EF Core maps enums to `integer` by default. After one year, a developer wants the enum "in logical order" and inserts `Cancelled` after `Pending`. The table has 400,000 orders, and about 120,000 of them are `Paid`. The old and new definitions follow.

```csharp
public enum OrderStatus   { Pending = 0, Paid = 1, Shipped = 2 }                    // v1
public enum OrderStatusV2 { Pending = 0, Cancelled = 1, Paid = 2, Shipped = 3 }     // v2
```

You simulate the deploy: insert a paid order with v1, then read it with a context using v2. The reading context prints the status.

**Your task**
1. Predict what status the paid order shows after the v2 deploy and what that means for the 120,000 paid orders.
2. Propose a storage approach that survives enum edits. Show the EF configuration.
3. Decide between string conversion and a native PostgreSQL enum type, and justify. Mention what each costs.

<details>
<summary>Hints (try first without opening)</summary>

- The database stores the number, not the name.
- A stored name keeps its meaning when the C# declaration order changes.
- A `CHECK` constraint can stop typos and retired values from being inserted.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** An integer column has no idea which name a number stands for; the meaning lives only in the C# enum. Changing the numbers changes the meaning of every stored row without any migration or error.

**Answer:** _(observed)_

```
int column, after enum edit, the paid order now reads as: Cancelled
```

So the 120,000 paid orders would be reported as cancelled, probably refunding or hiding them, with no exception to warn anyone.

Fix: store the name.

```csharp
b.Entity<Order>().Property(o => o.Status)
    .HasConversion<string>().HasMaxLength(20);
b.Entity<Order>().ToTable(t => t.HasCheckConstraint(
    "ck_orders_status", "\"Status\" IN ('Pending','Paid','Shipped')"));
```

Real DDL and behaviour:

```sql
CREATE TABLE "Orders" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Status" character varying(20) NOT NULL,
    CONSTRAINT "PK_Orders" PRIMARY KEY ("Id"),
    CONSTRAINT ck_orders_status CHECK ("Status" IN ('Pending','Paid','Shipped'))
);
-- query:  WHERE o."Status" = 'Paid'
-- raw insert of 'Refunded' -> 23514: new row for relation "Orders" violates check constraint "ck_orders_status"
```

Decision between string and native enum (the native type is described from the Npgsql documentation, not tested here):
- String + check constraint: readable in SQL, easy to add a value (alter the check constraint), works with every tool. Costs a few bytes per row and an `ORDER BY` that sorts alphabetically, not by lifecycle.
- Native PostgreSQL enum (`CREATE TYPE ... AS ENUM`, mapped with `MapEnum`): compact and ordered, but adding or removing values is awkward, and migrations are more fiddly.
For most business apps choose string plus check constraint; it is the simplest approach that is safe against reordering.

**Why the alternatives fail:**
- "Pin the numbers with explicit `= 1`, `= 2` and never reorder": works until someone forgets; it is a convention, not an enforced rule.
- "Add `Cancelled = 3` at the end instead": the right instinct for integers, but the column is still unreadable in SQL reports and the check constraint cannot say which numbers are valid by name.
- "Just trust the code review": the failure is silent in production.

**Trade-offs:** Strings take more space (an index on 400,000 rows is larger) and renaming an enum member now needs a data migration (`UPDATE ... SET "Status" = 'New' WHERE "Status" = 'Old'`).

**Common mistakes:**
- Converting to string but leaving the column unbounded and without a check.
- Ordering by the string column and expecting lifecycle order.
- Forgetting existing rows when switching an int column to string (the migration needs a data step).

**Follow-up twist:** You already have 400,000 integer rows in production. How do you switch to strings? Add the new string column, backfill with `UPDATE ... SET "StatusText" = CASE "Status" WHEN 0 THEN 'Pending' WHEN 1 THEN 'Paid' WHEN 2 THEN 'Shipped' END`, switch the code, drop the old column later. The same expand-and-contract idea appears in Scenario 6.12.

</details>

---

### Scenario 6.4: The customer who cannot re-register

**Level:** Intermediate
**Concepts:** Soft delete, global query filter, partial unique index
**Time to attempt:** 10-20 min

**Situation**
A library app soft-deletes customers: `IsDeleted = true`, plus a global query filter so normal queries hide them. Email must be unique. Support gets 15 tickets a week: "I deleted my account and now I cannot sign up again with the same email, it says the email is already used." Your teammate cannot reproduce it in the UI because the deleted customer is invisible there. The model is:

```csharp
public class Customer
{
    public int Id { get; set; }
    public string Email { get; set; } = "";
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
}

protected override void OnModelCreating(ModelBuilder b)
{
    var e = b.Entity<Customer>();
    e.HasQueryFilter(c => !c.IsDeleted);
    e.HasIndex(c => c.Email).IsUnique();
}
```

**Your task**
1. Reproduce the failure in your head: after soft-deleting `ann@example.com`, what error does registering the same email again raise, and at which layer?
2. Fix it without hard-deleting rows. Show the configuration.
3. Decide: should the registration code also check for a deleted customer and "restore" it instead? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- The query filter only affects EF queries; the database index knows nothing about it.
- PostgreSQL supports indexes that cover only some rows.
- Look at the SQL EF generates for a filtered query.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The global filter is added by EF to `SELECT` statements as `WHERE NOT (c."IsDeleted")`. The unique index, however, covers all rows, deleted or not. A "deleted" row still occupies its email value, so the second insert collides. The check-before-insert code (`AnyAsync(c => c.Email == ...)`) sees nothing because of the filter, so it happily proceeds to the insert and fails there.

Observed (full index):

```
visible after soft delete: 0, ignoring filter: 1
SELECT c."Id", c."DeletedAt", c."Email", c."IsDeleted"
FROM "Customers" AS c
WHERE NOT (c."IsDeleted") AND c."Email" = 'ann@example.com'
re-register failed: 23505: duplicate key value violates unique constraint "IX_Customers_Email"
```

**Answer:** use a partial unique index that only covers live rows.

```csharp
e.HasQueryFilter(c => !c.IsDeleted);
e.HasIndex(c => c.Email).IsUnique().HasFilter("\"IsDeleted\" = false");
```

Real DDL: `CREATE UNIQUE INDEX "IX_Customers_Email" ON "Customers" ("Email") WHERE "IsDeleted" = false;`. With it, the observed result is `re-register OK`. Multiple deleted rows with the same email can now coexist, which is the correct audit behaviour.

Decision on "restore": it depends on policy. If the business says "deleted means gone" (privacy request), do not reactivate old data: create a new account and keep the old row only as anonymised history. If deleted means "deactivated", restoring via `IgnoreQueryFilters()` is friendlier, but it needs an explicit user action (a "reactivate" flow), never an automatic side effect of signing up.

```
 customers table (unique email only among live rows)
 +----+-----------------+-----------+
 | Id | Email           | IsDeleted |
 +----+-----------------+-----------+
 | 1  | ann@example.com | true      |  <- not in the index
 | 2  | ann@example.com | false     |  <- the only indexed row
 +----+-----------------+-----------+
```

**Why the alternatives fail:**
- "Append a random suffix to the deleted email": destroys the real value, which you may need for audit or legal holds, and every query must remember the rule.
- "Hard delete instead": loses history and may violate foreign keys from loans.
- "Check for duplicates in code with `IgnoreQueryFilters`": still races between two requests; only the database index is atomic.

**Trade-offs:** Partial indexes are PostgreSQL-specific syntax embedded as a raw string, so renaming the column requires updating the string by hand. Also, every query that needs deleted rows must say `IgnoreQueryFilters()`.

**Common mistakes:**
- Forgetting that the same problem affects every unique index (card numbers, ISBNs, usernames).
- Adding the filter but not indexing `IsDeleted` where large tables are scanned; the partial index above also helps here.
- Using `bool IsDeleted` only; a timestamp (`DeletedAt`) tells you when.

**Follow-up twist:** A required navigation `Loan.Customer` points to a soft-deleted customer. What happens when you load `Loan` with `Include(l => l.Customer)`? EF applies the filter to the included entity, so the customer is missing, and with a required relationship EF may drop the loan from the result (inner join) or warn about the mismatched filters (from documentation, not run here). Configure a matching filter on the dependent (`Loan`) or make the navigation optional, and test the query SQL.

</details>

---

### Scenario 6.5: Two clerks sell the last copies

**Level:** Intermediate
**Concepts:** Optimistic concurrency, `xmin`, `DbUpdateConcurrencyException`
**Time to attempt:** 10-20 min

**Situation**
Your bookstore tracks `Stock` per product. During a 20-minute sale, the stock of the atlas is 5 copies. Clerk A (a web request) sells 5 and clerk B (another request) sells 3 within the same second. The code is a classic read, change, save:

```csharp
var p = await db.Products.SingleAsync(x => x.Id == id);
p.Stock -= qty;
await db.SaveChangesAsync();
```

After the sale the database shows `Stock = 2` and the warehouse is short by 3 copies: 8 were sold from 5. The last write simply overwrote the first. The table has no concurrency protection.

**Your task**
1. Name the anomaly and explain why the code above allows it even though `SaveChanges` uses a transaction.
2. Add optimistic concurrency using PostgreSQL's system column `xmin`. Show the entity, the mapping and what EF puts in the `UPDATE`.
3. Decide how the application should react to the conflict (retry, show an error, or use an atomic update). Justify with the stock example.

<details>
<summary>Hints (try first without opening)</summary>

- Both requests read 5 before either one wrote.
- Every PostgreSQL row has a hidden transaction id of the last writer.
- A `UPDATE ... WHERE Stock >= @qty` has no read phase to go stale.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** This is a lost update. A transaction around one `SaveChanges` only guarantees the write is atomic; it does not guarantee the value you read is still current. Under the default `READ COMMITTED` isolation each request sees committed data at read time and then writes a value computed from it.

```
 time ->
 Clerk A:  read stock=5 ------ write stock=0 ----------------
 Clerk B:  read stock=5 -------------------- write stock=2 --   (overwrites A)
 Result:   stock=2, but 8 copies were sold from 5
```

**Answer:** map `xmin` as a row version.

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Stock { get; set; }
    public uint Version { get; set; }   // xmin
}
// OnModelCreating:
b.Entity<Product>().Property(p => p.Version).IsRowVersion();
```

Observed SQL for each update (EF adds the token to the `WHERE` and returns the new value):

```sql
UPDATE "Products" SET "Stock" = @p0
WHERE "Id" = @p1 AND xmin = @p2
RETURNING xmin;
```

Observed run: both clerks read `stock=5 version(xmin)=801`. Clerk A saves (stock 0). Clerk B's update affects 0 rows and EF throws:

```
The database operation was expected to affect 1 row(s), but actually affected 0 row(s); data may have been modified or deleted since entities were loaded.
```

`GetDatabaseValuesAsync()` on the failed entry showed the database now holds `stock=0`. The generated `CREATE TABLE` does not include an `xmin` column because it is a system column that exists on every row.

Reaction (decision): for a stock counter, the best answer is not a retry loop but an atomic statement, because the business rule is "never below zero":

```csharp
var ok = await db.Products
    .Where(p => p.Id == id && p.Stock >= qty)
    .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - qty)) == 1;
```

Observed with stock 5: selling 5 returned `True`, selling 3 returned `False`. The loser gets a clear "not enough stock" message. Use the `xmin` token (and catch `DbUpdateConcurrencyException`, reload, show the user the new values or retry) for entities edited by humans, such as a product description, where a "someone else changed this" screen is the right UX.

**Why the alternatives fail:**
- "Wrap it in a bigger transaction": still read committed; both read 5 first.
- "Use `SERIALIZABLE` everywhere": works but forces retry handling for serialization failures on every write path and costs throughput.
- "A lock in application memory (`lock`, `SemaphoreSlim`)": works for one process only; two API instances break it.

**Trade-offs:** The token adds an extra column read and `WHERE` term on every update (small), and callers must handle conflicts. Pessimistic locking (`SELECT ... FOR UPDATE`) avoids conflicts but holds locks and risks deadlocks.

**Common mistakes:**
- Catching the exception and silently retrying with the same stale values.
- Forgetting that `ExecuteUpdate` ignores the row-version token (it has no tracked entity).
- Returning the token to a client without sending it back, so the client edit is unprotected (it must travel with the edit form).

**Follow-up twist:** An admin screen loads a product, the admin edits for 5 minutes, and saves. How do you detect a conflict across the two HTTP requests? Send the `Version` to the browser with the form, then on save set `db.Entry(product).Property(p => p.Version).OriginalValue = formVersion` before `SaveChanges`. The `WHERE xmin = @p` then compares with the value the user saw, not a fresh read.

</details>

---

### Scenario 6.6: The rename that deletes a column

**Level:** Intermediate
**Concepts:** Migrations, scaffolding review, `RenameColumn`
**Time to attempt:** 10-20 min

**Situation**
A clinic booking system has a `Customers` table with 50,000 rows. A developer renames `FullName` to `Name` and caps it at 100 characters in the same commit. `dotnet ef migrations add RenameAndLimit` succeeds. The pull request is approved because "it builds and the migration ran locally" on an empty database. Staging has real data.

```csharp
// before
public string FullName { get; set; } = "";
// after
[MaxLength(100)] public string Name { get; set; } = "";
```

Scaffolded `Up` method:

```csharp
migrationBuilder.DropColumn(name: "FullName", table: "Customers");

migrationBuilder.AddColumn<string>(
    name: "Name", table: "Customers",
    type: "character varying(100)", maxLength: 100,
    nullable: false, defaultValue: "");
```

**Your task**
1. What will staging contain in the `Name` column after this migration runs, and why did nobody notice locally?
2. Correct the migration by hand. Show the `Up` method and the SQL it produces.
3. Decide how to prevent this class of mistake in the team's workflow.

<details>
<summary>Hints (try first without opening)</summary>

- EF compares two model snapshots; it does not know you intended a rename.
- When only the name changes, EF can sometimes guess a rename; when type or length also changes, it cannot.
- Always read the migration, ideally the SQL script, before merging.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The scaffolder sees a column removed and a column added. With only the name changed it recognises a rename (observed: a rename-only change produced a single `RenameColumn`). Once the length also changed, the two columns no longer look the same (`text` versus `varchar(100)`), so it emits `DropColumn` plus `AddColumn` with `defaultValue: ""`. All 50,000 names would become empty strings, with no error. Locally the table was empty, so the loss had no visible effect.

**Answer:** hand-edit the migration into a rename followed by an alter.

```csharp
protected override void Up(MigrationBuilder migrationBuilder)
{
    migrationBuilder.RenameColumn(name: "FullName", table: "Customers", newName: "Name");
    migrationBuilder.AlterColumn<string>(name: "Name", table: "Customers",
        type: "character varying(100)", maxLength: 100, nullable: false,
        oldClrType: typeof(string), oldType: "text");
}
```

Real script generated by `dotnet ef migrations script`:

```sql
ALTER TABLE "Customers" RENAME COLUMN "FullName" TO "Name";
ALTER TABLE "Customers" ALTER COLUMN "Name" TYPE character varying(100);
```

After applying it, rows `Ann Lee` and `Bo Kim` were still present under `Name` (observed). Note that the shortening `text -> varchar(100)` will fail if any existing value is longer than 100; check with `SELECT count(*) FROM "Customers" WHERE length("FullName") > 100` first and clean the data in a preceding step. Also update the `Down` method symmetrically.

Prevention (decision): add a checklist item "read the generated migration; any `DropColumn`/`DropTable` needs a reason in the PR"; generate and review the SQL with `migrations script`; and test migrations against a copy of staging data, not an empty database. Alternatively split the commit: rename first (EF detects it), length change second.

**Why the alternatives fail:**
- "Let EF handle it, it is smart": its rename detection is a heuristic and only works for an otherwise identical column.
- "Run it and restore from backup if it breaks": silent data loss is only noticed days later, when backups may already have rotated.
- "Edit the database by hand and mark the migration applied": the next environment still gets the destructive version.

**Trade-offs:** Hand-edited migrations drift from what the scaffolder would write, so the model snapshot must still match (it does, as the snapshot is generated from the model, not from your edit). Splitting into two commits is more ceremony but safe by construction.

**Common mistakes:**
- Testing only on an empty or seed-only database.
- Editing an already-applied migration instead of adding a new one.
- Reviewing the `.cs` file but not the SQL the provider will produce.

**Follow-up twist:** Your team runs migrations automatically at application start-up. Is that safe for this change? Not for a large table: the `ALTER ... TYPE` step rewrites rows under an exclusive lock, and with several instances starting at once they race for the same migration. Prefer a script or a bundle run once in the deployment pipeline.

</details>

---

### Scenario 6.7: An order without stock

**Level:** Advanced
**Concepts:** Transactions, `SaveChanges` atomicity, execution strategies
**Time to attempt:** 20-40 min

**Situation**
In a warehouse system, placing an order inserts an `Order` row and decrements `Stock`. `Stock.Quantity` has a `CHECK ("Quantity" >= 0)` constraint. Support reports 40 orders last week that exist but have no stock effect, so the shelf counts are wrong. The code is:

```csharp
async Task Place(AppDb db, int qty)
{
    db.Orders.Add(new Order { StockItemId = 1, Qty = qty });
    await db.SaveChangesAsync();                       // step 1
    await db.Stock.Where(s => s.Id == 1)
        .ExecuteUpdateAsync(s =>
            s.SetProperty(x => x.Quantity, x => x.Quantity - qty));  // step 2
}
```

You test with stock = 2 and an order of 5. Then someone "fixes" it with `BeginTransactionAsync`, and in staging, where the context is configured with `EnableRetryOnFailure()`, the fix throws immediately.

**Your task**
1. Predict the database state (orders count, stock quantity) after calling `Place(db, 5)` with stock 2, and explain.
2. Predict the state after wrapping the call in `BeginTransactionAsync` / `CommitAsync`. Then predict what happens in staging with `EnableRetryOnFailure()`.
3. Decide on the best fix. Is an explicit transaction needed at all? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Each `SaveChanges` is its own transaction; `ExecuteUpdate` runs immediately and separately.
- A retrying strategy must be able to re-run the whole unit of work.
- If both changes were tracked entities, how many `SaveChanges` calls would be needed?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Step 1 commits. Step 2 violates the check constraint and throws, but nothing undoes step 1.

```
 time ->
 no transaction:   [INSERT order]--commit  [UPDATE stock] --X (23514)
                   order stays, stock unchanged   <-- inconsistent

 with transaction: BEGIN [INSERT order] [UPDATE stock] --X  ROLLBACK
                   nothing stays                          <-- consistent
```

**Answer:** _(observed with stock 2, qty 5)_

```
[no transaction] PostgresException: 23514: new row for relation "Stock" violates check constraint "ck_stock_qty"
[no transaction] orders in db: 1, stock: 2
[BeginTransaction] PostgresException: 23514: ...
[BeginTransaction] orders in db: 0, stock: 2
[BeginTransaction + retry strategy, naive] InvalidOperationException: The configured execution strategy 'NpgsqlRetryingExecutionStrategy' does not support user-initiated transactions. Use the execution strategy returned by 'DbContext.Database.CreateExecutionStrategy()' to execute all the operations in the transaction as a retriable unit.
[BeginTransaction + retry strategy, naive] orders in db: 0, stock: 2
```

The retrying strategy may re-run a failed block after a transient error, so it needs the whole transaction inside one delegate:

```csharp
var strategy = db.Database.CreateExecutionStrategy();
await strategy.ExecuteAsync(async () =>
{
    await using var tx = await db.Database.BeginTransactionAsync();
    await Place(db, 5);
    await tx.CommitAsync();
});
```

Observed: this version also leaves 0 orders and stock 2 on the constraint failure (the 23514 error is not transient, so it is not retried).

Best fix (decision): avoid the explicit transaction entirely by changing both rows through the change tracker and calling `SaveChanges` once, because one `SaveChanges` is already one transaction:

```csharp
db.Orders.Add(new Order { StockItemId = 1, Qty = qty });
var item = await db.Stock.SingleAsync(s => s.Id == 1);
item.Quantity -= qty;
await db.SaveChangesAsync();
```

Observed: the call failed with `DbUpdateException`, orders in db: 0, stock: 2. Combine this with Scenario 6.5's token or atomic update if two clients can sell the same item. Use an explicit transaction only when the work cannot fit into one `SaveChanges` (mixing `ExecuteUpdate`, raw SQL, or needing generated ids midway).

**Why the alternatives fail:**
- "Catch the exception and delete the order": the compensating code can itself fail, and other readers see the half-state in between.
- "Reorder the steps (stock first)": then a failed insert leaves stock decremented; the problem only moves.
- "Disable the retry strategy": removes protection from real network blips for every other query.

**Trade-offs:** A transaction holds locks until commit, so keep it short (no HTTP calls inside). The retry wrapper means your delegate may run more than once, so it must not have non-repeatable side effects such as sending an email.

**Common mistakes:**
- Calling `ExecuteUpdate` and expecting it to join an unrelated earlier `SaveChanges`.
- Putting `Console`/email/queue publishing inside the retried delegate.
- Starting a transaction and returning an `IAsyncEnumerable` that is consumed after commit.

**Follow-up twist:** The order also needs to publish a "StockChanged" message to a broker. Can the same transaction cover it? No; the broker is a different system. Write an outbox row in the same transaction and let a separate worker publish it, so the message is sent if and only if the data committed.

</details>

---

### Scenario 6.8: Raise 10,000 prices

**Level:** Advanced
**Concepts:** `ExecuteUpdate`, change tracker, bulk trade-offs
**Time to attempt:** 20-40 min

**Situation**
Marketing wants a 10% price rise for the "travel" category: 10,000 of 20,000 books in your catalogue. The current job loads the books, loops, and saves. It takes several seconds and holds memory proportional to the rows. A colleague proposes `ExecuteUpdate`. Another colleague warns that "bulk updates skip things". The books table also has an `UpdatedAt` column that reports depend on.

```csharp
var books = await db.Books.Where(b => b.Category == "travel").ToListAsync();
foreach (var b in books)
{
    b.Price = Math.Round(b.Price * 1.10m, 2);
    b.UpdatedAt = DateTime.UtcNow;
}
await db.SaveChangesAsync();
```

**Your task**
1. Rewrite the job with `ExecuteUpdate`. Show the SQL it produces and compare the cost with the loop.
2. List at least three things the bulk statement does NOT do compared with `SaveChanges`.
3. Decide when you would keep the tracked approach instead.

<details>
<summary>Hints (try first without opening)</summary>

- `ExecuteUpdate` translates a lambda into one SQL `UPDATE`.
- Think about the change tracker, concurrency tokens, interceptors and in-memory entities.
- A rarely used but important question: what does an already-loaded entity show afterwards?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The loop does 10,000 entity materialisations, change detection, then 10,000 `UPDATE` statements (sent in batches). The work the database has to do is "multiply a column for some rows", which one SQL statement can do.

**Answer:**

```csharp
var rows = await db.Books
    .Where(b => b.Category == "travel")
    .ExecuteUpdateAsync(s => s
        .SetProperty(b => b.Price, b => Math.Round(b.Price * 1.10m, 2))
        .SetProperty(b => b.UpdatedAt, DateTime.UtcNow));
```

Observed SQL:

```sql
UPDATE "Books" AS b
SET "Price" = round(b."Price" * 1.1, 2),
    "UpdatedAt" = @p
WHERE b."Category" = 'travel'
```

Measured on a dev laptop (approximate, 20,000 seeded rows, 10,000 affected): load plus `SaveChanges` about 3,030 ms; `ExecuteUpdate` about 345 ms, so roughly 3030 / 345 = 8.8 times faster, and almost no memory. Treat the ratio as indicative only; it varies with hardware and warm-up.

What the bulk statement does not do (observed or by design):
- It does not update tracked entities. Observed: a book loaded before the call still showed `10.00` after `ExecuteUpdate` set it to `99`, and only `ReloadAsync()` showed `99.00`.
- It does not run `SaveChanges` interceptors or overrides (so an audit or `UpdatedAt` hook there does not fire; you set `UpdatedAt` explicitly above). Scenario 6.10 verifies this for `ExecuteDelete`.
- It does not round the way your C# did. Observed in this evaluation: C# `Math.Round(0.125m, 2)` gives `0.12` (banker's rounding, to even) but the SQL `round(..., 2)` stored `0.13` (half away from zero). Prices such as 10.25 * 1.10 happen to agree, but exact midpoints differ, so compare a sample of old and new results before replacing a loop.
- It does not use optimistic concurrency tokens: there is no entity, so no `xmin` check.
- It does not run in the surrounding unit of work unless you put it in the same transaction (Scenario 6.7), and it executes immediately, not at `SaveChanges`.

```
 loop:          app <--10,000 rows-- db      app --10,000 UPDATEs--> db
 ExecuteUpdate: app ------ 1 UPDATE statement ------> db   (rows never leave the server)
```

Decision: keep the tracked approach when each row needs C# logic that cannot be expressed in SQL (calling a pricing service per book), when interceptors must fire per entity, or when optimistic concurrency per row matters and the volume is small (tens of rows). For a uniform rule on thousands of rows use `ExecuteUpdate`, in batches if the table is very large (see the follow-up).

**Why the alternatives fail:**
- "Use `AddRange`/`UpdateRange` to speed it up": those methods do not change how many `UPDATE`s are sent; they only skip some tracking work.
- "Raw SQL in a migration": it is a one-off and bypasses the model; fine for a data fix, wrong for a feature that runs repeatedly.
- "Run the loop in parallel": one `DbContext` is not thread-safe, and several contexts just increase lock contention and connections.

**Trade-offs:** Faster and simpler, but you lose the per-entity safety net (tokens, interceptors, events) and can update a huge number of rows with one wrong `Where`. Always run the same `Where` as a `CountAsync` first in jobs that touch many rows.

**Common mistakes:**
- Forgetting that `UpdatedAt`/audit columns need explicit `SetProperty`.
- Using the tracked context afterwards and trusting stale values.
- Calling `ExecuteUpdate` on a query with a global filter and not realising the filter applies (soft-deleted rows are skipped).

**Follow-up twist:** The table has 50 million rows and the update must touch 30 million of them without blocking readers for long. What do you change? Process in key ranges, for example 10,000 rows per statement (30,000,000 / 10,000 = 3,000 statements), each committed on its own, so locks and WAL stay small and the job can resume if interrupted.

</details>

---

### Scenario 6.9: Tags that refuse to save

**Level:** Advanced
**Concepts:** Value converters, value comparers, Npgsql arrays
**Time to attempt:** 20-40 min

**Situation**
A bookstore stores tags per book. A developer maps `List<string> Tags` to a comma-separated column with a value converter. Editors report that adding a tag to an existing book "does nothing": no error, but the tag is gone after reload. Creating a book with tags works. The mapping and the failing code:

```csharp
b.Entity<Book>().Property(x => x.Tags).HasConversion(
    v => string.Join(',', v),
    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList());

var book = await db.Books.SingleAsync();
book.Tags.Add("classic");
await db.SaveChangesAsync();
```

**Your task**
1. Predict what the entity state is after `Tags.Add` and after `DetectChanges`, and what a reload shows. Explain why.
2. Fix it while keeping the comma-separated text column. Show the code.
3. Decide whether you should keep the converter at all on PostgreSQL. Compare with the native alternative and justify.

<details>
<summary>Hints (try first without opening)</summary>

- EF decides "modified" by comparing a snapshot of the old value with the current one.
- For a reference type the default comparison is by reference.
- Npgsql can map `List<string>` to a PostgreSQL array without a converter.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** EF takes a snapshot of each property when the entity is loaded and compares it with the current value to detect changes. For a converted `List<string>` with no value comparer, the default comparison is reference equality, and the snapshot holds the same list object. `Add` mutates that same object, so snapshot and current value are "equal" and nothing is saved.

**Answer:** _(observed)_

```
converter only: state after Add = Unchanged
converter only: reloaded tags = [fiction]
converter+comparer: state after Add = Modified
converter+comparer: reloaded tags = [fiction,classic]
native text[]: state after Add = Modified
native text[]: reloaded tags = [fiction,classic]
```

Fix 1: give EF a comparer that compares by content and clones for the snapshot.

```csharp
b.Entity<Book>().Property(x => x.Tags).HasConversion(
    v => string.Join(',', v),
    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList(),
    new ValueComparer<List<string>>(
        (x, y) => x!.SequenceEqual(y!),
        v => v.Aggregate(0, (h, s) => HashCode.Combine(h, s)),
        v => v.ToList()));
```

Fix 2 (decision): drop the converter. Npgsql maps `List<string>` natively to `text[]` with change tracking built in:

```sql
CREATE TABLE "Books" (
    "Id" integer GENERATED BY DEFAULT AS IDENTITY,
    "Title" text NOT NULL,
    "Tags" text[] NOT NULL,
    CONSTRAINT "PK_Books" PRIMARY KEY ("Id")
);
```

```sql
-- b.Tags.Contains("classic") translates to:
WHERE 'classic' = ANY (b."Tags")
```

Choose the native array because it is queryable and indexable (a GIN index supports containment searches, from the PostgreSQL documentation, not tested here), avoids splitting bugs (what if a tag contains a comma?), and needs no comparer. Keep the converter only for formats the provider cannot map natively or when the same model must also run on another database.

**Why the alternatives fail:**
- "Assign a new list each time (`book.Tags = book.Tags.Append(...).ToList()`)": it works by accident, until someone mutates in place again; the bug is in the mapping, not in callers.
- "Call `Entry(book).Property(x => x.Tags).IsModified = true`": forces an update but hides the mapping bug and must be remembered at every call site.
- "Use a `string` property and split in code": loses type safety and querying.

**Trade-offs:** A native array ties the model to PostgreSQL types and makes many-to-many reporting awkward (a join table is better when tags have their own data such as a description or a usage count). A comparer costs a clone per load and per snapshot.

**Common mistakes:**
- Testing only inserts (they always work).
- Writing a comparer that compares references or forgets to clone in the snapshot function.
- Storing values that can contain the separator.

**Follow-up twist:** You must filter books by tag a million times a day. Is the comma-separated converter acceptable? No: a `LIKE '%classic%'` cannot use a normal index and also matches `classical`. A `text[]` with a GIN index or a proper `BookTag` join table gives exact, indexed lookups.

</details>

---

### Scenario 6.10: Soft delete you cannot forget

**Level:** Expert
**Concepts:** `SaveChangesInterceptor`, cascades, bypass paths
**Time to attempt:** 20-40 min

**Situation**
A library platform must never physically delete members or loans (legal retention of 7 years). Today each service does `member.IsDeleted = true` by hand. Last month an intern called `db.Members.Remove(member)` in a new endpoint and 3,000 members vanished from a 12,000-row table in a test environment, together with their loans via a database cascade. You are asked to design a delete mechanism that is hard to misuse, covers `Remove` calls everywhere, and sets the deletion time with an injectable clock for tests. Existing entities look like this:

```csharp
public interface ISoftDeletable { bool IsDeleted { get; set; } DateTime? DeletedAtUtc { get; set; } }
public class Member : ISoftDeletable { /* Id, Name, Loans, IsDeleted, DeletedAtUtc */ }
public class Loan   : ISoftDeletable { /* Id, MemberId, BookTitle, IsDeleted, DeletedAtUtc */ }
```

**Your task**
1. Design the mechanism (interceptor, query filters, clock). Show the code.
2. Predict, for a member with two loans, which rows are soft-deleted after `Remove(member)` when the loans are loaded and when they are not.
3. Decide how to handle the two bypass routes (`ExecuteDelete` and raw SQL) and what to say about them in the design.

<details>
<summary>Hints (try first without opening)</summary>

- `SaveChanges` calls can be intercepted before the SQL is built; a `Deleted` entry can be turned into `Modified`.
- Cascade logic in EF applies to tracked entities only.
- Methods that execute SQL directly never reach the change tracker.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Put the rule in one place that every `SaveChanges` passes through: an interceptor that rewrites `Deleted` entries of `ISoftDeletable` into `Modified` with the flag set. Hide the rows with global query filters. Inject `TimeProvider` so tests control the timestamp.

**Answer:**

```csharp
public sealed class SoftDeleteInterceptor(TimeProvider clock) : SaveChangesInterceptor
{
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData e, InterceptionResult<int> r, CancellationToken ct = default)
    { Apply(e.Context!); return ValueTask.FromResult(r); }

    public override InterceptionResult<int> SavingChanges(DbContextEventData e, InterceptionResult<int> r)
    { Apply(e.Context!); return r; }

    void Apply(DbContext ctx)
    {
        foreach (var en in ctx.ChangeTracker.Entries<ISoftDeletable>()
                     .Where(x => x.State == EntityState.Deleted).ToList())
        {
            en.State = EntityState.Modified;
            en.Entity.IsDeleted = true;
            en.Entity.DeletedAtUtc = clock.GetUtcNow().UtcDateTime;
        }
    }
}

// registration + filters
o.UseNpgsql(cs).AddInterceptors(new SoftDeleteInterceptor(TimeProvider.System));
b.Entity<Member>().HasQueryFilter(m => !m.IsDeleted);
b.Entity<Loan>().HasQueryFilter(l => !l.IsDeleted);
```

```
 Remove(member)  -> state Deleted
        |
   SaveChanges --> interceptor: Deleted -> Modified, IsDeleted=true, DeletedAtUtc=now
        |
   UPDATE "Members" SET "IsDeleted"=true, "DeletedAtUtc"=... WHERE "Id"=...
   (loans: only touched if they were tracked and deleted too)
```

Observed results:

```
members visible: 0, loans visible: 2
member row: IsDeleted=True DeletedAtUtc set=True
loans soft-deleted: 0 of 2                       (member removed, loans not loaded)
with Include: loans soft-deleted: 2              (loans were tracked, EF cascaded the delete, interceptor converted it)
ExecuteDelete rows: 1, rows left in table: 0     (physically deleted, interceptor bypassed)
loans left after ExecuteDelete: 0 of 2            (the database ON DELETE CASCADE removed them too)
```

So, without `Include`, two loans stay visible and active while their member is hidden: orphaned business data. Decision: soft delete cascade must be explicit. Either load the dependents in the delete service (`Include(m => m.Loans)`), or run a second statement `UPDATE "Loans" SET "IsDeleted" = true ... WHERE "MemberId" = @id`, or give Loan a filter that also hides loans of deleted members (`!l.IsDeleted && !l.Member.IsDeleted`, at the cost of a join on every loan query).

Bypass routes: `ExecuteDelete` and raw SQL never create tracked entries, so the interceptor cannot see them. Observed: it deleted the row for real, and the database cascade removed its loans as well (the two loans were gone). Treat this as a design rule, not something to hide: (1) ban `ExecuteDelete`/`ExecuteSql` on soft-deletable sets in code review (an analyzer or an architecture test that scans for `ExecuteDelete` on those `DbSet`s helps), and (2) enforce at the database level where it matters, for example revoke `DELETE` permission on those tables from the application role, so a mistake becomes an error instead of data loss.

**Why the alternatives fail:**
- "Override `SaveChanges` in the DbContext": a valid alternative, not a wrong one. It cannot be left out by a test that builds its own options (an interceptor can, so register the interceptor in the context's own `OnConfiguring` or assert it in a test). Its costs: you must override both the sync and async overloads, it serves one context class only, and it cannot take injected services such as the clock as cleanly. The interceptor is chosen here because it is reusable and composable.
- "A base repository with a `SoftDelete` method": relies on every developer using it; `Remove` still exists and compiles.
- "Database triggers that convert DELETE into UPDATE": airtight, but hides behaviour from the application and complicates migrations; reasonable as a safety net, not as the only mechanism.

**Trade-offs:** The interceptor adds a pass over tracked entries on every save (small). Soft delete makes every table grow, every unique index needs a partial filter (Scenario 6.4), and `IgnoreQueryFilters` becomes a code smell to review.

**Common mistakes:**
- Forgetting the synchronous override (`SaveChanges` is used in some tests and seeders).
- Using `DateTime.UtcNow` directly, making timestamps untestable.
- Assuming the filter hides children of a hidden parent (it does not).

**Follow-up twist:** An admin needs a "restore member" button. What must the restore code do? Load with `IgnoreQueryFilters()`, set `IsDeleted = false` and clear `DeletedAtUtc`, and restore only the loans deleted at the same time (compare `DeletedAtUtc`), not loans that were deleted months earlier for other reasons.

</details>

---

### Scenario 6.11: Twenty requests, one new tag

**Level:** Expert
**Concepts:** Unique violations, get-or-create races, `ON CONFLICT`
**Time to attempt:** 20-40 min

**Situation**
An import endpoint creates tags on demand. When a campaign goes live, about 20 requests per second arrive with the same new tag name. A unique index on `Tags.Name` exists (good), but the error log shows around 2 of every 20 simultaneous requests failing with HTTP 500 and `23505 duplicate key value violates unique constraint`. The code looks reasonable:

```csharp
async Task<int> GetOrCreate(string name)
{
    await using var db = new AppDb();
    var tag = await db.Tags.FirstOrDefaultAsync(t => t.Name == name);
    if (tag is null)
    {
        tag = new Tag { Name = name };
        db.Tags.Add(tag);
        await db.SaveChangesAsync();
    }
    return tag.Id;
}
```

**Your task**
1. Explain the race with a timeline and why the unique index is working correctly.
2. Show two fixes: one that catches the right exception safely, one that moves the decision into one SQL statement.
3. Decide which to ship and justify. Mention what you would check on retries and on the context after a failed save.

<details>
<summary>Hints (try first without opening)</summary>

- Two requests can both find nothing before either inserts.
- Npgsql exposes the SQLSTATE code through `PostgresException`.
- After a failed `SaveChanges` the context still thinks the new entity is pending.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** "Check then act" is not atomic across requests.

```
 Request 1:  SELECT tag 't1' -> none ---------- INSERT 't1' -> ok
 Request 2:  SELECT tag 't1' -> none ------------------- INSERT 't1' -> 23505 (index says: exists)
```

The index is the only thing standing between you and duplicate rows, so the exception is the correct signal, not a bug.

**Answer:** _(one observed run, 20 parallel calls, approximately; the number of failures varies with timing)_

```
naive: ok=18, failed=2, distinct ids=1
catch+reread: ok=20, failed=0, distinct ids=1
ON CONFLICT: ok=20, failed=0, distinct ids=1
rows: 3
```

Fix 1: catch exactly the unique-violation code, then read the row that won.

```csharp
try { return await GetOrCreate(name); }
catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
{
    await using var db = new AppDb();   // a fresh context
    return await db.Tags.Where(t => t.Name == name).Select(t => t.Id).SingleAsync();
}
```

Fix 2: let PostgreSQL decide in one statement.

```csharp
await db.Database.ExecuteSqlAsync(
    $"INSERT INTO \"Tags\" (\"Name\") VALUES ({name}) ON CONFLICT (\"Name\") DO NOTHING");
return await db.Tags.Where(t => t.Name == name).Select(t => t.Id).SingleAsync();
```

`ExecuteSqlAsync` with an interpolated string sends `name` as a parameter, not concatenated text, so it is safe from injection.

Decision: ship the `ON CONFLICT` version for this hot path. It costs no failed statement, no exception (exceptions are slow and noisy in logs), and no retry logic, and one round trip decides everything. Keep the catch-and-reread pattern for entities with many columns where hand-written SQL would duplicate mapping logic.

Checks: use a fresh `DbContext` after the failure (the failed `Tag` stays in `Added` state in the old one and would be inserted again at the next `SaveChanges`); catch only `23505` and only for the expected constraint (compare `ConstraintName` if the table has several unique indexes), otherwise genuine bugs are swallowed; and do not catch inside a transaction that you still need, because after an error PostgreSQL aborts the whole transaction until rollback.

**Why the alternatives fail:**
- "Lock with `SemaphoreSlim` per name": single process only; two API instances still race.
- "Serializable transaction": makes the loser fail with a serialization error, so you still need a retry loop, with worse throughput.
- "Catch any `DbUpdateException` and return null": hides genuine failures such as a too-long value.

**Trade-offs:** `ON CONFLICT` is PostgreSQL syntax, so the code is no longer provider-neutral, and a raw statement bypasses interceptors, converters and soft-delete filters (for a soft-deletable table the conflict target must match your partial index, see Scenario 6.4).

**Common mistakes:**
- Using `AnyAsync` then `Add`; the same race in different clothes.
- Retrying with the same poisoned context.
- Treating the exception as proof that the index is wrong and removing it.

**Follow-up twist:** What if the "get or create" must also update a counter (`UseCount`) on the existing row? Use `INSERT ... ON CONFLICT (...) DO UPDATE SET "UseCount" = "Tags"."UseCount" + 1`, which makes the increment atomic as well; a read followed by a tracked update would reintroduce the lost update from Scenario 6.5.

</details>

---

### Scenario 6.12: Turning a text column into an integer

**Level:** Expert
**Concepts:** Type-change migrations, `USING`, expand and contract
**Time to attempt:** 20-40 min

**Situation**
A clinic loyalty programme stores `Points` as text (it was added years ago as `"12"`, `"n/a"`, and so on). The table has 50 million rows and the service cannot be down for more than a few seconds. You change the property from `string` to `int`, run `dotnet ef migrations add PointsToInt`, and get:

```csharp
migrationBuilder.AlterColumn<int>(
    name: "Points", table: "Customers",
    type: "integer", nullable: false,
    oldClrType: typeof(string), oldType: "text");
```

Applying it on a staging copy fails immediately with:

```
42804: column "Points" cannot be cast automatically to type integer
Hint: You might need to specify "USING "Points"::integer".
```

The data contains values such as `12` and `n/a`, and the column has a default of `'0'`.

**Your task**
1. Explain why the scaffolded migration fails and what two additional problems you will hit with a naive `USING "Points"::integer`.
2. Design a safe approach for a 50-million-row table that must stay available. Include the phases.
3. Decide: in-place `ALTER COLUMN ... TYPE` or expand and contract? Justify with locking and rollback arguments.

<details>
<summary>Hints (try first without opening)</summary>

- PostgreSQL does not convert text to integer implicitly.
- What does `'n/a'::integer` do? And what about the column default?
- Adding a nullable column is cheap; rewriting a column type usually rewrites the table under an exclusive lock.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** PostgreSQL has no implicit cast from `text` to `integer`, so it demands a `USING` expression. Two further problems with `USING "Points"::integer`: (1) `'n/a'::integer` raises an invalid-input error and the whole statement fails; (2) the column has a default of `'0'` (the original `AddColumn` added one), and PostgreSQL also needs to cast the default, which fails with "default for column ... cannot be cast automatically" (observed in a first attempt on the test table: the default must be dropped first). The in-place `ALTER ... TYPE` also needs an `ACCESS EXCLUSIVE` lock and rewrites all 50 million rows, so reads and writes block until it finishes.

**Answer:** _in-place version (acceptable for small tables, tested on a two-row table)_

```sql
ALTER TABLE "Customers" ALTER COLUMN "Points" DROP DEFAULT;
ALTER TABLE "Customers" ALTER COLUMN "Points" TYPE integer
  USING CASE WHEN "Points" ~ '^[0-9]+$' THEN "Points"::integer ELSE 0 END;
-- observed: '12' -> 12, 'n/a' -> 0, data_type = integer
```

In EF this goes into the migration with `migrationBuilder.Sql(...)` instead of `AlterColumn`.

For 50 million rows, expand and contract:

```
 Phase 1 EXPAND     add nullable "PointsInt" integer          (instant, no rewrite)
 Phase 2 DUAL-WRITE app writes both columns, reads old column
 Phase 3 BACKFILL   UPDATE in key ranges of 10,000 rows
                    50,000,000 / 10,000 = 5,000 batches
 Phase 4 SWITCH     app reads PointsInt; deploy; watch
 Phase 5 CONTRACT   drop "Points", rename "PointsInt" -> "Points"
                    (rename and drop are quick, metadata only)
```

```sql
-- Phase 3, run once per key range (resumable, small transactions); a final pass without the range checks that no NULL rows remain
UPDATE "Customers"
SET "PointsInt" = CASE WHEN "Points" ~ '^[0-9]+$' THEN "Points"::integer ELSE 0 END
WHERE "Id" > @from AND "Id" <= @to AND "PointsInt" IS NULL;
```

Decision: use expand and contract on the large table. Each step is a short lock; the backfill can be paused and resumed; and until phase 5 you can roll back by switching the application back, without restoring data. The in-place change is a single irreversible rewrite under an exclusive lock for the full duration, which at this size is an outage you cannot estimate in advance. Decide what `'n/a'` means in business terms before writing `ELSE 0`: it may need to be NULL, or the rows may need cleaning first.

**Why the alternatives fail:**
- "Just add the `USING` clause and run it at night": the rewrite lock duration is unknown, and a failure on the last bad value rolls everything back after hours of work.
- "Make the app tolerate both types forever": two sources of truth that drift apart.
- "Drop and recreate the column": loses the data.

**Trade-offs:** Expand and contract takes several deployments, temporarily doubles storage for that column, and needs the application to dual-write. The cost is calendar time and code, in return for no downtime and an easy rollback.

**Common mistakes:**
- Running the backfill as one giant `UPDATE` (long lock, huge write-ahead log, bloat).
- Forgetting indexes and constraints on the old column when renaming.
- Removing the old column in the same release that switches reads.

**Follow-up twist:** During phase 2 some old application instances (not yet redeployed) still write only `Points`. How do you keep `PointsInt` correct? Either make the final backfill run again after all old instances are gone, or add a database trigger that copies the converted value on every insert and update until the contract phase.

</details>

---

**Topic 6 summary: patterns to remember**
- Conventions get a model running, not a schema you can trust: set lengths, precision, column types and unique indexes explicitly, in configuration classes, and read the generated DDL.
- Delete behaviour is a design decision: required defaults to cascade (and the database does it), optional defaults to `ClientSetNull` (only works for loaded dependents). State the intent with `OnDelete` and test with stub deletes.
- Store enums as names with a check constraint; integers silently change meaning when the enum is edited.
- Every unique index must be reconsidered when you add soft delete: use a partial index on live rows, and decide explicitly how a soft delete cascades.
- A transaction does not stop a lost update: use a row version (`xmin`) or let the database do the check-and-change in one atomic statement.
- Read every generated migration (and its SQL); `DropColumn` plus `AddColumn` means data loss, and risky column changes on big tables use expand and contract.
- One `SaveChanges` is already one transaction; with a retrying strategy, wrap the whole unit of work in `CreateExecutionStrategy().ExecuteAsync`.
- `ExecuteUpdate`/`ExecuteDelete` are fast but skip the change tracker, interceptors and concurrency tokens; the database index, not a prior `SELECT`, is the only safe uniqueness check.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Configure column types, relationships and delete behaviours and predict the DDL | [ ] | [ ] |
| Implement soft delete with filters, partial unique indexes and an interceptor | [ ] | [ ] |
| Handle concurrency (`xmin`), transactions with retries and unique-violation races | [ ] | [ ] |
| Review and fix migrations, bulk updates and value converters safely | [ ] | [ ] |


---

## Topic 7: Architecture and error handling

> **What this topic trains:** putting code in the right layer, deciding when repositories and a unit of work help or hurt, choosing between exceptions and a result type, turning failures into correct HTTP responses in one place, and keeping domain rules, DTO mapping and transactions honest. Verified with .NET SDK 11.0.100 targeting net10.0 (runtime 10.0.15), ASP.NET Core 10.0.15, EF Core 10.0.15, Npgsql EF provider 10.0.4, PostgreSQL 18.7, xunit 2.9.3. Outputs shown below were observed in a throwaway project; timings and counts that depend on scheduling are marked as such.

**Skills checklist** (what you should be able to do after this topic)
- [ ] Draw the dependency direction of Domain, Application, Infrastructure and Api, and say which layer owns each kind of code.
- [ ] Explain why a controller should not catch `Exception` and return `ex.Message`, and what to do instead.
- [ ] Map entities to request and response DTOs and name the two bugs that appear when you do not (cycles, over-posting).
- [ ] Choose between exceptions and a result type for a given failure, and justify it by how expected the failure is.
- [ ] Write a global exception handler (`IExceptionHandler` plus ProblemDetails) that maps business failures to 4xx and hides unexpected failures behind a 500.
- [ ] Move invariants from services into entity methods so that rules live in one place.
- [ ] Explain why repositories must not call `SaveChanges`, and show a unit of work that commits once.
- [ ] Decide between a generic repository, specific query classes, and using `DbContext` directly, with the generated SQL as evidence.
- [ ] Turn a unique-index violation into a 409 instead of a 500, and explain why check-then-insert is not enough.
- [ ] Enforce layering with a test instead of with code review alone.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 7.1 | Who is allowed to know about whom? | Beginner | Clean Architecture layers, dependency direction, project references |
| 7.2 | The controller that catches everything | Beginner | catch-all anti-pattern, status codes, information leak, exception types |
| 7.3 | Returning the entity straight from the endpoint | Beginner | DTO mapping, serialization cycles, over-posting |
| 7.4 | Exception or Result? | Intermediate | result pattern, expected vs exceptional failures, status mapping |
| 7.5 | What does the client actually receive? | Intermediate | IExceptionHandler, ProblemDetails, unhandled vs mapped exceptions, timeouts |
| 7.6 | Three services, one rule | Intermediate | domain rules placement, rich entity, anemic model |
| 7.7 | The repositories that each commit | Advanced | repository, unit of work, SaveChanges, atomicity |
| 7.8 | Keep the generic repository? | Advanced | generic repository, IEnumerable vs IQueryable, query classes, generated SQL |
| 7.9 | Seven 500s on registration day | Advanced | check-then-insert race, unique index, PostgresException, 409 mapping |
| 7.10 | throw ex, throw, or wrap? | Expert | stack traces, rethrow, inner exception, Task.WhenAll |
| 7.11 | The failed refund that still committed | Expert | Result plus unit of work, commit-on-failure, ordering side effects, scoped DbContext |
| 7.12 | Layering that survives a busy Friday | Expert | architecture tests, project vs folder boundaries, referenced assemblies |

---

### Scenario 7.1: Who is allowed to know about whom?

**Level:** Beginner
**Concepts:** Clean Architecture layers, dependency direction, project references
**Time to attempt:** 10-20 min

**Situation**
You join a team building an online bookstore API with four projects: `Domain`, `Application`, `Infrastructure` and `Api`. A teammate wants a quick win: the `Book` entity needs to be saved after a purchase, so he adds a project reference from `Domain` to `Infrastructure` "so that Book can call the repository directly". `Infrastructure` already references `Domain` (it maps the entities with EF Core). A second teammate has placed these six things where he found room: `Book` (with the rule "stock cannot go negative"), `IBookRepository` (interface), `EfBookRepository` (implementation using `DbContext`), `PlaceOrderService` (use case that loads a book and an order, then saves), `OrdersController`, and `PlaceOrderRequest` (the JSON body of the endpoint).

**Your task**
1. Predict what `dotnet build` says about the new `Domain` to `Infrastructure` reference.
2. Assign each of the six things to a project, and draw the allowed direction of project references.
3. DECIDE: the teammate says "we can put `IBookRepository` in `Infrastructure` next to its implementation, fewer files". Is that fine? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A project reference is a compile-time dependency. What happens if A needs B and B needs A?
- Ask of each item: "would this change if we switched from PostgreSQL to another store?" and "would this change if we switched from REST to a message queue?"
- Who needs to own the shape of the repository interface: the code that calls it or the code that implements it?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** With `Infrastructure -> Domain` already present, adding `Domain -> Infrastructure` creates a cycle, and cycles are not allowed between projects. I reproduced it with four class libraries:

```bash
dotnet add Infrastructure reference Application Domain
dotnet add Application reference Domain
dotnet add Domain reference Infrastructure     # accepted by the CLI...
dotnet build Infrastructure                     # ...but the build fails
```
```
NuGet.targets(1302,5): error MSB4006: There is a circular dependency in the target
dependency graph involving target "_GenerateRestoreProjectPathWalk".  [...Domain.csproj]
```
The error text talks about a "target dependency graph", not "your projects reference each other", which is why it confuses people. The cause is the new reference.

**Answer:**

```
        +-----------------------+
        |          Api          |   controllers, request/response DTOs, composition root
        +-----------------------+
            |               |
            v               v
 +----------------+   +----------------------+
 |  Application   |<--|    Infrastructure    |   EF Core, repositories, DbContext
 | use cases,     |   | (implements the      |
 | interfaces     |   |  interfaces)         |
 +----------------+   +----------------------+
            |               |
            v               v
        +-----------------------+
        |        Domain         |   entities, rules, no references to anything of ours
        +-----------------------+
```
Arrows point from the project that references to the project that is referenced. `Api` references `Application` and `Infrastructure` (it wires them together at startup). `Infrastructure` references `Application` and `Domain`. `Application` references `Domain`. `Domain` references nothing.

| Item | Project | Reason |
|---|---|---|
| `Book` with the stock rule | Domain | A business invariant, independent of storage and transport |
| `IBookRepository` | Application | The use case defines what it needs; Infrastructure conforms |
| `EfBookRepository` | Infrastructure | EF Core and PostgreSQL details |
| `PlaceOrderService` | Application | Orchestrates a use case, no HTTP, no SQL |
| `OrdersController` | Api | HTTP concerns |
| `PlaceOrderRequest` | Api | The shape of the wire format, which may change without touching the rules |

On the decision: no, keep `IBookRepository` in `Application` (or `Domain`). If it sits in `Infrastructure`, then `Application` must reference `Infrastructure` to call it, which reverses the dependency: use cases would now depend on EF Core and Npgsql, and you could not unit test them without the database packages. The whole point of the interface is that the caller owns it and the implementation depends on the caller.

**Why the alternatives fail:**
- "Put the interface next to the implementation": the interface becomes visible only through a reference to Infrastructure, so the high-level policy depends on a low-level detail.
- "Let Domain call the repository so the entity saves itself": it is the cycle above, and even if you broke the cycle with a third project, an entity that saves itself cannot be tested without storage and hides when transactions begin and end.
- "Put the request DTO in Application so everyone shares it": then a change to the wire format (renamed JSON field) forces a change in the use case layer.

**Trade-offs:** Four projects cost more ceremony (extra files, extra `csproj`, mapping between request, command and entity) than one project with folders. You pay that to get compiler-enforced direction and fast unit tests of the use cases.

**Common mistakes:**
- Adding a reference "just this once" and relying on the CLI accepting it: `dotnet add reference` does not detect cycles.
- Putting EF attributes or `DbSet` types in `Domain`, which leaks the database into the center (see 7.12).
- Treating the Api project as only controllers: it is also the composition root where the interfaces are bound to implementations.

**Follow-up twist:** Two use cases in `Application` need the same SQL query that joins five tables for a report. Where does the query code live? In `Infrastructure`, behind an interface declared in `Application` (for example `IBookReportQuery` returning a read model). The use case keeps owning the contract and Infrastructure owns the SQL.

</details>

---

### Scenario 7.2: The controller that catches everything

**Level:** Beginner
**Concepts:** catch-all anti-pattern, status codes, information leak, exception types
**Time to attempt:** 10-20 min

**Situation**
A bookstore endpoint reserves one copy of a book. A teammate wrapped it in try/catch "so the API never crashes". The service throws `NotFoundException` for an unknown book, `OutOfStockException` when stock is 0, and (in the second endpoint) an `InvalidOperationException` whose message contains a connection string fragment when the database is unreachable.

```csharp
[ApiController, Route("bad/books")]
public class BadBooksController(BookService svc) : ControllerBase
{
    [HttpPost("{id}/reserve")]
    public IActionResult Reserve(int id)
    {
        try { svc.Reserve(id); return Ok(); }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpGet("crash")]
    public IActionResult Crash()
    {
        try { svc.Crash(); return Ok(); }          // throws InvalidOperationException("Host=db01;Password=secret failed")
        catch (Exception ex) { return BadRequest(ex.Message); }
    }
}
```
The mobile app shows its "try again" button on 5xx and its "fix your input" message on 4xx. Support reports that the app tells users "fix your input" when the database is down, and a security review flagged that a password fragment showed up in a response body.

**Your task**
1. Run the three failing requests in your head: unknown book, third reservation of a 2-copy book, and `/crash`. Write the status code and body of each.
2. List every problem with this controller (at least three).
3. DECIDE: do you keep a try/catch in the controller at all? Where should the mapping from exception to status code live? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- What status code does `BadRequest` imply about who is at fault?
- Is the text of an unexpected exception safe to show to a caller?
- How many controllers will repeat this same try/catch after a year?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Observed with curl against the running sample:

```
POST /bad/books/99/reserve   -> 400 text/plain  "Book 99 was not found"
POST /bad/books/1/reserve x3 -> 200, 200, 400 text/plain "Book 1 is out of stock"
GET  /bad/books/crash        -> 400 text/plain  "Host=db01;Password=secret failed"
```
All three failures collapse into 400. The "not found" should be 404, the out-of-stock should be 409 (a conflict with current state), and the crash is the server's fault, so 500. The crash body leaked a secret. The bodies are plain text, not a consistent error shape, and no log line is written, so nobody sees the crash.

**Answer:** Let exceptions leave the controller and translate them once, in a global handler, with a stable ProblemDetails body. Domain exceptions get explicit 4xx codes; everything else becomes a generic 500 and is logged with the full exception.

```csharp
// controller: only the happy path
[HttpPost("{id}/reserve")]
public IActionResult Reserve(int id) { svc.Reserve(id); return NoContent(); }

// Program.cs
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
app.UseExceptionHandler();
```
Observed after the change (handler shown in 7.5):

```
POST /good/books/99/reserve  -> 404 application/problem+json {"title":"Not found","status":404,"detail":"Book 99 was not found",...}
POST /good/books/1/reserve (3rd) -> 409 {"title":"Conflict","status":409,"detail":"Book 1 is out of stock",...}
GET  /good/books/crash       -> 500 {"title":"An error occurred while processing your request.","status":500,"traceId":"..."}   (no message, no password)
```

**Why the alternatives fail:**
- "Return `StatusCode(500, ex.Message)` in the catch": fixes the code but still leaks internals and still repeats the block in every action.
- "Catch only `DomainException` in each controller": better, but the same block is copied into every action and one forgotten copy returns a raw 500 with a different shape.
- "Keep catch-all but log it": the client still gets the wrong code and the leaked text; logging does not fix the contract.

**Trade-offs:** A global handler hides the control flow from someone reading the controller (the exception "teleports" to the handler), and domain exceptions as control flow cost more than returning a value (see 7.4). In exchange you get one place that defines the error contract.

**Common mistakes:**
- Using 400 for everything that is "not 200".
- Returning `ex.Message` or `ex.ToString()` for unexpected exceptions.
- Swallowing the exception without logging it, so the incident has no trace.

**Follow-up twist:** A teammate says "but a try/catch around the EF call lets me add a helpful message". When is a local catch correct? When you can add information or translate a specific exception at the point where you know its meaning (for example a unique-index violation, see 7.9), and you rethrow or return something specific. A blanket `catch (Exception)` is almost never that.

</details>

---

### Scenario 7.3: Returning the entity straight from the endpoint

**Level:** Beginner
**Concepts:** DTO mapping, serialization cycles, over-posting
**Time to attempt:** 10-20 min

**Situation**
In a small bookstore API, `Book` has a navigation property `Author`, and `Author` has `List<Book> Books`. The endpoints take and return the entities directly:

```csharp
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public bool IsFeatured { get; set; }          // only admins may set this
    public Author? Author { get; set; }
}
public class Author { public int Id { get; set; } public string Name { get; set; } = ""; public List<Book> Books { get; set; } = new(); }

[ApiController, Route("entity/books")]
public class EntityBooksController(BookService svc) : ControllerBase
{
    [HttpGet("{id}")] public Book Get(int id) => svc.Get(id);
    [HttpPost]        public Book Post(Book b) => svc.Add(b);
}
```
Book 1 has author 7, and the author's `Books` list contains book 1. A public user calls `GET /entity/books/1`, then another sends `POST /entity/books` with the body `{"title":"Sneaky","price":0.01,"stock":5,"isFeatured":true,"id":1}`.

**Your task**
1. Predict the result of the GET and of the POST.
2. Name the two distinct design problems.
3. DECIDE: how many DTO types do you create for this resource, and are two near-identical classes a waste? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Follow the object graph starting at `Book` and write down where it returns to `Book`.
- Which properties of the request body did the caller control that you never intended them to control?
- Does the response need everything the entity has?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Observed: the GET returns 500. The log shows `System.Text.Json.JsonException: A possible object cycle was detected ... Path: $.Author.Books.Author.Books.Author.Books...` because `Book -> Author -> Books -> Book ...` is infinite and the serializer stops at its depth limit. The POST returns 200 with `{"id":2,"title":"Sneaky","price":0.01,"stock":5,"isFeatured":true,"author":null}`: the caller set `isFeatured` (and could have set `Price`, `Stock` or `Id`) because model binding fills every public setter on the entity. That is over-posting (mass assignment). Also the client cannot predict the GET shape: it would grow whenever someone adds a column or a navigation property.

**Answer:** Use separate DTOs for output and input, and map explicitly.

```csharp
public record BookDto(int Id, string Title, decimal Price, string? AuthorName);
public record CreateBookRequest(string Title, decimal Price, int Stock);

[ApiController, Route("dto/books")]
public class DtoBooksController(BookService svc) : ControllerBase
{
    [HttpGet("{id}")]
    public BookDto Get(int id) { var b = svc.Get(id); return new(b.Id, b.Title, b.Price, b.Author?.Name); }

    [HttpPost]
    public BookDto Post(CreateBookRequest req)
    {
        var b = svc.Add(new Book { Title = req.Title, Price = req.Price, Stock = req.Stock });   // IsFeatured stays false
        return new(b.Id, b.Title, b.Price, null);
    }
}
```
Observed: `GET /dto/books/1` -> `{"id":1,"title":"Clean Code","price":30,"authorName":"A. Writer"}`. The same hostile POST body to `/dto/books` -> `{"id":2,"title":"Sneaky","price":0.01,"authorName":null}`, and reading the stored entity back shows `"isFeatured":false`; the extra JSON fields were ignored.

Two DTO families (request and response) is the right count, and it is not duplication: they change for different reasons. The create request lacks `Id` (server-assigned) and `IsFeatured` (privileged); the response lacks `Stock` if the public may not see it. If an admin endpoint needs `IsFeatured`, it gets its own `AdminCreateBookRequest` behind an authorization policy.

**Why the alternatives fail:**
- "Set `ReferenceHandler.IgnoreCycles`": the 500 disappears but the response still exposes every column and relationship, and over-posting is untouched.
- "Mark `IsFeatured` with `[JsonIgnore]`": now an admin cannot set it either, and each privileged field needs an attribute; you are encoding authorization in the entity.
- "One DTO shared for input and output": brings back over-posting through fields like `Id` and makes every output-only field settable.

**Trade-offs:** More types and one mapping line per property. Mapping libraries reduce typing but hide bugs; for a handful of properties, hand-written mapping is clearer and the compiler tells you when a property is added and not mapped (for records with positional parameters).

**Common mistakes:**
- Fixing the cycle with a serializer setting and calling it done.
- Reusing the request DTO as the response DTO.
- Mapping inside the controller instead of a mapper or the use case, so two endpoints map the same entity differently.

**Follow-up twist:** The list endpoint maps 50 books each with `Author?.Name` and EF loads authors lazily. What happens? An N+1 query pattern (one query for the books plus up to 50 for authors). Map from a projection (`Select(b => new BookDto(...))`) so one query returns only the needed columns.

</details>

---

### Scenario 7.4: Exception or Result?

**Level:** Intermediate
**Concepts:** result pattern, expected vs exceptional failures, status mapping
**Time to attempt:** 10-20 min

**Situation**
Your reservation use case has four ways to fail: the quantity is zero or negative (client bug), the book does not exist, there are not enough copies (very common at 5 PM on a launch day: roughly one reservation in five fails this way), and the database connection drops. The team is split: half want `throw` for all four so the happy path stays clean; half want a `Result<T>` for all four. You are asked to decide the convention. A prototype of the result type looks like this:

```csharp
public readonly record struct Error(string Code, string Message);
public readonly struct Result<T>
{
    public T? Value { get; }
    public Error? Error { get; }
    public bool IsSuccess => Error is null;
    Result(T? v, Error? e) { Value = v; Error = e; }
    public static Result<T> Ok(T v) => new(v, null);
    public static Result<T> Fail(string code, string msg) => new(default, new Error(code, msg));
    public TOut Match<TOut>(Func<T, TOut> ok, Func<Error, TOut> fail) => Error is { } e ? fail(e) : ok(Value!);
}
static Result<Reservation> Reserve(int bookId, int qty)
{
    if (qty <= 0) return Result<Reservation>.Fail("invalid_quantity", "Quantity must be positive");
    if (!Stock.TryGetValue(bookId, out var have)) return Result<Reservation>.Fail("not_found", $"Book {bookId} not found");
    if (have < qty) return Result<Reservation>.Fail("out_of_stock", $"Only {have} left");
    Stock[bookId] = have - qty;
    return Result<Reservation>.Ok(new Reservation(bookId, qty));
}
```

**Your task**
1. For each of the four failures, say whether it should be a returned `Result` or a thrown exception, with one sentence of reasoning.
2. Predict the output of calling `Reserve` with (1,1), (1,5), (9,1), (1,0) when book 1 has 2 copies, mapped to statuses via `Match`. Then predict what the compiler says about a line `Reserve(1, 99);` whose result is discarded.
3. DECIDE: what single rule would you write in the team's conventions document? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Ask how often the failure is part of normal operation, and whether the immediate caller can do something sensible about it.
- Who can fix a dropped database connection at the point where `Reserve` runs?
- What stops a caller from ignoring the returned value?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Split failures by expectedness. Three of the four are predictable outcomes of valid use of the system (a bad quantity from a client, a missing book, insufficient stock). The caller (the API layer) knows exactly what to do with each: 400, 404, 409. The dropped connection is an infrastructure fault that nothing at this level can repair; it should unwind to the global handler, be logged, and become a 500.

Observed output of the prototype:

```
Reserve(1,1) -> 200 Reservation { BookId = 1, Qty = 1 }
Reserve(1,5) -> 409 out_of_stock: Only 1 left
Reserve(9,1) -> 404 not_found: Book 9 not found
Reserve(1,0) -> 400 invalid_quantity: Quantity must be positive
ignored a failure without any compiler complaint
```
The last line is the weakness: nothing forces a caller to look at the result.

**Answer:** Expected business outcomes (invalid quantity, not found, out of stock) return `Result`; faults (database down, bug, timeout) throw. The convention: "if a reasonable caller will branch on it, return it; if the only sensible reaction is to abort the request, throw it." The API layer maps `Error.Code` to HTTP status in one function (`ToStatus` in the prototype).

**Why the alternatives fail:**
- "Throw for everything": exceptions are slower than a returned value in the failing path (approximately an order of magnitude or more per throw in .NET compared with a normal return; measure for your case before using this as a deciding argument), but the real cost is readability: a use case that can fail in five expected ways needs five catch clauses or a handler that knows each type, and the signature does not say so.
- "Result for everything": every database call and every dependency would need to be wrapped and returned, and each layer would forward errors by hand; real faults then travel as ordinary values and are easy to drop. You also lose the stack trace that a thrown exception captures.
- "Return null or false": loses the reason, and the caller cannot tell 404 from 409.

**Trade-offs:** A result type adds ceremony (`Match`, mapping), and C# gives no exhaustiveness guarantee on error codes (string codes can drift; an enum or a sealed hierarchy is safer). You must also make ignoring a result visible: a static analyzer rule, a code review habit, or a design where the value is only reachable through `Match`.

**Common mistakes:**
- Mixing both styles for the same failure in one layer, so callers do not know whether to catch or check.
- Using `Result` to carry exceptions (`Result.Fail(ex.Message)`) and so hiding faults from logging.
- Forgetting that a discarded result is a silent success.

**Follow-up twist:** A use case calls two other use cases and each returns a `Result`. How do you avoid a pyramid of `if (!r.IsSuccess) return r;`? Add `Bind`/`Then` helpers that short-circuit on failure, or accept the explicit early returns: they are only one line each, and often clearer than a chain of lambdas.

</details>

---

### Scenario 7.5: What does the client actually receive?

**Level:** Intermediate
**Concepts:** IExceptionHandler, ProblemDetails, unhandled vs mapped exceptions, timeouts
**Time to attempt:** 10-20 min

**Situation**
Your API registers the global handler below. Controllers contain no try/catch.

```csharp
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
var app = builder.Build();
app.UseExceptionHandler();

public sealed class DomainExceptionHandler(IProblemDetailsService pds, ILogger<DomainExceptionHandler> log) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext ctx, Exception ex, CancellationToken ct)
    {
        int status; string title;
        switch (ex)
        {
            case NotFoundException:     status = 404; title = "Not found"; break;
            case OutOfStockException:   status = 409; title = "Conflict";  break;
            case OperationCanceledException: return true;      // "client went away: nothing to send"
            default:                    return false;          // let the default handling do its job
        }
        log.LogInformation("Business failure: {Message}", ex.Message);
        ctx.Response.StatusCode = status;
        return await pds.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = ctx, Exception = ex,
            ProblemDetails = { Status = status, Title = title, Detail = ex.Message }
        });
    }
}
```
Four endpoints throw: unknown book (`NotFoundException`), out of stock (`OutOfStockException`), `InvalidOperationException("Host=db01;Password=secret failed")`, and a call to a pricing service that throws `OperationCanceledException` because your own 2-second `HttpClient` timeout token fired (the client is still connected).

**Your task**
1. Predict status code, content type and body for each of the four.
2. One of them is a bug in the handler. Which one, what does the on-call engineer see in the logs, and how do you fix it?
3. DECIDE: should `OutOfStockException` (a business outcome) be logged at Information, Warning or Error? Justify with what the on-call person needs.

<details>
<summary>Hints (try first without opening)</summary>

- What is the status code when a handler returns `true` but wrote nothing?
- What does `return false` hand control to?
- Is a timeout of your own dependency the same event as the browser tab being closed?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Observed with curl:

```
unknown book  -> 404 application/problem+json {"title":"Not found","status":404,"detail":"Book 99 was not found","traceId":"00-..."}
out of stock  -> 409 application/problem+json {"title":"Conflict","status":409,"detail":"Book 1 is out of stock","traceId":"00-..."}
unexpected    -> 500 application/problem+json {"title":"An error occurred while processing your request.","status":500,"traceId":"00-..."}
own timeout   -> 500, empty body, no ProblemDetails
```
The first three behave. The unexpected exception falls through to the default exception handling because the handler returned `false`: generic body, no message, no leak, and the framework logs it as an error. The fourth is the bug: returning `true` told the pipeline "handled", but nothing was written, so the client sees an empty 500 and the handler logged nothing, so on-call sees a spike of 500s with no log line. The comment "client went away" is wrong for this case: the client was still connected, the timeout was ours.

Separately, I tested a real client disconnect (`curl -m 1` against an endpoint that awaits a 5-second delay with the request's cancellation token). My handler logged nothing and no error appeared: the exception-handler middleware does not run the handlers when the request itself was aborted (from documentation and consistent with what I saw), so you do not need a branch for it.

**Answer:** Only treat cancellation specially when the request was aborted, and map your own timeouts to a real status with a warning log:

```csharp
case OperationCanceledException when !ctx.RequestAborted.IsCancellationRequested:
    log.LogWarning(ex, "A dependency timed out");
    status = 504; title = "Upstream timeout"; break;
```
Observed after the change: `GET /good/books/cancel -> 504 application/problem+json {"title":"Upstream timeout","status":504,...}` and a `warn:` log line "A dependency timed out".

On logging `OutOfStockException`: Information (or no log at all beyond request logging). It is an expected business outcome, one in five reservations on a busy day; logging it at Error would bury real faults and wake someone for normal traffic. Count it with a metric instead, and alert on a change in its rate.

**Why the alternatives fail:**
- "Return `true` for every exception to be safe": the client gets whatever status was set (an empty 500), and the exception is no longer treated as unhandled, so you get no automatic error entry for it unless your handler logs one.
- "Catch `Exception` in the handler and return 500 with `ex.Message`": the leak from 7.2 returns through the back door.
- "Log all handled exceptions at Error": alert fatigue; real incidents become invisible in the noise.

**Trade-offs:** A custom handler is more code than the default behaviour, and each new mapped exception type is a place to forget logging. A single switch in one class is still cheaper than the same mapping scattered across controllers.

**Common mistakes:**
- Returning `true` without writing a response.
- Including `ex.ToString()` in `Detail` in production (leave stack traces to the log, correlate through `traceId`).
- Registering `UseExceptionHandler()` after middleware that throws, so those exceptions bypass it (the handler only covers what runs after it in the pipeline).

**Follow-up twist:** Validation errors from `[ApiController]` model binding already return a 400 ProblemDetails with an `errors` object. Should the exception handler also handle `ValidationException` thrown from your own service? Yes if you throw such an exception, map it to 400 and build the same `errors` shape so clients parse one format; otherwise two validation paths produce two different 400 bodies.

</details>

---

### Scenario 7.6: Three services, one rule

**Level:** Intermediate
**Concepts:** domain rules placement, rich entity, anemic model
**Time to attempt:** 20-40 min

**Situation**
An order has the states Draft, Paid, Shipped, Cancelled. The rule "a shipped or already cancelled order cannot be cancelled, and cancelling a paid order refunds the full total" currently exists in three places: `OrderService.Cancel`, `AdminOrderService.ForceCancel` (written by a different developer, forgot the shipped check), and a nightly job `ExpireUnpaidOrders` (only checks Draft). `Order` is a bag of public setters:

```csharp
public class Order
{
    public Status Status { get; set; }
    public decimal Total { get; set; }
    public decimal Refunded { get; set; }
}
// OrderService
if (order.Status == Status.Shipped || order.Status == Status.Cancelled) throw new RuleException("...");
if (order.Status == Status.Paid) order.Refunded = order.Total;
order.Status = Status.Cancelled;
// AdminOrderService.ForceCancel
if (order.Status == Status.Paid) order.Refunded = order.Total;
order.Status = Status.Cancelled;                 // support cancelled 31 shipped orders last month by accident
```
Support reports 31 shipped orders were cancelled through the admin screen last month, and some paid orders show `Refunded = 0`.

**Your task**
1. Explain why the bug keeps recurring even though every developer "implemented the rule".
2. Refactor so the rule exists once, and show the resulting `Order` API.
3. DECIDE: where does the rule "a customer may cancel only within 24 hours of payment" go, given it needs the current time and perhaps a configurable window? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Count how many lines of code can currently put an order into an invalid state.
- Which object has all the data needed to check the transition?
- Can the entity know the current time without a clock dependency? What would you pass in?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The rule is a property of the order's state machine, but the order exposes public setters, so every caller reimplements it. The bug count equals the number of call sites that forgot a branch. This is an anemic model: entities hold data, services hold all behaviour, and nothing protects the invariants.

**Answer:** Make the state private and expose operations that enforce the transitions.

```csharp
public enum Status { Draft, Paid, Shipped, Cancelled }
public class DomainRuleException(string m) : Exception(m);

public class Order
{
    public Status Status { get; private set; } = Status.Draft;
    public decimal Total { get; private set; }
    public decimal Refunded { get; private set; }

    public void Pay()  { if (Status != Status.Draft) throw new DomainRuleException($"Cannot pay an order that is {Status}"); Status = Status.Paid; }
    public void Ship() { if (Status != Status.Paid)  throw new DomainRuleException($"Cannot ship an order that is {Status}"); Status = Status.Shipped; }
    public void Cancel()
    {
        if (Status is Status.Shipped or Status.Cancelled) throw new DomainRuleException($"Cannot cancel an order that is {Status}");
        if (Status == Status.Paid) Refunded = Total;
        Status = Status.Cancelled;
    }
    public static Order WithTotal(decimal t) => new() { Total = t };
}
```
Observed run: `Pay()` then `Cancel()` gives `Cancelled, refunded 40`; then `Ship()` throws `Cannot ship an order that is Cancelled`; a second `Cancel()` throws `Cannot cancel an order that is Cancelled`. `OrderService`, `AdminOrderService` and the nightly job now call `order.Cancel()` (the job only picks Draft orders by query, and cancelling a Draft is still valid). Nobody can skip the check because there is no setter to use. With EF Core, private setters work because EF maps properties through their setters or backing fields.

For the 24-hour rule: put the decision in the entity but pass the time in: `order.CancelByCustomer(DateTimeOffset now, TimeSpan window)`. The entity records `PaidAt` when paid (`Pay(DateTimeOffset now)`), so it has the data. The window length is a policy that comes from configuration, so the use case reads it and passes it as a parameter. The entity stays free of clocks and configuration, and a test can pass any `now`.

**Why the alternatives fail:**
- "Put the rule in a shared `OrderRules` static helper": callers can still skip it, and the setter remains public, so the invalid state stays reachable.
- "Put it in a database trigger or check constraint only": good as a backstop, but the error arrives late as a raw SQL error with no domain meaning, and not every rule (refund amount) is expressible there.
- "Inject `ITimeProvider` into the entity": entities loaded by EF cannot receive constructor services; passing the time as a parameter is simpler and testable.

**Trade-offs:** Rich entities need discipline: private setters, factory methods, and EF mapping that respects them. Rules that need other aggregates or I/O (is this customer blocked?) do not fit in the entity and stay in the use case, which calls the entity afterwards.

**Common mistakes:**
- Keeping public setters "for EF" and then calling them from services.
- Moving a rule into the entity but leaving an old copy in the service that now disagrees.
- Putting repository calls into entity methods.

**Follow-up twist:** An administrator may cancel a shipped order after a manual return is recorded. Where does that go? As a separate explicit method (`CancelAfterReturn(returnRecord)`) that requires the proof as an argument, so the exception to the rule is itself a named, tested rule rather than an unchecked bypass.

</details>

---

### Scenario 7.7: The repositories that each commit

**Level:** Advanced
**Concepts:** repository, unit of work, SaveChanges, atomicity
**Time to attempt:** 20-40 min

**Situation**
A bookstore checkout inserts an order row and decrements the book stock. The table has a check constraint `Stock >= 0` as a last-resort guard. The team wrapped EF Core in repositories that each save for themselves "so callers cannot forget":

```csharp
class OrderRepo(Db db) { public async Task Add(OrderRow o) { db.Orders.Add(o); await db.SaveChangesAsync(); } }
class BookRepo(Db db)
{
    public Task<Book> Get(int id) => db.Books.SingleAsync(b => b.Id == id);
    public Task Save() => db.SaveChangesAsync();
}
static async Task PlaceOrder(Db db, int bookId, int qty)
{
    var orders = new OrderRepo(db); var books = new BookRepo(db);
    await orders.Add(new OrderRow { BookId = bookId, Qty = qty });   // commit #1
    var book = await books.Get(bookId);
    book.Stock -= qty;
    await books.Save();                                              // commit #2
}
```
Book 1 has 1 copy. A customer orders 3 (a race let the request past the application check). During the weekend, finance reports orders for which no stock was ever taken.

**Your task**
1. Predict the rows in `Orders` and the stock after `PlaceOrder(db, 1, 3)` runs and throws.
2. Draw the timeline of what was committed when.
3. DECIDE: fix the repositories, or remove them? Show the code you would ship and justify the choice.

<details>
<summary>Hints (try first without opening)</summary>

- How many transactions does the method open? Count the `SaveChanges` calls.
- What is the property of a single `SaveChanges` call that the two calls lack?
- Who is the right owner of the "commit now" decision: the repository or the use case?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Each `SaveChanges` runs in its own database transaction. The order insert committed on its own; the stock update then violated the constraint and failed. Nothing rolls the first one back.

```
time ->
 Add order      SaveChanges #1   [BEGIN INSERT order COMMIT]      <- durable
 Load book
 stock -= 3     SaveChanges #2   [BEGIN UPDATE book -> ERROR]     <- rolled back
 caller sees exception;  order row stays, stock unchanged
```
Observed (real PostgreSQL 18 through Npgsql):

```
BAD threw: 23514: new row for relation "Books" violates check constraint "ck_book_stock"
after BAD : orders=1 stock=1
```
**Answer:** Repositories only stage changes; the use case commits once through a unit of work. EF Core's `DbContext` already is a unit of work: `SaveChanges` sends all tracked changes in one transaction.

```csharp
class OrderRepo2(Db db) { public void Add(OrderRow o) => db.Orders.Add(o); }   // no SaveChanges

static async Task PlaceOrderGood(Db db, int bookId, int qty)
{
    var orders = new OrderRepo2(db); var books = new BookRepo(db);
    orders.Add(new OrderRow { BookId = bookId, Qty = qty });
    var book = await books.Get(bookId);
    book.Stock -= qty;
    await db.SaveChangesAsync();                                   // one transaction: all or nothing
}
```
Observed: `GOOD threw: 23514 ... ck_book_stock` and `after GOOD: orders=0 stock=1`. In an application with an `IUnitOfWork` abstraction, that method is `CommitAsync()` and it wraps exactly this call.

Decision: keep thin repositories only if they earn their place (a domain-shaped interface in the Application layer that makes use cases unit-testable without a database). If the repositories are one-line wrappers around `Add` and `Find`, delete them and let the use case use `DbContext` (see 7.8). Whichever you choose, the commit belongs to the use case.

**Why the alternatives fail:**
- "Wrap both calls in `TransactionScope` or `BeginTransactionAsync`": works, but you are patching a design where each repository insists on committing; every new use case must remember the wrapper, and a forgotten wrapper re-creates the bug silently.
- "Check stock first so the constraint never fires": still needed, but the check races with concurrent requests (the story says one already got past it); the transaction must be correct when the check is wrong.
- "Make `SaveChanges` happen in a finalizer or middleware at the end of the request": hides when commit happens and commits after a failed use case (see 7.11).

**Trade-offs:** One commit per use case means a long use case holds locks until the end and one failure rolls back everything, which is usually the desired behaviour. It also means a repository cannot report a database error by itself at `Add` time: constraint failures surface at commit.

**Common mistakes:**
- Calling `SaveChanges` inside a loop (also slow: one round trip and transaction per item).
- Giving each repository its own `DbContext` instance, so even a single `SaveChanges` cannot cover both (register one scoped `DbContext` per request).
- Catching the exception in the repository and returning `false`, hiding the partial commit.

**Follow-up twist:** The use case must also call an external payment API in the middle. Can the single `SaveChanges` cover it? No: an HTTP call cannot join a database transaction. Order the steps so a failure leaves a consistent state (for example save a Pending order, call the API, then confirm), or use an outbox table; do not pretend one transaction spans both.

</details>

---

### Scenario 7.8: Keep the generic repository?

**Level:** Advanced
**Concepts:** generic repository, IEnumerable vs IQueryable, query classes, generated SQL
**Time to attempt:** 20-40 min

**Situation**
A library app has `IRepo<T>` with `IEnumerable<T> GetAll()`, implemented as `db.Set<T>()`. A report page needs books with `Stock < 3`. The table holds 5,001 rows in the test database and about 2 million in production. A developer writes `repo.GetAll().Where(b => b.Stock < 3).ToList()`; the page works in development and times out in production. The architect proposes three options: (A) change `GetAll()` to return `IQueryable<T>`; (B) replace the generic repository with specific query classes such as `BookQueries.LowStock(below, take)`; (C) delete repositories and inject `DbContext` into use cases.

```csharp
public interface IRepo<T> { IEnumerable<T> GetAll(); }
class EfRepo<T>(Db db) : IRepo<T> where T : class { public IEnumerable<T> GetAll() => db.Set<T>(); }
var a = new EfRepo<Book>(db).GetAll().Where(b => b.Stock < 3).ToList();
```

**Your task**
1. Predict the SQL EF Core sends for this code and how many `Book` objects the application materializes and tracks (5,001 rows, 301 of them have `Stock < 3`).
2. Compare options A, B and C by the SQL they produce and by testability.
3. DECIDE: which option do you pick for this codebase, and what criterion would make you pick another?

<details>
<summary>Hints (try first without opening)</summary>

- `Where` on `IEnumerable<T>` and `Where` on `IQueryable<T>` are different methods. Which one runs in the database?
- What does an `IQueryable` returned from a repository let every caller do?
- What does a test of a use case need in order to run without PostgreSQL?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Because `GetAll()` returns `IEnumerable<T>`, the `Where` is LINQ to Objects. EF only sees `SELECT ... FROM "Books"` and the filter runs in application memory. I logged the SQL (`LogTo`, `CommandExecuted` events) with 5,001 seeded rows:

```
-- IEnumerable GetAll().Where()
SELECT b."Id", b."Stock", b."Title" FROM "Books" AS b
rows returned to app: 301, entities tracked: 5001
```
The application got the 301 books it asked for, but EF had materialized and tracked all 5,001. At 2 million rows that is 2 million objects and a table-sized network transfer per page view.

**Answer:**

```
-- A: IQueryable<T> Query() => db.Set<T>()
SELECT b."Id", b."Stock", b."Title" FROM "Books" AS b WHERE b."Stock" < 3        -> rows: 301, tracked: 301

-- B: named query method
public Task<List<Book>> LowStock(int below, int take) =>
    db.Books.Where(b => b.Stock < below).OrderBy(b => b.Stock).Take(take).ToListAsync();
SELECT ... FROM "Books" AS b WHERE b."Stock" < @below ORDER BY b."Stock" LIMIT @p    -> rows: 301 (take=1000), tracked: 301
```
(B adds `ORDER BY` and `LIMIT` because the method asks for them; with `take` = 1000 all 301 matches came back.)

Pick by what the repository is for:
- C (use `DbContext` directly in use cases) when EF Core is acceptable as a dependency of the Application layer and you test with a real PostgreSQL (for example in containers). Least code; EF already is a repository plus unit of work.
- B (specific query/repository classes behind interfaces declared in Application) when you want use cases unit-testable with fakes, or you have complex queries that deserve a name and one place to optimize. Each method is an intention-revealing contract: `LowStock`, not "anything you want".
- A (generic repository returning `IQueryable`) only as a stepping stone: it fixes this bug, but every caller can now compose arbitrary queries, forget a `Take`, call a method EF cannot translate, or trigger N+1 loads. The query logic leaks outward and the "abstraction" abstracts nothing.

For this codebase (a report page that needs a filtered, bounded list): B for the report queries, and C-style direct use of `DbContext` for simple loads by id inside the same infrastructure project.

**Why the alternatives fail:**
- "Just add `.AsQueryable()` at the call site": this is a trap in both directions. In this exact code the object behind the `IEnumerable<T>` is still the `DbSet`, and `Enumerable.AsQueryable()` returns a source that already implements `IQueryable<T>` unchanged, so I observed `WHERE b."Stock" < 3` in the SQL and 301 tracked entities: it appears to fix the bug, but only by accident, because the interface hides what the object really is, and it stops working the moment `GetAll()` returns a list, an array or a `yield` sequence (then `AsQueryable()` wraps it in an in-memory provider and the filter runs in application memory). Fix the return type instead of relying on the cast.
- "Add paging in the controller": it pages the already-loaded memory; the full table is still transferred.
- "Add an index on `Stock`": the query sends no `WHERE`, so no index is used; the whole table is read.

**Trade-offs:** Specific query classes mean one method per question the app asks; a large app accumulates dozens. Direct `DbContext` use couples use cases to EF but removes a layer you would otherwise write and maintain by hand.

**Common mistakes:**
- Exposing `IEnumerable<T>` from a data access method and filtering afterwards.
- Returning `IQueryable<T>` out of the repository so that SQL is built in controllers.
- Testing against EF's in-memory provider and believing the translation to SQL is verified (it is not).

**Follow-up twist:** The report only needs title and stock, not the whole entity. What should the method return? A projection to a small read model (`Select(b => new LowStockRow(b.Title, b.Stock))`) with `AsNoTracking()` semantics (projections are not tracked), which sends only two columns and skips change tracking.

</details>

---

### Scenario 7.9: Seven 500s on registration day

**Level:** Advanced
**Concepts:** check-then-insert race, unique index, PostgresException, 409 mapping
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking site lets patients register with an email address. The code checks for an existing member and then inserts, and a unique index on `Email` exists. On launch day marketing sends a link; an automated retry in the mobile client fires the same registration several times in a burst when the network is slow. Monitoring shows 500 responses on `POST /members` with `DbUpdateException` whose inner exception is `23505: duplicate key value violates unique constraint "ix_members_email"`. The code:

```csharp
static async Task RegisterBad(string email)
{
    await using var db = new Db();
    if (await db.Members.AnyAsync(m => m.Email == email)) throw new ConflictException("email taken");
    await Task.Delay(150);                     // stands in for hashing the password, calling a service, etc.
    db.Members.Add(new Member { Email = email });
    await db.SaveChangesAsync();
}
```
You reproduce it with 8 concurrent calls for the same email.

**Your task**
1. Draw the timeline of two overlapping requests and show where the check goes wrong.
2. Predict how many of the 8 end as created, 409 and 500, and how many rows end up in the table.
3. DECIDE: do you remove the `AnyAsync` check, keep it, or add locking? Show the fix and justify.

<details>
<summary>Hints (try first without opening)</summary>

- Which component is actually guaranteeing uniqueness here: your `if`, or the index?
- If the index rejects the second insert, what should the client be told?
- Which exception type carries the SQLSTATE and the constraint name?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The check and the insert are two separate operations. Between them any number of other requests can pass the same check:

```
 request A                 request B                 database
 AnyAsync(email)? ---------------------------------> no rows
                           AnyAsync(email)? ---------> no rows       (A has not inserted yet)
 INSERT ------------------------------------------> ok (1 row)
                           INSERT ------------------> 23505 unique violation
                           -> DbUpdateException -> 500
```
The index did its job (one row in the table); the application failed to translate its rejection.

Observed on the same machine (counts depend on scheduling; on a warm connection pool the whole burst passed the check, while on the very first cold run only some requests did because opening eight connections is staggered, and the others got a 409 from the check):

```
BAD : 500 (DbUpdateException) x7, created x1
      rows in table: 1
```
**Answer:** Keep the check as a fast, friendly path, and treat the unique index as the real guard by translating its specific error into a conflict:

```csharp
static async Task RegisterGood(string email)
{
    await using var db = new Db();
    if (await db.Members.AnyAsync(m => m.Email == email)) throw new ConflictException("email taken");   // fast path
    await Task.Delay(150);
    db.Members.Add(new Member { Email = email });
    try { await db.SaveChangesAsync(); }
    catch (DbUpdateException e) when (e.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ix_members_email" })
    {
        throw new ConflictException("email taken");           // mapped to 409 by the global handler
    }
}
```
Observed: `GOOD: 409 x7, created x1`, `rows in table: 1`.

Decision: keep the check (it saves a failed insert in the common non-racing case and gives an early, cheap rejection), add the catch for the narrow case, and never remove the unique index. Match on `SqlState` and `ConstraintName` so a different unique violation is not misreported as "email taken". Mention that the client's retry should be made idempotent where possible (return the existing member for the same request key) so a legitimate retry is not shown an error.

**Why the alternatives fail:**
- "Remove the check and only catch the exception": works, but every duplicate costs a failed insert and a rolled back transaction; and some duplicates (case differences) are better detected up front with a clear message.
- "Wrap in a serializable transaction": would make the check and insert conflict-safe but you must still handle the serialization failure (SQLSTATE 40001) and retry; heavier than a unique index for this need.
- "A `lock` or a semaphore in the service": protects one process only; two API instances still race. Uniqueness belongs in the database.

**Trade-offs:** Catching provider-specific exceptions couples that code to Npgsql; put the translation in the Infrastructure layer (a repository or unit of work method that throws a domain `ConflictException`) so the use case stays provider-agnostic. Case-insensitive uniqueness needs a normalized column or a functional index, otherwise `Ann@x.com` and `ann@x.com` both get in.

**Common mistakes:**
- Catching `DbUpdateException` without inspecting the inner exception, so other failures turn into "email taken".
- Using string matching on the message instead of `SqlState`/`ConstraintName`.
- Assuming the application-level check is a guarantee.

**Follow-up twist:** After the failed `SaveChanges`, the same scoped `DbContext` is reused to look up the existing member and return it. Is that safe? The failed entity is still tracked in `Added` state, so the next `SaveChanges` on that context would try to insert it again; detach it or use a fresh context (or `ChangeTracker.Clear()`) before continuing.

</details>

---

### Scenario 7.10: throw ex, throw, or wrap?

**Level:** Expert
**Concepts:** stack traces, rethrow, inner exception, Task.WhenAll
**Time to attempt:** 10-20 min

**Situation**
On-call is investigating a bug in an invoicing service. The log shows `InvalidOperationException: boom` with a stack trace that ends in `Handle` and never mentions the method that actually threw. Reading the code you find four patterns used by different developers around the same call chain `Run -> Level2 -> Level3 (throws)`:

```csharp
static void Level3() => throw new InvalidOperationException("boom");
static void Level2() => Level3();
static void A() { try { Level2(); } catch (Exception ex) { throw ex; } }
static void B() { try { Level2(); } catch (Exception)    { throw; } }
static void C() { try { Level2(); } catch (Exception ex) { throw new ApplicationException("wrapped"); } }
static void D() { try { Level2(); } catch (Exception ex) { throw new ApplicationException("wrapped", ex); } }
```
Separately, a batch job runs `await Task.WhenAll(SendInvoice("first", 10ms), SendInvoice("second", 30ms))` and both fail with `InvalidOperationException` named "first" and "second". The catch block logs `ex.Message`.

**Your task**
1. For A, B, C and D, predict which frames appear in the top-level exception's stack trace and what the deepest exception is.
2. For `Task.WhenAll`, predict which message the catch block sees and what the task itself holds.
3. DECIDE: which pattern do you standardize for "I want to add context" and which for "I only want to log and let it continue", and what do you tell the team about `catch (Exception)`? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- `throw ex;` and `throw;` look the same in a diff. What does the runtime do with the stack trace in each case?
- Which variant loses the original exception entirely?
- When you `await` a faulted task, how many exceptions do you see?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** I ran the four variants and printed the frames of the top exception and of its deepest inner exception:

```
A throw ex;        top frames: A <- Run
                   deepest exception: InvalidOperationException 'boom', frames A <- Run
B throw;           top frames: Level3 <- Level2 <- B <- Run
                   deepest exception: InvalidOperationException 'boom', frames Level3 <- Level2 <- B <- Run
C new, no inner    top frames: C <- Run
                   deepest exception: ApplicationException 'wrapped', frames C <- Run
D new, with inner  top frames: D <- Run
                   deepest exception: InvalidOperationException 'boom', frames Level3 <- Level2 <- D
```
A (`throw ex;`) resets the stack trace to the point of the rethrow: the frames `Level3` and `Level2` are gone, which is exactly the on-call symptom. B (`throw;`) preserves the original trace. C throws a brand-new exception and drops the original, so nothing links back to `Level3`. D keeps the original as `InnerException`, so the top exception has the wrapper's frames and the inner one has the real origin.

For `Task.WhenAll`:
```
await/GetResult surfaced: first
all.Exception has 2 inner exceptions: first, second
```
`await` rethrows only the first exception of the aggregate; the second failure is still on `all.Exception` (an `AggregateException`) but a `catch (Exception ex)` that logs `ex.Message` never sees it.

**Answer:** Use `throw;` to rethrow without changing the trace, and `throw new X("context", ex)` when you add context (always pass the original as inner exception). Never write `throw ex;`; the compiler analyzer CA2200 warns about it (I got that warning on build). For logging without stopping the flow, log the full exception (`log.LogError(ex, "...")`, not `ex.Message`) and continue. After `Task.WhenAll`, keep the task in a variable, `await` it in a try/catch, and in the catch log every exception from `all.Exception!.InnerExceptions`, or avoid the problem by having each task catch and report its own failure.

Rule for `catch (Exception)`: allowed at the outermost boundaries (global handler, background job loop, message consumer) where you must log and decide; elsewhere catch the narrowest type you can act on, and use exception filters (`when (...)`) instead of catching and rethrowing.

**Why the alternatives fail:**
- "Use `throw ex;` because it is shorter": loses the origin frames, the failure that costs you the incident.
- "Wrap without inner exception to hide implementation details": hides the cause from you too; keep the inner exception in the logs and expose only a safe message to callers.
- "Log only `ex.Message`": the message of a deep failure often says nothing useful, and the aggregate case shows only the first failure.

**Trade-offs:** Wrapping at every layer produces deep chains and noisy logs; wrap only where you add meaning (for example translating a provider exception into a domain exception at the infrastructure boundary).

**Common mistakes:**
- Catching an exception only to log it and rethrow, at every layer, so each failure is logged five times.
- Using `ex.StackTrace` of the wrapper while ignoring `InnerException`.
- Assuming `await Task.WhenAll` tells you about all failures.

**Follow-up twist:** A background `async void` method throws after an `await`. What happens? There is no caller to observe the exception; it is raised on the synchronization context or thread pool and, in a server process without a context, typically crashes the process. Return `Task` and let a supervisor (`BackgroundService`) log and handle the failure.

</details>

---

### Scenario 7.11: The failed refund that still committed

**Level:** Expert
**Concepts:** Result plus unit of work, commit-on-failure, ordering side effects, scoped DbContext
**Time to attempt:** 20-40 min

**Situation**
A bookstore team adopted a use-case pipeline: every use case runs inside a wrapper that opens a scoped `DbContext`, runs the handler, and then calls `SaveChanges` "so handlers never forget". Handlers return a nullable error instead of throwing (the Result pattern from 7.4). The refund handler mutates the order and the stock, and then calls the payment gateway:

```csharp
static async Task<Err?> RefundBad(Db db, int orderId, Func<bool> gateway)
{
    var o = await db.Orders.SingleAsync(x => x.Id == orderId);
    var book = await db.Books.SingleAsync(x => x.Id == o.BookId);
    o.Status = "Refunded";                 // mutate first ...
    book.Stock += o.Qty;                   // ... put the books back on the shelf ...
    if (!gateway()) return new Err("gateway_down");   // ... then discover the payment refund failed
    return null;
}
static async Task<Err?> Wrap(Func<Db, Task<Err?>> useCase)
{
    await using var db = new Db();
    var err = await useCase(db);
    await db.SaveChangesAsync();           // always
    return err;
}
```
During a 20-minute gateway outage, customers were told "refund failed, try again", yet their orders show Refunded and the stock count is 2 higher than the shelf. A retry now fails with "already refunded".

**Your task**
1. Explain why a failed result still changed the database.
2. Show the rows before and after for the failing call, and draw the flow.
3. DECIDE: choose between fixing the wrapper, fixing the handler, or both, and justify. Say how you would stop the problem recurring in other handlers.

<details>
<summary>Hints (try first without opening)</summary>

- What does the change tracker know about the failure? What does `Result` know about the change tracker?
- There are two independent mistakes, one in the wrapper and one in the handler. Find both.
- What should happen to tracked changes when a use case returns an error?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Returning an error value is ordinary control flow; it does not undo anything. The tracked changes to `o` and `book` were still in the change tracker when the wrapper called `SaveChanges` unconditionally. With exceptions, the `SaveChanges` line would have been skipped and the scoped context discarded; with Results, a "safe" wrapper turned a failure into a commit. The handler also contributed: it changed state before the external call whose outcome it needed.

```
 request ---> Wrap: new scoped Db
                |
                v
            RefundBad: load order, load book
                |      order.Status = Refunded      (tracked, not saved)
                |      book.Stock += qty            (tracked, not saved)
                |      gateway() fails -> return Err
                v
            Wrap: SaveChanges  <--- commits both tracked changes
                v
            caller sees Err("gateway_down")   but DB now says "Refunded"
```
Observed (order paid, qty 2, stock 0):

```
start                       : result=ok, order status=Paid, stock=0
BAD  (always save)         : result=gateway_down, order status=Refunded, stock=2
```
**Answer:** Fix both.

```csharp
// wrapper: commit only when the use case succeeded; otherwise drop tracked changes
var err = await useCase(db);
if (err is null) await db.SaveChangesAsync();
else db.ChangeTracker.Clear();

// handler: do the external call before touching state, then mutate and let the wrapper commit
if (!gateway()) return new Err("gateway_down");
o.Status = "Refunded";
book.Stock += o.Qty;
return null;
```
Observed: wrapper fix alone gives `FIX1 (save only on success): result=gateway_down, order status=Paid, stock=0`; handler reordering alone with the always-save wrapper gives `FIX2 (reorder, always save): result=gateway_down, order status=Paid, stock=0`. Both are correct for this handler, but only the wrapper fix protects handlers you have not written yet; only the reordering fixes the case where the external call is the last step and the commit still fails afterwards.

That second case matters: gateway succeeded, then `SaveChanges` fails. The customer got money back but the order still says Paid. You cannot make the HTTP call and the database commit atomic. Handle it with an idempotency key on the gateway call and a pending state: save `RefundPending`, call the gateway with the key, then confirm; a retry reuses the key and the gateway does not refund twice.

To keep it from recurring: put the rule "no commit on failure" in the one wrapper, add a test that runs each handler with a failing dependency and asserts nothing changed in the database, and review any handler that calls something outside the database.

**Why the alternatives fail:**
- "Only fix the wrapper": it protects against this bug class, but the handler is still fragile when the order of side effects changes (for example if the wrapper is later bypassed in a batch job).
- "Only reorder the handler": every future handler can reintroduce the problem because the wrapper still commits on failure.
- "Throw instead of returning an error": would skip the commit, but the use case is also forced back into the exception style this team deliberately left; and handlers can still throw after external side effects.

**Trade-offs:** `ChangeTracker.Clear()` discards everything tracked in that scope, which is what you want after a failed use case, but surprises code that expects to keep using the context afterwards; give every use case its own scope. Saga-style steps (pending then confirm) add states and a recovery job, which is the honest price of talking to a system you cannot roll back.

**Common mistakes:**
- Calling `SaveChanges` in a wrapper regardless of the outcome.
- Treating a `Result` as if returning it rolled something back.
- Performing irreversible external calls in the middle of a mutation sequence.

**Follow-up twist:** Two refund requests for the same order arrive within a second. What prevents a double refund? Not the code above: both load `Paid` and both proceed. Use an optimistic concurrency token (`xmin` or a row version) on the order so the second `SaveChanges` fails with a `DbUpdateConcurrencyException`, map it to 409, and use the gateway idempotency key so the gateway also ignores the duplicate.

</details>

---

### Scenario 7.12: Layering that survives a busy Friday

**Level:** Expert
**Concepts:** architecture tests, project vs folder boundaries, referenced assemblies
**Time to attempt:** 20-40 min

**Situation**
Your four-project solution (Domain, Application, Infrastructure, Api) was clean on day one. Six months later a code review discovers that `Domain` has `using Microsoft.EntityFrameworkCore;` with an `[Index]` attribute on `Book`, because someone found it convenient. Next quarter someone adds `Application -> Infrastructure` "to reuse one helper". The team of eight reviews about 15 pull requests per week and nobody noticed either change in review. The tech lead asks for a mechanism, and a skeptic on the team argues that four projects were over-engineering and the team should merge into one project with folders.

```csharp
// Domain/Book.cs
using Microsoft.EntityFrameworkCore;
[Index(nameof(Isbn), IsUnique = true)]          // convenient... and a leak
public class Book { public int Id { get; set; } public string Isbn { get; set; } = ""; /* ... */ }
```

**Your task**
1. Write an automated test that fails when `Domain` references EF Core, Npgsql, ASP.NET Core or any of our other projects, and when `Application` references Infrastructure, EF Core, Npgsql or ASP.NET Core.
2. Predict what the test reports for the `[Index]` attribute above, then show the change that makes it pass.
3. DECIDE: separate projects with an architecture test, or one project with folders and conventions? Justify, and say what would change your answer.

<details>
<summary>Hints (try first without opening)</summary>

- `Assembly.GetReferencedAssemblies()` lists the assemblies the compiled code actually depends on.
- Which assembly does the `[Index]` attribute live in?
- What is the cheapest check that runs on every pull request?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Reviews do not catch dependency drift because the diff shows a one-line `using` or a one-line `csproj` change. A test that reads the compiled assembly's references catches both in seconds, on every build.

**Answer:** An xunit test project that references the three assemblies and inspects them:

```csharp
using System.Reflection;
using Xunit;

namespace Arch.Tests;

public class LayeringTests
{
    static IEnumerable<string> Refs(Assembly a) => a.GetReferencedAssemblies().Select(n => n.Name!);

    static void AssertNoRefs(Assembly a, params string[] forbiddenPrefixes)
    {
        var bad = Refs(a).Where(r => forbiddenPrefixes.Any(p => r.StartsWith(p))).ToList();
        Assert.True(bad.Count == 0, $"{a.GetName().Name} must not reference: {string.Join(", ", bad)}");
    }

    [Fact]
    public void Domain_is_pure() =>
        AssertNoRefs(typeof(Domain.Book).Assembly, "Application", "Infrastructure", "Microsoft.EntityFrameworkCore", "Npgsql", "Microsoft.AspNetCore");

    [Fact]
    public void Application_does_not_know_the_database() =>
        AssertNoRefs(typeof(Application.IBookRepository).Assembly, "Infrastructure", "Microsoft.EntityFrameworkCore", "Npgsql", "Microsoft.AspNetCore");
}
```
Observed with the `[Index]` attribute in place:

```
Failed Arch.Tests.LayeringTests.Domain_is_pure
 Domain must not reference: Microsoft.EntityFrameworkCore.Abstractions
Failed!  - Failed: 1, Passed: 1, Skipped: 0, Total: 2
```
Note the name: the attribute lives in the small `Microsoft.EntityFrameworkCore.Abstractions` assembly, and the prefix `Microsoft.EntityFrameworkCore` catches it. The fix: remove the package from `Domain`, delete the attribute, and configure the unique index in Infrastructure with the fluent API (`modelBuilder.Entity<Book>().HasIndex(b => b.Isbn).IsUnique()`). Observed after the change: `Passed! - Failed: 0, Passed: 2`.

Limit of this technique: it sees only assemblies the compiled code actually uses; a package referenced in a `csproj` but unused may not appear, so the test also fits alongside a restriction in `Directory.Build.props` or a check of the `csproj` for forbidden `PackageReference` entries if you want the stricter rule. Libraries such as NetArchTest or ArchUnitNET offer richer rules (type-level, namespace-level); the reflection test above has no extra dependency.

Decision: keep separate projects and add the test. The project reference graph already makes the most damaging violation (Domain -> Infrastructure) impossible, as seen in 7.1, and the test closes what the graph cannot (packages, and accidental extra references). One project with folders gives you none of that: any file can `using` any namespace, and conventions are enforced only by reviewers (the situation that already failed). Change the answer if the service is small (a few endpoints, two or three developers, short life): a single project with a namespace-based test (types in `Domain` namespace must not use `Infrastructure` namespace) gives most of the benefit with much less ceremony.

**Why the alternatives fail:**
- "More code review attention": it is the control that already failed; attention is not repeatable at 15 PRs per week.
- "A wiki page of rules": nobody fails a build on a wiki page.
- "Merge into one project": removes the compiler's help and replaces it with nothing, so the drift gets worse, not better.

**Trade-offs:** The test fails when a legitimate exception appears (a Domain type that really does need a small shared package); you then decide consciously, add an allow-list entry with a comment, and review that change specifically. That is the point: the exception becomes visible.

**Common mistakes:**
- Writing the rules once and never running them in CI.
- Forbidding too little (only `Infrastructure`), leaving EF and ASP.NET leaks undetected.
- Allowing the allow-list to grow without review.

**Follow-up twist:** Your test passes, but `Domain` still contains a `DbContext`-shaped dependency through an interface named `IDbConnectionProvider`. Is the layering fine? The compiler-level rule is satisfied but the intent is not; the architecture test checks dependencies, not meaning. A name like that in Domain is a design smell for review, and only a clear rule (Domain contains entities, value objects and rules only) plus periodic reading of the project catches it.

</details>

---

**Topic 7 summary: patterns to remember**
- Dependencies point inward: Api and Infrastructure reference Application and Domain; Domain references nothing of yours. The caller owns the interface; the implementation conforms.
- Never catch `Exception` in a controller to build a response. Throw or return a typed failure and translate it once, at the edge, into a ProblemDetails with the right status; unexpected faults become a generic 500 with the detail in the log.
- Never expose entities on the wire. Use separate request and response DTOs and map explicitly; it solves serialization cycles, over-posting and accidental data exposure at the same time.
- Use `Result` for outcomes that callers branch on regularly (invalid input, not found, conflict) and exceptions for faults nobody at that level can fix. A returned error does not roll anything back.
- Put each invariant in the entity that owns the data, behind private setters and named operations; services orchestrate, entities protect.
- Repositories stage changes; the use case commits once. `DbContext` is already a unit of work, and a wrapper should commit only on success.
- The database is the final guard for uniqueness and consistency: keep the index or constraint, and translate its specific error (SQLSTATE and constraint name) into a conflict.
- Prove the architecture with a test, and prove query claims with the generated SQL: both beat opinion in a review.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Assign code to layers and draw the allowed project references | [ ] | [ ] |
| Build a global exception handler and DTO mapping that return a stable error and response shape | [ ] | [ ] |
| Choose exceptions vs Result and place domain rules in the entity | [ ] | [ ] |
| Fix repository, unit of work, race and commit-on-failure bugs, and guard the layering with a test | [ ] | [ ] |


---

## Topic 8: Testing and operations

> **What this topic trains:** writing tests you can trust (xUnit with mocks, integration tests with `WebApplicationFactory` against a real PostgreSQL) and running the result (logging, structured logs, health checks, per-environment configuration, deployment basics) so that you can diagnose a production symptom from evidence instead of guessing.

*Verified with .NET SDK 11.0.100 building `net10.0` (runtime 10.0.15), xUnit 2.9.3, Moq 4.21.0, Microsoft.AspNetCore.Mvc.Testing 10.0.15, EF Core 10.0.15 with Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4, Microsoft.Extensions.TimeProvider.Testing 10.11.1, PostgreSQL 18.7 (throwaway local cluster). Docker was not running on the verification machine, so the one Dockerfile in this topic is marked "from documentation".*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Predict what a Moq mock returns when you configure nothing, and when to use `MockBehavior.Strict` and `Verify`.
- [ ] Recognise a test that can never fail (unawaited async assertion, wrong arrange) and fix it.
- [ ] Predict which log lines survive a `Logging:LogLevel` configuration (most specific category prefix wins).
- [ ] Build isolated integration tests with `WebApplicationFactory` and one real PostgreSQL database per test class.
- [ ] Separate liveness from readiness and choose what each health endpoint checks.
- [ ] Predict the final value of a setting across `appsettings`, environment variables and command line, and keep secrets out of files.
- [ ] Write structured logs with message templates, scopes and `[LoggerMessage]` instead of string building.
- [ ] Make time-dependent code testable with `TimeProvider` and `FakeTimeProvider`.
- [ ] Decide when the EF InMemory provider is misleading and why a real PostgreSQL gives truthful tests.
- [ ] Diagnose connection pool exhaustion, plan migrations in a deployment, and guard against N+1 queries with a test.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 8.1 | The mock that returns nothing | Beginner | Moq default behaviour, Strict mocks, Verify |
| 8.2 | The test that cannot fail | Beginner | Async assertions, analyzers, false confidence |
| 8.3 | Which log lines survive? | Beginner | Log levels, category filtering, appsettings |
| 8.4 | Flaky integration tests on a shared database | Intermediate | WebApplicationFactory, test isolation, database per test class |
| 8.5 | The database blip that restarted every instance | Intermediate | Liveness vs readiness, health checks |
| 8.6 | Who wins: file, environment variable or command line? | Intermediate | Configuration providers, precedence, environments |
| 8.7 | Logs you cannot search | Advanced | Structured logging, scopes, LoggerMessage |
| 8.8 | Testing code that depends on the clock | Advanced | TimeProvider, FakeTimeProvider, boundary tests |
| 8.9 | Green tests, red production | Advanced | InMemory provider limits, real PostgreSQL tests |
| 8.10 | Timeouts after two minutes of uptime | Expert | Connection pool exhaustion, pg_stat_activity, disposal |
| 8.11 | Crash loop during rollout | Expert | Migrations in deployment, probes, config in containers |
| 8.12 | The endpoint that got slower with data | Expert | N+1 diagnosis from logs, command-count regression test |

---

### Scenario 8.1: The mock that returns nothing

**Level:** Beginner
**Concepts:** Moq loose vs strict behaviour, default return values, Verify
**Time to attempt:** 5-10 min

**Situation**
You are testing a bookstore `StockService` that reserves copies of a book. It depends on `IBookRepository`, which you replace with a Moq mock. A teammate wrote five tests and says "three of them should pass". The service:

```csharp
public interface IBookRepository
{
    Task<Book?> FindAsync(int id);
    Task SaveAsync(Book book);
}

public class StockService(IBookRepository repo)
{
    public async Task<bool> ReserveAsync(int bookId, int qty)
    {
        var book = await repo.FindAsync(bookId)
            ?? throw new KeyNotFoundException($"Book {bookId} not found");
        if (book.Stock < qty) return false;
        book.Stock -= qty;
        await repo.SaveAsync(book);
        return true;
    }
}
```

Three of the tests:

```csharp
[Fact] public async Task A_NoSetup_OutOfStock_ReturnsFalse()
{
    var repo = new Mock<IBookRepository>();                 // no Setup at all
    var svc = new StockService(repo.Object);
    Assert.False(await svc.ReserveAsync(1, 1));
}

[Fact] public async Task B_TooFewCopies_ReturnsFalse_AndDoesNotSave()
{
    var repo = new Mock<IBookRepository>();
    repo.Setup(r => r.FindAsync(1)).ReturnsAsync(new Book { Id = 1, Stock = 2 });
    var svc = new StockService(repo.Object);
    Assert.False(await svc.ReserveAsync(1, 5));
    repo.Verify(r => r.SaveAsync(It.IsAny<Book>()), Times.Never);
}

[Fact] public async Task C_Strict_HappyPath()
{
    var repo = new Mock<IBookRepository>(MockBehavior.Strict);
    repo.Setup(r => r.FindAsync(1)).ReturnsAsync(new Book { Id = 1, Stock = 5 });
    var svc = new StockService(repo.Object);
    Assert.True(await svc.ReserveAsync(1, 2));
}
```

**Your task**
1. Predict the result of tests A, B and C (pass or fail) and, for each failure, the exception type.
2. Explain what a Moq mock created with the default behaviour returns for `FindAsync` when there is no setup.
3. Decide: for C, do you fix the test by switching to a loose mock, or by adding a setup for `SaveAsync`? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A loose mock never throws for an unconfigured call; it returns a "default" value. What is the default of `Task<Book?>`?
- With `MockBehavior.Strict`, which calls does the service make on the happy path?
- Ask what each test is supposed to prove, then which call proves it.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Walk each test through `ReserveAsync` line by line.
- A: no setup, loose mock. Moq returns a completed task whose result is `default(Book?)`, which is `null`. The service hits `?? throw` and throws `KeyNotFoundException`. The test author expected "out of stock", but the repository said "no such book".
- B: `FindAsync` returns a book with 2 copies, asking for 5, so `Stock < qty` and the method returns `false` before `SaveAsync`. `Verify(..., Times.Never)` is true. Pass.
- C: strict mock. The happy path calls `FindAsync` (configured) and then `SaveAsync` (not configured). Strict mocks fail every call without a setup.

**Answer:** Real output from `dotnet test`:

```
Failed Shop.Tests.MockTests.C_Strict_HappyPath
   Moq.MockException : IBookRepository.SaveAsync(Book) invocation failed with mock behavior Strict.
   All invocations on the mock must have a corresponding setup.
Failed Shop.Tests.MockTests.A_NoSetup_OutOfStock_ReturnsFalse
   System.Collections.Generic.KeyNotFoundException : Book 1 not found
Passed B
```

Fix for A: set up `FindAsync` to return a book with `Stock = 0` (the test meant "out of stock"). Fix for C: add `repo.Setup(r => r.SaveAsync(It.IsAny<Book>())).Returns(Task.CompletedTask);` and then `repo.Verify(r => r.SaveAsync(It.Is<Book>(b => b.Stock == 3)), Times.Once);`. Keep the strict mock: it tells you when the service starts making calls you did not expect.

**Why the alternatives fail:**
- Switching C to a loose mock makes it green but removes the proof that `SaveAsync` happens with the right stock; a service that forgot to save would still pass.
- "Add `Times.AtLeastOnce` everywhere" does not fix A; A's problem is wrong arrange data, not missing verification.

**Trade-offs:** Strict mocks catch accidental extra calls but break whenever you add a harmless call (such as logging through a repository decorator). Loose mocks plus targeted `Verify` are less brittle but need discipline.

**Common mistakes:**
- Assuming an unconfigured mock "does nothing and fails loudly". Loose mocks return defaults silently.
- Asserting only the return value and never verifying the side effect (the save).
- Mocking types you do not own (such as `DbContext`) instead of your own repository interface.

**Follow-up twist:** What changes if `FindAsync` returned `Task<IEnumerable<Book>>` and had no setup? A loose Moq mock returns an empty enumerable for `IEnumerable<T>` (and an empty array for arrays) by default (`DefaultValue.Empty`), so the code sees "no rows" instead of `null`.

</details>

---

### Scenario 8.2: The test that cannot fail

**Level:** Beginner
**Concepts:** async assertions, xUnit analyzers, arrange mistakes, false confidence
**Time to attempt:** 5-10 min

**Situation**
A pull request adds a test for "reserving a missing book throws". CI is green. The analyzer in the project refused the first version of the code with `error xUnit2021`, so the author added a `#pragma warning disable` to get the build through. You are the reviewer. This is the test:

```csharp
[Fact]
public async Task MissingBook_Throws()
{
    var repo = new Mock<IBookRepository>();
    repo.Setup(r => r.FindAsync(1)).ReturnsAsync(new Book { Id = 1, Stock = 5 });
    var svc = new StockService(repo.Object);
#pragma warning disable xUnit2021, CS4014
    Assert.ThrowsAsync<KeyNotFoundException>(() => svc.ReserveAsync(1, 1));
#pragma warning restore xUnit2021, CS4014
    await Task.CompletedTask;
}
```

You run it on the real code. It passes in 1 ms. You then delete `?? throw new KeyNotFoundException(...)` from the service entirely, so no code throws that exception, and the test still passes.

**Your task**
1. Name the two defects in this test.
2. Rewrite it so it fails when the throw is missing and passes otherwise.
3. Decide: should the team keep the analyzer error on, or relax it to a warning? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- What does `Assert.ThrowsAsync` return, and who looks at that value?
- Read the arrange part: does the repository say the book exists or is missing?
- Why did the build stop the author in the first place?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** There are two independent defects, and either alone would make the test worthless.
1. `Assert.ThrowsAsync` returns a `Task` that does the checking. It is never awaited, so nothing ever observes the outcome. The method finishes, the test is reported as passed, and any failure of the unobserved task is lost. The pragma silenced exactly the two diagnostics that were warning about this.
2. The arrange step is wrong: `FindAsync(1)` returns an existing book, so the service would never throw. Even a correctly awaited assertion would fail here.

**Answer:**

```csharp
[Fact]
public async Task MissingBook_Throws()
{
    var repo = new Mock<IBookRepository>();
    repo.Setup(r => r.FindAsync(1)).ReturnsAsync((Book?)null);   // the book is MISSING
    var svc = new StockService(repo.Object);

    var ex = await Assert.ThrowsAsync<KeyNotFoundException>(() => svc.ReserveAsync(1, 1));

    Assert.Equal("Book 1 not found", ex.Message);
}
```

Real output of the buggy and the fixed test run together: both are reported `Passed`, which is exactly the problem. The proof that the fixed one is real is the mutation check you did: remove the `throw` and the fixed test fails while the buggy one stays green. Keep the analyzer as an error: the compiler message is `error xUnit2021: Assert.ThrowsAsync is async. The resulting task should be awaited`, and it exists to prevent this exact situation.

**Why the alternatives fail:**
- Making it a warning means a tired author or a mass "treat warnings" cleanup eventually lets a no-op test through; the cost of the rule is one `await`.
- Replacing it with `try { ... } catch (KeyNotFoundException) { }` has the same flaw in the other direction: if nothing throws, the test passes silently. Use the assertion that fails when nothing is thrown.

**Trade-offs:** Strict analyzers add a little friction to every test author. In exchange, a whole class of never-failing tests cannot exist.

**Common mistakes:**
- Using `Assert.Throws` (synchronous) on a method that returns a `Task`; the exception is inside the task, so the assertion does not see it (analyzer xUnit2014 catches this).
- Trusting a green run of a brand-new test without ever watching it fail once ("see it red first").
- Asserting only the exception type when the message or error code is part of the contract.

**Follow-up twist:** The test is `async void` instead of `async Task`. There is no `Task` for a runner to await, so in general failures after the first `await` can be lost or crash the run. From documentation: xUnit v2 (used here) still copes through a special synchronization context, but its analyzer flags it (xUnit1048) as deprecated, and xUnit v3 no longer supports `async void` tests. Always return `Task`.

</details>

---

### Scenario 8.3: Which log lines survive?

**Level:** Beginner
**Concepts:** log levels, category prefixes, `Logging:LogLevel` configuration
**Time to attempt:** 5-10 min

**Situation**
Your bookstore API runs in Production with this `appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Shop": "Debug",
      "Shop.Payments": "Information",
      "Microsoft.EntityFrameworkCore.Database.Command": "Information"
    }
  }
}
```

A small diagnostic emits four messages (Trace, Debug, Information, Warning) from each of four loggers whose category names are `Shop.Orders.OrderService`, `Shop.Payments.Gateway`, `Microsoft.EntityFrameworkCore.Database.Command` and `Microsoft.Hosting.Lifetime`. That is 16 messages. Your manager asks how many lines will appear on the console, and whether "Information" for the EF command category is wise in production.

**Your task**
1. For each category, state which levels are written, and the total number of lines out of 16.
2. Explain the rule that picks the filter when several entries could match one category.
3. Decide: keep `Microsoft.EntityFrameworkCore.Database.Command` at `Information` in production, or raise it to `Warning`? Justify with a cost and a benefit.

<details>
<summary>Hints (try first without opening)</summary>

- A category matches a filter if the filter name is a prefix of it. Which prefix is longest?
- A level means "this level and everything more severe".
- EF logs every SQL command at `Information` in that category. How many commands does a busy API run per second?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The logging system picks the filter with the longest matching category prefix, then writes messages at that level or higher (Trace < Debug < Information < Warning < Error < Critical).
- `Shop.Orders.OrderService`: matches `Shop` (Debug) so Debug, Information, Warning are written: 3 lines.
- `Shop.Payments.Gateway`: both `Shop` and `Shop.Payments` match; the longer wins (Information): 2 lines.
- `Microsoft.EntityFrameworkCore.Database.Command`: exact match (Information): 2 lines.
- `Microsoft.Hosting.Lifetime`: only `Default` (Warning): 1 line.

**Answer:** 3 + 2 + 2 + 1 = **8 lines out of 16**. Real output:

```
dbug: Shop.Orders.OrderService[0] Debug message
info: Shop.Orders.OrderService[0] Information message
warn: Shop.Orders.OrderService[0] Warning message
info: Shop.Payments.Gateway[0] Information message
warn: Shop.Payments.Gateway[0] Warning message
info: Microsoft.EntityFrameworkCore.Database.Command[0] Information message
warn: Microsoft.EntityFrameworkCore.Database.Command[0] Warning message
warn: Microsoft.Hosting.Lifetime[0] Warning message
```

On the decision: raise the EF command category to `Warning` in production by default. At 300 requests per second with an average of 3 SQL commands per request, `Information` writes about 300 x 3 = 900 lines per second (approximately 78 million per day), most of them containing full SQL text, which costs I/O, storage money and makes real problems harder to find. Keep it at `Information` only in Development, or switch it on temporarily for one environment while you investigate (see scenario 8.12). Because the configuration is read from a file or environment variable, you can do that without a redeploy of code.

**Why the alternatives fail:**
- Setting only `Default` to `Debug` to "see more" would turn on framework chatter from every `Microsoft.*` category, producing far more noise than the one category you wanted.
- Assuming the first matching entry in the file wins is wrong; order in the file does not matter, specificity does.

**Trade-offs:** Verbose logs make diagnosis faster but cost storage and can leak data (SQL parameters appear only if sensitive data logging is on, which must stay off in production).

**Common mistakes:**
- Thinking `Information` means "only Information"; it means Information and above.
- Writing the section as `Logging:Default` instead of `Logging:LogLevel:Default`.
- Setting levels both in code and in configuration and not knowing how they combine (from documentation): all rules are merged, the most specific category still wins, an equally specific rule added later in code wins the tie, and `SetMinimumLevel` is only a fallback that any matching rule overrides.

**Follow-up twist:** You add `"Console": { "LogLevel": { "Default": "Error" } }` under `Logging`. What happens? The provider-specific section overrides the general one for the console provider, so the console would only show Error and above, while another provider (a file or log shipper) would still follow the general rules.

</details>

---

### Scenario 8.4: Flaky integration tests on a shared database

**Level:** Intermediate
**Concepts:** `WebApplicationFactory`, `IClassFixture`, test isolation, real PostgreSQL, parallel test classes
**Time to attempt:** 10-20 min

**Situation**
Your team has two integration test classes for `POST /books` and `GET /books`. Each uses its own `WebApplicationFactory<Program>`, but the factory points at one fixed database named `shop_shared` on a local PostgreSQL. xUnit runs different test classes in parallel by default. On your laptop the suite passes sometimes; on CI it fails with different tests each run. Last night's CI log showed `23505: duplicate key value violates unique constraint "pg_class_relname_nsp_index"` during setup. This morning a rerun failed with `The collection contained 2 items` in a test that posts one book and expects exactly one. Test code (trimmed):

```csharp
public class BookListTests(SharedDbFactory f) : IClassFixture<SharedDbFactory>
{
    [Fact] public async Task Created_book_is_listed_exactly_once()
    {
        var c = f.CreateClient();
        (await c.PostAsJsonAsync("/books", new Book { Isbn = "111", Title = "A", Stock = 1 }))
            .EnsureSuccessStatusCode();
        var list = await c.GetFromJsonAsync<List<Book>>("/books");
        Assert.Single(list!);
    }
}
// BookStockTests is the same shape: posts Isbn "222", asserts list.Single().Stock == 5.
// SharedDbFactory: UseSetting("ConnectionStrings:Default", ".../shop_shared"), then EnsureCreated().
```

**Your task**
1. Explain the three separate causes of the failures (setup, data, parallelism).
2. Design a fixture that makes each test class independent, including cleanup.
3. Decide: one database per test class, per test, or one shared database cleaned between tests? Justify with cost and risk.

<details>
<summary>Hints (try first without opening)</summary>

- The first error is thrown while two classes create the schema at the same moment.
- The second error needs data left by someone else. Who? Think of previous runs too.
- A database created from a template or with `EnsureCreated` takes noticeable time; how often can you afford it?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:**
1. Setup race: two factories call `EnsureCreated` on the same new database at the same time; PostgreSQL's catalog rejects the second concurrent `CREATE TABLE` (`pg_class_relname_nsp_index`).
2. Leftover data: the database persists between runs and between classes, so `"111"` from yesterday or from another class is still there; `Assert.Single` sees 2 items, and a second POST of the same ISBN violates the unique index and returns 500.
3. Parallel classes mutate the same tables, so even on a clean database the "exactly one" assertion depends on timing.

**Answer:** Give every factory (so every test class, via `IClassFixture`) its own uniquely named database, create it before the tests, drop it afterwards.

```
before                               after
  class A ----\                        class A --> shop_test_a1b2c3 (own data)
  class B -----+--> shop_shared        class B --> shop_test_d4e5f6 (own data)
  class C ----/    (races, leftovers)  class C --> shop_test_789abc (own data)
```

```csharp
public class ShopFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public string DbName { get; } = "shop_test_" + Guid.NewGuid().ToString("N")[..12];

    protected override void ConfigureWebHost(IWebHostBuilder b)
        => b.UseSetting("ConnectionStrings:Default", Pg.For(DbName));

    public async Task InitializeAsync()
    {
        await Pg.ExecAsync($"CREATE DATABASE {DbName}");      // connects to the 'postgres' database
        using var scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ShopDb>().Database.EnsureCreatedAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await base.DisposeAsync();
        NpgsqlConnection.ClearAllPools();                     // otherwise DROP is blocked by pooled connections
        await Pg.ExecAsync($"DROP DATABASE IF EXISTS {DbName} WITH (FORCE)");
    }
}
```

Observed results: with the shared database, the first run failed in setup (the catalog race) and, after one run left data behind, the next run showed `HttpRequestException ... 500 (Internal Server Error)` plus `Assert.Single() Failure: The collection contained 2 items`. With `ShopFactory` the same two classes passed three runs in a row (about 0.8 s each, measured on a dev laptop, approximate), and afterwards no `shop_test_*` database was left.

In a class where tests depend on each other's data, also give each test its own unique values (`Isbn = Guid.NewGuid().ToString()`).

**Why the alternatives fail:**
- Disabling parallelism (`[assembly: CollectionBehavior(DisableTestParallelization = true)]`) hides the race but not the leftover data, and makes the suite slower for good.
- One shared database cleaned before each test works only if cleanup is perfect and tests are serial; any forgotten table makes failures reappear.
- A database per test is the safest, but `CREATE DATABASE` plus schema creation costs on the order of hundreds of milliseconds, which multiplies by the number of tests.

**Trade-offs:** A database per class costs one create and one drop per class (about a second) and needs a PostgreSQL server that tests are allowed to create databases on. In exchange you get independence and parallel speed. Tests inside one class still share data, so keep them additive and use unique values.

**Common mistakes:**
- Forgetting `NpgsqlConnection.ClearAllPools()` so `DROP DATABASE` waits or fails on live connections.
- Hard-coding a connection string in the fixture instead of overriding configuration, so tests hit the developer's real database.
- Calling `EnsureCreated` while production uses migrations; fine for tests, but then migrations themselves are untested (see 8.11).

**Follow-up twist:** CI has 300 integration tests and per-class databases take 2 minutes just to create. What do you do? Create one template database with the schema once, then `CREATE DATABASE x TEMPLATE shop_template` per class (a file-level copy, typically much faster than running DDL), or reset data with a tool such as Respawn between tests.

</details>

---

### Scenario 8.5: The database blip that restarted every instance

**Level:** Intermediate
**Concepts:** health checks, liveness vs readiness, tags and predicates, probe failure effects
**Time to attempt:** 10-20 min

**Situation**
Your ticketing API runs as 6 instances behind an orchestrator that uses two HTTP probes: a liveness probe (a failure restarts the instance) and a readiness probe (a failure takes the instance out of the load balancer without restarting it). Both probes currently call one endpoint, `GET /health`, which runs `AddDbContextCheck<TicketDb>()`. Last Tuesday PostgreSQL failed over for 40 seconds. With liveness checks every 10 s and a failure threshold of 3, all six instances were restarted at about the 30 s mark. Each restart takes about 20 s to warm up, so no instance could serve before about 30 + 20 = 50 seconds, and instances whose restart overlapped the still-failing database took longer: an outage of about a minute instead of the 40 s of the database event, and the restarted instances then opened connections all at once (each instance's pool allows up to 100, so up to 6 x 100 = 600) against a database that was still recovering.

**Your task**
1. Explain why restarting was the wrong reaction to a database outage.
2. Design the health endpoints: which checks, which paths, which probe calls which.
3. Decide: should readiness include the database check? What about a third-party payment API that is slow today? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Ask of each check: "will restarting this process fix it?"
- What does failing readiness do to the traffic of an instance, and what do callers see?
- A flaky optional dependency in readiness can remove every instance at once.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Liveness answers "is this process stuck so badly that only a restart helps?" (deadlock, thread starvation). A database outage is not fixed by restarting the API; it only adds a restart delay and a connection storm. Readiness answers "can this instance serve requests right now?", and a database that is down means it cannot.

**Answer:**

```
Probe        Path             Checks                 On failure
liveness     /health/live     none (process answers) restart instance
readiness    /health/ready    tag "ready": database  remove from load balancer, keep running
```

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ShopDb>("db", tags: ["ready"]);

app.MapHealthChecks("/health/live",  new HealthCheckOptions { Predicate = _ => false });
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
```

Verified with an integration test that points the app at a closed port (`Timeout=2`):

```
GET /health/live   -> 200 "Healthy"
GET /health/ready  -> 503 "Unhealthy"
```

and with a running database both return 200. On the 40 s failover, the instances would have stopped receiving traffic, kept their pools and caches, and rejoined the moment the database answered, with no restart and no connection storm.

Decisions: put the database in readiness, because without it every request fails and a clean 503 from the load balancer is better than a 500 from each instance. Do not put the third-party payment API in readiness: if it is slow, only the payment endpoints suffer, and removing all instances would turn a partial degradation into a total outage. Report it as a separate, non-critical check (for example a dashboard-only endpoint) or handle it in the code path with a timeout and a circuit breaker.

**Why the alternatives fail:**
- Keeping one `/health` for both probes is what caused the incident.
- Making liveness check the database "to be safe" restarts healthy instances whenever the database misbehaves.
- Having no readiness check at all means traffic keeps flowing to an instance that cannot reach its database, and users get errors instead of a retry on another instance (when another instance can serve them).

**Trade-offs:** Readiness checks run often, so each one adds load; use a cheap query (`SELECT 1` via the check) and a short timeout so a probe that hangs does not itself become the outage. A readiness that flaps can cause instances to bounce in and out of rotation; tune thresholds (for example 3 consecutive failures).

**Common mistakes:**
- Probe timeout longer than the probe interval.
- Health endpoints behind authentication so the orchestrator receives 401 and treats the instance as dead.
- Returning 200 from a health endpoint that catches all exceptions and never reports unhealthy.

**Follow-up twist:** What if the database is down for the whole 6-instance fleet and readiness removes them all? The load balancer has no healthy target and returns an error for everything; that is the honest state of the system. Add a friendly maintenance response at the edge if that matters, and make sure the database failure is alerted, because readiness alone does not tell a person.

</details>

---

### Scenario 8.6: Who wins: file, environment variable or command line?

**Level:** Intermediate
**Concepts:** configuration providers, precedence, `ASPNETCORE_ENVIRONMENT`, `__` in environment variables, secrets
**Time to attempt:** 10-20 min

**Situation**
Your invoicing API ships with these files next to the dll:

```
appsettings.json              { "Greeting": "from appsettings.json",
                                "ConnectionStrings": { "Default": "Host=json-file" },
                                "Logging": { "LogLevel": { "Default": "Warning" } } }
appsettings.Production.json   { "Greeting": "from appsettings.Production.json" }
appsettings.Development.json  { "Greeting": "from appsettings.Development.json" }
```

An app prints `Environment`, `Greeting`, `ConnectionStrings:Default` and `Logging:LogLevel:Default`. Three operators launch it:

- **Launch A:** `ASPNETCORE_ENVIRONMENT=Staging` and `Logging_LogLevel_Default=Debug`, no arguments.
- **Launch B:** `ASPNETCORE_ENVIRONMENT=Production` and `ConnectionStrings__Default="Host=env-var"`, no arguments.
- **Launch C:** default environment (nothing set), `ConnectionStrings__Default="Host=env-var"` and the arguments `--ConnectionStrings:Default="Host=cmdline" --Greeting=cli`.

Separately, a developer asks to put the production connection string, including the password, into `appsettings.Production.json` "because that is what the Production file is for".

**Your task**
1. Predict the four printed values for each launch.
2. Give the full precedence order (lowest to highest) and say what the single underscore in launch A does.
3. Decide: where should the production connection string live, and what should the checked-in files contain? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Later configuration sources override earlier ones for the same key.
- Which name is the Staging file? Does it exist?
- In an environment variable, what stands in for the `:` of a configuration key?
- What is the environment when nothing is set?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The default host builder adds, in this order: `appsettings.json`, `appsettings.{Environment}.json`, user secrets (Development environment only), environment variables, command-line arguments. Later wins.

```
lowest   appsettings.json
         appsettings.{Environment}.json
         user secrets            (only when the environment is Development)
         environment variables   (use __ for the : separator)
highest  command-line arguments
```

- A: environment `Staging`; there is no `appsettings.Staging.json`, so Greeting stays `from appsettings.json`. `Logging_LogLevel_Default` has single underscores, which are not translated into `:`, so it becomes an unrelated key and the real `Logging:LogLevel:Default` stays `Warning`.
- B: `Production` file overrides Greeting; the environment variable overrides the connection string.
- C: with nothing set, the environment is `Production` (the default), so the Production file applies; the command line beats the environment variable.

**Answer:** Observed output (real runs):

```
A: env=Staging     Greeting=from appsettings.json             Conn=Host=json-file  Default log level=Warning
B: env=Production  Greeting=from appsettings.Production.json  Conn=Host=env-var    Default log level=Warning
C: env=Production  Greeting=cli                               Conn=Host=cmdline    Default log level=Warning
```

(When the same launch uses `Logging__LogLevel__Default=Debug` with double underscores, the log level does become `Debug`; verified.)

Where the secret lives: not in any file that is committed or baked into an image. Use user secrets for local development, and environment variables or a secret store injected by the platform in other environments. The checked-in `appsettings.json` should hold safe defaults and placeholders (for example host `localhost`, no password), and `appsettings.Production.json` only non-secret differences such as log levels. Pair it with a startup check that fails fast, for example `builder.Configuration.GetConnectionString("Default") ?? throw new InvalidOperationException(...)`, so a missing secret stops the deployment instead of failing later.

**Why the alternatives fail:**
- Putting the password in `appsettings.Production.json`: it lands in source control history forever, in the image layers, and in every developer's checkout.
- Relying on the environment name to decide secrets (`if (env.IsProduction()) ...` with hard-coded values) mixes code and configuration and makes staging unrepresentative.
- Using single underscores for nested keys silently sets nothing, which is why launch A "ignores" the operator.

**Trade-offs:** Many layers give flexibility, but "which value is active?" becomes a debugging question. Print the effective environment name at startup and consider a debug-only endpoint or log line that shows which provider supplied which key (never the secret values).

**Common mistakes:**
- Assuming `DOTNET_ENVIRONMENT` and `ASPNETCORE_ENVIRONMENT` are interchangeable: when both are set and they differ, I observed the app using the `DOTNET_` value (Production overrode Staging in a test run).
- Misspelling the environment-specific file name; on case-sensitive file systems (typical for Linux containers) `appsettings.production.json` would not match `Production` (from documentation, not run here because the test machine is Windows).
- Expecting user secrets to work in Production; they are loaded only in Development.

**Follow-up twist:** You must change the log level of one category on a running production instance without redeploying. What is the cheapest safe approach? Put the log level in configuration that supports reload (files and some providers reload on change by default), or use the platform's configuration/secret mechanism and restart one instance with the new environment variable; do not edit code.

</details>

---

### Scenario 8.7: Logs you cannot search

**Level:** Advanced
**Concepts:** structured logging, message templates, scopes, correlation id, `[LoggerMessage]`, JSON console formatter
**Time to attempt:** 10-20 min

**Situation**
Your bookstore checkout logs look like this, and on-call has to find all failures for one customer order among 4 million lines per day:

```csharp
_log.LogInformation($"Order {order.Id} for user {user.Email} failed after {retries} retries: {ex.Message}");
```

The log platform indexes JSON fields only. A search for `OrderId = 4711` returns nothing, because the id is baked into one text string. Two instances write interleaved lines, so reading the neighbours of one line does not give you the story of one request. A security review also notes that e-mail addresses are written in free text across 40 call sites, and that string interpolation allocates a string on every call, even when Information is disabled.

**Your task**
1. List what is wrong with the interpolated call (searchability, correlation, cost, privacy).
2. Rewrite the logging so a search by `OrderId` works, every line of one request carries the same correlation id, and the hot path avoids needless allocation.
3. Decide: is it acceptable to keep the e-mail as a log property? What do you log instead? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A message template has named holes; the logger keeps the values as separate properties.
- Scopes add properties to every line written inside them.
- The `[LoggerMessage]` source generator creates a strongly typed method that checks the level before doing work.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** An interpolated string is formatted before the logger sees it, so the logger receives only text: no `OrderId` property, no template to group identical events, a string allocated even if the level is off, and the exception is flattened to `ex.Message` (the stack trace is lost). Per-request context is missing because nothing attaches it to the lines.

**Answer:** Use a template with named properties, pass the exception as the exception argument, open a scope per request, and generate the hot-path methods.

```csharp
public static partial class Log
{
    [LoggerMessage(EventId = 2001, Level = LogLevel.Warning,
        Message = "Payment failed with {Reason} after {Retries} retries")]
    public static partial void PaymentFailed(ILogger logger, string reason, int retries, Exception ex);
}

// inside the request handling (a middleware can do this once per request)
using (log.BeginScope(new Dictionary<string, object>
       { ["CorrelationId"] = correlationId, ["OrderId"] = orderId }))
{
    Log.PaymentFailed(log, "card_declined", 3, ex);
}
```

Real output of the old line and the new line with `AddJsonConsole(o => o.IncludeScopes = true)`:

```
{"EventId":0,"LogLevel":"Information","Category":"Shop.Orders.PlaceOrder",
 "Message":"Order 4711 for user ada@example.com failed after 3 retries",
 "State":{"{OriginalFormat}":"Order 4711 for user ada@example.com failed after 3 retries"},"Scopes":[]}

{"EventId":2001,"LogLevel":"Warning","Category":"Shop.Orders.PlaceOrder",
 "Message":"Payment failed with card_declined after 3 retries",
 "Exception":"System.InvalidOperationException: gateway said no",
 "State":{"Reason":"card_declined","Retries":3,
          "{OriginalFormat}":"Payment failed with {Reason} after {Retries} retries"},
 "Scopes":[{"Message":"System.Collections.Generic.Dictionary`2[System.String,System.Object]",
            "CorrelationId":"c-9f2a","OrderId":4711}]}
```

The first line has an empty `Scopes` and no fields; the second has `Reason`, `Retries`, `CorrelationId` and `OrderId` as fields, a stable `{OriginalFormat}` to group by, and the exception as a separate field. The generated method checks `IsEnabled` first, so a disabled level costs almost nothing.

```
request --> middleware: BeginScope{CorrelationId}
             |-- controller   --> log line (has CorrelationId)
             |-- service      --> log line (has CorrelationId, OrderId)
             `-- repository   --> log line (has CorrelationId)
search: CorrelationId = "c-9f2a"  --> the whole story of one request
```

On privacy: do not log the e-mail address. Log a stable internal `UserId` (a surrogate key), which lets support find the user in the database without spreading personal data into a retention-heavy log system. If you must log an identifier, hash it with a key and keep the retention short.

**Why the alternatives fail:**
- Keeping interpolation and adding more text to the string makes grep slightly better and everything else worse; no field search, no grouping.
- Enabling scopes in the logger but not in the formatter shows nothing: scope data is dropped unless the provider is configured with `IncludeScopes` (JSON console) or a structured sink.
- Logging whole request/response bodies "to have everything" multiplies volume and leaks data.

**Trade-offs:** Structured properties make the logs bigger per line and require a JSON-aware pipeline. Property names become a contract (renaming `OrderId` breaks saved searches and alerts), so pick them once.

**Common mistakes:**
- Using `{ex}` in the template or `ex.ToString()` as a property instead of passing `ex` as the exception argument.
- Reusing the same template with different property names, which fragments queries.
- High-cardinality values (random ids) in metric labels; fine as log properties, harmful as metric dimensions.

**Follow-up twist:** Logs from a background job triggered by the request must carry the same correlation id. How? Capture the id when you enqueue (store it in the job payload) and open the scope again inside the job; scopes do not flow through a queue. With `System.Diagnostics.Activity`, the trace id can be propagated automatically across supported boundaries.

</details>

---

### Scenario 8.8: Testing code that depends on the clock

**Level:** Advanced
**Concepts:** `TimeProvider`, `FakeTimeProvider`, boundary testing, refactoring away `DateTime.UtcNow`
**Time to attempt:** 10-20 min

**Situation**
Your ticketing service puts a seat on hold for 15 minutes. The first version read the clock directly:

```csharp
public class HoldService
{
    private readonly TimeSpan _ttl;
    public HoldService(TimeSpan ttl) => _ttl = ttl;
    public Hold Create(int seatId) => new(seatId, DateTimeOffset.UtcNow + _ttl);
    public bool IsExpired(Hold h) => DateTimeOffset.UtcNow > h.ExpiresAt;   // bug: "exactly at expiry" counts as active
}

// the test that "proves" expiry
[Fact] public async Task Hold_expires()
{
    var svc = new HoldService(TimeSpan.FromMilliseconds(50));
    var hold = svc.Create(7);
    await Task.Delay(60);
    Assert.True(svc.IsExpired(hold));
}
```

The test fails about once in 40 runs on the shared CI machine (a companion test, "still active after 40 ms", fails whenever the machine pauses for longer than that). Nobody dares test the real 15-minute value, and an off-by-one bug at exactly 15:00 was found by a customer last month: the service treated "exactly at the expiry instant" as still active.

**Your task**
1. Explain why this test is both flaky and incapable of testing the real rule.
2. Refactor `HoldService` and write a deterministic test that covers "one tick before expiry" and "exactly at expiry".
3. Decide: inject `TimeProvider`, inject your own `IClock` interface, or keep a `Func<DateTime>`? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- The built-in abstraction lives in `System` since .NET 8.
- A fake clock only moves when your test says so.
- `Advance(TimeSpan.FromTicks(1))` is a legal move.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The test depends on real elapsed time: sleeping makes it slow and sensitive to scheduler delays, and because the ttl had to be shortened to 50 ms the production constant (15 minutes) and the boundary are never exercised. Anything that reads `UtcNow` directly cannot be controlled.

**Answer:** Inject `TimeProvider` and use the fake from `Microsoft.Extensions.TimeProvider.Testing`.

```csharp
public record Hold(int BookId, DateTimeOffset ExpiresAt);

public class HoldService(TimeProvider clock)
{
    public static readonly TimeSpan Ttl = TimeSpan.FromMinutes(15);
    public Hold Create(int bookId) => new(bookId, clock.GetUtcNow() + Ttl);
    public bool IsExpired(Hold hold) => clock.GetUtcNow() >= hold.ExpiresAt;
}

// registration
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<HoldService>();

[Fact]
public void Hold_is_active_just_before_ttl_and_expired_at_ttl()
{
    var clock = new FakeTimeProvider(new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero));
    var svc = new HoldService(clock);
    var hold = svc.Create(7);

    clock.Advance(TimeSpan.FromMinutes(15) - TimeSpan.FromTicks(1));
    Assert.False(svc.IsExpired(hold));

    clock.Advance(TimeSpan.FromTicks(1));
    Assert.True(svc.IsExpired(hold));
    Assert.Equal(new DateTimeOffset(2026, 3, 1, 10, 15, 0, TimeSpan.Zero), hold.ExpiresAt);
}
```

Verified: the test passes in about 0.1 s and does not sleep. It pins the exact boundary (`>=`), which is the behaviour the customer bug was about. The same fake clock also drives timers and `Task.Delay` created through `TimeProvider`, so periodic cleanup of expired holds can be tested without waiting.

**Why the alternatives fail:**
- A custom `IClock` works, but then every library you use that already accepts `TimeProvider` (timers, `Task.Delay(TimeSpan, TimeProvider)`, `CancellationTokenSource` with a provider) needs an adapter; the framework type is the common denominator and the fake is maintained for you.
- `Func<DateTime>` is hard to read in constructors, loses `DateTimeOffset`, and cannot control timers.
- Making the ttl configurable and testing with 50 ms keeps the flakiness and still never tests the production rule.

**Trade-offs:** One more constructor parameter in every class that reads the time. In return, tests become instant and deterministic. Keep `TimeProvider.System` registered so production behaviour is unchanged.

**Common mistakes:**
- Leaving a stray `DateTime.UtcNow` in one method (for example a database default) so only half of the logic is controllable.
- Using local time (`DateTime.Now`) for stored timestamps; store UTC and convert at the edge.
- Testing only the middle of the interval and never the equality boundary.

**Follow-up twist:** The database sets `CreatedAt` with `DEFAULT now()`, and a test compares it with the fake clock. Does it match? No: the database uses its own clock. Either set the timestamp from `TimeProvider` in code or assert only on relative ordering and never on equality with the fake time.

</details>

---

### Scenario 8.9: Green tests, red production

**Level:** Advanced
**Concepts:** EF Core InMemory provider limits, unique indexes, real PostgreSQL integration tests, test strategy
**Time to attempt:** 10-20 min

**Situation**
Your bookstore has 200 service-level tests that run against the EF Core InMemory provider because it is fast (about 2 minutes total). Last Friday a release went out with a "create book" endpoint that did not check for duplicate ISBNs, relying on the unique index `IX_Books_Isbn`. Importing 3,000 books in production produced hundreds of HTTP 500 responses with `23505: duplicate key value violates unique constraint "IX_Books_Isbn"`. The test for duplicate ISBNs existed and was green. Your lead asks whether to "just also add more tests" or to change the test strategy. A proposal on the table is SQLite in-memory as a middle ground.

**Your task**
1. Show why the test was green. Reproduce the difference between the two providers.
2. Decide the test strategy: InMemory, SQLite, or a real PostgreSQL, for which kinds of tests? Justify with costs.
3. Fix the endpoint so duplicates become a 409 response, and say where this behaviour is tested.

<details>
<summary>Hints (try first without opening)</summary>

- The InMemory provider is not a relational database. Which relational feature does your test depend on?
- Which database features does PostgreSQL have that SQLite does not (or implements differently)?
- A unique constraint violation has a specific SQL state code.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The InMemory provider stores objects in dictionaries; it does not enforce relational constraints such as unique indexes, foreign keys, nor does it translate queries to SQL, so behaviour depending on them is not tested. The "duplicate ISBN" test passed because InMemory accepted both rows.

**Answer:** Same two inserts, two providers (real results):

```csharp
db.Books.Add(new Book { Isbn = "978-1", Title = "A" });
db.Books.Add(new Book { Isbn = "978-1", Title = "B" });
await db.SaveChangesAsync();
```

```
InMemory:   no exception, CountAsync() == 2
PostgreSQL: DbUpdateException -> PostgresException SqlState 23505
            "duplicate key value violates unique constraint "IX_Books_Isbn""
```

Strategy, by test type:

```
unit tests (services, mocks)            no database, milliseconds   -> business rules
integration tests (WebApplicationFactory + real PostgreSQL, db per class)
                                        ~1 s per class              -> queries, constraints, transactions, migrations, HTTP
a few end-to-end smoke checks           deployed environment        -> wiring, config
```

Use a real PostgreSQL for anything that touches the database; keep pure business rules in mock-based unit tests. Do not use InMemory for repository behaviour at all (Microsoft's own documentation advises against it for testing relational code). SQLite is a better stand-in than InMemory (it enforces constraints) but differs from PostgreSQL in types, case sensitivity, concurrency, `ILike`, JSON and locking, so you still get false greens and false reds.

Endpoint fix: catch the constraint violation and map it to 409:

```csharp
try { db.Books.Add(b); await db.SaveChangesAsync(); return Results.Created($"/books/{b.Id}", b); }
catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
{
    return Results.Conflict(new ProblemDetails { Title = "Duplicate ISBN", Detail = $"A book with ISBN {b.Isbn} already exists." });
}
```

The test belongs in the integration suite: POST the same ISBN twice and assert `201` then `409`. Rely on the database constraint as the final guard rather than a "check then insert" query, which has a race between two concurrent requests.

**Why the alternatives fail:**
- "More tests on InMemory" cannot detect something the provider does not implement.
- "SQLite everywhere" reduces but does not remove the gap, and adds a second dialect to maintain.
- Checking `AnyAsync(isbn)` before inserting returns 409 most of the time but still produces 500 under two concurrent imports of the same ISBN.

**Trade-offs:** A real database makes the suite slower (database per class costs about a second each; the full integration suite of 50 classes costs under a minute of overhead if run in parallel, an estimate) and requires PostgreSQL on every developer machine and CI agent (a container is the usual answer). The gain is that the tests exercise the same engine as production.

**Common mistakes:**
- Treating a fast test suite as a good test suite.
- Catching `DbUpdateException` broadly and returning 409 for every failure (foreign key and timeout errors are different problems).
- Using the production database for integration tests "just once".

**Follow-up twist:** Two concurrent imports with the same ISBN both pass an `AnyAsync` check. Which one gets the 409? Whichever commits second: the unique index makes PostgreSQL reject it, and your catch maps it. That is why the constraint, not the pre-check, carries the rule.

</details>

---

### Scenario 8.10: Timeouts after two minutes of uptime

**Level:** Expert
**Concepts:** Npgsql connection pooling, `Max Pool Size`, disposal, `pg_stat_activity`, incident diagnosis
**Time to attempt:** 20-40 min

**Situation**
You are on call for a bookstore API after a deploy. For about two minutes everything works; then every endpoint, including ones that were not changed, returns HTTP 500 and the logs fill with:

```
Npgsql.NpgsqlException (0x80004005): The connection pool has been exhausted, either raise
'Max Pool Size' (currently 100) or 'Timeout' (currently 15 seconds) in your connection string.
```

The dashboard shows CPU at 6 percent, database CPU at 4 percent, and request rate normal. A restart fixes it for about two minutes. The deploy added a "stock count" widget, called by four browser dashboards polling every 5 seconds. Its endpoint:

```csharp
app.MapGet("/leaky", async (IConfiguration cfg) =>
{
    var conn = new Npgsql.NpgsqlConnection(cfg.GetConnectionString("Default"));
    await conn.OpenAsync();
    var cmd = new Npgsql.NpgsqlCommand("select count(*) from \"Books\"", conn);
    return Results.Ok(await cmd.ExecuteScalarAsync());
});
```

**Your task**
1. Compute the time to failure from the numbers above and explain why unrelated endpoints fail.
2. List the evidence you collect (from the database and from the app) to confirm the cause before changing code.
3. Fix the code. Decide: raise `Max Pool Size`, add a request timeout, or fix the disposal? Justify, and say what you would add so it cannot return.

<details>
<summary>Hints (try first without opening)</summary>

- Four dashboards, one request each 5 s. How many connections per second are taken?
- The pool is shared by the whole process, not by an endpoint.
- Ask PostgreSQL who is connected and what state they are in. A connection that is `idle` for minutes belongs to nobody.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The code never disposes the connection (and the command), so a connection is never returned to the pool. The pool keeps it checked out; the pool does not know the caller has forgotten it.

Arithmetic: 4 dashboards / 5 s = 0.8 requests per second, each leaking one connection. The pool holds 100 connections, so it is empty after 100 / 0.8 = 125 seconds, about two minutes after start, matching the symptom. After that, every request from any endpoint waits for the 15 second pool timeout and fails; CPU stays low because nothing is computing, everything is waiting.

**Answer:** The pool drains after about 125 seconds because each poll leaks one connection; the fix is to dispose the connection and command, and the proof is the evidence below.

Evidence to collect before changing code:
1. PostgreSQL: who holds the connections and in what state:

```sql
select application_name, state, count(*)
from pg_stat_activity
where datname = 'shop_pool'
group by 1, 2;
```

2. Application: the exception message above and the pool size; Npgsql metrics (`db.client.connection.*`, from documentation) for pool usage.
3. Correlate: leaks begin only after the deploy that added the widget; per-endpoint request counts show the new endpoint at 0.8 requests per second.

I reproduced it with `Maximum Pool Size=3;Timeout=2;Application Name=shop-api`:

```
leaky 1: 200 0.37s   leaky 2: 200 0.08s   leaky 3: 200 0.08s
leaky 4: 500 2.04s   leaky 5: 500 2.01s          <- waits Timeout (2 s) then fails

 application_name | state | count
 shop-api         | idle  | 3                    <- three connections nobody will ever use
```

The first three calls succeed and the fourth fails after the 2 second timeout, exactly the pool size, with three `idle` server sessions that never close.

Fix: dispose both objects (the pool then reuses the connection):

```csharp
app.MapGet("/not-leaky", async (IConfiguration cfg) =>
{
    await using var conn = new Npgsql.NpgsqlConnection(cfg.GetConnectionString("Default"));
    await conn.OpenAsync();
    await using var cmd = new Npgsql.NpgsqlCommand("select count(*) from \"Books\"", conn);
    return Results.Ok(await cmd.ExecuteScalarAsync());
});
```

Same pool of 3: six requests returned `200 200 200 200 200 200`, and `pg_stat_activity` showed 1 idle session (the one pooled connection).

```
Request -> Open() ------> take from pool [ c1 c2 c3 ... c100 ]
                |                  ^
                |  Dispose/Close   | returned
                v                  |
            run query -------------+        (no Dispose => never returned => pool drains)
```

Prevention: prefer the `DbContext` registered with `AddDbContext` (the container disposes it at the end of the request), never `new` connections in handlers; add an integration test that calls the endpoint more times than a small pool allows (for example 20 calls with `Maximum Pool Size=3`) and expects all 200s; alert on pool wait time and on the count of `idle` sessions per application.

**Why the alternatives fail:**
- Raising `Max Pool Size` to 500 only delays the failure (500 / 0.8 = 625 s, about 10 minutes) and PostgreSQL's `max_connections` (default 100) would refuse connections first.
- A longer pool `Timeout` makes users wait longer before the same failure.
- Restarting on a schedule hides the leak and drops in-flight requests.
- Relying on garbage collection to close the leaked connections is unpredictable; in my test the three leaked sessions were still idle seconds later.

**Trade-offs:** The fix costs nothing at runtime; the test adds a few seconds. Lowering the pool size in the test environment (to 3 to 5) makes leaks visible in seconds instead of minutes.

**Common mistakes:**
- Early `return` or exception paths that skip `Close()` in code written without `using`.
- Holding a connection open while calling a slow external API (not a leak, but the same symptom under load).
- Sizing the pool per instance without multiplying by instance count against `max_connections`.

**Follow-up twist:** After the fix, pool timeouts still appear under load but `pg_stat_activity` shows many `idle in transaction` sessions. What changed? Transactions are being held open across slow work or forgotten; connections are returned to the pool only after the transaction ends, so shorten or remove the transaction scope and set `idle_in_transaction_session_timeout` as a safety net.

</details>

---

### Scenario 8.11: Crash loop during rollout

**Level:** Expert
**Concepts:** migrations in deployment, idempotent scripts, probes and start-up time, containers and configuration
**Time to attempt:** 20-40 min

**Situation**
Your clinic booking API has 3 instances. The team applies migrations at start-up with `db.Database.Migrate()` in `Program.cs`. Yesterday a release added an index to the `Appointments` table with 20 million rows; creating it takes about 90 seconds. During the rollout the orchestrator's liveness probe starts checking 30 seconds after the container starts and allows 3 failures at 10 second intervals, so it kills the container at about 60 seconds. The migration was cut off, restarted, cut off again, and the pods entered a crash loop while the old version kept serving. In the post-mortem, someone asks whether the three instances could have corrupted the database by running the same migration at once, and a developer proposes raising the probe's initial delay to 3 minutes.

You also need to containerise the app. It will receive its connection string from the platform at runtime.

**Your task**
1. Explain the crash loop and answer the "three instances at once" question.
2. Design the deployment sequence for schema changes (who runs migrations, when, with which credentials).
3. Decide: raise the probe delay, keep `Migrate()` at start-up, or run migrations as a separate step? Justify, including what happens on rollback.

<details>
<summary>Hints (try first without opening)</summary>

- Add up the probe timeline: 30 s delay + 3 failures x 10 s.
- EF Core takes a lock around `Migrate()` on supported providers. What does the second instance do meanwhile?
- Which database privileges does a web API need at runtime? Which does a schema change need?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The container is "alive" only after `Migrate()` finishes and the web server starts answering. Timeline: probe starts at 30 s, fails at 30, 40 and 50 s, container killed at about 60 s, but the migration needs 90 s. It can never finish, so the loop repeats. A killed migration is rolled back by PostgreSQL if the DDL ran in a transaction (index creation with `CREATE INDEX` runs in the migration transaction by default), so the data is not corrupted, only the time is wasted. Raising the delay to 3 minutes "works" for this migration and breaks again with a 4-minute one.

On concurrency, I ran `MigrateAsync()` from three parallel tasks against a fresh PostgreSQL database three times with EF Core 10 and Npgsql 10; all succeeded and exactly one migration was recorded. EF Core takes a database lock around migration (on PostgreSQL the Npgsql provider locks the history table: its assembly contains `LOCK TABLE ... IN ACCESS EXCLUSIVE MODE`, checked in this review; it is not an advisory lock), so the second and third wait and then find nothing to do. Waiting instances are also not answering probes, so concurrency makes the crash loop worse, not data worse.

**Answer:** Run schema changes as their own step before the new version starts receiving traffic.

```
build --> test (real PostgreSQL) --> image
                                      |
                  migration step (one run, privileged account)
                  idempotent SQL script or migration bundle
                                      |
                       success? --no--> stop, old version keeps running
                                      | yes
                  rolling update: new instances start fast,
                  readiness passes, old instances drain
```

Generate an idempotent script (verified, real beginning of output):

```
dotnet ef migrations script --idempotent --project Shop.Api
CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" ( ... );
START TRANSACTION;
DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261130173752_Initial') THEN
    CREATE TABLE "Books" ( ... );
    END IF;
END $EF$;
```

Running that script twice is safe because each step checks the history table. A migration bundle (`dotnet ef migrations bundle`) produces a self-contained executable for the same purpose (from documentation; not run here). The runtime account used by the API then needs only data access (select, insert, update, delete), not DDL.

Dockerfile (from documentation; Docker was not running here, so this was not built; the publish and run steps it wraps were run locally):

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish Shop.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "Shop.Api.dll"]
```

The image contains no secret; the connection string arrives as `ConnectionStrings__Default` at run time (scenario 8.6). Liveness uses `/health/live`, readiness `/health/ready` (scenario 8.5), with a start-up probe or generous initial delay only for slow start-up that is not migrations.

Rollback: schema changes must be backward compatible with the previous app version (expand and contract): add the index or column first, ship the code, remove the old thing in a later release. Then rolling back the application does not require reversing the migration, which is the dangerous part.

**Why the alternatives fail:**
- Raising the delay only moves the cliff.
- Keeping `Migrate()` at start-up couples app start time to the longest migration, gives the API account DDL rights, and makes every scale-out event or crash restart check for migrations.
- Disabling the liveness probe removes the safety net that restarts a deadlocked process.

**Trade-offs:** A separate migration step needs pipeline work and discipline (one more thing that can fail, and a defined owner). `CREATE INDEX CONCURRENTLY` avoids long locks on a busy table but cannot run inside a transaction and takes longer; use it for large production tables, as a raw SQL operation with the transaction suppressed.

**Common mistakes:**
- Baking secrets or `appsettings.Production.json` passwords into the image.
- Writing a migration that depends on application code that will change later.
- Testing only with `EnsureCreated`, so migrations are never executed before production (run them in the integration test setup at least once in CI).

**Follow-up twist:** The migration step succeeds but the new app version then fails its readiness checks. What state are you in? The database has the new schema and the old app is still serving; this is exactly why the schema change must stay compatible with the old version. Fix forward or roll back the app; do not roll the schema back under live traffic.

</details>

---

### Scenario 8.12: The endpoint that got slower with data

**Level:** Expert
**Concepts:** N+1 queries, EF command logging, `DbCommandInterceptor`, command-count regression test, projection
**Time to attempt:** 20-40 min

**Situation**
Your warehouse API's `GET /orders` returned in 60 ms at launch with 5 orders. Six months later, with 500 orders per page of results, the 95th percentile (p95) is 1.4 seconds, and CPU on the API stays low while the database shows many short queries. Support complains; no code changed in weeks. You turn on `Microsoft.EntityFrameworkCore.Database.Command` at `Information` on one instance and see a long repeating pattern of nearly identical statements, differing only in a parameter. The endpoint:

```csharp
app.MapGet("/orders", async (ShopDb db) =>
{
    var orders = await db.Orders.AsNoTracking().ToListAsync();
    var result = new List<object>();
    foreach (var o in orders)
    {
        var book = await db.Books.AsNoTracking().FirstAsync(b => b.Id == o.BookId);
        result.Add(new { o.Id, book.Title, o.Quantity });
    }
    return result;
});
```

You have 50 seeded orders in a test database and a working `WebApplicationFactory` fixture.

**Your task**
1. Diagnose the problem and estimate the query count for N orders; connect it to the symptom.
2. Fix the endpoint.
3. Write a regression test that fails if the number of SQL commands for this request grows with the number of rows. Decide: assert an exact count or an upper bound, and why.

<details>
<summary>Hints (try first without opening)</summary>

- Count the statements: one for the list, then how many?
- With p95 at 1.4 s for 500 rows, how long does each statement take on average?
- EF Core lets you register an interceptor on the `DbContext` options; `ConfigureDbContext` adds one without touching the production registration.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** This is the N+1 pattern: one query for the orders plus one query per order for its book, so 1 + N statements. For 500 orders that is 501 round trips; at roughly 2.8 ms each (1.4 s / 501, approximately, including connection pool and network time even on the same machine) that explains the latency without any CPU use. The cost grows linearly with data, which is why nothing changed in the code but the endpoint decayed.

```
orders table (N rows)               what the endpoint does
 SELECT * FROM Orders        -----> 1 query
 SELECT * FROM Books WHERE Id=@p -> N queries (one per order)
 total = N + 1 round trips        --> latency ~ N x (cost per round trip)
```

**Answer:** Let the database join and return only what you need, in one statement:

```csharp
app.MapGet("/orders-fixed", (ShopDb db) =>
    db.Orders.AsNoTracking()
      .Select(o => new { o.Id, o.Book.Title, o.Quantity })
      .ToListAsync());
```

The regression test counts commands with an interceptor and asserts an upper bound:

```csharp
public sealed class CommandCounter : DbCommandInterceptor
{
    private int _count;
    public int Count => _count;
    public void Reset() => Interlocked.Exchange(ref _count, 0);

    public override ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken ct = default)
    {
        Interlocked.Increment(ref _count);
        return base.ReaderExecutingAsync(command, eventData, result, ct);
    }
}

// in the test: seed 5 books and 50 orders, then
var client = factory.WithWebHostBuilder(b => b.ConfigureServices(s =>
    s.ConfigureDbContext<ShopDb>(o => o.AddInterceptors(counter)))).CreateClient();

counter.Reset();
var rows = await client.GetFromJsonAsync<List<object>>(url);
Assert.Equal(50, rows!.Count);
Assert.True(counter.Count <= 2, $"{url} ran {counter.Count} SQL commands, expected at most 2");
```

Real result against a real PostgreSQL with 50 orders:

```
Failed  Listing_orders_uses_at_most_two_queries(url: "/orders")
        /orders ran 51 SQL commands, expected at most 2
Passed  Listing_orders_uses_at_most_two_queries(url: "/orders-fixed")
```

51 = 1 + 50, exactly the formula. Assert an upper bound (at most 2), not exact equality: the exact number may legitimately change if EF's SQL generation changes or you add a harmless second query (for example a count), while a loop of queries is what you want to forbid. Seed enough rows (50, not 2) that a loop is clearly distinguishable from a constant.

**Why the alternatives fail:**
- Adding an index on `Books.Id` does nothing: it is already the primary key, and each query was fast; the problem is the number of round trips.
- `Include(o => o.Book)` also fixes it, but loads whole `Book` entities when only the title is needed; projection returns less data.
- Caching books in memory hides the symptom for hot data, adds invalidation problems, and leaves the pattern to reappear elsewhere.
- Performance tests at 5 rows never catch it; a test that depends on elapsed time is flaky, while a command count is deterministic.

**Trade-offs:** The interceptor test is cheap and precise but only guards the endpoints you wrote tests for. Lazy loading proxies or `foreach` with queries elsewhere will not be caught automatically; code review and slow-query logging in production (scenario 8.3) remain necessary.

**Common mistakes:**
- Enabling `EnableSensitiveDataLogging` to see parameters in production (leaks values).
- Measuring a single request in development with 5 rows and concluding "it is fast".
- Fixing it with `ToList()` early and filtering in memory, which loads whole tables.

**Follow-up twist:** The fixed query returns 100,000 rows in a month. Is the work done? No: a single statement that returns everything now stresses memory and the network. Add paging (`Skip`/`Take` or keyset), a maximum page size, and a test that asserts the page size is enforced.

</details>

---

**Topic 8 summary: patterns to remember**
- A loose mock returns defaults (null, empty, zero); a strict mock fails any call without a setup. Verify the side effect you care about, and watch each new test fail once.
- Every async assertion must be awaited; keep analyzer errors such as xUnit2021 on. A test that cannot fail is worse than no test.
- Log levels filter by the longest matching category prefix; the level means "this and more severe". Keep chatty framework categories (EF commands) off in production by default.
- Integration tests need isolation: one database per test class (unique name, created and dropped by the fixture), unique values per test, and a real PostgreSQL. The InMemory provider hides constraints and SQL translation.
- Liveness asks "should I restart this process?", readiness asks "should it receive traffic?". Dependencies belong in readiness only, and optional dependencies not at all.
- Configuration precedence is files, then environment-specific file, then secrets (Development), then environment variables (`__` for nesting), then command line. Secrets never go in committed files or images.
- Log with templates and named properties, put request context in scopes, pass exceptions as exceptions, and log identifiers rather than personal data.
- Inject `TimeProvider`; test boundaries with `FakeTimeProvider`. For production symptoms, count first (pool connections, SQL commands, probes) and compute the failure time from the numbers before changing code. Run migrations as their own step and keep them backward compatible.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Write an isolated `WebApplicationFactory` integration test against a real PostgreSQL | [ ] | [ ] |
| Design liveness and readiness endpoints and explain what each probe failure does | [ ] | [ ] |
| Predict final configuration values and log output from files, environment and command line | [ ] | [ ] |
| Diagnose pool exhaustion or an N+1 pattern from symptoms and write a test that guards it | [ ] | [ ] |


---
