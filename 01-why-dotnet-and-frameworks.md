# Why .NET and Its Frameworks Exist

> Every part of .NET was built to fix a specific pain. If you know the pain, you know why the tool looks the way it does.
> This document goes through the history in order: **problem → fix → the next problem that fix created.**

> **Series:** **01 why .NET exists (this file)** → [02 the problems ASP.NET Core solves](./02-problems-aspnetcore-solves.md) (with a [runnable mini-framework](./02-mini-framework.cs)) → [03 feature evolution](./03-feature-evolution-stage-by-stage.md) → [04 modern C#](./04-csharp-modern-syntax.md) → [05 type system and OOP](./05-csharp-type-system-and-oop-guide.md) → [06 ASP.NET Core](./06-aspnetcore-guide.md) → [07 backend patterns and distributed systems](./07-backend-patterns-and-distributed-systems.md)

---

## Table of Contents

0. [The Layers of .NET](#0-the-layers-of-net)
1. [Era 0: Native Code and Manual Memory (before 2002)](#1-era-0-native-code-and-manual-memory-before-2002)
2. [Era 1: COM and DLL Hell (1993–2002)](#2-era-1-com-and-dll-hell-19932002)
3. [Era 2: The CLR and .NET Framework (2002)](#3-era-2-the-clr-and-net-framework-2002)
4. [Era 3: The Language Grows Up (2005–2012)](#4-era-3-the-language-grows-up-20052012)
5. [Era 4: The Core Pain, Tied to Windows](#5-era-4-the-core-pain-tied-to-windows)
6. [Era 5: .NET Core and One .NET (2016–now)](#6-era-5-net-core-and-one-net-2016now)
7. [Why Web Frameworks on Top of .NET?](#7-why-web-frameworks-on-top-of-net)
8. [The Full List of Pains .NET Addresses](#8-the-full-list-of-pains-net-addresses)
9. [The Other Half: Tooling Pains](#9-the-other-half-tooling-pains)
10. [The Honest Counterpoint: .NET Has Costs](#10-the-honest-counterpoint-net-has-costs)
11. [Summary Timeline](#11-summary-timeline)
12. [Key Terms Glossary](#12-key-terms-glossary)
13. [Suggested Learning Order](#13-suggested-learning-order)
14. [What This History Teaches You](#14-what-this-history-teaches-you)
15. [Growing as a Developer over the Long Run](#15-growing-as-a-developer-over-the-long-run)
16. [Check Yourself](#16-check-yourself)

---

## 0. The Layers of .NET

People say ".NET" and mean four different things. Separate them first:

| Layer | Name | Job | JS-world comparison |
|---|---|---|---|
| Language | **C#** (also F#, VB) | What you write | JavaScript / TypeScript |
| Runtime | **CLR** (Common Language Runtime) | Runs your program: compiles it to machine code, manages memory | V8, the engine inside Node |
| Base library | **BCL** (Base Class Library) | Ready-made code: strings, collections, files, HTTP, JSON | Node's built-in modules |
| App frameworks | **ASP.NET Core**, EF Core, MAUI, WPF | Structure for one kind of app | Express / Next.js, an ORM, Electron |

The **SDK** is the toolbox that builds it all (`dotnet build`, `dotnet run`, `dotnet test`).

### How your code runs

```
Program.cs
   │  C# compiler (Roslyn), at build time
   ▼
IL (Intermediate Language) inside a .dll      ← same file works on Windows, Linux, macOS
   │  JIT compiler inside the CLR, at run time
   ▼
Machine code for THIS CPU (x64, Arm64)
```

Everything below explains why someone thought that middle step was worth inventing.

---

## 1. Era 0: Native Code and Manual Memory (before 2002)

Serious Windows software was written in **C and C++**. The compiler turned your code directly into machine code. It was fast, but you were responsible for everything.

```cpp
Customer* c = new Customer("Ada");
SendInvoice(c);
delete c;              // forget this        → memory leak
SendInvoice(c);        // use after delete   → crash, or a security hole
delete c;              // delete it twice    → corrupted memory
```

### The pain

1. **Memory bugs.** Every `new` needed exactly one `delete`, on every path, including error paths. The crash often appeared far away from the mistake.
2. **No safety net.** Writing past the end of an array didn't raise an error. It silently overwrote something else. Many security vulnerabilities start this way.
3. **Slow to build business apps.** Most companies needed forms, reports and database screens, not hand-tuned memory.

**Visual Basic** (1991) was the easy alternative: drag a button, double-click, write code. But it was limited. You had to choose between **productive** (VB) and **powerful** (C++).

### The obvious fix

Let a runtime manage memory and check for mistakes, in a language that is both productive and powerful. Java (1995) showed that it could work.

---

## 2. Era 1: COM and DLL Hell (1993–2002)

A separate problem was **sharing code**. A C++ class couldn't easily be used from VB. Microsoft's answer was **COM** (Component Object Model): a binary contract any language could call.

COM worked, but it was painful:

- Memory was managed with **reference counting by hand** (`AddRef` / `Release`). Forget one call and you leak.
- Each component had to be **registered in the Windows Registry**, for the whole machine.
- Error handling meant checking a numeric `HRESULT` after every call.

### DLL Hell

Shared libraries lived in shared places with **one copy for everybody**:

```
Install App A  → puts shared.dll v1 on the machine   → App A works
Install App B  → overwrites it with shared.dll v2    → App B works
                                                      → App A is now broken
```

You didn't touch App A, and it stopped working.

> Keep this story in mind. **NuGet, side-by-side runtimes, and self-contained publishing** all exist because of it.

---

## 3. Era 2: The CLR and .NET Framework (2002)

.NET Framework 1.0 shipped in **February 2002** together with **C#**, designed by a team led by **Anders Hejlsberg** (who earlier created Turbo Pascal, and later led TypeScript).

| Pain | What .NET did |
|---|---|
| Memory leaks, use after free | **Garbage collector (GC)**: finds objects nobody can reach and frees them |
| Buffer overruns, wild pointers | **Managed code**: array bounds and casts are checked, giving an exception instead of corruption |
| Languages can't share code | All languages compile to **IL** and share one **type system** |
| DLL Hell, registry | **Assemblies** with a name, version, and metadata describing themselves |
| Numeric error codes | **Exceptions** |
| Every API is different | One consistent **Base Class Library** |

```csharp
var c = new Customer("Ada");
SendInvoice(c);
// That's all. When nothing references c any more, the GC may reclaim it.
```

### What the GC does not do

It manages **memory**, not files, sockets or database connections. Those must be released promptly, which is why `IDisposable` and `using` exist:

```csharp
using var file = File.OpenRead("orders.csv");
// closed when the scope ends, even if an exception is thrown
```

### New problems

- .NET Framework was installed **once per machine**, as part of Windows. Updating it affected every app.
- It was closed source and **Windows only**.
- The first version of the language was verbose and had no generics.

---

## 4. Era 3: The Language Grows Up (2005–2012)

Each release removed one specific annoyance.

### Generics (C# 2, 2005): no more guessing what's in the list

```csharp
// Before: a list of "object"
ArrayList ids = new ArrayList();
ids.Add(42);
ids.Add("oops");          // compiles
int id = (int)ids[1];     // crashes at run time

// After
List<int> ids2 = [42];
// ids2.Add("oops");      // doesn't compile
```

### LINQ (C# 3, 2007): one way to query anything

```csharp
// Before: how to do it, step by step
var names = new List<string>();
foreach (var c in customers)
    if (c.City == "Pune") names.Add(c.Name);
names.Sort();

// After: what you want
var names2 = customers.Where(c => c.City == "Pune")
                      .Select(c => c.Name)
                      .Order()          // .Order() itself arrived later, in .NET 7
                      .ToList();
```

The same style works on lists in memory and, through Entity Framework, on database tables. It is the same **imperative → declarative** shift that React brought to the frontend.

### async/await (C# 5, 2012): waiting without blocking

A web server handles requests with a pool of threads. If a thread sits waiting for the database, it helps nobody.

```
Blocking:  Thread 1  [work][........ waiting for DB ........][work]
Async:     Thread 1  [work]→ serves other requests →         [work]
```

Before `async`, the non-blocking version meant splitting your logic into nested callbacks. With it, the code reads top to bottom:

```csharp
var order = await db.Orders.FindAsync(id);
var rate  = await rates.GetAsync(order.Currency);
```

JavaScript adopted the same keywords in ES2017.

---

## 5. Era 4: The Core Pain, Tied to Windows

By about 2012 the C# language was in good shape. The **platform** was the problem.

| What changed in the world | Why .NET Framework struggled |
|---|---|
| Servers moved to **Linux** and the cloud | Windows only |
| **Containers** (Docker, 2013) wanted small images | A large framework that is part of the operating system |
| **Microservices**: many small apps, each updated separately | One shared framework version per machine |
| **Node.js** starts a server in a few lines | ASP.NET needed IIS, `web.config` and the large `System.Web.dll` |
| Developers used Macs and open source | Closed source, Visual Studio on Windows |

**Mono** (1.0 in 2004) was an independent open-source .NET for Linux and other systems, and later the base for Xamarin and Unity. It proved the idea was possible, but it was always catching up with Microsoft's version.

### Why not just fix .NET Framework?

Because **millions of apps depended on every detail of it**. It was one shared copy per machine, so a breaking change could break software that nobody was maintaining any more. That's DLL Hell again, at the scale of the whole platform.

> ⭐ This is the main idea of modern .NET: **the way to move fast is to let each app carry its own version.**

---

## 6. Era 5: .NET Core and One .NET (2016–now)

**.NET Core 1.0** (June 2016) was a re-engineered, open-source, cross-platform .NET.

| Pain | Fix |
|---|---|
| Windows only | Runs on Windows, Linux and macOS |
| One version per machine | **Side by side**: many versions installed together, each app picks one |
| "Is the runtime installed?" | **Self-contained** publishing: ship the runtime with the app |
| Huge `System.Web` | Modular **NuGet packages**, pay for what you use |
| Must be hosted in IIS | **Kestrel**, a fast web server inside your own process |
| Closed source | Developed in the open on GitHub |

### New problem: too many .NETs

For a while there were .NET Framework, .NET Core, and Mono/Xamarin, plus "**.NET Standard**", a specification for libraries that wanted to run on all of them. Beginners were confused, fairly.

**.NET 5** (November 2020) merged the path forward: one product, simply called **.NET**. Version 4 was skipped to avoid confusion with .NET Framework 4.x.

### Today's release rhythm

One major release every November. **Even** versions are LTS (3 years of support), **odd** versions are STS (2 years).

| Version | Released | Type | Support ends |
|---|---|---|---|
| .NET 8 | Nov 2023 | LTS | 10 Nov 2026, **already ended** |
| .NET 9 | Nov 2024 | STS | 10 Nov 2026, **already ended** |
| .NET 10 | Nov 2025 | LTS | 14 Nov 2028 |
| **.NET 11** | Nov 2026 | STS | 14 Nov 2028 |

*(Status as of December 2026.)* .NET 10 and 11 end support on the same day, so choosing 11 costs no support time. The LTS label mainly matters where company policy requires it.

> **.NET Framework 4.8.x** still ships with Windows and still gets fixes, but no new features. You'll meet it in older company systems. Its name has "Framework" in it; modern .NET doesn't.

---

## 7. Why Web Frameworks on Top of .NET?

The CLR can open a network socket. That's very far from a web application. To answer one request you need to:

```
read bytes → parse HTTP → find the right code (routing) → check who is calling
→ convert text to typed values → validate → run YOUR logic → use the database
→ convert the result to JSON or HTML → write headers → log → handle any failure
```

Only one of those steps is your business logic. Each generation of web framework took over more of the rest:

| Generation | Idea | Pain it fixed | Pain it created |
|---|---|---|---|
| **Classic ASP** (1996) | Script inside HTML | Dynamic pages without writing C++ | HTML, SQL and logic mixed in one file |
| **Web Forms** (2002) | Make the web feel like desktop forms | Easy for VB developers, no HTML needed | Hid how HTTP works; huge ViewState; hard to test |
| **ASP.NET MVC** (2009) | Model, View, Controller | Separation, testability, clean HTML | Still tied to `System.Web` and IIS |
| **Web API** (2012) | Controllers that return data | JSON for mobile apps and SPAs | Two similar frameworks side by side |
| **ASP.NET Core** (2016) | Rebuilt: middleware, built-in DI, Kestrel | Cross-platform, fast, unified | A migration for existing apps |
| **Minimal APIs** (2021) | An endpoint is one line | Ceremony for small services | You must bring your own structure |
| **Blazor** (2018–) | Components in C# | Full-stack C# without a JS framework | WebAssembly download size, or a live server connection |

```csharp
var app = WebApplication.CreateBuilder(args).Build();
app.MapGet("/hello/{name}", (string name) => $"Hello {name}");
app.Run();
```

Those three lines include a production web server, routing, typed binding, logging and configuration. [File 02](./02-problems-aspnetcore-solves.md) takes each of these apart and shows what it costs to do by hand.

---

## 8. The Full List of Pains .NET Addresses

| # | Pain | What it looked like | .NET's answer |
|---|---|---|---|
| 1 | **Manual memory** | Leaks, crashes, security holes | Garbage collector |
| 2 | **Unsafe code** | Buffer overruns, bad casts | Managed code with run-time checks |
| 3 | **Late error discovery** | Typos found by users | Static types, nullable reference types |
| 4 | **Languages in silos** | C++ and VB couldn't share classes | IL and a common type system |
| 5 | **DLL Hell** | One install breaks another app | Side-by-side runtimes, NuGet, self-contained apps |
| 6 | **Per-platform builds** | Different code for each OS and CPU | IL + JIT: one build, many platforms |
| 7 | **Blocking threads** | Server stalls under load | `async` / `await` |
| 8 | **Verbose data code** | Loops and SQL strings | LINQ and EF Core |
| 9 | **Web plumbing** | Parsing HTTP by hand | ASP.NET Core |
| 10 | **Hidden dependencies** | `new` everywhere, untestable | Built-in dependency injection |
| 11 | **Null crashes** | `NullReferenceException` | `string?` and compiler warnings (C# 8, 2019) |

---

## 9. The Other Half: Tooling Pains

| Tool | Pain it solves | JS equivalent |
|---|---|---|
| **NuGet** (2010–11) | Downloading DLLs by hand and copying them into projects | npm |
| **MSBuild / `.csproj`** | Describing how to build a project | `package.json` + bundler config |
| **Roslyn** | A compiler other tools can use, giving analyzers and refactorings | TypeScript language service |
| **`dotnet` CLI** | Building without Visual Studio, on any OS and in CI | `npm run ...` |
| **Hot Reload / `dotnet watch`** | Restarting after each edit | Vite HMR |
| **xUnit, NUnit, MSTest** | Checking code by hand | Vitest, Jest |
| **EF Core migrations** | Emailing SQL scripts around | Prisma migrate |
| **File-based apps** (.NET 10) | Needing a project just to try something | `node file.js` |

### Before vs after for project files

```xml
<!-- Old .csproj: every file listed by hand, a source of constant merge conflicts -->
<Compile Include="Models\Customer.cs" />
<Compile Include="Models\Order.cs" />
<Compile Include="Services\OrderService.cs" />
<!-- ...hundreds more... -->
```

```xml
<!-- Modern .csproj: this is the whole file -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
  </PropertyGroup>
</Project>
```

And for a quick experiment you don't need even that: `dotnet run hello.cs`.

---

## 10. The Honest Counterpoint: .NET Has Costs

- **Start-up and memory.** A JIT-compiled app starts more slowly and uses more memory than a small Go or Rust program. **Native AOT** narrows this gap, but some reflection-based libraries don't work with it.
- **GC pauses.** Usually tiny, but they matter for games, trading and other real-time systems.
- **Abstraction cost.** EF Core can hide a terrible SQL query behind a tidy line of C#. DI can hide where an object came from.
- **Yearly change.** There's a new version every November and support ends on a fixed date, so upgrading is a regular job.
- **Many ways to do one thing.** Controllers or Minimal APIs? Razor Pages, MVC or Blazor? Search results often answer for a version from ten years ago.

### Rule of thumb

| You are building... | Reasonable choice |
|---|---|
| A web API or business backend | ASP.NET Core |
| An internal tool for a C# team | Blazor or Razor Pages |
| A rich public web UI | A JS framework, with ASP.NET Core as the API |
| A Windows desktop app | WPF, WinForms or WinUI |
| A mobile app sharing C# code | .NET MAUI |
| A game | Unity (C#), Godot |
| A tiny script | `dotnet run file.cs`, or Python / shell |
| An OS driver or a very small device | C, C++ or Rust |
| Machine-learning research | Python |

---

## 11. Summary Timeline

```
1990s  C++ / VB / COM       Pain: memory bugs, DLL Hell
  ↓
2002   .NET Framework, C#   Fix: GC, managed code, one library
                            → New pain: verbose, no generics
  ↓
2005   Generics             Fix: type-safe collections
2007   LINQ                 Fix: declarative queries
2012   async/await          Fix: scalable waiting
                            → New pain: the platform is stuck on Windows
  ↓
2016   .NET Core            Fix: cross-platform, open source, side by side
                            → New pain: several .NETs at once
  ↓
2020   .NET 5               Fix: one .NET, a release every November
  ↓
2021   .NET 6, Minimal APIs Fix: less ceremony
  ↓
2023+  Native AOT for web   Fix: start-up time and memory
  ↓
2025   .NET 10              Current LTS, file-based apps
2026   .NET 11, C# 15       Union types, closed hierarchies
```

### The one-sentence answer

> We need **.NET** because managing memory, platforms and library versions by hand is slow and dangerous.
> We need **frameworks like ASP.NET Core** because most of the work in a web request is the same in every app, and it's better solved once, carefully, by many people.

---

## 12. Key Terms Glossary

| Term | Meaning |
|---|---|
| **CLR** | The runtime that executes .NET programs |
| **BCL** | Base Class Library: `System.*` types available everywhere |
| **SDK vs runtime** | The SDK builds apps; the runtime only runs them |
| **IL** | Intermediate Language: the CPU-independent code inside a .NET `.dll` |
| **JIT** | Just-In-Time compiler: turns IL into machine code while the app runs |
| **AOT** | Ahead-Of-Time: compiling to machine code at publish time |
| **Managed code** | Code that runs under the CLR's control |
| **GC** | Garbage collector: frees memory that is no longer reachable |
| **Assembly** | A compiled `.dll` or `.exe` with metadata and a version |
| **NuGet package** | A versioned zip of assemblies you can depend on |
| **TFM** | Target Framework Moniker, such as `net11.0` |
| **.NET Framework** | The original Windows-only product, 1.0 to 4.8.1 |
| **.NET Core** | The cross-platform rewrite, 1.0 to 3.1; continues as .NET 5+ |
| **.NET Standard** | A shared API specification for libraries; mostly needed only when supporting .NET Framework |
| **LTS / STS** | Long / Standard Term Support |
| **Kestrel** | ASP.NET Core's built-in web server |
| **IIS** | The Windows web server; optional today |
| **Middleware** | A step in the request pipeline |
| **DI** | Dependency injection: objects receive what they need instead of creating it |
| **ORM** | Object-Relational Mapper: tables ↔ classes (EF Core) |
| **Roslyn** | The C# compiler, also usable as a library |
| **Inversion of Control** | The framework calls your code, not the other way round |

---

## 13. Suggested Learning Order

1. **C# basics**: types, methods, classes, collections → [04](./04-csharp-modern-syntax.md), Tier 1
2. **LINQ and async/await**: you'll use both every day → 04
3. **The type system and OOP**: value vs reference types, interfaces, generics, nullability → [05](./05-csharp-type-system-and-oop-guide.md)
4. **HTTP itself**: methods, status codes, headers. Learn the protocol before the framework.
   - 👉 **Exercise:** run [02-mini-framework.cs](./02-mini-framework.cs) and call it with `curl -i`
5. **What a framework does for you** → [02](./02-problems-aspnetcore-solves.md)
6. **ASP.NET Core** → [06](./06-aspnetcore-guide.md), Tier 1, then the mini project
7. **SQL**, then EF Core. Always look at the SQL it generates.
8. **Testing**, authentication, logging → 06, Tier 2
9. **Docker, deployment, observability**
10. **Concurrency, idempotency, messaging, distributed systems** → [07](./07-backend-patterns-and-distributed-systems.md), §1 and §2 first
11. **History in detail** when you meet old code → [03](./03-feature-evolution-stage-by-stage.md)

---

## 14. What This History Teaches You

Dates are easy to look up. What's worth keeping is the set of patterns behind them, because they'll repeat for your whole career.

### Principle 1: Every solution creates the next problem

The garbage collector removed memory bugs and introduced pauses. EF removed SQL strings and introduced hidden queries. Microservices removed the giant codebase and introduced network failures.

So never ask only *"what does this solve?"* Ask the second question too:

> **"What will this make harder, and can we live with that?"**

If you can't name a downside, you don't understand the tool yet.

### Principle 2: A good abstraction hides work, not consequences

| Abstraction | What it hides | Consequence you still own |
|---|---|---|
| Garbage collector | Freeing memory | Holding references keeps objects alive |
| `async` / `await` | Callbacks and state | Blocking anywhere still hurts everyone |
| EF Core | SQL text | The number and cost of queries |
| DI container | Object creation | Lifetimes and thread safety |
| `HttpClient` | Sockets | Timeouts, retries, partial failure |
| Web Forms | HTTP itself | Page size, state, testability |

Web Forms is the warning in that list. It hid the *nature* of the web, not just its details, and developers paid for it later. The habit to build: **know one layer below the one you work in.** You don't need to write IL, but you should know what happens when your line of code runs.

### Principle 3: Shared mutable things are where trouble lives

Look at how often it's the same bug:

- one shared DLL folder → DLL Hell
- one framework version per machine → nobody dares to upgrade
- one static variable used by many requests → users see each other's data
- one database schema used by five teams → no one can change it

The cure is also always the same: **isolate it, make it immutable, or give it exactly one owner.**

### Principle 4: Compatibility is a promise with a price

.NET Framework became hard to improve *because it kept its promises*. The moment someone depends on your API, its details become commitments, including the ones you never meant to make. Expose little, and add more when it's needed. Adding is easy; removing is not.

### Principle 5: Find mistakes as early as possible

The history of .NET is a slow move towards finding errors earlier (left to right here):

```
customer finds it → tester finds it → crash at startup → compiler finds it → can't be written at all
   most expensive ────────────────────────────────────────────────────────►  cheapest
```

Generics, nullable reference types, analyzers, exhaustive switches and unions are all steps to the right. In your own code, prefer the design in which the wrong thing **doesn't compile**.

---

## 15. Growing as a Developer over the Long Run

### What ages quickly and what doesn't

| Changes every few years | Still useful in 20 years |
|---|---|
| Framework APIs, project templates | HTTP, SQL, how networks fail |
| The fashionable architecture | Coupling, cohesion, naming |
| Cloud product names | Data modelling, transactions |
| IDE shortcuts | Reading code, debugging methodically |
| Syntax | Data structures, concurrency basics |
| | Writing clearly and listening to users |

Learn the left column when you need it. Invest in the right column on purpose.

### What changes from level to level

It isn't the number of features you know. It's the size of the problem you can be trusted with.

| Level | Typical question they ask |
|---|---|
| Beginner | "How do I make this work?" |
| Junior → mid | "Why does it work, and what are the other ways?" |
| Mid → senior | "How will this fail, and who has to maintain it?" |
| Senior and beyond | "Should we build this at all? What's the simplest thing that solves the real problem?" |

### Habits that compound

1. **Understand before you paste.** If you copy code from a search result or an AI assistant, be able to explain every line. If you can't, that's your study topic for today.
2. **Predict, then run.** Say what you expect before you press Enter. Each wrong prediction is a precise pointer to a gap in your mental model.
3. **Read the whole error message.** Type, message, first line of *your* code in the stack trace, inner exception. Most answers are already on the screen.
4. **Fix causes, not symptoms.** Adding `?.` to silence a null crash is a symptom fix. *Why was it null?* is the real question.
5. **Keep a bug journal.** For each bug that took over an hour: symptom, cause, what would have found it sooner. After fifty entries you'll see your own patterns.
6. **Read good code.** ASP.NET Core and EF Core are open source. In your IDE, "Go to Definition" on a method you use every day is a free lesson.
7. **Write small, finish, get feedback.** Ten finished small projects teach more than one abandoned large one.
8. **Explain it to someone.** Where your explanation becomes vague is where your understanding ends.

### Growing as a team

- **Review to teach, not to win.** "What happens here if `items` is empty?" helps more than "this is wrong".
- **Write down decisions.** A short note is enough: what we chose, what we rejected, why. In a year, the *why* is what nobody remembers.
- **Blame the system, not the person.** If one tired developer can break production, the missing check is the bug.
- **Leave code a little better** than you found it, in a separate small commit.

### A realistic one-year path

| Months | Focus | Proof that you've learned it |
|---|---|---|
| 1–2 | C#, LINQ, collections, debugging | You solve the exercises in 04 without looking |
| 3–4 | HTTP, ASP.NET Core, SQL | A small API with a database that somebody else can run |
| 5–6 | Testing, EF Core in depth, Git | You can refactor it without fear, because tests catch mistakes |
| 7–8 | Authentication, logging, deployment | It runs somewhere public, and you can say why a request failed yesterday |
| 9–10 | Performance, concurrency, caching | You *measured* a bottleneck, fixed it, and measured again |
| 11–12 | Design, reading a large codebase | You fixed a bug in code you didn't write, and explained the cause |

Moving slower is fine. Skipping the "proof" column isn't.

---

## 16. Check Yourself

Answer aloud before you open the answers.

1. A colleague says "C# is garbage collected, so it can't have memory leaks." What do you say?
2. Why can the same `.dll` run on Windows and on Linux?
3. Your team wants to put a shared `Common.dll` into one folder used by six applications. What does history suggest?
4. Why couldn't Microsoft just add Linux support to .NET Framework?
5. A new project starts today. .NET 10 or .NET 11?
6. A manager asks: "This .NET Framework 4.8 app works. Should we rewrite it?" What do you ask before you answer?
7. Someone proposes a new library. Which questions do you ask?

<details>
<summary><strong>Reasoned answers</strong></summary>

1. The GC frees what's **unreachable**. A static list, an event subscription or an unlimited cache keeps objects *reachable*, so they're never freed. It's a leak in practice, even though no pointer was lost.
2. It contains IL, not machine code. Each platform's CLR compiles that IL for its own CPU. The exception: code that uses OS-specific features, such as the Windows Registry.
3. That's DLL Hell rebuilt by hand: updating it for one app changes all six. Publish it as a **versioned NuGet package**, so each app upgrades when it's ready. Also ask whether the code needs sharing at all. A little duplication is often cheaper than coupling six applications.
4. Parts of it were woven into Windows, IIS and the Registry, and there was one shared copy per machine. Any large change risked breaking existing apps. A separate, side-by-side product avoided breaking that promise.
5. Support for both ends on the same day (14 Nov 2028), so 11 is reasonable. Choose 10 if company policy says LTS, or if a library or hosting provider you need doesn't support 11 yet. Check those facts instead of arguing from taste.
6. What problem would it solve? How often does the app change? Does it have tests? Does it block anything, such as Linux hosting, a needed library, or hiring? "It's old" isn't a reason by itself. If the answer is yes, prefer moving **piece by piece** over a full rewrite, because a rewrite delivers nothing until the end.
7. Which problem do we have *today* that it solves? Can the platform already do it? Who maintains it, and what is the licence? How do we remove it later? What does it make harder?

</details>

---

*Next: [02-problems-aspnetcore-solves.md](./02-problems-aspnetcore-solves.md), where we build the plumbing by hand to see what the framework is worth.*
