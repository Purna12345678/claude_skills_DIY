# 04 — Modern C# Syntax and Features (C# 15 / .NET 11)

> Mentor's note: This guide is written for you, a developer who already knows some C# and EF and wants to become *expert* level on the backend. It follows notes 01–03 (why .NET exists, the problems ASP.NET Core solves, feature evolution). Read it in tier order. Tier 1 you must be able to write without looking anything up. Tier 2 you will meet in every real codebase. Tier 3 separates seniors from juniors. Tier 4 is the "know it exists, avoid it, recognise it in old code" pile.
>
> Companion guides: [`03-feature-evolution-stage-by-stage.md`](./03-feature-evolution-stage-by-stage.md) (history), [`05-csharp-type-system-and-oop-guide.md`](./05-csharp-type-system-and-oop-guide.md) (types, OOP, generics, delegates, nullability in depth) and [`06-aspnetcore-guide.md`](./06-aspnetcore-guide.md).
>
> **Version covered:** **C# 15 on .NET 11** (written December 2026), and everything is shown *the modern way*. Features from C# 14 / .NET 10 and newer carry a 🆕 marker with their version, because a project that targets an older framework cannot use them. Anything I could not verify by running it is marked ⚠️.

## How to use this guide

- Most features have a **purpose**, **example** (with expected output in comments), **how it works**, and **pitfalls + tips**.
- Run examples as a single file: save as `demo.cs`, then `dotnet run demo.cs` (.NET 10 SDK or later, no project needed; see [T3.12](#t312-file-based-apps--c-14--net-10)). Type them; do not just read them.
- Blocks that start with `// fragment` are extracts (they need surrounding code, or show something that deliberately fails). All other C# blocks compile as they stand with the usual implicit usings and nullable enabled.
- Each tier ends with **Check yourself** questions. After Tier 2, go through [Thinking like a senior C# developer](#thinking-like-a-senior-c-developer): it is the part that will still help you ten versions from now.
- Some examples share these sample types and data. Paste them at the bottom of your file when you see `Orders` or `Products`:

```cs
// fragment: shared sample data (types go at the BOTTOM of a top-level file)
public record Product(int Id, string Name, decimal Price, string Category = "General");
public record Order(int Id, string Customer, decimal Total, bool Paid);

public static class Data
{
    public static readonly List<Order> Orders =
        [new(1, "Ada", 20m, true), new(2, "Grace", 50m, false), new(3, "Ada", 30m, true)];
    public static readonly List<Product> Products =
        [new(1, "Pen", 2.5m, "Office"), new(2, "Lamp", 30m, "Home"), new(3, "Desk", 150m, "Office")];
}
```

## Table of contents

1. [What C# is, and how it relates to .NET and ASP.NET Core](#1-what-c-is-and-how-it-relates-to-net-and-aspnet-core)
   - 1.1 The three layers
   - 1.2 Same feature in C#, the CLR, ASP.NET Core
   - 1.3 How C# versions map to .NET versions
   - 1.4 Checking support, `LangVersion`, polyfills
2. [Tier 1 — Must know](#tier-1--must-know-youll-use-these-every-day)
   - variables and types, strings, control flow, methods and parameters, collections, properties, primary constructors, records, pattern matching, null operators, exceptions, `using`, LINQ basics, async/await, equality
3. [Tier 2 — Important](#tier-2--important-youll-meet-these-often)
   - deferred execution, IEnumerable vs IQueryable, GroupBy, joins, newer LINQ, closures, tuples, local functions, iterators, how async works, WhenAll and friends, cancellation, deadlocks and `async void`, async streams, locks, choosing a collection
4. [Tier 3 — Advanced](#tier-3--advanced-expert-territory)
   - unions, closed hierarchies, extension members, collection arguments, other C# 14/15 items, ValueTask, Channels, Parallel.ForEachAsync, Runtime Async, Span/Memory, ref struct and stackalloc, file-based apps, IAsyncDisposable, indexers/ranges and operators
5. [Tier 4 — Old patterns and gotchas](#tier-4--old-patterns-youll-still-see-and-real-gotchas)
6. [**Thinking like a senior C# developer**](#thinking-like-a-senior-c-developer)
   - [M1 Naming and readable code](#m1-naming-and-readable-code)
   - [M2 An exception strategy](#m2-an-exception-strategy)
   - [M3 LINQ drills](#m3-the-linq-mental-model-with-drills) and [M4 async drills](#m4-the-async-mental-model-with-drills)
   - [M5 A debugging method](#m5-a-debugging-method-that-always-works) and [M6 Debug this](#m6-debug-this)
   - [M7 Code review: before and after](#m7-code-review-before-and-after)
   - [M8 When newer syntax hurts readability](#m8-when-newer-syntax-hurts-readability)
   - [M9 Habits](#m9-habits-that-make-you-better-every-year)
7. [Interview questions with answers](#interview-questions-with-answers)
8. [Exercises](#exercises), [Solutions](#exercise-solutions) and a [mini project](#mini-project-an-order-report-in-one-file)
9. [Cheat sheet](#one-page-cheat-sheet)

---

# 1. What C# is, and how it relates to .NET and ASP.NET Core

## 1.1 The three layers

| Layer | What it is | Who runs it | What it adds |
|---|---|---|---|
| **C#** | A statically typed programming language. | The compiler (**Roslyn**, `csc`) turns it into **IL** (intermediate language) in a `.dll`. | Syntax: classes, records, LINQ, `async`, pattern matching. |
| **.NET (CLR + BCL)** | The **runtime** (Common Language Runtime) plus the **Base Class Library**. | The CLR loads the IL; the **JIT** compiles it to machine code while the app runs (Native AOT does it ahead of time). | Garbage collection, type safety, threads, exceptions, `List<T>`, `HttpClient`, files. |
| **ASP.NET Core** | A **web framework**: ordinary .NET libraries written in C#. | Runs *inside* the CLR, in your process, behind the Kestrel web server. | Routing, dependency injection, middleware, model binding, auth. |

Mental model:

```
ASP.NET Core -> libraries you reference (written in C#)
CLR + BCL    -> the engine that executes IL and the standard library
C#           -> the language; the compiler turns it into IL

demo.cs --Roslyn--> demo.dll (IL + metadata) --JIT, at run time--> machine code
```

One important difference from TypeScript: TS types *vanish* before running, but C# types **survive into the IL**. The CLR knows a `List<int>` is a `List<int>`, which is why `is`, casts, reflection and fast generics work at run time.

## 1.2 The same tiny feature in three layers: a greeting

### Plain C# (language only)

```csharp
Console.WriteLine(Greet("Ada"));   // Hello, Ada!
// Greet(42);                      // ERROR CS1503 at compile time: cannot convert int to string

static string Greet(string name) => $"Hello, {name}!";
```

### What the CLR sees (IL, simplified)

```
.method static string Greet(string name)
{
  ldstr      "Hello, "
  ldarg.0                       // push name
  ldstr      "!"
  call       string System.String::Concat(string, string, string)
  ret
}
```

Interpolation is a *compiler* feature; the CLR only sees a call to a BCL method. The JIT turns this IL into x64 or Arm64 instructions the first time `Greet` is called. Paste code into [sharplab.io](https://sharplab.io) to see this for any example here. It is the best way to demystify C#.

### ASP.NET Core (the same function, over HTTP)

```cs
// fragment: web.cs — run with: dotnet run web.cs
#:sdk Microsoft.NET.Sdk.Web
#:property PublishAot=false

var app = WebApplication.CreateBuilder(args).Build();

app.MapGet("/greet/{name}", (string name) => new Greeting($"Hello, {name}!"));

app.Run();

record Greeting(string Message);
```

`GET /greet/Ada` returns `{"message":"Hello, Ada!"}`. (Without the `PublishAot=false` line this request fails with a 500: file-based apps assume Native AOT, which switches off reflection-based JSON. A normal web project does not need the line.)

### What each layer added

| Concern | C# | CLR + BCL | ASP.NET Core |
|---|---|---|---|
| Catching `Greet(42)` | At compile time | Verifies types when loading and casting | Returns 400 if a route value can't be bound |
| Memory | You write `new` | GC frees it | Creates one DI scope per request and disposes it |
| Concurrency | `async`/`await` syntax | Thread pool, `Task` | Each request runs on pool threads |
| Input and output | `Console` calls you write | Sockets, streams | URL → parameters, return value → JSON |

Rule of thumb: **C# = what the program says; CLR = how it executes safely; ASP.NET Core = how HTTP reaches your method.**

## 1.3 How C# versions map to .NET versions

There is one C# release each November, shipped with .NET. The **target framework** in your `.csproj` picks the language version; you normally never set it by hand.

| Target | Default C# | Headline syntax | Support |
|---|---|---|---|
| `net48` (.NET Framework) | 7.3 | tuples, `out var`, basic patterns | Tied to Windows |
| .NET 5 | 9 | records, `init`, top-level statements | Ended |
| .NET 6 | 10 | global usings, file-scoped namespaces, `record struct` | Ended |
| .NET 7 | 11 | raw strings, `required`, list patterns | Ended |
| .NET 8 (LTS) | 12 | primary constructors, collection expressions | **Ended 2026-11-10** |
| .NET 9 (STS) | 13 | `params` collections, `Lock` | **Ended 2026-11-10** |
| **.NET 10 (LTS)** | **14** | extension members, `field`, `?.` assignment | Until 2028-11-14 |
| **.NET 11 (STS)** | **15** | unions, closed hierarchies, `[with(...)]`, labeled `break` | Until 2028-11-14 |

- **LTS** (even numbers) gets 3 years, **STS** (odd numbers) gets 2. That is why 10 and 11 end on the same day.
- Features are designed in the open at [github.com/dotnet/csharplang](https://github.com/dotnet/csharplang) and tried out as **preview** features before release. There is no committee with numbered stages like TC39: the C# language design team decides.

## 1.4 Checking support, `LangVersion`, polyfills

```xml
<PropertyGroup>
  <TargetFramework>net11.0</TargetFramework>   <!-- implies C# 15 -->
  <Nullable>enable</Nullable>
  <ImplicitUsings>enable</ImplicitUsings>
  <!-- <LangVersion>preview</LangVersion>      only to try unfinished features -->
</PropertyGroup>
```

- `#error version` in any file makes the compiler print its version and the language version in use.
- Do **not** set `LangVersion` to `latest`: the result depends on which SDK each machine has. A language version newer than the target's default is unsupported by Microsoft.
- C# features fall into three groups:

| Needs | Example | On an older target |
|---|---|---|
| Compiler only | pattern matching, raw strings | usually works |
| A library type | `init`, `required`, `Index`/`Range` | missing until you add the attribute type (the *PolySharp* package does this) |
| The runtime | `static abstract` interface members, Runtime Async | impossible |

> Mentor tip: in 2026 start new projects on `net10.0` if you want one long-lived target or `net11.0` if you want the newest features. Both are supported until the same date.

---

# TIER 1 — Must know (you'll use these every day)

## T1.1 Variables, `var`, `const`, and value vs reference types

**Purpose.** Every variable has a compile-time type. `var` lets the compiler *infer* it; it is not dynamic typing.

```csharp
int count = 3;                 // value type
var name = "Ada";              // inferred as string, fixed for ever
// name = 5;                   // ERROR CS0029: cannot convert int to string
const double TaxRate = 0.2;    // compile-time constant
long big = 1_000_000;          // digit separators
decimal price = 19.99m;        // m = decimal: use it for money
List<int> xs = new();          // target-typed new

Point a = new(1, 2);
Point b = a;                   // struct: COPIES the value
b.X = 99;
Console.WriteLine($"{a.X} {b.X}");     // 1 99

Box p = new() { X = 1 };
Box q = p;                     // class: copies the REFERENCE
q.X = 99;
Console.WriteLine($"{p.X} {q.X}");     // 99 99

struct Point(int x, int y) { public int X = x, Y = y; }
class Box { public int X; }
```

| Kind | Examples | Assignment copies | Default |
|---|---|---|---|
| Value type | `int`, `bool`, `decimal`, `DateTime`, `struct`, `enum` | the whole value | zeroed (`0`, `false`) |
| Reference type | `class`, `string`, arrays, `record`, delegates | the reference | `null` |

**Pitfalls.** `int / int` truncates: `5 / 2` is `2`; write `5 / 2.0`. Integer overflow **wraps silently** unless you use `checked`. `const` works only for compile-time values; use `static readonly` for anything else.

**Tip.** Use `var` when the type is obvious from the right side, an explicit type when it is not. Memory layout, boxing and the full type story are in guide [05](./05-csharp-type-system-and-oop-guide.md).

---

## T1.2 Strings: interpolation, raw strings, common operations

**Purpose.** Build text readably. Strings are **immutable**: every "change" makes a new one.

```csharp
string name = "Ada"; int n = 3; decimal total = 1234.5m;

Console.WriteLine($"Hello, {name}! {n} items, {(n > 1 ? "many" : "one")}"); // Hello, Ada! 3 items, many
Console.WriteLine(FormattableString.Invariant($"{total:N2}|{n:D3}|{name,6}|{name,-6}|")); // 1,234.50|003|   Ada|Ada   |
Console.WriteLine($"{new DateOnly(2026, 12, 24):yyyy-MM-dd}");               // 2026-12-24

string path = @"C:\temp\file.txt";          // verbatim: backslashes are literal

// Raw string (C# 11): no escaping at all; the closing quotes set the indentation
string json = $$"""
    {
      "name": "{{name}}",
      "count": {{n}}
    }
    """;                                     // $$ means {{ }} is the hole and { } is literal
Console.WriteLine(json);

Console.WriteLine(string.Join(", ", new[] { "a", "b" }));                    // a, b
Console.WriteLine("a,b,,c".Split(',', StringSplitOptions.RemoveEmptyEntries).Length); // 3
Console.WriteLine("Hello"[0] + " " + "Hello"[^1] + " " + "Hello"[1..3]);     // H o el
Console.WriteLine("ADA".Equals("ada", StringComparison.OrdinalIgnoreCase));  // True
Console.WriteLine(string.IsNullOrWhiteSpace("  "));                          // True
```

**How it works.** The compiler turns `$"..."` into a `DefaultInterpolatedStringHandler` or a `Concat` call, so it is efficient and does not box your ints. A library may supply its own handler and skip building text it won't use.

**Pitfalls.**
- Formatting uses the **current culture**. `1234.5` becomes `1.234,50` in German. For files, APIs and logs use `CultureInfo.InvariantCulture`.
- `+=` on a string in a loop is O(n²). Use `StringBuilder` or `string.Join`.
- Never build SQL with interpolation from user input. (EF Core's `FromSql($"...")` is safe because it turns the holes into parameters; `FromSqlRaw` with an interpolated string is not.)
- `ILogger`: write `log.LogInformation("Order {Id}", id)`, not `$"Order {id}"`, to keep structured data.

---

## T1.3 Control flow

```csharp
int score = 72;
if (score >= 50) Console.WriteLine("pass"); else Console.WriteLine("fail");   // pass

for (int i = 0; i < 3; i++) Console.Write(i + " ");      // 0 1 2
foreach (var c in "abc") Console.Write(c + " ");         // a b c
int k = 3;
while (k > 0) k--;
do { k++; } while (k < 2);
Console.WriteLine(k);                                    // 2

switch (score)                                           // switch STATEMENT
{
    case >= 90: Console.WriteLine("A"); break;
    case >= 70: Console.WriteLine("B"); break;           // B
    default:    Console.WriteLine("C"); break;
}

string grade = score switch { >= 90 => "A", >= 70 => "B", _ => "C" };  // switch EXPRESSION
Console.WriteLine(grade);                                // B

foreach (var (index, item) in new[] { "x", "y" }.Index())  // .NET 9
    Console.Write($"{index}:{item} ");                   // 0:x 1:y
```

**Pitfalls.** `if` needs a real `bool`: C# has no truthiness, so `if (count)` does not compile. Cases in a `switch` statement cannot fall through (the exception is stacking empty labels). Modifying a `List<T>` inside a `foreach` over it throws `InvalidOperationException`.

**Tip.** Prefer the switch *expression* when you are computing a value.

---

## T1.4 Methods and parameters

```csharp
using System.Diagnostics.CodeAnalysis;

Console.WriteLine(Add(1, 2));                          // 3
Console.WriteLine(Greet("Ada"));                       // Hello, Ada
Console.WriteLine(Greet(name: "Ada", greeting: "Hi")); // Hi, Ada   (named arguments)
Console.WriteLine(Sum(1, 2, 3));                       // 6

int x = 1;
Bump(ref x);
Console.WriteLine(x);                                  // 2

if (int.TryParse("42", out var parsed)) Console.WriteLine(parsed + 1);  // 43
Console.WriteLine(TryFind(9, out var found) ? found : "missing");       // missing

static int Add(int a, int b) => a + b;                             // expression body
static string Greet(string name, string greeting = "Hello") => $"{greeting}, {name}";
static int Sum(params ReadOnlySpan<int> nums)                      // params collections (C# 13)
{
    int t = 0;
    foreach (var n in nums) t += n;
    return t;
}
static void Bump(ref int n) => n++;                                // caller's variable changes
static bool TryFind(int id, [NotNullWhen(true)] out string? name)  // the Try pattern
{
    name = id == 1 ? "Ada" : null;
    return name is not null;
}
```

| Modifier | Meaning |
|---|---|
| (none) | pass a copy of the value (for classes: a copy of the reference) |
| `ref` | pass the variable itself; must be assigned before the call |
| `out` | an extra result; the method must assign it |
| `in` / `ref readonly` | pass by reference but read-only (large structs) |
| `params` | the caller may list items; must be last |

**Pitfalls.** "Objects are passed by reference" is wrong: the *reference* is passed **by value**. You can mutate the object, but `param = new()` does not affect the caller. Default values are compile-time constants baked into the **caller**; changing one in a library requires callers to recompile.

**Tip.** To return two or three values, prefer a tuple or a record over several `out` parameters. `Try...` methods are the exception.

---

## T1.5 Collections and collection expressions

**Purpose.** One literal syntax, `[...]`, for arrays, lists, spans and sets (C# 12).

```csharp
int[] arr = [1, 2, 3];
List<int> list = [.. arr, 4];                // .. is spread
HashSet<int> set = [1, 1, 2];                // 1, 2
ReadOnlySpan<int> span = [7, 8];             // no heap allocation
IReadOnlyList<string> none = [];             // empty

list.Add(5);
list.RemoveAll(n => n % 2 == 0);
Console.WriteLine(string.Join(",", list));   // 1,3,5
Console.WriteLine($"{arr[^1]} {arr[..2].Length} {set.Count} {span.Length} {none.Count}"); // 3 2 2 2 0

var stock = new Dictionary<string, int> { ["pen"] = 10, ["desk"] = 2 };
stock["lamp"] = 5;                           // add or overwrite
if (stock.TryGetValue("pen", out var qty)) Console.WriteLine(qty);       // 10
Console.WriteLine(stock.GetValueOrDefault("sofa"));                      // 0
foreach (var (key, value) in stock) Console.Write($"{key}={value} ");    // pen=10 desk=2 lamp=5
```

**How it works.** The compiler picks the best construction for the *target type*. That is why `var x = [1, 2];` does not compile: there is no target type. Spread copies elements (a **shallow** copy).

**Pitfalls.** `dict["missing"]` throws `KeyNotFoundException`; use `TryGetValue`. `dict.Add` throws on a duplicate key. Don't rely on `Dictionary` enumeration order.

**Tip.** Accept `IEnumerable<T>` or `IReadOnlyList<T>` in public APIs; return a concrete or read-only type. See [T2.16](#t216-choosing-a-collection) for which collection to use.

---

## T1.6 Properties, `init`, `required`, and the `field` keyword

**Purpose.** Expose data with control over who can set it, and when.

```csharp
var u = new User { Email = "  ADA@EXAMPLE.COM ", Name = "Ada" };
Console.WriteLine(u.Email);                 // ada@example.com
Console.WriteLine(u.Display);               // Ada <ada@example.com>
u.LoginCount++;
// u.Name = "Grace";                        // ERROR CS8852: init-only
// new User { Name = "Ada" };               // ERROR CS9035: required member Email must be set

class User
{
    public int LoginCount { get; set; }              // auto-property
    public required string Name { get; init; }       // must be set, only while creating (C# 11 / 9)

    public required string Email                     // field = the hidden backing field 🆕 C# 14
    {
        get;
        set => field = value.Trim().ToLowerInvariant();
    }

    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;  // read-only
    public string Display => $"{Name} <{Email}>";                      // computed on each read
}
```

**How it works.** A property is a pair of methods (`get_Name`, `set_Name`). `required` is a compile-time check on callers; `init` restricts the setter to object creation.

**Pitfalls.** `public List<X> Items { get; } = [];` and `public List<X> Items => [];` look alike, but the second creates a **new list on every read**. `required` guarantees the property was *assigned*, not that the value is sensible. If an existing class has a member called `field`, C# 14 treats `field` inside an accessor as the keyword: write `this.field` or `@field`.

---

## T1.7 Primary constructors

**Purpose.** Remove the "declare field, declare parameter, assign field" boilerplate, above all for dependency injection (C# 12 for classes and structs).

```csharp
var svc = new OrderService(new Clock());
Console.WriteLine(svc.Stamp(7));     // Order 7 @ 2026

class Clock { public int Year => 2026; }

class OrderService(Clock clock)      // parameters are in scope in the whole class body
{
    public string Stamp(int id) => $"Order {id} @ {clock.Year}";
}
```

**How it works.** If a member uses the parameter, the compiler captures it in a hidden **mutable** field. If only initialisers use it, nothing is stored.

**Pitfalls.**
- In a class these are *parameters*, not public properties. (In a `record`, they do become properties.)
- They are not `readonly`: any method can assign to `clock`. For a guarantee write `private readonly Clock _clock = clock;` and use only `_clock`.
- Using both `clock` in a method *and* a field initialised from it stores the value twice (warning CS9124).

---

## T1.8 Records and `with`

**Purpose.** Data types where two objects with equal contents *are* equal, plus easy immutable updates.

```csharp
var a = new Money(10, "EUR");
var b = new Money(10, "EUR");
Console.WriteLine(a == b);                 // True   (value equality)
Console.WriteLine(ReferenceEquals(a, b));  // False
Console.WriteLine(a);                      // Money { Amount = 10, Currency = EUR }

var c = a with { Amount = 25 };            // copy, then change
Console.WriteLine($"{a.Amount} {c.Amount}"); // 10 25
var (amount, currency) = c;                // deconstruct
Console.WriteLine($"{amount}{currency}");  // 25EUR

var t1 = new Cart(["pen"]);
var t2 = new Cart(["pen"]);
Console.WriteLine(t1 == t2);               // False! List<T> compares by reference

public record Money(decimal Amount, string Currency);        // record class (reference type)
public readonly record struct Size(int Width, int Height);   // value type
public record Cart(List<string> Items);
```

**How it works.** The compiler generates `Equals`, `GetHashCode`, `==`, `ToString`, `Deconstruct` and a copy method. `with` calls the copy method and then sets the `init` properties.

**Pitfalls.** `with` is **shallow**: nested lists are shared. Records with collection members do not compare by content. A plain `record struct` has *settable* properties; write `readonly record struct`. Don't use records as EF Core **entities** (EF tracks by identity); use them for DTOs, commands and value objects.

**Tip.** Default choice: `record` for data you pass around, `class` for things with identity or behaviour.

---

## T1.9 Pattern matching

**Purpose.** Test the *shape* of a value and pull pieces out in one step.

```csharp
object o = "hello";
if (o is string { Length: > 3 } s) Console.WriteLine(s.ToUpper());    // HELLO
if (o is not int) Console.WriteLine("not an int");                    // not an int

Console.WriteLine(Shipping(new Order(1, "Ada", 120m, true)));   // free
Console.WriteLine(Shipping(new Order(2, "Bob", 20m, true)));    // 5.00
Console.WriteLine(Shipping(new Order(3, "Cy", 20m, false)));    // on hold
Console.WriteLine(Shipping(null));                              // no order

Console.WriteLine(Describe([]));                // empty
Console.WriteLine(Describe([5]));               // one: 5
Console.WriteLine(Describe([1, 2, 3, 9]));      // 1 .. 9, middle 2

Console.WriteLine((true, 3) switch              // tuple pattern
{
    (true, > 2) => "big and active",            // big and active
    (true, _)   => "active",
    _           => "inactive"
});

static string Shipping(Order? order) => order switch
{
    null                            => "no order",
    { Paid: false }                 => "on hold",       // property pattern
    { Total: >= 100 }               => "free",          // relational
    { Customer: "Ada" or "Grace" }  => "vip",           // logical
    { Total: var t } when t % 7 == 0 => "lucky",        // guard
    _                               => "5.00"
};

static string Describe(int[] xs) => xs switch   // list patterns (C# 11)
{
    []                      => "empty",
    [var only]              => $"one: {only}",
    [var first, .. var mid, var last] => $"{first} .. {last}, middle {mid.Length}"
};
```

**How it works.** Arms are tested top to bottom (the compiler merges them into an efficient decision tree). If no arm matches at run time you get `SwitchExpressionException`; the compiler warns (CS8509) when it can see a gap.

**Pitfalls.** `x is not 1 or 2` means `(not 1) or 2`; you almost certainly want `x is not (1 or 2)`. Constants only: `case someVariable:` is not allowed, so use `when`. For enums, `_ => throw` is needed because an enum can hold unnamed values.

**Tip.** Prefer `x is null` to `x == null` (it ignores overloaded operators). For *exhaustive* switches without `_`, see unions in [T3.1](#t31-union-types--c-15).

---

## T1.10 Null operators

```csharp
Customer? c = null;
Console.WriteLine(c?.Address?.City ?? "unknown");   // unknown
Console.WriteLine(c?.Name.Length is null);          // True: the result is int?, not int

string? nick = null;
nick ??= "anon";                                    // assign only if null
Console.WriteLine(nick);                            // anon

c?.Name = "Ada";                                    // null-conditional assignment 🆕 C# 14 (no-op here)
c = new Customer();
c?.Name = "Ada";
Console.WriteLine(c?.Name);                         // Ada

int? maybe = null;                                  // Nullable<int>
Console.WriteLine(maybe.GetValueOrDefault(7) + (maybe ?? 1));   // 8

string? Find() => "x";
string sure = Find()!;                              // ! silences the compiler; NO runtime check
Console.WriteLine(sure);                            // x

class Customer { public string Name { get; set; } = ""; public Address? Address { get; set; } }
class Address { public string City { get; set; } = ""; }
```

| Operator | Meaning |
|---|---|
| `a?.B`, `a?[i]` | null if `a` is null; the whole rest of the chain is skipped |
| `a ?? b` | `b` if `a` is null |
| `a ??= b` | assign if null |
| `a?.B = v` 🆕 C# 14 | assign only if `a` is not null (`v` isn't evaluated otherwise) |
| `a!` | "trust me, compiler" |

**Pitfalls.** `string?` (nullable reference type) is compile-time advice; `int?` is a real different type, `Nullable<int>`. Overusing `?.` hides bugs: if null is impossible, let it fail loudly. How nullable analysis works is covered in guide 05.

---

## T1.11 Exceptions

**Purpose.** Signal that a method cannot do what its name promises, without checking return codes everywhere.

```csharp
try
{
    Withdraw(100, 500);
}
catch (InsufficientFundsException ex) when (ex.Missing > 100)   // exception filter
{
    Console.WriteLine($"Short by {ex.Missing}");                // Short by 400
}
catch (Exception ex)                                            // general last
{
    Console.WriteLine($"Unexpected: {ex.Message}");
    throw;                                                      // rethrow, keeps the stack trace
}
finally
{
    Console.WriteLine("always runs");                           // always runs
}

try { Withdraw(100, -1); }
catch (ArgumentOutOfRangeException ex) { Console.WriteLine(ex.ParamName); }   // amount

static void Withdraw(decimal balance, decimal amount)
{
    ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);  // guard helpers
    if (amount > balance) throw new InsufficientFundsException(amount - balance);
}

class InsufficientFundsException(decimal missing) : Exception($"Missing {missing}")
{
    public decimal Missing { get; } = missing;
}
```

**How it works.** The runtime looks up the stack for a matching `catch` (evaluating `when` filters *before* unwinding), then runs `finally` blocks on the way.

**Pitfalls.**
- `throw ex;` **resets the stack trace**; use `throw;`. To wrap, pass the original: `new MyException("...", ex)`.
- An empty `catch { }` hides bugs. Catch only what you can handle.
- Exceptions are slow (microseconds, not nanoseconds). For expected failures use `TryParse`-style methods or a result union.

**Tip.** In ASP.NET Core, let exceptions bubble up to one central handler (guide 06) instead of wrapping each endpoint in `try/catch`.

---

## T1.12 `using` and `IDisposable`

**Purpose.** The GC frees *memory*, but not promptly, and it knows nothing about files, sockets or database connections. `IDisposable` releases them **now**.

```csharp
Demo();
// open A / open B / working / close B / close A

static void Demo()
{
    using var a = new Resource("A");      // disposed at the end of the enclosing scope
    using (var b = new Resource("B"))     // disposed at the end of this block
    {
        Console.WriteLine("working");
    }
}

sealed class Resource : IDisposable
{
    private readonly string _name;
    public Resource(string name) { _name = name; Console.WriteLine($"open {name}"); }
    public void Dispose() => Console.WriteLine($"close {_name}");
}
```

**How it works.** `using` compiles to `try { ... } finally { x?.Dispose(); }`, so it runs even if an exception is thrown. Several `using var` declarations are disposed in **reverse** order.

**Pitfalls.** Don't dispose what you don't own: objects injected by DI are disposed by the container. Don't create and dispose an `HttpClient` per call (socket exhaustion); use `IHttpClientFactory`. Returning an object from inside its own `using` hands out a dead object.

**Tip.** If your class owns disposable fields, implement `IDisposable` and dispose them. You need a finalizer only when holding a raw OS handle, and `SafeHandle` already covers that.

---

## T1.13 LINQ basics

**Purpose.** Declarative queries over any sequence: say *what* you want, not how to loop.

| Method | Returns | Use for | JS equivalent |
|---|---|---|---|
| `Select` | sequence | transform each item | `map` |
| `Where` | sequence | keep matches | `filter` |
| `SelectMany` | flattened sequence | nested lists | `flatMap` |
| `Aggregate` | one value | fold | `reduce` |
| `First` / `FirstOrDefault` | an item (throws / default) | first match | `find` |
| `Single` / `SingleOrDefault` | the *only* item (throws if more than one) | lookup by key | – |
| `Any` / `All` / `Contains` | `bool` | tests | `some` / `every` / `includes` |
| `OrderBy` / `ThenBy` / `Order` | ordered sequence | sort (stable) | `toSorted` |
| `Count` / `Sum` / `Average` / `Min` / `Max` | number | totals | – |
| `MinBy` / `MaxBy` | the item | cheapest, newest… | – |
| `Skip` / `Take` / `Chunk` | sequence | paging, batches | `slice` |
| `Distinct` / `DistinctBy` | sequence | dedupe | `new Set` |
| `ToList` / `ToArray` / `ToDictionary` / `ToHashSet` | collection | **run the query now** | – |

```csharp
var orders = Data.Orders;

var names = orders.Where(o => o.Paid)
                  .OrderByDescending(o => o.Total)
                  .Select(o => $"{o.Customer}:{o.Total}")
                  .ToList();
Console.WriteLine(string.Join(" ", names));                 // Ada:30 Ada:20

Console.WriteLine(orders.Sum(o => o.Total));                // 100
Console.WriteLine(orders.Any(o => !o.Paid));                // True
Console.WriteLine(orders.MaxBy(o => o.Total)!.Customer);    // Grace
Console.WriteLine(orders.FirstOrDefault(o => o.Id == 99) is null);  // True
Console.WriteLine(string.Join(",", orders.Select(o => o.Customer).Distinct()));  // Ada,Grace
Console.WriteLine(string.Join(" | ", Enumerable.Range(1, 5).Chunk(2).Select(c => string.Join(",", c)))); // 1,2 | 3,4 | 5

// Query syntax: same thing, compiled to the same method calls
var q = from o in orders
        where o.Paid
        orderby o.Total
        select o.Id;
Console.WriteLine(string.Join(",", q));                     // 1,3
```

**How it works.** These are extension methods on `IEnumerable<T>` taking lambdas. Most are **lazy** (see [T2.1](#t21-linq-deferred-execution)); the LINQ variables above are *queries*, not lists, until something enumerates them.

**Pitfalls.** `Average`, `Max` and `First` throw on an empty sequence of non-nullable values. Use `Any()` rather than `Count() > 0` when the source isn't a list. `Single` says "more than one is a bug", so use it on purpose.

---

## T1.14 `async` / `await`

**Purpose.** Wait for I/O (database, HTTP, disk) **without blocking a thread**. A blocked thread does nothing and costs memory; an awaiting method costs almost nothing, so a server can handle far more requests.

```csharp
var sw = System.Diagnostics.Stopwatch.StartNew();
var user = await GetUserAsync(1);                       // pauses THIS method, not the thread

Task<string> posts = LoadAsync("posts");                // both start now
Task<string> friends = LoadAsync("friends");
string[] both = await Task.WhenAll(posts, friends);     // wait for both

Console.WriteLine($"{user}: {string.Join("+", both)}"); // Ada: posts+friends

try { await FailAsync(); }
catch (InvalidOperationException ex) { Console.WriteLine(ex.Message); }  // boom

static async Task<string> GetUserAsync(int id)          // "returns a string, later"
{
    await Task.Delay(20);                               // stands in for I/O
    return id == 1 ? "Ada" : "?";
}
static async Task<string> LoadAsync(string what) { await Task.Delay(20); return what; }
static async Task FailAsync() { await Task.Yield(); throw new InvalidOperationException("boom"); }
```

| Return type | Meaning |
|---|---|
| `Task` | async "void": can be awaited, carries exceptions |
| `Task<T>` | async result |
| `ValueTask<T>` | optimisation, see [T3.6](#t36-valuetask) |
| `async void` | **event handlers only**, see [T2.13](#t213-blocking-deadlocks-async-void-configureawait) |

**How it works.** The method runs synchronously until the first `await` on something unfinished, then returns a `Task` to its caller. When the operation completes, the rest of the method is scheduled to continue, usually on a thread-pool thread.

**Pitfalls.**
- **Accidental sequential awaits.** `await A(); await B();` runs one after the other. If independent, start both, then `WhenAll`. (Not with one EF Core `DbContext`: it does not allow parallel operations.)
- Forgetting `await`: the call starts, nobody sees its exception, and your method carries on. Warning CS4014 catches some cases.
- `.Result` or `.Wait()` blocks a thread and may deadlock.
- `async` is not "run on another thread". For CPU-heavy work use `Task.Run`.

**Tip.** Async all the way: once one method is async, its callers should be too. Suffix names with `Async` and accept a `CancellationToken`.

---

## T1.15 Equality and comparison — fundamentals

```csharp
string s1 = "ada", s2 = new string("ada".ToCharArray());
Console.WriteLine(s1 == s2);                 // True: string overloads == to compare contents
Console.WriteLine((object)s1 == (object)s2); // False: == on object compares references!
Console.WriteLine(s1.Equals(s2));            // True: virtual, the string version runs

int[] a = [1, 2], b = [1, 2];
Console.WriteLine(a == b);                   // False
Console.WriteLine(a.SequenceEqual(b));       // True

Console.WriteLine(0.1 + 0.2 == 0.3);         // False (binary floating point)
Console.WriteLine(0.1m + 0.2m == 0.3m);      // True  (decimal)
Console.WriteLine(double.NaN == double.NaN); // False
```

**Rules.** `==` is chosen at **compile time** from the static types; `Equals` is virtual and chosen at run time. Classes compare by reference by default, structs and records by value. If you override `Equals`, override `GetHashCode` as well, or dictionaries and sets break. **Tip:** let `record` generate both.

---

## Check yourself: Tier 1

Answer aloud before opening. If you miss more than two, reread the sections in brackets.

1. You pass a `List<int>` to a method that calls `Add`, then sets the parameter to `new()`. What does the caller see? (T1.4)
2. When would you choose `record` over `class`, and when is that a mistake? (T1.8)
3. What is the difference between `required` and `init`? (T1.6)
4. Why is `10.0 / 4` different from `10 / 4`? (T1.1)
5. Why is `throw;` better than `throw ex;`? (T1.11)
6. Two awaits on independent calls take 2 seconds in total. How do you get to 1? (T1.14)
7. `First`, `Single` or `FirstOrDefault` for "load the user with this id"? (T1.13)
8. Why does C# have `using` when it has a garbage collector? (T1.12)

<details><summary>Answers</summary>

1. The added item, but not the replacement. The reference was copied: both point to one list until the parameter is pointed elsewhere.
2. For data defined by its contents (DTOs, money, commands). A mistake for things with identity that change over time, such as EF entities: two orders with equal fields are not the same order.
3. `required`: the caller *must* set it. `init`: nobody can set it *after* creation. Different questions, often combined.
4. The operand types choose the operation. Two ints give integer division, `2`; one double gives `2.5`.
5. It keeps the original stack trace, which is where the bug is.
6. Start both, then `await Task.WhenAll(a, b)`.
7. `Single` or `SingleOrDefault` states that duplicates are a bug. Use the `OrDefault` form if "not found" is a normal outcome. `First` would silently hide duplicates.
8. The GC manages memory, on its own schedule. A connection or file must be released *now*, because others are waiting for it.

</details>

---

# TIER 2 — Important (you'll meet these often)

## T2.1 LINQ deferred execution

**Purpose.** A LINQ query is a *recipe*. Nothing runs until you enumerate it, and it runs **again each time** you do.

```csharp
var nums = new List<int> { 1, 2, 3 };
int calls = 0;
var query = nums.Where(n => { calls++; return n > 1; });   // nothing has run yet
Console.WriteLine(calls);                                  // 0

nums.Add(4);                                               // the query will see this
Console.WriteLine(query.Count());                          // 3  (2, 3, 4)
Console.WriteLine(query.Count());                          // 3
Console.WriteLine(calls);                                  // 8  -> the filter ran twice over 4 items

var snapshot = query.ToList();                             // run once, keep the result
nums.Clear();
Console.WriteLine($"{snapshot.Count} {query.Count()}");    // 3 0

// Items flow one at a time through the whole chain, not stage by stage
foreach (var x in Trace([1, 2, 3], "A").Where(n => n > 1).Take(1)) Console.WriteLine($"got {x}");
// A1 / A2 / got 2          (3 is never read)

static IEnumerable<int> Trace(int[] src, string tag)
{
    foreach (var n in src) { Console.WriteLine($"{tag}{n}"); yield return n; }
}
```

| Kind | Operators | Behaviour |
|---|---|---|
| Deferred, streaming | `Where`, `Select`, `Take`, `SelectMany`, `Concat` | one item at a time |
| Deferred, buffering | `OrderBy`, `GroupBy`, `Reverse` | reads **all** input on the first `MoveNext` |
| Immediate | `ToList`, `Count`, `First`, `Sum`, `Any` | runs now |

**Pitfalls.** Multiple enumeration (analyzer CA1851): with a database source that is multiple SQL queries. Returning a lazy query over a disposed `DbContext` or file throws later, far from the cause. Exceptions in your lambda surface where you *enumerate*, not where you wrote the query.

**Tip.** `ToList()` once, at the boundary, when you need the result more than once. Don't sprinkle it between every step.

---

## T2.2 `IEnumerable<T>` vs `IQueryable<T>`

**Purpose.** The same LINQ syntax can run in memory or be **translated** to SQL. Which one happens depends on the static type of the source.

```csharp
using System.Linq.Expressions;

Func<Order, bool>             code = o => o.Total > 25;   // compiled IL: can only be CALLED
Expression<Func<Order, bool>> tree = o => o.Total > 25;   // data: can be READ and translated

Console.WriteLine(code(Data.Orders[0]));                  // False
Console.WriteLine(tree.Body.NodeType);                    // GreaterThan
Console.WriteLine(tree.Parameters[0].Name);               // o

IQueryable<Order> q = Data.Orders.AsQueryable().Where(o => o.Total > 25);  // builds a bigger tree
Console.WriteLine(q.Count());                             // 2  (the provider runs it here)
```

| | `IEnumerable<T>` | `IQueryable<T>` |
|---|---|---|
| Lambda becomes | a delegate (`Func`) | an expression tree |
| Executed by | your process | the provider (EF Core → SQL) |
| Filtering a million rows | loads them all, then filters | `WHERE` in the database |
| Any C# method allowed? | yes | only what the provider can translate |

```cs
// fragment: db is an EF Core DbContext
var good = await db.Orders.Where(o => o.Total > 25).ToListAsync();        // SELECT ... WHERE Total > 25

IEnumerable<Order> all = db.Orders;                                       // static type changed!
var bad = all.Where(o => o.Total > 25).ToList();                          // SELECT * — filters in memory

var boom = await db.Orders.Where(o => MyHelper(o)).ToListAsync();         // InvalidOperationException: could not be translated
```

**Pitfalls.** `AsEnumerable()`, `ToList()` or a method returning `IEnumerable<T>` in the middle of the chain silently moves the rest to memory. **Tip.** Filter, project (`Select` only the columns you need) and page *before* `ToListAsync()`. EF Core basics are in guide [06](./06-aspnetcore-guide.md).

---

## T2.3 `GroupBy`, `ToLookup`, `CountBy`, `AggregateBy`

```csharp
var orders = Data.Orders;

foreach (var g in orders.GroupBy(o => o.Customer))            // IGrouping<string, Order>: a key + its items
    Console.WriteLine($"{g.Key}: {g.Count()} orders, {g.Sum(o => o.Total)}");
// Ada: 2 orders, 50
// Grace: 1 orders, 50

ILookup<string, Order> byCustomer = orders.ToLookup(o => o.Customer);   // immediate, indexable
Console.WriteLine(byCustomer["Ada"].Count());                 // 2
Console.WriteLine(byCustomer["Nobody"].Count());              // 0  (no exception)

foreach (var (customer, n) in orders.CountBy(o => o.Customer))          // .NET 9
    Console.Write($"{customer}={n} ");                        // Ada=2 Grace=1
Console.WriteLine();
foreach (var (customer, total) in orders.AggregateBy(o => o.Customer, 0m, (sum, o) => sum + o.Total))  // .NET 9
    Console.Write($"{customer}={total} ");                    // Ada=50 Grace=50
```

**How it works.** `GroupBy` buffers every item in groups. `CountBy` and `AggregateBy` keep only the running result per key, so they allocate much less.

**Pitfalls.** To group by several values use a tuple or anonymous type: `GroupBy(o => (o.Customer, o.Paid))` (use an anonymous type with EF Core). In EF Core, group followed by an aggregate becomes SQL `GROUP BY`; asking for the group's *items* is a different and heavier query.

---

## T2.4 Joins

```csharp
var customers = new[] { new Customer(1, "Ada"), new Customer(2, "Grace"), new Customer(3, "Linus") };
var orders = new[] { new Sale(1, 20m), new Sale(1, 30m), new Sale(2, 50m), new Sale(9, 5m) };

// INNER: only matches. Tuple overload 🆕 .NET 11: no result selector needed
foreach (var (c, s) in customers.Join(orders, c => c.Id, s => s.CustomerId))
    Console.Write($"{c.Name}:{s.Total} ");                    // Ada:20 Ada:30 Grace:50
Console.WriteLine();

// LEFT: every customer, null when there is no order 🆕 .NET 10
var left = customers.LeftJoin(orders, c => c.Id, s => s.CustomerId,
                              (c, s) => $"{c.Name}:{s?.Total.ToString() ?? "none"}");
Console.WriteLine(string.Join(" ", left));                    // Ada:20 Ada:30 Grace:50 Linus:none

// FULL: everything from both sides 🆕 .NET 11
var full = customers.FullJoin(orders, c => c.Id, s => s.CustomerId,
                              (c, s) => $"{c?.Name ?? "?"}:{s?.Total.ToString() ?? "none"}");
Console.WriteLine(string.Join(" ", full));                    // Ada:20 Ada:30 Grace:50 Linus:none ?:5

// GROUP JOIN: each customer with a list of their orders
var grouped = customers.GroupJoin(orders, c => c.Id, s => s.CustomerId,
                                  (c, own) => $"{c.Name}={own.Sum(s => s.Total)}");
Console.WriteLine(string.Join(" ", grouped));                 // Ada=50 Grace=50 Linus=0

record Customer(int Id, string Name);
record Sale(int CustomerId, decimal Total);
```

**The old left join**, which you will see in all code written before .NET 10:

```cs
// fragment
var old = from c in customers
          join s in orders on c.Id equals s.CustomerId into g
          from s in g.DefaultIfEmpty()
          select new { c.Name, Total = s?.Total };
```

**Pitfalls.** For value-type elements the "missing" side is `default` (`0`), not null, so you cannot tell "no match" from a real zero. **Tip.** In EF Core you rarely write joins: navigation properties (`o.Customer.Name`) generate them.

---

## T2.5 Other newer LINQ operators

```csharp
int[] xs = [5, 3, 8, 3];
Console.WriteLine(string.Join(",", xs.Order()));                    // 3,3,5,8    (.NET 7)
Console.WriteLine(string.Join(",", xs.DistinctBy(n => n % 5)));     // 5,3        (.NET 6)
Console.WriteLine(string.Join(",", xs.Take(1..3)));                 // 3,8        (.NET 6)
Console.WriteLine(string.Join(",", xs.TakeLast(2)));                // 8,3
Console.WriteLine(xs.ElementAt(^1));                                // 3
Console.WriteLine(xs.FirstOrDefault(n => n > 100, -1));             // -1         (.NET 6)
Console.WriteLine(xs.TryGetNonEnumeratedCount(out var n) ? n : -1); // 4: known without looping
foreach (var (a, b) in xs.Zip(["w", "x"])) Console.Write($"{a}{b} ");  // 5w 3x
Console.WriteLine(xs.Shuffle().Count());                            // 4          🆕 .NET 10
Console.WriteLine(new[] { 1, 2, 3, 4 }.Aggregate(1, (acc, v) => acc * v));  // 24
```

**Tip.** `UnionBy`, `ExceptBy` and `IntersectBy` also exist: they compare by a key, so you no longer need a custom `IEqualityComparer<T>`.

---

## T2.6 Lambdas, closures and the classic loop bug

**Purpose.** A lambda can use variables from the method around it; the variable is **captured**, not its value.

```csharp
Func<int, int> twice = x => x * 2;
Action<string> log = m => Console.WriteLine(m);
var add = (int a, int b = 10) => a + b;            // natural type; default parameter (C# 12)
log($"{twice(4)} {add(1)}");                       // 8 11

// closure: private state
Func<int> MakeCounter() { int n = 0; return () => ++n; }
var next = MakeCounter();
next(); Console.WriteLine(next());                 // 2

// the loop bug
var fs = new List<Func<int>>();
for (int i = 0; i < 3; i++) fs.Add(() => i);
Console.WriteLine(string.Join(" ", fs.Select(f => f())));   // 3 3 3  <- one shared i

fs.Clear();
for (int i = 0; i < 3; i++) { int copy = i; fs.Add(() => copy); }
Console.WriteLine(string.Join(" ", fs.Select(f => f())));   // 0 1 2

fs.Clear();
foreach (var i in new[] { 0, 1, 2 }) fs.Add(() => i);
Console.WriteLine(string.Join(" ", fs.Select(f => f())));   // 0 1 2  <- foreach: fresh variable each time

Func<int, int> pure = static x => x + 1;           // static: capturing is a compile error
Console.WriteLine(pure(1));                        // 2
```

**How it works.** The compiler moves captured variables into a hidden class, and the lambda becomes a method on it. That means one allocation per scope and a longer lifetime for whatever is captured.

**Pitfall for JS developers.** JS `let` gives a fresh binding per `for` iteration; C# `for` does **not**. Only `foreach` does.

---

## T2.7 Tuples and deconstruction

```csharp
var (min, max) = MinMax([3, 1, 2]);
Console.WriteLine($"{min} {max}");            // 1 3

(string Name, int Age) p = ("Ada", 36);
Console.WriteLine(p.Name + p.Item2);          // Ada36   (names are compile-time aliases)
Console.WriteLine(p == ("Ada", 36));          // True    (compares element by element)

int a = 1, b = 2;
(a, b) = (b, a);                              // swap
var (_, age) = p;                             // discard what you don't need
Console.WriteLine($"{a}{b} {age}");           // 21 36

var seen = new HashSet<(int Row, int Col)> { (1, 2) };   // cheap composite key
Console.WriteLine(seen.Contains((1, 2)));     // True

static (int Min, int Max) MinMax(int[] xs) => (xs.Min(), xs.Max());
```

**Pitfalls.** `System.Text.Json` ignores the fields of a `ValueTuple` by default, so a tuple returned from an API endpoint serialises as `{}`. **Tip.** Tuples are for private and local use; when the shape crosses a public boundary, give it a name with a `record`.

---

## T2.8 Local functions

**Purpose.** A helper that only one method needs, declared inside it.

```csharp
Console.WriteLine(Factorial(5));                    // 120
try { Positive([1, -1]); }
catch (ArgumentNullException) { }
Console.WriteLine(string.Join(",", Positive([1, -1, 2])));  // 1,2

static long Factorial(int n)
{
    ArgumentOutOfRangeException.ThrowIfNegative(n);
    return Go(n);
    static long Go(int k) => k <= 1 ? 1 : k * Go(k - 1);     // static: captures nothing
}

static IEnumerable<int> Positive(int[] xs)
{
    ArgumentNullException.ThrowIfNull(xs);          // runs immediately
    return Iterate();
    IEnumerable<int> Iterate() { foreach (var x in xs) if (x > 0) yield return x; }
}
```

**Compared with a lambda.** Local functions can be recursive, generic, `static`, and iterators; they can be called before they are declared; and a direct call does not allocate a delegate. The second example shows a classic use: *eager* argument checks around a *lazy* iterator.

---

## T2.9 Iterators: `IEnumerable<T>` and `yield`

**Purpose.** Produce a sequence one item at a time without building a list. The C# counterpart of JS generators.

```csharp
Console.WriteLine(string.Join(",", Fibonacci().Take(10)));   // 0,1,1,2,3,5,8,13,21,34

foreach (var x in UpTo(3)) Console.WriteLine(x);
// 1 / 2 / cleanup            (break also triggers finally)

static IEnumerable<long> Fibonacci()          // infinite: fine, because it is lazy
{
    long a = 0, b = 1;
    while (true) { yield return a; (a, b) = (b, a + b); }
}

static IEnumerable<int> UpTo(int n)
{
    try
    {
        for (int i = 1; i <= n; i++)
        {
            if (i == 3) yield break;          // stop early
            yield return i;
        }
    }
    finally { Console.WriteLine("cleanup"); }
}
```

**How it works.** `foreach` calls `GetEnumerator()`, then `MoveNext()` / `Current`, then `Dispose()`. The compiler turns a `yield` method into a **state machine** class: each `MoveNext` resumes just after the last `yield return`.

**Pitfalls.** Nothing in the method body runs until the first `MoveNext`, *including argument checks* (see T2.8). You cannot `yield return` inside a `try` that has a `catch`. Calling the method twice does the work twice.

---

## T2.10 How `async` really works — the state machine

```cs
// fragment: what you write
async Task<int> TotalAsync()
{
    var a = await GetAsync(1);
    var b = await GetAsync(2);
    return a + b;
}
```

```
What the compiler generates (simplified)

 struct TotalAsyncStateMachine {
   int state;  int a;  TaskAwaiter<int> awaiter;  AsyncTaskMethodBuilder<int> builder;

   void MoveNext() {
     state -1: start GetAsync(1)
               already complete?  yes -> keep going synchronously (no thread switch)
                                  no  -> state = 0; register MoveNext as continuation; RETURN
     state  0: a = result; start GetAsync(2) ... same again ...
     state  1: builder.SetResult(a + b)      // completes the Task the caller holds
     any exception -> builder.SetException(ex)
   }
 }
```

- **No thread is waiting** during real I/O. The operating system signals completion, and a pool thread runs `MoveNext`.
- Locals that live across an `await` become fields, and the struct is moved to the heap at the first *real* suspension. A method that never suspends is cheap.
- **Where does the rest run?** If a `SynchronizationContext` exists (WPF, WinForms, old ASP.NET) it is posted back there. Otherwise (**ASP.NET Core**, console) it runs on any thread-pool thread.

```csharp
Console.WriteLine("1 before");
var t = WorkAsync();                       // runs synchronously up to the first real await
Console.WriteLine("3 caller continues");
await t;
Console.WriteLine("5 done");

static async Task WorkAsync()
{
    Console.WriteLine("2 start");
    await Task.Delay(50);
    Console.WriteLine("4 after await");
}
// 1 before, 2 start, 3 caller continues, 4 after await, 5 done
```

**Compared with JS.** JS has one thread and an event loop, so code between awaits is never interrupted. In ASP.NET Core and console apps, continuations run in **parallel** on many threads, so shared state needs protection ([T2.15](#t215-locks-lock-semaphoreslim-interlocked)). .NET 11 can move this machinery into the runtime: see [T3.9](#t39-runtime-async--net-11).

---

## T2.11 `Task.WhenAll`, `WhenAny`, `WhenEach`

| Combinator | Completes when | On failure | JS equivalent |
|---|---|---|---|
| `Task.WhenAll` | **all** finished (even if one fails early) | `await` throws the *first* exception | `Promise.all` (which rejects at once) |
| `Task.WhenAny` | first **finished**, success or failure | returns the task; you must `await` it to see the error | `Promise.race` |
| `Task.WhenEach` (.NET 9) | an async stream in completion order | inspect each task | – |

```csharp
int[] r = await Task.WhenAll(GetAsync(1), GetAsync(2));
Console.WriteLine(r.Sum());                                 // 3

// every outcome (like allSettled)
Task<int>[] tasks = [GetAsync(1), FailAsync("x"), FailAsync("y")];
var all = Task.WhenAll(tasks);
try { await all; }
catch (Exception ex) { Console.WriteLine(ex.Message); }     // x        (only the first)
Console.WriteLine(all.Exception!.InnerExceptions.Count);    // 2        (all of them)
Console.WriteLine(tasks.Count(t => t.IsCompletedSuccessfully));  // 1

await foreach (var t in Task.WhenEach(GetAsync(300), GetAsync(5)))
    Console.WriteLine(await t);                             // 5 then 300

try { await GetAsync(5000).WaitAsync(TimeSpan.FromMilliseconds(50)); }   // timeout
catch (TimeoutException) { Console.WriteLine("too slow"); } // too slow

static async Task<int> GetAsync(int ms) { await Task.Delay(ms); return ms; }
static async Task<int> FailAsync(string m) { await Task.Yield(); throw new InvalidOperationException(m); }
```

**Pitfalls.** `WaitAsync` stops *waiting*, not the work; use a cancellation token to stop the work. `WhenAll` over 10,000 items starts 10,000 operations at once: limit it with [`Parallel.ForEachAsync`](#t38-parallelforeachasync). `list.ForEach(async x => ...)` creates `async void` lambdas that nobody waits for.

---

## T2.12 Cancellation

**Purpose.** Stop work nobody needs: the user closed the tab, a timeout passed, the app is shutting down. Cancellation is **cooperative**: a token is a flag that your code (and the BCL) must check.

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));   // cancel after 100 ms
try
{
    await CountAsync(1_000_000, cts.Token);
}
catch (OperationCanceledException)          // TaskCanceledException derives from it
{
    Console.WriteLine("cancelled");         // cancelled
}

// Combine the caller's token with your own timeout
static async Task<string> WithTimeoutAsync(CancellationToken caller)
{
    using var linked = CancellationTokenSource.CreateLinkedTokenSource(caller);
    linked.CancelAfter(TimeSpan.FromSeconds(5));
    await Task.Delay(1, linked.Token);
    return "ok";
}
Console.WriteLine(await WithTimeoutAsync(default));   // ok

static async Task CountAsync(int n, CancellationToken ct = default)
{
    for (int i = 0; i < n; i++)
    {
        ct.ThrowIfCancellationRequested();  // for CPU loops
        await Task.Delay(10, ct);           // pass it to EVERY async call you make
    }
}
```

**Rules.** Take `CancellationToken ct` as the last parameter and pass it on. In ASP.NET Core, add one to your endpoint and the framework binds it to "client disconnected". Don't log cancellation as an error. Dispose the `CancellationTokenSource`. Don't cancel in the middle of something that must complete (after charging a card).

---

## T2.13 Blocking, deadlocks, `async void`, `ConfigureAwait`

```cs
// fragment: WPF / WinForms / classic ASP.NET — DEADLOCK
void Button_Click(object s, EventArgs e)
{
    var text = LoadAsync().Result;     // 1. the UI thread blocks here, waiting for the task
}
async Task<string> LoadAsync()
{
    await Task.Delay(100);             // 2. the continuation wants the UI thread, which is blocked
    return "done";                     // 3. never reached
}
```

| Situation | What happens with `.Result` / `.Wait()` / `.GetAwaiter().GetResult()` |
|---|---|
| UI app, classic ASP.NET (has a `SynchronizationContext`) | **Deadlock**, as above |
| ASP.NET Core, console (no context) | No classic deadlock, but a thread is blocked. Under load the pool runs dry: **thread-pool starvation**, latency climbs, requests time out |

**`async void`**

```csharp
try { await GoodAsync(); }
catch (Exception ex) { Console.WriteLine($"caught {ex.Message}"); }   // caught good

// BadAsync();   // the exception could NOT be caught here: it would crash the process

static async Task GoodAsync() { await Task.Yield(); throw new Exception("good"); }
#pragma warning disable CS8321
static async void BadAsync() { await Task.Yield(); throw new Exception("bad"); }
```

An `async void` method can't be awaited, and its exceptions go to the context or thread pool and take the process down. Only use it for event handlers, with a `try/catch` around the whole body. Watch for *hidden* ones: passing an `async` lambda where an `Action` is expected.

**`ConfigureAwait(false)`** means "I don't need to come back to the original context".
- In **ASP.NET Core application code**: not needed, there is no context.
- In **library code** that UI apps may use: yes, on every `await`.
- In **UI code** that touches controls afterwards: no.

**Tip.** The fix for a deadlock is not sprinkling `ConfigureAwait(false)`; it is making the caller async too.

---

## T2.14 Async streams: `IAsyncEnumerable<T>`

**Purpose.** Many values over time, each needing an `await`: paged APIs, database rows, message feeds.

```csharp
using System.Runtime.CompilerServices;

await foreach (var item in PagesAsync()) Console.Write(item + " ");      // 1 2 3 4
Console.WriteLine();

// LINQ over async streams is built in 🆕 .NET 10 (System.Linq.AsyncEnumerable)
var even = await PagesAsync().Where(n => n % 2 == 0).Select(n => n * 10).ToListAsync();
Console.WriteLine(string.Join(",", even));                              // 20,40

static async IAsyncEnumerable<int> PagesAsync([EnumeratorCancellation] CancellationToken ct = default)
{
    for (int page = 1; page <= 2; page++)
    {
        int[] items = await FetchAsync(page, ct);     // one page in memory at a time
        foreach (var i in items) yield return i;
    }
}
static async Task<int[]> FetchAsync(int page, CancellationToken ct)
{
    await Task.Delay(5, ct);
    return page == 1 ? [1, 2] : [3, 4];
}
```

**How it works.** Like `yield`, but `MoveNextAsync` returns a `ValueTask<bool>`. `[EnumeratorCancellation]` connects the token given to `.WithCancellation(ct)`.

**Pitfalls.** Items are produced one at a time, in order; it is not parallel. Before .NET 10 the async LINQ operators came from the *System.Linq.Async* NuGet package. Keeping that package after upgrading can cause ambiguous-call errors: remove it. **Tip.** EF Core's `AsAsyncEnumerable()` streams rows instead of loading a whole table; minimal APIs can return an `IAsyncEnumerable<T>` directly.

---

## T2.15 Locks: `Lock`, `SemaphoreSlim`, `Interlocked`

**Purpose.** `count++` is read, add, write. Two threads can interleave and lose an update.

```csharp
int safe = 0, atomic = 0;
Lock gate = new();                                    // System.Threading.Lock (.NET 9 / C# 13)

Parallel.For(0, 10_000, _ =>
{
    lock (gate) { safe++; }                           // one thread at a time
    Interlocked.Increment(ref atomic);                // cheaper, for a single number
});
Console.WriteLine($"{safe} {atomic}");                // 10000 10000

// You cannot await inside lock. Use SemaphoreSlim as an async lock:
var sem = new SemaphoreSlim(1, 1);
int shared = 0;
await Task.WhenAll(Enumerable.Range(0, 50).Select(async _ =>
{
    await sem.WaitAsync();
    try { var old = shared; await Task.Yield(); shared = old + 1; }
    finally { sem.Release(); }
}));
Console.WriteLine(shared);                            // 50
```

**How it works.** With a `Lock` object, `lock` uses `Lock.EnterScope()`, which is faster than the old `Monitor` on any `object`.

**Pitfalls.** Converting a `Lock` to `object` falls back to `Monitor` and breaks the protection (warning CS9216). Never lock on `this`, a `Type` or a string. Taking two locks in different orders deadlocks. A lock protects one *process* only: with several web servers use the database or a distributed lock.

**Tip.** The best lock is no shared state. Next best: `ConcurrentDictionary`, `Channel<T>`, immutable data.

---

## T2.16 Choosing a collection

| Need | Use | Notes |
|---|---|---|
| Ordered, indexable | `List<T>` | `Contains` is O(n) |
| Fixed size | `T[]` | fastest |
| Key → value | `Dictionary<K,V>` | O(1) lookup |
| Key → value, keeps insertion order | `OrderedDictionary<K,V>` (.NET 9) | also indexable |
| Uniqueness, set maths | `HashSet<T>` | `UnionWith`, `IntersectWith` |
| Sorted keys | `SortedDictionary<K,V>` | O(log n) |
| FIFO / LIFO | `Queue<T>` / `Stack<T>` | |
| Next by priority | `PriorityQueue<T,P>` | lowest first |
| Many threads | `ConcurrentDictionary<K,V>` | `GetOrAdd`, `AddOrUpdate` |
| Producer / consumer | `Channel<T>` | [T3.7](#t37-channels) |
| Built once, read forever | `FrozenDictionary<K,V>` (.NET 8) | slow to build, fastest to read |
| Safe to share, "changed" by copying | `ImmutableList<T>`, `ImmutableArray<T>` | |

```csharp
using System.Collections.Frozen;

var pq = new PriorityQueue<string, int>([("low", 5), ("urgent", 1)]);
Console.WriteLine(pq.Dequeue());                                      // urgent

var rates = new Dictionary<string, decimal> { ["EUR"] = 1m, ["USD"] = 1.1m }.ToFrozenDictionary();
Console.WriteLine(rates["USD"]);                                      // 1.1

var hits = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
Parallel.For(0, 100, _ => hits.AddOrUpdate("home", 1, (_, n) => n + 1));
Console.WriteLine(hits["home"]);                                      // 100
```

**Pitfall.** `ConcurrentDictionary.GetOrAdd(key, factory)` can run the factory more than once under contention (only one result is kept).

---

## Check yourself: Tier 2

1. When does the code inside a `Where` lambda run, and how often? (T2.1)
2. A repository returns `IEnumerable<Order>` from EF Core. What is the hidden cost? (T2.2)
3. Why do `for` and `foreach` behave differently when a lambda captures the loop variable? (T2.6)
4. What does a thread do while `await httpClient.GetAsync()` is pending? (T2.10)
5. `WhenAll` threw one exception. Were there others, and how do you find out? (T2.11)
6. You cancel a token, and nothing happens. Name two possible reasons. (T2.12)
7. Why does `.Result` hurt even in ASP.NET Core, where it doesn't deadlock? (T2.13)
8. Your server has a `lock` around "check stock, then reserve". It still oversells. Why? (T2.15)

<details><summary>Answers</summary>

1. When something enumerates the query, once per item, and again for each new enumeration.
2. Every later `Where` or `Take` runs in memory after all rows were loaded.
3. `for` has one variable for the whole loop; `foreach` creates a new one per iteration.
4. Nothing for you: it went back to the pool and is serving other requests.
5. Keep the combined task in a variable and read `task.Exception!.InnerExceptions`.
6. The token was never passed on to the call that is waiting, or a CPU loop never checks it. (Or a `catch (Exception)` swallowed it.)
7. It holds a pool thread that does nothing. Under load the pool runs out and everything queues.
8. A lock protects one process. With two servers, or another app using the same database, you need a database constraint, a transaction or an atomic `UPDATE ... WHERE stock > 0`.

</details>

---

# TIER 3 — Advanced (expert territory)

## T3.1 Union types 🆕 C# 15

**Purpose.** "This value is *exactly one of* these types", with the compiler checking that you handled each one. TypeScript developers know this as `A | B`; C# finally has it, in a named form.

```csharp
Console.WriteLine(Show(Parse("42")));        // ok 42
Console.WriteLine(Show(Parse("abc")));       // error: 'abc' is not a number
Console.WriteLine(Parse("7").IsOk);          // True

ParseResult empty = default;
Console.WriteLine(empty is null);            // True  <- a default union holds nothing

static ParseResult Parse(string s) =>
    int.TryParse(s, out var n) ? n : new ParseError($"'{s}' is not a number");  // implicit conversions

static string Show(ParseResult r) => r switch   // no _ arm needed: all cases handled
{
    int n        => $"ok {n}",
    ParseError e => $"error: {e.Message}",
};

public record ParseError(string Message);

public union ParseResult(int, ParseError)       // may have a body with members
{
    public bool IsOk => Value is int;           // Value (object?) is generated
}
```

**How it works.** `union` compiles to a **struct** holding one `object?`, with a constructor and an implicit conversion per case type. Type patterns look at the *content*, not at the wrapper. If you add a third case later, every `switch` without it gets warning CS8509: that is the whole point.

**Pitfalls.**
- `default(ParseResult)` contains null and would throw `SwitchExpressionException` in `Show`. Add a `null =>` arm where default values (array elements, unset fields) can arrive.
- Prefer a `null` arm to `_`: a `_` arm swallows future cases and turns the check off.
- Value-type cases are **boxed**. For hot paths you can hand-write a union type with `[Union]` and a non-boxing layout.
- A union adds no equality operators or `ToString` of its own; call `.Value` to print the content.

**When to use which?** Unrelated existing types → **union**. A family of types that share a base → **closed hierarchy** (next).

---

## T3.2 Closed hierarchies 🆕 C# 15

**Purpose.** A base class whose direct subclasses are all known, so a `switch` over them can be exhaustive.

```csharp
GateState s = new Open(0.4);
Console.WriteLine(Describe(s));                 // open 40%
Console.WriteLine(Describe(new Closed()));      // closed

static string Describe(GateState g) => g switch
{
    Closed           => "closed",
    Open(var amount) => $"open {amount * 100:0}%",
};                                              // no warning, no _ arm

public closed record class GateState;           // implicitly abstract
public record class Closed : GateState;
public record class Open(double Amount) : GateState;
```

**Rules.** Only types in the **same assembly** can derive directly from a `closed` class. It cannot be combined with `abstract` (already implied), `sealed` or `static`. The rule is not transitive: an unsealed `Open` can still be subclassed elsewhere; mark it `sealed` or `closed` too if that matters.

**Before C# 15** people wrote an `abstract record` with a private constructor and nested cases, plus `_ => throw new UnreachableException()`. You will still see that everywhere. Domain modelling with these is in guide [05](./05-csharp-type-system-and-oop-guide.md).

---

## T3.3 Extension members 🆕 C# 14

**Purpose.** Add members to types you don't own. Classic extension *methods* date from C# 3; C# 14 adds **properties, static members and operators**, and C# 15 adds **indexers**.

```csharp
int[] xs = [1, 2, 3];
IEnumerable<int> seq = xs.Where(x => x > 1);

Console.WriteLine("hello world".Shout());         // HELLO WORLD!   (classic)
Console.WriteLine(seq.IsEmpty);                   // False          (extension property)
Console.WriteLine(seq[1]);                        // 3              (extension indexer 🆕 C# 15)
Console.WriteLine(TimeSpan.Zero.Describe());      // 00:00:00
Console.WriteLine(string.Repeat("ab", 3));        // ababab         (static extension on string)

public static class Extensions
{
    public static string Shout(this string s) => s.ToUpperInvariant() + "!";   // classic, still fine

    extension<T>(IEnumerable<T> source)           // receiver declared once for the whole block
    {
        public bool IsEmpty => !source.Any();
        public T this[int index] => source.ElementAt(index);
    }

    extension(TimeSpan t) { public string Describe() => t.ToString(); }

    extension(string)                             // no receiver name: static members only
    {
        public static string Repeat(string s, int n) => string.Concat(Enumerable.Repeat(s, n));
    }
}
```

**How it works.** The compiler still generates static methods; `seq.IsEmpty` becomes a static call. Nothing is added to the real type, so extensions can't reach private members or store state.

**Pitfalls.** A real instance member always wins over an extension. They work on `null` receivers (it is only a parameter). The `using` for the namespace must be present. **Tip.** Don't hide expensive work behind an extension property: `seq[1]` above is O(n).

---

## T3.4 Collection expression arguments 🆕 C# 15

```csharp
string[] src = ["Ada", "ADA", "Grace"];
HashSet<string> names = [with(StringComparer.OrdinalIgnoreCase), .. src];
Console.WriteLine(names.Count);                          // 2

List<int> big = [with(capacity: 1000), 1, 2, 3];
Console.WriteLine($"{big.Count} {big.Capacity}");        // 3 1000
```

`with(...)` must be the first element; its arguments go to the constructor (or factory method) of the target collection. Don't confuse it with the record `with` expression.

You can make your *own* type work with `[...]` by giving it a parameterless constructor and an `Add` method, or `[CollectionBuilder]` for immutable types.

---

## T3.5 Other recent items (C# 13–15)

```csharp
// Labeled break / continue 🆕 C# 15
int[][] grid = [[1, 2], [3, -1], [5, 6]];
outer: foreach (var row in grid)
{
    foreach (var cell in row)
    {
        if (cell < 0) break outer;                    // leaves BOTH loops
        Console.Write(cell + " ");                    // 1 2 3
    }
}
Console.WriteLine();

// Modifiers on untyped lambda parameters 🆕 C# 14
TryParser<int> tp = (text, out result) => int.TryParse(text, out result);
Console.WriteLine(tp("12", out var v) ? v : -1);      // 12

Console.WriteLine(nameof(List<>));                    // List   🆕 C# 14: unbound generic in nameof

// User-defined compound assignment 🆕 C# 14: mutate in place instead of allocating a new object
var acc = new Accumulator();
acc += 5; acc += 7;
Console.WriteLine(acc.Total);                         // 12

Console.WriteLine("\e[32mgreen\e[0m".Length);         // 14     (\e = escape character, C# 13)

delegate bool TryParser<T>(string text, out T result);
class Accumulator
{
    public int Total { get; private set; }
    public void operator +=(int n) => Total += n;
}
```

| Item | Version | One line |
|---|---|---|
| Implicit span conversions | 🆕 C# 14 | arrays convert to `Span<T>`/`ReadOnlySpan<T>` in more places, so span overloads get picked more often |
| Partial constructors and events | 🆕 C# 14 | for source generators (guide 05) |
| Static non-virtual interface members on old runtimes | 🆕 C# 15 | helper methods on interfaces for `net48` / `netstandard2.0` targets |
| Memory safety rules, `unsafe(expr)`, `safe` | **preview** in C# 15 | ⚠️ needs `LangVersion` `preview`; the design may change. Not tested here |

---

## T3.6 `ValueTask`

**Purpose.** `Task<T>` is a heap object. When a method usually finishes *synchronously* (a cache hit), `ValueTask<T>` avoids that allocation.

```csharp
var cache = new Cache();
Console.WriteLine(await cache.GetAsync(1));   // loaded 1   (slow path)
Console.WriteLine(await cache.GetAsync(1));   // loaded 1   (synchronous, no Task allocated)
Console.WriteLine(cache.Loads);               // 1

class Cache
{
    private readonly Dictionary<int, string> _items = [];
    public int Loads { get; private set; }

    public ValueTask<string> GetAsync(int id) =>
        _items.TryGetValue(id, out var hit) ? new(hit) : new(LoadAsync(id));

    private async Task<string> LoadAsync(int id)
    {
        await Task.Delay(5);
        Loads++;
        return _items[id] = $"loaded {id}";
    }
}
```

**Rules.** Await a `ValueTask` **exactly once**, straight away. Never await it twice, store it, call `.Result` before it completes, or hand it to `WhenAll` (convert first with `.AsTask()`). **Tip.** Default to `Task`. Use `ValueTask` when a profiler, or an interface such as `IAsyncDisposable`, asks for it.

---

## T3.7 Channels

**Purpose.** An async producer/consumer queue: one side writes, another reads, neither blocks a thread, and a **bounded** channel slows down a producer that is too fast (*backpressure*).

```csharp
using System.Threading.Channels;

var channel = Channel.CreateBounded<int>(capacity: 2);

var producer = Task.Run(async () =>
{
    for (int i = 1; i <= 5; i++) await channel.Writer.WriteAsync(i);   // waits when full
    channel.Writer.Complete();                                         // "no more items"
});

int sum = 0;
await foreach (var item in channel.Reader.ReadAllAsync()) sum += item; // ends after Complete()
await producer;                                                        // observe its exceptions
Console.WriteLine(sum);                                                // 15
```

**Pitfalls.** Forgetting `Complete()` leaves the reader waiting for ever. `CreateUnbounded` can eat all memory if consumers fall behind. **Tip.** In ASP.NET Core, a channel plus a `BackgroundService` is the standard small in-process job queue. Items are lost on restart, so use a real message broker when that matters.

---

## T3.8 `Parallel.ForEachAsync`

**Purpose.** Run async work over many items with a **limit** on how many run at once.

```csharp
int running = 0, peak = 0, done = 0;
object gate = new();

await Parallel.ForEachAsync(Enumerable.Range(1, 20),
    new ParallelOptions { MaxDegreeOfParallelism = 4 },
    async (id, ct) =>
    {
        lock (gate) { running++; peak = Math.Max(peak, running); }
        await Task.Delay(10, ct);                       // e.g. call an API
        lock (gate) { running--; done++; }
    });

Console.WriteLine($"{done} {peak <= 4}");               // 20 True
```

| Situation | Tool |
|---|---|
| A few independent async calls | `Task.WhenAll` |
| Hundreds of async calls, with a limit | `Parallel.ForEachAsync` |
| CPU-bound loop | `Parallel.For` / `Parallel.ForEach` |
| CPU-bound LINQ | `.AsParallel()` (PLINQ), after measuring |
| One heavy CPU job, keep the UI free | `Task.Run` |

**Pitfalls.** The body runs on several threads: protect shared state, and don't share one `DbContext`. `Parallel.ForEach` with an `async` lambda is a bug (`async void`). In web apps avoid parallel CPU work: it steals threads from other requests.

---

## T3.9 Runtime Async 🆕 .NET 11

**Purpose.** Since C# 5 the *compiler* has built the async state machine (T2.10). In .NET 11 the *runtime* can suspend and resume methods itself. Your source code does not change.

```xml
<PropertyGroup>
  <TargetFramework>net11.0</TargetFramework>
  <Features>runtime-async=on</Features>   <!-- opt in for your own code -->
</PropertyGroup>
```

- The .NET 11 libraries themselves are already compiled this way; **your** project is only if you opt in.
- Gains: fewer allocations in deep async call chains, cleaner live stack traces in debuggers and profilers, and code the JIT can inline.
- Semantics (`await` order, contexts, exceptions) are meant to stay the same, so everything in Tier 2 still applies.

**Tip.** Measure before and after on your own workload, as with every performance switch.

---

## T3.10 `Span<T>` and `Memory<T>`

**Purpose.** A `Span<T>` is a **window** (pointer + length) over existing memory: an array, part of a string, or the stack. Slicing it copies nothing.

```csharp
string line = "2026-12-24;Ada;42";
ReadOnlySpan<char> s = line;                       // no copy
int cut = s.LastIndexOf(';');
Console.WriteLine(int.Parse(s[(cut + 1)..]));      // 42, without creating the substring "42"

int[] data = [1, 2, 3, 4];
Span<int> middle = data.AsSpan(1, 2);
middle[0] = 99;                                    // writes through to the array
Console.WriteLine(string.Join(",", data));         // 1,99,3,4

foreach (Range r in s.Split(';'))                  // allocation-free split (.NET 9)
    Console.Write($"[{s[r]}]");                    // [2026-12-24][Ada][42]
Console.WriteLine();

long before = GC.GetAllocatedBytesForCurrentThread();
int total = SumCsv("10,20,30");
Console.WriteLine($"{total} {GC.GetAllocatedBytesForCurrentThread() - before} bytes");  // 60 0 bytes

static int SumCsv(ReadOnlySpan<char> text)
{
    int sum = 0;
    foreach (var r in text.Split(',')) sum += int.Parse(text[r]);
    return sum;
}
```

| | `Span<T>` | `Memory<T>` |
|---|---|---|
| Lives on | the stack only (`ref struct`) | anywhere |
| Usable across `await`, in a class field, captured by a lambda | no | **yes** |
| How to use | directly | call `.Span` where you need it |

**Pitfalls.** Text parsing in *your* app may not need this: reach for it in hot paths, after measuring. `ToString()` on a char span allocates a string. **Tip.** Accept `ReadOnlySpan<char>` in parsing helpers: callers can pass strings, slices or buffers.

---

## T3.11 `ref struct`, `stackalloc`, `ArrayPool`

```csharp
using System.Buffers;

Span<char> buffer = stackalloc char[16];              // on the stack: no GC at all
if (1234.TryFormat(buffer, out int written))
    Console.WriteLine(buffer[..written].ToString());  // 1234

byte[] rented = ArrayPool<byte>.Shared.Rent(1000);    // reuse big arrays
try { Console.WriteLine(rented.Length >= 1000); }     // True   (often larger than requested!)
finally { ArrayPool<byte>.Shared.Return(rented); }

var r = new LineReader("a\nb");
while (r.TryRead(out var l)) Console.Write($"<{l}>"); // <a><b>

ref struct LineReader(ReadOnlySpan<char> text)        // may hold spans; can never move to the heap
{
    private ReadOnlySpan<char> _rest = text;

    public bool TryRead(out ReadOnlySpan<char> line)
    {
        if (_rest.IsEmpty) { line = default; return false; }
        int i = _rest.IndexOf('\n');
        line = i < 0 ? _rest : _rest[..i];
        _rest = i < 0 ? default : _rest[(i + 1)..];
        return true;
    }
}
```

**How it works.** A `ref struct` must stay on the stack, so it can't be boxed, stored in a class field, captured by a lambda, or live across an `await` or `yield return`. Since C# 13 it may implement interfaces and be used as a generic argument where the parameter says `allows ref struct`.

**Pitfalls.** `stackalloc` with a size from user input can overflow the stack and kill the process. Cap it: `n <= 256 ? stackalloc byte[n] : new byte[n]`. Never use a rented array after returning it.

---

## T3.12 File-based apps 🆕 C# 14 / .NET 10

**Purpose.** Run one `.cs` file with no `.csproj`: scripts, experiments, small tools.

```cs
#!/usr/bin/env -S dotnet --
// fragment: hello.cs   (the #! line is optional and only matters on Linux/macOS)
#:property PublishAot=false
#:property Nullable=enable

Console.WriteLine($"Hello {(args.Length > 0 ? args[0] : "world")}");
```

```bash
dotnet run hello.cs -- Ada        # Hello Ada
dotnet hello.cs                   # shorthand
dotnet publish hello.cs           # a native executable by default (AOT)
dotnet project convert hello.cs   # outgrew one file? creates a folder with a .csproj
```

| Directive | Meaning |
|---|---|
| `#:package Name@1.2.3` | NuGet reference |
| `#:sdk Microsoft.NET.Sdk.Web` | use another SDK, e.g. for ASP.NET Core |
| `#:property Name=Value` | MSBuild property |
| `#:project ../Lib/Lib.csproj` | reference a project |
| `#:include helpers.cs` 🆕 | compile another file in (.NET 11, and .NET SDK 10.0.300+) |
| `#:ref ./library.cs` 🆕 .NET 11 | reference another file-based app or library, built separately |

**Pitfalls.** AOT settings are on by default, so reflection-based code can fail even under plain `dotnet run`. The most common case is `System.Text.Json` without a source-generated context; `#:property PublishAot=false` turns that off. If the folder contains a `.csproj`, `dotnet run hello.cs` runs *that project* and passes `hello.cs` as an argument; use `dotnet run --file hello.cs`.

---

## T3.13 `IAsyncDisposable` and the dispose pattern

```csharp
await using (var c = new Connection()) { Console.WriteLine("query"); }
// query / flushed and closed

sealed class Connection : IAsyncDisposable
{
    public async ValueTask DisposeAsync()
    {
        await Task.Delay(1);                       // flush buffers, close politely
        Console.WriteLine("flushed and closed");
    }
}
```

Use `await using` when closing needs I/O (streams, transactions, `DbContext`). If a type implements both interfaces, use `await using` in async code. The long `Dispose(bool disposing)` + `GC.SuppressFinalize` pattern is only for **unsealed classes** that may own unmanaged resources: make your class `sealed` and you don't need it.

---

## T3.14 Indexers, ranges and operator overloading

```csharp
var v = new Vec(1, 2) + new Vec(3, 4);
Console.WriteLine(v);                        // Vec { X = 4, Y = 6 }
Console.WriteLine(v[1]);                     // 6
Console.WriteLine((double)new Vec(3, 4));    // 5

int[] a = [0, 1, 2, 3, 4];
Index last = ^1; Range mid = 1..^1;
Console.WriteLine($"{a[last]} {string.Join(",", a[mid])}");   // 4 1,2,3

public readonly record struct Vec(double X, double Y)
{
    public static Vec operator +(Vec a, Vec b) => new(a.X + b.X, a.Y + b.Y);
    public static explicit operator double(Vec v) => Math.Sqrt(v.X * v.X + v.Y * v.Y);
    public double this[int i] => i switch { 0 => X, 1 => Y, _ => throw new IndexOutOfRangeException() };
}
```

**Pitfalls.** `array[1..3]` **copies**; `array.AsSpan()[1..3]` doesn't. Use `implicit` conversions only when nothing can be lost and nothing can fail. Overload operators only where the maths is obvious (money, vectors, dates).

---

## Check yourself: Tier 3

1. You need "success or one of three errors". Union or closed hierarchy? (T3.1, T3.2)
2. Why is a `_` arm on a union switch usually a bad idea? (T3.1)
3. When is `ValueTask` worth it, and what must you never do with it? (T3.6)
4. Why should a channel normally be bounded? (T3.7)
5. Why can't a `Span<T>` be a field of a class? (T3.10)
6. A colleague wants to rewrite a settings parser with `stackalloc` and spans. What do you ask? (T3.10)

<details><summary>Answers</summary>

1. Either works. Union if the types are unrelated or not yours; closed hierarchy if they share data or behaviour and you own them all.
2. When someone adds a case, the compiler stays silent and the new case falls into the default. You lose the main benefit.
3. When it usually completes synchronously on a hot path. Never await it twice.
4. Unbounded means a slow consumer turns into an out-of-memory crash much later, far from the cause.
5. It may point at the stack, and an object on the heap could outlive that memory.
6. "What did the profiler say?" If it runs once at startup, the readable version wins.

</details>

---

# TIER 4 — Old patterns you'll still see, and real gotchas

Short on purpose: recognise these in existing code; don't write them in new code.

| Pattern | What it is | Use instead |
|---|---|---|
| `ArrayList`, `Hashtable` | Non-generic collections: everything is `object`, boxing, casts | `List<T>`, `Dictionary<K,V>` |
| `Begin...`/`End...` (APM), `...Completed` events (EAP) | Async before `Task` | `async`/`await` |
| `BackgroundWorker`, `new Thread(...)` | Manual threads | `Task.Run`, `BackgroundService`, channels |
| `.Result`, `.Wait()`, `Task.Factory.StartNew` | Sync-over-async; `StartNew` returns `Task<Task>` for async lambdas | `await`, `Task.Run` |
| `lock (new object())` / `lock(this)` | Useless lock (new object each time) / anyone else can lock it | one private `Lock` field |
| `string.Format("{0}", x)`, `"a" + b` | Older formatting | `$"..."` |
| `if (x != null) x.Foo();` | Null check before a call | `x?.Foo()` |
| `is` followed by a cast, `as` + null check | Two-step type test | `if (o is Foo f)` |
| `delegate (int x) { return x * 2; }` | Anonymous methods (C# 2) | lambdas |
| `namespace X { ... }`, `class Program { static void Main }` | Extra nesting | file-scoped namespace, top-level statements |
| `DateTime.Now` | Local time, no offset, hard to test | `DateTimeOffset.UtcNow`, `TimeProvider`, `DateOnly` |
| `dynamic` | Type checks at run time | generics, patterns, `JsonElement` |
| `#region` in methods, `goto` | Hiding or jumping | smaller methods, labeled `break` 🆕 C# 15 |
| `BinaryFormatter` | Insecure serialiser, removed in .NET 9 | `System.Text.Json` |
| `ICloneable` | Doesn't say deep or shallow | `record` + `with`, or an explicit method |

## Gotchas worth memorising

```csharp
// Integer division and silent overflow
Console.WriteLine(5 / 2);                                       // 2
int max = int.MaxValue;
Console.WriteLine(unchecked(max + 1));                          // -2147483648 (the default at run time)
try { _ = checked(max + 1); } catch (OverflowException) { Console.WriteLine("overflow"); }  // overflow

// Banker's rounding
Console.WriteLine($"{Math.Round(2.5)} {Math.Round(3.5)}");      // 2 4
Console.WriteLine(Math.Round(2.5, MidpointRounding.AwayFromZero)); // 3

// DateTime is immutable: the result must be used
var d = new DateTime(2026, 1, 31);
d.AddDays(1);                                                   // does nothing useful
Console.WriteLine(d.AddMonths(1).ToString("yyyy-MM-dd"));       // 2026-02-28 (clamped)

// Structs are copied out of a list
var list = new List<P> { new() { X = 1 } };
// list[0].X = 5;                                               // ERROR CS1612: it would change a copy
var p = list[0]; p.X = 5;
Console.WriteLine(list[0].X);                                   // 1

// Field initialisers of a struct are skipped by default(T) and arrays
Console.WriteLine($"{new Q().N} {default(Q).N} {(new Q[1])[0].N}"); // 7 0 0

// Any int can be cast to an enum
Console.WriteLine((Level)42);                                   // 42
Console.WriteLine(Enum.IsDefined((Level)42));                   // False

// Virtual call in a constructor runs before the derived constructor body
new Derived();                                                  // name is ''

// + binds tighter than ??
int? n = null;
Console.WriteLine(1 + n ?? 10);                                 // 10  -> (1 + n) ?? 10

// All on an empty sequence is true
Console.WriteLine(Array.Empty<int>().All(x => x > 100));        // True

struct P { public int X; }
struct Q { public int N = 7; public Q() { } }
enum Level { Low, High }
class Base { public Base() => Show(); protected virtual void Show() { } }
class Derived : Base
{
    private readonly string _name = "";
    public Derived() => _name = "set";
    protected override void Show() => Console.WriteLine($"name is '{_name}'");
}
```

```cs
// fragment: disposed too early — the task is returned, the using block ends, THEN the read runs
Task<string> ReadBad(string path)
{
    using var r = new StreamReader(path);
    return r.ReadToEndAsync();            // ObjectDisposedException is possible
}
async Task<string> ReadGood(string path)
{
    using var r = new StreamReader(path);
    return await r.ReadToEndAsync();      // await inside the using
}
```

> Mentor tip: turn these into compiler messages. `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` plus `<AnalysisLevel>latest-recommended</AnalysisLevel>` catches many of them for free.

## Still in preview or under discussion

| Item | Idea | Status (check [csharplang](https://github.com/dotnet/csharplang) for changes) |
|---|---|---|
| New memory safety rules | `unsafe` marks real memory access; callers must opt in | Preview in C# 15 |
| `unsafe(expr)`, `safe` | part of the same work | Preview in C# 15 |

Mentor tip: don't ship production code on preview language features.

---

## Check yourself: Tier 4

1. You inherit a codebase full of `.Result`. Where do you start?
2. You find `catch { }` in old code. Do you just delete it?
3. Should you modernise old syntax whenever you see it?

<details><summary>Answers</summary>

1. At the I/O calls on the busiest path. Make the innermost method async and let `async` spread up to the entry point, one path per pull request. Converting half a path gives you the worst of both.
2. Not blindly: something may be failing every day. First log the exception, watch for a while, then handle the real cases and remove the rest.
3. Not in the same pull request as a behaviour change, because it buries the real difference. Do it separately, with an automated fix, in code that has tests or that you are changing anyway.

</details>

---

# Thinking like a senior C# developer

The tiers taught you what the language *can* do. This part is about judgement: what to choose, how things break, and how to find out why. Syntax will change again next November; most of this will not.

How to use it: for every drill, **write your answer down before opening it**. Being wrong on paper is what fixes the mental model. Nodding along to an answer does not.

## M1 Naming and readable code

Code is read many more times than it is written, often by someone tired, during an incident. So optimise for one question: **can a reader predict what this does without opening it?**

| Smell | Why it hurts | Better |
|---|---|---|
| `data`, `info`, `item`, `temp`, `result2` | says nothing about meaning | `unpaidOrders`, `retryDelay` |
| `Process()`, `Handle()`, `DoWork()` | the reader must open it | `CancelExpiredOrders()` |
| `GetUser()` that also creates one | the name lies, and lies cause bugs | `GetOrCreateUser()` |
| `int timeout` | seconds? milliseconds? | `TimeSpan timeout` (the type carries the unit) |
| `Send(order, true, false)` | nobody knows what `true` means | named arguments, or an enum |
| `if (!isNotReady)` | double negative | `if (isReady)` |
| a comment that says *what* | repeats the code and goes stale | better names; keep comments for *why* |

.NET conventions worth following without debate: `PascalCase` for types and members, `camelCase` for locals and parameters, `_camelCase` for private fields, an `I` prefix for interfaces, an `Async` suffix, `bool` names that read as a question (`IsPaid`, `HasStock`, `CanRefund`).

**Length follows scope.** `o` is fine in `orders.Where(o => o.Paid)`. It is not fine as a field.

**How to choose where to split a method.** Don't count lines. Split when you can give the piece an honest name that is *simpler than its body*. If the best name you find is `ProcessPart2`, the cut is in the wrong place. Experienced developers genuinely disagree about size: some want tiny methods everywhere, others prefer a longer method you can read top to bottom without jumping around. Both camps agree on the test, which is how much a reader must keep in their head at once.

**Principle that lasts:** a name is a promise. When behaviour and name drift apart, fix it the same day.

---

## M2 An exception strategy

Knowing `try`/`catch` is easy. Knowing *where not to write it* is the skill. Start by asking which kind of failure this is:

| Kind | Example | What to do |
|---|---|---|
| **Bug** | null where impossible, bad index, broken invariant | Don't catch. Let it fail loudly, log it at the top, fix the code |
| **Expected outcome** | wrong password, out of stock, invalid input | Not an exception. Return `bool Try...`, a nullable, or a union 🆕 C# 15 |
| **Environment, maybe temporary** | timeout, connection dropped | Retry a limited number of times *if the operation is safe to repeat*, then let it propagate |
| **Cancellation** | user left, shutdown | Let `OperationCanceledException` flow. It is not an error |

**Where to catch.** Only in places that can do something useful:

1. **At the boundary** (global handler in a web app, the loop of a background worker, `Main`): log once with the full exception and answer safely.
2. **Where you can recover**: retry, use a fallback the business has agreed to, skip one bad item in a batch.
3. **Where you can add meaning**: wrap a low-level error in one your callers understand, and pass the original as `innerException`.

Everywhere else, no `catch`. The methods in between rely on `using` and `finally` to clean up.

```csharp
// Boundary: one bad job must not stop the worker, but nothing is hidden
string[] jobs = ["1", "x", "3"];
foreach (var job in jobs)
{
    try { Console.WriteLine($"done {Run(job)}"); }
    catch (Exception ex) when (ex is not OperationCanceledException)
    {
        Console.WriteLine($"job '{job}' failed: {ex.Message} <- {ex.InnerException?.GetType().Name}");
    }
}
// done 10 / job 'x' failed: Job id 'x' is not valid <- FormatException / done 30

static int Run(string job)
{
    try { return int.Parse(job) * 10; }
    catch (FormatException ex) { throw new JobException($"Job id '{job}' is not valid", ex); }   // adds meaning
}

class JobException(string message, Exception inner) : Exception(message, inner);
```

**What goes wrong in production**

| Symptom | Likely cause | Fix |
|---|---|---|
| Data is missing, the log is empty | `catch { }` or `catch { return null; }` | remove it, or log and rethrow |
| The same error appears five times in the log | "log and rethrow" at every layer | log at the boundary only |
| The stack trace starts in the wrong method | `throw ex;` | `throw;` or wrap with an inner exception |
| Customer charged twice | retry around an operation that isn't idempotent | an idempotency key; retry only what is safe to repeat |
| Shutdown fills the log with errors | cancellation logged as failure | `when (ex is not OperationCanceledException)` |

**What experienced developers disagree on.** Exceptions or result types for business failures? Result types (`union PlaceOrderResult(Order, OutOfStock)`) make failure visible in the signature and force callers to decide, at the cost of passing results through every layer. Exceptions keep the main path clean but are invisible: nothing in a C# signature tells you what a method throws. A sensible default: **results for outcomes the caller is expected to handle, exceptions for everything else.** Then be consistent within one codebase.

**Principle that lasts:** fail fast, fail loudly, and handle errors where there is enough context to make a decision.

---

## M3 The LINQ mental model, with drills

Hold on to three sentences, and you can predict almost any query:

1. **A query is a recipe, not a result.** Building it runs nothing.
2. **The last operator pulls.** `ToList`, `First`, `foreach` ask for an item; the request travels *backwards* up the chain, and one item travels forwards.
3. **Recipes hold variables, not values.** They see the state of the world at the moment you enumerate.

```
foreach  --"next?"-->  Take(1)  --"next?"-->  Where  --"next?"-->  source
foreach  <---item----  Take(1)  <---item----  Where  <---item----  source
```

**Drill 1: what is printed?**

```csharp
var q = new List<int> { 1, 2, 3 }.Select(x => { Console.Write($"s{x} "); return x * 10; });
Console.Write("start ");
int first = q.First();
bool big = q.Any(x => x > 10);
Console.WriteLine($"| {first} {big}");
```

<details><summary>Answer</summary>

`start s1 s1 s2 | 10 True`

Nothing runs while the query is built. `First` pulls one item. `Any` starts **from the beginning again** (`s1`), then stops as soon as it finds a match (`s2`). Item 3 is never touched.

</details>

**Drill 2: which value of `factor` is used?**

```csharp
int factor = 2;
var scaled = new[] { 1, 2, 3 }.Select(x => x * factor);
factor = 10;
Console.WriteLine(scaled.Sum());
```

<details><summary>Answer</summary>

`60`. The lambda captured the *variable* `factor`, and the query ran in the last line, when it held 10.

</details>

**Drill 3: does the `catch` help?**

```csharp
IEnumerable<int> numbers = [];
try { numbers = new[] { "1", "x" }.Select(int.Parse); Console.WriteLine("parsed"); }
catch (FormatException) { Console.WriteLine("caught early"); }

try { foreach (var n in numbers) Console.WriteLine(n); }
catch (FormatException) { Console.WriteLine("caught late"); }
```

<details><summary>Answer</summary>

`parsed`, `1`, `caught late`. The first `try` protects only the *building* of the query. The error happens where it is enumerated. Put `.ToList()` inside the first `try` if that is where you want to deal with it.

</details>

**Drill 4: how many items does the source produce in each line?**

```csharp
Console.WriteLine(" " + Source().Where(x => x > 1).Take(1).Sum());
Console.WriteLine(" " + Source().OrderBy(x => x).Take(1).Sum());

static IEnumerable<int> Source()
{
    foreach (var x in new[] { 3, 1, 2 }) { Console.Write($"[{x}]"); yield return x; }
}
```

<details><summary>Answer</summary>

`[3] 3` and `[3][1][2] 1`. `Where` streams, so one item is enough. `OrderBy` cannot know the smallest until it has seen them all.

</details>

**When not to use LINQ.** When the lambda has side effects, when you need two results from one pass, when you want to stop half-way for several different reasons, or in a measured hot path. A plain `foreach` is not a failure of skill.

---

## M4 The async mental model, with drills

1. **Calling starts, awaiting waits.** `var t = DoAsync();` has already begun the work.
2. **Everything up to the first *incomplete* await runs on the caller, synchronously.**
3. **A `Task` is a receipt.** The result *and the exception* are inside. Throw the receipt away and you lose both.

**Drill 5: order of the letters?**

```csharp
Task t = F();
Console.Write("C ");
await t;
Console.WriteLine("D");

static async Task F()
{
    Console.Write("A ");
    await Task.CompletedTask;
    Console.Write("B ");
}
```

<details><summary>Answer</summary>

`A B C D`. The awaited task was already complete, so `F` never paused. `async` does not mean "later" and does not mean "on another thread". Replace `Task.CompletedTask` with `Task.Delay(100)` and you get `A C B D`.

</details>

**Drill 6: sequential or concurrent?**

```csharp
await Step("A", 200); await Step("B", 10);
Console.WriteLine();
var a = Step("A", 400); var b = Step("B", 10);
await a; await b;
Console.WriteLine();

static async Task Step(string name, int ms)
{
    Console.Write($"{name}-start ");
    await Task.Delay(ms);
    Console.Write($"{name}-end ");
}
```

<details><summary>Answer</summary>

```
A-start A-end B-start B-end
A-start B-start B-end A-end
```

In the second version both were **started** before either was awaited. The `await`s don't make it sequential; the position of the *calls* decides. (With several tasks prefer `await Task.WhenAll(a, b)`: if `a` fails in the version above, nobody ever looks at `b`.)

</details>

**Drill 7: where does each exception appear?**

```csharp
Task t1 = Eager(-1);
Console.WriteLine("got a task");
try { await t1; } catch (ArgumentException) { Console.WriteLine("thrown at await"); }

try { _ = NotAsync(-1); } catch (ArgumentException) { Console.WriteLine("thrown at call"); }

static async Task Eager(int n) { if (n < 0) throw new ArgumentException("n"); await Task.Yield(); }
static Task NotAsync(int n) { if (n < 0) throw new ArgumentException("n"); return Task.CompletedTask; }
```

<details><summary>Answer</summary>

`got a task`, `thrown at await`, `thrown at call`. In an `async` method *every* exception goes into the task, even one thrown on the first line. A method that merely returns a task throws directly.

</details>

**How to choose**

| Question | Answer |
|---|---|
| Is it waiting for I/O? | `await` the async API |
| Is it computing? | keep it synchronous; use `Task.Run` only to free a UI thread |
| Several independent waits? | start them all, then `WhenAll` |
| Very many? | limit them: `Parallel.ForEachAsync` |
| Is no async version available? | call the sync one honestly; wrapping it in `Task.Run` on a server only moves the blocked thread |

**When it fails in production.** Symptom: response times climb from milliseconds to seconds while CPU stays *low*. Investigate: `dotnet-counters monitor -n MyApp` shows a growing thread-pool queue and a slowly rising thread count; `dotnet-stack report -n MyApp` shows many threads stopped in the same `.Result` or `.Wait()`. Cause: sync-over-async, so the pool has no threads left to run continuations. Fix: make that call path async to the top. Prevent: treat `.Result` as a review blocker. The server side of this is in guide [06](./06-aspnetcore-guide.md).

**Principle that lasts:** every started operation needs an owner, someone who will wait for it, see its failure and be able to cancel it.

---

## M5 A debugging method that always works

Beginners change code until the symptom goes away. Professionals find out **why** first. The steps:

1. **Reproduce** it, as small and as reliably as you can. No reproduction means you can't tell whether you fixed it.
2. **Read** the whole message and stack trace. Slowly. Most answers are there.
3. **Narrow down.** Form one hypothesis, predict what you'd see if it were true, and check that. Halve the search space each time (comment out half, `git bisect` between a good and a bad version).
4. **Fix the cause**, not the place where it hurt.
5. **Add a test** that failed before the fix.
6. **Ask what let it through**, and where else the same mistake exists.

### Worked example

A nightly report crashes. The code:

```cs
// fragment: Report.cs
public record Order(string Customer, decimal Total, bool Paid);

public static class Report
{
    public static void Print(IEnumerable<Order> orders)
    {
        foreach (var g in orders.GroupBy(o => o.Customer))
            Console.WriteLine($"{g.Key}: {AveragePaid(g):F2}");
    }

    public static decimal AveragePaid(IEnumerable<Order> orders) =>
        orders.Where(o => o.Paid).Average(o => o.Total);
}
```

```
Ada: 25.00
Unhandled exception. System.InvalidOperationException: Sequence contains no elements
   at System.Linq.ThrowHelper.ThrowNoElementsException()
   at System.Linq.Enumerable.Average[TSource,TSelector,TAccumulator,TResult](IEnumerable`1 source, Func`2 selector)
   at Report.AveragePaid(IEnumerable`1 orders) in Report.cs:line 12
   at Report.Print(IEnumerable`1 orders) in Report.cs:line 8
   at Program.<Main>$(String[] args) in Program.cs:line 2
```

**Reading it.** The top line is where it was *thrown*; below it is who called whom. Skip the `System.*` frames: the first line of **your** code is `Report.cs:line 12`. If there is an `---> InnerException`, start with the innermost one. "Sequence contains no elements" is LINQ for "I needed at least one item". The output helps as well: Ada worked, so it is the *next* customer.

**Hypothesis:** the next customer has no *paid* orders. **Prediction:** a single unpaid order is enough to crash it. It is, and now we have a tiny reproduction.

**Three possible fixes:**

| Fix | Verdict |
|---|---|
| `try { ... } catch { return 0; }` | Hides this and every future bug in the method |
| `.DefaultIfEmpty(0).Average()` | No crash, but claims an average of 0.00. Is that *true*? It is a business decision in disguise |
| Return `decimal?`: "there is no average" | Tells the truth, and the compiler makes callers think about it |

```csharp
Console.WriteLine(Report.AveragePaid([new("Grace", 50m, Paid: false)])?.ToString("F2") ?? "no paid orders");
// no paid orders

public record Order(string Customer, decimal Total, bool Paid);

public static class Report
{
    // Average over a nullable selector returns null for an empty sequence
    public static decimal? AveragePaid(IEnumerable<Order> orders) =>
        orders.Where(o => o.Paid).Average(o => (decimal?)o.Total);
}
```

**The test** (xUnit). Run it against the *old* code first: a regression test you have never seen fail proves nothing.

```cs
// fragment: ReportTests.cs
public class ReportTests
{
    [Fact]
    public void AveragePaid_is_null_when_nothing_is_paid()
    {
        Order[] orders = [new("Grace", 50m, Paid: false)];

        Assert.Null(Report.AveragePaid(orders));
    }
}
```

**What let it through?** The sample data had only paying customers. The lesson is bigger than `Average`: for every collection ask about **none, one, many**. Then search the codebase for other `Average`, `Max`, `Min`, `First` and `Single` calls.

**Tools, in the order I reach for them:** the log and stack trace; a debugger with a *conditional* breakpoint (`o.Id == 42`) rather than pressing F5 a hundred times; "break when thrown" for swallowed exceptions; `git bisect` for "it worked last week"; `dotnet-counters`, `dotnet-stack` and `dotnet-dump` when it happens only in production.

**Principle that lasts:** a bug you can't explain is not fixed, it is hiding.

---

## M6 Debug this

Each program compiles and is wrong. For each: what does it print, why, and what is the fix?

**1. "We processed orders, but the report says zero."**

```csharp
List<Job> jobs = [new("a"), new("b")];
var pending = jobs.Where(j => !j.Done);
foreach (var j in pending) j.Done = true;
Console.WriteLine($"processed {pending.Count()}");

class Job(string name) { public string Name => name; public bool Done { get; set; } }
```

<details><summary>Diagnosis</summary>

Prints `processed 0`. **Deferred execution:** `Count()` runs the filter again, and by now nothing is pending. Fix: `var pending = jobs.Where(j => !j.Done).ToList();`. Rule: materialise a query before you change what it filters on.

</details>

**2. "It crashes with an index that is never in the array."**

```csharp
string[] emails = ["ada@example.com", "grace@example.com"];
var sends = new List<Func<string>>();
for (int i = 0; i < emails.Length; i++) sends.Add(() => $"to {emails[i]}");
try { foreach (var send in sends) Console.WriteLine(send()); }
catch (IndexOutOfRangeException) { Console.WriteLine("index out of range"); }
```

<details><summary>Diagnosis</summary>

Prints `index out of range`. **Captured variable:** both lambdas share one `i`, which is `2` when they run. Fix: `foreach (var email in emails) sends.Add(() => $"to {email}");`. Clue to remember: the value is always *one past the end*.

</details>

**3. "Production ignores the configured limit."**

```csharp
Console.WriteLine(ReadLimit("{ \"limit\": \"500\" }"));

static int ReadLimit(string json)
{
    try { return System.Text.Json.JsonDocument.Parse(json).RootElement.GetProperty("limit").GetInt32(); }
    catch { return 10; }        // "just in case"
}
```

<details><summary>Diagnosis</summary>

Prints `10`. **Swallowed exception:** the value is a *string* in the JSON, so `GetInt32` throws, and the `catch` turns a clear configuration error into a mystery. Fix: remove the catch and fail at startup with a message naming the setting. A default is fine when the setting is *absent*, not when it is *wrong*.

</details>

**4. "The import reports 0 rows, but the rows show up later."**

```csharp
int saved = 0;
List<int> rows = [1, 2, 3];
rows.ForEach(async r => { await Task.Delay(200); saved++; });
Console.WriteLine($"saved {saved}");
```

<details><summary>Diagnosis</summary>

Prints `saved 0`. **Missing await, in disguise:** `ForEach` takes an `Action`, so the async lambda becomes `async void`. Nobody can wait for it, and an exception inside would crash the process. No compiler warning here! Fix: `foreach (var r in rows) await SaveAsync(r);`, or `Parallel.ForEachAsync` for bounded concurrency.

</details>

**5. "The user pressed Cancel, but it kept trying."**

```csharp
using var cts = new CancellationTokenSource();
cts.Cancel();
Console.WriteLine(await TryLoadAsync(cts.Token));

static async Task<string> TryLoadAsync(CancellationToken ct)
{
    for (int attempt = 1; attempt <= 3; attempt++)
    {
        try { await Task.Delay(10, ct); return "loaded"; }
        catch (Exception ex) { Console.WriteLine($"attempt {attempt}: {ex.GetType().Name}"); }
    }
    return "gave up";
}
```

<details><summary>Diagnosis</summary>

Prints `TaskCanceledException` for attempts 1 to 3, then `gave up`. **Cancellation treated as a failure.** Fix: `catch (Exception ex) when (ex is not OperationCanceledException)`, so cancellation leaves the method at once. (A subtlety: `HttpClient` also throws `TaskCanceledException` for its own *timeout*. If you want to retry those, test `!ct.IsCancellationRequested`.)

</details>

**6. "We have a `catch`, but the caller still sees the exception."**

```csharp
try { Console.WriteLine(await SafeLoadAsync()); }
catch (InvalidOperationException) { Console.WriteLine("escaped!"); }

static Task<string> SafeLoadAsync()
{
    try { return LoadAsync(); }
    catch (InvalidOperationException) { return Task.FromResult("fallback"); }
}
static async Task<string> LoadAsync() { await Task.Yield(); throw new InvalidOperationException(); }
```

<details><summary>Diagnosis</summary>

Prints `escaped!`. The `try` protects only the *call*, which returns a task successfully; the failure arrives later. Fix: make it `async` and `return await LoadAsync();`. The same trap exists with `using`: inside `try` or `using`, always `return await`.

</details>

**7. "Items added to the basket disappear."**

```csharp
var basket = new Basket();
basket.Items.Add("pen");
Console.WriteLine(basket.Items.Count);

class Basket { public List<string> Items => []; }
```

<details><summary>Diagnosis</summary>

Prints `0`. `=>` runs on **every read**, so each access creates a new list. Fix: `public List<string> Items { get; } = [];`. One character pair, completely different meaning.

</details>

**8. "Prices are 100 times too high, but only on one server."**

```csharp
using System.Globalization;

CultureInfo.CurrentCulture = new CultureInfo("de-DE");    // that server's regional setting
Console.WriteLine(decimal.Parse("1.50") == 150m);
```

<details><summary>Diagnosis</summary>

Prints `True`. In German, `.` separates thousands. "Only on one machine" should make you think of culture, time zone, environment variables and file paths. Fix: `decimal.Parse(text, CultureInfo.InvariantCulture)` for machine-readable data; use the user's culture only for text a person typed or will read.

</details>

---

## M7 Code review: before and after

Read the *before* and write your own comments first.

### Review 1: nested conditions and mystery booleans

```csharp
Console.WriteLine(new Checkout().Calc(new Order(1, "Ada", 120m, true), true, false));   // 96.0

class Checkout
{
    public decimal Calc(Order o, bool f, bool f2)
    {
        decimal r = 0;
        if (o != null)
        {
            if (o.Total > 0)
            {
                if (f) { r = o.Total * 0.8m; }
                else { if (f2) { r = o.Total * 0.9m; } else { r = o.Total; } }
            }
        }
        return r;
    }
}
```

> **Reviewer:** I can't tell what `true, false` means at the call site. Can both be true? What are 0.8 and 0.9? And a null order returns a price of 0: would we really give it away for free?

```csharp
Console.WriteLine(Checkout.PriceFor(new Order(1, "Ada", 120m, true), CustomerTier.Gold));   // 96.00

static class Checkout
{
    public static decimal PriceFor(Order order, CustomerTier tier)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.Total * (1 - DiscountFor(tier));
    }

    private static decimal DiscountFor(CustomerTier tier) => tier switch
    {
        CustomerTier.Gold     => 0.20m,
        CustomerTier.Silver   => 0.10m,
        CustomerTier.Standard => 0m,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown tier"),
    };
}

enum CustomerTier { Standard, Silver, Gold }
```

**What to learn:** two booleans allow four states when only three exist. Pick types where the impossible state can't be written.

### Review 2: the clever one-liner

```csharp
var report = string.Join(";", Data.Orders.GroupBy(o => o.Customer).Where(g => g.Count(x => x.Paid) > 0)
    .Select(g => (g.Key, S: g.Where(x => x.Paid).Sum(x => x.Total))).OrderByDescending(t => t.S).Select(t => $"{t.Key}={t.S}"));
Console.WriteLine(report);                                  // Ada=50
```

> **Reviewer:** It works, and I needed three readings. The paid filter is there twice, which means a future change will miss one of them.

```csharp
var paidTotals = Data.Orders
    .Where(order => order.Paid)
    .AggregateBy(order => order.Customer, 0m, (sum, order) => sum + order.Total)
    .OrderByDescending(entry => entry.Value);

Console.WriteLine(string.Join(";", paidTotals.Select(e => $"{e.Key}={e.Value}")));   // Ada=50
```

**What to learn:** filter first, then the rest gets simpler. One operator per line also makes diffs and breakpoints useful.

### Review 3: the async handler

```cs
// fragment: compiles, and passes the demo
public async Task<string> GetReport(int id)
{
    try
    {
        var user = _client.GetStringAsync($"/users/{id}").Result;
        var orders = await _client.GetStringAsync($"/orders/{id}");
        return user + orders;
    }
    catch (Exception)
    {
        return "";
    }
}
```

> **Reviewer:** Four things. `.Result` blocks a pool thread. The two calls are independent but run one after the other. There is no `CancellationToken`, so if the client disconnects we keep working. And the blocker: an outage looks exactly like "this user has no report". How would we ever find out?

```csharp
var service = new ReportService(new HttpClient(new FakeHandler()) { BaseAddress = new("http://demo") });
Console.WriteLine(await service.GetReportAsync(7));         // /users/7 + /orders/7

class ReportService(HttpClient client)
{
    public async Task<string> GetReportAsync(int id, CancellationToken ct = default)
    {
        Task<string> user = client.GetStringAsync($"/users/{id}", ct);
        Task<string> orders = client.GetStringAsync($"/orders/{id}", ct);
        string[] parts = await Task.WhenAll(user, orders);
        return string.Join(" + ", parts);
        // no catch: the caller, or the global handler, decides what a failure means
    }
}

class FakeHandler : HttpMessageHandler    // lets us test without a network
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
        Task.FromResult(new HttpResponseMessage { Content = new StringContent(request.RequestUri!.AbsolutePath) });
}
```

### A checklist for your own reviews

1. Do I understand what it is *for*? If not, ask that first.
2. What happens with none, one, many? With null? When called twice? When two callers do it at once?
3. Where do failures go, and who will find out?
4. Is every started task awaited, and every disposable disposed?
5. Could a type rule out a mistake that a comment is warning about?
6. Is there a test that would fail without this change?

Comment on the code, not the person; say *why*; and mark small preferences as optional, so the real problems stand out.

---

## M8 When newer syntax hurts readability

New syntax is a tool, not a badge. Use it when it removes *noise*; skip it when it removes *information*.

| Feature | Helps when | Hurts when |
|---|---|---|
| `var` | the type is obvious: `var list = new List<int>()` | `var x = Load();`, where the reader has to guess |
| Target-typed `new()` | next to a declared type | far away: `Add(new(1, true, null))` |
| Expression body `=>` | one simple expression | a line that has to be scrolled |
| Switch expression | mapping values to values | arms with side effects or nested switches |
| Patterns | testing a shape | `is { A: { B: { C: > 3 and < 9 or 12 } } }` |
| Primary constructor | a few injected dependencies | validation, or when you need `readonly` |
| Tuples | private and local results | public APIs: `Item1` leaks out and names get lost |
| `?.` chains | null is a legitimate value | null means a bug you have just hidden |
| Records | data | entities with identity |
| Extension members | general, side-effect-free helpers | business rules nobody will find |
| `Span<T>` | a measured hot path | everyday code |

```csharp
int age = 30; bool member = true;

// Clever: legal, compact, and easy to misread
string a = age is > 12 and < 20 or > 65 && member ? "discount" : "full";

// Clear: the rule has names, and each part can be checked with a domain expert
bool isTeenager = age is > 12 and < 20;
bool isSenior = age > 65;
string b = member && (isTeenager || isSenior) ? "discount" : "full";

Console.WriteLine($"{a} {b}");      // full full
```

Both give the same answer, but in the first version `&& member` applies to the *whole* pattern, while someone skimming it reads "seniors who are members". Nobody should need operator precedence to understand a price.

**In a team:** agree on the style once, put it in `.editorconfig`, let `dotnet format` enforce it, and spend review time on behaviour instead.

**Principle that lasts:** clever code spends the reader's attention. Spend it only where it buys something.

---

## M9 Habits that make you better every year

1. **Predict, then run.** Before pressing F5, say what will happen. Each surprise is a gap in your model, and free teaching.
2. **Go one level down.** When something feels like magic, look under it once: sharplab for lowering, [source.dot.net](https://source.dot.net) for the BCL, the SQL log for EF Core.
3. **Measure before optimising.** `Stopwatch` for a rough idea, BenchmarkDotNet for a decision.
4. **Keep a bug journal:** symptom, cause, what would have caught it. After twenty entries you will see your own pattern.
5. **Read good code, and get yours read.** Ask for the review comment you are afraid of.
6. **Learn the idea, not only the API.** Laziness, ownership, immutability, backpressure and idempotency exist in every language. `Channel<T>` is only this decade's spelling.

---

# Interview questions with answers

**Easy**

1. **C# vs .NET vs CLR?** C# is the language; .NET is the platform (runtime, libraries, SDK); the CLR is the runtime that loads IL, JIT-compiles it and manages memory.
2. **Value vs reference types?** Assigning a value type copies the data; assigning a reference type copies the reference. `struct`/`enum` vs `class`/`string`/arrays.
3. **Is `var` dynamic?** No. The type is inferred at compile time and fixed.
4. **`const` vs `readonly`?** `const` is a compile-time value baked into callers; `readonly` is set once at run time, in an initialiser or constructor.
5. **`ref` vs `out` vs `in`?** `ref` read/write and must be initialised; `out` must be assigned by the method; `in` is read-only by reference.
6. **Why are strings immutable?** Safe sharing, hashing and interning. Use `StringBuilder` for many edits.
7. **`throw` vs `throw ex`?** `throw` keeps the original stack trace; `throw ex` resets it.
8. **What does `using` do?** Calls `Dispose` at the end of the scope, even on exceptions (`try/finally`).
9. **`First` vs `Single` vs `...OrDefault`?** `First` takes the first match, `Single` demands exactly one, `OrDefault` returns the default instead of throwing when there is none.
10. **Record vs class?** A record gets value equality, `with`, `ToString` and deconstruction generated.

**Medium**

11. **What is deferred execution?** A LINQ query runs when enumerated, not when defined, and runs again each time it is enumerated. `ToList` materialises it.
12. **`IEnumerable` vs `IQueryable`?** Delegates executed in memory vs expression trees that a provider translates, for example to SQL.
13. **What does `for (int i...) list.Add(() => i)` print when invoked?** The final value each time: the lambdas share one `i`. `foreach` gives a fresh variable.
14. **Does `async` create a thread?** No. During I/O no thread is used; the continuation runs later on a context or pool thread. `Task.Run` queues work to the pool.
15. **`Task.WhenAll` when two tasks fail?** `await` throws the first exception; the task's `Exception.InnerExceptions` holds all of them.
16. **Why avoid `async void`?** Can't be awaited; exceptions crash the process. Event handlers only.
17. **How do you cancel async work?** Pass a `CancellationToken` through every call; it is cooperative and ends in `OperationCanceledException`.
18. **`init` vs `required`?** `init`: can only be set during creation. `required`: must be set during creation. They are often combined.
19. **Primary constructor parameter: class vs record?** In a record it becomes a public property; in a class it is a captured, mutable parameter.
20. **`?.` vs `!`?** `?.` checks at run time; `!` only silences the compiler.
21. **Why must `GetHashCode` match `Equals`?** Hash collections find the bucket by hash first; equal objects with different hashes are never found.
22. **What does `yield return` compile to?** A state-machine class implementing `IEnumerable<T>`/`IEnumerator<T>`.

**Hard**

23. **Explain the async state machine.** The method becomes a struct with a `state` field and `MoveNext`. An incomplete await saves the state, registers a continuation and returns; on completion `MoveNext` resumes. It is moved to the heap at the first real suspension.
24. **Why does `.Result` deadlock in WPF but not in ASP.NET Core?** WPF has a `SynchronizationContext`: the continuation needs the blocked thread. ASP.NET Core has none, but blocking still causes thread-pool starvation.
25. **When `ConfigureAwait(false)`?** In general-purpose libraries. It is pointless in ASP.NET Core app code and harmful before touching UI.
26. **When `ValueTask`?** When a method usually completes synchronously and allocations matter. Await it once only.
27. **What is a `Span<T>` and why can't it cross an `await`?** A stack-only view over memory. State that lives across an await goes to the heap, where a `ref struct` may not be. Use `Memory<T>`.
28. **`Task.WhenAll` vs `Parallel.ForEachAsync`?** `WhenAll` runs everything at once; `ForEachAsync` limits concurrency and spreads the work over pool threads.
29. **Why can't you `await` inside `lock`?** The lock belongs to a thread, and the continuation may run on another. Use `SemaphoreSlim`.
30. **`Lock` vs `lock(object)`?** `System.Threading.Lock` (.NET 9) is a dedicated, faster type; the `lock` statement recognises it.
31. **Union vs closed hierarchy?** 🆕 C# 15. A union groups unrelated existing types in a struct wrapper; a closed hierarchy is a base class whose direct subclasses live in one assembly. Both give exhaustive switches.
32. **Can a union be null?** Its `default` holds a null `Value`, so handle `null` where defaults can appear.
33. **How do extension properties work without changing the type?** 🆕 C# 14. They compile to static methods; the receiver is a parameter.
34. **What is backpressure?** A slow consumer slows down the producer. A bounded channel does it by making `WriteAsync` wait.
35. **What does Runtime Async change?** 🆕 .NET 11. The runtime, not generated code, suspends and resumes methods. Same semantics, less overhead, opt-in for your code.

---

# Exercises

Try each before opening the solutions. Run them with `dotnet run file.cs`.

**Easy**
1. Write `SumTo(int n)` with a `for` loop, and again with LINQ.
2. Write `Greet(name, greeting = "Hello")` returning `"Hello, Ada!"` and call it with named arguments.
3. From `[1,2,3,4,5]`, use `Where` + `Select` to get the squares of the odd numbers.
4. Create a `record Settings(string Theme, int FontSize)` and make a copy with a bigger font. Show that the original is unchanged.
5. Read `user?.Profile?.Age`, defaulting to 18 (but a real `0` must stay `0`).
6. Write `Classify(int)` with a switch expression: negative, zero, small (1–9), large.

**Medium**
7. Write your own lazy `MyWhere<T>` using `yield return`, with eager argument checking.
8. Group words by length with `GroupBy`, then count per length with `CountBy`.
9. Fix the closure bug: ten lambdas built in a `for` loop must return 0–9.
10. Write `RetryAsync<T>(Func<CancellationToken, Task<T>>, int times, TimeSpan delay, CancellationToken)` with exponential backoff that does not retry cancellation.
11. Write `AllSettledAsync` returning, for each task, either its result or its exception.
12. Write a class `Temperature` whose `Celsius` property rejects values below −273.15, using `field`.
13. Given customers and orders, list every customer with their total, including those with no orders.

**Hard**
14. Model `Shape` as a union of `Circle`, `Rect` and `Triangle`; write `Area` without a default arm.
15. Write `extension<T>(IEnumerable<T>)` with a property `Second` and a method `Batch(int)`.
16. Build a producer and three consumers over a bounded `Channel<int>` and sum the squares safely.
17. Sum the numbers in `"10;20;x;30"` (skipping bad ones) without allocating, using spans.
18. Write an async stream `PaginateAsync(fetchPage)` that stops at the first empty page and supports cancellation.
19. Implement `MapAsync(items, limit, func)`: run with limited concurrency but keep the results **in order**.
20. Search a 2D grid for a value and leave both loops with a labeled `break`.

---

# Exercise solutions

```csharp
// 1
static int SumTo(int n) { int t = 0; for (int i = 1; i <= n; i++) t += i; return t; }
Console.WriteLine($"{SumTo(4)} {Enumerable.Range(1, 4).Sum()}");             // 10 10

// 2
static string Greet(string name, string greeting = "Hello") => $"{greeting}, {name}!";
Console.WriteLine(Greet(name: "Ada"));                                       // Hello, Ada!

// 3
int[] odd = [.. new[] { 1, 2, 3, 4, 5 }.Where(n => n % 2 == 1).Select(n => n * n)];
Console.WriteLine(string.Join(",", odd));                                    // 1,9,25

// 4
var s1 = new Settings("dark", 12);
var s2 = s1 with { FontSize = 16 };
Console.WriteLine($"{s1.FontSize} {s2.FontSize}");                           // 12 16

// 5
static int AgeOf(User? user) => user?.Profile?.Age ?? 18;
Console.WriteLine($"{AgeOf(null)} {AgeOf(new(new(0)))}");                    // 18 0

// 6
static string Classify(int n) => n switch { < 0 => "negative", 0 => "zero", < 10 => "small", _ => "large" };
Console.WriteLine($"{Classify(-1)} {Classify(0)} {Classify(9)} {Classify(10)}"); // negative zero small large

record Settings(string Theme, int FontSize);
record Profile(int Age);
record User(Profile? Profile);
```

```csharp
// 7
Console.WriteLine(string.Join(",", new[] { 1, 2, 3 }.MyWhere(n => n > 1)));  // 2,3

// 8
string[] words = ["a", "to", "be", "cat"];
foreach (var g in words.GroupBy(w => w.Length)) Console.Write($"{g.Key}:{string.Join("/", g)} "); // 1:a 2:to/be 3:cat
foreach (var (len, n) in words.CountBy(w => w.Length)) Console.Write($"{len}={n} ");              // 1=1 2=2 3=1
Console.WriteLine();

// 9
var fs = new List<Func<int>>();
for (int i = 0; i < 10; i++) { int copy = i; fs.Add(() => copy); }
Console.WriteLine(string.Concat(fs.Select(f => f())));                       // 0123456789

// 10
static async Task<T> RetryAsync<T>(Func<CancellationToken, Task<T>> fn, int times, TimeSpan delay,
                                   CancellationToken ct = default)
{
    ArgumentOutOfRangeException.ThrowIfLessThan(times, 1);
    for (int attempt = 1; ; attempt++)
    {
        try { return await fn(ct); }
        catch (Exception ex) when (ex is not OperationCanceledException && attempt < times)
        {
            await Task.Delay(delay * Math.Pow(2, attempt - 1), ct);
        }
    }
}
int tries = 0;
Console.WriteLine(await RetryAsync(async _ =>
{
    await Task.Yield();
    return ++tries < 3 ? throw new IOException("flaky") : $"ok after {tries}";
}, 5, TimeSpan.FromMilliseconds(1)));                                        // ok after 3

// 11
static async Task<(T? Value, Exception? Error)[]> AllSettledAsync<T>(IEnumerable<Task<T>> tasks)
{
    return await Task.WhenAll(tasks.Select(async t =>
    {
        try { return ((T?)await t, (Exception?)null); }
        catch (Exception ex) { return (default(T), ex); }
    }));
}
foreach (var (value, error) in await AllSettledAsync([Task.FromResult(1), Task.FromException<int>(new Exception("no"))]))
    Console.Write(error is null ? $"{value} " : $"failed: {error.Message} "); // 1 failed: no
Console.WriteLine();

// 12
try { new Temperature { Celsius = -300 }; }
catch (ArgumentOutOfRangeException) { Console.WriteLine("too cold"); }       // too cold

// 13
(int Id, string Name)[] customers = [(1, "Ada"), (2, "Linus")];
(int CustomerId, decimal Total)[] orders = [(1, 20m), (1, 30m)];
foreach (var line in customers.GroupJoin(orders, c => c.Id, o => o.CustomerId,
                                         (c, own) => $"{c.Name}={own.Sum(o => o.Total)} "))
    Console.Write(line);                                                     // Ada=50 Linus=0

static class MyLinq
{
    public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> source, Func<T, bool> test)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(test);
        return Iterate();
        IEnumerable<T> Iterate() { foreach (var x in source) if (test(x)) yield return x; }
    }
}
class Temperature
{
    public double Celsius
    {
        get;
        set { ArgumentOutOfRangeException.ThrowIfLessThan(value, -273.15); field = value; }
    }
}
```

```csharp
using System.Runtime.CompilerServices;
using System.Threading.Channels;

// 14
static double Area(Shape s) => s switch
{
    Circle c   => Math.PI * c.Radius * c.Radius,
    Rect r     => r.Width * r.Height,
    Triangle t => t.Base * t.Height / 2,
};
Console.WriteLine(Area(new Rect(2, 3)) + Area(new Triangle(2, 3)));          // 9

// 15
Console.WriteLine(new[] { 10, 20, 30 }.Second);                              // 20
Console.WriteLine(string.Join("|", Enumerable.Range(1, 5).Batch(2).Select(b => string.Join(",", b)))); // 1,2|3,4|5

// 16
var channel = Channel.CreateBounded<int>(10);
long total = 0;
var consumers = Enumerable.Range(0, 3).Select(_ => Task.Run(async () =>
{
    await foreach (var n in channel.Reader.ReadAllAsync()) Interlocked.Add(ref total, n * n);
})).ToArray();
for (int i = 1; i <= 100; i++) await channel.Writer.WriteAsync(i);
channel.Writer.Complete();
await Task.WhenAll(consumers);
Console.WriteLine(total);                                                    // 338350

// 17
static int SumSpan(ReadOnlySpan<char> text)
{
    int sum = 0;
    foreach (var r in text.Split(';')) if (int.TryParse(text[r], out var n)) sum += n;
    return sum;
}
Console.WriteLine(SumSpan("10;20;x;30"));                                    // 60

// 18
static async IAsyncEnumerable<T> PaginateAsync<T>(Func<int, CancellationToken, Task<T[]>> fetchPage,
    [EnumeratorCancellation] CancellationToken ct = default)
{
    for (int page = 1; ; page++)
    {
        var items = await fetchPage(page, ct);
        if (items.Length == 0) yield break;
        foreach (var item in items) yield return item;
    }
}
int[][] pages = [[1, 2], [3], []];
await foreach (var x in PaginateAsync((p, _) => Task.FromResult(pages[p - 1]))) Console.Write(x + " "); // 1 2 3
Console.WriteLine();

// 19
static async Task<R[]> MapAsync<T, R>(IReadOnlyList<T> items, int limit, Func<T, CancellationToken, Task<R>> func)
{
    var results = new R[items.Count];
    await Parallel.ForEachAsync(Enumerable.Range(0, items.Count),
        new ParallelOptions { MaxDegreeOfParallelism = limit },
        async (i, ct) => results[i] = await func(items[i], ct));   // each index is written once: no lock needed
    return results;
}
var mapped = await MapAsync([30, 10, 20], 2, async (ms, ct) => { await Task.Delay(ms, ct); return ms * 2; });
Console.WriteLine(string.Join(",", mapped));                                 // 60,20,40

// 20
int[,] grid = { { 1, 2 }, { 3, 4 }, { 5, 6 } };
(int Row, int Col)? at = null;
search: for (int r = 0; r < grid.GetLength(0); r++)
{
    for (int c = 0; c < grid.GetLength(1); c++)
    {
        if (grid[r, c] == 4) { at = (r, c); break search; }
    }
}
Console.WriteLine(at);                                                       // (1, 1)

public record Circle(double Radius);
public record Rect(double Width, double Height);
public record Triangle(double Base, double Height);
public union Shape(Circle, Rect, Triangle);

public static class SequenceExtensions
{
    extension<T>(IEnumerable<T> source)
    {
        public T Second => source.ElementAt(1);
        public IEnumerable<T[]> Batch(int size) => source.Chunk(size);
    }
}
```

## Mini project: an order report in one file

Everything together: file-based app, raw string, records, a union, patterns, iterators, LINQ, async and cancellation. Save it as `report.cs` and run `dotnet run report.cs` (or `dotnet run report.cs -- mydata.csv`).

```cs
// fragment: report.cs
#:property PublishAot=false
using System.Globalization;

const string Sample = """
    1;Ada;20.00;2026-12-01
    2;Grace;50.00;2026-12-02
    oops
    3;Ada;-5;2026-12-03
    4;Ada;30.00;2026-12-04
    """;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));

string[] lines = args is [var path, ..]
    ? await File.ReadAllLinesAsync(path, cts.Token)
    : Sample.Split('\n', StringSplitOptions.TrimEntries);

List<Order> orders = [with(capacity: lines.Length)];
foreach (var (index, row) in ParseAll(lines).Index())
{
    switch (row)
    {
        case Order o:    orders.Add(o); break;
        case RowError e: Console.WriteLine($"line {index + 1}: {e.Reason}"); break;
    }
}

Console.WriteLine($"{"Customer",-10}{"Orders",7}{"Total",10}");
foreach (var g in orders.GroupBy(o => o.Customer).OrderByDescending(g => g.Sum(o => o.Total)))
    Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
        $"{g.Key,-10}{g.Count(),7}{g.Sum(o => o.Total),10:F2}"));

static IEnumerable<Row> ParseAll(IEnumerable<string> lines)
{
    foreach (var line in lines) yield return Parse(line);
}

static Row Parse(string line) => line.Split(';') switch
{
    [var id, var name, var total, var date]
        when int.TryParse(id, out var i)
          && decimal.TryParse(total, NumberStyles.Number, CultureInfo.InvariantCulture, out var t)
          && DateOnly.TryParseExact(date, "yyyy-MM-dd", out var d)
        => t >= 0 ? new Order(i, name, t, d) : new RowError($"negative total {total}"),
    { Length: not 4 } parts => new RowError($"expected 4 fields, got {parts.Length}"),
    _ => new RowError("bad number or date"),
};

public record Order(int Id, string Customer, decimal Total, DateOnly Date);
public record RowError(string Reason);
public union Row(Order, RowError);
```

```
line 3: expected 4 fields, got 1
line 4: negative total -5
Customer   Orders     Total
Ada             2     50.00
Grace           1     50.00
```

**Extend it:** read the file with `File.ReadLinesAsync` (an async stream), add a `--month 2026-12` filter, and write the result as JSON.

---

# One-page cheat sheet

```cs
// fragment: reference only
// Declarations
var x = 1; const int Max = 10; List<int> xs = [1, 2, .. other]; int? maybe = null;
// Strings
$"{name,-10}|{total:N2}|{date:yyyy-MM-dd}"   """raw "text" """   $$"""{ "id": {{id}} }"""
// Methods
static int Add(int a, int b = 1) => a + b;   void F(params ReadOnlySpan<int> n)   bool TryX(string s, out int r)
// Null
a?.B?.C ?? fallback;   a ??= new();   a?.B = v;  /* C# 14 */
// Types
record Money(decimal Amount, string Currency);   var m2 = m with { Amount = 5 };
class Svc(IRepo repo) { }   public required string Name { get; init; }
public string Email { get; set => field = value.Trim(); }                       // C# 14
public union Result(Ok, Error);   public closed record class State;             // C# 15
// Patterns
x is { Length: > 3 } s   x is not null   n switch { < 0 => "neg", 0 => "zero", _ => "pos" }   [var first, .., var last]
// LINQ
xs.Where(..).OrderBy(..).ThenBy(..).Select(..).ToList();   GroupBy CountBy Join LeftJoin FullJoin Chunk MaxBy DistinctBy Index
// Async
await Task.WhenAll(a, b);   await foreach (var i in stream) { }   await using var c = ...;
await Parallel.ForEachAsync(items, new ParallelOptions { MaxDegreeOfParallelism = 8 }, async (i, ct) => { });
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));   task.WaitAsync(timeout)
// Iterators, extensions
IEnumerable<int> G() { yield return 1; }   extension(string s) { public bool IsBlank => s.Trim() == ""; }
// Errors and cleanup
try { } catch (IOException ex) when (ex.HResult != 0) { throw; } finally { }   using var f = File.OpenRead(p);
// Slices
arr[^1]  arr[1..3]  text.AsSpan(1, 3)  stackalloc byte[64]
// Loops
outer: foreach (var row in g) foreach (var c in row) { if (c == 0) break outer; }  // C# 15
// Run one file:  dotnet run app.cs      #:package Name@1.0.0   #:sdk Microsoft.NET.Sdk.Web
```

| Need | Use |
|---|---|
| Money | `decimal` |
| Data passed around | `record` |
| One of several types | `union` 🆕 C# 15 |
| Default for null | `??` |
| Run a query once | `ToList()` |
| Filter in the database | keep it `IQueryable<T>` until `ToListAsync()` |
| Several awaits together | `Task.WhenAll` |
| Many awaits, limited | `Parallel.ForEachAsync` |
| Async lock | `SemaphoreSlim(1, 1)` |
| Queue between tasks | `Channel<T>` |
| Stop work | `CancellationToken` |
| Release a resource | `using` / `await using` |
| Slice without copying | `AsSpan()` |

**Where next?** Read [`05-csharp-type-system-and-oop-guide.md`](./05-csharp-type-system-and-oop-guide.md) for the type system, OOP, generics and nullability behind everything above, then [`06-aspnetcore-guide.md`](./06-aspnetcore-guide.md) to build APIs with it.

*End of guide.*
