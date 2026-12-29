# 05 — TypeScript: The Mentor's Guide (TypeScript 7.1)

> **Mentor's note:** this guide takes you from your first type annotation to type-level programming, in importance order. It follows notes 01–03 (history of the web, why frameworks exist, how features evolved) and [`04-javascript-modern-syntax.md`](./04-javascript-modern-syntax.md), and it prepares you for [`06-react-guide.md`](./06-react-guide.md). TypeScript only describes JavaScript values, so read guide 04 first if closures, promises or `?.` are not yet familiar.
>
> **Written:** 2026-12-23. **Final review:** 2026-12-24. Claims that could not be confirmed against official sources would be marked **⚠️ Verify**; after the final review none remain.

## Which TypeScript does this guide cover?

This guide teaches **TypeScript as it is today: TypeScript 7.1** (released 17 December 2026), the current stable release. I don't teach historical versions. If a feature arrived in **TS 5.0 or later** it carries a **🆕 New** marker, so you know older tooling won't have it.

**What "TypeScript 7" means, in one paragraph.** In 2026 the compiler was ported to Go (the "native port", code-named *Project Corsa*). **TS 6.0** (March 2026) was the last compiler written in JavaScript: a transition release that changed defaults and deprecated old options. **TS 7.0** (July 2026) shipped the Go compiler: you still run `npm i -D typescript` and `npx tsc`, but full builds are typically **8–12× faster**, and the 6.0 deprecations are now hard errors. **TS 7.1** (December 2026) added a new programmatic API, `es2026` support and a few language additions. The **type system you write is the same**: everything in this guide applies to 6.x and 7.x alike. Details are in §6.

**Recommended baseline for a new app built with a bundler (Vite, Next.js, etc.):**

```json
{
  "compilerOptions": {
    "target": "ES2023",
    "lib": ["ES2023", "DOM"],
    "module": "ESNext",
    "moduleResolution": "bundler",
    "jsx": "react-jsx",
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "verbatimModuleSyntax": true,
    "isolatedModules": true,
    "skipLibCheck": true,
    "noEmit": true,
    "types": ["vite/client"]
  },
  "include": ["src"]
}
```

**`lib` decides which built-ins exist for the type checker.** With `"lib": ["ES2023", "DOM"]`, the newer JavaScript features from guide 04 do not type-check: `Object.groupBy` needs `ES2024`, the `Set` methods and iterator helpers need `ES2025`, and `Map.prototype.getOrInsert` and `Error.isError` need `ES2026` (the compiler tells you which: *"Try changing the 'lib' compiler option to 'es2025' or later."*). Raise `lib` only as far as the browsers you support, because types do not add the feature at runtime: you still need engine support or a polyfill. ES2023 is a conservative default that every current browser and Node LTS covers.

Three things to know about TS 6/7 defaults: `strict` is now **on by default** (I still write it out so the intent is obvious); `types` now defaults to **`[]`**, so global type packages must be listed explicitly (`"vite/client"` above is for a Vite app; a Node script would use `["node"]`); and options like `baseUrl`, `moduleResolution: "node10"` and `target: "ES5"` are **removed** in 7.0, so don't copy them from old blog posts.

