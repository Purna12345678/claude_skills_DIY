# 06 — Modern ASP.NET Core: The Mentor's Guide (.NET 10 LTS → .NET 11)

> Written as a mentor talking to a mentee. Companion notes: [`01-why-dotnet-and-frameworks.md`](./01-why-dotnet-and-frameworks.md), [`02-problems-aspnetcore-solves.md`](./02-problems-aspnetcore-solves.md) with its [`02-mini-framework.cs`](./02-mini-framework.cs), [`03-feature-evolution-stage-by-stage.md`](./03-feature-evolution-stage-by-stage.md), [`04-csharp-modern-syntax.md`](./04-csharp-modern-syntax.md) and [`05-csharp-type-system-and-oop-guide.md`](./05-csharp-type-system-and-oop-guide.md).
> **Versions covered:** ASP.NET Core and EF Core **10 (LTS)** and **11 (STS)**. Both are supported until **2028-11-14**. .NET 8 and 9 went out of support on 2026-11-10, so don't start anything on them.
> **Recommended setup:** Minimal APIs + EF Core + built-in OpenAPI, validation and ProblemDetails. Samples target `net11.0`; what needs 11 is marked.
> Reference date: **2026-12-24**. The larger snippets, the exercise solutions and the mini project in this file were compiled and run with SDK 11.0.100. ⚠️ marks what was not.

---

## Introduction — how to use this guide

ASP.NET Core looks big because it ships everything: server, routing, DI, config, auth, caching. Underneath there are only a few ideas. Learn these four and the rest is vocabulary:

1. **A web app is a function from request to response.** `HttpContext` goes in, someone writes a response. Everything else is a layer around that function.
2. **The pipeline is an onion.** Middleware runs in the order you add it on the way in, and in reverse on the way out. Most "it doesn't work" bugs are order bugs.
3. **The container builds your objects.** You declare what you need in a constructor or a parameter; DI decides how to build it and *how long it lives*.
4. **Everything is per request, except what isn't.** Many requests run at the same time in one process. Knowing which objects are shared (singletons, statics, caches) and which aren't (scoped services, `DbContext`) prevents the nastiest bugs.

The guide is split into **importance tiers**:

| Tier | Meaning | When you need it |
|---|---|---|
| **Tier 1 – Must know** | Daily use | Day 1 of a .NET backend job |
| **Tier 2 – Important** | Used on every real project | Within your first months |
| **Tier 3 – Advanced** | Hosting, realtime, performance, deployment | When you own architecture/operations |
| **Tier 4 – Legacy & gotchas** | Old code you will meet; anti-patterns | When reading/maintaining older code |

