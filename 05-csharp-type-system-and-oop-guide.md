# C# Type System and OOP: The Mentor's Guide (from first class to source generators)

> **Series:** [01 why .NET and frameworks](01-why-dotnet-and-frameworks.md) → [02 problems ASP.NET Core solves](02-problems-aspnetcore-solves.md) → [03 feature evolution](03-feature-evolution-stage-by-stage.md) → [04 modern C# syntax](04-csharp-modern-syntax.md) → **05 type system and OOP (this file)** → [06 ASP.NET Core](06-aspnetcore-guide.md).
> **Written:** 2026-12-24.

## Which C# does this guide cover?

This guide teaches **C# as it is today: C# 15 on .NET 11** (released 10 November 2026). Features that arrived in **C# 14 / .NET 10 or later** carry a **🆕** marker with the version, so you know an older project won't have them.

**Which .NET should you be on?** .NET 11 is an STS release and .NET 10 is the LTS release; as it happens, both are supported until **14 November 2028**. .NET 8 and .NET 9 went out of support on 10 November 2026. The language version follows the target framework: `net11.0` gives you C# 15, `net10.0` gives you C# 14. The *type system* is the same on both, except for unions and closed hierarchies (§3.1, §3.2), which are C# 15.

**Recommended baseline for a new project:**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <AnalysisLevel>latest-recommended</AnalysisLevel>
  </PropertyGroup>
</Project>
```

`Nullable` is C#'s answer to TypeScript's `strictNullChecks`, but there is a catch: its findings are only **warnings**. `TreatWarningsAsErrors` is what gives them teeth. Each option is explained in §3.15.

The guide is sorted into **tiers**. Master Tier 1 first, then Tier 2; treat Tier 3 and Tier 4 as "I know where to look".

**What is not here.** Syntax (patterns, records' `with`, collection expressions), LINQ and `async` live in [04](04-csharp-modern-syntax.md). Web, DI containers in anger and EF Core live in [06](06-aspnetcore-guide.md). This file is about *designing with types*.

**How to get the most from it.** Reading makes you recognise things; *predicting* makes you able to use them. Before you look at a `// →` comment, say what you think it prints. Each tier ends with a "Check yourself" section. §8, *The craft*, is where the tools turn into judgement: coupling, when to abstract, modelling a requirement, refactoring, reviewing, and finding a memory leak. Read it after Tier 1, and again in a year.

**How to read each feature entry.** Every feature follows the same template: **Purpose** (the problem it solves) → **Example** → **How it works** → **Pitfalls** → **Mentor tip**.

**Conventions in code blocks**
- `// ❌ CS0029: ...` is a real compiler error from the .NET 11 SDK (shortened). Those lines are *meant* to fail; delete them and the rest compiles.
- `// ⚠️ CS8602: ...` is a real compiler warning. The code still builds unless warnings are errors.
- `// → 42` is what the line prints.
- Blocks assume implicit usings. When statements and types appear together, I put them in reading order; in a real file **top-level statements must come before the type declarations**.
- To try a block: save it as `demo.cs` and run `dotnet run demo.cs`.

---

## Table of contents

1. [What the C# type system is](#1-what-the-c-type-system-is)
   - [1.1 Three roles, one stack](#11-three-roles-one-stack)
   - [1.2 The same feature three ways](#12-the-same-feature-three-ways)
   - [1.3 A concrete bug the type system catches](#13-a-concrete-bug-the-type-system-catches)
   - [1.4 Nominal typing (vs TypeScript's structural typing)](#14-nominal-typing-vs-typescripts-structural-typing)
   - [1.5 Types exist at runtime: reified generics vs erasure](#15-types-exist-at-runtime-reified-generics-vs-erasure)
   - [1.6 From C# to machine code](#16-from-c-to-machine-code)
   - [1.7 Assemblies and NuGet](#17-assemblies-and-nuget)
   - [1.8 How versions are released](#18-how-versions-are-released)
   - [1.9 Setting up a project](#19-setting-up-a-project-30-second-version)
2. [Tier 1: Must know (daily use)](#2-tier-1-must-know-daily-use)
   - [2.1 Value types vs reference types](#21-value-types-vs-reference-types) · [2.2 Stack, heap and boxing](#22-stack-heap-and-boxing) · [2.3 class, struct or record?](#23-class-struct-or-record) · [2.4 Equality](#24-equality) · [2.5 Classes](#25-classes-state-constructors-and-invariants) · [2.6 Access modifiers](#26-access-modifiers) · [2.7 Inheritance](#27-inheritance-virtual-override-new) · [2.8 Abstract and sealed](#28-abstract-and-sealed) · [2.9 Interfaces](#29-interfaces) · [2.10 Composition over inheritance](#210-composition-over-inheritance) · [2.11 Enums](#211-enums) · [2.12 Nullable value types](#212-nullable-value-types) · [2.13 Nullable reference types](#213-nullable-reference-types) · [2.14 Generics basics](#214-generics-basics) · [2.15 Delegates and closures](#215-delegates-func-action-lambdas-and-closures) · [2.16 Casting](#216-casting-is-as-and-conversions) · [2.17 IDisposable and GC basics](#217-idisposable-and-gc-basics) · [2.18 Recap](#218-tier-1-recap-checklist) · [2.19 Check yourself](#219-check-yourself-tier-1)
3. [Tier 2: Important](#3-tier-2-important)
   - [3.1 Unions 🆕](#31-unions-and-exhaustive-switches--c-15) · [3.2 Closed hierarchies 🆕](#32-closed-hierarchies--c-15) · [3.3 Which "one of" tool?](#33-enum-union-closed-hierarchy-or-open-hierarchy) · [3.4 Result pattern](#34-the-result-pattern) · [3.5 Strongly typed IDs](#35-strongly-typed-ids) · [3.6 Generic constraints](#36-generic-constraints) · [3.7 Nullability attributes](#37-nullability-flow-attributes) · [3.8 Events](#38-events) · [3.9 Default interface members](#39-default-interface-members) · [3.10 SOLID](#310-solid-with-beforeafter-code) · [3.11 Strategy](#311-strategy) · [3.12 Factory](#312-factory) · [3.13 Decorator](#313-decorator) · [3.14 Builder and Options](#314-builder-and-options) · [3.15 csproj essentials](#315-csproj-essentials) · [3.16 Extension members 🆕](#316-extension-members--c-14) · [3.17 Check yourself](#317-check-yourself-tier-2)
4. [Tier 3: Advanced (expert territory)](#4-tier-3-advanced-expert-territory)
   - [4.1 Variance](#41-covariance-and-contravariance) · [4.2 Generic math](#42-static-abstract-members-and-generic-math) · [4.3 Expression trees](#43-expression-trees) · [4.4 Attributes and reflection](#44-attributes-and-reflection) · [4.5 Source generators](#45-source-generators) · [4.6 Interceptors](#46-interceptors-overview) · [4.7 readonly struct, ref struct, Span](#47-readonly-struct-ref-struct-and-span) · [4.8 How the runtime compiles generics](#48-how-the-runtime-compiles-generics) · [4.9 The GC in more depth](#49-the-garbage-collector-in-more-depth) · [4.10 Trimming and Native AOT](#410-trimming-and-native-aot) · [4.11 Check yourself](#411-check-yourself-tier-3)
5. [Tier 4: Legacy patterns and real gotchas](#5-tier-4-legacy-patterns-youll-still-see-and-real-gotchas) · [5.14 Check yourself](#514-check-yourself-tier-4)
6. [Recent releases, and the future](#6-recent-releases-and-the-future)
7. [Real-world patterns](#7-real-world-patterns)
8. [The craft: design judgement](#8-the-craft-design-judgement)
   - [8.1 Coupling and cohesion](#81-coupling-and-cohesion)
   - [8.2 When an abstraction earns its place](#82-when-an-abstraction-earns-its-place)
   - [8.3 Over-engineering, and how to recognise your own](#83-over-engineering-and-how-to-recognise-your-own)
   - [8.4 From a messy requirement to types, step by step](#84-from-a-messy-requirement-to-types-step-by-step)
   - [8.5 A refactoring walkthrough in small, tested steps](#85-a-refactoring-walkthrough-in-small-tested-steps)
   - [8.6 The code-review eye](#86-the-code-review-eye)
   - [8.7 Diagnosing memory problems](#87-diagnosing-memory-problems)
   - [8.8 Designing for change and backward compatibility](#88-designing-for-change-and-backward-compatibility)
   - [8.9 Design questions with reasoned answers](#89-design-questions-with-reasoned-answers)
   - [8.10 Getting better in the long run](#810-getting-better-in-the-long-run)
9. [Interview questions with answers](#9-interview-questions-with-answers)
10. [Exercises](#10-exercises)
11. [Exercise solutions](#11-exercise-solutions)
12. [One-page cheat sheet](#12-one-page-cheat-sheet)

---

# 1. What the C# type system is

## 1.1 Three roles, one stack

| | **C#** | **.NET** | **ASP.NET Core** |
|---|---|---|---|
| What is it? | A programming **language** | A **runtime** (CLR), base class library and SDK | A web **framework** (libraries you reference) |
| Main job | Express logic; reject wrong programs at compile time | Load, JIT-compile and run IL; manage memory; enforce type safety | Turn HTTP requests into calls to your code |
| Exists at runtime? | No, it became IL | Yes, it *is* the runtime | Yes, as assemblies |
| Relationship | One of several .NET languages (F#, VB) | Defines the **Common Type System** all of them share | Written in C# |

**Mental model.** In TypeScript the checker is a proof-reader that leaves the room before the program runs. In .NET the types are **part of the program**: they are compiled into the assembly as metadata, and the runtime uses them to lay out memory, dispatch virtual calls and check casts. That one difference explains most of what follows.

**Everything is an `object`.** There is one root type, `System.Object`. `int` is an alias for the struct `System.Int32`, which derives from `System.ValueType`, which derives from `object`. So even `5.ToString()` is a method call on a real type.

```text
System.Object
├── System.ValueType
│   ├── int, double, bool, DateTime, Guid ...   (structs)
│   ├── your struct / record struct
│   ├── your union                               (🆕 C# 15, compiled to a struct)
│   └── System.Enum → your enums
├── string, arrays, delegates
└── your class / record class
```

## 1.2 The same feature three ways

Feature: "a badge that shows a user's name and an optional role."

### Without the type system

```csharp
dynamic user = new Dictionary<string, object> { ["nam"] = "Ada" };   // typo
try { Console.WriteLine(user["name"].ToUpper()); }
catch (KeyNotFoundException e) { Console.WriteLine(e.Message); }
// → The given key 'name' was not present in the dictionary.
```

You find out when the program runs, maybe in production.

### With it

```csharp
Console.WriteLine(Badge.Format(new User("Ada", "admin")));   // → ADA (admin)
Console.WriteLine(Badge.Format(new User(Nam: "Ada")));       // ❌ CS1739: The best overload for 'User' does not have a parameter named 'Nam'

public sealed record User(string Name, string? Role = null);

public static class Badge
{
    public static string Format(User user) =>
        user.Name.ToUpperInvariant() + (user.Role is null ? "" : $" ({user.Role})");
}
```

### As a web endpoint

<!-- sketch -->
```csharp
// Program.cs of a web project (Microsoft.NET.Sdk.Web); see 06
var app = WebApplication.CreateBuilder(args).Build();
app.MapPost("/badge", (User user) => Badge.Format(user));
app.Run();
```

`User` and `Badge` did not change. ASP.NET Core inspects the handler's parameter types **at runtime** and knows how to bind JSON to a `User`. TypeScript can't do that, because its types are gone by then.

## 1.3 A concrete bug the type system catches

```csharp
static decimal Total(decimal unitPrice, int quantity, decimal taxRate) =>
    unitPrice * quantity * (1 + taxRate);

Console.WriteLine(Total(10m, 2, 0.20m));   // → 24.00
Console.WriteLine(Total(0.20m, 2, 10m));   // → 4.40    swapped, and it compiles!
```

Two `decimal`s with different meanings look the same to the compiler. Give the meanings names and the bug becomes impossible to write:

```csharp
static Money Total(Money unitPrice, int quantity, TaxRate tax) =>
    new(unitPrice.Amount * quantity * (1 + tax.Fraction));

Console.WriteLine(Total(new Money(10m), 2, new TaxRate(0.20m)).Amount);   // → 24.00
Total(new TaxRate(0.20m), 2, new Money(10m));   // ❌ CS1503: Argument 1: cannot convert from 'TaxRate' to 'Money'

public readonly record struct Money(decimal Amount);
public readonly record struct TaxRate(decimal Fraction);
```

The compiler catches typos for free. It catches **domain** mistakes only when you tell it about your domain. That is the theme of this whole guide.

## 1.4 Nominal typing (vs TypeScript's structural typing)

C# compares types by **name and declaration**, never by shape.

```csharp
IPoint p = new Vec2(1, 2);     // ❌ CS0266: Cannot implicitly convert type 'Vec2' to 'IPoint'. An explicit conversion exists
IPoint q = new Vec3(1, 2, 3);  // ✅ Vec3 says so explicitly

public interface IPoint { int X { get; } int Y { get; } }
public record Vec2(int X, int Y);                    // right shape, no declaration
public record Vec3(int X, int Y, int Z) : IPoint;    // declared
```

| | TypeScript (structural) | C# (nominal) |
|---|---|---|
| Compatible when | Members match | One type *declares* it derives from or implements the other |
| Two types with identical members | Interchangeable | Different, unrelated |
| `UserId` vs `OrderId` | Same type unless you add a "brand" trick | Different types, naturally (§3.5) |
| Adapting a type you don't own | Often automatic | Write an adapter, or 🆕 C# 14 extension members (which add members but do **not** make it implement an interface) |
| Anonymous shapes | `{ x: number }` anywhere | Tuples `(int X, int Y)`, compared by position; anonymous types stay local |

A few corners of C# *are* pattern-based: `foreach` needs only a suitable `GetEnumerator`, `await` a suitable `GetAwaiter`. Those are compiler conveniences, not type compatibility.

## 1.5 Types exist at runtime: reified generics vs erasure

"Reified" means *made real*. `List<int>` and `List<string>` are distinct types at runtime, and you can ask about them.

```csharp
object a = new List<int>();
Console.WriteLine(a is List<int>);       // → True
Console.WriteLine(a is List<string>);    // → False
Console.WriteLine(a.GetType());          // → System.Collections.Generic.List`1[System.Int32]
Console.WriteLine(TypeName<decimal>());  // → Decimal

static string TypeName<T>() => typeof(T).Name;   // T is known at runtime
```

| | C# / .NET | TypeScript | Java |
|---|---|---|---|
| `typeof(T)` inside a generic | ✅ | ❌ types erased | ❌ erased to bound |
| `x is List<int>` | ✅ | ❌ | ❌ |
| `List<int>` stores | raw `int`s, contiguous, no boxing | n/a | boxed `Integer`s |
| Deserialize into `T` | `JsonSerializer.Deserialize<Order>(json)` | needs a schema library | needs a type token |

**Does that make validation unnecessary?** No. The deserializer guarantees *shape and types*, not *meaning*:

```csharp
using System.Text.Json;

var o = JsonSerializer.Deserialize<Order>("""{ "Quantity": -5 }""")!;
Console.WriteLine(o.Quantity);               // → -5       right type, nonsense value
Console.WriteLine(o.Product is null);        // → True     declared non-nullable, yet null!

var strict = new JsonSerializerOptions { RespectNullableAnnotations = true, RespectRequiredConstructorParameters = true };
try { JsonSerializer.Deserialize<Order>("""{ "Quantity": -5 }""", strict); }
catch (JsonException) { Console.WriteLine("rejected"); }   // → rejected

public record Order(string Product, int Quantity);
```

> **Mentor rule:** *The type says what kind of thing it is. Validation says whether it makes sense.* Validate at the boundary and turn raw input into types that can't be invalid (§3.5).

Note the second line: `string` vs `string?` is the one part of the C# type system that **is** erased (it is only metadata). See §2.13.

## 1.6 From C# to machine code

```text
 Order.cs
    │  Roslyn (csc): parse, check types, run analyzers + source generators
    ▼
 Shop.dll  =  IL (portable bytecode) + metadata (every type, member, attribute)
    │  CLR loads the assembly, builds a method table per type
    ▼
 JIT, tier 0: compile a method quickly on its first call
    │  hot methods are counted and profiled
    ▼
 JIT, tier 1: recompile hot methods with inlining, devirtualization, PGO
    ▼
 native x64 / Arm64 code
```

| Who | Checks | When |
|---|---|---|
| **Roslyn** | Types, definite assignment, nullability, exhaustiveness | Build and in the editor |
| **CLR** | Casts, array bounds and array element types, missing members | Runtime |
| **JIT** | Nothing for you; it *exploits* types to go faster | Runtime |

There is no split like "tsc vs esbuild" here: **you can't get an assembly without passing the type check**. The alternative at the other end is **Native AOT**, which compiles IL to machine code at publish time (§4.10).

IL is readable. Paste C# into *sharplab.io* or use ILSpy to see what features become: `foreach` becomes `MoveNext()`, a record becomes a class with generated `Equals`, a lambda becomes a method on a hidden class.

## 1.7 Assemblies and NuGet

- An **assembly** (`.dll`) is the unit of deployment, versioning **and access control**: `internal` means "this assembly".
- It carries its own type information. There is nothing like `.d.ts` or DefinitelyTyped, because the metadata is always there and always matches the code.
- A **NuGet package** is a zip containing assemblies for one or more target frameworks, plus dependencies. `dotnet add package X` adds a `<PackageReference>`.
- A **namespace** is only a naming scheme. It is unrelated to assemblies: one assembly can hold many namespaces, and one namespace can span many assemblies.

| JS / TS | .NET |
|---|---|
| `package.json` | `.csproj` |
| `npm install` | `dotnet restore` (implicit in build) |
| `node_modules` per project | one shared cache in `~/.nuget/packages` |
| `export` | `public` |
| not exported | `internal` |
| `package-lock.json` | `packages.lock.json` (opt-in) |

## 1.8 How versions are released

- One .NET release every **November**, with one new C# version. Even numbers are LTS (3 years), odd are STS (2 years).
- The C# version is tied to the target framework. Setting `<LangVersion>` higher than the default is **unsupported**: a feature may need runtime types you don't have.
- New warnings can appear when you upgrade the SDK. `AnalysisLevel` controls most of them; pin the SDK with `global.json` so every machine and CI agree.

## 1.9 Setting up a project (30-second version)

```bash
mkdir Shop && cd Shop
dotnet new sln -n Shop                                # creates Shop.slnx (XML format, default since .NET 10)
dotnet new classlib -n Shop.Domain -o src/Shop.Domain
dotnet new console  -n Shop.App    -o src/Shop.App
dotnet sln add src/Shop.Domain src/Shop.App
dotnet add src/Shop.App reference src/Shop.Domain
dotnet run --project src/Shop.App
```

Splitting the domain into its own project is not ceremony. It makes the compiler enforce the direction of dependencies: `Shop.Domain` *cannot* use `Shop.App`, because project references can't be circular.

For experiments, one file is enough: `dotnet run demo.cs` (🆕 .NET 10).

---

# 2. Tier 1: Must know (daily use)

If you only learn this tier well, you can already work productively in any C# codebase.

## 2.1 Value types vs reference types

**Purpose**

Know what assignment does. It is the most important distinction in .NET, and the source of the most confusing beginner bugs.

**Example**

```csharp
var c1 = new PointClass { X = 1 };
var c2 = c1;          // copies the reference: two names, one object
c2.X = 99;
Console.WriteLine(c1.X);   // → 99

var s1 = new PointStruct { X = 1 };
var s2 = s1;          // copies the data: two independent values
s2.X = 99;
Console.WriteLine(s1.X);   // → 1

class  PointClass  { public int X; }
struct PointStruct { public int X; }
```

**How it works**

| | Value type | Reference type |
|---|---|---|
| Declared with | `struct`, `record struct`, `enum`, `union` 🆕 | `class`, `record`, `interface`, `delegate`, arrays, `string` |
| A variable holds | The data itself | A reference to an object |
| Assignment and passing | Copies the data | Copies the reference |
| Default value | All fields zeroed | `null` |
| Can be `null`? | Only as `T?` (§2.12) | Yes at runtime (§2.13) |
| Inheritance | Can't inherit or be inherited; can implement interfaces | Yes |

**Passing is by value either way.** By default a method receives a *copy of the variable*. For a class, that copy points at the same object:

```csharp
var order = new Order { Total = 10 };
Mutate(order);   Console.WriteLine(order.Total);   // → 20    same object
Replace(order);  Console.WriteLine(order.Total);   // → 20    only the local copy was redirected
ReplaceRef(ref order); Console.WriteLine(order.Total);  // → 0     `ref` passes the variable itself

static void Mutate(Order o) => o.Total = 20;
static void Replace(Order o) => o = new Order();
static void ReplaceRef(ref Order o) => o = new Order();

class Order { public decimal Total; }
```

**Pitfalls**

- `string` is a reference type that *feels* like a value: it is immutable and `==` compares content.
- Saying "objects are passed by reference" in an interview is a classic slip. References are passed **by value**.
- Mutating a copy of a struct does nothing to the original (§5.3).

**Mentor tip**

Ask "if I copy this and change the copy, should the original change?" If the question sounds silly (dates, money, coordinates), you want value semantics.

## 2.2 Stack, heap and boxing

**Purpose**

Understand where data lives, so you can reason about allocations without superstition.

**Example**

```csharp
int n = 42;
object boxed = n;        // boxing: allocates an object and copies 42 into it
n = 100;
Console.WriteLine(boxed);        // → 42      the box has its own copy
int back = (int)boxed;           // unboxing: type check, then copy out
try { long bad = (long)boxed; }  // must unbox to the exact type first
catch (InvalidCastException) { Console.WriteLine("can't unbox int as long"); }   // → can't unbox int as long
long ok = (long)(int)boxed;      // ✅
```

**How it works**

"Value types live on the stack" is a half-truth. **A value lives wherever its container lives:**

| Where the `int` is | Where it lives |
|---|---|
| Local variable in an ordinary method | Stack or CPU register |
| Field of a class | Heap, inside the object |
| Element of an `int[]` | Heap, inside the array |
| Local captured by a lambda | Heap, inside the closure object (§2.15) |
| Local that must survive an `await` | Usually heap, in the saved state |
| Converted to `object` or an interface | Heap, in a box |

Heap allocation is cheap in .NET (bump a pointer). The cost comes later: more garbage means more collections. Going the other way, recent JITs can prove that some objects never escape a method and put *them* on the stack. That is an optimization you may get, not one to rely on.

**Where boxing hides**

```csharp
int id = 7;
string s1 = string.Format("id={0}", id);   // boxes: the parameter is object
string s2 = $"id={id}";                    // ✅ no box: generic AppendFormatted<int>

IComparable c = id;                        // boxes: an interface is a reference type
Console.WriteLine(Max(3, 9));              // → 9      ✅ no box: constrained generic

static T Max<T>(T a, T b) where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;
```

**Pitfalls**

- Non-generic collections (`ArrayList`, `Hashtable`) box every value type. Use generic ones.
- `boxedA == boxedB` compares *references*, so two boxes of `42` are not equal. Use `Equals`.

**Mentor tip**

Don't chase boxes in ordinary code. Use a profiler or BenchmarkDotNet's `[MemoryDiagnoser]`, then fix hot paths only.

## 2.3 class, struct or record?

**Purpose**

C# has more ways to declare a type than most languages. The choice is about **semantics** first and performance second.

**Example**

```csharp
var a = new Money(10, "EUR");
var b = a with { Amount = 12 };                  // non-destructive copy
Console.WriteLine(a);                            // → Money { Amount = 10, Currency = EUR }
Console.WriteLine(a == new Money(10, "EUR"));    // → True      value equality
Console.WriteLine(new Customer(1) == new Customer(1));   // → False    identity

public readonly record struct Money(decimal Amount, string Currency);  // small value
public record OrderPlaced(int OrderId, DateTimeOffset At);             // immutable data message
public class Customer(int id)                                          // entity with identity and behaviour
{
    public int Id { get; } = id;
    public string Name { get; private set; } = "";
    public void Rename(string name) => Name = name;
}
```

**How it works**

| | `class` | `record` (class) | `struct` | `readonly record struct` |
|---|---|---|---|---|
| Category | Reference | Reference | Value | Value |
| `==` | Identity | All members | Not defined | All members |
| `Equals` | Identity | All members | All fields (may use slow reflection) | All members (generated, fast) |
| `ToString` | Type name | Members | Type name | Members |
| `with` | ❌ | ✅ | ✅ | ✅ |
| Positional properties | n/a (primary ctor parameters are *not* properties) | `init` | n/a | read-only |
| Inheritance | ✅ | ✅ (records only) | ❌ | ❌ |

**Decision guide**

```text
Does it have an identity that survives changes (Customer, Order)?  → class
Is it data that is equal when its contents are equal?
   ├─ small (about 16–24 bytes), or an ID / quantity wrapper       → readonly record struct
   └─ larger: DTO, event, command, config                          → record
Is it a service with dependencies and behaviour?                   → sealed class
Is it a buffer or an interop / hot-path type?                      → struct (measure!)
```

**Pitfalls**

- A positional `record struct` **without** `readonly` has *mutable* properties. Write `readonly record struct`.
- Record equality compares collection members **by reference**: two records with equal lists are not equal (§5.10).
- Don't use records for EF Core entities. Entities have identity, and value equality confuses change tracking.

**Mentor tip**

Default to `sealed class` for services and entities, `record` for data. Reach for structs when you can say why.

## 2.4 Equality

**Purpose**

Decide what "the same" means, and keep `==`, `Equals` and `GetHashCode` telling the same story. Dictionaries, sets, `Distinct` and `Contains` all depend on it.

**Example**

```csharp
var set = new HashSet<Sku> { new("ab-1") };
Console.WriteLine(set.Contains(new Sku("AB-1")));   // → True
Console.WriteLine(new Sku("x") == new Sku("X"));    // → True

public sealed class Sku(string code) : IEquatable<Sku>
{
    public string Code { get; } = code;

    public bool Equals(Sku? other) =>
        other is not null && string.Equals(Code, other.Code, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as Sku);
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Code);

    public static bool operator ==(Sku? a, Sku? b) => Equals(a, b);
    public static bool operator !=(Sku? a, Sku? b) => !(a == b);
}
```

**How it works**

| Mechanism | Dispatch | Default for classes |
|---|---|---|
| `a == b` | **Compile-time** type picks the operator | Reference comparison |
| `a.Equals(b)` | Virtual: runtime type decides | Reference comparison |
| `ReferenceEquals(a, b)` | None | Always reference |
| `IEquatable<T>.Equals(T)` | Used by generic collections; avoids boxing structs | n/a |
| `IEqualityComparer<T>` | Passed from outside; for "equal *for this purpose*" | n/a |

**The contract:** equal objects **must** have equal hash codes. The reverse isn't required. A dictionary finds the bucket by hash first, so break this rule and lookups silently miss.

A record writes all of the above for you. To customise one, write only the two typed methods:

```csharp
Console.WriteLine(new Tag("Sale") == new Tag("SALE"));   // → True

public sealed record Tag(string Name)
{
    public bool Equals(Tag? other) => other is not null && Name.Equals(other.Name, StringComparison.OrdinalIgnoreCase);
    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Name);
}
```

**Pitfalls**

- `==` on variables typed `object` or an interface compares references, even if the runtime type overloads `==`.
- Never build a hash from mutable members (§5.7).
- Combine members with `HashCode.Combine(a, b, c)`. Don't persist hash codes: `string` hashes are randomised per process.

**Mentor tip**

Need value equality? Make it a record. Need a different notion of equality in one place? Pass a comparer: `new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase)`.

## 2.5 Classes: state, constructors and invariants

**Purpose**

A class keeps data and the rules about that data in one place, so nobody can put the object in an invalid state.

**Example**

```csharp
var account = new Account("ACC-1");
account.Deposit(100);
Console.WriteLine(account.Balance);     // → 100
account.Balance = 1_000_000;            // ❌ CS0272: The property 'Account.Balance' cannot be used in this context because the set accessor is inaccessible
try { account.Withdraw(500); }
catch (InvalidOperationException e) { Console.WriteLine(e.Message); }   // → Insufficient funds

public sealed class Account
{
    private readonly List<string> _log = [];          // field: private, set once

    public Account(string number)                     // constructor: establishes validity
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        Number = number;
    }

    public string Number { get; }                     // get-only property
    public decimal Balance { get; private set; }      // readable by all, writable here
    public IReadOnlyList<string> Log => _log.AsReadOnly();   // expose a view, not the list

    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        Balance += amount;
        _log.Add($"+{amount}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount > Balance) throw new InvalidOperationException("Insufficient funds");
        Balance -= amount;
        _log.Add($"-{amount}");
    }
}
```

**How it works**

A constructor turns raw arguments into a valid object or throws. Every method then preserves validity. Those always-true rules are called **invariants** ("balance is never negative"). Encapsulation is not about hiding data for its own sake; it is about having *one* place that can break the rule.

**Property tools at a glance** (syntax details in [04](04-csharp-modern-syntax.md))

| Syntax | Meaning |
|---|---|
| `{ get; }` | Set in the constructor only |
| `{ get; init; }` | Set in the constructor or an object initializer |
| `required` | The caller *must* set it in the initializer |
| `{ get; private set; }` | Only this class changes it |
| `{ get; set => field = value.Trim(); }` 🆕 C# 14 | Logic without declaring a backing field |

**Pitfalls**

- `public List<Line> Lines { get; }` has no setter, but anyone can still call `Lines.Clear()`. Expose `IReadOnlyList<T>`.
- **Primary constructor parameters on classes are captured, mutable variables**, not readonly fields. If you need immutability, assign them to a `readonly` field.
- A class with public setters for everything and no methods is just a data bag (the "anemic model"). Fine for DTOs, a smell for domain objects.

**Mentor tip**

Name methods after what the business does: `order.Cancel(reason)`, not `order.Status = Cancelled`. The setter hides a rule somebody will forget.

## 2.6 Access modifiers

**Purpose**

Control who may depend on what. Everything public is a promise you must keep.

| Modifier | Accessible from |
|---|---|
| `private` | The same type (including nested types) |
| `private protected` | Derived types **in the same assembly** |
| `protected` | The type and derived types, in any assembly |
| `internal` | The same assembly |
| `protected internal` | Same assembly **or** derived types anywhere |
| `public` | Everywhere |
| `file` | The same source file (types only; loved by source generators) |

**Defaults:** members and nested types are `private`; top-level types are `internal`; interface members are `public`.

**Example**

```csharp
var s = new PriceService();
s.Round(1.005m);          // ❌ CS0122: 'PriceService.Round(decimal)' is inaccessible due to its protection level
Console.WriteLine(s.Net(10.129m));   // → 10.13

public class PriceService
{
    public decimal Net(decimal gross) => Round(gross);
    private decimal Round(decimal v) => Math.Round(v, 2);
}
```

**Pitfalls**

- `public` methods can't expose less visible types (*CS0050/CS0051: Inconsistent accessibility*).
- Access is enforced on the **type**, not the instance: one `Account` can read another `Account`'s private fields. That is what makes `Equals` easy to write.
- Reflection can bypass access modifiers. They are design tools, not security.

**Mentor tip**

Start with `internal sealed class`, and widen when someone really needs it. For tests, use `<InternalsVisibleTo Include="Shop.Tests" />` in the csproj instead of making things public.

## 2.7 Inheritance, virtual, override, new

**Purpose**

Let a derived type specialise a base type, with the runtime picking the right method. That is **polymorphism**.

**Example**

```csharp
Notifier n = new SmsNotifier();
Console.WriteLine(n.Send("hi"));    // → [log] SMS: hi      override: runtime type wins
Console.WriteLine(n.Channel());     // → base               new: compile-time type wins
Console.WriteLine(((SmsNotifier)n).Channel());   // → sms

public class Notifier
{
    public string Send(string msg) => "[log] " + Format(msg);  // the fixed algorithm...
    protected virtual string Format(string msg) => msg;        // ...with one replaceable step
    public string Channel() => "base";
}

public class SmsNotifier : Notifier
{
    protected override string Format(string msg) => "SMS: " + base.Format(msg);
    public new string Channel() => "sms";                      // hides; does not override
}
```

**How it works**

Methods are **non-virtual by default** (unlike Java and JS). The author must opt in with `virtual`. Each type has a method table; a virtual call looks up the slot in the *object's* table, and `override` replaces the slot. `new` creates a separate, unrelated method that shares the name.

| Keyword | Meaning |
|---|---|
| `virtual` | May be overridden |
| `override` | Replaces the base implementation in the same slot |
| `sealed override` | Overrides, and nobody below may override again |
| `new` | "I know I'm hiding it." Without it, you get warning CS0108 |
| `base.X()` | Calls the base version, non-virtually |

An override may return a **more derived type** (covariant returns): `override Dog Clone()` for a base `virtual Animal Clone()`.

**Construction order:** derived field initializers → base constructor → derived constructor body.

**Pitfalls**

- Calling a virtual method from a constructor runs derived code before the derived constructor has run (§5.5).
- `new` hiding is almost always an accident. Treat CS0108 as an error.
- You can't "un-inherit". A subclass gets every public member forever.

**Mentor tip**

Use inheritance only when the subclass can stand in for the base **everywhere** (Liskov, §3.10). "It would save me some code" is a reason for composition.

## 2.8 Abstract and sealed

**Purpose**

`abstract` says "incomplete, you must derive". `sealed` says "finished, you may not".

**Example**

```csharp
Exporter e = new CsvExporter();
Console.WriteLine(e.Export(["a", "b"]));   // → a;b (2 rows)
var x = new Exporter();                    // ❌ CS0144: Cannot create an instance of the abstract type or interface 'Exporter'

public abstract class Exporter
{
    public string Export(IReadOnlyList<string> rows) => $"{Render(rows)} ({rows.Count} rows)";
    protected abstract string Render(IReadOnlyList<string> rows);     // no body; must be overridden
}

public sealed class CsvExporter : Exporter
{
    protected override string Render(IReadOnlyList<string> rows) => string.Join(';', rows);
}
```

**How it works**

This is the **template method** pattern: the base owns the algorithm, the subclass fills in the blank.

| | Abstract class | Interface |
|---|---|---|
| Instance fields | ✅ | ❌ |
| Constructors | ✅ | ❌ |
| Implemented members | ✅ | ✅ (default members, §3.9) |
| Per class | Only one base | Many |
| Structs can use it | ❌ | ✅ |
| Says | "is a kind of", with shared code | "can do" |

**Pitfalls**

A `protected` field in an abstract base is a public promise to every subclass. Prefer private fields plus protected methods.

**Mentor tip**

Seal classes by default. It documents that you did not design for inheritance, lets the JIT devirtualize calls, and removing `sealed` later breaks nobody. Adding it later does.

## 2.9 Interfaces

**Purpose**

Describe *what* something can do, without saying how. Callers depend on the contract, and implementations can be swapped (production vs test, one provider vs another).

**Example**

```csharp
var time = new FixedClock(new DateTimeOffset(2026, 12, 24, 9, 0, 0, TimeSpan.Zero));
Console.WriteLine(new Greeter(time).Greet("Ada"));   // → Good morning, Ada

public interface IClock { DateTimeOffset Now { get; } }

public sealed class SystemClock : IClock { public DateTimeOffset Now => DateTimeOffset.Now; }
public sealed class FixedClock(DateTimeOffset now) : IClock { public DateTimeOffset Now => now; }   // for tests

public sealed class Greeter(IClock clock)
{
    public string Greet(string name) =>
        (clock.Now.Hour < 12 ? "Good morning, " : "Hello, ") + name;
}
```

(In real code, use the built-in `TimeProvider` abstract class for time. It exists for exactly this reason.)

**Explicit implementation** keeps a member off the class's public surface, and resolves name clashes:

```csharp
var r = new Report();
Console.WriteLine(((IJson)r).Render());   // → {}
Console.WriteLine(((IXml)r).Render());    // → <r/>
r.Render();                               // ❌ CS1061: 'Report' does not contain a definition for 'Render'

interface IJson { string Render(); }
interface IXml  { string Render(); }
class Report : IJson, IXml
{
    string IJson.Render() => "{}";
    string IXml.Render() => "<r/>";
}
```

**Pitfalls**

- Adding a member to a published interface breaks every implementer, unless you give it a default body (§3.9).
- One interface per class "because DI" is noise. An interface earns its place with a second implementation, a test double, or an assembly boundary.
- Casting a struct to an interface boxes it.

**Mentor tip**

Keep interfaces small and shaped by the **consumer**: `IOrderReader` with two methods beats `IOrderRepository` with fifteen.

## 2.10 Composition over inheritance

**Purpose**

Reuse behaviour by *holding* objects instead of *being* them. Inheritance gives you one axis of variation; real requirements have several.

**Before: a class per combination**

```csharp
abstract class Report { public abstract string Build(); }
class PdfReport : Report { public override string Build() => "pdf"; }
class EmailedPdfReport : PdfReport { /* + sending */ }
class EmailedEncryptedPdfReport : EmailedPdfReport { /* + encrypting */ }
class EmailedCsvReport { /* can't reuse the emailing part... */ }
```

**After: one class, independent parts**

```csharp
var job = new ReportJob(new CsvFormat(), [new EmailDelivery(), new DiskDelivery()]);
job.Run(["a", "b"]);
// → email: a,b
// → disk: a,b

interface IReportFormat { string Render(IReadOnlyList<string> rows); }
interface IDelivery { void Deliver(string content); }

sealed class CsvFormat : IReportFormat { public string Render(IReadOnlyList<string> rows) => string.Join(',', rows); }
sealed class EmailDelivery : IDelivery { public void Deliver(string c) => Console.WriteLine($"email: {c}"); }
sealed class DiskDelivery : IDelivery { public void Deliver(string c) => Console.WriteLine($"disk: {c}"); }

sealed class ReportJob(IReportFormat format, IReadOnlyList<IDelivery> deliveries)
{
    public void Run(IReadOnlyList<string> rows)
    {
        var content = format.Render(rows);
        foreach (var d in deliveries) d.Deliver(content);
    }
}
```

**How it works**

With F formats and D deliveries, inheritance needs up to F × D classes; composition needs F + D. Parts can also be chosen at runtime and tested alone.

**Pitfalls**

Composition isn't "never inherit". A shallow hierarchy with real substitutability (exceptions, `Stream`, framework base classes, closed hierarchies) is fine. Depth greater than two is where it starts to hurt.

**Mentor tip**

Say it aloud: "an `EmailedPdfReport` *is a* PDF report"? No. A report job *has a* format and *has* deliveries.

## 2.11 Enums

**Purpose**

Name a fixed set of simple constants.

**Example**

```csharp
OrderStatus s = OrderStatus.Paid;
Console.WriteLine(s);                                     // → Paid
Console.WriteLine((int)s);                                // → 1
Console.WriteLine(Enum.TryParse<OrderStatus>("shipped", ignoreCase: true, out var p) ? p : null);   // → Shipped

var perms = Permissions.Read | Permissions.Write;
Console.WriteLine(perms);                                 // → Read, Write
Console.WriteLine(perms.HasFlag(Permissions.Write));      // → True
perms &= ~Permissions.Write;                              // remove a flag
Console.WriteLine(perms);                                 // → Read

enum OrderStatus { New, Paid, Shipped }

[Flags]
enum Permissions { None = 0, Read = 1, Write = 2, Delete = 4, All = Read | Write | Delete }
```

**How it works**

An enum is a named integer (`int` by default; choose with `: byte`). The names exist only in metadata.

**Pitfalls**

- **An enum variable can hold any integer.** `(OrderStatus)42` is legal and doesn't throw. Check with `Enum.IsDefined` at boundaries. It also means a `switch` over an enum is never truly exhaustive (§5.6).
- `default` is `0`. Make `0` a sensible value or an explicit `Unknown`/`None`.
- Inserting a member in the middle renumbers the rest and corrupts stored data. Give explicit numbers to persisted enums.

**Mentor tip**

An enum carries *no data*. When one case needs extra fields ("Shipped has a tracking number"), switch to a union or closed hierarchy (§3.3). TypeScript guides say "avoid enums"; that advice doesn't transfer. C# enums are cheap and idiomatic.

## 2.12 Nullable value types

**Purpose**

Represent "no value" for types that can't be `null`: `int?`, `DateTime?`, `decimal?`.

**Example**

```csharp
int? age = null;
Console.WriteLine(age.HasValue);            // → False
Console.WriteLine(age ?? -1);               // → -1
Console.WriteLine(age + 1 is null);         // → True     operators "lift": null in, null out
Console.WriteLine(age > 18);                // → False
Console.WriteLine(age <= 18);               // → False    both false!

if (age is int a) Console.WriteLine(a);     // the clean way to unwrap
int n = age;                                // ❌ CS0266: Cannot implicitly convert type 'int?' to 'int'  (plus ⚠️ CS8629: may be null)
```

**How it works**

`int?` is `Nullable<int>`: a struct with a `bool` and an `int`. It is a real, different runtime type. Boxing is special-cased: a null `int?` boxes to `null`, and a non-null one boxes to a plain `int`.

**Pitfalls**

- `.Value` on null throws `InvalidOperationException`. Prefer `is int a`, `??` or `GetValueOrDefault()`.
- Comparisons with null are `false`, so `!(a > b)` is not the same as `a <= b`.

## 2.13 Nullable reference types

**Purpose**

Make "can this be null?" part of the signature, so the compiler finds `NullReferenceException`s before your users do.

**Example**

```csharp
Console.WriteLine(Describe(new Customer("Ada", null)));   // → Ada (no email)

static int EmailLength(Customer c) =>
    c.Email.Length;                      // ⚠️ CS8602: Dereference of a possibly null reference

static string Describe(Customer c) =>
    c.Email is null
        ? $"{c.Name} (no email)"
        : $"{c.Name} <{c.Email.Trim()}>";   // ✅ narrowed: known non-null here

record Customer(string Name, string? Email);
```

**How it works**

With `<Nullable>enable</Nullable>`, `string` means "not null" and `string?` means "maybe null". The compiler does flow analysis, like TypeScript's narrowing: after a null check the variable's state is *not-null*.

**Two kinds of `?`, one symbol**

| | `int?` | `string?` |
|---|---|---|
| What it is | A different type, `Nullable<int>` | The same type `string`, plus an annotation |
| At runtime | Real | **Erased** (metadata only) |
| Violation | Compile **error** | Compile **warning** |
| `typeof(X?)` | ✅ | ❌ |

**Common warnings and the honest fix**

| Code | Meaning | Fix |
|---|---|---|
| CS8602 | Dereferencing something maybe null | Check it, or use `?.` |
| CS8603 | Returning maybe-null from a non-null method | Return `T?`, or throw |
| CS8604 | Passing maybe-null to a non-null parameter | Check first |
| CS8618 | Non-null property not set by the constructor | `required`, constructor parameter, or `?` |
| CS8625 | Assigning the literal `null` to non-null | Make it `?` |

**Pitfalls**

- `!` (null-forgiving) silences the warning and does **nothing** at runtime, just like TypeScript's `!`.
- `= null!;` on properties is a lie that surfaces far away. Prefer `required`.
- Data from outside (JSON, reflection, old libraries) can still be null. Public library methods should keep `ArgumentNullException.ThrowIfNull(x)`.
- Arrays start full of nulls: `new string[3]` gives no warning and three nulls.

**Mentor tip**

Migrating an old project? Turn it on file by file with `#nullable enable`, starting from the types everyone uses. Turning it on globally and adding `!` everywhere gives you the noise without the safety.

## 2.14 Generics basics

**Purpose**

Write code once for many types, keeping full type safety and (for value types) full speed.

**Example**

```csharp
var cache = new Cache<string, int>(capacity: 2);
cache.Set("a", 1); cache.Set("b", 2); cache.Set("c", 3);
Console.WriteLine(cache.TryGet("a", out _));             // → False   evicted
Console.WriteLine(cache.TryGet("c", out var v) ? v : 0); // → 3
cache.Set("d", "four");        // ❌ CS1503: Argument 2: cannot convert from 'string' to 'int'

Console.WriteLine(FirstOr([1, 2, 3], 0));                // → 1    T inferred as int
Console.WriteLine(FirstOr<string>([], "none"));          // → none

static T FirstOr<T>(IReadOnlyList<T> items, T fallback) => items.Count > 0 ? items[0] : fallback;

public sealed class Cache<TKey, TValue>(int capacity) where TKey : notnull
{
    private readonly Dictionary<TKey, TValue> _map = [];
    private readonly Queue<TKey> _order = new();

    public void Set(TKey key, TValue value)
    {
        if (!_map.ContainsKey(key))
        {
            if (_map.Count == capacity) _map.Remove(_order.Dequeue());
            _order.Enqueue(key);
        }
        _map[key] = value;
    }

    public bool TryGet(TKey key, out TValue? value) => _map.TryGetValue(key, out value);
}
```

**How it works**

`Cache<string, int>` is a *closed constructed type* the runtime builds on first use. Inference works from **arguments** only, never from the return type, so `T x = Parse("1")` needs an explicit `Parse<int>("1")`. Inside the generic, you may use only what the constraints promise (§3.6).

**Pitfalls**

- `default(T)` is `null` for classes but `0` or a zeroed struct for value types.
- **`T?` without a constraint does not mean `Nullable<T>`.** For `T = int`, `T?` is just `int`, and "nothing" comes back as `0`. Add `where T : struct` if you need `Nullable<T>`.
- Each closed type has its *own* static fields: `Cache<string,int>` and `Cache<string,long>` share nothing static.

**Mentor tip**

Write the concrete version first. Make it generic when real uses show you what varies (§8.2), not at the first imagined one.

## 2.15 Delegates, Func, Action, lambdas and closures

**Purpose**

Treat behaviour as a value: pass it, store it, return it. A **delegate** is a type for "a method with this signature".

**Example**

```csharp
Func<decimal, decimal> discount = p => p * 0.9m;       // last type argument = return type
Action<string> log = Console.WriteLine;                // returns void; a method group
Predicate<int> even = n => n % 2 == 0;                 // Func<int, bool> by another name

log($"{discount(100m)}");                              // → 90.0

PriceRule rule = Halve;                                // custom delegate type: a *named* role
log($"{rule(10m, 3)}");                                // → 15
static decimal Halve(decimal price, int qty) => price * qty / 2;

delegate decimal PriceRule(decimal price, int quantity);
```

**How it works**

A delegate object holds a *target* (the instance, if any) and a *method pointer*. Delegates are nominal too: `Predicate<int>` and `Func<int, bool>` have the same shape but aren't assignable to each other.

They are also **multicast**. `a += b` builds a delegate that calls both in order and returns only the last result.

**Closures** capture *variables*, not values:

```csharp
var actions = new List<Action>();
for (int i = 0; i < 3; i++) actions.Add(() => Console.Write(i + " "));
actions.ForEach(a => a());        // → 3 3 3     one shared `i`
Console.WriteLine();

actions.Clear();
for (int i = 0; i < 3; i++) { int copy = i; actions.Add(() => Console.Write(copy + " ")); }
actions.ForEach(a => a());        // → 0 1 2     a fresh variable each time
Console.WriteLine();

Func<int> counter = MakeCounter();
counter(); counter();
Console.WriteLine(counter());     // → 3         state lives on the heap

static Func<int> MakeCounter() { int n = 0; return () => ++n; }
```

(`foreach` variables are fresh per iteration, so only `for` has this trap.)

The compiler moves captured variables into a hidden class. That means an allocation, and the captured objects stay alive as long as the delegate does. Write `static x => ...` to make capturing a compile error.

**Interface or delegate?** One operation, no state, no name needed → delegate. Several operations, or something you register in DI → interface.

**Pitfalls**

- `async` lambdas passed as `Action` become `async void`: exceptions crash the process. Use `Func<Task>`.
- Capturing `this` in a long-lived callback leaks the whole object (§5.8).

## 2.16 Casting: is, as and conversions

**Purpose**

Move between types explicitly, and know when it can fail.

**Example**

```csharp
object o = new Car("Red");

if (o is Car { Colour: "Red" } car) Console.WriteLine(car.Colour);   // → Red    test + cast in one step
var bike = o as Bike;                         // null if it isn't one; never throws
Console.WriteLine(bike is null);              // → True
try { _ = (Bike)o; }                          // throws if it isn't one
catch (InvalidCastException) { Console.WriteLine("not a bike"); }   // → not a bike

int big = 300;
Console.WriteLine((byte)big);                 // → 44     numeric cast: silently wraps
try { Console.WriteLine(checked((byte)big)); }
catch (OverflowException) { Console.WriteLine("overflow"); }        // → overflow

record Car(string Colour);
record Bike(int Gears);
```

**How it works**

Three different things share the cast syntax: **reference casts** (check the type, same object), **numeric and user-defined conversions** (create a new value) and **unboxing** (copy out of a box). Unlike TypeScript's `as`, a C# reference cast is really checked at runtime.

You can define conversions: `implicit operator` when it can never lose data or throw, `explicit operator` otherwise.

**Mentor tip**

Use a hard cast when a failure would be a bug: the exception at the right line is worth more than a `null` that explodes later. Use `is` when both outcomes are normal. A chain of `if (x is A) ... else if (x is B)` is asking for polymorphism or a union.

## 2.17 IDisposable and GC basics

**Purpose**

The garbage collector reclaims **memory** at some later time. It doesn't promptly close files, sockets or database connections. `IDisposable` is the contract for "clean up *now*".

**Example**

```csharp
using (var a = new Resource("A"))
{
    using var b = new Resource("B");
    Console.WriteLine("working");
}
// → working
// → dispose B      reverse order of creation
// → dispose A      even if an exception was thrown

sealed class Resource(string name) : IDisposable
{
    private bool _disposed;
    public void Dispose()
    {
        if (_disposed) return;            // must be safe to call twice
        _disposed = true;
        Console.WriteLine($"dispose {name}");
    }
}
```

**How it works**

`using` compiles to `try { } finally { x.Dispose(); }`. For async cleanup, implement `IAsyncDisposable` and write `await using`.

The GC finds everything reachable from its **roots** (statics, stack, handles) and frees the rest. It works in generations, since most objects die young (§4.9). You never free memory by hand, but you can *leak* it by keeping references: static lists, event handlers (§5.8), unbounded caches.

**Rules of thumb**

- You created it and it is `IDisposable` → you dispose it.
- It was injected → the container owns it. **Don't** dispose it.
- Your class holds a disposable field it created → your class implements `IDisposable`.
- Don't write a finalizer (`~Foo()`). Wrap native handles in `SafeHandle`.

**Pitfalls**

- `HttpClient` is the famous exception. Don't create and dispose one per request; use `IHttpClientFactory` (see [06](06-aspnetcore-guide.md)).
- Returning a disposable from inside its own `using` hands the caller a dead object.

## 2.18 Tier 1 recap checklist

- [ ] I can predict what `b = a; b.X = 1;` does for a class and for a struct.
- [ ] I can say where an `int` field of a class lives, and name two places boxing hides.
- [ ] I choose between `class`, `record` and `readonly record struct` by semantics.
- [ ] I know why `Equals` and `GetHashCode` change together.
- [ ] My objects can't be put in an invalid state from outside.
- [ ] I can explain `override` vs `new` with a base-typed variable.
- [ ] I reach for composition before a base class.
- [ ] Nullable is on, warnings are errors, and I rarely type `!`.
- [ ] I know what a closure captures, and when `using` is my job.

## 2.19 Check yourself: Tier 1

Answer *before* opening the answers. If you get one wrong, go back to the section, not just to the answer.

**Predict the output**

```csharp
object x = 1, y = 1;
Console.WriteLine(x == y);
Console.WriteLine(x.Equals(y));

string s1 = "ab", s2 = string.Concat("a", "b".ToString());
object o1 = s1, o2 = new string("ab".ToCharArray());
Console.WriteLine(s1 == s2);
Console.WriteLine(o1.Equals(o2));

int? n = null, m = null;
Console.WriteLine(n == m);
Console.WriteLine(n >= m);

A b = new B();
Console.WriteLine(b.M() + b.N());

class A { public virtual string M() => "A"; public string N() => "A"; }
class B : A { public override string M() => "B"; public new string N() => "B"; }
```

<details><summary>Answer</summary>

`False`, `True`: two boxes are two objects, but `Equals` compares the values.
`True`, `True`: `string` compares content in both.
`True`, `False`: every ordering comparison with null is false, even null `>=` null.
`BA`: `M` is overridden, so the runtime type decides; `N` is hidden, so the variable's type decides.
</details>

**Debug this.** "Adding points does nothing." Why, and what are two fixes?

```csharp
var team = new Team();
team.Score.Add(5);
Console.WriteLine(team.Score.Points);     // → 0

struct Score { public int Points; public void Add(int p) => Points += p; }
class Team { public Score Score { get; } }
```

<details><summary>Answer</summary>

The property returns a *copy* of the struct, and `Add` changes the copy. Fix A: make `Score` a `readonly record struct` with an `Add` that returns a new value, and assign it (`Score = Score.Add(5)` inside `Team`). Fix B: make it a class, if a score has an identity. Making the property a public field also "works", but gives up control over who changes it.
</details>

**Explain in your own words**

1. Why does C# make methods non-virtual by default? What does that protect?
2. A teammate says "structs are faster". What do you ask them?
3. Why is a nullable violation a warning for `string?` but an error for `int?`?
4. You own a class with a `FileStream` field. What are your obligations?

<details><summary>Hints</summary>

1. Every virtual method is a promise to all future subclasses. Opting in means the author thought about it.
2. "Faster at what, measured how?" They save allocations and give locality; they cost copies, and boxing when used through interfaces.
3. `Nullable<int>` is another type. `string?` is an annotation added to a language with a billion lines of existing code; an error would have broken all of them.
4. If you *created* it: implement `IDisposable` and dispose it. If it was *given* to you: agree who owns it, and make that visible.
</details>

---

# 3. Tier 2: Important

These are the features and habits that separate "writes C#" from "designs in C#".

## 3.1 Unions and exhaustive switches 🆕 C# 15

**Purpose**

Say "a value is exactly one of these types", and have the compiler check that you handled all of them. This is the feature TypeScript developers miss most in C#, and it finally exists.

**Example**

```csharp
Console.WriteLine(Describe(new Card("4242")));      // → card ending 4242     implicit conversion
Console.WriteLine(Describe(new Cash()));            // → cash
Payment bad = "paypal";                             // ❌ CS0029: Cannot implicitly convert type 'string' to 'Payment'

static string Describe(Payment p) => p switch       // no default arm needed
{
    Card c         => $"card ending {c.Last4}",
    BankTransfer t => $"transfer from {t.Iban}",
    Cash           => "cash",
};

public record Card(string Last4);
public record BankTransfer(string Iban);
public record Cash;

public union Payment(Card, BankTransfer, Cash);
```

Forget a case and the compiler tells you which:

```csharp
static string Describe(Payment p) => p switch       // ⚠️ CS8509: ... not exhaustive. For example, the pattern 'Cash' is not covered.
{
    Card c => c.Last4,
};

public record Card(string Last4);
public record Cash;
public union Payment(Card, Cash);
```

**How it works**

- The case types are ordinary types declared elsewhere. They need no common base, so `union Id(int, string)` is fine.
- The compiler generates a **struct** holding the value in an `object? Value` property, plus an implicit conversion from each case. Patterns look *through* the union at `Value`.
- Unions can be generic and can have methods (see the Result pattern, §3.4).
- `System.Text.Json` in .NET 11 reads and writes them.

**Compared with TypeScript**

| | TS discriminated union | C# union |
|---|---|---|
| Tag | You add a literal property (`kind: "card"`) | The runtime type is the tag |
| Missing case | Error, with the `never` trick | Warning CS8509, built in |
| Exists at runtime | No | Yes |
| Anonymous (`A \| B` inline) | ✅ | ❌ must be declared |

**Pitfalls**

- Missing cases are a **warning**. Turn it into an error: `<WarningsAsErrors>CS8509</WarningsAsErrors>`.
- Don't write a `_ =>` arm "to be safe". It switches off the check you came for.
- `default(Payment)` holds `null`, and an exhaustive switch over it throws `SwitchExpressionException`. Watch arrays and uninitialised fields.
- Warning CS8655 ("the pattern 'null' is not covered") means a case might be null. An unconstrained `T` is the usual cause, hence `where T : notnull` in §3.4.
- Value-type cases are boxed in the generated struct, so don't use a plain union in a hot numeric loop.

**Mentor tip**

Compare this with the "bag of optionals": `Status`, `CardLast4?`, `Iban?`, `Error?`. If your class has fields that are "only set when Status is X", it wants to be a union.

## 3.2 Closed hierarchies 🆕 C# 15

**Purpose**

A class hierarchy where the compiler knows **all** direct subtypes, so switches over it can be exhaustive. Use it when the cases share members.

**Example**

```csharp
Shipment s = new InTransit(7, "Berlin");
Console.WriteLine($"#{s.OrderId}: {Text(s)}");      // → #7: now in Berlin

static string Text(Shipment s) => s switch          // exhaustive without a default arm
{
    Pending       => "not shipped yet",
    InTransit t   => $"now in {t.Location}",
    Delivered d   => $"delivered {d.On:yyyy-MM-dd}",
};

public closed record class Shipment(int OrderId);   // closed = implicitly abstract
public sealed record Pending(int OrderId) : Shipment(OrderId);
public sealed record InTransit(int OrderId, string Location) : Shipment(OrderId);
public sealed record Delivered(int OrderId, DateOnly On) : Shipment(OrderId);
```

**How it works**

`closed` means only types **in the same assembly** may derive directly. The compiler can therefore list them all. A plain `abstract` class never gives you this, because another assembly might add a subclass tomorrow.

`sealed` = nobody may derive. `closed` = only we may derive. `abstract` = anybody may derive, and must.

**Pitfalls**

- A non-sealed child can itself be derived from. Seal the leaves unless you mean otherwise.
- Adding a case to a closed type in a *published library* breaks consumers' exhaustive switches. That is the point, but it makes it a breaking change.

**On .NET 10 or older?** Use an abstract record with a private constructor and nested sealed cases. You get the closed set but not the compiler's knowledge, so you still need a `_ => throw new UnreachableException()` arm.

## 3.3 Enum, union, closed hierarchy or open hierarchy?

| Question | `enum` | `union` 🆕 | `closed` hierarchy 🆕 | Open hierarchy / interface |
|---|---|---|---|---|
| Set of cases | Fixed | Fixed | Fixed (this assembly) | **Open**: anyone adds |
| Data per case | ❌ | ✅ | ✅ | ✅ |
| Shared members | ❌ | Only what you write on the union | ✅ base class | ✅ |
| Cases can be types you don't own | n/a | ✅ | ❌ | ❌ |
| Exhaustive switch | Not really | ✅ | ✅ | ❌ |
| One value in several "one ofs" | n/a | ✅ | ❌ | ✅ interfaces |

**The deeper choice** (sometimes called the *expression problem*):

- Cases are stable, **operations** keep growing → union or closed type + `switch`. A new operation is one new function.
- Operations are stable, **cases** keep growing → interface + polymorphism. A new case is one new class.

```text
Payment outcomes: Approved | Declined | Pending     → fixed set, many reports over it → union
Shipping carriers: one more every quarter           → interface IShippingCarrier
```

## 3.4 The Result pattern

**Purpose**

Put *expected* failures ("email already taken") in the return type, where the caller can't overlook them. Keep exceptions for the *unexpected*.

**Example**

```csharp
Console.WriteLine(Show(PlaceOrder("3")));      // → total 30
Console.WriteLine(Show(PlaceOrder("99")));     // → out_of_stock: only 5 left
Console.WriteLine(Show(PlaceOrder("abc")));    // → invalid: 'abc' is not a number

static Result<decimal> PlaceOrder(string input) =>
    ParseQuantity(input)
        .Bind(q => q <= 5 ? q : Error.Of<int>("out_of_stock", "only 5 left"))
        .Map(q => q * 10m);

static Result<int> ParseQuantity(string s) =>
    int.TryParse(s, out var n) ? n : new Error("invalid", $"'{s}' is not a number");

static string Show(Result<decimal> r) => r switch
{
    decimal total => $"total {total}",
    Error e       => $"{e.Code}: {e.Message}",
};

public sealed record Error(string Code, string Message)
{
    public static Result<T> Of<T>(string code, string message) where T : notnull => new Error(code, message);
}

public union Result<T>(T, Error) where T : notnull
{
    public Result<U> Map<U>(Func<T, U> f) where U : notnull          => this switch { T v => f(v), Error e => e };
    public Result<U> Bind<U>(Func<T, Result<U>> f) where U : notnull => this switch { T v => f(v), Error e => e };
}
```

**How it works**

`Map` transforms a success; `Bind` chains a step that may itself fail. Once an `Error` appears, the remaining steps are skipped. It is the same idea as chaining on a promise's success path.

**Exceptions or results?**

| Situation | Use |
|---|---|
| Bug: null argument, broken invariant | Exception |
| Infrastructure failure: database down | Exception |
| Business rule said no; validation failed; not found | Result |
| Simple parse or lookup | `TryX(out ...)` or `T?` |

**Pitfalls**

- Converting *everything* to results gives you Go's `if err != nil` in C#. Keep it to the application/domain layer.
- Ignoring a returned `Result` compiles silently.
- On .NET 10 or older, write `Result<T>` as a small class with `IsSuccess`, or use a library.

## 3.5 Strongly typed IDs

**Purpose**

Stop `customerId` and `orderId` from being swapped. TypeScript needs "branded types" for this; nominal C# needs one line.

**Example**

```csharp
var customer = CustomerId.New();
var order = OrderId.New();
Cancel(order, customer);
Cancel(customer, order);      // ❌ CS1503: Argument 1: cannot convert from 'CustomerId' to 'OrderId'

static void Cancel(OrderId order, CustomerId by) => Console.WriteLine("cancelled");   // → cancelled

public readonly record struct OrderId(Guid Value)    { public static OrderId New() => new(Guid.CreateVersion7()); }
public readonly record struct CustomerId(Guid Value) { public static CustomerId New() => new(Guid.CreateVersion7()); }
```

**Value objects: the same trick plus rules.** This is "parse, don't validate": once you hold an `Email`, it *is* valid, and nobody downstream checks again.

```csharp
Console.WriteLine(Email.TryParse("  Ada@Example.com ", out var e) ? e : "invalid");   // → ada@example.com
Console.WriteLine(Email.TryParse("nope", out _));                                     // → False

public sealed record Email
{
    public string Value { get; }
    private Email(string value) => Value = value;           // no way around TryParse

    public static bool TryParse(string? input, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Email? email)
    {
        var s = input?.Trim().ToLowerInvariant();
        email = s is { Length: > 2 } && s.IndexOf('@') is > 0 and var i && i < s.Length - 1 ? new Email(s) : null;
        return email is not null;
    }

    public override string ToString() => Value;
}
```

**How it works**

A `readonly record struct` around a `Guid` is the same 16 bytes with no heap allocation. The safety is free at runtime.

**Pitfalls**

- `default(OrderId)` is an empty Guid, and a struct can't forbid it. When validity really matters, use a sealed record class, as `Email` does.
- Frameworks see a wrapper. You need a value converter in EF Core, a `JsonConverter` for a plain JSON string, and `IParsable<T>` for route binding (see [06](06-aspnetcore-guide.md)).

**Mentor tip**

Start with IDs and money. Wrapping *every* string is a hobby, not a design.

## 3.6 Generic constraints

**Purpose**

Tell the compiler what `T` can do, so the generic code can use it.

| Constraint | Meaning |
|---|---|
| `where T : IComparable<T>` | Implements the interface (no boxing when called) |
| `where T : BaseClass` | Derives from it |
| `where T : class` / `class?` | Reference type / nullable reference type |
| `where T : struct` | Non-nullable value type; `T?` is then `Nullable<T>` |
| `where T : notnull` | Anything that isn't nullable |
| `where T : unmanaged` | Struct with no references inside (blittable) |
| `where T : new()` | Has a public parameterless constructor |
| `where T : Enum` / `Delegate` | Any enum / delegate |
| `where T : U` | Derives from another type parameter |
| `where T : allows ref struct` | An **anti**-constraint: `Span<T>`-like types are welcome too (§4.7) |

**Example**

```csharp
Console.WriteLine(MaxBy([new Item("a", 3), new Item("b", 7)], x => x.Price).Name);   // → b
MaxBy([new Item("a", 3)], x => x);     // ❌ CS0311: The type 'Item' cannot be used as type parameter 'TKey' ... no implicit reference conversion from 'Item' to 'IComparable<Item>'

static T MaxBy<T, TKey>(IEnumerable<T> items, Func<T, TKey> key) where TKey : IComparable<TKey>
{
    using var e = items.GetEnumerator();
    if (!e.MoveNext()) throw new InvalidOperationException("Empty sequence");
    var best = e.Current;
    while (e.MoveNext())
        if (key(e.Current).CompareTo(key(best)) > 0) best = e.Current;
    return best;
}

record Item(string Name, decimal Price);
```

**Pitfalls**

- Constraints are **not part of the signature**. You can't overload on them alone.
- There is no "or" constraint, no "has a method called X", and no constructor-with-arguments constraint. Pass a `Func<...>` factory, or use a static abstract member (§4.2).

## 3.7 Nullability flow attributes

**Purpose**

`?` can't express "non-null *when this returns true*". Attributes from `System.Diagnostics.CodeAnalysis` can. They are C#'s version of TypeScript's `x is T` predicates and `asserts`.

**Example**

```csharp
using System.Diagnostics.CodeAnalysis;

string? input = Environment.GetEnvironmentVariable("NO_SUCH_VARIABLE") ?? "abc";
if (IsPresent(input)) Console.WriteLine(input.Length);     // → 3    no warning

var svc = new Session();
svc.Start("Ada");
Console.WriteLine(svc.User.Length);                        // → 3    MemberNotNull told the compiler

static bool IsPresent([NotNullWhen(true)] string? s) => !string.IsNullOrWhiteSpace(s);

class Session
{
    public string? User { get; private set; }

    [MemberNotNull(nameof(User))]
    public void Start(string user) => User = user;
}
```

| Attribute | Promise |
|---|---|
| `[NotNullWhen(true)]` | Argument is non-null if the method returns `true` |
| `[MaybeNullWhen(false)]` | `out` value may be null if it returns `false` (as in `TryGetValue`) |
| `[NotNull]` | Non-null after the method returns (guards such as `ThrowIfNull`) |
| `[NotNullIfNotNull(nameof(x))]` | Result is non-null when `x` is |
| `[MemberNotNull(nameof(F))]` | `F` is non-null after this call |
| `[DoesNotReturn]` | The method always throws |
| `[AllowNull]` / `[DisallowNull]` | Setter accepts / rejects null although the getter says otherwise |

**Pitfalls**

These are promises *to the caller*. The compiler checks the method body for some of them, but not every way of lying.

## 3.8 Events

**Purpose**

Let an object announce that something happened without knowing who listens (the observer pattern).

**Example**

```csharp
var stock = new Stock();
EventHandler<StockLow> handler = (_, e) => Console.WriteLine($"{e.Sku}: only {e.Left} left");
stock.Low += handler;
stock.Remove("PEN", 8);            // → PEN: only 2 left
stock.Low -= handler;              // same delegate instance, or it won't unsubscribe
stock.Remove("PEN", 1);            // (silence)
stock.Low(stock, new("x", 0));     // ❌ CS0070: The event 'Stock.Low' can only appear on the left hand side of += or -= (except when used from within the type 'Stock')

public sealed record StockLow(string Sku, int Left);

public sealed class Stock
{
    private int _left = 10;
    public event EventHandler<StockLow>? Low;      // null when nobody has subscribed

    public void Remove(string sku, int qty)
    {
        _left -= qty;
        if (_left < 5) Low?.Invoke(this, new StockLow(sku, _left));
    }
}
```

**How it works**

An event is a delegate field with a fence around it: outsiders may only add or remove. Without the `event` keyword, anyone could invoke it or wipe out other subscribers with `=`.

**Pitfalls**

- Handlers run **synchronously, in order**. If one throws, the rest don't run and the publisher gets the exception.
- `x.Low -= (s, e) => ...` removes nothing, since that is a new delegate.
- The publisher holds references to its subscribers, which is the classic .NET leak (§5.8).

**Mentor tip**

Events suit UI code and in-process components. In server code, prefer an explicit collaborator, a `Channel<T>`, or a message bus: things you can await, retry and test.

## 3.9 Default interface members

**Purpose**

Add a member to a published interface without breaking everyone who implements it.

**Example**

```csharp
ILog log = new ConsoleLog();
log.Error("disk full");                  // → ERROR disk full
new ConsoleLog().Error("disk full");     // ❌ CS1061: 'ConsoleLog' does not contain a definition for 'Error'

public interface ILog
{
    void Write(string message);
    void Error(string message) => Write("ERROR " + message);     // added in v2, with a body
}

public sealed class ConsoleLog : ILog
{
    public void Write(string message) => Console.WriteLine(message);
}
```

**How it works**

The body lives on the interface and is reachable only *through* the interface. A class may still provide its own version. An interface can't have instance fields, so defaults can only be built from other members.

**Pitfalls**

- Calling a default member on a struct through the interface boxes it, and mutations go to the box.
- Test doubles and decorators silently inherit the default and may bypass your wrapper.

**Mentor tip**

Use it for *evolution*, not as multiple inheritance. For convenience helpers that nobody should override, use an extension method.

## 3.10 SOLID with before/after code

**Purpose**

Five heuristics for code that is easy to change. They are answers to pains, not laws. Know the pain first.

### S: Single responsibility

*One reason to change.* Pain: a tax change breaks the email.

```csharp
// Before: rules, storage and formatting in one place
class InvoiceBefore
{
    public decimal Net;
    public void Process()
    {
        var gross = Net * 1.2m;                              // finance changes this
        File.AppendAllText("invoices.txt", $"{gross}\n");    // ops changes this
        Console.WriteLine($"Dear customer, {gross:C}");      // marketing changes this
    }
}
```

```csharp
// After: each part changes alone
record Invoice(decimal Net) { public decimal Gross(decimal taxRate) => Net * (1 + taxRate); }
interface IInvoiceStore { void Save(Invoice invoice); }
interface IInvoiceMailer { void Send(Invoice invoice); }

class InvoiceProcessor(IInvoiceStore store, IInvoiceMailer mailer)
{
    public void Process(Invoice i) { store.Save(i); mailer.Send(i); }
}
```

### O: Open/closed

*Add behaviour by adding code, not by editing working code.* Pain: a `switch` on type that is repeated in six files.

```csharp
// Before: every new customer type edits this method (and its five cousins)
static decimal Discount(string type, decimal total) => type switch
{
    "vip" => total * 0.2m,
    "staff" => total * 0.3m,
    _ => 0,
};
Console.WriteLine(Discount("vip", 100));   // → 20.0
```

```csharp
// After: a new rule is a new class
IDiscount[] rules = [new VipDiscount(), new BulkDiscount()];
var cart = new Cart(Total: 100, Items: 12, IsVip: true);
Console.WriteLine(rules.Sum(r => r.For(cart)));   // → 25.00

record Cart(decimal Total, int Items, bool IsVip);
interface IDiscount { decimal For(Cart cart); }
class VipDiscount : IDiscount { public decimal For(Cart c) => c.IsVip ? c.Total * 0.2m : 0; }
class BulkDiscount : IDiscount { public decimal For(Cart c) => c.Items >= 10 ? c.Total * 0.05m : 0; }
```

Remember §3.3: for a *fixed* set of cases, a switch is the better design. Open/closed is for the axis that really grows.

### L: Liskov substitution

*A subtype must honour the promises of its base type.* Pain: code that works with the base breaks with one particular subclass.

```csharp
// Before: a square "is a" rectangle in geometry, but not in behaviour
Rectangle r = new Square();
r.Width = 4; r.Height = 5;
Console.WriteLine(r.Width * r.Height);     // → 25     the caller expected 20

class Rectangle { public virtual int Width { get; set; } public virtual int Height { get; set; } }
class Square : Rectangle
{
    public override int Width  { get => base.Width; set { base.Width = value; base.Height = value; } }
    public override int Height { get => base.Height; set { base.Width = value; base.Height = value; } }
}
```

```csharp
// After: no setters, no broken promise
IShape[] shapes = [new Rect(4, 5), new Sq(4)];
Console.WriteLine(shapes.Sum(s => s.Area));   // → 36

interface IShape { int Area { get; } }
record Rect(int W, int H) : IShape { public int Area => W * H; }
record Sq(int Side) : IShape { public int Area => Side * Side; }
```

The everyday smell: an override that throws `NotSupportedException`.

### I: Interface segregation

*Don't force clients to depend on methods they don't use.* Pain: a test double with fourteen `throw new NotImplementedException()`.

```csharp
// Before
interface IProductRepository { object? Find(int id); void Add(object p); void Delete(int id); void BulkImport(Stream s); }

// After: split by what callers need; one class may still implement both
interface IProductReader { object? Find(int id); }
interface IProductWriter { void Add(object p); void Delete(int id); }
class PriceLabel(IProductReader products) { public string For(int id) => products.Find(id)?.ToString() ?? "?"; }
```

### D: Dependency inversion

*High-level policy owns the abstraction; low-level detail implements it.* Pain: you can't test checkout without a real SMTP server.

```csharp
// Before
class CheckoutBefore { public void Pay() => new SmtpSender().Send("paid"); }   // welded to SMTP
class SmtpSender { public void Send(string m) { /* network */ } }
```

```csharp
// After
var fake = new FakeSender();
new Checkout(fake).Pay();
Console.WriteLine(fake.Sent.Single());    // → paid

interface IReceiptSender { void Send(string message); }                   // owned by checkout
class Checkout(IReceiptSender receipts) { public void Pay() => receipts.Send("paid"); }
class FakeSender : IReceiptSender { public List<string> Sent { get; } = []; public void Send(string m) => Sent.Add(m); }
```

**Dependency inversion** is the principle, **dependency injection** is passing it in through the constructor, and a **DI container** is a tool that does the `new`-ing. You can have the first two without the third. Container and lifetimes: [06](06-aspnetcore-guide.md).

**Mentor tip**

The common failure is over-applying SOLID: five interfaces, each with one implementation, for a CRUD form. Refactor *towards* these shapes when the pain appears. §8.3 shows what over-applying each letter looks like.

## 3.11 Strategy

**Purpose**

Choose an algorithm at runtime. In C#, a delegate is often all the pattern you need.

**Example**

```csharp
var strategies = new Dictionary<string, Func<decimal, decimal>>
{
    ["standard"] = weight => 5m,
    ["express"]  = weight => 10m + weight * 2,
};
Console.WriteLine(strategies["express"](3));      // → 16

IShippingStrategy s = new FreeOver(50, new FlatRate(5));
Console.WriteLine(s.Cost(orderTotal: 60));        // → 0
Console.WriteLine(s.Cost(orderTotal: 20));        // → 5

interface IShippingStrategy { decimal Cost(decimal orderTotal); }
sealed class FlatRate(decimal fee) : IShippingStrategy { public decimal Cost(decimal t) => fee; }
sealed class FreeOver(decimal limit, IShippingStrategy otherwise) : IShippingStrategy
{
    public decimal Cost(decimal t) => t >= limit ? 0 : otherwise.Cost(t);
}
```

**You already use it:** `OrderBy(x => x.Price)`, `IComparer<T>`, `JsonNamingPolicy`.

## 3.12 Factory

**Purpose**

Put "which class, and how to build it" in one place. Use it when construction needs a decision, may fail, or needs runtime data that DI can't supply.

**Example**

```csharp
var parser = ParserFactory.For("orders.csv");
Console.WriteLine(parser.GetType().Name);              // → CsvParser
Console.WriteLine(Temperature.FromFahrenheit(212).Celsius);   // → 100

interface IParser;
sealed class CsvParser : IParser;
sealed class JsonParser : IParser;

static class ParserFactory
{
    public static IParser For(string file) => Path.GetExtension(file).ToLowerInvariant() switch
    {
        ".csv"  => new CsvParser(),
        ".json" => new JsonParser(),
        var ext => throw new NotSupportedException($"No parser for '{ext}'"),
    };
}

// Static factory method: a constructor with a name
readonly record struct Temperature
{
    public double Celsius { get; }
    private Temperature(double c) => Celsius = c;
    public static Temperature FromCelsius(double c) => new(c);
    public static Temperature FromFahrenheit(double f) => new((f - 32) * 5 / 9);
}
```

**Mentor tip**

With DI, the simplest factory is a registered `Func<Key, IThing>` or a **keyed service**. A static `CreateAsync` method is also the standard answer to "constructors can't be async".

## 3.13 Decorator

**Purpose**

Add behaviour around an object (caching, logging, retries) without touching it, by wrapping it in something with the same interface.

**Example**

```csharp
IPrices prices = new LoggingPrices(new CachedPrices(new SlowPrices()));
prices.Get("PEN");
prices.Get("PEN");
// → get PEN
// → (slow lookup)
// → get PEN              second time served from the cache

interface IPrices { decimal Get(string sku); }

sealed class SlowPrices : IPrices
{
    public decimal Get(string sku) { Console.WriteLine("(slow lookup)"); return 2.5m; }
}

sealed class CachedPrices(IPrices inner) : IPrices
{
    private readonly Dictionary<string, decimal> _cache = [];
    public decimal Get(string sku) => _cache.TryGetValue(sku, out var p) ? p : _cache[sku] = inner.Get(sku);
}

sealed class LoggingPrices(IPrices inner) : IPrices
{
    public decimal Get(string sku) { Console.WriteLine($"get {sku}"); return inner.Get(sku); }
}
```

**You already use it:** `new GZipStream(new FileStream(...))`, `DelegatingHandler` for `HttpClient`, ASP.NET Core middleware.

**Pitfalls**

Order matters: logging outside the cache logs every call, inside it logs only misses. The built-in DI container has no `Decorate` method, so you register a factory lambda (§7.2) or use a library.

## 3.14 Builder and Options

**Purpose**

Construct something with many optional parts, step by step, and validate it at the end.

**Example: is a builder even needed?** C# object initializers with `required` and `init` cover most uses:

```csharp
var o = new HttpOptions { BaseUrl = "https://api.example.com", Retries = 5 };
Console.WriteLine($"{o.BaseUrl} {o.Retries} {o.Timeout.TotalSeconds}");   // → https://api.example.com 5 30
var bad = new HttpOptions { Retries = 1 };   // ❌ CS9035: Required member 'HttpOptions.BaseUrl' must be set in the object initializer or attribute constructor

public sealed record HttpOptions
{
    public required string BaseUrl { get; init; }
    public int Retries { get; init; } = 3;
    public TimeSpan Timeout { get; init; } = TimeSpan.FromSeconds(30);
}
```

**A builder earns its place** when construction has steps, rules between parts, or a mutable phase followed by an immutable result:

```csharp
var sql = new QueryBuilder("orders").Where("total > 100").Where("status = 'paid'").OrderBy("total").Build();
Console.WriteLine(sql);
// → SELECT * FROM orders WHERE total > 100 AND status = 'paid' ORDER BY total

public sealed class QueryBuilder(string table)       // for illustration: real code must use SQL parameters
{
    private readonly List<string> _where = [];
    private string? _orderBy;

    public QueryBuilder Where(string condition) { _where.Add(condition); return this; }   // `return this` = fluent
    public QueryBuilder OrderBy(string column) { _orderBy = column; return this; }

    public string Build() =>
        $"SELECT * FROM {table}"
        + (_where.Count > 0 ? " WHERE " + string.Join(" AND ", _where) : "")
        + (_orderBy is null ? "" : $" ORDER BY {_orderBy}");
}
```

**The Options pattern** is .NET's standard for typed configuration: a plain class bound from config, validated, and injected as `IOptions<T>`.

```csharp
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

var config = new ConfigurationBuilder()
    .AddInMemoryCollection(new Dictionary<string, string?> { ["Mail:Host"] = "smtp.example.com", ["Mail:Port"] = "70000" })
    .Build();

var services = new ServiceCollection();
services.AddOptions<MailOptions>().Bind(config.GetSection("Mail")).ValidateDataAnnotations();   // + .ValidateOnStart() in a host

using var provider = services.BuildServiceProvider();
try { _ = provider.GetRequiredService<IOptions<MailOptions>>().Value; }
catch (OptionsValidationException) { Console.WriteLine("bad Mail settings"); }   // → bad Mail settings

public sealed class MailOptions
{
    [Required] public string Host { get; set; } = "";
    [Range(1, 65535)] public int Port { get; set; } = 25;
}
```

| Inject | Lifetime | Sees changes? |
|---|---|---|
| `IOptions<T>` | Singleton | No |
| `IOptionsSnapshot<T>` | Scoped | Once per request |
| `IOptionsMonitor<T>` | Singleton | Yes, with `OnChange` |

## 3.15 csproj essentials

**Purpose**

The project file is C#'s `package.json` and `tsconfig.json` in one. SDK-style projects are short because all `.cs` files under the folder are included automatically.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net11.0</TargetFramework>           <!-- or TargetFrameworks: net10.0;net11.0 -->
    <OutputType>Exe</OutputType>                         <!-- omit for a library -->
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Some.Package" Version="1.2.3" />
    <ProjectReference Include="..\Shop.Domain\Shop.Domain.csproj" />
    <InternalsVisibleTo Include="Shop.Tests" />
  </ItemGroup>
</Project>
```

| Property | What it does |
|---|---|
| `Nullable` | Nullable reference type analysis (§2.13) |
| `WarningsAsErrors` | Promote only the listed codes, e.g. `CS8509;nullable` |
| `NoWarn` | Suppress codes. Prefer `#pragma` or `.editorconfig` with a reason |
| `AnalysisLevel` | How many built-in code-quality rules run |
| `GenerateDocumentationFile` | Emit XML docs; warns about undocumented public members |
| `PublishAot` / `PublishTrimmed` | Native AOT / trimming (§4.10) |
| `InvariantGlobalization` | Drop culture data, for smaller containers |

**Files that apply to many projects**

| File | Role |
|---|---|
| `Directory.Build.props` | Shared properties for every project below it. Put the baseline here |
| `Directory.Packages.props` | Central package versions; projects then omit `Version` |
| `global.json` | Pins the SDK version |
| `.editorconfig` | Style and analyzer severities |
| `Shop.slnx` | The solution |

**Mentor tip**

`dotnet build -getProperty:LangVersion` prints the evaluated value of any property. It settles most "why isn't my setting applied?" questions.

## 3.16 Extension members 🆕 C# 14

**Purpose**

Add methods, and now also **properties, static members and operators**, to a type you don't own. C# 15 adds indexers.

**Example**

```csharp
Console.WriteLine(new[] { 1, 2, 3 }.IsEmpty);          // → False
Console.WriteLine(DateOnly.Christmas(2026).DayOfWeek); // → Friday    called on the type itself
Console.WriteLine("hello world".Truncate(5));          // → hello…

public static class Extensions
{
    extension<T>(IReadOnlyCollection<T> source)        // receiver: instance members
    {
        public bool IsEmpty => source.Count == 0;
    }

    extension(DateOnly)                                // no name: static members
    {
        public static DateOnly Christmas(int year) => new(year, 12, 25);
    }

    // the classic syntax still works and is still fine
    public static string Truncate(this string s, int max) => s.Length <= max ? s : s[..max] + "…";
}
```

**How it works**

Pure compile-time sugar for static calls. Extensions can't see private members, aren't virtual, and **don't make a type implement an interface**. A real member always wins over an extension of the same name.

**Pitfalls**

If the library later adds a member with your extension's name, your code silently switches to it on the next compile. Syntax details are in [04](04-csharp-modern-syntax.md).

## 3.17 Check yourself: Tier 2

**Which tool?** Pick one (enum, union, closed hierarchy, interface, `Result`, exception, strongly typed value) and say why.

1. The outcome of "redeem gift card": redeemed, expired, already used (with the date), unknown code.
2. Export formats, where customers can install their own.
3. Weekday.
4. The connection string is missing at start-up.
5. AST nodes of a small formula language: number, sum, product. You'll write an evaluator, a printer and an optimiser.
6. Weight in kilograms, where a supplier sends pounds.

<details><summary>Answers</summary>

1. **Union** as the result: a fixed set, one case carries data, and the caller must handle all of them.
2. **Interface**: the set is open, and other assemblies add to it.
3. **Enum** (`DayOfWeek` exists): fixed, no data.
4. **Exception**, at start-up (`ValidateOnStart`): nobody can continue meaningfully.
5. **Closed hierarchy** or union: cases are stable, *operations* grow (§3.3). Shared members such as a source position favour the hierarchy.
6. **Strongly typed value** with named factories: `Weight.FromPounds(5)`. The Mars Climate Orbiter was lost to exactly this kind of mix-up.
</details>

**Debug this.** The event handler can't be removed:

```csharp
var shop = new Shop();
shop.Sold += (_, item) => Console.WriteLine($"sold {item}");
shop.Sold -= (_, item) => Console.WriteLine($"sold {item}");
shop.Sell("pen");        // → sold pen     still subscribed

class Shop { public event EventHandler<string>? Sold; public void Sell(string i) => Sold?.Invoke(this, i); }
```

<details><summary>Answer</summary>

Two identical-looking lambdas are two different delegates, so `-=` finds nothing to remove and says nothing. Keep the delegate in a variable, or use a named method.
</details>

**Explain in your own words**

1. Give an example where the open/closed principle and an exhaustive `switch` point in opposite directions. How do you choose?
2. Why does `where T : IComparable<T>` avoid boxing when a parameter of type `IComparable<T>` doesn't?
3. What does `Email.TryParse` buy you compared with `bool IsValidEmail(string)`?
4. When does dependency inversion make code *worse*?

<details><summary>Hints</summary>

1. Ask which grows, cases or operations.
2. With the constraint, the JIT compiles for the exact `T`. With an interface-typed parameter, the value must first become an object.
3. The *knowledge* that it's valid travels with the value. With a `bool`, every later method must trust or repeat the check.
4. When the "detail" is stable and pure (string formatting, maths), the abstraction adds a hop and hides nothing.
</details>

---

# 4. Tier 3: Advanced (expert territory)

You'll use most of these through libraries long before you write them yourself. Learn to recognise them, then come back when you need one.

## 4.1 Covariance and contravariance

**Purpose**

Decide when `Something<Dog>` may be used as `Something<Animal>`.

**Example**

```csharp
IEnumerable<Dog> dogs = [new Dog()];
IEnumerable<Animal> animals = dogs;              // ✅ covariant: it only hands animals out

Action<Animal> feedAny = a => Console.WriteLine($"feeding {a.GetType().Name}");
Action<Dog> feedDog = feedAny;                   // ✅ contravariant: it only takes them in
feedDog(new Dog());                              // → feeding Dog

List<Animal> list = new List<Dog>();             // ❌ CS0029: Cannot implicitly convert type 'List<Dog>' to 'List<Animal>'

class Animal;
class Dog : Animal;
class Cat : Animal;
```

If the last line compiled, `list.Add(new Cat())` would put a cat in a list of dogs.

**Declaring it yourself**

```csharp
ISource<Animal> s = new Kennel();       // out: Dog → Animal
ISink<Dog> k = new Shelter();           // in:  Animal → Dog
Console.WriteLine(s.Next().GetType().Name);   // → Dog
k.Put(new Dog());                             // → took Dog

interface ISource<out T> { T Next(); }        // T only in output positions
interface ISink<in T>    { void Put(T item); } // T only in input positions

class Kennel : ISource<Dog> { public Dog Next() => new(); }
class Shelter : ISink<Animal> { public void Put(Animal a) => Console.WriteLine($"took {a.GetType().Name}"); }
class Animal;
class Dog : Animal;
```

**How it works**

| | Keyword | T appears in | Direction | Examples |
|---|---|---|---|---|
| Covariant | `out` | Return values | `X<Dog>` → `X<Animal>` | `IEnumerable<out T>`, `IReadOnlyList<out T>`, `Func<out R>` |
| Contravariant | `in` | Parameters | `X<Animal>` → `X<Dog>` | `Action<in T>`, `IComparer<in T>` |
| Invariant | none | Both | Neither | `List<T>`, `IList<T>`, `Task<T>` |

TypeScript infers variance from the structure. C# makes you **declare** it, and only on interfaces and delegates.

**Pitfalls**

- Variance works for **reference types only**. `IEnumerable<int>` isn't an `IEnumerable<object>`, because the element's memory layout differs.
- `Task<Dog>` isn't a `Task<Animal>`: `Task<T>` is a class. `await` it first.
- Arrays are covariant for historical reasons, unsafely (§5.2).

**Mentor tip**

Accept `IEnumerable<T>` or `IReadOnlyList<T>` parameters, and your callers get covariance for free.

## 4.2 Static abstract members and generic math

**Purpose**

Let an interface demand **static** members: operators, `Zero`, `Parse`, factory methods. Generic code can then call them on `T`.

**Example**

```csharp
using System.Numerics;

Console.WriteLine(Sum([1, 2, 3]));                  // → 6
Console.WriteLine(Sum([1.5m, 2.5m]));               // → 4.0
Console.WriteLine(Sum([new Money(5), new Money(7)]));   // → Money { Amount = 12 }

static T Sum<T>(IEnumerable<T> items) where T : IAdditionOperators<T, T, T>, IAdditiveIdentity<T, T>
{
    var total = T.AdditiveIdentity;                 // a static member, called on the type parameter
    foreach (var i in items) total += i;
    return total;
}

readonly record struct Money(decimal Amount) : IAdditionOperators<Money, Money, Money>, IAdditiveIdentity<Money, Money>
{
    public static Money AdditiveIdentity => new(0);
    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
}
```

It isn't only for maths. "Every message knows its own topic" is a type-level fact:

```csharp
Console.WriteLine(TopicOf<OrderPlaced>());     // → orders.placed    no instance needed

static string TopicOf<T>() where T : IMessage => T.Topic;

interface IMessage { static abstract string Topic { get; } }
record OrderPlaced(int Id) : IMessage { public static string Topic => "orders.placed"; }
```

**How it works**

For value types the runtime compiles a specialised copy per `T`, so `Sum<int>` is as fast as a hand-written loop. For ordinary numeric code, use `INumber<T>`, which bundles everything. The "self type" shape `where T : IFoo<T>` (the *curiously recurring template pattern*) lets the interface mention the implementing type.

**Pitfalls**

- You can only call them through a **type parameter**, not on the interface: `IMessage.Topic` doesn't compile.
- An interface with static abstract members can't be used as a type argument itself.

**Mentor tip**

The one you'll implement most is `IParsable<T>`: give your ID types `Parse`/`TryParse` and minimal APIs can bind them from a route.

## 4.3 Expression trees

**Purpose**

Represent code as **data** that a library can inspect. That is how EF Core turns your lambda into SQL.

**Example**

```csharp
using System.Linq.Expressions;

Func<Product, bool> code = p => p.Price > 10;                  // compiled: can only be run
Expression<Func<Product, bool>> data = p => p.Price > 10;      // a tree: can be read

var body = (BinaryExpression)data.Body;
Console.WriteLine(body.NodeType);                              // → GreaterThan
Console.WriteLine(((MemberExpression)body.Left).Member.Name);  // → Price
Console.WriteLine(data);                                       // → p => (p.Price > 10)
Console.WriteLine(data.Compile()(new Product("Pen", 12)));     // → True

Expression<Func<Product, bool>> no = p => p is { Price: > 10 };   // ❌ CS8122: An expression tree may not contain an 'is' pattern-matching operator

record Product(string Name, int Price);
```

**Same lambda, two meanings.** The *target type* decides:

| Written against | Method takes | Runs |
|---|---|---|
| `IEnumerable<T>.Where` | `Func<T, bool>` | In your process |
| `IQueryable<T>.Where` | `Expression<Func<T, bool>>` | Translated, e.g. to SQL in the database |

**Building one dynamically**, for a "sort by the column the user clicked" screen:

```csharp
using System.Linq.Expressions;

Product[] items = [new("Pen", 3), new("Mug", 9), new("Bag", 5)];
var sorted = items.AsQueryable().OrderBy(By<Product>("Price"));
Console.WriteLine(string.Join(",", sorted.Select(p => p.Name)));   // → Pen,Bag,Mug

static Expression<Func<T, object>> By<T>(string property)
{
    var p = Expression.Parameter(typeof(T), "p");
    var body = Expression.Convert(Expression.Property(p, property), typeof(object));   // box value types
    return Expression.Lambda<Func<T, object>>(body, p);
}

record Product(string Name, int Price);
```

**Pitfalls**

- Expression trees support an old subset of C#: no statement bodies, `await`, pattern matching, or `?.`.
- Calling your own method inside a query compiles, then fails at runtime when EF Core can't translate it.
- `Compile()` is slow. Cache the delegate.
- Never pass raw user input as the property name. Check it against an allow-list.

## 4.4 Attributes and reflection

**Purpose**

**Attributes** attach metadata to code. **Reflection** reads that metadata, and types in general, at runtime. Together they power serializers, test runners, validation, DI and routing.

**Example: a tiny validator**

```csharp
using System.Reflection;

foreach (var error in Validate(new SignUp { Name = "Ada Lovelace", City = "" })) Console.WriteLine(error);
// → Name: at most 5 characters
// → City: at least 1 characters

static IEnumerable<string> Validate(object model)
{
    foreach (var prop in model.GetType().GetProperties())
    {
        if (prop.GetCustomAttribute<LengthBetweenAttribute>() is not { } rule) continue;
        var length = (prop.GetValue(model) as string)?.Length ?? 0;
        if (length < rule.Min) yield return $"{prop.Name}: at least {rule.Min} characters";
        if (length > rule.Max) yield return $"{prop.Name}: at most {rule.Max} characters";
    }
}

[AttributeUsage(AttributeTargets.Property)]
sealed class LengthBetweenAttribute(int min, int max) : Attribute
{
    public int Min => min;
    public int Max => max;
}

class SignUp
{
    [LengthBetween(1, 5)] public string Name { get; set; } = "";
    [LengthBetween(1, 20)] public string City { get; set; } = "";
}
```

**How it works**

An attribute does **nothing by itself**. It is inert data in the assembly until some code looks for it. Its arguments must be compile-time constants, `typeof(...)`, or arrays of those. Generic attributes work too: `[Validator<OrderValidator>]`.

**Handy reflection calls**

```csharp
using System.Reflection;

var types = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => t is { IsClass: true, IsAbstract: false } && t.IsAssignableTo(typeof(IJob)));
foreach (var t in types)
{
    var job = (IJob)Activator.CreateInstance(t)!;
    job.Run();                                                   // → cleaning
}

var closed = typeof(List<>).MakeGenericType(typeof(int));        // open generic → List<int>
Console.WriteLine(closed == typeof(List<int>));                  // → True

interface IJob { void Run(); }
class Cleanup : IJob { public void Run() => Console.WriteLine("cleaning"); }
```

**Pitfalls**

- Strings instead of symbols: renames break it silently. Use `nameof`.
- It is much slower than a direct call. Look things up once, then cache the `PropertyInfo` or a compiled delegate.
- It conflicts with trimming and Native AOT, which remove members nobody references statically (§4.10).

**Mentor tip**

Reflection at **startup** (scan, build a table) is usually fine. Reflection **per request** is a smell. If you know the types at compile time, consider a source generator.

## 4.5 Source generators

**Purpose**

Run code *during compilation* that inspects your program and **adds** C# files to it. You get the convenience of reflection with the speed and safety of hand-written code.

**You already use them**

```csharp
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

Console.WriteLine(Patterns.Sku().IsMatch("AB-123"));                                      // → True
Console.WriteLine(JsonSerializer.Serialize(new Product("Pen", 2), ShopJson.Default.Product));   // → {"Name":"Pen","Price":2}

static partial class Patterns
{
    [GeneratedRegex(@"^[A-Z]{2}-\d{3}$")]
    public static partial Regex Sku();                // the generator writes the body
}

[JsonSerializable(typeof(Product))]
partial class ShopJson : JsonSerializerContext;       // serialization code without reflection

record Product(string Name, decimal Price);
```

Also `[LoggerMessage]` for fast logging, `[LibraryImport]` for native calls, `[OptionsValidator]`, and Razor components.

**Writing one.** The generator is a `netstandard2.0` library that references `Microsoft.CodeAnalysis.CSharp`. This one generates a fast `ToText()` for enums:

<!-- sketch -->
```csharp
[Generator]
public sealed class EnumTextGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // 1. Emit the marker attribute, so consumers need no extra package
        context.RegisterPostInitializationOutput(c => c.AddSource("EnumTextAttribute.g.cs",
            "[System.AttributeUsage(System.AttributeTargets.Enum)] internal sealed class EnumTextAttribute : System.Attribute { }"));

        // 2. Find marked enums; reduce each to plain strings, which are cheap to compare and cache
        var enums = context.SyntaxProvider.ForAttributeWithMetadataName(
            "EnumTextAttribute",
            predicate: static (node, _) => node is EnumDeclarationSyntax,
            transform: static (ctx, _) => (
                Name: ctx.TargetSymbol.Name,
                FullName: ctx.TargetSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat),
                Members: string.Join(",", ((INamedTypeSymbol)ctx.TargetSymbol).GetMembers()
                    .OfType<IFieldSymbol>().Select(f => f.Name))));

        // 3. Write one file per enum
        context.RegisterSourceOutput(enums, static (spc, e) =>
        {
            var sb = new StringBuilder();
            sb.AppendLine($"internal static class {e.Name}Text {{");
            sb.AppendLine($"  public static string ToText(this {e.FullName} value) => value switch {{");
            foreach (var m in e.Members.Split(','))
                sb.AppendLine($"    {e.FullName}.{m} => \"{m}\",");
            sb.AppendLine("    _ => value.ToString() }; }");
            spc.AddSource($"{e.Name}Text.g.cs", sb.ToString());
        });
    }
}
```

The consumer references it **as an analyzer**, not as a library:

```xml
<ProjectReference Include="..\EnumText.Generator\EnumText.Generator.csproj"
                  OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
```

<!-- sketch -->
```csharp
Console.WriteLine(Status.Shipped.ToText());   // → Shipped
[EnumText] enum Status { New, Paid, Shipped }
```

**How it works**

Generators can only **add** files, never change yours. That's why the target must be `partial`, so the two halves can meet. They run on every keystroke in the IDE, so the pipeline is *incremental*: each step's output is cached and later steps rerun only if it changed.

**Pitfalls**

- Passing `ISymbol` or syntax nodes down the pipeline defeats caching and holds memory. Convert to strings or small records early.
- Generators don't see each other's output.
- To read what was generated, set `<EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>` and look under `obj/`.

## 4.6 Interceptors: overview

**Purpose**

Let a source generator **replace a specific call** in your code with a generated method, at compile time. A generator alone can't change existing calls; an interceptor can.

**How it works**

The generator emits a method marked with an encoded file position:

<!-- sketch -->
```csharp
// Generated, simplified. You never write this by hand.
[InterceptsLocation(version: 1, data: "...encoded location of one MapGet call...")]
public static RouteHandlerBuilder MapGet0(this IEndpointRouteBuilder app, string pattern, Delegate handler) { /* no reflection */ }
```

The compiler then redirects that one call site. A project must opt in per namespace with `<InterceptorsNamespaces>`; the SDK sets this for you when a built-in generator needs it.

**Where you meet it:** ASP.NET Core's request delegate generator and the configuration binding generator, both used to make reflection-heavy APIs work under Native AOT.

**Mentor tip**

Know that it exists, so generated code in a stack trace doesn't surprise you. It is a tool for framework authors. In app code, a decorator (§3.13) says the same thing where people can see it.

## 4.7 readonly struct, ref struct and Span

**Purpose**

Work on slices of memory without copying or allocating, with the compiler proving it's safe.

**Example**

```csharp
Console.WriteLine(SumCsv("10,20,30"));     // → 60    no substrings allocated

static int SumCsv(ReadOnlySpan<char> text)
{
    var sum = 0;
    foreach (Range r in text.Split(','))
        sum += int.Parse(text[r]);         // a window onto the original string
    return sum;
}

class Holder { Span<int> _s; }             // ❌ CS8345: Field or auto-implemented property cannot be of type 'Span<int>' unless it is an instance member of a ref struct
```

**How it works**

| Kind | Promise | Use for |
|---|---|---|
| `readonly struct` | No member mutates it | Almost every struct you write |
| `readonly` method on a struct | This member doesn't mutate | Otherwise-mutable structs |
| `ref struct` | Lives **only on the stack**, never on the heap | `Span<T>`, parsers, buffers |

A `Span<T>` is a reference plus a length. If it could outlive the memory it points to, you would have a dangling pointer, so the compiler forbids storing it in a class, boxing it, or capturing it in a lambda. `Memory<T>` is the heap-friendly sibling for async code.

**Defensive copies.** Calling a non-`readonly` member on a `readonly` field or an `in` parameter makes the compiler copy the struct first, in case the member mutates it. `readonly struct` removes the need.

**Pitfalls**

- A `ref struct` can't be a type argument unless the generic says `allows ref struct`, and it can't be used across an `await` or `yield`.
- Passing structs by `in` helps only when they are large. For 16 bytes, just copy.

**Mentor tip**

Accept `ReadOnlySpan<char>` in low-level parsing helpers. For business code, `string` is fine.

## 4.8 How the runtime compiles generics

**Purpose**

Understand the performance advice you hear about generics.

- For **reference type** arguments, the JIT compiles *one shared body*, because all references are the same size. `List<string>` and `List<Order>` share machine code.
- For each **value type** argument, it compiles a *specialised copy*. `List<int>` and `List<Guid>` have their own code: no boxing, calls on `T` can be inlined, and `typeof(T) == typeof(int)` checks fold away.

```csharp
Counter<int>.Count++;
Counter<string>.Count += 5;
Console.WriteLine($"{Counter<int>.Count} {Counter<string>.Count} {Counter<object>.Count}");   // → 1 5 0

static class Counter<T> { public static int Count; }     // separate statics per closed type, even when code is shared
```

That is why passing a **struct** that implements an interface as a constrained type parameter can be a free abstraction: the JIT sees the exact type. It is also why many value-type instantiations make a Native AOT binary larger.

The static-per-type trick is useful: `static class Cache<T> { public static readonly PropertyInfo[] Props = typeof(T).GetProperties(); }` is a thread-safe, lock-free, per-type cache.

## 4.9 The garbage collector in more depth

**Purpose**

Know enough to read a memory graph.

| Area | Holds | Collected |
|---|---|---|
| Gen 0 | New objects | Often; very fast |
| Gen 1 | Survivors of gen 0 | Sometimes: a buffer zone |
| Gen 2 | Long-lived objects | Rarely; expensive |
| Large object heap | Objects of 85,000 bytes or more | With gen 2; not compacted by default |
| Pinned object heap | Buffers that must not move | With gen 2 |

**The generational bet:** most objects die young. The worst pattern is the *mid-life crisis*: objects that live just long enough to reach gen 2, then die. Think of big per-request object graphs held across a slow `await`.

**Workstation vs server GC.** Server GC uses several heaps for throughput, and is the default for ASP.NET Core apps on machines with more than one processor. Since .NET 9 it adapts its heap count to the load, which made it much less greedy in containers.

```csharp
long before = GC.GetAllocatedBytesForCurrentThread();
var a = new byte[1000];
Console.WriteLine(GC.GetAllocatedBytesForCurrentThread() - before >= 1000);   // → True    cheap way to spot allocations
Console.WriteLine(GC.GetGeneration(a));                                       // → 0
Console.WriteLine(GC.GetGeneration(new byte[100_000]));                       // → 2       large objects report gen 2
```

**Tools:** `dotnet-counters` (live numbers), `dotnet-gcdump` (what is on the heap), `dotnet-dump` (who holds it), BenchmarkDotNet with `[MemoryDiagnoser]`. A full worked leak hunt is in §8.7.

**Pitfalls**

- Don't call `GC.Collect()` in production. It promotes everything still alive to an older generation.
- Rent big temporary buffers from `ArrayPool<T>.Shared`, and return them exactly once.
- Memory that is high but **flat** is normal: the GC keeps space for reuse. Memory that is high and **rising** after gen 2 collections is a leak.

## 4.10 Trimming and Native AOT

**Purpose**

**Trimming** removes unused code from the published app. **Native AOT** goes further and compiles everything to one native executable: fast start-up, low memory, no JIT.

**What it means for your types**

| Technique | With AOT |
|---|---|
| Generics, interfaces, virtual calls | ✅ |
| Source-generated JSON, regex, logging | ✅ |
| Reflection over types named statically (`typeof(Order).GetProperties()`) | ✅ mostly |
| `Assembly.GetTypes()` scanning, `Type.GetType(string)` | ⚠️ members may have been trimmed away |
| `Reflection.Emit`, loading plug-in assemblies at runtime | ❌ |
| `MakeGenericType` with value types not seen at compile time | ❌ may fail at runtime |
| `Expression.Compile()` | Works, but interpreted and therefore slower |

The analyzers tell you: warnings IL2xxx (trimming) and IL3xxx (AOT). A publish without warnings is the promise that it behaves the same. In a library, set `<IsAotCompatible>true</IsAotCompatible>` to get the checks early.

**Mentor tip**

Good for CLIs, serverless functions and small containers. For a large app built on reflection-heavy libraries, the normal JIT is the right default.

## 4.11 Check yourself: Tier 3

**Will it compile?** Decide for each line, and say why.

```csharp
IEnumerable<object> a = new List<string>();
IEnumerable<object> b = new List<int>();          // ❌ CS0266: Cannot implicitly convert type 'List<int>' to 'IEnumerable<object>'
Action<string> c = new Action<object>(o => { });
Func<object> d = () => "text";
IReadOnlyList<Animal> e = new Dog[2];
IList<Animal> f = new List<Dog>();                // ❌ CS0266: Cannot implicitly convert type 'List<Dog>' to 'IList<Animal>'

class Animal;
class Dog : Animal;
```

<details><summary>Why</summary>

`a`: `IEnumerable<out T>`, reference types. `b`: variance never applies to value types. `c`: a handler that accepts any object certainly accepts strings, so `in T` allows it. (Surprise: the *lambda* `Action<string> c = (object o) => { };` doesn't compile. Variance converts delegate **types**; an explicitly typed lambda must match exactly.) `d`: a string is an object. `e`: arrays implement `IReadOnlyList<T>` and are covariant. `f`: `IList<T>` both takes and returns `T`, so it is invariant.
</details>

**Debug this.** "Works on my machine; the published AOT build can't find any handlers." The code scans `Assembly.GetTypes()`.

<details><summary>Answer</summary>

Nobody references the handler types *statically*, so trimming removed them or their constructors. The build printed IL2xxx warnings that somebody ignored. Fix: register explicitly, or use a source generator that writes the registrations. Prevention: treat trim and AOT warnings as errors, and run a smoke test against the *published* binary.
</details>

**Explain in your own words**

1. EF Core throws "could not be translated" for `.Where(o => IsUrgent(o))`. Explain it to a junior, using the words *delegate* and *expression tree*.
2. You could solve a mapping problem with reflection, a source generator or by typing it out. What decides?
3. Why can't a `Span<T>` be a field of a class?
4. Server memory is 2 GB and flat. The operations team wants to file a leak. What do you show them?

<details><summary>Hints</summary>

1. EF Core received the *text* of your lambda as a tree. For `IsUrgent` it sees only a name, not a body it could turn into SQL.
2. Typing it out wins far longer than people expect: explicit, debuggable, checked. Reflection for unknown types at start-up; a generator for many known types or for AOT.
3. The object may outlive the stack memory the span points to.
4. Heap size *after gen 2* over time. Flat means the GC is using the room it was given.
</details>

---

# 5. Tier 4: Legacy patterns you'll still see, and real gotchas

Short entries: recognise it, know the fix.

## 5.1 Pre-generics leftovers

| You see | Today |
|---|---|
| `ArrayList`, `Hashtable`, `Queue` (non-generic) | `List<T>`, `Dictionary<K,V>`, `Queue<T>` |
| `delegate void FooHandler(...)` for everything | `Action`, `Func`, `EventHandler<T>` |
| `ICloneable` | `record` + `with`, or a copy constructor |
| `BinaryFormatter` | Removed: throws since .NET 9, and was a security hole. Use JSON |
| `Tuple<A, B>` with `.Item1` | `(int Id, string Name)` or a record |
| `lock (someObject)` | `private readonly Lock _gate = new();` (C# 13) |
| `#region` in a 2,000-line class | Smaller classes |

## 5.2 Array covariance

```csharp
object[] items = new string[1];            // allowed since C# 1
try { items[0] = 42; }                     // compiles, then blows up
catch (ArrayTypeMismatchException) { Console.WriteLine("not a string!"); }   // → not a string!
```

Arrays are covariant *and* writable, so the runtime checks element writes on reference-type arrays. Prefer `IReadOnlyList<T>` for "many of these, read-only".

## 5.3 Mutable structs

```csharp
var list = new List<Counter> { new() };
list[0].N = 5;                     // ❌ CS1612: Cannot modify the return value of 'List<Counter>.this[int]' because it is not a variable
list[0].Add();                     // compiles, but changes a temporary copy
Console.WriteLine(list[0].N);      // → 0

var h = new Holder();
h.Hit(); h.Hit();
Console.WriteLine(h.Value);        // → 0      a readonly field is copied before each mutating call

struct Counter { public int N; public void Add() => N++; }
class Holder
{
    private readonly Counter _c;
    public void Hit() => _c.Add();
    public int Value => _c.N;
}
```

**Fix:** make structs `readonly` and return new values. Nearly every "the change disappeared" bug with structs is this one.

## 5.4 default skips your constructor

```csharp
var ok = new Percentage(50);
var hole = default(Percentage);              // no constructor runs
var many = new Percentage[2];                // neither here
Console.WriteLine($"{ok.Value} {hole.Value} {many[0].Value}");   // → 50 0 0

readonly struct Percentage
{
    public int Value { get; }
    public Percentage(int value)
    {
        if (value is < 1 or > 100) throw new ArgumentOutOfRangeException(nameof(value));
        Value = value;                       // "never 0", or so we thought
    }
}
```

**Fix:** design structs so all-zeros is meaningful or detectable. Otherwise use a class.

## 5.5 Virtual calls in constructors

```csharp
try { new Child("Ada"); }
catch (NullReferenceException) { Console.WriteLine("name was still null"); }   // → name was still null

class Base
{
    protected Base() => Init();              // runs Child.Init before Child's constructor body
    protected virtual void Init() { }
}
class Child : Base
{
    private readonly string _name;
    public Child(string name) { _name = name; }
    protected override void Init() => Console.WriteLine(_name.Length);
}
```

**Fix:** pass data up through `base(...)`, or use a static factory that constructs first and initialises second.

## 5.6 An enum isn't a closed set

```csharp
Console.WriteLine((Light)42);                       // → 42      no exception
Console.WriteLine(Enum.IsDefined((Light)42));       // → False
try { Console.WriteLine(Next((Light)42)); }
catch (System.Runtime.CompilerServices.SwitchExpressionException) { Console.WriteLine("unhandled"); }   // → unhandled

static Light Next(Light l) => l switch              // ⚠️ CS8524: ... does not handle some values of its input type involving an unnamed enum value
{
    Light.Red => Light.Green,
    Light.Green => Light.Amber,
    Light.Amber => Light.Red,
};
enum Light { Red, Green, Amber }
```

Two different warnings help you here. **CS8509** means you forgot a *named* member: make it an error. **CS8524** means unnamed values such as `42` aren't handled: usually fine to suppress. If you add `_ => throw`, you silence both, and lose the useful one.

## 5.7 Mutable dictionary keys

```csharp
var key = new Key { Id = 1 };
var map = new Dictionary<Key, string> { [key] = "found" };
key.Id = 2;                                         // its hash changes; its bucket doesn't
Console.WriteLine(map.ContainsKey(key));            // → False
Console.WriteLine(map.Count);                       // → 1       lost, not gone

record Key { public int Id { get; set; } }
```

**Fix:** keys must be immutable. Use `init`, positional records, or simple values.

## 5.8 Leaks through events and closures

```csharp
var bus = new Bus();
WeakReference leaked = Subscribe(bus);
GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();
Console.WriteLine(leaked.IsAlive);       // → True     nobody uses the screen, but the bus still holds it
GC.KeepAlive(bus);

[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
static WeakReference Subscribe(Bus bus)
{
    var screen = new Screen();
    bus.Changed += screen.OnChanged;     // the delegate's Target is `screen`
    return new WeakReference(screen);
}

class Bus { public event Action? Changed; }
class Screen { private readonly byte[] _big = new byte[1_000_000]; public void OnChanged() { } }
```

A long-lived publisher keeps every subscriber alive. **Fix:** unsubscribe in `Dispose`, or don't use a long-lived event. The same goes for a lambda that captures `this` and is stored in a static or singleton.

## 5.9 Finalizers and the "full" dispose pattern

You will meet the 20-line `Dispose(bool disposing)` + `~Foo()` + `GC.SuppressFinalize(this)` pattern. It exists for unsealed classes that own *native* handles. Today:

- Sealed class that owns managed disposables → a plain `Dispose()`.
- Native handle → wrap it in a `SafeHandle` subclass, which has the finalizer done right.
- Finalizers run late, on another thread, in no particular order, and make objects survive an extra collection. They don't run at process exit.

## 5.10 Records are shallow

```csharp
var a = new Cart(1, ["pen"]);
var b = new Cart(1, ["pen"]);
Console.WriteLine(a == b);                  // → False    the lists are different objects

var c = a with { Id = 2 };                  // copies the reference, not the list
c.Items.Add("mug");
Console.WriteLine(a.Items.Count);           // → 2        a changed too!

record Cart(int Id, List<string> Items);
```

**Fix:** use `ImmutableArray<T>` or `IReadOnlyList<T>` to stop the mutation. For equality, write `Equals` with `SequenceEqual`, or compare with a dedicated comparer. (`ImmutableArray<T>` equality is by reference as well.)

## 5.11 dynamic, object and ! leaking

- `dynamic` is C#'s `any`: checking moves to runtime and *spreads* to every expression it touches. Its legitimate home is COM interop. For unknown JSON, use `JsonNode` or `JsonElement`.
- `object` is C#'s `unknown`: safe, since you must test before use, but boxed and vague. Usually a generic or a union was meant.
- `!` is a claim without proof. Search for `!.` and `= null!` in review the way you'd search for `as any`.

## 5.12 Defaults and constants are baked into callers

`public const int Max = 10;` and `void Send(int retries = 3)` in a library are copied into the **caller's** assembly when it compiles. Ship a new DLL with different values, and old callers keep the old ones until they are rebuilt. **Fix:** `static readonly` for values that may change, and overloads instead of changed defaults in public libraries.

Relatedly, adding an optional parameter keeps *source* compatibility but breaks *binary* compatibility: the old signature no longer exists.

## 5.13 Singletons and service locators

`public static Foo Instance { get; }` is global mutable state: hidden dependencies, tests that affect each other, threading bugs. Register a singleton in the DI container instead, and take it in the constructor. The same applies to passing `IServiceProvider` around and calling `GetService` deep in the code: the constructor no longer tells you what the class needs.

## 5.14 Check yourself: Tier 4

**Spot the bug.** One gotcha per snippet, all from this tier. Name it before you open the answers.

```csharp
// 1
var seen = new HashSet<Tag>();
var t = new Tag { Name = "sale" };
seen.Add(t); t.Name = "new"; seen.Add(t);
Console.WriteLine(seen.Count);

// 2
var a = new Basket([]);
var b = a with { };
b.Items.Add("pen");
Console.WriteLine(a.Items.Count);

// 3
var rates = new Rate[1];
Console.WriteLine(rates[0].Factor);

record Tag { public string Name { get; set; } = ""; }
record Basket(List<string> Items);
readonly struct Rate { public Rate(decimal f) => Factor = f <= 0 ? throw new ArgumentException("must be > 0") : f; public decimal Factor { get; } }
```

<details><summary>Answers</summary>

1. Prints `2`: *the same object twice in a set*. The key was mutated after it was hashed (§5.7).
2. Prints `1`: `with` copied the reference to the list (§5.10).
3. Prints `0`: the array never ran the constructor that forbids zero (§5.4).
</details>

**Think about it**

1. Every gotcha in this tier compiles. For each one, could an analyzer, a type or a convention prevent it? Which three would you add to *your* project tomorrow?
2. Arrays have been unsafely covariant since C# 1, and the designers know it. Why is it still so?

<details><summary>Hints</summary>

1. Good value for little effort: `readonly` on all structs, immutable records as keys, CS8509 as an error.
2. Too much code depends on it. It is the largest backward-compatibility lesson in the language (§8.8).
</details>

---

# 6. Recent releases, and the future

Only what changes how you design with **types** today. The full history is in [03](03-feature-evolution-stage-by-stage.md); syntax details are in [04](04-csharp-modern-syntax.md).

| Release | Type-system headline | Where |
|---|---|---|
| C# 11 / .NET 7 | Static abstract interface members, generic math; `required`; generic attributes; `file` types | §4.2, §2.5, §4.4, §2.6 |
| C# 12 / .NET 8 | Primary constructors on classes and structs; alias any type | §2.3, §2.5 |
| C# 13 / .NET 9 | `allows ref struct`; `Lock`; partial properties; ref structs can implement interfaces | §4.7, §5.1 |
| C# 14 / .NET 10 🆕 | Extension members; `field`; implicit span conversions; user-defined `+=`; partial constructors and events | §3.16, §2.5 |
| C# 15 / .NET 11 🆕 | **Unions**; **closed hierarchies**; extension indexers | §3.1, §3.2 |

**In preview in C# 15** (needs `<LangVersion>preview</LangVersion>`; don't ship it): new memory-safety rules that tighten what counts as `unsafe`.

**What this means for you.** The direction is clear. Data modelling is moving from "a class hierarchy plus discipline" to "a declared set of cases the compiler checks". If you learn one new thing from this release, learn unions with exhaustive switches.

**Upgrading an older codebase, in order of payoff:** nullable on → warnings as errors → records for DTOs → `sealed` by default → strongly typed IDs → unions where you have status-plus-optional-fields.

---

# 7. Real-world patterns

Cross-reference: [06](06-aspnetcore-guide.md) shows these inside a web app. Here is how the *types* look.

## 7.1 A domain model that can't be wrong

One class owns the rules, and its state is a closed set of cases rather than a bag of nullable fields.

```csharp
var order = new Order(OrderId.New());
order.AddLine("PEN", 3, new Money(2.50m));
order.AddLine("MUG", 1, new Money(9.00m));
Console.WriteLine(order.Total);                                  // → 16.50

order.Pay("TX-1");
order.Ship("TRACK-9");
Console.WriteLine(order.State);                                  // → Shipped { TransactionId = TX-1, Tracking = TRACK-9 }

try { order.AddLine("BAG", 1, new Money(5)); }
catch (InvalidOperationException e) { Console.WriteLine(e.Message); }   // → Can't add lines to an order that is Shipped

public readonly record struct OrderId(Guid Value) { public static OrderId New() => new(Guid.CreateVersion7()); }

public readonly record struct Money(decimal Amount)
{
    public static Money operator +(Money a, Money b) => new(a.Amount + b.Amount);
    public static Money operator *(Money m, int n) => new(m.Amount * n);
    public override string ToString() => Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);
}

public closed record OrderState;
public sealed record Draft : OrderState;
public sealed record Paid(string TransactionId) : OrderState;
public sealed record Shipped(string TransactionId, string Tracking) : OrderState;

public sealed record OrderLine(string Sku, int Quantity, Money UnitPrice)
{
    public Money Total => UnitPrice * Quantity;
}

public sealed class Order(OrderId id)
{
    private readonly List<OrderLine> _lines = [];

    public OrderId Id { get; } = id;
    public OrderState State { get; private set; } = new Draft();
    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();
    public Money Total => _lines.Aggregate(new Money(0), (sum, l) => sum + l.Total);

    public void AddLine(string sku, int quantity, Money price)
    {
        if (State is not Draft) throw Invalid("add lines to");
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);
        _lines.Add(new OrderLine(sku, quantity, price));
    }

    public void Pay(string transactionId)
    {
        if (State is not Draft || _lines.Count == 0) throw Invalid("pay for");
        State = new Paid(transactionId);
    }

    public void Ship(string tracking) =>
        State = State is Paid p ? new Shipped(p.TransactionId, tracking) : throw Invalid("ship");

    private InvalidOperationException Invalid(string action) =>
        new($"Can't {action} an order that is {State.GetType().Name}");
}
```

**Why it works:** a tracking number can't exist without a payment, because `Shipped` is the only type that has one, and `Ship` the only method that makes one.

## 7.2 Decorators through dependency injection

The built-in container has no `Decorate`, but a factory lambda does the job:

```csharp
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddSingleton<DbProducts>();
services.AddSingleton<IProducts>(sp => new CachedProducts(sp.GetRequiredService<DbProducts>()));

using var provider = services.BuildServiceProvider();
var products = provider.GetRequiredService<IProducts>();
await products.FindAsync(1);
await products.FindAsync(1);
// → db hit         (only once)

public record Product(int Id, string Name);
public interface IProducts { Task<Product?> FindAsync(int id); }

public sealed class DbProducts : IProducts
{
    public Task<Product?> FindAsync(int id)
    {
        Console.WriteLine("db hit");
        return Task.FromResult<Product?>(new(id, "Pen"));
    }
}

public sealed class CachedProducts(IProducts inner) : IProducts
{
    private readonly System.Collections.Concurrent.ConcurrentDictionary<int, Task<Product?>> _cache = new();
    public Task<Product?> FindAsync(int id) => _cache.GetOrAdd(id, inner.FindAsync);
}
```

(Teaching version: it never expires and would cache a failed task. In production, use `HybridCache`.)

## 7.3 A typed HTTP client that returns a union

Every outcome the caller must handle is in the signature.

```csharp
using System.Net;
using System.Net.Http.Json;

var http = new HttpClient(new FakeServer()) { BaseAddress = new("https://api.example.com") };
var client = new ProductClient(http);
foreach (var id in new[] { 1, 404, 500 })
    Console.WriteLine(Describe(await client.GetAsync(id)));
// → found Pen
// → no such product
// → failed with 500

static string Describe(GetProduct result) => result switch
{
    Product p   => $"found {p.Name}",
    NotFound    => "no such product",
    ApiError e  => $"failed with {(int)e.Status}",
};

public sealed record Product(int Id, string Name);
public sealed record NotFound;
public sealed record ApiError(HttpStatusCode Status);
public union GetProduct(Product, NotFound, ApiError);

public sealed class ProductClient(HttpClient http)
{
    public async Task<GetProduct> GetAsync(int id, CancellationToken ct = default)
    {
        using var res = await http.GetAsync($"/products/{id}", ct);
        if (res.StatusCode == HttpStatusCode.NotFound) return new NotFound();
        if (!res.IsSuccessStatusCode) return new ApiError(res.StatusCode);
        return await res.Content.ReadFromJsonAsync<Product>(ct)
            ?? throw new InvalidOperationException("Empty body");
    }
}

// A fake handler is how you test HttpClient code without a network
sealed class FakeServer : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req, CancellationToken ct) =>
        Task.FromResult(req.RequestUri!.AbsolutePath switch
        {
            "/products/1"   => new HttpResponseMessage(HttpStatusCode.OK) { Content = JsonContent.Create(new Product(1, "Pen")) },
            "/products/404" => new HttpResponseMessage(HttpStatusCode.NotFound),
            _               => new HttpResponseMessage(HttpStatusCode.InternalServerError),
        });
}
```

## 7.4 Handler discovery: a mini mediator

Generics, constraints, reflection at startup and DI in 40 lines. Libraries such as MediatR are this idea with more features.

```csharp
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection().AddSingleton<Dispatcher>();
foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t => t is { IsClass: true, IsAbstract: false }))
    foreach (var contract in type.GetInterfaces().Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IHandler<,>)))
        services.AddTransient(contract, type);          // scan once, at startup

using var provider = services.BuildServiceProvider();
var dispatcher = provider.GetRequiredService<Dispatcher>();
Console.WriteLine(await dispatcher.Send<GetTotal, decimal>(new GetTotal([2.5m, 9m])));   // → 11.5

public interface IRequest<TResult>;
public interface IHandler<in TRequest, TResult> where TRequest : IRequest<TResult>
{
    Task<TResult> Handle(TRequest request, CancellationToken ct);
}

public sealed class Dispatcher(IServiceProvider services)
{
    public Task<TResult> Send<TRequest, TResult>(TRequest request, CancellationToken ct = default)
        where TRequest : IRequest<TResult> =>
        services.GetRequiredService<IHandler<TRequest, TResult>>().Handle(request, ct);
}

public sealed record GetTotal(decimal[] Prices) : IRequest<decimal>;
public sealed class GetTotalHandler : IHandler<GetTotal, decimal>
{
    public Task<decimal> Handle(GetTotal request, CancellationToken ct) => Task.FromResult(request.Prices.Sum());
}
```

Ask first whether you need it. Calling `GetTotalHandler` directly is easier to read and to navigate. The dispatcher pays off when you want decorators around *every* handler.

## 7.5 Mini project: a checkout

Everything together: value objects, a union for payment, strategies for discounts, a `Result`, and dependencies passed in. Save it as `checkout.cs` and run `dotnet run checkout.cs`.

```csharp
var checkout = new Checkout(
    discounts: [new Over100(), new Coupon("WINTER", 0.10m)],
    gateway: new FakeGateway(limit: 500m));

Cart[] carts =
[
    new([new("Desk", 200m, 1)], "WINTER"),
    new([new("Desk", 200m, 5)], null),
    new([], null),
];
Payment[] payments = [new Card("4242"), new Card("4242"), new Cash()];

foreach (var (cart, payment) in carts.Zip(payments))
    Console.WriteLine(checkout.Pay(cart, payment) switch
    {
        Receipt r => $"paid {r.Amount:0.00} by {r.Method}",
        Failure f => $"failed: {f.Reason}",
    });
// → paid 170.00 by card *4242
// → failed: card limit exceeded
// → failed: cart is empty

// ---------- domain ----------
sealed record Line(string Product, decimal Price, int Quantity);
sealed record Cart(IReadOnlyList<Line> Lines, string? CouponCode)
{
    public decimal Subtotal => Lines.Sum(l => l.Price * l.Quantity);
}

sealed record Card(string Last4);
sealed record Cash;
union Payment(Card, Cash);

sealed record Receipt(decimal Amount, string Method);
sealed record Failure(string Reason);
union CheckoutResult(Receipt, Failure);

// ---------- strategies: open for new ones ----------
interface IDiscount { decimal For(Cart cart); }
sealed class Over100 : IDiscount
{
    public decimal For(Cart c) => c.Subtotal > 100 ? c.Subtotal * 0.05m : 0;
}
sealed class Coupon(string code, decimal rate) : IDiscount
{
    public decimal For(Cart c) => c.CouponCode == code ? c.Subtotal * rate : 0;
}

// ---------- port and adapter ----------
interface IGateway { bool TryCharge(string last4, decimal amount); }
sealed class FakeGateway(decimal limit) : IGateway
{
    public bool TryCharge(string last4, decimal amount) => amount <= limit;
}

// ---------- use case ----------
sealed class Checkout(IReadOnlyList<IDiscount> discounts, IGateway gateway)
{
    public CheckoutResult Pay(Cart cart, Payment payment)
    {
        if (cart.Lines.Count == 0) return new Failure("cart is empty");
        var amount = cart.Subtotal - discounts.Sum(d => d.For(cart));

        return payment switch
        {
            Card c when !gateway.TryCharge(c.Last4, amount) => new Failure("card limit exceeded"),
            Card c => new Receipt(amount, $"card *{c.Last4}"),
            Cash   => new Receipt(amount, "cash"),
        };
    }
}
```

**Try:** add `record GiftCard(string Code)` to `Payment` and build. The compiler takes you to the one switch that must change. Then add a "buy 3, get 1 free" discount: nothing existing changes. That is §3.3 in action, both directions in one program.

---

# 8. The craft: design judgement

Everything so far was *tools*. This section is about *decisions*. Syntax changes every November; what is below was true twenty years ago and will be true when C# 25 ships. If you re-read only one section next year, make it this one.

## 8.1 Coupling and cohesion

Almost every design rule you will ever hear, SOLID included, is a special case of two ideas.

- **Coupling**: if I change A, how likely is it that I must change B?
- **Cohesion**: do the things inside A change *together*, for the *same reason*?

You want **low coupling between** modules and **high cohesion inside** them. In plain words: *things that change together should live together; things that change separately should live apart.*

Coupling isn't bad in itself. Code with zero coupling does nothing. What you control is its **kind** and its **distance**.

| Kind, from tight to loose | Example | Why it hurts, or doesn't |
|---|---|---|
| **Content**: reaches into internals | Reflection on a private field | Breaks on any refactoring |
| **Shared mutable state** | `static` settings, a table two services both write | Changes act at a distance |
| **Inheritance** | `class A : B` | A depends on B's *implementation*, not only its contract |
| **Control flag** | `Save(order, true)` | The caller knows how the method works inside |
| **Temporal order** | "Call `Init()` before `Run()`" | Nothing in the types says so |
| **Whole object when one value would do** | `Tax(Order order)` that reads only `order.Total` | Can't be reused or tested without an `Order` |
| **Plain data in, plain data out** | `Tax(Money total)` | As loose as it gets |

**Distance matters.** Two methods in one class can be tightly coupled and nobody minds. The same coupling between two services owned by two teams is a permanent meeting. Allow tight coupling at short range; insist on loose coupling at long range.

**Worked example: temporal coupling.** Here is a bug waiting for a tired programmer:

```csharp
var r = new ReportBefore();
try { r.Render(); }                                     // forgot Load()
catch (NullReferenceException) { Console.WriteLine("crash far from the cause"); }   // → crash far from the cause

class ReportBefore
{
    private string[] _rows = null!;                     // the `!` is the confession
    public void Load() => _rows = ["a", "b"];
    public string Render() => $"{_rows.Length} rows";
}
```

The fix isn't a comment or a null check. Make the wrong order **impossible to write**, by letting each step produce what the next step needs:

```csharp
Console.WriteLine(RawReport.Load().Render());           // → 2 rows

sealed class RawReport
{
    private readonly string[] _rows;
    private RawReport(string[] rows) => _rows = rows;
    public static RawReport Load() => new(["a", "b"]);  // the only way to get one
    public string Render() => $"{_rows.Length} rows";
}
```

**How to see coupling in a real codebase**

- Look at your last five pull requests. Files that keep appearing *together* are coupled, whatever the folder structure claims. `git log --name-only` is the most honest architecture diagram you have.
- Try to name the class without "And", "Manager", "Helper" or "Utils". If you can't, it has several jobs.
- Try to write a unit test. The amount of setup *is* the coupling.

> **Transferable principle:** before adding any layer, pattern or package, ask "which change does this make cheaper?" If you can't name one, it only adds distance.

## 8.2 When an abstraction earns its place

An abstraction is a trade. You pay **now**, in indirection, every time someone reads the code. You gain **later**, if a particular change arrives. Beginners under-abstract; people who have just read a patterns book over-abstract. Judgement is knowing what you are buying.

**The rule of three**

1. First time: write it.
2. Second time: notice the duplication, and copy anyway.
3. Third time: now you have three examples, so you can *see* what is truly common. Extract it.

Two examples aren't enough to tell a pattern from a coincidence.

**Duplication is cheaper than the wrong abstraction.** Watch how it goes wrong:

```csharp
// Two exports looked alike, so somebody merged them. Eighteen months later:
Console.WriteLine(Exporter.Export(["pen"], header: true, forFinance: false, legacyQuotes: true));   // → name|'pen'

static class Exporter
{
    public static string Export(string[] rows, bool header, bool forFinance, bool legacyQuotes)
    {
        var body = string.Join(forFinance ? ";" : "|", rows.Select(r => legacyQuotes ? $"'{r}'" : r));
        if (header && !forFinance) body = "name|" + body;
        return forFinance ? body.ToUpperInvariant() : body;
    }
}
```

Every flag was a reasonable small change. The sum is a method with eight behaviours, of which two are ever used. The way out is to go **backwards**: inline the shared method into each caller, delete the branches that caller never takes, and look again. Usually two short honest functions remain:

```csharp
Console.WriteLine(LegacyExport(["pen"]));      // → name|'pen'
Console.WriteLine(FinanceExport(["pen"]));     // → PEN

static string LegacyExport(string[] rows) => "name|" + string.Join("|", rows.Select(r => $"'{r}'"));
static string FinanceExport(string[] rows) => string.Join(";", rows).ToUpperInvariant();
```

**Same code or same knowledge?** DRY means *don't repeat knowledge*, not "don't repeat characters". Ask: "if this rule changes, must both places change?"

- The VAT rate in two files → **yes** → one place, today, even though there are only two.
- "Name must be 50 characters" for both a product and a city → **no**. They agree by accident. Keep them apart.

**YAGNI: you aren't gonna need it.** Building for an imagined future costs four times: writing it, delaying what is needed now, carrying it around, and usually removing it, since the future came out different. But YAGNI is about *features and flexibility*, not about *quality*. It never excuses skipping tests, clear names or input validation. Those are what make "add it later" cheap.

**When an abstraction does earn its place early**

| Signal | Example |
|---|---|
| Wrong choice is expensive to reverse | Public API shape, database keys, message formats |
| You already have two real implementations | Live gateway + test fake with real behaviour |
| You don't own the other side | Wrap a payment SDK behind *your* interface |
| It names a domain concept | `Money`, `TimeSlot`: pays for itself on day one |

**Where experienced developers disagree.** Some put an interface in front of every service, for uniformity and mocking. Others say an interface with one implementation is noise, and test with real objects. Both kinds of team ship good software. My advice: follow the codebase you are in, and in your own, start without. *Extract interface* is a ten-second IDE refactoring the day you need it. Compare that with a wrong database key.

> **Transferable principle:** prefer decisions that are easy to reverse, and spend your careful thinking on the ones that aren't.

## 8.3 Over-engineering, and how to recognise your own

Requirement: *"send a welcome message to a new user."* This passes many code reviews, because every piece is "best practice":

```csharp
var service = new WelcomeService(new MessageStrategyFactory());
Console.WriteLine(service.Execute(new WelcomeCommand("Ada")));   // → Welcome, Ada!

public interface IMessageStrategy { string Build(string name); }
public interface IMessageStrategyFactory { IMessageStrategy Create(string kind); }
public abstract class MessageStrategyBase : IMessageStrategy
{
    public string Build(string name) => string.Format(Template, name);
    protected abstract string Template { get; }
}
public sealed class WelcomeMessageStrategy : MessageStrategyBase { protected override string Template => "Welcome, {0}!"; }
public sealed class MessageStrategyFactory : IMessageStrategyFactory
{
    public IMessageStrategy Create(string kind) => kind switch
    {
        "welcome" => new WelcomeMessageStrategy(),
        _ => throw new NotSupportedException(kind),
    };
}
public sealed record WelcomeCommand(string Name);
public sealed class WelcomeService(IMessageStrategyFactory factory)
{
    public string Execute(WelcomeCommand command) => factory.Create("welcome").Build(command.Name);
}
```

What a senior reviewer writes: *"What would have to change for this structure to help us? I can think of 'several message kinds', and we have one."* The improved version:

```csharp
Console.WriteLine(Welcome("Ada"));   // → Welcome, Ada!
static string Welcome(string name) => $"Welcome, {name}!";
```

And the day marketing asks for five kinds in three languages? You'll know what actually varies (language? channel? wording from a CMS?), which is almost certainly *not* what the strategy factory guessed.

**Symptoms of over-engineering**

- To follow one request you open more than five files, and most of them only forward.
- Interfaces named exactly like their only class.
- Type parameters with one value ever, config switches nobody has flipped.
- The explanation starts with "in case we ever…"
- A newcomer asks "where does it actually *do* it?"

**Symptoms of under-engineering**, for balance

- The same `if (type == ...)` in several files.
- A 600-line method with comments as chapter headings.
- You can't test a rule without a database.
- People are afraid to touch it.

**Each SOLID letter, over-applied**

| Letter | Helpful | Overdone |
|---|---|---|
| S | Tax rules apart from e-mail | One method per class; logic scattered over 30 files |
| O | Plug-in point where new cases keep arriving | Everything virtual and configurable "just in case" |
| L | Subtypes keep promises | (Hard to overdo) |
| I | Small client-shaped interfaces | One-method interfaces mirrored from every class |
| D | Abstraction over network, clock, payment | Abstraction over `string.Format` |

> **Transferable principle:** patterns are names for solutions to *problems*. No problem, no pattern. "Simple" doesn't mean "easy" or "short"; it means *few things to keep in your head*.

## 8.4 From a messy requirement to types, step by step

The skill nobody writes down. You are handed this message:

> *"We rent out meeting rooms. People book a room for some time. No double bookings, obviously. The board room needs approval from the office manager. You can cancel, but not once it has started. If nobody shows up within 15 minutes we free the room. Oh, and people complain they don't know why they were rejected."*

### Step 1: ask before you type

Read it slowly and list what it *doesn't* say.

| Question | Why it matters | Answer we got |
|---|---|---|
| May one booking end at 10:00 and the next start at 10:00? | Half-open intervals or not | Yes |
| Does a booking *awaiting approval* block the room? | Changes the overlap rule | Yes |
| Can a rejected booking be resubmitted? | Is `Rejected` a final state? | No, make a new one |
| Whose time zone? | Expensive to change later | Store UTC |

Five minutes of questions save days of code. This is the highest-paid part of the job.

### Step 2: collect the words

Underline nouns, verbs and rules. Use the **business's words** in the code: if they say "no-show", don't call it `ExpiredUnattended`.

| Nouns → types | Verbs → methods | Rules → invariants |
|---|---|---|
| Room, Booking, Time slot, Reason | Book, Approve, Reject, Cancel, Check in, Release | No overlap; approval for some rooms; no cancel after start; 15-minute no-show |

### Step 3: notice what is wrong with the obvious version

```csharp
public class BookingBefore
{
    public int Id { get; set; }
    public string Status { get; set; } = "";       // "pending"? "Pending"? "awaiting"?
    public DateTime Start { get; set; }            // which zone?
    public DateTime End { get; set; }              // may be before Start
    public string? RejectReason { get; set; }      // required when rejected, says a wiki page
    public DateTime? CheckedInAt { get; set; }
    public bool IsCancelled { get; set; }          // and Status = "confirmed"?
}
```

**Exercise your eye: count the nonsense.** Cancelled *and* checked in. Rejected without a reason (the very complaint we got!). Ends before it starts. Every one of these compiles. Every method that receives a booking must defend against all of them, or hope.

### Step 4: values first

Start at the bottom, with small types that carry a rule. `TimeSlot` owns "end after start" and "overlap":

```csharp
var nine = new DateTimeOffset(2027, 1, 11, 9, 0, 0, TimeSpan.Zero);
var a = new TimeSlot(nine, nine.AddHours(1));
Console.WriteLine(a.Overlaps(new(nine.AddMinutes(30), nine.AddHours(2))));   // → True
Console.WriteLine(a.Overlaps(new(nine.AddHours(1), nine.AddHours(2))));      // → False    touching is fine

public sealed record TimeSlot
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }
    public TimeSlot(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start) throw new ArgumentException("A slot must end after it starts");
        (Start, End) = (start, end);
    }
    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;   // half-open: [Start, End)
}
```

Why a class and not a struct? Because `default(TimeSlot)` would be an invalid slot (§5.4).

### Step 5: draw the states

```text
            ┌────────────► Rejected(reason)
 AwaitingApproval ──► Confirmed ──► CheckedIn
            │             │
            │             ├────────► NoShow
            └──► Cancelled ◄──┘
```

Each box is a type, each arrow a method, and each box holds **only the data that exists in that state**. `Rejected` can't be created without a reason, so the original complaint is now a compile error.

### Step 6: decide who owns which rule

- "Can't cancel after the start" concerns **one booking** → `Booking.Cancel`.
- "No double bookings" concerns **all bookings of a room** → a single booking can't know. It belongs to something that sees them all: `RoomCalendar`.

*A rule lives in the smallest object that can see everything the rule needs.* Domain-driven design calls that object an **aggregate**.

### Step 7: put it together

Time is passed **in**, not read from a static clock, so every rule can be tested without waiting 15 minutes.

```csharp
var nine = new DateTimeOffset(2027, 1, 11, 9, 0, 0, TimeSpan.Zero);
var board = new RoomCalendar("Board room", needsApproval: true);

var first = board.Book("Ada", new(nine, nine.AddHours(1)));
var clash = board.Book("Sam", new(nine.AddMinutes(30), nine.AddHours(2)));
Console.WriteLine(Show(first));      // → Ada: AwaitingApproval { }
Console.WriteLine(Show(clash));      // → refused: Board room is taken by Ada

var booking = board.Bookings[0];
booking.Approve();
Console.WriteLine(booking.Cancel(now: nine.AddMinutes(5)) ?? "cancelled");   // → Can't cancel: it has already started
booking.ReleaseIfNoShow(now: nine.AddMinutes(20));
Console.WriteLine(booking.State);    // → NoShow { }

static string Show(BookResult r) => r switch
{
    Booking b => $"{b.Who}: {b.State}",
    Refused x => $"refused: {x.Reason}",
};

public closed record BookingState;
public sealed record AwaitingApproval : BookingState;
public sealed record Confirmed : BookingState;
public sealed record Rejected(string Reason) : BookingState;
public sealed record CheckedIn(DateTimeOffset At) : BookingState;
public sealed record Cancelled : BookingState;
public sealed record NoShow : BookingState;

public sealed record Refused(string Reason);
public union BookResult(Booking, Refused);

public sealed class Booking
{
    private static readonly TimeSpan Grace = TimeSpan.FromMinutes(15);

    internal Booking(string who, TimeSlot slot, bool needsApproval)      // only RoomCalendar makes these
    {
        (Who, Slot) = (who, slot);
        State = needsApproval ? new AwaitingApproval() : new Confirmed();
    }

    public string Who { get; }
    public TimeSlot Slot { get; }
    public BookingState State { get; private set; }

    public bool BlocksRoom => State switch                               // no `_`: a new state forces a decision
    {
        AwaitingApproval or Confirmed or CheckedIn => true,
        Rejected or Cancelled or NoShow => false,
    };

    public void Approve() => State = State is AwaitingApproval ? new Confirmed() : throw Bug("approve");
    public void Reject(string reason) => State = State is AwaitingApproval ? new Rejected(reason) : throw Bug("reject");
    public void CheckIn(DateTimeOffset now) => State = State is Confirmed ? new CheckedIn(now) : throw Bug("check in");

    public string? Cancel(DateTimeOffset now)                            // expected refusal → returned, not thrown
    {
        if (State is not (AwaitingApproval or Confirmed)) return $"Can't cancel: it is {State.GetType().Name}";
        if (now >= Slot.Start) return "Can't cancel: it has already started";
        State = new Cancelled();
        return null;
    }

    public void ReleaseIfNoShow(DateTimeOffset now)
    {
        if (State is Confirmed && now >= Slot.Start + Grace) State = new NoShow();
    }

    private InvalidOperationException Bug(string action) => new($"Can't {action} a booking that is {State.GetType().Name}");
}

public sealed class RoomCalendar(string room, bool needsApproval)
{
    private readonly List<Booking> _bookings = [];
    public IReadOnlyList<Booking> Bookings => _bookings.AsReadOnly();

    public BookResult Book(string who, TimeSlot slot)
    {
        var clash = _bookings.FirstOrDefault(b => b.BlocksRoom && b.Slot.Overlaps(slot));
        if (clash is not null) return new Refused($"{room} is taken by {clash.Who}");
        var booking = new Booking(who, slot, needsApproval);
        _bookings.Add(booking);
        return booking;
    }
}

public sealed record TimeSlot
{
    public DateTimeOffset Start { get; }
    public DateTimeOffset End { get; }
    public TimeSlot(DateTimeOffset start, DateTimeOffset end)
    {
        if (end <= start) throw new ArgumentException("A slot must end after it starts");
        (Start, End) = (start, end);
    }
    public bool Overlaps(TimeSlot other) => Start < other.End && other.Start < End;
}
```

### Step 8: attack your own model

- **"No-show time differs per room."** `Grace` becomes a constructor argument. One place. Good.
- **"Bookings can repeat weekly."** Nothing here fits. That is fine: a new concept (`RecurringBooking` that *creates* bookings) sits on top, and you didn't pay for it in advance.
- **"Two people book in the same millisecond on two servers."** The object can't save you. The check and the insert must be atomic *in the database*: a constraint, or a concurrency check on the calendar row (see [06](06-aspnetcore-guide.md), concurrency). **An in-memory invariant is only as strong as the storage behind it.**
- **"A user edits the JSON and sends `NoShow`."** They can't: requests are separate records, and state changes only through methods.

**When not to do this.** If the feature is "store a name and an address, show them again", there are no rules to protect. A record and a `DbContext` are the right design. Spend modelling effort where the *rules* are.

> **Transferable principle:** make illegal states unrepresentable, put each rule in the smallest place that can see all it needs, and let questions come before code.

## 8.5 A refactoring walkthrough in small, tested steps

**Refactoring** means changing structure *without changing behaviour*. If behaviour changes too, it's a rewrite wearing a disguise. Here is a method you'll recognise from real life:

```csharp
Console.WriteLine(new PriceCalculator().Calculate("VIP", 60m, 2, null));   // → 102.00

public class PriceCalculator
{
    public decimal Calculate(string t, decimal p, int q, string? c)
    {
        decimal x = p * q;
        decimal d = 0;
        if (t == "VIP") { if (x > 100) d = x * 0.15m; else d = x * 0.1m; }
        else { if (t == "STAFF") d = x * 0.3m; else { if (x > 100) d = x * 0.05m; } }
        if (c != null) { if (c == "XMAS" && DateTime.Now.Month == 12) d = d + x * 0.1m; }
        if (d > x * 0.35m) d = x * 0.35m;
        x = x - d;
        if (x < 50) x = x + 5;
        return x;
    }
}
```

The urge is to rewrite it. Resist: you don't yet know what it does, only what you *think* it does.

### Step 1: make it testable, touching as little as possible

`DateTime.Now` makes it impossible to test. Find a **seam**: a place where you can change behaviour without editing around it. Here, one extra parameter; the old signature stays, so no caller changes.

<!-- sketch -->
```csharp
public decimal Calculate(string t, decimal p, int q, string? c) => Calculate(t, p, q, c, DateTime.Now.Month);
public decimal Calculate(string t, decimal p, int q, string? c, int month) { /* same body, using month */ }
```

### Step 2: pin down what it does today

A **characterisation test** records *actual* behaviour, right or wrong. You run the code, look at the answer and write it down.

<!-- def: golden -->
```csharp
static class Golden
{
    static readonly (string Type, decimal Price, int Qty, string? Code, int Month, decimal Expected)[] Cases =
    [
        ("VIP",      60, 2, null,   6, 102),
        ("VIP",      10, 1, null,   6, 14),
        ("STAFF",   100, 2, "XMAS", 12, 130),     // 30 % + 10 % is capped at 35 %
        ("STANDARD", 100, 2, "XMAS", 12, 170),
        ("STANDARD", 100, 2, "XMAS", 6, 190),     // coupon ignored outside December
        ("STANDARD", 100, 1, null,   6, 100),     // exactly 100 is not "over 100"
        ("vip",      60, 2, null,   6, 114),      // lower case is not a VIP! bug or feature?
        ("STANDARD", 10, 0, null,   6, 5),        // an empty order costs 5!
    ];

    public static void Verify(Func<string, decimal, int, string?, int, decimal> calculate)
    {
        var wrong = Cases.Where(c => calculate(c.Type, c.Price, c.Qty, c.Code, c.Month) != c.Expected).ToList();
        Console.WriteLine(wrong.Count == 0 ? $"{Cases.Length} passed" : $"WRONG: {string.Join("; ", wrong)}");
    }
}
```

The last two rows are surprises. **Don't fix them now.** Write them down and ask the business. Somebody may depend on them, and mixing a fix into a refactoring means you can't tell which one broke production.

In a real project these are xUnit `[Theory]` rows. Aim for rows on each side of every `if`; a coverage report shows which branches you missed.

### Step 3: rename and extract

Only mechanical moves, most of them done by the IDE. Run the tests after *each* one.

<!-- uses: golden -->
```csharp
Golden.Verify(PriceCalculator.Calculate);        // → 8 passed

public static class PriceCalculator
{
    public static decimal Calculate(string customerType, decimal price, int quantity, string? coupon, int month)
    {
        var subtotal = price * quantity;
        var discount = CustomerDiscount(customerType, subtotal) + CouponDiscount(coupon, month, subtotal);
        var total = subtotal - Math.Min(discount, subtotal * 0.35m);
        return total < 50 ? total + 5 : total;
    }

    private static decimal CustomerDiscount(string type, decimal subtotal) => type switch
    {
        "VIP"   => subtotal * (subtotal > 100 ? 0.15m : 0.10m),
        "STAFF" => subtotal * 0.30m,
        _       => subtotal > 100 ? subtotal * 0.05m : 0,
    };

    private static decimal CouponDiscount(string? coupon, int month, decimal subtotal) =>
        coupon == "XMAS" && month == 12 ? subtotal * 0.10m : 0;
}
```

The rules are readable for the first time. **You may stop here.** Every step leaves the code shippable; that is what "small steps" buys you.

### Step 4: replace strings with types, at the edge

Move the "which string means what" knowledge into one parse method. Inside, only valid values exist.

<!-- uses: golden -->
```csharp
Golden.Verify((type, price, qty, code, month) =>
    Pricing.Total(new Order(price * qty, Parse.Customer(type), code), month));   // → 8 passed

public enum CustomerType { Standard, Vip, Staff }
public sealed record Order(decimal Subtotal, CustomerType Customer, string? Coupon);

public static class Parse
{
    public static CustomerType Customer(string s) => s switch
    {
        "VIP"   => CustomerType.Vip,
        "STAFF" => CustomerType.Staff,
        _       => CustomerType.Standard,        // the "vip" surprise now lives on one visible line
    };
}

public static class Pricing
{
    private const decimal MaxDiscountRate = 0.35m;
    private const decimal FreeShippingFrom = 50m;
    private const decimal ShippingFee = 5m;

    public static decimal Total(Order order, int month)
    {
        var rate = Math.Min(CustomerRate(order) + CouponRate(order, month), MaxDiscountRate);
        var total = order.Subtotal * (1 - rate);
        return total < FreeShippingFrom ? total + ShippingFee : total;
    }

    private static decimal CustomerRate(Order o) => o.Customer switch
    {
        CustomerType.Vip   => o.Subtotal > 100 ? 0.15m : 0.10m,
        CustomerType.Staff => 0.30m,
        _                  => o.Subtotal > 100 ? 0.05m : 0,
    };

    private static decimal CouponRate(Order o, int month) => o.Coupon == "XMAS" && month == 12 ? 0.10m : 0;
}
```

Notice the quiet improvement: working in *rates* instead of amounts turned the cap into a single `Math.Min`. You only see such things after the first tidy-up. That is why you don't plan the final design on day one.

### Step 5: decide *not* to continue

Should each discount become an `IDiscount` strategy now? Three customer types and one coupon, unchanged for two years: **no**. When marketing starts asking for a new promotion every month, the seam is obvious, and §3.10 shows where it goes.

### Step 6: change behaviour, separately

The business replies: "an empty order should cost 0." That is a *different commit*, test first: change the expected value in the last row to `0`, watch it fail, add `if (order.Subtotal == 0) return 0;`, watch it pass.

**How this looks in git**

```text
a1  Pass month into price calculation          (no behaviour change)
a2  Add characterisation tests for pricing
a3  Extract customer and coupon discount       (no behaviour change)
a4  Parse customer type at the edge            (no behaviour change)
a5  Fix: empty order no longer costs 5         ← the only one that needs a careful business review
```

A reviewer reads this in ten minutes. As one 400-line commit called "refactor pricing", nobody would really read it.

**When it goes wrong:** if a test goes red and you can't see why within a couple of minutes, *revert* to the last green state and take a smaller step. Debugging a half-done refactoring is slower than redoing it.

> **Transferable principle:** make the change easy, then make the easy change. Never both in one commit.

## 8.6 The code-review eye

Each pair below compiles, runs, and would pass a hurried review. Before you read the comment, **stop and write your own**. That pause is the exercise.

### Review 1: what does `true` mean?

```csharp
Console.WriteLine(Users.Create("Ada", "ada@example.com", true, false));   // → Ada admin=True mail=False

static class Users
{
    public static string Create(string name, string email, bool isAdmin, bool sendMail) =>
        $"{name} admin={isAdmin} mail={sendMail}";
}
```

> **Reviewer:** At the call site I can't tell which flag is which, and swapping them compiles. One of the two hands out admin rights. Could we make the choice visible?

```csharp
Console.WriteLine(Users.Create("Ada", "ada@example.com", Role.Admin, Welcome.Skip));   // → Ada Admin Skip

enum Role { Member, Admin }
enum Welcome { Send, Skip }
static class Users
{
    public static string Create(string name, string email, Role role, Welcome welcome) => $"{name} {role} {welcome}";
}
```

**Principle:** a boolean parameter usually means "this is really two methods" or "this wants a name". Named arguments (`isAdmin: true`) are the cheap version when you don't own the method.

### Review 2: ask, or tell?

```csharp
var order = new Order();
order.Lines.Add(("Pen", 2m));
if (order.Status == "new" && order.Lines.Count > 0) order.Status = "paid";   // and again in three other files
Console.WriteLine(order.Status);   // → paid

class Order
{
    public string Status { get; set; } = "new";
    public List<(string Name, decimal Price)> Lines { get; } = [];
}
```

> **Reviewer:** The rule "only a new, non-empty order can be paid" lives in the caller. I found it in three more places, and one forgot the empty check. Can `Order` own it?

```csharp
var order = new Order();
order.Add("Pen", 2m);
order.Pay();
Console.WriteLine(order.IsPaid);   // → True

class Order
{
    private readonly List<(string Name, decimal Price)> _lines = [];
    public bool IsPaid { get; private set; }
    public void Add(string name, decimal price) => _lines.Add((name, price));
    public void Pay()
    {
        if (IsPaid || _lines.Count == 0) throw new InvalidOperationException("Only an unpaid order with lines can be paid");
        IsPaid = true;
    }
}
```

**Principle:** *tell, don't ask.* When code pulls data out of an object, decides something, and pushes the result back in, the decision belongs inside the object.

### Review 3: the helpful default

```csharp
Console.WriteLine(Fee(Method.Crypto));   // → 0      free payments, for months

static decimal Fee(Method m) => m switch
{
    Method.Card => 0.30m,
    Method.Transfer => 0.10m,
    _ => 0,                              // "should never happen"
};
enum Method { Card, Transfer, Crypto }   // Crypto was added last week
```

> **Reviewer:** The `_` arm turns "somebody forgot" into "it's free". Nobody will file a bug about paying too little. Please let the compiler find this one.

```csharp
static decimal Fee(Method m) => m switch     // ⚠️ CS8509: ... the pattern 'Method.Crypto' is not covered
{
    Method.Card => 0.30m,
    Method.Transfer => 0.10m,
};
enum Method { Card, Transfer, Crypto }
```

**Principle:** fail loudly, and as early as you can: compile time beats start-up, start-up beats runtime, and an exception beats a wrong number.

### Review 4: the convenient base class

```csharp
Console.WriteLine(new InvoiceService().Run());   // → [12:00] invoice

abstract class BaseService
{
    protected string Log(string m) => $"[12:00] {m}";
    protected string Slug(string s) => s.ToLowerInvariant().Replace(' ', '-');
    protected decimal Round(decimal d) => Math.Round(d, 2);
}
class InvoiceService : BaseService { public string Run() => Log("invoice"); }
```

> **Reviewer:** `InvoiceService` isn't *a kind of* anything here; it only wants a logging helper. And it spent its single base class on that. In a year every service will inherit slugs, rounding and whatever else lands there.

```csharp
Console.WriteLine(new InvoiceService(new Logger()).Run());   // → [12:00] invoice

sealed class Logger { public string Log(string m) => $"[12:00] {m}"; }
sealed class InvoiceService(Logger logger) { public string Run() => logger.Log("invoice"); }
static class Text { public static string Slug(string s) => s.ToLowerInvariant().Replace(' ', '-'); }   // stateless → static
```

**Principle:** inherit to *be substituted*, not to *borrow code*.

### Review 5: the cache that never hits

```csharp
var search = new Search();
for (var i = 0; i < 3; i++) search.Find(new Query("pen", ["blue"]));
Console.WriteLine($"entries: {search.Entries}");   // → entries: 3      the same query, three times

record Query(string Text, List<string> Tags);
class Search
{
    private readonly Dictionary<Query, string> _cache = [];
    public int Entries => _cache.Count;
    public string Find(Query q) => _cache.TryGetValue(q, out var hit) ? hit : _cache[q] = "results";
}
```

> **Reviewer:** Records compare lists by reference, so two equal queries are never equal. The cache has a 0 % hit rate *and* grows forever. It also has no size limit, so it would leak even if the key worked.

```csharp
var search = new Search();
for (var i = 0; i < 3; i++) search.Find(new Query("pen", ["blue"]));
Console.WriteLine($"entries: {search.Entries}");   // → entries: 1

sealed record Query(string Text, IReadOnlyList<string> Tags)
{
    public bool Equals(Query? other) => other is not null && Text == other.Text && Tags.SequenceEqual(other.Tags);
    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Text);
        foreach (var t in Tags) hash.Add(t);
        return hash.ToHashCode();
    }
}
sealed class Search
{
    private const int Limit = 1000;
    private readonly Dictionary<Query, string> _cache = [];
    public int Entries => _cache.Count;
    public string Find(Query q)
    {
        if (_cache.TryGetValue(q, out var hit)) return hit;
        if (_cache.Count >= Limit) _cache.Clear();      // crude but bounded; real code: MemoryCache with a SizeLimit
        return _cache[q] = "results";
    }
}
```

**Principle:** a cache needs three answers before it is merged: what is the key's *equality*, what is the *bound*, and what makes an entry *stale*? Then measure the hit rate, because a cache that never hits looks exactly like one that works.

### Review 6: the invisible dependency

```csharp
Console.WriteLine(new CouponBefore().IsValid(new DateOnly(2020, 1, 1)));   // → False

class CouponBefore
{
    public bool IsValid(DateOnly until) => DateOnly.FromDateTime(DateTime.Now) <= until;
}
```

> **Reviewer:** How do we test the last valid day? Also `DateTime.Now` is the *server's* time zone, so our cloud servers on UTC will end the sale at a different moment than the laptops we tested on.

```csharp
var clock = new FixedTime(new DateTimeOffset(2026, 12, 31, 23, 30, 0, TimeSpan.Zero));
Console.WriteLine(new Coupon(clock).IsValid(new DateOnly(2026, 12, 31)));   // → True

sealed class Coupon(TimeProvider time)
{
    public bool IsValid(DateOnly untilUtc) => DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime) <= untilUtc;
}
sealed class FixedTime(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }
```

**Principle:** time, randomness, environment and network are *inputs*. If the signature doesn't show them, tests and readers can't see them.

### How to review, and be reviewed

- Read in this order: **what problem** → **the types and public surface** → **the tests** → the bodies. Most time goes to bodies, yet most lasting damage comes from public surface.
- Ask questions instead of giving orders: "what happens when the list is empty?" teaches; "add a check" doesn't.
- Mark the weight of each comment: *blocking*, *suggestion*, *nit*. Let tools handle formatting.
- Praise something specific. People repeat what gets noticed.
- As the author: keep it under about 400 lines, separate refactoring from behaviour, and say in the description what you were *unsure* about. That is where the reviewer can help you most.

## 8.7 Diagnosing memory problems

### First, name the problem

| Symptom | Likely | Look at first |
|---|---|---|
| Memory climbs for hours and never comes down; restart "fixes" it | **Leak**: something still references old objects | Two heap snapshots, compared |
| Memory is high but flat | Usually fine: the GC keeps room for reuse | Heap size *after* a gen 2 collection |
| CPU high, `time in GC` high, memory normal | **Allocation churn** | Allocation rate, then an allocation profile |
| Container killed (OOM), managed heap small | Native memory, or the memory limit is too tight | Process memory vs GC heap size |
| Growth in steps that never shrink | A growing cache or a list on the large object heap | Large object heap size |

**The mental model:** the GC doesn't look for garbage. It looks for *what is reachable* and throws away the rest. So a leak in .NET always means the same thing: **there is a chain of references from a root to your object**. The diagnosis is always the same too: find the chain and cut one link.

### A leak hunt, start to finish

This program handles one "request" every few milliseconds. Each view should die at the end of its request.

<!-- sketch -->
```csharp
var prices = new PriceFeed();                       // lives as long as the app
while (true) { HandleRequest(prices); Thread.Sleep(5); }

static void HandleRequest(PriceFeed feed)
{
    var view = new CartView(feed);                  // "short-lived": one per request
    view.Render();
}

public sealed class PriceFeed { public event Action<decimal>? PriceChanged; /* ... */ }

public sealed class CartView
{
    private readonly byte[] _buffer = new byte[20_000];
    public CartView(PriceFeed feed) => feed.PriceChanged += OnPriceChanged;
    /* ... */
}
```

**1. Get the tools and confirm that it grows**

```bash
dotnet tool install -g dotnet-counters
dotnet tool install -g dotnet-gcdump
dotnet tool install -g dotnet-dump

dotnet-counters ps                        # find the process id
dotnet-counters monitor -p <pid>          # watch dotnet.gc.last_collection.heap.size, gen2
```

**2. Take two snapshots under load, some time apart, and compare**

```bash
dotnet-gcdump collect -p <pid> -o a.gcdump
# wait, keep the traffic running
dotnet-gcdump collect -p <pid> -o b.gcdump
dotnet-gcdump report a.gcdump
```

My two reports, about ten seconds apart:

```text
a:  34,619,990  GC Heap bytes      System.Byte[]   1,701 objects
b:  51,918,806  GC Heap bytes      System.Byte[]   2,560 objects
```

One snapshot tells you what is *big*. Two tell you what is *growing*, and that is the question. Visual Studio opens `.gcdump` files and shows the difference for you.

**3. Find which of *your* types grows.** `byte[]` and `string` are always at the top and tell you nothing. Look for your own type with a suspicious count:

```bash
dotnet-dump collect -p <pid> --type Heap -o app.dmp
dotnet-dump analyze app.dmp
> dumpheap -stat -live
```

```text
7ffea4931dd8 2,894    115,760 CartView                  ← 2,894 "short-lived" views alive
7ffea4932080 2,895    162,120 System.Action<System.Decimal>
7ffea47f0088 2,907 57,970,104 System.Byte[]
```

The counts match: one delegate and one buffer per view.

**4. Ask who is holding it**

```bash
> dumpheap -type CartView -live        # pick any address
> gcroot 019898c0ecb8
```

```text
-> 01989903ed48     PriceFeed
-> 01989e876588     System.Action<System.Decimal>
-> 01989d8bfce8     System.Delegate+Wrapper[]
-> 019898c13b30     System.Action<System.Decimal>
-> 019898c0ecb8     CartView
```

Read it bottom to top: our `CartView` is held by a delegate, in the invocation list of an event, on `PriceFeed`, which lives forever. That *is* the bug report.

**5. Cut one link**

```csharp
var feed = new PriceFeed();
for (var i = 0; i < 100; i++)
{
    using var view = new CartView(feed);
}
Console.WriteLine(feed.Subscribers);   // → 0

public sealed class PriceFeed
{
    public event Action<decimal>? PriceChanged;
    public int Subscribers => PriceChanged?.GetInvocationList().Length ?? 0;
}

public sealed class CartView : IDisposable
{
    private readonly PriceFeed _feed;
    public CartView(PriceFeed feed) { _feed = feed; _feed.PriceChanged += OnPriceChanged; }
    private void OnPriceChanged(decimal p) { }
    public void Dispose() => _feed.PriceChanged -= OnPriceChanged;
}
```

**6. Prevent the next one.** Add a test on the invariant (`Subscribers` is 0 after the scope), put an alert on heap size after gen 2, and in review treat any `+=` on an object that outlives the subscriber as a question to ask.

⚠️ Collecting a dump **pauses the process**, and the file contains everything in memory: passwords, tokens, customer data. Handle it like a database backup.

**The usual suspects**

| Holder in the `gcroot` chain | Typical cause | Fix |
|---|---|---|
| A static `Dictionary` or `List` | A home-made cache without a bound | `MemoryCache` with a size limit and expiry |
| `Action` / `EventHandler` | Missing `-=` | Unsubscribe in `Dispose` |
| Timer queue | `Timer` never disposed | Dispose it |
| A compiler-generated class (`<>c__DisplayClass…`) | A stored lambda captured too much | Capture only the value you need |
| `CancellationTokenSource` registrations | Linked sources never disposed | `using var cts = ...` |
| DI container / singleton | A disposable transient resolved from the root, or a singleton holding scoped data | Scopes (see [06](06-aspnetcore-guide.md)) |

### Allocation churn

Here nothing leaks. You simply create so much garbage that the GC is always busy. Measure before you guess:

```csharp
Measure("concat in a loop",       () => { var s = ""; for (var i = 0; i < 1000; i++) s += "x"; });
Measure("StringBuilder",          () => { var sb = new System.Text.StringBuilder(); for (var i = 0; i < 1000; i++) sb.Append('x'); _ = sb.ToString(); });
Measure("capturing lambda x1000", () => { for (var i = 0; i < 1000; i++) { var local = i; Use(x => x > local); } });
Measure("static lambda x1000",    () => { for (var i = 0; i < 1000; i++) Use(static x => x > 10); });
Measure("list grows to 10,000",   () => { var l = new List<int>(); for (var i = 0; i < 10_000; i++) l.Add(i); });
Measure("list with capacity",     () => { var l = new List<int>(10_000); for (var i = 0; i < 10_000; i++) l.Add(i); });

[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
static void Use(Func<int, bool> f) => f(1);

static void Measure(string name, Action work)
{
    work();                                                  // warm up: JIT and one-time caches
    var before = GC.GetAllocatedBytesForCurrentThread();
    work();
    Console.WriteLine($"{name,-24} {GC.GetAllocatedBytesForCurrentThread() - before,10:N0} bytes");
}
```

```text
concat in a loop          1,026,544 bytes      each += copies everything so far: O(n²)
StringBuilder                 4,576 bytes
capturing lambda x1000       80,000 bytes      one closure + one delegate per iteration
static lambda x1000               0 bytes      one cached delegate
list grows to 10,000        131,400 bytes      doubles again and again, copying each time
list with capacity           40,056 bytes
```

(From my run; yours may differ slightly.) The first pair matters because the cost grows *quadratically*. The others are constant factors that matter only on hot paths.

**The professional order of work**

1. Is there a problem a *user* or a *bill* notices? If not, stop.
2. Measure in production-like conditions: allocation rate in `dotnet-counters`, then an allocation profile (Visual Studio's *.NET Object Allocation* tool, or `dotnet-trace collect --profile gc-verbose`).
3. Fix the biggest line only. It is usually surprising: a log message built but never written, a `ToList()` in a loop, a query that loads 40 columns.
4. Measure again. Keep the change only if the number moved.
5. Protect it with a BenchmarkDotNet benchmark if it is a real hot path.

> **Transferable principle:** symptom → measurement → hypothesis → *one* change → measurement. The people who are "good at performance" aren't guessing better; they are measuring sooner.

## 8.8 Designing for change and backward compatibility

As long as all callers are in your solution, you can change anything: the compiler finds every use. The moment somebody else depends on you (a NuGet package, another team, a stored JSON document, a message in a queue), your public surface becomes a **promise**.

### Three kinds of breaking

| Kind | Means | Found by |
|---|---|---|
| **Source** | Callers no longer *compile* | Their next build |
| **Binary** | Already compiled callers *crash* against the new DLL | Production |
| **Behavioural** | Everything compiles and runs, with different results | Your users |

They are independent, which surprises people. I built a small library, compiled an app against it, then replaced only the DLL with a "harmless" version 2:

<!-- sketch -->
```csharp
// v1                                              // v2: "just an optional parameter and a new limit"
public const int MaxRetries = 3;                   public const int MaxRetries = 5;
public static string Send(string to)               public static string Send(string to, bool urgent = false)
```

```text
--- app with the v2 DLL, not recompiled
MaxRetries = 3
MissingMethodException: Method not found: 'System.String Mailer.Send(System.String)'.
```

Both changes are perfectly *source* compatible. The constant was copied into the caller at compile time, so it is silently stale. The method with one parameter no longer exists. When does this happen in real life? When package A and package B both use your library, and the app gets the newer version of it.

| Change | Source | Binary |
|---|---|---|
| Add a new method or overload | ✅ (rarely ambiguous) | ✅ |
| Add an optional parameter to an existing method | ✅ | ❌ |
| Add a member to an interface, no body | ❌ for implementers | ❌ for implementers |
| Add a member to an interface, with a default body | ✅ | ✅ |
| Change a `const` | ✅ | ⚠️ stale value |
| Rename a parameter | ❌ for named arguments | ✅ |
| Change a return type from `IEnumerable<T>` to `List<T>` | ✅ mostly | ❌ |
| Seal a class | ❌ for derivers | ❌ for derivers |
| Add a case to an enum, union or closed type | ⚠️ new warnings | ❌ old switches throw at runtime |
| Add `?` to a return type | ⚠️ new warnings | ✅ |

### Change a promise safely: expand, migrate, contract

1. **Expand**: add the new thing next to the old one. Both work.
2. **Migrate**: move callers over. `[Obsolete]` tells them how.
3. **Contract**: remove the old one in a major version, once usage is really zero.

```csharp
// ⚠️ CS0618: 'Mailer.Send(string)' is obsolete: 'Use Send(Message). Removed in 3.0.'
Mailer.Send("ada");                  // → normal ada
Mailer.Send(new Message("ada"));     // → normal ada

public enum Urgency { Normal, High }
public sealed record Message(string To) { public Urgency Urgency { get; init; } = Urgency.Normal; }

public static class Mailer
{
    [Obsolete("Use Send(Message). Removed in 3.0.")]
    public static void Send(string to) => Send(new Message(to));      // the old door leads to the same room
    public static void Send(Message m) => Console.WriteLine($"{m.Urgency.ToString().ToLowerInvariant()} {m.To}");
}
```

Notice the shape of the replacement: a **parameter object**. The next option is a new `init` property with a default, and nobody breaks. The same three steps work for a database column, a JSON field and a message format.

### Data outlives code

Classes can be redeployed. JSON in a database column from three years ago can't.

```csharp
using System.Text.Json;

const string old = """{ "Id": 1 }""";                                  // written by last year's version
Console.WriteLine(JsonSerializer.Deserialize<OrderBad>(old)!.Currency is null);   // → True     silent null
Console.WriteLine(JsonSerializer.Deserialize<OrderGood>(old)!.Currency);          // → EUR      an explicit decision

const string future = """{ "Id": 1, "Currency": "USD", "Gift": true }""";         // written by next year's version
Console.WriteLine(JsonSerializer.Deserialize<OrderGood>(future)!.Currency);       // → USD      unknown fields are ignored

record OrderBad(int Id, string Currency);
record OrderGood(int Id, string Currency = "EUR");
```

- Treat a new field as **optional with a default**; removing or renaming a field is a new version.
- Never reuse an old name for a new meaning. That is the worst break of all, because everything still parses.
- Store enums as strings, or with explicit numbers you never change.
- Keep a few real old payloads in the test project and deserialize them in every build.

### Design habits that keep the future cheap

- **Publish less.** `internal` until asked. You can always open a door; you can't close one.
- **Seal** public classes.
- Return the **weakest useful** type (`IReadOnlyList<T>`), accept the weakest you need (`IEnumerable<T>`).
- Put *your* interface in front of a vendor's SDK when it would otherwise be spread over fifty files.
- For a package: set `<EnablePackageValidation>true</EnablePackageValidation>` and a `<PackageValidationBaselineVersion>`. The build then fails on accidental API breaks.

> **Transferable principle:** adding is cheap, changing is expensive, removing is very expensive. And with enough users, every *observable* behaviour is depended on by somebody, documented or not (Hyrum's law).

## 8.9 Design questions with reasoned answers

There is no answer key in real life. Take five minutes each, write down your answer *and one reason against it*, then compare. Reasoning matters more than agreement.

**D1.** A colleague proposes `IRepository<T>` with `Get`, `Add`, `Update`, `Delete`, `GetAll` over EF Core "so we can swap the database later". Your view?

<details><summary>One reasoned answer</summary>

`DbContext` already *is* a unit of work and `DbSet<T>` already *is* a repository. The generic wrapper hides what makes EF Core useful (projections, `Include`, tracking control) and tends to end in `GetAll()` followed by filtering in memory. Swapping databases is rare, and EF Core providers cover much of it. What *is* valuable: named query methods for complex queries (`OrdersAwaitingShipment()`), and a real repository around an **aggregate** with strong rules. *Against me:* in a domain-heavy system some teams want the domain project free of any EF Core reference, and then a **specific** `IOrderRepository` is a fair price.
</details>

**D2.** Payment providers: today one, "probably" a second next year. Interface now?

<details><summary>One reasoned answer</summary>

Yes, but for today's reasons, not next year's. You don't own the SDK, you need to test without charging cards, and you want its types out of your domain. That earns an `IPaymentGateway` now. Shape it by what *your* checkout needs (`Charge(Money, CardToken)`), not by mirroring the SDK. Don't try to make it "general enough for any provider": with one example you would guess wrong, and the second provider will reshape it anyway.
</details>

**D3.** `Order` needs the customer's e-mail address to send a confirmation. Should `Order` have a `Customer` property, a `CustomerId`, or an `Email`?

<details><summary>One reasoned answer</summary>

Ask what the *fact* is. "Where did we send this confirmation?" is a fact about the order, so a **copied** `ContactEmail` is right: if the customer changes the address later, history must not change. "Who placed it?" is a link → `CustomerId`. A full `Customer` object couples two things with separate lifecycles and tempts code to edit a customer through an order. The same thinking applies to price and address on order lines: copy what was true *at that moment*.
</details>

**D4.** A discount rule needs the order, the customer's history and today's date. Where does the code go?

<details><summary>One reasoned answer</summary>

Not in `Order` (it would need the history) and not in `Customer` (same problem reversed). It belongs in a separate, pure function or small class: `DiscountPolicy.For(order, history, today)`. The caller loads the data and passes it in. The rule stays testable with plain objects, and there is no database behind a method that looks like arithmetic. This is the pattern *functional core, imperative shell*: decide in pure code, do I/O at the edges.
</details>

**D5.** You find the same 12 lines of validation in two services owned by two teams. Shared package?

<details><summary>One reasoned answer</summary>

Is it the same *knowledge*? If it is a company-wide rule (an IBAN checksum), a tiny stable package is good. If the services merely have similar forms today, a shared package couples two release schedules for the sake of 12 lines, and will soon grow flags for each side. Duplicate it. Across team boundaries, coupling costs far more than typing.
</details>

**D6.** Exceptions or `Result<T>` for "insufficient funds" when withdrawing?

<details><summary>One reasoned answer</summary>

It is an expected outcome the UI must show, so I'd return it from the *use case*. Inside the `Account` object I'd still throw if someone withdraws too much without checking, because at that level it's a broken precondition. *Where people disagree:* some teams throw domain exceptions everywhere and map them to HTTP responses in one place. That is less code, but the signature no longer says what can happen. Pick one style per codebase. Mixing both is worse than either.
</details>

**D7.** A 3,000-line class, 40 % of all bugs, no tests. The team wants to rewrite it in a sprint.

<details><summary>One reasoned answer</summary>

A rewrite throws away years of undocumented fixes along with the mess. Instead: characterisation tests around the entry points, then grow the new design *beside* the old. Route one case at a time to the new code (the *strangler fig* approach) and delete the old branch when nothing uses it. You can stop at any moment and still be better off. *When I'd rewrite:* it is small enough to finish in days, the behaviour is well specified, or the platform is dead.
</details>

**D8.** Should `Money` allow negative amounts?

<details><summary>One reasoned answer</summary>

Refunds and balances are negative; prices aren't. If you forbid it in `Money`, someone will add a separate `isRefund` flag. If you allow it everywhere, a price of −5 gets through. So `Money` is arithmetic and permits negatives, while the *concept* that can't be negative checks it: `Price` or `OrderLine`. General lesson: put a rule on the narrowest concept for which it is *always* true.
</details>

## 8.10 Getting better in the long run

- **Learn the layer below the one you use.** You don't need to write IL, but knowing that a lambda is a class, an `await` a state machine and a record a pile of generated methods turns surprises into predictions.
- **Predict, then run.** Say the output aloud before pressing F5. Being wrong is the moment you learn; without a prediction you never notice.
- **Read good code.** The .NET runtime repository is open. Start with small types: `Lazy<T>`, `Stack<T>`, `Nullable<T>`.
- **Keep a decision log.** Three lines per real decision: context, choice, what would change my mind. Re-read it after six months. It is the fastest known way to calibrate judgement, and the first thing a new colleague will thank you for.
- **Finish the bug.** After the fix, ask: why was it possible? why wasn't it caught? Can a *type*, a *test* or an *alert* make this whole class of bug impossible?
- **Prefer boring.** You have a small budget for novelty in each project. Spend it where it gives the product an advantage.
- **Explain it to someone.** If you can't explain it simply, you've found your next thing to study.

---

# 9. Interview questions with answers

**1. What's the difference between a value type and a reference type?**
A value-type variable holds the data and copies it on assignment. A reference-type variable holds a reference, and assignment copies the reference. Structs and enums are value types; classes, records, arrays, strings and delegates are reference types.

**2. Do value types always live on the stack?**
No. They live where their container lives: a struct field of a class is on the heap, and so are array elements, boxed values and captured locals.

**3. What is boxing, and when does it happen?**
Wrapping a value type in a heap object so it can be treated as `object` or an interface. It allocates and copies. Constrained generics avoid it.

**4. Are objects passed by reference in C#?**
No. By default everything is passed by value; for classes, the value is a reference. `ref`, `out` and `in` pass the variable itself.

**5. `class` vs `struct` vs `record`?**
Class: identity and behaviour. Record: immutable data with value equality, still a reference type. Struct: a small value, copied. `readonly record struct` gives you value equality without allocation.

**6. `==` vs `Equals`?**
`==` is resolved at compile time from the static types. `Equals` is virtual and resolved at runtime. For a plain class both mean reference equality; `string` and records override both.

**7. Why must you override `GetHashCode` with `Equals`?**
Hash collections find the bucket by hash code before calling `Equals`. Equal objects with different hashes will not find each other.

**8. Abstract class or interface?**
Abstract class: shared state and code for closely related types, one per class. Interface: a capability, many per class, also usable by structs. Default interface members blurred the line, but interfaces still have no instance state.

**9. `override` vs `new`?**
`override` replaces the virtual slot, so the runtime type decides. `new` hides the member, so the variable's compile-time type decides.

**10. What do `sealed` and `closed` mean?**
`sealed`: nobody may derive. `closed` (C# 15): only types in the same assembly may derive directly, so the compiler can check that a switch covers them all.

**11. What is a union in C# 15? How does it differ from inheritance?**
A type declared to hold exactly one of several listed types, with implicit conversions and exhaustive switching. The cases need no common base and can be types you don't own.

**12. When would you choose polymorphism over a union?**
When new *cases* arrive often and operations are stable. When operations grow over fixed cases, choose the union.

**13. What are the access modifiers? What's the default?**
`public`, `protected`, `internal`, `private`, `protected internal` (either), `private protected` (both), and `file`. Members default to `private`, top-level types to `internal`.

**14. Explain composition over inheritance.**
Build behaviour from collaborating objects rather than base classes. It avoids class explosions and fragile base classes, allows runtime choice, and is easier to test.

**15. Explain SOLID in one line each.**
S: one reason to change. O: extend by adding code. L: subtypes keep the base's promises. I: small, client-shaped interfaces. D: policy depends on abstractions it owns.

**16. Give an LSP violation from the BCL.**
`ReadOnlyCollection<T>` implements `IList<T>`, yet `Add` throws `NotSupportedException`. Arrays do the same.

**17. DIP vs DI vs IoC container?**
A design principle; a technique (pass dependencies in); a tool that automates the technique.

**18. `int?` vs `string?`?**
`int?` is a real type, `Nullable<int>`. `string?` is the same runtime type with a compile-time annotation, checked with warnings only.

**19. Can a non-nullable `string` be null at runtime?**
Yes: through deserialization, reflection, `!`, `default` structs, new arrays, or callers without nullable enabled. Hence argument checks on public APIs.

**20. How do .NET generics differ from Java's and TypeScript's?**
They are reified: `typeof(T)` works, `List<int>` stores raw ints, and `is List<int>` is checkable. Java and TypeScript erase type arguments.

**21. What do generic constraints do?**
Limit the allowed `T` and, in return, let you use members of the constraint. They also avoid boxing, since the call is made on the exact type.

**22. Covariance and contravariance?**
`out T`: `IEnumerable<Dog>` can be used as `IEnumerable<Animal>`. `in T`: `Action<Animal>` can be used as `Action<Dog>`. Only for interfaces and delegates, with reference-type arguments.

**23. Why isn't `List<Dog>` a `List<Animal>`?**
You could then add a `Cat` to it. Types that both take and return `T` must be invariant.

**24. What's a delegate? `Func`, `Action`, `Predicate`?**
A type-safe reference to one or more methods. `Func` returns a value, `Action` doesn't, `Predicate<T>` returns `bool`.

**25. Delegate vs event?**
An event is a delegate with restricted access: outside code can only `+=` and `-=`, not invoke or overwrite.

**26. What does a closure capture?**
The *variable*, not its value, by moving it into a compiler-generated class. Hence the `for`-loop trap, and longer lifetimes.

**27. `Func<T, bool>` vs `Expression<Func<T, bool>>`?**
Compiled code vs a data structure describing the code. EF Core needs the second to generate SQL.

**28. What are static abstract interface members for?**
Requiring operators, factories and constants from a type, so generic code can write `a + b` or `T.Parse(s)`. They are the basis of generic math.

**29. What does an attribute do?**
Nothing on its own. It is metadata that a compiler, framework or your own reflection code acts on.

**30. Reflection vs source generators?**
Reflection inspects at runtime: flexible, slower, and at odds with trimming. Generators produce code at compile time: fast, debuggable and AOT-friendly, but they can only add code.

**31. How does the garbage collector work?**
It marks what is reachable from roots, reclaims the rest, and compacts. Generations 0, 1 and 2 exploit the fact that most objects die young; objects of 85,000 bytes or more go to the large object heap.

**32. Can a managed app leak memory?**
Yes, by staying reachable: static collections, event subscriptions, unbounded caches, captured `this`, undisposed timers.

**33. `Dispose` vs finalizer?**
`Dispose` is deterministic and called by you through `using`. A finalizer runs at some unspecified time, on the GC's schedule, and is a last resort for native resources.

**34. Exceptions or `Result`?**
Exceptions for bugs and infrastructure failures. A result type for expected outcomes the caller must handle.

**35. What's a strongly typed ID, and what does it cost?**
A `readonly record struct` around the raw key, so different IDs can't be mixed up. No runtime allocation; the cost is converters for JSON, EF Core and route binding.

---

# 10. Exercises

Create `e1.cs`, `e2.cs`, … and run each with `dotnet run e1.cs`. Don't peek at §11 until you've tried. Difficulty goes from 🟢 easy → 🟡 medium → 🔴 hard.

**E1 🟢** Predict the output, then run it: `var a = new P { X = 1 }; var b = a; b.X = 2; Console.WriteLine(a.X);` once with `class P` and once with `struct P`.

**E2 🟢** Write a `Temperature` value type that can only be created with `FromCelsius` or `FromFahrenheit`, rejects values below absolute zero, and has value equality.

**E3 🟢** Write a `Playlist` class: `Add(title)`, no duplicates (ignoring case), and a public list that callers can't modify, not even by casting it to `List<string>`.

**E4 🟢** `Employee` has `virtual decimal Pay()`. Add `Manager` (+20 %) and `Contractor` (hours × rate). Sum the pay of a mixed `Employee[]` without any `if` or `switch` on type.

**E5 🟢** Write `FirstOrFallback<T>(IEnumerable<T> items, Func<T, bool> test, T fallback)` without LINQ.

**E6 🟡** Refactor to composition: `Bird` has `Fly()`, and `Penguin : Bird` throws `NotSupportedException` from it. Which SOLID letter is broken?

**E7 🟡** Write a case-insensitive `ProductCode` class with correct `Equals`, `GetHashCode`, `==` and `!=`, and prove it works as a dictionary key.

**E8 🟡** Create `UserId` and `OrderId` so that mixing them up doesn't compile. Give `UserId` an `IParsable<UserId>` implementation for the format `u-123`.

**E9 🟡** Model `LoadState` as a union: `Idle`, `Loading`, `Loaded(IReadOnlyList<string> Items)`, `Failed(string Reason)`. Write `Describe` with no default arm. Then delete one arm and note the warning.

**E10 🟡** Write a `Repository<T, TId>` in memory, where `T` must expose an `Id` of type `TId`. `TId` must be usable as a dictionary key.

**E11 🟡** Write a `Retry` decorator for `interface IFetcher { string Fetch(string url); }` that tries up to *n* times and rethrows the last exception. Prove it with a fake that fails twice.

**E12 🟡** Write a `Thermostat` with a `TooHot` event that fires only when the temperature *crosses* 30 upwards. Show subscribing and unsubscribing.

**E13 🟡** Implement `TryGetSetting(string key, out string? value)` so that callers get no nullable warning inside `if (TryGetSetting(...))`.

**E14 🔴** Write `Average<T>` for any numeric type, returning `double`, using generic math.

**E15 🔴** Declare `IEventHandler<in TEvent>` and show that one handler for the base `DomainEvent` can be used where a handler for `OrderPlaced` is expected.

**E16 🔴** Write `And(...)` that combines two `Expression<Func<T, bool>>` into one that still works as an expression. (Hint: an `ExpressionVisitor` that replaces one parameter with the other.)

**E17 🔴** Write a `[Redact]` attribute and a `Describe(object)` method that prints all public properties, showing `***` for marked ones. Cache the reflection work per type.

**E18 🔴** Write `Option<T>` as a union of `Some<T>` and `None`, with `Map`, `Bind` and `OrElse`. Chain: parse a string → halve it if even → default to `-1`.

---

# 11. Exercise solutions

**E1**

`2` for the class (one object, two references) and `1` for the struct (two independent copies).

**E2**
```csharp
Console.WriteLine(Temperature.FromFahrenheit(212) == Temperature.FromCelsius(100));   // → True

readonly record struct Temperature
{
    public double Celsius { get; }
    private Temperature(double celsius)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(celsius, -273.15);
        Celsius = celsius;
    }
    public static Temperature FromCelsius(double c) => new(c);
    public static Temperature FromFahrenheit(double f) => new((f - 32) * 5 / 9);
}
```
`default(Temperature)` is 0 °C: valid here, by luck of the unit.

**E3**
```csharp
var p = new Playlist();
Console.WriteLine($"{p.Add("Intro")} {p.Add("INTRO")} {p.Titles.Count}");   // → True False 1
Console.WriteLine(p.Titles is List<string>);                                // → False

sealed class Playlist
{
    private readonly List<string> _titles = [];
    private readonly HashSet<string> _seen = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<string> Titles => _titles.AsReadOnly();   // a wrapper, not the list itself

    public bool Add(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        if (!_seen.Add(title)) return false;
        _titles.Add(title);
        return true;
    }
}
```

**E4**
```csharp
Employee[] staff = [new Employee(1000), new Manager(1000), new Contractor(10, 50)];
Console.WriteLine(staff.Sum(e => e.Pay()));   // → 2700.0

class Employee(decimal salary) { public virtual decimal Pay() => salary; }
sealed class Manager(decimal salary) : Employee(salary) { public override decimal Pay() => base.Pay() * 1.2m; }
sealed class Contractor(int hours, decimal rate) : Employee(0) { public override decimal Pay() => hours * rate; }
```
`Employee(0)` for a contractor is a hint that an `IPayable` interface would be the more honest design.

**E5**
```csharp
Console.WriteLine(FirstOrFallback([1, 3, 4], n => n % 2 == 0, -1));   // → 4
Console.WriteLine(FirstOrFallback([1, 3], n => n % 2 == 0, -1));      // → -1

static T FirstOrFallback<T>(IEnumerable<T> items, Func<T, bool> test, T fallback)
{
    foreach (var item in items) if (test(item)) return item;
    return fallback;
}
```

**E6**

**L**: a `Penguin` can't stand in for a `Bird` whose promise includes flying. Make movement a part:
```csharp
Bird[] birds = [new("Sparrow", new Flying()), new("Penguin", new Swimming())];
foreach (var b in birds) Console.WriteLine(b.Move());
// → Sparrow flies
// → Penguin swims

interface IMovement { string Verb { get; } }
sealed class Flying : IMovement { public string Verb => "flies"; }
sealed class Swimming : IMovement { public string Verb => "swims"; }
sealed class Bird(string name, IMovement movement) { public string Move() => $"{name} {movement.Verb}"; }
```

**E7**
```csharp
var stock = new Dictionary<ProductCode, int> { [new("ab-1")] = 5 };
Console.WriteLine(stock[new ProductCode("AB-1")]);                      // → 5
Console.WriteLine(new ProductCode("x") != new ProductCode("X"));        // → False

sealed class ProductCode(string value) : IEquatable<ProductCode>
{
    private readonly string _value = value.ToUpperInvariant();          // normalise once; the rest is simple
    public bool Equals(ProductCode? other) => other is not null && _value == other._value;
    public override bool Equals(object? obj) => Equals(obj as ProductCode);
    public override int GetHashCode() => _value.GetHashCode();
    public static bool operator ==(ProductCode? a, ProductCode? b) => Equals(a, b);
    public static bool operator !=(ProductCode? a, ProductCode? b) => !(a == b);
    public override string ToString() => _value;
}
```

**E8**
```csharp
using System.Diagnostics.CodeAnalysis;

Load(UserId.Parse("u-42", null));                               // → loading 42
Load(new OrderId(42));                                          // ❌ CS1503: cannot convert from 'OrderId' to 'UserId'
Console.WriteLine(UserId.TryParse("42", null, out _));          // → False

static void Load(UserId id) => Console.WriteLine($"loading {id.Value}");

readonly record struct OrderId(int Value);
readonly record struct UserId(int Value) : IParsable<UserId>
{
    public static UserId Parse(string s, IFormatProvider? provider) =>
        TryParse(s, provider, out var id) ? id : throw new FormatException($"'{s}' is not a user id");

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out UserId result)
    {
        result = default;
        if (s is null || !s.StartsWith("u-", StringComparison.Ordinal) || !int.TryParse(s.AsSpan(2), out var n)) return false;
        result = new(n);
        return true;
    }
}
```

**E9**
```csharp
LoadState[] states = [new Idle(), new Loading(), new Loaded(["a", "b"]), new Failed("timeout")];
foreach (var s in states) Console.WriteLine(Describe(s));
// → waiting
// → loading
// → 2 items
// → timeout

static string Describe(LoadState s) => s switch
{
    Idle     => "waiting",
    Loading  => "loading",
    Loaded l => $"{l.Items.Count} items",
    Failed f => f.Reason,
};

record Idle;
record Loading;
record Loaded(IReadOnlyList<string> Items);
record Failed(string Reason);
union LoadState(Idle, Loading, Loaded, Failed);
```
Deleting an arm gives warning CS8509, naming the missing case.

**E10**
```csharp
var repo = new Repository<Product, int>();
repo.Save(new Product(1, "Pen"));
Console.WriteLine(repo.Find(1)?.Name ?? "none");   // → Pen
Console.WriteLine(repo.Find(2)?.Name ?? "none");   // → none

interface IEntity<TId> { TId Id { get; } }
record Product(int Id, string Name) : IEntity<int>;

sealed class Repository<T, TId> where T : class, IEntity<TId> where TId : notnull
{
    private readonly Dictionary<TId, T> _items = [];
    public void Save(T item) => _items[item.Id] = item;
    public T? Find(TId id) => _items.GetValueOrDefault(id);
}
```

**E11**
```csharp
IFetcher f = new Retry(new Flaky(failures: 2), attempts: 3);
Console.WriteLine(f.Fetch("/x"));                        // → ok after 3 calls
try { new Retry(new Flaky(failures: 5), attempts: 3).Fetch("/x"); }
catch (IOException) { Console.WriteLine("gave up"); }    // → gave up

interface IFetcher { string Fetch(string url); }

sealed class Retry(IFetcher inner, int attempts) : IFetcher
{
    public string Fetch(string url)
    {
        for (var i = 1; ; i++)
        {
            try { return inner.Fetch(url); }
            catch (IOException) when (i < attempts) { }  // the filter lets the last failure escape untouched
        }
    }
}

sealed class Flaky(int failures) : IFetcher
{
    private int _calls;
    public string Fetch(string url) => ++_calls <= failures ? throw new IOException("network") : $"ok after {_calls} calls";
}
```

**E12**
```csharp
var t = new Thermostat();
EventHandler<double> alarm = (_, temp) => Console.WriteLine($"too hot: {temp}");
t.TooHot += alarm;
t.Update(29); t.Update(31); t.Update(32);     // → too hot: 31        only the crossing
t.Update(20); t.TooHot -= alarm; t.Update(35);   // unsubscribed: silence

sealed class Thermostat
{
    private double _current;
    public event EventHandler<double>? TooHot;
    public void Update(double value)
    {
        var crossed = _current <= 30 && value > 30;
        _current = value;                     // update state before telling others
        if (crossed) TooHot?.Invoke(this, value);
    }
}
```

**E13**
```csharp
using System.Diagnostics.CodeAnalysis;

var settings = new Settings();
if (settings.TryGetSetting("theme", out var theme)) Console.WriteLine(theme.Length);   // → 4    no warning

sealed class Settings
{
    private readonly Dictionary<string, string> _map = new() { ["theme"] = "dark" };
    public bool TryGetSetting(string key, [NotNullWhen(true)] out string? value) => _map.TryGetValue(key, out value);
}
```

**E14**
```csharp
using System.Numerics;

Console.WriteLine(Average([1, 2, 4]) > 2.3);        // → True
Console.WriteLine(Average([1.5m, 2.5m]));           // → 2

static double Average<T>(IEnumerable<T> items) where T : INumber<T>
{
    double sum = 0; int n = 0;
    foreach (var i in items) { sum += double.CreateChecked(i); n++; }
    return n > 0 ? sum / n : throw new InvalidOperationException("Empty sequence");
}
```

**E15**
```csharp
IEventHandler<OrderPlaced> h = new AuditHandler();    // ✅ because of `in`
h.Handle(new OrderPlaced(7));                         // → audit: OrderPlaced { Id = 7 }

abstract record DomainEvent;
record OrderPlaced(int Id) : DomainEvent;
interface IEventHandler<in TEvent> where TEvent : DomainEvent { void Handle(TEvent e); }
sealed class AuditHandler : IEventHandler<DomainEvent>
{
    public void Handle(DomainEvent e) => Console.WriteLine($"audit: {e}");
}
```

**E16**
```csharp
using System.Linq.Expressions;

Expression<Func<int, bool>> positive = x => x > 0;
Expression<Func<int, bool>> even = n => n % 2 == 0;
var both = positive.And(even);
Console.WriteLine(both);                              // → x => ((x > 0) AndAlso ((x % 2) == 0))
Console.WriteLine(string.Join(",", new[] { -2, 1, 2, 4 }.AsQueryable().Where(both)));   // → 2,4

static class Predicates
{
    public static Expression<Func<T, bool>> And<T>(this Expression<Func<T, bool>> a, Expression<Func<T, bool>> b)
    {
        var right = new Swap(b.Parameters[0], a.Parameters[0]).Visit(b.Body);   // both sides must share one parameter
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(a.Body, right), a.Parameters);
    }

    private sealed class Swap(ParameterExpression from, ParameterExpression to) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression p) => p == from ? to : base.VisitParameter(p);
    }
}
```

**E17**
```csharp
using System.Collections.Concurrent;
using System.Reflection;

Console.WriteLine(Describer.Describe(new Login { User = "ada", Password = "secret" }));   // → User=ada, Password=***

[AttributeUsage(AttributeTargets.Property)]
sealed class RedactAttribute : Attribute;

sealed class Login
{
    public string User { get; set; } = "";
    [Redact] public string Password { get; set; } = "";
}

static class Describer
{
    private static readonly ConcurrentDictionary<Type, (PropertyInfo Prop, bool Hidden)[]> Cache = new();

    public static string Describe(object o) =>
        string.Join(", ", Cache.GetOrAdd(o.GetType(), Inspect)
            .Select(p => $"{p.Prop.Name}={(p.Hidden ? "***" : p.Prop.GetValue(o))}"));

    private static (PropertyInfo, bool)[] Inspect(Type t) =>
        [.. t.GetProperties().Select(p => (p, p.IsDefined(typeof(RedactAttribute))))];
}
```

**E18**
```csharp
foreach (var s in new[] { "8", "7", "x" })
    Console.WriteLine(Parse(s).Bind(HalveIfEven).OrElse(-1));
// → 4
// → -1
// → -1

static Option<int> Parse(string s) => int.TryParse(s, out var n) ? new Some<int>(n) : new None();
static Option<int> HalveIfEven(int n) => n % 2 == 0 ? new Some<int>(n / 2) : new None();

record Some<T>(T Value);
record None;
union Option<T>(Some<T>, None)
{
    public Option<U> Map<U>(Func<T, U> f)          => this switch { Some<T>(var v) => new Some<U>(f(v)), None n => n };
    public Option<U> Bind<U>(Func<T, Option<U>> f) => this switch { Some<T>(var v) => f(v), None n => n };
    public T OrElse(T fallback)                    => this switch { Some<T>(var v) => v, None => fallback };
}
```

---

# 12. One-page cheat sheet

```text
VALUE        struct  record struct  enum  union        copied; default = zeros; T? = Nullable<T>
REFERENCE    class  record  interface  delegate  T[]  string        shared; default = null
CHOOSE       identity+behaviour → sealed class | data → record | small value/ID → readonly record struct
EQUALITY     Equals + GetHashCode together   ==  (static)   Equals (virtual)   IEquatable<T>
ACCESS       private < private protected < protected / internal < protected internal < public     file
MEMBERS      { get; }  { get; init; }  required  { get; private set; }  { get; set => field = ...; }
INHERIT      virtual  override  sealed override  abstract  base.X()   new = hides (avoid)
RESTRICT     sealed = nobody derives   closed = only this assembly (C# 15)   abstract = must derive
INTERFACE    contract | default body | static abstract T.Parse(..)   explicit:  void IFoo.Bar()
UNION        public union Payment(Card, Cash);      p switch { Card c => .., Cash => .. }   no `_`
GENERICS     where T : class | struct | notnull | unmanaged | new() | Base | IFoo<T> | Enum | allows ref struct
VARIANCE     interface ISource<out T>  returns T       interface ISink<in T>  takes T
DELEGATES    Func<A, R>  Action<A>  Predicate<T>  event EventHandler<T>    static x => ... = no capture
NULLABILITY  string?  ??  ?.  is null  [NotNullWhen(true)]  [MemberNotNull]   x! = unproven claim
CASTS        x is T t    x as T    (T)x    checked((byte)n)
META         [Attribute]  typeof(T)  nameof(X)  GetCustomAttribute<T>()  Expression<Func<..>>
CLEANUP      using var x = ...;   await using   IDisposable   IAsyncDisposable
```

| Need | Use |
|---|---|
| Exactly one of several shapes | `union`, or a `closed` record hierarchy if they share members |
| Named constants, no data | `enum` |
| Open set of plug-ins | Interface |
| Expected failure | `Result<T>` union |
| Bug or infrastructure failure | Exception |
| IDs that can't be mixed up | `readonly record struct OrderId(Guid Value)` |
| Add behaviour around an object | Decorator |
| Choose an algorithm at runtime | `Func<...>` or a strategy interface |
| Typed configuration | Options pattern |
| Extra members on a type you don't own | `extension(T x) { ... }` 🆕 |
| Read-only list to callers | `IReadOnlyList<T>` over `AsReadOnly()` |
| Metadata-driven code, known types | Source generator |

**Strict baseline:** `Nullable`, `TreatWarningsAsErrors`, `AnalysisLevel=latest-recommended`, shared through `Directory.Build.props`.

**Habits:** seal classes; keep constructors honest; make illegal states unrepresentable; prefer composition; leave `_ =>` out of exhaustive switches; keep interfaces small; dispose what you create; don't type `!` without a reason.

**Judgement:** what change does this make cheaper? · three examples before an abstraction · same *knowledge* or just same characters? · smallest place that sees all the rule needs · structure and behaviour in separate commits · measure, change one thing, measure · adding is cheap, removing isn't (§8).

**Where next:** [04](04-csharp-modern-syntax.md) for syntax, LINQ and async; [06](06-aspnetcore-guide.md) to put these types behind an API; then the *C# language reference* and *Framework design guidelines* on Microsoft Learn.