The guide is sorted into **tiers**. Master Tier 1 first, then Tier 2; treat Tier 3 and Tier 4 as "I know where to look". After the tiers, [§8 Working like a senior TypeScript engineer](#8-working-like-a-senior-typescript-engineer) covers what a feature list cannot: how to decide, read compiler errors, review typed code, and keep learning.

**How to read each feature entry.** Every feature follows the same template: **Purpose** (the problem it solves) → **Example** → **How it works** → **Pitfalls** → **Mentor tip**.

**Conventions in code blocks**
- `// type: T` means "hover in your editor and you'll see type `T`".
- `// ❌ Error: ...` is the real compiler message from TypeScript 7.1 (shortened with `...` when long). Lines marked this way are *meant* to fail.
- Examples use neutral names (`User`, `Order`, `Product`), never real people.

## What lasts and what changes

TypeScript ships a new version every few months, and the tooling around it changes even faster. The ideas underneath (structural typing, type erasure, types as sets of values) have been the same since the first release. Put your effort where it will still pay off in ten years.

| | Lasts a whole career: learn it deeply | Changes every year or two: learn where to look it up |
|---|---|---|
| **What** | Types as sets of values and assignability as "subset" ([§1.10](#110-three-mental-models-that-explain-almost-everything)); structural typing ([§1.4](#14-structural-typing-aka-duck-typing-checked)); type erasure and validating at the boundary ([§1.5](#15-type-erasure-and-why-runtime-validation-still-matters)); narrowing by control flow ([§2.9](#29-narrowing)); modelling states with discriminated unions ([§2.17](#217-discriminated-unions-and-exhaustive-checks-with-never)); generics as "these two places must agree" ([§2.11](#211-generics-basics)); `unknown` instead of `any` ([§2.8](#28-any-vs-unknown)); deriving types from one source of truth | Compiler flags and their defaults; version numbers and release dates; module-resolution modes; which tool strips or checks types; the newest utility types; details of the Go port; library versions (zod, `@types/*`) |
| **How to study it** | Predict what the compiler will say before you hover; explain *why* an assignment is rejected; redesign a type until wrong code no longer compiles | Read the release notes once; look the flag up in the TSConfig reference on the day you need it |
| **How it shows up at work** | Data modelling, API design, code review, safe refactoring, every typed language you learn later | A `tsconfig.json` change, an upgrade pull request |

Every version number, flag default and error message in this guide is a snapshot from December 2026. The left column is what makes someone good at TypeScript. The skill is designing types so that mistakes cannot be written; knowing many type operators is secondary.

**Why the tiers are ordered this way.** The tiers follow how often you need something in application code. Discriminated unions sit in Tier 1 because you should reach for them every day, while conditional types sit in Tier 3 because most application developers only read them. A higher tier does not mean "better": the best application code is mostly Tier 1 used well.

---

## Table of contents

1. [What TypeScript is, and how it relates to JavaScript and React](#1-what-typescript-is-and-how-it-relates-to-javascript-and-react)
   - [1.1 Three roles, one stack](#11-three-roles-one-stack)
   - [1.2 The same feature three ways](#12-the-same-feature-three-ways)
   - [1.3 A concrete bug TypeScript catches and JavaScript doesn't](#13-a-concrete-bug-typescript-catches-and-javascript-doesnt)
   - [1.4 Structural typing (a.k.a. "duck typing, checked")](#14-structural-typing-aka-duck-typing-checked)
   - [1.5 Type erasure and why runtime validation still matters](#15-type-erasure-and-why-runtime-validation-still-matters)
   - [1.6 `tsc` vs transpile-only tools vs Node's built-in type stripping](#16-tsc-vs-transpile-only-tools-vs-nodes-built-in-type-stripping)
   - [1.7 `.d.ts` files and DefinitelyTyped](#17-dts-files-and-definitelytyped)
   - [1.8 How TypeScript versions are released](#18-how-typescript-versions-are-released)
   - [1.9 Setting up a project (30-second version)](#19-setting-up-a-project-30-second-version)
   - [1.10 Three mental models that explain almost everything](#110-three-mental-models-that-explain-almost-everything)
2. [Tier 1: Must know (daily use)](#2-tier-1-must-know-daily-use)
   - [2.1 Primitive types](#21-primitive-types) · [2.2 Arrays and tuples](#22-arrays-and-tuples) · [2.3 Object types, `type` vs `interface`](#23-object-types-type-vs-interface) · [2.4 Optional and readonly properties](#24-optional-and-readonly-properties) · [2.5 Unions and literal types](#25-unions-and-literal-types) · [2.6 Type inference](#26-type-inference) · [2.7 Function types](#27-function-types) · [2.8 `any` vs `unknown`](#28-any-vs-unknown) · [2.9 Narrowing](#29-narrowing) · [2.10 Type assertions: `as`, non-null `!`](#210-type-assertions-as-non-null-) · [2.11 Generics basics](#211-generics-basics) · [2.12 Common utility types](#212-common-utility-types) · [2.13 Enums vs union-of-literals](#213-enums-vs-union-of-literals) · [2.14 Typing async / Promise code](#214-typing-async--promise-code) · [2.15 Typing the DOM and events](#215-typing-the-dom-and-events) · [2.16 Modules and `import type`](#216-modules-and-import-type) · [2.17 Discriminated unions and exhaustive checks with `never`](#217-discriminated-unions-and-exhaustive-checks-with-never) · [2.18 Tier 1 recap checklist](#218-tier-1-recap-checklist)
3. [Tier 2: Important](#3-tier-2-important)
   - [3.1 User-defined type guards and assertion functions](#31-user-defined-type-guards-and-assertion-functions) · [3.2 Generic constraints (`extends`)](#32-generic-constraints-extends) · [3.3 `keyof`](#33-keyof) · [3.4 `typeof` type queries](#34-typeof-type-queries) · [3.5 Indexed access types](#35-indexed-access-types) · [3.6 `as const` (const assertions)](#36-as-const-const-assertions) · [3.7 `satisfies` operator](#37-satisfies-operator) · [3.8 Function overloads](#38-function-overloads) · [3.9 Classes in TypeScript](#39-classes-in-typescript) · [3.10 `abstract` classes and `implements`](#310-abstract-classes-and-implements) · [3.11 Intersection types](#311-intersection-types) · [3.12 Optional chaining and nullish coalescing with types](#312-optional-chaining-and-nullish-coalescing-with-types) · [3.13 Index signatures and `Record`](#313-index-signatures-and-record) · [3.14 Declaration files in practice](#314-declaration-files-in-practice) · [3.15 Typing third-party libraries](#315-typing-third-party-libraries) · [3.16 Module systems: ESM vs CommonJS in TS](#316-module-systems-esm-vs-commonjs-in-ts) · [3.17 `tsconfig.json` essentials](#317-tsconfigjson-essentials)
4. [Tier 3: Advanced (expert territory)](#4-tier-3-advanced-expert-territory)
   - [4.1 Conditional types](#41-conditional-types) · [4.2 `infer`](#42-infer) · [4.3 Distributive conditional types](#43-distributive-conditional-types) · [4.4 Mapped types, key remapping and modifiers](#44-mapped-types-key-remapping-and-modifiers) · [4.5 Template literal types](#45-template-literal-types) · [4.6 Recursive types](#46-recursive-types) · [4.7 Variance and `in` / `out` annotations](#47-variance-and-in--out-annotations) · [4.8 `const` type parameters 🆕 New](#48-const-type-parameters--new) · [4.9 `NoInfer<T>` 🆕 New](#49-noinfert--new) · [4.10 Declaration merging and module augmentation](#410-declaration-merging-and-module-augmentation) · [4.11 Inferred type predicates 🆕 New](#411-inferred-type-predicates--new) · [4.12 Decorators 🆕 New (standard decorators) vs legacy `experimentalDecorators`](#412-decorators--new-standard-decorators-vs-legacy-experimentaldecorators) · [4.13 `using` declarations (explicit resource management) 🆕 New](#413-using-declarations-explicit-resource-management--new) · [4.14 Branded (nominal-like) types](#414-branded-nominal-like-types) · [4.15 `unique symbol`](#415-unique-symbol) · [4.16 Type-level programming examples](#416-type-level-programming-examples) · [4.17 Performance of the type checker](#417-performance-of-the-type-checker)
5. [Tier 4: Legacy patterns you'll still see, and real gotchas](#5-tier-4-legacy-patterns-youll-still-see-and-real-gotchas)
   - [5.1 Namespaces (legacy)](#51-namespaces-legacy) · [5.2 `enum` pitfalls and `const enum`](#52-enum-pitfalls-and-const-enum) · [5.3 Triple-slash directives](#53-triple-slash-directives) · [5.4 `object` vs `Object` vs `{}`](#54-object-vs-object-vs-) · [5.5 Excess property checks](#55-excess-property-checks) · [5.6 Method / parameter bivariance](#56-method--parameter-bivariance) · [5.7 `any` leaking](#57-any-leaking) · [5.8 `// @ts-ignore` vs `// @ts-expect-error`](#58--ts-ignore-vs--ts-expect-error) · [5.9 Type-only vs value-only names](#59-type-only-vs-value-only-names) · [5.10 CommonJS interop: `esModuleInterop`](#510-commonjs-interop-esmoduleinterop) · [5.11 `erasableSyntaxOnly` 🆕 New](#511-erasablesyntaxonly--new)
6. [Recent releases, and the future](#6-recent-releases-and-the-future)
   - [6.1 TypeScript 6 and 7: the native port](#61-typescript-6-and-7-the-native-port)
7. [Real-world patterns](#7-real-world-patterns)
   - [7.1 Typing API responses with runtime validation](#71-typing-api-responses-with-runtime-validation)
   - [7.2 A typed `fetch` wrapper with generics](#72-a-typed-fetch-wrapper-with-generics)
   - [7.3 React props, state, hooks and events (brief)](#73-react-props-state-hooks-and-events-brief)
   - [7.4 Typing a Redux/Zustand-like store](#74-typing-a-reduxzustand-like-store)
   - [7.5 Typing forms](#75-typing-forms)
8. [Working like a senior TypeScript engineer](#8-working-like-a-senior-typescript-engineer)
   - [8.1 How experienced engineers decide](#81-how-experienced-engineers-decide)
   - [8.2 Reading compiler errors](#82-reading-compiler-errors)
   - [8.3 Debugging types](#83-debugging-types)
   - [8.4 Types and tests work together](#84-types-and-tests-work-together)
   - [8.5 Migrating JavaScript to TypeScript](#85-migrating-javascript-to-typescript)
   - [8.6 Code review red flags](#86-code-review-red-flags)
   - [8.7 Production bugs the compiler does not catch](#87-production-bugs-the-compiler-does-not-catch)
   - [8.8 How to keep learning](#88-how-to-keep-learning)
   - [8.9 Practice path: what to build next](#89-practice-path-what-to-build-next)
9. [Interview questions with answers](#9-interview-questions-with-answers)
10. [Exercises](#10-exercises)
11. [Exercise solutions](#11-exercise-solutions)
12. [One-page cheat sheet](#12-one-page-cheat-sheet)

---

# 1. What TypeScript is, and how it relates to JavaScript and React

## 1.1 Three roles, one stack

People mix these three up constantly, so let's separate them cleanly.

| | **JavaScript** | **TypeScript** | **React** |
|---|---|---|---|
| What is it? | A programming **language** | A **language layer on top of JS** (a *superset*) plus a compiler/type checker | A UI **library** (code you import) |
| Runs where? | Browsers, Node, Deno, Bun | **Nowhere.** It is turned into JS first | Wherever JS runs (browser, server, native via React Native) |
| Main job | Execute logic at runtime | Find mistakes **before** runtime by checking types | Describe UI as components and update the DOM efficiently |
| Exists at runtime? | Yes, it *is* the runtime code | **No**: types are erased | Yes, it is shipped in your bundle |
| Written as | `.js`, `.mjs`, `.cjs` | `.ts`, `.mts`, `.cts` (and `.tsx` for JSX) | `.jsx` / `.tsx` files that import `react` |
| Who maintains | TC39 (ECMAScript standard) | Microsoft (open source) | Meta and community (React team) |

**Mental model:** JavaScript is the engine. TypeScript is a very smart spell-checker and grammar-checker for that engine, and it throws itself away before the engine runs. React is a toolkit you can drive with either JS or TS. "TypeScript vs React" is therefore not a real comparison. It is like asking "spell-checker vs cookbook". People *combine* them: React components written in TypeScript (`.tsx`).

**Superset, precisely.** Every valid JavaScript program is (syntactically) a valid TypeScript program. TypeScript adds syntax (type annotations, `interface`, generics, `enum`, ...) and a checker. A JS file may still produce *type errors* in TS (e.g. `"5" * 2` is fine for the JS engine, but TS flags it), which is the entire point.

See [`04-javascript-modern-syntax.md`](./04-javascript-modern-syntax.md) for the language features TS builds on, and [`06-react-guide.md`](./06-react-guide.md) for React itself.

## 1.2 The same feature three ways

Feature: "a badge that shows a user's name and an optional role."

### Plain JavaScript

```js
// badge.js
function formatBadge(user) {
  const role = user.role ? ` (${user.role})` : "";
  return user.name.toUpperCase() + role;
}

formatBadge({ name: "Ada", role: "admin" }); // "ADA (admin)"
formatBadge({ nam: "Ada" });                 // crashes at runtime: TypeError: Cannot read properties of undefined (reading 'toUpperCase')
```

JS happily accepts the typo `nam`. You find out when the program runs, maybe in production.

### TypeScript

```ts
// badge.ts
interface User {
  name: string;
  role?: string; // optional
}

function formatBadge(user: User): string {
  const role = user.role ? ` (${user.role})` : "";
  return user.name.toUpperCase() + role;
}

formatBadge({ name: "Ada", role: "admin" }); // ✅
formatBadge({ nam: "Ada" });
// ❌ Error: Object literal may only specify known properties, but 'nam' does not
//    exist in type 'User'. Did you mean to write 'name'?
```

The error appears **in your editor as you type**, long before anything runs.

### Typed React component

```tsx
// Badge.tsx
import type { ReactElement } from "react";

interface BadgeProps {
  name: string;
  role?: string;
}

export function Badge({ name, role }: BadgeProps): ReactElement {
  return (
    <span className="badge">
      {name.toUpperCase()}
      {role && ` (${role})`}
    </span>
  );
}

// <Badge name="Ada" role="admin" />   ✅
// <Badge nam="Ada" />                 ❌ Error: Type '{ nam: string; }' is not assignable to type 'IntrinsicAttributes & BadgeProps'.
// <Badge name={42} />                 ❌ Error: Type 'number' is not assignable to type 'string'.
```

Notice the pattern: the **React part** (JSX, component function) is identical to JS React. The **TypeScript part** is only the `interface BadgeProps` and the annotations. Delete them and you have working JS.

## 1.3 A concrete bug TypeScript catches and JavaScript doesn't

```js
// JavaScript: a classic "it worked in the demo" bug
function totalPrice(items) {
  return items.reduce((sum, item) => sum + item.price * item.qty, 0);
}

const cart = [{ price: "10", qty: 2 }, { price: 5, qty: 1 }]; // price came from a form: a string!
console.log(totalPrice(cart)); // 25: "10" * 2 is coerced to 20, so it *looks* fine...

function addTax(total) { return total + 0.2 * total; }
console.log(addTax("25"));     // "255": "25" + 5 is string concatenation, not addition
```

The first call hides the bug because `*` coerces strings to numbers; the second exposes it because `+` with a string concatenates. Nothing warns you until a customer sees a total of 255.

```ts
// TypeScript
interface CartItem { price: number; qty: number }

function totalPrice(items: CartItem[]): number {
  return items.reduce((sum, item) => sum + item.price * item.qty, 0);
}

const cart = [{ price: "10", qty: 2 }, { price: 5, qty: 1 }];
totalPrice(cart);
// ❌ Error: Argument of type '({ price: string; qty: number; } | { price: number; qty: number; })[]'
//    is not assignable to parameter of type 'CartItem[]'. ... Types of property 'price' are incompatible.
```

Other everyday bugs TS prevents: `undefined is not a function` from wrong call shapes, forgetting a `null` check (`user.address.city` when `address` can be `null`), renaming a property in one file but not another, forgetting to handle a new case in a `switch`, passing arguments in the wrong order.

**The real superpower isn't catching typos; it's refactoring.** Rename a field and the compiler lists every place that must change. That is why large teams adopt it.

## 1.4 Structural typing (a.k.a. "duck typing, checked")

TypeScript compares types by **shape**, not by name. If an object has the required properties with compatible types, it fits.

```ts
interface Point { x: number; y: number }

class Vec2 { constructor(public x: number, public y: number) {} }

const p: Point = new Vec2(1, 2); // ✅ no `implements Point` needed; shape matches

function len(p: Point) { return Math.hypot(p.x, p.y); }
const extra = { x: 3, y: 4, label: "hi" };
len(extra); // ✅ extra properties are fine when passing a *variable*
len({ x: 3, y: 4, label: "hi" });
// ❌ Error: Object literal may only specify known properties, and 'label' does not exist in type 'Point'.
//    (a *fresh* object literal gets an extra "typo check"; see §5.5)
```

Contrast with languages like Java/C# (**nominal** typing) where two classes with identical fields are still different types. In TS, two *differently named* interfaces with the same shape are interchangeable. Consequence: `type UserId = string` and `type OrderId = string` are the **same type**. If you want them kept apart, see *branded types* (Tier 3).

## 1.5 Type erasure and why runtime validation still matters

When TS compiles, **all types vanish**. Output is plain JS:

```ts
// input
interface User { id: number; name: string }
const u: User = JSON.parse(text);

// output (JavaScript)
const u = JSON.parse(text);
```

Consequences:

1. You can't do `if (x instanceof User)` for an interface, because `User` does not exist at runtime.
2. You can't ask "what type is this?" at runtime beyond JS's `typeof`/`instanceof`.
3. **TS cannot protect you from data it didn't create.** `JSON.parse` returns `any`. A `fetch` response, `localStorage`, `postMessage`, URL params, form data, environment variables: all are "outside the type system". If you *claim* they have a type (`as User`), you're just lying to the compiler.

The fix is **runtime validation at the boundaries** with a schema library such as **zod**, valibot, ArkType, or io-ts, which gives you both a runtime check and a derived static type:

```ts
import { z } from "zod";

const UserSchema = z.object({
  id: z.number(),
  name: z.string(),
  email: z.email().optional(),   // zod 4 style; z.string().email() still works but is deprecated
});

type User = z.infer<typeof UserSchema>; // type: { id: number; name: string; email?: string | undefined }

async function loadUser(id: number): Promise<User> {
  const res = await fetch(`/api/users/${id}`);
  const data: unknown = await res.json();   // honest type: we don't know yet
  return UserSchema.parse(data);            // throws if the shape is wrong; otherwise typed
}
```

> **Mentor rule:** *Types describe what you believe. Validation proves it.* Validate at every trust boundary (network, storage, user input); trust types inside your own code.

## 1.6 `tsc` vs transpile-only tools vs Node's built-in type stripping

TypeScript the *tool* does **two separate jobs**, and people confuse them:

| Job | What | Who can do it |
|---|---|---|
| **Type checking** | Find type errors | Only `tsc` (the TypeScript compiler) and the language service in your editor |
| **Transpiling** (emit JS) | Remove types, downlevel syntax | `tsc`, **esbuild**, **SWC**, **Babel** (`@babel/preset-typescript`), Bun, Deno, etc. |

esbuild, SWC and Babel are **transpile-only**: they strip types and *never* check them, which is why they're 10-100x faster. A typical modern setup (Vite, Next.js) is therefore:

```text
Dev server / build  ->  esbuild or SWC strips types  (fast, no checking)
CI + editor         ->  tsc --noEmit                  (the actual type check)
```

So `npm run build` succeeding does **not** prove your types are correct unless the build also runs `tsc --noEmit`. Add a `"typecheck": "tsc --noEmit"` script and run it in CI.

**Consequence of transpile-only tools:** each file is compiled in isolation, so features needing whole-program knowledge are unsafe. That's why `isolatedModules`/`verbatimModuleSyntax` exist (Tier 2) and why `const enum` and `namespace` are discouraged.

**Node's built-in type stripping.** Node can run `.ts` files directly (`node app.ts`) by *erasing* the types: replacing them with whitespace, with no type checking and no transformation. The timeline: added behind `--experimental-strip-types` in Node 22.6, **on by default** since Node 23.6 and 22.18, and marked **stable** in Node 25.2 and 24.12. Rules to remember:

- Only **erasable** syntax works. `enum`, `namespace` with runtime code, constructor **parameter properties**, `import x = require()` aliases and decorators all fail. TypeScript's `erasableSyntaxOnly` flag (🆕 New, §5.11) reports exactly those constructs at compile time.
- Node **ignores `tsconfig.json`**, so `paths` aliases and downlevelling don't apply.
- Relative imports must include the real extension: `import { x } from "./util.ts"`. Enable `allowImportingTsExtensions` (with `noEmit`) so `tsc` accepts that, or `rewriteRelativeImportExtensions` if `tsc` also emits JS.
- You still run `tsc --noEmit` for the actual type check.

## 1.7 `.d.ts` files and DefinitelyTyped

A **declaration file** (`.d.ts`) holds *only types*, no runtime code. It describes the shape of JS code that has no TS source.

```ts
// math-lib.d.ts: describes an untyped JS library
declare module "math-lib" {
  export function add(a: number, b: number): number;
  export const VERSION: string;
}
```

Where do they come from?
1. **Bundled** with the package (`"types"` or `"typings"` field in its `package.json`). Most modern libs do this (including React 19-era ecosystem libs like zod).
2. **DefinitelyTyped**, a community repo; install as `npm i -D @types/node @types/react ...`. Packages you `import` (like `react`) pick up their `@types` automatically. *Global* ones (like `@types/node`, which declares `process` and `Buffer`) are only loaded if listed in `"types"`, because since TS 6.0 `types` defaults to `[]`.
3. **You write one** for the odd untyped library (Tier 2: "typing third-party libs").

The compiler also *generates* `.d.ts` for your own library when `declaration: true`.

## 1.8 How TypeScript versions are released

- TypeScript uses **`major.minor.patch`**, but it does **not** follow strict semver: *minor* releases (7.0 → 7.1 → 7.2 ...) may contain **breaking changes** in type checking (new errors in code that compiled before). Patches (7.1.1, 7.1.2) are bug fixes. Major versions (6.0, 7.0) are for big shifts such as removing options or replacing the compiler.
- Through the 5.x line a new minor shipped **about every three months**. In 2026 the gaps were longer because of the native port (6.0 in March, 7.0 in July, 7.1 in December). Each release has a beta and an RC first, announced on the TypeScript blog with an iteration plan on GitHub.
- **Nightly builds** are published as `typescript@next`.
- Practical advice: **pin the version** in `package.json` (`"typescript": "~7.1.2"`), upgrade deliberately, and read the "Breaking changes" part of each release post. Make your editor use the workspace version so it matches CI.
- Features are also gated by compiler flags; your `tsconfig.json` decides how strict you are.

## 1.9 Setting up a project (30-second version)

```bash
mkdir ts-demo && cd ts-demo
npm init -y
npm i -D typescript
npx tsc --init          # creates a short, modern tsconfig.json (strict, nodenext, verbatimModuleSyntax)
```

`tsc --init` targets Node-style projects (`"module": "nodenext"`). For an app bundled by Vite/webpack/esbuild, use the baseline at the top of this guide instead (`moduleResolution: "bundler"`, `noEmit`). In practice, frameworks generate the tsconfig for you (`npm create vite@latest` → *react-ts*), and you only adjust it.

Don't worry about every line yet; each option is explained in §3.17. Run `npx tsc --noEmit` to type-check.

## 1.10 Three mental models that explain almost everything

Most confusion about TypeScript disappears once these three models are in your head. The rest of the guide keeps coming back to them.

**Model 1: a type is a set of values.** `string` is the set of all strings, `"a"` is a set with one member, `never` is the empty set, and `unknown` is the set of everything. `A | B` is the union of two sets, and `A & B` is their overlap. "`X` is assignable to `Y`" means "every value in `X` is also in `Y`", which is the subset relation.

```ts
type A = "a" | "b";            // a set with two values
type B = "b" | "c";
type Either = A | B;           // type: "a" | "b" | "c"   (union of the two sets)
type Both = A & B;             // type: "b"               (only what is in both sets)
type Nothing = A & number;     // type: never             (the empty set: no value is both)

declare let wide: string;      // the set of every string
declare let narrow: "a";       // a set with one member
wide = narrow;                 // ✅ a smaller set fits into a bigger one
narrow = wide;                 // ❌ Error: Type 'string' is not assignable to type '"a"'.
```

For object types the same rule gives a result that surprises people: `{ id: number; name: string }` is assignable to `{ id: number }`. Requiring *more* properties describes *fewer* values, so the bigger-looking type is the smaller set. This is structural typing (§1.4) seen through the set model.

**Model 2: the compiler knows only what it can see in the code.** It follows your `if`, `switch` and `return` statements and narrows each variable along the way (§2.9). It does not run your program, and it does not look inside the functions you call.

```ts
function describe(value: string | number | null) {
  if (value === null) return "nothing";                        // after this line: string | number
  if (typeof value === "string") return value.toUpperCase();   // here: string
  return value.toFixed(1);                                     // here: number (the rest was ruled out)
}

let current: string | null = "x" as string | null;
function reset() { current = null; }
if (current !== null) {
  reset();               // the compiler does not look inside reset()
  current.length;        // ✅ compiles, then crashes at runtime
}
```

The second half shows the cost: TypeScript is **deliberately not fully sound**. It prefers being practical over being provably correct, so a few programs compile and still fail (§8.1 lists the known gaps). A green compile is strong evidence that the code is right. It is not a proof.

**Model 3: there are two worlds, and only one of them runs.** Types exist while you edit and compile; values exist when the program runs. Everything in the type world is erased (§1.5). So a type can never check data that arrives at runtime, and anything that must work at runtime (`instanceof`, a list of allowed strings, validation) needs a value. `typeof value` in a type position is the bridge from values to types (§3.4); nothing goes the other way.

> **Mentor tip:** when a type error confuses you, ask three questions in this order. Which set is too big, or too small? What has the compiler seen at this line, and what does it not know? Am I asking the type world to do a runtime job?

---

# 2. Tier 1: Must know (daily use)

If you only learn this tier well, you can already work productively in any TypeScript codebase.

## 2.1 Primitive types

**Purpose.** Declare what kind of simple value a variable holds, so wrong operations are rejected.

**Example.**

```ts
const title: string = "Hello";
const count: number = 42;          // ints and floats are both `number`
const active: boolean = true;
const big: bigint = 9007199254740993n;
const id: symbol = Symbol("id");
const nothing: null = null;
let maybe: undefined = undefined;

count.toUpperCase();
// ❌ Error: Property 'toUpperCase' does not exist on type 'number'.
```

**How it works.** Each annotation is a *set of allowed values*. `string` is the set of all strings. Assigning a value outside the set is an error.

**Pitfalls.**

- Use lowercase `string`, `number`, `boolean`. The capitalised `String`, `Number`, `Boolean` are *wrapper object* types; almost never what you mean.
- Without `strictNullChecks` (part of `strict`), `null`/`undefined` are assignable to everything. Always turn `strict` on.

**Mentor tip.** Don't annotate when the value is obvious: `const count = 42` is already `number` (inference, §2.6).

## 2.2 Arrays and tuples

**Purpose.** Describe lists. Arrays are *any length, one element type*. Tuples are *fixed length, position-specific types*.

**Example.**

```ts
const names: string[] = ["a", "b"];
const ids: Array<number> = [1, 2];           // same thing, generic syntax
const ro: readonly string[] = ["x"];         // can't push/mutate
ro.push("y");                                // ❌ Error: Property 'push' does not exist on type 'readonly string[]'.

// Tuple
const pair: [string, number] = ["age", 30];
const [label, value] = pair;                 // type: label is string, value is number
pair[2];                                     // ❌ Error: Tuple type '[string, number]' of length '2' has no element at index '2'.

// Labeled & optional elements
type Range = [start: number, end: number, step?: number];

// Variadic tuples
type Concat<A extends unknown[], B extends unknown[]> = [...A, ...B];
type R = Concat<[1, 2], [3]>;                // type: [1, 2, 3]
```

**How it works.** A tuple is an array whose type knows its length and per-index types. React's `useState` returns a tuple: `[state, setState]`. At runtime both are ordinary JS arrays; the difference exists only in the checker.

**Pitfalls.** `const x = ["a", 1]` infers `(string | number)[]` (array), **not** a tuple. Annotate or use `as const` (§3.6) to get a tuple. With `noUncheckedIndexedAccess`, `names[0]` is `string | undefined` (§3.17). Tuples are still mutable unless marked `readonly [string, number]`, so `pair.push(1)` compiles.

**Mentor tip.** Return a tuple when callers will rename the parts (`const [value, setValue] = ...`); return an object when there are more than two or three values, because `{ data, error, isLoading }` reads better than `result[2]`.

## 2.3 Object types, `type` vs `interface`

**Purpose.** Describe the shape of objects.

**Example.**

```ts
// Inline
function greet(user: { name: string; age?: number }) {}

// Type alias
type User = {
  id: number;
  name: string;
};

// Interface
interface Product {
  id: number;
  title: string;
}

// Extending
interface Admin extends User2 { permissions: string[] }
interface User2 { id: number; name: string }

type Employee = User & { department: string };   // intersection (§3.11)
```

### `type` vs `interface` — the practical comparison

| | `interface` | `type` alias |
|---|---|---|
| Object shapes | ✅ | ✅ |
| Unions (`A \| B`), primitives, tuples, mapped/conditional types | ❌ | ✅ |
| Extend | `extends` | `&` (intersection) |
| **Declaration merging** (same name twice = merged) | ✅ | ❌ (duplicate identifier error) |
| `implements` in classes | ✅ | ✅ (if object-like) |
| Error messages / perf | Slightly better caching in huge codebases | Fine |
| Can be augmented from outside (module augmentation) | ✅ | ❌ |

```ts
interface Window { appVersion: string }   // merges into the global Window interface
type ID = string | number;                // only a type alias can do this
```

**How it works.** Both create a *name for a shape*; neither emits any JavaScript. An `interface` is an open declaration the compiler can merge and cache by name. A `type` alias is just a name for any type expression, so it can express things an interface can't (unions, tuples, mapped and conditional types).

**Pitfalls.**

- Accidental merging: declaring `interface User` in two files of a global script silently combines them instead of erroring.
- `A & B` with conflicting property types doesn't error at the declaration; the property becomes `never` (§3.11). `interface B extends A` reports the conflict immediately.

**Mentor tip.** Use `interface` for public object shapes that others may extend (library APIs, class contracts); use `type` for unions, tuples, function types, utility compositions. Within a team, **pick one convention and be consistent**. Either is fine for plain props.

## 2.4 Optional and readonly properties

**Purpose.** Mark properties that may be absent (`?`) or must not be reassigned (`readonly`).

**Example.**

```ts
interface Settings {
  readonly id: string;     // can't be reassigned after creation
  theme?: "light" | "dark"; // may be missing: type is "light" | "dark" | undefined
}

const s: Settings = { id: "a" };
s.id = "b";               // ❌ Error: Cannot assign to 'id' because it is a read-only property.
s.theme?.toUpperCase();   // ok: must handle undefined
```

**How it works.** `?` makes the property type `T | undefined` *and* allows the key to be missing. `readonly` is compile-time only; at runtime the property is perfectly writable (use `Object.freeze` for real immutability).

**Pitfalls.** `readonly` is shallow: `readonly items: string[]` still allows `items.push`. Use `readonly string[]` for the array too. By default `{ theme?: X }` accepts `theme: undefined` explicitly; `exactOptionalPropertyTypes` (§3.17) changes that. A `readonly` object is also assignable to a mutable one of the same shape, so `readonly` is a guard against *your* mistakes, not a guarantee.

**Mentor tip.** Mark data that flows *into* a function as `readonly` (`function total(items: readonly Item[])`). It documents "I won't mutate this", and callers can pass both mutable and readonly arrays.

## 2.5 Unions and literal types

**Purpose.** Say "one of several possibilities". The signature feature of TS: JavaScript values really are of varying shape.

**Example.**

```ts
type Id = string | number;
type Status = "idle" | "loading" | "success" | "error";   // literal union
type Dice = 1 | 2 | 3 | 4 | 5 | 6;

function setStatus(s: Status) {}
setStatus("loading");
setStatus("done");
// ❌ Error: Argument of type '"done"' is not assignable to parameter of type 'Status'.

function show(id: Id) {
  id.toFixed();          // ❌ Error: Property 'toFixed' does not exist on type 'Id'. (narrow first)
}
```

**How it works.** A union is the *set union* of its members; you may only use operations valid for **all** members until you **narrow** (§2.9). Literal types are single-value types: `"idle"` is a type with exactly one value.

**Pitfalls.** `let s = "idle"` infers `string` (widened) but `const s = "idle"` infers `"idle"`. Object properties widen too: `const o = { status: "idle" }` → `status: string`. Fix with `as const` or an annotation.

**Mentor tip.** Literal unions replace most enums (§2.13) and make autocomplete delightful.

## 2.6 Type inference

**Purpose.** TypeScript works out types for you so you don't write them everywhere.

**Example.**

```ts
const n = 10;                       // type: 10  (const → literal type)
let m = 10;                         // type: number
const list = [1, 2, 3];             // type: number[]
const user = { name: "A", age: 3 }; // type: { name: string; age: number }

function double(x: number) {        // return type inferred
  return x * 2;                     // type: number
}

const upper = ["a", "b"].map(s => s.toUpperCase());  // type: s is string (from the array)
```

**How it works.** Inference runs in two directions. *Bottom-up*: from a value to its variable (`let m = 10` → `number`). *Top-down* (contextual typing): from an expected type to the expression inside it, which is how the `s` in `.map(s => ...)` gets its type without an annotation. `const` keeps literal types (`10`), `let` widens them (`number`) because the variable may change.

**Pitfalls.**

- `const xs = []` starts as an "evolving array" whose type grows as you push. It's confusing to read; annotate it: `const xs: string[] = []`.
- An unannotated exported function's return type silently changes when you edit its body, which can break callers far away.

**Mentor tip.** Annotate the boundaries, infer the inside:

| Annotate | Let TS infer |
|---|---|
| Function **parameters** (always) | Local variables |
| Exported function **return types** (stable API; catches accidental changes) | Callback parameters |
| Empty initialisers: `const xs: string[] = []` | Obvious literals |
| Public object/props types | Results of generic calls |

## 2.7 Function types

**Purpose.** Type the inputs and output so every call is checked.

**Example.**

```ts
function add(a: number, b: number): number { return a + b; }

const sub = (a: number, b: number): number => a - b;

// optional and default parameters
function greet(name: string, greeting?: string) {            // greeting: string | undefined
  return `${greeting ?? "Hello"}, ${name}`;
}
function pow(base: number, exp: number = 2) {}               // exp: number (callers may omit)

// rest parameters
function sum(...nums: number[]) { return nums.reduce((a, b) => a + b, 0); }

// function type expressions
type Comparator<T> = (a: T, b: T) => number;
const byLen: Comparator<string> = (a, b) => a.length - b.length;  // params contextually typed

// call signature in an object type
interface Callable { (x: number): string; description: string }

// this parameter (fake param, erased)
function onClick(this: HTMLButtonElement, ev: MouseEvent) { this.disabled = true; }

add(1);            // ❌ Error: Expected 2 arguments, but got 1.
add(1, "2");       // ❌ Error: Argument of type 'string' is not assignable to parameter of type 'number'.
```

### `void` and `never`

```ts
function log(msg: string): void { console.log(msg); }   // returns nothing useful

function fail(msg: string): never { throw new Error(msg); } // never returns normally
function loop(): never { while (true) {} }
```

- `void`: the function's return value should be ignored. A callback typed `() => void` may still *return* something (`[1,2].forEach(x => arr.push(x))` is fine, since `push` returns a number). That's intentional.
- `never`: the empty set; no value exists. Use for functions that always throw, and for exhaustiveness checks (§2.17).

**How it works.** A function type is checked in two places: at the **definition** (does the body return what the signature promises?) and at every **call** (right number and types of arguments?). Function types are compared structurally: a function that takes *fewer* parameters is assignable to a type expecting more, which is why `arr.forEach(x => ...)` works even though `forEach` passes three arguments.

**Pitfalls.** A required parameter after an optional one is an error. A parameter with a default is optional for callers automatically. Always annotate parameters; unannotated ones become implicit `any` (an error under `noImplicitAny`, which `strict` enables). Passing a method as a callback (`button.onclick = obj.handle`) loses `this`; a `this:` parameter in the signature makes the compiler catch it.

**Mentor tip.** Annotate the return type of exported functions. It turns "I accidentally returned `undefined` on one path" into a compile error at the function instead of a confusing error at a distant call site.

## 2.8 `any` vs `unknown`

**Purpose.** Escape hatches. `any` turns the checker **off**; `unknown` says "could be anything; prove it before use".

**Example.**

```ts
let a: any = "hi";
a.foo.bar.baz();        // ✅ compiles, then crashes at runtime: any disables everything
const n: number = a;    // ✅ compiles (any is assignable to anything)

let u: unknown = JSON.parse("...");
u.foo;                  // ❌ Error: 'u' is of type 'unknown'.
const x: number = u;    // ❌ Error: Type 'unknown' is not assignable to type 'number'.

if (typeof u === "string") {
  u.toUpperCase();      // ✅ narrowed to string
}
```

| | `any` | `unknown` |
|---|---|---|
| Assign **to** it | anything | anything |
| Assign it **to** others | anything (unsafe) | only `unknown`/`any` |
| Property access / call | allowed | **forbidden until narrowed** |
| Spreads unsafety | yes (it "infects" results) | no |

**How it works.** `unknown` is the *top type*: the set of all values. You can put anything in, but to take something out you must prove what it is. `any` is both top and bottom for assignability: a hole.

**Pitfalls.** `any` is contagious: `const y = anyValue.foo` is `any`; one leak undermines downstream code. `useUnknownInCatchVariables` (part of `strict`) makes `catch (e)` give `unknown`.

**Mentor tip.** (1) Treat `any` as debt; use `unknown` for data you don't know yet. (2) Turn on `noImplicitAny`. (3) ESLint `@typescript-eslint/no-explicit-any` helps. (4) If you must silence something temporarily, prefer `@ts-expect-error` with a reason (Tier 4).

## 2.9 Narrowing

**Purpose.** A union like `string | number` must be reduced to one member before you use member-specific operations. TS follows your `if`/`switch`/return paths and **narrows** the type inside each branch.

**Example.**

```ts
function pad(v: string | number) {
  if (typeof v === "string") {
    return v.padStart(5);          // type: string
  }
  return v.toFixed(2);             // type: number  (string was ruled out)
}
```

### The narrowing toolbox

```ts
// 1. typeof: "string" | "number" | "bigint" | "boolean" | "symbol" | "undefined" | "object" | "function"
function f(x: string | number | undefined) {
  if (typeof x === "string") x;       // type: string
  else if (typeof x === "number") x;  // type: number
  else x;                             // type: undefined
}

// 2. truthiness
function len(s?: string) {
  if (s) return s.length;             // type: string (truthiness also rules out "": careful!)
  return 0;
}

// 3. equality
function eq(a: string | number, b: string | boolean) {
  if (a === b) { a; }                 // type: string (the only overlap)
}
function nn(x: string | null | undefined) {
  if (x != null) x.length;            // type: string (loose != null removes null AND undefined)
}

// 4. `in` operator
type Fish = { swim(): void };
type Bird = { fly(): void };
function move(a: Fish | Bird) {
  if ("swim" in a) a.swim();          // type: Fish
  else a.fly();                       // type: Bird
}

// 5. instanceof
function when(d: Date | string) {
  return d instanceof Date ? d.getTime() : Date.parse(d);
}

// 6. Array.isArray
function arr(x: string | string[]) { return Array.isArray(x) ? x.join() : x; }

// 7. Discriminant property (see §2.17) and user type guards (§3.1)
```

**How it works.** The compiler walks the control-flow graph. At each point each variable has a *narrowed* type; assignments and checks refine it, and merges at the end of branches re-union it.

**Pitfalls.**

- **Truthiness removes `0`, `""`, `NaN` too**: `if (count)` treats 0 as missing. Use `count !== undefined`.
- Narrowing of **properties** works for `const`/readonly paths but gets **reset** after function calls that might mutate, or inside callbacks for `let` variables (🆕 New: since TS 5.4, closures created after a variable's last assignment keep the narrowing).
- `typeof null === "object"`: narrowing `typeof x === "object"` leaves `T | null`.
- Aliased conditions (`const isStr = typeof x === "string"; if (isStr)`) narrow too (aliased-condition analysis) when `x` is a `const`/readonly/unassigned param.

**Mentor tip.** When TS says "possibly undefined", the right fix is almost always *a check*, not `!`.

## 2.10 Type assertions: `as`, non-null `!`

**Purpose.** You know something the compiler can't; tell it. This does **no runtime check**.

**Example.**

```ts
const el = document.getElementById("app") as HTMLDivElement;  // assertion
const input = <HTMLInputElement>document.querySelector("input"); // angle-bracket form: not allowed in .tsx

declare function getName(): string | undefined;
const maybe = getName();
maybe!.length;            // non-null assertion: "trust me, it's not undefined"

const n = "5" as number;  // ❌ Error: Conversion of type 'string' to type 'number' may be a mistake because neither type sufficiently overlaps with the other.
const m = ("5" as unknown) as number; // ✅ compiles (double assertion) — and is a lie

// const assertion: different feature
const dirs = ["N", "S"] as const;
```

**How it works.** `as T` is allowed only when `T` and the expression's type sufficiently *overlap* (one assignable to the other). It *overrides* the checker; it never converts the value.

**Pitfalls.** When *not* to use them (most of the time):

- To silence an error you don't understand. Fix the type or narrow.
- On `JSON.parse`/`fetch` data (`as User`): use validation (§1.5).
- `!` on values that can really be absent (`map.get(k)!`): handle `undefined` explicitly.
- Double assertion `as unknown as T`: a smell; you're defeating the system.

Legitimate uses: DOM lookups where you know the element exists and type (`as HTMLInputElement`), test fixtures, narrowing that TS can't express, library boundaries you've verified.

**Mentor tip.** Prefer a *type guard* (§3.1) or a *validation function* over `as`. Prefer `satisfies` (§3.7) when you want checking without widening.

## 2.11 Generics basics

**Purpose.** Write one function/type that works for many types **without losing type information** (the alternative is `any`).

**Example.**

```ts
// without generics
function firstAny(xs: any[]): any { return xs[0]; }
const a = firstAny([1, 2]);        // type: any (all information lost)

// with generics
function first<T>(xs: T[]): T | undefined { return xs[0]; }
const b = first([1, 2]);           // type: number | undefined   (T inferred as number)
const c = first(["a"]);            // type: string | undefined

// explicit type argument
const d = first<boolean>([true]);

// generic interface / type / class
interface Box<T> { value: T }
const nb: Box<number> = { value: 1 };

type ApiResult<T> = { ok: true; data: T } | { ok: false; error: string };

class Stack<T> {
  private items: T[] = [];
  push(x: T) { this.items.push(x); }
  pop(): T | undefined { return this.items.pop(); }
}
const s = new Stack<string>();
s.push(1);   // ❌ Error: Argument of type 'number' is not assignable to parameter of type 'string'.

// default type parameter
interface Paged<T = unknown> { items: T[]; total: number }

// multiple params
function pair<A, B>(a: A, b: B): [A, B] { return [a, b]; }
```

**How it works.** `T` is a *type variable*: a placeholder filled in per call. TS infers it from the arguments, then substitutes everywhere in the signature. Think of it as a function **on types**.

**Pitfalls.** (1) Inside a generic function you know nothing about `T`, so `x.length` fails until you constrain it (§3.2). (2) Don't add a type parameter used only once (`function f<T>(x: T): void`) — it adds nothing. (3) In `.tsx` files `<T>(x: T) => x` parses as JSX; write `<T,>(x: T) => x` or `<T extends unknown>(...)`.

**Mentor tip.** Name type params meaningfully when there are several: `<TInput, TOutput>`. Single letters are fine for one. Before writing `<T>`, ask "which two places must agree on the same type?" If no input and output need to be linked, you probably don't need a generic.

## 2.12 Common utility types

**Purpose.** Build new types *from* existing ones instead of retyping them. These ship with TypeScript (no import needed); they are *generic types that transform other types*, and you'll use them constantly.

**Example.**

```ts
interface User { id: number; name: string; email?: string }
```

| Utility | Meaning | Example result |
|---|---|---|
| `Partial<T>` | all props optional | `{ id?: number; name?: string; email?: string }` |
| `Required<T>` | all props required | `{ id: number; name: string; email: string }` |
| `Readonly<T>` | all props readonly | |
| `Pick<T, K>` | keep only keys `K` | `Pick<User, "id"\|"name">` |
| `Omit<T, K>` | drop keys `K` | `Omit<User, "email">` |
| `Record<K, V>` | object with keys `K` of value `V` | `Record<"a"\|"b", number>` |
| `Exclude<U, X>` / `Extract<U, X>` | remove / keep union members | `Exclude<"a"\|"b","a">` → `"b"` |
| `NonNullable<T>` | remove `null`/`undefined` | `NonNullable<string \| null>` → `string` |
| `ReturnType<F>` | function's return type | |
| `Parameters<F>` | tuple of param types | |
| `ConstructorParameters`, `InstanceType` | class related | |
| `Awaited<T>` | unwrap Promise recursively | `Awaited<Promise<Promise<number>>>` → `number` |
| `Uppercase/Lowercase/Capitalize/Uncapitalize` | string literal transforms | |
| 🆕 `NoInfer<T>` | block inference site | see Tier 3 |

```ts
type UpdateUser = Partial<Pick<User, "name" | "email">>;
// type: { name?: string; email?: string }

type PublicUser = Omit<User, "email">;

const roles: Record<"admin" | "user", string[]> = {
  admin: ["read", "write"],
  user: ["read"],
};
// delete the `user` line → ❌ Error: Property 'user' is missing in type '{ admin: string[]; }' ...

function fetchUser() { return Promise.resolve({ id: 1, name: "A" }); }
type FetchedUser = Awaited<ReturnType<typeof fetchUser>>;   // type: { id: number; name: string }

type Args = Parameters<typeof setTimeout>;   // type (DOM lib): [handler: TimerHandler, timeout?: number, ...arguments: any[]]
```

**How it works.** Each utility is an ordinary type alias written with the advanced features of Tier 3. For example, `Partial<T>` is the mapped type `{ [K in keyof T]?: T[K] }` and `ReturnType<F>` is a conditional type with `infer`. They run entirely at compile time and produce no JavaScript.

**Pitfalls.** `Partial`, `Readonly` are **shallow** (see `DeepPartial`, Tier 3). `Omit<T, K>` doesn't check that `K` is a key of `T` (it accepts any string), so typos silently do nothing; `Pick` does check. `Omit` over a union collapses the union (use a distributive version).

**Mentor tip.** Derive types instead of copy-pasting: `type CreateUserDto = Omit<User, "id">` stays in sync when `User` changes (**single source of truth**).

## 2.13 Enums vs union-of-literals

**Purpose.** Name a fixed set of related constants.

**Example.**

```ts
// enum
enum Direction { Up, Down, Left, Right }     // numeric: Up = 0 ...
enum Color { Red = "RED", Green = "GREEN" }  // string enum

const d: Direction = Direction.Up;
Color.Red;  // value at runtime: "RED"

// union of literals (preferred by many teams)
type Dir = "up" | "down" | "left" | "right";

// object + as const + derived union (keeps a runtime list too)
const DIRS = ["up", "down", "left", "right"] as const;
type Dir2 = (typeof DIRS)[number];           // type: "up" | "down" | "left" | "right"

const Status = { Active: "active", Banned: "banned" } as const;   // enum-like object
type Status = (typeof Status)[keyof typeof Status];                // type: "active" | "banned"
```

**How it works.** An `enum` is one of the few TypeScript features that **generates JavaScript**. `enum Direction { Up, Down }` compiles to roughly:

```js
var Direction;
(function (Direction) {
  Direction[Direction["Up"] = 0] = "Up";      // forward (Up -> 0) and reverse (0 -> "Up") mapping
  Direction[Direction["Down"] = 1] = "Down";
})(Direction || (Direction = {}));
```

A literal union emits nothing; the `as const` object emits only the plain object you wrote.

| | `enum` | union of literals |
|---|---|---|
| Emits runtime JS | **Yes** (an object, IIFE) | **No** (erased) |
| Works with type-stripping tools | ❌ (needs transform) | ✅ |
| Strings from JSON/API compatible | String enum member ≠ plain string (`"RED"` not assignable to `Color` without a cast) | ✅ direct |
| Reverse mapping | numeric enums only | n/a |
| Iterating values | awkward | easy with `as const` array |

**Pitfalls.** Since TS 5.0 all enums are *union enums*, so assigning an out-of-range literal (`const x: Direction = 99`) is an error; older code may still rely on the old looseness. String enums are nominal: an API string `"RED"` isn't assignable to `Color` without a cast. Enums don't work with Node's type stripping or `erasableSyntaxOnly` (§5.11). `const enum` is fragile with `isolatedModules` (§5.2).

**Mentor tip.** Default to literal unions + `as const` objects. Use `enum` only if the codebase already does or you need reverse mapping.

## 2.14 Typing async / Promise code

**Purpose.** Know what a function returns *eventually*.

**Example.**

```ts
async function getCount(): Promise<number> {
  return 42;                    // you return number; async wraps it in a Promise
}

const p: Promise<string> = new Promise((resolve) => setTimeout(() => resolve("done"), 100));

async function load(): Promise<void> {
  const n = await getCount();   // type: number
  const [a, b] = await Promise.all([getCount(), p]);   // type: [number, string]
}

// returning type of async fn
type R = ReturnType<typeof getCount>;          // type: Promise<number>
type V = Awaited<ReturnType<typeof getCount>>; // type: number

// error handling: catch is `unknown` under strict (useUnknownInCatchVariables)
try { await load(); }
catch (e) {
  if (e instanceof Error) console.error(e.message);
}

// Promise.allSettled result narrowing
const results = await Promise.allSettled([getCount()]);
for (const r of results) {
  if (r.status === "fulfilled") r.value;   // type: number
  else r.reason;                           // type: any
}
```

**How it works.** `async` functions always return a `Promise`, so their declared return type is `Promise<T>` and `return x` must be a `T`. `await` unwraps a `Promise<T>` to `T` (recursively, which is what `Awaited<T>` models). `Promise.all` is typed with a tuple so each position keeps its own type.

**Pitfalls.** An `async` function's return type must be `Promise<...>`; writing `: number` errors. A *forgotten `await`* gives you a `Promise<T>` where you expected `T`; TS flags many cases (for example `if (promise)` is reported because a Promise is always truthy), but not a floating call like `save();`. Use the typescript-eslint `no-floating-promises` rule for that. `res.json()` returns `Promise<any>`: validate it (§1.5).

**Mentor tip.** Annotate async functions' return types (`Promise<User>`). It keeps `any` from `res.json()` from leaking out of the function: the compiler checks what you return against the annotation.

## 2.15 Typing the DOM and events

**Purpose.** The `DOM` lib typings tell you exactly which element/event you have, and that lookups can return `null`.

**Example.**

```ts
const el = document.querySelector("#name");          // type: Element | null
const input = document.querySelector<HTMLInputElement>("#name"); // type: HTMLInputElement | null
const btn = document.getElementById("save");         // type: HTMLElement | null

if (input) {
  input.value = "hi";                                // ✅ narrowed non-null
}

// tag-name overload: createElement / querySelector("a") infer element types
const a = document.createElement("a");               // type: HTMLAnchorElement
a.href = "/x";

// events
btn?.addEventListener("click", (ev) => {
  ev;                                                // type: PointerEvent (inferred from "click")
  ev.clientX;                                        // PointerEvent extends MouseEvent
});

input?.addEventListener("input", (ev) => {
  ev.target;                                         // type: EventTarget | null
  (ev.target as HTMLInputElement).value;             // common cast; or use input.value directly
});

// ✅ better: use currentTarget / the variable you already have
input?.addEventListener("input", () => console.log(input.value));

// custom event
document.addEventListener("app:ready", (e) => {
  (e as CustomEvent<{ at: number }>).detail.at;
});
```

**How it works.** The `DOM` lib (`lib.dom.d.ts`) declares every element interface and an *event map* per element (`HTMLElementEventMap` maps `"click"` to `PointerEvent`, `"keydown"` to `KeyboardEvent`, and so on). `addEventListener` is generic over that map, so the event name chooses the event type. `querySelector` has a similar map for tag names, but an arbitrary CSS selector like `"#name"` can't be analysed, so you get `Element | null`.

**Pitfalls.** `event.target` is `EventTarget | null`, *not* the element, because events bubble; use `event.currentTarget` (typed in React handlers as the element) or capture the element variable. Make sure `"DOM"` is in `lib` (§3.17). The DOM typings are updated with each TypeScript release (for example `click` became `PointerEvent`), so upgrades can change inferred event types.

**Mentor tip.** Prefer the generic form `querySelector<HTMLInputElement>(...)` plus a `null` check over `as HTMLInputElement`: it's equally short, and you still handle the "element not found" case.

## 2.16 Modules and `import type`

**Purpose.** Share code via ES modules, and make **type-only imports explicit** so they're erased and can't cause runtime cycles/side effects.

**Example.**

```ts
// math.ts
export interface Point { x: number; y: number }
export function dist(a: Point, b: Point) { return Math.hypot(a.x - b.x, a.y - b.y); }
export default class Canvas {}

// app.ts
import Canvas, { dist } from "./math.js";           // value imports (note .js extension in Node ESM)
import type { Point } from "./math.js";             // erased entirely
import { type Point as P2, dist as d2 } from "./math.js"; // inline type modifier
export type { Point };                              // type-only re-export
```

**How it works.** Plain `import { Point }` of a type is erased by TS if it's only used as a type. But **transpile-only tools** can't know whether `Point` is a type or a value (they see one file), so `import type` (or `verbatimModuleSyntax`, §3.17) makes your intent explicit.

**Pitfalls.** In Node's native ESM mode (`module: nodenext`), relative imports need file extensions (`./math.js`, even though the source is `math.ts`). With `bundler` resolution you can leave extensions off. You can't use a class imported with `import type` as a value: `new Canvas()` gives `❌ Error: 'Canvas' cannot be used as a value because it was imported using 'import type'.`, which is the point.

**Mentor tip.** Turn on `verbatimModuleSyntax`; then the compiler *forces* you to write `import type` correctly.

## 2.17 Discriminated unions and exhaustive checks with `never`

**Purpose.** Model "one of several shapes" safely. Replaces the JS habit of one big object with lots of optional fields.

**Example.**

```ts
// Anti-pattern: the "bag of optionals"
interface RequestState {
  status: "loading" | "success" | "error";
  data?: string[];
  error?: string;
}
// Nothing stops { status: "success" } with no data. Every use needs `!` or checks.

// ✅ discriminated union: a shared literal "tag" property
type RequestState2 =
  | { status: "loading" }
  | { status: "success"; data: string[] }
  | { status: "error"; error: string };

function render(s: RequestState2): string {
  switch (s.status) {
    case "loading": return "Loading...";
    case "success": return s.data.join(", ");   // type: s is { status: "success"; data: string[] }
    case "error":   return `Oops: ${s.error}`;
  }
}
```

**Exhaustiveness.** Make the compiler yell when you add a new member and forget a case:

```ts
function assertNever(x: never): never {
  throw new Error(`Unexpected: ${JSON.stringify(x)}`);
}

function render2(s: RequestState2): string {
  switch (s.status) {
    case "loading": return "...";
    case "success": return "ok";
    // forgot "error"
    default: return assertNever(s);
    // ❌ Error: Argument of type '{ status: "error"; error: string; }' is not assignable to parameter of type 'never'.
  }
}

// Same idea without a helper: `satisfies never` (or assign to a `never` variable)
function render3(s: RequestState2): string {
  switch (s.status) {
    case "loading": return "...";
    case "success": return "ok";
    default:
      s satisfies never;
      // ❌ Error: Type '{ status: "error"; error: string; }' does not satisfy the expected type 'never'.
      throw new Error("unreachable");
  }
}
```

**How it works.** Checking the tag (`s.status === "success"`) narrows the union to the members whose tag matches. After all cases are handled, what remains is `never` (no possible value), so passing it to a `never` parameter compiles only if you've covered everything.

**Pitfalls.**

- The tag must be a **literal type** (not `string`). Mixed tag types (`boolean | string`) work but get awkward.
- Destructuring the tag into a separate variable *before* switching still narrows (`const { status } = s; if (status === "success") s.data`) only when `s` is a `const` or unmodified parameter.
- Without `assertNever`, a function with a declared return type already reports a missing case (`❌ Error: Function lacks ending return statement and return type does not include 'undefined'.`), but a `void` function or a reducer with a `default: return state` won't. The `never` check is what protects those.

**Mentor tip.** This is *the* pattern for state machines, API results, reducer actions (Redux), and parsers. Learn it cold. When a code review shows an interface with three optional fields that "go together", suggest a discriminated union.

## 2.18 Tier 1 recap checklist

- [ ] I annotate parameters; I let TS infer locals.
- [ ] I use unions + narrowing instead of `any`.
- [ ] I use `unknown` for untrusted data and validate it.
- [ ] I avoid `as` and `!` unless I can say why.
- [ ] I derive types with utilities instead of duplicating.
- [ ] `strict` is on in every project.
- [ ] I model "one of several shapes" as a discriminated union with an exhaustive `switch`, and not as one object with many optional fields.
- [ ] I can explain an "is not assignable" error with the set model from §1.10.

---

# 3. Tier 2: Important

These are the features that separate "uses TypeScript" from "is good at TypeScript". You'll meet them in every serious codebase and library.

## 3.1 User-defined type guards and assertion functions

**Purpose.** Teach the compiler your own narrowing logic, for when `typeof`/`in` can't express it.

**Example.**

```ts
interface Cat { meow(): void }
interface Dog { bark(): void }

// A type predicate: return type "x is T"
function isCat(a: Cat | Dog): a is Cat {
  return "meow" in a;
}

function talk(a: Cat | Dog) {
  if (isCat(a)) a.meow();   // type: Cat
  else a.bark();            // type: Dog
}

// Guard for unknown data
function isStringArray(x: unknown): x is string[] {
  return Array.isArray(x) && x.every(i => typeof i === "string");
}

// Filtering out nulls — the classic use
const maybe: (string | null)[] = ["a", null, "b"];
const clean = maybe.filter((x): x is string => x !== null);   // type: string[]

// Assertion function: throws or narrows for the *rest of the scope*
function assertIsString(x: unknown): asserts x is string {
  if (typeof x !== "string") throw new TypeError("not a string");
}
function use(v: unknown) {
  assertIsString(v);
  v.toUpperCase();          // type: string (from here on)
}

// asserts condition
function assert(cond: unknown, msg?: string): asserts cond {
  if (!cond) throw new Error(msg ?? "Assertion failed");
}
```

**How it works.** The return annotation `x is T` is a *promise the compiler trusts*: "if I return true, x is T". It **does not verify** your body.

**Pitfalls.** A wrong guard is a silent lie (`function isUser(x: unknown): x is User { return true }` compiles). Keep guards small and test them. 🆕 New: since TS 5.5, TS can *infer* simple predicates (`x => x !== null`) so `.filter(x => x !== null)` just works (§4.11). An assertion function called through a `const` arrow needs an explicit type annotation on the `const` (`const f: (x: unknown) => asserts x is string = ...`); otherwise you get "Assertions require every name in the call target to be declared with an explicit type annotation."

**Mentor tip.** For data from outside (API, storage), a schema library (§1.5) is a type guard you don't have to write or test by hand: `UserSchema.safeParse(x).success` plus the parsed data. Hand-written guards are best for small internal unions.

## 3.2 Generic constraints (`extends`)

**Purpose.** Restrict what `T` may be so you can safely use certain members.

**Example.**

```ts
function longest<T extends { length: number }>(a: T, b: T): T {
  return a.length >= b.length ? a : b;
}
longest("abc", "de");          // type: string
longest([1, 2], [1]);          // type: number[]
longest(1, 2);
// ❌ Error: Argument of type 'number' is not assignable to parameter of type '{ length: number; }'.

// constrain one type param by another
function getProp<T, K extends keyof T>(obj: T, key: K): T[K] {
  return obj[key];
}
const user = { id: 1, name: "A" };
getProp(user, "name");         // type: string
getProp(user, "nope");         // ❌ Error: Argument of type '"nope"' is not assignable to parameter of type '"id" | "name"'.
```

**How it works.** `T extends X` reads as "`T` must be assignable to `X`". Inside the function TS treats `T` as at least `X`; outside, `T` stays as specific as the argument (so you get back `string`, not `{length:number}`).

**Pitfalls.** Returning a *new object* typed as `T` fails: `return { length: 0 }` gives `❌ Error: Type '{ length: number; }' is not assignable to type 'T'.`, because `T` could be a bigger subtype (a `string`, an array...). The return value must actually come from the `T` you were given.

**Mentor tip.** Constrain as loosely as the body allows. `T extends { length: number }` accepts strings, arrays and custom objects; `T extends string[]` would needlessly reject the rest.

## 3.3 `keyof`

**Purpose.** Get the union of an object type's keys, so key arguments are checked and autocompleted.

**Example.**

```ts
interface User { id: number; name: string; email: string }

type UserKey = keyof User;                    // type: "id" | "name" | "email"

function pluck<T, K extends keyof T>(items: T[], key: K): T[K][] {
  return items.map(i => i[key]);
}
const names = pluck([{ id: 1, name: "A" }], "name");   // type: string[]

type Dict = keyof { [k: string]: number };    // type: string | number (numeric keys are allowed too)
type Arr = keyof string[];                    // type: number | "length" | "push" | ...
```

**How it works.** `keyof T` is computed from the *type*, not from any runtime object: it lists the property names the checker knows about, as a union of string (and number/symbol) literal types. Combined with a generic `K extends keyof T`, it lets one parameter constrain another (`pluck(items, key)`).

**Pitfalls.** `keyof` on a type with a string index signature gives `string | number`, because JS converts numeric keys to strings (`obj[1]` is `obj["1"]`). `Object.keys(obj)` returns `string[]`, **not** `(keyof T)[]`, on purpose: thanks to structural typing, the object may have extra runtime keys. Cast knowingly: `(Object.keys(o) as (keyof typeof o)[])`.

**Mentor tip.** When you see a function taking `key: string` and indexing an object with it, replace it with `<K extends keyof T>(obj: T, key: K): T[K]`. You get autocomplete on keys and the exact return type for free.

## 3.4 `typeof` type queries

**Purpose.** Derive a type *from an existing runtime value* so there's one source of truth.

**Example.**

```ts
const config = {
  apiUrl: "https://api.example.com",
  retries: 3,
  features: ["a", "b"],
};
type Config = typeof config;
// type: { apiUrl: string; retries: number; features: string[] }

function createClient() { return { get: (u: string) => fetch(u) }; }
type Client = ReturnType<typeof createClient>;

const COLORS = { red: "#f00", green: "#0f0" } as const;
type ColorName = keyof typeof COLORS;          // type: "red" | "green"
```

**How it works.** In a *type position* (after `:`, in `type X = ...`, inside `<...>`), `typeof value` asks the checker "what type did you infer for this value?". It's the bridge from the value world to the type world (§5.9).

**Pitfalls.** Don't confuse the **JS** `typeof x === "string"` (a runtime expression, used in narrowing) with the **type-level** `typeof x` (only valid in type positions). `typeof` in a type only accepts identifiers/property paths, not arbitrary expressions (`typeof foo()` isn't allowed; use `ReturnType<typeof foo>`). The result is only as precise as the inference: `config.apiUrl` is `string`, not the literal URL, unless you add `as const`.

**Mentor tip.** For config objects and constant tables, write the value first and derive the type with `typeof`. You maintain one thing instead of a value *and* a matching interface.

## 3.5 Indexed access types

**Purpose.** Pull out the type of a property (or element) with `T[K]`, so you don't repeat it.

**Example.**

```ts
interface Order {
  id: string;
  customer: { name: string; address: { city: string } };
  items: { sku: string; qty: number }[];
}

type City = Order["customer"]["address"]["city"];  // type: string
type Item = Order["items"][number];                // type: { sku: string; qty: number }
type Sku = Order["items"][number]["sku"];          // type: string
type IdOrCustomer = Order["id" | "customer"];      // type: string | { name: string; address: { city: string } }

const SIZES = ["S", "M", "L"] as const;
type Size = (typeof SIZES)[number];                // type: "S" | "M" | "L"
```

**How it works.** It's property access, one level up. `[number]` means "any element of this array/tuple", `["a" | "b"]` distributes over a union of keys. Use it to avoid exporting trivial helper types.

**Pitfalls.** You must use bracket syntax with a *type*: `Order.customer` is an error in type position, and `Order[key]` with a runtime variable `key` doesn't work (write `Order[typeof key]`). Indexing with a key that doesn't exist is an error (`Property 'nope' does not exist on type 'Order'`), which is good.

**Mentor tip.** If a library exports a big props type but not the nested piece you need, reach for indexed access: `type Column = TableProps["columns"][number]`.

## 3.6 `as const` (const assertions)

**Purpose.** Tell TS to infer the **narrowest, readonly** type for a literal, instead of widening.

**Example.**

```ts
// before
const a = { kind: "circle", r: 2 };       // type: { kind: string; r: number } (kind widened!)
const tup = [1, "x"];                     // type: (string | number)[]

// after
const b = { kind: "circle", r: 2 } as const;   // type: { readonly kind: "circle"; readonly r: 2 }
const t = [1, "x"] as const;                    // type: readonly [1, "x"]

const ROUTES = ["home", "about", "contact"] as const;
type Route = (typeof ROUTES)[number];           // type: "home" | "about" | "contact"

function area(s: { kind: "circle"; r: number } | { kind: "sq"; w: number }) {}
area(a);   // ❌ Error: Argument of type '{ kind: string; r: number; }' is not assignable to parameter of type ...
//         ... Types of property 'kind' are incompatible. Type 'string' is not assignable to type '"circle"'.
area(b);   // ✅ (after as const) -- if shape matches
```

**How it works.** `as const` marks every property `readonly`, every literal stays literal, every array becomes a readonly tuple, recursively.

**Pitfalls.** The result is **readonly**; passing it where a mutable `string[]` is required errors (`The type 'readonly [...]' is 'readonly' and cannot be assigned to the mutable type`). Accept `readonly string[]` in function parameters where you don't mutate. `as const` only works on literals, not on variables or function calls. It is compile-time only: the object can still be mutated at runtime (use `Object.freeze` if that matters).

**Mentor tip.** `as const` + `(typeof X)[number]` is the idiomatic replacement for enums: one array gives you both a runtime list (for dropdowns, validation) and a union type.

## 3.7 `satisfies` operator

**Purpose.** *Check* a value against a type **without changing its inferred type**. Before `satisfies` you had to choose between a safe annotation (which widens) and no check at all.

**Example.**

```ts
type Colors = Record<string, string | [number, number, number]>;

// annotation: checked, but the specific info is lost
const c1: Colors = { red: [255, 0, 0], green: "#0f0" };
c1.red.map(x => x);
// ❌ Error: Property 'map' does not exist on type 'string | [number, number, number]'.

// satisfies: checked AND keeps specific types
const c2 = {
  red: [255, 0, 0],
  green: "#0f0",
} satisfies Colors;
c2.red.map(x => x * 2);       // ✅ red is [number, number, number]
c2.green.toUpperCase();       // ✅ green is string

const c3 = { red: [255, 0], green: "#0f0" } satisfies Colors;
// ❌ Error: Type '[number, number]' is not assignable to type 'string | [number, number, number]'.
const c4 = { rd: "#f00" } satisfies Record<"red" | "green", string>;
// ❌ Error: Object literal may only specify known properties, and 'rd' does not exist in type 'Record<"green" | "red", string>'.
```

Combine with `as const` for config tables: `{ ... } as const satisfies Config`.

**How it works.** Annotation says "this variable *is* type T". `satisfies` says "this expression must be *assignable* to T, but remember what it really is". It also provides contextual typing (so callbacks inside get parameter types).

**Pitfalls.**

- `satisfies` doesn't change the variable's type, so a value checked against `Record<string, X>` still has *only the keys you wrote*. That's usually what you want, but you can't add new keys later.
- Don't use it to replace annotations on function parameters or return types; it's for **values** (mostly object and array literals).
- It is not a cast: `x satisfies T` fails if `x` isn't assignable, whereas `x as T` would let you lie.

**Mentor tip.** Use `satisfies` for config objects, route tables, lookup maps, theme definitions.

## 3.8 Function overloads

**Purpose.** One function, several call shapes, each with its own return type.

**Example.**

```ts
// overload signatures (visible)
function toDate(ts: number): Date;
function toDate(y: number, m: number, d: number): Date;
// implementation signature (NOT visible to callers)
function toDate(a: number, m?: number, d?: number): Date {
  return m === undefined || d === undefined ? new Date(a) : new Date(a, m, d);
}

toDate(0);            // ✅
toDate(2024, 1, 5);   // ✅
toDate(2024, 1);      // ❌ Error: No overload expects 2 arguments, but overloads do exist that expect either 1 or 3 arguments.

// return type depends on argument
function parse(x: string): number;
function parse(x: string[]): number[];
function parse(x: string | string[]): number | number[] {
  return Array.isArray(x) ? x.map(Number) : Number(x);
}
```

**How it works.** The overload signatures are the *public* API; the implementation signature is hidden from callers and must be compatible with all overloads. At a call site the checker tries each overload in order and uses the first whose parameters accept the arguments; its return type becomes the call's type. Overloads are erased: at runtime there's one function.

**Pitfalls.** TS picks the **first** matching overload top-to-bottom: order from most specific to least. The implementation body is only checked against its own (wide) signature, not against each overload, so mistakes slip through. Often a **union parameter** or a **generic with conditional return** is simpler. Don't write overloads when a single optional parameter does the job. Callers can't pass a value of the union type (`string | string[]`) to `parse` above unless you also add an overload for the union.

**Mentor tip.** Read overloads in `lib.dom.d.ts` (e.g. `createElement`, `addEventListener`) to see the pattern used well. In your own code, reach for overloads only when the return type genuinely depends on *which shape* of arguments was passed.

## 3.9 Classes in TypeScript

**Purpose.** Add compile-time visibility rules and sugar to JS classes.

**Example.**

```ts
class Account {
  // parameter properties: declares AND assigns the field in one go
  constructor(
    public readonly id: string,
    private balance: number = 0,
    protected owner?: string,
  ) {}

  deposit(n: number): void { this.balance += n; }
  get total(): number { return this.balance; }
}

const a = new Account("x1");
a.balance;      // ❌ Error: Property 'balance' is private and only accessible within class 'Account'.
a.id = "y";     // ❌ Error: Cannot assign to 'id' because it is a read-only property.

class Savings extends Account {
  override deposit(n: number): void {       // `override`: error if parent has no such method
    super.deposit(n * 1.01);
  }
}
```

| Modifier | Visible in | Runtime enforced? |
|---|---|---|
| `public` (default) | everywhere | n/a |
| `protected` | class + subclasses | ❌ compile-time only |
| `private` | class only | ❌ compile-time only |
| `#field` (JS private) | class only | ✅ **truly private at runtime** |
| `readonly` | no reassignment (except in constructor) | ❌ |

**How it works.** TypeScript classes *are* JavaScript classes; TS adds type annotations on fields, visibility modifiers and a few conveniences. All of `public`/`private`/`protected`/`readonly`/`override`/`abstract` are erased. Only parameter properties generate code (the `this.id = id` assignments).

**Pitfalls.** TS `private` is **not** secure at runtime; use `#priv` for real privacy. Parameter properties are **not erasable syntax** (they generate code), so they don't work with Node's type stripping / `erasableSyntaxOnly` (§5.11). `strictPropertyInitialization` (in `strict`) requires fields to be assigned in the constructor, or declared `field!: T` (definite assignment) or `field?: T`. Beware `useDefineForClassFields` (default `true` when target ≥ ES2022) which changes how field initialisers are emitted.

**Mentor tip.** Prefer `#field` over `private` for new code that must truly hide state, and declare fields explicitly instead of using parameter properties if your project runs on Node type stripping or enables `erasableSyntaxOnly`.

## 3.10 `abstract` classes and `implements`

**Purpose.** `implements` makes the compiler check that a class matches a contract; `abstract` defines a base class that can't be created directly and forces subclasses to fill in specific members.

**Example.**

```ts
// `implements` checks a class conforms to a shape (type-only check, no inheritance)
interface Serializable { serialize(): string }

class Point implements Serializable {
  constructor(public x: number, public y: number) {}
  serialize() { return `${this.x},${this.y}`; }
}

class Bad implements Serializable {}
// ❌ Error: Class 'Bad' incorrectly implements interface 'Serializable'.
//    Property 'serialize' is missing in type 'Bad' but required in type 'Serializable'.

// abstract class: can't be instantiated; may hold shared code + abstract members
abstract class Shape {
  abstract area(): number;                     // subclasses must implement
  describe() { return `area=${this.area()}`; } // shared behaviour
}
class Sq extends Shape { constructor(private w: number) { super(); } area() { return this.w ** 2; } }
new Shape();   // ❌ Error: Cannot create an instance of an abstract class.
```

**How it works.** `implements` is a type-only check: it adds no members and inherits nothing, and the class would compile identically without it (thanks to structural typing, a matching class is usable as `Serializable` anyway). `abstract` members exist only in the type system; the abstract class itself is a normal JS class at runtime, and TS just refuses `new Shape()`.

**Pitfalls.** `implements` doesn't contextually type the members: in `class Point implements Serializable`, a method parameter you leave unannotated is still implicit `any`, not inferred from the interface. A class can `implements` several interfaces but `extends` only one class.

**Mentor tip.** `implements` does **not** infer member types for you (it only checks). In modern frontend code, plain functions and objects are far more common than class hierarchies; know classes for services, error subclasses, and libraries.

## 3.11 Intersection types

**Purpose.** Combine multiple types into one that has *all* members (logical AND).

**Example.**

```ts
type WithId = { id: string };
type WithTimestamps = { createdAt: Date; updatedAt: Date };
type Entity = WithId & WithTimestamps;
// type: { id: string; createdAt: Date; updatedAt: Date } (shown as WithId & WithTimestamps)

interface User { id: number; name: string }
type Admin = User & { permissions: string[] };

// Useful for "mixins" and React props
import type { ComponentProps } from "react";
type ButtonProps = ComponentProps<"button"> & { variant: "primary" | "ghost" };
```

**How it works.** A value of type `A & B` must satisfy **both** `A` and `B`. For object types that means it has all properties of both. Think in sets: a union is "in A or in B" (more values), an intersection is "in A and in B" (fewer values, more known properties).

**Pitfalls.** Conflicting property types intersect to `never`: `{ a: string } & { a: number }` has `a: never`, making the whole object effectively unusable. Intersecting primitives like `string & number` is `never`. Intersections of unions distribute: `(A | B) & C` = `(A & C) | (B & C)`. Prefer `interface extends` over `&` for plain object extension; the compiler reports conflicts earlier and caches better.

**Mentor tip.** `&` shines for *composing* props: "all native `<button>` props plus my `variant`". When you're overriding an existing prop with a different type, use `Omit<Base, "prop"> & { prop: NewType }` instead, otherwise the conflicting types intersect.

## 3.12 Optional chaining and nullish coalescing with types

**Purpose.** Safe access of possibly-absent values. `?.` and `??` are plain JavaScript (ES2020); TypeScript understands them in its types and narrowing.

**Example.**

```ts
interface Profile { address?: { city?: string }; refresh?(): void }

declare const p: Profile | undefined;
declare const arr: string[] | undefined;

const city = p?.address?.city;            // type: string | undefined
const display = p?.address?.city ?? "N/A"; // type: string  (?? only replaces null/undefined, unlike ||)

const len = p?.address?.city?.length;     // type: number | undefined
p?.refresh?.();                           // call only if the method exists
const first = arr?.[0];                   // safe index access

// narrowing: after `p?.address` is truthy, p is non-undefined
if (p?.address) {
  p.address.city;                         // ✅ p narrowed to Profile
}

const count = 0;
count || 10;   // 10   (0 is falsy!)  <- bug-prone
count ?? 10;   // 0
```

**How it works.** `a?.b` compiles to "if `a` is `null` or `undefined`, the whole expression is `undefined`; otherwise `a.b`". The checker models this by removing `null | undefined` from `a` inside the chain and adding `undefined` to the result. `a ?? b` has type `NonNullable<typeof a> | typeof b`.

**Pitfalls.** A `?.` chain **short-circuits to `undefined`**, so the overall type includes `undefined`. Overusing `?.` on things that are never null hides bugs and makes types confusing. The `strictNullChecks` flag (part of `strict`) decides if it's meaningful at all. Since TS 5.6 the compiler flags `??` whose left side can never be nullish: `❌ Error: Right operand of ?? is unreachable because the left operand is never nullish.`

**Mentor tip.** Use `?.` where absence is a *legitimate* state (an optional profile field), and validate or throw where absence is a *bug*. A wall of `?.` usually means the data model should be a discriminated union.

## 3.13 Index signatures and `Record`

**Purpose.** Objects used as dictionaries where keys aren't known up front.

**Example.**

```ts
interface StringMap { [key: string]: number }
const m: StringMap = { a: 1, b: 2 };
m.zzz;                     // type: number  (even though it may be absent! see noUncheckedIndexedAccess)
m["x"] = "str";            // ❌ Error: Type 'string' is not assignable to type 'number'.

type Dict<T> = Record<string, T>;    // equivalent, nicer

// keys constrained by a pattern
type DataAttrs = { [key: `data-${string}`]: string };
const attrs: DataAttrs = { "data-id": "1" };

// Map is often better than object for dynamic keys
const lookup = new Map<string, number>();
lookup.get("a");           // type: number | undefined  (honest!)
```

**How it works.** `{ [key: string]: V }` tells the checker "any string key is allowed and reading it gives `V`". `Record<K, V>` is a mapped type: with `K = string` it's the same index signature, but with a literal union (`Record<"a" | "b", V>`) it means *exactly* those required keys.

**Pitfalls.** An index signature says *every* property has that type: explicit properties must be compatible (`{ [k: string]: number; name: string }` errors). Reading a missing key gives a **lie** (`number` instead of `number | undefined`) unless `noUncheckedIndexedAccess` is on. Keys like `"__proto__"` and `"constructor"` can misbehave on plain objects; prefer `Map` for user-supplied keys.

**Mentor tip.** Use `Record<"a" | "b", V>` for a *known* set of keys (the compiler then catches missing ones), `Record<string, V>` plus `noUncheckedIndexedAccess` for JSON-like dictionaries, and `Map` for anything built at runtime from user input.

## 3.14 Declaration files in practice

**Purpose.** Type JS code you don't own, or ship types with your library.

**Example.**

```ts
// global.d.ts: ambient declarations (no import/export at top level → global script)
declare const __APP_VERSION__: string;             // injected by the bundler
declare function legacyAnalytics(event: string): void;

// asset modules for bundlers
declare module "*.svg" {
  const url: string;
  export default url;
}
declare module "*.module.css" {
  const classes: Record<string, string>;
  export default classes;
}

// plain side-effect imports such as `import "./global.css"` need a declaration too,
// because noUncheckedSideEffectImports is on by default since TS 6.0:
declare module "*.css";

// vite client types (reference by package, not triple slash)
// tsconfig: "types": ["vite/client"]   (vite/client already declares CSS/SVG/asset modules)
```

**How it works.** `declare` means "this exists at runtime; trust me about its type". An ambient file (`.d.ts` without top-level `import`/`export`) adds names to the global scope; `declare module "x"` describes what importing `"x"` gives you. Wildcard module names (`"*.svg"`) match any import path ending that way. Nothing in a `.d.ts` is checked against the real runtime code.

**Shipping types from your lib** (`package.json`):

```json
{
  "name": "my-lib",
  "type": "module",
  "exports": {
    ".": { "types": "./dist/index.d.ts", "import": "./dist/index.js" }
  },
  "types": "./dist/index.d.ts"
}
```

(Put `"types"` **first** in `exports` conditions; resolution reads in order.) Set `"declaration": true` to generate `.d.ts`.

**Pitfalls.** A `.d.ts` with a top-level `import`/`export` is a *module*, not a global; global augmentations then need `declare global { ... }` (§4.10). `skipLibCheck: true` skips checking `.d.ts` files (faster, hides conflicts between libs); standard in apps. A declaration that's wrong (say, a function declared to return `string` that really returns `undefined`) is a lie the compiler can't detect.

**Mentor tip.** Keep hand-written declarations in one folder (`src/types/`) and keep them small. Every line there is unchecked trust; review it like you'd review a cast.

## 3.15 Typing third-party libraries

**Purpose.** Get types for a JavaScript package that doesn't come with them, without letting `any` spread through your code.

**Example.** Decision tree when `import x from "some-lib"` complains *"Could not find a declaration file for module"*:

1. Check if the package ships types (`"types"` in its package.json). If yes, check `moduleResolution`/`exports` settings.
2. Try `npm i -D @types/some-lib` (DefinitelyTyped).
3. Write a minimal shim to unblock yourself:

```ts
// src/types/some-lib.d.ts
declare module "some-lib";                 // everything is `any` (quick and dirty)
```

4. Better: type only what you use:

```ts
declare module "some-lib" {
  export function parse(input: string): { ok: boolean; value?: string };
}
```

5. Contribute types to DefinitelyTyped, or wrap the lib in your own typed module so the rest of your code never touches the untyped surface.

**How it works.** When resolving `import "some-lib"`, the compiler looks for types in this order: the package's own `types`/`exports` entries, then `node_modules/@types/some-lib`, then any `declare module "some-lib"` in your included files. The first one found wins.

**Pitfalls.** A `@types` package's major version should match the library's major version; mismatches give confusing errors. The shorthand `declare module "some-lib";` makes *every* import `any`, silently.

**Mentor tip.** Wrap untyped libs in a **thin typed adapter** in one file. The `any` stays contained.

## 3.16 Module systems: ESM vs CommonJS in TS

**Purpose.** Tell the compiler how your imports will be resolved and run, so its "Cannot find module" checks match reality. Your `package.json` `"type"` and tsconfig `module` must agree with how your code actually runs.

**Example.**

| Situation | `module` | `moduleResolution` |
|---|---|---|
| App bundled by Vite/webpack/esbuild/Next | `ESNext` (or `Preserve`) | `bundler` |
| Node app/library, native ESM/CJS | `NodeNext` (or a pinned `node20`) | `NodeNext` |
| Legacy CommonJS output | `CommonJS` | `bundler` or `NodeNext` (`node10`, formerly `node`, was deprecated in 6.0 and removed in 7.0) |

```ts
// NodeNext + ESM: relative imports need extensions
import { helper } from "./helper.js";     // refers to helper.ts at build time

// CJS interop
import fs from "node:fs";                  // default import of a CJS module (interop is always on in TS 6+)
import * as fs2 from "node:fs";            // namespace import also works
```

**How it works.** `moduleResolution` decides *how a path is found* (`bundler` mimics Vite/webpack: `exports` maps, no extensions needed; `nodenext` mimics Node exactly, including the ESM/CJS split based on `package.json` `"type"` and `.mts`/`.cts`). `module` decides *what syntax is emitted or assumed* for imports and exports.

**Pitfalls.** Mixing `module: "ESNext"` with Node's runtime resolution, or `NodeNext` with a bundler, produces confusing "Cannot find module" errors that only appear at runtime. Choose the pair from the table. `module` and `moduleResolution` values from old tutorials (`node`, `classic`, `amd`, `umd`, `system`) no longer work in TS 7.

**Mentor tip.** If a bundler or framework builds your code, use `bundler`. If Node runs your emitted files directly, use `nodenext`. That one decision prevents most module headaches.

## 3.17 `tsconfig.json` essentials

**Purpose.** `tsconfig.json` is where you decide *how strict* the checker is and *what environment* your code runs in. Know these options by heart.

**Example.**

```json
{
  "compilerOptions": {
    // --- Language / environment ---
    "target": "ES2023",           // JS version to emit (syntax downleveling)
    "lib": ["ES2023", "DOM"],     // which built-in type declarations exist (DOM now includes DOM.Iterable)
    "types": ["vite/client"],     // global type packages; defaults to [] since TS 6.0
    "module": "ESNext",           // module format of emitted code
    "moduleResolution": "bundler",// how import paths are found (see §3.16)
    "jsx": "react-jsx",           // automatic JSX runtime (no `import React`)

    // --- Strictness ---
    "strict": true,               // umbrella flag, see table below
    "noUncheckedIndexedAccess": true,
    "exactOptionalPropertyTypes": true,
    "noImplicitOverride": true,
    "noFallthroughCasesInSwitch": true,
    "noImplicitReturns": true,

    // --- Build tool cooperation ---
    "isolatedModules": true,
    "verbatimModuleSyntax": true,
    "skipLibCheck": true,
    "resolveJsonModule": true,
    "noEmit": true,

    // --- Path aliases (relative to this file; baseUrl was removed in TS 7.0) ---
    "paths": { "@/*": ["./src/*"] }
  },
  "include": ["src"],
  "exclude": ["node_modules", "dist"]
}
```

**How it works.** `compilerOptions` configure the checker and emitter; `include`/`exclude`/`files` decide which files form the program; `extends` inherits from another config. Your editor reads the same file, so editor errors and `tsc` errors match. Since TS 6.0, `strict` defaults to `true`, `module` to `esnext`, `target` to the latest stable ES version, and `types` to `[]`.

### What `strict` turns on (each flag individually toggleable)

| Flag | Meaning |
|---|---|
| `noImplicitAny` | Params/vars may not silently be `any` |
| `strictNullChecks` | `null`/`undefined` are separate types |
| `strictFunctionTypes` | Function **parameters** compared contravariantly (for function-typed props, not methods) |
| `strictBindCallApply` | `bind/call/apply` are type-checked |
| `strictPropertyInitialization` | Class fields must be initialised |
| `noImplicitThis` | `this` must have known type |
| `alwaysStrict` | Treat every file as JS strict mode (can no longer be set to `false` in TS 7) |
| `useUnknownInCatchVariables` | `catch (e)` is `unknown` |
| `strictBuiltinIteratorReturn` | Built-in iterators' return value (`.next().value` when `done`) is `undefined`, not `any` |

> New strictness is sometimes added to `strict` in later minors, which is why upgrades can create new errors.

### Important flags *outside* `strict`

| Flag | What it does | Why you want it |
|---|---|---|
| `noUncheckedIndexedAccess` | `arr[i]` and `obj[key]` (index signatures) get `\| undefined` | Honest array/dict reads. Annoying at first, catches real bugs |
| `exactOptionalPropertyTypes` | `{ a?: string }` forbids `a: undefined` explicitly | Distinguishes "missing" from "present but undefined". Can break libs' types |
| `verbatimModuleSyntax` | Imports/exports without `type` are **kept**; ones with `type` are dropped. Supersedes `importsNotUsedAsValues` and `preserveValueImports` | Predictable output for transpile-only tools |
| `isolatedModules` | Errors on constructs unsafe for single-file transpilers (e.g. re-exporting a type without `export type`, `const enum` use) | Required by esbuild/SWC/Babel workflows |
| `noImplicitOverride` | Must write `override` when overriding a base method | Catches methods that silently stop overriding after a rename |
| `noEmit` | Only check, don't output | When a bundler produces the JS |
| `skipLibCheck` | Skip `.d.ts` checking | Speed; hides lib conflicts |
| `esModuleInterop` | CJS default-import interop (§5.10) | Always on since TS 6.0; setting it to `false` is an error |
| `resolveJsonModule` | `import data from "./x.json"` typed | Typed config/fixtures |
| `allowJs` / `checkJs` | Include/type-check JS files (JSDoc types) | Gradual migration |
| `paths` | Alias mapping for the *type checker only* | The bundler needs matching aliases; TS doesn't rewrite imports |
| `erasableSyntaxOnly` | Errors on enums, namespaces with code, parameter properties, `import =` | Node type-stripping compatibility |
| `noUncheckedSideEffectImports` | Errors when `import "./x"` can't be resolved | On by default since TS 6.0; catches typos in side-effect imports |
| `allowImportingTsExtensions` | Allows `import "./util.ts"` (requires `noEmit` or `emitDeclarationOnly`) | Node type stripping, Deno, Bun |
| `rewriteRelativeImportExtensions` | Rewrites `./util.ts` to `./util.js` in emitted JS | Code that runs as `.ts` in dev and as compiled `.js` in production |

```ts
// noUncheckedIndexedAccess in action
const xs = [1, 2, 3];
const x = xs[5];             // type: number | undefined (with flag); number (without)
x.toFixed();                 // ❌ Error: 'x' is possibly 'undefined'.

// exactOptionalPropertyTypes in action
interface Opts { timeout?: number }
const o: Opts = { timeout: undefined };
// ❌ Error (with the flag): Type '{ timeout: undefined; }' is not assignable to type 'Opts' with
//    'exactOptionalPropertyTypes: true'. Consider adding 'undefined' to the types of the target's properties.
```

**Pitfalls.**

- Copying a tsconfig from a 2022 blog post: `baseUrl`, `moduleResolution: "node"`, `target: "ES5"`, `downlevelIteration`, `outFile` and `esModuleInterop: false` all fail in TS 7 (`❌ Error: Option 'baseUrl' has been removed. Please remove it from your configuration.`).
- Forgetting `types`: with the new `[]` default, `process` or `describe` (from test runners) become "Cannot find name" errors until you add `"types": ["node"]` or `["vitest/globals"]`.
- `paths` only affects type checking; if the bundler isn't configured with the same aliases, the build fails at runtime.

**Mentor tip.**

- New project: `strict: true` + `noUncheckedIndexedAccess` + `verbatimModuleSyntax` + `isolatedModules` from day one. Retrofitting later costs 10x.
- Migrating a JS codebase: start with `allowJs`+`checkJs`, then convert file by file; enable strict flags one at a time.
- Use `extends` to share configs: `"extends": "@tsconfig/strictest/tsconfig.json"` (community base configs) or split `tsconfig.app.json` / `tsconfig.node.json` (Vite template pattern) with project references (`"references"`).
- `tsc --showConfig` prints the effective config; `tsc --traceResolution` debugs "cannot find module".

---

# 4. Tier 3: Advanced (expert territory)

This is where TypeScript becomes a *programming language for types*. You won't write this daily in app code, but library authors, design-system builders and anyone reading `node_modules/*.d.ts` need it. Take it slowly; type every example into the playground (typescriptlang.org/play) and hover.

## 4.1 Conditional types

**Purpose.** An `if/else` for types: choose a type based on another type.

**Example.**

```ts
type IsString<T> = T extends string ? true : false;
type A = IsString<"hi">;   // type: true
type B = IsString<42>;     // type: false

// real use: unwrap array element, else keep as is
type ElementOf<T> = T extends (infer U)[] ? U : T;
type E1 = ElementOf<number[]>;  // type: number
type E2 = ElementOf<string>;    // type: string

// function whose return type depends on input type
declare function wrap<T>(x: T): T extends string ? { text: T } : { value: T };
const w1 = wrap("a");   // type: { text: string }  (T is inferred as string here)
const w2 = wrap(1);     // type: { value: number }
```

**How it works.** `T extends U ? X : Y` asks "is `T` assignable to `U`?". It is resolved when `T` is known. Built-ins like `Exclude`, `Extract`, `NonNullable`, `ReturnType` are all conditional types:

```ts
type MyExclude<T, U> = T extends U ? never : T;
type R = MyExclude<"a" | "b" | "c", "a">;   // type: "b" | "c"
```

**Pitfalls.** Inside a generic function body, the compiler can't resolve an unresolved conditional type, so returning a value of it needs an `as` (a limitation; overloads are the safer alternative). Deeply nested conditionals are hard to read; extract named helpers.

**Mentor tip.** Read a conditional type aloud as a ternary: "if `T` is a string, then `{ text: T }`, otherwise `{ value: T }`". If you can't say it in one sentence, split it into smaller named types.

## 4.2 `infer`

**Purpose.** *Capture* a piece of a type while pattern matching inside a conditional type.

**Example.**

```ts
type MyReturnType<F> = F extends (...args: any[]) => infer R ? R : never;
type Ret = MyReturnType<() => Promise<string>>;      // type: Promise<string>

type FirstArg<F> = F extends (first: infer A, ...rest: any[]) => any ? A : never;
type FA = FirstArg<(id: number, flag: boolean) => void>;   // type: number

type PromiseValue<T> = T extends Promise<infer V> ? PromiseValue<V> : T;  // recursive unwrap

type Head<T extends unknown[]> = T extends [infer H, ...unknown[]] ? H : never;
type Tail<T extends unknown[]> = T extends [unknown, ...infer R] ? R : never;
type H = Head<[1, 2, 3]>;   // type: 1
type T = Tail<[1, 2, 3]>;   // type: [2, 3]

// extends on infer: constrain the captured piece
type FirstString<T> = T extends [infer S extends string, ...unknown[]] ? S : never;
type FS = FirstString<["a", 1]>;   // type: "a"
type FN = FirstString<[1, "a"]>;   // type: never
```

**How it works.** `infer U` declares a new type variable that the compiler solves by unifying the pattern with the actual type. Use it only on the `extends` side of a conditional type.

**Pitfalls.** `infer` is only allowed in the `extends` clause of a conditional type. If the pattern doesn't match, you get the false branch, so pick it deliberately (`never` vs the original `T`). When a function type has overloads, `infer` matches only the **last** overload, which is why `ReturnType` of an overloaded function can surprise you.

**Mentor tip.** Think "regular-expression capture groups, but for types".

## 4.3 Distributive conditional types

**Purpose.** When the checked type is a **naked type parameter** and you pass a **union**, the conditional is applied to **each member separately**, and the results are unioned.

**Example.**

```ts
type ToArray<T> = T extends unknown ? T[] : never;
type D = ToArray<string | number>;      // type: string[] | number[]    (distributed)

// opt out by wrapping both sides in a tuple
type ToArrayND<T> = [T] extends [unknown] ? T[] : never;
type ND = ToArrayND<string | number>;   // (string | number)[]

// `never` is the empty union: a distributive conditional over never yields never
type Test = ToArray<never>;             // type: never
type Test2 = ToArrayND<never>;          // type: never[]
```

**How it works.** It is the reason `Exclude<"a"|"b", "a">` works: it maps over each member. The "naked parameter" rule: distribution happens only when the checked type is exactly a type parameter (`T extends ...`), not `T[]` or `[T]`.

**Pitfalls.** Surprise results with `never` and with `boolean` (which is `true | false`, so it distributes into two branches). Wrap in `[T]` to disable. TS 7.1 also made checking *inside* the branches of a distributive conditional stricter, so some old library types that relied on loose constraints now report errors after upgrading.

**Mentor tip.** When a conditional type gives a weird union, ask "is `T` naked here?". Nine times out of ten, distribution is the explanation.

## 4.4 Mapped types, key remapping and modifiers

**Purpose.** Build a new object type by iterating over keys of another.

**Example.**

```ts
type MyPartial<T> = { [K in keyof T]?: T[K] };
type MyReadonly<T> = { readonly [K in keyof T]: T[K] };
type Stringify<T> = { [K in keyof T]: string };

// modifiers: add with +, remove with -
type Mutable<T> = { -readonly [K in keyof T]: T[K] };
type Concrete<T> = { [K in keyof T]-?: T[K] };       // like Required

// key remapping with `as`
type Getters<T> = {
  [K in keyof T as `get${Capitalize<string & K>}`]: () => T[K];
};
type G = Getters<{ name: string; age: number }>;
// { getName: () => string; getAge: () => number }

// filter keys by returning never
type OnlyStrings<T> = { [K in keyof T as T[K] extends string ? K : never]: T[K] };
type OS = OnlyStrings<{ a: string; b: number; c: string }>;   // type: { a: string; c: string }

// remap a discriminated union into a record
type Event = { type: "click"; x: number } | { type: "key"; code: string };
type Handlers = { [E in Event as E["type"]]: (e: E) => void };
// { click: (e: {type:"click";x:number}) => void; key: (e: ...) => void }

// mapping over a union of literals
type Flags = { [K in "a" | "b" | "c"]: boolean };
```

**How it works.** `[K in Keys]` loops; the right side computes the property type. A mapped type over `keyof T` is **homomorphic**: it preserves optional/readonly modifiers of the source and distributes over unions and arrays/tuples (`Partial<string[]>` stays an array).

**Pitfalls.** `string & K` is needed in templates because `keyof` may include `number | symbol`. Mapped types over huge unions slow the checker.

**Mentor tip.** Most utility types you'll ever write are "map over `keyof T`, maybe remap the key with `as`, maybe filter with `never`". Practise by re-implementing `Partial`, `Readonly`, `Pick` and `Record` from memory.

## 4.5 Template literal types

**Purpose.** Type-level string manipulation: precise strings like routes, event names, CSS units.

**Example.**

```ts
type Greeting = `Hello, ${string}`;
const g: Greeting = "Hello, world";
const bad: Greeting = "Hi";   // ❌ Error: Type '"Hi"' is not assignable to type '`Hello, ${string}`'.

type Size = "sm" | "md" | "lg";
type Color = "red" | "blue";
type ClassName = `${Size}-${Color}`;     // type: 6 combinations: "sm-red" | "sm-blue" | "md-red" ...

type EventName<T extends string> = `on${Capitalize<T>}`;
type Click = EventName<"click">;         // type: "onClick"

// parsing with infer
type Params<S extends string> =
  S extends `${string}:${infer P}/${infer Rest}` ? P | Params<`/${Rest}`>
  : S extends `${string}:${infer P}` ? P
  : never;
type RouteParams = Params<"/users/:id/posts/:postId">;   // type: "id" | "postId"

type CSSLength = `${number}${"px" | "rem" | "%"}`;
const w: CSSLength = "12px";             // ✅
```

**How it works.** Same syntax as JS template strings, but in type position; unions inside multiply out (cartesian product). Combined with `infer`, you can *parse* string types. Intrinsic helpers: `Uppercase`, `Lowercase`, `Capitalize`, `Uncapitalize`.

**Pitfalls.** The union can explode (3 × 4 × 5 = 60 members is fine; thousands slow everything). Around 100,000 members the compiler gives up: `❌ Error: Expression produces a union type that is too complex to represent.` Don't parse complex grammars in types. TS 7 infers Unicode **code points** in template literal types (an emoji is one character, not two UTF-16 halves), which changes the result of type-level string-length utilities.

**Mentor tip.** Template literal types are perfect for small, closed vocabularies (`on${Capitalize<Event>}`, `${Size}-${Color}`). For open-ended strings (emails, URLs), use `string` plus runtime validation or a brand (§4.14).

## 4.6 Recursive types

**Purpose.** Types that refer to themselves: trees, JSON, nested config.

**Example.**

```ts
type Json = string | number | boolean | null | Json[] | { [key: string]: Json };

interface TreeNode<T> { value: T; children: TreeNode<T>[] }

type DeepPartial<T> = T extends object ? { [K in keyof T]?: DeepPartial<T[K]> } : T;

type Flatten<T> = T extends readonly (infer U)[] ? Flatten<U> : T;
type F = Flatten<number[][][]>;   // type: number
```

**How it works.** Type aliases may refer to themselves inside object/array/tuple positions and in conditional types. The checker expands them lazily, only as deep as a particular use requires.

**Pitfalls.** Recursion depth is capped. A non-tail-recursive conditional type fails after roughly 50 levels; a *tail-recursive* one (the recursive call is the whole branch, as in `Build<N, [...A, 0]>`) gets about 1,000. The errors you'll meet: `❌ Error: Type instantiation is excessively deep and possibly infinite.` or "Instantiations of type 'X' appear infinitely circular." `DeepPartial` above also recurses into functions, `Date` and arrays; §4.16 shows a safer version.

**Mentor tip.** If you hit the depth error, restructure to tail-recursive form with an accumulator, or simplify the type; type-level programming is not worth fighting the checker for app code.

## 4.7 Variance and `in` / `out` annotations

**Purpose.** *Variance* describes how subtyping of a generic type relates to subtyping of its argument. Annotations document and speed up checking.

**Example.**

```ts
class Animal {}  class Dog extends Animal { bark() {} }

// Covariant (output position): Producer<Dog> is assignable to Producer<Animal>
type Producer<T> = () => T;
// Contravariant (input position): Consumer<Animal> assignable to Consumer<Dog>
type Consumer<T> = (x: T) => void;
// Invariant: both directions
type Box<T> = { get(): T; set(v: T): void };   // (methods are bivariant by default, see Tier 4)

// explicit variance annotations on type parameters
interface ReadOnlyBox<out T> { get(): T }          // covariant
interface Sink<in T> { put(x: T): void }           // contravariant
interface Cell<in out T> { get(): T; set(x: T): void } // invariant

const dogs: Producer<Dog> = () => new Dog();
const animals: Producer<Animal> = dogs;      // ✅ covariant
const feed: Consumer<Animal> = (a) => {};
const feedDog: Consumer<Dog> = feed;         // ✅ contravariant (under strictFunctionTypes)
const feedAnimal: Consumer<Animal> = feedDog; // ❌ Error: Type 'Consumer<Dog>' is not assignable to type 'Consumer<Animal>'.
```

**How it works.** Rule of thumb: **producing** a `T` (return type, readonly property) is covariant; **consuming** a `T` (parameter) is contravariant; both → invariant. `strictFunctionTypes` enforces contravariance for function-typed values (not method-shorthand, which stays bivariant for compatibility).

**Pitfalls.** `in`/`out` are *checked* against the structure: an `out T` used in an input position errors. Rarely needed in app code; useful in library types and recursive generics to speed up assignability checks.

**Mentor tip.** The one variance fact every app developer needs: arrays and method parameters are checked *loosely* (§5.6), function-typed properties *strictly*. When an assignment that "should" fail compiles, variance is usually why.

## 4.8 `const` type parameters 🆕 New

**Purpose.** Make a generic function infer **literal, readonly** types from its arguments, like an automatic `as const`, without callers writing it.

**Example.**

```ts
// before: inference widens
declare function routes<T extends readonly string[]>(r: T): T;
const r1 = routes(["home", "about"]);          // type: string[]  (widened)

// with a const type parameter
declare function routes2<const T extends readonly string[]>(r: T): T;
const r2 = routes2(["home", "about"]);         // type: readonly ["home", "about"]

function defineConfig<const T extends { mode: string; plugins: readonly string[] }>(c: T): T { return c; }
const cfg = defineConfig({ mode: "dev", plugins: ["a", "b"] });
// type: { readonly mode: "dev"; readonly plugins: readonly ["a", "b"] }
```

**How it works.** `const T` tells inference to treat the argument expression as if it had `as const`: literals stay literal, arrays become readonly tuples, object properties become readonly. It changes only *inference*; the function body and runtime are unaffected.

**Pitfalls.** The constraint must allow *readonly* (`readonly string[]`, not `string[]`), otherwise inference falls back to the widened type. Only affects arguments written *inline as literals*, not variables (a variable's type was already widened when it was declared).

**Mentor tip.** This is a tool for library and helper authors: `defineConfig`, route builders, typed event names. In app code, `as const` at the call site does the same job and is more explicit.

## 4.9 `NoInfer<T>` 🆕 New

**Purpose.** Prevent a particular argument from being used as an **inference site** for `T`, so another argument decides it.

**Example.**

```ts
// problem: both args contribute to T, so a bad default widens T
function pick<T extends string>(options: T[], fallback: T): T { return fallback; }
pick(["a", "b"], "c");           // type: "a" | "b" | "c" (T widened, so "c" is silently accepted!)

function pick2<T extends string>(options: T[], fallback: NoInfer<T>): T { return fallback; }
pick2(["a", "b"], "c");
// ❌ Error: Argument of type '"c"' is not assignable to parameter of type '"a" | "b"'.
pick2(["a", "b"], "a");          // ✅
```

**How it works.** `NoInfer<T>` is an intrinsic marker type; `T` still *means* `T` but inference ignores that position. Typical in state-machine/default-value/"initial must be one of options" APIs.

**Pitfalls.** If *every* use of `T` is wrapped in `NoInfer`, nothing is left to infer from and `T` falls back to its constraint (here `string`). Keep at least one plain `T` parameter.

**Mentor tip.** Before `NoInfer`, people used tricks like `T & {}`. Prefer the real thing on TS ≥ 5.4.

## 4.10 Declaration merging and module augmentation

**Purpose.** Add to existing types you don't own (globals, library interfaces) in a type-safe way.

**Example.**

```ts
// 1. interface merging: same-name interfaces combine
interface Settings { theme: string }
interface Settings { fontSize: number }
const s: Settings = { theme: "dark", fontSize: 14 };   // needs both

// 2. augmenting globals from a module file
export {};   // makes this file a module
declare global {
  interface Window { analytics: { track(e: string): void } }
  interface Array<T> { last(): T | undefined }          // (and you must implement it at runtime!)
}

// 3. module augmentation: extend a library's types
import "express";
declare module "express-serve-static-core" {
  interface Request { userId?: string }
}

// 4. extending a React/Vue theme or env typing
// vite-env.d.ts
interface ImportMetaEnv { readonly VITE_API_URL: string }
interface ImportMeta { readonly env: ImportMetaEnv }
```

**How it works.** Interfaces, namespaces, and enums can merge; type aliases can't. Module augmentation re-opens a module's declarations by name.

**Pitfalls.** Augmentations are **global side effects** of types: they apply project-wide wherever the file is included. Augmenting prototypes only types it: you still must add the runtime code (and polluting prototypes is discouraged). Module augmentation must name the module where the interface is *actually declared* (for Express that's `express-serve-static-core`, not `express`), and the file must be a module (have an `import` or `export`).

**Mentor tip.** Put each augmentation in a clearly named file (`src/types/express.d.ts`, `src/types/env.d.ts`) so teammates can find where `req.userId` "came from".

## 4.11 Inferred type predicates 🆕 New

**Purpose.** Stop writing boring `x is T` annotations: TS infers them for simple checks.

**Example.**

```ts
const items = ["a", null, "b"];       // type: (string | null)[]

// before: you needed an annotation to get string[]
const a = items.filter((x): x is string => x !== null);

// now: inferred predicate
const b = items.filter(x => x !== null);     // type: string[]
const c = items.filter(x => !!x);            // type: (string | null)[]  (not inferred: "" is also removed)
```

**How it works.** TS infers `x is T` when the function returns a boolean expression that is true *if and only if* `x` is `T` (in the narrowing sense) and has a single parameter, and no mutation. If the "only if" fails, no predicate is inferred.

**Pitfalls.** The truthiness example above shows the "if and only if" rule: `!!x` removes `""` and `0`, which are still strings/numbers, so it isn't a precise predicate. Write an explicit predicate when you need one. Inference also needs a function with no explicit return type and a single `return` of a boolean expression.

**Mentor tip.** Delete old `(x): x is string =>` annotations on simple `!== null` / `!== undefined` filters; the inferred version is identical and can't drift out of sync with the body.

## 4.12 Decorators 🆕 New (standard decorators) vs legacy `experimentalDecorators`

**Purpose.** Annotate and wrap classes and members with reusable behaviour (logging, DI, validation).

**Example.**

```ts
// Standard (TC39) decorators: no flag needed
function logged<This, Args extends unknown[], R>(
  target: (this: This, ...args: Args) => R,
  context: ClassMethodDecoratorContext<This, (this: This, ...args: Args) => R>,
) {
  const name = String(context.name);
  return function (this: This, ...args: Args): R {
    console.log(`call ${name}`, args);
    return target.call(this, ...args);
  };
}

class Service {
  @logged
  fetch(id: number) { return id; }
}
new Service().fetch(1);   // logs: call fetch [1]
```

| | Standard decorators | Legacy (`experimentalDecorators: true`) |
|---|---|---|
| Config | none; just don't enable the legacy flag | `"experimentalDecorators": true` |
| Signature | `(value, context)` | `(target, propertyKey, descriptor)` |
| Parameter decorators (`constructor(@Inject() x)`) | ❌ not supported | ✅ |
| Metadata | `context.metadata` / `Symbol.metadata` (needs a `Symbol.metadata` polyfill and the `esnext` lib) | `emitDecoratorMetadata` + `reflect-metadata` (used by NestJS, TypeORM, InversifyJS) |

**How it works.** A decorator is a function the class definition calls at definition time. A standard method decorator receives the original method and a `context` object (`kind`, `name`, `static`, `private`, `addInitializer`, `metadata`) and may return a replacement method. TypeScript compiles the `@` syntax into helper calls, because JavaScript engines don't run decorators natively yet.

**Pitfalls.**

- NestJS, TypeORM and other dependency-injection frameworks rely on **legacy** decorators plus `emitDecoratorMetadata`; keep `experimentalDecorators: true` there and don't mix the two styles in one project. For Angular, keep whatever tsconfig `ng new` generates: the Angular CLI's workspace template still sets `"experimentalDecorators": true` (checked in the angular-cli repository in December 2026), and Angular's own compiler processes its decorators.
- The TC39 decorators proposal is at **Stage 2.7**: it sat at Stage 3 from 2022, no engine shipped it, and in May 2026 the committee moved it back (the full story is in guide 04, "Proposals still in progress"). Details can still change, and no browser runs decorators natively. Node's type stripping rejects decorators (§1.6).

**Mentor tip.** In React/Vite frontend code you'll rarely write decorators. Learn to *read* them (Angular, NestJS, MobX), and when writing new framework-free code, prefer plain higher-order functions, which need no compiler support.

## 4.13 `using` declarations (explicit resource management) 🆕 New

**Purpose.** Deterministic cleanup (close files, DB handles, locks) at scope exit, replacing `try/finally` boilerplate.

**Example.**

```ts
declare function openConnection(): { query(q: string): void; close(): void };
declare function openDb(): Promise<AsyncDisposable>;

// before
const conn = openConnection();
try { conn.query("select 1"); } finally { conn.close(); }

// now: Symbol.dispose
class Connection implements Disposable {
  [Symbol.dispose]() { console.log("closed"); }
  query(q: string) {}
}
function run() {
  using conn = new Connection();    // disposed automatically when scope ends (even on throw)
  conn.query("select 1");
}                                   // logs "closed"

// async resources: await using + Symbol.asyncDispose
async function work() {
  await using db = await openDb();  // db implements AsyncDisposable
}
```

**How it works.** `using` calls `[Symbol.dispose]()` in reverse declaration order when the block exits, whether normally, by `return` or by a thrown error. `await using` does the same with `[Symbol.asyncDispose]()` and awaits it. If several disposals throw, the errors are collected into a `SuppressedError`.

**Pitfalls.**

- The types `Disposable`, `AsyncDisposable` and `Symbol.dispose` live in the `esnext` lib (or `esnext.disposable`). They are **not** in `es2025` or `es2026`: explicit resource management was finalised at TC39 Stage 4 in May 2026, after the cut-off for ES2026, so it is scheduled for the ES2027 edition (guide 04 covers the runtime side). Without the lib you get `❌ Error: Cannot find name 'Disposable'.`
- TypeScript downlevels the `using` syntax for older targets but doesn't polyfill `Symbol.dispose`. Check that your runtime (browser, Node version) provides it or add a polyfill.
- `using` requires a value with a dispose method (or `null`/`undefined`); a plain object errors.

**Mentor tip.** Use `using` for anything with an explicit "close" step: file handles, locks, temporary subscriptions, test fixtures. Its real value is that cleanup can't be forgotten on an early `return`.

## 4.14 Branded (nominal-like) types

**Purpose.** Structural typing treats `UserId` and `OrderId` (both `string`) as interchangeable, so you can pass the wrong one. Brand them.

**Example.**

```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;

const asUserId = (s: string) => s as UserId;     // the ONE place where a cast is allowed
function getUser(id: UserId) {}

const oid = "o-1" as OrderId;
getUser(oid);                    // ❌ Error: Argument of type 'OrderId' is not assignable to parameter of type 'UserId'.
getUser("u-1");                  // ❌ Error: Argument of type 'string' is not assignable to parameter of type 'UserId'.
getUser(asUserId("u-1"));        // ✅

// validated brand
type Email = Brand<string, "Email">;
function parseEmail(s: string): Email | null { return /^\S+@\S+$/.test(s) ? (s as Email) : null; }
```

**How it works.** The phantom `__brand` property never exists at runtime; it only makes the types structurally different. Constructors/validators are the sole place that mint branded values: "parse, don't validate".

**Pitfalls.** Brands are erased: no runtime protection; combine with validation. Operations on branded strings return plain strings (`id.toUpperCase()` is `string`, not `UserId`). With zod: `const UserId = z.string().brand<"UserId">(); type UserId = z.infer<typeof UserId>;` gives a schema that both validates and brands.

**Mentor tip.** Brand the IDs and units that cause real bugs when mixed up (user vs order IDs, cents vs dollars, raw vs sanitised HTML). Branding everything adds friction for little gain.

## 4.15 `unique symbol`

**Purpose.** A symbol whose *type* is unique to its declaration: for opaque keys and sentinel values.

**Example.**

```ts
declare const brand: unique symbol;
type Opaque<T> = T & { [brand]: true };

const KEY: unique symbol = Symbol("key");     // only on const declarations
interface Registry { [KEY]: string }
const reg: Registry = { [KEY]: "value" };
```

**How it works.** Normally every `symbol` has the same type, `symbol`. Declaring a `const` with `unique symbol` (or just `const x = Symbol()`, which is inferred that way) gives that one symbol its own type, so it can be used as a computed property key in types (`[KEY]: string`).

**Pitfalls.** `unique symbol` is only allowed on `const` declarations and `readonly static` class properties. Copying it into a `let` widens it to plain `symbol`, and it can no longer be used as a typed key.

**Mentor tip.** Use it for hidden brand properties (stronger than a string `__brand`, can't collide), and for typed symbol keys such as framework metadata. App code rarely needs more.

## 4.16 Type-level programming examples

**Purpose.** See the Tier 3 tools working together on realistic problems: deep transformations, a typed event bus, dotted config paths.

**Example.**

```ts
// DeepReadonly
type DeepReadonly<T> =
  T extends (...args: any[]) => any ? T
  : T extends readonly (infer U)[] ? readonly DeepReadonly<U>[]
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;

// DeepPartial (functions/arrays handled)
type DeepPartial<T> =
  T extends (...args: any[]) => any ? T
  : T extends (infer U)[] ? DeepPartial<U>[]
  : T extends object ? { [K in keyof T]?: DeepPartial<T[K]> }
  : T;

// Typed event emitter
type Events = { login: { userId: string }; logout: undefined; error: Error };

class Emitter<E extends Record<string, unknown>> {
  private handlers: { [K in keyof E]?: Array<(payload: E[K]) => void> } = {};
  on<K extends keyof E>(event: K, fn: (payload: E[K]) => void): void {
    (this.handlers[event] ??= []).push(fn);
  }
  emit<K extends keyof E>(event: K, ...[payload]: E[K] extends undefined ? [] : [E[K]]): void {
    this.handlers[event]?.forEach(fn => fn(payload as E[K]));
  }
}
const bus = new Emitter<Events>();
bus.on("login", p => p.userId.toUpperCase());     // p: { userId: string }
bus.emit("login", { userId: "1" });
bus.emit("logout");                               // no payload needed
bus.emit("login");                                // ❌ Error: Expected 2 arguments, but got 1.

// Path types: all dotted paths of an object
type Paths<T, D extends number = 4, Depth extends unknown[] = []> =
  Depth["length"] extends D ? never :
  T extends object
    ? { [K in keyof T & string]: K | `${K}.${Paths<T[K], D, [...Depth, 1]>}` }[keyof T & string]
    : never;

interface Cfg { db: { host: string; port: number }; mode: string }
type CfgPath = Paths<Cfg>;   // type: "db" | "mode" | "db.host" | "db.port"

type PathValue<T, P extends string> =
  P extends `${infer K}.${infer R}` ? K extends keyof T ? PathValue<T[K], R> : never
  : P extends keyof T ? T[P] : never;
type Port = PathValue<Cfg, "db.port">;   // type: number

// Union to intersection (a famous trick; relies on contravariance)
type UnionToIntersection<U> =
  (U extends unknown ? (k: U) => void : never) extends (k: infer I) => void ? I : never;
type UI = UnionToIntersection<{ a: 1 } | { b: 2 }>;   // type: { a: 1 } & { b: 2 }
```

**How it works.** Each type is a small recursive program. `DeepReadonly` checks functions first (leave them alone), then arrays (recurse into the element), then objects (map over keys), and stops at primitives. The emitter uses a *conditional rest tuple*, `...[payload]: E[K] extends undefined ? [] : [E[K]]`, so the number of required arguments depends on the event name. `Paths` carries a `Depth` tuple as a counter to stop recursion at 4 levels.

**Pitfalls.** These types are hard to debug: hover over intermediate pieces in the editor, and add a type test (`@ts-expect-error`, §5.8) for each behaviour you rely on. Recursive types over large interfaces (`Paths<HugeApiType>`) can slow the editor noticeably.

**Mentor tip.** These are best learned by *reading* and *tweaking*. Use the `type-challenges` GitHub repo to practice. Don't ship a 40-line type if a simpler runtime design solves the problem.

## 4.17 Performance of the type checker

**Purpose.** Keep `tsc` and the editor fast as the codebase grows. TS 7's native compiler made everything roughly 10× faster, but a pathological type can still make one file crawl.

**Example.** Slow editor or `tsc`? Know the usual suspects:

| Cause | Fix |
|---|---|
| Huge unions (hundreds of members) and template-literal cartesian products | Narrow the domain; use `string` + validation |
| Deep recursive conditional types | Cap depth; tail-recursive form; simplify |
| Complex inferred return types on exported functions | Add explicit return annotations (also helps `.d.ts` emit) |
| `interface extends` vs big `&` chains | Prefer `interface extends` |
| Large generic libraries re-instantiated everywhere | Name intermediate types; avoid anonymous huge inline types |
| Type-checking `node_modules` `.d.ts` | `skipLibCheck: true` |
| One giant project | Project references (`composite`, `references`), `incremental` builds |

**How it works.** Most checking time goes into *instantiating* generic types and comparing types for assignability. Named interfaces can be cached and compared by identity; big anonymous intersections and deeply recursive conditional types must be re-expanded each time they're used.

Diagnose with `tsc --extendedDiagnostics` (counts of types, instantiations, time per phase) and `tsc --generateTrace out/` (a trace you can open in a Chromium trace viewer). TS 7 checks files in parallel: `--checkers <n>` sets the number of checker threads (default 4) and `--singleThreaded` turns parallelism off for debugging.

**Pitfalls.** Speeding up `tsc` with `skipLibCheck` hides real conflicts between `@types` packages. More checker threads use more memory; on small CI machines the default can be better than a higher number.

**Mentor tip.** Measure before optimising: run `--extendedDiagnostics` before and after a change. If "Instantiations" is in the millions, look for the recursive or heavily generic types in the files that take longest.

---

# 5. Tier 4: Legacy patterns you'll still see, and real gotchas

Short on purpose. Recognise these, know the modern alternative, move on.

## 5.1 Namespaces (legacy)

**Purpose.** Group code under one global name. This was TypeScript's answer to code organisation before ES modules existed.

**Example.**

```ts
namespace Validation {
  export const isEmail = (s: string) => s.includes("@");
}
Validation.isEmail("a@b.c");
```

**How it works.** A namespace with values compiles to an IIFE that fills an object (`var Validation; (function (Validation) { ... })(Validation || (Validation = {}))`).

**Pitfalls.** It emits runtime code, so it fails under Node type stripping and `erasableSyntaxOnly`. The old `module Foo { }` spelling for namespaces is an error since TS 6.0 (`declare module "x"` for module declarations is still fine).

**Mentor tip.** **Use ES modules.** Namespaces are still legitimate in one place: `declare namespace` in `.d.ts` files describing global libraries, and merging types onto a function or class.

## 5.2 `enum` pitfalls and `const enum`

**Purpose.** Know why many teams avoid enums, and why `const enum` in particular is risky.

**Example.**

```ts
enum E { A, B }
const x: E = 99;
// ❌ Error: Type '99' is not assignable to type 'E'.   (older TS versions accepted any number)

const enum Flag { On = 1, Off = 0 }   // inlined at compile time, no runtime object
```

**How it works.** A regular enum emits an object (§2.13). A `const enum` emits nothing: every `Flag.On` is replaced with `1` at compile time, which requires the compiler to see the enum's declaration while compiling *each* file that uses it.

**Pitfalls.**

- Regular enums add bundle size, tree-shake poorly and don't survive type stripping.
- **`const enum` is fragile**: transpile-only tools (`isolatedModules`) compile one file at a time and can't inline across files, and exporting one from a library breaks consumers.

**Mentor tip.** Use the modern replacement, an `as const` object plus a derived union (§2.13). Avoid `const enum` in new code.

## 5.3 Triple-slash directives

**Purpose.** Pull extra declarations into a file. This is the pre-`tsconfig` way of saying "this file needs these types".

**Example.**

```ts
/// <reference types="node" />
/// <reference path="./globals.d.ts" />
/// <reference lib="es2022" />
```

**How it works.** Each directive adds a types package, a file or a built-in lib to the compilation, as if listed in `tsconfig.json`.

**Pitfalls.** `/// <reference no-default-lib="true"/>` is no longer supported since TS 6.0. References hide dependencies inside files, where reviewers don't look.

**Mentor tip.** Prefer `tsconfig` `types`/`include`/`lib`. You'll still see `/// <reference types="vite/client" />` in generated `vite-env.d.ts` files; that's fine.

## 5.4 `object` vs `Object` vs `{}`

**Purpose.** Pick the right type for "some object", a common source of accidentally loose types.

**Example.**

| Type | Accepts | Use? |
|---|---|---|
| `object` | any non-primitive (objects, arrays, functions) | Sometimes |
| `Object` | almost *everything* except `null`/`undefined` (even `1`, `"s"`) | **Never** |
| `{}` | any non-null/undefined value (including primitives!) | **Avoid**; means "not nullish", not "empty object" |
| `Record<string, unknown>` | plain dictionary | Usually what you want |
| `Record<string, never>` | an empty object | The honest "empty object" type |

**How it works.** Structural typing again: `{}` is "a type with no required properties", and every non-nullish value (including `42`) satisfies that.

**Pitfalls.** `function log(x: {})` accepts strings and numbers, which surprises people. In React, `interface Props {}` accepts almost anything for the same reason.

**Mentor tip.** Use `unknown` for "anything", `Record<string, unknown>` for "some object I'll inspect", and a real interface whenever you know the shape.

## 5.5 Excess property checks

**Purpose.** Catch typos in object literals, like `{ nmae: "A" }`.

**Example.**

```ts
interface P { x: number }
const a: P = { x: 1, y: 2 };
// ❌ Error: Object literal may only specify known properties, and 'y' does not exist in type 'P'.
const lit = { x: 1, y: 2 };
const b: P = lit;                  // ✅ no error: the check only applies to *fresh object literals*
```

**How it works.** A *fresh* object literal assigned directly to a typed target gets one extra check: every property must exist in the target. Once the literal is stored in a variable, normal structural rules apply and extra properties are allowed.

**Pitfalls.** It's a typo-catcher, not a soundness rule. Don't rely on it for security (e.g. stripping fields from API payloads): types don't remove properties at runtime.

**Mentor tip.** To really drop fields before sending data, build a new object explicitly (`const { password, ...safe } = user`) or parse it with a schema that strips unknown keys.

## 5.6 Method / parameter bivariance

**Purpose.** Understand one deliberate hole in the type system so it doesn't surprise you.

**Example.**

```ts
class Animal { name = "" }
class Dog extends Animal { bark() {} }

interface Handler1 { handle(e: Animal): void }       // method syntax: bivariant (lenient)
interface Handler2 { handle: (e: Animal) => void }   // property syntax: contravariant (strict)
```

**How it works.** Under `strictFunctionTypes`, function-typed *properties* are checked strictly, but parameters of **method-shorthand** declarations stay bivariant, for compatibility with DOM and array typings. Arrays are also covariant (`Dog[]` is assignable to `Animal[]`).

**Pitfalls.** Both rules are unsound: a `Dog[]` passed as `Animal[]` can have a `Cat` pushed into it, and a method declared to take `Dog` can be called with any `Animal`.

**Mentor tip.** If you design a strict API, use property syntax for callbacks, and accept `readonly` arrays for inputs (a readonly array can't be written to, so covariance becomes safe).

## 5.7 `any` leaking

**Purpose.** Recognise where `any` enters a codebase so you can stop it at the door.

**Example.** `JSON.parse`, `Response.json()`, `Object.assign` with untyped parts, untyped libraries, `.d.ts` files that declare `any`, and `as any` casts all produce `any`.

**How it works.** `any` is assignable to and from everything, so it flows silently through generics and infects return types: `const id = JSON.parse(s).id` is `any`, and so is everything computed from it.

**Pitfalls.** `noImplicitAny` catches only *implicit* `any` (unannotated parameters); explicit and library-sourced `any` pass.

**Mentor tip.** Countermeasures: `noImplicitAny` (in `strict`); typescript-eslint's `no-explicit-any` and `no-unsafe-*` rules; validated adapters at untyped boundaries; `unknown` annotations on data you haven't checked yet.

## 5.8 `// @ts-ignore` vs `// @ts-expect-error`

**Purpose.** Silence a compiler error on the next line, ideally in a way that cleans up after itself.

**Example.**

```ts
// @ts-expect-error: legacy API typo, tracked in TICKET-123
legacyApi.sned("x");

// @ts-expect-error
const ok: number = 1;
// ❌ Error: Unused '@ts-expect-error' directive.
```

**How it works.** `@ts-ignore` silences the next line *always*, even after the problem is fixed, so stale ignores stay forever. `@ts-expect-error` silences it but **errors if the line no longer has an error**.

**Pitfalls.** Both silence *every* error on the line, including new ones you didn't intend to hide.

**Mentor tip.** Prefer `@ts-expect-error` with a reason. It's also the tool for *type tests*: proving that misuse fails to compile. Use `@ts-ignore` only where an error appears in some TS versions but not others.

## 5.9 Type-only vs value-only names

**Purpose.** Decode errors like *"'X' only refers to a type, but is being used as a value here"*.

**Example.**

```ts
interface Thing { id: number }
const Thing = { create: (): Thing => ({ id: 1 }) };   // legal: same name in both spaces (the "companion object" pattern)
class C {}
const c: C = new C();                                  // C is a value (constructor) AND a type (instance)

interface Foo { a: string }
declare const v: unknown;
if (v instanceof Foo) {}
// ❌ Error: 'Foo' only refers to a type, but is being used as a value here.
```

**How it works.** TS has **two namespaces** for names: types and values. A `class` or `enum` creates both; an `interface` or `type` creates only a type; a `const`/`function` creates only a value. `typeof` jumps from value space to type space. An `import type { C }` brings in only the type, so `new C()` then fails with "'C' cannot be used as a value because it was imported using 'import type'."

**Pitfalls.** Because types are erased, anything that must work at runtime (`instanceof`, `Foo.bar`, iterating the members of a union) needs a *value*.

**Mentor tip.** When you need runtime behaviour for a type, create a value alongside it: a class, a type guard, an `as const` array or a schema.

## 5.10 CommonJS interop: `esModuleInterop`

**Purpose.** Let ES-module `import` syntax consume CommonJS packages that export with `module.exports = fn`.

**Example.**

```ts
import express from "express";            // default import of a CJS module
```

**How it works.** ESM `import x from` expects a `default` export, which CJS doesn't have. `esModuleInterop` (and `allowSyntheticDefaultImports`) adds helpers that treat `module.exports` as the default export. Since TS 6.0 both are always on and setting them to `false` is an error; older code may still use `import * as express from "express"` or the TS-only `import express = require("express")`.

**Pitfalls.** Under native Node ESM (`module: nodenext`), the real runtime rules apply regardless of flags: check the package's `exports`/`type`. Symptom of a mismatch: it compiles but crashes with "X is not a function" or "default is undefined".

**Mentor tip.** When a CJS import misbehaves at runtime, look at the package's `package.json` (`type`, `main`, `exports`) before changing tsconfig flags; the fix is usually choosing the right `module`/`moduleResolution` pair (§3.16).

## 5.11 `erasableSyntaxOnly` 🆕 New

**Purpose.** Restrict yourself to TypeScript that is *only annotations*, so your `.ts` files run under Node's type stripping and other "just erase the types" runtimes.

**Example.**

```ts
class A { constructor(private x: number) {} }
// ❌ Error (with erasableSyntaxOnly): This syntax is not allowed when 'erasableSyntaxOnly' is enabled.
class B { private x: number; constructor(x: number) { this.x = x; } }   // ✅ erasable
```

**How it works.** With the flag on, the compiler reports TypeScript syntax that **can't simply be deleted** to get valid JS: `enum`, `namespace`s with runtime code, constructor **parameter properties**, and `import x = require()` / `export =`. The same error message is used for each.

**Pitfalls.** Decorators aren't reported by this flag, but Node's type stripping rejects them too. Some libraries' generated code uses enums; the flag only checks your own source files.

**Mentor tip.** Even if you never use type stripping, the flag is a nice guardrail toward the "types are only annotations" subset of TS, which is also the subset every tool understands. Pair it with `verbatimModuleSyntax`.

---

# 6. Recent releases, and the future

This guide teaches the **latest** TypeScript and is not a history lesson, so this section is intentionally short. It maps the recent features that change how you write code today to where they're covered above.

| Release | Headline feature(s) | Where in this guide |
|---|---|---|
| 5.0 | Standard (TC39) decorators; `const` type parameters; `moduleResolution: "bundler"`; `verbatimModuleSyntax`; all enums are union enums | §4.12, §4.8, §3.16, §3.17, §2.13 |
| 5.2 | `using` / `await using` (explicit resource management); decorator metadata | §4.13, §4.12 |
| 5.4 | `NoInfer<T>`; narrowing preserved in closures after the last assignment; `module: "preserve"` | §4.9, §2.9, §3.16 |
| 5.5 | Inferred type predicates | §4.11 |
| 5.6 | Errors on always-truthy / never-nullish checks; `noUncheckedSideEffectImports`; `strictBuiltinIteratorReturn` (part of `strict`) | §3.12, §3.17 |
| 5.7 | `rewriteRelativeImportExtensions` | §3.17 |
| 5.8 | `erasableSyntaxOnly`; `module: "node18"` | §5.11, §1.6 |
| 5.9 | `import defer * as ns from "..."` (deferred module evaluation; `module` `esnext`/`preserve` only); `module: "node20"`; minimal `tsc --init` | §1.9, §3.16 |
| 6.0 (Mar 2026) | Last JavaScript-based compiler. New defaults (`strict: true`, `module: esnext`, `types: []`, `noUncheckedSideEffectImports: true`); `es2025` target/lib; Temporal types in `esnext`; deprecations of `baseUrl`, `moduleResolution: node10`, `target: es5`, AMD/UMD/System, `outFile` and more | §3.17, top of guide |
| 7.0 (Jul 2026) | The Go-native compiler: typically 8–12× faster builds; 6.0 deprecations become hard errors; `--checkers` / `--singleThreaded`; no programmatic API yet | §6.1, §4.17 |
| 7.1 (Dec 2026) | New programmatic API (`typescript/sync`, `typescript/async`, ...); `es2026` target/lib; `import source` (source phase imports); import attributes in ambient module declarations; stricter checks inside distributive conditional types | §6.1, §4.3 |

## 6.1 TypeScript 6 and 7: the native port

What happened, and what it means for you:

- **Why a port?** Large projects were waiting tens of seconds for `tsc` and the editor. The team ported (not rewrote) the compiler and language service to **Go**, keeping the type-checking logic identical to 6.0 but adding native speed and shared-memory parallelism. During development it was code-named *Project Corsa* and previewed as `tsgo` in the `@typescript/native-preview` package.
- **TS 6.0 (March 2026)** was the bridge. It changed defaults to match modern projects and deprecated legacy options (`target: es5`, `downlevelIteration`, `moduleResolution: node10`/`classic`, `baseUrl`, `module: amd/umd/system/none`, `outFile`, `esModuleInterop: false`, `alwaysStrict: false`, import `assert` syntax). `"ignoreDeprecations": "6.0"` silenced them temporarily.
- **TS 7.0 (July 2026)** shipped the native compiler in the normal `typescript` package with the normal `tsc` command. The official benchmarks show 8–12× faster full builds (for example the VS Code codebase went from about 126 s to 11 s) and much faster editor responses. Every 6.0 deprecation is now an error. If you still need the old JS compiler side by side, `@typescript/typescript6` provides a `tsc6` command.
- **TS 7.1 (December 2026)** brought back a programmatic API, but a **new and different** one, split into entry points such as `typescript/sync`, `typescript/async` and `typescript/ast`. Tools built on the old compiler API (some ESLint plugins, codegen tools, webpack loaders) need updates; check that your tooling supports TS 7 before upgrading.
- **What doesn't change:** the language. Everything in Tiers 1–4 is the same in 5.9, 6.x and 7.x.

**Upgrade checklist from an older project:** remove `baseUrl` (make `paths` relative to the tsconfig), replace `moduleResolution: "node"` with `bundler` or `nodenext`, add an explicit `"types"` list, bump `target` to at least ES2015 (realistically ES2022+), and run `tsc --noEmit` in CI on the new version before switching editors over.

---

# 7. Real-world patterns

These are worked patterns rather than single features, so each one is an annotated example followed by the key takeaway. Cross-reference: see [`06-react-guide.md`](./06-react-guide.md) for React itself; here is how the typing looks.

## 7.1 Typing API responses with runtime validation

```ts
import { z } from "zod";

const ProductSchema = z.object({
  id: z.number(),
  title: z.string(),
  price: z.number().nonnegative(),
  tags: z.array(z.string()).default([]),
});
const ProductListSchema = z.object({ items: z.array(ProductSchema), total: z.number() });

export type Product = z.infer<typeof ProductSchema>;
type ProductList = z.infer<typeof ProductListSchema>;

type Result<T, E = Error> = { ok: true; value: T } | { ok: false; error: E };

export async function getProducts(page: number): Promise<Result<ProductList>> {
  try {
    const res = await fetch(`/api/products?page=${page}`);
    if (!res.ok) return { ok: false, error: new Error(`HTTP ${res.status}`) };
    const json: unknown = await res.json();
    const parsed = ProductListSchema.safeParse(json);
    return parsed.success
      ? { ok: true, value: parsed.data }
      : { ok: false, error: parsed.error };
  } catch (e) {
    return { ok: false, error: e instanceof Error ? e : new Error(String(e)) };
  }
}

const r = await getProducts(1);
if (r.ok) r.value.items[0]?.title;    // narrowed through the discriminant `ok`
else console.error(r.error.message);
```

Pattern: **schema → infer type → one source of truth**, and a `Result` union instead of throwing for expected failures.

## 7.2 A typed `fetch` wrapper with generics

```ts
type Method = "GET" | "POST" | "PUT" | "PATCH" | "DELETE";

interface RequestOptions<TBody> {
  method?: Method;
  body?: TBody;
  headers?: Record<string, string>;
  signal?: AbortSignal;
}

class HttpError extends Error {
  constructor(public readonly status: number, message: string) {
    super(message);
    this.name = "HttpError";
  }
}

export async function http<TResponse, TBody = undefined>(
  url: string,
  options: RequestOptions<TBody> = {},
  parse: (data: unknown) => TResponse,       // validator supplied by the caller (e.g. schema.parse)
): Promise<TResponse> {
  const { method = "GET", body, headers, signal } = options;
  const res = await fetch(url, {
    method,
    headers: { "Content-Type": "application/json", ...headers },
    body: body === undefined ? undefined : JSON.stringify(body),
    signal,
  });
  if (!res.ok) throw new HttpError(res.status, res.statusText);
  return parse(await res.json());
}

// usage (ProductSchema and Product come from §7.1)
const product = await http("/api/products/1", {}, ProductSchema.parse);   // type: Product
const created = await http<Product, { title: string }>(
  "/api/products", { method: "POST", body: { title: "Mug" } }, ProductSchema.parse,
);
```

Why the `parse` parameter instead of `<T>` alone? A bare `http<Product>(url)` would be an **unchecked claim**. Requiring a parser makes it impossible to forget validation.

## 7.3 React props, state, hooks and events (brief)

```tsx
import { useState, useRef, useReducer, type ChangeEvent, type SubmitEvent, type ReactNode } from "react";

// props, with children and a callback
interface CardProps {
  title: string;
  children?: ReactNode;
  onSelect?: (id: number) => void;
}
export function Card({ title, children, onSelect }: CardProps) {
  return <section onClick={() => onSelect?.(1)}><h2>{title}</h2>{children}</section>;
}

interface User { id: number; name: string }

// reducer with a discriminated union of actions
type Action = { type: "inc" } | { type: "add"; by: number } | { type: "reset" };
function reducer(state: number, action: Action): number {
  switch (action.type) {
    case "inc": return state + 1;
    case "add": return state + action.by;
    case "reset": return 0;
  }
}

export function Profile() {
  // state: usually inferred; annotate when starting empty or null
  const [count, setCount] = useState(0);                     // type: number
  const [user, setUser] = useState<User | null>(null);       // must annotate, or it's stuck as null
  const [items, setItems] = useState<string[]>([]);          // must annotate, or it's never[]

  // refs (React 19 typings): pass null, get RefObject<HTMLInputElement | null>
  const inputRef = useRef<HTMLInputElement>(null);           // type: RefObject<HTMLInputElement | null>
  // useRef<number>()                                        // ❌ Error: Expected 1 arguments, but got 0.

  // events
  function onChange(e: ChangeEvent<HTMLInputElement>) { setItems([e.target.value]); }
  function onSubmit(e: SubmitEvent<HTMLFormElement>) { e.preventDefault(); inputRef.current?.focus(); }

  const [n, dispatch] = useReducer(reducer, 0);
  dispatch({ type: "add", by: 2 });
  // dispatch({ type: "add" });
  // ❌ Error: Argument of type '{ type: "add"; }' is not assignable to parameter of type 'Action'.

  return (
    <form onSubmit={onSubmit}>
      <input ref={inputRef} onChange={onChange} />
      <p>{user?.name ?? "guest"}: {count + n}</p>
      <button type="button" onClick={() => { setCount(c => c + 1); setUser({ id: 1, name: "A" }); }}>+</button>
    </form>
  );
}

// generic component
interface ListProps<T> { items: T[]; render: (item: T) => ReactNode; getKey: (item: T) => string }
export function List<T>({ items, render, getKey }: ListProps<T>) {
  return <ul>{items.map(i => <li key={getKey(i)}>{render(i)}</li>)}</ul>;
}
```

Typings come from `@types/react` (version 19 at the time of writing), and they changed in the React 19 release: `useRef` now **requires** an argument, and `useRef<T>(null)` returns a `RefObject<T | null>` whose `.current` you must null-check. Older tutorials showing `useRef<HTMLInputElement>()` or `MutableRefObject` no longer type-check. Current `@types/react` also marks `FormEvent` as deprecated ("FormEvent doesn't actually exist"): use `SubmitEvent` for `onSubmit` and `ChangeEvent` for `onChange`, as above. See [`06-react-guide.md`](./06-react-guide.md) for the React side.

## 7.4 Typing a Redux/Zustand-like store

```ts
type Listener<S> = (state: S, prev: S) => void;

interface Store<S, A> {
  getState(): S;
  dispatch(action: A): void;
  subscribe(l: Listener<S>): () => void;
}

function createStore<S, A>(reducer: (s: S, a: A) => S, initial: S): Store<S, A> {
  let state = initial;
  const listeners = new Set<Listener<S>>();
  return {
    getState: () => state,
    dispatch(action) {
      const prev = state;
      state = reducer(state, action);
      listeners.forEach(l => l(state, prev));
    },
    subscribe(l) { listeners.add(l); return () => listeners.delete(l); },
  };
}

// Zustand-style: state + actions in one object, `set` typed from the state
type SetFn<S> = (partial: Partial<S> | ((s: S) => Partial<S>)) => void;
function create<S extends object>(init: (set: SetFn<S>, get: () => S) => S) {
  let state!: S;
  const listeners = new Set<() => void>();
  const set: SetFn<S> = (p) => {
    state = { ...state, ...(typeof p === "function" ? p(state) : p) };
    listeners.forEach(l => l());
  };
  state = init(set, () => state);
  return { getState: () => state, subscribe: (l: () => void) => (listeners.add(l), () => listeners.delete(l)) };
}

interface CounterState { count: number; inc(): void; reset(): void }
const counter = create<CounterState>((set) => ({
  count: 0,
  inc: () => set(s => ({ count: s.count + 1 })),
  reset: () => set({ count: 0 }),
}));
counter.getState().inc();
```

Takeaway: the generic parameters `S` (state) and `A` (action) are declared once in `createStore` and flow everywhere: `dispatch` only accepts actions of type `A`, listeners receive `S`, and `set` in the Zustand-style version accepts only a `Partial<S>`. Real libraries (Redux Toolkit, Zustand) use the same idea with more inference on top.

## 7.5 Typing forms

```ts
import { z } from "zod";

interface SignupForm { email: string; age: number; newsletter: boolean }

// generic field-change helper that keeps value types correct per key
function setField<T, K extends keyof T>(form: T, key: K, value: T[K]): T {
  return { ...form, [key]: value };
}
let form: SignupForm = { email: "", age: 0, newsletter: false };
form = setField(form, "age", 30);        // ✅
form = setField(form, "age", "thirty");  // ❌ Error: Argument of type 'string' is not assignable to parameter of type 'number'.

// validation errors keyed by field
type FormErrors<T> = Partial<Record<keyof T, string>>;
function validate(f: SignupForm): FormErrors<SignupForm> {
  const errors: FormErrors<SignupForm> = {};
  if (!f.email.includes("@")) errors.email = "Invalid email";
  if (f.age < 18) errors.age = "Must be 18+";
  return errors;
}

// form values from FormData are strings/File: validate, don't cast
const SignupSchema = z.object({
  email: z.email(),
  age: z.coerce.number().int().min(18),        // "20" → 20
  newsletter: z.stringbool().default(false),   // "true"/"on"/"1"/"yes" → true, "false"/"off"/"0"/"no" → false
});
// Don't use z.coerce.boolean() for form strings: it calls Boolean(value), so "false" becomes true.
```
Libraries such as react-hook-form and TanStack Form give typed field paths (using the `Paths` idea from §4.16) and integrate with zod resolvers; the principle is the same: *one schema, inferred types, validated at the boundary*.

---

# 8. Working like a senior TypeScript engineer

Tiers 1–4 are a catalogue of what the language can do. This chapter is about using it well: what to choose, how to read what the compiler tells you, what to look for in review, and how to stay current. Very little of it depends on a version number.

## 8.1 How experienced engineers decide

The question is seldom "can TypeScript express this?" (it almost always can). The useful questions are "what mistake am I trying to make impossible?" and "what will this type cost the next reader?"

| Decision | Default | Switch when |
|---|---|---|
| Annotate or infer? | Annotate function parameters and exported return types; infer everything else (§2.6) | A local type is surprising or too wide → annotate it there |
| `type` or `interface`? | Whatever the codebase already uses | You need a union, tuple or mapped type → `type`; others must extend or merge it → `interface` (§2.3) |
| Optional fields or a union? | A discriminated union whenever fields "go together" (§2.17) | The fields really are independent → optional properties |
| `enum` or literal union? | A literal union, or an `as const` object (§2.13) | The codebase is already built on enums |
| `any`, `unknown` or a real type? | A real type; `unknown` for data you have not checked yet (§2.8) | A short-lived migration → `any` behind `// @ts-expect-error` with a ticket |
| `as`, a type guard or a schema? | A schema at trust boundaries, narrowing inside the app (§1.5) | You know more than the compiler can and can say why → `as`, with a comment |
| Generic, union or overloads? | A union parameter | Input and output types must be linked → generic; the return type depends on the call shape → overloads (§3.8) |
| A clever type or a simple one? | The simple one, plus a runtime check if needed | You are writing a library or a shared helper used in hundreds of places |
| Brand it? | No | Mixing two values up has caused, or would cause, a real bug: IDs, units, sanitised vs raw strings (§4.14) |
| Add a strictness flag? | Yes for a new project (§3.17) | An existing project → one flag at a time, each in its own pull request |

The principles behind the table:

1. **Types are a design tool.** The best type is the one in which the bug cannot be written. Before you add a runtime check for "this should never happen", ask whether a better type would stop it from compiling.
2. **Types describe what you believe; validation proves it.** Inside your own code, trust the types. At every boundary (network, storage, URL, form, environment variables, third-party scripts), parse the data and derive the type from the parser.
3. **Keep one source of truth.** Derive types with `typeof`, `keyof`, indexed access, `ReturnType` and `z.infer`. A type that was copied by hand will drift away from the original.
4. **Spend complexity where it is reused.** A 20-line conditional type is reasonable in a helper that serves the whole codebase. In a single component it costs every reader time and saves nobody anything.
5. **Remember that TypeScript is not sound.** A green compile is not a proof. Know where the gaps are so that you look twice:

| Gap | Example | Protection |
|---|---|---|
| `any` | `JSON.parse`, `res.json()`, untyped libraries | `unknown` plus validation; the `no-unsafe-*` lint rules (§5.7) |
| Assertions | `x as User`, `value!` | Guards and schemas; review every `as` |
| Unchecked index access | `arr[10]`, `dict[key]` | `noUncheckedIndexedAccess` (§3.17) |
| Mutable arrays are covariant | Passing a `Dog[]` where an `Animal[]` is pushed to | `readonly` array parameters (§5.6) |
| Method parameters are bivariant | A handler declared for `Dog` called with any `Animal` | Property-style function types (§5.6) |
| Narrowing survives calls that mutate | The `reset()` example in §1.10 | Copy into a `const` before checking |
| Declaration files | A `.d.ts` that does not match the real library | Thin adapters; keep `@types` versions in step with the library |
| `readonly` is compile-time only | A readonly object is assignable to a mutable type | `Object.freeze` when it really matters |

## 8.2 Reading compiler errors

Developers who are fast with TypeScript are not better at avoiding errors. They read them better. Three rules cover most cases.

**Rule 1: for a long error, read the last line first.** TypeScript reports a chain: the first line states the assignment that failed, and each indented line explains the line above it. The deepest line is the actual cause.

```text
error TS2344: Type 'K' does not satisfy the constraint 'string'.
  Type 'keyof T' is not assignable to type 'string'.
    Type 'string | number | symbol' is not assignable to type 'string'.
      Type 'number' is not assignable to type 'string'.
```

Read from the bottom: a `number` is not a `string`; because `keyof T` can contain `number` and `symbol` keys; because `K` comes from `keyof T`; so `K` cannot be used where a `string` is required. The fix follows from the cause: write `string & K` (this is the bug in exercise E23).

**Rule 2: look at the position the error points to.** The red underline marks the exact expression that does not fit, and that is often not the line you were editing. In an object literal, the error sits on the one property that is wrong.

**Rule 3: decide which side is wrong.** "A is not assignable to B" means the *value* does not fit the *expected type*. Sometimes the value is wrong, which is a real bug. Sometimes the expected type is wrong: too narrow, or out of date. Decide which before you change anything. Do not reach for `as` to make the message go away.

**The errors you will see every week** (codes and wording from TypeScript 7.1; the codes are stable across versions and easy to search for):

| Code and message | What it means | What to do |
|---|---|---|
| `TS2322: Type 'X' is not assignable to type 'Y'` | The value is not in the expected set | Read the innermost line; fix the value, or widen the target if it really was too narrow |
| `TS2345: Argument of type 'X' is not assignable to parameter of type 'Y'` | The same, at a function call | Check the function's signature (hover over it) |
| `TS2339: Property 'x' does not exist on type 'Y'` | Often `Y` is a union and only some members have `x` | Narrow first (§2.9); or the type is out of date |
| `TS18048: 'x' is possibly 'undefined'` / `TS2532: Object is possibly 'undefined'` | You have not handled the missing case | A check, `?.`, or a default. Do not use `!` by reflex |
| `TS7006: Parameter 'a' implicitly has an 'any' type` | A parameter with no annotation and no context to infer from | Annotate it |
| `TS2741: Property 'name' is missing in type …` | A required property was not supplied | Supply it, or make it optional if that is truly valid |
| `TS2353: Object literal may only specify known properties` | Usually a typo in a key (§5.5) | Fix the name, or extend the type |
| `TS2554: Expected 1-2 arguments, but got 3` | Wrong number of arguments | Check the signature and its overloads |
| `TS2769: No overload matches this call` | None of the overloads accepts these arguments | The message lists each attempt; the last one is usually the closest match |
| `TS2307: Cannot find module 'x' or its corresponding type declarations` | The package or its types are missing, or `moduleResolution` does not match how the code runs | §3.15, §3.16 |
| `TS2591: Cannot find name 'process'` | A global type package is not listed in `types` | Add `"types": ["node"]` (§3.17) |
| `TS2550: Property 'groupBy' does not exist … Try changing the 'lib' compiler option` | `lib` is older than the feature | Raise `lib`, and check that your runtimes support the feature |
| `TS2344: Type 'X' does not satisfy the constraint 'Y'` | A type argument breaks an `extends` constraint | Read the innermost line |
| `TS2589: Type instantiation is excessively deep and possibly infinite` | A recursive type has no reachable end | Simplify it, or cap the depth (§4.6) |

## 8.3 Debugging types

When a type is not what you expect, debug it the way you debug code: observe, isolate, change one thing.

- **Hover.** Hover over the variable, then over each part of the expression that produced it. The first place where the hover shows something unexpected is where the problem starts.
- **Name the intermediate steps.** Split a long type expression into small named aliases and hover each one. This is the type-level version of logging intermediate values.
- **Ask the playground.** On typescriptlang.org/play, a comment `// ^?` under an expression prints its type inline. It is the fastest way to explore, and to share a reproduction with a colleague.
- **Check without changing.** `expr satisfies T` answers "does this fit `T`?" and leaves the inferred type alone (§3.7).
- **Write a type test** (§8.4) for the behaviour you expect, then change the type until the test compiles.
- **Shrink it.** Copy the failing type into the playground and delete parts until the error disappears. The last thing you deleted is the cause.
- **When the editor and the build disagree:** restart the TypeScript server from your editor's command palette, and make sure the editor uses the workspace's TypeScript version. `tsc --showConfig` prints the configuration that is really in effect, `tsc --listFilesOnly` shows which files are part of the program, and `tsc --traceResolution` explains how an import was resolved.
- **When types are slow:** follow §4.17. Measure first.

## 8.4 Types and tests work together

Types and tests answer different questions, and you need both.

| | Types | Tests |
|---|---|---|
| Prove | That shapes fit together, on every code path, without running anything | That the behaviour is right, for the inputs you thought of |
| Cannot prove | That the logic is correct (`add(a, b)` returning `a - b` type-checks) | Anything about inputs you did not try |
| Cost | Paid once, checked on every keystroke | Paid per case, checked when the tests run |

Strong types let you delete a whole category of tests (nobody needs a test that passes a string where a number is required). They never replace tests of logic.

Two things in typed code deserve tests of their own:

- **Type guards, assertion functions and schemas.** The compiler *trusts* them (§3.1), so a wrong guard is an invisible lie. Test them with good and bad input.
- **Reusable generic types.** A type can have a test too. If a result is wrong, the test file stops compiling:

```ts
// Two tiny helpers are all you need for type tests
type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;

type ElementOf<T> = T extends readonly (infer U)[] ? U : never;

// Each line is a test. If a result is wrong, that line stops compiling.
type _Tests = [
  Expect<Equal<ElementOf<string[]>, string>>,
  Expect<Equal<ElementOf<readonly [1, 2]>, 1 | 2>>,
  Expect<Equal<ElementOf<number>, never>>,
];

// Negative test: prove that misuse is rejected
declare function getProp<T, K extends keyof T>(obj: T, key: K): T[K];
// @ts-expect-error unknown keys must not compile
getProp({ id: 1 }, "nope");
```

`tsc --noEmit` is the test runner here. Vitest's `expectTypeOf` offers the same idea with friendlier syntax. For runtime tests of React components, see [`06-react-guide.md`](./06-react-guide.md), section 3.15.

## 8.5 Migrating JavaScript to TypeScript

Sooner or later you will be asked to add types to an existing JavaScript codebase. A big-bang rewrite is risky and rarely gets finished. This sequence works:

1. **Turn the checker on without renaming anything.** Set `allowJs`, add `// @ts-check` at the top of one file at a time (or set `checkJs` to check every file), and describe shapes with JSDoc (`/** @param {string} id */`). You get errors and autocomplete with no build change.
2. **Type the boundaries first:** API responses, storage, and the modules everything else imports (`api.js`, `utils.js`). Good types there flow into every caller.
3. **Rename file by file**, leaves of the import graph first. Do it inside your normal feature work, not as a separate project that competes with features.
4. **Tighten gradually.** Start loose and enable `noImplicitAny`, then `strictNullChecks`, then full `strict`: one flag per pull request, fixing what it reports.
5. **Record debt honestly.** Where you cannot fix something yet, write `// @ts-expect-error` with a reason (§5.8), and count those lines over time. Do not hide debt behind `any`.
6. **Do not change behaviour in the same commit as types.** The rule for a migration commit is that the emitted JavaScript stays the same. When adding types uncovers a real bug (it will), fix it in a separate commit, with a test.

## 8.6 Code review red flags

| You see | Why it is a problem | Ask for |
|---|---|---|
| `any`, in particular `as any` and `catch (e: any)` | Switches checking off, and spreads to everything it touches | `unknown` and narrowing |
| `as SomeType` on data from `fetch`, `JSON.parse` or storage | A claim with no check behind it | A schema or a guard at the boundary |
| `as unknown as T` | Defeats the type system completely | Fix the types; if it truly cannot be avoided, isolate it in one function with a comment |
| `!` on something that can be missing (`map.get(k)!`, `find(...)!`) | A crash that is waiting for the right data | Handle `undefined` |
| `// @ts-ignore` | Hides errors forever, including future ones | `// @ts-expect-error` with a reason |
| An interface with many optional fields that "go together", or several booleans (`isLoading`, `isError`, `isSuccess`) | Impossible combinations are allowed | A discriminated union (§2.17) |
| `string` or `number` where only a few values are valid | Typos compile | A literal union |
| A type copied from another type by hand | The two will drift apart | `Pick`, `Omit`, `typeof`, `z.infer` |
| `Function`, `Object`, `{}` or `object` as a type | Accepts almost anything (§5.4) | A real signature or shape |
| A type parameter that appears only once | It links nothing; it is `unknown` with extra syntax | Remove the generic |
| A `switch` over a union with a `default` that returns silently | A new member will be ignored without an error | A `never` check in `default` |
| `Partial<T>` as a parameter type "to be flexible" | Every field becomes optional, including required ones | `Pick` the optional part, or a dedicated input type |
| An exported function with no return type | The public contract changes when the body changes | Annotate it |
| `Object.keys(x) as (keyof T)[]`, or indexing with an unchecked key | Extra runtime keys are possible | Accept `string`, or validate |
| A 30-line conditional type in application code | Nobody can maintain it | A simpler design, or tests and comments if it stays |
| Types fixed so the compiler is quiet, while runtime behaviour is still wrong | Types are not the product | Fix the behaviour, then the types |

A good question to ask in a typed code review: "what would I have to do to break this without the compiler noticing?" If the answer is "almost nothing", the types are decoration.

## 8.7 Production bugs the compiler does not catch

| Symptom | Usual cause | Fix |
|---|---|---|
| `Cannot read properties of undefined` in fully typed code | API data did not match the declared type (a new backend version, a `null` where the type says `string`) | Validate at the boundary (§7.1) |
| `x.getFullYear is not a function` | The type says `Date`, but JSON only has strings | Parse dates at the boundary (`z.coerce.date()`), or type the field as `string` |
| A calculation gives `"510"` or `NaN` | Form values and URL parameters are strings, whatever the type claims | Convert and validate where the value enters |
| Crash on `list[0].name` | An empty array; index access is unchecked by default | `noUncheckedIndexedAccess`, or check the length |
| `undefined` appears where the type says `string` | `process.env.X`, `map.get()`, `find()`, or a `!` that was wrong | Handle the missing case once, at startup or at the boundary |
| The build is green and the app is broken | The bundler only strips types; nobody ran `tsc` | `tsc --noEmit` in CI (§1.6) |
| It compiles, then "X is not a function" at import time | An ESM/CommonJS mismatch that the settings hid (§5.10) | The right `module`/`moduleResolution` pair for how the code runs |
| Types are correct locally and wrong in CI | Different TypeScript or `@types` versions | Pin versions, commit the lockfile, use the workspace TypeScript in the editor |
| Extra fields such as a password hash reach the client | Types do not remove properties at runtime (§5.5) | Build the response object explicitly, or parse it with a schema that strips unknown keys |
| A "readonly" object was changed | `readonly` is compile-time only | Do not mutate; `Object.freeze` for shared constants |

Every row is the same story: the type made a claim about the outside world and nothing checked it. Inside a codebase with strict settings and no `any`, runtime type errors are rare. They enter at the edges.

## 8.8 How to keep learning

**Primary sources:**

| Source | Use it for |
|---|---|
| **The TypeScript Handbook** (typescriptlang.org/docs) | The official explanation of every feature; read it once from start to finish |
| **Release notes** (the "What's new" pages on typescriptlang.org, and the TypeScript blog at devblogs.microsoft.com/typescript) | What changed in each version, with examples and a list of breaking changes |
| **The TSConfig reference** (typescriptlang.org/tsconfig) | What a flag really does, its default, and what it replaced |
| **The Playground** (typescriptlang.org/play) | Experiments, shareable reproductions, trying another version |
| **The TypeScript repository on GitHub** | Iteration plans (what is coming), and design discussions that explain *why* something works the way it does |
| **`.d.ts` files in `node_modules`** | How experts type real APIs: start with `lib.dom.d.ts`, `@types/react`, and one library you use every day |

**A routine that works:**

- **On every TypeScript release**, read the release notes, in particular the "breaking changes" part. It takes about twenty minutes a few times a year. Upgrade on a branch, run `tsc --noEmit`, and read every new error: each one is either a bug that was found or a lesson.
- **When you meet a type you do not understand**, copy it into the playground and take it apart one piece at a time. Do not move on with "it works somehow".
- **Use "go to definition" on library functions.** Reading how `useState`, `Array.prototype.map` or `z.infer` are typed teaches more than most tutorials.
- **Practise in small pieces.** The `type-challenges` repository has graded exercises; ten minutes a day is enough. Stop when the puzzles no longer resemble anything you would write at work.
- **Verify what you read.** Advice about TypeScript goes out of date quickly: flags are renamed, defaults change, and the 6.0/7.0 transition made many older `tsconfig` tutorials wrong. Check claims against the official documentation and the compiler itself.

## 8.9 Practice path: what to build next

| # | Project | What it trains |
|---|---|---|
| 1 | **Convert a JavaScript project of your own to strict TypeScript**, for example the expense tracker from guide 04. No `any`, no `as` | Tier 1: annotations, inference, unions, narrowing |
| 2 | **A typed API client.** One `request` function, zod schemas, a `Result` union for failures, types derived with `z.infer` (§7.1, §7.2) | Boundaries, generics, `unknown` |
| 3 | **A state machine.** A checkout or multi-step form modelled as a discriminated union, with a pure `transition(state, event)` function and an exhaustive `switch` | Modelling: making illegal states unrepresentable |
| 4 | **A typed event emitter or store** (§4.16, §7.4), with type tests | Generics, `keyof`, mapped types |
| 5 | **Your own utility types.** Re-implement `Partial`, `Pick`, `Omit`, `ReturnType`, `Awaited`, and add `DeepReadonly`, each with `Expect<Equal<…>>` tests | Tier 3, and reading library types |
| 6 | **Migrate a small JavaScript package** following §8.5: `checkJs` first, then rename, then tighten | Real-world process |
| 7 | **Type a React app**: props, events, a reducer, context and a custom hook, then the mini project in guide 06 | Applying everything in components |

**How this guide connects to the other two:**

| TypeScript idea (this guide) | The JavaScript underneath (guide 04) | Where React uses it (guide 06) |
|---|---|---|
| Unions and narrowing | Truthiness, `typeof`, `?.` and `??` | Conditional rendering; props that can be absent |
| Discriminated unions | Plain objects with a `type` field | Reducer actions, request state, variant props |
| Generics | Functions that work on any value | `useState<T>`, generic components, custom hooks |
| `readonly`, `as const` | Values vs references, `Object.freeze` | Immutable state and props |
| `Promise<T>`, `Awaited<T>` | Promises and `async`/`await` | Data fetching, Actions, `use()` |
| DOM and event types | The DOM event model | `ChangeEvent`, `SubmitEvent`, `MouseEvent` handlers |
| `unknown` and schemas | `JSON.parse`, `fetch` | API data, forms, `localStorage` |
| Modules and `import type` | ES modules | Component files, `'use client'` boundaries |

**You are ready to move on when you can do these without notes:**

- [ ] Explain an "is not assignable" error with sets, and say which side is wrong.
- [ ] Read a four-line nested error from the bottom up and name the cause.
- [ ] Turn an interface with optional fields into a discriminated union with an exhaustive `switch`.
- [ ] Write a generic function in which a `key` argument is checked against an object argument, and explain what `K extends keyof T` does.
- [ ] Fetch JSON without `any` and without `as`, validating at the boundary.
- [ ] Name five ways in which TypeScript is unsound, and the habit or flag that protects you from each.
- [ ] Say which `module` and `moduleResolution` settings a Vite app and a Node service need, and why.
- [ ] Write a type test with `@ts-expect-error`.
- [ ] Review a typed pull request and find a place where the types can be bypassed.

---

# 9. Interview questions with answers

**1. What is TypeScript and how does it differ from JavaScript?**
A typed superset of JavaScript. It adds static types checked at compile time, then compiles (erases types) to plain JS. No runtime behaviour is added by types themselves.

**2. Do types exist at runtime?**
No. They are erased. That's why you can't `instanceof` an interface and why external data needs runtime validation (zod, valibot, etc.).

**3. `type` vs `interface`?**
Both describe object shapes. `interface` supports declaration merging and `extends`; `type` can also name unions, tuples, primitives, mapped and conditional types. Pick one convention; interfaces for extensible public object contracts, types for everything else.

**4. `any` vs `unknown` vs `never`?**
`any` disables checking. `unknown` is the safe top type: must be narrowed before use. `never` is the empty type: functions that never return, impossible branches, exhaustiveness checks.

**5. What is structural typing?**
Compatibility is decided by shape, not declared name. A value fits a type if it has the required members. Consequence: two differently named but identical types are interchangeable; use branding to prevent that.

**6. What is type narrowing? Name the mechanisms.**
Refining a union inside a branch using control-flow analysis: `typeof`, `instanceof`, `in`, equality, truthiness, discriminant properties, user type guards, assertion functions.

**7. What is a discriminated union and why use it?**
A union whose members share a literal-typed tag property. Checking the tag narrows to one member. It models states precisely and, with `never`, gives exhaustive checking.

**8. How do you ensure a `switch` is exhaustive?**
Assign the leftover value to a `never` variable (or pass it to `assertNever(x: never)`) in `default`. Adding a new union member then causes a compile error.

**9. What do `as` and `!` do? When are they dangerous?**
They override the compiler without runtime checks. Dangerous when the claim is false (e.g. `JSON.parse(...) as User`, `map.get(k)!`). Prefer narrowing, guards, validation.

**10. What is `satisfies` and how does it differ from an annotation?**
`expr satisfies T` checks assignability but keeps the expression's own (narrower) inferred type; an annotation `const x: T` widens to `T`.

**11. What's the difference between `as const` and `readonly`?**
`as const` is an expression-level assertion that infers the narrowest literal type and makes everything deeply readonly. `readonly` is a modifier on properties/arrays in a declared type. Both are compile-time only.

**12. What are generics and why use them over `any`?**
Type parameters let one definition work with many types while preserving the relationship between inputs and outputs (`<T>(x: T): T`), so you keep type safety and inference.

**13. What does `extends` mean in a generic constraint vs in a conditional type?**
In `<T extends X>` it's an upper bound ("T must be assignable to X"). In `T extends U ? A : B` it's a test that produces a type.

**14. Explain `keyof`, `typeof` (type position) and indexed access types.**
`keyof T`: union of T's keys. `typeof value`: the type of a runtime value. `T[K]`: the property type. Combined: `T[keyof T]` = union of all value types; `(typeof arr)[number]` = element type.

**15. Name five built-in utility types and when you'd use them.**
`Partial` (update payloads), `Pick`/`Omit` (derive DTOs), `Record` (dictionaries/lookup tables), `ReturnType`/`Parameters` (derive from functions), `Awaited` (unwrap promises), `NonNullable`, `Readonly`, `Required`.

**16. What is a type guard? What's an assertion function?**
A function returning `x is T` that narrows in the true branch; an assertion function (`asserts x is T`/`asserts cond`) throws if false and narrows afterward. The compiler trusts the signature; it doesn't verify the body.

**17. How do conditional types distribute?**
When the checked type is a naked type parameter and a union is supplied, the conditional runs on each member and unions the results. Wrap in `[T]` to prevent.

**18. What does `infer` do?**
Captures part of a type within a conditional type's `extends` clause, like `T extends Promise<infer U> ? U : T`.

**19. What are mapped types? How would you remove `readonly`?**
Types built by iterating keys: `{ [K in keyof T]: ... }`. Remove with `-readonly`; remove optionality with `-?`. Rename keys with `as`.

**20. What are template literal types good for?**
Precise string types: route params, event names (`on${Capitalize<E>}`), CSS units, key remapping, parsing string constants with `infer`.

**21. Explain variance with an example.**
Covariant: outputs (`() => Dog` assignable to `() => Animal`). Contravariant: inputs (`(a: Animal) => void` assignable to `(d: Dog) => void`). Mutable containers are invariant. `strictFunctionTypes` enforces contravariance for function-typed values.

**22. What is `strict` mode?**
An umbrella flag enabling `noImplicitAny`, `strictNullChecks`, `strictFunctionTypes`, `strictBindCallApply`, `strictPropertyInitialization`, `noImplicitThis`, `alwaysStrict`, `useUnknownInCatchVariables` and `strictBuiltinIteratorReturn` (new checks are added over time). Since TS 6.0 it is on by default; keep it on.

**23. What does `noUncheckedIndexedAccess` do?**
Adds `| undefined` to results of index-signature and array element access, forcing you to handle the missing case.

**24. `tsc` vs esbuild/SWC/Babel: what's the difference?**
Only `tsc` (and the editor service) type-checks. The others only strip types for speed, so you need a separate `tsc --noEmit` step in CI. Hence `isolatedModules` and `verbatimModuleSyntax`.

**25. What is a `.d.ts` file / DefinitelyTyped?**
A file with only type declarations, describing JS code. DefinitelyTyped hosts community `@types/*` packages for libraries without bundled types.

**26. How do you type something like `JSON.parse` or `fetch` results safely?**
Treat as `unknown`, validate at runtime with a schema, infer the static type from the schema (`z.infer`). Don't cast.

**27. What is a branded type?**
A primitive intersected with a phantom property (`string & { __brand: "UserId" }`) so structurally identical IDs aren't interchangeable. Minted only by validators/constructors.

**28. `@ts-ignore` vs `@ts-expect-error`?**
`@ts-expect-error` fails the build if the next line stops erroring, so stale suppressions get found; `@ts-ignore` never does.

**29. What are `const` type parameters (TS 5.0) and `NoInfer` (TS 5.4)?**
`<const T>` makes inference treat arguments as `as const` literals. `NoInfer<T>` stops a parameter position from contributing to the inference of `T`.

**30. Why can't you rely on TypeScript for security/validation?**
Types are erased and only describe what you *assume*. Untrusted input must be validated at runtime; excess-property checks and `readonly` don't exist at runtime.

**31. What are TS 6 and TS 7?**
TS 6.0 (March 2026) was the last compiler written in JavaScript: it changed defaults (`strict` on, `types: []`) and deprecated legacy options. TS 7.0 (July 2026) is the same compiler ported to Go, typically 8–12× faster, with the 6.0 deprecations turned into errors; 7.1 added a new programmatic API. The type system is the same.

**32. Can Node run TypeScript directly?**
Yes: Node strips types natively (on by default since 22.18/23.6, stable since 24.12/25.2), but only *erasable* syntax works (no enums, namespaces with code, parameter properties), it ignores `tsconfig.json`, and it doesn't type-check. Use `erasableSyntaxOnly` and still run `tsc --noEmit`.

### Senior-level: judgment and design

These have no single correct answer. The interviewer wants to hear how you weigh trade-offs.

**33. Is TypeScript sound? Give examples.**
No, by design. `any`, type assertions, unchecked index access (without `noUncheckedIndexedAccess`), covariant mutable arrays, bivariant method parameters, narrowing that survives a mutating call, and incorrect `.d.ts` files all let programs compile and still fail at runtime. The team chose usability over provable correctness. In practice: strict settings, validation at the boundaries, and suspicion of every `as`.

**34. The compiler says "Type A is not assignable to type B" and the message is ten lines long. What do you do?**
Read the innermost (last) line: it names the real mismatch. Check which expression is underlined. Then decide which side is wrong, the value or the expected type, before changing anything. I do not silence it with `as`.

**35. When is `as` acceptable?**
When I know something the compiler cannot know and I can state the reason: a DOM element I created myself, a test fixture, the single constructor function of a branded type. It is never acceptable for data from outside the program; that needs a runtime check.

**36. How would you add TypeScript to a large JavaScript codebase?**
Incrementally. `allowJs` and `checkJs` with JSDoc first; type the boundaries and the most-imported modules; rename files leaf-first as part of normal work; enable strict flags one at a time; record debt with `@ts-expect-error` and a reason; keep runtime behaviour unchanged in migration commits; run `tsc --noEmit` in CI from the first day.

**37. A teammate wrote a 40-line conditional type. How do you review it?**
I ask what mistake it prevents and how many call sites benefit. If it is a shared helper, I ask for type tests, a comment with an example of input and output, and named intermediate types. If it serves one component, I suggest a simpler type with a runtime check, because nobody will be able to maintain the clever version.

**38. Types or tests: which gives you more confidence?**
They cover different things. Types prove that shapes are consistent on every code path. Tests prove behaviour for chosen inputs. Good types remove a class of tests, and they never test logic. Guards and schemas need runtime tests because the compiler trusts them without checking.

**39. Your build passes, and production throws `Cannot read properties of undefined` in typed code. Where do you look?**
At the edges: API responses typed with a cast, `JSON.parse`, `localStorage`, environment variables, non-null assertions, array index access, and a build pipeline that strips types without running `tsc`. Inside strict code with no `any`, this error is rare.

**40. How do you model a network request's state, and why not three booleans?**
A discriminated union: `idle | loading | success (with data) | error (with message)`. Three booleans allow eight combinations, and most of them are nonsense (loading and error at once). The union makes them unrepresentable, and an exhaustive `switch` forces every state to be handled.

**41. How do you keep up with TypeScript?**
I read the release notes for every version, in particular the breaking changes. I upgrade on a branch and read the new errors. I check flags in the TSConfig reference and not in old blog posts. I read the `.d.ts` files of the libraries I use.

---

# 10. Exercises

Do them in the playground. Don't peek at §11 until you've tried. Difficulty goes from easy to medium to hard, and E19–E24 practise debugging, review and migration.

**E1 (easy)** Fix the error without using `any`:
```ts
function average(nums) { return nums.reduce((a, b) => a + b, 0) / nums.length; }
average([1, 2, "3"]);
```

**E2 (easy)** Write `formatId(id: string | number): string` that left-pads numbers to 6 digits with zeros and upper-cases strings. Use narrowing.

**E3 (easy)** Declare an interface `Todo` with required `id` (never reassigned), required `title`, optional `done`. Then write `type TodoDraft` = a `Todo` without `id`, using a utility type.

**E4 (easy)** Write `last<T>(xs: readonly T[]): T | undefined`. Verify `last([1,2])` is `number | undefined`.

**E5 (medium)** Model a network state as a discriminated union (`idle`, `loading`, `success` with `data: string[]`, `error` with `message`). Write `describe(state)` with an exhaustive `switch` using `never`.

**E6 (medium)** Write a type guard `isNonEmptyString(x: unknown): x is string` and use it to narrow a `unknown` value. Then filter `(string | null | undefined)[]` into `string[]`.

**E7 (medium)** Write `getProp` so `getProp(obj, "key")` returns the exact property type and rejects unknown keys.

**E8 (medium)** From `const SIZES = ["sm","md","lg"] as const` derive the type `Size`, and a `Record<Size, number>` called `PADDING`, checked with `satisfies` but preserving specific keys.

**E9 (medium)** Create `type Nullable<T>` that turns every property of `T` into `T[K] | null`.

**E10 (medium)** Write `Result<T, E>` as a discriminated union and a function `safeParseInt(s: string): Result<number, string>`.

**E11 (medium)** Overloads or conditional types: `toArray(x)` returns `string[]` when given `string | string[]`, and `number[]` when given `number | number[]`. Implement with overloads.

**E12 (hard)** Implement `MyPick<T, K extends keyof T>` and `MyOmit<T, K extends keyof any>` without the built-ins (`MyOmit` may use `MyPick` and `Exclude`).

**E13 (hard)** Implement `Unwrap<T>`: recursively unwrap `Promise`s. `Unwrap<Promise<Promise<number>>>` → `number`. Then implement `ElementOf<T>` for arrays.

**E14 (hard)** Using key remapping, create `Setters<T>` so `Setters<{ name: string; age: number }>` is `{ setName: (v: string) => void; setAge: (v: number) => void }`.

**E15 (hard)** Implement `DeepReadonly<T>` that handles objects, arrays and functions.

**E16 (hard)** Implement `UserId` and `OrderId` brands so passing one where the other is expected is a compile error, with a `parseUserId` validator.

**E17 (hard)** Type challenge: `Split<S, D>` splits a string literal type by a delimiter: `Split<"a-b-c", "-">` → `["a","b","c"]`.

**E18 (hard)** Typed emitter: `Emitter<{ login: { id: string }; logout: void }>` where `emit("logout")` takes no payload but `emit("login", {id})` requires one. (Hint: tuples in rest parameters.)

### Debugging and review exercises

These start from code that compiles (or nearly compiles) and is still wrong. Say what is wrong in one sentence before you fix it.

**E19 (medium)** This compiles under `strict`, and crashes in production with `user.createdAt.getFullYear is not a function`. Find the three unchecked claims and fix the function so that bad data fails *at the boundary* with a clear error.
```ts
interface User { id: number; name: string; createdAt: Date }

async function getUser(id: number): Promise<User> {
  const res = await fetch(`/api/users/${id}`);
  return res.json();
}
```

**E20 (medium)** Remove every `any`, `as` and `!` without changing what the code does for valid input. Assume `noUncheckedIndexedAccess` is on.
```ts
function total(cart: any) {
  let sum = 0;
  for (const item of cart.items) sum += item.price * item.qty;
  return sum;
}
const first = (document.querySelector("#qty") as HTMLInputElement).value;
const lookup: Record<string, number> = { a: 1 };
const text = lookup["b"]!.toFixed(2);
```

**E21 (medium)** Code review. This type allows a card payment with an IBAN and no card number. Redesign it so that only valid combinations compile, and write `describePayment` with an exhaustive `switch`.
```ts
interface Payment {
  method: string;            // "card" | "bank" | "paypal"
  cardNumber?: string;
  iban?: string;
  email?: string;
}
```

**E22 (hard)** "It compiles" is not "it works". Write three short programs that pass `tsc --strict` and fail at runtime: one using array covariance, one using an assertion, one where narrowing survives a function call. For each, give the habit or flag that prevents it.

**E23 (hard)** Read the error. This type reports `Type 'K' does not satisfy the constraint 'string'`, followed by three indented lines. Explain the error from the last line upward, fix the type, and write type tests for it.
```ts
type Getters<T> = { [K in keyof T as `get${Capitalize<K>}`]: () => T[K] };
```

**E24 (medium)** Migration. Convert this JavaScript function to strict TypeScript with an explicit return type. Do not use `any`, and do not change its behaviour.
```js
export function parseQuery(search) {
  const out = {};
  for (const [key, value] of new URLSearchParams(search)) {
    out[key] = key in out ? [].concat(out[key], value) : value;
  }
  return out;
}
```

---

# 11. Exercise solutions

**E1**
```ts
function average(nums: number[]): number {
  return nums.reduce((a, b) => a + b, 0) / nums.length;
}
average([1, 2, "3"]);   // ❌ Error: Type 'string' is not assignable to type 'number'.
average([1, 2, 3]);     // ✅
```

**E2**
```ts
function formatId(id: string | number): string {
  return typeof id === "number" ? String(id).padStart(6, "0") : id.toUpperCase();
}
```

**E3**
```ts
interface Todo { readonly id: number; title: string; done?: boolean }
type TodoDraft = Omit<Todo, "id">;
```

**E4**
```ts
function last<T>(xs: readonly T[]): T | undefined { return xs[xs.length - 1]; }
const l = last([1, 2]);   // type: number | undefined
```

**E5**
```ts
type NetState =
  | { status: "idle" }
  | { status: "loading" }
  | { status: "success"; data: string[] }
  | { status: "error"; message: string };

function describe(s: NetState): string {
  switch (s.status) {
    case "idle": return "Waiting";
    case "loading": return "Loading";
    case "success": return `${s.data.length} items`;
    case "error": return s.message;
    default: { const _x: never = s; return _x; }
  }
}
```

**E6**
```ts
function isNonEmptyString(x: unknown): x is string { return typeof x === "string" && x.length > 0; }
const raw: unknown = "hi";
if (isNonEmptyString(raw)) raw.toUpperCase();

const mixed: (string | null | undefined)[] = ["a", null, undefined, "b"];
const strs: string[] = mixed.filter((x): x is string => x != null);
```

**E7**
```ts
function getProp<T, K extends keyof T>(obj: T, key: K): T[K] { return obj[key]; }
```

**E8**
```ts
const SIZES = ["sm", "md", "lg"] as const;
type Size = (typeof SIZES)[number];                // type: "sm" | "md" | "lg"
const PADDING = { sm: 4, md: 8, lg: 16 } satisfies Record<Size, number>;
PADDING.sm;   // type: number  (a missing key would error; an extra key "xl" would error too)
```

**E9**
```ts
type Nullable<T> = { [K in keyof T]: T[K] | null };
```

**E10**
```ts
type Result<T, E> = { ok: true; value: T } | { ok: false; error: E };
function safeParseInt(s: string): Result<number, string> {
  const n = Number.parseInt(s, 10);
  return Number.isNaN(n) ? { ok: false, error: `Not a number: ${s}` } : { ok: true, value: n };
}
```

**E11**
```ts
function toArray(x: string | string[]): string[];
function toArray(x: number | number[]): number[];
function toArray(x: string | string[] | number | number[]): (string | number)[] {
  return Array.isArray(x) ? x : [x];
}
```
(A generic alternative: `function toArray<T>(x: T | T[]): T[]`, which is simpler; the overload version only matters when you want to restrict inputs.)

**E12**
```ts
type MyPick<T, K extends keyof T> = { [P in K]: T[P] };
type MyOmit<T, K extends keyof any> = MyPick<T, Exclude<keyof T, K>>;
type X = MyOmit<{ a: 1; b: 2; c: 3 }, "b">;   // type: { a: 1; c: 3 }
```

**E13**
```ts
type Unwrap<T> = T extends Promise<infer U> ? Unwrap<U> : T;
type ElementOf<T> = T extends readonly (infer U)[] ? U : never;
```

**E14**
```ts
type Setters<T> = { [K in keyof T as `set${Capitalize<string & K>}`]: (v: T[K]) => void };
```

**E15**
```ts
type DeepReadonly<T> =
  T extends (...a: any[]) => any ? T
  : T extends readonly (infer U)[] ? readonly DeepReadonly<U>[]
  : T extends object ? { readonly [K in keyof T]: DeepReadonly<T[K]> }
  : T;
```

**E16**
```ts
type Brand<T, B extends string> = T & { readonly __brand: B };
type UserId = Brand<string, "UserId">;
type OrderId = Brand<string, "OrderId">;
function parseUserId(s: string): UserId {
  if (!/^u-\d+$/.test(s)) throw new Error("bad id");
  return s as UserId;
}
declare function loadUser(id: UserId): void;
loadUser(parseUserId("u-1"));        // ✅
loadUser("u-1" as OrderId);          // ❌ Error: Argument of type 'OrderId' is not assignable to parameter of type 'UserId'.
```

**E17**
```ts
type Split<S extends string, D extends string> =
  S extends `${infer Head}${D}${infer Tail}` ? [Head, ...Split<Tail, D>] : [S];
type R = Split<"a-b-c", "-">;   // type: ["a", "b", "c"]
```
(Edge case: `D = ""` needs special handling; the challenge's official tests define it.)

**E18**
```ts
class Emitter<E extends Record<string, unknown>> {
  private map = new Map<keyof E, Array<(p: any) => void>>();
  on<K extends keyof E>(k: K, fn: (p: E[K]) => void) {
    const list = this.map.get(k) ?? [];
    list.push(fn);
    this.map.set(k, list);
  }
  emit<K extends keyof E>(k: K, ...args: E[K] extends void ? [] : [payload: E[K]]) {
    this.map.get(k)?.forEach(fn => fn(args[0]));
  }
}
const em = new Emitter<{ login: { id: string }; logout: void }>();
em.emit("logout");
em.emit("login", { id: "1" });
em.emit("login");   // ❌ Error: Expected 2 arguments, but got 1.
```

**E19** The three unchecked claims: there is no `res.ok` check, so an error page is treated as a user; `res.json()` returns `any`, which is silently accepted as `User`; and JSON has no `Date` type, so `createdAt` is a string whatever the interface says.
```ts
import { z } from "zod";

const UserSchema = z.object({
  id: z.number(),
  name: z.string(),
  createdAt: z.coerce.date(),                 // "2026-12-23T10:00:00Z" → Date (invalid strings are rejected)
});
type User = z.infer<typeof UserSchema>;       // type: { id: number; name: string; createdAt: Date }

async function getUser(id: number): Promise<User> {
  const res = await fetch(`/api/users/${id}`);
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  const data: unknown = await res.json();     // honest: we do not know the shape yet
  return UserSchema.parse(data);              // throws a readable error at the boundary
}
```
The type is now derived from the schema, so the two cannot disagree.

**E20**
```ts
interface CartItem { price: number; qty: number }
interface Cart { items: readonly CartItem[] }

function total(cart: Cart): number {
  let sum = 0;
  for (const item of cart.items) sum += item.price * item.qty;
  return sum;
}

const qtyInput = document.querySelector<HTMLInputElement>("#qty");
const first = qtyInput?.value ?? "";          // the element may be missing: decide what that means

const lookup: Record<string, number> = { a: 1 };
const value = lookup["b"];                    // type: number | undefined (noUncheckedIndexedAccess)
const text = value === undefined ? "n/a" : value.toFixed(2);
```
Each removed escape hatch forced a decision the original code was hiding: what is a cart, what if the input is missing, what if the key is absent. (The original `lookup["b"]!.toFixed(2)` would have thrown.)

**E21**
```ts
type Payment =
  | { method: "card"; cardNumber: string }
  | { method: "bank"; iban: string }
  | { method: "paypal"; email: string };

function describePayment(p: Payment): string {
  switch (p.method) {
    case "card":   return `Card ending ${p.cardNumber.slice(-4)}`;
    case "bank":   return `Bank transfer from ${p.iban}`;
    case "paypal": return `PayPal (${p.email})`;
    default: {
      const unreachable: never = p;           // add a fourth method → compile error here
      throw new Error(`Unknown payment: ${JSON.stringify(unreachable)}`);
    }
  }
}
describePayment({ method: "card", cardNumber: "4111111111111111" });   // ✅
describePayment({ method: "card", iban: "DE00" });
// ❌ Error: Object literal may only specify known properties, and 'iban' does not exist in type '{ method: "card"; cardNumber: string; }'.
```

**E22**
```ts
// 1. Array covariance: a Dog[] is accepted as an Animal[], and then anything can be pushed
class Animal { name = "animal" }
class Dog extends Animal { bark() { return "woof"; } }
class Cat extends Animal { meow() { return "meow"; } }

const dogs: Dog[] = [new Dog()];
function addCat(animals: Animal[]) { animals.push(new Cat()); }
addCat(dogs);                                  // ✅ compiles
// dogs[1].bark();                             // 💥 runtime: dogs[1].bark is not a function
// Prevention: take `readonly Animal[]` when you only read; then push is not allowed.

// 2. An assertion is a claim, not a check
interface Settings { theme: "light" | "dark" }
const settings = JSON.parse('{"theme":"blue"}') as Settings;   // ✅ compiles; the value is "blue"
// Prevention: a guard or schema.
function isSettings(x: unknown): x is Settings {
  return typeof x === "object" && x !== null && "theme" in x && (x.theme === "light" || x.theme === "dark");
}
const raw: unknown = JSON.parse('{"theme":"blue"}');
const safe: Settings = isSettings(raw) ? raw : { theme: "light" };

// 3. Narrowing survives a function call that changes the variable
let current: string | null = Math.random() > 2 ? null : "text";
function reset() { current = null; }
if (current !== null) {
  reset();
  // current.length;                           // ✅ compiles, 💥 runtime: Cannot read properties of null
}
// Prevention: copy into a const before the check, so nothing can change it.
const snapshot = current;
if (snapshot !== null) { reset(); snapshot.length; }           // safe
```

**E23** Reading upward: a `number` is not a `string` (last line); `keyof T` is `string | number | symbol`; `K` ranges over `keyof T`; and `Capitalize` only accepts strings. The fix is to intersect with `string`, which also filters out non-string keys.
```ts
type Getters<T> = { [K in keyof T as `get${Capitalize<string & K>}`]: () => T[K] };

type Equal<A, B> = (<T>() => T extends A ? 1 : 2) extends (<T>() => T extends B ? 1 : 2) ? true : false;
type Expect<T extends true> = T;
type _Tests = [
  Expect<Equal<Getters<{ name: string; age: number }>, { getName: () => string; getAge: () => number }>>,
  Expect<Equal<keyof Getters<{ 0: boolean; name: string }>, "getName">>,   // the numeric key is filtered out
];
```

**E24**
```ts
type Query = Record<string, string | string[]>;

export function parseQuery(search: string): Query {
  const out: Query = {};
  for (const [key, value] of new URLSearchParams(search)) {
    const existing = out[key];                 // type: string | string[] | undefined
    if (existing === undefined) out[key] = value;
    else if (Array.isArray(existing)) existing.push(value);
    else out[key] = [existing, value];
  }
  return out;
}
parseQuery("?tag=a&tag=b&page=2");             // { tag: ["a", "b"], page: "2" }
```
The JavaScript version hid three cases inside `[].concat(...)`. The types made each case explicit, which is typical: a migration often makes the code clearer as well as safer.

---

# 12. One-page cheat sheet

```text
PRIMITIVES   string number boolean bigint symbol null undefined | any unknown never void object
ARRAYS       T[]  Array<T>  readonly T[]   TUPLE [A, B]  [x: A, y?: B]  [...A, ...B]
OBJECTS      { a: string; b?: number; readonly c: boolean }   { [k: string]: V }   Record<K,V>
FUNCTIONS    (a: A, b?: B, ...rest: C[]) => R      void = ignore result; never = no return
UNION/INTER  A | B   A & B      LITERALS "a" | 1 | true     as const → readonly literals
GENERICS     <T>  <T extends X>  <T = Default>  <K extends keyof T>  <const T>  NoInfer<T>
KEYS/QUERIES keyof T   typeof value   T[K]   T[number]   ReturnType<typeof fn>
CONDITIONAL  T extends U ? X : Y    infer R    [T] extends [U]  (non-distributive)
MAPPED       { [K in keyof T]?: T[K] }  -readonly  -?   as `get${Capitalize<K&string>}`
TEMPLATE     `${A}-${B}`  Uppercase Lowercase Capitalize Uncapitalize
NARROWING    typeof  instanceof  in  ===  truthiness  tag === "x"  x is T  asserts x is T
ESCAPES      x as T   x!   // @ts-expect-error: reason     (use sparingly)
CHECK ONLY   expr satisfies T   (checks, keeps inferred type)
```

| Need | Use |
|---|---|
| Make everything optional / required / readonly | `Partial` / `Required` / `Readonly` |
| Subset or remove keys | `Pick<T,K>` / `Omit<T,K>` |
| Dictionary of known keys | `Record<K,V>` |
| Remove from union | `Exclude<U,X>`, `NonNullable<T>` |
| Function info | `ReturnType<F>`, `Parameters<F>`, `Awaited<T>` |
| Union from array | `const A = [...] as const; type U = (typeof A)[number]` |
| State machines / results | discriminated union + `never` check |
| Untrusted data | `unknown` + schema validation |
| Distinct IDs | brand types |
| Config object, keep literals | `as const satisfies Config` |

**Strict baseline (TS 7):** `strict` (default since 6.0), `noUncheckedIndexedAccess`, `verbatimModuleSyntax`, `isolatedModules`, `moduleResolution: bundler` (apps) / `nodenext` (Node), an explicit `types` list, `skipLibCheck`, `noEmit` + `tsc --noEmit` in CI. Never `baseUrl`, `node10`, `ES5`: they're removed.

**Habits:** annotate function parameters and exported returns; infer locals; prefer unions over enums; narrow rather than cast; validate at boundaries; derive types, don't copy them; keep `any` out; pin the TypeScript version.

**Where next:** build the projects in [§8.9](#89-practice-path-what-to-build-next); then [`06-react-guide.md`](./06-react-guide.md) (typing components and hooks). Keep [`04-javascript-modern-syntax.md`](./04-javascript-modern-syntax.md) open for the JavaScript underneath, and use the TypeScript Handbook, the playground and the `type-challenges` repository for practice.
