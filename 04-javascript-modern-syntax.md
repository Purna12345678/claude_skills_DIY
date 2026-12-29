# 04 — Modern JavaScript Syntax and Features (ES2026)

> **Mentor's note:** This guide is written for you, a developer who wants to reach *expert* level in frontend work. It follows notes 01–03 (history of the web, why frameworks exist, how features evolved). Read it in tier order:
>
> - **Tier 1** — you must be able to write this without looking anything up, and explain the three models at its end (values vs references, closures, the event loop) to someone else.
> - **Tier 2** — you will meet this in every real codebase, and in every interview.
> - **Tier 3** — the internals and the newest APIs. Know what each one is for and where to look it up.
> - **Tier 4** — the "know it exists, avoid it, recognise it in old code" pile.
>
> After the tiers, [Working like a senior JavaScript engineer](#working-like-a-senior-javascript-engineer) covers what no syntax list can: how to decide, debug, test, review code and keep learning. Syntax knowledge makes you productive; that chapter is what makes you trusted.
>
> Companion guides: [`05-typescript-guide.md`](./05-typescript-guide.md) and [`06-react-guide.md`](./06-react-guide.md).

> **Version covered:** this guide teaches **ECMAScript 2026** (ECMA-262, 17th edition), the latest finished edition — it was approved by the Ecma General Assembly on 30 June 2026. It also covers the two big features that have already reached **Stage 4** and are queued for ES2027 (**Temporal** and **explicit resource management** with `using`). Everything is shown *the modern way*; older styles appear only in Tier 4.
>
> Features from **ES2024 and newer** are marked **🆕 New**. They work in current evergreen browsers and current Node.js LTS unless a note says otherwise, but check MDN's compatibility table before you ship them to older targets. A claim that could not be confirmed would be marked **⚠️ Verify**; after the final review none remain in this guide, but support data changes, so treat every version number as a snapshot. (Facts were checked against tc39.es, the TC39 proposals repository, MDN and its browser-compat-data in December 2026; code was run on Node.js 24.)

## How to use this guide

- Every feature follows the same template: **Purpose** (why it exists) → **Example** (with expected output as `// → value`) → **How it works** (what the engine actually does) → **Pitfalls** → **Mentor tip**.
- Run the examples. Save them as `file.mjs` and run `node file.mjs`, or paste them into the browser DevTools console. *Type* them — don't just read them. Most examples assume an ES module (`.mjs`), which means strict mode and top-level `await` are available.
- Examples that call `fetch('/api/...')` or touch `document` need a browser page or a real server; everything else runs in plain Node.
- When you finish a tier, do the matching [exercises](#exercises) before reading the [solutions](#exercise-solutions).
- For every feature, be able to answer three questions without notes: **What problem does it solve? What does the engine do when it runs? When would I *not* use it?** If you can only answer the first, you have memorised the feature and not yet understood it.

## What lasts and what changes

Not everything in this guide ages at the same speed. Spend your effort accordingly.

| | Lasts a whole career: learn it deeply | Changes every year or two: learn where to look it up |
|---|---|---|
| **What** | Values vs references and mutation ([T1.18](#t118-values-references-and-mutation)); scope and closures ([T1.19](#t119-closures-and-scope)); the event loop, promises and `async`/`await` ([T1.20](#t120-the-event-loop), [T1.9](#t19-promises), [T1.10](#t110-async--await)); `this` and prototypes ([T2.1](#t21-this-binding-rules), [T3.1](#t31-prototypes-and-the-prototype-chain)); the iteration protocol ([T2.7](#t27-iterators-and-forof)); modules ([T2.19](#t219-modules-in-depth)); error handling ([T2.4](#t24-error-handling-patterns)); the DOM event model ([T2.18](#t218-the-dom-and-events-from-javascript)); memory and reachability ([T2.20](#t220-memory-management-and-garbage-collection)) | Which edition added which helper; browser and Node version numbers; proposal stages; the newest library methods (`getOrInsert`, `Iterator.concat`, `Math.sumPrecise`); tool names (bundlers, transpilers, polyfills) |
| **How to study it** | Draw the diagram from memory, predict output before you run code, explain it aloud | Read it once so you know it exists; check MDN's compatibility table on the day you use it |
| **How it shows up at work** | Debugging, code review, design decisions, every framework you will ever learn | A line in a pull request, a lint rule, a release note |

Every version number and support note in this guide is a snapshot from December 2026 and will go out of date. The models will not: closures worked the same way in 1997, and React hooks, Vue refs and Svelte stores are all built on them. When time is short, study the left column.

**Why the tiers are ordered this way.** The tiers follow how soon you need something at work, not how "advanced" it sounds. That is why closures and the event loop are in Tier 1 even though they are deep: you use them every day whether you know it or not, and most confusing bugs come from them. A newer method such as `Set.prototype.union` is easy to learn on the day you need it, so it sits in Tier 3.

## Table of contents

- [1. What JavaScript is, and how it relates to TypeScript and React](#1-what-javascript-is-and-how-it-relates-to-typescript-and-react)
  - [1.1 The three layers](#11-the-three-layers)
  - [1.2 The same tiny feature in three layers](#12-the-same-tiny-feature-in-three-layers)
  - [1.3 How ECMAScript versions work](#13-how-ecmascript-versions-work)
  - [1.4 Checking support, transpiling, polyfills](#14-checking-support-transpiling-polyfills)
  - [1.5 How a JavaScript engine runs your code (the 2-minute version)](#15-how-a-javascript-engine-runs-your-code-the-2-minute-version)
- [TIER 1 — Must know (you'll use these every day)](#tier-1--must-know-youll-use-these-every-day)
  - [T1.1 `let` and `const`, block scope](#t11-let-and-const-block-scope)
  - [T1.2 Arrow functions](#t12-arrow-functions)
  - [T1.3 Template literals](#t13-template-literals)
  - [T1.4 Destructuring](#t14-destructuring)
  - [T1.5 Default parameters](#t15-default-parameters)
  - [T1.6 Rest and spread](#t16-rest-and-spread)
  - [T1.7 Shorthand and computed property names, method shorthand](#t17-shorthand-and-computed-property-names-method-shorthand)
  - [T1.8 ES Modules (`import` / `export`)](#t18-es-modules-import--export)
  - [T1.9 Promises](#t19-promises)
  - [T1.10 `async` / `await`](#t110-async--await)
  - [T1.11 Array methods](#t111-array-methods)
  - [T1.12 Optional chaining `?.`](#t112-optional-chaining-)
  - [T1.13 Nullish coalescing `??`](#t113-nullish-coalescing-)
  - [T1.14 Classes (basics)](#t114-classes-basics)
  - [T1.15 `fetch` and JSON](#t115-fetch-and-json)
  - [T1.16 Truthiness, equality, and `===`](#t116-truthiness-equality-and-)
  - [T1.17 Functions: declarations, expressions, and hoisting](#t117-functions-declarations-expressions-and-hoisting)
  - [T1.18 Values, references and mutation](#t118-values-references-and-mutation)
  - [T1.19 Closures and scope](#t119-closures-and-scope)
  - [T1.20 The event loop](#t120-the-event-loop)
- [TIER 2 — Important (you'll meet these often)](#tier-2--important-youll-meet-these-often)
  - [T2.1 `this` binding rules](#t21-this-binding-rules)
  - [T2.2 Promises in depth: chaining and async error handling](#t22-promises-in-depth-chaining-and-async-error-handling)
  - [T2.3 Promise combinators](#t23-promise-combinators)
  - [T2.4 Error handling patterns](#t24-error-handling-patterns)
  - [T2.5 `Object` helpers and `Object.groupBy` 🆕 New](#t25-object-helpers-and-objectgroupby--new)
  - [T2.6 `Map`, `Set`, `WeakMap`, `WeakSet` and `getOrInsert` 🆕 New](#t26-map-set-weakmap-weakset-and-getorinsert--new)
  - [T2.7 Iterators and `for...of`](#t27-iterators-and-forof)
  - [T2.8 Generators](#t28-generators)
  - [T2.9 Logical assignment operators (`??=`, `||=`, `&&=`)](#t29-logical-assignment-operators---)
  - [T2.10 Numeric separators](#t210-numeric-separators)
  - [T2.11 Private class fields and methods, static members, static blocks](#t211-private-class-fields-and-methods-static-members-static-blocks)
  - [T2.12 `structuredClone`](#t212-structuredclone)
  - [T2.13 Non-mutating array methods (`toSorted`, `toReversed`, `toSpliced`, `with`)](#t213-non-mutating-array-methods-tosorted-toreversed-tospliced-with)
  - [T2.14 `findLast`, `findLastIndex`, `Object.hasOwn`](#t214-findlast-findlastindex-objecthasown)
  - [T2.15 Top-level `await`](#t215-top-level-await)
  - [T2.16 Dynamic `import()`](#t216-dynamic-import)
  - [T2.17 String methods and well-formed strings 🆕 New](#t217-string-methods-and-well-formed-strings--new)
  - [T2.18 The DOM and events from JavaScript](#t218-the-dom-and-events-from-javascript)
  - [T2.19 Modules in depth](#t219-modules-in-depth)
  - [T2.20 Memory management and garbage collection](#t220-memory-management-and-garbage-collection)
- [TIER 3 — Advanced (expert territory)](#tier-3--advanced-expert-territory)
  - [T3.1 Prototypes and the prototype chain](#t31-prototypes-and-the-prototype-chain)
  - [T3.2 Symbols and well-known symbols](#t32-symbols-and-well-known-symbols)
  - [T3.3 Proxy and Reflect](#t33-proxy-and-reflect)
  - [T3.4 Async iterators, `for await...of`, and `Array.fromAsync` 🆕 New](#t34-async-iterators-for-awaitof-and-arrayfromasync--new)
  - [T3.5 Getters, setters, and property descriptors](#t35-getters-setters-and-property-descriptors)
  - [T3.6 Immutability: `Object.freeze`, `seal`, `preventExtensions`](#t36-immutability-objectfreeze-seal-preventextensions)
  - [T3.7 `WeakRef` and `FinalizationRegistry`](#t37-weakref-and-finalizationregistry)
  - [T3.8 Tagged templates](#t38-tagged-templates)
  - [T3.9 Regular expression features](#t39-regular-expression-features)
  - [T3.10 Intl APIs](#t310-intl-apis)
  - [T3.11 BigInt](#t311-bigint)
  - [T3.12 Labeled statements](#t312-labeled-statements)
  - [T3.13 Error `cause`, `AggregateError`, and `Error.isError` 🆕 New](#t313-error-cause-aggregateerror-and-erroriserror--new)
  - [T3.14 `Promise.withResolvers` and `Promise.try` 🆕 New](#t314-promisewithresolvers-and-promisetry--new)
  - [T3.15 Set methods 🆕 New](#t315-set-methods--new)
  - [T3.16 Iterator helpers 🆕 New](#t316-iterator-helpers--new)
  - [T3.17 JSON modules, import attributes, and `JSON.parse` source text 🆕 New](#t317-json-modules-import-attributes-and-jsonparse-source-text--new)
  - [T3.18 Explicit resource management: `using` and `await using` 🆕 New](#t318-explicit-resource-management-using-and-await-using--new)
  - [T3.19 Typed arrays, `ArrayBuffer`, `Float16Array`, and base64 🆕 New](#t319-typed-arrays-arraybuffer-float16array-and-base64--new)
  - [T3.20 Temporal 🆕 New](#t320-temporal--new)
  - [T3.21 `Atomics` and `SharedArrayBuffer`](#t321-atomics-and-sharedarraybuffer)
  - [T3.22 Other small but useful items](#t322-other-small-but-useful-items)
- [TIER 4 — Old patterns you'll still see, and real gotchas](#tier-4--old-patterns-youll-still-see-and-real-gotchas)
  - [Gotchas worth memorising](#gotchas-worth-memorising)
  - [Proposals still in progress](#proposals-still-in-progress)
- [Working like a senior JavaScript engineer](#working-like-a-senior-javascript-engineer)
  - [How experienced engineers decide](#how-experienced-engineers-decide)
  - [Debugging: a method, not a talent](#debugging-a-method-not-a-talent)
  - [Testing your JavaScript](#testing-your-javascript)
  - [Performance thinking](#performance-thinking)
  - [Accessibility and security start in your JavaScript](#accessibility-and-security-start-in-your-javascript)
  - [Code review red flags](#code-review-red-flags)
  - [Production bugs you will meet](#production-bugs-you-will-meet)
  - [How to keep learning](#how-to-keep-learning)
  - [Practice path: what to build next](#practice-path-what-to-build-next)
- [Interview questions with answers](#interview-questions-with-answers)
- [Exercises](#exercises)
- [Exercise solutions](#exercise-solutions)
- [One-page cheat sheet](#one-page-cheat-sheet)

---

# 1. What JavaScript is, and how it relates to TypeScript and React

## 1.1 The three layers

| Layer | What it is | Who runs it | What it adds |
|---|---|---|---|
| **JavaScript (JS)** | A programming language, standardized as **ECMAScript** (ECMA-262). | Browser engines (V8 in Chrome/Edge, SpiderMonkey in Firefox, JavaScriptCore in Safari), Node.js, Deno, Bun | Behaviour: variables, functions, objects, async, modules. |
| **TypeScript (TS)** | A *superset* of JS that adds **static types**. It is **compiled to JS by erasing the types**; browsers never see TS. | The TypeScript compiler (`tsc`) for checking; `tsc`, Babel, esbuild or SWC to strip types. Node.js can also strip simple type annotations itself. | Catches bugs while you edit, gives autocomplete and safe refactoring. Almost no runtime behaviour of its own (exceptions such as `enum` generate JS). |
| **React** | A **UI library** written in JS. You describe the UI as a function of state; React updates the DOM to match. | Runs *inside* a JS engine — in the browser, or on a server for server rendering | Components, state, declarative rendering, a huge ecosystem. |

Mental model:

```text
React   -> a library you import (written in JS)
TS      -> JS + a type checker (types vanish before the code runs)
JS      -> the language every browser actually executes
```

You cannot understand React without JS, and you cannot use TS well without understanding the JS underneath. That is why this guide comes first: every React hook and every TS type you will write describes **JavaScript values and JavaScript behaviour**.

## 1.2 The same tiny feature in three layers

Let's build "a button that counts its clicks" three times.

### Plain JavaScript (you update the DOM by hand)

```html
<button id="btn">Clicked 0 times</button>
<script type="module">
  let count = 0;
  const btn = document.querySelector('#btn');
  btn.addEventListener('click', () => {
    count += 1;
    btn.textContent = `Clicked ${count} times`; // YOU keep the DOM in sync with `count`
  });
</script>
```

### TypeScript (same code, plus types)

```ts
let count: number = 0;
const btn = document.querySelector<HTMLButtonElement>('#btn');
// btn has type HTMLButtonElement | null  -> TS forces you to handle the null case
btn?.addEventListener('click', () => {
  count += 1;
  btn.textContent = `Clicked ${count} times`;
});

function greet(name: string): string {
  return `Hello, ${name}!`;
}
greet(42); // compile-time error: Argument of type 'number' is not assignable to parameter of type 'string'.
```

After compilation the annotations are erased and the output is the plain JS from the previous example.

### React (declarative; written in TS or JS)

```tsx
import { useState } from 'react';

export function Counter() {
  const [count, setCount] = useState(0);         // state owned by React
  return (
    <button onClick={() => setCount(count + 1)}>
      Clicked {count} times                       {/* React updates the DOM for you */}
    </button>
  );
}
```

### What each layer added

| Concern | Plain JS | TS | React |
|---|---|---|---|
| Where state lives | A variable you manage | Same, but typed | `useState`, managed by React |
| Updating the screen | You call `textContent = ...` | Same | You *describe* the UI; React compares and updates the DOM |
| Catching `greet(42)` | At runtime (maybe never) | At edit/compile time | Same as TS if you use TS |
| Reuse | Functions, modules | + interfaces, generics | Components and hooks |

Rule of thumb: **JS = what the program does; TS = what shape the data must have; React = how the screen reflects the data.**

## 1.3 How ECMAScript versions work

- **ECMAScript** is the specification (standard ECMA-262). **JavaScript** is the language that implements it (plus host APIs such as the DOM or Node's `fs`, which are *not* part of ECMAScript).
- The internationalization API (`Intl`) has its own companion spec, **ECMA-402**.
- **TC39** (Technical Committee 39 of Ecma International) evolves the spec. Members are browser vendors, companies and invited experts; meetings happen roughly every two months and the notes are public.
- Every new feature goes through the **proposal process** ([tc39.es/process-document](https://tc39.es/process-document/)):

| Stage | Meaning | What has to be true |
|---|---|---|
| 0 | An idea, not yet considered by the committee | Nothing — anyone can write one. |
| 1 | Under consideration: the committee agrees the *problem* is worth solving | A champion, a problem statement, a rough solution shape, a public repo. |
| 2 | A preferred solution is chosen; details still being refined | High-level API/syntax documented, initial spec text. |
| 2.7 | Approved in principle; being validated | Complete spec text signed off by reviewers and editors. Next: a full Test262 test suite and prototypes. Changes now come only from testing/implementation feedback. |
| 3 | Recommended for implementation | Tests exist. Engines ship it (often behind flags first). Only web-compatibility or production problems can change it. |
| 4 | Finished | Two compatible implementations passing Test262, real shipping experience, and the spec PR approved by the editors. |

- **Editions:** since **ES2015** (once called "ES6") there is **one edition per year**. Around March, the editors take a snapshot of everything that reached Stage 4; Ecma's General Assembly approves it in June. So a feature can be finished (Stage 4) months before the edition that contains it is published — Temporal is exactly in that situation in December 2026.
- **The edition name is mostly a label.** What matters day to day is *engine support*: Chrome, Firefox and Safari usually ship a feature at Stage 3, long before its edition is published.
- **Naming:** say "ES2026", not "ES17". The only numeric name you will still hear is "ES6" for ES2015.

### What is in the latest edition, and what is next

This is the only "version" table in the guide — it tells you what the newest edition added, so you know what "modern" currently means.

| Edition | Feature | Covered in |
|---|---|---|
| **ES2026** (published June 2026) | `Array.fromAsync` | [T3.4](#t34-async-iterators-for-awaitof-and-arrayfromasync--new) |
| | `Error.isError` | [T3.13](#t313-error-cause-aggregateerror-and-erroriserror--new) |
| | `Math.sumPrecise` | [T3.19](#t319-typed-arrays-arraybuffer-float16array-and-base64--new) |
| | `Uint8Array` base64/hex (`toBase64`, `fromBase64`, `toHex`, `fromHex`) | [T3.19](#t319-typed-arrays-arraybuffer-float16array-and-base64--new) |
| | `Iterator.concat` | [T3.16](#t316-iterator-helpers--new) |
| | `Map`/`WeakMap` `getOrInsert` and `getOrInsertComputed` ("upsert") | [T2.6](#t26-map-set-weakmap-weakset-and-getorinsert--new) |
| | `JSON.parse` source text access (`context.source`, `JSON.rawJSON`) | [T3.17](#t317-json-modules-import-attributes-and-jsonparse-source-text--new) |
| **ES2025** (June 2025) | Iterator helpers, new `Set` methods, `Promise.try`, `RegExp.escape`, regex modifiers, duplicate named capture groups, import attributes + JSON modules, `Float16Array`/`Math.f16round` | Tier 3 |
| **ES2024** (June 2024) | `Object.groupBy`/`Map.groupBy`, `Promise.withResolvers`, regex `v` flag, resizable and transferable `ArrayBuffer`, well-formed Unicode strings, `Atomics.waitAsync` | Tiers 2–3 |
| **Stage 4, queued for ES2027** | **Temporal**, **explicit resource management** (`using`, `await using`, `DisposableStack`), `Atomics.pause`, iterator `chunks`/`windows`, `Iterator.zip`, iterator `includes` and `join` | [T3.18](#t318-explicit-resource-management-using-and-await-using--new), [T3.20](#t320-temporal--new) |

> **Mentor tip:** ES2026 added **no new syntax** — only standard-library functions. That is typical of recent years: the language core is stable, and growth happens in the library. The big new *syntax* you will learn here (`using`) comes with ES2027.

## 1.4 Checking support, transpiling, polyfills

Where to look before you use something new:

- **MDN Web Docs** (developer.mozilla.org) — every API page ends with a "Browser compatibility" table (this data also covers Node.js and Deno).
- **caniuse.com** — the same data plus the share of real users each browser version has.
- **Node.green** — which ECMAScript features each Node.js version supports.
- **The TC39 proposals repo** (github.com/tc39/proposals) — the current stage of every proposal, plus the *finished proposals* list with the edition each will appear in.

Two techniques make new code run on old engines:

| Technique | What it does | Example tools |
|---|---|---|
| **Transpiling** | Rewrites *new syntax* into older syntax (arrow → `function`, `?.` → conditional checks, `using` → `try/finally`). | Babel, SWC, esbuild, TypeScript's `target` option |
| **Polyfilling** | Adds a *missing built-in* at runtime (e.g. defines `Array.prototype.toSorted` if absent). Cannot add syntax. | `core-js`, standalone polyfills such as `temporal-polyfill` |

**Example** — the same file before and after a transpiler targeting an old engine:

```js
// input
const city = user?.address?.city ?? 'unknown';
```

```js
// output: roughly what a transpiler emits for an engine without ?. and ??
var _user$address, _ref;
var city = (_ref = user === null || user === void 0 ? void 0 :
  (_user$address = user.address) === null || _user$address === void 0 ? void 0 :
  _user$address.city) !== null && _ref !== void 0 ? _ref : 'unknown';
```

**How it works.** A `browserslist` entry in `package.json` (for example `"> 0.5%, last 2 versions, not dead"`) declares which browsers you support. Babel/SWC/esbuild read it and transform only what those browsers lack; `core-js` injects only the polyfills they need. Vite targets "widely available" modern browsers by default, so in a new project most of this is invisible.

**Pitfalls.**
- You can transpile *syntax* but only polyfill *library functions*. Some features cannot be polyfilled at all: `Proxy`, true private `#fields` semantics in very old engines, `WeakRef`, and new regex flags.
- Transpiled output is bigger and slower than native code — another reason to set realistic browser targets instead of supporting everything.

> **Mentor tip:** in 2026, most apps target the last couple of versions of evergreen browsers, so you can use everything in Tiers 1 and 2 natively. For anything marked 🆕 New, look at MDN's compatibility table before you ship it.

## 1.5 How a JavaScript engine runs your code (the 2-minute version)

You will reason better about performance, hoisting and closures if you know roughly what the engine does.

```text
source text
   │  parse
   ▼
AST (abstract syntax tree) ──► early errors (SyntaxError before ANY code runs)
   │  compile to bytecode
   ▼
interpreter (V8: Ignition) ──► runs immediately, collects type feedback
   │  "hot" functions
   ▼
optimizing JIT compilers (V8: Sparkplug, Maglev, TurboFan) ──► fast machine code
   │  if an assumption breaks (e.g. a variable suddenly holds a string)
   ▼
deoptimize back to bytecode
```

What this means for you:

- **Syntax errors are all-or-nothing.** One `SyntaxError` anywhere in a file means *none* of the file runs. A `TypeError` happens at run time, only when that line executes.
- **Hoisting is a consequence of parsing.** The engine scans a scope's declarations before it runs the scope, so it already knows every `function`, `let`, `const` and `class` name in it (see [T1.1](#t11-let-and-const-block-scope) and [T1.17](#t117-functions-declarations-expressions-and-hoisting)).
- **Consistent object shapes are fast.** Engines give objects with the same properties added in the same order a shared hidden "shape", which makes property access fast. Adding and deleting properties at random makes code slower. Write constructors and object literals that always create the same fields.
- **The engine runs on one thread** (per page or per worker), driven by the event loop ([T1.20](#t120-the-event-loop)).

---

# TIER 1 — Must know (you'll use these every day)

## T1.1 `let` and `const`, block scope

**Purpose.** `var` is function-scoped, hoisted with the value `undefined`, and can be re-declared — a recipe for bugs. `let` and `const` are **block-scoped**: they exist only inside the nearest `{ }`.

**Example.**

```js
for (let j = 0; j < 3; j++) { /* ... */ }
// console.log(j);       // ReferenceError: j is not defined

if (true) {
  const inner = 'only here';
}
// console.log(inner);   // ReferenceError

const API_URL = 'https://example.com';
// API_URL = 'x';        // TypeError: Assignment to constant variable.
const user = { name: 'Ada' };
user.name = 'Grace';     // allowed: const protects the *binding*, not the object
console.log(user.name);  // → Grace
```

**How it works.** Every block creates a new *lexical environment* (a table of names → values). When the engine enters a scope it already knows all `let`/`const`/`class` names declared in it, but they stay **uninitialized** until their declaration line runs. The span between "scope entered" and "declaration executed" is the **Temporal Dead Zone (TDZ)**; touching the name in that span throws.

```js
function demo() {
  // TDZ for `a` starts here
  // console.log(a);     // ReferenceError: Cannot access 'a' before initialization
  let a = 1;             // TDZ ends
  return a;
}
console.log(demo());     // → 1
```

The TDZ even applies to shadowing: inside a block that declares its own `x`, the outer `x` is no longer visible.

```js
const x = 'outer';
{
  // console.log(x);     // ReferenceError — the inner x shadows the outer one and is in its TDZ
  const x = 'inner';
  console.log(x);        // → inner
}
```

**Pitfalls.**
- `const` does not make objects immutable (use `Object.freeze`, [T3.6](#t36-immutability-objectfreeze-seal-preventextensions)).
- `let` in a `for` loop header creates a **fresh binding per iteration**, which matters for closures ([T1.19](#t119-closures-and-scope)).
- Top-level `let`/`const` in a classic script are global but do **not** become properties of `window` (unlike `var`).

**Mentor tip.** Default to `const`. Switch to `let` only when you truly reassign (counters, accumulators). Never write `var` in new code. Code where most bindings are `const` is easier to read, because the reader knows the name means the same thing everywhere.

---

## T1.2 Arrow functions

**Purpose.** Shorter function syntax and a **lexical `this`** — no more `var self = this`.

**Example.**

```js
const doubled = [1, 2, 3].map(n => n * 2);     // → [2, 4, 6]
const add = (a, b) => a + b;                    // expression body: implicit return
const makeUser = name => ({ name });            // wrap an object literal in ( )
const log = () => { console.log('hi'); };       // block body: needs an explicit return
console.log(add(2, 3), makeUser('Ada'));        // → 5 { name: 'Ada' }
```

Lexical `this` in practice:

```js
class Timer {
  seconds = 0;
  start() {
    // the arrow has no own `this`, so it uses start()'s `this`: the Timer instance
    this.id = setInterval(() => { this.seconds++; }, 1000);
  }
  stop() { clearInterval(this.id); }
}
```

**How it works.** An arrow function has **no own `this`, `arguments`, `super`, or `new.target`**. When you use them inside an arrow, the engine looks them up in the surrounding scope, exactly like any other variable. Arrows also have no `prototype` property and cannot be called with `new`.

**Pitfalls.**
- Don't use arrows as object methods that need the object as `this`:

```js
const counter = {
  count: 0,
  incBad: () => { this.count++; },   // `this` is the module's `this` (undefined) — TypeError when called
  incGood() { this.count++; },       // method shorthand: `this` is counter
};
counter.incGood();
console.log(counter.count);          // → 1
```

- `() => { a: 1 }` is a block containing a *label* `a`, so it returns `undefined`. Write `() => ({ a: 1 })`.
- Arrows can't be constructors or generators (`function*`).

**Mentor tip.** Use arrows for callbacks and small helpers. Use `function` declarations for top-level named functions: they are hoisted, their name shows clearly in stack traces, and they read like a table of contents.

---

## T1.3 Template literals

**Purpose.** Replace string concatenation; allow multi-line strings and embedded expressions.

**Example.**

```js
const name = 'World', n = 3;
const msg = `Hello, ${name}! You have ${n} items (${n * 2} halves).`;
console.log(msg); // → Hello, World! You have 3 items (6 halves).

const html = `
  <ul>
    <li>${name}</li>
  </ul>`;          // real newlines are kept
console.log(html.split('\n').length); // → 4

const price = 9.5;
console.log(`Total: ${price > 5 ? 'big' : 'small'} order, $${price.toFixed(2)}`);
// → Total: big order, $9.50
```

**How it works.** `${expr}` evaluates any expression and converts the result to a string (like `String(value)`, except that a Symbol throws). Template literals are also the basis for *tagged templates* ([T3.8](#t38-tagged-templates)), where a function receives the string pieces and the values separately.

**Pitfalls.**
- Never build HTML or SQL from untrusted input with plain template literals: that is how XSS and SQL injection happen. Use `textContent`, a framework, or a tagged template that escapes.
- `${obj}` prints `[object Object]`; use `JSON.stringify(obj)` when debugging.
- Leading indentation inside a multi-line template is part of the string.

**Mentor tip.** When a template literal holds logic (nested ternaries, loops), move that logic into a variable or a small function first. Templates are for *formatting*, not for computing.

---

## T1.4 Destructuring

**Purpose.** Pull values out of arrays and objects into variables in one statement.

**Example.**

```js
const [a, b = 10, ...others] = [1, undefined, 3, 4];
console.log(a, b, others);             // → 1 10 [ 3, 4 ]

const user = { id: 7, name: 'Ada', address: { city: 'London' } };
const { id, name: userName, address: { city }, role = 'guest' } = user;
console.log(id, userName, city, role); // → 7 Ada London guest

// in parameters (with a default for the whole object)
function show({ name, age = 18 } = {}) { return `${name} (${age})`; }
console.log(show({ name: 'Ada' }));    // → Ada (18)
console.log(show());                   // → undefined (18)

// swap without a temporary variable
let x = 1, y = 2;
[x, y] = [y, x];
console.log(x, y);                     // → 2 1

// skip items, and destructure in loops
const [, second] = ['a', 'b', 'c'];
console.log(second);                   // → b
for (const [key, value] of Object.entries({ a: 1, b: 2 })) console.log(key, value);
// → a 1
// → b 2
```

**How it works.** The left side is a *pattern* that mirrors the shape of the value. Array patterns use the **iteration protocol** (so they work on any iterable: strings, Sets, Maps, generators); object patterns simply read properties. Defaults apply only when the value is **`undefined`** — not `null`.

```js
const { v = 'default' } = { v: null };
console.log(v);                        // → null   (null is a real value)
const [first, ...rest] = 'hey';        // strings are iterable
console.log(first, rest);              // → h [ 'e', 'y' ]
```

**Pitfalls.**
- Destructuring `null` or `undefined` throws: `const { a } = null` → `TypeError`. That's why parameter patterns often get `= {}`.
- A statement that starts with `{` is parsed as a block, so assignment without a declaration needs parentheses: `({ a } = obj);`.
- `{ old: newName }` means *rename* — not a type annotation like in TS. In TS you write `{ old: newName }: { old: string }`.
- Deep patterns throw if an intermediate level is missing: `const { address: { city } } = {}` throws.

**Mentor tip.** Destructure function parameters to make APIs self-documenting — that is exactly how React components read props: `function Card({ title, children })`. Keep patterns shallow (one or two levels); deeper patterns are hard to read and fragile.

---

## T1.5 Default parameters

**Purpose.** Give parameters fallback values without `x = x || 'default'` boilerplate (which wrongly replaces `0` and `''`).

**Example.**

```js
function greet2(name = 'friend', punct = name.length > 3 ? '!' : '.') {
  return `Hi ${name}${punct}`;
}
console.log(greet2());           // → Hi friend!
console.log(greet2(''));         // → Hi .        ('' is a real value)
console.log(greet2(undefined));  // → Hi friend!  (undefined triggers the default)

function hello(name = 'friend') { return `Hi ${name}`; }
console.log(hello(null));        // → Hi null     (null does NOT trigger the default)
// greet2(null) would even throw: name is null, so the default for punct reads null.length → TypeError

function addItem(item, list = []) { list.push(item); return list; }
console.log(addItem(1), addItem(2)); // → [ 1 ] [ 2 ]   (a fresh array on every call)
```

**How it works.** Defaults are evaluated **at call time**, left to right, in their own scope, so a later default can use an earlier parameter. The default expression only runs when the argument is `undefined`.

A neat trick that follows from this — required parameters:

```js
const required = name => { throw new TypeError(`${name} is required`); };
function connect(url = required('url')) { return url; }
try { connect(); } catch (e) { console.log(e.message); } // → url is required
```

**Pitfalls.**
- `null` does not trigger a default (use `??` inside the function if `null` should also fall back).
- A function's `.length` counts only parameters *before* the first one with a default — this affects tools like `curry`.

**Mentor tip.** For more than two or three optional parameters, take one options object with defaults instead: `function fetchUsers({ page = 1, pageSize = 20, sort = 'name' } = {})`. Call sites become readable (`fetchUsers({ sort: 'age' })`) and argument order stops mattering.

---

## T1.6 Rest and spread

**Purpose.** The same `...` either **collects** many values into one (rest) or **expands** one value into many (spread).

**Example.**

```js
// REST: collect remaining arguments into a real array
function sum(...nums) { return nums.reduce((a, b) => a + b, 0); }
console.log(sum(1, 2, 3));               // → 6

// SPREAD: expand an iterable into elements / arguments
const a = [1, 2], b = [3];
const merged = [...a, ...b, 4];          // → [1, 2, 3, 4]
console.log(Math.max(...merged));        // → 4

// objects: later keys win
const base = { a: 1, b: 2 };
const next = { ...base, b: 99, c: 3 };   // → { a: 1, b: 99, c: 3 }
const { a: _dropped, ...restObj } = base;
console.log(next, restObj);              // → { a: 1, b: 99, c: 3 } { b: 2 }

// conditional properties
const isAdmin = false;
const userDoc = { name: 'Ada', ...(isAdmin && { role: 'admin' }) };
console.log(userDoc);                    // → { name: 'Ada' }   (spreading false adds nothing)
```

**How it works.** Array spread uses the **iteration protocol** (`[...new Set(x)]`, `[...'abc']`, `[...map]`). Object spread copies **own enumerable** properties (including symbols) with plain assignment semantics — getters are *invoked* and their values copied; setters on the target are not triggered. Both create **shallow** copies.

```js
const original = { nested: { n: 1 } };
const copy = { ...original };
copy.nested.n = 2;
console.log(original.nested.n);          // → 2   (nested objects are shared!)
```

**Pitfalls.**
- Shallow only: use `structuredClone` for deep copies ([T2.12](#t212-structuredclone)).
- Rest must be the last element/parameter.
- Spreading a huge array into a call (`Math.max(...bigArray)` with millions of items) can exceed the engine's argument limit; use `reduce` or a loop instead.
- Object spread drops the prototype: `{ ...new Date() }` is `{}`.

**Mentor tip.** `{ ...state, count: state.count + 1 }` and `[...items, newItem]` are *the* immutable-update idioms in React and Redux. Learn to read them at a glance.

---

## T1.7 Shorthand and computed property names, method shorthand

**Purpose.** Less repetition when building objects, and keys that are computed at run time.

**Example.**

```js
const name = 'Ada', age = 30;
const field = 'email';
const person = {
  name, age,                              // shorthand for name: name, age: age
  greet() { return `Hi ${this.name}`; },  // method shorthand
  ['id_' + 42]: true,                     // computed key
  [field]: 'ada@example.com',             // key from a variable
  [`${field}Verified`]: false,
};
console.log(person.id_42, person.email, person.emailVerified); // → true ada@example.com false
console.log(person.greet());                                    // → Hi Ada
```

A common use: a single change handler for many form fields.

```js
let form = { first: '', last: '' };
function onChange(fieldName, value) {
  form = { ...form, [fieldName]: value };  // computed key + spread
}
onChange('first', 'Ada');
console.log(form);                          // → { first: 'Ada', last: '' }
```

**How it works.** Computed keys are evaluated and converted to strings (or kept as symbols) when the literal is evaluated. Method shorthand creates a *method* — it can use `super` and is not constructible — which is slightly different from `greet: function () {}`.

**Pitfalls.** Computed keys that evaluate to objects become `'[object Object]'`, so two different objects collide on the same key. Use a `Map` for object keys.

**Mentor tip.** Shorthand is so common that long-hand `{ name: name }` now looks like a code smell. Let your formatter and linter (`object-shorthand` rule) enforce it.

---

## T1.8 ES Modules (`import` / `export`)

**Purpose.** Before modules, files shared code through global variables and careful `<script>` ordering, then through CommonJS (`require`, Node) or AMD. **ES modules (ESM)** are the standard, statically analyzable module system that browsers and Node both understand.

**Example.**

```js
// math.js
export const PI = 3.14159;
export function area(r) { return PI * r * r; }
export default class Circle {}                 // at most one default export per module

// app.js
import Circle, { PI, area as circleArea } from './math.js';
import * as math from './math.js';              // namespace object: math.PI, math.area
console.log(circleArea(2));                     // → 12.56636

// re-exporting (an "index" / barrel file)
export { area } from './math.js';
export * from './strings.js';
```

```html
<!-- modules are deferred and in strict mode by default -->
<script type="module" src="app.js"></script>
```

**How it works.**
- `import`/`export` are **static**: they must appear at the top level and are resolved *before* any code runs. This lets bundlers build the dependency graph and **tree-shake** (drop unused exports).
- Imports are **live, read-only bindings** — you see the exporter's current value, but cannot assign to it.
- Each module is evaluated **once** and cached; every importer gets the same instance. Each module has its own top-level scope (no accidental globals) and runs in strict mode.
- In browsers, the module specifier must be a URL or relative path (`./math.js`), or a name mapped by an import map. In Node, use `.mjs` or `"type": "module"` in `package.json`; relative imports need the file extension.

The module lifecycle in depth (cycles, CommonJS interop) is in [T2.19](#t219-modules-in-depth).

**Pitfalls.**
- Forgetting the `.js` extension in native browser/Node imports (bundlers hide this mistake).
- Circular imports can expose a binding before it is initialized (TDZ error).
- Mixing CommonJS and ESM in Node: `require()` of an ES module only works for modules without top-level `await` (supported in current Node LTS), and `import` of CommonJS gives you `module.exports` as the default export.

**Mentor tip.** Prefer **named exports**. They are refactor-friendly (renames are caught), autocomplete better, and tree-shake more reliably. Use a default export only when a framework expects one (some routers and lazy-loading APIs do).

---

## T1.9 Promises

**Purpose.** Callbacks nest into "callback hell" and have no standard way to pass errors along. A **Promise** is an object that represents a value that will exist later. It is *pending*, then becomes either *fulfilled* (with a value) or *rejected* (with a reason). Once settled it never changes again.

**Example.**

```js
const wait = ms => new Promise(resolve => setTimeout(resolve, ms));

// fake API helpers so the example runs anywhere
const getUser = async id => ({ id, name: 'Ada' });
const getPosts = async userId => [{ id: 1, userId }, { id: 2, userId }];

getUser(1)
  .then(user => getPosts(user.id))   // returning a promise "flattens" the chain
  .then(posts => console.log(posts.length))
  .catch(err => console.error('failed', err))
  .finally(() => console.log('done'));
// → 2
// → done

// wrapping a callback API in a promise ("promisifying")
function readFileAsText(file) {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();        // browser API
    reader.onload = () => resolve(reader.result);
    reader.onerror = () => reject(reader.error);
    reader.readAsText(file);
  });
}
```

**How it works.**
- `new Promise(executor)` runs `executor` **synchronously**, handing it `resolve` and `reject`. Only the *first* call to either one counts.
- `.then(onFulfilled, onRejected)` registers callbacks and **returns a new promise**, which settles with whatever the callback returns (or rejects if it throws). That is why chains work.
- If a callback returns a promise (or any "thenable"), the new promise *adopts* its state — this is the flattening.
- Callbacks always run **asynchronously, as microtasks**, even if the promise is already settled ([T1.20](#t120-the-event-loop)).

```text
getUser(1) ──then──► P2 ──then──► P3 ──catch──► P4 ──finally──► P5
   each arrow = a new promise; an error skips forward to the next rejection handler
```

**Pitfalls.**
- Forgetting to `return` inside `.then` breaks the chain: the next `.then` receives `undefined` immediately instead of waiting.
- An unhandled rejection terminates the Node.js process (the default since Node 15) and logs an error in browsers. Always end a chain with `.catch`, or `await` it inside `try`.
- `new Promise(async (resolve) => { ... })` is an anti-pattern: errors thrown after an `await` inside the executor are lost. Just write an `async` function.

**Mentor tip.** In application code you rarely write `new Promise` yourself — only when wrapping a callback or event API (timers, `FileReader`, old Node APIs). Everything else should be `async`/`await`.

---

## T1.10 `async` / `await`

**Purpose.** Write promise-based code that *reads* like synchronous code, with normal `try/catch` for errors.

**Example.**

```js
const delay = (ms, value) => new Promise(r => setTimeout(() => r(value), ms));
const getUser = id => delay(50, { id, name: 'Ada' });
const getPosts = id => delay(100, ['post1', 'post2']);
const getFriends = id => delay(100, ['Grace']);

async function loadDashboard(id) {
  try {
    const user = await getUser(id);       // pauses THIS function, not the thread
    const [posts, friends] = await Promise.all([getPosts(user.id), getFriends(user.id)]); // parallel
    return { user, posts, friends };       // an async function always returns a promise
  } catch (err) {
    console.error('dashboard failed', err);
    throw err;                             // re-throw so the caller knows
  }
}
console.log(await loadDashboard(1));
// → { user: { id: 1, name: 'Ada' }, posts: [ 'post1', 'post2' ], friends: [ 'Grace' ] }
```

**How it works.**
- An `async` function always returns a promise: a `return v` fulfils it with `v`; a `throw` rejects it.
- `await p` converts `p` to a promise, **suspends** the function, and returns control to the caller. When `p` settles, the rest of the function is scheduled as a **microtask**. While suspended, the thread is free to do other work.
- Under the hood, the engine turns the function into a state machine — conceptually the same as a generator that yields promises (that is how async/await was implemented in transpilers).

Sequential vs parallel timing:

```text
await a(); await b();            a ████████
                                 b          ████████        total ≈ a + b

await Promise.all([a(), b()])    a ████████
                                 b ████████                 total ≈ max(a, b)
```

**Pitfalls.**
- **Accidental sequential awaits**: `await a(); await b();` runs one after the other. If they are independent, start both, then await: `await Promise.all([a(), b()])`.
- `array.forEach(async x => { await ... })` does **not** wait — `forEach` ignores the returned promises. Use `for...of` with `await` (sequential) or `await Promise.all(arr.map(async x => ...))` (parallel).
- `return await` matters inside `try`: `return promise` (without `await`) inside `try` means a rejection skips your `catch`.
- `await` outside an async function is a `SyntaxError`, except at the top level of a module ([T2.15](#t215-top-level-await)).

**Mentor tip.** Default to `async`/`await` for everything asynchronous, and reach for `Promise.all` the moment you see two `await`s that don't depend on each other. Spotting accidental waterfalls is one of the cheapest performance wins in frontend code.

---

## T1.11 Array methods

**Purpose.** Express *what* you want from a list (transform, filter, summarize) instead of writing index loops by hand.

| Method | Returns | Use for |
|---|---|---|
| `map(fn)` | new array, same length | transform each item |
| `filter(fn)` | new array | keep matching items |
| `reduce(fn, init)` | single value | fold into anything (sum, object, map) |
| `forEach(fn)` | `undefined` | side effects only |
| `find(fn)` / `findIndex(fn)` | first match / its index (`undefined` / `-1`) | locate one item |
| `some(fn)` / `every(fn)` | boolean | does any / do all match |
| `includes(x)` | boolean | membership (handles `NaN`) |
| `flat(depth)` / `flatMap(fn)` | new array | flatten / map-then-flatten-one-level |
| `at(i)` | element (negative index counts from the end) | last item etc. |
| `Array.from(iterable, mapFn)` | new array | convert iterables / array-likes |

**Example.**

```js
const orders = [
  { id: 1, total: 20, paid: true,  tags: ['a', 'b'] },
  { id: 2, total: 50, paid: false, tags: ['b'] },
  { id: 3, total: 30, paid: true,  tags: [] },
];
orders.map(o => o.total);                    // → [20, 50, 30]
orders.filter(o => o.paid).map(o => o.id);   // → [1, 3]
orders.find(o => o.total > 25).id;           // → 2
orders.some(o => !o.paid);                   // → true
orders.every(o => o.total > 10);             // → true
orders.reduce((sum, o) => sum + o.total, 0); // → 100
orders.flatMap(o => o.tags);                 // → ['a', 'b', 'b']
[1, [2, [3, [4]]]].flat(Infinity);           // → [1, 2, 3, 4]
[NaN].includes(NaN);                         // → true
[NaN].indexOf(NaN);                          // → -1
orders.at(-1).id;                            // → 3
Array.from({ length: 3 }, (_, i) => i * i);  // → [0, 1, 4]

// a realistic chain: total of paid orders, formatted
const paidTotal = orders
  .filter(o => o.paid)
  .reduce((sum, o) => sum + o.total, 0);
console.log(`Paid: $${paidTotal}`);          // → Paid: $50
```

**How it works.** These methods call your callback with `(item, index, array)`. `map`/`filter`/`flatMap`/`slice`/`concat` return **new arrays** and never mutate. `push`, `pop`, `shift`, `unshift`, `splice`, `sort`, `reverse`, `fill` and `copyWithin` **mutate in place** (see [T2.13](#t213-non-mutating-array-methods-tosorted-toreversed-tospliced-with) for copying versions). Iteration methods skip *holes* in sparse arrays (`[1, , 3]`) — another reason to avoid sparse arrays.

**Pitfalls.**
- `sort()` with no comparator converts items to **strings**: `[10, 2, 1].sort()` → `[1, 10, 2]`. Always pass `(a, b) => a - b` for numbers, or `a.localeCompare(b)` for text.
- `reduce` on an empty array without an initial value throws `TypeError`. Always pass the initial value.
- `['1', '2', '3'].map(parseInt)` → `[1, NaN, NaN]`, because `map` passes the index as `parseInt`'s radix. Use `.map(Number)` or `.map(s => parseInt(s, 10))`.
- Don't use `map` just for side effects; use `forEach` or `for...of`.

**Mentor tip.** A chain of `filter` → `map` → `reduce` is perfectly fine for UI-sized data (hundreds or thousands of items). Only rewrite it as a single loop when a profiler proves it matters. Readability first.

---

## T1.12 Optional chaining `?.`

**Purpose.** Read deep properties, call methods, or index into values that might be `null`/`undefined` — without a chain of `&&` checks.

**Example.**

```js
const user = { name: 'Ada', address: null, getName() { return this.name; } };
const list = null;

console.log(user?.address?.city);  // → undefined   (stops at address === null)
console.log(user.getName?.());     // → Ada          (call only if the method exists)
console.log(user.getAge?.());      // → undefined
console.log(list?.[0]);            // → undefined    (optional index)

// before ?. you wrote:
const cityOld = user && user.address && user.address.city;
```

**How it works.** If the value to the left of `?.` is `null` or `undefined`, the **whole rest of the chain** short-circuits to `undefined` — later property reads, calls and even side effects in arguments are skipped:

```js
let calls = 0;
const nothing = null;
nothing?.method(calls++);
console.log(calls);                // → 0   (the argument was never evaluated)
```

**Pitfalls.**
- It only guards `null`/`undefined`, not other falsy values or wrong types: `(5)?.foo.bar` still throws because `5.foo` is `undefined`.
- You can't assign through it: `user?.name = 'x'` is a `SyntaxError`.
- Overuse hides bugs. If a field *must* exist, let the code throw so you find out early.

**Mentor tip.** Use `?.` at system boundaries — API responses, optional config, DOM lookups — and not everywhere inside your own well-typed code. With TypeScript, the type checker tells you exactly where `?.` is needed.

---

## T1.13 Nullish coalescing `??`

**Purpose.** Provide a fallback **only** for `null`/`undefined`, unlike `||`, which also replaces valid values like `0`, `''` and `false`.

**Example.**

```js
const config = { port: 0, title: '', debug: false };

console.log(config.port || 3000);   // → 3000   wrong! 0 was a valid port
console.log(config.port ?? 3000);   // → 0      correct
console.log(config.title ?? 'Untitled'); // → '' (empty string kept)
console.log(config.missing ?? 'fallback'); // → fallback
console.log(null ?? 'x', undefined ?? 'y', false ?? 'z'); // → x y false
```

**How it works.** `a ?? b` evaluates `a`; if it is `null` or `undefined`, it evaluates and returns `b`, otherwise it returns `a` — `b` is never evaluated otherwise (short-circuit). Its sibling `??=` assigns only when the target is nullish ([T2.9](#t29-logical-assignment-operators---)).

**Pitfalls.** Mixing `??` with `||` or `&&` without parentheses is a `SyntaxError`: `a ?? b || c` must be written `(a ?? b) || c`. The language forces you to be explicit about precedence.

**Mentor tip.** Rule of thumb: use `??` for *defaults* (config, props, API fields), and `||` only when you really mean "any falsy value should be replaced" (for example, an empty search string should show "All").

---

## T1.14 Classes (basics)

**Purpose.** A clear syntax for constructor + shared methods + inheritance, replacing hand-written prototype code.

**Example.**

```js
class Animal {
  constructor(name) { this.name = name; }
  speak() { return `${this.name} makes a sound`; }
  static create(name) { return new this(name); } // `this` here is the class itself
  get label() { return `Animal:${this.name}`; }
}

class Dog extends Animal {
  constructor(name, breed) {
    super(name);                 // must call super() before touching `this`
    this.breed = breed;
  }
  speak() { return `${super.speak()} - Woof`; }
}

const d = Dog.create('Rex');     // static methods are inherited too; `this` is Dog
console.log(d.speak());          // → Rex makes a sound - Woof
console.log(d.label);            // → Animal:Rex
console.log(d instanceof Dog, d instanceof Animal); // → true true
console.log(typeof Animal);      // → function
```

**How it works.** Classes are **syntax over prototypes** ([T3.1](#t31-prototypes-and-the-prototype-chain)): methods are stored once on `Animal.prototype` and shared by every instance; `extends` links `Dog.prototype` to `Animal.prototype` *and* `Dog` to `Animal` (so statics inherit). Differences from old constructor functions: class bodies are always strict mode, classes are not hoisted the way function declarations are (they have a TDZ), methods are non-enumerable, and calling a class without `new` throws.

**Pitfalls.**
- Passing a method as a callback loses `this`: `button.addEventListener('click', obj.handle)` calls `handle` with `this` set to the button. Bind it, wrap it in an arrow, or use an arrow class field ([T2.1](#t21-this-binding-rules)).
- In a subclass constructor, using `this` before `super()` throws `ReferenceError`.
- Deep inheritance hierarchies get brittle quickly; prefer composition.

**Mentor tip.** Modern React uses function components, but classes still matter: custom `Error` subclasses, Web Components, many libraries, data structures, and interviews. Know them well, and keep hierarchies one level deep.

---

## T1.15 `fetch` and JSON

**Purpose.** `fetch` is the standard, promise-based HTTP API (browsers, Node 18+, Deno, Bun). JSON is the standard data format of the web.

**Example.**

```js
async function getTodos() {
  const res = await fetch('https://jsonplaceholder.typicode.com/todos?_limit=2');
  if (!res.ok) throw new Error(`HTTP ${res.status}`); // fetch does NOT reject on 404/500!
  return res.json();                                  // reads + parses the body (a promise)
}

// POST with JSON
async function createItem(title) {
  const res = await fetch('/api/items', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ title }),
  });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  return res.json();
}
```

JSON round-tripping:

```js
JSON.stringify({ a: 1, d: new Date(0), u: undefined, f() {} });
// → '{"a":1,"d":"1970-01-01T00:00:00.000Z"}'   (undefined and functions dropped, Date → string)
JSON.stringify([undefined, () => {}]);   // → '[null,null]'  (in arrays they become null)
JSON.stringify({ a: 1, b: [1, 2] }, null, 2).split('\n').length; // → 7 (pretty-printed)
JSON.parse('{"a":1}');                   // → { a: 1 }
JSON.parse('{"d":"2026-12-23"}', (key, value) => key === 'd' ? new Date(value) : value).d instanceof Date;
// → true   (a "reviver" restores types)
```

Cancelling and timeouts:

```js
const ctrl = new AbortController();
const pending = fetch('https://example.com/slow', { signal: ctrl.signal });
pending.catch(err => console.log(err.name));    // always handle the rejection
ctrl.abort();                                   // → AbortError

// or simply: time out after 5 seconds
// await fetch(url, { signal: AbortSignal.timeout(5000) });
```

**How it works.** `fetch` returns a promise that resolves as soon as the **response headers** arrive; the body is a stream you read with `.json()`, `.text()`, `.blob()` or by iterating `res.body`. The promise rejects only on **network failure, CORS failure or abort** — an HTTP 404 or 500 is still a successful *transport*, so you must check `res.ok` (true for status 200–299).

**Pitfalls.**
- Not checking `res.ok`.
- A body can be read **once**; call `res.clone()` if you need it twice.
- `JSON.parse` throws `SyntaxError` on bad input — wrap untrusted input in `try/catch`.
- JSON cannot hold `undefined`, `NaN`/`Infinity` (they become `null`), `BigInt` (throws), functions, `Map`/`Set` (become `{}`), or circular references (throws). Dates become strings and do not come back as dates without a reviver.
- Cookies are not sent cross-origin unless you set `credentials: 'include'` and the server allows it.

**Mentor tip.** Wrap `fetch` once in a small `request()` helper that sets headers, checks `res.ok`, parses JSON, and throws a typed error with the status — then use that helper everywhere. Every serious codebase has one (or uses a library like `ky`).

---

## T1.16 Truthiness, equality, and `===`

**Purpose.** Know exactly which values count as `false` in an `if`, and how JavaScript compares values. Bugs here are silent.

**Example.**

**Falsy values (exactly 8):** `false`, `0`, `-0`, `0n`, `''`, `null`, `undefined`, `NaN`. **Everything else is truthy**, including `'0'`, `'false'`, `[]`, `{}` and `function () {}`.

```js
if ([]) console.log('empty array is truthy'); // → empty array is truthy
console.log([] == false);          // → true   (coercion: [] → '' → 0, false → 0)
console.log([] === false);         // → false
console.log(null == undefined);    // → true   (the one accepted use of ==)
console.log(null == 0);            // → false  (null only loosely equals undefined)
console.log(null === undefined);   // → false
console.log(NaN === NaN);          // → false  -> use Number.isNaN(x)
console.log(Number.isNaN('abc'), isNaN('abc')); // → false true  (global isNaN coerces first)
console.log(Object.is(-0, 0), -0 === 0);        // → false true
console.log({} === {});            // → false  (objects compare by reference)
```

**How it works.** There are four equality algorithms in the spec:

| Algorithm | Used by | `NaN` vs `NaN` | `+0` vs `-0` | Coerces types? |
|---|---|---|---|---|
| Loose (`==`) | `==`, `!=` | false | equal | ✅ (complicated rules) |
| Strict (`===`) | `===`, `indexOf`, `switch` | false | equal | ❌ |
| SameValueZero | `includes`, `Map`, `Set` | **equal** | equal | ❌ |
| SameValue | `Object.is` | **equal** | **different** | ❌ |

**Pitfalls.**
- `==` is not even transitive: `'' == 0` and `0 == '0'` are true, but `'' == '0'` is false.
- `if (count)` is false for `0` — a classic bug when `0` is a valid value (React renders a stray `0` for `{count && <Badge/>}`).
- `typeof null === 'object'` — check for null explicitly.

**Mentor tip.** Always use `===`/`!==`. The one deliberate exception is `x == null`, which checks "null or undefined" in one go. `if (arr.length)` and `if (!str)` are fine idioms, as long as you remember `0` and `''` are falsy — that is exactly why `??` exists.

---

## T1.17 Functions: declarations, expressions, and hoisting

**Purpose.** Functions are the core building block of JS. They are *values* (first-class): you can store them, pass them, return them. Knowing the different ways to create them explains hoisting and many interview questions.

**Example.**

```js
console.log(square(4));            // → 16   (declarations are hoisted with their body)
function square(n) { return n * n; }

// console.log(cube(2));           // ReferenceError (const is in the TDZ)
const cube = function (n) { return n ** 3; };   // function expression
const half = n => n / 2;                         // arrow function expression

// named function expression: the name is visible only inside (good for recursion + stack traces)
const fact = function factorial(n) { return n <= 1 ? 1 : n * factorial(n - 1); };
console.log(fact(5));              // → 120

// functions are values
const ops = { square, cube, half };
const apply = (fn, x) => fn(x);
console.log(apply(ops.cube, 3));   // → 27

// higher-order function: returns a function
const multiplier = factor => n => n * factor;
const triple = multiplier(3);
console.log(triple(5));            // → 15
console.log(square.name, square.length); // → square 1
```

**How it works.** Before a scope runs, the engine registers its declarations:

| Declaration | Hoisted? | Value before the line runs |
|---|---|---|
| `function f() {}` | ✅ | the full function |
| `var x` | ✅ | `undefined` |
| `let` / `const` / `class` | ✅ (name reserved) | none — TDZ, throws |
| `const f = () => {}` | as `const` | none — TDZ, throws |

Functions are objects with properties like `name` and `length` (number of parameters before the first default/rest). Every non-arrow function call creates a new *execution context* with its own `this`, `arguments` and local scope.

**Pitfalls.**
- Function declarations inside blocks (`if (x) { function f() {} }`) have confusing legacy behaviour in sloppy mode. In modules they are block-scoped; still, prefer `const f = ...` inside blocks.
- Relying on hoisting to call functions *before* they are defined is fine for declarations, but code that reads top-down is easier to follow.

**Mentor tip.** A practical style many teams use: `function` declarations for top-level, named units of logic; arrow functions for callbacks and small inline helpers. Higher-order functions (functions that take or return functions) are everywhere in React — hooks, event handlers, `useCallback`, middleware — so get comfortable with `a => b => ...`.

---

## T1.18 Values, references and mutation

**Purpose.** Know what is copied and what is shared when you assign, pass or compare a value. This one idea explains why `const` objects can still change, why spread copies are "shallow", why `{} === {}` is false, and why React and Redux insist on immutable updates.

**Example.**

```js
// Primitives (string, number, bigint, boolean, symbol, null, undefined) behave as independent values
let a = 1;
let b = a;                       // b gets its own 1
b += 1;
console.log(a, b);               // → 1 2

// Objects (including arrays and functions) are reached through a reference
const original = { name: 'Ada', tags: ['x'] };
const alias = original;          // NOT a copy: two names, one object
alias.name = 'Grace';
console.log(original.name);      // → Grace

// Arguments work the same way: the function receives the same object
function addTag(user, tag) { user.tags.push(tag); }   // mutates the caller's object
addTag(original, 'y');
console.log(original.tags);      // → [ 'x', 'y' ]

// ...but reassigning a parameter never changes the caller's variable
function rename(user, name) { user = { ...user, name }; return user; }
const renamed = rename(original, 'Linus');
console.log(original.name, renamed.name);              // → Grace Linus

// Equality compares identity, not content
console.log({ a: 1 } === { a: 1 }, original === alias); // → false true
```

An immutable update creates new objects only along the path that changed:

```js
const state = { user: { name: 'Ada', address: { city: 'London' } }, todos: [{ id: 1 }] };
const next = { ...state, user: { ...state.user, address: { ...state.user.address, city: 'Paris' } } };

console.log(next === state, next.user === state.user, next.todos === state.todos); // → false false true
console.log(state.user.address.city, next.user.address.city);                      // → London Paris
```

**How it works.** A variable is a *binding*: a name that holds a value. Primitive values are immutable (`'abc'.toUpperCase()` returns a new string; nothing can change `'abc'` itself), so copying one can never surprise you. An object lives on the heap, and what the variable holds is a **reference** to it. Assignment, argument passing, `return`, and storing in an array or property all copy the *reference*, never the object.

```text
original ──┐
           ├──► { name: 'Grace', tags: ──► [ 'x', 'y' ] }
alias ─────┘        one object, reachable through two names
```

The precise name for this is **call by sharing**: a function gets its own binding to the same object. It can change the object (the caller sees that), but giving the parameter a new value only rebinds the local name (the caller sees nothing). JavaScript has no "pass by reference" in the C++ sense.

`===` on two objects asks "is this the same object?", which is a single pointer comparison. That is what makes immutable updates useful and not only tidy. In the second example the unchanged branch is reused (`next.todos === state.todos`, called *structural sharing*), so the update costs as much as the depth of the path, not the size of the state. And "did anything change?" becomes one cheap `===` check. React's state comparison, `memo`, and every hook dependency array rely on exactly that check.

**Pitfalls.**
- `const` prevents *reassigning the binding*. It does nothing to stop mutation of the object.
- Spread, `slice`, `Array.from` and `Object.assign` copy one level. Nested objects are still shared ([T1.6](#t16-rest-and-spread)); use `structuredClone` for a deep copy ([T2.12](#t212-structuredclone)).
- `sort`, `reverse`, `splice`, `push` and friends change the array in place, for every piece of code that holds it. `const sorted = scores.sort()` gives you the *same* array back under a second name.
- `Array(3).fill([])` puts **one** array in all three slots; pushing to `grid[0]` changes every row. Create a fresh object per slot: `Array.from({ length: 3 }, () => [])`.
- A module-level "defaults" object handed out to callers gets corrupted by the first caller that mutates it. Hand out copies, or freeze it ([T3.6](#t36-immutability-objectfreeze-seal-preventextensions)).
- Two objects with the same content are different `Map` keys, different `Set` members and different hook dependencies.

**Mentor tip.** Before you change an object, ask "who else holds a reference to this?" If you created it inside the current function, mutate it freely: local mutation is fast and harmless. If it came from outside (a parameter, state, props, a cache, a module constant), treat it as read-only and return a new value. This one habit removes the whole class of "it changed behind my back" bugs, and it is the rule React is built on.

---

## T1.19 Closures and scope

**Purpose.** A **closure** is a function together with the variables of the scope where it was *created*. It lets a function remember data after the outer function has returned. Closures power private state, factories, memoization, event handlers, debouncing — and every React hook.

**Example.**

```js
function makeCounter() {
  let count = 0;                  // private: nothing outside can touch it directly
  return {
    inc: () => ++count,
    get: () => count,
  };
}
const c1 = makeCounter();
const c2 = makeCounter();         // a completely separate `count`
c1.inc(); c1.inc(); c2.inc();
console.log(c1.get(), c2.get());  // → 2 1
```

A realistic one — a function that only runs once and caches its result:

```js
function once(fn) {
  let done = false, result;
  return (...args) => {
    if (!done) { done = true; result = fn(...args); }
    return result;
  };
}
const init = once(() => { console.log('initializing'); return 42; });
console.log(init(), init());
// → initializing
// → 42 42
```

**The classic loop bug:**

```js
for (var i = 0; i < 3; i++) setTimeout(() => console.log('var', i));  // → var 3, var 3, var 3
for (let k = 0; k < 3; k++) setTimeout(() => console.log('let', k));  // → let 0, let 1, let 2
```

**How it works.** When a function is created, it stores a hidden reference (the spec calls it `[[Environment]]`) to the *lexical environment* it was created in. Calling the function creates a new environment whose "outer" pointer is that stored one. Variable lookup walks outward through this chain:

```text
makeCounter() call #1                     makeCounter() call #2
┌─────────────────────┐                   ┌─────────────────────┐
│ count: 2            │◄── inc, get (c1)  │ count: 1            │◄── inc, get (c2)
└──────────┬──────────┘                   └──────────┬──────────┘
           └──────────────┐   ┌───────────────────────┘
                          ▼   ▼
                 ┌──────────────────────┐
                 │ module scope         │  makeCounter, c1, c2 ...
                 └──────────┬───────────┘
                            ▼
                 ┌──────────────────────┐
                 │ global scope         │  console, setTimeout ...
                 └──────────────────────┘
```

Three consequences:
1. Closures capture **variables (bindings), not values**. If the variable changes later, the closure sees the new value.
2. Each call of the outer function creates a **new** environment, so `c1` and `c2` don't share `count`.
3. The environment stays alive as long as any closure references it — that is why `count` survives.

In the loop bug, `var i` is a single binding for the whole function, so all three callbacks see its final value `3`. `let k` in a `for` header gets a **fresh binding per iteration** (the engine copies the value into a new environment each time round).

**Pitfalls.**
- **Memory**: a closure keeps its whole environment reachable. A long-lived event listener that closes over a large array keeps that array alive ([T2.20](#t220-memory-management-and-garbage-collection)).
- **Stale closures**: a callback created during an earlier render captures *that* render's values. In React, an interval set up once sees the initial `count` forever — the root cause of many hook bugs (see the 06 guide).

```js
function setupStale() {
  let count = 0;
  const logLater = () => console.log('count is', count); // captures the binding…
  count = 5;                                             // …so it sees later changes
  return logLater;
}
setupStale()();                   // → count is 5

// But React-style "snapshots" create a NEW binding each render:
function render(count) { return () => console.log('render saw', count); }
const handlers = [render(0), render(1)];
handlers[0]();                    // → render saw 0   (stale: it belongs to render #0)
```

**Mentor tip.** When you read code, ask "which scope was this function *created* in?" — not "where is it called?". That one question answers almost every closure puzzle (and almost every stale-state bug in React).

---

## T1.20 The event loop

**Purpose.** JavaScript runs your code on **one thread**, yet a page can fetch data, run timers and respond to clicks "at the same time". The event loop is the scheduling model that makes this work. Understanding it lets you predict output order, avoid frozen UIs, and reason about `await`.

**Example.**

```js
console.log('1 sync');
setTimeout(() => console.log('6 timeout'), 0);
Promise.resolve()
  .then(() => console.log('3 micro A'))
  .then(() => console.log('5 micro B'));
queueMicrotask(() => console.log('4 micro (queued second)'));
console.log('2 sync');
// → 1 sync
// → 2 sync
// → 3 micro A
// → 4 micro (queued second)
// → 5 micro B
// → 6 timeout
```

Why `5 micro B` comes after `4`: when `3 micro A` runs, it settles the next promise, which only *then* queues `5 micro B` — at the back of the microtask queue, behind `4`.

`await` splits a function in two:

```js
async function a() {
  console.log('a start');
  await null;                     // the rest of a() becomes a microtask
  console.log('a after await');
}
console.log('script start');
a();
console.log('script end');
// → script start
// → a start
// → script end
// → a after await
```

**How it works.** The pieces:

```text
                 ┌──────────────────────────┐
                 │        CALL STACK         │  runs one function frame at a time
                 └─────────────┬────────────┘
                               │ when the stack is empty…
         ┌─────────────────────┴─────────────────────┐
         ▼                                           ▼
┌──────────────────────┐                 ┌──────────────────────────────┐
│   MICROTASK QUEUE    │  drained        │   TASK (MACROTASK) QUEUES     │  ONE task
│ promise reactions    │  COMPLETELY     │ setTimeout / setInterval      │  per turn
│ await continuations  │  after every    │ DOM events (click, input)     │
│ queueMicrotask       │  task           │ network / I/O callbacks       │
│ MutationObserver     │                 │ MessageChannel, postMessage   │
└──────────────────────┘                 └──────────────────────────────┘
         ▲                                           ▲
         │                                           │
   Web APIs / libuv (timers, network, disk) do the waiting on other threads
   and push callbacks into these queues when the work is done.
```

One turn of the browser loop:

```text
1. Take the oldest task from a task queue and run it to completion.
2. Drain the microtask queue — including microtasks queued BY microtasks.
3. If it's time to paint (~every 16.7 ms at 60 Hz):
     run requestAnimationFrame callbacks → style → layout → paint.
4. Go to 1.
```

Your initial script is itself the first task, which is why all synchronous logs come before any microtask.

**Node.js** has the same idea with more structure. Its loop (libuv) cycles through phases — *timers* (`setTimeout`), *pending callbacks*, *poll* (I/O), *check* (`setImmediate`), *close callbacks* — and drains microtasks between callbacks. Node also has `process.nextTick`, whose queue runs **before** promise microtasks:

```js
// tick.cjs — run as CommonJS: node tick.cjs
setTimeout(() => console.log('timeout'), 0);
setImmediate(() => console.log('immediate'));        // Node only
Promise.resolve().then(() => console.log('promise'));
process.nextTick(() => console.log('nextTick'));      // Node only
// → nextTick
// → promise
// → timeout   } the order of these two is NOT guaranteed in the main script
// → immediate } (it depends on process timing); inside an I/O callback,
//               setImmediate always runs first.
```

A subtle twist: run the same code as an ES module (`tick.mjs`) and you get `promise` *before* `nextTick`. ES module evaluation itself runs inside a promise job, so the promise microtask queue is drained before Node gets a chance to process the `nextTick` queue. One more reason not to depend on `nextTick` ordering.

**Pitfalls.**
- **A long synchronous task blocks everything**: no clicks, no rendering, no timers. A 300 ms loop is a 300 ms frozen page.
- **Microtask starvation**: microtasks that keep queuing microtasks prevent rendering and timers forever, because the queue never empties.

```js
// DON'T run this in a browser tab — it freezes the page:
// function loop() { queueMicrotask(loop); } loop();
```

- `setTimeout(fn, 0)` is not "now": it runs after the current task, after all microtasks, and browsers clamp nested timers to at least 4 ms.
- Timers are a *minimum* delay, never a guarantee.

Breaking up long work so the page stays responsive:

```js
async function processInChunks(items, handle, chunkSize = 500) {
  for (let i = 0; i < items.length; i += chunkSize) {
    items.slice(i, i + chunkSize).forEach(handle);
    await new Promise(r => setTimeout(r, 0));   // yield to the loop: rendering and input can happen
  }
}
let processed = 0;
await processInChunks(Array.from({ length: 2000 }, (_, i) => i), () => processed++);
console.log(processed);                          // → 2000
```

**Mentor tip.** Memorize the order **sync → microtasks (all of them) → render → one task → repeat**, and you can answer every "what does this print?" interview question. For CPU-heavy work (parsing big files, image processing), move it to a **Web Worker** — a separate thread with its own event loop — instead of chunking.

---

# TIER 2 — Important (you'll meet these often)

## T2.1 `this` binding rules

**Purpose.** `this` lets one function work with whichever object it is called on. It is decided by **how a function is called**, not where it is defined — except for arrow functions, which take `this` from their surrounding scope.

**Example.**

| Call form | `this` inside a regular function |
|---|---|
| `obj.method()` | `obj` (whatever is left of the dot) |
| `fn()` (plain call) | `undefined` in strict mode / modules / classes; the global object in sloppy scripts |
| `new Fn()` | the newly created object |
| `fn.call(x, ...)`, `fn.apply(x, [...])`, `fn.bind(x)` | `x` |
| arrow function | **lexical** — inherited from the enclosing scope, cannot be changed |
| DOM listener `el.addEventListener('click', function () {})` | the element (`event.currentTarget`) |

```js
const user = {
  name: 'Ada',
  regular() { return this?.name; },
  arrow: () => typeof this,       // `this` of the module (undefined), NOT user
  delayed() {
    setTimeout(() => console.log('arrow sees', this.name), 0);   // lexical this = user
  },
};
console.log(user.regular());      // → Ada
console.log(user.arrow());        // → undefined
user.delayed();                   // → arrow sees Ada

const loose = user.regular;       // the method is "detached" from user
console.log(loose());             // → undefined   (plain call: this is undefined)

const bound = user.regular.bind(user);
console.log(bound());             // → Ada

function intro(greeting, punct) { return `${greeting}, ${this.name}${punct}`; }
console.log(intro.call({ name: 'Grace' }, 'Hi', '!'));    // → Hi, Grace!
console.log(intro.apply({ name: 'Linus' }, ['Hey', '?'])); // → Hey, Linus?
```

**How it works.** At every call, the engine computes a *this value* from the call expression. For `a.b.c()`, the reference `a.b.c` has a "base" `a.b`, which becomes `this`. Any operation that turns the reference into a plain value — assigning it to a variable, passing it as an argument, `(0, obj.fn)()` — drops the base, so `this` becomes `undefined`. `bind` creates a new function with `this` permanently fixed (later `call`/`bind` cannot override it, though `new` can). Arrow functions simply have no `this` binding, so the name is looked up like a closure variable.

Precedence, highest first: `new` → `bind` → `call`/`apply` → method call → plain call.

**Pitfalls.**
- Passing methods as callbacks: `setTimeout(obj.method, 0)`, `arr.map(obj.method)`, `el.addEventListener('click', obj.method)` all lose `this`.
- Arrow functions as object methods or prototype methods (they ignore the object).
- In classes, the fix for handlers is an arrow **class field**, which creates one bound function per instance:

```js
class Clicker {
  count = 0;
  handle = () => { this.count++; return this.count; };  // `this` is always the instance
}
const clicker = new Clicker();
const detached = clicker.handle;
console.log(detached(), detached());   // → 1 2
```

**Mentor tip.** If `this` confuses a code path, design it out: closures and plain functions that take their data as parameters never have `this` bugs. That is one big reason React moved from class components to function components.

---

## T2.2 Promises in depth: chaining and async error handling

**Purpose.** Most production bugs in async code are about *errors*: rejections nobody handles, `catch` blocks that never run, failures that silently become `undefined`. This section shows exactly how errors travel through promises and `async` functions.

**Example.**

```js
// 1. A throw anywhere in a chain jumps to the next rejection handler
await Promise.resolve(1)
  .then(v => { throw new Error(`bad ${v}`); })
  .then(() => console.log('skipped'))           // never runs
  .catch(err => { console.log('caught:', err.message); return 'recovered'; })
  .then(v => console.log('after catch:', v));
// → caught: bad 1
// → after catch: recovered

// 2. catch() returns a FULFILLED promise unless it re-throws
const result = await Promise.reject(new Error('x')).catch(() => null);
console.log(result);                              // → null  (error swallowed — be deliberate!)
```

`return` vs `return await` inside `try`:

```js
const fails = async () => { throw new Error('boom'); };

async function withoutAwait() {
  try { return fails(); }                 // promise returned as-is; try/catch is already over
  catch { return 'handled'; }
}
async function withAwait() {
  try { return await fails(); }           // rejection is thrown HERE, inside try
  catch { return 'handled'; }
}
console.log(await withAwait());           // → handled
await withoutAwait().catch(e => console.log('escaped:', e.message)); // → escaped: boom
```

Errors that `try/catch` can **not** see:

```js
async function fireAndForget() {
  try {
    fails();                              // not awaited: the rejection happens later, outside try
    setTimeout(() => { /* a throw here is in another task */ }, 0);
  } catch {
    console.log('never printed');
  }
}
// fireAndForget(); // → unhandled rejection (crashes Node, logs in browsers)
```

Handling rejections in parallel work correctly:

```js
const task = (ms, ok = true) => new Promise((res, rej) =>
  setTimeout(() => ok ? res(ms) : rej(new Error(`task ${ms} failed`)), ms));

async function loadAll() {
  const p1 = task(30);
  const p2 = task(10, false);
  // BAD: `await p1; await p2;` — while awaiting p1, p2 rejects with no handler attached yet.
  // GOOD: attach handlers to both at once.
  const [a, b] = await Promise.allSettled([p1, p2]);
  return [a.status, b.status];
}
console.log(await loadAll());             // → [ 'fulfilled', 'rejected' ]
```

**How it works.** Every promise has a list of reactions. When it rejects and has **no** rejection handler, the host records a *possibly unhandled rejection*. If no handler is attached by the time the microtask queue drains, the host fires the `unhandledrejection` event (browsers) or the `unhandledRejection` process event (Node — and by default Node then crashes with that error). If a handler is attached later, browsers fire `rejectionhandled`.

`async` function rules, all in one place:
- `throw` inside → the returned promise rejects.
- `await rejectedPromise` → throws at that line, so a surrounding `try/catch` catches it.
- `return promise` → the async function's promise *follows* it, but after `try/catch` has finished.

Global safety nets (for logging, not for control flow):

```js
// browser
window.addEventListener('unhandledrejection', event => {
  reportToMonitoring(event.reason);
  // event.preventDefault() suppresses the default console error
});
// Node.js
process.on('unhandledRejection', reason => { console.error('unhandled', reason); process.exit(1); });
```

**Pitfalls.**
- `.catch(() => {})` everywhere "to be safe" hides real failures. Catch where you can *do* something: retry, show a message, fall back.
- `.then(success, failure)` is not the same as `.then(success).catch(failure)`: in the first form, an error thrown *inside* `success` is not caught by `failure`.
- Starting several promises and awaiting them one by one (as above) can produce spurious unhandled-rejection crashes.

**Mentor tip.** Adopt one rule for your team: **every promise is either awaited, returned, or explicitly handled.** Linters can enforce it — `@typescript-eslint/no-floating-promises` catches the fire-and-forget mistakes automatically.

---

## T2.3 Promise combinators

**Purpose.** Coordinate several promises at once: wait for all, take the first, or collect every outcome.

**Example.**

| Combinator | Fulfils when | Rejects when | Typical use |
|---|---|---|---|
| `Promise.all(iterable)` | **all** fulfil → array of values (in input order) | the **first** rejection | parallel work where every result is required |
| `Promise.allSettled(iterable)` | all settle → `[{ status, value }` or `{ status, reason }]` | never | dashboards: show what loaded, report what failed |
| `Promise.race(iterable)` | the first to **settle** fulfils | the first to settle rejects | timeouts |
| `Promise.any(iterable)` | the first to **fulfil** | all reject → `AggregateError` | fastest of several mirrors/CDNs |

```js
const ok = Promise.resolve(1), bad = Promise.reject(new Error('x'));
console.log(await Promise.allSettled([ok, bad]));
// → [ { status: 'fulfilled', value: 1 }, { status: 'rejected', reason: Error: x ... } ]

console.log(await Promise.all([1, Promise.resolve(2), 3]));   // → [ 1, 2, 3 ]  (plain values allowed)
console.log(await Promise.all([]));                            // → []

// timeout helper with race
const timeout = ms => new Promise((_, rej) => setTimeout(() => rej(new Error('timeout')), ms));
const slow = new Promise(r => setTimeout(() => r('slow result'), 200));
try { await Promise.race([slow, timeout(50)]); }
catch (e) { console.log(e.message); }                          // → timeout

try { await Promise.any([Promise.reject(1), Promise.reject(2)]); }
catch (e) { console.log(e instanceof AggregateError, e.errors); } // → true [ 1, 2 ]
```

A real-world pattern — parallel requests with a concurrency limit (e.g. upload 100 files, 4 at a time):

```js
async function mapLimit(items, limit, fn) {
  const results = new Array(items.length);
  let next = 0;
  async function worker() {
    while (next < items.length) {
      const i = next++;                       // safe: JS is single-threaded between awaits
      results[i] = await fn(items[i], i);
    }
  }
  await Promise.all(Array.from({ length: Math.min(limit, items.length) }, worker));
  return results;
}
const squares = await mapLimit([1, 2, 3, 4, 5], 2, async n => n * n);
console.log(squares);                         // → [ 1, 4, 9, 16, 25 ]
```

**How it works.** Each combinator converts every input with `Promise.resolve`, attaches handlers to all of them immediately, and settles its own result promise according to its rule. Inputs that are not promises count as already fulfilled.

**Pitfalls.**
- `Promise.all` does **not cancel** the other operations when one rejects — they keep running and their results are ignored. Use an `AbortController` shared by all requests to really stop them.
- `Promise.race` with a timeout leaves the slow operation running too.
- `Promise.all` with thousands of requests floods the network; limit concurrency as shown above.

**Mentor tip.** In UI code, `allSettled` is often the right default for "load several independent widgets": one failing widget shouldn't blank the whole page. Use `all` when the results only make sense together.

---

## T2.4 Error handling patterns

**Purpose.** Errors should carry useful information, be caught where something can be done about them, and never disappear silently.

**Example.**

```js
try {
  JSON.parse('{bad');
} catch {                        // the binding can be omitted when unused
  console.log('invalid json');   // → invalid json
} finally {
  console.log('always runs');    // → always runs
}

// custom error classes carry structured data
class HttpError extends Error {
  constructor(status, message, options) {
    super(message, options);     // options.cause keeps the original error (T3.13)
    this.name = 'HttpError';
    this.status = status;
  }
  get isClientError() { return this.status >= 400 && this.status < 500; }
}

try {
  throw new HttpError(404, 'User not found');
} catch (err) {
  if (err instanceof HttpError && err.isClientError) console.log(`${err.name} ${err.status}: ${err.message}`);
  else throw err;                // re-throw what you don't handle
}
// → HttpError 404: User not found
```

The "result tuple" pattern, when you prefer values over exceptions:

```js
async function safe(promise) {
  try { return [null, await promise]; }
  catch (e) { return [e, null]; }
}
const [err, data] = await safe(Promise.reject(new Error('nope')));
console.log(err?.message, data);  // → nope null
```

Retry with exponential backoff — a pattern you will write many times:

```js
async function retry(fn, { retries = 3, baseMs = 100 } = {}) {
  for (let attempt = 0; ; attempt++) {
    try {
      return await fn(attempt);
    } catch (err) {
      if (attempt >= retries) throw new Error(`failed after ${attempt + 1} attempts`, { cause: err });
      const delay = baseMs * 2 ** attempt;           // 100, 200, 400 ...
      await new Promise(r => setTimeout(r, delay));
    }
  }
}
let tries = 0;
console.log(await retry(async () => { if (++tries < 3) throw new Error('flaky'); return 'ok'; }, { baseMs: 5 }));
// → ok
```

**How it works.** `throw` unwinds the call stack until it reaches a `try` with a `catch`; `finally` blocks run on the way out regardless. A `return` inside `finally` overrides any earlier `return` or `throw` — so don't return from `finally`. `Error` objects capture a `stack` string when created, which is why you should throw `Error` instances, never strings.

**Pitfalls.**
- `throw 'message'` loses the stack trace and breaks `instanceof` checks.
- Catching everything and logging (`catch (e) { console.log(e) }`) and then continuing as if nothing happened — the program is now in an unknown state.
- `catch (e)` gives you `unknown` data: anything can be thrown. Check with `instanceof Error` (or `Error.isError`, [T3.13](#t313-error-cause-aggregateerror-and-erroriserror--new)) before reading `.message`.

**Mentor tip.** Think in layers: low-level code *throws* specific errors with context (`cause`), the UI boundary *catches* and turns them into user messages (in React: error boundaries and query-library error states), and a global handler *reports* anything that slipped through to monitoring.

---

## T2.5 `Object` helpers and `Object.groupBy` 🆕 New

**Purpose.** Convert between objects and arrays so you can use array methods on object data, and group lists by a key without hand-written `reduce` code.

**Example.**

```js
const prices = { apple: 1, pear: 2, kiwi: 3 };
Object.keys(prices);     // → ['apple', 'pear', 'kiwi']
Object.values(prices);   // → [1, 2, 3]
Object.entries(prices);  // → [['apple', 1], ['pear', 2], ['kiwi', 3]]

// transform an object: entries → map/filter → fromEntries
const doubled = Object.fromEntries(Object.entries(prices).map(([k, v]) => [k, v * 2]));
console.log(doubled);    // → { apple: 2, pear: 4, kiwi: 6 }
const cheap = Object.fromEntries(Object.entries(prices).filter(([, v]) => v < 3));
console.log(cheap);      // → { apple: 1, pear: 2 }

// fromEntries accepts any iterable of pairs, e.g. a Map or URLSearchParams
console.log(Object.fromEntries(new URLSearchParams('q=js&page=2'))); // → { q: 'js', page: '2' }

// grouping 🆕
const people = [{ n: 'a', age: 20 }, { n: 'b', age: 30 }, { n: 'c', age: 20 }];
const byAge = Object.groupBy(people, p => p.age);
console.log(byAge);
// → [Object: null prototype] { '20': [ { n: 'a', age: 20 }, { n: 'c', age: 20 } ], '30': [ { n: 'b', age: 30 } ] }

const byAdult = Map.groupBy(people, p => p.age >= 30);   // keys can be any value
console.log(byAdult.get(false).length, byAdult.get(true).length); // → 2 1

// Object.assign copies into an existing object (mutates the target)
const target = { a: 1 };
Object.assign(target, { b: 2 }, { c: 3 });
console.log(target);     // → { a: 1, b: 2, c: 3 }
```

**How it works.** `keys`/`values`/`entries` return only **own, enumerable, string-keyed** properties (symbols are excluded). `Object.groupBy(items, callback)` calls the callback for each item, converts the returned key to a property key, and pushes the item into that group. The result is a **null-prototype** object, so a group named `"toString"` or `"__proto__"` can't collide with inherited properties. `Map.groupBy` returns a `Map`, so keys keep their type (booleans, objects).

**Pitfalls.**
- Property order: integer-like keys come first in ascending order, then string keys in insertion order — `Object.keys({ b: 1, 2: 1, a: 1, 1: 1 })` → `['1', '2', 'b', 'a']`.
- The null-prototype result has no `.hasOwnProperty`; use `Object.hasOwn(groups, key)` or `key in groups`.
- `Object.groupBy` needs a modern engine (Node 21+, Chrome 117+, Firefox 119+, Safari 17.4+). It is a static method: there is no `array.groupBy()`.

**Mentor tip.** Use `Object.groupBy` when the keys are strings you'll read as properties (`groups.admin`), and `Map.groupBy` when the keys are objects, booleans or numbers you want to keep as-is.

---

## T2.6 `Map`, `Set`, `WeakMap`, `WeakSet` and `getOrInsert` 🆕 New

**Purpose.** Real collection types. Plain objects only support string/symbol keys and inherit properties from `Object.prototype`; `Map` and `Set` fix that. The weak variants let you attach data to objects without preventing garbage collection.

**Example.**

| | Key types | Order | Size | Iterable | Weakly held |
|---|---|---|---|---|---|
| `Object` | string / symbol | integer keys first, then insertion | count manually | via `Object.keys` etc. | ❌ |
| `Map` | **any** value | insertion | `.size` | ✅ | ❌ |
| `Set` | unique values | insertion | `.size` | ✅ | ❌ |
| `WeakMap` / `WeakSet` | objects (and non-registered symbols) | — | ❌ | ❌ | ✅ (keys) |

```js
const m = new Map([['a', 1]]);
const objKey = { id: 1 };
m.set(objKey, 'object key').set(NaN, 'NaN works');   // set() returns the map, so it chains
console.log(m.get(objKey), m.get(NaN), m.has('a'), m.size); // → object key NaN works true 3
m.delete('a');
for (const [k, v] of m) console.log(k, v);
// → { id: 1 } object key
// → NaN NaN works

const unique = [...new Set([1, 2, 2, 3])];   // → [1, 2, 3]  the classic dedupe
const seen = new Set();
console.log(seen.add('x').has('x'));         // → true

// WeakMap: private data per object, without leaking memory
const meta = new WeakMap();
function track(el) { meta.set(el, { clicks: 0 }); } // entry disappears once `el` is unreachable
```

Upsert — "get the value, or insert a default first" — 🆕 (ES2026):

```js
// the old way: three lookups and easy to get wrong
const counts = new Map();
for (const word of ['a', 'b', 'a']) {
  counts.set(word, (counts.get(word) ?? 0) + 1);
}
console.log(counts);                        // → Map(2) { 'a' => 2, 'b' => 1 }

// the new way (Node 26+, Chrome 145+, Firefox 144+, Safari 26.2+)
const groups = new Map();
for (const user of [{ team: 'red', n: 'Ada' }, { team: 'red', n: 'Bo' }]) {
  groups.getOrInsert(user.team, []).push(user.n);
}
console.log(groups);                        // → Map(1) { 'red' => [ 'Ada', 'Bo' ] }

// getOrInsertComputed runs the callback ONLY when the key is missing — good for expensive defaults
const cache = new Map();
const expensive = key => { console.log('computing', key); return key.length; };
cache.getOrInsertComputed('hello', expensive);  // → computing hello
cache.getOrInsertComputed('hello', expensive);  // (nothing printed — cached)
```

**How it works.** `Map` and `Set` are hash tables that compare keys with **SameValueZero**: like `===`, except `NaN` equals `NaN`. Objects are compared **by reference**, so `m.get({ id: 1 })` with a new object literal finds nothing. They remember insertion order and iterate in that order. A `WeakMap` holds its keys *weakly*: if nothing else references the key object, the garbage collector can remove the entry. Because entries can vanish at any time, weak collections are not iterable and have no `.size`. `getOrInsert(key, value)` returns the existing value if `key` is present; otherwise it stores `value` and returns it. `getOrInsertComputed(key, fn)` does the same but calls `fn(key)` only when needed. Both exist on `WeakMap` too.

**Pitfalls.**
- `JSON.stringify(new Map([['a', 1]]))` is `'{}'`. Convert first: `Object.fromEntries(map)` or `[...map]`.
- Don't use `map[key] = value` on a `Map` — that sets an ordinary property and bypasses the map.
- With `getOrInsert(key, [])`, the default `[]` is created on *every* call even when unused; for expensive defaults use `getOrInsertComputed`.
- `getOrInsert` is very new (not in Node 24); polyfill it or use the `get`/`set` pattern for older targets.

**Mentor tip.** Use a `Map` for dictionaries whose keys come from data (IDs, user input), plain objects for fixed-shape records, a `Set` for "have I seen this?" checks (O(1) instead of `array.includes`' O(n)), and a `WeakMap` for caches keyed by objects (DOM nodes, request objects).

---

## T2.7 Iterators and `for...of`

**Purpose.** One shared protocol, so arrays, strings, Maps, Sets, NodeLists, `arguments`, generators and your own objects all work with `for...of`, spread, destructuring, `Array.from`, `Promise.all` and `new Map(...)`.

**Example.**

```js
for (const ch of 'hi👋') console.log(ch);               // → h, i, 👋 (by code point)
console.log('hi👋'.length);                              // → 4  (👋 is 2 UTF-16 units)
for (const [i, v] of ['a', 'b'].entries()) console.log(i, v); // → 0 a, 1 b

// a custom iterable: a range object
const range = {
  from: 1, to: 3,
  [Symbol.iterator]() {
    let n = this.from;
    const end = this.to;
    return {
      next: () => (n <= end ? { value: n++, done: false } : { value: undefined, done: true }),
      [Symbol.iterator]() { return this; },              // iterators should be iterable too
    };
  },
};
console.log([...range]);                                 // → [1, 2, 3]
const [first, second] = range;                           // destructuring uses the protocol
console.log(first, second, Math.max(...range));          // → 1 2 3
```

Driving an iterator by hand shows what `for...of` does:

```js
const it = ['x', 'y'][Symbol.iterator]();
console.log(it.next());   // → { value: 'x', done: false }
console.log(it.next());   // → { value: 'y', done: false }
console.log(it.next());   // → { value: undefined, done: true }
```

**How it works.**

```text
iterable                   iterator                    result
obj[Symbol.iterator]() ──► { next(), return?() } ──► { value, done }
```

`for (const x of obj)` calls `obj[Symbol.iterator]()` once, then calls `next()` until `done` is `true`. If you leave the loop early (`break`, `return`, or an exception), it calls the iterator's optional `return()` method so the iterator can clean up (close a file, release a lock). Iterators are **lazy**: values are computed one at a time, when asked for.

**Pitfalls.**
- `for...in` is **not** the same: it iterates enumerable **keys**, including inherited ones, as strings. Don't use it on arrays.
- Plain objects are **not** iterable: `for (const x of {})` throws `TypeError`. Use `Object.entries(obj)`.
- Most built-in iterators are single-use: once consumed, they stay `done`.

```js
const once = new Set([1, 2]).values();
console.log([...once], [...once]);   // → [ 1, 2 ] []
```

**Mentor tip.** Whenever you design a collection-like class (a linked list, a tree, a paginated result), implement `[Symbol.iterator]` — usually with a generator (next section). Your class then works with every language feature that consumes iterables, for free.

---

## T2.8 Generators

**Purpose.** A generator is a function that can **pause** (`yield`) and **resume** later. It is the easiest way to write iterators, lazy sequences, and step-by-step processes.

**Example.**

```js
function* idGen() { let id = 1; while (true) yield id++; }   // infinite but lazy
const ids = idGen();
console.log(ids.next().value, ids.next().value);             // → 1 2

function* take(n, iterable) {
  if (n <= 0) return;
  let i = 0;
  for (const x of iterable) {
    yield x;
    if (++i >= n) return;                                    // `return` ends the generator
  }
}
console.log([...take(3, idGen())]);                          // → [1, 2, 3]

// generators make custom iterables trivial
class Tree {
  constructor(value, children = []) { this.value = value; this.children = children; }
  *[Symbol.iterator]() {                                      // depth-first traversal
    yield this.value;
    for (const child of this.children) yield* child;          // yield* delegates to another iterable
  }
}
const tree = new Tree('root', [new Tree('a', [new Tree('a1')]), new Tree('b')]);
console.log([...tree]);                                       // → ['root', 'a', 'a1', 'b']

// two-way communication: next(value) becomes the result of the paused `yield`
function* chat() {
  const name = yield 'What is your name?';
  yield `Hi ${name}!`;
}
const conversation = chat();
console.log(conversation.next().value);       // → What is your name?
console.log(conversation.next('Ada').value);  // → Hi Ada!
console.log(conversation.next().done);        // → true
```

**How it works.** Calling a generator function runs **no code**; it returns a generator object (both an iterator and an iterable). Each `next()` runs the body until the next `yield`, then freezes the whole stack frame — local variables, the current line — and hands back `{ value, done: false }`. A `return` (or the end of the body) produces `{ value, done: true }`. `gen.return(v)` forces an early finish (running `finally` blocks), and `gen.throw(err)` throws an error *at* the paused `yield`, which the generator can catch.

```text
call idGen()      → generator object (paused at start)
.next()           → runs to `yield 1`   → { value: 1, done: false }
.next()           → resumes, loops, runs to `yield 2` → { value: 2, done: false }
```

Before `async`/`await` existed, libraries such as `co` ran generators that *yielded promises* and resumed them with the results — that is exactly the mechanism `async`/`await` later standardized.

**Pitfalls.**
- Spreading an infinite generator (`[...idGen()]`) never finishes and eventually crashes. Always limit it (`take`, or the iterator helper `.take(n)`, [T3.16](#t316-iterator-helpers--new)).
- The value passed to the *first* `next(value)` is ignored — there is no paused `yield` to receive it yet.
- Arrow functions can't be generators.

**Mentor tip.** In everyday frontend work you'll mostly use generators for custom iterables and lazy pipelines. Combined with iterator helpers, they let you process large or infinite sequences without building big intermediate arrays.

---

## T2.9 Logical assignment operators (`??=`, `||=`, `&&=`)

**Purpose.** Assign only when needed, in one short expression.

**Example.**

```js
const opts = { retries: 0, name: '', admin: true };
opts.retries ??= 3;           // assign only if null/undefined → stays 0
opts.timeout ??= 1000;        // was undefined → becomes 1000
opts.name ||= 'anon';         // assign if falsy → '' becomes 'anon'
opts.admin &&= false;         // assign only if truthy → becomes false
console.log(opts);            // → { retries: 0, name: 'anon', admin: false, timeout: 1000 }

// lazy cache initialization — compute() is NOT called if the value exists
const cache = {};
let computeCalls = 0;
const compute = key => { computeCalls++; return key.toUpperCase(); };
cache.a ??= compute('a');
cache.a ??= compute('a');
console.log(cache.a, computeCalls); // → A 1
```

**How it works.** These are short-circuiting: `a ||= b` means `a || (a = b)`, **not** `a = a || b`. The difference matters: when no assignment is needed, none happens at all — no setter runs, and assigning to a frozen object or a `const` doesn't even get attempted.

**Pitfalls.** `||=` replaces `0`, `''` and `false` — usually you want `??=` for defaults. `&&=` is rare; it reads awkwardly, so only use it when it's clearly the intent.

**Mentor tip.** `obj.list ??= []` followed by `obj.list.push(x)` is the idiomatic "create on first use" pattern (or use `Map.prototype.getOrInsert` for maps).

---

## T2.10 Numeric separators

**Purpose.** Make long number literals readable.

**Example.**

```js
const million = 1_000_000;          // → 1000000
const bytes = 0xFF_EC_D5;           // → 16772309
const mask = 0b1010_0001;           // → 161
const big = 9_007_199_254_740_993n; // works with BigInt too
const price = 1_234.56;
console.log(million + price);       // → 1001234.56
console.log(Number('1_000'));       // → NaN  (separators are source-code syntax only)
```

**How it works.** The parser simply ignores `_` between digits; the resulting value is identical.

**Pitfalls.** Not allowed at the start or end of a number, next to a decimal point, or doubled (`1__0`). `Number()`, `parseInt()` and `JSON.parse()` do not accept them.

**Mentor tip.** Use them for money in minor units (`amountCents = 12_500_00`), timeouts in milliseconds (`30_000`), byte sizes and bit masks.

---

## T2.11 Private class fields and methods, static members, static blocks

**Purpose.** Real encapsulation enforced by the engine. Before this, "private" meant an `_underscore` naming convention (not private at all) or `WeakMap` tricks.

**Example.**

```js
class BankAccount {
  #balance = 0;                         // private instance field
  static #count = 0;                    // private static field
  static currency;                      // public static field
  static {                              // static initialization block: runs once, when the class is defined
    BankAccount.currency = 'EUR';
  }

  constructor(initial) { this.#balance = initial; BankAccount.#count++; }
  #validate(amount) {                   // private method
    if (amount <= 0) throw new RangeError('Amount must be positive');
  }
  deposit(amount) { this.#validate(amount); this.#balance += amount; return this; }
  get balance() { return this.#balance; }
  static get count() { return BankAccount.#count; }
  static isAccount(obj) { return #balance in obj; }  // brand check: does obj have this private field?
}

const acc = new BankAccount(10).deposit(5);
console.log(acc.balance, BankAccount.currency);    // → 15 EUR
console.log(BankAccount.isAccount(acc), BankAccount.isAccount({}), BankAccount.count); // → true false 1
console.log(Object.keys(acc), JSON.stringify(acc)); // → [] {}
// acc.#balance;                                    // SyntaxError: must be declared in an enclosing class
try { acc.deposit(-1); } catch (e) { console.log(e.name, e.message); } // → RangeError Amount must be positive
```

**How it works.** `#name` is not a property at all: it's a lexically scoped name that only code written inside the class body can use. Each instance gets a hidden slot for it. It has no string key, so it is invisible to `Object.keys`, `for...in`, `JSON.stringify`, `Reflect.ownKeys` and Proxies. Accessing `obj.#x` on an object without that field throws `TypeError` — hence the `#x in obj` brand check. Public fields (`count = 0;`) are created on each instance right after `super()` returns (or at the start of the constructor in a base class).

**Pitfalls.**
- Private names are not accessible from subclasses — they belong to the class that declared them.
- Methods that use `#fields` throw when called with a Proxy as `this` (the proxy doesn't have the private slot).
- TypeScript's `private` keyword is **compile-time only** — the property is still visible at runtime. `#field` is truly private. Pick one style per codebase.

**Mentor tip.** Use `#private` for invariants that must not be broken from outside (a balance, internal caches, a state machine's state). Expose behaviour through methods and getters, not raw data.

---

## T2.12 `structuredClone`

**Purpose.** A built-in **deep copy** that understands more types than the old `JSON.parse(JSON.stringify(x))` trick.

**Example.**

```js
const original = {
  date: new Date(0),
  tags: new Set(['a']),
  lookup: new Map([['k', 1]]),
  nested: { list: [1, 2] },
};
original.self = original;                           // a circular reference

const copy = structuredClone(original);
copy.nested.list.push(3);
console.log(original.nested.list);                  // → [ 1, 2 ]   untouched
console.log(copy.date instanceof Date, copy.tags.has('a'), copy.self === copy); // → true true true

// the JSON trick loses types:
const viaJson = JSON.parse(JSON.stringify({ date: new Date(0), tags: new Set(['a']) }));
console.log(typeof viaJson.date, viaJson.tags);     // → string {}

try { structuredClone({ fn() {} }); }
catch (e) { console.log(e.name); }                  // → DataCloneError
```

**How it works.** It uses the **structured clone algorithm** — the same one `postMessage`, IndexedDB and `history.pushState` use to copy data between contexts. It walks the object graph, remembers objects it already copied (that's how cycles work), and supports primitives, plain objects, arrays, `Date`, `RegExp`, `Map`, `Set`, `ArrayBuffer`/typed arrays, `Blob`/`File`, `Error` types and more.

**Pitfalls.**
- Functions, DOM nodes and symbols-as-values throw `DataCloneError`.
- Class instances come back as **plain objects**: the prototype (and therefore methods) is lost.
- Getters are evaluated, and their *values* are copied; property descriptors are not preserved.

**Mentor tip.** In React/Redux you rarely need deep copies — immutable updates copy only the path you change, which is cheaper. Reach for `structuredClone` for snapshots (undo history, "reset form to initial values") and for copying data that came from outside.

---

## T2.13 Non-mutating array methods (`toSorted`, `toReversed`, `toSpliced`, `with`)

**Purpose.** Copying versions of the classic mutating methods, so you can sort or replace items without touching the original array — essential for React state.

**Example.**

| Mutating (in place) | Copying version | Notes |
|---|---|---|
| `sort(fn)` | `toSorted(fn)` | same comparator rules |
| `reverse()` | `toReversed()` | |
| `splice(start, count, ...items)` | `toSpliced(start, count, ...items)` | returns the new array, not the removed items |
| `arr[i] = v` | `with(i, v)` | negative indexes allowed; throws `RangeError` if out of range |

```js
const a = [3, 1, 2];
console.log(a.toSorted((x, y) => x - y));  // → [ 1, 2, 3 ]
console.log(a.toReversed());               // → [ 2, 1, 3 ]
console.log(a.with(0, 99));                // → [ 99, 1, 2 ]
console.log(a.with(-1, 0));                // → [ 3, 1, 0 ]
console.log(a.toSpliced(1, 1, 'x', 'y'));  // → [ 3, 'x', 'y', 2 ]
console.log(a);                            // → [ 3, 1, 2 ]   never changed

// React-style state update: mark one todo as done
const todos = [{ id: 1, done: false }, { id: 2, done: false }];
const index = todos.findIndex(t => t.id === 2);
const nextTodos = todos.with(index, { ...todos[index], done: true });
console.log(nextTodos[1].done, todos[1].done); // → true false
```

**How it works.** Each method creates a new array of the same length and fills it; the original is never written to. They also treat holes in sparse arrays as `undefined` (unlike `sort`, which moves holes to the end). Typed arrays have `toSorted`, `toReversed` and `with` too.

**Pitfalls.**
- Still **shallow**: the new array holds the same object references. Copy the objects you modify (`{ ...todos[index], done: true }`).
- Requires a modern engine (Node 20+, Chrome 110+, Firefox 115+, Safari 16+).

**Mentor tip.** `state.sort()` inside a React component is a classic bug (it mutates state and the props of whoever passed the array). Train your fingers to type `toSorted`.

---

## T2.14 `findLast`, `findLastIndex`, `Object.hasOwn`

**Purpose.** Search from the end of an array without reversing it, and check own properties safely.

**Example.**

```js
const events = [
  { type: 'login', at: 1 }, { type: 'click', at: 2 }, { type: 'login', at: 3 },
];
console.log(events.findLast(e => e.type === 'login').at); // → 3
console.log([1, 2, 3, 4].findLastIndex(n => n > 10));     // → -1

console.log(Object.hasOwn({ k: 1 }, 'k'));                // → true
console.log(Object.hasOwn({ k: 1 }, 'toString'));         // → false (inherited)
console.log(Object.hasOwn(Object.create(null), 'k'));     // → false — works on null-prototype objects
// Object.create(null).hasOwnProperty('k')                // TypeError: not a function
```

**How it works.** `findLast` iterates from the last index down and returns the first match. `Object.hasOwn(obj, key)` is a static, safe version of `Object.prototype.hasOwnProperty.call(obj, key)`.

**Pitfalls.** `findLast` returns `undefined` both for "not found" and for a matching element whose value is `undefined`; use `findLastIndex` if that matters.

**Mentor tip.** Replace every `obj.hasOwnProperty(k)` you see with `Object.hasOwn(obj, k)` — it works on null-prototype objects (like `Object.groupBy` results) and on objects that shadow `hasOwnProperty`.

---

## T2.15 Top-level `await`

**Purpose.** Use `await` directly at the top level of a module — for configuration, feature detection or loading data before the module's exports are ready.

**Example.**

```js
// config.mjs — works only in ES modules
const res = await fetch('/config.json');
export const config = await res.json();

// feature detection with a fallback
let crypto;
try { crypto = await import('node:crypto'); }
catch { crypto = null; }
```

**How it works.** A module that uses top-level `await` becomes an *async module*. Modules that import it (directly or indirectly) wait until it finishes evaluating before their own code runs. Sibling modules that don't depend on it can still evaluate in parallel.

```text
main.js ──imports──► config.mjs (awaits fetch… 200 ms)
       └─imports──► utils.js    (evaluates immediately)
main.js body runs only after config.mjs finishes.
```

**Pitfalls.**
- It slows startup for everything that imports the module; never await slow, optional work at the top level.
- It is not available in CommonJS or classic `<script>` tags.
- A rejection fails the whole import (every importer gets the error).
- Modules with top-level `await` can't be loaded with `require()` in Node.

**Mentor tip.** Great for scripts, CLIs, tests and one-time setup. In app code, prefer loading data inside functions so it can be retried, cancelled and shown with a loading state.

---

## T2.16 Dynamic `import()`

**Purpose.** Load a module **on demand**, at run time. This is the basis of code splitting: users download code only when they need it.

**Example.**

```js
// load a heavy editor only when the user clicks
button.addEventListener('click', async () => {
  const { openEditor } = await import('./editor.js');   // a separate chunk in the build
  openEditor();
});

// computed paths (bundlers need a recognizable pattern to find the files)
const messages = await import(`./i18n/${locale}.js`);

// works in CommonJS files too — the way to load ESM from CJS
const { default: chalk } = await import('chalk');
```

**How it works.** `import(specifier)` returns a promise for the **module namespace object** (named exports as properties, the default export as `.default`). The module is fetched, linked and evaluated once, then cached — a second `import()` of the same specifier returns the same namespace. Bundlers (Vite, webpack, Rollup) see `import()` and emit a separate chunk; this is exactly how `React.lazy(() => import('./Page'))` and route-based splitting work (see the 06 guide).

**Pitfalls.**
- Fully dynamic strings (`import(userInput)`) can't be analyzed by bundlers and won't be bundled.
- Each dynamic import is a network request in production: prefetch likely chunks (`<link rel="modulepreload">`) to avoid waits on click.
- Handle the rejection (offline users, a deploy removed an old chunk).

**Mentor tip.** Split at **routes** and **heavy, rarely used features** (rich-text editors, charts, PDF viewers). Splitting tiny modules adds requests without saving anything.

---

## T2.17 String methods and well-formed strings 🆕 New

**Purpose.** Everyday text handling without regex for simple cases.

**Example.**

```js
'a-b-c'.replaceAll('-', '+');       // → 'a+b+c'
'5'.padStart(3, '0');               // → '005'
'x'.padEnd(3, '.');                 // → 'x..'
'  hi  '.trim();                    // → 'hi'
'  hi  '.trimStart();               // → 'hi  '
'hello'.at(-1);                     // → 'o'
'abc'.includes('b');                // → true
'abc'.startsWith('a');              // → true
'ab'.repeat(3);                     // → 'ababab'
'Hello World'.split(' ');           // → ['Hello', 'World']
'Straße'.toUpperCase();             // → 'STRASSE'
'ä'.localeCompare('z', 'de');       // → -1
String.raw`C:\temp\new`;            // → 'C:\\temp\\new' (backslashes kept literally)

// characters vs code units
const s = '👍🏽ok';
console.log(s.length, [...s].length); // → 6 4   (length counts UTF-16 units; spread counts code points)
// user-perceived characters ("graphemes") need Intl.Segmenter (T3.10)

// well-formed strings 🆕 — detect/fix lone surrogates before sending text to APIs
'ab'.isWellFormed();                // → true
'\uD800'.isWellFormed();            // → false  (half of a surrogate pair)
'\uD800x'.toWellFormed();           // → '\uFFFDx'  (replaced with U+FFFD, the replacement character)
```

**How it works.** JavaScript strings are immutable sequences of **UTF-16 code units**. Characters outside the Basic Multilingual Plane (emoji, many CJK characters) take *two* units, a "surrogate pair". `length`, indexing (`s[i]`) and `slice` work in code units; `for...of`, spread and `Array.from` work in code points. A *lone* surrogate (half a pair) is ill-formed: `encodeURIComponent` throws on it and `TextEncoder` silently replaces it. `isWellFormed()` checks for that, and `toWellFormed()` replaces lone surrogates with U+FFFD.

**Pitfalls.**
- `replaceAll` with a regex requires the `g` flag, otherwise it throws `TypeError`.
- `str.split('')` breaks emoji into broken halves; use `[...str]` (code points) or `Intl.Segmenter` (graphemes).
- Truncating with `slice(0, n)` can cut a surrogate pair in half and produce an ill-formed string.
- Case conversion is locale-sensitive in some languages (Turkish dotted/dotless i): use `toLocaleUpperCase('tr')` when it matters.

**Mentor tip.** For anything user-visible — counting characters in a tweet box, truncating names — use `Intl.Segmenter`. For identifiers and protocol strings, plain methods are fine.

---

## T2.18 The DOM and events from JavaScript

**Purpose.** Even if you'll mostly use React, you must understand the browser's event model: React's own event system is built on it, and you'll still write listeners for `window`, `document`, and third-party widgets.

**Example.**

```html
<ul id="todo-list">
  <li data-id="1">Learn JS <button class="delete">×</button></li>
  <li data-id="2">Learn TS <button class="delete">×</button></li>
</ul>
<script type="module">
  const list = document.querySelector('#todo-list');

  // Event delegation: ONE listener on the parent handles every (current and future) button
  list.addEventListener('click', event => {
    const button = event.target.closest('button.delete');
    if (!button || !list.contains(button)) return;
    const li = button.closest('li');
    console.log('delete', li.dataset.id);   // data-id="1" → dataset.id === '1'
    li.remove();
  });

  // Listener options: run once, passive scrolling, removal via AbortSignal
  const controller = new AbortController();
  window.addEventListener('scroll', () => { /* … */ }, { passive: true, signal: controller.signal });
  document.addEventListener('keydown', e => { if (e.key === 'Escape') controller.abort(); }, { once: true });

  // Creating elements safely
  const li = document.createElement('li');
  li.textContent = '<b>not bold</b>';   // textContent never parses HTML → no XSS
  list.append(li);
</script>
```

**How it works.** An event travels in three phases:

```text
          capture phase (top-down)            bubble phase (bottom-up)
window ─► document ─► html ─► body ─► ul ─► li ─► button  (target)
window ◄─ document ◄─ html ◄─ body ◄─ ul ◄─ li ◄─ button
```

Listeners run in the bubble phase by default (`{ capture: true }` for the capture phase). `event.target` is the element where the event started; `event.currentTarget` is the element whose listener is running. `stopPropagation()` stops the journey; `preventDefault()` cancels the browser's default action (following a link, submitting a form). Delegation works because the click on the button *bubbles up* to the `ul`.

**Pitfalls.**
- Adding listeners in a loop for every item (wasteful, and new items have no listener) — delegate instead.
- Forgetting to remove listeners on long-lived targets (`window`, `document`) — a memory leak. An `AbortSignal` removes many listeners at once.
- `innerHTML` with user data → XSS. Use `textContent`, or sanitize.
- `{ passive: true }` listeners cannot call `preventDefault()` (that's the point: the browser can scroll without waiting for your code).

**Mentor tip.** React attaches its listeners at the root and delegates — the same technique as above. Knowing the native model explains why `e.stopPropagation()` in React sometimes doesn't stop a native `document` listener, and why `e.target` and `e.currentTarget` differ.

---

## T2.19 Modules in depth

**Purpose.** Go beyond `import`/`export` syntax: understand how modules are loaded, why imports are "live", what happens with cycles, and how ESM and CommonJS interact.

**Example.** Live bindings:

```js
// counter.js
export let count = 0;
export function increment() { count++; }

// main.js
import { count, increment } from './counter.js';
console.log(count);   // → 0
increment();
console.log(count);   // → 1   — the import is a live view of counter.js's variable
// count = 5;         // TypeError: Assignment to constant variable (imports are read-only)
```

CommonJS, by contrast, copies values at `require` time:

```js
// counter.cjs
let count = 0;
module.exports = { count, increment() { count++; } };

// main.cjs
const { count, increment } = require('./counter.cjs');
increment();
console.log(count);   // → 0   — a copy made when the object was created
```

**How it works.** ESM loading has three phases:

```text
1. Construction  — fetch & parse every module in the graph (no code runs).
                   Static imports are found by parsing, which is why they must be top-level.
2. Instantiation — create every module's environment and wire up the
                   import/export bindings ("live" links between variables).
3. Evaluation    — run each module's body once, dependencies first (depth-first, post-order).
```

Because bindings are wired up *before* any code runs, an import is a reference to the exporting module's variable, not a copy. This also explains **cycles**: if `a.js` imports `b.js` and `b.js` imports `a.js`, one of them runs first and may touch the other's bindings before they are initialized:

```js
// a.js
import { b } from './b.js';
export const a = 'A';
console.log('a sees', b);

// b.js
import { a } from './a.js';
export const b = 'B';
console.log('b sees', a);   // ReferenceError: Cannot access 'a' before initialization
```

Function declarations are hoisted and initialized during instantiation, so cycles that only call each other's *functions* later usually work; cycles that read `const` values at the top level break.

| | ES modules | CommonJS |
|---|---|---|
| Syntax | `import` / `export` | `require()` / `module.exports` |
| Loading | static graph, async-capable | synchronous, at call time |
| Bindings | live, read-only | copied values |
| Top-level `await` | ✅ | ❌ |
| `this` at top level | `undefined` | `module.exports` |
| File/dir globals | `import.meta.url`, `import.meta.dirname`, `import.meta.filename` | `__dirname`, `__filename` |
| Tree-shaking | ✅ reliable | ❌ mostly not |

**Pitfalls.**
- Barrel files (`index.js` that re-exports everything) can create accidental cycles and slow down dev servers and tests; import from the specific file in large apps.
- Side effects at module top level (registering globals, starting timers) run as soon as *anything* imports the module, and they defeat tree-shaking. Mark side-effect-free packages with `"sideEffects": false` in `package.json`.
- Dual packages (shipping both ESM and CJS) can load twice and create two copies of module state.

**Mentor tip.** Keep modules **pure at the top level**: only declarations and exports, no work. Do the work inside exported functions. Your bundles get smaller, your tests get simpler, and cycles stop biting.

---

## T2.20 Memory management and garbage collection

**Purpose.** JavaScript frees memory automatically, but you can still *leak* it by keeping references to things you no longer need. In long-lived single-page apps, leaks show up as tabs that get slower and eventually crash.

**Example.** The common leaks and their fixes:

```js
// 1. Listeners on long-lived targets that are never removed
function mountWidget(el) {
  const bigData = new Array(100_000).fill('x');
  const onResize = () => el.textContent = `${bigData.length} items`;
  window.addEventListener('resize', onResize);     // window lives forever → bigData too
  return () => window.removeEventListener('resize', onResize); // the fix: return a cleanup
}

// 2. Timers that keep running
const id = setInterval(() => { /* polls forever, keeps its closure alive */ }, 1000);
clearInterval(id);                                  // always clear on teardown

// 3. Unbounded caches
const cache = new Map();                            // grows forever if keys never repeat
function cachedLookup(key, compute) {
  if (!cache.has(key)) {
    if (cache.size >= 500) cache.delete(cache.keys().next().value); // evict the oldest entry
    cache.set(key, compute(key));
  }
  return cache.get(key);
}

// 4. Data keyed by objects → use WeakMap so entries die with their keys
const metadata = new WeakMap();
```

**How it works.** Engines use **reachability**: starting from *roots* (globals, the current call stack, active closures, pending callbacks), the garbage collector marks every object it can reach; everything unmarked is freed. V8 uses a *generational* collector: most objects die young, so new objects are collected cheaply and often ("minor GC"), and survivors are promoted and collected less often ("major GC").

```text
roots ──► window ──► listener closure ──► bigData     (reachable → kept)
         (removed listener)            X  bigData     (unreachable → freed)
```

So a leak is never "the GC failed" — it's "something reachable still points at it": a listener, a timer, a closure, a global, a cache, a detached DOM node stored in an array.

**Pitfalls.**
- Detached DOM nodes: removing an element from the page doesn't free it if JS still holds a reference.
- Closures retain the variables they use — and sometimes, depending on the engine, more of the surrounding scope than you'd expect.
- `console.log(obj)` in DevTools keeps `obj` alive while the console is open.

**Mentor tip.** Every "subscribe" needs an "unsubscribe". In React, that's the cleanup function returned from `useEffect`. To hunt leaks, use the DevTools **Memory** panel: take a heap snapshot, repeat an action (open/close a dialog) several times, take another, and compare what grew.

---

# TIER 3 — Advanced (expert territory)

## T3.1 Prototypes and the prototype chain

**Purpose.** JavaScript's inheritance model. Every object has a hidden link to another object, its **prototype**; when a property isn't found on the object, the engine looks at the prototype, then its prototype, and so on. Classes, `instanceof`, method sharing and built-in methods like `[].map` all rest on this.

**Example.**

```js
const animal = { eats: true, speak() { return `${this.name} makes a sound`; } };
const dog = Object.create(animal);      // dog's [[Prototype]] is animal
dog.name = 'Rex';
dog.barks = true;
console.log(dog.eats, dog.speak());     // → true Rex makes a sound   (found on animal)
console.log(Object.getPrototypeOf(dog) === animal); // → true
console.log(Object.hasOwn(dog, 'eats')); // → false (inherited)

// shadowing: writing creates an OWN property; the prototype is untouched
dog.eats = false;
console.log(dog.eats, animal.eats);     // → false true

// pre-class style — what `class` compiles down to conceptually
function Person(name) { this.name = name; }
Person.prototype.hi = function () { return 'hi ' + this.name; };
const p = new Person('Ada');
console.log(p.hi());                    // → hi Ada
console.log(p.constructor === Person, p instanceof Person); // → true true

// the built-in chain
console.log(Object.getPrototypeOf([]) === Array.prototype);               // → true
console.log(Object.getPrototypeOf(Array.prototype) === Object.prototype); // → true
console.log(Object.getPrototypeOf(Object.prototype));                     // → null
```

The same thing with `class` — and proof that it's the same mechanism:

```js
class Shape { area() { return 0; } }
class Square extends Shape {
  constructor(side) { super(); this.side = side; }
  area() { return this.side ** 2; }
}
const sq = new Square(3);
console.log(Object.getPrototypeOf(sq) === Square.prototype);                 // → true
console.log(Object.getPrototypeOf(Square.prototype) === Shape.prototype);    // → true
console.log(Object.getPrototypeOf(Square) === Shape);                        // → true (statics inherit)
console.log(Object.hasOwn(sq, 'area'), Object.hasOwn(Square.prototype, 'area')); // → false true
```

**How it works.**

```text
sq ──[[Prototype]]──► Square.prototype ──► Shape.prototype ──► Object.prototype ──► null
{ side: 3 }           { area, constructor }  { area, constructor }  { toString, hasOwnProperty, … }

sq.area()      → found on Square.prototype (stops there; Shape's area is shadowed)
sq.toString()  → walks all the way to Object.prototype
sq.missing     → reaches null → undefined
```

- `new F(args)` does four things: create an empty object whose `[[Prototype]]` is `F.prototype`; call `F` with `this` = that object; if `F` returns an object use it, else use the new object.
- `obj instanceof F` walks `obj`'s chain looking for `F.prototype`.
- **Reads** walk the chain; **writes** (`obj.x = 1`) create or update an own property on `obj` — unless an inherited *setter* or a non-writable inherited property intercepts them.
- Methods live once on the prototype, so a million instances share one copy of each method.

**Pitfalls.**
- Never modify built-in prototypes (`Array.prototype.last = ...`). It's how the web got `Array.prototype.flatten` renamed to `flat` — an old library had already defined it.
- `__proto__` is a legacy accessor; use `Object.getPrototypeOf` / `Object.setPrototypeOf` (and avoid changing prototypes after creation — it de-optimizes objects).
- `instanceof` fails across realms (an array from an iframe is not `instanceof` your `Array`); use `Array.isArray`.
- `for...in` includes inherited enumerable keys.

**Mentor tip.** You will rarely write `Object.create` in app code, but you must be able to draw the chain diagram above in an interview. When someone says "JavaScript classes are just sugar", this diagram is what they mean.

---

## T3.2 Symbols and well-known symbols

**Purpose.** A `Symbol` is a unique, unforgeable primitive value — perfect for property keys that can never clash with other code. **Well-known symbols** let your objects hook into language behaviour (iteration, conversion, `instanceof`).

**Example.**

```js
const id = Symbol('id');                  // the description is just a debugging label
const user = { [id]: 1, name: 'A' };
console.log(Object.keys(user), JSON.stringify(user)); // → [ 'name' ] {"name":"A"}
console.log(user[id], Object.getOwnPropertySymbols(user)); // → 1 [ Symbol(id) ]
console.log(Symbol('x') === Symbol('x'));               // → false — every symbol is unique
console.log(Symbol.for('app.key') === Symbol.for('app.key')); // → true — global registry

// well-known symbols customize language behaviour
class Money {
  constructor(amount) { this.amount = amount; }
  [Symbol.toPrimitive](hint) {             // controls conversion to primitives
    return hint === 'string' ? `$${this.amount.toFixed(2)}` : this.amount;
  }
  get [Symbol.toStringTag]() { return 'Money'; }
}
const price = new Money(5);
console.log(`${price}`);                   // → $5.00   (hint 'string')
console.log(price + 1);                    // → 6       (hint 'default')
console.log(price * 2);                    // → 10      (hint 'number')
console.log(Object.prototype.toString.call(price)); // → [object Money]

class Even {
  static [Symbol.hasInstance](n) { return Number.isInteger(n) && n % 2 === 0; }
}
console.log(2 instanceof Even, 3 instanceof Even); // → true false
```

| Well-known symbol | Customizes |
|---|---|
| `Symbol.iterator` | `for...of`, spread, destructuring |
| `Symbol.asyncIterator` | `for await...of` |
| `Symbol.toPrimitive` | conversion to number/string |
| `Symbol.toStringTag` | `Object.prototype.toString` output |
| `Symbol.hasInstance` | `instanceof` |
| `Symbol.dispose` / `Symbol.asyncDispose` | `using` / `await using` ([T3.18](#t318-explicit-resource-management-using-and-await-using--new)) |
| `Symbol.species`, `Symbol.isConcatSpreadable`, `Symbol.match`/`replace`/`split` | rarely needed; subclassing and regex hooks |

**How it works.** Symbols are a primitive type (`typeof Symbol() === 'symbol'`). Symbol-keyed properties are skipped by `for...in`, `Object.keys` and `JSON.stringify`, but are *not* private: `Object.getOwnPropertySymbols` and `Reflect.ownKeys` reveal them. `Symbol.for(key)` returns the same symbol for the same key across your whole program (and across iframes).

**Pitfalls.**
- Symbols can't be converted implicitly to strings: `` `${Symbol('x')}` `` throws `TypeError`; use `sym.description` or `String(sym)`.
- They're "hidden", not secret — use `#private` fields for privacy.

**Mentor tip.** Libraries use symbols as protocol keys and brand markers (React marks elements with `Symbol.for('react.element')`-style symbols so JSON from a server can't masquerade as an element). In your own code, the well-known symbols you'll actually implement are `Symbol.iterator` and `Symbol.dispose`.

---

## T3.3 Proxy and Reflect

**Purpose.** A `Proxy` wraps an object and **intercepts fundamental operations** on it — reading, writing, deleting, `in` checks, function calls. It powers reactivity in Vue 3, MobX and Solid stores, validation layers, logging, mocking and Immer-style "mutable-looking" immutable updates.

**Example.**

```js
const target = { name: 'Ada', age: 30, _secret: 'x' };
const guarded = new Proxy(target, {
  get(t, key, receiver) {
    if (typeof key === 'string' && key.startsWith('_')) return undefined; // hide "private" keys
    return Reflect.get(t, key, receiver);
  },
  set(t, key, value, receiver) {
    if (key === 'age' && typeof value !== 'number') throw new TypeError('age must be a number');
    return Reflect.set(t, key, value, receiver);   // must return true on success
  },
  has(t, key) {
    return typeof key === 'string' && key.startsWith('_') ? false : Reflect.has(t, key);
  },
  ownKeys(t) {
    return Reflect.ownKeys(t).filter(k => typeof k !== 'string' || !k.startsWith('_'));
  },
});
console.log(guarded.name, guarded._secret);   // → Ada undefined
console.log('_secret' in guarded);             // → false
console.log(Object.keys(guarded));             // → [ 'name', 'age' ]
guarded.age = 31;
try { guarded.age = 'old'; } catch (e) { console.log(e.message); } // → age must be a number
console.log(target.age);                       // → 31   (writes go through to the target)
```

A tiny reactivity system — the core idea behind Vue 3 and many signal libraries:

```js
let activeEffect = null;
const subscribers = new WeakMap();             // target → Map(key → Set(effects))

function reactive(obj) {
  return new Proxy(obj, {
    get(t, key, r) {
      if (activeEffect) {
        const deps = subscribers.get(t) ?? new Map();
        subscribers.set(t, deps);
        const effects = deps.get(key) ?? new Set();
        deps.set(key, effects);
        effects.add(activeEffect);             // track: "this effect read this key"
      }
      return Reflect.get(t, key, r);
    },
    set(t, key, value, r) {
      const ok = Reflect.set(t, key, value, r);
      subscribers.get(t)?.get(key)?.forEach(fn => fn()); // trigger: re-run effects that read it
      return ok;
    },
  });
}
function effect(fn) { activeEffect = fn; fn(); activeEffect = null; }

const state = reactive({ count: 0 });
effect(() => console.log('count is', state.count)); // → count is 0
state.count++;                                       // → count is 1
state.count = 10;                                    // → count is 10
```

**How it works.** `new Proxy(target, handler)` returns a new object. Every internal operation on it (the spec's `[[Get]]`, `[[Set]]`, `[[HasProperty]]`, `[[DefineOwnProperty]]`, `[[Call]]`, …) first checks the handler for a matching **trap**. There are 13 traps, and `Reflect` has one function with the same name and signature for each — so `Reflect.get(t, key, receiver)` means "do what would have happened without the proxy". The `receiver` argument is the object the operation started on (the proxy, or something inheriting from it); passing it on keeps getters' `this` correct.

| Trap | Intercepts |
|---|---|
| `get`, `set`, `has`, `deleteProperty` | `obj.x`, `obj.x = v`, `'x' in obj`, `delete obj.x` |
| `ownKeys`, `getOwnPropertyDescriptor`, `defineProperty` | `Object.keys`, `for...in`, descriptors |
| `getPrototypeOf`, `setPrototypeOf`, `isExtensible`, `preventExtensions` | prototype and extensibility operations |
| `apply`, `construct` | `fn()`, `new Fn()` (function targets only) |

**Pitfalls.**
- **Overhead**: every property access goes through a function call. Fine for state objects, bad for hot numeric loops.
- **Internal slots and private fields**: `Map`, `Set`, `Date` and class instances with `#fields` keep their data in hidden slots, not properties. Calling `proxy.get('k')` on a proxied `Map` runs `Map.prototype.get` with `this = proxy`, which has no slot → `TypeError`. Libraries work around this by binding methods to the target.
- **Invariants**: the engine forbids lies about non-configurable properties (e.g. a `get` trap can't report a different value for a non-writable, non-configurable property).
- **Identity**: `proxy !== target`, which can confuse `Set` membership and equality checks.
- Cannot be polyfilled or transpiled.

**Mentor tip.** You will rarely write Proxies in app code, but knowing them demystifies "magic" frameworks. When Vue or MobX "just knows" what changed, it's the `get` trap tracking and the `set` trap triggering — as in the 25-line example above.

---

## T3.4 Async iterators, `for await...of`, and `Array.fromAsync` 🆕 New

**Purpose.** Iterate over data that arrives *over time* — paginated APIs, streams, WebSocket messages, file chunks — with a plain loop.

**Example.**

```js
// a fake paginated API so the example runs anywhere
const fakeApi = page => new Promise(r => setTimeout(() => r(page <= 3 ? [`item${page}a`, `item${page}b`] : []), 10));

async function* allItems() {
  for (let page = 1; ; page++) {
    const items = await fakeApi(page);
    if (items.length === 0) return;   // no more pages
    yield* items;                     // yield each item individually
  }
}

for await (const item of allItems()) {
  if (item === 'item2b') break;       // breaking calls return() on the generator → it stops fetching
  console.log(item);
}
// → item1a
// → item1b
// → item2a

// 🆕 Array.fromAsync: collect an async iterable into an array (ES2026)
console.log(await Array.fromAsync(allItems()));
// → [ 'item1a', 'item1b', 'item2a', 'item2b', 'item3a', 'item3b' ]
console.log(await Array.fromAsync([Promise.resolve(1), 2], x => x * 10)); // → [ 10, 20 ]
```

Streams are async iterable:

```js
// browser / Node 18+: read a response body chunk by chunk
const res = await fetch('https://example.com/big.txt');
const decoder = new TextDecoder();
let text = '';
for await (const chunk of res.body) {      // chunk is a Uint8Array
  text += decoder.decode(chunk, { stream: true });
}
```

**How it works.** An **async iterable** has a `[Symbol.asyncIterator]()` method returning an iterator whose `next()` returns a **promise** of `{ value, done }`. `for await` awaits each result before running the loop body, so the loop is strictly **sequential**. An `async function*` is the easy way to write one: you can `await` inside it and `yield` values out. `for await` also accepts ordinary (sync) iterables and awaits each value, which is why it works over an array of promises.

`Array.fromAsync(iterable, mapFn?)` is the async counterpart of `Array.from`: it awaits each value (and each `mapFn` result) one by one and resolves to an array.

**Pitfalls.**
- `for await` over an array of promises is sequential *in reading order*, but the promises were already running; if one rejects early, you may get an unhandled rejection before the loop reaches it. Prefer `Promise.all` for arrays of promises.
- `Array.fromAsync` is **not** a parallel `Promise.all` — it awaits items one after another. Use it for async iterables, not for speed.
- Breaking out of `for await` calls `return()`, which runs the generator's `finally` blocks — put cleanup (closing connections) there.
- `Array.fromAsync` needs Node 22+, Chrome 121+, Firefox 115+, Safari 16.4+.

**Mentor tip.** Async generators are the cleanest way to hide pagination: consumers write a simple `for await` loop and never think about page numbers or cursors. Pair them with `AbortSignal` if the user can navigate away mid-loop.

---

## T3.5 Getters, setters, and property descriptors

**Purpose.** Control what happens when a property is read or written, and control a property's *attributes* (writable? enumerable? deletable?).

**Example.**

```js
const temp = {
  _celsius: 25,
  get fahrenheit() { return this._celsius * 9 / 5 + 32; },
  set fahrenheit(f) { this._celsius = (f - 32) * 5 / 9; },
};
console.log(temp.fahrenheit);        // → 77
temp.fahrenheit = 212;
console.log(temp._celsius);          // → 100

const o = {};
Object.defineProperty(o, 'id', { value: 1, writable: false, enumerable: false, configurable: false });
try { o.id = 2; } catch (e) { console.log(e.constructor.name); } // → TypeError (modules are strict)
console.log(o.id, Object.keys(o));   // → 1 []
console.log(Object.getOwnPropertyDescriptor(o, 'id'));
// → { value: 1, writable: false, enumerable: false, configurable: false }
console.log(Object.getOwnPropertyDescriptor(temp, 'fahrenheit'));
// → { get: [Function: get fahrenheit], set: [Function: set fahrenheit], enumerable: true, configurable: true }

// a lazy, cached property: compute once, then replace the getter with a plain value
const report = {
  get stats() {
    console.log('computing stats…');
    const value = { total: 42 };
    Object.defineProperty(this, 'stats', { value, writable: false });
    return value;
  },
};
report.stats;                         // → computing stats…
console.log(report.stats.total);      // → 42   (no second "computing")
```

**How it works.** Every property has a **descriptor**. A *data* property has `value` and `writable`; an *accessor* property has `get` and/or `set`; both kinds have `enumerable` (shows up in `Object.keys`/`for...in`/spread) and `configurable` (can be deleted or redefined). Properties created by assignment or literals get `true` for all flags; `Object.defineProperty` defaults every omitted flag to `false`.

| Created by | writable | enumerable | configurable |
|---|---|---|---|
| `obj.x = 1` or `{ x: 1 }` | true | true | true |
| `Object.defineProperty(obj, 'x', { value: 1 })` | false | false | false |
| class methods | true | **false** | true |

**Pitfalls.**
- In sloppy (non-module) scripts, writing to a non-writable property fails **silently**. Modules are strict, so it throws.
- A getter that does heavy work runs on *every* access (cache it as above).
- A setter without a getter makes the property read as `undefined`.
- Spread and `Object.assign` *call* getters and copy the values; to copy accessors themselves use `Object.defineProperties(target, Object.getOwnPropertyDescriptors(source))`.

**Mentor tip.** Use getters for **derived values** (`get fullName()`), not for side effects. If reading a property can fail or be slow, make it a method instead so callers see the cost.

---

## T3.6 Immutability: `Object.freeze`, `seal`, `preventExtensions`

**Purpose.** Lock objects against changes — to protect constants and shared config, and to catch accidental mutation early.

**Example.**

```js
const cfg = Object.freeze({ a: 1, nested: { b: 2 } });
try { cfg.a = 2; } catch (e) { console.log(e.constructor.name); } // → TypeError (strict mode)
cfg.nested.b = 99;                    // WORKS — freeze is shallow!
console.log(cfg.a, cfg.nested.b, Object.isFrozen(cfg)); // → 1 99 true

function deepFreeze(obj) {
  for (const value of Object.values(obj)) {
    if (typeof value === 'object' && value !== null && !Object.isFrozen(value)) deepFreeze(value);
  }
  return Object.freeze(obj);
}
const settings = deepFreeze({ theme: { color: 'blue' } });
try { settings.theme.color = 'red'; } catch { console.log('deeply frozen'); } // → deeply frozen

const sealed = Object.seal({ x: 1 });
sealed.x = 2;                          // allowed: values can change
try { sealed.y = 1; } catch { console.log('cannot add'); } // → cannot add
console.log(sealed);                   // → { x: 2 }
```

| Method | Add properties | Delete properties | Change values | Check with |
|---|---|---|---|---|
| `Object.preventExtensions` | ❌ | ✅ | ✅ | `Object.isExtensible` |
| `Object.seal` | ❌ | ❌ | ✅ | `Object.isSealed` |
| `Object.freeze` | ❌ | ❌ | ❌ | `Object.isFrozen` |

**How it works.** `preventExtensions` clears the object's internal *extensible* flag. `seal` additionally makes every property `configurable: false`. `freeze` additionally makes every data property `writable: false`. None of them recurse into nested objects, and they can't be undone.

**Pitfalls.**
- Shallow only — nested objects stay mutable unless you deep-freeze.
- Frozen arrays throw on `push`, `sort` and friends (`toSorted`, `with` still work — they create new arrays).
- Freezing doesn't affect `Map`/`Set` contents (their data is in internal slots, not properties).
- In sloppy scripts, violations fail silently.

**Mentor tip.** Freezing is a debugging and safety tool, not a state-management strategy. For immutable *updates* use spread, `toSorted`, `with` or a library like Immer. (The **Records & Tuples** proposal for built-in deeply immutable values has been withdrawn; its ideas continue in the Stage 2 **Composites** proposal — see [Tier 4](#proposals-still-in-progress).)

---

## T3.7 `WeakRef` and `FinalizationRegistry`

**Purpose.** Hold a reference to an object *without* keeping it alive, and optionally get notified after it's garbage collected. Useful for caches of expensive objects.

**Example.**

```js
let big = { data: new Array(1_000_000).fill(0) };
const ref = new WeakRef(big);
console.log(ref.deref() === big);    // → true   (still strongly referenced by `big`)
big = null;                          // now only the WeakRef points at it
// later, after a GC: ref.deref() may return undefined

// a cache that lets the GC evict entries
class WeakCache {
  #map = new Map();
  #registry = new FinalizationRegistry(key => {
    if (!this.#map.get(key)?.deref()) this.#map.delete(key);   // clean up the dead entry
  });
  set(key, value) {
    this.#map.set(key, new WeakRef(value));
    this.#registry.register(value, key);
  }
  get(key) { return this.#map.get(key)?.deref(); }
}
const cache = new WeakCache();
const image = { pixels: [1, 2, 3] };
cache.set('logo', image);
console.log(cache.get('logo') === image); // → true
```

**How it works.** A `WeakRef` doesn't count as a reference for the garbage collector. `deref()` returns the object if it is still alive, or `undefined`. Within one synchronous run of your code, a `deref()`'d object stays alive (the engine keeps it until the current task ends). `FinalizationRegistry` callbacks run some time *after* collection, as separate tasks — or never.

**Pitfalls.** GC timing is unpredictable and engine-specific; the spec explicitly allows callbacks to never run (for example, when the page closes). Never use these for program correctness (closing files, saving data). Use explicit `close()`/`using` for that ([T3.18](#t318-explicit-resource-management-using-and-await-using--new)).

**Mentor tip.** Try a `WeakMap` first — it covers most "data attached to an object" cases. `WeakRef` is for the rare cache where the *values* should be collectable.

---

## T3.8 Tagged templates

**Purpose.** Process a template literal with your own function — to escape HTML, build safe SQL, parse CSS-in-JS or GraphQL, or create DSLs.

**Example.**

```js
const escapeHtml = s => s.replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);

function html(strings, ...values) {
  return strings.reduce((out, str, i) =>
    out + str + (i < values.length ? escapeHtml(String(values[i])) : ''), '');
}
const evil = '<img src=x onerror=alert(1)>';
console.log(html`<p>${evil}</p>`);
// → <p>&#60;img src=x onerror=alert(1)&#62;</p>

// see exactly what a tag receives
function inspect(strings, ...values) { return { strings: [...strings], raw: strings.raw, values }; }
console.log(inspect`a${1}b${2}c`);
// → { strings: [ 'a', 'b', 'c' ], raw: [ 'a', 'b', 'c' ], values: [ 1, 2 ] }

// a "parameterized query" tag: values never become part of the SQL text
function sql(strings, ...values) {
  return { text: strings.reduce((q, s, i) => q + `$${i}` + s), values };
}
const id = "1; DROP TABLE users";
console.log(sql`SELECT * FROM users WHERE id = ${id}`);
// → { text: 'SELECT * FROM users WHERE id = $1', values: [ '1; DROP TABLE users' ] }

console.log(String.raw`C:\new\table`);   // → C:\new\table  (escape sequences NOT processed)
```

**How it works.** ``tag`a${x}b` `` calls `tag(strings, x)`. `strings` is a frozen array of the literal pieces (always one more than the values), with a `.raw` property holding the unprocessed source text (backslashes intact). The `strings` array is created once per call site and reused, so libraries can cache work keyed by it. The tag can return **anything**, not just a string — `lit-html` returns template objects, `gql` returns a parsed document.

**Pitfalls.** `${}` values arrive as their real types (objects, arrays, functions), not strings. A naïve tag that just concatenates gives no protection — the escaping must actually happen.

**Mentor tip.** You'll consume tagged templates far more than write them: `styled-components`, Emotion, `lit`, `graphql-tag`, and database libraries such as `postgres` and Prisma's `$queryRaw`. When you see one, remember the values are passed separately — that's where the safety comes from.

---

## T3.9 Regular expression features

**Purpose.** Modern regex syntax makes patterns more readable (named groups), more correct with Unicode (`u`/`v` flags) and safer to build from user input (`RegExp.escape`).

**Example.**

| Feature | Example | What it gives you |
|---|---|---|
| Named capture groups | `/(?<year>\d{4})/` | `match.groups.year` instead of `match[1]` |
| Lookbehind | `/(?<=\$)\d+/` | match only when preceded by something |
| `s` (dotAll) flag | `/a.b/s` | `.` also matches newlines |
| Unicode property escapes | `/\p{Script=Greek}/u` | match by Unicode category |
| `d` flag (indices) | `/a(b)/d` | start/end positions of each group |
| `matchAll` | `str.matchAll(/x/g)` | iterate over every match with groups |
| `v` flag 🆕 | `/[\p{L}--[a-z]]/v` | set subtraction/intersection, string properties |
| Duplicate named groups 🆕 | `/(?<y>\d{4})-\d\d\|\d\d-(?<y>\d{4})/` | same name in different alternatives |
| Modifiers 🆕 | `/(?i:hello) World/` | turn flags on/off for part of a pattern |
| `RegExp.escape` 🆕 | `RegExp.escape('a.b')` | safely embed user text in a pattern |

```js
const m = '2026-12-23'.match(/(?<year>\d{4})-(?<month>\d{2})-(?<day>\d{2})/);
console.log(m.groups.year, m.groups.month);       // → 2026 12
console.log('2026-12-23'.replace(/(?<y>\d{4})-(?<m>\d\d)-(?<d>\d\d)/, '$<d>/$<m>/$<y>')); // → 23/12/2026

console.log('price: $30'.match(/(?<=\$)\d+/)[0]);  // → 30   (lookbehind)
console.log([...'a1 b2'.matchAll(/[a-z](\d)/g)].map(x => x[1])); // → [ '1', '2' ]
console.log(/\p{Script=Greek}/u.test('α'));       // → true
const d = /a(?<x>b)/d.exec('zab');
console.log(d.indices.groups.x);                  // → [ 2, 3 ]

// 🆕 v flag: set subtraction — "emoji that are not ASCII"
console.log(/[\p{Emoji}--\p{ASCII}]/v.test('😀'), /[\p{Emoji}--\p{ASCII}]/v.test('1')); // → true false
console.log(/\p{Emoji}/u.test('1'));               // → true  (surprise: digits have the Emoji property!)

// 🆕 duplicate named groups: both alternatives can define `y`
const year = s => s.match(/(?<y>\d{4})-\d\d|\d\d-(?<y>\d{4})/).groups.y;
console.log(year('2026-12'), year('12-2026'));    // → 2026 2026

// 🆕 modifiers: case-insensitive only inside the group
console.log(/(?i:hello) World/.test('HELLO World'), /(?i:hello) World/.test('hello WORLD')); // → true false

// 🆕 RegExp.escape: build a pattern from user input safely
const userInput = '1+1=2';
console.log(RegExp.escape(userInput));            // → \x31\+1\x3d2
console.log(new RegExp(RegExp.escape(userInput)).test('is 1+1=2?')); // → true
console.log(new RegExp(userInput).test('is 1+1=2?')); // → false  ('+' was treated as a quantifier)
```

**How it works.** The `u` flag makes the pattern work on code points instead of UTF-16 units and enables `\p{…}`. The `v` flag ("unicodeSets") is a stricter superset of `u` that adds set operations inside classes (`--` difference, `&&` intersection, nested classes) and properties of strings (like `\p{RGI_Emoji}`, which matches multi-code-point emoji). `RegExp.escape` escapes every regex syntax character, and also escapes a leading letter or digit (as `\x31` etc.) plus characters such as `=` and `-`, so the result is safe in *any* position of a pattern — that's why the output looks unusual.

**Pitfalls.**
- A regex with the `g` or `y` flag keeps `lastIndex` between `.test()`/`.exec()` calls — the classic "works every other time" bug:

```js
const re = /a/g;
console.log(re.test('a'), re.test('a'), re.test('a')); // → true false true
```

- **Catastrophic backtracking (ReDoS):** nested quantifiers like `/(a+)+$/` can take exponential time on crafted input and freeze a server or tab. Keep patterns simple and anchored, and limit input length.
- `u` and `v` can't be combined; `v` rejects some characters unescaped in classes (e.g. `(`, `|`) that `u` allowed.
- Support: `v` flag needs Node 20+; modifiers and duplicate named groups need Node 23+ (so Node 24 LTS), Chrome 125+, Firefox 129–132+, Safari 17–26; `RegExp.escape` needs Node 24+, Chrome 136+, Firefox 134+, Safari 18.2+.

**Mentor tip.** Prefer named groups for anything you'll read later, use `RegExp.escape` (never hand-rolled escaping) when building patterns from data, and test regexes on a site like regex101 with the JavaScript flavour selected.

---

## T3.10 Intl APIs

**Purpose.** Locale-aware formatting and comparison — numbers, currencies, dates, relative times, plurals, lists, sorting and text segmentation — built in, with no libraries. `Intl` is specified by **ECMA-402**, a companion standard to ECMA-262.

**Example.**

```js
new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(1234.5); // → '$1,234.50'
new Intl.NumberFormat('de-DE').format(1234567.891);                                    // → '1.234.567,891'
new Intl.NumberFormat('en-IN').format(12345678.9);                                     // → '1,23,45,678.9'
new Intl.NumberFormat('en', { notation: 'compact' }).format(1234567);                  // → '1.2M'

new Intl.DateTimeFormat('en-GB', { dateStyle: 'long', timeZone: 'UTC' })
  .format(new Date(Date.UTC(2026, 11, 23)));                                           // → '23 December 2026'
new Intl.RelativeTimeFormat('en', { numeric: 'auto' }).format(-1, 'day');              // → 'yesterday'

new Intl.PluralRules('en').select(1);                                                  // → 'one'
new Intl.PluralRules('en', { type: 'ordinal' }).select(2);                             // → 'two'  (as in "2nd")
new Intl.ListFormat('en', { type: 'conjunction' }).format(['a', 'b', 'c']);            // → 'a, b, and c'

['ä', 'z', 'a'].sort(new Intl.Collator('de').compare);                                 // → ['a', 'ä', 'z']
['ä', 'z', 'a'].sort();                                                                // → ['a', 'z', 'ä'] (code-unit order)

// graphemes: what a user sees as ONE character
const family = '👨‍👩‍👧';
console.log(family.length, [...family].length,
  [...new Intl.Segmenter('en', { granularity: 'grapheme' }).segment(family)].length); // → 8 5 1

// Intl.DurationFormat 🆕 (ECMA-402)
new Intl.DurationFormat('en', { style: 'long' }).format({ hours: 1, minutes: 30 });   // → '1 hour, 30 minutes'
new Intl.DurationFormat('en', { style: 'digital' }).format({ hours: 1, minutes: 5, seconds: 9 }); // → '1:05:09'
```

A practical ordinal helper ("1st", "2nd", "3rd", "4th"):

```js
const suffixes = { one: 'st', two: 'nd', few: 'rd', other: 'th' };
const pr = new Intl.PluralRules('en', { type: 'ordinal' });
const ordinal = n => `${n}${suffixes[pr.select(n)]}`;
console.log([1, 2, 3, 4, 11, 22].map(ordinal)); // → [ '1st', '2nd', '3rd', '4th', '11th', '22nd' ]
```

**How it works.** Each `Intl` constructor takes a locale (a BCP 47 tag like `'en-GB'`, or an array of fallbacks) and options, does the expensive setup (loading locale data from the engine's ICU library) once, and returns a formatter whose `format` method you can call many times. `Date.prototype.toLocaleDateString`, `Number.prototype.toLocaleString` and `String.prototype.localeCompare` use the same machinery but rebuild it on every call.

**Pitfalls.**
- Creating a new formatter inside a loop or a React render is slow — create it once and reuse it.
- Output strings can contain non-breaking or narrow no-break spaces (e.g. in `fr-FR` numbers or some time formats); don't compare them against hand-typed strings in tests.
- Output can differ slightly between engines and ICU versions — never parse formatted strings back.
- Without an explicit `timeZone`, dates format in the user's local zone.

**Mentor tip.** Never hand-roll date, currency or plural formatting. Wrap your formatters in a small module (`formatMoney`, `formatDate`) that takes the current locale, and your app is ready for internationalization from day one.

---

## T3.11 BigInt

**Purpose.** Arbitrary-precision integers. Regular numbers are 64-bit floats and are only exact up to 2^53 − 1.

**Example.**

```js
console.log(Number.MAX_SAFE_INTEGER);     // → 9007199254740991
console.log(9007199254740993);            // → 9007199254740992   (precision lost!)
console.log(9007199254740993n);           // → 9007199254740993n
console.log(10n ** 20n);                  // → 100000000000000000000n
console.log(BigInt(10) + 5n);             // → 15n
console.log(7n / 2n);                     // → 3n   (integer division, truncates)
console.log(typeof 1n, 1n == 1, 1n === 1); // → bigint true false
console.log(BigInt.asUintN(64, -1n));     // → 18446744073709551615n
try { 1n + 1; } catch (e) { console.log(e.constructor.name); } // → TypeError (no mixing)

// IDs from an API that exceed 2^53 must stay strings or BigInt
const tweetId = '1798020000000123456';
console.log(Number(tweetId));             // → 1798020000000123400   (corrupted!)
console.log(BigInt(tweetId));             // → 1798020000000123456n
```

**How it works.** `BigInt` is a separate primitive type with its own operators. Numbers and BigInts never convert implicitly (to avoid silent precision loss), except in comparisons (`1n < 2`) and loose equality. Division truncates toward zero. There's no unsigned right shift (`>>>`) for BigInt.

**Pitfalls.**
- `JSON.stringify({ n: 1n })` throws `TypeError`. Convert to a string, or define `BigInt.prototype.toJSON` carefully. `JSON.parse` turns big numbers into imprecise floats — use the source-text reviver ([T3.17](#t317-json-modules-import-attributes-and-jsonparse-source-text--new)).
- `Math.*` functions don't accept BigInt.
- BigInt arithmetic is slower than number arithmetic.

**Mentor tip.** Use BigInt for 64-bit IDs, cryptography and exact integer arithmetic on huge values. For money, integer minor units (cents) in ordinary numbers are fine up to about 90 trillion dollars.

---

## T3.12 Labeled statements

**Purpose.** Break out of, or continue, an **outer** loop from inside a nested one.

**Example.**

```js
const grid = [[1, 2, 3], [4, -1, 6], [7, 8, 9]];
const target = 8;
let found = null;

outer: for (const [r, row] of grid.entries()) {
  for (const [c, cell] of row.entries()) {
    if (cell < 0) continue outer;          // skip the rest of this row
    if (cell === target) { found = [r, c]; break outer; } // exit both loops
  }
}
console.log(found);                        // → [ 2, 1 ]
```

**How it works.** A label names a statement; `break label` jumps to the end of that statement, and `continue label` jumps to the next iteration of that labeled loop.

**Pitfalls.** Labels make control flow harder to follow; they're rare in modern code. Remember that `{ a: 1 }` at the start of an arrow-function body is parsed as a label — a common surprise.

**Mentor tip.** Usually an early `return` from a small helper function (`findInGrid(grid, target)`) is clearer than a label. Know labels so you can read them.

---

## T3.13 Error `cause`, `AggregateError`, and `Error.isError` 🆕 New

**Purpose.** Keep the original error when you wrap it with more context, represent several failures at once, and reliably detect real error objects.

**Example.**

```js
async function loadProfile() {
  try {
    throw new TypeError('NetworkError when attempting to fetch resource.'); // stand-in for a failed fetch
  } catch (err) {
    throw new Error('Failed to load profile', { cause: err });  // add context, keep the original
  }
}
try { await loadProfile(); }
catch (e) {
  console.log(e.message);          // → Failed to load profile
  console.log(e.cause.name);       // → TypeError
}

const agg = new AggregateError([new Error('a'), new Error('b')], 'Two uploads failed');
console.log(agg.message, agg.errors.length); // → Two uploads failed 2

// 🆕 Error.isError (ES2026): a reliable "is this a real Error?" check
console.log(Error.isError(new TypeError('x')));                    // → true
console.log(Error.isError({ name: 'Error', message: 'fake' }));    // → false
console.log(Error.isError(Object.create(Error.prototype)));        // → false (looks like one, isn't)
console.log(Object.create(Error.prototype) instanceof Error);      // → true  (instanceof is fooled)
```

**How it works.** Every `Error` constructor accepts an options object; `cause` is stored as an own property. DevTools and Node print the cause chain in stack traces. `AggregateError(errors, message)` holds an `errors` array — `Promise.any` uses it. `Error.isError(value)` checks for the internal `[[ErrorData]]` slot that only genuine error objects have, so it works across realms (iframes, Node `vm` contexts) where `instanceof Error` fails, and it can't be fooled by objects that merely inherit from `Error.prototype`.

**Pitfalls.**
- Don't lose the cause: `throw new Error(err.message)` throws away the original stack.
- `Error.isError` is new (Node 24.3+, Chrome 134+, Firefox 138+). Safari has shipped it since 18.4 with one known gap: it returns `false` for `DOMException` objects (such as the `AbortError` from a cancelled `fetch`); the fix was only in Safari Technology Preview when this was checked, so MDN still lists the feature as "limited availability". If you support Safari, fall back to `value instanceof Error` for that case, and on older targets in general.

**Mentor tip.** In a `catch` block the value is `unknown` (anything can be thrown). A small helper — `const toError = e => Error.isError(e) ? e : new Error(String(e))` — at your error boundary makes the rest of your code simpler.

---

## T3.14 `Promise.withResolvers` and `Promise.try` 🆕 New

**Purpose.** `withResolvers` creates a promise *and* its `resolve`/`reject` functions in one step, for when the code that settles it lives elsewhere. `try` starts a promise chain from a function that might throw synchronously **or** return a promise.

**Example.**

```js
// withResolvers: turn a one-time event into a promise
function nextMessage(emitter) {
  const { promise, resolve, reject } = Promise.withResolvers();
  emitter.once('message', resolve);
  emitter.once('error', reject);
  return promise;
}

import { EventEmitter } from 'node:events';
const bus = new EventEmitter();
setTimeout(() => bus.emit('message', 'hello'), 10);
console.log(await nextMessage(bus));          // → hello

// before: the "deferred" boilerplate
let resolveOld;
const oldStyle = new Promise(r => { resolveOld = r; });

// try: sync throws become rejections, and fn runs immediately
const parse = text => Promise.try(() => JSON.parse(text));
await parse('{"ok":true}').then(v => console.log(v));            // → { ok: true }
await parse('{bad').catch(e => console.log('rejected:', e.name)); // → rejected: SyntaxError

// arguments are forwarded
console.log(await Promise.try((a, b) => a + b, 2, 3));          // → 5

// timing difference vs Promise.resolve().then(fn)
const order = [];
Promise.try(() => order.push('try runs now'));
Promise.resolve().then(() => order.push('then runs later'));
order.push('sync');
await null;
console.log(order);  // → [ 'try runs now', 'sync', 'then runs later' ]
```

**How it works.** `Promise.withResolvers()` returns `{ promise, resolve, reject }` — exactly what you used to extract from the executor by hand. `Promise.try(fn, ...args)` calls `fn(...args)` **synchronously**; a returned value or promise becomes the result, and a synchronous `throw` becomes a rejection instead of escaping. `Promise.resolve().then(fn)` would also catch the throw, but it delays `fn` by a microtask.

**Pitfalls.**
- With `withResolvers`, make sure every path eventually calls `resolve` or `reject`, or the promise stays pending forever (and anything awaiting it hangs).
- Support: `withResolvers` needs Node 22+; `Promise.try` needs Node 23+ (Node 24 LTS), Chrome 128+, Firefox 134+, Safari 18.2+.

**Mentor tip.** `withResolvers` is ideal for queues, "wait until ready" flags and wrapping event emitters. `Promise.try` is ideal at API boundaries where a callback supplied by someone else may be sync or async.

---

## T3.15 Set methods 🆕 New

**Purpose.** Built-in set algebra — union, intersection, difference and relationship checks — without converting to arrays.

**Example.**

```js
const a = new Set([1, 2, 3]), b = new Set([3, 4]);
console.log(a.union(b));                      // → Set(4) { 1, 2, 3, 4 }
console.log(a.intersection(b));               // → Set(1) { 3 }
console.log(a.difference(b));                 // → Set(2) { 1, 2 }
console.log(a.symmetricDifference(b));        // → Set(3) { 1, 2, 4 }
console.log(a.isSubsetOf(b));                 // → false
console.log(a.isSupersetOf(new Set([1])));    // → true
console.log(a.isDisjointFrom(new Set([9])));  // → true

// a realistic use: permissions
const required = new Set(['read', 'write']);
const granted = new Set(['read']);
console.log(required.isSubsetOf(granted));            // → false
console.log([...required.difference(granted)]);       // → [ 'write' ]  (what's missing)

// the argument can be any "set-like" — e.g. a Map (its keys are used)
const roles = new Map([['admin', true], ['editor', true]]);
console.log(new Set(['admin', 'guest']).intersection(roles)); // → Set(1) { 'admin' }
```

**How it works.** The methods return **new** Sets and never modify the receiver. The argument must be *set-like*: it needs a numeric `size`, a `has()` method and a `keys()` method. That's why a `Map` works but a plain array does not (`a.union([4])` throws `TypeError`; wrap it: `a.union(new Set([4]))`). The algorithms pick whichever side is smaller to iterate, so they're efficient.

**Pitfalls.**
- Arrays are not set-like — wrap them in `new Set()`.
- Membership uses SameValueZero, so objects are compared by reference.
- Support: Node 22+, Chrome 122+, Firefox 127+, Safari 17+.

**Mentor tip.** Anywhere you see `arr1.filter(x => arr2.includes(x))` (O(n·m)), consider Sets: `new Set(arr1).intersection(new Set(arr2))` is clearer and linear.

---

## T3.16 Iterator helpers 🆕 New

**Purpose.** Array-style methods (`map`, `filter`, `take`, …) on **any iterator**, evaluated **lazily** — no intermediate arrays, and they work on infinite sequences.

**Example.**

```js
function* naturals() { let n = 1; while (true) yield n++; }

const firstOddSquares = naturals()
  .filter(n => n % 2 === 1)
  .map(n => n * n)
  .take(3)
  .toArray();
console.log(firstOddSquares);                       // → [ 1, 9, 25 ]

// arrays are iterables, not iterators — call .values() first
console.log([1, 2, 3].values().map(x => x * 2).toArray()); // → [ 2, 4, 6 ]

// Maps, Sets and strings give you iterators too
const scores = new Map([['ada', 90], ['bo', 40], ['cy', 75]]);
console.log(scores.entries().filter(([, s]) => s >= 50).map(([name]) => name).toArray()); // → [ 'ada', 'cy' ]

// other helpers
console.log(naturals().drop(5).take(2).toArray());  // → [ 6, 7 ]
console.log(naturals().take(4).reduce((a, b) => a + b, 0)); // → 10
console.log(naturals().some(n => n > 100));         // → true (stops as soon as it finds one)
console.log(naturals().find(n => n % 7 === 0));     // → 7
console.log(['a b', 'c'].values().flatMap(s => s.split(' ')).toArray()); // → [ 'a', 'b', 'c' ]

// Iterator.from wraps any iterable or iterator-like object
console.log(Iterator.from({ next() { return { done: true, value: undefined }; } }).toArray()); // → []
```

Laziness, visible:

```js
const log = [];
const lazy = [1, 2, 3, 4].values()
  .map(x => { log.push(`map ${x}`); return x * 10; })
  .filter(x => { log.push(`filter ${x}`); return x > 15; })
  .take(1);
console.log(log.length);   // → 0      nothing has run yet
console.log([...lazy]);    // → [ 20 ]
console.log(log);          // → [ 'map 1', 'filter 10', 'map 2', 'filter 20' ]  — stopped early
```

`Iterator.concat` 🆕 (ES2026) — chain several iterables into one lazy sequence:

```js
// Node 26+, Chrome 146+, Firefox 147+, Safari 26.4+
function* naturals() { let n = 1; while (true) yield n++; }
const all = Iterator.concat([1, 2], new Set([3]), naturals().take(2));
console.log(all.toArray());  // → [ 1, 2, 3, 1, 2 ]
```

**How it works.** All built-in iterators inherit from `Iterator.prototype`, which now holds the helpers: `map`, `filter`, `take`, `drop`, `flatMap` return new *lazy* iterators; `reduce`, `toArray`, `forEach`, `some`, `every`, `find` consume the iterator. Each value flows through the whole chain one at a time (as the log above shows), so `take(3)` on an infinite generator finishes after three matches.

**Pitfalls.**
- Iterators are single-use: after `toArray()`, the iterator is exhausted.
- No `length`, indexing, `sort`, or `reverse` — those need all values at once; collect with `toArray()` first.
- Async iterators don't have these helpers yet (the async iterator helpers proposal is at Stage 2).
- Support: Node 22+, Chrome 122+, Firefox 131+, Safari 18.4+. `Iterator.concat` is much newer (not in Node 24).
- Already finished and coming in ES2027: `Iterator.zip`, `chunks()`/`windows()`, `includes()` and `join()` — check support before using them.

**Mentor tip.** Use iterator helpers when the source is a generator, a `Map`/`Set`, or something large or infinite, and you only need part of it. For small arrays you'll render anyway, plain array methods are just as good and more familiar.

---

## T3.17 JSON modules, import attributes, and `JSON.parse` source text 🆕 New

**Purpose.** Import JSON files directly as modules — safely — and parse JSON without losing precision on big numbers.

**Example.**

```js
// static import of a JSON module
import config from './config.json' with { type: 'json' };
console.log(config.apiUrl);

// dynamic import with attributes
const { default: data } = await import('./data.json', { with: { type: 'json' } });
```

`JSON.parse` source text access 🆕 (ES2026):

```js
const text = '{"id": 12345678901234567890, "price": 9.99}';
console.log(JSON.parse(text).id);              // → 12345678901234567000  (precision silently lost)

// the reviver's third argument gives you the original source text of primitives
const exact = JSON.parse(text, (key, value, context) =>
  key === 'id' ? BigInt(context.source) : value);
console.log(exact.id);                          // → 12345678901234567890n

// and JSON.rawJSON lets stringify emit exact numeric text
console.log(JSON.stringify({ id: JSON.rawJSON('12345678901234567890') })); // → {"id":12345678901234567890}
console.log(JSON.isRawJSON(JSON.rawJSON('1')));  // → true
```

**How it works.** **Import attributes** (`with { … }`) pass extra information to the host about *how* to load a module. `type: 'json'` tells it to parse the file as JSON and expose it as the default export — and to **fail** if the server sends JavaScript instead. That matters for security: without the attribute, a compromised server could answer a request for `config.json` with executable JS. JSON modules have only a default export (no named exports), and the parsed object is shared by every importer.

The `JSON.parse` reviver now receives a third argument, `context`, which has a `source` property holding the exact original text for primitive values. `JSON.rawJSON(text)` creates a special frozen object that `JSON.stringify` outputs verbatim.

**Pitfalls.**
- The older syntax `import x from './a.json' assert { type: 'json' }` was replaced by `with` and has been removed from engines (Node 22+, Chrome 126+). Update old code.
- `import { apiUrl } from './config.json' with { type: 'json' }` fails — JSON modules only have a default export.
- The JSON object is shared and mutable — mutating it affects every importer.
- Support: import attributes with JSON modules work in Node 20.10+ (stable in current LTS), Chrome 123+, Firefox 138+, Safari 17.2+. Bundlers like Vite also support them. `context.source`/`JSON.rawJSON` work in Node 22+ (Node 24 confirmed) and in all major browsers: MDN marks them "Baseline 2025, newly available since March 2025", which includes Safari.

**Mentor tip.** In bundled apps you've probably imported JSON without attributes — the bundler handled it. Add `with { type: 'json' }` anyway: it's the standard, it works natively in Node and browsers, and tools are moving to require it.

---

## T3.18 Explicit resource management: `using` and `await using` 🆕 New

**Status:** Stage 4 (finished) and queued for **ES2027**. Already shipping in Node 24+, Chrome 134+ and Firefox 141+; Safari support is newer — check MDN. TypeScript 5.2+ understands and can transpile the syntax.

**Purpose.** Guarantee that resources — file handles, database connections, locks, subscriptions, timers — are cleaned up when they go out of scope, even on errors, without nested `try/finally` blocks. It's the JavaScript version of C#'s `using` and Python's `with`.

**Example.**

```js
function openResource(name) {
  console.log(`open ${name}`);
  return {
    name,
    [Symbol.dispose]() { console.log(`close ${name}`); },   // called automatically
  };
}

function work() {
  using a = openResource('A');
  using b = openResource('B');
  console.log('working with', a.name, b.name);
  // no cleanup code needed here
}                                       // disposed in REVERSE order: B, then A
work();
// → open A
// → open B
// → working with A B
// → close B
// → close A

// cleanup runs even when an error is thrown
try {
  using r = openResource('C');
  throw new Error('oops');
} catch (e) { console.log('caught', e.message); }
// → open C
// → close C
// → caught oops
```

Async disposal and `DisposableStack`:

```js
async function connect(name) {
  return {
    name,
    async [Symbol.asyncDispose]() { await new Promise(r => setTimeout(r, 5)); console.log(`disconnected ${name}`); },
  };
}
{
  await using db = await connect('db');   // [Symbol.asyncDispose]() is awaited at block exit
  console.log('querying', db.name);
}
// → querying db
// → disconnected db

// DisposableStack: collect cleanups dynamically, or adapt APIs that don't implement Symbol.dispose
function setupListeners(target) {
  using stack = new DisposableStack();
  const onTick = () => {};
  target.addEventListener('tick', onTick);
  stack.defer(() => { target.removeEventListener('tick', onTick); console.log('listener removed'); });
  const timer = stack.adopt(setInterval(() => {}, 1000), id => { clearInterval(id); console.log('timer cleared'); });
  return stack.move();                    // transfer ownership out so cleanup does NOT happen here
}
const cleanup = setupListeners(new EventTarget());
cleanup.dispose();
// → timer cleared
// → listener removed
```

**How it works.** A `using` declaration is like `const`, but when the enclosing block exits — normally, via `return`/`break`, or by an exception — the engine calls the value's `[Symbol.dispose]()` method. Multiple resources are disposed in reverse order of declaration (like a stack). `await using` calls and awaits `[Symbol.asyncDispose]()` (falling back to `[Symbol.dispose]`). The value may be `null` or `undefined`, which is skipped — handy for optional resources. If both the block and a disposer throw, you get a `SuppressedError` whose `error` is the disposal error and whose `suppressed` is the original one, so nothing is silently lost.

What it replaces:

```js
// before
const handle = openResource('D');
try {
  /* use handle */
} finally {
  handle[Symbol.dispose]();
}
// after
{
  using handle2 = openResource('E');
  /* use handle2 */
}
```

`DisposableStack` (and `AsyncDisposableStack`) has `use(value)` (register a disposable), `adopt(value, onDispose)` (register a value with a custom cleanup), `defer(fn)` (register a callback), `move()` (transfer everything to a new stack) and `dispose()`.

**Pitfalls.**
- `using` is only allowed in blocks, functions and modules — not at the top level of a classic script — and not with destructuring (`using { a } = x` is a syntax error).
- The value must have `[Symbol.dispose]` (or be `null`/`undefined`), otherwise a `TypeError` is thrown at the declaration.
- `await using` needs an async context (an async function or module top level).
- Not supported in older engines; transpile with TypeScript or Babel if you target them.

**Mentor tip.** Make your own resource-like classes (connections, subscriptions, temporary DOM overlays) implement `[Symbol.dispose]`. Callers then get guaranteed cleanup with one keyword, and code reviews stop finding missing `finally` blocks.

---

## T3.19 Typed arrays, `ArrayBuffer`, `Float16Array`, and base64 🆕 New

**Purpose.** Work with raw binary data efficiently — files, images, audio, network protocols, WebGL/WebGPU buffers, WebAssembly memory.

**Example.**

```js
const buf = new ArrayBuffer(8);              // 8 raw bytes, all zero
const view = new DataView(buf);
view.setInt16(0, 258);                       // DataView defaults to big-endian
const u8 = new Uint8Array(buf);              // a "view" over the same memory
console.log(u8);                             // → Uint8Array(8) [ 1, 2, 0, 0, 0, 0, 0, 0 ]
u8[7] = 255;
console.log(view.getUint8(7));               // → 255  (same bytes, different view)
console.log(new Float32Array([1.5, 2.5]));   // → Float32Array(2) [ 1.5, 2.5 ]
console.log(new Uint8Array([300, -1]));      // → Uint8Array(2) [ 44, 255 ]  (values wrap modulo 256)
console.log(new Uint8ClampedArray([300, -1])); // → Uint8ClampedArray(2) [ 255, 0 ]  (canvas pixels clamp)

// 🆕 resizable and transferable ArrayBuffers (ES2024)
const rb = new ArrayBuffer(8, { maxByteLength: 16 });
rb.resize(12);
console.log(rb.byteLength, rb.resizable);    // → 12 true
const moved = rb.transfer();                 // move ownership; the old buffer becomes detached
console.log(rb.byteLength, rb.detached, moved.byteLength); // → 0 true 12

// 🆕 half-precision floats (ES2025) — common in GPU and machine-learning data
console.log(Math.f16round(1.1));             // → 1.099609375
console.log(new Float16Array([1.1, 70000])); // → Float16Array(2) [ 1.099609375, Infinity ]
```

Base64 and hex on `Uint8Array` 🆕 (ES2026 — Node 25+, Chrome 140+, Firefox 133+, Safari 18.2+):

```js
const bytes = new TextEncoder().encode('Hi!');           // Uint8Array [72, 105, 33]
console.log(bytes.toBase64());                            // → SGkh
console.log(bytes.toHex());                               // → 486921
console.log(new TextDecoder().decode(Uint8Array.fromBase64('SGkh'))); // → Hi!
console.log(Uint8Array.fromHex('486921'));                // → Uint8Array(3) [ 72, 105, 33 ]
console.log(new Uint8Array([251, 255]).toBase64({ alphabet: 'base64url', omitPadding: true })); // → -_8
// old way: btoa(String.fromCharCode(...bytes)) — only for small data, and breaks on non-Latin-1 text
```

`Math.sumPrecise` 🆕 (ES2026 — Chrome 147+, Firefox 137+, Safari 26.2+; not yet in Node at the time of writing):

```js
console.log([0.1, 0.2, 0.3].reduce((a, b) => a + b));  // → 0.6000000000000001
console.log(Math.sumPrecise([0.1, 0.2, 0.3]));          // → 0.6
console.log(Math.sumPrecise([1e20, 0.1, -1e20]));       // → 0.1  (a naive loop gives 0)
```

**How it works.** An `ArrayBuffer` is a fixed block of bytes with no interpretation. **Typed arrays** (`Uint8Array`, `Int16Array`, `Float32Array`, `Float64Array`, `BigInt64Array`, `Float16Array`, …) and `DataView` are *views* that interpret those bytes as numbers; several views can share one buffer. Typed arrays use the platform's byte order (little-endian on practically all hardware), while `DataView` lets you choose explicitly — use it for network and file formats. `transfer()` moves the memory to a new buffer without copying, *detaching* the old one (length 0, unusable); `postMessage(buf, [buf])` does the same across threads. `Math.sumPrecise` adds all values as if with infinite precision and rounds only once at the end, avoiding accumulated floating-point error.

**Pitfalls.**
- Out-of-range values wrap (`Uint8Array`) or clamp (`Uint8ClampedArray`) silently.
- Typed arrays have a fixed length (except views over resizable buffers) — no `push`.
- Using a detached buffer throws `TypeError`.
- `Math.sumPrecise` and the base64 methods are very new; feature-detect (`'toBase64' in Uint8Array.prototype`) and fall back.

**Mentor tip.** In frontend work you'll meet binary data when handling uploads (`File` → `arrayBuffer()`), canvas pixels (`ImageData.data` is a `Uint8ClampedArray`), crypto (`crypto.subtle` works with buffers) and WebSockets. Knowing that a typed array is just a *view* over bytes makes all of these click.

---

## T3.20 Temporal 🆕 New

**Status:** Stage 4 (finished) and queued for **ES2027**. Shipping in Chrome 144+, Firefox 139+ and Node 26+; Safari support is more recent — check MDN. For older targets use a polyfill (`temporal-polyfill` or `@js-temporal/polyfill`). Node 24 has an incomplete implementation behind the `--harmony-temporal` flag, useful only for experiments.

**Purpose.** A modern date/time API to replace `Date`, which is mutable, uses 0-based months, only knows UTC and the local zone, parses strings inconsistently, and makes arithmetic across daylight-saving changes error-prone.

**Example.**

```js
// Plain types: no time zone attached — a calendar date, a wall-clock time
const date = Temporal.PlainDate.from('2026-12-23');
console.log(date.add({ months: 2 }).toString());     // → 2027-02-23
console.log(date.month, date.dayOfWeek);              // → 12 3   (months are 1-based! Wednesday = 3)
console.log(Temporal.PlainDate.from('2026-01-31').add({ months: 1 }).toString()); // → 2026-02-28 (clamped)
console.log(Temporal.PlainDate.from({ year: 2026, month: 2, day: 30 }).toString()); // → 2026-02-28 (overflow: 'constrain')

// differences
const start = Temporal.PlainDate.from('2026-12-23');
const end = Temporal.PlainDate.from('2027-03-01');
console.log(start.until(end).toString());                          // → P68D
console.log(start.until(end, { largestUnit: 'month' }).toString()); // → P2M6D
console.log(Temporal.PlainDate.compare(start, end));               // → -1

// ZonedDateTime: an exact moment in a specific time zone
const meeting = Temporal.ZonedDateTime.from('2026-12-23T10:00[Europe/London]');
console.log(meeting.withTimeZone('Asia/Kolkata').toString());
// → 2026-12-23T15:30:00+05:30[Asia/Kolkata]
// (Node 24's experimental flag build prints the legacy alias [Asia/Calcutta]; finished engines keep the name you gave)

// daylight saving handled correctly: the UK clocks go forward on 2026-03-29
const beforeDst = Temporal.ZonedDateTime.from('2026-03-28T12:00[Europe/London]');
console.log(beforeDst.add({ days: 1 }).toString());   // → 2026-03-29T12:00:00+01:00[Europe/London]  (same wall time)
console.log(beforeDst.add({ hours: 24 }).toString()); // → 2026-03-29T13:00:00+01:00[Europe/London]  (exactly 24h later)

// Durations
const d = Temporal.Duration.from({ hours: 1, minutes: 90 });
console.log(d.round({ largestUnit: 'hour' }).toString(), d.total('minute')); // → PT2H30M 150

// "now"
const today = Temporal.Now.plainDateISO();
const instant = Temporal.Now.instant();               // exact UTC moment, like Date.now() but nanosecond-precise
```

| Type | Represents | Example use |
|---|---|---|
| `Temporal.Instant` | an exact moment (UTC timeline) | log timestamps |
| `Temporal.ZonedDateTime` | a moment + time zone + calendar | meetings, flights |
| `Temporal.PlainDate` | a calendar date, no time or zone | birthdays, due dates |
| `Temporal.PlainTime` | a wall-clock time | "opens at 09:00" |
| `Temporal.PlainDateTime` | date + time, no zone | form inputs before you know the zone |
| `Temporal.PlainYearMonth` / `PlainMonthDay` | partial dates | credit-card expiry, anniversaries |
| `Temporal.Duration` | a length of time | "2 hours 30 minutes" |
| `Temporal.Now` | current time in any of the above | |

**How it works.** All Temporal objects are **immutable** — `add`, `with`, `round` return new objects. Strings use ISO 8601 with an optional bracketed IANA time-zone name (RFC 9557). Arithmetic distinguishes *calendar* units (days, months — which follow wall-clock time) from *exact* units (hours, minutes — which follow elapsed time), which is why `add({ days: 1 })` and `add({ hours: 24 })` differ across a DST change. Invalid dates are either clamped (`overflow: 'constrain'`, the default for property bags) or rejected (`overflow: 'reject'`). `toLocaleString` uses `Intl`.

**Pitfalls.**
- Choose the right type: storing a birthday as an `Instant` (or a `Date` at midnight UTC) is the classic off-by-one-day bug when shown in another time zone. Use `PlainDate`.
- `Date` and Temporal don't mix implicitly; convert with `Temporal.Instant.fromEpochMilliseconds(date.getTime())` or `date.toTemporalInstant()`.
- Comparing with `<`/`>` throws (no `valueOf`); use `Temporal.X.compare(a, b)` or `a.equals(b)`.
- Not available everywhere yet — ship a polyfill if you need it on older browsers.

**Mentor tip.** For new code that does real date logic (scheduling, booking, recurring events), learn Temporal now and use the polyfill where needed. Until your targets support it natively, `date-fns` or `Intl.DateTimeFormat` with explicit `timeZone` options are the safe fallbacks.

---

## T3.21 `Atomics` and `SharedArrayBuffer`

**Purpose.** Share memory between threads (Web Workers, Node `worker_threads`) and coordinate access to it safely.

**Example.**

```js
// main.js (browser) — requires a cross-origin-isolated page
const sab = new SharedArrayBuffer(4);
const counter = new Int32Array(sab);
const worker = new Worker('worker.js');
worker.postMessage(sab);               // shared, NOT copied
// later:
console.log(Atomics.load(counter, 0)); // read safely

// worker.js
onmessage = ({ data }) => {
  const shared = new Int32Array(data);
  Atomics.add(shared, 0, 1);           // thread-safe increment (read-modify-write in one step)
  Atomics.notify(shared, 0);           // wake anyone waiting on index 0
};
```

Runnable in Node with `worker_threads`:

```js
import { Worker } from 'node:worker_threads';
const sab = new SharedArrayBuffer(4);
const counter = new Int32Array(sab);
const code = `
  const { workerData } = require('node:worker_threads');
  const c = new Int32Array(workerData);
  for (let i = 0; i < 100000; i++) Atomics.add(c, 0, 1);
`;
await Promise.all([1, 2].map(() => new Promise(res =>
  new Worker(code, { eval: true, workerData: sab }).on('exit', res))));
console.log(Atomics.load(counter, 0)); // → 200000  (always exact, thanks to Atomics.add)
```

**How it works.** A `SharedArrayBuffer` is memory that several threads can see at once. Normal reads and writes can be reordered or interleaved, so `counter[0]++` from two threads loses updates (a race condition). `Atomics` operations (`add`, `sub`, `compareExchange`, `load`, `store`, …) are indivisible and ordered. `Atomics.wait` blocks a worker thread until notified (it's not allowed on the browser main thread); 🆕 `Atomics.waitAsync` returns a promise instead, so it can be used on the main thread.

**Pitfalls.** In browsers, `SharedArrayBuffer` is only available on **cross-origin isolated** pages (served with `Cross-Origin-Opener-Policy: same-origin` and `Cross-Origin-Embedder-Policy: require-corp`) — a mitigation for Spectre-style attacks. Shared-memory concurrency is hard to get right; prefer message passing unless you really need it.

**Mentor tip.** App developers rarely touch this directly, but it underpins WebAssembly threads, high-performance libraries (video, audio, games, ML) and tools like esbuild. Know that it exists and why it needs special headers.

---

## T3.22 Other small but useful items

**Purpose.** A few smaller features you will see in modern code.

**Example.**

```js
// globalThis: the global object in every environment (window, self, global)
console.log(typeof globalThis.setTimeout);         // → function

// Exponent operator
console.log(2 ** 10, (-2) ** 2);                    // → 1024 4

// Array.prototype.includes vs indexOf, Number helpers
console.log(Number.isInteger(5.0), Number.isSafeInteger(2 ** 53)); // → true false
console.log(Number.parseFloat('3.14abc'), (1234.5678).toFixed(2)); // → 3.14 1234.57

// Optional catch binding, trailing commas in parameter lists, and the hashbang line
// #!/usr/bin/env node   ← allowed as the very first line of a script or module
function f(a, b,) { return a + b; }                // trailing comma allowed
console.log(f(1, 2,));                              // → 3

// Atomics.pause (Stage 4, ES2027): a CPU hint for spin-wait loops in workers
console.log(typeof Atomics.pause);                  // → function   (Node 24)
```

**How it works.** These are small syntax and library conveniences; none changes the core model you learned above.

**Pitfalls.** `toFixed` returns a *string* and rounds using binary floating-point values (`(1.005).toFixed(2)` → `'1.00'`, not `'1.01'`). Use `Intl.NumberFormat` for display.

**Mentor tip.** Don't memorize every small API — know they exist and look them up on MDN when you need them. What you must own are the *models*: scope, closures, `this`, prototypes, the event loop and promises.

---

# TIER 4 — Old patterns you'll still see, and real gotchas

Short on purpose: recognise these in existing code; don't write them in new code.

| Pattern | What it is | Use instead |
|---|---|---|
| `var` | Function-scoped, hoisted (reads `undefined` before assignment), leaks out of blocks, becomes a `window` property at the top level | `const` / `let` |
| `==` / `!=` | Coerces types (`0 == ''` is true, `[] == false` is true, `'' == '0'` is false — not even transitive) | `===` / `!==` (only `x == null` is acceptable) |
| `arguments` | Array-like object of all arguments in regular functions; absent in arrows | rest parameters `(...args)` |
| IIFE `(function () { ... })()` | Created a private scope before modules/blocks existed; `(async () => { ... })()` before top-level `await` | modules, block scope, top-level `await` |
| `with`, `eval`, `new Function` | Ambiguous scoping; code-injection risk; blocked by strict Content-Security-Policy; `with` is a syntax error in strict mode | never; use `JSON.parse` for data |
| `Object.prototype.hasOwnProperty.call(o, k)` | Own-property check | `Object.hasOwn(o, k)` |
| Constructor functions + `.prototype` methods | Pre-`class` OOP | `class` |
| `var self = this` / `.bind(this)` everywhere | Preserving `this` in callbacks | arrow functions, arrow class fields |
| CommonJS `require` / `module.exports` | Node's original module system, still common in `node_modules` and config files | ESM `import` / `export` |
| `callback(err, result)` APIs | Node-style error-first callbacks | promises (`node:fs/promises`, `util.promisify`) |
| `JSON.parse(JSON.stringify(x))` | Deep copy that loses types | `structuredClone(x)` |
| `arr.indexOf(x) !== -1` | Membership | `arr.includes(x)` |
| `Object.assign({}, a, b)` | Shallow merge | `{ ...a, ...b }` |
| jQuery `$(...)` | DOM helpers from the IE era | `querySelector`, `classList`, `fetch`, a framework |
| `moment.js` | Mutable date library (now in maintenance mode) | Temporal, `date-fns`, `Intl` |

## Gotchas worth memorising

```js
// Hoisting
console.log(hoisted);   // → undefined (var); let/const would throw (TDZ)
var hoisted = 5;

// Automatic Semicolon Insertion: a newline after `return` ends the statement
function f() {
  return        // returns undefined!
  { ok: true };
}
console.log(f());       // → undefined
// Lines starting with ( [ ` + - / can glue onto the previous line if you omit semicolons.
// Use Prettier, and be consistent.

// typeof oddities
console.log(typeof null, typeof [], typeof NaN, typeof class {}); // → object object number function
console.log(Array.isArray([]));                                   // → true

// Floating point (IEEE-754 doubles — the same in most languages)
console.log(0.1 + 0.2);                                  // → 0.30000000000000004
console.log(Math.abs(0.1 + 0.2 - 0.3) < Number.EPSILON); // → true  (compare with a tolerance)
// money: integer cents, BigInt, or a decimal library

// Coercion with + (string wins) vs other operators (number wins)
console.log(1 + '2', '3' - 1, '3' * '4', [] + {}, [] + []); // → 12 2 12 [object Object] (empty string)
console.log(+'', +' 42 ', +'4px', +[]);                      // → 0 42 NaN 0

// parseInt surprises
console.log(parseInt('08'), parseInt('0x1F'), parseInt(0.0000005)); // → 8 31 5  (0.0000005 → '5e-7')

// Array holes and length
const arr = [1, 2, 3];
arr.length = 1;
console.log(arr);                                    // → [ 1 ]  (setting length truncates!)
console.log([, 1].length, 0 in [, 1]);               // → 2 false  (a hole is not undefined)

// sort mutates and compares as strings by default
console.log([10, 9, 1].sort());                      // → [ 1, 10, 9 ]

// Date months are 0-based
console.log(new Date(2026, 0, 31).getMonth());       // → 0   (January)
```

```js
// Sloppy vs strict mode (classic scripts are sloppy unless they start with 'use strict')
'use strict';
// In strict mode: assigning to undeclared variables, writing to read-only properties
// and duplicate parameter names are errors; a plain call's `this` is undefined.
// ES modules and class bodies are ALWAYS strict.
```

## Proposals still in progress

Statuses below are from the TC39 proposals repository (github.com/tc39/proposals) as of December 2026. Proposals can move — or die — so check before relying on any of them.

| Proposal | Idea | Status |
|---|---|---|
| Decorators | `@logged method() {}` — annotate and wrap classes and class members | **Stage 2.7** — it sat at Stage 3 from 2022, but no engine shipped it, so in May 2026 the committee moved it back to 2.7. TypeScript 5+ and Babel still compile the standardized form, so decorators remain usable through tooling. |
| Import defer | `import defer * as m from './heavy.js'` — load now, evaluate on first use | Stage 3 |
| Pipeline operator | `value \|> f(%) \|> g(%)` | Stage 2 |
| Async iterator helpers | `map`/`filter`/`take` on async iterators | Stage 2 |
| Composites | value-semantics objects for use as `Map` keys etc.; successor to Records & Tuples | Stage 2 |
| Pattern matching | `match (x) { when … }` | Stage 1 |
| Signals | a standard reactive primitive (like Solid/Preact/Angular signals) | Stage 1 |
| Type annotations | TS-like types that JS engines would ignore, like comments | Stage 1 |
| Records & Tuples | deeply immutable `#{}` / `#[]` values | **Withdrawn** (April 2025), replaced by Composites |

> **Mentor tip:** don't build production code on Stage 2 or below. Stage 3 features are generally safe once your target engines ship them. The Decorators story is a good lesson: even Stage 3 can move.

---

# Working like a senior JavaScript engineer

Tiers 1–4 teach the language. This chapter covers the work around the language: deciding, debugging, testing, reviewing and learning. None of it depends on a version number, so it will still be true when ES2036 is out. People are rarely promoted for knowing more syntax. They are promoted because others trust their judgment, and that is what this chapter trains.

## How experienced engineers decide

A senior rarely asks "can I use this feature?". The question is "which option will the next reader thank me for?" These are the defaults most experienced engineers use, and the situations where they switch.

| Decision | Default | Switch when |
|---|---|---|
| Mutate or copy? | Mutate what you created in this function; copy what you received ([T1.18](#t118-values-references-and-mutation)) | A profiler shows the copying is a real cost (rare in UI code) |
| Plain object, `Map` or `Set`? | Object for a fixed-shape record | Keys come from data or are not strings → `Map`; you only need "have I seen it?" → `Set` ([T2.6](#t26-map-set-weakmap-weakset-and-getorinsert--new)) |
| Array methods or a loop? | `map`/`filter`/`find` for clarity | You need `await` inside, an early exit with complicated state, or a measured hot path → `for...of` |
| Sequential or parallel `await`? | `Promise.all` for independent work | Order matters, or the server needs protecting → sequential or a concurrency limit ([T2.3](#t23-promise-combinators)) |
| Throw or return an error value? | Throw for bugs and unexpected failures | The failure is a normal outcome the caller must handle (validation, "not found") → return a result ([T2.4](#t24-error-handling-patterns)) |
| Class or functions? | Functions and plain data | Many instances share behaviour and must protect invariants, or you need a custom `Error` → class |
| New feature or the older way? | New, if every target engine supports it | Support is partial and there is no cheap polyfill → the older way, plus a note to revisit |
| Write it or install a library? | Write it when it is about 30 lines you fully understand and can test | The edge cases are the hard part (dates, time zones, HTML sanitising, cryptography, i18n) → a maintained library |
| Extract an abstraction? | Leave two copies alone | The same change had to be made in a third place ("rule of three") |

Five principles sit behind that table:

1. **Write for the reader.** Code is read far more often than it is written. Prefer the version a tired colleague understands in ten seconds over the shortest or cleverest one.
2. **Make wrong states hard to create.** One `status` field with four possible values is safer than three booleans that can contradict each other. `const` is safer than `let`. A function that returns a new value is safer than one that changes its argument.
3. **Keep a pure core and push side effects to the edges.** Put calculations in functions that only read their arguments and return a result. Keep `fetch`, the DOM, timers and storage in a thin outer layer. The core becomes easy to test, and the outer layer stays small.
4. **Design the unhappy paths first.** For anything asynchronous, ask what happens when it is empty, slow, fails, happens twice, or finishes out of order. Most production bugs live in those five cases, not in the happy path.
5. **Prefer boring.** Choose the well-known pattern unless you can name the concrete problem the unusual one solves.

## Debugging: a method, not a talent

Good debuggers are not smarter. They follow a routine and do not skip steps.

1. **Reproduce it.** Find the smallest set of steps that triggers the bug every time. A bug you cannot reproduce is a bug you cannot prove you fixed.
2. **Read the whole error.** Read the type, the message, and the first stack frame that is in *your* code. Most errors say exactly what is wrong; people lose time because they skim.
3. **State one hypothesis** ("`user` is undefined because the effect runs before the fetch finishes") and decide which single observation would prove it wrong.
4. **Check it with one change.** Use a breakpoint or one log line. If you change three things at once you learn nothing.
5. **Halve the search space.** When you have no hypothesis, bisect: comment out half the code, or use `git bisect` to find the commit that introduced the bug.
6. **Fix the cause, then write the test** that would have caught it.
7. **Ask why it was possible.** A missing validation, a shared mutable object, an unhandled case? Fixing that prevents the next ten bugs of the same kind.

**Reading the most common errors** (messages as printed by V8 in Chrome and Node):

| Message | What it usually means | Where to look |
|---|---|---|
| `TypeError: Cannot read properties of undefined (reading 'name')` | The thing to the *left* of `.name` is `undefined`: data not loaded yet, a different shape than you expected, a missing `return`, a typo | Where that value came from, not the line that crashed |
| `TypeError: x.save is not a function` | Wrong import (default vs named), a method called on the wrong kind of value, or a variable that shadows another | `console.log(typeof x.save, x)` one line earlier |
| `ReferenceError: x is not defined` | Typo, missing import, or the name is out of scope | The import list and the scope |
| `ReferenceError: Cannot access 'x' before initialization` | Temporal dead zone ([T1.1](#t11-let-and-const-block-scope)); between files it usually means a circular import ([T2.19](#t219-modules-in-depth)) | The order of declarations, or the import cycle |
| `SyntaxError: Unexpected token '<', "<!DOCTYPE "... is not valid JSON` | You parsed an HTML page as JSON: a 404 page, a login redirect or a server error page | The Network panel; and check `res.ok` before `res.json()` ([T1.15](#t115-fetch-and-json)) |
| `RangeError: Maximum call stack size exceeded` | Infinite recursion: a missing base case, or a setter or effect that triggers itself | The repeating frames in the stack trace |
| `Uncaught (in promise) …` / unhandled rejection | A promise that nobody awaited or caught ([T2.2](#t22-promises-in-depth-chaining-and-async-error-handling)) | The call that started the promise |
| `TypeError: Failed to fetch` | The request never completed: offline, wrong URL, blocked by CORS or by an extension. For security reasons the browser hides the detail from your code | The Console and Network panels show the real reason |
| `NaN` or the text `undefined` on screen | Arithmetic on `undefined`, a failed parse, or a missing `return` | Log each input of the calculation |

**Tools worth learning properly** (an hour spent here pays back every week):

- **Breakpoints instead of `console.log`.** In the DevTools *Sources* panel, click a line number, or write `debugger;` in the code. You can then inspect every variable, walk the call stack, and step line by line. A *conditional breakpoint* stops only when an expression is true (`id === 42`). A *logpoint* prints without editing the code. "Pause on uncaught exceptions" stops at the exact moment something throws.
- **A better console.** `console.table(rows)` for arrays of objects, `console.log({ user, count })` to get labels for free, `console.trace()` to see who called a function, `console.count('render')` to count calls, `console.time`/`console.timeEnd` to measure.
- **A console trap.** The browser console shows objects *live*: expand a logged object later and you see its current contents, not the contents at the time of the log. To capture a moment, log a copy: `console.log(structuredClone(obj))`.
- **The Network panel.** Status code, request payload, response body, timing. Many "JavaScript bugs" are a 401, a 500 or the wrong payload. Use throttling ("Slow 4G") to make loading states and race conditions visible.
- **Node.** `node --inspect-brk file.mjs` and then `chrome://inspect` gives you the same debugger for scripts. `node --watch file.mjs` re-runs on save.
- **Source maps.** Production code is minified. Source maps translate a stack trace back to your original files, so make sure your error-monitoring service receives them.
- **Explaining it.** Describe the problem aloud or write it down as a question for a colleague. About half the time you find the answer before you send the message.

## Testing your JavaScript

A test exists so that you can change code without fear. If changing code without changing behaviour breaks your tests, they test the wrong thing.

Node has a test runner built in, so you can start with no setup:

```js
// util.test.mjs — run with: node --test
import { test } from 'node:test';
import assert from 'node:assert/strict';

const slugify = s => s.trim().toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '');

function debounce(fn, ms) {
  let timer;
  return (...args) => { clearTimeout(timer); timer = setTimeout(() => fn(...args), ms); };
}

test('slugify makes URL-safe slugs', () => {
  assert.equal(slugify('  Hello, World!  '), 'hello-world');
  assert.equal(slugify('---'), '');                    // edge case: nothing usable
});

test('debounce only runs the last call', t => {
  t.mock.timers.enable({ apis: ['setTimeout'] });      // fake time: the test takes 0 ms
  const calls = [];
  const save = debounce(v => calls.push(v), 300);
  save('a'); save('b'); save('c');
  t.mock.timers.tick(299);
  assert.deepEqual(calls, []);                         // not yet
  t.mock.timers.tick(1);
  assert.deepEqual(calls, ['c']);                      // once, with the last value
});
// → ✔ slugify makes URL-safe slugs
// → ✔ debounce only runs the last call
```

Habits that make tests valuable:

- **Test behaviour through the public interface.** Check inputs and outputs, not private helpers and not the order of internal calls. Then you can rewrite the inside freely.
- **Choose inputs deliberately.** For every function, walk through this list: empty, one item, many items, the boundary value and its neighbours, invalid input, duplicates, very large input, non-ASCII text, and "called twice".
- **Start a bug fix with a failing test.** It proves you understood the bug, and it stops the bug from coming back.
- **Pass dependencies in.** Code that reads the clock, random numbers or the network directly is hard to test. Accept them as parameters with sensible defaults:

```js
function isExpired(token, now = Date.now()) { return token.expiresAt <= now; }
console.log(isExpired({ expiresAt: 1000 }, 999), isExpired({ expiresAt: 1000 }, 1000)); // → false true
```

- **Keep the proportions sensible.** Write many fast tests of pure logic, fewer tests that exercise several modules together, and a handful of end-to-end tests of the journeys that earn money (sign-up, checkout).
- **Do not test** the language, third-party libraries, or implementation details.

In a Vite project you will normally use **Vitest**, which has the same `test`/`expect` ideas plus a browser-like environment. The React guide shows that setup: [`06-react-guide.md`](./06-react-guide.md), section 3.15.

## Performance thinking

Performance work has one rule, and people break it constantly: **measure first**. Intuition about what is slow is wrong more often than it is right.

1. **Find out which kind of slow it is.** The network (most common: too many requests, requests in sequence, large files), main-thread JavaScript (long tasks), rendering (layout and paint), or memory (a leak). The DevTools *Performance* and *Network* panels tell you. Measure a production build and turn on CPU throttling; your laptop is much faster than your users' phones.
2. **Look at the algorithm before the syntax.** The choice between `for` and `forEach` almost never matters. The choice between O(n²) and O(n) does:

```js
const ids = Array.from({ length: 20_000 }, (_, i) => i);
const wanted = Array.from({ length: 20_000 }, (_, i) => i * 2);

console.time('array.includes');            // O(n × m): up to 400 million comparisons
const slow = wanted.filter(id => ids.includes(id));
console.timeEnd('array.includes');         // ≈ 500 ms on the laptop this was written on

console.time('Set.has');                   // O(n + m)
const idSet = new Set(ids);
const fast = wanted.filter(id => idSet.has(id));
console.timeEnd('Set.has');                // ≈ 5 ms
console.log(slow.length === fast.length);  // → true
```

3. **Respect the main thread.** At 60 Hz the browser has about 16.7 ms per frame, and that includes your JavaScript. A task longer than 50 ms counts as a "long task" and delays input. Split long work into chunks, defer it, or move it to a Web Worker ([T1.20](#t120-the-event-loop)).
4. **Do not interleave DOM reads and writes.** Reading a layout property (`offsetHeight`, `getBoundingClientRect()`) straight after a write forces the browser to recompute layout immediately. Inside a loop this is called *layout thrashing*:

```js
// browser only
// BAD: write, read, write, read … → one forced layout per item
for (const el of items) el.style.height = `${el.parentElement.offsetHeight / 2}px`;

// GOOD: read everything first, then write everything
const heights = items.map(el => el.parentElement.offsetHeight / 2);
items.forEach((el, i) => { el.style.height = `${heights[i]}px`; });
```

5. **Send less JavaScript.** Every kilobyte is downloaded, parsed and compiled before it runs. Split by route ([T2.16](#t216-dynamic-import)), check what a dependency costs before you add it, and remove the ones you no longer use.
6. **Measure what users feel.** The Core Web Vitals summarise it: *Largest Contentful Paint* (loading; good is 2.5 s or less), *Interaction to Next Paint* (responsiveness; 200 ms or less) and *Cumulative Layout Shift* (visual stability; 0.1 or less). The thresholds are maintained at web.dev/vitals and may be adjusted over time; Lighthouse and the Performance panel report them.
7. **Stop when it is fast enough.** Write the number down before and after. If a change does not move the number, revert it; it only made the code harder to read.

## Accessibility and security start in your JavaScript

Both are easier as habits than as late fixes.

**Accessibility**

- Use the real element: `<button>` for actions, `<a href>` for navigation, `<label>` with every input. They bring keyboard support, focus and screen-reader semantics for free. A `<div>` with a click listener has none of that until you rebuild it by hand.
- When your JavaScript changes the page (opens a dialog, navigates, shows an error), move focus deliberately and announce the change, for example with an `aria-live` region.
- Do not make hover or colour the only way to get information or perform an action.
- Test with the keyboard only (Tab, Shift+Tab, Enter, Space, Escape) before you call a feature finished. It takes one minute.

The React guide applies the same rules to components: [`06-react-guide.md`](./06-react-guide.md), section 3.16.

**Security**

- Never pass untrusted text to `innerHTML`, `eval`, `new Function` or `setTimeout('string')`. Use `textContent`, or a sanitiser such as DOMPurify when you really need HTML ([T2.18](#t218-the-dom-and-events-from-javascript)).
- Check user-supplied URLs before you put them in `href` or `src`: `javascript:alert(1)` is a valid URL. Parse with `new URL(value)` and allow only `http:` and `https:`.
- Frontend code is public. Never ship secrets or API keys with write access. Validation in the browser is for user experience; the server must validate again.
- Do not deep-merge untrusted JSON into ordinary objects (a `__proto__` key can cause *prototype pollution*). Use a `Map`, `Object.create(null)`, or a schema validator.
- Dependencies are code you run without having read it. Keep a lockfile, review what you add, run `npm audit`, and prefer a few well-maintained packages over many small ones.

## Code review red flags

When you review a change (including your own, before you ask someone else), look for these:

| You see | Why it is a problem | Ask for |
|---|---|---|
| `catch {}` or `catch (e) { console.log(e) }` and execution carries on | The failure is hidden and the program continues in an unknown state | Handle it, rethrow it, or report it ([T2.4](#t24-error-handling-patterns)) |
| A promise that is not awaited, returned or caught | Errors disappear and the order of work is undefined | `await` it, or handle it explicitly |
| `await` inside a loop over independent items | Requests run one after another for no reason | `Promise.all`, or a concurrency limit |
| `.sort()`, `.reverse()`, `.push()` or `.splice()` on a parameter, state or props | The caller's data is changed | `toSorted`, spread, or a copy first ([T2.13](#t213-non-mutating-array-methods-tosorted-toreversed-tospliced-with)) |
| `res.json()` with no `res.ok` check, or API data used without checking its shape | Crashes far away from the real cause | Check at the boundary |
| `value \|\| fallback` where `0`, `''` or `false` are valid | Valid values are silently replaced | `??` ([T1.13](#t113-nullish-coalescing-)) |
| `innerHTML`, `eval`, or SQL/HTML built with string templates | Injection | `textContent`, parameterised queries, a sanitiser |
| `addEventListener`, `setInterval` or `subscribe` with no matching removal | Memory leak, handlers that fire twice | A cleanup function, or an `AbortSignal` ([T2.20](#t220-memory-management-and-garbage-collection)) |
| `new Date('12/23/2026')`, or date arithmetic by adding milliseconds | Parsing depends on the engine; daylight saving breaks the arithmetic | ISO strings, Temporal or a date library ([T3.20](#t320-temporal--new)) |
| Money stored as fractional numbers | Rounding errors | Integer minor units (cents) |
| `save(user, true, false)` | Nobody can read the call site | An options object: `save(user, { notify: true })` |
| A function that does three things, or is nested four levels deep | Hard to test and to change | Early returns and smaller functions |
| A clever one-liner (nested ternaries, a `reduce` that builds an object in one expression) | Costs every future reader time | The boring version |
| A bug fix with no test | The bug will return | A test that fails without the fix |

How to review well: understand the goal before you read the code; run the change if you can; ask questions ("what happens if this request fails?") instead of giving orders; separate what must change from small preferences; say so when something is done well. How to be reviewed well: keep changes small, explain *why* in the description, and review your own diff before anyone else does.

## Production bugs you will meet

| Symptom | Usual cause | Fix |
|---|---|---|
| A search box sometimes shows results for an older query | Responses arrived out of order (a race condition) | Abort the previous request, or ignore stale results (example below) |
| Works locally; some users get a blank page | Syntax or an API their browser lacks; or a lazy-loaded chunk that no longer exists after a deploy | Set real browser targets ([1.4](#14-checking-support-transpiling-polyfills)), feature-detect, and handle `import()` failures with a "reload" prompt |
| The tab gets slower the longer it stays open | A leak: listeners, timers or caches that are never released | Heap snapshots and cleanup ([T2.20](#t220-memory-management-and-garbage-collection)) |
| A date is one day off for some users | `new Date('2026-12-23')` is midnight **UTC**, then displayed in a local zone west of UTC | Keep date-only values as strings or `Temporal.PlainDate` ([T3.20](#t320-temporal--new)) |
| A total is off by a cent, or shows `0.30000000000000004` | Binary floating point | Integer minor units; format with `Intl.NumberFormat` |
| The last digits of a large ID are wrong | The number is above 2^53 | Keep IDs as strings, or use `BigInt` ([T3.11](#t311-bigint)) |
| An order is submitted twice | A double click, or a retry after a timeout | Disable the button while pending, and send an idempotency key the server can deduplicate |
| `Unexpected token '<' … is not valid JSON` | An HTML error or login page parsed as JSON | Check `res.ok` and the content type first |
| `Cannot read properties of undefined` after a backend release | The API response changed shape and nothing validated it | Validate at the boundary and handle the missing case |
| A handler runs two, three, then four times | A listener is added on every call or render and never removed | Add it once; remove it in cleanup |
| The page freezes when the input is large | A long synchronous task | Chunk it, use a worker, or render fewer items |
| Names with accents or numbers sort strangely | The default sort compares UTF-16 code units | `Intl.Collator(locale, { numeric: true })` ([T3.10](#t310-intl-apis)) |
| "It only breaks in Safari" (or only in Firefox) | A newer API, or parsing of non-standard date strings | Check MDN's compatibility table and test in that browser before release |

The first row deserves code, because every search box, autocomplete and tab switcher has this bug until somebody fixes it:

```js
// Wrap an async function so that only the most recent call's result is used
function latestOnly(fn) {
  let latestCall = 0;
  return async (...args) => {
    const thisCall = ++latestCall;
    const result = await fn(...args);
    if (thisCall !== latestCall) return { stale: true };   // a newer call started: drop this result
    return { stale: false, result };
  };
}

const fakeSearch = (q, ms) => new Promise(r => setTimeout(() => r(`results for "${q}"`), ms));
const search = latestOnly(fakeSearch);

const first = search('re', 50);      // slow response
const second = search('react', 10);  // started later, answers sooner
console.log(await second);           // → { stale: false, result: 'results for "react"' }
console.log(await first);            // → { stale: true }   (arrived last, but is ignored)
```

With `fetch`, also pass an `AbortSignal` and abort the previous request ([T1.15](#t115-fetch-and-json)), so the browser stops downloading a response nobody will read.

**You cannot fix what you cannot see.** Production apps need an error-reporting service that receives uncaught errors and unhandled rejections ([T2.2](#t22-promises-in-depth-chaining-and-async-error-handling)), has your source maps, and records enough context to reproduce the problem: the route, the release version and the error's `cause` chain.

## How to keep learning

JavaScript gets a new edition every June, and browsers ship changes every few weeks. You do not need to follow all of it. You need a small routine and reliable sources.

**Primary sources** (prefer them over anything that summarises them):

| Source | Use it for |
|---|---|
| **MDN Web Docs** (developer.mozilla.org) | The reference for every API, with examples, compatibility tables and a "Baseline" badge that says whether a feature works in all major browsers |
| **TC39 proposals** (github.com/tc39/proposals) | What is coming, at which stage, and the list of finished proposals per edition |
| **The specification** (tc39.es/ecma262) | Settling arguments about exact behaviour. Learn to read one algorithm, for example `Array.prototype.includes`; the notation looks strange for about an hour |
| **Engine and browser release notes** (v8.dev, Chrome, Firefox, WebKit and Node.js release notes) | What actually shipped, and when |
| **web.dev** | Performance, accessibility and platform guidance that is kept up to date |

**A routine that works:**

- **Once a year** (the edition is approved in June) read the list of newly finished proposals and try each one for ten minutes. That is roughly one hour per year for the whole language.
- **When you meet something unfamiliar** in a pull request, read its MDN page from top to bottom, including the compatibility table. Do not copy the pattern until you can explain it.
- **Verify what you read.** Blog posts, videos, forum answers and AI assistants are useful leads, and they are also often outdated or subtly wrong. Confirm on MDN or in the spec, then run the code yourself. The examples in this guide were produced that way.
- **Read code that is better than yours.** Pick a small, well-known library you already use and read its source. You will see closures, iterators and careful error handling used with real constraints.
- **Write down and teach.** Keep a short "today I learned" file. Explaining a concept to a colleague shows you quickly whether you understand it.

**How to judge something new** (a library, a pattern, a proposal): What problem does it solve, and do I have that problem? What did people do before, and what was wrong with that? What does it cost in bundle size, learning time and lock-in? Who maintains it, and what happens to my code if they stop?

## Practice path: what to build next

Reading does not build skill; building does. Do these in order, in plain JavaScript with no framework, and finish each one.

| # | Project | What it trains |
|---|---|---|
| 1 | **Expense tracker in the terminal.** Pure functions that add, filter, group and total a list; a `node:test` file | Tier 1 syntax, array methods, modules, values vs references, testing |
| 2 | **Search page for a public API.** Loading, empty and error states; a debounced input; stale requests aborted | `fetch`, `async`/`await`, error handling, the event loop, race conditions |
| 3 | **A tiny store and renderer.** `createStore` with `subscribe`/unsubscribe and immutable updates; one render function; event delegation. Compare it with `02-mini-framework.html` in this folder | Closures, the DOM event model, the idea of UI as a function of state |
| 4 | **Offline notes app.** `localStorage`, undo history with `structuredClone`, `Map`/`Set`, dates and numbers formatted with `Intl`, one heavy feature loaded with `import()` | Tier 2 collections, modules, memory and cleanup |
| 5 | **Your own small library.** A signal/effect system on `Proxy` ([T3.3](#t33-proxy-and-reflect)), an async-iterator paginator, a resource with `Symbol.dispose` | Tier 3 internals, and how frameworks work underneath |
| 6 | **Port project 3 or 4 to TypeScript, then to React.** | What each layer removes, and what it costs |

Project 6 matters most. Once you have kept the DOM in sync by hand, React stops being a set of rules to memorise and becomes the obvious answer to a problem you have felt.

**How this guide connects to the next two:**

| JavaScript model (this guide) | In TypeScript (guide 05) | In React (guide 06) |
|---|---|---|
| Values vs references ([T1.18](#t118-values-references-and-mutation)) | `readonly`, structural typing | Immutable state, `Object.is` comparisons, memoisation |
| Closures ([T1.19](#t119-closures-and-scope)) | Inference of captured variables, generics | Hooks, render "snapshots", stale closures |
| Event loop and promises ([T1.20](#t120-the-event-loop)) | `Promise<T>`, `Awaited<T>` | Effects, batching, transitions, Suspense |
| Truthiness, `?.` and `??` | Narrowing, `strictNullChecks` | Conditional rendering (and the stray `0` bug) |
| Destructuring and spread | Typing parameters and props | Props, state updates |
| Array methods | Generic inference through callbacks | Rendering lists, keys |
| Modules and `import()` | `import type`, `moduleResolution` | Code splitting, `lazy`, client/server boundaries |
| Error handling | `unknown` in `catch`, result unions | Error boundaries, Action errors |
| DOM events | Event types (`MouseEvent`, `KeyboardEvent`) | Synthetic events, delegation at the root |

**You are ready to move on when you can do these without notes:**

- [ ] Explain what a closure captures, and predict the output of the `var`/`let` loop example.
- [ ] Predict the order of logs in code that mixes sync code, promises and timers, and explain why.
- [ ] Say what is shared after `{ ...obj }`, and write a nested immutable update.
- [ ] Explain why `await` in a `forEach` callback does not wait, and write both the sequential and the parallel fix.
- [ ] Write a `fetch` wrapper that checks `res.ok`, supports cancellation and throws a useful error.
- [ ] Explain why a detached method loses `this`, and name three fixes.
- [ ] Find a memory leak with two heap snapshots.
- [ ] Read an unfamiliar error and stack trace and find the first frame in your own code.
- [ ] Look at a 30-line pull request and name at least three real risks in it.
- [ ] Find out, from primary sources, whether a feature is safe to use for your users.

---

# Interview questions with answers

## Easy

1. **`var` vs `let` vs `const`?** `var` is function-scoped and hoisted as `undefined`; `let`/`const` are block-scoped and in the TDZ until declared; `const` can't be reassigned (but an object it points to can still change).
2. **`==` vs `===`?** `==` converts types before comparing; `===` doesn't. Use `===` (exception: `x == null` to test null-or-undefined).
3. **Which values are falsy?** `false`, `0`, `-0`, `0n`, `''`, `null`, `undefined`, `NaN`. Everything else — including `[]`, `{}` and `'0'` — is truthy.
4. **What is `typeof null`?** `'object'` — a bug from the first version of JavaScript that can never be fixed without breaking the web.
5. **`null` vs `undefined`?** `undefined` means "missing / not assigned"; `null` means "intentionally empty". `null == undefined` is true, `null === undefined` is false.
6. **Arrow vs regular functions?** Arrows have no own `this`, `arguments`, `super` or `new.target`, can't be used with `new`, and have a concise syntax with implicit return.
7. **What is destructuring?** Pattern-based extraction: `const { a, b = 2 } = obj; const [x, ...rest] = arr;`. Defaults apply only for `undefined`.
8. **Spread vs rest?** Same `...` syntax; spread *expands* an iterable or object, rest *collects* remaining items into an array or object.
9. **`map` vs `forEach`?** `map` returns a new array of results; `forEach` returns `undefined` and is only for side effects.
10. **How do you remove duplicates from an array?** `[...new Set(arr)]`.
11. **What does `fetch` do on a 404?** It *resolves* with `res.ok === false`. It only rejects on network errors or aborts.
12. **What is a template literal?** A backtick string supporting `${expressions}`, multiple lines, and tag functions.

## Medium

13. **What is a closure?** A function bundled with references to the variables of the scope where it was created. It lets functions keep private state (counters, `once`, memoize, debounce) and is the basis of React hooks.
14. **Output of `for (var i = 0; i < 3; i++) setTimeout(() => console.log(i))`?** `3 3 3` — one shared `i`. With `let`, `0 1 2`, because each iteration gets a fresh binding.
15. **Explain the event loop.** One thread runs the call stack. Async work is handled by the host, which queues callbacks. After each task (script, timer, event), the engine drains *all* microtasks (promise callbacks, `await` continuations), then the browser may render, then the next task runs.
16. **Order of: sync log, `setTimeout(…, 0)`, `Promise.then`, `queueMicrotask`?** Sync first, then the microtasks in the order they were queued (`then`, `queueMicrotask`), then the timeout.
17. **What does `async` do to a function?** It always returns a promise; `return v` fulfils it and `throw` rejects it. It allows `await` inside.
18. **`Promise.all` vs `allSettled` vs `race` vs `any`?** All-or-first-failure; every outcome, never rejects; first to settle; first to *fulfil* (rejects with `AggregateError` only if all fail).
19. **How is `this` determined?** By the call site: `obj.m()` → `obj`; plain call → `undefined` in strict mode; `new` → the new object; `call`/`apply`/`bind` → the given value; arrow functions → the enclosing scope's `this`.
20. **`call` vs `apply` vs `bind`?** `call(thisArg, a, b)` and `apply(thisArg, [a, b])` invoke immediately; `bind(thisArg)` returns a new function with `this` fixed.
21. **Shallow vs deep copy?** Spread/`Object.assign` copy one level, so nested objects are shared. `structuredClone` copies deeply (not functions or class prototypes). The JSON trick loses Dates, Maps, Sets and `undefined`.
22. **`Map` vs plain object?** `Map`: keys of any type, insertion order, `.size`, efficient adds/deletes, no inherited keys. Object: fixed-shape records, JSON-friendly.
23. **Key properties of ES modules?** Static structure, strict mode, own scope, evaluated once and cached, live read-only bindings, deferred loading in browsers, top-level `await`.
24. **`?.` vs `&&`?** `?.` only stops on `null`/`undefined` and short-circuits the rest of the chain; `&&` stops on any falsy value, such as `0` or `''`.
25. **Why use `toSorted` instead of `sort` in React?** `sort` mutates the array in place — mutating state breaks change detection and can affect other components holding the same array. `toSorted` returns a new array.
26. **What is event delegation?** One listener on a parent element handles events from its children, because events bubble up. Efficient, and it works for elements added later.
27. **What's the difference between `for...in` and `for...of`?** `for...in` iterates enumerable property *keys* (including inherited ones) as strings; `for...of` iterates the *values* of an iterable.

## Hard

28. **`0 || 5` vs `0 ?? 5`?** `5` vs `0`: `||` falls back on any falsy value, `??` only on `null`/`undefined`.
29. **Explain the prototype chain and how `class` relates to it.** Every object links to a prototype; property reads walk the chain until `null`. `class` is syntax over this: methods live on `Class.prototype`, and `extends` links both the prototypes and the constructors.
30. **How does `await` work internally?** The async function behaves like a state machine (or a generator yielding promises). `await p` suspends it, subscribes to `p`, and returns control to the caller; when `p` settles, the continuation is queued as a microtask.
31. **`#private` vs TypeScript `private`?** `#x` is enforced by the JS engine at runtime and invisible to reflection; TS `private` is checked only at compile time and the property is a normal property at runtime.
32. **How do you cancel a fetch?** Pass `signal` from an `AbortController` (or `AbortSignal.timeout(ms)`) and call `abort()`; the promise rejects with an `AbortError` that you handle separately.
33. **What are Proxies used for, and what are their limits?** Intercepting operations for reactivity, validation, logging and mocking. Limits: overhead, problems with internal slots (`Map`, `Date`) and `#private` fields, identity (`proxy !== target`), can't be polyfilled.
34. **What is the TDZ?** The period between entering a scope and executing a `let`/`const`/`class` declaration, during which accessing the name throws `ReferenceError`.
35. **What is microtask starvation?** Microtasks that keep scheduling more microtasks stop the event loop from ever reaching rendering or the next task, freezing the page.
36. **Why is `[10, 9, 1].sort()` wrong?** The default comparator converts items to strings, giving `[1, 10, 9]`. Pass `(a, b) => a - b`.
37. **What is the difference between `return promise` and `return await promise` inside `try`?** With `await`, a rejection is thrown inside the `try` and caught by its `catch`. Without it, the promise is returned as-is, and the rejection escapes the `catch`.
38. **What causes memory leaks in single-page apps?** Anything reachable that should not be: listeners on `window`/`document` never removed, running intervals, unbounded caches, closures holding big data, detached DOM nodes kept in variables.
39. **What does `using` do?** It declares a resource whose `[Symbol.dispose]()` method is called automatically when the block exits (even on errors), in reverse order of declaration. `await using` awaits `[Symbol.asyncDispose]()`. Stage 4, part of ES2027.
40. **Why do we need Temporal when we have `Date`?** `Date` is mutable, has 0-based months, supports only UTC and local time, parses strings inconsistently and makes DST arithmetic error-prone. Temporal has immutable, explicit types (`PlainDate`, `ZonedDateTime`, `Instant`, `Duration`) with time-zone-aware arithmetic.
41. **What is the difference between iterator helpers and array methods?** Iterator helpers are lazy and work on any iterator (including infinite generators) without creating intermediate arrays; array methods are eager and produce a new array at each step.
42. **How do language features get standardized?** Through TC39's stages 0, 1, 2, 2.7, 3 and 4. A Stage 4 feature (two compatible shipping implementations, Test262 tests, editor-approved spec text) is included in the next yearly ECMAScript edition.
43. **What does `Error.isError` solve?** `instanceof Error` fails across realms (iframes, `vm` contexts) and can be fooled by objects inheriting from `Error.prototype`. `Error.isError` checks the internal error slot, so it is reliable.
44. **Why should JSON modules be imported `with { type: 'json' }`?** It tells the host to parse the file as JSON and refuse to execute it as JavaScript, so a compromised or misconfigured server can't run code through a "data" import.
45. **What happens when `structuredClone` meets a class instance?** It copies the own data properties into a plain object; the prototype and methods are lost. Functions throw `DataCloneError`.

## Senior-level: judgment and debugging

These have no single correct answer. The interviewer is listening for how you reason, which trade-offs you see, and whether you have met the problem in real code.

46. **Does JavaScript pass objects by value or by reference?** Neither term fits exactly: it is *call by sharing*. The function receives a copy of the reference, so it can mutate the caller's object, but reassigning the parameter does not affect the caller's variable. In practice: treat what you receive as read-only and return new values.
47. **A search box sometimes shows results for an older query. Why, and what do you do?** Responses can arrive in a different order from the requests. Fix it by aborting the previous request with an `AbortController`, or by tagging each request and ignoring any result that is not from the latest one. Debouncing reduces the number of requests but does not remove the race.
48. **A page gets slower the longer it stays open. How do you investigate?** Suspect a leak. Take a heap snapshot, repeat one action several times (open and close a dialog), take another snapshot and compare what grew. Typical causes: listeners or intervals that are never removed, caches without a limit, detached DOM nodes still referenced, closures holding large data. Fix the missing cleanup, then confirm with a third snapshot.
49. **When do you decide *not* to use a new language feature?** When a target engine lacks it and it cannot be polyfilled or transpiled cheaply; when it is below Stage 3 or 4; or when it would make the code harder for the team to read. Check MDN's compatibility data against your real browser targets, not against your own laptop.
50. **An error happens only in production. How do you find it?** Get the stack trace from error monitoring and map it back with source maps. Collect context: browser, route, release version, the user's last actions. Reproduce it with a production build and throttled network and CPU. Then suspect what differs from development: minification, real data, slow or failing requests, old browsers, cached old chunks after a deploy, and timing.
51. **What makes code easy to test?** Pure functions with explicit inputs and outputs; side effects kept at the edges; dependencies such as the clock, randomness and the network passed in instead of reached for; small modules with a clear public interface. Code that is hard to test is usually hard to change for the same reasons.
52. **How do you choose between `Promise.all`, `allSettled`, sequential `await` and a concurrency limit?** `all` when every result is required and the tasks are independent. `allSettled` when partial success is useful. Sequential when each step depends on the previous one or order must be preserved. A limit when the number of tasks is unbounded and would flood the server or the network.
53. **How do you decide whether to add a dependency?** Is the hard part the edge cases (dates, sanitising HTML, cryptography)? Then use a maintained library. Is it a few lines I can write and test? Then write it. Also weigh bundle size, maintenance activity, the licence, its own dependencies, and how hard it would be to remove later.
54. **You are reviewing a pull request. What do you look for first?** Whether it solves the stated problem; then the unhappy paths (errors, empty data, slow or repeated calls); then mutation of shared data, unhandled promises and missing cleanup; then readability and tests. Style is last, and should be automated with a formatter and a linter.
55. **How do you keep your JavaScript knowledge current?** Primary sources: MDN, the TC39 proposals list once a year, release notes for the browsers and Node versions I target. I try new features in small experiments and verify claims from blog posts or AI tools by running the code.

---

# Exercises

Try each before opening the solutions. Run them in Node 24+ (save as `.mjs`).

**Easy**
1. Write `sumTo(n)` with a `for` loop, using only `const`/`let`.
2. Write `greet({ name, greeting = 'Hello' })` returning `"Hello, Ada!"` with a template literal.
3. Given `[1, 2, 3, 4, 5]`, use `filter` + `map` to return the squares of the odd numbers.
4. Merge `{ a: 1, b: 2 }` and `{ b: 3, c: 4 }` without mutating either, then remove key `a` from the result.
5. Safely read `user.profile?.age`, defaulting to `18` — but an age of `0` must stay `0`.
6. Remove duplicates from `['b', 'a', 'b', 'c']` and sort the result without mutating the input.

**Medium**
7. Write `groupBy(arr, fn)` with `reduce`, then compare its output with `Object.groupBy`.
8. Write `makeCounter()` returning `{ inc, dec, reset, value }` using a closure.
9. Predict the output order: a sync log, `setTimeout 0`, `Promise.then`, `queueMicrotask`, and an `async` function that logs before and after `await null`.
10. Write `sleep(ms)` and an async `retry(fn, times, delayMs)` with exponential backoff.
11. Write `fetchAll(urls)` that fetches in parallel and returns only the successful JSON bodies (use `allSettled`).
12. Write a `Stack` class with a private `#items`, `push`, `pop`, `peek`, and a `size` getter.
13. Implement `debounce(fn, ms)`.
14. Given a list of permission names a user has and a list a page requires, use Set methods to return the missing permissions.

**Hard**
15. Write a `fibonacci()` generator and a lazy `take(n, iter)`; get the first 10 numbers. Then do it with iterator helpers.
16. Implement `memoize(fn)` using a `Map`.
17. Create a `Proxy` that rejects a non-number `age` and logs every property read.
18. Write `deepEqual(a, b)` for plain objects, arrays and primitives.
19. Write an async generator `paginate(fetchPage)` and consume it with `for await` and with `Array.fromAsync`.
20. Implement `promiseAll(promises)` from scratch.
21. Implement `pipe(...fns)` and `curry(fn)`.
22. Write a `Timer` resource that starts an interval and implements `[Symbol.dispose]` so that `using t = new Timer(...)` clears it automatically.
23. Write `throttle(fn, ms)` that calls `fn` at most once per `ms` (leading edge).
24. Implement `mapLimit(items, limit, fn)` that runs at most `limit` async calls at a time and keeps results in input order.

**Debugging and review** (the kind of work you will do most days)

Each of these starts from code that looks reasonable and is wrong. Before you fix anything, write down in one sentence *why* it is wrong.

25. This function returns an empty array. Explain why, then fix it so the users load in parallel.
```js
async function loadUsers(ids) {
  const users = [];
  ids.forEach(async id => { users.push(await fetchUser(id)); });
  return users;
}
```
26. After a few calls, every caller of `withDefaults` gets the same settings. Find the bug and fix it so it cannot come back.
```js
const DEFAULTS = { retries: 3, timeoutMs: 1000 };
function withDefaults(options) {
  const result = DEFAULTS;
  Object.assign(result, options);
  return result;
}
```
27. `topThree([5, 100, 25, 9])` should return the three highest scores, highest first. It returns `[25, 5, 9]` and also changes the caller's array. Fix both problems.
```js
const topThree = scores => scores.sort().slice(-3);
```
28. A dashboard mounts and unmounts a widget many times, and memory keeps growing. Write a `createStore(initial)` with `getState`, `setState` and a `subscribe(fn)` that returns an unsubscribe function, and show that 100 mounts followed by 100 unmounts leave zero listeners.
29. Write `latestOnly(fn)`: it wraps an async function so that when several calls overlap, only the most recent call reports a real result and earlier calls report `{ stale: true }`. Prove it with a slow call followed by a fast one.
30. Code review. List every problem you can find in this function (there are at least six), then rewrite it.
```js
function loadComments(postId) {
  var list = document.querySelector('#comments');
  fetch('/api/posts/' + postId + '/comments')
    .then(res => res.json())
    .then(data => {
      if (data.length == 0) list.innerHTML = 'No comments';
      for (var i = 0; i < data.length; i++) {
        list.innerHTML += '<li>' + data[i].text + '</li>';
      }
    });
}
```
31. Write a `throttle(fn, ms, now)` whose clock can be replaced, and test it with `node:test` without waiting for real time.

---

# Exercise solutions

Every solution below runs as-is in Node 24 (`node solutions.mjs`), except where a fake API is noted. Solution 31 is a test file: save it separately and run it with `node --test`.

```js
// 1
function sumTo(n) { let total = 0; for (let i = 1; i <= n; i++) total += i; return total; }
console.log(sumTo(10));                                      // → 55

// 2
const greet = ({ name, greeting = 'Hello' }) => `${greeting}, ${name}!`;
console.log(greet({ name: 'Ada' }));                         // → Hello, Ada!

// 3
console.log([1, 2, 3, 4, 5].filter(n => n % 2).map(n => n * n)); // → [ 1, 9, 25 ]

// 4
const merged = { ...{ a: 1, b: 2 }, ...{ b: 3, c: 4 } };
const { a: _removed, ...withoutA } = merged;
console.log(merged, withoutA);                               // → { a: 1, b: 3, c: 4 } { b: 3, c: 4 }

// 5
const user = { profile: { age: 0 } };
console.log(user.profile?.age ?? 18);                        // → 0
console.log({}.profile?.age ?? 18);                          // → 18

// 6
const letters = ['b', 'a', 'b', 'c'];
console.log([...new Set(letters)].toSorted(), letters);      // → [ 'a', 'b', 'c' ] [ 'b', 'a', 'b', 'c' ]
```

```js
// 7
const groupBy = (arr, fn) => arr.reduce((acc, x) => { (acc[fn(x)] ??= []).push(x); return acc; }, {});
const words = ['apple', 'avocado', 'banana'];
console.log(groupBy(words, w => w[0]));       // → { a: [ 'apple', 'avocado' ], b: [ 'banana' ] }
console.log(Object.groupBy(words, w => w[0])); // → [Object: null prototype] { a: [ 'apple', 'avocado' ], b: [ 'banana' ] }
// Same groups; Object.groupBy returns a null-prototype object.

// 8
function makeCounter(start = 0) {
  let v = start;
  return { inc: () => ++v, dec: () => --v, reset: () => (v = start), value: () => v };
}
const counter = makeCounter(5);
counter.inc(); counter.inc(); counter.dec();
console.log(counter.value());                 // → 6
counter.reset();
console.log(counter.value());                 // → 5
```

```js
// 9
console.log('1 sync');
setTimeout(() => console.log('7 timeout'));
Promise.resolve().then(() => console.log('4 then'));
queueMicrotask(() => console.log('5 microtask'));
(async () => { console.log('2 async start'); await null; console.log('6 after await'); })();
console.log('3 sync end');
// → 1 sync
// → 2 async start
// → 3 sync end
// → 4 then
// → 5 microtask
// → 6 after await
// → 7 timeout
// Why: the async function runs synchronously until its first await. Then the three
// microtasks run in the order they were queued, and the timer task runs last.
```

```js
// 10
const sleep = ms => new Promise(r => setTimeout(r, ms));
async function retry(fn, times = 3, delayMs = 200) {
  let lastErr;
  for (let i = 0; i < times; i++) {
    try { return await fn(i); }
    catch (e) { lastErr = e; if (i < times - 1) await sleep(delayMs * 2 ** i); }
  }
  throw lastErr;
}
let attempts = 0;
console.log(await retry(async () => { if (++attempts < 3) throw new Error('flaky'); return 'ok'; }, 3, 10));
// → ok   (succeeded on the 3rd attempt)

// 11
async function fetchAll(urls) {
  const results = await Promise.allSettled(urls.map(async u => {
    const r = await fetch(u);
    if (!r.ok) throw new Error(`HTTP ${r.status}`);
    return r.json();
  }));
  return results.filter(r => r.status === 'fulfilled').map(r => r.value);
}
// usage: await fetchAll(['/api/a', '/api/b'])  — needs a real server
```

```js
// 12
class Stack {
  #items = [];
  push(x) { this.#items.push(x); return this; }
  pop() { return this.#items.pop(); }
  peek() { return this.#items.at(-1); }
  get size() { return this.#items.length; }
}
const s = new Stack().push(1).push(2);
console.log(s.peek(), s.size, s.pop(), s.size); // → 2 2 2 1

// 13
function debounce(fn, ms) {
  let timer;
  return function (...args) {
    clearTimeout(timer);
    timer = setTimeout(() => fn.apply(this, args), ms);
  };
}
const log = debounce(v => console.log('debounced:', v), 20);
log(1); log(2); log(3);
await new Promise(r => setTimeout(r, 40));    // → debounced: 3   (only the last call runs)

// 14
const has = ['read', 'comment'];
const needs = ['read', 'write', 'delete'];
console.log([...new Set(needs).difference(new Set(has))]); // → [ 'write', 'delete' ]
```

```js
// 15
function* fibonacci() { let [a, b] = [0, 1]; while (true) { yield a; [a, b] = [b, a + b]; } }
function* take(n, it) { if (n <= 0) return; let i = 0; for (const x of it) { yield x; if (++i >= n) return; } }
console.log([...take(10, fibonacci())]);      // → [ 0, 1, 1, 2, 3, 5, 8, 13, 21, 34 ]
console.log(fibonacci().take(10).toArray());  // → [ 0, 1, 1, 2, 3, 5, 8, 13, 21, 34 ]

// 16
function memoize(fn) {
  const cache = new Map();
  return (...args) => {
    const key = JSON.stringify(args);          // fine for primitive arguments
    if (!cache.has(key)) cache.set(key, fn(...args));
    return cache.get(key);
  };
}
let slowCalls = 0;
const slowSquare = memoize(n => { slowCalls++; return n * n; });
slowSquare(4); slowSquare(4);
console.log(slowSquare(4), slowCalls);        // → 16 1

// 17
const person = new Proxy({ age: 1 }, {
  get(t, k, r) { console.log('read', String(k)); return Reflect.get(t, k, r); },
  set(t, k, v, r) {
    if (k === 'age' && typeof v !== 'number') throw new TypeError('age must be a number');
    return Reflect.set(t, k, v, r);
  },
});
person.age;                                   // → read age
try { person.age = 'ten'; } catch (e) { console.log(e.message); } // → age must be a number
```

```js
// 18
function deepEqual(a, b) {
  if (Object.is(a, b)) return true;
  if (typeof a !== 'object' || typeof b !== 'object' || a === null || b === null) return false;
  if (Array.isArray(a) !== Array.isArray(b)) return false;
  const ka = Object.keys(a), kb = Object.keys(b);
  return ka.length === kb.length && ka.every(k => Object.hasOwn(b, k) && deepEqual(a[k], b[k]));
}
console.log(deepEqual({ a: [1, { b: 2 }] }, { a: [1, { b: 2 }] })); // → true
console.log(deepEqual({ a: 1 }, { a: '1' }), deepEqual([1], { 0: 1 })); // → false false

// 19 (with a fake page fetcher)
async function* paginate(fetchPage) {
  for (let page = 1; ; page++) {
    const items = await fetchPage(page);
    if (!items.length) return;
    yield* items;
  }
}
const fakePage = async page => (page <= 2 ? [`p${page}-1`, `p${page}-2`] : []);
for await (const item of paginate(fakePage)) console.log(item);
// → p1-1
// → p1-2
// → p2-1
// → p2-2
console.log(await Array.fromAsync(paginate(fakePage))); // → [ 'p1-1', 'p1-2', 'p2-1', 'p2-2' ]
```

```js
// 20
function promiseAll(iterable) {
  return new Promise((resolve, reject) => {
    const results = [];
    let remaining = 0, index = 0;
    for (const item of iterable) {
      const i = index++;
      remaining++;
      Promise.resolve(item).then(value => {
        results[i] = value;
        if (--remaining === 0) resolve(results);
      }, reject);
    }
    if (remaining === 0) resolve(results);    // empty input
  });
}
console.log(await promiseAll([1, Promise.resolve(2), new Promise(r => setTimeout(() => r(3), 5))])); // → [ 1, 2, 3 ]
console.log(await promiseAll([]));            // → []
await promiseAll([Promise.reject(new Error('x'))]).catch(e => console.log('rejected', e.message)); // → rejected x

// 21
const pipe = (...fns) => x => fns.reduce((v, f) => f(v), x);
const curry = fn => function curried(...args) {
  return args.length >= fn.length ? fn(...args) : (...more) => curried(...args, ...more);
};
console.log(pipe(x => x + 1, x => x * 2)(3));        // → 8
console.log(curry((a, b, c) => a + b + c)(1)(2)(3)); // → 6
console.log(curry((a, b, c) => a + b + c)(1, 2)(3)); // → 6
```

```js
// 22
class Timer {
  #id;
  ticks = 0;
  constructor(ms) { this.#id = setInterval(() => this.ticks++, ms); }
  [Symbol.dispose]() { clearInterval(this.#id); console.log('timer cleared'); }
}
{
  using t = new Timer(5);
  await new Promise(r => setTimeout(r, 30));
  console.log(t.ticks > 0);                    // → true
}                                               // → timer cleared

// 23
function throttle(fn, ms) {
  let last = -Infinity;
  return function (...args) {
    const now = Date.now();
    if (now - last >= ms) { last = now; return fn.apply(this, args); }
  };
}
let throttledCalls = 0;
const onScroll = throttle(() => throttledCalls++, 1000);
onScroll(); onScroll(); onScroll();
console.log(throttledCalls);                    // → 1

// 24
async function mapLimit(items, limit, fn) {
  const results = new Array(items.length);
  let next = 0;
  const worker = async () => {
    while (next < items.length) {
      const i = next++;
      results[i] = await fn(items[i], i);
    }
  };
  await Promise.all(Array.from({ length: Math.min(limit, items.length) }, worker));
  return results;
}
let running = 0, maxRunning = 0;
const out = await mapLimit([30, 10, 20, 5], 2, async ms => {
  maxRunning = Math.max(maxRunning, ++running);
  await new Promise(r => setTimeout(r, ms));
  running--;
  return ms * 2;
});
console.log(out, maxRunning);                   // → [ 60, 20, 40, 10 ] 2
```

```js
// 25 — forEach ignores the promises its callback returns, so `return users` runs before any push.
const fetchUser = id => new Promise(resolve => setTimeout(() => resolve({ id, name: `user${id}` }), 10));

async function loadUsersBuggy(ids) {
  const users = [];
  ids.forEach(async id => { users.push(await fetchUser(id)); });
  return users;
}
console.log((await loadUsersBuggy([1, 2])).length);     // → 0   (returned before any push happened)

async function loadUsers(ids) {
  return Promise.all(ids.map(id => fetchUser(id)));      // parallel, input order kept, errors propagate
}
console.log(await loadUsers([1, 2]));                   // → [ { id: 1, name: 'user1' }, { id: 2, name: 'user2' } ]
// Lesson: an array filled from inside async callbacks is a warning sign. Return values instead.
```

```js
// 26 — `const result = DEFAULTS` copies the reference, so Object.assign mutates the shared object (T1.18).
const DEFAULTS = Object.freeze({ retries: 3, timeoutMs: 1000 });     // freezing turns a silent bug into a TypeError
const withDefaults = options => ({ ...DEFAULTS, ...options });        // a new object on every call
const first = withDefaults({ retries: 0 });
const second = withDefaults({});
console.log(first.retries, second.retries, DEFAULTS.retries);        // → 0 3 3

// 27 — two bugs: sort() with no comparator compares as strings, and it mutates the argument.
const topThree = list => list.toSorted((a, b) => b - a).slice(0, 3);
const scores = [5, 100, 25, 9];
console.log(topThree(scores), scores);                               // → [ 100, 25, 9 ] [ 5, 100, 25, 9 ]
```

```js
// 28 — every subscribe needs an unsubscribe, and the caller must actually call it.
function createStore(initial) {
  let state = initial;
  const listeners = new Set();
  return {
    getState: () => state,
    setState(update) { state = { ...state, ...update }; listeners.forEach(fn => fn(state)); },
    subscribe(fn) { listeners.add(fn); return () => listeners.delete(fn); },
    get listenerCount() { return listeners.size; },
  };
}
const store = createStore({ count: 0 });
function mountWidget() {
  const unsubscribe = store.subscribe(state => { /* re-render with state */ });
  return unsubscribe;                                    // this is the widget's "unmount"
}
const unmounts = Array.from({ length: 100 }, mountWidget);
console.log(store.listenerCount);                        // → 100
unmounts.forEach(unmount => unmount());
console.log(store.listenerCount);                        // → 0
// This is the contract behind React's `useEffect(() => { ...; return cleanup; })`.

// 29
function latestOnly(fn) {
  let latest = 0;
  return async (...args) => {
    const mine = ++latest;
    const result = await fn(...args);
    return mine === latest ? { stale: false, result } : { stale: true };
  };
}
const shout = latestOnly((q, ms) => new Promise(r => setTimeout(() => r(q.toUpperCase()), ms)));
const [slow, fast] = await Promise.all([shout('re', 30), shout('react', 5)]);
console.log(slow, fast);                                 // → { stale: true } { stale: false, result: 'REACT' }
```

```js
// 30 — problems in the original:
//  1. No `return`: callers cannot await it or handle its errors (a floating promise).
//  2. No res.ok check: a 404 or 500 page is parsed as if it were data.
//  3. No .catch: a network failure becomes an unhandled rejection and the user sees nothing.
//  4. innerHTML with user-written text: an XSS hole.
//  5. `innerHTML +=` in a loop re-parses the whole list on every iteration (slow, and it drops listeners).
//  6. Old comments are never cleared, so calling it twice duplicates the list.
//  7. `var` and `==`; string concatenation in a URL with no encoding; no cancellation for a stale request.
//  8. Fetching and rendering are mixed in one function, so neither can be tested alone.
class HttpError extends Error {
  constructor(status) { super(`HTTP ${status}`); this.name = 'HttpError'; this.status = status; }
}

// Data: no DOM, easy to test (fetchImpl can be replaced by a fake)
async function loadComments(postId, { fetchImpl = fetch, signal } = {}) {
  const res = await fetchImpl(`/api/posts/${encodeURIComponent(postId)}/comments`, { signal });
  if (!res.ok) throw new HttpError(res.status);
  const data = await res.json();
  if (!Array.isArray(data)) throw new TypeError('Expected an array of comments');
  return data;
}

// View: no network (browser only)
function renderComments(listEl, comments) {
  if (comments.length === 0) { listEl.textContent = 'No comments'; return; }
  listEl.replaceChildren(...comments.map(comment => {
    const li = document.createElement('li');
    li.textContent = comment.text;                       // text, never HTML
    return li;
  }));
}

const fakeFetch = async () => ({ ok: true, status: 200, json: async () => [{ text: '<b>hi</b>' }] });
console.log(await loadComments('a/b', { fetchImpl: fakeFetch }));    // → [ { text: '<b>hi</b>' } ]
await loadComments(1, { fetchImpl: async () => ({ ok: false, status: 500 }) })
  .catch(e => console.log(e.name, e.status));                         // → HttpError 500
// The caller decides what a failure looks like:
//   try { renderComments(list, await loadComments(id)); } catch (e) { showError(e); }
```

```js
// 31 — throttle.test.mjs, run with: node --test
import { test } from 'node:test';
import assert from 'node:assert/strict';

function throttle(fn, ms, now = Date.now) {
  let last = -Infinity;
  return (...args) => {
    const t = now();
    if (t - last >= ms) { last = t; return fn(...args); }
  };
}

test('throttle lets the first call through and blocks calls inside the window', () => {
  let time = 0;                                          // a clock the test controls
  const calls = [];
  const log = throttle(v => calls.push(v), 100, () => time);

  log('a');             // t = 0: runs
  time = 99;  log('b'); // inside the window: ignored
  time = 100; log('c'); // window over: runs
  assert.deepEqual(calls, ['a', 'c']);
});

test('throttle passes arguments and returns the result', () => {
  const double = throttle(n => n * 2, 100, () => 0);
  assert.equal(double(21), 42);
  assert.equal(double(21), undefined);                   // a throttled call returns nothing
});
// → ✔ throttle lets the first call through and blocks calls inside the window
// → ✔ throttle passes arguments and returns the result
```

---

# One-page cheat sheet

```text
// Declarations and functions
const x = 1; let y = 2;                         // never var
const f = (a, b = 1, ...rest) => a + b;
function g({ name, age = 18 } = {}) {}

// Strings
`Hi ${name}`   s.replaceAll('a','b')   s.at(-1)   s.padStart(3,'0')   [...s]   s.isWellFormed()

// Objects
const { a, b: renamed = 5, ...others } = obj;     const o2 = { ...o, k: 1 };
obj?.deep?.[key] ?? fallback;     x ??= 1;   x ||= 1;   x &&= 1;
Object.entries(o)  Object.fromEntries(e)  Object.hasOwn(o,'k')  Object.groupBy(arr, fn)  Map.groupBy(arr, fn)
structuredClone(o)   Object.freeze(o)

// Arrays
map filter reduce find findLast findIndex some every includes flat flatMap at
toSorted() toReversed() toSpliced() with(i, v)     [...new Set(a)]     Array.from(iter, fn)
await Array.fromAsync(asyncIterable)

// Async
const res = await fetch(url, { signal: AbortSignal.timeout(5000) });
if (!res.ok) throw new Error(`HTTP ${res.status}`);   const data = await res.json();
await Promise.all([...]) / allSettled / race / any
const { promise, resolve, reject } = Promise.withResolvers();
Promise.try(() => maybeSyncOrAsync())

// Modules
import def, { named as alias } from './m.js';   export const v = 1;   export default fn;
const m = await import('./lazy.js');
import cfg from './c.json' with { type: 'json' };

// Classes
class A extends B { #p = 1; static s = 0; static { } get g() {} constructor() { super(); } #m() {} }
#p in obj   // brand check

// Iteration
for (const x of iterable) {}    for await (const x of asyncIterable) {}    function* g() { yield 1; }
iter.map(f).filter(f).take(n).toArray()        Iterator.from(x)        Iterator.concat(a, b)

// Collections
new Map([[k, v]])  map.getOrInsert(k, d)  map.getOrInsertComputed(k, fn)  new Set(arr)  new WeakMap()
a.union(b)  a.intersection(b)  a.difference(b)  a.symmetricDifference(b)  a.isSubsetOf(b)

// Errors
try {} catch {} finally {}     throw new Error('msg', { cause: e });     Error.isError(e)

// Resources (ES2027)
using r = getResource();     await using c = await connect();     new DisposableStack()

// Dates (ES2027)
Temporal.Now.plainDateISO()   Temporal.PlainDate.from('2026-12-23').add({ months: 1 })

// Equality: === always (x == null is the only exception).  Falsy: false 0 -0 0n '' null undefined NaN
// Event loop: sync → ALL microtasks (promises, await) → render → ONE task (timers, events) → repeat
// References: assignment and arguments share objects; copy what you did not create; === compares identity
```

| Need | Use |
|---|---|
| Default only for null/undefined | `??`, `??=` |
| Safe property access | `?.` |
| Copy without mutating | spread, `toSorted`, `with`, `structuredClone` |
| Parallel async | `Promise.all` / `allSettled` |
| Loop with `await` | `for...of` (not `forEach`) |
| Dictionary with dynamic keys | `Map` |
| Unique values / set algebra | `Set` + Set methods |
| Private data | `#field` |
| Guaranteed cleanup | `using` / `try...finally` |
| Date/number formatting | `Intl` |
| Date arithmetic and time zones | Temporal (or a polyfill) |
| Huge integers | `BigInt` |
| Lazy / infinite sequences | generators + iterator helpers |

**Where next?** Build the projects in the [practice path](#practice-path-what-to-build-next). Then read [`05-typescript-guide.md`](./05-typescript-guide.md) to add types to everything above, and [`06-react-guide.md`](./06-react-guide.md) to build UIs.

*End of guide.*
