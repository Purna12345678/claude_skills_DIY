# .NET Feature Evolution: Stage by Stage, Framework by Framework

> Prerequisites: [01-why-dotnet-and-frameworks.md](./01-why-dotnet-and-frameworks.md), [02-problems-aspnetcore-solves.md](./02-problems-aspnetcore-solves.md)

Each stage is broken down into the **features it introduced**. For every feature:

- 🎯 **Solves:** the pain that made someone build it
- ⚙️ **How it works:** what actually happens under the hood
- ⚠️ **Left behind:** the new problem it created (which a *later* stage solves)

Each stage ends with a 🧭 **Lesson for today**: the principle that's still true when the technology is gone, and where the same mistake hides in modern code. The stages tell you *what happened*. The lessons are what will make you a better developer, so don't skip them, even if you never touch Web Forms.

This file is about **history and reasons**. For how to use things today, go to [04 (C# syntax, LINQ, async)](./04-csharp-modern-syntax.md), [05 (types and OOP)](./05-csharp-type-system-and-oop-guide.md) and [06 (ASP.NET Core)](./06-aspnetcore-guide.md).

**Reading the code blocks:** code in Stages 0–5 is mostly **legacy**. It runs only on Windows with IIS and .NET Framework, and it's here so you recognize it in an old codebase, not so you copy it. 🆕 marks .NET 10/11 or C# 14/15 features.

---

## Table of Contents

| Stage | Years | What arrived |
|---|---|---|
| [Stage 0: CGI, COM and Classic ASP](#stage-0-cgi-com-and-classic-asp-19932001) | 1993–2001 | CGI, ISAPI, COM, script pages, ADO recordsets |
| [Stage 1: The CLR and .NET Framework 1.x](#stage-1-the-clr-and-net-framework-1x-20022005) | 2002–2005 | IL + JIT, garbage collector, assemblies, C#, HTTP pipeline, ADO.NET |
| [Stage 2: Web Forms](#stage-2-web-forms-20022010) | 2002–2010 | Server controls, postback, ViewState, page life cycle, UpdatePanel |
| [Stage 3: Generics, LINQ and Entity Framework](#stage-3-generics-linq-and-entity-framework-20052013) | 2005–2013 | Generics, LINQ, expression trees, change tracking, Code First |
| [Stage 4: ASP.NET MVC](#stage-4-aspnet-mvc-20092013) | 2009–2013 | Controllers, routing, model binding, filters, Razor, NuGet |
| [Stage 5: Web API, OWIN and SignalR](#stage-5-web-api-owin-and-signalr-20122014) | 2012–2014 | REST endpoints, content negotiation, middleware, real-time |
| [Stage 6: The Async Story](#stage-6-the-async-story-2002present) | 2002–now | APM, EAP, Task, async/await, async streams, Runtime Async |
| [Stage 7: .NET Core and ASP.NET Core](#stage-7-net-core-and-aspnet-core-20162018) | 2016–2018 | Cross-platform, CLI, Kestrel, middleware, built-in DI, options, tag helpers, EF Core |
| [Stage 8: Hosts, Pages and Services](#stage-8-hosts-pages-and-services-20172019) | 2017–2019 | Razor Pages, generic host, workers, endpoint routing, gRPC |
| [Stage 9: Blazor](#stage-9-blazor-2019present) | 2019–now | C# components on the server, in WebAssembly, and with render modes |
| [Stage 10: One .NET and Minimal APIs](#stage-10-one-net-and-minimal-apis-2020present) | 2020–now | Unified .NET, yearly releases, minimal hosting, OpenAPI |
| [Stage 11: Performance, Source Generators and Native AOT](#stage-11-performance-source-generators-and-native-aot-2018present) | 2018–now | `Span<T>`, tiered JIT, PGO, source generators, trimming, AOT |
| [Stage 12: Cloud Native](#stage-12-cloud-native-2018present) | 2018–now | Containers, health checks, OpenTelemetry, resilience, HybridCache, Aspire |
| [Stage 13: .NET 10 and 11 Today](#stage-13-net-10-and-11-today-2025present) | 2025–now | Built-in validation, server-sent events, file-based apps, unions |
| [Stage 14: The Platform Absorbs the Best Ideas](#stage-14-the-platform-absorbs-the-best-ideas) | always | Library features that became built-in |
| [Working with Legacy .NET Code](#working-with-legacy-net-code) | | Reading old code, characterization tests, what to upgrade first, strangler fig |
| [How to Evaluate a New Technology](#how-to-evaluate-a-new-technology) | | Questions, experiments, a worked example |
| [Master Summary Table](#master-summary-table) | | |
| [The Big Patterns to Remember](#the-big-patterns-to-remember) | | |
| [Check Yourself](#check-yourself) | | Four tiers of questions with reasoned answers |

**The release dates that matter:**

```
1996  Classic ASP            2009  ASP.NET MVC 1        2019  .NET Core 3.0
2002  .NET Framework 1.0     2010  .NET Framework 4.0   2020  .NET 5  ("Core" dropped)
2005  .NET Framework 2.0     2012  4.5 + async/await    2021  .NET 6  (minimal APIs)
2007  3.5 + LINQ             2013  MVC 5, Web API 2     2023  .NET 8  (Blazor unified)
2008  3.5 SP1 + EF 1         2016  .NET Core 1.0        2025  .NET 10 (LTS)
                                                        2026  .NET 11 (STS)
```

---

# Stage 0: CGI, COM and Classic ASP (1993–2001)

Before .NET, a "Microsoft web app" was a mix of unrelated technologies glued together inside the IIS web server.

### Feature 0.1: CGI, One Process per Request (1993)

- 🎯 **Solves:** static files can't show "Hello, Ada" or today's prices.
- ⚙️ **How it works:** the web server starts **a program** for each request. Request details arrive as environment variables and standard input; whatever the program prints is the response.

```
Browser ─ GET /cgi-bin/hello.exe?name=Ada ─► Web server ─ start process ─► hello.exe
Browser ◄──────────── HTML ───────────────── Web server ◄── stdout ─────── hello.exe (exits)
```

- ⚠️ **Left behind:** starting a process per request is slow and memory hungry, especially on Windows, where processes are expensive. Nothing can be kept between requests, such as a database connection.

### Feature 0.2: ISAPI, Code Loaded into the Server (mid-1990s)

- 🎯 **Solves:** the process-per-request cost of CGI.
- ⚙️ **How it works:** you write a C/C++ **DLL** and IIS loads it once into its own process. An **extension** answers requests for a file type; a **filter** sees every request. Each request then uses a thread, not a process.
- ⚠️ **Left behind:** C++ only, and a crash or memory leak in your DLL could take the whole web server down. But the shape survived: ASP and ASP.NET were both ISAPI extensions, and "filter sees every request" is the ancestor of middleware.

### Feature 0.3: COM, Reusable Binary Components (1993)

- 🎯 **Solves:** a component written in C++ should be usable from Visual Basic, and the other way round.
- ⚙️ **How it works:**
  - A component exposes **interfaces**, each identified by a GUID.
  - Components are listed in the **Windows registry**, so a name like `ADODB.Connection` can be turned into a DLL path.
  - Memory is managed by **reference counting**: `AddRef()` when you hold it, `Release()` when you're done.
- ⚠️ **Left behind:**
  - **"DLL hell":** one machine-wide registration per component. Installing app B replaces a shared DLL and breaks app A.
  - Forget one `Release()` and you leak. Two objects that point at each other never get freed.

### Feature 0.4: Classic ASP, HTML with Script Inside (December 1996, IIS 3.0)

- 🎯 **Solves:** writing a C++ DLL to change one line of HTML is absurd.
- ⚙️ **How it works:** a `.asp` file is HTML with `<% %>` blocks. The server **interprets** the script (usually VBScript) from top to bottom and writes the output into the response. A few built-in objects do the work: `Request`, `Response`, `Session`, `Application`, `Server`.

```asp
<%
Dim conn, rs
Set conn = Server.CreateObject("ADODB.Connection")
conn.Open Application("ConnString")
Set rs = conn.Execute("SELECT Name, Price FROM Products WHERE Category = '" & Request("cat") & "'")
%>
<ul>
<% Do While Not rs.EOF %>
  <li><%= rs("Name") %>: <%= rs("Price") %></li>
<%   rs.MoveNext
   Loop
   conn.Close %>
</ul>
```

Save, refresh, done. That speed is why it won.

- ⚠️ **Left behind:** look at how much is wrong in so little code:
  - **SQL injection** (`Request("cat")` is glued into the query) and **XSS** (nothing is HTML-encoded)
  - SQL, logic and HTML in one file ("spaghetti code"), hard to test
  - no types: a typo in a variable name is just an empty variable
  - interpreted on each request, and errors appear only when that line runs

### Feature 0.5: ADO and Recordsets

- 🎯 **Solves:** one data API for many databases.
- ⚙️ **How it works:** a **Recordset** is a cursor over query results: read the current row, call `MoveNext`, repeat until `EOF`. The database connection normally stays open all the while.
- ⚠️ **Left behind:** open connections are scarce, so holding one while building a page limits how many users you can serve. This leads directly to ADO.NET's "open late, close early" design.

> **Meanwhile, in 1995–96,** Java arrived with a virtual machine, a garbage collector and one big class library. Microsoft's answer became .NET.

### 🧭 Lesson for today: Never Let Data Become Code

**The principle.** Injection isn't a classic ASP problem. It happens whenever **data from outside is pasted into text that something else will interpret**: SQL, HTML, a shell command, a log line, or a prompt for an AI model. The cure is always the same: keep instructions and data in **separate channels**, so that the interpreter can never confuse them.

**The same mistake in modern code.** These two lines look almost identical:

```csharp
db.Orders.FromSqlRaw($"SELECT * FROM Orders WHERE Customer = '{name}'")   // ❌
db.Orders.FromSql($"SELECT * FROM Orders WHERE Customer = {name}")        // ✅
```

With `name` set to `Ada' OR 1=1 --`, EF Core 11 logs:

```sql
SELECT * FROM Orders WHERE Customer = 'Ada' OR 1=1 --'      -- first line: returns every order
SELECT * FROM Orders WHERE Customer = @p0                   -- second line: returns nothing
```

Why? `FromSqlRaw` takes a `string`, so C# has already glued everything together before EF sees it. `FromSql` takes a `FormattableString`: EF receives the template and the values **separately**, and turns each value into a parameter. The compiler gives warning `EF1002` for the first line. That's a warning to treat as an error.

**Where the easy answer stops.** A column name in `ORDER BY` can't be a parameter. Don't try to "clean" the input; **choose from a list you wrote yourself** (`sort switch { "price" => ..., _ => ... }`).

**A review question to keep for life:** *"Who controls this string, and who will interpret it?"*

---

# Stage 1: The CLR and .NET Framework 1.x (2002–2005)

.NET Framework 1.0 shipped in early 2002, and 1.1 followed in 2003. The big idea: a **managed runtime** underneath every language, and **one library** on top.

### Feature 1.1: The CLR, IL and JIT Compilation

- 🎯 **Solves:** C++ is fast but unsafe, VB and script are safe but slow, and they don't mix well.
- ⚙️ **How it works:** compilation happens in **two steps**.

```
C# ─────┐
VB ─────┼─► compiler ─► IL + metadata (.dll/.exe) ─► JIT ─► machine code
F# etc. ┘   (build time)      CPU-neutral           (run time, per method, first call)
```

  1. The language compiler produces **IL** (Intermediate Language) plus **metadata** describing every type.
  2. At run time the **JIT** compiles each method to real machine code the first time it's called.
  3. The runtime checks types, array bounds and casts, so a bug throws an exception instead of corrupting memory.

All languages share the **Common Type System**: a C# `int` and a VB `Integer` are both `System.Int32`, so a class written in one can be inherited in the other.

- ⚠️ **Left behind:** JIT work costs **startup time**, and you must install a runtime. Stage 11 (ReadyToRun, Native AOT) is the answer, 15+ years later.

### Feature 1.2: The Garbage Collector

- 🎯 **Solves:** COM's reference counting and C++'s `delete`: leaks, double frees, use after free.
- ⚙️ **How it works:** objects are allocated by moving a pointer forward (very cheap). When needed, the GC finds everything still **reachable** from roots (locals, statics) and reclaims the rest. Cycles aren't a problem. It's **generational**, because most objects die young:

```
Gen 0: new objects        collected often, very fast
   │ survives
Gen 1: buffer zone        collected sometimes
   │ survives
Gen 2: long-lived         collected rarely, expensive
(Large objects, 85,000 bytes and up, live in a separate heap collected with Gen 2)
```

- ⚠️ **Left behind:** the GC handles **memory only**. Files, sockets and database connections still need closing, which gave us `IDisposable` and `using`. GC pauses also became something to tune.

### Feature 1.3: Assemblies and Metadata

- 🎯 **Solves:** DLL hell and the registry.
- ⚙️ **How it works:** a .NET DLL (an **assembly**) describes itself: name, version, types, dependencies. No registry needed; put it in the app's `bin` folder and it works ("xcopy deployment"). Shared, signed assemblies could go into the **Global Assembly Cache (GAC)**, with several versions side by side.

Metadata also makes **reflection** and **attributes** possible: code can ask "which methods here are marked `[WebMethod]`?" Almost every framework you'll meet is built on that.

- ⚠️ **Left behind:** the framework itself was still **installed machine-wide and updated in place**, so Microsoft could hardly ever change behavior. Version mismatches moved into `web.config` as "binding redirects". .NET Core later fixes this with side-by-side and self-contained runtimes.

### Feature 1.4: C# and One Base Class Library

- 🎯 **Solves:** every technology (VB, MFC, ATL, script) had its own libraries for strings, files and networking.
- ⚙️ **How it works:** C# 1.0 is a C-family language designed for the CLR: classes, interfaces, properties, events, delegates, single inheritance. The **Base Class Library** (`System.IO`, `System.Net`, `System.Collections`, `System.Xml`) is shared by all languages.

```csharp
ArrayList prices = new ArrayList();
prices.Add(10);                    // int is boxed into an object
prices.Add("oops");                // compiles!
int first = (int) prices[0];       // cast + unboxing
int second = (int) prices[1];      // InvalidCastException at run time
```

- ⚠️ **Left behind:** as you can see, collections hold `object`. Boxing, casts and run-time errors everywhere. Generics (Stage 3) fix it.

### Feature 1.5: The ASP.NET HTTP Pipeline (`HttpContext`, Modules, Handlers)

- 🎯 **Solves:** cross-cutting work (authentication, logging, caching) copied into every `.asp` page.
- ⚙️ **How it works:** each request becomes an `HttpContext` that travels through a pipeline:
  - **HTTP modules** subscribe to events (`BeginRequest`, `AuthenticateRequest`, `EndRequest`...) for **every** request.
  - One **HTTP handler** produces the response. A `.aspx` page is just a handler.

```csharp
public class TimingModule : IHttpModule
{
    public void Init(HttpApplication app)
    {
        app.BeginRequest += delegate { HttpContext.Current.Items["start"] = DateTime.UtcNow; };
        app.EndRequest += delegate
        {
            DateTime start = (DateTime) HttpContext.Current.Items["start"];
            Trace.Write("Took " + (DateTime.UtcNow - start));
        };
    }
    public void Dispose() { }
}
```

(The anonymous `delegate` syntax needs C# 2.0; 1.x needed named methods.)

- ⚠️ **Left behind:**
  - Order depends on **a fixed list of events** plus registration in `web.config`, hard to see and hard to change.
  - `HttpContext.Current` is a **static** you can reach from anywhere, so business code quietly depended on the web and couldn't be unit tested.
  - Everything lives in `System.Web.dll`, tied to IIS and Windows. **Remember this name;** escaping it is the plot of Stages 5–7.

### Feature 1.6: ADO.NET, Connected and Disconnected Data

- 🎯 **Solves:** ADO recordsets kept connections open too long, and string-built SQL was dangerous.
- ⚙️ **How it works:**
  - **Connected:** `SqlConnection` + `SqlCommand` + `SqlDataReader`, a fast forward-only stream.
  - **Disconnected:** `SqlDataAdapter` fills an in-memory `DataSet`, then the connection closes.
  - **Connection pooling:** `Close()` returns the real connection to a pool, so opening is cheap.
  - **Parameters** are sent separately from the SQL text, so input can never become SQL.

```csharp
using (SqlConnection conn = new SqlConnection(connectionString))
using (SqlCommand cmd = new SqlCommand("SELECT Name, Price FROM Products WHERE Category = @cat", conn))
{
    cmd.Parameters.AddWithValue("@cat", category);     // data, never SQL
    conn.Open();
    using (SqlDataReader reader = cmd.ExecuteReader())
    {
        while (reader.Read())
        {
            string name = reader.GetString(0);         // position and type: your problem
            decimal price = reader.GetDecimal(1);
        }
    }
}
```

This is **still the bottom layer today**. EF Core and Dapper both sit on it.

- ⚠️ **Left behind:** 15 lines to read two columns, and SQL in strings that the compiler can't check. Rename a column and you find out in production.

### Feature 1.7: XML Web Services (ASMX)

- 🎯 **Solves:** calling code on another machine, across languages, through firewalls.
- ⚙️ **How it works:** mark a method with `[WebMethod]`. ASP.NET generates a **WSDL** document (the contract) and handles **SOAP** (XML messages over HTTP). "Add Web Reference" generates a typed client.

```csharp
public class PriceService : WebService
{
    [WebMethod]
    public decimal GetPrice(int productId) { return 9.99m; }
}
```

- ⚠️ **Left behind:** large XML messages and an HTTP used only as a tunnel (always POST, usually no caching). In 2006 **WCF** generalized the idea to many transports, at the price of famously heavy XML configuration. Contract-first, generated clients come back lighter as **gRPC** and **OpenAPI**.

### 🧭 Lesson for today: Automatic Doesn't Mean "Not Your Problem"

**The principle.** A runtime can take over the **mechanics** of a job (freeing memory), but not the **meaning** (when is this data no longer needed?). The GC frees what's *unreachable*. If you accidentally keep a reference, it's reachable, so it stays. That's a memory leak in a language "without memory leaks".

**The same mistake in modern code.** Can you spot why this service slowly eats all memory?

```csharp
public class PriceFeed { public event Action<decimal>? PriceChanged; }        // registered as singleton

public class OrderPricer                                                      // registered as scoped
{
    private readonly byte[] _buffer = new byte[100_000];
    public OrderPricer(PriceFeed feed) => feed.PriceChanged += OnPriceChanged;
    private void OnPriceChanged(decimal price) => _buffer[0]++;
}
```

An event is a list of references. The singleton lives forever, and it now points at **every** `OrderPricer` ever created. *The long-lived object holds the short-lived one.* Static dictionaries used as caches, and timers, do the same.

**How it looks in production, and how to investigate:**

| Step | What you do |
|---|---|
| Symptom | Memory rises for days, a restart "fixes" it, Gen 2 collections get longer |
| Confirm | `dotnet-counters monitor -p <pid>`: does heap size after Gen 2 collections keep growing? |
| Find what | `dotnet-gcdump collect -p <pid>` twice, some time apart. Compare: which type's count only grows? |
| Find who | Follow the path to the root: *who* still references it? |
| Fix | Unsubscribe in `Dispose`, put a size limit or expiration on the cache |
| Prevent | Review rule: every `+=` on a longer-lived object needs a matching `-=` |

**A second lesson, from `HttpContext.Current`.** Global state that you can reach from anywhere is convenient today and expensive later, because dependencies become **invisible**. Its modern relatives are `DateTime.Now` in business rules, static service locators, and `IHttpContextAccessor` deep inside a domain service. Pass the thing you need (`userId`, `TimeProvider`), not the world it comes from.

---

# Stage 2: Web Forms (2002–2010)

ASP.NET 1.0's headline feature. The goal: let desktop Visual Basic developers build web apps by dragging buttons onto a form and double-clicking them. To do so, it had to **hide HTTP**.

### Feature 2.1: Server Controls and Code-Behind

- 🎯 **Solves:** the HTML/script spaghetti of classic ASP.
- ⚙️ **How it works:** markup goes into `.aspx`, logic into a C# **code-behind** class. Tags with `runat="server"` become **objects** in a control tree on the server. At the end, each control **renders itself** to HTML.

```aspx
<%@ Page Language="C#" CodeBehind="Greet.aspx.cs" Inherits="Shop.Greet" %>
<form runat="server">
  <asp:TextBox ID="NameBox" runat="server" />
  <asp:Button ID="GreetButton" Text="Greet" OnClick="GreetButton_Click" runat="server" />
  <asp:Label ID="Message" runat="server" />
</form>
```

```csharp
public partial class Greet : Page
{
    protected void GreetButton_Click(object sender, EventArgs e)
    {
        Message.Text = "Hello, " + Server.HtmlEncode(NameBox.Text);
    }
}
```

- ⚠️ **Left behind:** you don't control the HTML. IDs became things like `ctl00_Main_NameBox`, which made CSS and JavaScript painful.

### Feature 2.2: Postback, a Click That Is Really a POST

- 🎯 **Solves:** the browser has a click, the server has a C# method, and HTTP offers no events.
- ⚙️ **How it works:** the whole page is **one `<form>`** that posts back to **itself**.

```
1. User clicks → browser POSTs the entire form to Greet.aspx
     __EVENTTARGET names the control (submit buttons send their own name)
2. Server builds a brand-new Page object and control tree
3. Restores the previous state (ViewState), applies the posted values
4. Works out which control caused this → raises GreetButton_Click
5. Renders the whole page again and sends it back
```

- ⚠️ **Left behind:** each interaction is a full round trip and a full re-render. Refresh gives "resubmit this form?". Links that should be simple GETs turn into JavaScript POSTs, so they can't be bookmarked.

### Feature 2.3: ViewState

- 🎯 **Solves:** HTTP is stateless and the page object is thrown away after each request, but a desktop-style `Label.Text = "Hi"` is expected to "stick".
- ⚙️ **How it works:** after the page is initialized, controls **track changes** to their properties. Those changes are serialized, Base64-encoded, signed, and put in a **hidden field**. The browser sends it back at the next postback.

```html
<input type="hidden" name="__VIEWSTATE" value="/wEPDwUKMTY1NDU2MTA1MmQYAQUe..." />
```

A detail that confuses everyone: a `TextBox` keeps its text **without** ViewState, because browsers post input values anyway. ViewState is for what browsers *don't* send: label text, grid rows, colors.

- ⚠️ **Left behind:**
  - A data grid could add **hundreds of KB** to each page, both down **and** up.
  - It's encoded and signed, but **not encrypted by default**, so people can read what you put there. If the signing key leaks, attackers can forge it, which has led to remote code execution on real servers.

### Feature 2.4: The Page Life Cycle

- 🎯 **Solves:** restoring state, applying input, raising events and rendering must happen in a strict order.
- ⚙️ **How it works:**

```
PreInit → Init → [load ViewState] → [load posted values] → Load
        → control events (Changed, then Click) → PreRender → [save ViewState] → Render → Unload
```

```csharp
protected void Page_Load(object sender, EventArgs e)
{
    if (!IsPostBack)            // the most famous line in Web Forms
        BindGrid();             // without the check, you overwrite the user's edits on each click
}
```

- ⚠️ **Left behind:** you had to memorize it. Create a dynamic control in the wrong phase and its events silently never fire. Unit testing is nearly impossible, since a page needs the full pipeline.

### Feature 2.5: Data Binding, Master Pages, Membership (2.0, 2005)

- 🎯 **Solves:** table markup, repeated layouts and login screens written again and again.
- ⚙️ **How it works:**
  - **`GridView` + data source controls:** paging, sorting and editing with almost no code.
  - **Master pages:** one layout with `ContentPlaceHolder` slots (today: Razor layouts).
  - **Membership and Roles providers:** pluggable user storage (today: ASP.NET Core Identity).
- ⚠️ **Left behind:** superb demos, but `SqlDataSource` puts SQL **in the markup**, and anything the control didn't foresee was a fight.

### Feature 2.6: ASP.NET AJAX and `UpdatePanel` (2007)

- 🎯 **Solves:** Gmail and Google Maps had shown pages that didn't flash and reload.
- ⚙️ **How it works:** wrap part of a page in an `UpdatePanel`. JavaScript intercepts the postback, sends it with `XMLHttpRequest`, and replaces only that panel's HTML.

```aspx
<asp:ScriptManager runat="server" />
<asp:UpdatePanel runat="server">
  <ContentTemplate>
    <asp:Label ID="Clock" runat="server" />
    <asp:Button Text="Refresh" OnClick="Refresh_Click" runat="server" />
  </ContentTemplate>
</asp:UpdatePanel>
```

- ⚠️ **Left behind:** it looks partial, but the **whole form with all ViewState** is still uploaded and the **whole page life cycle** still runs. The abstraction hid the cost.

> **The lesson of Web Forms:** an abstraction that hides HTTP helps on day 1 and hurts from day 100. It still runs on .NET Framework 4.8.1 (supported as part of Windows), but it was **never ported to .NET Core**. Interestingly, Blazor (Stage 9) returns to "components and events in C#" with a much better foundation.

### 🧭 Lesson for today: Every Abstraction Leaks, so Learn One Level Below

**The principle.** Abstractions aren't bad. You couldn't work without them. But an abstraction hides **cost** and **failure**, and both come back in production. The professional habit: whatever layer you work in, understand **the layer directly beneath it** well enough to predict what it does.

| You work with | Look one level below at | With |
|---|---|---|
| Web Forms | HTML, hidden fields, POST size | Browser network tab |
| EF Core | The SQL, and how many queries | Command logging, `ToQueryString()` |
| Blazor Server | SignalR messages, memory per circuit | Browser network tab (WebSocket frames), counters |
| `HttpClient` | Connections, DNS, timeouts | OpenTelemetry traces |
| `async` | Thread pool, continuations | `dotnet-counters` |

**The same mistake in modern code.** ViewState lives on whenever people put state in the client and forget two things: its **size**, and **who can change it**.

```csharp
app.MapPost("/checkout", (CheckoutRequest r) => Charge(r.ProductId, r.Price * r.Quantity));   // ❌
```

> **Senior reviewer:** "The price comes from the browser. Anyone can send `"price": 0.01`. The client may tell us *what* it wants; the server decides *what it costs*."

```csharp
app.MapPost("/checkout", async (CheckoutRequest r, ShopDb db) =>
{
    var product = await db.Products.FindAsync(r.ProductId);
    return product is null ? Results.NotFound() : Results.Ok(Charge(product.Id, product.Price * r.Quantity));
});
```

(One more question from the same reviewer: what happens with `Quantity: -5`?)

**A fair judgement.** Web Forms wasn't stupid. For internal tools with 50 users it delivered value for years. It hurt when it was used for public, high-traffic sites. *A tool is good or bad for a context, not in itself.* Ask the same about Blazor Server, microservices or any low-code platform.

---

# Stage 3: Generics, LINQ and Entity Framework (2005–2013)

While Web Forms ruled the UI, the **language and data layer** changed completely. Most of what makes C# feel like C# arrived here. (Usage is in [04](./04-csharp-modern-syntax.md) and [05](./05-csharp-type-system-and-oop-guide.md); this is the story.)

### Feature 3.1: Generics (.NET 2.0 / C# 2.0, 2005)

- 🎯 **Solves:** the `ArrayList` problem from 1.4: boxing, casts, run-time surprises.
- ⚙️ **How it works:** types take **type parameters**, and support is built into the **CLR itself**, not only the compiler. For value types the JIT produces **specialized machine code** (`List<int>` stores real ints, no boxing). For reference types it shares one copy, because all references are the same size.

```csharp
var list = new List<int> { 1, 2, 3 };
int first = list[0];              // no cast, no boxing
// list.Add("oops");              // compile error
```

(Java chose **type erasure** the year before: generics vanish at run time. In .NET, `typeof(List<int>)` really exists. DI registrations such as `ILogger<Mailer>` depend on it.)

- ⚠️ **Left behind:** two parallel sets of collections (`System.Collections` and `System.Collections.Generic`), and the old one never went away.

### Feature 3.2: Nullable Value Types, Iterators, Anonymous Methods (2005)

- 🎯 **Solves:** a database column can be `NULL` but an `int` can't; writing an enumerator by hand takes a whole class; passing a small piece of behavior needs a named method.
- ⚙️ **How it works:** `int?` is `Nullable<int>` (value + flag). `yield return` makes the compiler generate a **state machine** class. `delegate(int x) { ... }` becomes a hidden method plus a closure object for captured variables.
- ⚠️ **Left behind:** each looked small on its own, but they are the parts LINQ and `async` are built from. Remember the state machine: it comes back in Stage 6.

### Feature 3.3: LINQ (.NET 3.5 / C# 3.0, November 2007)

- 🎯 **Solves:** one query language for objects, another for SQL, another for XML, and hand-written loops for everything.
- ⚙️ **How it works:** LINQ isn't one feature but **six small ones working together**:

| C# 3.0 feature | Role in LINQ |
|---|---|
| Extension methods | `Where` / `Select` appear on every `IEnumerable<T>` |
| Lambdas | `o => o.Total > 50` |
| Type inference (`var`) | Names for types you can't write |
| Anonymous types | `new { o.Customer, Sum = ... }` |
| Object initializers | Build a result in one expression |
| Query syntax | `from ... where ... select`, translated into method calls |

```csharp
var totals =
    from o in orders
    where o.Total > 50
    group o by o.Customer into g
    orderby g.Key
    select new { Customer = g.Key, Sum = g.Sum(o => o.Total) };
```

Most operators are **lazy**: nothing runs until you enumerate, and each item flows through the whole chain one at a time (thanks to `yield`).

- ⚠️ **Left behind:** laziness surprises people. Enumerate twice and the work (or the SQL query) runs twice.

### Feature 3.4: Expression Trees, Code as Data (2007)

- 🎯 **Solves:** a compiled lambda can only be *run*. To turn `o.Total > 50` into SQL, a library must be able to **read** it.
- ⚙️ **How it works:** assign a lambda to `Expression<Func<...>>` and the compiler emits code that **builds a tree describing the lambda** instead of compiling it.

```csharp
Func<Order, bool> code = o => o.Total > 50;               // compiled: can only be run
Expression<Func<Order, bool>> data = o => o.Total > 50;   // data: can be read and translated
Console.WriteLine(((BinaryExpression)data.Body).NodeType);   // GreaterThan
```

```
        GreaterThan                    IEnumerable<T>.Where(Func)        → runs in memory
        /         \                    IQueryable<T>.Where(Expression)   → translated to SQL
 o.Total           50
```

This one difference is the whole `IEnumerable` versus `IQueryable` story.

- ⚠️ **Left behind:** the compiler accepts **any** C# there, but SQL can't express any C#. You find out at run time that your own method "could not be translated".

### Feature 3.5: Entity Framework and Change Tracking (2008)

- 🎯 **Solves:** the ADO.NET boilerplate, and the **object-relational mismatch** (objects have references and inheritance; tables have foreign keys).
- ⚙️ **How it works:**
  1. You query with LINQ; the provider walks the expression tree and generates SQL.
  2. Rows become objects, and the context remembers a **snapshot** of their original values.
  3. You just change properties.
  4. `SaveChanges()` compares current values with the snapshot, and issues only the needed `INSERT`/`UPDATE`/`DELETE` in one transaction.

```
load ─► snapshot {Price: 10}     you: product.Price = 12
SaveChanges ─► compare 10 ≠ 12 ─► UPDATE Products SET Price = 12 WHERE Id = 7
```

(LINQ to SQL shipped a bit earlier, in .NET 3.5, SQL Server only. EF replaced it as the recommended option.)

- ⚠️ **Left behind:** the 2008 version was criticized heavily: a large XML model file (**EDMX**) edited in a designer, constant merge conflicts, entities forced to inherit from an EF base class. Also **N+1 queries** through lazy loading, a trap that's still with us.

### Feature 3.6: Code First and Migrations (EF 4.1, 2011; migrations in 4.3, 2012)

- 🎯 **Solves:** the EDMX designer.
- ⚙️ **How it works:** plain C# classes **are** the model. Conventions fill in the rest (`Id` → primary key, `CustomerId` → foreign key). **Migrations** compare your model with the last known one and generate C# code that upgrades the schema, so database changes go into source control.

```csharp
public class ShopContext : DbContext
{
    public DbSet<Order> Orders { get; set; }
}
// Package Manager Console:  Add-Migration AddOrderNotes   then   Update-Database
```

- ⚠️ **Left behind:** EF 6 (2013) was good but still tied to .NET Framework for years, and slow to start. EF Core (7.8) is a **rewrite**.

> **Side story, 2011:** the Stack Overflow team released **Dapper**, a "micro-ORM": you write the SQL, it maps rows to objects. The split between "generate my SQL" and "just map it" exists to this day.

### 🧭 Lesson for today: Know *When* and *Where* Your Code Runs

**The principle.** Declarative code says **what** you want, and something else decides when and where to do it. That's powerful, as long as you always know **the moment it runs** and **the machine it runs on**.

**Debug this.** The page got slower every month. The code looks clean, and all tests pass:

```csharp
public class BadRepo(ShopDb db) { public IEnumerable<Order> All() => db.Orders; }

var count = new BadRepo(db).All().Where(o => o.Customer == "Ada").Count();
```

Look at the log before you read on. For this, EF Core sends:

```sql
SELECT "o"."Id", "o"."Customer", "o"."Total" FROM "Orders" AS "o"
```

There's no `WHERE`. The **whole table** travels to your server, and C# counts there. Change one word, `IEnumerable<Order>` → `IQueryable<Order>`, and it becomes:

```sql
SELECT COUNT(*) FROM "Orders" AS "o" WHERE "o"."Customer" = 'Ada'
```

The variable's **static type** decides which `Where` the compiler picks (see 3.4). With 10 test rows nobody notices. With 2 million rows it's an outage. **How to prevent it:** log the SQL in development, test with realistic amounts of data, and read the query for each new endpoint once.

**What experienced developers disagree on.** Should a repository return `IQueryable`?
- *Yes:* callers can filter, page and project efficiently.
- *No:* queries spread everywhere, and any caller can write one that can't be translated.
- *A third view:* `DbContext` already **is** a repository and unit of work. Wrap it only if the wrapper adds something, such as named queries (`GetOverdueOrdersAsync`).

All three work. What doesn't work is mixing them without deciding.

---

# Stage 4: ASP.NET MVC (2009–2013)

By 2007 Ruby on Rails had shown a cleaner way to build web apps. ASP.NET MVC 1.0 arrived in March 2009: **stop hiding HTTP**, separate concerns, make it testable. It was also developed in the open, unusual for Microsoft at the time.

### Feature 4.1: Model, View, Controller

- 🎯 **Solves:** Web Forms' untestable pages, ViewState, and loss of control over HTML.
- ⚙️ **How it works:**

```
GET /products/details/5
      │
   Routing ──► ProductsController.Details(5)     ← plain C# class and method
                     │ asks the Model for data
                     ▼
                View(product) ──► Details.cshtml ──► HTML (yours, exactly as written)
```

```csharp
public class ProductsController : Controller
{
    private readonly IProductRepository _products;
    public ProductsController(IProductRepository products) { _products = products; }

    public ActionResult Details(int id)
    {
        var product = _products.Find(id);
        if (product == null) return HttpNotFound();
        return View(product);
    }
}
```

The action returns an **`ActionResult`**, an object *describing* the response. A test can call `Details(5)` and check the result with no web server.

- ⚠️ **Left behind:** no ready-made components, so grids and forms were back to hand work (or JavaScript). And controllers tend to grow into thousands of lines.

### Feature 4.2: Routing

- 🎯 **Solves:** URLs matched files on disk: `/ProductDetails.aspx?id=5`.
- ⚙️ **How it works:** a table of patterns, tried **in order**, maps URLs to controllers and actions.

```csharp
routes.MapRoute(
    name: "Default",
    url: "{controller}/{action}/{id}",
    defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional });
```

- ⚠️ **Left behind:** one central table far from the code, where a route added too high hides others. **Attribute routing** (`[Route("products/{id:int}")]`, MVC 5, 2013) put the URL next to the method.

### Feature 4.3: Model Binding and Validation

- 🎯 **Solves:** `int.Parse(Request.Form["qty"])` repeated for each field.
- ⚙️ **How it works:** the binder looks at the action's parameters, finds matching names in the route, query string and form, and converts them. **DataAnnotations** rules on the model run at the same time, and failures land in `ModelState`.

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public ActionResult Create(CreateOrderModel input)
{
    if (!ModelState.IsValid) return View(input);     // redisplay the form with messages
    _orders.Add(input);
    return RedirectToAction("Index");                // Post/Redirect/Get: safe to refresh
}
```

- ⚠️ **Left behind:**
  - **Over-posting:** bind straight to your entity, and an attacker adds `IsAdmin=true` to the form. The fix is a separate input model.
  - Forgetting the `ModelState.IsValid` line is easy. `[ApiController]` (2018) later made it automatic.

### Feature 4.4: Filters

- 🎯 **Solves:** `[Authorize]`, logging and error handling for *some* actions, with access to action details that an HTTP module doesn't have.
- ⚙️ **How it works:** attributes that run **around** an action: authorization → action (before/after) → result (before/after), plus exception filters.
- ⚠️ **Left behind:** two overlapping systems (modules and filters), and soon a third set of filters with the same names in Web API.

### Feature 4.5: Razor (MVC 3, January 2011)

- 🎯 **Solves:** `<%= %>` noise, and XSS by default.
- ⚙️ **How it works:** `@` switches from HTML to C#, and the parser works out where code ends. The `.cshtml` file is compiled into a **class**, and output is **HTML-encoded automatically**.

```cshtml
@model IEnumerable<Product>
<ul>
@foreach (var p in Model)
{
    <li>@p.Name: @p.Price</li>
}
</ul>
```

- ⚠️ **Left behind:** HTML helpers like `@Html.TextBoxFor(m => m.Name, new { @class = "form-control" })` still didn't look like HTML. Tag helpers (7.7) solve that.

### Feature 4.6: NuGet (2010–2011)

- 🎯 **Solves:** downloading a ZIP, copying a DLL into `/lib`, and never updating it again.
- ⚙️ **How it works:** a public package feed plus a tool that downloads packages **and their dependencies** and adds the references.
- ⚠️ **Left behind:** `packages.config` listed every indirect dependency too. `PackageReference` (2017) lists only what you asked for.

NuGet also changed Microsoft: once features could ship as packages, they no longer had to wait for the next .NET Framework.

### Feature 4.7: `DependencyResolver` and DI Containers (MVC 3)

- 🎯 **Solves:** MVC created controllers with `new` and a parameterless constructor, so how do you inject `IProductRepository`?
- ⚙️ **How it works:** MVC asks a **resolver** you can replace. The community plugged in Autofac, Ninject, StructureMap, Unity or Castle Windsor.
- ⚠️ **Left behind:** DI was **optional** and different in every project. MVC, Web API and SignalR each had their **own** resolver. ASP.NET Core ends this by making DI built-in and universal.

### 🧭 Lesson for today: "Hard to Test" Is Design Feedback

**The principle.** MVC's real gift wasn't the folder layout. It was that an action **returns a decision** (`ActionResult`) instead of performing it. Separate **deciding** from **doing**, and the difficult part of your program becomes plain functions that you can test in milliseconds.

If a test needs a web server, a database and a fixed clock just to check a discount, the test isn't the problem. The code is telling you that a business rule is **tied to infrastructure**.

**The same mistake in modern code.** The fat code-behind became the fat controller, and today it's a 90-line lambda in `Program.cs`. New syntax, same problem.

```csharp
// ❌ the rule is buried between I/O
app.MapPost("/orders/{id:int}/cancel", async (int id, ShopDb db) =>
{
    var order = await db.Orders.FindAsync(id);
    if (order is null) return Results.NotFound();
    if (order.ShippedAt != null || DateTime.UtcNow - order.CreatedAt > TimeSpan.FromDays(14))
        return Results.Conflict("Too late to cancel");
    order.Cancelled = true;
    await db.SaveChangesAsync();
    return Results.NoContent();
});
```

```csharp
// ✅ the rule is a function: no database, no clock, no HTTP
public static bool CanCancel(Order order, DateTime now) =>
    order.ShippedAt is null && now - order.CreatedAt <= TimeSpan.FromDays(14);
```

The endpoint keeps the steps "load → decide → save → answer". The rule gets ten quick tests, including the edge at exactly 14 days.

**Don't overdo it.** The opposite failure is just as common: `IOrderService` → `OrderService` → `IOrderRepository` → `OrderRepository` → `DbContext`, where each layer only calls the next. A layer must **earn its place** by hiding a decision or making a rule testable. If deleting it changes nothing, delete it.

---

# Stage 5: Web API, OWIN and SignalR (2012–2014)

Phones and JavaScript apps (jQuery, AngularJS) wanted **data**, not HTML.

### Feature 5.1: ASP.NET Web API (August 2012)

- 🎯 **Solves:** SOAP and WCF were too heavy for JavaScript clients, and MVC's `Json()` was only a side feature.
- ⚙️ **How it works:** controllers return **objects**, and HTTP itself is the design: verbs, status codes, headers. **Content negotiation** reads the `Accept` header and picks a formatter (JSON or XML).

```csharp
[RoutePrefix("api/products")]
public class ProductsController : ApiController
{
    [HttpGet, Route("{id:int}")]
    public IHttpActionResult Get(int id)
    {
        var product = _products.Find(id);
        if (product == null) return NotFound();
        return Ok(product);
    }
}
```

- ⚠️ **Left behind:** Web API was a **separate framework** that looked like MVC. Two `Controller` base classes, two routers, two filter types, two `[HttpGet]` attributes in different namespaces. Import the wrong one, and nothing works.

### Feature 5.2: OWIN and Katana, Middleware Arrives (2013)

- 🎯 **Solves:** everything depended on `System.Web.dll` and IIS. That one huge assembly loaded on each request, shipped only with the framework, and couldn't run anywhere else.
- ⚙️ **How it works:** OWIN is a tiny **contract** between server and application, using only basic types:

```csharp
using AppFunc = System.Func<System.Collections.Generic.IDictionary<string, object>,
                            System.Threading.Tasks.Task>;
```

"A web app is a function that takes a dictionary describing the request and returns a Task." Components can then be **chained**. **Katana** was Microsoft's implementation:

```csharp
public class Startup
{
    public void Configuration(IAppBuilder app)
    {
        app.Use(async (context, next) =>
        {
            Trace.WriteLine("before " + context.Request.Path);
            await next();
            Trace.WriteLine("after " + context.Response.StatusCode);
        });

        var config = new HttpConfiguration();
        config.MapHttpAttributeRoutes();
        app.UseWebApi(config);
    }
}
```

Compare that with ASP.NET Core's `Program.cs`. It's nearly the same code. The idea came from Ruby's Rack and Python's WSGI, and Node's Express uses it too.

- ⚠️ **Left behind:** MVC 5 itself still needed `System.Web`, so most apps ran **both** pipelines at once. The only way forward was a rewrite.

### Feature 5.3: SignalR (1.0 in February 2013)

- 🎯 **Solves:** the server can't push to the browser (chat, dashboards, notifications). WebSockets were new and not available everywhere.
- ⚙️ **How it works:** SignalR negotiates the best **transport** (WebSockets → server-sent events → long polling) and offers **RPC in both directions**: clients call hub methods, the server calls client functions.

```csharp
public class ChatHub : Hub
{
    public void Send(string user, string text)
    {
        Clients.All.message(user, text);     // dynamic: calls message() in every browser
    }
}
```

- ⚠️ **Left behind:** the JavaScript client needed jQuery, and scaling to several servers needs a **backplane** so that all servers see all messages (still true today). It was rewritten for ASP.NET Core 2.1 (2018).

### 🧭 Lesson for today: Small Contracts Outlive Big Frameworks

**The principle.** `System.Web` was huge and is a dead end. OWIN was **one line** (a function from request to `Task`), and its idea runs in every ASP.NET Core app today. The smaller the contract between two parts, the easier each side can change. When you design an API, a message or an interface, ask: *what's the least that both sides must agree on?*

**The second principle.** HTTP is a contract too, and it's bigger than your app. Proxies, caches, monitoring and retry logic all read your **status codes and verbs**. Web API won because it used that shared language instead of hiding a private one inside it.

**The same mistake in modern code:**

```csharp
// ❌ private protocol: "success" is a field, HTTP always says 200
app.MapGet("/api/orders/{id:int}", async (int id, ShopDb db) =>
{
    var order = await db.Orders.FindAsync(id);
    return order is null
        ? Results.Ok(new { success = false, error = "not found" })
        : Results.Ok(new { success = true, data = order });
});
```

> **Senior reviewer:** "Our error dashboard will show 0% errors on the day everything is broken. A CDN may cache the failure. And each client must learn our private rule. Return `404`, and use `ProblemDetails` for the explanation."

**A third thought, about duplication.** MVC and Web API were two nearly equal copies of one idea, and it took a rewrite to merge them. In your own code, two copies are often fine while you learn whether they're really the same thing. But put a date on it. Copies that drift apart cost more every year.

---

# Stage 6: The Async Story (2002–present)

This stage runs in parallel with the others and explains one line you write every day: `await`.

**The problem:** a server thread that waits for a database is doing nothing, yet it costs about 1 MB of stack by default and a place in the thread pool. With 500 slow requests you need 500 threads, and new requests queue up.

### Feature 6.1: APM, `Begin...` / `End...` (.NET 1.0)

- 🎯 **Solves:** don't block a thread during I/O.
- ⚙️ **How it works:** `BeginRead` starts the work and returns at once. When the operating system reports completion, a pool thread runs your callback, which calls `EndRead` to get the result or the exception.

```csharp
stream.BeginRead(buffer, 0, buffer.Length, ar =>
{
    int read = stream.EndRead(ar);
    // want to read again? nest another BeginRead here...
}, null);
```

- ⚠️ **Left behind:** **callback hell**, the same one JavaScript had. A loop with async reads and error handling was an expert's job.

### Feature 6.2: EAP, `...Async` + `...Completed` Events (.NET 2.0)

- 🎯 **Solves:** APM was too hard for UI developers.
- ⚙️ **How it works:** `client.DownloadStringAsync(uri)` raises `DownloadStringCompleted`, on the UI thread.
- ⚠️ **Left behind:** easy for one call, no better for three in sequence.

### Feature 6.3: `Task` and the TPL (.NET 4.0, 2010)

- 🎯 **Solves:** no standard object that means "a result that will exist later".
- ⚙️ **How it works:** `Task<T>` holds a status, a result or exception, and a list of **continuations**. (JavaScript's Promise is the same idea.) Tasks can be combined:

```csharp
Task<int> a = LoadAsync(1), b = LoadAsync(2);    // both already running
int[] results = await Task.WhenAll(a, b);        // wait for both without blocking a thread
```

- ⚠️ **Left behind:** before `await` existed, you chained `.ContinueWith(...)`: still callbacks, just flatter.

### Feature 6.4: `async` / `await` (C# 5 / .NET 4.5, August 2012)

- 🎯 **Solves:** async code should **read** like normal code, with ordinary loops and `try/catch`.
- ⚙️ **How it works:** the compiler rewrites the method into a **state machine** (the `yield` trick from 3.2). At each `await`:

```
Is the task already complete?
   yes → carry on, no waiting
   no  → save local variables, register "resume at step 2" on the task,
         RETURN the thread to the pool
         ...later the I/O completes → a pool thread resumes at step 2
```

There is no thread sitting and waiting. That's why a few threads can serve thousands of requests. C# popularized this design, and Python, JavaScript, Rust and others have adopted `async`/`await` since.

- ⚠️ **Left behind:**
  - **It spreads:** async methods need async callers, all the way up.
  - **Deadlocks:** in classic ASP.NET and UI apps, the continuation wanted to return to the original context. `.Result` blocked that context, so both waited forever. ASP.NET Core has **no** synchronization context, so that particular deadlock is gone, but blocking still wastes threads.
  - `async void` exceptions can't be awaited or caught by the caller, and can crash the process.

### Feature 6.5: `ValueTask`, Async Streams (2017–2019)

- 🎯 **Solves:** allocating a `Task` object even when the result is already there (a cache hit); and returning **many** values over time.
- ⚙️ **How it works:** `ValueTask<T>` is a struct that holds either a result or a task. `IAsyncEnumerable<T>` (C# 8, .NET Core 3.0) combines `yield return` and `await`, so rows can stream from the database to the client without a big list in memory.

```csharp
async IAsyncEnumerable<int> CountAsync()
{
    for (var i = 0; i < 3; i++) { await Task.Yield(); yield return i; }
}
```

- ⚠️ **Left behind:** new rules to remember, such as "await a `ValueTask` only once".

### Feature 6.6: Runtime Async 🆕 (.NET 11, 2026)

- 🎯 **Solves:** compiler-generated state machines add size, allocations, and noise in live stack traces.
- ⚙️ **How it works:** the compiler emits a simpler method body and the **runtime** suspends and resumes it. Your C# doesn't change. The .NET 11 libraries are already compiled this way; for your own code it's **opt-in**:

```xml
<PropertyGroup>
  <Features>runtime-async=on</Features>
</PropertyGroup>
```

A small program where `Main` awaits `OuterAsync`, which awaits `InnerAsync`, which prints `new StackTrace()`, gives this on .NET 11:

```
Default (10 frames)                              runtime-async=on (4 frames)
  InnerAsync                                       InnerAsync
  AsyncMethodBuilderCore.Start[TStateMachine]      OuterAsync
  InnerAsync                                       <Main>$
  OuterAsync                                       <Main>
  AsyncMethodBuilderCore.Start[TStateMachine]
  OuterAsync ... and 4 more
```

- ⚠️ **Left behind:** it's new. Microsoft's own docs still call it a preview feature in one place, so measure before you turn it on in production.

### 🧭 Lesson for today: Don't Hold a Scarce Resource While You Wait

**The principle.** `async` doesn't make anything **faster**. One database call takes just as long. It gives the thread back during the wait, so that the server can do **more at the same time**. Apply this to everything scarce: threads, database connections, locks, memory. *Get it late, give it back early, and never hold it while waiting for something slow.*

**The classic production mystery.** Memorize this pattern, because you'll meet it:

| Step | What you see |
|---|---|
| Symptom | Response times climb from 50 ms to 30 s under load, but **CPU is low**. Restart helps for ten minutes |
| Confirm | `dotnet-counters monitor -p <pid>`: thread pool **queue length** grows, and thread count rises slowly and steadily |
| Find where | `dotnet-stack report -p <pid>`: many threads with the same stack, waiting in `.Result`, `.Wait()` or `GetAwaiter().GetResult()` |
| Cause | **Thread pool starvation:** all threads are blocked, waiting for work that needs a free thread to finish |
| Fix | `await` all the way up. More threads or more servers only hide it for a while |
| Prevent | An analyzer that reports blocking calls, and load tests before release |

**Code review eye:**

```csharp
var orders = await Task.Run(() => db.Orders.ToList());                    // ❌ still blocks a thread, just another one
await Task.WhenAll(db.Orders.ToListAsync(), db.Orders.CountAsync());      // ❌ throws: one DbContext, two operations
```

The first line is "async" only in looks: use `ToListAsync()`. The second fails with *"A second operation was started on this context instance before a previous operation completed"*. Running things side by side needs **independent resources**: one context per operation (`IDbContextFactory`), or simply two awaits, one after the other. First ask whether those few milliseconds matter.

**Also worth knowing:** with 1,000 tasks in one `WhenAll`, you don't have concurrency, you have an attack on your own database. Limit it (`Parallel.ForEachAsync` with `MaxDegreeOfParallelism`). The details are in [04](./04-csharp-modern-syntax.md).

---

# Stage 7: .NET Core and ASP.NET Core (2016–2018)

By 2014 the pressure was high: cloud servers run Linux, containers were taking off, and `System.Web` couldn't be changed without breaking someone. In November 2014 Microsoft announced **.NET Core**: open source, cross-platform, and rewritten. Version 1.0 shipped in June 2016. (Usage: [06-aspnetcore-guide.md](./06-aspnetcore-guide.md).)

### Feature 7.1: A Cross-Platform, Side-by-Side Runtime

- 🎯 **Solves:** Windows only, one machine-wide framework, updates that risk every app on the server.
- ⚙️ **How it works:** the runtime is just a **folder**. Many versions can sit next to each other, and `runtimeconfig.json` says which one your app needs. You can also ship the runtime inside your app:

| Publish mode | What you ship | Needs .NET on the machine? |
|---|---|---|
| Framework-dependent | Your DLLs only (small) | Yes |
| Self-contained | Your DLLs + the runtime | No |
| Native AOT (Stage 11) | One native executable | No |

- ⚠️ **Left behind:** 1.0 lacked many familiar APIs, so libraries couldn't move. **.NET Standard**, a shared API contract, was the bridge. Its version 2.0 (2017) brought back a very large set of APIs. Some things never came over: Web Forms, WCF server (a community project, CoreWCF, fills that gap), AppDomains.

### Feature 7.2: The `dotnet` CLI and the Small `.csproj`

- 🎯 **Solves:** project files listed every single source file, needed Visual Studio, and caused constant merge conflicts.
- ⚙️ **How it works:** the **SDK-style** project has good defaults (all `.cs` files are included automatically), and one CLI does everything on every OS: `dotnet new`, `build`, `run`, `test`, `publish`.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

(Early previews used a JSON file, `project.json`. It was dropped before the tools were final in 2017. If you find one, you've met an archaeological site.)

### Feature 7.3: Kestrel

- 🎯 **Solves:** no IIS on Linux, and slow request handling.
- ⚙️ **How it works:** Kestrel is a web server **inside your process**. Your app is a console program that listens on a port. IIS or Nginx in front of it is optional, used as a reverse proxy.

```
Before:  IIS ──loads──► your DLL              (the server owns you)
After:   your process ──contains──► Kestrel   (you own the server)
```

- ⚠️ **Left behind:** Kestrel is a server, not a full edge product. Certificates, load balancing and public exposure usually stay with a proxy or cloud gateway. Behind a proxy, you need forwarded headers to see the real client IP and scheme.

### Feature 7.4: The Middleware Pipeline

- 🎯 **Solves:** modules + handlers + OWIN + filters: too many ways to do one thing.
- ⚙️ **How it works:** the OWIN idea with a typed `HttpContext`. Each middleware gets the context and the `next` delegate, and can act before, after, or **instead of** the rest. Order in the file **is** the order of execution.

```csharp
app.Use(async (context, next) =>
{
    var start = TimeProvider.System.GetTimestamp();
    await next(context);                                   // everything registered below runs here
    var elapsed = TimeProvider.System.GetElapsedTime(start);
    app.Logger.LogInformation("{Path} took {Ms} ms", context.Request.Path, elapsed.TotalMilliseconds);
});
```

Compare it with `TimingModule` in 1.5: no events, no static `HttpContext.Current`, no registration in XML. (You can see how to build this yourself in [02-mini-framework.cs](./02-mini-framework.cs).)

- ⚠️ **Left behind:** wrong order gives silent bugs, such as authorization before authentication.

### Feature 7.5: Built-In Dependency Injection

- 🎯 **Solves:** a different container in each app and a different resolver in each framework.
- ⚙️ **How it works:** the framework **itself** is built from injected services. You register with a **lifetime**, and constructors ask for what they need.

```csharp
builder.Services.AddScoped<IClock, SystemClock>();       // one per request
builder.Services.AddSingleton<PriceService>();           // one per app
```

- ⚠️ **Left behind:** **captive dependencies**: a singleton that holds a scoped service (such as a `DbContext`) keeps it alive far too long. In Development the container checks for this and throws.

### Feature 7.6: Configuration, Options and Logging

- 🎯 **Solves:** `web.config` was one XML file with string-only settings, transformed at build time for each environment. Logging meant choosing between log4net, NLog and others, and libraries couldn't log to *your* choice.
- ⚙️ **How it works:**
  - **Configuration** is layered, and later sources win: `appsettings.json` → `appsettings.Production.json` → user secrets (Development only) → environment variables → command line.
  - **Options** bind a section to a class.
  - **`ILogger<T>`** is a shared abstraction with **structured** messages: `{Recipient}` is kept as a searchable field, not just pasted into text.

```csharp
builder.Services.AddOptions<SmtpOptions>().BindConfiguration("Smtp").ValidateDataAnnotations().ValidateOnStart();

public class Mailer(IOptions<SmtpOptions> options, ILogger<Mailer> logger)
{
    public void Send(string to) =>
        logger.LogInformation("Sending to {Recipient} via {Host}", to, options.Value.Host);
}
```

- ⚠️ **Left behind:** three flavors to choose from (`IOptions`, `IOptionsSnapshot`, `IOptionsMonitor`), and a typo in a key silently gives a default value unless you validate as above.

### Feature 7.7: One MVC, and Tag Helpers

- 🎯 **Solves:** MVC and Web API as two look-alike frameworks; HTML helpers that don't look like HTML.
- ⚙️ **How it works:** one `ControllerBase`, one router, one filter system, for HTML and JSON alike. **Tag helpers** are C# classes that run on matching HTML tags while rendering.

```csharp
[ApiController]
[Route("api/[controller]")]
public class ProductsController(IClock clock) : ControllerBase   // was Controller (MVC) or ApiController (Web API)
{
    [HttpGet("{id:int}")]
    public ActionResult<string> Get(int id) => id <= 0 ? NotFound() : Ok($"Product {id} at {clock.Now:O}");
}
```

```cshtml
<!-- before: HTML helper -->
@Html.TextBoxFor(m => m.Input.Customer, new { @class = "form-control" })
<!-- after: tag helper, still looks like HTML -->
<input asp-for="Input.Customer" class="form-control" />
```

From that one attribute you get `id`, `name`, `type`, `value` and the validation attributes.

### Feature 7.8: EF Core

- 🎯 **Solves:** EF 6 was tied to .NET Framework, heavy, and hard to extend.
- ⚙️ **How it works:** a rewrite with the same shape (`DbContext`, `DbSet`, migrations), but lighter, with pluggable providers for SQL Server, PostgreSQL, SQLite, Cosmos DB and others. It fits DI: `AddDbContext` registers a scoped context.
- ⚠️ **Left behind:** version 1.0 was behind EF 6 in features. Versions 1 and 2 also evaluated what they couldn't translate **in memory, silently**, sometimes loading a full table. Version 3.0 (2019) changed that to an exception. Later milestones:

| Version | Notable arrival |
|---|---|
| 5 (2020) | Many-to-many without a join class, filtered `Include`, split queries |
| 7 (2022) | JSON columns, `ExecuteUpdate` / `ExecuteDelete` (bulk, no loading) |
| 8 (2023) | Complex types, lists of primitives in queries |
| 10 🆕 (2025) | Named query filters, `LeftJoin` / `RightJoin`, vector search on SQL Server |

### Feature 7.9: `IHttpClientFactory` (2.1, 2018)

- 🎯 **Solves:** a trap with two sides. Create an `HttpClient` per request and you **run out of sockets**; keep one forever and it **never notices DNS changes**.
- ⚙️ **How it works:** the factory gives you cheap `HttpClient` objects over a **pool of handlers** that are recycled (every 2 minutes by default). Handlers can be chained like middleware for outgoing calls, which is where resilience plugs in (12.4).

### 🧭 Lesson for today: Make Order and Dependencies Visible, and Be Careful with Rewrites

**Principle one: explicit beats implicit.** Compare the two worlds. Before: modules in XML, events in a fixed order, static context. After: you read `Program.cs` from top to bottom and see what happens, and you read a constructor to see what a class needs. When a constructor asks for nine services, that isn't DI's fault. DI has made visible that the class does too much.

**The new trap is lifetime**, because the container hides *when* objects die:

```csharp
builder.Services.AddDbContext<ShopDb>(o => o.UseSqlite("Data Source=shop.db"));   // scoped
builder.Services.AddSingleton<PriceCache>();                                      // ❌ its constructor takes ShopDb
```

In the Development environment, the app refuses to start: *"Cannot consume scoped service 'ShopDb' from singleton 'PriceCache'"*. In Production that check is **off** by default, and you'd get strange concurrency errors instead. Lesson inside the lesson: **a safety check is worth most when it fails early and loudly.** (Fixes are in [06](./06-aspnetcore-guide.md#the-captive-dependency).)

**Principle two: what a rewrite really costs.** .NET Core is one of the few big rewrites that succeeded. Look at the price: years of missing features, `project.json` thrown away, EF Core weaker than EF 6 for several versions, and .NET Framework still supported today. That was Microsoft, with full-time teams and a real technical wall (`System.Web`, Windows only).

Before you say "let's rewrite it", answer honestly:

1. What exactly is impossible today, as opposed to merely ugly?
2. Who knows all the behavior of the old system, including the odd parts customers rely on?
3. What will users get during the 18 months when both exist?
4. Can we replace **one slice** first? (Usually yes. See [Working with Legacy .NET Code](#working-with-legacy-net-code).)

---

# Stage 8: Hosts, Pages and Services (2017–2019)

The new foundation was good. Now it grew beyond "controllers returning JSON".

### Feature 8.1: Razor Pages (2.0, 2017)

- 🎯 **Solves:** MVC spreads one simple form over a controller, a view and a view model in three folders.
- ⚙️ **How it works:** one `.cshtml` file plus its **PageModel**. The file path is the URL, and `OnGet` / `OnPost` are the handlers.

```csharp
public class CreateModel(ShopDb db) : PageModel
{
    [BindProperty] public Order Input { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        db.Orders.Add(Input);
        await db.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}
```

The convenience of Web Forms' "page + code-behind", with real HTTP and no ViewState. (The sample binds the entity directly to stay short; in real code, bind an input model. See over-posting in 4.3.)

- ⚠️ **Left behind:** still a full page load per action. For rich interaction you add JavaScript, or Blazor.

### Feature 8.2: The Generic Host and Worker Services (2.1, 2018; worker template 3.0, 2019)

- 🎯 **Solves:** DI, configuration and logging were wonderful, but only in web apps. Background jobs were separate Windows Services with their own plumbing.
- ⚙️ **How it works:** the **host** owns the app's lifetime: it starts services, listens for the shutdown signal, and stops them gracefully. The web server is just **one more hosted service**. Your own jobs inherit from `BackgroundService`:

```csharp
public class CleanupWorker(IServiceScopeFactory scopes, ILogger<CleanupWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            using var scope = scopes.CreateScope();          // the worker is a singleton, DbContext is scoped
            var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
            var deleted = await db.Orders.Where(o => o.Total == 0).ExecuteDeleteAsync(stoppingToken);
            logger.LogInformation("Removed {Count} empty orders", deleted);
        }
    }
}
```

- ⚠️ **Left behind:** work lives in memory. If the process dies, the job is lost, and with three servers the job runs three times. Hangfire, Quartz.NET or a message queue solve that.

### Feature 8.3: Endpoint Routing (2.2–3.0, 2018–2019)

- 🎯 **Solves:** routing lived *inside* MVC, so earlier middleware (CORS, authorization) couldn't know which action would run.
- ⚙️ **How it works:** routing is split into **choosing** the endpoint and **running** it. Middleware in between can read the endpoint's metadata.

```
UseRouting ──► chooses endpoint + metadata ([Authorize], CORS policy...)
     │
UseAuthentication, UseAuthorization   ← can now read that metadata
     │
endpoint runs: controller / Razor Page / hub / gRPC / minimal API
```

Everything became an **endpoint**, which is why `MapControllers`, `MapHub` and `MapGrpcService` can live side by side. Minimal APIs were only possible because of this.

### Feature 8.4: gRPC (3.0, 2019)

- 🎯 **Solves:** JSON between internal services is large, slow to parse, and has no enforced contract.
- ⚙️ **How it works:** you write a `.proto` contract, and the build generates C# classes for client and server. Messages are compact binary (**Protobuf**) over **HTTP/2**, with streaming in both directions.

```protobuf
service Orders {
  rpc GetOrder (OrderRequest) returns (OrderReply);
}
message OrderRequest { int32 id = 1; }
message OrderReply   { int32 id = 1; string customer = 2; }
```

```csharp
public class OrdersService(ShopDb db) : Orders.OrdersBase
{
    public override async Task<OrderReply> GetOrder(OrderRequest request, ServerCallContext context)
    {
        var order = await db.Orders.FindAsync(request.Id)
            ?? throw new RpcException(new Status(StatusCode.NotFound, "No such order"));
        return new OrderReply { Id = order.Id, Customer = order.Customer };
    }
}
```

The WCF idea (contract first, generated client) without the XML.

- ⚠️ **Left behind:** browsers can't call it directly (gRPC-Web or JSON transcoding helps), and you can't read the messages with plain `curl`.

### Feature 8.5: `System.Text.Json` (3.0, 2019)

- 🎯 **Solves:** the framework depended on Newtonsoft.Json, so your version and the framework's version could clash. It also worked on UTF-16 strings although the network speaks UTF-8.
- ⚙️ **How it works:** reads and writes UTF-8 bytes directly with few allocations.
- ⚠️ **Left behind:** stricter and, at first, missing features. Many teams stayed with Newtonsoft for years. It has caught up steadily since, including polymorphism (.NET 7) and unions 🆕 (.NET 11).

> **A cut-off point:** ASP.NET Core 3.0 dropped support for running on .NET Framework. From here on, the two worlds are separate. .NET Framework 4.8 (2019), later 4.8.1 (2022), is the end of that line: supported and patched with Windows, but with no new features planned.

### 🧭 Lesson for today: Work Outside a Request Needs an Owner

**The principle.** A request has natural protection: a scope, a timeout, a user who sees the error and tries again. When you move work to the background, you lose **all** of it. For any background job, you should be able to answer four questions: *Who starts it? Who notices when it fails? What happens if the process dies in the middle? What happens if it runs twice?*

**The same mistake in modern code:**

```csharp
app.MapPost("/orders/{id:int}/confirm", (int id, ShopDb db) =>
{
    _ = Task.Run(async () =>                          // ❌ "fire and forget"
    {
        var order = await db.Orders.FindAsync(id);    // the request ended, so db may already be disposed
        await SendEmailAsync(order!);                 // if this throws, nobody will ever know
    });
    return Results.Accepted();
});
```

> **Senior reviewer:** "On my machine it works, because it's fast. Under load we get `ObjectDisposedException`, and nobody sees it. If we deploy at that moment, the email is gone. We just told the customer 'accepted'."

**Better, step by step.** Choose the level that the business needs, not the most impressive one:

| Level | How | If the process dies |
|---|---|---|
| 1. Just await it | Send it in the request | The user sees an error and can retry |
| 2. In-memory queue | `Channel<T>` + `BackgroundService` | Waiting jobs are **lost** |
| 3. Database table as queue (**outbox**) | Save the order and the "email to send" row in **one transaction**; a worker sends it | It continues after restart, maybe twice |
| 4. Message broker | Outbox + RabbitMQ, Azure Service Bus... | Same, across services |

Notice "maybe twice". From level 3 on you get **at least once**, so the job must be **idempotent**: running it twice must do no harm. That idea will outlive every library on this page.

One detail for level 2: since .NET 6, an unhandled exception in a `BackgroundService` **stops the whole app** by default (🆕 and since .NET 11 the process also exits with a failure code). So catch errors **per job**, log them, and carry on:

```csharp
protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    await foreach (var job in jobs.ReadAllAsync(stoppingToken))
    {
        try
        {
            using var scope = scopes.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ShopDb>();
            var order = await db.Orders.FindAsync([job.OrderId], stoppingToken);
            // send the email...
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Email for order {OrderId} failed", job.OrderId);   // one bad job must not stop the worker
        }
    }
}
```

---

# Stage 9: Blazor (2019–present)

**The question:** if C# runs on the server, why must the UI be written in a second language? Blazor began as an experiment in 2017, made possible by **WebAssembly**, a binary format browsers can run at near-native speed.

### Feature 9.1: Razor Components

- 🎯 **Solves:** teams that know C# need React-style interactivity.
- ⚙️ **How it works:** a `.razor` file is a component: markup, parameters, state and events. After an event, Blazor renders the component into a **render tree**, **diffs** it with the previous one, and sends only the changes. It's the virtual DOM idea from React.

```razor
@page "/counter"
@rendermode InteractiveServer

<p>Count: @count</p>
<button @onclick="Increment">+1</button>

@code {
    private int count;
    private void Increment() => count++;
}
```

- ⚠️ **Left behind:** *where* does this C# run? There are two answers, with opposite trade-offs.

### Feature 9.2: Blazor Server (3.0, September 2019)

- ⚙️ **How it works:** components live **on the server**. The browser keeps a SignalR connection (a **circuit**) open; clicks go up, DOM changes come down.

```
Browser  ── click ──────────►  Server: run Increment(), re-render, diff
Browser  ◄── "set text to 1" ─  Server
```

- 🎯 **Solves:** tiny download, direct database access, full .NET.
- ⚠️ **Left behind:** each click needs the network, each open tab uses server memory, and a lost connection freezes the UI.

### Feature 9.3: Blazor WebAssembly (May 2020)

- ⚙️ **How it works:** the browser downloads a .NET **runtime compiled to WebAssembly** plus your DLLs, and runs everything locally. It can work offline and be hosted as static files.
- 🎯 **Solves:** the connection dependency and the server memory.
- ⚠️ **Left behind:** a multi-megabyte first download and slow start. And the code is on the client, so it needs an API for data and can hold no secrets.

### Feature 9.4: One Model with Render Modes (.NET 8, 2023)

- 🎯 **Solves:** you had to pick Server *or* WebAssembly for the entire app, on day one.
- ⚙️ **How it works:** pages are **static server-rendered HTML by default**, and you choose interactivity **per component**:

| Render mode | Runs where | Good for |
|---|---|---|
| (none) static SSR | Server, once per request | Content, forms, SEO |
| `InteractiveServer` | Server over a circuit | Internal tools, quick start |
| `InteractiveWebAssembly` | Browser | Offline, many users |
| `InteractiveAuto` | Server first, WebAssembly on later visits | Fast first load, then local |

**Streaming rendering** sends the page at once and fills in slow parts as the data arrives. These are the same ideas as islands and streaming SSR in JavaScript frameworks.

- ⚠️ **Left behind:** with **prerendering**, a component initializes **twice** (once for HTML, once when interactive), so data loads twice and the UI can flicker. .NET 10 🆕 adds `[PersistentState]` to carry the data over.

### 🧭 Lesson for today: Always Know Which Machine You're On

**The principle.** Every web app is **two programs** with a slow, unreliable and untrusted wire between them. A framework can hide the wire in the *syntax*, but never in the *physics*. For each piece of code, ask:

1. **Where does it run?** Browser or server?
2. **Who can change it?** Everything in the browser belongs to the user.
3. **What crosses the wire, how often, and what if it doesn't arrive?**

**The same mistake in modern code:**

```razor
<AuthorizeView Roles="Admin">
    <button @onclick="DeleteAll">Delete all orders</button>
</AuthorizeView>
```

Is this secure? The button is hidden, so it *looks* secure. In WebAssembly the `DeleteAll` code, and the API address it calls, sit on the user's machine. They don't need your button. **Hiding is user experience; checking on the server is security.** The API endpoint needs its own `RequireAuthorization(...)`. React and mobile apps have exactly the same rule.

**How to choose, honestly:**

| Situation | Reasonable choice |
|---|---|
| Mostly content and forms | Static SSR, Razor Pages |
| Internal tool, C# team, good network | Blazor Server mode |
| Offline use, or many idle users | WebAssembly, or a JavaScript framework |
| Public product, large frontend team | A JavaScript framework has a larger market of people and components |

The last row isn't about technology. **Hiring, existing skills and available components** are real engineering reasons.

---

# Stage 10: One .NET and Minimal APIs (2020–present)

### Feature 10.1: One .NET, One Release Every November

- 🎯 **Solves:** three runtimes (.NET Framework, .NET Core, Mono/Xamarin), and .NET Standard as the translator between them.
- ⚙️ **How it works:** **.NET 5** (November 2020) dropped the word "Core" and skipped the number 4 to avoid confusion with .NET Framework 4.x. One SDK and one base library now serve web, cloud, desktop, mobile and WebAssembly. Releases are predictable: **even numbers are LTS** (3 years), **odd numbers are STS** (2 years).

| Version | Released | Type | End of support |
|---|---|---|---|
| .NET 8 | Nov 2023 | LTS | 10 Nov 2026 (ended) |
| .NET 9 | Nov 2024 | STS | 10 Nov 2026 (ended) |
| .NET 10 🆕 | 11 Nov 2025 | LTS | 14 Nov 2028 |
| .NET 11 🆕 | 10 Nov 2026 | STS | 14 Nov 2028 |

- ⚠️ **Left behind:** you must upgrade regularly. The good news is that an upgrade is usually small, compared with the years that .NET Framework apps waited.

### Feature 10.2: Minimal Hosting and Minimal APIs (.NET 6, 2021)

- 🎯 **Solves:** "Hello World" needed `Program.cs`, `Startup.cs`, a controller class, attributes and a namespace. Node and Python needed five lines.
- ⚙️ **How it works:** `WebApplication` merges the host builder, `Startup` and the pipeline into one object. An endpoint is a **lambda**, and the framework inspects its parameters to decide where each comes from:

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/hello/{name}", (string name) => $"Hello, {name}");

app.Run();
```

```
(int id, CreateOrder input, ShopDb db, CancellationToken ct)
   │            │                │             └─ special type: request aborted
   │            │                └─ registered in DI → injected
   │            └─ complex type → JSON body
   └─ name matches the route → route value (otherwise the query string)
```

- ⚠️ **Left behind:** in .NET 6 there was no grouping, no filters and no validation, and 80 endpoints in `Program.cs` isn't architecture.

### Feature 10.3: Growing Up: Groups, Filters, Typed Results (.NET 7, 2022)

- 🎯 **Solves:** repeated prefixes and policies; return types that neither tests nor OpenAPI could see.
- ⚙️ **How it works:** `MapGroup` shares a prefix and settings. `TypedResults` with `Results<...>` puts every possible response into the **method signature**, so the compiler checks it and the API documentation reads it.

```csharp
var orders = app.MapGroup("/orders").WithTags("Orders");

orders.MapGet("/{id:int}", async Task<Results<Ok<Order>, NotFound>> (int id, ShopDb db) =>
    await db.Orders.FindAsync(id) is { } order ? TypedResults.Ok(order) : TypedResults.NotFound());
```

The same release brought built-in **rate limiting** and **output caching** middleware.

### Feature 10.4: OpenAPI Built In (.NET 9, 2024)

- 🎯 **Solves:** API documentation relied on a community package (Swashbuckle, in the templates since .NET 5) that couldn't always keep up with new framework features.
- ⚙️ **How it works:** `Microsoft.AspNetCore.OpenApi` builds the document from endpoint **metadata**: routes, parameter types, `TypedResults`.

```csharp
builder.Services.AddOpenApi();
app.MapOpenApi();          // serves /openapi/v1.json
```

| .NET | Default OpenAPI version |
|---|---|
| 9 | 3.0 |
| 10 🆕 | 3.1 (full JSON Schema) |
| 11 🆕 | 3.2 |

- ⚠️ **Left behind:** it generates only the **document**. For a web page to click through, add a UI such as Scalar or Swagger UI.

### 🧭 Lesson for today: Less Ceremony Means More Responsibility

**The principle.** `Startup.cs` and controllers forced a structure on you. Minimal APIs removed it, so structure is now **your** decision. Frameworks move in this cycle: heavy conventions → freedom → everyone invents their own conventions. Freedom isn't the absence of structure; it's the freedom to choose one.

**Give the endpoints a home** before `Program.cs` reaches 300 lines:

```csharp
public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrders(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/orders").RequireAuthorization();
        group.MapGet("/{id:int}", GetOrder);
        group.MapPost("/{id:int}/cancel", CancelOrder);
        return app;
    }
```

`Program.cs` then says `app.MapOrders();` and reads like a table of contents. Notice `RequireAuthorization()` on the **group**: a new endpoint is protected unless someone opens it on purpose. *Make the safe way the default way.*

**The second lesson, from the yearly releases: if it hurts, do it more often.** Teams that upgrade every year or two spend days. Teams that wait eight years spend quarters, because problems pile up on top of each other. This is true for deployments, merges and dependency updates as well.

**A simple upgrade policy that works:** stay on LTS unless you need something from an STS release; update patches monthly; plan the move to the next LTS *before* the end-of-support date is close. If you're on .NET 8 or 9 today, that date has already passed (10 November 2026), so this is a current task, not a someday task.

---

# Stage 11: Performance, Source Generators and Native AOT (2018–present)

Two forces: servers want **throughput**, while containers and serverless want **fast startup and small size**. The common theme is to **do less work at run time**.

### Feature 11.1: `Span<T>` (.NET Core 2.1 / C# 7.2, 2018)

- 🎯 **Solves:** `Substring` and array copies create garbage for data that already exists in memory.
- ⚙️ **How it works:** a `Span<T>` is a **view**: a reference plus a length, over an array, a string or stack memory. Slicing just moves the reference.

```csharp
ReadOnlySpan<char> date = "2026-12-24";
int year = int.Parse(date[..4]);        // a view over the same memory, no substring allocated
```

The base library was rewritten around it, so your code became faster on upgrade without changes.

- ⚠️ **Left behind:** a span may point to the stack, so it's a `ref struct`: you can't store it in a class field or keep it across an `await`. `Memory<T>` covers those cases.

### Feature 11.2: Tiered Compilation and Dynamic PGO (default in 3.0 and .NET 8)

- 🎯 **Solves:** a JIT must choose: compile quickly (slow code) or optimize well (slow start).
- ⚙️ **How it works:** do both, in steps.

```
first call ─► Tier 0: quick, unoptimized, counts what happens
hot method ─► Tier 1: recompiled in the background, using those observations
              ("this IShape is a Circle 99% of the time → inline Circle.Area")
```

Using observations is **profile-guided optimization (PGO)**. It's an advantage a JIT has over ahead-of-time compilers: it knows how *your* app really behaves.

- ⚠️ **Left behind:** apps need warm-up, so the first requests after a deployment are slower.

### Feature 11.3: Source Generators (C# 9 / .NET 5, 2020)

- 🎯 **Solves:** frameworks rely on **reflection** at startup (JSON, DI, logging, routing). It's slow to start, uses memory, and hides from the compiler which code is used.
- ⚙️ **How it works:** a generator is a plug-in that runs **inside the compiler**, reads your code, and adds more C# files. The work moves from run time to build time.

```csharp
[JsonSerializable(typeof(Order))]
public partial class ShopJson : JsonSerializerContext { }

public static partial class Patterns
{
    [GeneratedRegex(@"^ORD-\d{4}$")]
    public static partial Regex OrderCode();
}

public static partial class Log
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Order {OrderId} placed by {Customer}")]
    public static partial void OrderPlaced(ILogger logger, int orderId, string customer);
}
```

You write the declaration (`partial`), and the compiler writes the body. In Visual Studio you can press F12 and read it. (More in [05](./05-csharp-type-system-and-oop-guide.md).)

- ⚠️ **Left behind:** writing a generator is hard, and generators can only **add** code, not change yours.

### Feature 11.4: Trimming and Native AOT (.NET 7 for console apps, .NET 8 for ASP.NET Core)

- 🎯 **Solves:** the startup cost that has been there since 1.1, and big container images.
- ⚙️ **How it works:** at publish time, all code is compiled to machine code. The **trimmer** removes everything it can prove unused, and you get one native executable with no JIT.

```xml
<PublishAot>true</PublishAot>
```

```csharp
var builder = WebApplication.CreateSlimBuilder(args);
builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.TypeInfoResolverChain.Insert(0, ShopJson.Default));   // no reflection: use generated code
```

| | JIT (normal) | Native AOT |
|---|---|---|
| Startup | Slower, needs warm-up | Very fast |
| Memory and size | Larger | Smaller |
| Peak speed | Often best (PGO) | Good, but no run-time PGO |
| Reflection, runtime code generation | Yes | Very limited |
| MVC, Blazor Server | Yes | Not supported; use minimal APIs or gRPC |

- ⚠️ **Left behind:** libraries that depend on reflection may break, so treat trim and AOT **warnings as errors**. You also build separately per operating system and CPU type. Choose it for a reason (serverless, command-line tools, many small containers), not by default.

### 🧭 Lesson for today: Measure, Then Move the Work

**The principle.** Performance work has an order: **measure → find the biggest part → change one thing → measure again**. Without the first step you'll optimize what's *interesting*, not what's *slow*.

**A calculation to do before you optimize.** An endpoint takes 200 ms: 180 ms in the database, 15 ms in the network, 5 ms in your C# code. You rewrite the C# with `Span<T>` and make it 10 times faster. The new total is **195.5 ms**. Add an index that halves the database time, and you're at **110 ms**. (This is Amdahl's law: the part you improve limits what you can win.)

So in a typical web app, look in this order:

1. How many calls leave the process? (N+1 queries, chatty services)
2. How much data do they return? (missing paging, `SELECT` of everything)
3. Can the answer be reused? (caching)
4. Only then: allocations, algorithms, `Span<T>`

`Span<T>` still matters, mostly in **libraries** and hot loops that run millions of times. You profit from it whenever you upgrade .NET.

**The broader idea: move work to an earlier and cheaper moment.** Request → startup → build. A cache, a database index, a source generator, a precomputed report table: all of these are the same trade. You pay **once, earlier**, and you accept some rigidity or staleness in return. Whenever you propose one, say what you're giving up.

**Tools:** BenchmarkDotNet for a single method (never a `Stopwatch` in a Debug build), `dotnet-trace` for where the time goes, and a load test tool for the whole system. Report the **95th or 99th percentile**, not the average, because averages hide the unhappy users.

---

# Stage 12: Cloud Native (2018–present)

One app became ten services, a cache, a queue and three databases. Each problem below exists because there's a **network** in the middle.

### Feature 12.1: Containers as a First-Class Target

- 🎯 **Solves:** "works on my machine", and large Windows images.
- ⚙️ **How it works:** Microsoft publishes Linux images, the runtime respects container memory and CPU limits, and since .NET 8 the images listen on port **8080** and include a **non-root** user. You don't even need a Dockerfile:

```bash
dotnet publish --os linux --arch x64 /t:PublishContainer
```

"Chiseled" images contain only what the app needs, without a shell or package manager, so there's less to attack.

- ⚠️ **Left behind:** no shell means you can't look around inside when something breaks. You need telemetry.

### Feature 12.2: Health Checks (2.2, 2018)

- 🎯 **Solves:** an orchestrator such as Kubernetes must know: restart this instance? send it traffic?
- ⚙️ **How it works:** `AddHealthChecks()` + `MapHealthChecks("/healthz")` run your registered checks and answer 200 or 503.
- ⚠️ **Left behind:** a common mistake is to put the database check into the **liveness** probe. The database blinks, and every instance restarts at once. Liveness = "is the process OK?"; readiness = "can it serve now?".

### Feature 12.3: OpenTelemetry

- 🎯 **Solves:** one click passes through six services. Which one was slow? And each monitoring vendor had its own SDK.
- ⚙️ **How it works:** an open standard for **traces**, **metrics** and **logs**. .NET uses its own built-in types (`Activity`, `Meter`, `ILogger`) as the API, and the SDK exports them. A trace ID travels between services in the `traceparent` HTTP header.

```csharp
builder.Services.AddOpenTelemetry()
    .WithTracing(t => t.AddAspNetCoreInstrumentation().AddHttpClientInstrumentation())
    .WithMetrics(m => m.AddAspNetCoreInstrumentation())
    .UseOtlpExporter();   // sends to whatever OTEL_EXPORTER_OTLP_ENDPOINT points at
```

```
trace 4bf9...  ├── GET /checkout            480 ms
               │   ├── POST /payments       390 ms   ← here it is
               │   │   └── SQL INSERT        12 ms
               │   └── GET /stock            40 ms
```

🆕 In .NET 11, ASP.NET Core adds the standard OpenTelemetry attributes to its request activity itself, without an instrumentation library.

- ⚠️ **Left behind:** data volume and cost. You need sampling.

### Feature 12.4: Resilience (Polly, then built in with .NET 8, 2023)

- 🎯 **Solves:** networks fail for a moment. Without a plan, one slow service uses up all callers.
- ⚙️ **How it works:** the community library **Polly** (since 2013) gave .NET retries and circuit breakers. Now Microsoft ships packages built on it, with sensible defaults in one line:

```csharp
builder.Services.AddHttpClient<CatalogClient>(c => c.BaseAddress = new Uri("https://catalog.example.com"))
    .AddStandardResilienceHandler();   // rate limit, total timeout, retry, circuit breaker, attempt timeout
```

- ⚠️ **Left behind:** a retried `POST` may charge the customer **twice**. Retry only what's safe to repeat, or use an idempotency key.

### Feature 12.5: `HybridCache` (GA March 2025)

- 🎯 **Solves:** `IMemoryCache` is fast but per server; `IDistributedCache` is shared but slow, and works with raw bytes. And when a popular entry expires, 1,000 requests hit the database together (a **cache stampede**).
- ⚙️ **How it works:** two levels behind one method: local memory, then an optional distributed cache such as Redis, then your function. Concurrent requests for the same key on the same server **share one call**.

```csharp
public ValueTask<Product> GetAsync(int id, CancellationToken ct) =>
    cache.GetOrCreateAsync(
        $"product:{id}",
        async token => await LoadFromDbAsync(id, token),   // runs once, even with 1,000 concurrent misses
        tags: ["products"],
        cancellationToken: ct);

public ValueTask InvalidateAsync() => cache.RemoveByTagAsync("products");
```

- ⚠️ **Left behind:** invalidation clears this server and the shared cache, but **other servers' local memory** keeps its copy until it expires. Keep local expiration short.

### Feature 12.6: Aspire (8.0 in May 2024)

- 🎯 **Solves:** to start the system locally you ran a database, Redis and four projects, and copied connection strings around. New team members lost days.
- ⚙️ **How it works:** you describe the whole system **in C#**. Aspire starts it all, passes the connection details as environment variables, and shows logs, traces and metrics in a **dashboard**.

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");
var db = builder.AddPostgres("pg").AddDatabase("shopdb");

builder.AddDotnetProject("api", "../Shop.Api/Shop.Api.csproj")
    .WithReference(cache)
    .WithReference(db)
    .WaitFor(db);

builder.Build().Run();
```

- ⚠️ **Left behind:** it moves fast. Only the **latest** release is supported, and APIs change: `AddDotnetProject` is the style of Aspire 17 (November 2026), while most tutorials still show the older `AddProject<Projects.Shop_Api>("api")`. It's an orchestrator for development plus a deployment model, not a replacement for Kubernetes.

### 🧭 Lesson for today: Partial Failure Is Normal

**The principle.** Inside one process, a call either works or throws. Across a network there's a **third result: you don't know**. The request may have been lost, or it may have been processed and only the *answer* was lost. Most distributed bugs come from code that forgets the third case.

**What follows from it:**

- Every remote call needs a **timeout**. Waiting forever is also a decision, just a bad one.
- Every retry needs an **idempotent** operation. For payments, send an idempotency key.
- **Retries multiply.** Three layers with 3 attempts each means up to 3 × 3 × 3 = **27** calls to a service that's already struggling. Retry in **one** layer, with growing random delays, and stop with a circuit breaker.
- Ask in design reviews: *"What does the user see when this service is down?"* An empty "recommended products" box is fine. An unavailable checkout isn't.

**The question before all of this: do you need the network at all?** Microservices solve an **organizational** problem, namely many teams that must deploy independently. They pay for it with everything in this stage. One team with five services has bought all the costs without the benefit.

| | Modular monolith | Microservices |
|---|---|---|
| Call between modules | Method call | Network, timeout, retry, versioning |
| Transaction | One database transaction | Outbox, compensation |
| Debugging | One stack trace | Distributed tracing required |
| Deploy independently | No | **Yes, this is the point** |
| Good start for most teams | **Yes** | Rarely |

Clear module borders inside one app make a later split possible. A split with unclear borders gives you a *distributed* monolith, the worst of both.

---

# Stage 13: .NET 10 and 11 Today (2025–present)

🆕 Everything in this stage is recent. Notice that each item **finishes something** an earlier stage left open.

### Feature 13.1: Validation for Minimal APIs (.NET 10)

- 🎯 **Solves:** the gap from 10.2: controllers validated automatically, minimal APIs didn't.
- ⚙️ **How it works:** `AddValidation()` plus a **source generator** that finds your types at build time. Invalid input gives a 400 with details before your code runs.

```csharp
builder.Services.AddValidation();

public record CreateOrder([Required, StringLength(50)] string Customer, [Range(1, 10_000)] decimal Total);
```

Sending `{"customer":"","total":0}` returns:

```json
{"title":"One or more validation errors occurred.","status":400,
 "errors":{"Customer":["The Customer field is required."],
           "Total":["The field Total must be between 1 and 10000."]}}
```

.NET 11 adds **async** rules (`AsyncValidationAttribute`), for example "is this email already taken?".

### Feature 13.2: Server-Sent Events (.NET 10)

- 🎯 **Solves:** one-way live updates (progress, AI text output) without the machinery of SignalR.
- ⚙️ **How it works:** return an async stream (6.5) and the framework writes it over one long HTTP response. The browser reads it with the built-in `EventSource`.

```csharp
app.MapGet("/ticks", (CancellationToken ct) => TypedResults.ServerSentEvents(Ticks(ct), eventType: "tick"));
```

- ⚠️ **Left behind:** server → client only. For both directions, use SignalR.

### Feature 13.3: Passkeys in ASP.NET Core Identity (.NET 10)

- 🎯 **Solves:** passwords get stolen, reused and phished.
- ⚙️ **How it works:** the device keeps a private key and signs a challenge (**WebAuthn**). The server stores only the public key, so a leaked database contains nothing to log in with. The Blazor Web App template includes the pages.
- ⚠️ **Left behind:** you still need a recovery plan for lost devices.

### Feature 13.4: File-Based Apps (.NET 10)

- 🎯 **Solves:** a project file and folder for a 10-line script.
- ⚙️ **How it works:** `dotnet run hello.cs` creates a hidden project for you. Directives replace the `.csproj`:

```csharp
#:sdk Microsoft.NET.Sdk.Web

var app = WebApplication.Create(args);
app.MapGet("/", () => "Hello from one file");
app.Run();
```

`#:package` adds NuGet packages, and .NET 11 adds `#:include` for more files. When it grows up, `dotnet project convert hello.cs` makes a normal project. The edit-and-run speed of classic ASP, 30 years later, with types.

- ⚠️ **Left behind:** file-based apps assume Native AOT, which turns off reflection-based JSON. Returning an object from an endpoint then fails with a 500 until you add `#:property PublishAot=false` at the top (or use a JSON source generator).

### Feature 13.5: Union Types (C# 15 / .NET 11)

- 🎯 **Solves:** "the result is **one of** these types" had no direct expression: you used a base class, or `object`.
- ⚙️ **How it works:** `union` declares a closed list of cases, so a `switch` over it can be checked for completeness. ASP.NET Core and `System.Text.Json` understand unions too:

```csharp
public record Card(string Last4);
public record BankTransfer(string Iban);
public union Payment(Card, BankTransfer);

app.MapGet("/payment/{id:int}", Payment (int id) => id % 2 == 0 ? new Card("4242") : new BankTransfer("DE00"));
// GET /payment/2 → {"last4":"4242"}
// GET /payment/3 → {"iban":"DE00"}
```

- ⚠️ **Left behind:** unions work in JSON **bodies** only, not for route, query, header or form values. If two cases have the same JSON shape, reading needs extra help to tell them apart.

### Feature 13.6: Also New in .NET 11

| Feature | What it does | Which older problem |
|---|---|---|
| Runtime Async (6.6) | The runtime, not the compiler, handles `await` | State machine cost since 2012 |
| `[ShortCircuit]` | Endpoint skips the rest of the middleware | Health checks paying for auth and logging |
| Endpoint filters see binding failures | Filters run even if a parameter couldn't be bound | Inconsistent error responses |
| OpenAPI 3.2 by default | Newest API description standard | Describing streams and the new HTTP `QUERY` method |
| Blazor `CacheView` | Caches the output of part of a page | Repeated static SSR work |
| Zstandard compression | Smaller and faster than gzip in many cases | Bandwidth |

```csharp
app.MapGet("/health", [ShortCircuit] () => "Healthy");
```

### 🧭 Lesson for today: New Is a Property, Not a Benefit

**The principle.** Every item above answers an **old** question. If you don't have the question, you don't need the answer yet. Knowing that it *exists* is enough: when the pain comes, you'll recognize it.

**A way to adopt new features without drama**, from low to high risk:

| Ring | Examples | Why |
|---|---|---|
| Use at once | New syntax in new code, `dotnet run app.cs` for scripts | Easy to undo, local |
| Try in one small service | `AddValidation()`, SSE, `union` in internal types | Learn the edges cheaply |
| Wait and measure | Runtime Async, Native AOT for an existing app | Affects everything, hard to notice when subtly wrong |
| Needs a team decision | Anything in public contracts, such as unions in a public API's JSON | Other people depend on it, hard to take back |

The columns don't sort by *how new* something is, but by **how expensive it is to be wrong**. That sorting works for every technology.

A small example of why you test the edges: the file-based app note in 13.4. The one-line version works, returning a string works, and returning an *object* fails with a 500. Demos show the middle of a feature. Production lives at the edges.

---

# Stage 14: The Platform Absorbs the Best Ideas

While frameworks evolved, **.NET itself absorbed what the community invented**. If you see the left column in an old project, the middle column tells you what's available today.

| Community or older solution | Now built in (since) | Is the original still useful? |
|---|---|---|
| Autofac, Ninject, StructureMap | `Microsoft.Extensions.DependencyInjection` (2016) | Autofac, for advanced features such as interception |
| log4net, NLog, Serilog | `ILogger` abstraction (2016) | Yes. **Serilog** and NLog plug in as providers |
| Newtonsoft.Json | `System.Text.Json` (2019) | In old code, or for very flexible JSON |
| OWIN / Katana middleware | ASP.NET Core pipeline (2016) | No |
| Hand-written `while (true)` services | `BackgroundService` (2018) | Hangfire and Quartz.NET for persistent schedules |
| Topshelf (Windows Services) | Worker template + `AddWindowsService()` (2019) | No |
| AspNetCoreRateLimit | Rate limiting middleware (2022) | Rarely |
| `ISystemClock` and custom `IClock` interfaces | `TimeProvider` (2023) | No |
| Polly alone | `AddStandardResilienceHandler()` (2023), built **on** Polly | Yes, for your own pipelines |
| Swashbuckle | `Microsoft.AspNetCore.OpenApi` (2024) | For its UI |
| Hand-written cache-aside code | `HybridCache` (2025) | FusionCache, for more features |
| FluentValidation | `AddValidation()` 🆕 (2025) | Yes, for complex rules |
| `dotnet-script`, LINQPad for small scripts | `dotnet run app.cs` 🆕 (2025) | LINQPad for exploring |
| OneOf and similar union libraries | `union` 🆕 (C# 15, 2026) | For older target frameworks |

> The built-in version is often **simpler** than the community one, and that's on purpose: it covers most needs and offers an abstraction others can plug into. Start with the built-in version, and add the library when you can name what's missing.

### 🧭 Lesson for today: A Dependency Is a Relationship

**The principle.** When you add a package, you don't only get its features. You take on its bugs, its security problems, its upgrade rhythm and its **future decisions**. In recent years several well-known .NET libraries changed their license or business model: FluentAssertions, AutoMapper, MediatR and MassTransit all announced commercial licensing for newer versions in 2025. The authors have every right to be paid for their work. The lesson is for **us**: know what you depend on, and how hard it would be to leave.

**Before `dotnet add package`, ask:**

1. Could I write the part I need in an afternoon, and would I *want* to maintain it? (Mapping: maybe. Cryptography: **never**.)
2. How many files will mention it? A logging provider is configured in one place. A mediator library is in every handler.
3. Is it maintained? Look at recent releases, open security issues, the number of maintainers.
4. What's the license, also for the **next** major version?
5. What does it bring along? (`dotnet list package --include-transitive`, and `--vulnerable` for known problems)

**Should you wrap every library in your own interface?** No. Wrap where it's **likely to change and hard to test** (payment provider, email, storage). Don't wrap what's stable and everywhere (`ILogger`, LINQ, EF Core in most apps). A wrapper that copies the library's API one to one protects you from nothing.

---

# Working with Legacy .NET Code

Sooner or later you'll inherit a system that's older than your career. This chapter is about how to work in it **safely**, and how to move it forward **without a big bang**.

A useful definition comes from Michael Feathers: *legacy code is code without tests.* By that definition, some code is legacy on the day it's written. The techniques below aren't only for Web Forms.

**Start with the right attitude.** This code has probably earned money for 15 years. Each strange `if` was once somebody's bad day. The authors worked with the tools and deadlines of their time, just like you do now. "Who wrote this mess?" is a poor question. *"What did they know that I don't?"* is a very good one.

## L.1 The First Days: How to Read an Unknown Codebase

Don't start at file one. Follow **one real request** from the browser to the database and back, and take notes. Then do it for a second one.

| Look at | It tells you |
|---|---|
| `*.csproj`: `TargetFrameworkVersion` | Which .NET, and so which C# and which APIs |
| `web.config` | Connection strings, authentication mode, session mode, modules and handlers, binding redirects |
| `Global.asax.cs` | Startup: routes, filters, DI container, global error handling |
| `packages.config` | Which libraries, and how old |
| `App_Start/` | MVC and Web API configuration |
| `*.Master`, `_Layout.cshtml` | What's shared by all pages |
| Database: stored procedures, triggers, SQL Agent jobs | Business logic that isn't in the C# at all |
| IIS and the server: scheduled tasks, file shares, installed COM components | Dependencies nobody wrote down |
| Version control history of the most changed files | Where the business really lives, and where bugs come from |

**Which framework am I looking at?**

| You see | It is | Entry point for a request |
|---|---|---|
| `.asp` | Classic ASP | The file itself |
| `.aspx` + `.aspx.cs`, `runat="server"` | Web Forms | `Page_Load`, then the event handler |
| `.asmx`, `.svc` | SOAP: ASMX, WCF | Methods with `[WebMethod]` or `[OperationContract]` |
| `Controllers/` with `System.Web.Mvc` | MVC 1–5 | `RouteConfig` → action |
| `Controllers/` with `System.Web.Http` | Web API | `WebApiConfig` → action |
| `Startup.cs` with `IAppBuilder` | OWIN / Katana | `Configuration` |
| `Startup.cs` with `IApplicationBuilder` | ASP.NET Core 1–5 style | `Configure` |
| `WebApplication.CreateBuilder` | ASP.NET Core 6+ | `Program.cs` |

(`IAppBuilder` and `IApplicationBuilder`: one looks nearly like the other, and they're a whole migration apart.)

**Write down what you learn as you go**, even if it's one page: a list of the main flows, the surprises, and the questions. Your fresh eyes last about a month, and the next person will need these notes.

## L.2 When It Breaks: Typical Legacy Symptoms

| Symptom | Likely cause | How to check | Fix |
|---|---|---|---|
| "Validation of viewstate MAC failed" | Several servers with different `machineKey` values, or a very old page posted after a recycle | Compare `machineKey` on all servers | The same `machineKey` everywhere, kept secret like a password |
| Users lose their session at random | `InProc` session + application pool recycle, or no sticky sessions | IIS recycle events in the Windows event log; `sessionState` in `web.config` | State Server, SQL Server or Redis session; better, store less |
| "Could not load file or assembly ... version" | Two packages want different versions of one DLL | Read the message: *requested* versus *found* version | Binding redirect, or align the package versions |
| One request hangs forever, others work | `.Result` / `.Wait()` on an async method (the deadlock from 6.4) | Memory dump or debugger: thread waits in `Task.Wait` | `await` all the way; `ConfigureAwait(false)` in libraries |
| The same user's requests run one after another | Session state is **locked** per user during a request | Slow page + AJAX calls that wait for it | `EnableSessionState="ReadOnly"`, or `[SessionState(SessionStateBehavior.ReadOnly)]` in MVC |
| Click event never fires | Dynamic control created too late, or `Page_Load` without `IsPostBack` | Breakpoints in `Init`, `Load` and the handler | Create it in `Init`, with a stable `ID`, on every request |
| Works in test, times out in production | N+1 queries, or a missing index on real data | SQL Server Query Store or Extended Events | Fix the query, not the timeout |

The general method behind the table: **reproduce → read the exact message → form one theory → find evidence that could prove it *wrong* → change one thing.** Old systems punish guessing, because each guess may add another strange `if`.

## L.3 Before You Change Anything: Characterization Tests

Here's an ordinary button handler:

```csharp
protected void Checkout_Click(object sender, EventArgs e)
{
    decimal total = 0;
    foreach (DataRow row in ((DataTable) Session["Cart"]).Rows)
        total += (decimal) row["Price"] * (int) row["Qty"];
    if (DateTime.Now.DayOfWeek == DayOfWeek.Friday) total *= 0.95m;
    if (total > 100) total -= 10;
    total = Math.Round(total, 2);
    TotalLabel.Text = total.ToString("C");
    SaveOrder(total);
}
```

You're asked to change the discount. You face the **legacy dilemma**: to change it safely you need tests, but to add tests you must change it.

**Step 1: make one tiny, boring cut (a "seam").** Move the calculation out, unchanged. Hidden inputs, such as `Session` and `DateTime.Now`, become **parameters**. Don't improve anything yet, not even the names.

```csharp
public static class LegacyPricing
{
    public static decimal Total(IEnumerable<CartLine> lines, DateTime now)
    {
        decimal total = 0;
        foreach (var line in lines) total += line.Price * line.Qty;
        if (now.DayOfWeek == DayOfWeek.Friday) total *= 0.95m;
        if (total > 100) total -= 10;
        return Math.Round(total, 2);
    }
}
```

The handler now gets its number from this one call:

```csharp
    var lines = ((DataTable) Session["Cart"]).Rows.Cast<DataRow>()
        .Select(r => new CartLine((decimal) r["Price"], (int) r["Qty"]));

    decimal total = LegacyPricing.Total(lines, DateTime.Now);    // the only call we changed
```

**Step 2: write down what it does, not what it should do.** A normal test says "this is correct". A **characterization test** says "this is how it behaves today". The trick is to assert something obviously wrong, run the test, and copy the actual value from the failure message.

```csharp
public class LegacyPricingCharacterization
{
    static readonly DateTime Thursday = new(2026, 12, 24);
    static readonly DateTime Friday = new(2026, 12, 25);

    [Fact] public void Plain_total() =>
        Assert.Equal(60m, LegacyPricing.Total([new(20m, 3)], Thursday));

    [Fact] public void Exactly_100_gets_no_discount() =>
        Assert.Equal(100m, LegacyPricing.Total([new(100m, 1)], Thursday));

    [Fact] public void Friday_discount_is_applied_before_the_100_check() =>
        Assert.Equal(99.75m, LegacyPricing.Total([new(105m, 1)], Friday));      // 105 on Friday costs MORE than on Thursday (95)

    [Fact] public void Midpoints_round_to_even() =>
        Assert.Equal(0.12m, LegacyPricing.Total([new(0.125m, 1)], Thursday));   // not 0.13

    [Fact] public void Negative_quantity_is_accepted() =>
        Assert.Equal(-20m, LegacyPricing.Total([new(20m, -1)], Thursday));      // bug or refund feature? ask before "fixing"
}
```

**Look at what five small tests taught us:**

- A customer with a 105 cart pays **more on discount day** (99.75) than on Thursday (95.00). Nobody designed that; two rules met.
- `Math.Round` rounds a midpoint to the nearest **even** digit (banker's rounding). A rewrite in SQL or JavaScript would round 0.125 to 0.13, and the accounting department would spend weeks looking for the missing cents.
- Negative quantities work. Maybe that's a bug. Maybe the support team has used it for refunds for ten years.

**Step 3: don't fix these yet.** Take the list to someone who knows the business. A behavior that people depend on *is* a requirement, whatever the documentation says. Then change **behavior** and **structure** in separate commits, so that a reviewer can see that the refactoring changed nothing.

**When you can't cut a seam,** record from the outside: save the HTML or JSON for 200 real URLs, and compare it after your change ("golden master" or snapshot testing). First remove values that always change, such as dates and `__VIEWSTATE`. For whole pages, a few browser tests with Playwright on the most valuable flows are worth more than hundreds of small ones.

## L.4 The Decision: Migrate, Maintain or Retire?

".NET Framework is old" isn't a business reason. .NET Framework 4.8.1 is part of Windows and gets security fixes as long as the Windows version does. Honest reasons sound like this:

| Good reasons to migrate | Good reasons **not** to (now) |
|---|---|
| You must run on Linux or in containers | The app is stable and rarely changes |
| Performance or hosting cost really hurts | It will be replaced or switched off in the next year or two |
| You can't hire or keep people for it | It depends on something with no modern equivalent, and that part isn't your decision |
| Needed libraries dropped .NET Framework | Nobody can say what it should do, and no tests exist. (Fix *that* first.) |
| You change it every week, and each change is slow | The team is already in the middle of another big change |

Also check that your version is still supported at all. **.NET Framework 4.6.2 reaches end of support on 12 January 2027**, and 4.5.2, 4.6 and 4.6.1 ended in 2022. Moving from those to **4.8.1** is an *in-place* update and usually small. Do that even if you never migrate to modern .NET.

**A middle way is often the best:** leave the stable 80% alone, and build new features beside it. "Legacy" isn't a disease that must be cured everywhere.

## L.5 What to Upgrade First

Each step is useful **by itself**. If the budget disappears after step 4, you still have a better system. That's the test of a good migration plan.

1. **Get control.** Source control, a build that runs on a clean machine, automated deployment, and a way back.
2. **Get eyes.** Central logging and error tracking. Measure which pages are really used. *You can often delete a third of the work here*, because the cheapest page to migrate is the one nobody opens.
3. **Get a safety net.** Characterization tests for the flows that make money.
4. **Update in place.** .NET Framework 4.8 or 4.8.1; `packages.config` → `PackageReference`; packages to current versions, **one at a time**; class libraries to SDK-style projects.
5. **Pull the logic out of the web project** into class libraries without `System.Web`. This is the most valuable step of all, with or without migration.
6. **Make the libraries shared,** starting with those that have no dependencies of their own (the "leaves"). Target `netstandard2.0`, or both worlds:

```xml
<TargetFrameworks>net48;net10.0</TargetFrameworks>
```

7. **Move the web app, slice by slice** (next section).

What has no direct path, and needs a **decision** instead of an upgrade:

| Old | Usual options |
|---|---|
| Web Forms pages | Rewrite the page in Razor Pages, or in Blazor if it's very interactive |
| WCF server | gRPC or HTTP APIs; CoreWCF if you can't change the clients |
| `HttpContext.Current` in libraries | Pass values as parameters; System.Web adapters as a bridge |
| `Session` with large objects | Redesign: IDs in the session, data in the database |
| EF 6 | EF 6.3 and later also runs on modern .NET, so move the runtime first and to EF Core **later** |
| `BinaryFormatter` data | Replace it: it's a security hole and removed since .NET 9 |

The line about EF 6 contains a general rule: **change one thing at a time.** New runtime *and* new ORM *and* new UI in one step means that you can't tell which one broke it.

**Tools.** The .NET Upgrade Assistant is officially **deprecated**. Microsoft now points to the GitHub Copilot modernization agent in Visual Studio, which analyzes a solution, writes a plan and makes changes in separate commits. It can save a lot of typing. It can't know that "negative quantity means refund", so review its commits like those of a fast colleague who's new to your business.

## L.6 The Strangler Fig: Replace a Running System Piece by Piece

A strangler fig grows around an old tree until it can stand alone. Martin Fowler borrowed the name for the safest migration pattern we have. It's also Microsoft's recommended way for large ASP.NET apps.

```
Phase 1   users ─► new app (proxy) ─── everything ──────────► old app
Phase 2   users ─► new app ─┬─ /products (new code)
                            └─ everything else ─────────────► old app
Phase 3   users ─► new app (all routes)                       old app: switched off
```

The proxy is **YARP**, Microsoft's reverse proxy library. The core of it is surprisingly small:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpForwarder();          // package: Yarp.ReverseProxy
var app = builder.Build();

// migrated: answered by the new app
app.MapGet("/products/{id:int}", (int id) => $"new: product {id}");

// everything else still goes to the old one
app.MapForwarder("/{**catch-all}", builder.Configuration["LegacyUrl"]!)
   .WithOrder(int.MaxValue);          // lowest priority: only if nothing else matched

app.Run();
```

A request for `/products/7` answers `new: product 7`, while `/reports/2024` comes from the old app. The user sees one site. Something wrong with the new page? Remove its route, and the old one is back within a minute.

**The hard part isn't routing; it's shared state.** Users must not log in twice, and the cart must not disappear between pages. Options: share the authentication cookie, or let the new app ask the old one through the **System.Web adapters** (remote authentication and remote session). Solve this in the *first* slice, because every later slice needs it.

**How to choose the first slice.** Not the most important page (too risky), and not a meaningless one ("About us" proves nothing). Take something small and real that touches login and database, so the whole path gets tested.

**For risky calculations, run both** and compare for a few weeks before you trust the new one:

```csharp
var expected = legacy();                       // the user always gets the old, trusted answer
try
{
    var actual = modern();
    if (actual != expected)
        logger.LogWarning("Pricing differs for {OrderId}: old {Old}, new {New}", orderId, expected, actual);
}
catch (Exception ex) { logger.LogError(ex, "New pricing failed for {OrderId}", orderId); }
return expected;
```

(Only for code that **reads or calculates**. Never run an action like "charge the card" twice.)

**How stranglers fail:**

| Failure | Prevention |
|---|---|
| It stops at 70%, and you now maintain two systems forever | A visible list of remaining routes, an owner, an end date, and *deleting* old code as part of "done" |
| New features still go into the old app | Agree on a rule: new features only in the new app |
| Two apps write the same tables with different rules | Decide who owns each table; move the rule before you move the page |
| "While we're at it" redesign | Same behavior first, improvements afterwards |

> **The principle that outlives .NET versions:** prefer many small, reversible steps over one large, heroic one. The plan must survive being interrupted, because it will be.

---

# How to Evaluate a New Technology

The next big thing will arrive next year, and the year after. This file has given you an unfair advantage: you've seen the pattern fifteen times. Use it.

## E.1 Ask the Three Questions of This File

- 🎯 **What does it solve?** Say the pain in one sentence, *without* using the product's name. If you can't, you don't need it, or you don't understand it yet.
- ⚙️ **How does it work?** You should be able to draw it with five boxes. "It's magic" means you'll be helpless when it breaks.
- ⚠️ **What does it leave behind?** Every technology in this file has an answer. If the documentation has none, look for it in the issue tracker, and in posts titled "Why we moved away from...".

And a fourth: **What is it a return of?** Blazor ↔ Web Forms, gRPC ↔ SOAP, unions ↔ ideas from functional languages. Knowing the ancestor tells you where the trouble will be.

## E.2 Check the Fit, Not Only the Quality

| Question | Warning sign |
|---|---|
| Do **we** have this problem, today, with numbers? | "We'll need it when we have a million users" |
| What's the most boring thing that would work? | Nobody has tried it |
| Who will maintain it in three years? | One enthusiastic person |
| How do we debug it at 3 a.m.? | No logs, no traces, few answers online |
| How hard is it to leave? | It's in the signature of every class |
| Who's behind it, and how are they paid? | One maintainer, no releases for a year, unclear license |
| What does it cost the *whole* team to learn? | "The docs are great" |

**The idea of innovation tokens** (from Dan McKinley's essay "Choose Boring Technology"): a team can afford only a few new, risky things at once. Spend them where they make your *product* better, not on plumbing. "Boring" means that its failures are well known, and that's a compliment.

## E.3 Try It Like an Engineer

1. **Write down what would make you say no**, before you start. Afterwards you'll be in love, and everything looks fine.
2. **Time-box it:** two or three days.
3. **Build the hardest part, not the demo.** Every tool can do a to-do list. Try *your* ugly case: the 200-column report, the odd login, the 50 MB upload.
4. **Break it on purpose.** Stop the database, send bad data, kill the process. Read the error messages. They're what you'll live with.
5. **Read one level below:** the generated SQL, the network traffic, the generated code.
6. **Measure in your own setup.** Published benchmarks answer somebody else's question.
7. **Write the decision down.** Half a page: the situation, the options, the choice, what we give up, and *when we'd reconsider*. This is an **Architecture Decision Record (ADR)**. In two years it answers "what were they thinking?", and the "they" will be you.

## E.4 A Worked Example: "Should We Publish Our API with Native AOT?"

*The situation:* six ASP.NET Core services, long-running, on Kubernetes. A colleague saw a talk with impressive startup numbers.

- **The pain?** Slow startup and large images. Do we feel it? Our pods start a few times per day, and nobody waits for them.
- **What do we give up?** MVC controllers, which four of our services use, and libraries based on reflection. Peak speed without run-time PGO may even be lower.
- **The boring alternative?** Smaller base images and ReadyToRun publishing: one property each, and no rewrite.
- **Where would it fit?** The small function that starts for every uploaded file. There, startup time *is* the user's waiting time.
- **Decision:** not for the services. Yes for that one function, as an experiment, with its AOT warnings treated as errors. **Reconsider** if we start to scale to zero.

Notice that the answer isn't "good" or "bad". It's *"for this, yes; for that, no; and here's what would change our mind."* That's what senior judgement sounds like.

## E.5 How to Keep Up Without Drowning

- **Learn deeply what changes slowly:** HTTP, SQL, networking, data structures, concurrency, testing, how to read code. CGI developers who understood HTTP are still employed. Those who only knew one tool had to start again.
- **Follow widely, but shallowly, what changes fast.** Once a year, in November, read "What's new in .NET" and C#. For each item, ask only: *which pain is this for?*
- **Learn when the pain arrives.** Two hours on the day you need it teach more than two weeks a year before.
- **Build something small for yourself now and then,** where nobody pays for your mistakes.

---

# Master Summary Table

| Stage / Technology | Key feature | Problem it solved | How it works (one line) | Problem it left behind |
|---|---|---|---|---|
| CGI | Program per request | Static pages | Start a process, its output is the page | Slow, no shared state |
| ISAPI | DLL inside IIS | Process cost | Threads instead of processes | C++ only, a crash kills the server |
| COM | Binary components | Reuse across languages | Interfaces + registry + reference counts | DLL hell, leaks |
| Classic ASP | Script in HTML | C++ for web pages | Interpret `<% %>` top to bottom | Spaghetti, SQL injection, no types |
| CLR | IL + JIT | Safe *or* fast, many languages | Two-step compilation, type checks | Startup time |
| Garbage collector | Automatic memory | Manual `delete`, `Release` | Generational, reachability from roots | Only memory; pauses |
| Assemblies | Self-describing DLLs | Registry, DLL hell | Metadata, side by side | Framework itself still machine-wide |
| ASP.NET pipeline | Modules, handlers | Copied cross-cutting code | Events on `HttpApplication` | `System.Web`, static `HttpContext` |
| ADO.NET | Pooling, parameters, `DataSet` | Long-open connections, injection | Open late, close early | Boilerplate, unchecked SQL strings |
| ASMX / WCF | SOAP services | Calls across machines | Contract + generated client | Heavy XML |
| Web Forms | Controls, postback, ViewState | Desktop developers on the web | Page posts to itself, state in a hidden field | Huge pages, untestable, hides HTTP |
| UpdatePanel | Partial page updates | Full page flashes | Async postback, replace a region | Full ViewState and life cycle still run |
| Generics | `List<T>` | Casts, boxing | Real types in the CLR, specialized for value types | Two sets of collections |
| LINQ | One query syntax | Different query languages | Extension methods + lambdas + laziness | Surprising double enumeration |
| Expression trees | Code as data | Translate C# to SQL | Compiler builds a tree, provider reads it | Fails at run time if not translatable |
| Entity Framework | Change tracking, Code First | Hand-written data access | Snapshot, compare, generate SQL | N+1 queries, heavy (until EF Core) |
| ASP.NET MVC | Controllers, routing, Razor | Web Forms abstraction | Route → action → `ActionResult` | Tied to `System.Web`, optional DI |
| NuGet | Packages | DLLs in `/lib` | Feed + dependency resolution | Version conflicts |
| Web API | REST + content negotiation | SOAP too heavy for JS and mobile | Return objects, formatter picks JSON | Duplicate of MVC |
| OWIN / Katana | Middleware | IIS lock-in | App = function of a dictionary | Two pipelines at once |
| SignalR | Real-time push | Request/response only | Best transport + RPC both ways | Backplane for scaling out |
| `async` / `await` | Readable async | Blocked threads, callback hell | State machine; thread returns to pool | Spreads; `.Result` trouble |
| .NET Core | Cross-platform, side by side | Windows only, machine-wide | Runtime is a folder | Missing APIs at first |
| ASP.NET Core | Kestrel, middleware, DI, options | `System.Web`, two frameworks | One ordered pipeline, DI everywhere | Order bugs, captive dependencies |
| EF Core | Light, many databases | EF 6 limits | Rewrite with providers | Took years to match EF 6 |
| Razor Pages | Page + handlers | Too many files for a form | File path = URL | Full page loads |
| Generic host | Workers | DI and logging only in web apps | Host starts and stops hosted services | In-memory jobs get lost |
| gRPC | Contract-first binary RPC | JSON cost, no contract | Protobuf over HTTP/2 | No direct browser calls |
| Blazor | C# components | JavaScript required for UI | Render tree diff, over SignalR or WebAssembly | Connection or download cost |
| Blazor render modes | Interactivity per component | All-or-nothing choice | Static by default, opt in | Prerender runs twice |
| .NET 5+ | One platform | Three runtimes | Yearly releases, LTS/STS | Regular upgrades |
| Minimal APIs | Lambdas as endpoints | Ceremony | Parameters inspected and bound | You must organize the code |
| Tiered JIT + PGO | Fast start *and* fast code | One-shot JIT decision | Recompile hot methods with observed data | Warm-up |
| Source generators | Code at build time | Reflection at startup | Compiler plug-in adds C# | Hard to write |
| Native AOT | One native file | JIT startup, size | Compile and trim at publish | Limited reflection |
| OpenTelemetry | Traces, metrics, logs | Blind in distributed systems | Trace ID in headers | Volume and cost |
| Resilience | Retry, circuit breaker | Brief network failures | Handler around `HttpClient` | Unsafe repeats |
| HybridCache | Two-level cache | Stampedes, two cache APIs | Memory → Redis → one shared call | Stale local copies |
| Aspire | System described in C# | Local setup of many services | AppHost starts and connects everything | Moves fast |
| .NET 10 / 11 🆕 | Validation, SSE, unions, Runtime Async | Remaining gaps | Generators and runtime support | New, so measure first |

---

## The Big Patterns to Remember

1. **Every feature exists because of a specific pain.** Learn the pain first, and the API makes sense.
2. **Hiding HTTP failed; embracing it won.** A theme that keeps returning:

   | Approach | Who | What happened |
   |---|---|---|
   | **Hide HTTP** | Web Forms, SOAP, WCF | Easy start, then hidden costs (ViewState, always POST) |
   | **Embrace HTTP** | MVC, Web API, minimal APIs | You see verbs, status codes and headers, and can test them |
   | **Hide it, but with visible trade-offs** | Blazor render modes | You choose per component where code runs |

3. **Work keeps moving earlier:** request time → startup → **build time**. Interpreted ASP → JIT → source generators → Native AOT.
4. **From "the server owns you" to "you own the server":** ISAPI DLL in IIS → HTTP modules → OWIN → Kestrel inside your own process → a container.
5. **From global to explicit:** registry → GAC → `HttpContext.Current` → **constructor injection**. Each step makes dependencies easier to see and test.
6. **The platform absorbs the best ideas:** DI containers, JSON, Polly, unions. Learn the idea, not only the package.
7. **Old ideas return in better forms:**
   - code-behind (2002) → Razor Pages (2017) → Blazor components (2019)
   - contract-first SOAP (2002) → gRPC (2019) and OpenAPI
   - ISAPI filters (1990s) → HTTP modules → middleware
   - "save and refresh" classic ASP (1996) → file-based apps (2025)
   - `yield` state machines (2005) → `async` (2012) → Runtime Async (2026)

---

# Check Yourself

Answer in your own words **before** you open the solution, ideally out loud or on paper. If your answer differs from mine but you can defend it, that may be better than being right by luck.

## Tier 1: Do You Remember the Reasons?

1. Why did starting a process per request (CGI) not scale? Which *other* problem did loading code into the server (ISAPI) create?
2. A Web Forms `TextBox` keeps its text after a postback even with ViewState turned off. A `Label` doesn't. Why?
3. What does "the thread goes back to the pool" mean at an `await`, and why does it matter for a server but hardly for a small console tool?
4. Name three things that ASP.NET Core has built in and that were community libraries before.
5. In your own words: what is middleware, and which two older ideas does it replace?

<details>
<summary><strong>Reasoned answers</strong></summary>

1. Creating a process is expensive in time and memory, and nothing (such as connections) can be reused between requests. ISAPI removed that cost by sharing one process, but sharing also means **sharing failure**: one bad DLL kills everybody. Isolation versus efficiency is a trade-off you'll meet again with threads, containers and serverless functions.
2. The browser itself posts the values of inputs, so the server gets the text back anyway. A label is just text in the page, browsers don't send it, and only ViewState remembers it. If you got this one, you understand HTTP *under* Web Forms.
3. The method registers "continue here when the I/O is done" and returns, so the thread can serve another request. A server has many requests that compete for few threads. A small console tool has one flow of work and nobody waiting for its thread.
4. For example DI (Autofac, Ninject), JSON (Newtonsoft.Json), rate limiting, OpenAPI (Swashbuckle), validation for minimal APIs (FluentValidation), and resilience (Polly, now used inside Microsoft's package).
5. A component that receives the request and a `next`, and can work before, after, or instead of the rest. It replaces HTTP modules (events for every request) and handlers (whoever produces the response), using one simple shape.

</details>

## Tier 2: Predict the Output

**A.** What does this print?

```csharp
var calls = 0;
var q = new[] { 1, 2, 3 }.Where(n => { calls++; return n > 1; });
Console.WriteLine(calls);
var c = q.Count();
var l = q.ToList();
Console.WriteLine(calls);
```

**B.** In which order do the numbers appear?

```csharp
static async Task Demo()
{
    Console.WriteLine("1");
    var task = WorkAsync();
    Console.WriteLine("3");
    await task;
    Console.WriteLine("5");
}
static async Task WorkAsync()
{
    Console.WriteLine("2");
    await Task.Delay(50);
    Console.WriteLine("4");
}
```

**C.** What are the results of `Math.Round(2.5)` and `Math.Round(3.5)`?

<details>
<summary><strong>Reasoned answers</strong></summary>

**A.** `0`, then `6`. Creating the query runs nothing (3.3). `Count()` goes through all three items, and `ToList()` goes through all three **again**. If the source were a database, that would be two queries. Remedy: call `ToList()` once, and use `list.Count`.

**B.** `1 2 3 4 5`. The surprise is that `2` comes before `3`: an async method runs **synchronously until its first `await` that isn't already complete**. Calling it doesn't start a new thread. That's also why CPU-heavy work at the start of an "async" method still blocks its caller.

**C.** `2` and `4`: .NET rounds midpoints to the nearest **even** number by default, because always rounding up would add a small bias over many values. If the business expects 3 and 4, use `MidpointRounding.AwayFromZero`. In a migration, this is a classic source of "one cent" bugs (L.3).

</details>

## Tier 3: Debug This

**D.** After a marketing campaign, your API slows down from 60 ms to 20 seconds. CPU is at 8%. The database team says that their server is bored. A colleague suggests doubling the number of instances. What do you suspect, how do you check it, and what do you say to your colleague?

**E.** A .NET 8 API works in Development. In Production, users sometimes get "A second operation was started on this context instance", mostly at noon. What do you look for?

**F.** After a new page was moved to the new app with a strangler proxy, users complain that they must log in again when they open it. The new page itself works. What was forgotten?

<details>
<summary><strong>Reasoned answers</strong></summary>

**D.** Slow + low CPU + idle database = **everybody is waiting, nobody is working**. Suspect thread pool starvation, or an exhausted connection pool. Look at the thread pool queue length and thread count with `dotnet-counters`, and at the stacks with `dotnet-stack report`: many threads in `.Result` or `.Wait()` prove it. If threads wait to *open a connection*, look for connections that are held too long. More instances may be a fair way to survive tonight, as long as everyone knows it's a bandage: each new instance has the same illness. Fix the blocking call tomorrow.

**E.** Two operations share one `DbContext` at the same time. "Mostly at noon" says *concurrency*, so it's about load, not data. Look for a singleton that captured the context (Development would report this at startup, *unless* the context is reached through some indirect way, such as a static or a manually created service), a `Task.WhenAll` over one context, or a missing `await`. And note that .NET 8 is out of support since 10 November 2026: put that upgrade on the list too.

**F.** Shared state: the authentication cookie. The two apps encrypt cookies differently, so the new one can't read the old one's cookie. Solve it with a shared cookie setup or remote authentication through the System.Web adapters, *before* moving more pages. The technical move of a page is the easy half.

</details>

## Tier 4: Design and Judgement

These have no single right answer. Compare your **reasoning**, not your result.

**G.** You inherit a Web Forms app: 180 pages, no tests, used daily by 300 employees. Management asks for "a rewrite in Blazor, in six months". What do you answer?

**H.** Your team wants to introduce microservices because "the monolith is a mess". What do you ask?

**I.** A junior colleague opens a pull request that replaces all `foreach` loops in the project with `Span<T>` code, "for performance". It's correct, and all tests pass. What do you write?

**J.** Pick any technology you used this week. Write its 🎯 / ⚙️ / ⚠️ entry in the style of this file. Then guess: what will the *next* stage solve?

<details>
<summary><strong>One way to reason about them</strong></summary>

**G.** Neither "yes" nor "no", but a better question: *what should be different for the 300 people in six months?* Then offer a plan whose steps are useful by themselves: measure which of the 180 pages are used (perhaps 60), add logging and tests for the most valuable flows, move to .NET Framework 4.8.1, put a proxy in front, and move the most painful page first. After six months, management has real improvements *and* real numbers for the remaining work. Also question "in Blazor": for simple forms, Razor Pages may be cheaper. A promise to rewrite 180 undocumented pages in six months is one you'd have to break.

**H.** *What exactly hurts?* If it's unclear code, services will spread the same mess across a network, with timeouts in between. Module borders inside the monolith cure that. If several teams block each other's releases, or one part needs very different scaling, that's a real reason, and then you'd cut out **one** service first. Also ask who will run it: monitoring, tracing and on-call must exist before the second service does.

**I.** Start with what's good: they care, and it's correct. Then teach the order: *"What did you measure? Which endpoint is slow, and how much of its time is in these loops?"* Readability is a cost that everyone pays every day. Suggest one benchmark on the hottest path, keep the change there if the numbers support it, and drop the rest. The aim of the review isn't to win. It's that next time, they measure first.

**J.** If you find the ⚠️ hard to fill in, you've found what to study next. Nothing is without cost, so an empty ⚠️ means you haven't met the cost yet.

</details>

## A Practice for the Long Run

Knowledge of APIs gets old in about five years. These habits don't:

- When you learn something new, **find its pain first**.
- When something breaks, write down *symptom → cause → how I could have seen it earlier*. After two years, that notebook is worth more than any course.
- Read code that's better than yours, and code that's older than you.
- When you decide, **say what you're giving up**. If you can't name it, you haven't understood the decision yet.
- Explain one thing per week to someone else. You'll notice quickly which parts you only *thought* you knew.

---

*Next: see how today's framework is used in [06-aspnetcore-guide.md](./06-aspnetcore-guide.md), or build the pipeline yourself with [02-mini-framework.cs](./02-mini-framework.cs).*