After the tiers come the chapters that make the difference in the long run: a complete project ([§7](#7-complete-mini-project-walkthrough)), **production failure stories** ([§8](#8-when-it-breaks-in-production-failure-stories)), **code reviews** ([§9](#9-code-review-before-and-after)), **API design judgement** ([§10](#10-api-design-judgement)), **what to test and why** ([§11](#11-what-to-test-and-why)) and **practice** ([§13](#13-practice-predict-debug-design)).

**How I'd study this:** read Tier 1, build the mini project by typing it (not pasting), then read §8 *before* Tier 2: once you've seen what goes wrong, the features make sense as answers. Do the "predict" questions before looking at answers. Come back to Tier 3 when you need it.

Each feature follows the same template: **purpose/problem → syntax & example → how it works → pitfalls → mentor tips.**

> **Marker legend:** 🆕 = introduced in .NET 10 or .NET 11 (the version is given). Everything unmarked is long-standing. ⚠️ = state carefully / verify.

---

## Table of contents

1. [What ASP.NET Core is, and how it relates to C# and .NET](#1-what-aspnet-core-is-and-how-it-relates-to-c-and-net)
   - [1.1 C# vs .NET vs ASP.NET Core](#11-c-vs-net-vs-aspnet-core)
   - [1.2 What's in the framework, and what isn't](#12-whats-in-the-framework-and-what-isnt)
   - [1.3 The same endpoint three ways](#13-the-same-endpoint-three-ways)
   - [1.4 Starting a project today](#14-starting-a-project-today)
   - [1.5 The request lifecycle](#15-the-request-lifecycle)
2. [Tier 1 — Must know (daily use)](#2-tier-1--must-know-daily-use)
   - [2.1 `Program.cs`: the builder and the app](#21-programcs-the-builder-and-the-app)
   - [2.2 Routing](#22-routing)
   - [2.3 Parameter binding](#23-parameter-binding)
   - [2.4 Responses: `TypedResults`](#24-responses-typedresults)
   - [2.5 Minimal APIs vs controllers](#25-minimal-apis-vs-controllers)
   - [2.6 Dependency injection and lifetimes](#26-dependency-injection-and-lifetimes)
   - [2.7 Middleware and ordering](#27-middleware-and-ordering)
   - [2.8 Configuration, options and user secrets](#28-configuration-options-and-user-secrets)
   - [2.9 Logging](#29-logging)
   - [2.10 Validation](#210-validation)
   - [2.11 Error handling and ProblemDetails](#211-error-handling-and-problemdetails)
   - [2.12 EF Core basics](#212-ef-core-basics)
   - [2.13 Relationships and migrations](#213-relationships-and-migrations)
   - [2.14 `async` and `CancellationToken` in a web app](#214-async-and-cancellationtoken-in-a-web-app)
   - [2.15 Thinking in endpoints (requirement → API)](#215-thinking-in-endpoints-requirement--api)
3. [Tier 2 — Important](#3-tier-2--important)
   - [3.1 EF Core querying: tracking, projections and N+1](#31-ef-core-querying-tracking-projections-and-n1)
   - [3.2 EF Core concurrency and transactions](#32-ef-core-concurrency-and-transactions)
   - [3.3 OpenAPI](#33-openapi)
   - [3.4 Authentication vs authorization](#34-authentication-vs-authorization)
   - [3.5 JWT bearer authentication](#35-jwt-bearer-authentication)
   - [3.6 Cookies and ASP.NET Core Identity](#36-cookies-and-aspnet-core-identity)
   - [3.7 Authorization policies](#37-authorization-policies)
   - [3.8 CORS](#38-cors)
   - [3.9 Calling other services: `HttpClientFactory` and resilience](#39-calling-other-services-httpclientfactory-and-resilience)
   - [3.10 Background services](#310-background-services)
   - [3.11 Caching: output cache and `HybridCache`](#311-caching-output-cache-and-hybridcache)
   - [3.12 Rate limiting](#312-rate-limiting)
   - [3.13 Health checks](#313-health-checks)
   - [3.14 Endpoint filters (and MVC filters)](#314-endpoint-filters-and-mvc-filters)
   - [3.15 Integration testing with `WebApplicationFactory`](#315-integration-testing-with-webapplicationfactory)
   - [3.16 Organising a growing API](#316-organising-a-growing-api)
4. [Tier 3 — Advanced (expert territory)](#4-tier-3--advanced-expert-territory)
   - [4.1 Hosting, Kestrel and reverse proxies](#41-hosting-kestrel-and-reverse-proxies)
   - [4.2 API versioning](#42-api-versioning)
   - [4.3 Server-Sent Events](#43-server-sent-events)
   - [4.4 SignalR](#44-signalr)
   - [4.5 Streaming, large payloads and uploads](#45-streaming-large-payloads-and-uploads)
   - [4.6 Performance](#46-performance)
   - [4.7 Native AOT](#47-native-aot)
   - [4.8 Observability with OpenTelemetry](#48-observability-with-opentelemetry)
   - [4.9 Aspire: an overview](#49-aspire-an-overview)
   - [4.10 Docker and deployment](#410-docker-and-deployment)
   - [4.11 Security checklist](#411-security-checklist)
   - [4.12 Razor Pages, MVC views and Blazor: an overview](#412-razor-pages-mvc-views-and-blazor-an-overview)
   - [4.13 gRPC: an overview](#413-grpc-an-overview)
   - [4.14 New in .NET 11 for APIs: short-circuiting and unions](#414-new-in-net-11-for-apis-short-circuiting-and-unions)
5. [Tier 4 — Know they exist / legacy & gotchas](#5-tier-4--know-they-exist--legacy--gotchas)
   - [5.1 `Startup.cs` and the generic host → `WebApplication`](#51-startupcs-and-the-generic-host--webapplication)
   - [5.2 Old → new](#52-old--new)
   - [5.3 Common anti-patterns](#53-common-anti-patterns)
   - [5.4 Small gotchas](#54-small-gotchas)
6. [ASP.NET Core 10 and 11 at a glance: what's new](#6-aspnet-core-10-and-11-at-a-glance-whats-new)
7. [Complete mini project walkthrough](#7-complete-mini-project-walkthrough)
8. [When it breaks in production: failure stories](#8-when-it-breaks-in-production-failure-stories)
   - [8.1 How to investigate anything](#81-how-to-investigate-anything)
   - [8.2 The API freezes, but the CPU is idle](#82-the-api-freezes-but-the-cpu-is-idle)
   - [8.3 "Second operation started on this context"](#83-second-operation-started-on-this-context)
   - [8.4 The page gets slower every month](#84-the-page-gets-slower-every-month)
   - [8.5 Everyone gets 401, or a CORS error that isn't one](#85-everyone-gets-401-or-a-cors-error-that-isnt-one)
   - [8.6 The error page that helped the attacker](#86-the-error-page-that-helped-the-attacker)
   - [8.7 Customers are charged twice](#87-customers-are-charged-twice)
   - [8.8 Three short ones](#88-three-short-ones)
   - [8.9 Write it down: the blameless post-mortem](#89-write-it-down-the-blameless-post-mortem)
9. [Code review: before and after](#9-code-review-before-and-after)
   - [9.1 "List the user's orders"](#91-list-the-users-orders)
   - [9.2 "Pay an order"](#92-pay-an-order)
   - [9.3 "Cache the prices"](#93-cache-the-prices)
   - [9.4 "Make the dashboard fast"](#94-make-the-dashboard-fast)
   - [9.5 How to give and receive reviews](#95-how-to-give-and-receive-reviews)
10. [API design judgement](#10-api-design-judgement)
   - [10.1 Contract first, and boring](#101-contract-first-and-boring)
   - [10.2 Status codes: who has to act?](#102-status-codes-who-has-to-act)
   - [10.3 Idempotency: design for "sent twice"](#103-idempotency-design-for-sent-twice)
   - [10.4 Pagination: pick by how the data is used](#104-pagination-pick-by-how-the-data-is-used)
   - [10.5 Versioning is a last resort](#105-versioning-is-a-last-resort)
   - [10.6 Choosing between the options](#106-choosing-between-the-options)
11. [What to test, and why](#11-what-to-test-and-why)
   - [11.1 Tests are for changing code](#111-tests-are-for-changing-code)
   - [11.2 What goes where](#112-what-goes-where)
   - [11.3 The tests most suites are missing](#113-the-tests-most-suites-are-missing)
   - [11.4 Habits](#114-habits)
12. [Principles that will outlive this .NET version](#12-principles-that-will-outlive-this-net-version)
13. [Practice: predict, debug, design](#13-practice-predict-debug-design)
   - [13.1 Predict the output](#131-predict-the-output)
   - [13.2 Debug this](#132-debug-this)
   - [13.3 Design questions](#133-design-questions)
   - [13.4 Check yourself](#134-check-yourself)
14. [Interview questions with answers](#14-interview-questions-with-answers)
15. [Exercises](#15-exercises)
16. [Exercise solutions](#16-exercise-solutions)
17. [One-page cheat sheet](#17-one-page-cheat-sheet)

---

# 1. What ASP.NET Core is, and how it relates to C# and .NET

## 1.1 C# vs .NET vs ASP.NET Core

| | **C#** | **.NET** | **ASP.NET Core** |
|---|---|---|---|
| What is it? | A programming language | Runtime (CLR, GC, JIT) + base class library + SDK | A **web framework** built on .NET |
| You get it from | The compiler in the SDK | `dotnet` SDK / runtime install | The `Microsoft.AspNetCore.App` shared framework |
| Solves | Expressing programs | Running them, memory, files, HTTP, JSON | Accepting HTTP requests and answering them |
| Project SDK | — | `Microsoft.NET.Sdk` | `Microsoft.NET.Sdk.Web` |
| JS-world analogy | JavaScript/TypeScript | Node.js | Express/Fastify + much more in the box |

- **ASP.NET Core is not a language.** `app.MapGet(...)` is an ordinary extension method that takes a delegate.
- **It is not IIS.** Your app contains its own web server (**Kestrel**). IIS, nginx or a cloud load balancer can sit in front.
- **It is not "ASP.NET".** ASP.NET (Framework, `System.Web`, `Global.asax`) is the Windows-only ancestor. History: [`03`](./03-feature-evolution-stage-by-stage.md).

The core idea, in one line:

```
response = pipeline(request)          // technically: Task RequestDelegate(HttpContext context)
```

## 1.2 What's in the framework, and what isn't

| Term | Meaning | Examples |
|---|---|---|
| **Library** | You call it | Dapper, Serilog, FluentValidation |
| **Framework** | It calls *your* code | **ASP.NET Core** calls your endpoint when a request matches |
| **App models** | Ways of writing the UI/API on top of the same pipeline | Minimal APIs, MVC controllers, Razor Pages, Blazor, SignalR, gRPC |

In the box: Kestrel, routing, binding, DI, config, logging, auth, CORS, caching, rate limiting, health checks, SignalR, Blazor. As official NuGet packages: EF Core, JWT bearer, OpenAPI, HybridCache, HTTP resilience, Identity stores. Third-party: API versioning (`Asp.Versioning`), OpenAPI UIs (Scalar, Swashbuckle), OpenTelemetry.

> **Mentor tip:** coming from React/Node you'd expect to assemble a stack. Here the default answer to "which library for X?" is "check whether it's built in first".

## 1.3 The same endpoint three ways

### (a) `HttpListener` — by hand

```csharp
var listener = new System.Net.HttpListener();
listener.Prefixes.Add("http://localhost:5080/");
listener.Start();
while (true)
{
    var ctx = listener.GetContext();                                  // one request at a time!
    if (ctx.Request.HttpMethod == "GET" && ctx.Request.Url!.AbsolutePath == "/products/1")
    {
        var json = System.Text.Encoding.UTF8.GetBytes("""{"id":1,"name":"Keyboard"}""");
        ctx.Response.ContentType = "application/json";
        ctx.Response.OutputStream.Write(json);
    }
    else ctx.Response.StatusCode = 404;
    ctx.Response.Close();                                             // forget this and the client hangs
}
```

What it makes you do: match the method and path, serialize, set headers, remember to close, invent concurrency. [`02-mini-framework.cs`](./02-mini-framework.cs) shows how a framework grows out of this.

### (b) ASP.NET Core controller

```csharp
[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductStore store) : ControllerBase
{
    [HttpGet("{id:int}")]
    public ActionResult<Product> Get(int id) =>
        store.Find(id) is { } product ? product : NotFound();

    [HttpPost]
    public ActionResult<Product> Create(CreateProduct input)
    {
        var product = store.Add(input.Name, input.Price);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }
}
```

What it adds: attribute routing, model binding, JSON, constructor injection, automatic 400s through `[ApiController]`.

### (c) ASP.NET Core Minimal API

```csharp
app.MapGet("/products/{id:int}", Results<Ok<Product>, NotFound> (int id, IProductStore store) =>
    store.Find(id) is { } product ? TypedResults.Ok(product) : TypedResults.NotFound());
```

Same pipeline, same DI, less ceremony; and the return type tells both the compiler and OpenAPI every possible outcome.

| Step | Who parses HTTP? | Who routes/binds? | Cost |
|---|---|---|---|
| `HttpListener` | .NET | You | Bugs grow with every endpoint |
| Controller | Kestrel | Framework (MVC) | A class + conventions |
| Minimal API | Kestrel | Framework (endpoint routing) | You must organise the files yourself |

## 1.4 Starting a project today

| Goal | Command | Notes |
|---|---|---|
| Smallest possible | `dotnet new web -n MyApp` | Four lines of `Program.cs` |
| Web API | `dotnet new webapi -n Shop.Api` | Minimal API + OpenAPI. Add `--use-controllers` for controllers |
| Native AOT API | `dotnet new webapiaot -n Shop.Api` | See [§4.7](#47-native-aot) |
| Server-rendered pages | `dotnet new webapp` (Razor Pages) / `mvc` | See [§4.12](#412-razor-pages-mvc-views-and-blazor-an-overview) |
| Interactive UI in C# | `dotnet new blazor` | See [§4.12](#412-razor-pages-mvc-views-and-blazor-an-overview) |
| One-file experiment | `dotnet run app.cs` with `#:sdk Microsoft.NET.Sdk.Web` | 🆕 .NET 10 file-based apps |

```bash
dotnet new webapi -n Shop.Api && cd Shop.Api
dotnet dev-certs https --trust     # once per machine
dotnet watch                       # run + hot reload
```

What you get:

```
Shop.Api/
├─ Shop.Api.csproj               # Sdk="Microsoft.NET.Sdk.Web", TargetFramework, packages
├─ Program.cs                    # the whole app starts here
├─ appsettings.json              # configuration, committed
├─ appsettings.Development.json  # overrides for your machine
├─ Shop.Api.http                 # requests you can run from the editor
└─ Properties/launchSettings.json   # ports + ASPNETCORE_ENVIRONMENT, only used by `dotnet run`/IDE
```

There's no Swagger UI page in the template; it serves the OpenAPI *document* at `/openapi/v1.json`. Adding a UI is one package ([§3.3](#33-openapi)).

## 1.5 The request lifecycle

Memorise this picture. Nearly every topic below is one box in it.

```
 client ──HTTP──► Kestrel (parses bytes, creates HttpContext + a DI scope)
                    │
                    ▼
        ┌─ Exception handler ────────────────────────────────┐
        │  ┌─ HTTPS / HSTS ───────────────────────────────┐  │
        │  │  ┌─ Routing: picks the endpoint ───────────┐ │  │
        │  │  │  ┌─ CORS ► AuthN ► AuthZ ► Rate limit ┐ │ │  │      middleware
        │  │  │  │                                    │ │ │  │      (an onion)
        │  │  │  │   Endpoint:                        │ │ │  │
        │  │  │  │     1. bind parameters             │ │ │  │
        │  │  │  │     2. validate                    │ │ │  │
        │  │  │  │     3. endpoint filters            │ │ │  │
        │  │  │  │     4. YOUR HANDLER                │ │ │  │
        │  │  │  │     5. result writes the response  │ │ │  │
        │  │  │  └────────────────────────────────────┘ │ │  │
        │  │  └─────────────────────────────────────────┘ │  │
        │  └──────────────────────────────────────────────┘  │
        └────────────────────────────────────────────────────┘
                    │
 client ◄───────────┘   response; the DI scope is disposed (and your DbContext with it)
```

Two consequences to internalise:

- **Routing happens before auth.** Authorization can only check "does *this endpoint* need a policy?" because routing has already picked the endpoint.
- **Any layer can stop early** ("short-circuit"): authorization returns 401 and your handler never runs.

---

# 2. Tier 1 — Must know (daily use)

## 2.1 `Program.cs`: the builder and the app

**Purpose / problem it solves.** Something has to wire up the server, configuration, logging and services before the first request. In old ASP.NET that was spread over `web.config`, `Global.asax` and later `Startup.cs`. Today it's one top-to-bottom file with two phases.

```csharp
var builder = WebApplication.CreateBuilder(args);     // phase 1: describe services
builder.Services.AddOpenApi();

var app = builder.Build();                            // the container is now frozen

app.UseHttpsRedirection();                            // phase 2: describe the pipeline…
app.MapGet("/", () => "Hello");                       // …and the endpoints

app.Run();                                            // start Kestrel, block until shutdown
```

**How it works.** `CreateBuilder` loads configuration (`appsettings*.json`, user secrets in Development, environment variables, command line), sets up console logging, and configures Kestrel. `Build()` creates the DI container. `Use…` adds middleware, `Map…` adds endpoints. `Run()` listens until Ctrl+C or SIGTERM, then drains in-flight requests.

| Prefix | Belongs to | Order matters? |
|---|---|---|
| `builder.Services.AddXxx()` | Registers services | Almost never (last registration wins) |
| `app.UseXxx()` | Middleware | **Yes** |
| `app.MapXxx()` | Endpoints | No (routing picks the best match, not the first) |

**The environment.** `ASPNETCORE_ENVIRONMENT` is `Development`, `Staging`, `Production` or your own name. If it's **not set it's Production**, the safe default. Check with `app.Environment.IsDevelopment()`.

**Pitfalls.**
- Registering services after `Build()` throws: the collection is read-only.
- Adding `UseXxx` but forgetting `AddXxx` gives "Unable to find the required services" at startup.
- `launchSettings.json` isn't published. The port that worked locally isn't the port in the container.

**Mentor tips.** Keep `Program.cs` as a table of contents: extension methods such as `services.AddJwtAuth()` and `app.MapNotes()` hide the detail ([§3.16](#316-organising-a-growing-api)).

---

## 2.2 Routing

**Purpose.** Turn `GET /orders/42` into a call to the right method with `id = 42`, without a wall of `if` statements.

```csharp
app.MapGet("/", () => "Hello");
app.MapGet("/orders/{id:int:min(1)}", (int id) => $"order {id}");           // constraint: no match ⇒ 404
app.MapGet("/orders/{slug:regex(^[a-z-]+$)}", (string slug) => $"slug {slug}");
app.MapGet("/files/{**path}", (string path) => path);                       // catch-all, keeps the slashes
app.MapGet("/reports/{year:int}/{month:int=1}", (int year, int month) => $"{year}-{month:00}");
app.MapMethods("/ping", ["GET", "HEAD"], () => Results.NoContent());
app.MapFallback(() => Results.NotFound(new { message = "No such endpoint" }));
```

| Piece | Example | Meaning |
|---|---|---|
| Literal | `/orders` | Case-insensitive match |
| Parameter | `{id}` | One segment |
| Constraint | `{id:int}`, `{id:guid}`, `{n:range(1,60)}` | Must match, or the route doesn't |
| Optional / default | `{month?}`, `{month=1}` | May be missing |
| Catch-all | `{**path}` | The rest, slashes included |

**Groups** share a prefix, metadata and filters:

```csharp
var api = app.MapGroup("/api").RequireAuthorization();
var products = api.MapGroup("/products").WithTags("Products");

products.MapGet("/", (IProductStore store) => store.All());                 // GET /api/products
products.MapGet("/{id:int}", (int id, IProductStore store) => store.Find(id))
        .WithName("GetProduct")                                             // a name you can link to
        .AllowAnonymous();                                                  // endpoint overrides the group

app.MapGet("/links", (LinkGenerator links, HttpContext http) =>
    links.GetUriByName(http, "GetProduct", new { id = 1 }));                // no hand-built URLs
```

**The mental model: an endpoint is a delegate plus a bag of metadata.** `.RequireAuthorization()`, `.WithTags()`, `.CacheOutput()`, `[Authorize]` don't *do* anything. They attach a note. Routing selects the endpoint early, and each later middleware looks for the notes it understands: authorization reads `IAuthorizeData`, rate limiting its policy name, OpenAPI the response types. That explains a lot at once: why `RequireAuthorization()` without `UseAuthorization()` protects nothing by itself (ASP.NET Core throws an exception when it notices), why routing must come first, and why a test can list all unprotected endpoints ([§11.3](#113-the-tests-most-suites-are-missing)).

**How it works.** All `Map…` calls add to a list of endpoints. At startup a matcher (a state machine) is built, so 500 routes aren't tried one by one. **The most specific route wins**, not the first: literal beats constrained parameter beats plain parameter beats catch-all.

**Pitfalls.**
- Two equally good matches throw `AmbiguousMatchException` at request time.
- **Constraints are for choosing a route, not for validating input.** `/orders/abc` on `{id:int}` is a *404*, not a 400. That's usually right for ids, and wrong for "quantity must be under 100".
- Wrong verb on an existing path gives 405, not 404.

**Mentor tips.** Name resources with plural nouns (`/orders/{id}/lines`), let the verb be the HTTP method, and generate URLs with `LinkGenerator`/`CreatedAtRoute` rather than string concatenation.

---

## 2.3 Parameter binding

**Purpose.** Getting typed values out of the route, query, headers and body, with a 400 when they don't parse.

```csharp
app.MapPut("/shops/{shopId:int}/products/{id:int}", (
    int shopId, int id,                                   // route: the name matches the template
    bool? notify,                                         // query string: ?notify=true (optional because nullable)
    [FromHeader(Name = "X-Trace")] string? trace,         // header
    CreateProduct body,                                   // JSON body (at most one)
    IProductStore store,                                  // DI container
    HttpContext http,                                     // special types: HttpContext, HttpRequest, ClaimsPrincipal…
    CancellationToken ct) =>                              // …and "the client disconnected"
{
    return TypedResults.Ok(new { shopId, id, notify, trace, body.Name });
});

app.MapGet("/search", (string[] tag, int page = 1) => new { tag, page });   // ?tag=a&tag=b
app.MapPost("/upload", async (IFormFile file, CancellationToken ct) =>
{
    var path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());  // never use file.FileName as a path
    await using var target = File.Create(path);
    await file.CopyToAsync(target, ct);
    return TypedResults.Ok(new { file.Length });
});
```

**The inference rules** (in order; explicit attributes always win):

| The parameter is… | Bound from |
|---|---|
| Marked `[FromRoute]`, `[FromQuery]`, `[FromHeader]`, `[FromBody]`, `[FromForm]`, `[FromServices]`, `[AsParameters]` | Exactly there |
| `HttpContext`, `HttpRequest`, `HttpResponse`, `ClaimsPrincipal`, `CancellationToken`, `Stream`, `IFormFile` | The request itself |
| A type with static `TryParse` (or `string`) whose name is in the route template | Route |
| Same, but not in the template | Query string |
| Registered in DI | The container |
| Anything else | JSON body (one at most; not inferred for GET/DELETE) |

Group many query values in a record with `[AsParameters]`:

```csharp
public sealed record CatalogQuery(decimal MaxPrice = 1000m, int Page = 1, int Size = 20);

app.MapGet("/catalog", ([AsParameters] CatalogQuery q, IProductStore store) =>
    store.All().Where(p => p.Price <= q.MaxPrice).Skip((q.Page - 1) * q.Size).Take(q.Size));
```

Teach the binder your own type with `IParsable<T>`:

```csharp
public readonly record struct GeoPoint(double Lat, double Lng) : IParsable<GeoPoint>
{
    public static GeoPoint Parse(string s, IFormatProvider? p) =>
        TryParse(s, p, out var point) ? point : throw new FormatException("Expected 'lat,lng'.");

    public static bool TryParse(string? s, IFormatProvider? p, out GeoPoint result)
    {
        result = default;
        if (s?.Split(',') is not [var a, var b]) return false;
        if (!double.TryParse(a, p, out var lat) || !double.TryParse(b, p, out var lng)) return false;
        result = new(lat, lng);
        return true;
    }
}

app.MapGet("/near", (GeoPoint at) => $"{at.Lat} / {at.Lng}");              // /near?at=12.9,77.6
```

**How it works.** For each lambda the framework generates a small function that reads each parameter and calls yours. With AOT publishing that code comes from a source generator instead of runtime reflection ([`05`](./05-csharp-type-system-and-oop-guide.md) explains both).

**Pitfalls.**
- **Nullability is the contract**: `int page` is required (missing ⇒ 400); `int? page` or `int page = 1` is optional.
- A JSON body needs `Content-Type: application/json`, otherwise **415**.
- Extra JSON properties are silently ignored. Set `UnmappedMemberHandling = Disallow` on the JSON options if you want a 400.
- **Over-posting**: never bind straight to an EF entity. If `User` has `IsAdmin`, somebody will send it. Bind to a request record with only the allowed fields.
- 🆕 .NET 11: endpoint filters now run even when binding failed, with the status already set to 400 ([§3.14](#314-endpoint-filters-and-mvc-filters)).

**Mentor tips.** Be explicit (`[FromHeader]`, `[FromQuery]`) when inference isn't obvious to a reader. Always take a `CancellationToken` in handlers that do I/O.

---

## 2.4 Responses: `TypedResults`

**Purpose.** Say precisely which outcomes an endpoint has, in a form the compiler, tests and OpenAPI can read.

```csharp
app.MapGet("/r/text", () => "plain text");                                   // string ⇒ text/plain
app.MapGet("/r/json", () => new Product(1, "Pen", 2m));                      // object ⇒ 200 + JSON
app.MapGet("/r/null", () => (Product?)null);                                 // null ⇒ 200 with body "null" (!)
app.MapPost("/r/new", () => TypedResults.Created("/r/json", new Product(1, "Pen", 2m)));
app.MapGet("/r/file", () => TypedResults.File("a,b\n1,2"u8.ToArray(), "text/csv", "data.csv"));
app.MapGet("/r/bad", () => TypedResults.Problem("Out of stock", statusCode: 409));

app.MapGet("/r/typed/{id:int}", Results<Ok<Product>, NotFound, BadRequest<string>> (int id, IProductStore s) =>
{
    if (id <= 0) return TypedResults.BadRequest("id must be positive");
    return s.Find(id) is { } p ? TypedResults.Ok(p) : TypedResults.NotFound();
});
```

| Return | Response |
|---|---|
| `string` | 200 `text/plain` |
| any other object | 200 JSON (camelCase) |
| `null` | 200 with the literal `null`. You almost certainly wanted 404 |
| `TypedResults.X()` | Concrete type (`Ok<Product>`), described in OpenAPI |
| `Results.X()` | Same behaviour, but typed as `IResult`: OpenAPI learns nothing |
| `Results<A, B, C>` | A union of outcomes: returning anything else **doesn't compile** |

**Status codes you'll use daily:**

| Code | When | Code | When |
|---|---|---|---|
| 200 OK | Read, update with body | 401 Unauthorized | Not logged in (really "unauthenticated") |
| 201 Created | POST made something; send `Location` | 403 Forbidden | Logged in, not allowed |
| 202 Accepted | Will be done later | 404 Not Found | Doesn't exist (or you may not know it does) |
| 204 No Content | Delete/update without body | 409 Conflict | Clashes with current state |
| 400 Bad Request | Malformed or invalid | 429 / 500 / 503 | Slow down / our bug / temporarily down |

**Pitfalls.** A lambda that returns `Ok<T>` in one branch and `NotFound` in another needs the explicit `Results<…>` return type in front, as above. Don't return EF entities: navigation cycles, leaked columns, and your database schema becomes your public contract.

**Mentor tip.** `TypedResults` everywhere. You can unit test a handler by calling it and checking `result.Result is NotFound`, with no HTTP involved.

---

## 2.5 Minimal APIs vs controllers

**Purpose.** Two ways to write endpoints on the *same* routing, DI, auth and middleware. Neither is deprecated.

| | **Minimal APIs** | **Controllers** |
|---|---|---|
| Unit | A delegate/method | A class with actions |
| Dependencies | Per endpoint, as parameters | Constructor, shared by all actions |
| Cross-cutting | Endpoint filters, group conventions | MVC filters (action, result, exception…) |
| Validation | `AddValidation()` 🆕 .NET 10 | Automatic with `[ApiController]` |
| Content negotiation (XML…), `[FromBody]` formatters, JSON Patch integration, OData | Not built in | Yes |
| Native AOT | Supported | Not supported |
| Speed | Less overhead per request | Slightly more |
| Structure | You choose it | Conventions give it |

```csharp
builder.Services.AddControllers();     // controllers need registering…
app.MapControllers();                  // …and mapping. Both styles can live in one app.
```

**Mentor tips.** New API: Minimal APIs, one file per feature. Existing controller codebase: stay with controllers; consistency beats fashion. Interviewers like this question, so answer with trade-offs instead of "minimal is newer".

---

## 2.6 Dependency injection and lifetimes

**Purpose.** A class that does `new SqlOrderRepository()` is welded to it: you can't test it, can't swap it, and someone has to manage disposal. With DI the class states what it needs and the container supplies it. (SOLID background: [`05`](./05-csharp-type-system-and-oop-guide.md).)

```csharp
builder.Services.AddSingleton<IProductStore, InMemoryProductStore>();   // one for the whole app
builder.Services.AddScoped<OrderService>();                             // one per request
builder.Services.AddTransient<PriceFormatter>();                        // a new one every time it's asked for

builder.Services.AddSingleton(TimeProvider.System);                     // an instance you already have
builder.Services.AddScoped<IGreeter>(sp =>                              // a factory
    new Greeter(sp.GetRequiredService<TimeProvider>()));

builder.Services.AddKeyedSingleton<INotifier, EmailNotifier>("email");  // several implementations, by key
builder.Services.AddKeyedSingleton<INotifier, SmsNotifier>("sms");
```

Consumers just ask, in a constructor (classes) or a parameter (endpoints). Keyed services need the key:

```csharp
app.MapPost("/notify", ([FromKeyedServices("sms")] INotifier notifier) => notifier.Send("hi"));
```

| Lifetime | Created | Disposed | Use for |
|---|---|---|---|
| **Singleton** | Once | At shutdown | Stateless helpers, caches, clocks, `Channel<T>`. **Must be thread-safe** |
| **Scoped** | Once per request (scope) | End of request | `DbContext`, unit of work, current-user info |
| **Transient** | Every time it's resolved | End of the scope that resolved it | Small stateless things |

A singleton holding mutable state needs a lock, because requests run in parallel:

```csharp
public interface IProductStore
{
    Product? Find(int id);
    IReadOnlyList<Product> All();
    Product Add(string name, decimal price);
}

public sealed class InMemoryProductStore : IProductStore
{
    private readonly Lock _gate = new();                  // singleton ⇒ many requests at once ⇒ must be thread-safe
    private readonly List<Product> _items = [new(1, "Keyboard", 79m), new(2, "Mouse", 25m)];

    public Product? Find(int id) { lock (_gate) return _items.Find(p => p.Id == id); }
    public IReadOnlyList<Product> All() { lock (_gate) return [.. _items]; }
    public Product Add(string name, decimal price)
    {
        lock (_gate)
        {
            var product = new Product(_items.Count + 1, name, price);
            _items.Add(product);
            return product;
        }
    }
}
```

### The captive dependency

The number one DI bug: a long-lived service holds a short-lived one, which then lives far too long.

```csharp
public sealed class ReportCache(ShopDb db)          // ❌ registered as Singleton, but ShopDb is Scoped
{
    public Task<int> CountAsync() => db.Orders.CountAsync();
}

public sealed class GoodReportCache(IServiceScopeFactory scopes)      // ✅ make a scope per operation
{
    public async Task<int> CountAsync(CancellationToken ct)
    {
        await using var scope = scopes.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
        return await db.Orders.CountAsync(ct);
    }
}
```

A `DbContext` captured in a singleton is shared by all requests. It isn't thread-safe, so you get "A second operation was started on this context instance", stale data and a growing change tracker.

**Rule: a service may only depend on services that live at least as long as itself.** Singleton → singleton. Scoped → scoped, singleton. Transient → anything, but it then inherits the problem of whoever holds it.

In **Development** the container validates this at startup (`ValidateScopes`, `ValidateOnBuild`) and throws "Cannot consume scoped service … from singleton …". In Production it doesn't, so run the app in Development at least once in CI: an integration test with `UseEnvironment("Development")` does it.

**Pitfalls.**
- Transient `IDisposable`s resolved from the *root* provider live until shutdown: a slow leak.
- `IServiceProvider` passed around as a parameter ("service locator") hides dependencies. Needed in factories and workers, a smell elsewhere.
- Registering the same interface twice isn't an error: the last one wins, and `IEnumerable<T>` gives you all of them.

**Mentor tips.** Default to scoped for things that touch the database and singleton for stateless things. An interface with exactly one implementation and no test double is optional ceremony: register the concrete class.

---

## 2.7 Middleware and ordering

**Purpose.** Things every request needs (logging, errors, auth, compression) shouldn't be repeated in every endpoint.

```csharp
app.Use(async (context, next) =>
{
    var started = TimeProvider.System.GetTimestamp();
    await next(context);                                          // everything further in runs here
    var elapsed = TimeProvider.System.GetElapsedTime(started);
    app.Logger.LogInformation("{Path} took {Ms:0.0} ms", context.Request.Path, elapsed.TotalMilliseconds);
});
```

Reusable middleware is a class with an `InvokeAsync` method:

```csharp
public sealed class CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
{
    private const string Header = "X-Correlation-Id";

    // The class is created once. Scoped services go in InvokeAsync parameters, not in the constructor.
    public async Task InvokeAsync(HttpContext context)
    {
        var id = context.Request.Headers[Header].FirstOrDefault() is { Length: > 0 and <= 64 } given
            ? given : Guid.CreateVersion7().ToString();

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[Header] = id;       // headers are frozen once the body starts
            return Task.CompletedTask;
        });

        using (logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = id }))
            await next(context);
    }
}

app.UseMiddleware<CorrelationIdMiddleware>();
```

**How it works.** Each middleware receives `next`, the rest of the pipeline as a delegate. Code before `await next(context)` runs on the way in, code after it on the way out. Not calling `next` ends the request there. `Build()` folds the list into one nested delegate, exactly like the loop in [`02-mini-framework.cs`](./02-mini-framework.cs).

### The order that works

```csharp
app.UseForwardedHeaders();        // behind a proxy: fix scheme and client IP before anyone reads them
app.UseExceptionHandler();        // outermost, so it can catch everything below
app.UseHsts();
app.UseHttpsRedirection();
app.UseStaticFiles();             // or app.MapStaticAssets() as an endpoint (.NET 9+)
app.UseRouting();                 // optional: WebApplication adds it for you at the start
app.UseCors();                    // before auth: preflight requests carry no credentials
app.UseAuthentication();          // who are you?
app.UseAuthorization();           // are you allowed?
app.UseRateLimiter();             // after auth if you partition by user
app.UseResponseCompression();
app.UseOutputCache();             // after CORS and auth
// app.MapXxx(...) endpoints run last
```

| Wrong order | Symptom |
|---|---|
| Authorization before authentication | Everyone is anonymous ⇒ 401 for all |
| CORS after authorization | 401s go out without CORS headers, so the browser reports a "CORS error" instead of a 401. With a fallback policy the preflight is rejected too |
| Exception handler not first | Exceptions from earlier middleware escape as raw 500s |
| Output cache before auth | One user's response served to another |
| Forwarded headers late | Redirect loops, `http://` links, every client has the proxy's IP |

`WebApplication` adds some of these for you: the developer exception page (in Development), routing at the start, and authentication/authorization when you registered those services. Being explicit is still a good idea because it documents the order.

**Pitfalls.**
- Changing headers or the status after the body has started throws. Use `Response.OnStarting` as above, or check `Response.HasStarted`.
- Conventional middleware is effectively a **singleton**. A scoped service in the constructor is a captive dependency (or a startup exception); take it as an `InvokeAsync` parameter.
- Reading `Request.Body` in middleware consumes it. Call `Request.EnableBuffering()` first and rewind.

**Mentor tip.** Middleware for *every request*, endpoint filters for *some endpoints and their arguments*, ordinary services for business logic.

---

## 2.8 Configuration, options and user secrets

**Purpose.** The same build must run on your laptop, in staging and in production with different settings, and secrets must never be in git.

**Sources, later ones override earlier ones:**

```
appsettings.json → appsettings.{Environment}.json → user secrets (Development only) → environment variables → command line
```

Keys are hierarchical with `:`. In environment variables use a double underscore: `ConnectionStrings__Shop`, `Email__Retries`.

```csharp
string? conn = builder.Configuration.GetConnectionString("Shop");        // ConnectionStrings:Shop
int max = builder.Configuration.GetValue("Orders:MaxItems", 50);         // with a default
```

**Options** turn a section into a validated class, so typos surface at startup:

```csharp
public sealed class EmailOptions
{
    [Required, Url] public string Endpoint { get; set; } = "";
    [Range(1, 10)] public int Retries { get; set; } = 3;
}

public sealed class EmailSender(IOptions<EmailOptions> options)
{
    public string Describe() => $"{options.Value.Endpoint} x{options.Value.Retries}";
}

builder.Services.AddOptions<EmailOptions>()
    .BindConfiguration("Email")          // the "Email" section
    .ValidateDataAnnotations()
    .ValidateOnStart();                  // bad config fails at startup, not at 3 a.m.
```

| Inject | Lifetime | Sees changes? | Use in |
|---|---|---|---|
| `IOptions<T>` | Singleton | No | Default choice |
| `IOptionsSnapshot<T>` | Scoped | Per request | Settings that change at runtime |
| `IOptionsMonitor<T>` | Singleton | Yes, with `OnChange` | Singletons and workers |

### Secrets

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:SigningKey" "<paste a long random value here>"
```

User secrets live in your user profile, outside the repository. They're **not encrypted**, just out of git: a development tool only. In production use environment variables injected by the platform, or a vault (Azure Key Vault, AWS Secrets Manager), ideally with managed identity so there's no secret at all.

**Pitfalls.**
- A leaked secret that you delete in the next commit is still in the history. **Rotate it.**
- `GetValue<int>("Typo:Key")` returns 0 without complaint. Options + `ValidateOnStart` don't.
- Printing the whole configuration in a log or debug endpoint publishes every secret.

**Mentor tip.** Business classes take `IOptions<EmailOptions>`, not `IConfiguration`. The constructor then documents what's needed.

---

## 2.9 Logging

**Purpose.** You can't attach a debugger to production. Logs with structure can be *queried* ("all failures for OrderId 42").

```csharp
public sealed partial class CheckoutService(ILogger<CheckoutService> logger)
{
    public void Pay(int orderId, decimal amount)
    {
        logger.LogInformation("Paying order {OrderId}, amount {Amount}", orderId, amount);   // ✅ template
        // logger.LogInformation($"Paying order {orderId}");                                 // ❌ interpolated
        LogPaid(orderId, amount);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Order {OrderId} paid: {Amount}")]
    private partial void LogPaid(int orderId, decimal amount);      // source generated: no boxing, no parsing
}
```

**How it works.** `ILogger<T>` uses the class name as category. The template and its values are kept separately, so a JSON or OpenTelemetry sink stores `OrderId=42` as a field. Interpolating with `$"…"` destroys that, and does the formatting work even when the level is off.

| Level | Use | Level | Use |
|---|---|---|---|
| Trace / Debug | Developer detail, off in production | Warning | Odd but handled (retry, fallback) |
| Information | Business milestones | Error / Critical | An operation failed / the app is failing |

```json
"Logging": {
  "LogLevel": {
    "Default": "Information",
    "Microsoft.AspNetCore": "Warning",
    "Microsoft.EntityFrameworkCore.Database.Command": "Information"
  }
}
```

The last line shows the SQL that EF Core runs: keep it on in Development ([§3.1](#31-ef-core-querying-tracking-projections-and-n1)).

**Pitfalls.** Never log passwords, tokens, full request bodies or personal data. Pass the exception as the **first** argument (`LogError(ex, "Payment {Id} failed", id)`), not in the message. Don't log *and* rethrow at every layer, or one failure becomes six errors.

**Mentor tip.** `[LoggerMessage]` for hot paths; plain `LogInformation` with a template is fine elsewhere. Built-in logging is enough until you need files or a vendor sink; then add OpenTelemetry ([§4.8](#48-observability-with-opentelemetry)) or Serilog.

---

## 2.10 Validation

**Purpose.** Never trust input. Until .NET 10, Minimal APIs had no built-in validation and everyone wrote a filter or added a library.

```csharp
public sealed record NewCustomer(
    [Required, StringLength(80, MinimumLength = 2)] string Name,
    [Required, EmailAddress] string Email,
    [Range(18, 130)] int Age,
    NewAddress Address) : IValidatableObject                       // nested objects are validated as well
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (Address.Country == "GB" && string.IsNullOrEmpty(Address.PostCode))   // a cross-field rule
            yield return new ValidationResult("PostCode is required in GB.", [nameof(Address)]);
    }
}

public sealed record NewAddress([Required, Length(2, 2)] string Country, string? PostCode);

builder.Services.AddValidation();                 // 🆕 .NET 10: a source generator finds your endpoint types
var app = builder.Build();

app.MapPost("/customers", (NewCustomer input) => TypedResults.Ok(input));   // invalid ⇒ 400 before your code runs
app.MapGet("/customers", ([Range(1, 100)] int size = 20) => size);          // simple parameters too
app.MapPost("/import", (NewCustomer input) => "raw").DisableValidation();   // opt out
```

The answer to bad input is a standard ProblemDetails body:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": { "Title": ["The field Title must be a string with a minimum length of 2 and a maximum length of 200."] }
}
```

🆕 **.NET 11: asynchronous rules**, for checks that need I/O:

```csharp
public sealed class UniqueEmailAttribute : AsyncValidationAttribute         // 🆕 .NET 11
{
    protected override ValidationResult? IsValid(object? value, ValidationContext context) =>
        throw new NotSupportedException("Use the asynchronous validation APIs.");

    protected override async Task<ValidationResult?> IsValidAsync(
        object? value, ValidationContext context, CancellationToken ct)
    {
        var users = context.GetRequiredService<IUserDirectory>();
        return value is string email && await users.ExistsAsync(email, ct)
            ? new ValidationResult("That email is already registered.")
            : ValidationResult.Success;
    }
}
```

**How it works.** `AddValidation()` triggers a source generator that finds the types used by your endpoints and emits validation code, so there's no reflection and it works with AOT. Order: property attributes, then type-level attributes, then `IValidatableObject`. Controllers with `[ApiController]` have validated DataAnnotations automatically for years.

| Kind of rule | Where |
|---|---|
| Shape: required, length, range, format | Attributes on the request record |
| Cross-field: end after start | `IValidatableObject` |
| Needs the database: unique, exists | Async attribute (11), or the handler/service |
| Business invariant: can't ship an unpaid order | Domain code. Must hold whoever calls it |

**Pitfalls.**
- The generator only sees types in the assembly that calls `AddValidation()`. Request types in another project need an extension method *there* that calls it.
- `[Required]` on an `int` never fails: a missing value becomes 0. Use `int?` with `[Required]`, a `required` member, or `[Range]`.
- "Is this name free?" followed by an insert is a race. Keep the **unique index** as the real guarantee and treat the check as a friendlier message.

**Mentor tip.** FluentValidation is still a good choice when rules are complex or conditional; call it from an endpoint filter. Don't use two systems in one app.

---

## 2.11 Error handling and ProblemDetails

**Purpose.** One consistent error format (RFC 9457 `application/problem+json`), no stack traces to strangers, and no `try/catch` in every endpoint.

```csharp
builder.Services.AddProblemDetails(o => o.CustomizeProblemDetails = ctx =>
    ctx.ProblemDetails.Extensions["service"] = "shop-api");
builder.Services.AddExceptionHandler<DomainExceptionHandler>();   // tried in registration order

var app = builder.Build();
app.UseExceptionHandler();      // exceptions  → ProblemDetails
app.UseStatusCodePages();       // empty 4xx   → ProblemDetails
```

Map your own exceptions with `IExceptionHandler`:

```csharp
public sealed class OutOfStockException(string sku) : Exception($"'{sku}' is out of stock.");

public sealed class DomainExceptionHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not OutOfStockException) return false;      // let the next handler (or the 500) have it

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problems.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            Exception = exception,
            ProblemDetails = { Title = "Out of stock", Detail = exception.Message, Status = 409 },
        });
    }
}
```

**How it works.** An unhandled exception reaches the exception middleware; it asks each `IExceptionHandler` in order; if all return `false` the client gets a 500 with a generic title and a `traceId`, and the exception is logged. In Development you see the developer exception page instead unless you call `UseExceptionHandler()` yourself. 🆕 .NET 10: exceptions that a handler *did* handle are no longer logged as errors by the middleware; use `SuppressDiagnosticsCallback` to change that.

| Situation | Do |
|---|---|
| Expected outcome (not found, conflict) | **Return** a result |
| A deep layer can't continue and the caller can't help | Throw a domain exception, map it once |
| Bug | Let it become a 500; fix it |
| Client went away (`OperationCanceledException`) | Ignore |

**Pitfalls.** Catching `Exception` and returning 200 with `{ "success": false }` breaks every client library, retry policy and dashboard. Putting `ex.Message` in the response leaks table names and paths.

**Mentor tip.** The `traceId` in the response is the same one that's in your logs. Teach support to ask for it.

---

## 2.12 EF Core basics

**Purpose.** Work with rows as C# objects, write queries in LINQ, and let the library do SQL, parameters and mapping. (LINQ itself: [`04`](./04-csharp-modern-syntax.md).)

**The model** is plain classes:

```csharp
public sealed class Customer
{
    public int Id { get; set; }                             // "Id" or "CustomerId" ⇒ primary key by convention
    public required string Name { get; set; }
    public List<Order> Orders { get; } = [];                // one customer → many orders
}

public sealed class Order
{
    public int Id { get; set; }
    public DateTime PlacedAtUtc { get; set; }
    public OrderStatus Status { get; set; }
    public int CustomerId { get; set; }                     // foreign key by convention
    public Customer? Customer { get; set; }                 // navigation (null until loaded)
    public List<OrderLine> Lines { get; } = [];
    public List<Tag> Tags { get; } = [];                    // many-to-many: EF makes the join table
}

public sealed class OrderLine
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public required string Sku { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

public sealed class Tag { public int Id { get; set; } public required string Name { get; set; } public List<Order> Orders { get; } = []; }
public enum OrderStatus { New, Paid, Shipped, Cancelled }
```

**The context** is one unit of work: a set of tables plus a change tracker:

```csharp
public sealed class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<Customer>().Property(c => c.Name).HasMaxLength(100);
        model.Entity<Order>(order =>
        {
            order.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);   // store 'Paid', not 1
            order.HasIndex(o => new { o.CustomerId, o.PlacedAtUtc });
            order.HasMany(o => o.Lines).WithOne().HasForeignKey(l => l.OrderId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}

builder.Services.AddDbContext<ShopDb>(options =>            // registered as Scoped: one per request
    options.UseSqlite(builder.Configuration.GetConnectionString("Shop")));
```

**CRUD:**

```csharp
// Create: one SaveChanges = one transaction; the graph is inserted in the right order
var ada = new Customer { Name = "Ada" };
ada.Orders.Add(new Order { PlacedAtUtc = DateTime.UtcNow, Lines = { new OrderLine { Sku = "KB-1", Quantity = 1, UnitPrice = 79m } } });
db.Customers.Add(ada);
await db.SaveChangesAsync(ct);                              // ada.Id is filled in now

// Read
var order = await db.Orders.Include(o => o.Lines).FirstAsync(o => o.CustomerId == ada.Id, ct);

// Update: change the tracked object, then save. No Update() call needed.
order.Status = OrderStatus.Paid;
await db.SaveChangesAsync(ct);                              // UPDATE "Orders" SET "Status" = 'Paid' WHERE "Id" = …

// Delete
db.Orders.Remove(order);
await db.SaveChangesAsync(ct);

// Set-based, without loading anything (.NET 7+). Runs immediately and bypasses the change tracker.
await db.Orders.Where(o => o.Status == OrderStatus.New && o.PlacedAtUtc < DateTime.UtcNow.AddDays(-30))
               .ExecuteDeleteAsync(ct);
```

**How it works.** A LINQ query on a `DbSet` is an *expression tree* that the provider translates into SQL. Loaded entities are **tracked**: EF keeps a snapshot, compares it in `SaveChanges`, and sends only the changed columns, all inside one transaction.

**Pitfalls.**
- **One `DbContext` per request, never shared between threads.** `Task.WhenAll` over two queries on the same context throws. Use `IDbContextFactory<T>` when you need parallel work.
- Forgetting `await` or `SaveChangesAsync`: nothing is stored and nothing complains.
- `ExecuteUpdateAsync`/`ExecuteDeleteAsync` don't update entities that are already loaded.
- SQLite is great for learning but can't sort or compare `DateTimeOffset` in SQL, and stores `decimal` as text. Test with the database you deploy on.

**Mentor tips.** `DbContext` already *is* a unit of work and `DbSet` a repository. Wrapping them in a generic `IRepository<T>` usually hides projections and `Include`, the features you need most. Extract a query class when a query is reused, not before.

---

## 2.13 Relationships and migrations

**Relationships** follow from navigation properties and foreign keys:

| Shape | Classes | Database |
|---|---|---|
| One-to-many | `Customer.Orders` + `Order.CustomerId` | FK on the "many" side |
| Many-to-many | `Order.Tags` + `Tag.Orders` | A join table that EF creates |
| One-to-one | `User.Profile` + `Profile.UserId` | Unique FK |
| Owned/complex value | `order.ComplexProperty(o => o.Address)` | Columns in the same table (or JSON) |

A required relationship (`int CustomerId`) cascades on delete by default; an optional one (`int? CustomerId`) sets null.

**Migrations** are version control for the schema:

```bash
dotnet tool install --local dotnet-ef --create-manifest-if-needed    # once
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet ef migrations add AddOrderStatus      # diff model ↔ snapshot → C# file with Up/Down
dotnet ef database update                    # apply locally
dotnet ef migrations script --idempotent -o migrate.sql     # for production, reviewable
```

🆕 EF Core 11 can do both steps at once: `dotnet ef database update AddOrderStatus --add`.

**How it works.** The snapshot file in your project holds the last known model. `migrations add` compares it with the current one. The database's `__EFMigrationsHistory` table remembers which migrations ran.

**Pitfalls.**
- **Read the generated migration.** Renaming a property can become *drop column + add column*, which deletes data. Change it to `RenameColumn`.
- `Database.Migrate()` at startup is handy in development. In production it means the web app needs schema-changing rights and a bad migration stops every instance. Run a script or a bundle (`dotnet ef migrations bundle`) as a deployment step.
- Two branches adding migrations: 🆕 EF Core 11 records the latest migration id in the snapshot, so you get a merge conflict instead of a silent mess.
- `EnsureCreated()` and migrations don't mix.

**Mentor tip.** For zero-downtime deployments use *expand and contract*: add the new column (old code keeps working) → deploy code that writes both → backfill → remove the old column in a later release.

---

## 2.14 `async` and `CancellationToken` in a web app

**Purpose.** A thread waiting for the database serves nobody. With `await` it goes back to the pool and serves another request. (Mechanics: [`04`](./04-csharp-modern-syntax.md).)

```csharp
app.MapGet("/orders/count", (ShopDb db, CancellationToken ct) => db.Orders.CountAsync(ct));      // ✅
app.MapGet("/orders/bad",   (ShopDb db) => db.Orders.CountAsync().Result);                      // ❌ blocks a thread
```

- `ct` is triggered when the **client disconnects**. Pass it to everything: EF Core, `HttpClient`, streams.
- Don't pass it to work that must finish once started (charging a card, then recording it).
- `.Result`, `.Wait()` and `Thread.Sleep` cause **thread-pool starvation**: low CPU, soaring response times, everything times out at once.
- `Task.Run` around a database call in an endpoint gains nothing; you're already on a pool thread.
- `async void` can crash the process. The only acceptable return types are `Task`/`ValueTask`.

🆕 .NET 11 compiles much of ASP.NET Core with *runtime async* (the runtime rather than the compiler suspends methods). Your code doesn't change.

---

## 2.15 Thinking in endpoints (requirement → API)

The step beginners skip. Requirement: *"Customers can see their orders and cancel one that hasn't shipped."*

1. **Find the resources.** `orders`. "Cancel" is a state change, not a resource.
2. **Write the contract first.**

   | Method + path | Success | Failures |
   |---|---|---|
   | `GET /orders?page=1` | 200, a page | 401 |
   | `GET /orders/{id}` | 200 | 401, 404 |
   | `POST /orders/{id}/cancel` | 204 | 401, 404, 409 already shipped |

3. **Decide who may do it.** "Their orders": filter by the user id *from the token*, in the query itself.
4. **Model input and output records**, separate from entities.
5. **Write the handler**: load → check → change → save → return a result.
6. **Ask the awkward questions.** Two cancels at once (concurrency)? Called twice (idempotent)? 10,000 orders (paging)? Client retry after a timeout?
7. **Test the contract** over HTTP: happy path, someone else's order, already shipped.

```csharp
orders.MapPost("/{id:int}/cancel", async Task<Results<NoContent, NotFound, ProblemHttpResult>> (
    int id, ClaimsPrincipal user, ShopDb db, CancellationToken ct) =>
{
    var order = await db.Orders.SingleOrDefaultAsync(o => o.Id == id && o.CustomerId == user.GetUserId(), ct);
    if (order is null) return TypedResults.NotFound();
    if (order.Status == OrderStatus.Shipped)
        return TypedResults.Problem("The order has already shipped.", statusCode: 409);
    order.Status = OrderStatus.Cancelled;
    await db.SaveChangesAsync(ct);
    return TypedResults.NoContent();
});
```

---

# 3. Tier 2 — Important

## 3.1 EF Core querying: tracking, projections and N+1

**Purpose.** EF Core is rarely slow; the queries we write by accident are.

### `IQueryable`: nothing runs until you ask

```csharp
IQueryable<Order> query = db.Orders.AsNoTracking();                  // nothing has run yet
if (summaries.Count > 0) query = query.Where(o => o.Status == OrderStatus.Paid);
Console.WriteLine(query.ToQueryString());                            // see the SQL
var total = await query.CountAsync(ct);                              // runs now
```

`ToListAsync`, `FirstAsync`, `CountAsync`, `AnyAsync` and `await foreach` execute the query. Everything before that only builds it. Calling `ToList()` too early means the remaining filters run in memory, over the whole table.

### Tracking

```csharp
var tracked = await db.Orders.FirstAsync(ct);                        // tracked: EF keeps a snapshot
var plain = await db.Orders.AsNoTracking().FirstAsync(ct);           // read-only: less memory, no snapshot
Console.WriteLine(db.Entry(tracked).State);                          // Unchanged
tracked.Status = OrderStatus.Shipped;
Console.WriteLine(db.Entry(tracked).State);                          // Modified
Console.WriteLine(db.Entry(plain).State);                            // Detached
```

Use `AsNoTracking()` when you return entities you won't change. Projections to records aren't tracked anyway.

### The N+1 problem

```csharp
// ❌ N+1: one query for the orders, then one more PER order
var orders = await db.Orders.ToListAsync(ct);
foreach (var o in orders)
    await db.Entry(o).Collection(x => x.Lines).LoadAsync(ct);

// ✅ Eager loading: everything in one query (or two, with AsSplitQuery)
var withLines = await db.Orders.Include(o => o.Lines).AsSplitQuery().ToListAsync(ct);

// ✅✅ Projection: only the columns you need, no entities, no tracking
var summaries = await db.Orders
    .OrderByDescending(o => o.Id)
    .Select(o => new OrderSummary(o.Id, o.Customer!.Name, o.Lines.Sum(l => l.Quantity)))
    .Take(20)
    .ToListAsync(ct);
```

With 100 orders the first version makes 101 round trips. On localhost you don't notice; with 2 ms of network latency it's 200 ms of pure waiting.

| Tool | Use when |
|---|---|
| `Select` projection | **Default for reads** |
| `Include` | You need the entities themselves, to change them |
| `AsSplitQuery()` | Including two or more collections (one JOIN would multiply rows: "cartesian explosion") |
| Lazy-loading proxies | Avoid in web apps: a property access that silently hits the database |

**Paging.** `Skip/Take` needs an `OrderBy` with a unique tie-breaker, otherwise pages overlap. For deep pages use *keyset* paging: `Where(o => o.Id < lastSeenId).OrderByDescending(o => o.Id).Take(20)`, which uses the index rather than reading and discarding rows.

**Raw SQL, safely:**

```csharp
var name = "Ada'; DROP TABLE Customers;--";
var safe = await db.Customers.FromSql($"SELECT * FROM Customers WHERE Name = {name}").ToListAsync(ct);   // a parameter
```

`FromSql` turns interpolation holes into parameters. `FromSqlRaw` with your own string concatenation is a SQL injection.

**Pitfalls.** `Contains` on an un-indexed text column scans the table. `Count()` on every request of a big table is expensive. A C# method EF can't translate throws at runtime, so test queries against a real database.

**Mentor tip.** Switch on SQL logging and *count the queries per request* while you develop. It's the cheapest performance tool there is.

---

## 3.2 EF Core concurrency and transactions

**Purpose.** Ada and Grace open the same order. Both save. Without protection the last write wins and the first is lost without a trace.

**Optimistic concurrency:** keep a version, and make the update conditional on it.

```csharp
builder.Property(o => o.Version).IsConcurrencyToken();          // you increment it (any database)
public byte[] RowVersion { get; set; } = [];                    // SQL Server: + .IsRowVersion(), database does it
```

`SaveChanges` then issues `UPDATE … WHERE Id = @id AND Version = @original`. Zero rows affected ⇒ `DbUpdateConcurrencyException`, which you turn into a **409** (or 412 when you use `ETag`/`If-Match`; see exercise 14). A complete version is in [§7](#7-complete-mini-project-walkthrough).

**The step people miss:** the *client* must send back the version it saw. If you load the row and save it within one request, you only detect conflicts in those few milliseconds.

**Transactions.** One `SaveChanges` is already atomic. You need an explicit one for several statements together:

```csharp
await using var tx = await db.Database.BeginTransactionAsync(ct);
await db.Orders.Where(o => o.Status == OrderStatus.New)
               .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, OrderStatus.Paid), ct);
db.Customers.Add(new Customer { Name = "Grace" });
await db.SaveChangesAsync(ct);
await tx.CommitAsync(ct);                                            // both, or neither
```

**Pitfalls.**
- With SQL Server's `EnableRetryOnFailure`, wrap manual transactions in `db.Database.CreateExecutionStrategy().ExecuteAsync(...)`, or you get an exception.
- Don't call another service over HTTP inside a transaction: locks are held while you wait.
- "Save the order and publish a message" can't be one transaction. Store the message in the same database and send it afterwards: the **outbox pattern**.

---

## 3.3 OpenAPI

**Purpose.** A machine-readable description of your API: docs, client generation (TypeScript, C#), contract tests.

```csharp
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "Shop API";
        document.Info.Version = "1.0";
        return Task.CompletedTask;
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                    // /openapi/v1.json
    app.MapOpenApi("/openapi/{documentName}.yaml");      // 🆕 .NET 10: YAML too
    app.MapScalarApiReference();         // UI at /scalar (package Scalar.AspNetCore)
}

app.MapGet("/products/{id:int}", ProductHandlers.Get)
   .WithName("GetProduct")
   .WithTags("Products");
```

**How it works.** The generator reads endpoint metadata: route, parameter types, validation attributes and the `Results<…>` return type. 🆕 .NET 10 also reads XML comments when `<GenerateDocumentationFile>` is on, for named methods but not for lambdas:

```csharp
/// <summary>Gets one product.</summary>
/// <param name="id">The product id.</param>
/// <response code="404">No product has that id.</response>
public static Results<Ok<Product>, NotFound> Get(int id, IProductStore store) =>
    store.Find(id) is { } p ? TypedResults.Ok(p) : TypedResults.NotFound();
```

🆕 The default document version is 3.1 in .NET 10 and **3.2 in .NET 11**. If a client generator can't read it yet, pin it: `options.OpenApiVersion = OpenApiSpecVersion.OpenApi3_1`.

**Pitfalls.** Swashbuckle left the templates in .NET 9; tutorials with `AddSwaggerGen()` need that package. `Results.Ok(x)` hides the type. Publishing the document in production is a decision, not a default: it's a map of your API.

**Mentor tip.** With the package `Microsoft.Extensions.ApiDescription.Server` the document is written at build time. Commit it, and API changes show up in code review.

---

## 3.4 Authentication vs authorization

| | **Authentication** (AuthN) | **Authorization** (AuthZ) |
|---|---|---|
| Question | Who are you? | May you do this? |
| Middleware | `UseAuthentication()` | `UseAuthorization()` |
| Result | `HttpContext.User`, a `ClaimsPrincipal` | Continue, or challenge/forbid |
| Failure | **401** (challenge) | **403** (forbid) |
| Configured by | *Schemes*: JWT bearer, cookies, OpenID Connect | *Policies*: roles, claims, requirements |

**Vocabulary.** A **claim** is a statement about the user (`sub=42`, `role=Manager`). An **identity** is a set of claims from one source; the **principal** is the user. A **scheme** is a named way of authenticating; the *default* scheme is used when you don't name one.

Which one should you use?

| Client | Use |
|---|---|
| Server-rendered app (Razor Pages, MVC, Blazor) | Cookie, usually after an OpenID Connect login |
| SPA on the same site | **Cookie** too (`HttpOnly`); often through a small backend-for-frontend |
| Mobile app, other services | Bearer tokens (JWT) from an identity provider |
| Partner server | OAuth client credentials, or an API key over HTTPS |

> **Mentor tip:** don't build your own identity provider for a real product. Use Entra ID, Keycloak, Auth0, Duende IdentityServer or similar, or at minimum ASP.NET Core Identity. The mini project issues its own tokens so that you see every part.

---

## 3.5 JWT bearer authentication

**Purpose.** The API can verify who calls it without a session store: the token itself is signed.

```
header . payload . signature        ← three Base64Url parts. ENCODED, NOT ENCRYPTED: anyone can read them
{"alg":"RS256"} . {"iss":"…","aud":"shop-api","sub":"42","exp":1798000000} . <signature>
```

With an identity provider, this is all you need:

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = "https://login.example.com";   // keys are downloaded from here and rotated for you
        options.Audience = "shop-api";                     // tokens issued for other APIs are rejected
        options.MapInboundClaims = false;                  // keep the short claim names: sub, name, role
    });
```

The handler validates the **signature, issuer, audience and lifetime** on every request. If you issue tokens yourself, look at `AuthSetup.cs` and `TokenService.cs` in [§7](#7-complete-mini-project-walkthrough).

For local testing the SDK can mint tokens: `dotnet user-jwts create --name ada --role Manager`.

**Pitfalls.**
- **Never turn off `ValidateIssuer`, `ValidateAudience` or `ValidateLifetime`** to "make it work". It's the most copied bad snippet on the web.
- With a symmetric key (HS256), everyone who can *verify* can also *create* tokens. Use asymmetric keys across services. An HS256 key needs at least 256 bits of real randomness and must come from user secrets or a vault, never from source code.
- `sub` appears as a long `ClaimTypes.NameIdentifier` URL unless you set `MapInboundClaims = false`.
- A JWT can't be revoked before it expires. Keep access tokens short (5–30 minutes) and use refresh tokens.
- Tokens in `localStorage` can be stolen by any XSS. In browsers, prefer `HttpOnly` cookies.
- Default clock skew is 5 minutes, so "expired" tokens still work for a while.

**Debugging a 401:** look at the `WWW-Authenticate` response header first; it usually says why (`invalid_token`, "The audience … is invalid"). Then set the log level of `Microsoft.AspNetCore.Authentication` to `Debug`.

---

## 3.6 Cookies and ASP.NET Core Identity

**Cookie authentication.** After login, the user's claims are stored in an encrypted, signed cookie that the browser sends automatically:

```csharp
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.HttpOnly = true;                             // JavaScript can't read it
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;    // HTTPS only
        options.Cookie.SameSite = SameSiteMode.Lax;                 // not sent on cross-site POSTs
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });
```

🆕 .NET 10: for endpoints known to be APIs (`TypedResults`, JSON, `[ApiController]`) the cookie handler returns 401/403 instead of redirecting to a login page.

**ASP.NET Core Identity** is the user *store*: registration, password hashing, lockout, email confirmation, two-factor, external logins and, 🆕 .NET 10, **passkeys**.

```csharp
builder.Services.AddDbContext<AccountsDb>(o => o.UseSqlite("Data Source=accounts.db"));
builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<AccountsDb>();

var app = builder.Build();
app.MapGroup("/account").MapIdentityApi<IdentityUser>();     // /register, /login, /refresh, /manage/2fa …
```

| | Cookie auth | Identity |
|---|---|---|
| Is | A scheme: how the browser proves who it is | User management, on top of cookies/tokens |
| Stores users? | No | Yes, usually through EF Core |

**CSRF.** Cookies are sent automatically, also when an evil site submits a form to you. Protections: `SameSite`, antiforgery tokens, and 🆕 .NET 11 **automatic CSRF protection**: `WebApplication` checks the browser's `Sec-Fetch-Site`/`Origin` headers and rejects cross-site **form** posts with 400, without any setup. It doesn't reject a JSON endpoint that ignores forms, so keep `SameSite` and a strict CORS policy too. Bearer tokens in an `Authorization` header aren't sent automatically and aren't affected.

**Pitfall.** Cookies are encrypted with **Data Protection** keys. In containers these keys disappear on restart, and every instance has different ones: users are logged out at random. Persist them (`AddDataProtection().PersistKeysTo…`) in shared storage.

---

## 3.7 Authorization policies

**Purpose.** Keep rules such as "managers in sales can refund" in one named place, not scattered in `if (user.IsInRole(...))`.

```csharp
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build())   // secure by default
    .AddPolicy("CanRefund", p => p.RequireRole("Manager").RequireClaim("department", "sales"))
    .AddPolicy("Adult", p => p.AddRequirements(new MinimumAge(18)));
builder.Services.AddSingleton<IAuthorizationHandler, MinimumAgeHandler>();

var app = builder.Build();
app.MapPost("/refunds", () => "ok").RequireAuthorization("CanRefund");
app.MapGet("/public", () => "hi").AllowAnonymous();          // the explicit opt-out
```

A custom requirement is a data class plus a handler:

```csharp
public sealed record MinimumAge(int Years) : IAuthorizationRequirement;

public sealed class MinimumAgeHandler(TimeProvider clock) : AuthorizationHandler<MinimumAge>
{
    protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, MinimumAge requirement)
    {
        if (DateOnly.TryParse(context.User.FindFirstValue("birthdate"), out var born) &&
            born.AddYears(requirement.Years) <= DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime))
            context.Succeed(requirement);
        return Task.CompletedTask;           // not calling Succeed = not allowed
    }
}
```

**Resource-based authorization** answers "may Ada edit *this* document?". A policy on the route can't know that: the document must be loaded first.

```csharp
public sealed record OwnerRequirement : IAuthorizationRequirement;

public sealed class OwnerHandler : AuthorizationHandler<OwnerRequirement, Document>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, OwnerRequirement requirement, Document doc)
    {
        if (doc.OwnerId == context.User.FindFirstValue("sub")) context.Succeed(requirement);
        return Task.CompletedTask;
    }
}

app.MapDelete("/documents/{id:int}", async Task<Results<NoContent, NotFound, ForbidHttpResult>> (
    int id, ClaimsPrincipal user, IAuthorizationService auth, DocumentStore store) =>
{
    if (store.Find(id) is not { } doc) return TypedResults.NotFound();
    var result = await auth.AuthorizeAsync(user, doc, new OwnerRequirement());      // is it YOUR document?
    if (!result.Succeeded) return TypedResults.Forbid();
    store.Remove(id);
    return TypedResults.NoContent();
});
```

**How it works.** All *requirements* in a policy must succeed (AND). Several handlers for the same requirement are alternatives (OR). `context.Fail()` vetoes whatever the others say.

**Pitfalls.**
- **Forgetting the ownership check** is the most common API vulnerability (IDOR/BOLA): `/orders/43` returns someone else's order because you only checked that the caller is logged in.
- The fallback policy applies to endpoints that have no authorization metadata, health checks and OpenAPI included.
- `RequireRole` looks at the configured role claim type. If roles are in the token but ignored, set `RoleClaimType`.

**Mentor tips.** Set a fallback policy: forgetting an attribute then means "locked", not "open". Put ownership in the query (`Where(o => o.OwnerId == userId)`) when it's that simple, and answer 404 rather than 403 when even the existence is private.

---

## 3.8 CORS

**Purpose.** Browsers stop JavaScript on `https://app.example.com` from reading responses from `https://api.example.com` unless the API allows it. CORS is that permission.

```csharp
builder.Services.AddCors(o => o.AddPolicy("spa", p => p
    .WithOrigins("https://app.example.com")          // scheme + host + port, no trailing slash
    .WithMethods("GET", "POST", "PUT", "DELETE")
    .WithHeaders("authorization", "content-type")));

var app = builder.Build();
app.UseCors("spa");
```

**How it works.** For "non-simple" requests (JSON, `Authorization` header, PUT/DELETE) the browser first sends an `OPTIONS` **preflight**. The middleware answers it; then the real request follows.

**Pitfalls.**
- **CORS protects the browser's user, not your API.** curl, Postman and servers ignore it. It isn't authentication.
- For a disallowed origin the endpoint *still runs* on simple requests; the browser just hides the answer.
- `AllowAnyOrigin()` with `AllowCredentials()` is invalid. `SetIsOriginAllowed(_ => true)` with credentials opens your API to every website.
- A trailing slash in the origin (`https://app.example.com/`) never matches.
- "CORS error" in the console is often a hidden 500 or 401. Check the network tab.

**Mentor tip.** The best CORS configuration is none: serve the SPA and the API from the same origin, or use a dev proxy (Vite's `server.proxy`) locally.

---

## 3.9 Calling other services: `HttpClientFactory` and resilience

**Purpose.** `new HttpClient()` per call exhausts sockets; one static client forever ignores DNS changes. And networks fail.

```csharp
public sealed record Rate(string Currency, decimal Value);

public sealed class RatesClient(HttpClient http)
{
    public async Task<Rate?> GetAsync(string currency, CancellationToken ct)
    {
        using var response = await http.GetAsync($"rates/{Uri.EscapeDataString(currency)}", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Rate>(ct);
    }
}

builder.Services.AddHttpClient<RatesClient>(http =>
{
    http.BaseAddress = new Uri("https://rates.example.com/");      // the trailing slash matters
})
.AddStandardResilienceHandler();                                   // rate limit → total timeout → retry → breaker → attempt timeout
```

**How it works.** The factory pools and recycles the underlying handlers (every 2 minutes by default) and gives you cheap `HttpClient` instances around them. `AddStandardResilienceHandler()` (package `Microsoft.Extensions.Http.Resilience`, built on Polly) adds these defaults:

| Strategy | Default | Protects against |
|---|---|---|
| Total timeout | 30 s | Hanging forever, retries included |
| Retry | 3, exponential with jitter | Brief faults (5xx, 408, 429, network) |
| Circuit breaker | Opens at a 10 % failure rate (min. 100 calls in 30 s) | Hammering a service that's down |
| Attempt timeout | 10 s | One slow attempt |

**Pitfalls.**
- **A timeout is not a failure; it's "I don't know".** The story: [§8.7](#87-customers-are-charged-twice).
- **Retrying a POST may do it twice.** Call `options.Retry.DisableForUnsafeHttpMethods()` or send an idempotency key (exercise 20).
- A typed client is transient: inject it into a singleton and you've captured one handler forever. Use `IHttpClientFactory` there.
- `BaseAddress` without a trailing slash drops the last path segment, and a leading `/` in the relative path drops the whole base path.
- Never build a URL to call from user input without an allow-list (SSRF).

**Mentor tip.** Test typed clients with a stub `HttpMessageHandler` (exercise 21), not by mocking `HttpClient`.

---

## 3.10 Background services

**Purpose.** Work that shouldn't make the user wait: emails, imports, clean-up, polling.

```csharp
public sealed class EmailWorker(
    Channel<EmailJob> queue, IServiceScopeFactory scopes, ILogger<EmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await using var scope = scopes.CreateAsyncScope();       // a worker is a singleton: make a scope
                var sender = scope.ServiceProvider.GetRequiredService<EmailSender>();
                logger.LogInformation("Sending to {To} via {Sender}", job.To, sender.Describe());
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Email to {To} failed", job.To);     // one bad job must not stop the host
            }
        }
    }
}

builder.Services.AddSingleton(Channel.CreateBounded<EmailJob>(new BoundedChannelOptions(500)
{
    FullMode = BoundedChannelFullMode.Wait,          // back-pressure instead of unbounded memory
}));
builder.Services.AddHostedService<EmailWorker>();

var app = builder.Build();
app.MapPost("/emails", async (EmailJob job, Channel<EmailJob> queue, CancellationToken ct) =>
{
    await queue.Writer.WriteAsync(job, ct);
    return TypedResults.Accepted((string?)null);     // 202: "I'll do it", not "I did it"
});
```

For a schedule, use `PeriodicTimer` in the same kind of class:

```csharp
using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
while (await timer.WaitForNextTickAsync(stoppingToken)) await CleanUpAsync(stoppingToken);
```

**How it works.** The host starts every `IHostedService` and signals `stoppingToken` on shutdown, then waits 30 seconds by default.

**Pitfalls.**
- **An unhandled exception in `ExecuteAsync` stops the whole application** (since .NET 6). Catch per item.
- The worker is a singleton: create a scope for a `DbContext`.
- **Don't fire and forget** with `_ = Task.Run(...)` in an endpoint: the request's scoped services are disposed under it, exceptions vanish, and shutdown kills it.
- An in-memory queue is lost on restart. If the job matters, use a database table/outbox, Hangfire, Quartz.NET, or a broker.
- With three instances your timer runs three times.

**Mentor tip.** `dotnet new worker` makes a process with no HTTP at all, with the same DI, config and logging. Move heavy work there when it starts to compete with requests.

---

## 3.11 Caching: output cache and `HybridCache`

| | **Output cache** | **`HybridCache`** | **`IMemoryCache`** |
|---|---|---|---|
| Stores | Whole HTTP responses | Any value, by key | Any value, by key |
| Where | Memory (Redis optional) | Memory **+** distributed (Redis…) | Memory of one instance |
| Stampede protection | Yes | **Yes** | No |
| Invalidate by tag | Yes | Yes | No |

```csharp
builder.Services.AddOutputCache(o => o.AddPolicy("catalog", p => p
    .Expire(TimeSpan.FromMinutes(1)).SetVaryByQuery("page", "size").Tag("products")));

var app = builder.Build();
app.UseOutputCache();
app.MapGet("/products", (IProductStore store) => store.All()).CacheOutput("catalog");
app.MapPost("/products", async (CreateProduct p, IProductStore store, IOutputCacheStore cache, CancellationToken ct) =>
{
    var created = store.Add(p.Name, p.Price);
    await cache.EvictByTagAsync("products", ct);     // the list just changed
    return TypedResults.Created($"/products/{created.Id}", created);
});
```

```csharp
builder.Services.AddHybridCache(o => o.DefaultEntryOptions = new HybridCacheEntryOptions
{
    Expiration = TimeSpan.FromMinutes(10),              // distributed (Redis) lifetime, if one is registered
    LocalCacheExpiration = TimeSpan.FromMinutes(1),     // in-process lifetime
});

app.MapGet("/customers/{id:int}/summary", async (int id, HybridCache cache, ShopDb db, CancellationToken ct) =>
    await cache.GetOrCreateAsync(
        $"customer-summary:{id}",
        async token => await db.Orders.CountAsync(o => o.CustomerId == id, token),   // runs once, even for 100 callers
        tags: ["orders"],
        cancellationToken: ct));
// later: await cache.RemoveByTagAsync("orders");
```

**How it works.** *Stampede*: a popular entry expires, 500 requests miss at once, 500 identical queries hit the database. `HybridCache` lets the first one compute while the others wait. It's the package `Microsoft.Extensions.Caching.Hybrid`; register an `IDistributedCache` and it becomes the second level automatically.

**Pitfalls.**
- By default output caching skips authenticated requests, responses that set cookies, and non-200s. Overriding that is how users see each other's data.
- Every input that changes the result belongs in the key: tenant, language, page.
- Cache records, not tracked EF entities.
- `HybridCache` tag removal is logical and doesn't reach the *local* memory of other instances at once; keep the local lifetime short.

**Mentor tip.** First make the query fast. Then cache what's read often, changes seldom, and may be a minute old. Browser/CDN caching (`Cache-Control`, `ETag`) is cheaper still.

---

## 3.12 Rate limiting

**Purpose.** Stop one client, by accident or on purpose, from using everything. Essential on login and other expensive endpoints.

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;      // the default is 503
    options.AddPolicy("per-user", http => RateLimitPartition.GetTokenBucketLimiter(
        http.User.FindFirstValue("sub") ?? http.Connection.RemoteIpAddress?.ToString() ?? "anon",
        _ => new TokenBucketRateLimiterOptions
        {
            TokenLimit = 20, TokensPerPeriod = 10, ReplenishmentPeriod = TimeSpan.FromSeconds(10),
        }));
    options.OnRejected = (ctx, ct) =>
    {
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var after))
            ctx.HttpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(after.TotalSeconds)).ToString();
        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();
app.UseRateLimiter();
app.MapGet("/quotes", () => "…").RequireRateLimiting("per-user");
```

| Algorithm | Behaviour |
|---|---|
| Fixed window | N per minute; allows a burst at the window's edge |
| Sliding window | Smoother, a bit more bookkeeping |
| Token bucket | Steady rate + allowed bursts. A good default for APIs |
| Concurrency | At most N *at the same time* |

**Pitfalls.** The counters are **per instance**: 3 servers ⇒ 3× the limit. Behind a proxy every client has the proxy's IP unless forwarded headers are configured. A limiter without a partition is shared by everybody, so one abuser blocks all users. To partition by user, `UseRateLimiter()` must come after authentication.

**Mentor tip.** This protects against bugs and brute force, not against a real DDoS. That's a job for your CDN or gateway.

---

## 3.13 Health checks

**Purpose.** The orchestrator or load balancer needs to know: restart it? send it traffic?

```csharp
builder.Services.AddHealthChecks()
    .AddDbContextCheck<ShopDb>(tags: ["ready"])
    .AddCheck("disk", () => new DriveInfo(Path.GetPathRoot(Environment.CurrentDirectory)!).AvailableFreeSpace > 1_000_000_000
        ? HealthCheckResult.Healthy() : HealthCheckResult.Degraded("Low disk space"), tags: ["ready"]);

var app = builder.Build();
app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });     // process is up
app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = c => c.Tags.Contains("ready") });
```

| Probe | Question | On failure |
|---|---|---|
| **Liveness** | Is the process stuck? | Restarted |
| **Readiness** | Can it serve now? | Taken out of rotation, not restarted |

**Pitfall.** Checking the database in the *liveness* probe: the database hiccups and Kubernetes restarts all your healthy pods, making it worse. The default response is only `Healthy`/`Degraded`/`Unhealthy`; don't publish details to anonymous callers.

---

## 3.14 Endpoint filters (and MVC filters)

**Purpose.** Cross-cutting code that needs the endpoint's *arguments or result*, for some endpoints.

```csharp
public sealed class AuditFilter(ILogger<AuditFilter> logger) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        logger.LogInformation("Admin call {Path} by {User}",
            context.HttpContext.Request.Path, context.HttpContext.User.Identity?.Name);
        return await next(context);
    }
}

var admin = app.MapGroup("/admin").AddEndpointFilter<AuditFilter>();

admin.MapPost("/prices/{id:int}", (int id, decimal price) => TypedResults.Ok(new { id, price }))
    .AddEndpointFilter(async (ctx, next) =>
    {
        if (ctx.GetArgument<decimal>(1) < 0)                        // the handler's 2nd argument, already bound
            return TypedResults.Problem("Price can't be negative.", statusCode: 400);
        return await next(ctx);
    });
```

Filters nest like middleware: first added is outermost, and group filters wrap endpoint filters.

🆕 **.NET 11:** filters run even when parameter binding failed; the status code is already 400 and arguments may be default values. That lets you log or reshape binding errors, but check `context.HttpContext.Response.StatusCode` before trusting arguments.

In MVC the equivalents are attributes: `IAuthorizationFilter` → `IResourceFilter` → `IActionFilter` → `IExceptionFilter` → `IResultFilter`.

| | Middleware | Endpoint filter |
|---|---|---|
| Sees | Raw `HttpContext` | Bound arguments, the result object |
| Runs for | Every request | Chosen endpoints/groups |

**Pitfall.** `GetArgument<T>(1)` breaks when somebody reorders parameters. For generic filters look for an argument by type: `context.Arguments.OfType<T>().FirstOrDefault()`.

---

## 3.15 Integration testing with `WebApplicationFactory`

**Purpose.** Unit tests of a handler miss routing, binding, validation, auth and SQL, where most bugs are. An integration test sends real HTTP requests to your real app, in memory and without a port.

```csharp
public class SmokeTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_is_ok() =>
        Assert.Equal("Healthy", await factory.CreateClient().GetStringAsync("/health"));
}
```

**How it works.** It runs your `Program.cs` with `TestServer` instead of Kestrel. `ConfigureWebHost` lets you override settings and services *after* yours are registered. The complete factory, with a separate SQLite database and real migrations, is in [§7](#7-complete-mini-project-walkthrough).

| Dependency | In tests |
|---|---|
| Database | The real engine in a container (Testcontainers), or SQLite in-memory for small apps |
| External HTTP | Stub handler: `services.AddHttpClient<RatesClient>().ConfigurePrimaryHttpMessageHandler(() => stub)` |
| Time | `FakeTimeProvider` (`Microsoft.Extensions.TimeProvider.Testing`) |
| Login | Call the real login endpoint, or register a test authentication scheme |

**Pitfalls.**
- **Don't use the EF in-memory provider**: no transactions, no constraints, no SQL. Tests pass and production fails.
- Tests that share data and depend on order. Give every test its own user or ids.
- In .NET 10+ `Program` from top-level statements is public already; the old `public partial class Program;` line isn't needed.

**Mentor tip.** Aim for: many integration tests over HTTP, unit tests for real logic (pricing, parsing), and few mocks.

---

## 3.16 Organising a growing API

**Purpose.** Minimal APIs give you no structure. Without a decision, `Program.cs` reaches 2,000 lines.

```
Shop.Api/
├─ Program.cs                 # composition only
├─ Features/
│  ├─ Orders/                 # everything about orders together: "vertical slice"
│  │  ├─ OrderEndpoints.cs    # MapOrders(this IEndpointRouteBuilder app)
│  │  ├─ OrderContracts.cs    # request/response records
│  │  └─ OrderService.cs      # only when there's logic to share
│  └─ Products/…
├─ Data/                      # DbContext, entities, migrations
└─ Infrastructure/            # auth, error handling, HTTP clients
```

| Approach | Good for | Risk |
|---|---|---|
| Feature folders | Most APIs | Shared logic gets duplicated; extract it when it does |
| Layers (`Controllers/Services/Repositories`) | Teams used to it | One change touches five folders |
| Clean architecture (several projects) | Rich domain, long life | Ceremony if the domain is just CRUD |

**Mentor tips.** Start with one project and feature folders. Split projects when you need an enforced boundary, not in advance. A service class that only forwards to `DbContext` earns nothing.

---

# 4. Tier 3 — Advanced (expert territory)

## 4.1 Hosting, Kestrel and reverse proxies

**Purpose.** Know what stands between the internet and your handler.

```
Internet ─► CDN/WAF ─► load balancer / nginx / IIS / YARP (TLS ends here) ─► Kestrel ─► pipeline
```

The proxy speaks to Kestrel over plain HTTP, so your app sees `http://`, and the proxy's IP. **Forwarded headers** repair that:

```csharp
builder.Services.Configure<ForwardedHeadersOptions>(o =>
{
    o.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    o.KnownIPNetworks.Add(System.Net.IPNetwork.Parse("10.0.0.0/8"));    // trust only YOUR proxy network
});
// …and app.UseForwardedHeaders() first in the pipeline
```

Limits worth knowing:

```csharp
builder.WebHost.ConfigureKestrel(o =>
{
    o.Limits.MaxRequestBodySize = 10 * 1024 * 1024;                 // default ≈ 28.6 MB
    o.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(10);      // slow clients
    o.AddServerHeader = false;
});
```

**How it works.** Kestrel handles HTTP/1.1, HTTP/2 and HTTP/3 on top of `System.IO.Pipelines`. Each request gets an `HttpContext` from a pool, so **never keep an `HttpContext` after the request**: it'll be somebody else's. 🆕 .NET 10 returns idle pooled memory to the OS.

**Pitfalls.** Trusting `X-Forwarded-For` from anywhere lets clients invent their IP and defeat rate limits. `IHttpContextAccessor` in deep services couples them to HTTP; pass a `CurrentUser` value instead.

**Mentor tip.** `AddRequestTimeouts()` + `UseRequestTimeouts()` + `.WithRequestTimeout(...)` give an endpoint a server-side deadline. It works by cancelling the `CancellationToken`, one more reason to pass it along.

---

## 4.2 API versioning

**Purpose.** Change a public contract without breaking clients you can't redeploy. Uses the package `Asp.Versioning.Http`.

```csharp
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;                       // response header: api-supported-versions
    o.ApiVersionReader = new UrlSegmentApiVersionReader();
});

var app = builder.Build();
var products = app.NewVersionedApi("Products").MapGroup("/v{version:apiVersion}/products");
products.MapGet("/", () => "v1 shape").HasApiVersion(1);
products.MapGet("/", () => "v2 shape").HasApiVersion(2);
```

| Strategy | Example | Comment |
|---|---|---|
| URL segment | `/v2/products` | Visible, easy to route and cache. The usual choice |
| Query string | `?api-version=2` | Easy to add later |
| Header | `X-Api-Version: 2` | Clean URLs, invisible in links |

**Breaking:** removing/renaming a field, changing its type, adding a *required* input, changing the meaning of a status code. **Not breaking:** new optional inputs, new output fields (if clients ignore unknown ones).

**Mentor tip.** The best version is the one you never need: evolve by adding. If you own every client, you may not need versioning at all.

---

## 4.3 Server-Sent Events

**Purpose.** Push a stream of updates **server → browser** over a normal HTTP response: progress, prices, LLM tokens. 🆕 .NET 10 has it built in.

```csharp
app.MapGet("/prices/stream", (CancellationToken ct) =>
    TypedResults.ServerSentEvents(Prices(ct)));      // 🆕 .NET 10

static async IAsyncEnumerable<SseItem<PriceTick>> Prices([EnumeratorCancellation] CancellationToken ct)
{
    using var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
    for (var i = 1; await timer.WaitForNextTickAsync(ct); i++)
        yield return new SseItem<PriceTick>(new("KB-1", 70 + i % 5), "price") { EventId = i.ToString() };
}
```

In the browser: `new EventSource('/prices/stream').addEventListener('price', e => JSON.parse(e.data))`.

**How it works.** The response is `text/event-stream` and never "finishes". `EventSource` reconnects by itself and sends `Last-Event-ID`, so with an `EventId` you can resume where it left off.

| Need | Choose |
|---|---|
| One-way updates | **SSE** |
| Both directions, rooms, many clients | **SignalR** |
| Rarely changes | Polling. Don't be ashamed of it |

**Pitfalls.** Pass `eventType:` *or* yield `SseItem<T>`, not both: with both, the overload for plain values wins and your `SseItem` is itself serialized as the data. Proxies that buffer responses hide your events. `EventSource` can't send an `Authorization` header: use cookies, or `fetch` and read the stream. Always honour the cancellation token, or loops keep running for clients that left.

---

## 4.4 SignalR

**Purpose.** Two-way realtime messaging with reconnection, groups and typed calls, without writing WebSocket code.

```csharp
public interface IChatClient { Task Received(string user, string text); }        // methods the browser implements

[Authorize]
public sealed class ChatHub : Hub<IChatClient>
{
    public Task Join(string room) => Groups.AddToGroupAsync(Context.ConnectionId, room);

    public Task Send(string room, string text) =>                                 // called by the browser
        Clients.Group(room).Received(Context.User?.Identity?.Name ?? "?", text);
}

builder.Services.AddSignalR();
var app = builder.Build();
app.MapHub<ChatHub>("/hubs/chat");

// Push from anywhere in the app through IHubContext
app.MapPost("/announce", async (string text, IHubContext<ChatHub, IChatClient> hub) =>
    await hub.Clients.All.Received("system", text));
```

```js
const c = new signalR.HubConnectionBuilder().withUrl('/hubs/chat').withAutomaticReconnect().build();
c.on('Received', (user, text) => render(user, text));
await c.start();
await c.invoke('Join', 'general');
await c.invoke('Send', 'general', 'Hello');
```

**How it works.** It negotiates the best transport (WebSockets → SSE → long polling). A hub instance is created **per call**, so state in fields is lost. 🆕 .NET 11: connections can refresh authentication while open (`EnableAuthenticationRefresh`), and cancelling a client's `InvokeAsync` also cancels the hub method's token.

**Pitfalls.**
- Groups aren't security. Check in `Join` that the user may enter.
- With several servers you need a **backplane** (Redis) or Azure SignalR Service, plus sticky sessions unless you only use WebSockets.
- After a reconnect the client has a *new* connection id and isn't in any group: join again.
- Browsers pass the token as the query parameter `access_token`; read it in `JwtBearerEvents.OnMessageReceived` and keep it out of your logs.

---

## 4.5 Streaming, large payloads and uploads

**Purpose.** Return 1 million rows or accept a 2 GB file without holding it in memory.

```csharp
app.MapGet("/export", (ShopDb db) =>
    db.Orders.AsNoTracking().Select(o => new { o.Id, o.Status }).AsAsyncEnumerable());   // streamed, not buffered
```

An `IAsyncEnumerable<T>` is written to the response item by item. For downloads use `TypedResults.PhysicalFile`/`Stream` with `enableRangeProcessing: true`.

**Uploads:** `IFormFile` is buffered (to a temp file above 64 KB) before your handler runs. That's fine for photos. For very large files read `Request.Body` or use `MultipartReader`, or, best, let the browser upload straight to blob storage with a short-lived signed URL.

**Pitfalls.** Once streaming has started the status is already 200: an error halfway can only cut the connection. **Uploaded files are hostile**: limit the size, check the content and not only the extension, generate your own file name, store outside the web root.

---

## 4.6 Performance

Order of attack. Measure before and after each step:

1. **Database**: indexes, N+1, projections, paging. Usually 80 % of the time.
2. **Blocking calls**: `.Result`, `Thread.Sleep`, sync I/O.
3. **Caching** and payload size (compression, fewer fields).
4. **Allocations** in hot paths.
5. Then look at the framework: pooled contexts, source-generated JSON, AOT.

| Tool | Tells you |
|---|---|
| `dotnet-counters monitor -n Shop.Api` | Live: requests/s, GC, thread-pool queue, exceptions |
| `dotnet-trace`, VS/Rider profiler | Where the CPU time goes |
| `dotnet-gcdump` | What fills the memory |
| BenchmarkDotNet | Micro-benchmarks of one method |
| k6, bombardier, `oha` | Load test of the whole API |

```csharp
builder.Services.AddDbContextPool<ShopDb>(o => o.UseSqlite(conn));     // reuse context instances

private static readonly Func<ShopDb, int, Task<Order?>> ById =         // skip query translation work
    EF.CompileAsyncQuery((ShopDb db, int id) => db.Orders.AsNoTracking().FirstOrDefault(o => o.Id == id));
```

**Pitfalls.** Benchmarking a Debug build or with a debugger attached. Looking at averages: users feel **p95/p99**. A growing thread-pool queue with low CPU means blocked threads, not a slow machine.

**Mentor tip.** Pooled contexts are reused, so a `DbContext` with your own mutable fields (tenant id!) leaks them into the next request.

---

## 4.7 Native AOT

**Purpose.** Compile to a self-contained native executable: starts in milliseconds, uses less memory, needs no runtime. Good for serverless, CLIs and dense containers.

```bash
dotnet new webapiaot -n Shop.Api
dotnet publish -c Release           # needs a C++ toolchain on the build machine
```

No JIT and no unrestricted reflection, so JSON types must be known at build time:

```csharp
var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonContext.Default));

[JsonSerializable(typeof(Todo[]))]
internal partial class AppJsonContext : JsonSerializerContext;
```

| | JIT (normal) | Native AOT |
|---|---|---|
| Startup / memory | Slower / more | Very fast / less |
| Peak throughput | Often higher (dynamic PGO) | Good |
| Cross-platform binary | Yes | One per OS + architecture |
| MVC controllers, Blazor Server, Razor Pages | ✅ | ❌ (documented for .NET 10; ⚠️ check for 11) |
| EF Core | ✅ | Experimental: precompiled queries ⚠️ |

⚠️ The AOT template was compiled here but not linked, because the test machine has no C++ build tools.

**Mentor tip.** Fix every trim/AOT warning (`IL2026`, `IL3050`): "works in Debug, crashes when published" is what they mean. For a long-running API in Kubernetes the JIT is usually the better default.

---

## 4.8 Observability with OpenTelemetry

**Purpose.** One slow request crosses four services. A distributed **trace** shows where the time went, **metrics** show trends, **logs** show detail; all linked by the trace id.

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddSource("Shop.Orders"))
    .WithMetrics(m => m.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation().AddMeter("Shop.Orders"))
    .WithLogging()
    .UseOtlpExporter();       // endpoint from OTEL_EXPORTER_OTLP_ENDPOINT
```

Your own spans and counters use plain .NET types:

```csharp
public sealed class OrderMetrics
{
    public static readonly ActivitySource Source = new("Shop.Orders");
    private readonly Counter<int> _placed;

    public OrderMetrics(IMeterFactory meters) =>
        _placed = meters.Create("Shop.Orders").CreateCounter<int>("shop.orders.placed");

    public void Placed(string country)
    {
        using var activity = Source.StartActivity("place order");     // a span in the trace
        activity?.SetTag("order.country", country);
        _placed.Add(1, new KeyValuePair<string, object?>("country", country));   // low-cardinality tags only!
    }
}
```

**How it works.** .NET's `Activity` *is* the OpenTelemetry span, and `HttpClient` sends the `traceparent` header along automatically. OTLP is the vendor-neutral protocol understood by Grafana, Jaeger, Datadog, Azure Monitor and the Aspire dashboard. 🆕 .NET 11 puts the standard HTTP attributes on the server activity itself, so `.AddSource("Microsoft.AspNetCore")` is enough for basic tracing.

**Pitfalls.** User ids or full URLs as **metric tags** create millions of time series; those belong in traces. Exporting 100 % of traces at high traffic is expensive: sample.

**Mentor tip.** Start with the four golden signals per endpoint: latency (p95), traffic, errors, saturation.

---

## 4.9 Aspire: an overview

**Purpose.** "Clone the repo, install Postgres, Redis, set nine environment variables, start four projects." Aspire describes the whole system in C# and starts it with one command, with a dashboard for logs, traces and metrics.

```csharp
// AppHost.cs
var builder = DistributedApplication.CreateBuilder(args);

var db = builder.AddPostgres("pg").AddDatabase("shopdb");
var cache = builder.AddRedis("cache");

builder.AddDotnetProject("api", "../Shop.Api/Shop.Api.csproj")
       .WithReference(db).WaitFor(db)
       .WithReference(cache);

builder.Build().Run();
```

| Part | Role |
|---|---|
| **AppHost** | The orchestrator project. Starts containers and projects, passes connection strings as configuration |
| **ServiceDefaults** | Shared project: OpenTelemetry, health checks, resilience, service discovery |
| **Integrations** | NuGet packages for Postgres, Redis, RabbitMQ, … |

> **Version note:** Aspire has its own version numbers and moves fast. In **Aspire 17**, `builder.AddProject<Projects.Shop_Api>("api")` is deprecated in favour of the path-based `AddDotnetProject` (package `Aspire.Hosting.Dotnet`), and the `Aspire.AppHost.Sdk` project SDK is obsolete (warning `ASPIRE012`; both still work). You'll see the old style in most tutorials. ⚠️ Taken from the aspire.dev docs; the AppHost above wasn't run for this guide.

**Pitfall.** It's mainly for development and for generating deployments. It isn't a runtime your production app depends on: `Shop.Api` still only reads configuration.

**Mentor tip.** One API plus one database? `docker compose` or a local database is enough. Reach for Aspire at three or more moving parts.

---

## 4.10 Docker and deployment

**Without a Dockerfile**, the SDK builds the image:

```bash
dotnet publish -c Release -t:PublishContainer -p:ContainerRepository=shop-api
```

(Add `-p:ContainerArchiveOutputPath=./shop-api.tar.gz` and it doesn't even need Docker installed.)

**With a Dockerfile**, when you need more control ⚠️ (not built for this guide):

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Shop.Api/Shop.Api.csproj Shop.Api/
RUN dotnet restore Shop.Api/Shop.Api.csproj          # cached until the csproj changes
COPY . .
RUN dotnet publish Shop.Api -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:11.0            # runtime only: smaller, less to attack
WORKDIR /app
COPY --from=build /app .
USER $APP_UID                                        # not root
EXPOSE 8080                                          # the images listen on 8080 since .NET 8
ENTRYPOINT ["dotnet", "Shop.Api.dll"]
```

| Target | Good for |
|---|---|
| Azure App Service, AWS App Runner, Azure Container Apps | Least work |
| Kubernetes | Many services, a platform team |
| IIS on Windows Server | Existing Windows shops (needs the Hosting Bundle) |
| Linux VM + systemd + nginx | Cheap and simple |

**Checklist:** `Release` build · configuration and secrets from the environment · migrations as their own step · liveness/readiness probes · graceful shutdown shorter than the platform's kill timeout · Data Protection keys persisted · logs to stdout · memory limit set (the GC respects it).

**Pitfall.** Missing `.dockerignore`: `bin/`, `obj/` and perhaps `appsettings.Development.json` with secrets end up in the image.

---

## 4.11 Security checklist

| Risk | What to do | Section |
|---|---|---|
| Broken object-level access (IDOR) | Filter by owner in **every** query by id | [§3.7](#37-authorization-policies) |
| Forgotten `[Authorize]` | Fallback policy: authenticated by default | [§3.7](#37-authorization-policies) |
| Injection | LINQ/`FromSql` with holes; never concatenate | [§3.1](#31-ef-core-querying-tracking-projections-and-n1) |
| Over-posting | Request records, never entities | [§2.3](#23-parameter-binding) |
| Leaked secrets | User secrets/vault; rotate after a leak | [§2.8](#28-configuration-options-and-user-secrets) |
| Weak token validation | Check issuer, audience, lifetime, algorithm; short lifetimes | [§3.5](#35-jwt-bearer-authentication) |
| Home-made password hashing | `PasswordHasher<T>` (PBKDF2) or Identity; never SHA-256 | [§7](#7-complete-mini-project-walkthrough) |
| Brute force | Rate limit login, lockout, 2FA/passkeys | [§3.12](#312-rate-limiting) |
| CSRF | `SameSite`, antiforgery, 🆕 automatic protection in .NET 11 | [§3.6](#36-cookies-and-aspnet-core-identity) |
| XSS | Razor encodes; avoid `Html.Raw`; add a Content-Security-Policy | — |
| SSRF | Allow-list hosts you call on a user's behalf | [§3.9](#39-calling-other-services-httpclientfactory-and-resilience) |
| Information leaks | ProblemDetails without exception text; no dev exception page in production | [§2.11](#211-error-handling-and-problemdetails) |
| Transport | HTTPS redirect + HSTS (or at the proxy) | [§2.7](#27-middleware-and-ordering) |
| Resource exhaustion | Body limits, page-size limits, timeouts | [§4.1](#41-hosting-kestrel-and-reverse-proxies) |
| Vulnerable packages | `dotnet list package --vulnerable --include-transitive`; NuGet audit warnings as errors | below |

**A true story from writing this guide:** the mini project's first restore failed with `NU1903` because `JwtBearer` 11.0.1 pulls in `Microsoft.Bcl.Cryptography` 10.0.2, which has a known vulnerability. `dotnet nuget why <project> <package>` shows who brings a package in; a direct reference to a patched version fixes it. Suppressing the warning doesn't.

---

## 4.12 Razor Pages, MVC views and Blazor: an overview

| | **Razor Pages** | **MVC + views** | **Blazor** |
|---|---|---|---|
| Unit | A page (`.cshtml` + `PageModel`) | Controller + view | A component (`.razor`) |
| Runs | Server renders HTML | Server renders HTML | Server and/or browser (WebAssembly) |
| Interactivity | Your own JS | Your own JS | C# |
| Choose for | Forms, admin tools, content | Existing apps, large server-rendered sites | Rich UI by a C# team |

```razor
@page "/counter"
@rendermode InteractiveServer

<button @onclick="() => count++">Count: @count</button>

@code { private int count; }
```

If you know the React guide, this is familiar: components, parameters (= props), state, and re-rendering. The difference is *where* it runs, the **render mode**:

| Render mode | Where | Trade-off |
|---|---|---|
| Static SSR (default) | Server, once | Fast, no interactivity |
| Interactive Server | Server, over a SignalR connection | Small download; every click is a round trip, one circuit per user |
| Interactive WebAssembly | Browser | Works without a server connection; bigger first download |
| Interactive Auto | Server first, WebAssembly on later visits | Best of both, most complex |

**Mentor tip.** A React or Angular team should keep its SPA and use ASP.NET Core for the API. Blazor pays off when the team is C# only.

---

## 4.13 gRPC: an overview

**Purpose.** Fast, strongly typed calls **between services**: a binary format (Protobuf) over HTTP/2, code generated from a contract, streaming included.

```protobuf
service Greeter {
  rpc SayHello (HelloRequest) returns (HelloReply);
}
message HelloRequest { string name = 1; }     // field numbers ARE the contract: never reuse them
message HelloReply   { string message = 1; }
```

```csharp
public class GreeterService : Greeter.GreeterBase        // the base class is generated from the .proto
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context) =>
        Task.FromResult(new HelloReply { Message = "Hello " + request.Name });
}
// builder.Services.AddGrpc();  app.MapGrpcService<GreeterService>();
```

| | REST/JSON | gRPC |
|---|---|---|
| Browser | Native | Needs gRPC-Web |
| Human-readable | Yes | No |
| Contract | OpenAPI, optional | `.proto`, mandatory |
| Best for | Public APIs, web clients | Internal, chatty, high-volume |

**Pitfall.** Set deadlines on every call (`deadline: DateTime.UtcNow.AddSeconds(3)`): there's no default timeout.

---

## 4.14 New in .NET 11 for APIs: short-circuiting and unions

```csharp
app.MapGet("/healthz", [ShortCircuit] () => "ok");        // 🆕 .NET 11: skips the rest of the middleware
app.MapShortCircuit(404, "robots.txt", "favicon.ico");    // .NET 8+
```

Useful for probes and junk requests: no auth, no logging middleware, minimal cost. Precisely because auth is skipped too, never use it on anything private.

**C# 15 unions in JSON bodies** (the language feature: [`04`](./04-csharp-modern-syntax.md) and [`05`](./05-csharp-type-system-and-oop-guide.md)):

```csharp
public sealed record CardPayment(string Last4, decimal Amount);
public sealed record BankTransfer(string Iban, decimal Amount);

[JsonUnion(TypeClassifier = typeof(JsonUnionTypeStructuralClassifier))]
public union Payment(CardPayment, BankTransfer);

app.MapPost("/payments", (Payment payment) => payment switch
{
    CardPayment c => $"card ending {c.Last4}",
    BankTransfer b => $"transfer from {b.Iban}",
});
```

**How it works.** No `$type` discriminator is written; the serializer has to recognise the case from the JSON. For cases with different JSON kinds (`int` or `string`) that's obvious. Two *object* cases need the `[JsonUnion]` classifier above, which compares property names. OpenAPI describes a union as `anyOf`.

**Pitfall.** Unions bind from JSON bodies only, not from route, query or form. If you control both sides, an explicit discriminator (`[JsonDerivedType]`) is easier for non-.NET clients.

---

# 5. Tier 4 — Know they exist / legacy & gotchas

You'll meet these in existing codebases. Don't write them in new code, but be able to read and migrate them.

## 5.1 `Startup.cs` and the generic host → `WebApplication`

```csharp
// .NET Core 3.1 / .NET 5 style                              // Today: Program.cs
public class Startup(IConfiguration config)
{
    public void ConfigureServices(IServiceCollection s)      // → builder.Services...
        => s.AddControllers();

    public void Configure(IApplicationBuilder app)           // → app.UseXxx() after builder.Build()
    {
        app.UseRouting();
        app.UseAuthorization();
        app.UseEndpoints(e => e.MapControllers());           // → app.MapControllers()
    }
}
```

`Startup` with `Host.CreateDefaultBuilder` still works. The older `WebHostBuilder`/`WebHost` types are obsolete since .NET 10.

## 5.2 Old → new

| Legacy | Today |
|---|---|
| `Global.asax`, `web.config`, `System.Web`, `HttpContext.Current` | `Program.cs`, `appsettings.json`, injected `HttpContext` |
| Web API 2 `ApiController` base class | `ControllerBase` + `[ApiController]`, or Minimal APIs |
| Web Forms (`.aspx`), WCF server | Razor Pages/Blazor; gRPC, REST or CoreWCF |
| Swashbuckle in the template | `Microsoft.AspNetCore.OpenApi` + a UI package (.NET 9+) |
| Newtonsoft.Json by default | `System.Text.Json` (Newtonsoft still available as a package) |
| `IWebHostBuilder`/`WebHost.CreateDefaultBuilder` | `WebApplication.CreateBuilder` |
| `BinaryFormatter` | Removed (.NET 9). JSON or Protobuf |
| Home-made exception JSON | ProblemDetails + `IExceptionHandler` |
| `Microsoft.AspNetCore.Grpc.Swagger` | Deprecated 🆕 .NET 11 |
| `DateTime.Now` in logic | `TimeProvider` |
| Hand-written validation filters | `AddValidation()` 🆕 .NET 10 |
| `IMemoryCache` + home-made locks | `HybridCache` |

## 5.3 Common anti-patterns

| Anti-pattern | Why it hurts | Fix |
|---|---|---|
| **Captive dependency** (`DbContext` in a singleton) | Thread-safety exceptions, stale data | Scopes ([§2.6](#26-dependency-injection-and-lifetimes)) |
| **`.Result` / `.Wait()`** | Thread-pool starvation | `await` all the way |
| **Returning entities** | Cycles, leaked columns, frozen schema | Response records |
| **Binding to entities** | Over-posting | Request records |
| **Generic repository over EF Core** | Hides projections; N+1 | Use `DbContext`, extract queries |
| **`catch (Exception) { return Ok(...) }`** | Errors become invisible | ProblemDetails, one handler |
| **Fire-and-forget `Task.Run`** | Lost work, disposed services | Queue + `BackgroundService` |
| **`new HttpClient()` per call** | Socket exhaustion | `AddHttpClient` |
| **Lists without a limit** | One customer with 200,000 rows takes you down | Page, and cap the page size |
| **Secrets in `appsettings.json`** | In git forever | User secrets/vault |
| **Migrating at startup in production** | Races between instances, too many rights | Script/bundle in the pipeline |
| **Trusting an id from the body** (`"userId": 7`) | Acting as somebody else | Take it from the claims |
| **MediatR/CQRS/clean architecture for CRUD** | Six files per endpoint | Start simple |
| **In-memory state with several instances** | Works on one server only | Database/Redis |

## 5.4 Small gotchas

- **`MapFallback` hides 405 and 415.** With a catch-all fallback in the app, a wrong verb or content type reaches the fallback and becomes a 404.
- **JSON is camelCase** and case-insensitive on input; enums are **numbers** unless you add `JsonStringEnumConverter`.
- **SQLite and dates:** `DateTime` comes back with `Kind = Unspecified`, so the JSON has no `Z`. Store UTC and be explicit.
- **`localhost` in a container** is the container itself, not your machine.
- **`app.Run()` vs `app.Run(handler)`**: the first starts the server, the second adds terminal middleware.
- **204 with a body** isn't possible. Return 200 if you have something to say.
- **HTTPS redirect of a POST** uses 307 so that the body is kept, but the first request already went out unencrypted.

---

# 6. ASP.NET Core 10 and 11 at a glance: what's new

| New | Version | One-liner | Section |
|---|---|---|---|
| **`AddValidation()`** | 10 | Built-in, source-generated validation for Minimal APIs | [§2.10](#210-validation) |
| **Async validation** | 11 | `AsyncValidationAttribute`, `IAsyncValidatableObject` | [§2.10](#210-validation) |
| `TypedResults.ServerSentEvents` | 10 | SSE without manual formatting | [§4.3](#43-server-sent-events) |
| OpenAPI 3.1, YAML, XML comments | 10 | Richer documents | [§3.3](#33-openapi) |
| OpenAPI 3.2 by default | 11 | Also describes SSE items and the `QUERY` method | [§3.3](#33-openapi) |
| Cookie auth returns 401/403 for APIs | 10 | No more redirects to a login page for `fetch` | [§3.6](#36-cookies-and-aspnet-core-identity) |
| Passkeys in Identity | 10 | Passwordless sign-in (WebAuthn) | [§3.6](#36-cookies-and-aspnet-core-identity) |
| Automatic CSRF protection | 11 | Cross-site form posts rejected by `Sec-Fetch-Site` | [§3.6](#36-cookies-and-aspnet-core-identity) |
| Filters run on binding failure | 11 | Observe/reshape 400s | [§3.14](#314-endpoint-filters-and-mvc-filters) |
| `[ShortCircuit]` | 11 | Attribute form of `.ShortCircuit()` | [§4.14](#414-new-in-net-11-for-apis-short-circuiting-and-unions) |
| Unions in JSON bodies | 11 | With C# 15 | [§4.14](#414-new-in-net-11-for-apis-short-circuiting-and-unions) |
| SignalR auth refresh, client-side cancel | 11 | Long-lived connections with short tokens | [§4.4](#44-signalr) |
| Native HTTP server tracing attributes | 11 | Less instrumentation code | [§4.8](#48-observability-with-opentelemetry) |
| Zstandard response compression | 11 | On by default in the compression middleware | — |
| File-based apps | 10 | `dotnet run app.cs` | [§1.4](#14-starting-a-project-today) |
| Exception middleware logs only unhandled | 10 | `SuppressDiagnosticsCallback` | [§2.11](#211-error-handling-and-problemdetails) |
| Idle memory returned | 10 | Kestrel's pools shrink | [§4.1](#41-hosting-kestrel-and-reverse-proxies) |
| Blazor: `[PersistentState]`; `CacheView`, `EnvironmentView`, async form validation | 10; 11 | State across prerendering; cached fragments | [§4.12](#412-razor-pages-mvc-views-and-blazor-an-overview) |
| **EF Core 10** | 10 | `LeftJoin`/`RightJoin`, named query filters, complex types to JSON | — |
| **EF Core 11** | 11 | `database update --add`, snapshot conflict detection, `RemoveDbContext`, `MaxBy`/`MinBy`, better split SQL | [§2.13](#213-relationships-and-migrations) |

**Upgrade checklist:** install the SDK → change `TargetFramework` → update *all* `Microsoft.*` packages to the same major version → build and read every warning → read the breaking-changes page for your version → run the integration tests → compare the OpenAPI document before and after → deploy to staging first.

**10 or 11?** Both end on the same day, 2028-11-14. Many companies prefer the LTS label; .NET 11 gives you the newer features with the same end date.

---

# 7. Complete mini project walkthrough

**Project:** a typed **Notes API**. Users register, log in and manage their own notes. It uses Minimal APIs, EF Core with SQLite and migrations, built-in validation, ProblemDetails, JWT bearer authentication, optimistic concurrency, rate limiting, a health check, OpenAPI, and integration tests that run against the real pipeline.

```bash
dotnet new sln -n Notes
dotnet new web   -n Notes.Api   -o Notes.Api
dotnet new xunit -n Notes.Tests -o Notes.Tests
dotnet sln add Notes.Api Notes.Tests

# …create the files below, then:
dotnet new tool-manifest && dotnet tool install dotnet-ef
dotnet ef migrations add InitialCreate --project Notes.Api -o Data/Migrations
dotnet test

# the signing key is NOT in the code; without it the app refuses to start
dotnet user-secrets set "Jwt:SigningKey" "<a random string of 32+ characters>" --project Notes.Api
dotnet run --project Notes.Api
```

## File structure

```
Notes.slnx
├─ Notes.Api/
│  ├─ Program.cs
│  ├─ appsettings.json
│  ├─ Auth/
│  │  ├─ AuthSetup.cs          # AddJwtAuth(), GetUserId()
│  │  ├─ JwtOptions.cs
│  │  └─ TokenService.cs
│  ├─ Data/
│  │  ├─ Entities.cs
│  │  ├─ NotesDb.cs
│  │  └─ Migrations/           # generated
│  └─ Features/
│     ├─ AuthEndpoints.cs
│     ├─ NoteContracts.cs      # request/response records
│     └─ NoteEndpoints.cs
└─ Notes.Tests/
   ├─ NotesApiFactory.cs
   └─ NotesApiTests.cs
```

## `Notes.Api.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <UserSecretsId>notes-api-dev</UserSecretsId>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="11.0.1" />
    <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="11.0.1" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="11.0.1" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="11.0.1" PrivateAssets="all" />
    <PackageReference Include="Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore" Version="11.0.1" />
    <!-- Lifts a transitive dependency past a known advisory (NU1903). Remove once JwtBearer pulls a fixed one. -->
    <PackageReference Include="Microsoft.Bcl.Cryptography" Version="11.0.1" />
  </ItemGroup>

</Project>
```

## `appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "Notes": "Data Source=notes.db"
  },
  "Jwt": {
    "Issuer": "notes-api",
    "Audience": "notes-client",
    "SigningKey": "",
    "LifetimeMinutes": 30
  }
}
```

The empty `SigningKey` is deliberate: it documents that the setting exists, and `ValidateOnStart` complains until you supply it.

## `Data/Entities.cs`

```csharp
namespace Notes.Api.Data;

public sealed class AppUser
{
    public int Id { get; set; }
    public required string UserName { get; set; }
    public string PasswordHash { get; set; } = "";
    public List<Note> Notes { get; } = [];
}

public sealed class Note
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Body { get; set; }
    public bool Done { get; set; }
    public DateTimeOffset CreatedAt { get; init; }

    public int Version { get; set; } = 1;        // optimistic concurrency token

    public int OwnerId { get; init; }            // FK → AppUser
    public AppUser? Owner { get; init; }
}
```

## `Data/NotesDb.cs`

```csharp
using Microsoft.EntityFrameworkCore;

namespace Notes.Api.Data;

public sealed class NotesDb(DbContextOptions<NotesDb> options) : DbContext(options)
{
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder model)
    {
        model.Entity<AppUser>(user =>
        {
            user.Property(u => u.UserName).HasMaxLength(40).UseCollation("NOCASE"); // SQLite: case-insensitive
            user.HasIndex(u => u.UserName).IsUnique();
        });

        model.Entity<Note>(note =>
        {
            note.Property(n => n.Title).HasMaxLength(200);
            note.Property(n => n.Body).HasMaxLength(4000);
            note.Property(n => n.Version).IsConcurrencyToken();
            note.HasOne(n => n.Owner)
                .WithMany(u => u.Notes)
                .HasForeignKey(n => n.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
```

## `Auth/JwtOptions.cs`

```csharp
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace Notes.Api.Auth;

public sealed class JwtOptions
{
    public const string Section = "Jwt";

    [Required] public string Issuer { get; set; } = "";
    [Required] public string Audience { get; set; } = "";

    [Required, MinLength(32, ErrorMessage = "Jwt:SigningKey needs 32+ characters. Set it with 'dotnet user-secrets'.")]
    public string SigningKey { get; set; } = "";

    [Range(1, 1440)] public int LifetimeMinutes { get; set; } = 30;

    public SymmetricSecurityKey GetKey() => new(Encoding.UTF8.GetBytes(SigningKey));
}
```

## `Auth/TokenService.cs`

```csharp
using System.Security.Claims;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Notes.Api.Data;

namespace Notes.Api.Auth;

public sealed class TokenService(IOptions<JwtOptions> options, TimeProvider clock)
{
    private static readonly JsonWebTokenHandler Handler = new();

    public TokenResponse Create(AppUser user)
    {
        var jwt = options.Value;
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(jwt.LifetimeMinutes);

        var token = Handler.CreateToken(new SecurityTokenDescriptor
        {
            Issuer = jwt.Issuer,
            Audience = jwt.Audience,
            Subject = new ClaimsIdentity(
            [
                new Claim("sub", user.Id.ToString()),
                new Claim("name", user.UserName),
            ]),
            IssuedAt = now.UtcDateTime,
            NotBefore = now.UtcDateTime,
            Expires = expires.UtcDateTime,
            SigningCredentials = new SigningCredentials(jwt.GetKey(), SecurityAlgorithms.HmacSha256),
        });

        return new TokenResponse(token, expires);
    }
}

public sealed record TokenResponse(string AccessToken, DateTimeOffset ExpiresAt);
```

## `Auth/AuthSetup.cs`

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Notes.Api.Auth;

public static class AuthSetup
{
    public static IServiceCollection AddJwtAuth(this IServiceCollection services)
    {
        services.AddOptions<JwtOptions>()
            .BindConfiguration(JwtOptions.Section)
            .ValidateDataAnnotations()
            .ValidateOnStart();                       // missing key ⇒ the app refuses to start

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Configure the bearer handler from the *validated* options, lazily, through DI.
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = false;      // keep "sub" as "sub"
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = jwt.Value.GetKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = "name",
                };
            });

        services.AddAuthorization();
        services.AddSingleton<TokenService>();
        return services;
    }

    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue("sub") ?? throw new InvalidOperationException("Token has no 'sub' claim."));
}
```

Why the `Configure<IOptions<JwtOptions>>` detour instead of reading `builder.Configuration["Jwt:SigningKey"]!` right away? The value is then read when the app *runs*, after tests and environment variables had their say, and it has been validated.

## `Features/AuthEndpoints.cs`

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Notes.Api.Auth;
using Notes.Api.Data;

namespace Notes.Api.Features;

public sealed record Credentials(
    [Required, StringLength(40, MinimumLength = 3)] string UserName,
    [Required, StringLength(128, MinimumLength = 12)] string Password);

public static class AuthEndpoints
{
    public static void MapAuth(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth").AllowAnonymous().RequireRateLimiting("auth");
        group.MapPost("/register", Register);
        group.MapPost("/login", Login);
    }

    private static async Task<Results<Created, ProblemHttpResult>> Register(
        Credentials input, NotesDb db, IPasswordHasher<AppUser> hasher, CancellationToken ct)
    {
        if (await db.Users.AnyAsync(u => u.UserName == input.UserName, ct))
            return TypedResults.Problem("That user name is taken.", statusCode: StatusCodes.Status409Conflict);

        var user = new AppUser { UserName = input.UserName };
        user.PasswordHash = hasher.HashPassword(user, input.Password);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return TypedResults.Created();
    }

    private static async Task<Results<Ok<TokenResponse>, ProblemHttpResult>> Login(
        Credentials input, NotesDb db, IPasswordHasher<AppUser> hasher, TokenService tokens, CancellationToken ct)
    {
        var user = await db.Users.AsNoTracking().SingleOrDefaultAsync(u => u.UserName == input.UserName, ct);

        // One answer for "no such user" and "wrong password": don't tell attackers which names exist.
        if (user is null ||
            hasher.VerifyHashedPassword(user, user.PasswordHash, input.Password) == PasswordVerificationResult.Failed)
            return TypedResults.Problem("Invalid user name or password.", statusCode: StatusCodes.Status401Unauthorized);

        return TypedResults.Ok(tokens.Create(user));
    }
}
```

Two honest limits. Two simultaneous registrations of one name can both pass `AnyAsync`; the unique index stops the second, which then gets a 500 (exercise: turn that into a 409). And an unknown user is answered faster than a wrong password, because no hash is computed; a patient attacker can measure that. Identity and real identity providers take care of such details.

## `Features/NoteContracts.cs`

```csharp
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Notes.Api.Data;

namespace Notes.Api.Features;

public sealed record CreateNote(
    [Required, StringLength(200, MinimumLength = 2)] string Title,
    [StringLength(4000)] string? Body);

public sealed record UpdateNote(
    [Required, StringLength(200, MinimumLength = 2)] string Title,
    [StringLength(4000)] string? Body,
    bool Done,
    [Range(1, int.MaxValue)] int Version);           // the version the client last saw

public sealed record NoteQuery(
    [StringLength(100)] string? Search,
    bool? Done,
    [Range(1, 10_000)] int Page = 1,
    [Range(1, 100)] int PageSize = 20);

public sealed record NoteResponse(int Id, string Title, string? Body, bool Done, DateTimeOffset CreatedAt, int Version)
{
    // An expression, so EF Core can translate it to a SELECT of just these columns.
    public static readonly Expression<Func<Note, NoteResponse>> FromEntity =
        n => new NoteResponse(n.Id, n.Title, n.Body, n.Done, n.CreatedAt, n.Version);
}

public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int Total);
```

## `Features/NoteEndpoints.cs`

```csharp
using System.Security.Claims;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Notes.Api.Auth;
using Notes.Api.Data;

namespace Notes.Api.Features;

public static class NoteEndpoints
{
    public static void MapNotes(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/notes").WithTags("Notes").RequireAuthorization();
        group.MapGet("/", List);
        group.MapGet("/{id:int}", Get).WithName("GetNote");
        group.MapPost("/", Create);
        group.MapPut("/{id:int}", Update);
        group.MapDelete("/{id:int}", Delete);
    }

    private static async Task<Ok<PagedResponse<NoteResponse>>> List(
        [AsParameters] NoteQuery query, ClaimsPrincipal user, NotesDb db, CancellationToken ct)
    {
        var userId = user.GetUserId();
        var notes = db.Notes.AsNoTracking().Where(n => n.OwnerId == userId);

        if (query.Done is { } done) notes = notes.Where(n => n.Done == done);
        if (!string.IsNullOrWhiteSpace(query.Search)) notes = notes.Where(n => n.Title.Contains(query.Search));

        var total = await notes.CountAsync(ct);
        var items = await notes
            .OrderByDescending(n => n.Id)            // paging without a stable order is a bug
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(NoteResponse.FromEntity)
            .ToListAsync(ct);

        return TypedResults.Ok(new PagedResponse<NoteResponse>(items, query.Page, query.PageSize, total));
    }

    private static async Task<Results<Ok<NoteResponse>, NotFound>> Get(
        int id, ClaimsPrincipal user, NotesDb db, CancellationToken ct)
    {
        var userId = user.GetUserId();
        var note = await db.Notes
            .Where(n => n.Id == id && n.OwnerId == userId)   // someone else's note is a 404
            .Select(NoteResponse.FromEntity)
            .SingleOrDefaultAsync(ct);

        return note is null ? TypedResults.NotFound() : TypedResults.Ok(note);
    }

    private static async Task<CreatedAtRoute<NoteResponse>> Create(
        CreateNote input, ClaimsPrincipal user, NotesDb db, TimeProvider clock, CancellationToken ct)
    {
        var note = new Note
        {
            Title = input.Title.Trim(),
            Body = input.Body,
            CreatedAt = clock.GetUtcNow(),
            OwnerId = user.GetUserId(),              // from the token, never from the request body
        };
        db.Notes.Add(note);
        await db.SaveChangesAsync(ct);
        return TypedResults.CreatedAtRoute(ToResponse(note), "GetNote", new { id = note.Id });
    }

    private static async Task<Results<Ok<NoteResponse>, NotFound, ProblemHttpResult>> Update(
        int id, UpdateNote input, ClaimsPrincipal user, NotesDb db, CancellationToken ct)
    {
        var userId = user.GetUserId();
        var note = await db.Notes.SingleOrDefaultAsync(n => n.Id == id && n.OwnerId == userId, ct);
        if (note is null) return TypedResults.NotFound();

        // "UPDATE ... WHERE Id = @id AND Version = @versionTheClientSaw"
        db.Entry(note).Property(n => n.Version).OriginalValue = input.Version;
        note.Title = input.Title.Trim();
        note.Body = input.Body;
        note.Done = input.Done;
        note.Version = input.Version + 1;

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            return TypedResults.Problem(
                "The note changed since you loaded it. Reload and try again.",
                statusCode: StatusCodes.Status409Conflict);
        }
        return TypedResults.Ok(ToResponse(note));
    }

    private static async Task<Results<NoContent, NotFound>> Delete(
        int id, ClaimsPrincipal user, NotesDb db, CancellationToken ct)
    {
        var userId = user.GetUserId();
        var deleted = await db.Notes.Where(n => n.Id == id && n.OwnerId == userId).ExecuteDeleteAsync(ct);
        return deleted == 0 ? TypedResults.NotFound() : TypedResults.NoContent();
    }

    private static NoteResponse ToResponse(Note n) => new(n.Id, n.Title, n.Body, n.Done, n.CreatedAt, n.Version);
}
```

## `Program.cs`

```csharp
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Notes.Api.Auth;
using Notes.Api.Data;
using Notes.Api.Features;

var builder = WebApplication.CreateBuilder(args);

// ---- services -------------------------------------------------------------
builder.Services.AddDbContext<NotesDb>((sp, options) =>
    options.UseSqlite(sp.GetRequiredService<IConfiguration>().GetConnectionString("Notes")));

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IPasswordHasher<AppUser>, PasswordHasher<AppUser>>();
builder.Services.AddJwtAuth();
builder.Services.AddValidation();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks().AddDbContextCheck<NotesDb>();
builder.Services.AddRateLimiter(options =>
{
    var perMinute = builder.Configuration.GetValue("RateLimits:AuthPerMinute", 20);
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = perMinute, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

// ---- pipeline (order matters) ----------------------------------------------
app.UseExceptionHandler();                           // unhandled exception → 500 ProblemDetails
app.UseStatusCodePages();                            // empty 401/404/... → ProblemDetails
if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// ---- endpoints --------------------------------------------------------------
app.MapAuth();
app.MapNotes();
app.MapHealthChecks("/health");

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                // /openapi/v1.json
    using var scope = app.Services.CreateScope();    // dev convenience only; see §2.13
    await scope.ServiceProvider.GetRequiredService<NotesDb>().Database.MigrateAsync();
}

app.Run();
```

## `Notes.Tests/Notes.Tests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="11.0.1" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.5" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\Notes.Api\Notes.Api.csproj" />
    <Using Include="Xunit" />
  </ItemGroup>

</Project>
```

## `Notes.Tests/NotesApiFactory.cs`

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Notes.Api.Data;

namespace Notes.Tests;

public sealed class NotesApiFactory : WebApplicationFactory<Program>
{
    // An in-memory SQLite database lives exactly as long as its connection is open.
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:SigningKey", "TEST-ONLY-placeholder-key-not-a-real-secret");
        builder.UseSetting("RateLimits:AuthPerMinute", "1000");   // tests share one "client IP"
        builder.ConfigureServices(services =>
        {
            services.RemoveDbContext<NotesDb>();     // 🆕 EF Core 11
            services.AddDbContext<NotesDb>(options => options.UseSqlite(_connection));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _connection.Open();
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<NotesDb>().Database.Migrate();   // tests the real migrations
        return host;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }
}
```

`RemoveDbContext` is new in EF Core 11. On EF Core 10 use `services.RemoveAll<DbContextOptions<NotesDb>>()` and also `services.RemoveAll<IDbContextOptionsConfiguration<NotesDb>>()`.

## `Notes.Tests/NotesApiTests.cs`

```csharp
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Notes.Api.Auth;
using Notes.Api.Features;

namespace Notes.Tests;

public sealed class NotesApiTests(NotesApiFactory factory) : IClassFixture<NotesApiFactory>
{
    private const string Password = "correct horse battery staple";

    private async Task<HttpClient> SignedInClient()
    {
        var client = factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new("https://localhost") });
        var credentials = new Credentials($"user-{Guid.NewGuid():N}"[..20], Password);   // unique user per test

        (await client.PostAsJsonAsync("/auth/register", credentials)).EnsureSuccessStatusCode();
        var login = await client.PostAsJsonAsync("/auth/login", credentials);
        var token = await login.Content.ReadFromJsonAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    private static async Task<NoteResponse> CreateNote(HttpClient client, string title)
    {
        var response = await client.PostAsJsonAsync("/api/notes", new CreateNote(title, null));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<NoteResponse>())!;
    }

    [Fact]
    public async Task Anonymous_requests_get_401_problem_details()
    {
        var response = await factory.CreateClient().GetAsync("/api/notes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Create_returns_201_with_a_location_that_works()
    {
        var client = await SignedInClient();
        var response = await client.PostAsJsonAsync("/api/notes", new CreateNote("Learn middleware", "order matters"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var fetched = await client.GetFromJsonAsync<NoteResponse>(response.Headers.Location);
        Assert.Equal("Learn middleware", fetched!.Title);
        Assert.Equal(1, fetched.Version);
    }

    [Fact]
    public async Task Invalid_title_returns_400_with_field_errors()
    {
        var client = await SignedInClient();
        var response = await client.PostAsJsonAsync("/api/notes", new CreateNote("x", null));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("title", problem!.Errors.Keys, StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task List_filters_and_pages()
    {
        var client = await SignedInClient();
        foreach (var title in new[] { "Buy milk", "Buy bread", "Call Ada" }) await CreateNote(client, title);

        var page = await client.GetFromJsonAsync<PagedResponse<NoteResponse>>("/api/notes?search=Buy&pageSize=1");

        Assert.Equal(2, page!.Total);
        Assert.Equal("Buy bread", Assert.Single(page.Items).Title);      // newest first
        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync("/api/notes?pageSize=500")).StatusCode);
    }

    [Fact]
    public async Task Stale_update_returns_409()
    {
        var client = await SignedInClient();
        var note = await CreateNote(client, "Draft");
        var url = $"/api/notes/{note.Id}";

        var first = await client.PutAsJsonAsync(url, new UpdateNote("Edited once", null, true, note.Version));
        var stale = await client.PutAsJsonAsync(url, new UpdateNote("Edited from an old tab", null, false, note.Version));

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(2, (await first.Content.ReadFromJsonAsync<NoteResponse>())!.Version);
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
    }

    [Fact]
    public async Task Users_cannot_see_or_delete_each_others_notes()
    {
        var ada = await SignedInClient();
        var bob = await SignedInClient();
        var note = await CreateNote(ada, "Private");

        Assert.Equal(HttpStatusCode.NotFound, (await bob.GetAsync($"/api/notes/{note.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await bob.DeleteAsync($"/api/notes/{note.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await ada.DeleteAsync($"/api/notes/{note.Id}")).StatusCode);
    }

    [Fact]
    public async Task Wrong_password_returns_401()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/auth/login", new Credentials("nobody", "definitely-wrong"));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

}
```

Result: `Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7`.

## Try it by hand

```bash
curl -s localhost:5294/auth/register -H 'Content-Type: application/json' \
     -d '{"userName":"ada","password":"correct horse battery"}'
TOKEN=$(curl -s localhost:5294/auth/login -H 'Content-Type: application/json' \
     -d '{"userName":"ada","password":"correct horse battery"}' | jq -r .accessToken)
curl -s localhost:5294/api/notes -H "Authorization: Bearer $TOKEN" \
     -H 'Content-Type: application/json' -d '{"title":"Learn EF"}'
```

(Use the port from your own `launchSettings.json`.) A title of one character answers with `"errors": { "Title": [...] }`; without a token you get a 401 ProblemDetails.

## What this project teaches (map to sections)

| Concept | Where |
|---|---|
| Composition root, pipeline order | `Program.cs` ([§2.1](#21-programcs-the-builder-and-the-app), [§2.7](#27-middleware-and-ordering)) |
| Groups, `Results<…>`, named routes | `NoteEndpoints` ([§2.2](#22-routing), [§2.4](#24-responses-typedresults)) |
| `[AsParameters]`, paging limits | `NoteQuery` ([§2.3](#23-parameter-binding)) |
| Lifetimes: scoped context, singleton token service | `Program.cs`, `AuthSetup` ([§2.6](#26-dependency-injection-and-lifetimes)) |
| Validated options, user secrets | `JwtOptions` ([§2.8](#28-configuration-options-and-user-secrets)) |
| Validation and ProblemDetails | `NoteContracts` ([§2.10](#210-validation), [§2.11](#211-error-handling-and-problemdetails)) |
| Entities, relationship, migration | `Data/` ([§2.12](#212-ef-core-basics), [§2.13](#213-relationships-and-migrations)) |
| Projection to SQL, no tracking | `NoteResponse.FromEntity` ([§3.1](#31-ef-core-querying-tracking-projections-and-n1)) |
| Optimistic concurrency → 409 | `Update` ([§3.2](#32-ef-core-concurrency-and-transactions)) |
| Issuing and validating JWTs | `Auth/` ([§3.5](#35-jwt-bearer-authentication)) |
| Ownership in every query | `OwnerId == userId` ([§3.7](#37-authorization-policies)) |
| Integration tests | `Notes.Tests` ([§3.15](#315-integration-testing-with-webapplicationfactory)) |

**Stretch goals:** tags with a many-to-many relationship; refresh tokens; `ETag`/`If-Match` instead of a version in the body; an SSE stream of changed notes; OpenTelemetry; replace the home-made login with an identity provider; publish as a container.

---

# 8. When it breaks in production: failure stories

Junior developers learn features. Senior developers have, in addition, a private collection of disasters, and recognise the smell of the next one early. This chapter lends you such a collection. I reproduced the main ones in a small lab app; numbers and messages marked *measured* come from there (a busy 8-core laptop, so read the pattern and not the milliseconds).

## 8.1 How to investigate anything

Under pressure people guess, change three things and make it worse. Use the same loop every time:

1. **Stop the bleeding first.** Did something change (deployment, config, traffic)? *Roll back.* Understanding can wait; customers can't.
2. **Describe the symptom precisely.** "It's slow" → *which* endpoint, since when, for everybody, p50 or only p99, which status codes?
3. **Split the problem in half.** Does the request reach the app at all? Is the time spent in our code, in the database, or waiting? Each answer should rule out half of the world.
4. **One hypothesis, one test.** "If it's the database, then `/ping` is fast." Check. If it's wrong, cross it out *in writing*.
5. **Fix the cause, then prevent the class.** A test, an analyzer, a startup check, an alert. "We'll be more careful" isn't prevention.

| Question | Where to look |
|---|---|
| What fails, how often? | Metrics per endpoint: rate, errors, p95/p99 |
| Where does one slow request spend its time? | A distributed trace ([§4.8](#48-observability-with-opentelemetry)) |
| What did the app say? | Logs, filtered by the `traceId` |
| Is the process healthy? | `dotnet-counters monitor -p <pid> --counters System.Runtime,Microsoft.AspNetCore.Hosting` |
| What are the threads doing? | `dotnet-stack report -p <pid>`. A fully frozen process may not answer (mine in §8.2 didn't): then take a dump with `dotnet-dump collect -p <pid>` ⚠️ |
| What fills the memory? | Two `dotnet-gcdump`s, compared |
| What does the database see? | Its slow-query log and the execution plan |

> **Mentor tip:** install these tools and try them on a healthy app *this week*. During an incident is the wrong moment to read `--help`. And without knowing what normal looks like, no number means anything.

## 8.2 The API freezes, but the CPU is idle

**Symptom.** At the daily peak response times go from 50 ms to 30 s, then time-outs. CPU: nearly zero. Database: bored. After a restart everything is fine, until the next peak. Even `/ping`, which does nothing, hangs.

**Investigate.** High latency + low CPU = *waiting*. If even an endpoint without I/O waits, it isn't waiting for something in the endpoint, but for something **shared**: a thread. Watch two counters:

```bash
dotnet-counters monitor -p <pid> --counters "System.Runtime[dotnet.thread_pool.thread.count,dotnet.thread_pool.queue.length]"
```

*Measured*, with 200 simultaneous requests that each wait 200 ms:

| | `await Task.Delay(200)` | `Task.Delay(200).Wait()` |
|---|---|---|
| All 200 finished after | 0.55 s | **never**: the client gave up after 60 s |
| Thread count | 4 | grew to 28, then stuck |
| Queue length | about 0 | stuck at **179** |
| CPU | low | **0** |

**Cause.** One blocking call: `.Result`, `.Wait()`, `Thread.Sleep`, a synchronous query. Think of the pool as a restaurant with 8 waiters. An `await`-ing waiter takes an order to the kitchen and serves others meanwhile. A blocking one *stands in the kitchen* until the food is ready. With 200 guests, all waiters stand in the kitchen, and here comes the vicious part: "food's ready" has to be announced *by a waiter*. The timer that would release a blocked thread needs a pool thread to run on. So it isn't merely slow; it can lock up completely, as above. The pool does add threads, but slowly, and each new one takes the next request and blocks as well.

**Fix.** `await` from top to bottom. Raising `ThreadPool.SetMinThreads` buys time during the incident; it's a painkiller.

**Prevent.** Switch on analyzers as errors: `CA1849` (blocking calls inside `async` methods) and `VSTHRD002` (package `Microsoft.VisualStudio.Threading.Analyzers`). Search for `.Result` in reviews, load test with *concurrency*, and alert on the queue length.

**Why didn't tests find it?** One request at a time works perfectly. Resource exhaustion only exists under concurrency.

> **Principle:** a system collapses when waiting costs something scarce.

## 8.3 "Second operation started on this context"

**Symptom.** Under load, seemingly random:

```
InvalidOperationException: A second operation was started on this context instance before a previous
operation completed.
```

Sometimes no exception, but stale data: a price was changed in the admin UI and the shop still shows the old one hours later.

**Investigate.** Two things use one `DbContext` at the same time. There are only two ways to get there:

1. Within a request: a forgotten `await`, or `Task.WhenAll` over the same context.
2. Across requests: the context lives longer than a request ⇒ *who holds it?* Search for singletons and hosted services whose constructors, directly or through others, reach the context.

**Cause.** A captive dependency ([§2.6](#26-dependency-injection-and-lifetimes)). *Measured* with a singleton that takes the context in its constructor, 200 calls, 16 in parallel: **1 succeeded, 199 threw**. And after another request changed a row, the singleton still returned the old value, because its context had tracked it.

**The instructive part:** the *same code* in Development didn't even start:

```
Cannot consume scoped service 'Db' from singleton 'StockCache'.
```

In Production it started without a word, since scope validation is only on in Development.

**Fix.** Make the service scoped, or inject `IServiceScopeFactory` and open a scope per operation.

**Prevent.** Turn the check on everywhere. It costs a moment at startup:

```csharp
builder.Host.UseDefaultServiceProvider(o => { o.ValidateScopes = true; o.ValidateOnBuild = true; });
```

(`ValidateScopes` adds a little work to each resolution. If that ever matters to you, keep `ValidateOnBuild` and run one integration test in Development mode.)

> **Principle:** when an object is shared by accident, ask about its *lifetime*, not its code.

## 8.4 The page gets slower every month

**Symptom.** No deployment, no error. The order overview took 80 ms in January, 900 ms in June. On developer machines: instant.

**Investigate.** "Slower with time, same code" means **it grows with the data**. Take one slow request and *count its queries*. In the log of `Microsoft.EntityFrameworkCore.Database.Command`, or as spans in the trace, you see the same `SELECT` over and over, only the parameter differs.

**Cause.** N+1 ([§3.1](#31-ef-core-querying-tracking-projections-and-n1)). *Measured* for 100 parents with a count of their children: **101 queries** in the loop, **1** with a projection. Each query is fast! That's why the slow-query log shows nothing. You pay for the *round trips*: 101 × 1–2 ms network.

**Relatives with the same symptom:** a missing index (one query, whose duration grows), an endpoint without paging (a response that grows), `ToList()` before `Where` (memory that grows).

**Fix.** A projection, an index, a page size. Look at which of the three grows.

**Prevent.** A test that counts commands with an EF interceptor and asserts "at most 2", on data with *several* rows. With one row, N+1 is 2 queries, and nobody notices. Seed your development database with realistic volume.

> **Principle:** always ask "what does this do when there are 1,000 times more?" The number of round trips matters more than the speed of each.

## 8.5 Everyone gets 401, or a CORS error that isn't one

**Symptom A.** After a clean-up of `Program.cs` every user gets 401, with perfectly valid tokens.

**Symptom B.** The browser console says *"blocked by CORS policy"*. The CORS settings are correct; people have checked them five times.

**Investigate.** For A: does the token fail, or was it never read? With `Microsoft.AspNetCore.Authentication` on Debug you'd see validation happen. If authorization decides *before* that, the order is wrong. For B: ignore the console and open the network tab. What **status** did the real request get?

**Cause.** Pipeline order ([§2.7](#27-middleware-and-ordering)). *Measured*, same app, same request:

| Order | `POST /orders`, valid user | 401 response has CORS header? | Preflight with a fallback policy |
|---|---|---|---|
| `UseAuthorization` → `UseAuthentication` | **401** | — | — |
| Authentication → Authorization → **CORS last** | 200 | **No** ⇒ the browser hides the 401 and blames CORS | **302** to a login page ⇒ blocked |
| **CORS** → Authentication → Authorization | 200 | Yes ⇒ JavaScript sees a clean 401 | 204 ✅ |

In the second row an expired token shows up in the frontend as a mysterious "CORS error". Authorization ended the request, so the CORS middleware further in never got to add its header.

**Fix.** The order from §2.7. **Prevent.** Two integration tests: an authenticated call returns 200; an *anonymous* call with an `Origin` header returns 401 *with* `Access-Control-Allow-Origin`.

> **Principle:** the error you see is often thrown by the messenger. Find the first failure, not the loudest one.

## 8.6 The error page that helped the attacker

**Symptom.** None. That's the problem. A security scan (or somebody less friendly) finds that `/orders?sort=%00` answers with file paths, class names and the database user.

**Investigate.** `curl -i` a failing URL *in production*, and look at it with a stranger's eyes. Then check the environment: `ASPNETCORE_ENVIRONMENT`.

**Cause.** Usually one of two: someone set `Development` on the server "to see the error", or a handler returns `ex.Message`/`ex.ToString()`. *Measured* with an exception whose message contains a database login:

| Environment | `UseExceptionHandler()` | Response |
|---|---|---|
| Development | no | 500, body **contains** the message, type and stack |
| Development | yes | 500 ProblemDetails, title + `traceId` only |
| Production | no | 500, **empty** body: safe, but useless for clients |
| Production | yes | 500 ProblemDetails, title + `traceId` only ✅ |

**Fix.** `AddProblemDetails()` + `UseExceptionHandler()` always. Details go to the log; the client gets the `traceId`, which connects the two. If the leaked text contained credentials: rotate them now.

**Prevent.** A test that provokes an exception and asserts that its message is *not* in the body. Never use Development mode on a server; raise the log level instead.

> **Principle:** an error has two audiences. The operator needs everything, the caller needs a reference number.

## 8.7 Customers are charged twice

**Symptom.** Support has three tickets about double payments. The logs show one order each, and a `TimeoutRejectedException`.

**Investigate.** Our side says "failed", the payment provider says "succeeded, several times". Compare the timestamps on *their* side: always our timeout plus a growing pause apart. Machines retry in patterns like this; people don't.

**Cause.** The provider was slow that day. Our attempt timed out *after* it had taken the money, and the resilience handler did what it's paid for: it tried again. *Measured* with a payment endpoint that needs 1.5 s, an attempt timeout of 1 s, and the standard resilience handler: **one click, charged 4 times**. The caller got an exception at the end and probably clicked again.

A timeout doesn't mean "it didn't happen". It means "*I don't know* whether it happened".

**Fix, in layers:**

```csharp
.AddStandardResilienceHandler(options => options.Retry.DisableForUnsafeHttpMethods());   // measured: charged once
```

That stops *our* retry, but not the customer's second click, nor a retrying proxy. The real fix is an **idempotency key** derived from the business object ([§9.2](#92-pay-an-order), [§10.3](#103-idempotency-design-for-sent-twice)): then repeating is harmless, and retries may even stay on. That's the better system, because giving up on a payment that did happen isn't great either.

**Prevent.** For each outgoing call, write down in the code: *may this be repeated? why?* Test with a stub that does the work and *then* times out. And reconcile daily with the provider: compare their list with yours.

> **Principle:** "exactly once" doesn't exist on a network. You get "at least once" plus idempotency.

## 8.8 Three short ones

**"Works on one instance."** After scaling to three pods, logins fail at random, rate limits are three times too generous, the nightly mail goes out three times. *Cause:* state in the process: Data Protection keys, counters, timers, `static` dictionaries. *Prevent:* run **two** instances in staging, always. It costs a few euros and finds this entire class.

**"The deployment took the site down for a minute."** The migration renamed a column while the old version was still serving. *Cause:* during a rolling deployment old and new code run *at the same time* against one database. *Prevent:* expand and contract ([§2.13](#213-relationships-and-migrations)). Rule: every migration must be compatible with the version that's running now.

**"One slow supplier took everything down."** Their API hung for 100 s per call (the default `HttpClient` timeout). Our requests piled up, connections and memory ran out, and pages that don't even use that supplier died too. *Cause:* no short timeout, no isolation. *Prevent:* a timeout on every outgoing call, a circuit breaker, and an answer to "what do we show when they're down?" that a product owner has agreed to.

## 8.9 Write it down: the blameless post-mortem

After each incident, one page: timeline, impact, how it was *detected* (by us or by a customer?), root cause, what made it worse, what helped, and two or three actions with an owner. **No names of culprits.** If one person could break production with one ordinary mistake, the system allowed it. Teams that punish mistakes don't get fewer; they get hidden ones.

---

# 9. Code review: before and after

Read the first version and write down your comments **before** you read the review. That habit, more than any feature, is what turns you into the person whose reviews others wait for.

How seniors read a diff, in this order: *Is it the right change? → What happens when it fails or runs twice? → Who may call it? → How much data? → Is it readable?* Naming comes last, although it's what beginners comment on first.

## 9.1 "List the user's orders"

```csharp
app.MapGet("/orders", (ShopDb db, int userId) =>
{
    try
    {
        var orders = db.Orders.Include(o => o.Lines).ToList()
            .Where(o => o.CustomerId == userId);
        return Results.Ok(orders);
    }
    catch (Exception ex)
    {
        return Results.Ok(new { success = false, error = ex.ToString() });
    }
});
```

It works on the author's machine. **What the reviewer says:**

> 1. **Security, blocking.** `userId` comes from the query string. Anyone can read anyone's orders by changing a number.
> 2. `ToList()` before `Where` loads *every order of every customer*, with lines, and filters in memory. Fine with 10 test rows, an outage with 10 million.
> 3. Synchronous database call: a blocked thread per request ([§8.2](#82-the-api-freezes-but-the-cpu-is-idle)).
> 4. The error branch returns **200**. Monitoring will show 100 % success during an outage, and `ex.ToString()` gives strangers our stack trace.
> 5. We return entities. Every new column becomes public by accident.
> 6. No limit. What does the customer with 50,000 orders get?

```csharp
app.MapGet("/orders", async Task<Ok<PageOf<OrderDto>>> (
    ClaimsPrincipal user, ShopDb db, CancellationToken ct,
    int? before = null, [Range(1, 100)] int size = 20) =>
{
    var customerId = user.GetUserId();
    var items = await db.Orders
        .Where(o => o.CustomerId == customerId && (before == null || o.Id < before))
        .OrderByDescending(o => o.Id)
        .Take(size)
        .Select(o => new OrderDto(o.Id, o.PlacedAtUtc, o.Status,
            (decimal)o.Lines.Sum(l => (double)(l.UnitPrice * l.Quantity))))     // the cast is for SQLite only
        .ToListAsync(ct);
    return TypedResults.Ok(new PageOf<OrderDto>(items, items.Count == size ? items[^1].Id : null));
}).RequireAuthorization();
```

Note what *disappeared*: the `try/catch`. Good error handling is often less code, in the right place ([§2.11](#211-error-handling-and-problemdetails)).

**The transferable principle:** treat identity as something the server *knows*, not something the client *tells*.

## 9.2 "Pay an order"

```csharp
app.MapPost("/orders/{id}/pay", async (int id, ShopDb db, IPayments payments, IMailer mailer) =>
{
    var order = await db.Orders.Include(o => o.Lines).FirstAsync(o => o.Id == id);
    if (order.Status == OrderStatus.Paid) return Results.Ok();

    await payments.ChargeAsync(order.Lines.Sum(l => l.UnitPrice * l.Quantity), Guid.NewGuid().ToString(), default);
    order.Status = OrderStatus.Paid;
    await db.SaveChangesAsync();
    _ = Task.Run(() => mailer.SendAsync("customer@example.com", "Thanks!", default));
    return Results.Ok();
});
```

This one looks careful: it's async, and it even checks whether the order was paid already.

> 1. No ownership check: I can pay (and discover) other people's orders.
> 2. **Walk through the failures.** The charge succeeds, then `SaveChanges` fails or the pod is killed. The customer is charged, we say "not paid", they click again: `Guid.NewGuid()` makes it a *new* payment. Charged twice.
> 3. Two clicks at the same moment both see `New`. Same result.
> 4. `Task.Run` to send the mail: lost on restart, exceptions vanish.
> 5. `FirstAsync` turns an unknown id into a 500. It's a 404.
> 6. No `CancellationToken`. But think: *should* the last step be cancellable?

```csharp
app.MapPost("/orders/{id:int}/pay", async Task<Results<NoContent, NotFound, ProblemHttpResult>> (
    int id, ClaimsPrincipal user, ShopDb db, IPayments payments, CancellationToken ct) =>
{
    var customerId = user.GetUserId();
    var order = await db.Orders.Include(o => o.Lines)
        .SingleOrDefaultAsync(o => o.Id == id && o.CustomerId == customerId, ct);
    if (order is null) return TypedResults.NotFound();
    if (order.Status is OrderStatus.Paid) return TypedResults.NoContent();          // repeating it is harmless
    if (order.Status is not OrderStatus.New)
        return TypedResults.Problem($"An order that is {order.Status} can't be paid.", statusCode: 409);

    // Same order ⇒ same key ⇒ the provider charges once, however often we (or the client) retry.
    await payments.ChargeAsync(order.Lines.Sum(l => l.UnitPrice * l.Quantity), $"order-{order.Id}", ct);

    order.Status = OrderStatus.Paid;
    db.Outbox.Add(new OutboxMessage { Type = "order-paid", Payload = order.Id.ToString() });
    await db.SaveChangesAsync(CancellationToken.None);       // the money has moved: finish the bookkeeping
    return TypedResults.NoContent();
}).RequireAuthorization();
```

- The **idempotency key is derived from the order**, so every retry, by anyone, is the same payment for the provider.
- The mail became a row in an **outbox** table, saved in the *same transaction* as the status. A background worker sends it. Either both happened or neither.
- After the money has moved we stop honouring cancellation.
- Still imperfect: two simultaneous requests could write two outbox rows. A concurrency token on `Order` ([§3.2](#32-ef-core-concurrency-and-transactions)) closes that. Would you ask for it in this review? With a mail as the consequence, "follow-up ticket" is a fair answer. With a refund, it isn't.

**The transferable principle:** between any two steps with outside effects, imagine the power goes out. What does the next attempt do?

## 9.3 "Cache the prices"

```csharp
public class PriceService                                    // builder.Services.AddSingleton<PriceService>();
{
    private readonly ShopDb _db;
    private readonly Dictionary<string, decimal> _cache = new();

    public PriceService(ShopDb db) => _db = db;

    public decimal GetPrice(string sku)
    {
        if (!_cache.ContainsKey(sku))
            _cache[sku] = _db.Set<OrderLine>().First(l => l.Sku == sku).UnitPrice;
        return _cache[sku];
    }
}
```

> 1. Singleton with a scoped `DbContext`: captive dependency ([§8.3](#83-second-operation-started-on-this-context)).
> 2. `Dictionary` written by many threads. It can lose entries or corrupt itself; the symptom is a bizarre exception once a week.
> 3. The cache never expires and never shrinks. Tomorrow's price change needs a restart, and each unknown SKU… throws, at least.
> 4. Synchronous I/O again.

```csharp
public sealed class GoodPriceService(ShopDb db, HybridCache cache)     // AddScoped; the cache is the shared part
{
    public ValueTask<decimal?> GetPriceAsync(string sku, CancellationToken ct) =>
        cache.GetOrCreateAsync($"price:{sku}", async token => await db.Set<OrderLine>()
            .Where(l => l.Sku == sku)
            .Select(l => (decimal?)l.UnitPrice)
            .FirstOrDefaultAsync(token), cancellationToken: ct);
}
```

**The transferable principle:** a cache is a promise about *staleness* and *size*. If the code states neither, the review isn't finished.

## 9.4 "Make the dashboard fast"

```csharp
app.MapGet("/me/dashboard", async (IMemoryCache cache, ShopDb db, ClaimsPrincipal user) =>
{
    return await cache.GetOrCreateAsync("dashboard", async entry =>
    {
        var id = int.Parse(user.FindFirstValue("sub")!);
        return await db.Customers.Include(c => c.Orders).FirstAsync(c => c.Id == id);
    });
});
```

> **Stop the release.** The key is `"dashboard"` for everybody. The first visitor's data is shown to all others until it expires, which is never.

```csharp
app.MapGet("/me/dashboard", async (HybridCache cache, ShopDb db, ClaimsPrincipal user, CancellationToken ct) =>
{
    var id = user.GetUserId();
    return await cache.GetOrCreateAsync(
        $"dashboard:{id}",                                            // everything the result depends on
        async token => await db.Customers.Where(c => c.Id == id)
            .Select(c => new Dashboard(c.Name, c.Orders.Count))       // a small immutable record
            .SingleAsync(token),
        tags: [$"customer:{id}"], cancellationToken: ct);
}).RequireAuthorization();
```

This bug passes every single-user test. The test that catches it uses *two* users ([§11.3](#113-the-tests-most-suites-are-missing)).

**The transferable principle:** the cache key is the function's parameter list. Everything that changes the result must be in it: user, tenant, language, permissions.

## 9.5 How to give and receive reviews

- **Say how important it is.** "Blocking:", "Suggestion:", "Question:", "Nit:". The author can't read your mind.
- **Ask about the failure, not the person.** "What happens if this times out after the charge?" beats "this is wrong".
- **Praise specifics.** "Nice that the key comes from the order id" teaches as much as a complaint.
- **Let tools do the style.** Formatting debates belong in `.editorconfig` and analyzers.
- **As an author**, keep changes small (under ~400 lines gets read; above, it gets approved), explain *why* in the description, and review your own diff first.
- When you disagree twice in writing, talk. Then write down the result.

A checklist for ASP.NET Core changes:

- [ ] Every query by id also filters by owner/tenant
- [ ] Lists are paged and capped
- [ ] No entity in or out of an endpoint
- [ ] `await` and `CancellationToken` all the way; no `.Result`
- [ ] Repeating the request does no harm, or is documented to
- [ ] Outside calls have timeouts; retries only where safe
- [ ] New config is validated at startup; no secret in the diff
- [ ] Logs use templates and contain no personal data
- [ ] The migration was read, and is compatible with the version still running
- [ ] A test fails without this change

---

# 10. API design judgement

Frameworks change every few years. A public URL you shipped is there for a decade. Spend your care accordingly.

## 10.1 Contract first, and boring

Think of an API as a **promise to strangers**: people who can't ask you, who upgrade when they like, and who depend on everything you let them observe, documented or not (Hyrum's law). Two consequences:

- **Expose little.** A field you didn't publish can be added tomorrow. A field you published can hardly be removed.
- **Be predictable.** The same names, the same paging, the same error format everywhere. A consistent mediocre convention beats five clever ones.

Name things by what they *are* to the client, not by your tables. `GET /orders/42/invoice`, not `GET /tblInvHdr?ordFk=42`.

**When an action isn't CRUD:** `POST /orders/42/cancel` is fine and clear. Purists would `PATCH` the status or create a `/cancellations` resource. I'd use the action when a *business rule* runs, and `PATCH` when the client simply edits data. If a cancellation has a life of its own (reason, approver, refund), it has earned a resource.

## 10.2 Status codes: who has to act?

Don't memorise forty codes. Ask **who can fix it**:

| Who acts | Codes | Message to the client |
|---|---|---|
| Nobody | 2xx | Done (200/201/204) or accepted (202) |
| The client must change the request | 400, 401, 403, 404, 409, 412, 422 | Don't retry the same thing |
| The client should wait | 429, 503 + `Retry-After` | The same request may work later |
| We must fix it | 500 | Ours. Alert us |

This is what machines use: retry policies, load balancers and alerts decide on the code alone. An error with a 200 breaks all three.

Where experienced people disagree:

| Question | Positions | My default |
|---|---|---|
| 400 or 422 for validation? | 422 "well-formed but wrong" is more precise; 400 is ASP.NET Core's default | **400**: works out of the box. Be consistent |
| 403 or 404 for someone else's object? | 403 is honest; 404 doesn't reveal that it exists | **404** for private data, 403 for missing roles |
| 404 or empty list? | — | `GET /orders?status=x` without hits: **200 and `[]`**. `GET /orders/42` missing: 404 |
| DELETE twice? | 204 both times (idempotent result), or 404 the second time | Either is idempotent: the *state* is the same. I use 404; it finds client bugs |

## 10.3 Idempotency: design for "sent twice"

On a network there are three outcomes: success, failure and **"I don't know"**. A timeout is the third one. The only sane reaction to "I don't know" is to ask again, so *everything you build will be called twice*.

| Method | Safe (changes nothing) | Idempotent (twice = once) |
|---|---|---|
| GET, HEAD | ✅ | ✅ |
| PUT, DELETE | ❌ | ✅ by contract. Your code must keep the promise |
| POST, PATCH | ❌ | ❌ unless you make it so |

Ways to make a POST safe, best first:

1. **A natural key.** One payment per order: a unique constraint on `OrderId`. The database enforces it, forever.
2. **A client-chosen id.** The client generates a GUID (v7) and sends `PUT /orders/{id}`.
3. **An `Idempotency-Key` header** stored with the response ([exercise 20](#15-exercises)). Bind it to the user and a hash of the body.

Beware of *relative* operations. "Set quantity to 3" can be repeated; "add 1" can't.

## 10.4 Pagination: pick by how the data is used

| | Offset (`?page=3&size=20`) | Keyset/cursor (`?before=8123&size=20`) |
|---|---|---|
| Jump to page 57 | ✅ | ❌ |
| Total count | Usual, and expensive | Usually left out |
| Deep pages | Slow: the database reads and throws away all rows before | Constant, with the right index |
| New rows while paging | Duplicates and gaps | Stable |
| Fits | Admin tables | Feeds, exports, mobile, sync |

Whatever you choose: return an **object, not a bare array** (`{ "items": [...] }` can grow a `nextCursor` later; `[...]` can't), a **maximum size** enforced on the server, and a **unique sort key**.

Adding paging later is a breaking change: clients that expected everything silently lose data. So page every collection from day one, also the one that "will only ever have ten".

## 10.5 Versioning is a last resort

A second version means two sets of behaviour, tests and docs until the last client leaves, which is years. First try to **evolve**:

1. Add optional fields; never change a meaning.
2. Need a different shape? Add the new field next to the old one and mark the old one deprecated.
3. Measure who still uses it (log it per client). Then talk to them. Then remove it.

If you do need `/v2`, version the *few* endpoints that changed, translate v1 requests to the v2 model at the edge, so that the business code exists once, and announce an end date with the `Sunset` header.

**Do I version from day one?** For a public API, put `/v1` in the URL: it costs nothing. For an internal API with two consumers in your own repo: no.

## 10.6 Choosing between the options

| Decision | Start with | Move when |
|---|---|---|
| Monolith or microservices | One deployable with clear modules | Teams block each other's releases, or parts need very different scaling |
| Sync call or queue | Sync: simpler, errors are visible | The caller doesn't need the answer, or the other side is often down |
| REST or gRPC | REST | Internal, high-volume, both ends yours |
| Repository/clean architecture layers | `DbContext` in handlers | The same rule is needed in several places; the domain has real invariants |
| Cache | An index and a projection | You measured, and it's read-heavy |
| Library or own code | Built-in → well-known library → own | Its limits cost more than its help |

The common thread: **pick the option that's easiest to change later**, and write down *why* in three sentences (an "ADR", architecture decision record). In a year the decision is still visible in the code; the reason isn't.

---

# 11. What to test, and why

## 11.1 Tests are for changing code

A test suite has one job: to let you change code **without fear**. Judge each test by two questions:

1. If I break the behaviour, does it fail? (If not, it's decoration.)
2. If I refactor without changing behaviour, does it stay green? (If not, it's a brake.)

Tests full of mocks usually fail both: they check *that* `repository.Save` was called, not that the note is saved, and they break with every refactoring.

## 11.2 What goes where

| Kind | Tests | Speed | For an API, have |
|---|---|---|---|
| **Integration** (`WebApplicationFactory` + real DB engine) | Routing, binding, auth, SQL, JSON contract | ms–s | **Most** |
| **Unit** | Pure logic with many cases: prices, dates, parsers, state machines | µs | Wherever there's an `if` that matters |
| **Contract** | The OpenAPI document didn't change unintentionally | fast | One |
| **End-to-end** | The deployed system | slow, flaky | A handful of critical journeys |

The classic *pyramid* says "mostly unit tests". Others prefer a *trophy* with integration tests in the middle. The argument is mostly about what your code looks like: a tax engine is a pyramid; a CRUD API with thin handlers has little to unit test. Don't invent layers to have something to mock.

**Fake only what you don't control:** other companies' APIs, the clock, randomness, email. Use the real thing for what you own: your database, your serializer, your DI container.

## 11.3 The tests most suites are missing

The happy path gets tested because the author just clicked through it. The bugs live here:

| Test | Catches |
|---|---|
| **Two users.** Bob reads/updates/deletes Ada's object ⇒ 404 | IDOR, shared cache keys |
| **Anonymous** on every endpoint ⇒ 401 | A forgotten `RequireAuthorization` |
| **Twice.** Send the same POST two times | Missing idempotency |
| **At the same time.** `Task.WhenAll` of two updates | Lost updates, captive contexts |
| **Boundaries.** 0, 1, max, max+1, empty, 5,000 characters | Off-by-one, missing limits |
| **The dependency fails.** Stub returns 500, then a timeout | Unhandled errors, retry storms |
| **Migrations** run on an empty database | A broken deployment |
| **The error body** contains no exception text | Information leaks |
| **`UseEnvironment("Development")`** once | Captive dependencies (scope validation) |

The second one scales nicely. Instead of one test per endpoint, let the app list its own endpoints:

```csharp
[Fact]
public void Every_endpoint_is_secured_or_on_the_public_list()
{
    string[] expectedPublic = ["/auth/login", "/auth/register", "/health"];

    var actualPublic = factory.Services.GetRequiredService<EndpointDataSource>().Endpoints
        .OfType<RouteEndpoint>()
        .Where(e => e.Metadata.GetMetadata<IAuthorizeData>() is null
                 || e.Metadata.GetMetadata<IAllowAnonymous>() is not null)
        .Select(e => e.RoutePattern.RawText)
        .Order();

    Assert.Equal(expectedPublic, actualPublic);
}
```

(Needs `using Microsoft.AspNetCore.Authorization;`, `Microsoft.AspNetCore.Routing` and `Microsoft.Extensions.DependencyInjection`.)

Whoever adds an endpoint next year and forgets security gets a red build with its name. That's the most valuable kind of test: **it guards code that doesn't exist yet.**

## 11.4 Habits

- **A bug gets a test before it gets a fix.** You prove that you understood it, and it never returns.
- **Watch a new test fail once.** Otherwise you don't know that it can.
- **A flaky test is a bug**, in the test or in the product (often a real race). Fix it or delete it; a suite people re-run "until green" protects nobody.
- **Name the behaviour:** `Stale_update_returns_409`, not `UpdateTest2`.
- **Coverage** shows what is *not* tested. 90 % says nothing about whether the asserts mean anything.
- **Don't test the framework.** That `[Required]` works is Microsoft's problem; that *you put it on `Title`* is yours.

---

# 12. Principles that will outlive this .NET version

In ten years `MapGet` may look quaint. These won't:

1. **Everything fails, including halfway.** Networks time out, processes die between two lines. Design the *second* attempt first.
2. **The boundary is where trust ends.** Validate, authenticate and translate at the edge; inside, work with types that can't be wrong.
3. **State is the hard part.** Stateless code scales and restarts freely. Push state to where it's managed (a database), and know the owner and the lifetime of every piece you keep.
4. **Lifetimes and ownership.** Who creates it, who shares it, who disposes it? The captive dependency, the leaked connection and the stale cache are one bug in three costumes.
5. **Waiting must not cost.** Blocking a scarce resource (thread, connection, lock, person) while waiting is the root of most "it's slow".
6. **Let the database guarantee it.** Application checks give friendly messages; constraints and transactions give truth.
7. **Make the safe way the default way.** Fallback policy, validated options, capped pages. Rules that depend on everybody remembering will be forgotten on a Friday.
8. **You can't fix what you can't see.** Structured logs, metrics and traces are part of the feature.
9. **Measure, then optimise; the bottleneck is rarely where you think.**
10. **Simple is a skill.** Add a layer when it hurts not to have it, and be able to say which pain it removes.

**How to keep growing**

- **Read source.** ASP.NET Core is on GitHub (`dotnet/aspnetcore`), and F12 with Source Link gets you there. Start with `ExceptionHandlerMiddleware`: it's short.
- **Go one level deeper than you need**, once per topic: read the SQL, look at the HTTP bytes with `curl -v`, open a memory dump.
- **Write down incidents:** symptom, how you found it, cause, prevention. Your own list of failure stories becomes your intuition.
- **Explain it to someone.** If you can't say why the order of two middlewares matters, you've memorised it, not understood it.
- **Own something in production.** Nothing teaches like the pager.

---

# 13. Practice: predict, debug, design

Reading feels like learning; *retrieving* is learning. Cover the answers, commit to one, then look.

## 13.1 Predict the output

**P1.** What is logged for `/x`, `/stop` and `/missing`?

```csharp
app.Use(async (c, next) => { log.Add("A in"); await next(c); log.Add("A out"); });
app.Use(async (c, next) =>
{
    log.Add("B in");
    if (c.Request.Path == "/stop") { c.Response.StatusCode = 418; return; }
    await next(c);
    log.Add("B out");
});
app.MapGet("/x", () => { log.Add("handler"); return 1; });
```

<details><summary>Answer</summary>

- `/x` → 200: `A in, B in, handler, B out, A out`
- `/stop` → 418: `A in, B in, A out`. B stops, but A's code after `next` still runs: the onion unwinds.
- `/missing` → 404: `A in, B in, B out, A out`. Middleware runs even though no endpoint matches. The 404 is simply "nobody wrote a response".

*Model:* `next` is a method call. Everything about middleware follows from that sentence.
</details>

**P2.** Row 1 has the name `p0`. What does this print?

```csharp
var a = await db.Parents.FirstAsync(p => p.Id == 1);
var b = await db.Parents.FirstAsync(p => p.Id == 1);
Console.WriteLine(ReferenceEquals(a, b));

await db.Parents.Where(p => p.Id == 1).ExecuteUpdateAsync(s => s.SetProperty(p => p.Name, "new"));
Console.WriteLine((await db.Parents.FirstAsync(p => p.Id == 1)).Name);
Console.WriteLine((await db.Parents.AsNoTracking().FirstAsync(p => p.Id == 1)).Name);
```

<details><summary>Answer</summary>

`True`, `p0`, `new`. The context keeps **one object per row** (identity map). The third query *does* go to the database and gets `new` back, but finds row 1 already tracked and returns the existing object unchanged, to avoid overwriting edits you may have made. `AsNoTracking` skips the map.

*Model:* a `DbContext` is a private snapshot of part of the database, not a window onto it. That's why it must be short-lived.
</details>

**P3.** The app calls `AddValidation()`. Both endpoints receive the body `{}`.

```csharp
var app = builder.Build();
app.MapPost("/a", (QuantityA input) => $"got {input.Quantity}");     // record QuantityA([Required] int Quantity)
app.MapPost("/b", (QuantityB input) => $"got {input.Quantity}");     // record QuantityB([Required] int? Quantity)
```

<details><summary>Answer</summary>

`/a` → **200 `got 0`**. `/b` → **400**. By the time validation looks, an `int` always *has* a value. `[Required]` means "not null", and an `int` can't be null.

*Model:* first the serializer builds an object, then validation inspects it. Validation can't see what was missing in the JSON, only what's in the object.
</details>

**P4.** `Stamp` has `Guid Id = Guid.NewGuid()`. In one request you resolve it twice, for each lifetime. In a second request again. Which ids are equal?

<details><summary>Answer</summary>

Singleton: all four equal. Scoped: equal within a request, different between requests. Transient: all different. Run [exercise 5](#15-exercises) to see it.
</details>

**P5.** The route is `/orders/{id:int}`. What do `/orders/abc`, `POST /orders/5` (only GET is mapped) and a GET handler that returns `null` answer?

<details><summary>Answer</summary>

404 (the constraint is part of *matching*), 405 (the path matches, the verb doesn't; with a `MapFallback` it'd be the fallback), and 200 with the text `null`.
</details>

## 13.2 Debug this

Write down **the first thing you'd check**, not the final answer. Diagnosis is about the order of questions.

**D1.** *"The React app shows a CORS error on every call. In Postman it works."*

<details><summary>Reasoning</summary>

Postman ignores CORS, so all we know is that the endpoint exists. Open the network tab and look at the **actual status** of the failed request. 401 or 500? Then CORS is the messenger: the real error came back without CORS headers. Check the pipeline order ([§8.5](#85-everyone-gets-401-or-a-cors-error-that-isnt-one)). If the preflight itself fails, compare the origin character by character: scheme, port, trailing slash.
</details>

**D2.** *"Users get logged out every time we deploy."*

<details><summary>Reasoning</summary>

What do a cookie and a deployment have in common? A key. Cookies are encrypted with Data Protection keys, and if those live in the container's file system each deployment has new ones ([§3.6](#36-cookies-and-aspnet-core-identity)). Confirm with the log message about keys being kept in a location that isn't persisted. Fix: persist them in shared storage. If it happens at random *between* deployments, you have several instances with different keys.
</details>

**D3.** *"The order list takes 6 seconds in production and 40 ms on my machine."*

<details><summary>Reasoning</summary>

What's different in production? **Data volume and network latency**. Both point to the database: count the queries of one request (N+1 multiplies latency), then look at the plan of the slowest (missing index multiplies volume). Only after that suspect the CPU. Reproduce by importing a realistic amount of data, not by staring at the code.
</details>

**D4.** *"Memory grows by 50 MB per hour until the pod is killed."*

<details><summary>Reasoning</summary>

First: is it a leak, or a GC that sees no reason to work? Look at the heap size *after gen 2 collections*. If it keeps growing, take two `dotnet-gcdump`s an hour apart and compare: which type has 200,000 more instances, and *who holds them*? Usual suspects: a static or singleton collection, an `IMemoryCache` with keys built from user input and without size limit or expiry, an event handler that's never removed, a tracked `DbContext` in a singleton, disposable transients from the root container.
</details>

**D5.** *"About one payment in ten thousand is charged twice."*

<details><summary>Reasoning</summary>

Rare + duplicate = a retry after a timeout ([§8.7](#87-customers-are-charged-twice)). Compare the timestamps of the two charges: a gap equal to a timeout setting somewhere gives it away. Then find *who* retries: our resilience handler, the browser, the user, the load balancer, or a message queue.
</details>

**D6.** *"After the upgrade the endpoint returns 404, although Swagger lists it."*

<details><summary>Reasoning</summary>

Who sends the 404: your app or something before it? Check the app's request log. No entry: proxy, path prefix (`UsePathBase`), wrong instance. An entry: did routing match? Turn on `Microsoft.AspNetCore.Routing` at Debug; it says which candidates it considered. If the endpoint *ran*, the 404 is the handler's own `NotFound()`, for example because of the ownership filter.
</details>

## 13.3 Design questions

There's no single right answer. A good one names the trade-offs and says what would change its mind.

**S1. A customer uploads a CSV with 200,000 products. How do you build it?**

<details><summary>One reasoned answer</summary>

Not in one request: proxies time out after a minute or so, and a retry would import twice. **`POST /imports`** stores the file and returns 202 with `Location: /imports/{id}`. A worker reads it as a stream, validates each row, writes in batches (an upsert on the SKU makes a restart harmless), and records progress. The client polls `GET /imports/{id}` or listens by SSE. Rejected rows end up in a downloadable report.

*Would change my mind:* 500 rows? Do it synchronously. Don't build a queue for a two-second job.
</details>

**S2. "Show the number of unread messages in the header of every page." 50,000 users online.**

<details><summary>One reasoned answer</summary>

Ask first: how fresh must it be? If 30 seconds are fine, polling a tiny endpoint every 30 s means about 1,700 requests per second. Possible, if each is an indexed count or a cached number. Better: store an `UnreadCount` per user, updated in the same transaction as the message, and return it along with responses the page needs anyway. Real push (SignalR/SSE) keeps 50,000 open connections and a backplane; worth it if there's also a chat.
</details>

**S3. Two teams want to use your `Customers` table directly instead of the API. "It's faster."**

<details><summary>One reasoned answer</summary>

It *is* faster, today. But then your schema is a public contract with unknown users: you can't rename a column, validation is bypassed, and nobody knows who broke what. Ask what they need: a bulk read? Offer an export, a read-only view that you own, or events. The database can be shared *within* a team that deploys together, not between teams that don't.
</details>

**S4. Should the token contain the user's permissions?**

<details><summary>One reasoned answer</summary>

In the token: fast, no lookup, but stale until it expires, and it grows. In the database: always current, one (cacheable) query per request. Common compromise: identity and coarse roles in a short-lived token; fine-grained permissions looked up and cached for a minute. The deciding question: *how long may a fired employee keep access?*
</details>

**S5. The team wants to split the 3-year-old monolith into microservices, because "it's slow and hard to change".**

<details><summary>One reasoned answer</summary>

Two different problems. *Slow*: profile it; adding networks between the parts won't speed it up. *Hard to change*: unclear boundaries. If the modules can't be separated inside one process, they won't be separated by HTTP: you'd get a distributed monolith, with the coupling *and* the network failures. First make modules with their own tables and public interfaces in one deployable. Split out the one with a real reason: different scaling, different team, different release rhythm.
</details>

## 13.4 Check yourself

If you can explain these to a colleague without looking, you own the tier.

**Tier 1**
1. Why must `UseAuthentication` come before `UseAuthorization`, in terms of what each reads and writes?
2. How does the framework decide that a parameter comes from the query, the body or DI?
3. A teammate injects `ShopDb` into a singleton. What happens in Development? In Production? Why the difference?
4. Which of your settings could be missing in production without anyone noticing at startup?
5. When do you *return* an error and when do you *throw*?

**Tier 2**
1. How would you *prove* that an endpoint has no N+1?
2. Why doesn't loading and saving within one request protect against lost updates?
3. Which defaults of `AddStandardResilienceHandler` can hurt you?
4. Why isn't CORS a security feature of your API? What is it, then?
5. What belongs in a cache key? What tells you when the entry is wrong?
6. Policy, role, resource check: give an example from your current project for each.

**Tier 3**
1. A p99 of 3 s with a p50 of 20 ms: name three causes and how to tell them apart.
2. Your app runs behind nginx. What exactly breaks without forwarded headers?
3. When would you choose SSE over SignalR, and polling over both?
4. What would make you refuse Native AOT for a project?
5. What's in your readiness probe, and why isn't it in the liveness probe?

---

# 14. Interview questions with answers

**Q1. What is ASP.NET Core and how does it differ from ASP.NET Framework?**
A cross-platform, open-source web framework on modern .NET with its own server (Kestrel), built-in DI and a middleware pipeline. ASP.NET Framework is Windows-only, tied to IIS and `System.Web`, and receives only maintenance.

**Q2. Describe what happens to a request.**
Kestrel parses it into an `HttpContext`, a DI scope is created, middleware runs in order (errors, HTTPS, routing, CORS, authentication, authorization…), the endpoint binds and validates parameters, filters and the handler run, the result writes the response, and the scope is disposed.

**Q3. What is middleware, and why does its order matter?**
A component that gets the context and `next`. It can act before and after the rest, or stop the request. Authorization before authentication sees an anonymous user; an exception handler can only catch what comes after it.

**Q4. `Use`, `Map` and `Run`?**
`Use` adds middleware that may call `next`. `Map` branches by path (and `MapGet` etc. add endpoints). `Run(handler)` is terminal: no `next`.

**Q5. Minimal APIs or controllers?**
Same routing, DI and auth underneath. Minimal: less ceremony, a bit faster, AOT-capable. Controllers: conventions, content negotiation, formatters, large existing codebases. New APIs: Minimal by default.

**Q6. Explain the three lifetimes.**
Singleton: one per app, must be thread-safe. Scoped: one per request. Transient: a new one at each resolution.

**Q7. What is a captive dependency?**
A longer-lived service holding a shorter-lived one, typically a singleton with a `DbContext`. The context is then shared by all requests. Detected with `ValidateScopes`; fixed by making the consumer scoped or by using `IServiceScopeFactory`.

**Q8. Why is `DbContext` scoped?**
It's a unit of work with a change tracker and isn't thread-safe. One per request gives a natural transaction boundary and keeps the tracker small.

**Q9. `IOptions` vs `IOptionsSnapshot` vs `IOptionsMonitor`?**
Singleton and read once; scoped and re-read per request; singleton with current value and change notification.

**Q10. Where do secrets go?**
User secrets in development, environment variables or a vault in production, never in `appsettings.json`. If one leaks, rotate it: git remembers.

**Q11. Authentication vs authorization? 401 vs 403?**
Who you are vs what you may do. 401: not (validly) authenticated. 403: authenticated but not allowed.

**Q12. How does JWT validation work, and what are the downsides?**
The handler checks signature, issuer, audience and expiry using a key it trusts; no lookup is needed. Downsides: can't be revoked before expiry, the payload is readable, and it must be stored safely.

**Q13. Cookies or JWTs for an SPA?**
On the same site: `HttpOnly`, `Secure`, `SameSite` cookies, because scripts can't steal them, plus CSRF protection. Bearer tokens for mobile and service-to-service.

**Q14. What is CORS? Does it secure an API?**
Permission for browser scripts from another origin to read responses. It protects browser users; non-browser clients ignore it, so it doesn't secure anything by itself.

**Q15. Policy-based vs role-based vs resource-based authorization?**
Role: "is a Manager". Policy: a named combination of requirements. Resource-based: depends on the loaded object ("is the owner"), evaluated with `IAuthorizationService` or in the query.

**Q16. What is the N+1 problem?**
One query for a list and one more per item. Fix with a projection or `Include`; find it by logging the SQL.

**Q17. Tracking vs `AsNoTracking`?**
Tracking keeps snapshots so that `SaveChanges` can compute updates. For read-only queries `AsNoTracking` saves memory and time.

**Q18. `IQueryable` vs `IEnumerable`?**
`IQueryable` composes an expression tree that's translated into SQL. `IEnumerable` runs in memory. Switching too early (`AsEnumerable`, `ToList`) loads the whole table.

**Q19. How do you handle two users editing the same row?**
Optimistic concurrency: a version/rowversion as concurrency token, sent to the client and back. Zero rows updated ⇒ `DbUpdateConcurrencyException` ⇒ 409/412.

**Q20. How do you run migrations in production?**
As a separate, reviewed deployment step: idempotent script or bundle, with expand/contract for zero downtime. Not at startup of each instance.

**Q21. How do you handle errors globally?**
`UseExceptionHandler` + `AddProblemDetails`, with `IExceptionHandler` for domain exceptions. Expected outcomes are returned, not thrown.

**Q22. Why `HttpClientFactory`?**
It pools handlers (no socket exhaustion) and recycles them (picks up DNS changes), and is the place for named/typed clients and resilience.

**Q23. When is a retry dangerous?**
When the operation isn't idempotent (POST a payment), or when everyone retries an overloaded service at once. Use idempotency keys, exponential backoff with jitter and a circuit breaker.

**Q24. Output cache vs `HybridCache` vs `IMemoryCache`?**
Whole responses; any value in memory + distributed with stampede protection and tags; plain in-process dictionary with expiry.

**Q25. What's a cache stampede?**
Many requests miss the same expired key together and all recompute it. `HybridCache` runs the factory once and shares the result (per server).

**Q26. How do you run work in the background?**
`BackgroundService` with a `Channel<T>` for in-process work, creating a scope per item; a durable queue or outbox when jobs must survive a restart.

**Q27. Middleware vs endpoint filter?**
Middleware sees every request but only the raw context. A filter runs around chosen endpoints and sees bound arguments and the result.

**Q28. Liveness vs readiness?**
Liveness: restart me if this fails; no dependencies in it. Readiness: don't send traffic now; check the dependencies.

**Q29. SignalR, SSE or polling?**
Two-way or group messaging: SignalR. One-way stream: SSE. Rare changes: polling.

**Q30. How do you test an API?**
Mostly through `WebApplicationFactory` over HTTP with a real database engine; stub external HTTP; unit tests for pure logic.

**Q31. Requests are slow but CPU is low. What do you check?**
Thread-pool starvation from blocking calls (`dotnet-counters`: growing queue), slow database queries, waiting on other services, pool exhaustion.

**Q32. What does Native AOT cost you?**
Unrestricted reflection, dynamic loading, MVC and many libraries, plus one build per platform. You gain startup time and memory.

**Q33. How do you make a POST idempotent?**
The client sends an `Idempotency-Key`; the server stores key → response with a unique constraint and returns the stored response on a repeat.

**Q34. .NET 10 or 11 for a new project?**
Same end-of-support date (2028-11-14). 10 is the LTS; 11 has the newer features. .NET 8 and 9 are out of support.

---

# 15. Exercises

Do them in a `dotnet new web` project. Difficulty rises; solutions are in [§16](#16-exercise-solutions).

**Easy**
1. **Greeting.** `GET /hello/{name}?excited=true` returns `Hello, Ada!` or `Hello, Ada!!!`.
2. **In-memory CRUD.** `/books` with list, get, create (201 + `Location`) and delete (204/404). It must survive parallel requests.
3. **Calculator.** `/add/{a}/{b}` and `/divide/{a}/{b}` for integers only; dividing by zero is a 400 ProblemDetails.
4. **Validated options.** A `GreetingOptions.Template` from configuration; the app must not start without it.
5. **See the lifetimes.** An endpoint that shows the ids of a singleton, scoped and transient service, each resolved twice.

**Medium**
6. **Timing header.** Middleware that adds `X-Elapsed-Ms` to every response.
7. **Custom binding.** Bind `?range=2026-01-01..2026-01-31` to a `DateRange` type; garbage gives a 400.
8. **Validation.** `POST /bookings` with guest, people (1–8), from, to; `To` must be after `From`.
9. **Exceptions → 404.** Map an `EntityNotFoundException` to ProblemDetails in one place.
10. **Paged projection.** Page through books with the author's name, in one SQL query with a stable order.
11. **Kill the N+1.** Turn "for each author, count the books" into one query.
12. **Integration test.** Test for the mini project that a second user can't *update* someone else's note.

**Hard**
13. **API key filter.** Protect a route group with an `X-Api-Key` header; the key comes from configuration and is compared in constant time.
14. **ETag concurrency.** `GET` returns an `ETag`; `PUT` requires `If-Match`: 428 if missing, 412 if stale.
15. **Background job.** `POST /reports` answers 202 with a `Location`; a worker does the job; `GET /reports/{id}` shows the status.
16. **Prove stampede protection.** 100 parallel reads of a `HybridCache` key must run the factory once.
17. **Rate limit.** Three requests per minute, then 429. Prove it with a test.
18. **Captive dependency.** Write one on purpose, make the container detect it, fix it.

**Advanced**
19. **SSE countdown.** `/countdown/3` streams `tick` events and a final `done`; write a C# client that reads them.
20. **Idempotency.** `POST /charges` with an `Idempotency-Key` returns the *same* response when repeated.
21. **Test a typed client.** Test `RatesClient` ([§3.9](#39-calling-other-services-httpclientfactory-and-resilience)) without network: a 404 becomes `null`, the path is escaped.

---

# 16. Exercise solutions

All of these were compiled and tested (in one project, with `TestServer`).

**1. Greeting**
```csharp
app.MapGet("/hello/{name}", (string name, bool excited = false) => $"Hello, {name}{(excited ? "!!!" : "!")}");
```

**2. In-memory CRUD**
```csharp
var books = new ConcurrentDictionary<int, Book>();
var nextId = 0;
var group = app.MapGroup("/books");

group.MapGet("/", () => books.Values.OrderBy(b => b.Id));
group.MapGet("/{id:int}", Results<Ok<Book>, NotFound> (int id) =>
    books.TryGetValue(id, out var book) ? TypedResults.Ok(book) : TypedResults.NotFound());
group.MapPost("/", (NewBook input) =>
{
    var book = new Book(Interlocked.Increment(ref nextId), input.Title);
    books[book.Id] = book;
    return TypedResults.Created($"/books/{book.Id}", book);
});
group.MapDelete("/{id:int}", Results<NoContent, NotFound> (int id) =>
    books.TryRemove(id, out _) ? TypedResults.NoContent() : TypedResults.NotFound());
```
A plain `Dictionary` or `nextId++` would break under parallel requests.

**3. Calculator**
```csharp
app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => a + b);
app.MapGet("/divide/{a:int}/{b:int}", Results<Ok<double>, ProblemHttpResult> (int a, int b) =>
    b == 0
        ? TypedResults.Problem("Can't divide by zero.", statusCode: 400)
        : TypedResults.Ok((double)a / b));
```

**4. Validated options**
```csharp
public sealed class GreetingOptions
{
    [Required, MinLength(1)] public string Template { get; set; } = "";      // "Hello, {0}!"
}

builder.Services.AddOptions<GreetingOptions>()
    .BindConfiguration("Greeting").ValidateDataAnnotations().ValidateOnStart();
```

**5. See the lifetimes**
```csharp
public sealed class Stamp { public Guid Id { get; } = Guid.NewGuid(); }

builder.Services.AddKeyedSingleton<Stamp>("singleton");
builder.Services.AddKeyedScoped<Stamp>("scoped");
builder.Services.AddKeyedTransient<Stamp>("transient");

var app = builder.Build();
app.MapGet("/lifetimes", (IServiceProvider sp) =>
    new[] { "singleton", "scoped", "transient" }.ToDictionary(
        key => key,
        key => new[] { sp.GetRequiredKeyedService<Stamp>(key).Id, sp.GetRequiredKeyedService<Stamp>(key).Id }));
// singleton: same pair, same on every request · scoped: same pair, new per request · transient: two different ids
```

**6. Timing header**
```csharp
app.Use(async (context, next) =>
{
    var start = TimeProvider.System.GetTimestamp();
    context.Response.OnStarting(() =>          // the last moment headers can still change
    {
        var ms = TimeProvider.System.GetElapsedTime(start).TotalMilliseconds;
        context.Response.Headers["X-Elapsed-Ms"] = ms.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        return Task.CompletedTask;
    });
    await next(context);
});
```
Setting the header *after* `next` is too late: the response may already be on its way.

**7. Custom binding**
```csharp
public readonly record struct DateRange(DateOnly From, DateOnly To) : IParsable<DateRange>
{
    public int Days => To.DayNumber - From.DayNumber + 1;

    public static bool TryParse(string? s, IFormatProvider? provider, out DateRange result)
    {
        result = default;
        if (s?.Split("..") is not [var a, var b]) return false;
        if (!DateOnly.TryParseExact(a, "yyyy-MM-dd", out var from) ||
            !DateOnly.TryParseExact(b, "yyyy-MM-dd", out var to) || to < from) return false;
        result = new(from, to);
        return true;
    }

    public static DateRange Parse(string s, IFormatProvider? provider) =>
        TryParse(s, provider, out var r) ? r : throw new FormatException("Use yyyy-MM-dd..yyyy-MM-dd");
}
// app.MapGet("/sales", (DateRange range) => range.Days);     GET /sales?range=2026-01-01..2026-01-31  → 31
```

**8. Validation**
```csharp
public sealed record Booking(
    [Required, StringLength(60)] string Guest,
    [Range(1, 8)] int People,
    DateOnly From,
    DateOnly To) : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (To <= From) yield return new ValidationResult("To must be after From.", [nameof(To)]);
    }
}
```
Don't forget `builder.Services.AddValidation()`.

**9. Exceptions → 404**
```csharp
public sealed class EntityNotFoundException(string entity, object id) : Exception($"{entity} {id} was not found.");

public sealed class NotFoundHandler(IProblemDetailsService problems) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not EntityNotFoundException) return false;
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        return await problems.TryWriteAsync(new()
        {
            HttpContext = context,
            ProblemDetails = { Status = 404, Title = "Not found", Detail = exception.Message },
        });
    }
}

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<NotFoundHandler>();
var app = builder.Build();
app.UseExceptionHandler();
app.MapGet("/boom/{id:int}", string (int id) => throw new EntityNotFoundException("Order", id));
```

**10. Paged projection**
```csharp
public static Task<List<BookRow>> PageAsync(LibraryDb db, int page, int size, CancellationToken ct) =>
    db.Books
      .OrderBy(b => b.Title).ThenBy(b => b.Id)              // unique tie-breaker ⇒ stable pages
      .Skip((page - 1) * size).Take(size)
      .Select(b => new BookRow(b.Id, b.Title, b.Author!.Name))
      .ToListAsync(ct);
```

**11. Kill the N+1**
```csharp
// Before: 1 + N queries
//   foreach (var a in await db.Authors.ToListAsync(ct))
//       lines.Add($"{a.Name}: {await db.Books.CountAsync(b => b.AuthorId == a.Id, ct)}");

// After: one query, the COUNT runs in SQL
var rows = await db.Authors
    .OrderBy(a => a.Name)
    .Select(a => new { a.Name, Books = a.Books.Count })
    .ToListAsync(ct);
var lines = rows.Select(r => $"{r.Name}: {r.Books}").ToList();
```

**12. Integration test** (add it to `NotesApiTests`)
```csharp
[Fact]
public async Task Users_cannot_update_each_others_notes()
{
    var ada = await SignedInClient();
    var bob = await SignedInClient();
    var note = await CreateNote(ada, "Private");

    var response = await bob.PutAsJsonAsync($"/api/notes/{note.Id}", new UpdateNote("Hacked", null, true, 1));

    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    Assert.Equal("Private", (await ada.GetFromJsonAsync<NoteResponse>($"/api/notes/{note.Id}"))!.Title);
}
```

**13. API key filter**
```csharp
public sealed class ApiKeyFilter(IConfiguration config) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var expected = config["Partner:ApiKey"];                     // user secrets / environment variable
        var given = context.HttpContext.Request.Headers["X-Api-Key"].ToString();
        if (string.IsNullOrEmpty(expected) || !SameKey(expected, given))
            return TypedResults.Problem("Missing or invalid API key.", statusCode: 401);
        return await next(context);
    }

    // Hash first so both sides have equal length, then compare in constant time.
    private static bool SameKey(string a, string b) => CryptographicOperations.FixedTimeEquals(
        SHA256.HashData(Encoding.UTF8.GetBytes(a)), SHA256.HashData(Encoding.UTF8.GetBytes(b)));
}
// app.MapGroup("/partner").AddEndpointFilter<ApiKeyFilter>()
```

**14. ETag concurrency**
```csharp
app.MapGet("/authors/{id:int}", async Task<Results<Ok<Author>, NotFound>> (int id, HttpResponse res, LibraryDb db) =>
{
    if (await db.Authors.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id) is not { } author)
        return TypedResults.NotFound();
    res.Headers.ETag = $"\"{author.Version}\"";
    return TypedResults.Ok(author);
});

app.MapPut("/authors/{id:int}", async Task<Results<NoContent, NotFound, StatusCodeHttpResult>> (
    int id, RenameAuthor input, [FromHeader(Name = "If-Match")] string? ifMatch, LibraryDb db) =>
{
    if (!int.TryParse(ifMatch?.Trim('"'), out var expected))
        return TypedResults.StatusCode(StatusCodes.Status428PreconditionRequired);

    var changed = await db.Authors
        .Where(a => a.Id == id && a.Version == expected)            // check and write in one statement
        .ExecuteUpdateAsync(s => s.SetProperty(a => a.Name, input.Name)
                                  .SetProperty(a => a.Version, a => a.Version + 1));
    if (changed == 1) return TypedResults.NoContent();
    return await db.Authors.AnyAsync(a => a.Id == id)
        ? TypedResults.StatusCode(StatusCodes.Status412PreconditionFailed)
        : TypedResults.NotFound();
});
```

**15. Background job**
```csharp
builder.Services.AddSingleton(Channel.CreateBounded<Guid>(100));
builder.Services.AddSingleton<ConcurrentDictionary<Guid, string>>();
builder.Services.AddHostedService<ReportWorker>();
var app = builder.Build();

app.MapPost("/reports", async (Channel<Guid> queue, ConcurrentDictionary<Guid, string> jobs, CancellationToken ct) =>
{
    var id = Guid.CreateVersion7();
    jobs[id] = "queued";
    await queue.Writer.WriteAsync(id, ct);
    return TypedResults.Accepted($"/reports/{id}", new { id });
});
app.MapGet("/reports/{id:guid}", Results<Ok<string>, NotFound> (Guid id, ConcurrentDictionary<Guid, string> jobs) =>
    jobs.TryGetValue(id, out var status) ? TypedResults.Ok(status) : TypedResults.NotFound());

public sealed class ReportWorker(Channel<Guid> queue, ConcurrentDictionary<Guid, string> jobs) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var id in queue.Reader.ReadAllAsync(stoppingToken))
        {
            jobs[id] = "running";
            await Task.Delay(50, stoppingToken);             // pretend to work
            jobs[id] = "done";
        }
    }
}
```
The status dictionary never shrinks and dies with the process. A real version stores jobs in the database.

**16. Prove stampede protection**
```csharp
var services = new ServiceCollection();
services.AddHybridCache();
await using var provider = services.BuildServiceProvider();
var cache = provider.GetRequiredService<HybridCache>();

var calls = 0;
var results = await Task.WhenAll(Enumerable.Range(0, 100).Select(_ =>
    cache.GetOrCreateAsync("rates", async ct =>
    {
        Interlocked.Increment(ref calls);
        await Task.Delay(50, ct);
        return 42;
    }).AsTask()));

Assert.Equal(1, calls);                         // 100 callers, one factory run
Assert.All(results, r => Assert.Equal(42, r));
```

**17. Rate limit**
```csharp
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddFixedWindowLimiter("three", w => { w.PermitLimit = 3; w.Window = TimeSpan.FromMinutes(1); });
});
var app = builder.Build();
app.UseRateLimiter();
app.MapGet("/limited", () => "ok").RequireRateLimiting("three");
```
Test: call it four times and assert `429` on the last.

**18. Captive dependency**
```csharp
var services = new ServiceCollection();
services.AddScoped<RequestInfo>();
services.AddSingleton<Clockwork>();              // its constructor takes RequestInfo

// ValidateOnBuild + ValidateScopes is what WebApplication switches on in Development.
Assert.Throws<AggregateException>(() => services.BuildServiceProvider(
    new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true }));

// Fix 1: make the consumer scoped. Fix 2: keep the singleton, inject IServiceScopeFactory (§2.6).
services.AddScoped<Clockwork>();
```

**19. SSE countdown**
```csharp
app.MapGet("/countdown/{from:int:range(1,60)}", (int from, CancellationToken ct) =>
    TypedResults.ServerSentEvents(Countdown(from, ct)));

static async IAsyncEnumerable<SseItem<int>> Countdown(int from, [EnumeratorCancellation] CancellationToken ct)
{
    for (var n = from; n >= 0; n--)
    {
        yield return new SseItem<int>(n, n == 0 ? "done" : "tick");
        if (n > 0) await Task.Delay(TimeSpan.FromMilliseconds(100), ct);
    }
}
```
```csharp
var seen = new List<string>();
await using var stream = await client.GetStreamAsync("/countdown/3", ct);
await foreach (var item in SseParser.Create(stream).EnumerateAsync(ct))
    seen.Add($"{item.EventType}:{item.Data}");           // tick:3, tick:2, tick:1, done:0
```

**20. Idempotency**
```csharp
public sealed class IdempotencyFilter(HybridCache cache) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var http = context.HttpContext;
        var key = http.Request.Headers["Idempotency-Key"].ToString();
        if (key is not { Length: > 0 and <= 100 })
            return TypedResults.Problem("Send an Idempotency-Key header.", statusCode: 400);

        // GetOrCreateAsync gives us "only one caller runs this" within one server.
        var json = await cache.GetOrCreateAsync($"idem:{http.Request.Path}:{key}", async ct =>
        {
            var result = await next(context);
            var value = (result as IValueHttpResult)?.Value;
            return System.Text.Json.JsonSerializer.Serialize(value, System.Text.Json.JsonSerializerOptions.Web);
        }, new HybridCacheEntryOptions { Expiration = TimeSpan.FromHours(24), LocalCacheExpiration = TimeSpan.FromHours(24) });
        return TypedResults.Content(json, "application/json");
    }
}

app.MapPost("/charges", (Charge charge) => TypedResults.Ok(new { id = Guid.NewGuid(), charge.Amount }))
   .AddEndpointFilter<IdempotencyFilter>();
```
Good enough to learn from, not for money: the cache lives in one server and disappears on restart, the key isn't bound to a user or to the request body, and error results are remembered as well. For payments store the key in the database, in the same transaction as the charge.

**21. Test a typed client**
```csharp
public sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
        Task.FromResult(respond(request));
}

public sealed class RatesClientTests
{
    private static Samples.RatesClient Client(Func<HttpRequestMessage, HttpResponseMessage> respond) =>
        new(new HttpClient(new StubHandler(respond)) { BaseAddress = new("https://rates.test/") });

    [Fact]
    public async Task Unknown_currency_is_null() =>
        Assert.Null(await Client(_ => new(HttpStatusCode.NotFound)).GetAsync("XXX", default));

    [Fact]
    public async Task Escapes_the_path_and_reads_json()
    {
        Uri? asked = null;
        var client = Client(req =>
        {
            asked = req.RequestUri;
            return new(HttpStatusCode.OK) { Content = JsonContent.Create(new { currency = "EUR", value = 1.1 }) };
        });
        Assert.Equal(1.1m, (await client.GetAsync("EUR/../x", default))!.Value);
        Assert.Equal("/rates/EUR%2F..%2Fx", asked!.AbsolutePath);
    }
}
```

---

# 17. One-page cheat sheet

## Endpoints and results

| Need | Write |
|---|---|
| Endpoint | `app.MapGet("/orders/{id:int}", handler)` |
| Group | `var g = app.MapGroup("/orders").RequireAuthorization();` |
| Many query values | `([AsParameters] OrderQuery q) => …` |
| Header / form / keyed service | `[FromHeader(Name="X")]` / `[FromForm]`, `IFormFile` / `[FromKeyedServices("k")]` |
| Typed outcomes | `Results<Ok<T>, NotFound> (int id) => …` |
| 201 | `TypedResults.CreatedAtRoute(dto, "GetOrder", new { id })` |
| Error body | `TypedResults.Problem("why", statusCode: 409)` |
| Validation 🆕 10 | `builder.Services.AddValidation()` |
| Stream 🆕 10 | `TypedResults.ServerSentEvents(items)` |

## Services

| Need | Write | Common pitfall |
|---|---|---|
| Lifetimes | `AddSingleton` / `AddScoped` / `AddTransient` | Captive dependency |
| Options | `AddOptions<T>().BindConfiguration("X").ValidateDataAnnotations().ValidateOnStart()` | Reading raw strings everywhere |
| Database | `AddDbContext<Db>(o => o.UseSqlite(cs))` | Sharing a context between threads |
| Errors | `AddProblemDetails()`, `AddExceptionHandler<T>()` + `UseExceptionHandler()` | Leaking `ex.Message` |
| JWT | `AddAuthentication().AddJwtBearer(o => { o.Authority; o.Audience; })` | Switching validation off |
| Policies | `AddAuthorizationBuilder().AddPolicy(…).SetFallbackPolicy(…)` | No ownership check |
| HTTP client | `AddHttpClient<T>().AddStandardResilienceHandler()` | Retrying a POST |
| Cache | `AddHybridCache()` / `AddOutputCache()` | A key that lacks the tenant/user |
| Rate limit | `AddRateLimiter` + `UseRateLimiter` | One global bucket |
| Background | `AddHostedService<T>()` | An exception stops the host |
| Health | `AddHealthChecks()` + `MapHealthChecks("/health")` | Database in the liveness probe |
| OpenAPI | `AddOpenApi()` + `MapOpenApi()` | `Results.Ok` hides types |

## EF Core

| Need | Write |
|---|---|
| Read to a DTO | `db.Orders.Where(…).Select(o => new Dto(…)).ToListAsync(ct)` |
| Page | `.OrderBy(…).ThenBy(o => o.Id).Skip(…).Take(…)` |
| Load to change | `await db.Orders.FirstOrDefaultAsync(o => o.Id == id, ct)`, change, `SaveChangesAsync(ct)` |
| Bulk | `.ExecuteUpdateAsync(…)` / `.ExecuteDeleteAsync(ct)` |
| See the SQL | `query.ToQueryString()` |
| Concurrency | `.IsConcurrencyToken()` → catch `DbUpdateConcurrencyException` → 409 |
| Migrations | `dotnet ef migrations add X` · `dotnet ef database update` · `dotnet ef migrations script --idempotent` |

## Pipeline order

```
ForwardedHeaders → ExceptionHandler → HSTS/HTTPS → StaticFiles → Routing → CORS
→ Authentication → Authorization → RateLimiter → Compression → OutputCache → endpoints
```

## CLI

| Command | Use |
|---|---|
| `dotnet new webapi -n X` | New API |
| `dotnet watch` | Run + hot reload |
| `dotnet user-secrets set "A:B" "v"` | Development secret |
| `dotnet user-jwts create` | Test token |
| `dotnet list package --vulnerable --include-transitive` | Security audit |
| `dotnet nuget why <project> <package>` | Who pulls this in? |
| `dotnet publish -c Release -t:PublishContainer` | Container image |
| `dotnet-counters monitor -n X` | Live metrics |

## Rules to tattoo on your brain

1. **Order** in the pipeline is behaviour.
2. A service may only depend on things that **live at least as long**.
3. `DbContext`: one per request, never shared, never in a singleton.
4. **`await` everything**, pass the `CancellationToken`, block nothing.
5. Records in and out; **entities stay inside**.
6. Every query by id asks: **does this belong to the caller?**
7. Validate at the edge, enforce invariants in the domain, guarantee with **database constraints**.
8. Expected failures are **returned**; bugs are thrown and become one clean 500.
9. **No secrets in git**. Leaked means rotated.
10. Page every list, time out every call, limit every body.
11. Measure first: it's probably the **database**.
12. Test over **HTTP** against a real database engine.

**Where next?** [`07-backend-patterns-and-distributed-systems.md`](./07-backend-patterns-and-distributed-systems.md) covers what happens when many requests, instances and services share data: races, isolation levels, messaging, outbox, Saga, resilience and scaling.

---
