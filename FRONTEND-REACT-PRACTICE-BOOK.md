# Scenario-Based Practice Book: React and TypeScript

A self-test workbook of 96 scenario problems in 8 topics on React 19, TypeScript and Vite, from beginner to expert. Each scenario gives a realistic situation (often with code), a set of tasks, collapsible hints, and a collapsible full solution with the reasoning, wrong alternatives, trade-offs, common mistakes and a follow-up twist.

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

- Code was compiled with `tsc` and run with Vitest and React Testing Library (jsdom) in throwaway projects; each topic notes the versions used. Browser-only behaviour (layout, real network, Lighthouse numbers) is labelled as coming from documentation.
- Where a statement comes from documentation rather than a reproduced run, the text says so.
- Library versions move quickly; if a result differs on your machine, check the versions noted in the topic first.

## Table of contents

- [Topic 1: TypeScript for UI Code](#topic-1-typescript-for-ui-code) (12 scenarios)
- [Topic 2: React rendering and hooks](#topic-2-react-rendering-and-hooks) (12 scenarios)
- [Topic 3: Data fetching and state](#topic-3-data-fetching-and-state) (12 scenarios)
- [Topic 4: Forms and validation](#topic-4-forms-and-validation) (12 scenarios)
- [Topic 5: Routing, auth and browser security](#topic-5-routing-auth-and-browser-security) (12 scenarios)
- [Topic 6: React Performance](#topic-6-react-performance) (12 scenarios)
- [Topic 7: Frontend testing](#topic-7-frontend-testing) (12 scenarios)
- [Topic 8: Architecture, Accessibility and Tooling](#topic-8-architecture-accessibility-and-tooling) (12 scenarios)

## Scenario index by level

### Beginner

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.1](#scenario-11-the-falsy-zero) | The Falsy Zero | 1. TypeScript for UI Code |
| [Scenario 1.2](#scenario-12-any-versus-unknown-at-the-json-boundary) | any Versus unknown at the JSON Boundary | 1. TypeScript for UI Code |
| [Scenario 1.3](#scenario-13-status-strings-enum-or-literal-union) | Status Strings: Enum or Literal Union? | 1. TypeScript for UI Code |
| [Scenario 2.1](#scenario-21-three-clicks-one-increment) | Three clicks, one increment | 2. React rendering and hooks |
| [Scenario 2.2](#scenario-22-the-cart-that-never-updates) | The cart that never updates | 2. React rendering and hooks |
| [Scenario 2.3](#scenario-23-notes-jump-to-the-wrong-book) | Notes jump to the wrong book | 2. React rendering and hooks |
| [Scenario 3.1](#scenario-31-the-empty-bookshelf-that-was-really-an-outage) | The empty bookshelf that was really an outage | 3. Data fetching and state |
| [Scenario 3.2](#scenario-32-why-the-catalog-fetched-twice) | Why the catalog fetched twice | 3. Data fetching and state |
| [Scenario 3.3](#scenario-33-where-does-this-state-live) | Where does this state live? | 3. Data fetching and state |
| [Scenario 4.1](#scenario-41-the-newsletter-box-that-will-not-type) | The newsletter box that will not type | 4. Forms and validation |
| [Scenario 4.2](#scenario-42-what-does-the-form-actually-send) | What does the form actually send? | 4. Forms and validation |
| [Scenario 4.3](#scenario-43-when-should-the-error-appear) | When should the error appear? | 4. Forms and validation |
| [Scenario 5.1](#scenario-51-the-signed-in-user-who-lands-on-the-login-page) | The signed-in user who lands on the login page | 5. Routing, auth and browser security |
| [Scenario 5.2](#scenario-52-what-does-react-do-with-a-hostile-review) | What does React do with a hostile review? | 5. Routing, auth and browser security |
| [Scenario 5.3](#scenario-53-where-should-the-token-live) | Where should the token live? | 5. Routing, auth and browser security |
| [Scenario 6.1](#scenario-61-the-memoized-shelf-that-renders-anyway) | The memoized shelf that renders anyway | 6. React Performance |
| [Scenario 6.2](#scenario-62-who-re-renders-when-the-clock-ticks) | Who re-renders when the clock ticks? | 6. React Performance |
| [Scenario 6.3](#scenario-63-the-search-box-that-renders-twice) | The search box that renders twice | 6. React Performance |
| [Scenario 7.1](#scenario-71-pick-the-right-query-for-a-button) | Pick the right query for a button | 7. Frontend testing |
| [Scenario 7.2](#scenario-72-getby-queryby-or-findby-predict-the-failure) | getBy, queryBy or findBy? Predict the failure | 7. Frontend testing |
| [Scenario 7.3](#scenario-73-the-click-that-never-happened) | The click that never happened | 7. Frontend testing |
| [Scenario 8.1](#scenario-81-the-placeholder-that-vanished) | The Placeholder That Vanished | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.2](#scenario-82-which-variables-reach-the-browser) | Which Variables Reach the Browser? | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.3](#scenario-83-fifty-files-in-components) | Fifty Files in components/ | 8. Architecture, Accessibility and Tooling |

### Intermediate

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.4](#scenario-14-the-book-that-was-never-a-date) | The Book That Was Never a Date | 1. TypeScript for UI Code |
| [Scenario 1.5](#scenario-15-four-booleans-and-a-blank-screen) | Four Booleans and a Blank Screen | 1. TypeScript for UI Code |
| [Scenario 1.6](#scenario-16-what-does-omit-do-to-a-union) | What Does Omit Do to a Union? | 1. TypeScript for UI Code |
| [Scenario 2.4](#scenario-24-the-filter-that-renders-twice) | The filter that renders twice | 2. React rendering and hooks |
| [Scenario 2.5](#scenario-25-old-book-title-wins-the-race) | Old book title wins the race | 2. React rendering and hooks |
| [Scenario 2.6](#scenario-26-subscribed-twice-in-development) | Subscribed twice in development | 2. React rendering and hooks |
| [Scenario 3.4](#scenario-34-search-results-from-the-past) | Search results from the past | 3. Data fetching and state |
| [Scenario 3.5](#scenario-35-the-error-flash-after-a-fast-click) | The error flash after a fast click | 3. Data fetching and state |
| [Scenario 3.6](#scenario-36-page-5-of-nothing) | Page 5 of nothing | 3. Data fetching and state |
| [Scenario 4.4](#scenario-44-the-server-said-no-the-screen-said-nothing) | The server said no, the screen said nothing | 4. Forms and validation |
| [Scenario 4.5](#scenario-45-duplicate-orders-despite-a-disabled-button) | Duplicate orders despite a disabled button | 4. Forms and validation |
| [Scenario 4.6](#scenario-46-the-invoice-row-that-kept-the-wrong-text) | The invoice row that kept the wrong text | 4. Forms and validation |
| [Scenario 5.4](#scenario-54-five-requests-five-redirects) | Five requests, five redirects | 5. Routing, auth and browser security |
| [Scenario 5.5](#scenario-55-the-pen-tester-who-became-admin) | The pen tester who became "Admin" | 5. Routing, auth and browser security |
| [Scenario 5.6](#scenario-56-the-login-route-that-never-loads) | The login route that never loads | 5. Routing, auth and browser security |
| [Scenario 6.4](#scenario-64-which-of-these-deserve-memo) | Which of these deserve memo? | 6. React Performance |
| [Scenario 6.5](#scenario-65-provider-value-who-wakes-up) | Provider value: who wakes up? | 6. React Performance |
| [Scenario 6.6](#scenario-66-the-dashboard-that-got-30-heavier) | The dashboard that got 30% heavier | 6. React Performance |
| [Scenario 7.4](#scenario-74-the-list-that-is-never-found) | The list that is never found | 7. Frontend testing |
| [Scenario 7.5](#scenario-75-mocking-the-api-module) | Mocking the API module | 7. Frontend testing |
| [Scenario 7.6](#scenario-76-passes-alone-fails-in-the-full-run) | Passes alone, fails in the full run | 7. Frontend testing |
| [Scenario 8.4](#scenario-84-the-card-nobody-could-tab-to) | The Card Nobody Could Tab To | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.5](#scenario-85-nine-props-and-a-boolean-maze) | Nine Props and a Boolean Maze | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.6](#scenario-86-one-bad-row-a-white-screen) | One Bad Row, a White Screen | 8. Architecture, Accessibility and Tooling |

### Advanced

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.7](#scenario-17-the-button-that-accepted-everything) | The Button That Accepted Everything | 1. TypeScript for UI Code |
| [Scenario 1.8](#scenario-18-one-select-to-rule-them-all) | One Select to Rule Them All | 1. TypeScript for UI Code |
| [Scenario 1.9](#scenario-19-crash-on-the-empty-shelf) | Crash on the Empty Shelf | 1. TypeScript for UI Code |
| [Scenario 2.7](#scenario-27-the-ticker-that-stops-at-1) | The ticker that stops at 1 | 2. React rendering and hooks |
| [Scenario 2.8](#scenario-28-stop-button-that-does-nothing) | Stop button that does nothing | 2. React rendering and hooks |
| [Scenario 2.9](#scenario-29-design-a-debounce-hook) | Design a debounce hook | 2. React rendering and hooks |
| [Scenario 3.7](#scenario-37-the-rollback-that-undid-someone-elses-click) | The rollback that undid someone else's click | 3. Data fetching and state |
| [Scenario 3.8](#scenario-38-400-rows-re-render-on-every-keystroke) | 400 rows re-render on every keystroke | 3. Data fetching and state |
| [Scenario 3.9](#scenario-39-same-url-three-requests) | Same URL, three requests | 3. Data fetching and state |
| [Scenario 4.7](#scenario-47-cover-image-upload) | Cover image upload | 4. Forms and validation |
| [Scenario 4.8](#scenario-48-errors-only-a-mouse-user-can-see) | Errors only a mouse user can see | 4. Forms and validation |
| [Scenario 4.9](#scenario-49-form-actions-wipe-what-the-user-typed) | Form actions wipe what the user typed | 4. Forms and validation |
| [Scenario 5.7](#scenario-57-the-login-link-that-sends-users-elsewhere) | The login link that sends users elsewhere | 5. Routing, auth and browser security |
| [Scenario 5.8](#scenario-58-works-in-dev-failed-to-fetch-in-staging) | Works in dev, "Failed to fetch" in staging | 5. Routing, auth and browser security |
| [Scenario 5.9](#scenario-59-moving-to-cookies-do-we-need-csrf-protection) | Moving to cookies: do we need CSRF protection? | 5. Routing, auth and browser security |
| [Scenario 6.7](#scenario-67-typeahead-shows-the-wrong-results) | Typeahead shows the wrong results | 6. React Performance |
| [Scenario 6.8](#scenario-68-ten-thousand-stock-rows) | Ten thousand stock rows | 6. React Performance |
| [Scenario 6.9](#scenario-69-predict-the-tab-switch) | Predict the tab switch | 6. React Performance |
| [Scenario 7.7](#scenario-77-testing-a-debounce-hook) | Testing a debounce hook | 7. Frontend testing |
| [Scenario 7.8](#scenario-78-fake-timers-freeze-the-suite) | Fake timers freeze the suite | 7. Frontend testing |
| [Scenario 7.9](#scenario-79-reproducing-a-race-condition-on-demand) | Reproducing a race condition on demand | 7. Frontend testing |
| [Scenario 8.7](#scenario-87-the-dialog-that-lost-the-keyboard) | The Dialog That Lost the Keyboard | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.8](#scenario-88-green-build-red-types) | Green Build, Red Types | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.9](#scenario-89-staging-url-in-production) | Staging URL in Production | 8. Architecture, Accessibility and Tooling |

### Expert

| Scenario | Title | Topic |
|---|---|---|
| [Scenario 1.10](#scenario-110-the-cart-action-nobody-handled) | The Cart Action Nobody Handled | 1. TypeScript for UI Code |
| [Scenario 1.11](#scenario-111-trust-the-server-or-parse-it) | Trust the Server or Parse It? | 1. TypeScript for UI Code |
| [Scenario 1.12](#scenario-112-reading-mapped-and-template-types) | Reading Mapped and Template Types | 1. TypeScript for UI Code |
| [Scenario 2.10](#scenario-210-the-request-storm) | The request storm | 2. React rendering and hooks |
| [Scenario 2.11](#scenario-211-who-keeps-the-draft) | Who keeps the draft? | 2. React rendering and hooks |
| [Scenario 2.12](#scenario-212-reconnect-on-every-theme-change) | Reconnect on every theme change | 2. React rendering and hooks |
| [Scenario 3.10](#scenario-310-the-badge-that-crashed-the-page) | The badge that crashed the page | 3. Data fetching and state |
| [Scenario 3.11](#scenario-311-suspense-pager-that-never-finishes) | Suspense pager that never finishes | 3. Data fetching and state |
| [Scenario 3.12](#scenario-312-five-requests-five-token-refreshes) | Five requests, five token refreshes | 3. Data fetching and state |
| [Scenario 4.10](#scenario-410-the-username-check-that-lies) | The username check that lies | 4. Forms and validation |
| [Scenario 4.11](#scenario-411-a-200-field-form-that-lags) | A 200-field form that lags | 4. Forms and validation |
| [Scenario 4.12](#scenario-412-wizard-rejected-on-step-1-while-the-user-is-on-step-3) | Wizard rejected on step 1 while the user is on step 3 | 4. Forms and validation |
| [Scenario 5.10](#scenario-510-five-parallel-refreshes-and-a-revoked-session) | Five parallel refreshes and a revoked session | 5. Routing, auth and browser security |
| [Scenario 5.11](#scenario-511-logged-out-in-one-tab-still-alice-in-the-other) | Logged out in one tab, still Alice in the other | 5. Routing, auth and browser security |
| [Scenario 5.12](#scenario-512-rendering-rich-text-reviews-safely) | Rendering rich-text reviews safely | 5. Routing, auth and browser security |
| [Scenario 6.10](#scenario-610-typing-lags-in-the-invoice-table) | Typing lags in the invoice table | 6. React Performance |
| [Scenario 6.11](#scenario-611-the-product-page-fails-core-web-vitals) | The product page fails Core Web Vitals | 6. React Performance |
| [Scenario 6.12](#scenario-612-cart-updates-re-render-the-whole-page) | Cart updates re-render the whole page | 6. React Performance |
| [Scenario 7.10](#scenario-710-what-deserves-a-test-in-checkout) | What deserves a test in checkout? | 7. Frontend testing |
| [Scenario 7.11](#scenario-711-taming-60-tests-with-copied-setup) | Taming 60 tests with copied setup | 7. Frontend testing |
| [Scenario 7.12](#scenario-712-strictmode-and-the-one-shot-mock) | StrictMode and the one-shot mock | 7. Frontend testing |
| [Scenario 8.10](#scenario-810-upgrading-react-without-a-weekend-outage) | Upgrading React Without a Weekend Outage | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.11](#scenario-811-the-import-cycle-that-returned-undefined) | The Import Cycle That Returned undefined | 8. Architecture, Accessibility and Tooling |
| [Scenario 8.12](#scenario-812-stale-chunk-after-fridays-deploy) | Stale Chunk After Friday's Deploy | 8. Architecture, Accessibility and Tooling |

## Skills map: which topic fixes which weakness

| If you struggle with | Start with topic |
|---|---|
| TypeScript types for UI and API data | 1 |
| Rendering, hooks, stale closures, effects | 2 |
| Loading states, races, caching, server state | 3 |
| Forms, validation, server errors | 4 |
| Auth, routes, XSS, token handling | 5 |
| Slow renders, bundle size, memoisation | 6 |
| Writing reliable tests | 7 |
| Structure, accessibility, build tooling | 8 |

---

## Topic 1: TypeScript for UI Code

> **What this topic trains:** using the type system to make broken UI states unrepresentable: narrowing, unions, generics, honest API types, utility types, and type-safe props and events. Every scenario is about code you would write in a React component, hook or API helper.

*Verified with React 19.3.1, TypeScript 7.0.2 (`tsc --noEmit`, `strict: true`), Vitest 5.1.2 with React Testing Library (jsdom) and zod 4.6.7. Compiler messages and runtime messages quoted below were observed in that setup. Anything about real browsers is marked "from documentation".*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Predict what a type is after `if`, `typeof`, `===`, `in`, `Array.isArray` and truthiness checks, and choose between `||`, `??` and `== null`.
- [ ] Explain why `unknown` is safe and `any` is not, and handle `catch (e)` and `JSON.parse` correctly.
- [ ] Choose between string-literal unions, `as const` arrays and enums for values that come from an API.
- [ ] Separate the wire type (what JSON really contains) from the domain type (what components want) and map between them.
- [ ] Model async UI state as a discriminated union instead of several booleans.
- [ ] Predict the result of `Pick`, `Omit`, `Partial`, `Required`, `ReturnType`, `Awaited` and know where `Omit` breaks on unions.
- [ ] Write props that make invalid combinations a compile error, and type event handlers correctly.
- [ ] Write a generic component whose type parameter is inferred from props.
- [ ] Use `noUncheckedIndexedAccess` and exhaustive `never` checks to catch missing cases.
- [ ] Decide when a compile-time type is not enough and runtime validation is needed.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 1.1 | The Falsy Zero | Beginner | narrowing, truthiness, `??` vs `\|\|`, `== null` |
| 1.2 | any Versus unknown at the JSON Boundary | Beginner | `any`, `unknown`, `catch (e)`, type guards |
| 1.3 | Status Strings: Enum or Literal Union? | Beginner | literal unions, `as const`, enums, derived types |
| 1.4 | The Book That Was Never a Date | Intermediate | typing API responses, wire vs domain types, generic lies |
| 1.5 | Four Booleans and a Blank Screen | Intermediate | discriminated unions, impossible states, `AsyncState<T>` |
| 1.6 | What Does Omit Do to a Union? | Intermediate | utility types, `keyof` on unions, distributive conditional types |
| 1.7 | The Button That Accepted Everything | Advanced | type-safe props, `never` props, change events |
| 1.8 | One Select to Rule Them All | Advanced | generic components, inference, constraints |
| 1.9 | Crash on the Empty Shelf | Advanced | `noUncheckedIndexedAccess`, optional chaining, array access |
| 1.10 | The Cart Action Nobody Handled | Expert | discriminated action unions, exhaustive checking, `never` |
| 1.11 | Trust the Server or Parse It? | Expert | runtime validation, type guards vs schemas, `z.infer` |
| 1.12 | Reading Mapped and Template Types | Expert | mapped types, key remapping, template literal types, `infer` |

---

### Scenario 1.1: The Falsy Zero

**Level:** Beginner
**Concepts:** narrowing, truthiness, `??` vs `||`, `== null`
**Time to attempt:** 5-10 min

**Situation**
You maintain the quantity column of an online bookstore's warehouse screen. Stock quantities come from the API as `number | null` (null means "not counted yet"). A teammate wrote two helpers and says "TypeScript is happy with the first one's logic, the second one shows `none` for books with 0 copies, and QA reports a white screen for uncounted books". The code:

```ts
function formatQty(q: number | null | undefined): string {
  if (q) {
    return q.toFixed(0);
  }
  return q.toString();
}

function label(q: number | null) { return q ?? "none"; }
function label2(q: number | null) { return q || "none"; }
```

**Your task**
1. Does `formatQty` compile? If not, which line fails and why does TypeScript refuse it even though the `if` "handled" the value?
2. What do `label(0)` and `label2(0)` return? What do both return for `null`?
3. Decide how to rewrite `formatQty` so that 0 shows as `"0"`, null and undefined show as `"-"`, and justify the check you choose.

<details>
<summary>Hints (try first without opening)</summary>

- Ask which values are falsy for the type `number | null | undefined`. Is 0 one of them?
- After `if (q) return ...`, what is left for the code below? It is everything that is NOT truthy.
- Which operator checks for "null or undefined" and nothing else?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Truthiness narrowing removes `null` and `undefined` inside the `if`, but the code after the `if` is the falsy remainder: `0`, `null` and `undefined` (also `NaN`). Narrowing cannot rule `null` out there, so `q.toString()` is rejected. Separately, the check is a logic bug: it treats a real count of 0 as "no value".

Observed compiler output:

```
formatQty.ts(5,10): error TS18049: 'q' is possibly 'null' or 'undefined'.
```

Observed runtime (Vitest): `label(0)` returns `0`, `label2(0)` returns `"none"`, both return `"none"` for `null`.

```
 q value |  q ?? "none"  |  q || "none"
---------+---------------+--------------
   5     |      5        |     5
   0     |      0        |   "none"   <- wrong: 0 is real data
  null   |    "none"     |   "none"
```

**Answer:**

```ts
export function formatQty(q: number | null | undefined): string {
  if (q == null) return "-";   // true only for null and undefined
  return q.toFixed(0);         // q is number here, including 0
}
```

`q == null` is the one place where loose equality is idiomatic: it matches exactly `null` and `undefined`, and TypeScript narrows both away for the rest of the function. This compiled with no errors.

**Why the alternatives fail:**
- `if (!q) return "-"` compiles but shows `-` for a warehouse that really has 0 copies, which is a wrong business result, not a type error.
- `q ?? "none"` for the label is correct, but only because `??` triggers on null and undefined and not on 0. Swapping it for `||` is the bug.
- `q!.toString()` silences the compiler and crashes at runtime on `null` (`Cannot read properties of null`).

**Trade-offs:** `== null` is shorter, but some lint configs forbid `==`; the explicit form `q === null || q === undefined` is equivalent and longer. Using `??` returns a mixed type (`number | string`), which then needs formatting; convert to a string first if the caller expects one.

**Common mistakes:**
- Using `||` for defaults on numbers, strings (`""`) and booleans (`false`).
- Assuming an `if (x)` that returns early also narrows the code after it for `0` and `""`.
- Adding `!` instead of handling the case.

**Follow-up twist:** What changes if the type is `number | null` and the API sends `""` for uncounted books? The type is now a lie: `""` is not a number or null. A type cannot detect that; you need to check or parse the data at the boundary (see Scenarios 1.4 and 1.11).

</details>

---

### Scenario 1.2: any Versus unknown at the JSON Boundary

**Level:** Beginner
**Concepts:** `any`, `unknown`, `catch (e)`, type guards
**Time to attempt:** 10-20 min

**Situation**
A cart page restores a saved cart from `localStorage` and logs errors. Support reports "the cart page white-screens for customers who saved a cart a month ago, but TypeScript showed no errors". The saved format changed from `{"item":[...]}` to `{"items":[...]}` last release. The code:

```ts
function cartSize(json: string) {
  const data: any = JSON.parse(json);
  return data.items.length;
}

try {
  cartSize(localStorage.getItem("cart") ?? "{}");
} catch (e) {
  console.log(e.message);
}
```

**Your task**
1. Why does the file compile today? What happens at runtime with an old saved cart `{"item":[]}`?
2. Change `any` to `unknown` and list the compile errors you expect. What does the second error tell you about `catch (e)`?
3. Decide: write the safe version of `cartSize` and justify why you did not just cast with `as { items: unknown[] }`.

<details>
<summary>Hints (try first without opening)</summary>

- `any` turns checking off for everything touched by the value. `unknown` forces you to prove what it is first.
- With `strict` on, the variable in `catch (e)` is `unknown`, not `any`. Why would that be reasonable? Anything can be thrown, including a string.
- A type assertion tells the compiler what to believe; it does not check anything.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `JSON.parse` returns `any`. Declaring `data: any` keeps it that way, so `data.items.length` is never checked. With the old cart, `data.items` is `undefined`, and reading `.length` throws.

Observed runtime message:

```
Cannot read properties of undefined (reading 'length')
```

Switching to `unknown` (observed):

```
s12.ts(7,10): error TS18046: 'data' is of type 'unknown'.
s12.ts(9,59): error TS18046: 'e' is of type 'unknown'.
```

The second error exists because `strict` enables `useUnknownInCatchVariables`: a `throw "text"` or a thrown object is legal JavaScript, so `e.message` may not exist.

**Answer:**

```ts
function isCart(x: unknown): x is { items: unknown[] } {
  return typeof x === "object" && x !== null && "items" in x && Array.isArray(x.items);
}

export function cartSize(json: string): number {
  const data: unknown = JSON.parse(json);
  return isCart(data) ? data.items.length : 0;   // old format -> empty cart, no crash
}

try {
  cartSize(localStorage.getItem("cart") ?? "{}");
} catch (e) {
  console.log(e instanceof Error ? e.message : String(e));
}
```

I checked the runtime side with Vitest: `JSON.parse("{oops")` throws a `SyntaxError` (an `Error`), while `throw "just a string"` is not an `Error` instance, so the `instanceof` check is needed.

**Why the alternatives fail:**
- `JSON.parse(json) as { items: unknown[] }` compiles and still crashes on the old cart, because an assertion is a promise you make, not a check the compiler or runtime performs.
- `catch (e: any)` restores `e.message` but crashes inside the handler if something non-Error is thrown, turning a logged error into a second error.
- Wrapping everything in `try/catch` and swallowing the error hides the format change instead of handling it.

**Trade-offs:** `unknown` costs a few lines of narrowing at each boundary. That is the point: the checking effort lands at the one place where untrusted data enters, instead of nowhere.

**Common mistakes:**
- Treating `any` as "unknown but convenient". It also disables checking on everything derived from it.
- Writing a type guard that only checks `typeof x === "object"` and then reading properties (`null` is also `"object"`).
- Reading `e.message` without an `instanceof Error` check.

**Follow-up twist:** Is `isCart` enough if `items` should contain objects with `sku` and `qty`? No. It only proves `items` is an array; elements are still `unknown`. Either check each element or use a schema (Scenario 1.11).

</details>

---

### Scenario 1.3: Status Strings: Enum or Literal Union?

**Level:** Beginner
**Concepts:** literal unions, `as const`, enums, derived types
**Time to attempt:** 10-20 min

**Situation**
An order-tracking page receives `status` from the API as text: `"Pending"`, `"Shipped"` or `"Cancelled"`. You need a dropdown with all three, a badge component that accepts a status, and a label map. A colleague proposes `enum OrderStatus { Pending, Shipped, Cancelled }` because "that is what the backend has". Another suggests `type Status = string`. The project builds with Vite and does not want extra runtime code for types.

```ts
enum OrderStatus { Pending, Shipped }
const fromApi: OrderStatus = JSON.parse('"Shipped"');
if (fromApi === "Shipped") { /* ... */ }
```

**Your task**
1. What does TypeScript say about the comparison above, and what is the real runtime value of `OrderStatus.Shipped`?
2. Decide between the numeric enum, `type Status = string`, and a string-literal union. Justify using the dropdown, badge and label map requirements.
3. Show how to define the list once and derive both the union type and the dropdown options.

<details>
<summary>Hints (try first without opening)</summary>

- Numeric enums map names to numbers; the API sends text.
- `as const` on an array keeps the literal values instead of widening them to `string[]`.
- `typeof array[number]` gives the union of the element types.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `OrderStatus.Shipped` is the number `1` at runtime, never the string `"Shipped"`. The data from the API is text, so a numeric enum models a different value than the one on the wire. Observed:

```
error TS2367: This comparison appears to be unintentional because the types 'OrderStatus' and 'string' have no overlap.
```

(That is also the only reason the declaration `const fromApi: OrderStatus = JSON.parse(...)` compiled: `JSON.parse` returns `any`.)

**Answer:** one source of truth, a readonly tuple, and a derived union:

```ts
export const STATUSES = ["Pending", "Shipped", "Cancelled"] as const;
export type Status = typeof STATUSES[number];   // "Pending" | "Shipped" | "Cancelled"

export function isStatus(x: string): x is Status {
  return (STATUSES as readonly string[]).includes(x);
}

export const STATUS_LABEL: Record<Status, string> = {
  Pending: "Waiting to ship",
  Shipped: "On its way",
  Cancelled: "Cancelled",
};
```

Dropdown: `STATUSES.map((s) => <option key={s} value={s}>{STATUS_LABEL[s]}</option>)`.

Observed compiler behaviour: `const bad: Status = "shipped"` gives `TS2820 ... Did you mean '"Shipped"'?`, `badge("Shiped")` is rejected, and a `Record<Status, string>` that omits `Cancelled` fails with `TS2741: Property 'Cancelled' is missing`. So adding a fourth status to the array makes every incomplete label map fail to compile.

**Why the alternatives fail:**
- Numeric enum: wrong runtime values for text JSON, emits runtime code, and needs a conversion function anyway.
- `type Status = string`: any typo compiles (`"shiped"`), and a `Record<Status, string>` cannot check completeness.
- A string enum (`Pending = "Pending"`) works at runtime, but you still write each value twice, and it is a nominal type: a plain `"Shipped"` literal is not assignable to it. Many Vite templates also enable `erasableSyntaxOnly`, which forbids enums (from documentation of that option).

**Trade-offs:** a union of strings has no namespace object (`Status.Shipped`); you write `"Shipped"`. In return you get zero runtime code for the type and the values match the API exactly. The `isStatus` guard is still needed because the compiler cannot know that incoming text is valid.

**Common mistakes:**
- Declaring the array without `as const` (type becomes `string[]`, the union is `string`).
- Keeping the union and the dropdown list as two separate hand-written lists that drift apart.
- Casting API text with `as Status` instead of using the guard.

**Follow-up twist:** The API adds `"Returned"` in a later release and old clients receive it. What does a union-typed client do? At runtime it receives an unlisted string; types do not protect it. A `STATUS_LABEL[status]` lookup returns `undefined`, so render a fallback such as `STATUS_LABEL[s] ?? s` after checking with `isStatus`.

</details>

---

### Scenario 1.4: The Book That Was Never a Date

**Level:** Intermediate
**Concepts:** typing API responses, wire vs domain types, generic lies
**Time to attempt:** 20-40 min

**Situation**
An online bookstore ships a "Book details" page. Within an hour of release, the error tracker shows three new errors, about 1,900 events across all visits to that page: `book.publishedAt.getFullYear is not a function`, `Cannot read properties of null (reading 'trim')` and `book.price.toFixed is not a function`. The code compiles with zero errors and a code reviewer approved the types. The API returns:

```json
{ "id": 7, "title": "Tidal Maps", "subtitle": null, "publishedAt": "2025-03-01T00:00:00Z", "price": "12.50" }
```

```ts
interface Book { id: number; title: string; subtitle: string; publishedAt: Date; price: number }

async function fetchJson<T>(url: string): Promise<T> {
  const res = await fetch(url);
  return res.json();            // Promise<any>, accepted as T
}

const book = await fetchJson<Book>("/api/books/7");
console.log(book.publishedAt.getFullYear());
console.log(book.subtitle.trim());
console.log(book.price.toFixed(2));
```

**Your task**
1. Explain why TypeScript accepts all of this, and which of the three lines is wrong for which reason.
2. Decide how to type the response so the same mistake cannot compile. Justify keeping one type or splitting into two.
3. Write the fix, including the conversion.

<details>
<summary>Hints (try first without opening)</summary>

- JSON has no date type and no decimal type. What does `res.json()` actually return for those fields?
- `Promise<any>` is assignable to `Promise<T>` for every T. Where is the claim "this is a Book" checked?
- Think about what shape you would write if you could only describe what is in the HTTP body.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `res.json()` returns `Promise<any>`, and `any` is assignable to anything, so `fetchJson<T>` is a cast wearing a generic's clothes: the `T` is never verified. The `Book` interface describes what the component wants, not what arrives. Three lies:

| Field | Interface says | Wire contains | Runtime result (observed) |
|---|---|---|---|
| `publishedAt` | `Date` | ISO string | `book.publishedAt.getFullYear is not a function` |
| `subtitle` | `string` | `null` | `Cannot read properties of null (reading 'trim')` |
| `price` | `number` | decimal string | `book.price.toFixed is not a function` |

```
  HTTP body (JSON)         boundary             UI code
 +----------------+    +-------------+    +------------------+
 | BookDto        | -> |  toBook()   | -> | Book             |
 | strings, nulls |    | parse, fill |    | Date, number, "" |
 +----------------+    +-------------+    +------------------+
   what is true          one place          what components want
```

**Answer:** two types and one mapping function.

```ts
export interface BookDto {
  id: number;
  title: string;
  subtitle: string | null;
  publishedAt: string;   // "2025-03-01T00:00:00Z"
  price: string;         // "12.50"
}
export interface Book {
  id: number; title: string; subtitle: string; publishedAt: Date; price: number;
}
export function toBook(d: BookDto): Book {
  return {
    id: d.id,
    title: d.title,
    subtitle: d.subtitle ?? "",
    publishedAt: new Date(d.publishedAt),
    price: Number(d.price),
  };
}
```

I ran `toBook` on the sample payload: year `2025`, subtitle `""`, price `"12.50"` after `toFixed(2)`. Now `book.publishedAt.getFullYear()` on a `BookDto` is a compile error because `publishedAt` is a string, which is the whole point.

**Why the alternatives fail:**
- One `Book` interface with `subtitle: string | null` fixes one line only; `Date` and `number` remain lies.
- Making `fetchJson` return `Promise<unknown>` is right in spirit, but then every caller must narrow; the call site is the right place for `toBook` only after the data is trusted (Scenario 1.11 covers checking it).
- Writing `new Date(book.publishedAt)` at each use scatters conversions, and one forgotten place crashes again.

**Trade-offs:** two interfaces and a mapper are more code. In exchange the components never see wire quirks, and a backend format change touches one file. It does not yet protect against the server sending something different from `BookDto`.

**Common mistakes:**
- Treating `fetchJson<T>` as validation.
- Typing dates as `Date` in the response interface (JSON cannot carry `Date`).
- Handling `null` for one field and forgetting that the same endpoint may return it for others.

**Follow-up twist:** `new Date("not a date")` does not throw. What does `toBook` produce, and how would you notice? It produces an "Invalid Date" object whose `getTime()` is `NaN`, so formatting shows "Invalid Date". Check `Number.isNaN(date.getTime())` in the mapper and treat it as a data error.

</details>

---

### Scenario 1.5: Four Booleans and a Blank Screen

**Level:** Intermediate
**Concepts:** discriminated unions, impossible states, `AsyncState<T>`
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking page lists available appointment slots. Its state is held in three fields, and a bug report says "sometimes the spinner and an error message appear together, and once the page was blank". The component is used on 6 pages and each copy has slightly different `if` order.

```tsx
type Props = { data?: string[]; isLoading: boolean; error?: string };

function Slots({ data, isLoading, error }: Props) {
  if (isLoading) return <p>Loading</p>;
  if (error) return <p>{error}</p>;
  return <ul>{data.map((s) => <li key={s}>{s}</li>)}</ul>;
}
```

**Your task**
1. How many combinations of `isLoading` (2), `error` (2: present or not) and `data` (2: present or not) can this type express? How many are meaningful? What does TypeScript say about `data.map`?
2. Refactor to a state type where only meaningful combinations exist, and where the compiler forces each render path to handle each state.
3. Decide how to write the render function so adding a fifth state later breaks the build instead of rendering nothing.

<details>
<summary>Hints (try first without opening)</summary>

- Think of states as a small set of named situations: not started, in progress, failed, succeeded. Each carries different data.
- A discriminated union has one shared property with literal types, usually called `status` or `type`.
- A `switch` over the discriminant with a function return type will notice when a case is missing.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** 2 x 2 x 2 = 8 combinations are expressible; only about 4 make sense (idle, loading, error, success). Combinations like `isLoading: true` with `error` set are legal in the type, so each component decides in its own `if` order what that means. TypeScript flags `data.map` as `TS18048: 'data' is possibly 'undefined'`, and the usual "fix" is `data?.map(...)`, which hides the empty state instead of defining it (that is how a blank screen happens).

**Answer:**

```ts
export type AsyncState<T> =
  | { status: "idle" }
  | { status: "loading" }
  | { status: "error"; error: string }
  | { status: "success"; data: T };

export function render(s: AsyncState<string[]>): string {
  switch (s.status) {
    case "idle": return "";
    case "loading": return "Loading";
    case "error": return s.error;
    case "success": return s.data.map((x) => x.toUpperCase()).join(",");
  }
}
```

State machine, with the allowed transitions:

```
 idle --load--> loading --ok--> success
                  |  ^            |
                 err |            | reload
                  v  +------------+
                error --retry--> loading
```

Observed compiler results for misuse:

```
{ status: "loading", error: "boom" }  -> TS2353: 'error' does not exist in type '{ status: "loading"; }'
s.data (unnarrowed)                   -> TS2339: Property 'data' does not exist on type 'AsyncState<string[]>'
```

Because `render` has the declared return type `string` and no `default`, adding a fifth member to the union without a new `case` gives `TS2366: Function lacks ending return statement and return type does not include 'undefined'` (observed in the equivalent action example in Scenario 1.10).

**Why the alternatives fail:**
- `data?.map(...)` makes the type checker quiet and the page blank in the error and loading cases.
- A single `status: "idle" | "loading" | "error" | "success"` string with separate optional `data` and `error` fields still allows `status: "success"` without `data`.
- Computing `isLoading` from several flags with a `useEffect` creates flicker between renders and a second source of truth.

**Trade-offs:** setters now replace the whole state object (`setState({ status: "success", data })`), and code that wants "keep showing old data while reloading" needs an extra state shape (for example `success` with `stale: boolean`). That is a design decision made visible, not a cost.

**Common mistakes:**
- Destructuring the union (`const { status, data } = state`) before narrowing, which loses the link between `status` and `data`.
- Putting `data?: T` into every member "to be flexible".
- Using a non-literal discriminant (`status: string`).

**Follow-up twist:** How do you keep showing the previous slots while a refresh is loading? Add the data to the loading member, `{ status: "loading"; previous?: string[] }`, or add a `refreshing` member carrying `data`. Either way the type says what is available in that state.

</details>

---

### Scenario 1.6: What Does Omit Do to a Union?

**Level:** Intermediate
**Concepts:** utility types, `keyof` on unions, distributive conditional types
**Time to attempt:** 10-20 min

**Situation**
A bookstore admin form edits catalogue items. You are reviewing a pull request that builds form types with utility types. A teammate claims all the types below are exactly what the comment says. Read the code and predict, without running it.

```ts
interface Book { id: number; title: string; isbn: string | null; price?: number }

type A = Pick<Book, "id" | "title">;
type B = Omit<Book, "price" | "isbn">;
type C = Required<Book>;
type D = Partial<Pick<Book, "title">>;

type Format =
  | { kind: "print"; pages: number }
  | { kind: "audio"; minutes: number };

type F = Omit<Format, "kind">;      // "print or audio fields without kind"
type G = keyof Format;
```

**Your task**
1. Write down what A, B, C["price"], C["isbn"] and D are.
2. What is `keyof Format`, and what is `F`? Does `const f: F = { pages: 3, minutes: 4 }` compile?
3. Decide how to write a version of `Omit` that removes a key from each member of a union and show its result for `Format`.

<details>
<summary>Hints (try first without opening)</summary>

- `Required` removes `?` but does not remove `| null`.
- `keyof (X | Y)` is the keys that exist on both members.
- `Omit<T, K>` is `Pick<T, Exclude<keyof T, K>>`. What is `Exclude<"kind", "kind">`?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** compute each type step by step, then confirm with a type-level equality test. I checked every line below with a compile-time `Expect<Equal<...>>` helper, and all assertions passed.

**Answer:**
- `A` is `{ id: number; title: string }`.
- `B` is `{ id: number; title: string }` (removed `price` and `isbn`).
- `C["price"]` is `number` and `C["isbn"]` is `string | null` (`Required` only removes optionality).
- `D` is `{ title?: string }`.
- `keyof Format` is `"kind"`, because `kind` is the only key present on both members.
- `Omit<Format, "kind">` is `Pick<Format, Exclude<"kind", "kind">>` = `Pick<Format, never>` = `{}`. It silently loses `pages` and `minutes`.

I compiled these three, and none of them is an error:

```ts
const x: F = { pages: 3 };
const y: F = {};
const z: F = { pages: 3, minutes: 4 };
```

A distributive version applies `Omit` to each member:

```ts
type DistOmit<T, K extends PropertyKey> = T extends unknown ? Omit<T, K> : never;
type H = DistOmit<Format, "kind">;   // { pages: number } | { minutes: number }
```

```
 Omit<Format,"kind">                DistOmit<Format,"kind">
 keyof Format -> only common keys   per member:
   print|audio -> "kind"              print -> { pages }
   Pick<Format, never> -> {}          audio -> { minutes }
   anything assignable                union of the two
```

**Why the alternatives fail:**
- "F is the union of the two without kind" is wrong because `Omit` is not distributive; it works on the combined key set.
- Assuming `{}` as a target rejects extra properties is wrong: object-literal excess property checks do not apply to the empty type `{}`.
- `Partial<Format>` would make `kind` optional but allow `{ pages: 3, minutes: 4 }`; it does not model either member.

**Trade-offs:** `DistOmit` is a small helper to own and explain; the alternative is writing each variant's form type by hand, which is clearer for two members and error-prone for ten.

**Common mistakes:**
- Using `Omit` on a union of object types and trusting the result.
- Believing `Required<T>` strips `null` or `undefined` values.
- Using `Partial<T>` for a "draft" and then reading fields as if they were present.

**Follow-up twist:** What is `Awaited<ReturnType<typeof load>>` when `load` is `async () => ({ ok: true as const, rows: [1, 2] })`? `{ ok: true; rows: number[] }`. `ReturnType` gives `Promise<...>` and `Awaited` unwraps it (verified with the same equality test).

</details>

---

### Scenario 1.7: The Button That Accepted Everything

**Level:** Advanced
**Concepts:** type-safe props, `never` props, change events
**Time to attempt:** 20-40 min

**Situation**
In a ticketing app, a shared `Button` renders a link when given `href` and a button when given `onClick`. Over three months, 14 call sites have appeared; two were found in review passing both props, so the click handler never ran when `href` was present, and one passes neither, producing a dead button. Separately, the quantity field stores text in a number state and the cart total reads `"31"` after one click on `+1`.

```tsx
type ButtonProps = { label: string; href?: string; onClick?: () => void };

function Button({ label, href, onClick }: ButtonProps) {
  return href ? <a href={href}>{label}</a> : <button onClick={onClick}>{label}</button>;
}

export function Page() {
  const [qty, setQty] = useState(1);
  return (
    <>
      <Button label="Buy" href="/cart" onClick={() => {}} />
      <Button label="Nothing" />
      <input value={qty} onChange={(e) => setQty(e.target.value)} />
      <input onChange={(e: React.MouseEvent) => console.log(e)} />
    </>
  );
}
```

**Your task**
1. Which of the four JSX lines does the compiler reject today? What are the exact reasons?
2. Redesign `ButtonProps` so passing both props or neither is a compile error.
3. Decide how to type and read the numeric input value, and justify your choice for the empty-field case.

<details>
<summary>Hints (try first without opening)</summary>

- A union of two object types, each requiring a different prop, expresses "one or the other".
- To forbid a prop in one member, declare it as optional `never` there.
- The value of an input is a string. Look at the properties of `HTMLInputElement` that give a number.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** compile the original and read each message.

```
Page.tsx(13,50): error TS2345: Argument of type 'string' is not assignable to parameter of type 'SetStateAction<number>'.
Page.tsx(14,14): error TS2322: Type '(e: React.MouseEvent) => void' is not assignable to type 'ChangeEventHandler<HTMLInputElement, HTMLInputElement>'.
```

Only the last two lines are rejected. The first two `Button` usages compile, which is the actual bug: all-optional props allow every combination.

**Answer:**

```tsx
type ButtonProps =
  | { label: string; href: string; onClick?: never }
  | { label: string; onClick: () => void; href?: never };

export function Button(props: ButtonProps) {
  return props.href !== undefined
    ? <a href={props.href}>{props.label}</a>
    : <button onClick={props.onClick}>{props.label}</button>;
}

export function Page() {
  const [qty, setQty] = useState(1);
  return (
    <>
      <Button label="Buy" href="/cart" />
      <Button label="Save" onClick={() => {}} />
      <input
        type="number"
        value={qty}
        onChange={(e: React.ChangeEvent<HTMLInputElement>) => setQty(e.target.valueAsNumber)}
      />
    </>
  );
}
```

Observed errors for misuse:

```
<Button label="x" href="/a" onClick={() => {}} />
  -> TS2322: Type '{ label: string; href: string; onClick: () => void; }' is not assignable to type 'IntrinsicAttributes & ButtonProps'.
<Button label="x" />
  -> TS2322: Type '{ label: string; }' is not assignable to type 'IntrinsicAttributes & ButtonProps'.
```

I rendered the fixed `Page` with Testing Library and fired a change event with `"3"` on the number input; the field shows `3` and `valueAsNumber` is a number. Note `"3" + 1` is `"31"` in JavaScript, which is the cart total bug.

Decision for the empty field: `valueAsNumber` is `NaN` for an empty number input (from documentation of the HTML input element). Either store `number | null` and set `null` when `Number.isNaN(e.target.valueAsNumber)`, or keep the raw string in state and parse it on submit. For a field the user is typing into, the string-in-state version is friendlier because deleting the digit does not fight the cursor.

**Why the alternatives fail:**
- Runtime checks inside `Button` (`if (href && onClick) throw`) catch the bug only when that page renders, not at compile time.
- `React.FC` with a `variant` prop still allows `variant="link"` without `href` unless the prop type is itself a union.
- `Number(e.target.value)` at every call site works but gives `0` for an empty string, which silently turns "cleared" into "zero tickets".

**Trade-offs:** a union props type gives worse error messages (the compiler reports against the whole union), and wrapping the component with `forwardRef`-style helpers or `Omit` on the props needs the distributive form from Scenario 1.6.

**Common mistakes:**
- Declaring `onChange={(e: any) => ...}` to silence an error.
- Using `React.MouseEvent` for an input's change handler.
- Believing optional props "document" intent; they only make everything allowed.

**Follow-up twist:** How do you extend `Button` with the native `<button>` attributes (like `disabled`) for the `onClick` variant only? Intersect that member with `Omit<React.ComponentProps<"button">, "onClick" | "href">` and the link member with `Omit<React.ComponentProps<"a">, "href" | "onClick">`, keeping the union at the top. I compiled this: `disabled` is accepted with `onClick`, `target` is accepted with `href`, and `href` together with `disabled` is rejected (`TS2353`).

</details>

---

### Scenario 1.8: One Select to Rule Them All

**Level:** Advanced
**Concepts:** generic components, inference, constraints
**Time to attempt:** 20-40 min

**Situation**
A library-management app has dropdowns for authors, branches, genres and membership plans. There are 11 call sites; each currently maps data into `{ value: string; label: string }[]`, and the `onChange` handler receives a string that each caller looks up again in its own list. A new dev proposes three options: (A) keep the string version; (B) make one `Select` that takes `any[]`; (C) make `Select<T>` generic over the item type. The `Select` must work with items like `{ authorId: number; name: string }` and `{ slug: string }`.

**Your task**
1. Decide between A, B and C for 11 call sites with object-valued state. Justify with what the compiler can and cannot check.
2. Write the generic component with `getKey`, `getLabel`, `value`, `onChange`.
3. What compile errors do you want when a caller makes a typo in `getLabel`, or passes an `onChange` that accepts a different type? Predict where TypeScript reports them.

<details>
<summary>Hints (try first without opening)</summary>

- You want `T` to be inferred from `items` and flow into every other prop, so callers never write `<Select<Author> ...>`.
- Keys must be unique per item and stable; React needs `key`, and `<option value>` is always a string.
- If `T` appears in `value` and `onChange` too, inference can pick it from several places.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** compare what each option can verify. (A) has no link between a selected string and the item it came from: each of the 11 callers re-finds the object and can get `undefined`. (B) with `any[]` removes all checks: `getLabel={(x) => x.nme}` compiles. (C) ties everything to one `T`.

**Answer:** choose (C).

```tsx
interface SelectProps<T> {
  items: readonly T[];
  getKey: (item: T) => string | number;
  getLabel: (item: T) => string;
  value: T | null;
  onChange: (item: T) => void;
}

export function Select<T>({ items, getKey, getLabel, value, onChange }: SelectProps<T>) {
  return (
    <select
      value={value === null ? "" : String(getKey(value))}
      onChange={(e) => {
        const found = items.find((i) => String(getKey(i)) === e.target.value);
        if (found !== undefined) onChange(found);
      }}
    >
      {items.map((i) => (
        <option key={getKey(i)} value={String(getKey(i))}>{getLabel(i)}</option>
      ))}
    </select>
  );
}

// caller: T is inferred as Author, no angle brackets needed
<Select items={authors} getKey={(x) => x.authorId} getLabel={(x) => x.name} value={a} onChange={setA} />
```

I compiled this and rendered it with Testing Library: changing the `<select>` to `"2"` updates the displayed value. The two misuse cases give these observed errors:

```
getLabel={(x) => x.nme}
  -> TS2551: Property 'nme' does not exist on type 'Author'. Did you mean 'name'?
onChange={(g: { slug: string }) => ...} with items={authors}
  -> TS2322: Type 'Author[]' is not assignable to type 'readonly { slug: string; }[]'.
     (plus TS2339 on x.authorId and x.name)
```

```
          items: Author[] ------+
                                v
   T = Author  ---> getKey(item: Author), getLabel(item: Author),
                    value: Author | null, onChange(item: Author)
```

Note the second error is reported on `items`, because TypeScript inferred `T` from the `onChange` parameter first. The message points at the mismatch, not at the handler.

**Why the alternatives fail:**
- (A) leaves 11 lookups of "string back to object", each able to return `undefined`.
- (B) compiles every typo and passes `any` back to the caller, so the state is no longer checked at all.
- A union of known item types (`Author | Genre | ...`) forces every caller to narrow the selected item and grows with each new dropdown.

**Trade-offs:** the generic version has more props to learn and the inference-error messages can be noisy. If all 11 sites pass plain strings (a status list), option A is simpler and fine; the generic pays off when state is an object.

**Common mistakes:**
- Using the index as `key` or `value`, which breaks when the list is re-sorted.
- Writing a generic arrow component in `.tsx` as `<T>(...) =>` (the parser reads `<T>` as JSX); use `function` or `<T,>`.
- Letting `getKey` return a non-unique value (for example `name`).

**Follow-up twist:** Does `Select` need `forwardRef` to pass a ref to the `<select>`? In React 19, function components receive `ref` as a prop, so add `ref?: React.Ref<HTMLSelectElement>` to the props type and pass it down; `forwardRef` also loses the generic type parameter, which is a further reason to avoid it (both statements are from documentation, not tested here).

</details>

---

### Scenario 1.9: Crash on the Empty Shelf

**Level:** Advanced
**Concepts:** `noUncheckedIndexedAccess`, optional chaining, array access
**Time to attempt:** 10-20 min

**Situation**
A bookstore homepage has a "Continue where you left off" banner. On the first day after a marketing campaign, the front page crashed for new customers: roughly 4,200 of 9,000 daily visits (approximately 47%) were first-time visitors with an empty reading history, and each of those visits produced `TypeError: Cannot read properties of undefined (reading 'title')`. The tests all passed because the fixtures always contain at least one book. The code:

```ts
interface Book { id: number; title: string }
const history: Book[] = [];               // new visitor
const byId: Record<number, Book> = {};    // lookup by id

console.log(history[0].title);
console.log(byId[42].title);
```

**Your task**
1. Why does the compiler accept both lines under the default `strict` settings?
2. Decide which compiler option would have caught this, and what it changes about the types.
3. Show the corrected code for banner and lookup, and list the array patterns that the option does not complain about.

<details>
<summary>Hints (try first without opening)</summary>

- By default an index access on `Book[]` has type `Book`, as if every index existed.
- `strict` does not include every checking option. There is one specifically about index signatures.
- `for...of` and `.at()` take different routes than `[i]`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** with `strict: true` and nothing else, `history[0]` has type `Book` and `byId[42]` has type `Book`; the compiler does not know the array is empty. The runtime error I reproduced in Vitest was exactly `Cannot read properties of undefined (reading 'title')`.

Turning on `"noUncheckedIndexedAccess": true` in `tsconfig.json` adds `| undefined` to every index-signature and array-index read. Observed:

```
s19.ts(5,13): error TS2532: Object is possibly 'undefined'.   // history[0].title
s19.ts(6,13): error TS2532: Object is possibly 'undefined'.   // byId[42].title
```

```
 default:       history[0]  : Book
 with option:   history[0]  : Book | undefined   <- caller must decide
```

**Answer:**

```ts
const first = history[0];
console.log(first ? first.title : "Start your first book");   // or: first?.title ?? "..."
console.log(byId[42]?.title ?? "unknown book");
```

Under the option, I also compiled these and saw the results: `const [head] = history; head.title` errors (`'head' is possibly 'undefined'`), `const { 42: b42 } = byId; b42.title` errors, while `for (const o of history)` and `history.at(0)?.title` are fine, as are `.map`, `.filter` and `.find` callbacks, because their elements are typed `Book`.

**Why the alternatives fail:**
- Adding a fixture with an empty history is a good test, but it only covers the cases someone thought of; the compiler option covers every index read.
- `history[0]!.title` satisfies the compiler and keeps the crash.
- `history.length > 0 && history[0].title` is correct at runtime but the option still flags it, because the compiler does not connect `length` to an index. Assign to a variable first.

**Trade-offs:** the option adds friction wherever the code indexes by a known-safe number, such as `parts[0]` after `split`; there you need a guard or a default. The Vite templates I know of do not enable it, so check your own `tsconfig` (from documentation of the templates; I did not inspect one here).

**Common mistakes:**
- Enabling the option and then sprinkling `!` everywhere to make it compile.
- Believing `Record<string, T>` means "every key exists". Use `Partial<Record<K, T>>` or `Map` when keys can be missing.
- Testing only the "happy" fixture.

**Follow-up twist:** If the keys are a closed set (`Record<Status, string>`), does the option make `labels[status]` possibly undefined? No: it only affects index signatures and arrays, not records over a finite literal union, where every key is declared.

</details>

---

### Scenario 1.10: The Cart Action Nobody Handled

**Level:** Expert
**Concepts:** discriminated action unions, exhaustive checking, `never`
**Time to attempt:** 20-40 min

**Situation**
A cart in a bookstore uses `useReducer`. The reducer has 3 actions (`add`, `remove`, `setQty`) and lives in a file touched by 5 developers. Last sprint someone added a "Clear cart" button that dispatches `{ type: "clear" }`. The build was green, QA found that the button did nothing, and it took half a day to find that the reducer's `default` branch was `return state`. You are asked to make this class of bug impossible.

```ts
type CartAction =
  | { type: "add"; sku: string }
  | { type: "remove"; sku: string }
  | { type: "setQty"; sku: string; qty: number };

function cartReducer(state: CartState, action: CartAction): CartState {
  switch (action.type) {
    case "add": /* ... */
    case "remove": /* ... */
    case "setQty": /* ... */
    default:
      return state;
  }
}
```

**Your task**
1. Explain why adding `{ type: "clear" }` to the union does not break `default: return state`.
2. Decide on a replacement for `default` and show the exact compile error you want when the 4th action is added but not handled.
3. What should happen at runtime if untyped code (a plugin, JavaScript, a bad cast) dispatches an unknown action, and why?

<details>
<summary>Hints (try first without opening)</summary>

- In the `default` branch, the compiler knows what is left in the union. When all cases are handled, that remainder is `never`.
- A function that takes a `never` parameter can only be called from code that is unreachable according to types.
- Silent fallbacks are the opposite of a safety net.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `default: return state` accepts any remaining action, including ones you forgot, so the type system has nothing to complain about. The remedy is to make the leftover type an error: pass the action to a function that only accepts `never`.

**Answer:**

```ts
function assertNever(x: never): never {
  throw new Error("Unhandled action: " + JSON.stringify(x));
}

export function cartReducer(state: CartState, action: CartAction): CartState {
  switch (action.type) {
    case "add": { /* ... */ }
    case "remove": return { items: state.items.filter((i) => i.sku !== action.sku) };
    case "setQty": /* ... */
    default:
      return assertNever(action);
  }
}
```

After adding `| { type: "clear" }` to the union, the build fails at the `default` line (observed):

```
cart.ts(27,26): error TS2345: Argument of type '{ type: "clear"; }' is not assignable to parameter of type 'never'.
```

Dispatching a malformed action is also checked at the call site (observed):

```
cartReducer(state, { type: "setQty", sku: "a" })  -> TS2345 ... not assignable to parameter of type 'CartAction'
cartReducer(state, { type: "ad", sku: "a" })      -> TS2322: Type '"ad"' is not assignable to type '"add" | "remove" | "setQty"'
```

```
 CartAction = add | remove | setQty | clear
 switch handles:   add   remove   setQty
 default sees:                           clear   -> not assignable to never -> build fails
```

At runtime, `assertNever` throws. I tested `cartReducer(state, { type: "clear" } as any)` and got `Unhandled action: {"type":"clear"}`. Throwing is right because an unknown action means the code is out of sync with the type; swallowing it hides the bug (which is how this incident happened). In React, the error reaches the nearest error boundary instead of showing a wrong cart (from documentation; I did not test error boundaries here).

**Why the alternatives fail:**
- `default: return state` hides unknown actions, as in the incident.
- No `default` and a declared return type also works: I observed `TS2366: Function lacks ending return statement and return type does not include 'undefined'` when a case was missing. It is a valid alternative, but it relies on the return type being declared, and some lint rules want a `default`.
- A lint rule alone (`switch-exhaustiveness-check`) is good, but only if CI enforces it; the type error comes with every build.

**Trade-offs:** an exhaustive reducer means every new action forces edits in every reducer that handles the union, which is the intent. A thrown error in production is harsher than ignoring; if you prefer, log and return `state` in the runtime branch after the type check.

**Common mistakes:**
- Typing the action as `{ type: string; ... }`, which removes the exhaustiveness benefit.
- Mutating `state` inside a case; the reducer must return a new object.
- Writing `case "add": case "remove":` shared bodies that then need a cast.

**Follow-up twist:** How do you check exhaustiveness for an `if / else if` chain instead of a `switch`? End the chain with `else { return assertNever(action); }`; the narrowing is the same.

</details>

---

### Scenario 1.11: Trust the Server or Parse It?

**Level:** Expert
**Concepts:** runtime validation, type guards vs schemas, `z.infer`
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking frontend talks to an API owned by another team. In the last quarter the API changed a field type twice without notice (a numeric id became a string; a nullable field started being omitted instead of sent as null). Each time the UI broke in production for about 2 hours until a hotfix. The frontend has 18 endpoints used; 4 are critical. You can add runtime checks. The options: (1) keep `as Type` casts, (2) hand-written type guards, (3) a schema library (zod 4) that validates and derives the type.

```ts
export interface BookDto { id: number; title: string; subtitle: string | null; price: string }

// isRecord(x): helper meaning typeof x === "object" && x !== null
export function isBookDto(x: unknown): x is BookDto {
  return isRecord(x) && typeof x.id === "number" && typeof x.title === "string";   // forgot subtitle, price
}
```

**Your task**
1. What is wrong with the guard above, and why can the compiler not notice it?
2. Decide between (1), (2) and (3) for the 4 critical endpoints and for the other 14. Justify with cost and failure behaviour.
3. Show the schema-based fetch helper, and what error message a bad payload produces.

<details>
<summary>Hints (try first without opening)</summary>

- A type predicate `x is T` is trusted without being checked against `T`.
- When the schema is the source of the type, the type and the check cannot drift apart.
- Ask what the user sees when validation fails, and what your error tracker sees.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the guard checks two fields and claims all four. If someone later adds a field to `BookDto` (I added `isbn: string` and the guard still compiled, zero errors), the guard keeps returning `true` for payloads missing it. A type predicate is an assertion by the author; there is no link between the interface and the checks, so there are two sources of truth.

**Answer:** a schema defines both.

```ts
import { z } from "zod";

export const BookSchema = z.object({
  id: z.number(),
  title: z.string(),
  subtitle: z.string().nullable(),
  price: z.string(),
});
export type Book = z.infer<typeof BookSchema>;

export async function getBook(id: number, fetcher: typeof fetch = fetch): Promise<Book> {
  const res = await fetcher(`/api/books/${id}`);
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  const json: unknown = await res.json();
  const parsed = BookSchema.safeParse(json);
  if (!parsed.success) {
    throw new Error(
      "Bad book payload: " + parsed.error.issues.map((i) => i.path.join(".") + " " + i.message).join("; "),
    );
  }
  return parsed.data;
}
```

Tested with a payload `{ id: "7", title: "T", price: 12.5 }` (zod 4.6.7), the observed message:

```
Bad book payload: id Invalid input: expected number, received string; subtitle Invalid input: expected string, received undefined; price Invalid input: expected string, received number
```

and a valid payload with an extra key `extra: 1` returned only the four known fields (unknown keys are stripped by default).

```
 fetch -> unknown --safeParse--> ok:   typed Book  -> components
                          \----> fail: Error with field paths -> error boundary + tracker
```

Decision: use the schema (3) for the 4 critical endpoints now, and the same helper for the other 14 as they are touched, because the helper is the same size for each. Failure moves from "random TypeError in a component, 2 hours of diagnosis" to "one error naming the exact field at the boundary".

**Why the alternatives fail:**
- (1) `as Book` verifies nothing; both past incidents would repeat.
- (2) hand-written guards work for tiny shapes but drift from the interface and grow long with nested objects; every endpoint needs its own tested guard.
- Validating in every component duplicates checks and still leaves the first use unprotected.

**Trade-offs:** a library adds a dependency (bundle size is real; measure it in your build rather than assume), runtime cost on every response (small for payloads of this size, but measure large lists), and strictness can turn a harmless extra change into a user-visible error. Mitigate by making only the fields you use required and surfacing a friendly "try again later" page.

**Common mistakes:**
- Using `.parse` inside `useEffect` without catching the thrown error.
- Defining both an `interface` and a schema by hand.
- Validating on the server's own types (they are not your input to trust).

**Follow-up twist:** The API sends the price as `"12.50"` and you want a `number` in the app. Do you change the schema or add a mapper? Prefer a transform in the schema or a mapper after parsing, keeping the wire type separate from the domain type as in Scenario 1.4; mixing them in the component brings back the bug.

</details>

---

### Scenario 1.12: Reading Mapped and Template Types

**Level:** Expert
**Concepts:** mapped types, key remapping, template literal types, `infer`
**Time to attempt:** 20-40 min

**Situation**
A UI toolkit for a ticketing app lets a widget declare its events once and derives handler props from them. A teammate wrote the types below; a code reviewer asks you to explain, without running the compiler, what the derived type contains and which of four handler objects compile.

```ts
type Events = {
  click: { x: number; y: number };
  change: { value: string };
  submit: undefined;
};

type Handlers = {
  [K in keyof Events as `on${Capitalize<K>}`]?: (payload: Events[K]) => void;
};

type Unwrap<T> = T extends Array<infer U> ? U : T;

const h1: Handlers = { onChange: (p) => p.value.length };
const h2: Handlers = { onchange: () => {} };
const h3: Handlers = { onClick: (p) => p.value };
const h4: Handlers = { onSubmit: () => {} };
```

**Your task**
1. What is `keyof Handlers`? What is the type of `p` in `h1`?
2. Which of `h1` to `h4` compile and why? Predict the type of `Unwrap<(string | number)[] | boolean>`.
3. Decide whether this derived-props approach is worth it for a widget with 3 events, versus writing the three props by hand. Justify.

<details>
<summary>Hints (try first without opening)</summary>

- `as` in a mapped type renames each key; `Capitalize` upper-cases the first letter of a string literal.
- Conditional types distribute over a union when the checked type is a bare type parameter.
- A handler assigned in an object literal gets its parameter type from the declared target type (contextual typing).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** expand the mapped type for each key, then check each object against the result. I confirmed the type-level answers with a compile-time equality helper, and the invalid objects with the compiler.

**Answer:**
- `Handlers` is `{ onClick?: (payload: { x: number; y: number }) => void; onChange?: (payload: { value: string }) => void; onSubmit?: (payload: undefined) => void }`, so `keyof Handlers` is `"onClick" | "onChange" | "onSubmit"`.
- In `h1`, `p` is contextually typed as `{ value: string }`, so `p.value.length` is fine. Compiles.
- `h2` fails (observed): `TS2561: Object literal may only specify known properties, but 'onchange' does not exist in type 'Handlers'. Did you mean to write 'onChange'?`
- `h3` fails (observed): `TS2339: Property 'value' does not exist on type '{ x: number; y: number; }'`.
- `h4` compiles: a function with fewer parameters than the target is assignable (it simply ignores the `undefined` payload).
- `Unwrap<(string | number)[] | boolean>` is `string | number | boolean`: the conditional type distributes over the two union members; the array member gives its element type and `boolean` falls through unchanged.

```
 Events keys:   click      change      submit
                  |          |           |
   `on${Capitalize<K>}`   (key remap)
                  v          v           v
 Handlers keys: onClick   onChange    onSubmit
 value types:   (payload: Events[K]) => void   (one per key)
```

**Why the alternatives fail:**
- Assuming `h2` compiles because "the name is close" is wrong: keys are exact, and the case-sensitive remap is why the typo is caught.
- Expecting `Unwrap<...>` to return `string | number` (only the array part) forgets that the non-array member still contributes.
- Thinking `h4` fails because `payload` is `undefined`: parameters are checked contravariantly, and omitting a parameter is allowed.

**Trade-offs:** for 3 events, writing three props by hand is clearer and easier to search. The derived approach pays off when the same event list drives several things (props, a dispatch function, documentation) or has 15+ entries. The price is error messages that mention mapped types, and harder search (`onClick` does not appear in the source text).

**Common mistakes:**
- Expecting `Capitalize` to work on a plain `string` (it needs literal types).
- Forgetting `?` in the mapped type and making every handler required.
- Writing a conditional type with a non-bare parameter (`[T] extends [X]`) and losing distribution without noticing.

**Follow-up twist:** How would you make `onSubmit` receive no argument at all, instead of `undefined`? Map payload `undefined` to `() => void` with a conditional: `Events[K] extends undefined ? () => void : (payload: Events[K]) => void`. Handlers that take zero parameters then match the type exactly (compiled: `{ onSubmit: () => {}, onClick: (p) => p.x }` is accepted).

</details>

---

**Topic 1 summary: patterns to remember**
- Falsy is not the same as missing: use `??` and `== null` for numbers, strings and booleans, and use `||` only when you really want every falsy value replaced.
- Receive outside data as `unknown` and narrow it; `any` and `as` are promises that nobody checks. `catch (e)` is `unknown` for a reason.
- Derive types from a single list or schema (`as const` array, `z.infer`) so values, types and UI options cannot drift.
- Type what is on the wire separately from what the UI wants, and convert once at the boundary; a generic `fetchJson<T>` that returns `res.json()` checks nothing.
- Model states as discriminated unions with a literal `status` field; make impossible combinations impossible to write instead of handling them with `?.`.
- Use `never` for exhaustiveness (`assertNever`, no `default` that quietly returns) so adding a case breaks the build in every place that must handle it.
- Make props express rules: unions with `?: never` for "one or the other", generics inferred from `items`, and correctly typed events (`React.ChangeEvent<HTMLInputElement>`, `valueAsNumber`).
- Turn on `noUncheckedIndexedAccess`; check utility types on unions (`Omit` is not distributive) and confirm tricky types with a compile-time equality test instead of guessing.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Narrow `null`, `undefined`, unions and `unknown` safely, and explain `any` vs `unknown` | [ ] | [ ] |
| Type an API response honestly (wire type, mapper, runtime validation) | [ ] | [ ] |
| Model UI state and actions as discriminated unions with exhaustive checks | [ ] | [ ] |
| Write type-safe props, events and generic components, and predict utility and mapped types | [ ] | [ ] |


---

## Topic 2: React rendering and hooks

> **What this topic trains:** reading React code the way React runs it: when a component renders, what each render "sees", when effects run and clean up, and how to pick between state, refs, derived values and custom hooks. Every scenario is a bug to fix, a prediction to make, or a design choice to justify.

*Verified with React 19.3.1, TypeScript 7.0.2 (`tsc --noEmit`, strict) and Vitest 5.1.2 + React Testing Library 16.3.3 (jsdom). Every output shown below was observed in that setup. Statements about real browsers or real networks are marked "from documentation".*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Predict the final state and the number of renders after several `setState` calls in one event handler.
- [ ] Choose between `setX(value)` and `setX(prev => ...)` and explain why.
- [ ] Spot state mutation and rewrite it as an immutable update.
- [ ] Pick correct `key` values and explain what happens to component state when keys or tree positions change.
- [ ] Decide when a value should be derived during render instead of stored in state plus an effect.
- [ ] Write an effect with a complete dependency list and a cleanup that handles races and StrictMode double-invocation.
- [ ] Diagnose a stale closure and fix it with an updater, a ref, or `useEffectEvent`.
- [ ] Decide between state and a ref for a given value.
- [ ] Extract a custom hook with a small, typed, testable API.
- [ ] Debug unstable dependencies (objects, arrays, functions) that cause effect loops.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 2.1 | Three clicks, one increment | Beginner | batching, updater functions, render snapshot |
| 2.2 | The cart that never updates | Beginner | immutable updates, reference equality |
| 2.3 | Notes jump to the wrong book | Beginner | keys, index keys, state identity |
| 2.4 | The filter that renders twice | Intermediate | derived state, effect misuse, extra renders |
| 2.5 | Old book title wins the race | Intermediate | effect cleanup, AbortController, race conditions |
| 2.6 | Subscribed twice in development | Intermediate | StrictMode, effect symmetry, cleanup |
| 2.7 | The ticker that stops at 1 | Advanced | stale closures, updater functions, latest-value ref |
| 2.8 | Stop button that does nothing | Advanced | refs vs variables vs state, persistence across renders |
| 2.9 | Design a debounce hook | Advanced | custom hooks, generics, timers, hook API design |
| 2.10 | The request storm | Expert | dependency identity, useMemo, effect loops |
| 2.11 | Who keeps the draft? | Expert | tree position, key reset, state preservation |
| 2.12 | Reconnect on every theme change | Expert | useEffectEvent, effect dependencies, reactive vs non-reactive logic |

---

### Scenario 2.1: Three clicks, one increment

**Level:** Beginner
**Concepts:** batching, updater functions, render snapshot
**Time to attempt:** 5-10 min

**Situation**
A bookstore page has a "Add 3 copies" button that should raise the quantity by 3. A teammate wrote two handlers, `bad` and `good`, and wired them to two buttons. The quantity starts at 0. You click `bad` once, then `good` once.

```tsx
function Quantity() {
  const [count, setCount] = useState(0);
  console.log('render', count);

  function bad() {
    setCount(count + 1);
    setCount(count + 1);
    setCount(count + 1);
  }
  function good() {
    setCount(c => c + 1);
    setCount(c => c + 1);
    setCount(c => c + 1);
  }
  return (
    <div>
      <span>{count}</span>
      <button onClick={bad}>bad</button>
      <button onClick={good}>good</button>
    </div>
  );
}
```

**Your task**
1. Predict the displayed count after clicking `bad`, and then after clicking `good` (in that order).
2. How many renders does each click cause, and why?
3. DECIDE: when do you pass a value and when an updater function? Justify with this example.

<details>
<summary>Hints (try first without opening)</summary>

- Inside one render, `count` is a constant. It does not change when you call `setCount`.
- React collects all `setCount` calls made in one event handler and renders once afterwards.
- An updater function receives the latest queued value, not the value from the render that created the handler.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Every render creates fresh `bad` and `good` functions that close over that render's `count`. In the first render `count` is 0, so `bad` queues "set to 1" three times. Queuing the same value three times still results in 1. `good` queues three functions `c => c + 1`, and React applies them in order to the latest state.

**Answer:** Observed output (Vitest + RTL):

```
after bad  -> 1, renders: 1
after good -> 4, renders: 1
```

So the display is 1 after `bad`, and 4 after `good` (1 + 3). Each click causes exactly one render because all updates in one event handler are batched (React 18 and later batch everywhere, also in timeouts and promises).

```
click handler (count = 1 in this render's closure)
  setCount(...)  -> queued
  setCount(...)  -> queued
  setCount(...)  -> queued
handler returns
        |
        v
React processes the queue once -> ONE render with the final state
```

**Why the alternatives fail:**
- "bad gives 3": assumes `count` updates immediately after `setCount`. It does not; the variable is a snapshot of that render.
- "Three renders per click": assumes each `setCount` renders synchronously. Batching merges them into one render.

**Trade-offs:** Updaters are slightly more verbose and must be pure (React may call them twice in StrictMode to check). Passing a plain value is fine when the new value does not depend on the old one (`setName(e.target.value)`).

**Common mistakes:**
- Reading `count` right after `setCount` and expecting the new value (it is still the old snapshot).
- Putting side effects (logging, API calls) inside an updater function.

**Follow-up twist:** What does `setCount(count + 1); setCount(c => c + 10);` produce from 0? The first queues "set to 1", then the updater runs on that: 1 + 10 = 11. Plain values and updaters mix in queue order.

</details>

---

### Scenario 2.2: The cart that never updates

**Level:** Beginner
**Concepts:** immutable updates, reference equality
**Time to attempt:** 5-10 min

**Situation**
In an online bookstore cart, clicking "add" calls the handler below. Developers see the array grow in the debugger but the cart badge stays at 0. The cart component re-renders fine for other reasons (for example, typing in another input), and after such a re-render the badge suddenly shows the right number.

```tsx
function Cart() {
  const [items, setItems] = useState<string[]>([]);

  function add() {
    items.push('book');
    setItems(items);
  }
  return (
    <div>
      <button onClick={add}>add</button>
      <span>{items.length}</span>
    </div>
  );
}
```

**Your task**
1. Explain precisely why the click does not update the badge.
2. Rewrite `add` correctly, and also write the immutable forms for removing an item by index and replacing an item.
3. DECIDE: would you reach for a library such as Immer for this component? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- React compares the new state with the old using `Object.is`.
- `push` changes the array in place. Is the reference different afterwards?
- `filter`, `map` and spread return new arrays.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `items.push` mutates the existing array and `setItems(items)` passes the same reference. `Object.is(old, new)` is true, so React bails out and does not re-render. The data changed but nothing told React to look again; a later, unrelated render reads the mutated array, which explains the "suddenly correct" symptom.

**Answer:** Observed: buggy version shows `0` after one click, fixed version shows `1`.

```tsx
function add() {
  setItems(prev => [...prev, 'book']);
}
function removeAt(index: number) {
  setItems(prev => prev.filter((_, i) => i !== index));
}
function replaceAt(index: number, title: string) {
  setItems(prev => prev.map((x, i) => (i === index ? title : x)));
}
```

For nested objects, copy every level you change: `setOrder(o => ({ ...o, lines: o.lines.map(...) }))`.

**Why the alternatives fail:**
- `setItems([...items])` after `items.push(...)` "works" but still mutates state and breaks if the same array is held elsewhere (memoized children, history lists).
- Forcing a re-render with a dummy counter hides the mutation and breaks memoization and effect dependencies.

**Trade-offs:** Immutable updates allocate new arrays (cheap for hundreds of items). Immer makes deep updates readable but adds a dependency; for a flat list it is not worth it. For deeply nested state it earns its place.

**Common mistakes:**
- `sort()` and `reverse()` on state arrays (they mutate; copy first with `[...items].sort()` or `toSorted()`).
- Mutating a nested object and spreading only the top level.

**Follow-up twist:** Why does mutating a local variable inside an event handler not cause this problem? Because it is not state: nothing outside the handler reads it. The rule is about values React stores between renders.

</details>

---

### Scenario 2.3: Notes jump to the wrong book

**Level:** Beginner
**Concepts:** keys, index keys, state identity
**Time to attempt:** 5-10 min

**Situation**
A library admin screen lists three books, each row with an uncontrolled note input (`defaultValue`) and a delete button. A librarian types "note-for-Dune" in the Dune row and deletes Dune. The row for Emma now shows "note-for-Dune". Support has a ticket titled "notes attach to the wrong book after delete".

```tsx
function Rows() {
  const [rows, setRows] = useState([
    { id: 'a', title: 'Dune' },
    { id: 'b', title: 'Emma' },
    { id: 'c', title: 'Ulysses' },
  ]);
  return (
    <div>
      {rows.map((r, i) => (
        <div key={i}>
          <input aria-label={r.title} defaultValue="" />
          <button onClick={() => setRows(rows.filter(x => x.id !== r.id))}>
            del {r.title}
          </button>
        </div>
      ))}
    </div>
  );
}
```

**Your task**
1. Explain why the note moves to the Emma row.
2. Fix the code.
3. DECIDE: which values are acceptable as keys, and when (if ever) is the array index acceptable?

<details>
<summary>Hints (try first without opening)</summary>

- React matches old and new children by key. What are the keys before and after the delete?
- Which component instance owns the input's DOM value?
- Is the array index stable across deletions?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** With `key={i}` the rows have keys 0, 1, 2. After deleting Dune the list is Emma, Ulysses with keys 0, 1. React sees "key 0 still exists, key 2 is gone", so it keeps the first row's DOM (with the typed text) and just gives it Emma's props. The Ulysses row at key 1 keeps its old DOM and the last row is removed.

**Answer:** Use the stable id: `<div key={r.id}>`. Observed output after typing in Dune and deleting it:

```
key={i}    -> Emma = "note-for-Dune", Ulysses = ""
key={r.id} -> Emma = "",              Ulysses = ""
```

```
Before delete        After delete (index keys)
key 0  Dune [note]   key 0  Emma  [note]   <- same instance, new props
key 1  Emma          key 1  Ulysses
key 2  Ulysses       (key 2 removed)
```

**Why the alternatives fail:**
- `key={r.title}`: titles can repeat, and two siblings with the same key cause duplicates and lost updates.
- `key={Math.random()}`: a new key every render remounts every row each time, losing focus and state and wasting work.

**Trade-offs:** Keys must come from data that is unique among siblings and stable for the item's lifetime (database id, or an id generated once when the item is created, for example with `crypto.randomUUID()` at creation, not at render). Index keys are acceptable only for static lists that are never reordered, filtered, inserted into or deleted from, and whose items hold no state.

**Common mistakes:**
- Generating ids during render (`key={crypto.randomUUID()}`).
- Putting the key on the inner element instead of the element returned by `map`.

**Follow-up twist:** Is the bug visible if the inputs are controlled and the text lives in the `rows` array? No: the text moves with the data, so the DOM reuse is harmless. Keys still matter for any state held inside the row (local `useState`, focus, animations).

</details>

---

### Scenario 2.4: The filter that renders twice

**Level:** Intermediate
**Concepts:** derived state, effect misuse, extra renders
**Time to attempt:** 10-20 min

**Situation**
An invoicing page receives `items` (invoice numbers) from its parent and a search query `q`. A developer keeps the filtered list in state and updates it with an effect. In code review you notice the list is one render behind and the component renders twice for each query change. With 5,000 rows the screen flickers on slow devices.

```tsx
function InvoiceList({ items, q }: { items: string[]; q: string }) {
  const [visible, setVisible] = useState(items);

  useEffect(() => {
    setVisible(items.filter(i => i.includes(q)));
  }, [items, q]);

  return <ul>{visible.map(i => <li key={i}>{i}</li>)}</ul>;
}
```

**Your task**
1. Describe the sequence of renders when `q` changes from `""` to `"du"`.
2. Rewrite the component without the effect.
3. DECIDE: if filtering 5,000 rows is expensive, what do you add, and when would you not?

<details>
<summary>Hints (try first without opening)</summary>

- Anything computable from props and state during render should not be state.
- An effect runs after the render has been committed to the screen.
- `useMemo` is an optimization, not a requirement for correctness.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Render 1 happens with the new `q` but the old `visible` (stale list on screen). The effect then runs, calls `setVisible`, and render 2 shows the right list. The stored `visible` is redundant state: it can drift from `items` and `q` and needs an effect to sync it.

**Answer:** Derive it during render. Observed: the effect version renders 2 times for one prop change, the derived version renders 1 time, and both end with the same 2 list items.

```tsx
function InvoiceList({ items, q }: { items: string[]; q: string }) {
  const visible = items.filter(i => i.includes(q));
  return <ul>{visible.map(i => <li key={i}>{i}</li>)}</ul>;
}
```

If profiling shows filtering is slow, memoize the derived value:

```tsx
const visible = useMemo(() => items.filter(i => i.includes(q)), [items, q]);
```

```
effect version:  render(q="du", old list) -> commit -> effect -> setVisible -> render(new list)
derived version: render(q="du", new list) -> commit
```

**Why the alternatives fail:**
- Keeping state and adding more effect dependencies: still an extra render and a frame of stale UI.
- Wrapping everything in `useMemo` immediately: for 3 rows the memo bookkeeping costs more than the filter, and it adds a dependency array you can get wrong.

**Trade-offs:** Derivation recomputes on every render of this component (cheap here). `useMemo` skips recomputation when `items` and `q` are the same references, but only helps if the parent passes a stable `items` reference. For truly heavy work, also consider filtering on the server or `useDeferredValue` (from documentation) so typing stays responsive.

**Common mistakes:**
- Copying a prop into state (`useState(props.items)`), which then ignores later prop changes.
- Using effects to "sync" two pieces of state that could be one value plus a derivation.

**Follow-up twist:** When is an effect the right tool here? When the result must leave React, for example sending an analytics event "search used" after the query settles. Computing data for rendering is not a side effect.

</details>

---

### Scenario 2.5: Old book title wins the race

**Level:** Intermediate
**Concepts:** effect cleanup, AbortController, race conditions
**Time to attempt:** 10-20 min

**Situation**
You are on call for a bookstore detail page. Users who click quickly through book 1, then book 2 sometimes see book 1's title under book 2's URL. Logs show the request for book 1 took 900 ms and the one for book 2 took 120 ms, so the responses arrive out of order. The component is:

```tsx
function Book({ id }: { id: string }) {
  const [title, setTitle] = useState('...');

  useEffect(() => {
    fetchBook(id).then(setTitle);
  }, [id]);

  return <p>{title}</p>;
}
```

**Your task**
1. Draw or describe the timeline that produces the wrong title.
2. Fix the effect so a stale response can never overwrite a newer one.
3. DECIDE: ignore-flag, AbortController, or a data-fetching library? Justify for this component.

<details>
<summary>Hints (try first without opening)</summary>

- The effect for `id = 1` is still waiting when `id` becomes 2. Who tells it to stop caring?
- The function returned from an effect runs before the next effect and on unmount.
- Cancelling the request and ignoring its result are two different things.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Nothing links a response to the `id` it was requested for. Request 1 (slow) resolves last and calls `setTitle` with book 1's data.

```
t=0     id=1  -> request A starts (900 ms)
t=100   id=2  -> request B starts (120 ms)
t=220   B resolves -> title = "book 2"   (correct)
t=900   A resolves -> title = "book 1"   (WRONG, last write wins)
```

**Answer:** Abort in the cleanup. Observed in a test where response 2 arrives first and response 1 second: the buggy version shows "Title of book 1" for id=2, the fixed version shows "Title of book 2".

```tsx
useEffect(() => {
  const ctrl = new AbortController();
  fetchBook(id, ctrl.signal)
    .then(setTitle)
    .catch(e => {
      if (e.name !== 'AbortError') console.error(e); // or set an error state
    });
  return () => ctrl.abort();
}, [id]);
```

A lighter alternative when the request cannot be cancelled: `let ignore = false; ... .then(t => { if (!ignore) setTitle(t); }); return () => { ignore = true; };`.

**Why the alternatives fail:**
- A `loading` flag: it hides the spinner but does not prevent a stale write.
- Checking `id` inside `.then` with the closure value: the closure holds the old `id`, so the comparison is always true.
- Debouncing navigation: reduces collisions but does not remove the race.

**Trade-offs:** AbortController also frees the connection and bandwidth (from documentation: the browser cancels the in-flight request), but you must treat the abort rejection as normal. The ignore flag is simpler and works with any promise, but the request still completes. A data library (TanStack Query, SWR) handles races, caching and retries for you; adopt one when you have more than a handful of fetches, not for one component.

**Common mistakes:**
- Treating `AbortError` as a real failure and showing an error banner.
- Forgetting that fetch also needs error and loading state per `id` (reset `title` when `id` changes, or the old title shows while loading).

**Follow-up twist:** Does React 18/19 StrictMode make this bug visible in development? Yes: it mounts, cleans up and mounts again, so an effect without cleanup sends two requests (here the same `id`, so the stale write is harmless, but the pattern is exposed). A correct cleanup makes the first request abort.

</details>

---

### Scenario 2.6: Subscribed twice in development

**Level:** Intermediate
**Concepts:** StrictMode, effect symmetry, cleanup
**Time to attempt:** 10-20 min

**Situation**
Your ticketing app wraps `<App />` in `<StrictMode>`. A teammate reports that the live-seat-feed component "subscribes twice in dev" and asks you to remove StrictMode. The component, in two variants:

```tsx
function FeedA() {
  useEffect(() => {
    log.push('subscribe');
    return () => { log.push('unsubscribe'); };
  }, []);
  return null;
}

function FeedB() {
  useEffect(() => {
    log.push('subscribe');          // no cleanup
  }, []);
  return null;
}
```

**Your task**
1. Predict the `log` contents after mounting each variant inside `<StrictMode>` in development.
2. What is StrictMode simulating, and does this happen in a production build?
3. DECIDE: remove StrictMode, guard the effect with a "has run" ref, or fix the effect? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- In development, React 19 StrictMode runs an extra setup, cleanup, setup cycle on mount.
- A correct effect should behave the same whether it runs once or runs, is undone, and runs again.
- What would a user who navigates away and back do to your component in production?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** StrictMode simulates a component being unmounted and remounted (for example, hidden and shown again) to expose effects that are not symmetric. Observed:

```
FeedA (with cleanup)    : subscribe, unsubscribe, subscribe
FeedB (without cleanup) : subscribe, subscribe
```

```
mount (StrictMode, dev only)
  setup()    -> subscribe
  cleanup()  -> unsubscribe     <- extra probe
  setup()    -> subscribe

net result FeedA: 1 live subscription   (correct)
net result FeedB: 2 live subscriptions  (leak)
```

**Answer:** Fix the effect, not StrictMode. FeedA is already correct: the final state is one active subscription. FeedB is a real bug that StrictMode revealed: in production the same leak happens on every route change and remount. Add the cleanup:

```tsx
useEffect(() => {
  const unsubscribe = seatFeed.subscribe(onSeats);
  return unsubscribe;
}, []);
```

The double invocation is development-only (from documentation); production runs setup once.

**Why the alternatives fail:**
- Removing StrictMode: hides the symptom; the leak still happens in production when the component remounts (route change, Suspense, Offscreen/Activity behaviour).
- A `useRef(false)` "already ran" guard: it suppresses the second setup in dev only, so dev and production behave differently, and the guard breaks when `deps` legitimately change.

**Trade-offs:** Writing symmetric effects costs a few lines per effect. In exchange, remounts, hot reload and future React features that reuse state are safe.

**Common mistakes:**
- Counting renders to "prove" StrictMode is wrong: it intentionally renders twice and calls updater functions and reducers twice too, to detect impure code.
- Putting one-off business actions (placing an order, sending a payment) in an effect; those belong in event handlers.

**Follow-up twist:** An analytics "page viewed" effect fires twice in dev. Is that a bug to fix? It is a signal: either accept the dev duplicate (production fires once) or deduplicate by key in the analytics layer. Do not suppress it with a ref guard in the component.

</details>

---

### Scenario 2.7: The ticker that stops at 1

**Level:** Advanced
**Concepts:** stale closures, updater functions, latest-value ref
**Time to attempt:** 10-20 min

**Situation**
A clinic booking page has a "seconds since last refresh" ticker. It was meant to count up every second, but after five seconds it shows 1 and stays there. A second widget on the same page logs the quantity of selected slots every second to a diagnostics panel, but the panel always shows 0 even after the user picks slots.

```tsx
function Ticker() {
  const [n, setN] = useState(0);
  useEffect(() => {
    const id = setInterval(() => setN(n + 1), 1000);
    return () => clearInterval(id);
  }, []);
  return <span>{n}</span>;
}

function Slots() {
  const [count, setCount] = useState(0);
  const [seen, setSeen] = useState<number[]>([]);
  useEffect(() => {
    const id = setInterval(() => setSeen(s => [...s, count]), 1000);
    return () => clearInterval(id);
  }, []);
  return <button onClick={() => setCount(c => c + 10)}>pick</button>;
}
```

**Your task**
1. Explain why `Ticker` stops at 1.
2. Fix `Ticker`, then fix `Slots` so the diagnostics get the current count. They need different fixes: say why.
3. DECIDE: for `Slots`, compare (a) adding `count` to the dependency array, (b) a ref holding the latest value. When do you choose each?

<details>
<summary>Hints (try first without opening)</summary>

- The effect ran once, in render 1, where `n` is 0. What does the interval callback close over?
- `Ticker` needs the previous state to compute the next one. `Slots` needs to read the current value for something that is not state.
- What does re-creating an interval every time `count` changes do to the one-second rhythm?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** An effect with `[]` captures the values of the render it ran in. In render 1, `n` is 0, so the callback is `setN(0 + 1)` forever. State becomes 1 after the first tick, and every later tick sets it to 1 again (no change, no re-render). `Slots` has the same capture of `count = 0`.

```
render 1 (n=0): effect creates interval with callback { setN(0+1) }
tick 1 -> n = 1 -> render 2 (effect does NOT re-run: deps are [])
tick 2 -> callback still { setN(0+1) } -> n = 1 -> no change
...
```

**Answer:** Observed with fake timers: after 5 simulated seconds the buggy ticker shows `1`, the updater version shows `5`. For `Slots` with the user clicking once after 1 second: the stale version logs `0,0,0`, the ref version logs `0,10,10` (the click lands right after the first tick; a click earlier in the first second gives `10,10,10`).

```tsx
// Ticker: needs previous state -> updater form, deps stay []
useEffect(() => {
  const id = setInterval(() => setN(c => c + 1), 1000);
  return () => clearInterval(id);
}, []);

// Slots: needs to READ the latest value -> ref
const latest = useRef(count);
latest.current = count;           // see note below
useEffect(() => {
  const id = setInterval(() => setSeen(s => [...s, latest.current]), 1000);
  return () => clearInterval(id);
}, []);
```

Writing `latest.current` during render is a shortcut that is simple but not recommended by the docs; the strict pattern assigns it inside an effect (`useEffect(() => { latest.current = count; })`) or uses `useEffectEvent` (see Scenario 2.12).

**Why the alternatives fail:**
- Silencing the lint rule with `// eslint-disable-next-line react-hooks/exhaustive-deps`: hides the stale value instead of fixing it.
- Adding `n` to `Ticker` deps works but tears down and recreates the interval every second; with real timer drift (from documentation) the cadence is no longer a steady 1000 ms from the first tick.

**Trade-offs:** (a) Deps `[count]` is the most honest and simplest; it resets the timer on every change, which is fine for a data subscription but wrong for a steady ticker. (b) A ref keeps one timer but the value read inside is not reactive: changes do not trigger the effect, which is what you want for diagnostics logging.

**Common mistakes:**
- Using `setN(n + 1)` inside `setTimeout` or promise callbacks and assuming it is current.
- Putting the ref update in a callback that might run before the render it belongs to.

**Follow-up twist:** Would `useReducer` also fix `Ticker`? Yes: `dispatch({type:'tick'})` never needs the current value in the closure, because the reducer receives the latest state.

</details>

---

### Scenario 2.8: Stop button that does nothing

**Level:** Advanced
**Concepts:** refs vs variables vs state, persistence across renders
**Time to attempt:** 10-20 min

**Situation**
A warehouse scanning screen has a stopwatch for timing a pick. Start works. Stop does nothing: the seconds keep rising after stopping. The developer stored the interval id in a local variable because "it is not something to display".

```tsx
function Stopwatch() {
  const [sec, setSec] = useState(0);
  let timerId: ReturnType<typeof setInterval> | undefined;

  const start = () => {
    timerId = setInterval(() => setSec(s => s + 1), 1000);
  };
  const stop = () => clearInterval(timerId);

  return (
    <div>
      <span>{sec}</span>
      <button onClick={start}>start</button>
      <button onClick={stop}>stop</button>
    </div>
  );
}
```

**Your task**
1. Explain why `stop` cannot clear the interval.
2. Fix it. Then list three more values in a typical component and say, for each, whether it belongs in state, a ref, or neither.
3. DECIDE: should the interval id be state? Justify with what happens on render.

<details>
<summary>Hints (try first without opening)</summary>

- Each render calls the component function again. What happens to a `let` declared inside it?
- Which handler version runs when you click stop: the one from the render where start was clicked, or a later one?
- A ref is a box that survives renders and does not trigger a render when you change it.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Click start: `start` sets `timerId` in render 1's scope. The first `setSec` triggers render 2, which runs the function again and creates a brand new `timerId` (undefined). The `stop` button now belongs to render 2 or later and clears `undefined`, which does nothing. The interval keeps running.

**Answer:** Observed with fake timers (start, 2 s, click stop, 3 more seconds): buggy version shows 5, fixed version shows 2.

```tsx
function Stopwatch() {
  const [sec, setSec] = useState(0);
  const timerId = useRef<ReturnType<typeof setInterval> | undefined>(undefined);

  const start = () => {
    if (timerId.current !== undefined) return;       // prevent double start
    timerId.current = setInterval(() => setSec(s => s + 1), 1000);
  };
  const stop = () => {
    clearInterval(timerId.current);
    timerId.current = undefined;
  };
  useEffect(() => stop, []);                          // clear on unmount
  return (
    <div>
      <span>{sec}</span>
      <button onClick={start}>start</button>
      <button onClick={stop}>stop</button>
    </div>
  );
}
```

Classification of other values:

| Value | Where | Why |
|---|---|---|
| Text typed in a search box shown on screen | state | the UI must update when it changes |
| Previous scroll position or "is the first render" flag | ref | needed later, never displayed |
| Full name computed from first and last name state | neither (derive) | computable during render |
| DOM node you must focus or measure | ref | `ref={inputRef}`; read it in handlers or effects |

**Why the alternatives fail:**
- Module-level variable: shared across all component instances, so two stopwatches interfere, and it survives unmount.
- Interval id in state: works, but every start/stop causes an extra render for a value that no JSX reads, and the setter is async relative to the handler.

**Trade-offs:** Refs are an escape hatch: changing `ref.current` is invisible to React, so never read it during render for output that must stay in sync, and never use it for anything the screen displays. Cleanup on unmount is the caller's job (the `useEffect(() => stop, [])` line).

**Common mistakes:**
- Reading `ref.current` during render and expecting a re-render when it changes.
- Starting two intervals because the start button can be double-clicked.

**Follow-up twist:** How would you show a "running" badge? That is displayed, so it is state (`isRunning`), set alongside the ref. The ref holds the machinery, state holds what the UI shows.

</details>

---

### Scenario 2.9: Design a debounce hook

**Level:** Advanced
**Concepts:** custom hooks, generics, timers, hook API design
**Time to attempt:** 20-40 min

**Situation**
The invoicing search box fires one API call per keystroke: typing "dune" sends 4 requests (d, du, dun, dune). Product wants a 300 ms debounce. Three screens (invoices, clients, products) need it, each with a different value type. You have been asked to design a reusable hook with a small API and prove it works without a browser.

**Your task**
1. Write `useDebouncedValue` with a typed API and correct cleanup.
2. Write a test (fake timers) showing the number of API-effect runs for four keystrokes 100 ms apart, then a pause.
3. DECIDE: debounced value hook, debounced callback hook, or `useDeferredValue`? Justify for "fire an API call after the user stops typing".

<details>
<summary>Hints (try first without opening)</summary>

- A debounce is "wait N ms after the last change". Which effect cleanup restarts the wait?
- Make the hook generic so it works for strings, numbers and objects.
- `useDeferredValue` lowers rendering priority; it does not wait a fixed time before the value changes (from documentation).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Debouncing a value fits React's model: keep the live value in state for the input, and expose a lagging copy for effects. The effect that sets the lagging copy schedules a timeout and its cleanup cancels it when the value changes again.

**Answer:**

```tsx
function useDebouncedValue<T>(value: T, delayMs: number): T {
  const [debounced, setDebounced] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delayMs);
    return () => clearTimeout(id);
  }, [value, delayMs]);
  return debounced;
}

function Search() {
  const [q, setQ] = useState('');
  const dq = useDebouncedValue(q, 300);
  useEffect(() => {
    if (dq) searchApi(dq);
  }, [dq]);
  return <input aria-label="q" value={q} onChange={e => setQ(e.target.value)} />;
}
```

Observed (fake timers, four changes 100 ms apart, then waiting 300 ms): after the keystrokes `[]` (no call yet), after the pause `["dune"]`, so 1 call instead of 4 (75 percent fewer, 3 of 4).

```
keystroke: d    du   dun  dune
time:      0    100  200  300 ........ 600
timers:    x    x    x    [-- 300ms --] fires -> debounced = "dune"
           (each earlier timer cancelled by cleanup)
```

**Why the alternatives fail:**
- Debounced callback (`debounce(fn)` created in the component body): a new debounced function is created each render, so the pending timer is lost; it needs `useRef`/`useMemo` plus cleanup, which is more error-prone than the value version.
- `useDeferredValue(q)` alone: it keeps typing smooth but may still render with every keystroke's value when the app is idle, so it does not reduce API calls (from documentation).

**Trade-offs:** The value version adds a delayed render (one extra render per settled value) and a fixed latency of 300 ms before the request starts. A callback debounce is better for fire-and-forget actions such as autosave on blur plus periodic save. Choose the value form when the debounced result feeds an effect or a query key.

**Common mistakes:**
- Forgetting `clearTimeout` in the cleanup (all timers fire, last write wins by accident).
- Omitting `delayMs` from deps so changing the delay is ignored.
- Passing a new object literal as `value` every render: it changes identity each render and the timer restarts constantly (see 2.10).

**Follow-up twist:** Users press Enter and expect an immediate search. Add a `flush`: have the hook return `[debounced, flush]` where `flush` calls `setDebounced(value)` directly; the pending timeout then sets the same value, which is a no-op. Or skip debouncing for Enter by searching from the submit handler.

</details>

---

### Scenario 2.10: The request storm

**Level:** Expert
**Concepts:** dependency identity, useMemo, effect loops
**Time to attempt:** 20-40 min

**Situation**
At 14:05 the monitoring for a ticketing site shows a single user session sending about 20 identical `GET /events?q=dune&limit=20` requests per second until the tab is closed. The release changed one component. CPU on the user's laptop is high and the network tab is a wall of identical requests. The code:

```tsx
function Search() {
  const [rows, setRows] = useState<string[]>([]);
  const [q] = useState('dune');

  const opts = { q, limit: 20 };

  useEffect(() => {
    fetchEvents(opts).then(r => setRows(r));
  }, [opts]);

  return <p>{rows.length} results</p>;
}
```

**Your task**
1. Explain the loop in terms of renders and dependency comparison.
2. Fix it in two different ways and say which you ship.
3. DECIDE: why does the loop only happen once the response arrives, and why does `r` being a new array each time matter?

<details>
<summary>Hints (try first without opening)</summary>

- Dependencies are compared with `Object.is`. Is `{ q, limit: 20 }` equal to the object from the previous render?
- What does `setRows` with a new array do?
- Does the effect need `opts`, or only the values inside it?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `opts` is a new object on every render, so the dependency array always differs and the effect re-runs after every render. The effect fetches, the response calls `setRows` with a new array, which renders, which creates a new `opts`, which re-runs the effect. A closed loop limited only by network round-trip time.

```
render -> new opts object
   |
   v
effect (deps changed) -> fetch -> response -> setRows(new array)
   ^                                                    |
   +----------------------- render <--------------------+
```

**Answer:** Observed in a test that caps effect runs at 50: with the inline object the effect ran 50 times (the cap), with a memoized object it ran 1 time. Fixes:

```tsx
// Fix A: depend on the primitives, build the object inside the effect
useEffect(() => {
  fetchEvents({ q, limit: 20 }).then(setRows);
}, [q]);

// Fix B: memoize the object so identity changes only when inputs change
const opts = useMemo(() => ({ q, limit: 20 }), [q]);
useEffect(() => {
  fetchEvents(opts).then(setRows);
}, [opts]);
```

Ship Fix A when the object is local to this component; it has no memo to maintain. Use Fix B when the object must be passed to a child or a hook as one value. Also add the cleanup from Scenario 2.5 so that overlapping calls cannot race.

**Why the alternatives fail:**
- Removing `opts` from the dependency array (`[]`): stops the loop but now `q` changes are ignored (stale closure), and the lint rule flags it.
- `useCallback`/`useMemo` with `[]` deps: freezes `q` at its first value.
- A "first run" ref guard: hides the loop only on the first pass; the second render loops again.

**Trade-offs:** Fix A makes you list exactly what the effect uses (clear but verbose for 5 params). Fix B adds memo bookkeeping and only works if every input of the object is a stable value. Both are cheaper than a loop. (The loop needs the response to arrive; the `.then(setRows)` with a fresh array is the trigger. If the response were identical primitive state, React would bail out and the loop would stop; fresh arrays and objects always count as changes.)

**Common mistakes:**
- Putting a function declared in the component body in the deps (new identity every render) without `useCallback`, or better, moving it inside the effect.
- Assuming "the data is the same, so React will stop": React compares references, not contents.

**Follow-up twist:** How would you prevent this class of bug across a codebase? Enable `react-hooks/exhaustive-deps` as an error in lint, review any effect whose deps contain objects, arrays or functions, and prefer data libraries that key queries by serialized parameters.

</details>

---

### Scenario 2.11: Who keeps the draft?

**Level:** Expert
**Concepts:** tree position, key reset, state preservation
**Time to attempt:** 20-40 min

**Situation**
A clinic booking page shows an `Editor` for a patient's notes. Three variants of the page exist and each has produced a different bug report ("note kept when switching patients", "note lost when I toggled a banner", "note lost when I switch tab"). `Editor` holds the draft in local state:

```tsx
function Editor({ label }: { label: string }) {
  const [draft, setDraft] = useState('');
  return (
    <label>
      {label}
      <input aria-label={label} value={draft} onChange={e => setDraft(e.target.value)} />
    </label>
  );
}

// Variant 1: switching patient changes only the prop
function V1({ patient }: { patient: 'A' | 'B' }) {
  return <div>{patient === 'A' ? <Editor label="A" /> : <Editor label="B" />}</div>;
}

// Variant 2: patient id used as key
function V2({ id }: { id: string }) {
  return <Editor key={id} label={id} />;
}

// Variant 3: a wrapper element is added when a banner shows
function V3({ banner }: { banner: boolean }) {
  return banner ? <div><Editor label="W" /></div> : <Editor label="W" />;
}
```

In each variant the user types "typed", then the prop changes (V1: A to B, V2: u1 to u2, V3: banner false to true).

**Your task**
1. Predict the input value after the change in V1, V2 and V3.
2. Explain the rule React uses to keep or reset state.
3. DECIDE: you need "notes reset when the patient changes" in V1. Choose between a `key`, a `useEffect` that clears state, and "adjusting state during render". Justify.

<details>
<summary>Hints (try first without opening)</summary>

- State is attached to a component's position in the tree and its type, not to the JSX you wrote.
- A `key` is part of a component's identity.
- Which is cheaper: remounting a subtree, or rendering once with stale state and then fixing it in an effect?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** React keeps state for a component as long as, at the same position in the tree, the element type and key stay the same. Branches of a ternary that both render `<Editor>` in the same slot are the same position and type. Changing a key or the surrounding element type resets it.

**Answer:** Observed:

```
V1 same type, same position  : "typed"   (state kept: the bug "note kept when switching patients")
V2 key changed (u1 -> u2)    : ""        (remounted, state reset)
V3 wrapper <div> added       : ""        (type at that position changed Editor -> div, so remount)
```

```
V1:  div            div
      Editor(A) -->  Editor(B)     same slot, same type => KEEP state
V3:  Editor    -->  div            different type at slot => RESET
                     Editor
```

For V1, give `Editor` the identity of the patient: `<Editor key={patient} label={patient} />`.

**Why the alternatives fail:**
- `useEffect(() => setDraft(''), [label])`: the first render with the new label still shows the old draft for a frame, then the effect clears it and causes a second render (the same flaw as Scenario 2.4); it also does not reset other state in children.
- "Adjusting state during render" (store `prevLabel` in state and call `setDraft('')` when it differs): avoids the stale frame but is subtle, easy to loop if the condition is wrong, and only resets the one component's own state.

**Trade-offs:** A key remounts the whole subtree (DOM nodes recreated, child effects re-run), which is a cost for heavy trees but gives a clean, total reset with no extra code. Use the render-time adjustment only for a small, cheap component where a remount would lose something you want to keep (for example, scroll position).

**Common mistakes:**
- Defining a component inside another component's body: each render creates a new component type, so its state resets every render (the same reset as V3, on every render).
- Using the same key for different kinds of items in a list, causing state to leak between them.

**Follow-up twist:** How do you keep the draft across a wrapper change like V3? Render the same element structure in both branches (for example, always render the `<div>` and toggle the banner inside it), or lift the draft state up into the parent.

</details>

---

### Scenario 2.12: Reconnect on every theme change

**Level:** Expert
**Concepts:** useEffectEvent, effect dependencies, reactive vs non-reactive logic
**Time to attempt:** 20-40 min

**Situation**
A support-chat widget for a clinic connects a socket for the selected room and shows a toast "connected to room X" in the user's current theme. QA reports that toggling light/dark mode makes the chat flash "reconnecting" and drops pending messages. The lint rule forced the developer to add `theme` to the dependency array, which caused it. Metrics: a user toggles the theme about 2 times per day but connects to rooms about 30 times, and every reconnect costs 1 round trip of roughly 150 ms plus lost typing indicators (approximately).

```tsx
function Room({ roomId, theme }: { roomId: string; theme: string }) {
  useEffect(() => {
    const conn = connect(roomId);
    conn.on('connected', () => showToast(`connected ${roomId}`, theme));
    return () => conn.disconnect();
  }, [roomId, theme]);          // theme forces a reconnect
  return null;
}
```

**Your task**
1. Explain why the lint rule demands `theme` and why that is the wrong behaviour here.
2. Provide two fixes (one with a ref, one with `useEffectEvent`) and state the rules for using `useEffectEvent`.
3. DECIDE: which one do you ship in a React 19.2+ codebase, and what would you do on an older version?

<details>
<summary>Hints (try first without opening)</summary>

- Separate "when should the connection restart" (room changed) from "what data does the toast read" (latest theme).
- An Effect Event always sees the latest props and state, but it is not a dependency.
- Where may an Effect Event be called from, and where must it not be passed?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The effect body reads `theme`, so the lint rule treats it as reactive: when it changes, the effect must re-run to avoid a stale closure. But the connection depends only on `roomId`; `theme` is only needed at the moment of the toast. This is "non-reactive logic inside a reactive effect".

**Answer:** With `useEffectEvent` (exported by react 19.3.1; stable since React 19.2, from documentation):

```tsx
import { useEffect, useEffectEvent } from 'react';

function Room({ roomId, theme }: { roomId: string; theme: string }) {
  const onConnected = useEffectEvent(() => {
    showToast(`connected ${roomId}`, theme);   // always the latest theme
  });

  useEffect(() => {
    const conn = connect(roomId);
    conn.on('connected', () => onConnected());
    return () => conn.disconnect();
  }, [roomId]);                                // theme is not needed
  return null;
}
```

Observed log in a test, rerendering with a changed theme and then a changed room: deps version logs a new "connected" for the theme change (`connected r1 theme=light`, `connected r1 theme=dark`), the event version logs only on the room change (`connected r1 theme=light`, `connected r2 theme=dark`), and the toast uses the latest theme.

Ref version for older React:

```tsx
const themeRef = useRef(theme);
useEffect(() => { themeRef.current = theme; });      // update after each render
useEffect(() => {
  const conn = connect(roomId);
  conn.on('connected', () => showToast(`connected ${roomId}`, themeRef.current));
  return () => conn.disconnect();
}, [roomId]);
```

Rules (from documentation): call an Effect Event only from inside effects (or other Effect Events), never during render, and do not pass it to other components or hooks. Do not list it in the dependency array.

**Why the alternatives fail:**
- Disabling the lint rule on that line: removes the reconnect but also hides real stale values for other variables that get added to the effect later.
- Moving `showToast` out of the effect (calling it after render): the toast would fire on every render, not once per connection.

**Trade-offs:** `useEffectEvent` reads cleanly and the linter understands it, but it is only available on 19.2 and later and its rules are strict. The ref pattern works everywhere but is manual: you must keep the ref update in sync and remember it is invisible to React. Per user per day the saving is about 2 reconnects, 2 x 150 ms = 300 ms of reconnect time and the lost typing state, which is small in latency but large in perceived glitches.

**Common mistakes:**
- Reading a value that should restart the effect (such as `roomId`) only inside the Effect Event: the connection would not restart when it changes, so the toast could name a room the socket is not connected to. Such values belong in the deps.
- Using the Effect Event as a general "avoid dependencies" trick: if a change should restart the connection, it belongs in deps.

**Follow-up twist:** What if the toast should show the room name that was current when the connection opened, not the latest? Then the value is part of the connection's identity: read it directly in the effect and keep it in the dependency array.

</details>

---

**Topic 2 summary: patterns to remember**
- A render is a snapshot: handlers and effects see the props and state of the render that created them. Use updater functions (`setX(prev => ...)`) when the next value depends on the previous one.
- State updates in one event are batched into one render; never mutate state, always create new arrays and objects.
- If a value can be computed from props and state, compute it during render; do not store it in state and sync it with an effect.
- Keys give list items and components an identity: use stable, unique ids, never indexes for dynamic lists, and use a changing `key` on purpose to reset state.
- Every effect needs a complete dependency array and a cleanup that makes it symmetric (subscribe/unsubscribe, start/abort); StrictMode's extra mount cycle in development is a test of exactly that.
- Dependencies are compared by reference, so objects, arrays and functions created in render re-trigger effects; depend on primitives or stabilize identity.
- Use a ref for values that must survive renders but are never displayed (timer ids, DOM nodes, latest value); use state for anything the screen shows.
- Reach for a custom hook when a pattern repeats; give it a small typed API, test it with fake timers, and use `useEffectEvent` (React 19.2+) for non-reactive reads inside effects.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Predict renders and final state with batching and updaters | [ ] | [ ] |
| Write effects with correct deps, cleanup and race handling | [ ] | [ ] |
| Choose between state, ref and derived values | [ ] | [ ] |
| Diagnose key, position and dependency-identity bugs | [ ] | [ ] |


---

## Topic 3: Data fetching and state

> **What this topic trains:** deciding where each piece of state lives (server state, client state, derived state, URL), and writing fetch code that stays correct when responses arrive late, out of order, twice, or not at all. Verified with React 19.3.1, TypeScript 7.0.2, Vitest 5.1.2 (jsdom) and React Testing Library 16.3.3; browser-only behaviour is labelled "from documentation".

**Skills checklist** (what you should be able to do after this topic)
- [ ] Model a request as a status union (loading, error, success, empty) instead of loose booleans and empty arrays.
- [ ] Predict how many times an effect fetches in development (StrictMode) and make it safe for that.
- [ ] Classify state as server state, client state, derived state, or URL state, and place it accordingly.
- [ ] Prevent out-of-order responses from overwriting newer results (ignore flag and AbortController).
- [ ] Use AbortController correctly, including filtering the AbortError it produces.
- [ ] Reset pagination when filters change and keep the previous page visible while the next loads.
- [ ] Write optimistic updates whose rollback does not destroy concurrent changes.
- [ ] Choose between context, lifting state, and an external store, and stop context from re-rendering everything.
- [ ] Build or reason about a request cache with in-flight deduplication, staleness, and invalidation.
- [ ] Use Suspense, `use`, and transitions for data loading without creating a new promise on every render.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 3.1 | The empty bookshelf that was really an outage | Beginner | loading/error/empty states, status union |
| 3.2 | Why the catalog fetched twice | Beginner | StrictMode, effect cleanup, double fetch |
| 3.3 | Where does this state live? | Beginner | server vs client state, derived state, copied props |
| 3.4 | Search results from the past | Intermediate | race condition, ignore flag, out-of-order responses |
| 3.5 | The error flash after a fast click | Intermediate | AbortController, AbortError, stale error state |
| 3.6 | Page 5 of nothing | Intermediate | pagination, reset on filter change, URL state |
| 3.7 | The rollback that undid someone else's click | Advanced | optimistic updates, snapshot rollback, functional updates |
| 3.8 | 400 rows re-render on every keystroke | Advanced | context vs lifting state, context splitting, memo |
| 3.9 | Same URL, three requests | Advanced | caching, in-flight dedupe, staleness, invalidation |
| 3.10 | The badge that crashed the page | Expert | useSyncExternalStore, snapshot stability, store vs context |
| 3.11 | Suspense pager that never finishes | Expert | use, Suspense, promise identity, useTransition |
| 3.12 | Five requests, five token refreshes | Expert | single-flight refresh, shared promises, 401 handling |

---

### Scenario 3.1: The empty bookshelf that was really an outage

**Level:** Beginner
**Concepts:** loading/error/empty states, status union, swallowed errors
**Time to attempt:** 5-10 min

**Situation**
You maintain the shelf page of an online bookstore. Support reports that on slow mobile connections (about 3 seconds to first byte) customers see "No books found" for a moment and then books appear, so some of them leave. Last Tuesday the API returned HTTP 500 for 20 minutes; during that time the page showed "No books found" for every customer and no alert fired, because the error was swallowed. This is the component:

```tsx
export function BadBookList({ load }: { load: () => Promise<Book[]> }) {
  const [books, setBooks] = useState<Book[]>([])
  useEffect(() => { load().then(setBooks).catch(() => {}) }, [load])
  if (books.length === 0) return <p>No books found</p>
  return <ul>{books.map(b => <li key={b.bookId}>{b.title}</li>)}</ul>
}
```

**Your task**
1. List every state the user can be in that this component renders identically, and say which ones are wrong.
2. Decide on a state shape (several booleans or one union) and justify it.
3. Rewrite the component so that loading, error and empty are distinct. What must happen when `load` changes while a request is still running?

<details>
<summary>Hints (try first without opening)</summary>

- The first render happens before any data exists. What does `[]` mean at that moment, and what does it mean after a successful response with no books?
- Could `isLoading` and `isError` both be true with separate booleans? Which type makes that impossible?
- What does a stale response from the old `load` do after the effect re-runs?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The component uses an empty array for three different meanings: not loaded yet, loaded and empty, and failed. I ran it in a test with a pending promise and with a rejecting promise:

```
3.1 bad while loading: No books found
3.1 bad after 500: No books found
```

Both cases are wrong. Only "loaded and genuinely empty" should say "No books found".

**Answer:** Use one discriminated union, so exactly one state exists at a time, and let `switch` force you to handle each case. A `default` branch that assigns the state to a `never` variable turns a forgotten case into a compile error; I checked that without it a missing case compiles silently and the component renders nothing.

```tsx
type State =
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'success'; books: Book[] }

export function BookList({ load }: { load: () => Promise<Book[]> }) {
  const [state, setState] = useState<State>({ status: 'loading' })
  useEffect(() => {
    let ignore = false
    setState({ status: 'loading' })
    load()
      .then(books => { if (!ignore) setState({ status: 'success', books }) })
      .catch(e => { if (!ignore) setState({ status: 'error', message: e instanceof Error ? e.message : 'Failed' }) })
    return () => { ignore = true }
  }, [load])
  switch (state.status) {
    case 'loading': return <p>Loading...</p>
    case 'error': return <p role="alert">Could not load: {state.message}</p>
    case 'success':
      return state.books.length === 0
        ? <p>No books found</p>
        : <ul>{state.books.map(b => <li key={b.bookId}>{b.title}</li>)}</ul>
    default: { const unreachable: never = state; return unreachable }
  }
}
```

Observed: `good while loading: Loading...` and `good after 500: Could not load: HTTP 500`. `tsc --noEmit` passes. The `ignore` flag handles the last question: when `load` changes, the cleanup marks the old request as ignored so its late response cannot overwrite the new state.

**Why the alternatives fail:**
- Three booleans (`isLoading`, `isError`, `books`): allows impossible combinations such as loading and error together, and every new branch needs another `&&` check; bugs appear when one flag is forgotten after a retry.
- Keep `[]` and add only a spinner flag: fixes the first symptom but the outage still reads "No books found" because the error path stays empty.
- Show a toast on error only: the page body still says "No books found" under the toast, which tells customers the shop is empty.

**Trade-offs:** More lines than the original, and you must decide copy for each state. A shared hook (`useFetch`) removes the repetition but hides the union; keep the union visible in the hook's return type.

**Common mistakes:**
- `.catch(() => {})` to "stop the console error".
- Treating `books.length === 0` as proof that loading finished.
- Forgetting to reset to `loading` when inputs change, so the old list shows under a new filter.

**Follow-up twist:** On refetch (user presses "Refresh") should the list vanish into "Loading..."? Usually no: keep the old data visible and show a small "refreshing" indicator. That means the union needs a way to hold data and a loading flag together, for example `{ status: 'success', books, refreshing: boolean }`.

</details>

---

### Scenario 3.2: Why the catalog fetched twice

**Level:** Beginner
**Concepts:** StrictMode, effect cleanup, double fetch
**Time to attempt:** 5-10 min

**Situation**
A new teammate on the bookstore team opens the network panel in development and sees `GET /api/catalog` fired twice on every page load. They want to "fix" it by removing `<StrictMode>` from `main.tsx`. In production the app fires one request. Here is the component:

```tsx
export function Catalog({ load }: { load: (signal: AbortSignal) => Promise<string[]> }) {
  const [items, setItems] = useState<string[] | null>(null)
  useEffect(() => {
    const ctrl = new AbortController()
    load(ctrl.signal).then(setItems)
    return () => ctrl.abort()
  }, [load])
  return <p>{items ? items.length : 'loading'}</p>
}
```

**Your task**
1. Predict how many times `load` is called when this renders under `<StrictMode>` in development, and how many of the two signals end up aborted.
2. Decide: remove StrictMode, add a "has fetched" ref guard, or leave the code as it is. Justify.
3. What would break if the cleanup did not abort or ignore the first request?

<details>
<summary>Hints (try first without opening)</summary>

- In development, StrictMode mounts, runs cleanup, and mounts again to prove your effect is symmetrical.
- Which of the two signals does the cleanup run against?
- Think about which request's data ends up in state if the first one is slower.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** In development StrictMode runs: effect, cleanup, effect. The first cleanup aborts the first controller; the second effect creates a fresh controller. So two calls, first signal aborted, second live.

**Answer:** Observed in a Vitest + jsdom run (React development build):

```
3.2 calls: 2 aborted: [ true, false ]
3.2 non-strict calls: 1
```

Leave the effect structure alone. The double call is a development-only check (from documentation: StrictMode double-invokes effects only in development; production runs once). The cleanup aborts request 1, so only request 2 matters.

Question 3: without the abort (or an ignore flag) both responses reach `setItems`. In a test where the first response arrives last, the component ended up showing the first (stale) request's data:

```
3.2 no cleanup, first request slower: shows A (stale)
```

One gap in the code as written: if `load` honours the signal and rejects with `AbortError`, the `.then(setItems)` chain has no `.catch`, so the aborted request becomes an unhandled promise rejection. I confirmed this with a `load` that rejects on abort: Vitest reported one unhandled `AbortError`. Add a `.catch` that ignores `AbortError` and reports everything else (see 3.5).

```
mount ----> effect #1 (fetch A) ----> cleanup (abort A) ----> effect #2 (fetch B)
                                                                  |
                                              only B's result may reach state
```

**Why the alternatives fail:**
- Removing StrictMode hides the symptom; the bug it would have caught later (missing cleanup, race) ships to production.
- A `useRef(false)` "already fetched" guard breaks when the dependency changes (the second page never loads) and makes the effect asymmetrical, which is exactly what StrictMode tries to expose.
- Caching the first request globally is a legitimate design (see 3.9), but not a fix for a development-only warning.

**Trade-offs:** Developers see duplicate requests in the network panel and logs. Server-side log counts in development are inflated; do not use them to judge request volume.

**Common mistakes:**
- Fixing a double fetch with a ref guard and then wondering why changing the id does not refetch.
- Putting a non-idempotent action (POST, analytics "purchase" event) in a mount effect.
- Counting development requests as a performance problem.

**Follow-up twist:** The effect posts a "page viewed" analytics event, and it now fires twice in development. Is that also fine? Yes for development, but a mutation in an effect is a smell: if a duplicate would be a real problem in production (for example on remount in a layout change), make the server idempotent or send the event from a place that runs once, such as an event handler or the router's navigation hook.

</details>

---

### Scenario 3.3: Where does this state live?

**Level:** Beginner
**Concepts:** server state vs client state, derived state, copying props into state
**Time to attempt:** 5-10 min

**Situation**
You are building the inventory page of a bookstore. It has: (1) the list of books from `GET /books` (about 800 rows), (2) a text box where the user types a title filter, (3) which row is selected for a side panel, (4) the number of books under $10 shown in a header, (5) the draft of an "add book" form the user is typing. A colleague wrote the header like this, and reports "the cheap-books count stays at 0 after the list loads":

```tsx
export function BadShelf({ books }: { books: Book[] }) {
  const [cheap] = useState(() => books.filter(b => b.price < 10))
  return <p>{cheap.length} cheap</p>
}
```

The parent first renders `<BadShelf books={[]} />`, then re-renders with the loaded 800 books.

**Your task**
1. Explain why the count stays at 0.
2. For each of the five items, say whether it is server state, client state, derived state or URL state, and where it should live.
3. Decide how the header should be written and justify it against keeping a `cheap` state variable.

<details>
<summary>Hints (try first without opening)</summary>

- What does `useState(initialValue)` do with its argument on the second render?
- Which of the five items can be computed from another one?
- Which of them should survive a page refresh or be shareable by link?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `useState` only uses its initial value on the first render. After the parent passes 800 books, the state still holds the filtered empty array. Observed:

```
3.3 bad: 0 cheap
3.3 good: 2 cheap     (rerendered with two cheap books)
```

**Answer:** Classification:

| Item | Kind | Where it lives |
|---|---|---|
| Books list | Server state (owned by the API, can go stale) | A fetch hook or cache, not copied into local state elsewhere |
| Title filter text | Client state, shareable | `useState`; put in the URL (`?q=`) if users share or refresh |
| Selected row | Client state (UI only) | `useState` as an id (`selectedBookId`), not a copy of the row |
| Cheap count | Derived | Computed during render |
| Add-book draft | Client state, local | `useState` in the form component |

```tsx
export function Shelf({ books }: { books: Book[] }) {
  const cheap = books.filter(b => b.price < 10)
  return <p>{cheap.length} cheap</p>
}
```

If filtering 800 items ever showed up in a profile you could wrap it in `useMemo`, but filtering 800 rows is a few thousand comparisons; do not memoize by reflex. Store `selectedBookId`, not the selected object: if the list refetches and the price changes, an id looks up the fresh row, a copied object shows stale data.

**Why the alternatives fail:**
- Mirror the prop with `useEffect(() => setCheap(...), [books])`: works, but costs an extra render pass with a visibly wrong first frame, and invites sync bugs.
- Put the list into a global store "so everyone can use it": gives you two owners of server data and no staleness rules (see 3.9).
- Keep `key={books.length}` on the component to remount it: hides the design error and throws away other local state.

**Trade-offs:** Deriving in render recomputes on every render; this is cheap here and wrong only if the computation is measurably expensive.

**Common mistakes:**
- Storing a derived value (counts, filtered lists, totals) in its own state.
- Copying a server object into `useState` for "editing" and never reconciling after a refetch.
- Using the `key` prop as a general reset tool for server data problems.

**Follow-up twist:** The edit form needs a local copy of one book to edit. Isn't that copying a prop into state? Yes, but deliberately: a draft is a client-owned copy that must not change under the user's fingers while they type. Initialize it from the book, reset it with `key={book.bookId}` when a different book is selected, and send it back on save.

</details>

---

### Scenario 3.4: Search results from the past

**Level:** Intermediate
**Concepts:** race condition, ignore flag, out-of-order responses
**Time to attempt:** 10-20 min

**Situation**
The ticketing site has a search-as-you-type box for events. QA reports: "I typed `sci`, the list showed results for `s`." You reproduce it on a throttled connection: the request for `s` takes 900 ms (server cold cache), the request for `sci` takes 120 ms. Each keystroke fires a request and the effect looks like this:

```tsx
export function BadSearch({ search, q }: { search: Search; q: string }) {
  const [results, setResults] = useState<string[]>([])
  useEffect(() => { search(q).then(setResults) }, [q, search])
  return <p data-testid="out">{results.join(',')}</p>
}
```

**Your task**
1. Draw the timeline that produces the wrong list and say which response wins.
2. Decide between an ignore flag and AbortController (or both), and justify.
3. Write the fix and a test strategy that reproduces the race deterministically without real timers.

<details>
<summary>Hints (try first without opening)</summary>

- Responses do not arrive in the order requests were sent.
- Each effect run has its own closure. What can the cleanup function of run #1 change that run #1's `then` can read?
- To test it, control exactly when each promise settles.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Two requests are in flight; the old one resolves last and calls `setResults` with stale data.

```
t=0     type "s"      -> request A (q=s)    ........ response at t=900
t=300   type "sci"    -> request B (q=sci)  .. response at t=420
                                            ^ B arrives first: list = science
                                                                 ^ A arrives later: list = sandwich (WRONG, UI shows "s" results for "sci")
```

**Answer:** Mark each effect run as stale in its cleanup, and only let the latest run set state. I resolved the `sci` request first and the `s` request second in a test:

```tsx
export function GoodSearch({ search, q }: { search: Search; q: string }) {
  const [results, setResults] = useState<string[]>([])
  useEffect(() => {
    let ignore = false
    search(q).then(r => { if (!ignore) setResults(r) })
    return () => { ignore = true }
  }, [q, search])
  return <p data-testid="out">{results.join(',')}</p>
}
```

```
3.4 bad final for q=sci: sandwich
3.4 good final for q=sci: science
```

Use the ignore flag as the correctness mechanism, because it works with any promise, including ones you cannot cancel. Add `AbortController` as well when the call supports a signal (see 3.5): it frees the connection and server work, but alone it is not sufficient, because a response can already be resolved when abort is called, and a custom `search` function may not honour the signal.

For the test, create one `deferred` promise per query and resolve them in the "wrong" order; no timers, so it never flakes.

**Why the alternatives fail:**
- Debouncing the input (say 300 ms) reduces requests but does not remove the race: two requests can still be in flight and cross.
- A `latestQuery` ref compared in `then` works, but you are re-implementing the ignore flag with more surface area (the ref must be updated in the right place).
- Sorting results by a timestamp after arrival does not help: the server timestamp does not tell you which query the user currently wants.

**Trade-offs:** The ignore flag does not cancel network work, so the slow request still costs the server; pair with abort and debounce for load, and keep the flag for correctness.

**Common mistakes:**
- Putting the `ignore` variable outside the effect (shared across runs), which defeats it.
- Believing `async/await` in the effect orders the responses.
- Testing with `setTimeout` delays instead of controlled promises.

**Follow-up twist:** The same bug exists in a click handler (`onClick={() => load(id).then(setData)}`) where no effect cleanup exists. How do you guard it? Keep a request counter in a ref: `const n = ++reqRef.current; ... if (n === reqRef.current) setData(r)`, or abort the previous controller stored in a ref before starting a new one.

</details>

---

### Scenario 3.5: The error flash after a fast click

**Level:** Intermediate
**Concepts:** AbortController, AbortError, stale error state
**Time to attempt:** 10-20 min

**Situation**
In the library app, a detail panel loads a book when the user clicks a row. The data layer passes the `AbortSignal` to `fetch`, so aborted requests reject with `AbortError`. Users who click through rows quickly (about 4 clicks per second) sometimes see an error message on a book that exists. The panel:

```tsx
export function BadDetail({ id, load }: { id: number; load: Load }) {
  const [title, setTitle] = useState<string | null>(null)
  const [error, setError] = useState<string | null>(null)
  useEffect(() => {
    const ctrl = new AbortController()
    load(id, ctrl.signal).then(setTitle).catch(e => setError(e.name))
    return () => ctrl.abort()
  }, [id, load])
  return <p data-testid="o">{error ? `error:${error}` : title}</p>
}
```

The user clicks row 1, then row 2 before row 1 finishes. Row 2 loads successfully.

**Your task**
1. Predict exactly what `data-testid="o"` shows once everything has settled, and in what order the state changes happen.
2. Fix it. Decide how to tell a cancellation from a real failure.
3. Explain why a successful load does not clear the problem in the original code.

<details>
<summary>Hints (try first without opening)</summary>

- Calling `abort()` makes the pending fetch reject. Which `.catch` receives it?
- Does the second effect run reset `error` anywhere?
- The render prefers `error` over `title`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Clicking row 2 re-runs the effect: cleanup aborts request 1, request 1 rejects with `AbortError`, its `.catch` sets `error` to `AbortError`. Request 2 resolves and sets `title`, but the render checks `error` first and `error` is never cleared. Observed (both requests simulated with timers and a signal listener):

```
3.5 bad error:AbortError
3.5 good title2
```

**Answer:** Treat abort as "not an error", and clear stale error at the start of each run:

```tsx
useEffect(() => {
  const ctrl = new AbortController()
  setError(null)
  load(id, ctrl.signal).then(setTitle).catch(e => {
    if (e instanceof DOMException && e.name === 'AbortError') return
    setError(e.name)
  })
  return () => ctrl.abort()
}, [id, load])
```

An abort caused by your own cleanup is expected control flow. A timeout, a 500 or a network error is not, and still reaches `setError`. Note that `.then(setTitle)` of an aborted request never runs because the promise rejected.

**Why the alternatives fail:**
- Swallowing every error in `.catch` (`() => {}`): hides real failures and brings back the problem from 3.1.
- Only adding `setError(null)` on success: the stale `AbortError` stays on screen for the whole time the new row is loading, and it hides the new data again whenever a later abort arrives after the success.
- Checking `ctrl.signal.aborted` in the catch is also valid and works with libraries that wrap the error; checking the error name alone fails if a wrapper throws a different type.

**Trade-offs:** More branches in each fetch hook; centralize the check in one `isAbortError(e)` helper or your API client so each call site stays short.

**Common mistakes:**
- Showing the `AbortError` message to the user.
- Forgetting that `await` in the effect also throws on abort, and an uncaught rejection ends up in the console.
- Resetting `title` to null on each run and so flashing blank content (decide this deliberately; see 3.6).

**Follow-up twist:** Does `abort()` stop the server from doing the work? Not reliably. From documentation: abort closes the client side of the request; whether the server stops depends on the server noticing the closed connection. Do not rely on abort to cancel a mutation that may already have been received.

</details>

---

### Scenario 3.6: Page 5 of nothing

**Level:** Intermediate
**Concepts:** pagination, reset on filter change, URL state, keep previous data
**Time to attempt:** 10-20 min

**Situation**
The warehouse orders table pages 10 rows at a time through `GET /orders?status=&page=`, and the server answers with `{ items, total }`. With status `all` there are 60 orders (6 pages); with status `shipped` there are 12 (2 pages). A user on page 5 of `all` switches the filter to `shipped`. The table shows "No orders" with a pager reading "page 5 of 2". The relevant code:

```tsx
const [status, setStatus] = useState('all')
const [page, setPage] = useState(1)
// ...effect fetches fetchPage(status, page)
<button onClick={() => { setStatus('shipped') }}>shipped</button>
```

**Your task**
1. Explain exactly why the empty page appears and what the server returned.
2. Decide where `page` and `status` should live: two `useState`s, a reducer, or the URL. Justify.
3. Fix the code, and decide what the table should show while the next page is loading (blank, spinner replacing rows, or previous rows dimmed).

<details>
<summary>Hints (try first without opening)</summary>

- Which state changed, and which did not?
- Is "page 5 of the shipped list" a valid request? What is `ceil(12 / 10)`?
- If you reset page in an effect, how many renders and requests happen compared with resetting in the handler?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The filter changed but the page stayed at 5. The request `status=shipped&page=5` is past the end (12 items fit in 2 pages), so the server returns `items: []` (assumed here; some APIs answer 400 or 404 for an out-of-range page, which would show as an error instead). Total pages: `ceil(12 / 10) = 2`. Observed in my test (page set to 5 via a button, then the filter changed):

```
3.6 fixed=false No orders p5/2
3.6 fixed=true s1,s2 p1/2
```

**Answer:** Whenever a value that defines the result set changes, reset the position within it, in the same event handler so both updates are batched into one render and one request:

```tsx
<button onClick={() => { setStatus('shipped'); setPage(1) }}>shipped</button>
```

Placement decision: put `status` and `page` in the URL query string (`?status=shipped&page=1`) because users expect the back button, refresh and shared links to return to the same page of results. Local `useState` is correct for ephemeral UI (a dropdown being open) but loses this. If two values change together (filter plus page), update them in one navigation call so the URL has no intermediate invalid state.

```
 filter changes
     |
     v
 [handler] setStatus + setPage(1)   <- one render, one request (status, 1)
 [effect-based reset] render (shipped,5) -> request -> effect -> render (shipped,1) -> request
                      ^ wasted request and a flash of "No orders"
```

While loading the next page, keep the previous rows visible and dimmed (from documentation of most data libraries: "keep previous data"; in plain React you hold the last successful result in a variable and show it with a `refreshing` flag). It avoids layout jumps and a spinner flash on fast responses. Show a skeleton only for the first load.

Also clamp defensively: if the server says `total` is 12 and the URL says `page=5`, show page `min(page, pages)` or redirect to the last valid page, because deleted data and old bookmarks can produce this state without any filter click.

**Why the alternatives fail:**
- Reset page inside an effect that depends on `status`: renders and fetches the bad `(shipped, 5)` combination first.
- Compute `page = Math.min(page, pages)` only in the display: the displayed number is right but the request already went out with page 5 and the pager and data disagree.
- Derive both from one `useReducer` with an action `setFilter` that resets the page: valid, just heavier than two setState calls in one handler. Prefer it when more than two interdependent values exist.

**Trade-offs:** The URL approach adds history entries per click (use `replace` for filter typing), and every consumer reads from the router rather than local state. Keeping previous data shows slightly stale rows for the duration of the request; mark them as such (dimmed).

**Common mistakes:**
- Resetting page only on filter change but forgetting search text, sort order and page size changes.
- Storing `totalPages` separately instead of deriving it from `total` and `pageSize`.
- Showing "No orders" when the response is empty because the page was out of range, rather than because the filter has no results.

**Follow-up twist:** The list is infinite scroll instead of pages. What replaces "page"? A cursor (an opaque token returned by the server for "items after this one"). Offset paging with concurrent inserts duplicates or skips rows, a cursor does not; resetting still applies, because a filter change must discard the accumulated list and the cursor.

</details>

---

### Scenario 3.7: The rollback that undid someone else's click

**Level:** Advanced
**Concepts:** optimistic updates, snapshot rollback, functional updates, concurrent mutations
**Time to attempt:** 20-40 min

**Situation**
A clinic booking screen lists 30 appointments, each with a Confirm toggle. The API call takes about 400 ms. Receptionists click quickly, so two toggles are often in flight. To make the UI snappy someone made the toggle optimistic, with a rollback on failure:

```tsx
export function BadAppts({ initial, toggle }: { initial: Appt[]; toggle: Toggle }) {
  const [appts, setAppts] = useState(initial)
  async function onToggle(id: number) {
    const snapshot = appts // captured at click time
    const next = !appts.find(a => a.appointmentId === id)!.confirmed
    setAppts(appts.map(a => (a.appointmentId === id ? { ...a, confirmed: next } : a)))
    try { await toggle(id, next) } catch { setAppts(snapshot) }
  }
  // renders a button per row and Y/N for confirmed
}
```

A receptionist toggles appointment 1, then appointment 2 within 200 ms. Request 1 fails (HTTP 500) and request 2 succeeds.

**Your task**
1. Predict the final UI state of both appointments with the code above and explain the mechanism.
2. Decide how to roll back so only the failed row reverts. Justify against "refetch the list on error".
3. Write the fixed version, and say what you would additionally do for the user when a rollback happens.

<details>
<summary>Hints (try first without opening)</summary>

- What does `snapshot` contain for appointment 2 at the moment request 1 fails?
- Which `setState` form reads the latest state instead of the state captured when the handler ran?
- Is "restore the whole list" or "restore one field of one row" the right granularity?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The snapshot is the whole list as it was when appointment 1 was clicked, so it still shows appointment 2 as not confirmed. When request 1 fails, `setAppts(snapshot)` overwrites the list and silently reverts appointment 2, even though the server accepted it. The screen now says "N" while the database says confirmed. Observed (both toggles clicked, #1 rejected, #2 resolved):

```
3.7 bad optimistic: t1Y t2Y
3.7 bad after #1 fails, #2 ok: t1N t2N        (appointment 2 wrongly reverted)
3.7 good optimistic: t1Y t2Y
3.7 good after #1 fails, #2 ok: t1N t2Y
```

**Answer:** Roll back only the affected field using the functional update form, so the revert is applied to the current state rather than to a stale copy:

```tsx
export function Appts({ initial, toggle }: { initial: Appt[]; toggle: Toggle }) {
  const [appts, setAppts] = useState(initial)
  const set = (id: number, confirmed: boolean) =>
    setAppts(cur => cur.map(a => (a.appointmentId === id ? { ...a, confirmed } : a)))
  async function onToggle(id: number) {
    const before = appts.find(a => a.appointmentId === id)!.confirmed
    set(id, !before)
    try { await toggle(id, !before) } catch { set(id, before) } // revert only this row
  }
  // render unchanged
}
```

Also tell the user: show an inline message ("Could not confirm Ms Lee at 10:30, restored") rather than flipping silently, because a silent flip looks like a UI glitch.

```
state timeline (rows 1,2)         snapshot approach      per-row functional approach
click 1  -> N,N -> Y,N
click 2  -> Y,N -> Y,Y
req 1 fails                       restore (N,N)  WRONG    set row1 = N -> (N,Y)  RIGHT
```

One more edge: toggling the same row twice quickly sends two requests for one row. The second reads the optimistic value as `before`, which is correct for the intended end state, but if both fail, the reverts run in completion order and the row can end on the optimistic value the server never had. I reproduced it: the row starts N, two clicks send Y then N, both reject, and the row ends on Y while the server still has N. For such rows disable the control while its own request is pending, or serialize requests per row.

**Why the alternatives fail:**
- Refetch the whole list on any error: correct but discards the user's other unsaved optimistic changes, flickers 30 rows, and costs a request on every failure.
- Keep the snapshot but compare versions: works with a server version number, but is overkill when a per-field revert suffices.
- Remove optimism and wait for the server: always correct, but 400 ms per click feels slow for a toggle that fails rarely; the choice depends on how destructive a wrong display would be (confirming an appointment: optimistic; charging a card: not optimistic).

**Trade-offs:** Optimistic updates need explicit failure UX and per-item pending tracking, and they make state temporarily untrue. React 19's `useOptimistic` (from documentation) handles reverting to the true state automatically when the async action finishes, which is simpler for single actions, but you still need to think about concurrent actions.

**Common mistakes:**
- `setState(oldState)` in a catch: restoring a captured whole-object copy.
- Applying the server's response blindly when requests can return out of order (see 3.4).
- No visible failure message.

**Follow-up twist:** The server returns 409 "slot already taken" for a confirm. Is that a rollback too? Yes, but it needs a different message and often a refetch, because the true state changed on the server (someone else took the slot), not just your request. Distinguish validation conflicts (refetch plus explain) from transient failures (revert plus retry button).

</details>

---

### Scenario 3.8: 400 rows re-render on every keystroke

**Level:** Advanced
**Concepts:** context vs lifting state, context splitting, memo, render counts
**Time to attempt:** 20-40 min

**Situation**
The invoicing app has an `AppProvider` holding `{ query, setQuery, invoices }` in one context. The header has a search box that writes `query`; the main area lists 400 invoice rows that read `invoices` from the same context. Users report the search box lags (about 150 ms per keystroke on a mid-range laptop, measured by the team's own profiler; treat as approximate). The React profiler shows all 400 rows re-render for each keystroke, although the rows do not display the query. Simplified, with 5 rows:

```tsx
const items = ['a', 'b', 'c', 'd', 'e']   // stands in for the 400 invoices
const counts = { row: 0 }                 // render counter used by the tests
const AppCtx = createContext<{ query: string; setQuery: (q: string) => void; items: string[] }>(null!)
export function BadProvider({ children }: { children: ReactNode }) {
  const [query, setQuery] = useState('')
  return <AppCtx value={{ query, setQuery, items }}>{children}</AppCtx>
}
function BadRow({ label }: { label: string }) { useContext(AppCtx); counts.row++; return <li>{label}</li> }
export function BadList() { const { items } = useContext(AppCtx); return <ul>{items.map(i => <BadRow key={i} label={i} />)}</ul> }
export function BadSearchBox() { const { query, setQuery } = useContext(AppCtx); return <input aria-label="q" value={query} onChange={e => setQuery(e.target.value)} /> }
```

**Your task**
1. Explain why every row re-renders. Predict the row render count for 3 keystrokes with 5 rows.
2. Decide between: lifting state into a common parent and passing props, splitting the context, or an external store. Justify for this app.
3. Refactor so that typing re-renders only the search box, and say how you would prove it.

<details>
<summary>Hints (try first without opening)</summary>

- Does a context consumer re-render when part of the value it does not use changes?
- What is the identity of the object literal in `value={{ ... }}` on each render?
- Which values change at different frequencies? Group by that.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Context compares the provided value by identity. `{ query, setQuery, items }` is a new object on every provider render, and every typed character re-renders the provider, so every component that calls `useContext(AppCtx)` (list and each row) re-renders, even if it reads only `items`. Predicted count: 5 rows x 3 keystrokes = 15. Observed:

```
3.8 bad row renders for 3 keystrokes: 15
3.8 good row renders for 3 keystrokes: 0
```

(The 400-row app does 400 x keystrokes the same way.) Even memoizing the object with `useMemo` would still change on each keystroke because it contains `query`.

**Answer:** Split by how often values change, so consumers subscribe only to what they use, and memoize rows:

```tsx
const QueryCtx = createContext('')
const SetQueryCtx = createContext<(q: string) => void>(() => {})
const ItemsCtx = createContext<string[]>([])
export function Provider({ children }: { children: ReactNode }) {
  const [query, setQuery] = useState('')
  return (
    <ItemsCtx value={items}>
      <SetQueryCtx value={setQuery}>
        <QueryCtx value={query}>{children}</QueryCtx>
      </SetQueryCtx>
    </ItemsCtx>
  )
}
const Row = memo(function Row({ label }: { label: string }) { counts.row++; return <li>{label}</li> })
export function List() { const items = useContext(ItemsCtx); return <ul>{items.map(i => <Row key={i} label={i} />)}</ul> }
export function SearchBox() { const q = useContext(QueryCtx); const set = useContext(SetQueryCtx); return <input aria-label="q" value={q} onChange={e => set(e.target.value)} /> }
```

`children` is created by the parent of `Provider`, so when `Provider` re-renders because of its own state, `children` keeps its identity and React skips re-rendering it; only components that read `QueryCtx` update. Rows no longer read context at all (they get a prop), and `memo` stops them following their parent.

```
BEFORE                         AFTER
Provider(state: query)         Provider(state: query)
  value = {query,setQuery,     ItemsCtx --> List --> Row x400   (never re-renders on typing)
          items}               QueryCtx --> SearchBox            (re-renders)
   |-- SearchBox  (re-render)  SetQueryCtx (stable setter)
   |-- List       (re-render)
        |-- Row x400 (re-render, all)
```

Decision rule: lift state into the nearest common parent first (cheapest, no context), use context when many distant components need the same value and it changes rarely, split contexts when parts change at different speeds, and reach for an external store with selectors (see 3.10) when many components need different slices of frequently changing state. Here the query is only needed by the search box and the list filter, so an even simpler design is lifting `query` into the page component and passing `items` filtered by it; context is optional.

Prove it by counting renders, as above (a counter in the row, a test that types three characters), or with the React DevTools profiler's "why did this render" view (from documentation).

**Why the alternatives fail:**
- `useMemo` on the value object: the object still changes whenever `query` changes.
- `React.memo` on rows without splitting context: rows that call `useContext(AppCtx)` still re-render, because context updates bypass `memo`.
- Debouncing the input to 300 ms: reduces how often the lag happens, not the amount of wasted work per update.

**Trade-offs:** More providers and more hooks, a wider API surface (three contexts instead of one), and `memo` adds comparison cost that only pays off for rows that are expensive or numerous.

**Common mistakes:**
- Putting everything in one "AppContext" because it is convenient.
- Passing an inline object or function as the context value.
- Expecting `memo` to block context updates.

**Follow-up twist:** The row must show a highlight when it matches the query. Now rows depend on `query`. How do you avoid 400 re-renders? Compute the matching set once in the list (filter the items), pass `isMatch` as a prop to a memoized row so only rows whose boolean actually flipped re-render, or let the filtering shrink the list to fewer rows.

</details>

---

### Scenario 3.9: Same URL, three requests

**Level:** Advanced
**Concepts:** caching, in-flight deduplication, staleness, invalidation, not caching failures
**Time to attempt:** 20-40 min

**Situation**
On the bookstore book page, three independent components (the header summary, the price box and the "recently viewed" strip) each call `GET /books/42` on mount: three identical requests per page view, about 40 ms each on the local network. With about 25,000 page views a day (approximate figure for planning), that is 75,000 requests instead of 25,000. The first attempt, "fetch once at the app root and put it in context", caused trouble: after an admin edits the price, customers keep seeing the old price until they reload, and one failed request left the page broken because the failure was remembered.

**Your task**
1. List the four behaviours a request cache must have for this page (concurrent duplicates, freshness window, invalidation after mutation, failures).
2. Decide on a freshness window for book details and a way to invalidate after the price edit. Justify.
3. Write a small cache (key to promise) that has these behaviours, then say whether you would write it yourself or adopt a data library, and why.

<details>
<summary>Hints (try first without opening)</summary>

- Store the promise, not only the value; what happens to a second caller while the first is still pending?
- When does an entry become stale? Whose job is it to remove it after an edit?
- If the stored promise rejects and stays in the map, what do later callers get?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Four required behaviours:
1. In-flight deduplication: same key while pending shares one promise.
2. Freshness (TTL): within N ms reuse the result, afterwards refetch.
3. Invalidation: a successful mutation removes affected keys (by prefix) so the next read refetches.
4. Never cache failures: a rejected entry is removed so a retry actually retries.

**Answer:** A minimal promise cache, injectable clock for tests:

```ts
type Entry<T> = { promise: Promise<T>; at: number; settled: boolean }
export function createCache(ttlMs: number, now: () => number = Date.now) {
  const map = new Map<string, Entry<unknown>>()
  return {
    get<T>(key: string, fetcher: () => Promise<T>): Promise<T> {
      const hit = map.get(key) as Entry<T> | undefined
      if (hit && (!hit.settled || now() - hit.at < ttlMs)) return hit.promise // dedupe in-flight + fresh
      const entry: Entry<T> = { promise: undefined as never, at: now(), settled: false }
      entry.promise = fetcher().then(
        v => { entry.settled = true; entry.at = now(); return v },
        e => { if (map.get(key) === entry) map.delete(key); throw e }, // never cache failures
      )
      map.set(key, entry)
      return entry.promise
    },
    invalidate(prefix: string) { for (const k of [...map.keys()]) if (k.startsWith(prefix)) map.delete(k) },
  }
}
```

Observed with a fake clock (ttl 1000 ms):

```
3.9 two concurrent gets -> fetches: 1
3.9 at 500ms fresh -> fetches: 1
3.9 at 1500ms stale -> fetches: 2
3.9 after invalidate -> fetches: 3
3.9 first: boom
3.9 retry: ok calls 2
```

Arithmetic for the saving: 3 requests x 25,000 = 75,000 down to 25,000 (one per page view), and with a 30 s freshness window repeat visits to the same book within 30 s cost nothing. TTL decision: book details change rarely, so 30 s is a reasonable default (the price box can tolerate being 30 s old; the checkout page must re-validate the price on the server anyway). After the admin edit, call `cache.invalidate('/books/42')` (prefix `'/books'` also clears list pages that show the price), so the same browser sees the new price immediately; other browsers see it within the TTL.

```
caller A --get(k)--> miss --> fetch --> [entry: pending promise] ---+--> resolve
caller B --get(k)--> hit (shares pending promise) ------------------+
caller C --get(k) at +500ms --> hit (fresh) ; at +1500ms --> stale --> refetch
mutation --> invalidate(prefix) --> next get is a miss
fetch rejects --> entry deleted --> next get retries
```

Decision: for a real app adopt a maintained data library (for example TanStack Query or SWR; from documentation they provide deduplication, stale-while-revalidate, retries, window-focus refetch, devtools, garbage collection). Write your own only for a tiny app or to learn; the hard parts left out here are cache size limits, request cancellation, refetch on focus, subscribing components to updates, and typing keys.

**Why the alternatives fail:**
- Fetch at the root and use context: ties data to one place, no freshness window, and every consumer re-renders on any change (3.8).
- A module-level `let data` forever: never refreshes, and tests leak state into each other.
- Caching the resolved value instead of the promise: two components mounting in the same tick both miss and both fetch.

**Trade-offs:** Users may see data up to the TTL old; invalidation by prefix is coarse; per-user data needs the user id in the key, otherwise a logout/login can show the previous user's data.

**Common mistakes:**
- Forgetting to put every input that changes the response (user id, language, query params) in the key.
- Caching a rejected promise.
- Treating the cache as the source of truth for forms being edited (see 3.3).

**Follow-up twist:** After the edit, the user sees the old price for one frame and then the new one. How do you improve it? Serve stale data while revalidating (show cached value instantly, refetch in the background, then update), or write the saved response into the cache directly after the mutation so no refetch flicker occurs.

</details>

---

### Scenario 3.10: The badge that crashed the page

**Level:** Expert
**Concepts:** useSyncExternalStore, snapshot stability, store vs context, predicting behaviour
**Time to attempt:** 20-40 min

**Situation**
The bookstore's shopping cart lives outside React in a small store module, because a non-React checkout widget also reads it. A developer subscribes the header badge with `useSyncExternalStore` and wants the badge to rerender only when the item count changes, not when other cart fields change:

```tsx
let cart = { items: ['a'], count: 1 }
const listeners = new Set<() => void>()
export const store = {
  subscribe(l: () => void) { listeners.add(l); return () => { listeners.delete(l) } },
  add(i: string) { cart = { items: [...cart.items, i], count: cart.count + 1 }; listeners.forEach(l => l()) },
  getRaw: () => cart,
}
export function BadBadge() {
  const n = useSyncExternalStore(store.subscribe, () => ({ n: store.getRaw().count }))
  return <span>{n.n}</span>
}
```

The page white-screens as soon as `BadBadge` mounts, even though nothing was added.

**Your task**
1. Predict what React does when `BadBadge` mounts and why. Name the error you expect.
2. Fix the badge so it re-renders only when `count` changes.
3. Decide: should this cart live in a store read with `useSyncExternalStore`, in context, or in lifted state? Justify given the non-React widget.

<details>
<summary>Hints (try first without opening)</summary>

- React calls `getSnapshot` more than once per render and compares results with `Object.is`.
- What does `() => ({ n: ... })` return each time it is called?
- Which values are safe to return as a snapshot?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `useSyncExternalStore` requires `getSnapshot` to return the same value when the store has not changed. The arrow function builds a new object on every call, so `Object.is(prev, next)` is always false, React concludes the store changes constantly and loops. Observed:

```
console.error: The result of getSnapshot should be cached to avoid an infinite loop
3.10 bad throws: Maximum update depth exceeded. This can happen when a component repeatedly calls setState inside componentWillUpdate or componentDidUpdate. ...
3.10 good badge: 2          (after store.add('b'))
```

**Answer:** Return a primitive (or an already-stable reference) from `getSnapshot`:

```tsx
export function Badge() {
  const n = useSyncExternalStore(store.subscribe, () => store.getRaw().count)
  return <span data-testid="b">{n}</span>
}
```

A number compares equal by value, so the component re-renders only when `count` actually changes; with `items` changing but `count` unchanged, no re-render. If you need a selected object, compute it when the store changes (inside `add`), store it as part of the snapshot, and return that same reference from `getSnapshot`. Libraries with selectors (from documentation, for example Zustand's `useStore(selector)`) implement this memoization for you.

Decision: keep the cart in an external store read with `useSyncExternalStore`. The non-React widget needs to read and write without a React tree, and React's own hook gives tear-free reads under concurrent rendering (every component in one render pass sees the same snapshot). Context would force the widget to live inside the provider, and re-renders all consumers on every change (3.8). Lifted state only works inside one React tree. If only React components used the cart and it changed rarely, context or lifted state would be simpler, and you should prefer it.

```
store (outside React)  <---- widget (plain JS) reads/writes
    |  subscribe / getSnapshot (stable!)
    v
 Badge (reads count)      CartList (reads items)   <- each rerenders only for its own slice
```

**Why the alternatives fail:**
- `useState` + a manual subscription in `useEffect`: works but can show inconsistent values between components during concurrent rendering and misses changes between render and effect.
- Returning `JSON.stringify(...)` from `getSnapshot`: stable by value, but wasteful and hides the real problem.
- Putting the store object itself in context so React "sees" it: React will not re-render on store changes without a subscription.

**Trade-offs:** You own immutability discipline (always replace the snapshot object on change, never mutate it in place), and server rendering needs a `getServerSnapshot`; devtools and middleware are not included.

**Common mistakes:**
- Creating new objects or arrays in `getSnapshot`.
- Mutating the store object in place and notifying listeners: snapshot reference is unchanged, so React skips the update.
- Subscribing with a new function each render, causing resubscription on every render (define `subscribe` once, as above).

**Follow-up twist:** You need `useCartTotal()` that returns `{ count, subtotal }` as an object. How do you avoid the loop? Keep a cached derived object: recompute it in the store only when the cart changes (inside `add`) and return that same reference until the next change.

</details>

---

### Scenario 3.11: Suspense pager that never finishes

**Level:** Expert
**Concepts:** use, Suspense, promise identity, useTransition, keeping old UI during transitions
**Time to attempt:** 20-40 min

**Situation**
A team moves the library catalog to React 19 data loading: a `Rows` component calls `use(promise)` inside `<Suspense>`. Their first attempt creates the promise inside the component:

```tsx
function Rows() {
  const v = use(new Promise<string>(r => setTimeout(() => r('data'), 1)))
  return <p>{v}</p>
}
```

On screen: "Loading..." forever, while the network panel shows a new request about every few milliseconds. After they cache the promise by page number, clicking "Next page" replaces the whole table with "Loading..." for the 400 ms the next page takes, and the designers want the old page to stay visible while the next one loads.

**Your task**
1. Explain why the first version never leaves the fallback.
2. Fix it by creating the promise outside render (or caching it by key) and predict what the user sees on "Next" without and with `startTransition`.
3. Decide: Suspense with `use`, or a hook that returns `{ data, loading, error }`. Justify, including how errors are handled.

<details>
<summary>Hints (try first without opening)</summary>

- When a component suspends, React throws away its work and re-renders it later. Is the promise it used the same one the second time?
- Which promise identity does `use` need to see on every render of the same logical data?
- A transition marks an update as non-urgent: what does React show while that update is suspended?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** On each attempt the component creates a brand new promise, suspends on it, and is retried when it resolves, at which point it creates yet another new promise and suspends again. Each attempt creates a new request, so the data never "lands". In my test (the promise resolves after 1 ms, 600 ms observed) the component rendered 5 times, was still showing the fallback, and each render started a new promise:

```
3.11 bad: render calls (capped at 30): 5 | text: Loading...
```

(The exact number of attempts depends on timing; the point is it never settles. From documentation: `use` needs a promise created outside render or cached, as created-in-render promises are re-created on every render.)

**Answer:** Cache the promise by key outside the component body (a module or per-feature map, invalidated as in 3.9), and trigger page changes in a transition:

```tsx
const cacheMap = new Map<number, Promise<string[]>>()
function getPage(page: number, f: Fetch) {
  let p = cacheMap.get(page)
  if (!p) { p = f(page); cacheMap.set(page, p) }
  return p
}
function Rows({ promise }: { promise: Promise<string[]> }) {
  const rows = use(promise)
  return <p data-testid="rows">{rows.join(',')}</p>
}
export function Pager({ f }: { f: Fetch }) {
  const [page, setPage] = useState(1)
  const [pending, start] = useTransition()
  return (
    <div>
      <button onClick={() => start(() => setPage(p => p + 1))}>next</button>
      <span data-testid="pending">{pending ? 'pending' : 'idle'}</span>
      <Suspense fallback={<p data-testid="fb">Loading...</p>}>
        <Rows promise={getPage(page, f)} />
      </Suspense>
    </div>
  )
}
```

Observed on clicking "next" while page 2 is pending:

```
3.11 transition=false while page 2 loads: rows= (none) fallback= true idle
3.11 transition=true  while page 2 loads: rows= p1a,p1b fallback= false pending
3.11 after resolve: p2a  fetches 2
```

Without a transition the already-revealed content is replaced by the fallback. With `startTransition`, React keeps the old page visible and `pending` is true, which you use to dim it. Each page was fetched exactly once.

Decision: Suspense with `use` is a good fit when you have a cache layer that guarantees promise identity (data library or router loader) and you want loading UI declared by boundaries, with error boundaries for failures (a rejected promise thrown into an error boundary shows its fallback; place one near the Suspense boundary so a failed page does not blank the app). A plain `{ data, loading, error }` hook is simpler for one-off fetches and gives per-component control of states, but repeats the loading/error handling at every call site (3.1) and needs its own race handling (3.4). Pick Suspense when the app already has a cache and layout skeletons; pick the hook for a small app.

```
click Next -> startTransition(setPage(2))
   React renders page 2 in the background
   Rows(page 2) suspends -> React keeps showing Rows(page 1), pending = true
   promise resolves -> React commits page 2, pending = false
(no transition: Suspense boundary shows fallback immediately)
```

**Why the alternatives fail:**
- `useMemo(() => fetch(...), [page])` inside the suspending component: memo state is thrown away when the component suspends before mount, so the identity problem returns.
- Moving state to a spinner flag outside Suspense: duplicates what the boundary already knows.
- Making the Suspense `key={page}` so it re-mounts: that resets the boundary and always shows the fallback, the opposite of keeping old UI.

**Trade-offs:** You must own cache lifetime (otherwise a module-level map grows and never refetches), errors need error boundaries, and first-load uses the fallback, so a skeleton must exist.

**Common mistakes:**
- Creating the promise in render, in `useEffect` setState, or in a handler that re-runs.
- Awaiting `act` incorrectly in tests, so a suspended click looks like it did nothing (wrap interactions that suspend in `await act(async () => ...)`).
- Expecting transitions to avoid the fallback on the very first load: they do not; there is no old UI to keep.

**Follow-up twist:** The user presses Next five times quickly. What happens to the four intermediate pages? Each call to `setPage` inside a transition is a separate non-urgent update; React may skip committing intermediate pages, but `getPage` runs during render, so the cache has already started a fetch for every page React began to render (not tested here; the exact set depends on timing). Cancel or avoid by debouncing, or accept them as warm cache.

</details>

---

### Scenario 3.12: Five requests, five token refreshes

**Level:** Expert
**Concepts:** single-flight refresh, shared promises, 401 handling, retry once
**Time to attempt:** 20-40 min

**Situation**
Your ticketing dashboard fires about 5 API calls on load. The access token lasts 15 minutes. When a user returns after lunch, all five calls get HTTP 401 at about the same moment, and the client retries each by calling the refresh endpoint. The auth server uses refresh-token rotation: each refresh token works exactly once, and reusing an old one revokes the whole session. Result: 4 of the 5 refreshes use an already-rotated token, the server treats it as theft, and the user is logged out. Support sees forced logouts after some lunch returns, about 2 per 100 (approximate; the server's reuse detection does not trip every time). The retry code:

```ts
async bad() {
  let r = await opts.send(token)
  if (r.status === 401) { token = await opts.refresh(); r = await opts.send(token) }
  return r
}
```

**Your task**
1. Explain how five parallel 401s cause five refreshes, and why rotation turns that into a logout.
2. Decide on a design and write it: where does the shared state live and what exactly is shared?
3. List what must be true afterwards about retries (how many, for which requests) and what happens if the refresh itself fails.

<details>
<summary>Hints (try first without opening)</summary>

- Five independent async functions each decide to refresh. What do they have in common that they could share?
- Share a promise, not a boolean flag. Why is a flag harder?
- When should the shared promise be cleared?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The five requests run concurrently (about the same time, for example 5 parallel calls on load), each sees 401 independently, and each calls `refresh()`. With rotation only the first refresh token is valid; the other four present a used token. The server cannot tell a race from theft, so it revokes the session. Observed with a fake `send` (401 if token is `old`) and a counting `refresh`:

```
3.12 bad refresh calls: 5 statuses: 200,200,200,200,200
3.12 good refresh calls: 1 statuses: 200,200,200,200,200
```

The test's refresh endpoint did not revoke anything, but with rotation the four extra calls are the logout.

**Answer:** Single-flight: the first caller starts the refresh and stores the promise; the others await the same promise; when it settles the slot is cleared.

```ts
let token = 'old'
let refreshing: Promise<string> | null = null
const refreshOnce = () =>
  (refreshing ??= opts.refresh().then(t => (token = t)).finally(() => { refreshing = null }))

async function good() {
  const used = token                       // the token this request was sent with
  let r = await opts.send(used)
  if (r.status === 401) {
    if (token === used) await refreshOnce() // else someone already refreshed: just retry
    r = await opts.send(token)
  }
  return r
}
```

```
req1 --401--> refreshOnce() -> starts refresh --+
req2 --401--> refreshOnce() -> same promise ----+--> token = new --> each retries ONCE
req3 --401--> refreshOnce() -> same promise ----+
req4,5 same
(refresh rejects) -> all waiting callers reject -> app signs out once
```

Rules to keep true:
- Each request retries at most once after a refresh; a second 401 means the user must sign in again, never loop.
- If the refresh fails, every waiter receives the same failure and the app clears the session once (do not let each caller redirect to login).
- Requests that start while a refresh is running should wait for it rather than send the expired token. Add `if (refreshing) await refreshing` before sending.
- Compare the token the request was sent with against the current one before refreshing. Without that check, a 401 that arrives after the refresh finished (a slow request sent with the old token) starts a second refresh. I reproduced it with responses that arrive in separate timer ticks: the plain `refreshOnce()` version made 5 refresh calls, the version with the `used` check made 1.
- The shared promise lives in the API client module, not in a component, because components unmount and come in multiples.

**Why the alternatives fail:**
- A boolean `isRefreshing` flag: the second caller sees `true` but has nothing to await, so you add polling or a callback queue; a shared promise is the queue.
- Refreshing on a timer before expiry: reduces the chance but does not remove it (tabs sleep, clocks drift), and two tabs can still race; keep the single-flight as the safety net.
- Serializing all API calls: removes the race by removing parallelism (five requests become five sequential round trips).

**Trade-offs:** The module-level promise is per tab; with two tabs open, both can refresh at once. From documentation of many auth setups, rotation servers allow a short reuse grace period, or you coordinate tabs with the Web Locks API or a BroadcastChannel; verify in a real browser, as this test only covers one tab.

**Common mistakes:**
- Clearing the shared promise before awaiting callers have read the new token.
- Retrying in a loop on repeated 401.
- Putting the token in React state so every request closure reads a stale copy (read it from the client module at send time).

**Follow-up twist:** A POST that creates an order got 401 and is retried after the refresh. Could it create two orders? Only if the first attempt reached the server before the 401, which a rejected-for-auth request normally has not. But a timeout or network failure is different: the first attempt may have succeeded. Send an idempotency key with mutations so a retry is safe.

</details>

---

**Topic 3 summary: patterns to remember**
- Model a request as one status union (loading, error, success), and treat empty as a kind of success, never as a default value.
- Every async effect needs a way to ignore stale results: an `ignore` flag for correctness, plus AbortController to save work; filter `AbortError` out of error handling.
- StrictMode runs effects twice only in development; make effects symmetrical instead of guarding them with a ref.
- Do not copy server data into state; store ids and derive the rest in render. Each piece of state has one owner (server cache, URL, component, or an external store).
- Reset position (page, cursor) in the same handler that changes the filter, and keep the previous rows visible while the next page loads.
- Optimistic updates revert only what they changed, using functional updates, and always tell the user when a revert happens.
- A context value is compared by identity: split contexts by change frequency and avoid inline value objects; use an external store with stable snapshots for hot, shared state.
- Cache the promise (not just the value), dedupe in-flight requests, set a freshness window, invalidate after mutations, and never cache failures; share one in-flight promise for operations like token refresh.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Build loading, error and empty states with a status union | [ ] | [ ] |
| Fix races with ignore flags, AbortController and correct reset of pagination | [ ] | [ ] |
| Write optimistic updates and choose context, lifted state or an external store | [ ] | [ ] |
| Design a request cache, Suspense/`use` loading and single-flight refresh | [ ] | [ ] |


---

## Topic 4: Forms and validation

> **What this topic trains:** building forms that stay correct under real use: choosing controlled or uncontrolled inputs, deciding when to show errors, mapping server validation errors onto fields, surviving double submits and slow networks, handling files and dynamic rows, and making errors usable with a keyboard and a screen reader.

*Verified with React 19.3.1, TypeScript 7.0.2, Vitest 5.1.2, React Testing Library 16.3.3, jsdom 31.0.1. Every code block below was type-checked with `tsc --noEmit` and exercised by a Vitest test; observed outputs are quoted where they teach. Statements about real browsers (focus behaviour, screen reader speech, network timing) are from documentation and are labelled as such.*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Explain the difference between controlled and uncontrolled inputs and pick one for a given form.
- [ ] Predict what `FormData` contains (checkboxes, disabled fields, numbers, repeated names).
- [ ] Choose a validation timing (change, blur, submit) and implement the "touched" pattern.
- [ ] Map server validation errors (field keys, nested keys, model-level errors) onto form fields without dropping any.
- [ ] Prevent double submits with a synchronous guard and an idempotency key.
- [ ] Render dynamic rows with stable keys so DOM state and React state never drift apart.
- [ ] Validate and upload files safely (size, type, content check, multipart header, object URL cleanup).
- [ ] Wire error messages to inputs with `aria-invalid`, `aria-describedby` and focus management.
- [ ] Use React 19 form actions (`useActionState`) and know that uncontrolled fields are reset after an action.
- [ ] Handle async validation races and multi-step forms where the server rejects a field on an earlier step.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 4.1 | The newsletter box that will not type | Beginner | controlled input, value without onChange, uncontrolled alternative |
| 4.2 | What does the form actually send? | Beginner | FormData, checkboxes, disabled fields, getAll |
| 4.3 | When should the error appear? | Beginner | validation timing, touched state, submit attempt |
| 4.4 | The server said no, the screen said nothing | Intermediate | ProblemDetails-style errors, key casing, nested keys, form-level errors |
| 4.5 | Duplicate orders despite a disabled button | Intermediate | double submit, ref guard, idempotency key |
| 4.6 | The invoice row that kept the wrong text | Intermediate | dynamic fields, keys, uncontrolled inputs |
| 4.7 | Cover image upload | Advanced | file validation, multipart header, object URLs, upload strategy |
| 4.8 | Errors only a mouse user can see | Advanced | aria-invalid, aria-describedby, live region, focus first error |
| 4.9 | Form actions wipe what the user typed | Advanced | useActionState, form reset, defaultValue, pending state |
| 4.10 | The username check that lies | Expert | async validation, race, debounce, stale responses |
| 4.11 | A 200-field form that lags | Expert | re-render cost, memo, stable handlers, uncontrolled at scale |
| 4.12 | Wizard rejected on step 1 while the user is on step 3 | Expert | multi-step state ownership, server errors to steps, orphan errors |

---

### Scenario 4.1: The newsletter box that will not type

**Level:** Beginner
**Concepts:** controlled input, `value` without `onChange`, uncontrolled input with a ref
**Time to attempt:** 5-10 min

**Situation**
You maintain an online bookstore. A teammate adds an email box to the footer and reports that "the field is frozen: I click, type `ada@x.io`, and nothing appears." The browser console prints a warning on the first render. The page also has a preview line that should echo what the user typed. The component is 12 lines long and was copied from another form.

```tsx
export function SignupBuggy() {
  const [email, setEmail] = useState("");
  return (
    <form>
      <label>
        Email
        <input value={email} />
      </label>
      <p>Typed: {email}</p>
    </form>
  );
}
```

**Your task**
1. Explain why the input does not change and what React is doing with the `value` prop.
2. Fix it as a controlled input.
3. DECIDE: the footer form only needs the value when the user presses "Join" (no live preview, no validation while typing). Would you keep it controlled? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A controlled input shows exactly what React state says, on every render.
- Typing fires an event; who updates the state?
- If you only need the value at one moment, ask whether you need to re-render on each key.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `value={email}` tells React "this input always displays `email`". When the user types, the browser changes the DOM value and fires `input`; React then re-renders and resets the DOM to `email`, which is still `""` because nothing calls `setEmail`. The input is effectively read-only. In the test, after typing `ada@x.io` the value was `""` and React logged: `You provided a value prop to a form field without an onChange handler. This will render a read-only field...`

**Answer:** controlled fix, plus the uncontrolled variant for question 3.

```tsx
export function SignupControlled() {
  const [email, setEmail] = useState("");
  return (
    <form>
      <label>
        Email
        <input value={email} onChange={(e) => setEmail(e.target.value)} />
      </label>
      <p>Typed: {email}</p>
    </form>
  );
}

export function SignupUncontrolled({ onSend }: { onSend: (email: string) => void }) {
  const ref = useRef<HTMLInputElement>(null);
  return (
    <form onSubmit={(e) => { e.preventDefault(); onSend(ref.current?.value ?? ""); }}>
      <label>
        Email
        <input ref={ref} defaultValue="" />
      </label>
      <button>Join</button>
    </form>
  );
}
```

Both versions passed their tests (typed text appears in the preview; `onSend` receives `ada@x.io`). For question 3, use the uncontrolled version: there is no preview, no live validation and no dependent field, so state would only cause a re-render per keystroke for nothing. Choose controlled the moment something else on screen must react to each keystroke (live preview, input masking, disabling the button, dependent fields).

**Why the alternatives fail:**
- Replacing `value` with `defaultValue` while keeping the preview line: the input types, but `email` state never updates, so the preview stays empty.
- Adding `readOnly` to silence the warning: hides the symptom and makes the field truly read-only.
- Copying the DOM value into state in a `useEffect`: extra renders and a lag; `onChange` is the right hook.

**Trade-offs:** controlled gives one source of truth and instant derived UI, at the cost of a render per keystroke and more code per field. Uncontrolled is cheaper and closer to plain HTML, but the value is invisible to React until you read it.

**Common mistakes:**
- Setting `value={undefined}` initially, then a string later: React warns about switching from uncontrolled to controlled. Start with `""`.
- Using `defaultValue` and expecting later state changes to update the box.
- Forgetting `e.preventDefault()` in an uncontrolled `onSubmit`, which reloads the page.

**Follow-up twist:** the form must also be pre-filled from a saved profile that loads after mount. What changes? Answer: with a controlled input, set the state when the data arrives and the box updates. With an uncontrolled input, `defaultValue` only applies on first mount, so either render the form after the data is loaded or give it a `key` tied to the profile id so it remounts.

</details>

---

### Scenario 4.2: What does the form actually send?

**Level:** Beginner
**Concepts:** `FormData`, `Object.fromEntries`, unchecked checkboxes, disabled inputs, repeated names
**Time to attempt:** 5-10 min

**Situation**
In a bookstore account page you write an uncontrolled "Preferences" form and send whatever `FormData` contains to the API. QA reports that unchecking "gifts" and "newsletter" sometimes leaves the server with stale settings, and that the genre list always has one genre. You decide to reason about the payload before testing.

```tsx
function handle(e: FormEvent<HTMLFormElement>) {
  e.preventDefault();
  const fd = new FormData(e.currentTarget);
  onSave({ flat: Object.fromEntries(fd), genres: fd.getAll("genre") });
}
// inside the form:
<input name="name" defaultValue="Ada" />
<input type="number" name="qty" defaultValue={2} />
<input type="checkbox" name="news" defaultChecked />
<input type="checkbox" name="gifts" />
<select name="format" defaultValue="epub">...pdf / epub...</select>
<input name="coupon" disabled defaultValue="SAVE10" />
<input type="checkbox" name="genre" value="sf" defaultChecked />
<input type="checkbox" name="genre" value="history" defaultChecked />
```

**Your task**
1. Predict the exact value of `flat` and `genres` when the user clicks Save without touching anything.
2. Explain why unchecking "gifts" can leave stale server data, and fix the payload logic.
3. DECIDE: should `qty` be sent as the string the form gives you or converted? Where do you convert and why?

<details>
<summary>Hints (try first without opening)</summary>

- Which controls does the browser include when building form data: all of them, or only some?
- What is the type of every value in `FormData`?
- `Object.fromEntries` builds an object: what happens to keys that appear twice?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `FormData` follows HTML form submission rules: it includes only successful controls. Unchecked checkboxes and disabled controls are omitted; checked checkboxes without a `value` attribute send the string `on`; every value is a string (or a `File`). `Object.fromEntries` keeps only the last value for a repeated key, while `getAll` returns all of them.

**Answer:** observed output from the test:

```
{"flat":{"name":"Ada","qty":"2","news":"on","format":"epub","genre":"history"},"genres":["sf","history"]}
```

- `gifts` is absent (not `false`), and `coupon` (disabled) is absent.
- `qty` is the string `"2"`.
- `flat.genre` is `"history"`: the first `genre` was overwritten.

Stale data happens when the server treats a missing key as "leave unchanged". Convert explicitly:

```ts
const fd = new FormData(form);
const payload = {
  name: String(fd.get("name") ?? ""),
  qty: Number(fd.get("qty")),          // validate: Number.isInteger and >= 1
  news: fd.has("news"),                // true / false, always present
  gifts: fd.has("gifts"),
  genres: fd.getAll("genre").map(String),
};
```

Convert at the form boundary (one function that turns `FormData` into a typed DTO), so the rest of the app never sees `"on"` or numeric strings. Also validate the number there: an empty field gives `Number("")` which is `0`, and a bad one gives `NaN`.

**Why the alternatives fail:**
- Sending `flat` as-is: loses unchecked boxes and collapses repeated names.
- Converting later in the API layer: the type information is lost, every caller must remember to convert.
- Using `valueAsNumber` only: fine for `type="number"` inputs, but empty gives `NaN` and it does not help with checkboxes.

**Trade-offs:** an explicit mapping function is more code than `Object.fromEntries`, but it is the one place that documents the wire format and is trivial to unit test.

**Common mistakes:**
- Assuming `fd.get("news")` is a boolean.
- Using a disabled field to hold a value you still need to send (use `readOnly` or a hidden input).
- Forgetting that `fd.get` can return a `File`, so `String(...)` or a type check is needed.

**Follow-up twist:** the form contains a `<input type="file" name="avatar">` that the user left empty. What does `fd.get("avatar")` return? Answer: a `File` object with `name` equal to `""` and size `0`, not `null` (observed in jsdom; real browsers follow the same HTML rule, from documentation), so check the size before treating it as an upload.

</details>

---

### Scenario 4.3: When should the error appear?

**Level:** Beginner
**Concepts:** validation timing, `touched` state, submit attempt, error clearing
**Time to attempt:** 10-20 min

**Situation**
The bookstore signup form has an email and a password (minimum 8 characters). Version 1 shows errors as the user types; analytics show 31% of visitors see "Enter a valid email" after pressing the first letter and 9% abandon at that field. Version 2 validates only on submit and support receives tickets from people who typed a bad email, scrolled down, filled everything and then had to hunt for the error. Product asks you to design the timing and to implement it in a small component.

```
Typing "ada@x.io"          a  ad  ada  ada@  ada@x  ada@x.  ada@x.io
Valid? (regex)             no  no  no   no    no    no      yes

Show-on-change (v1)        ERR ERR ERR  ERR   ERR   ERR     ok     <- shouts at the user
Show-on-submit (v2)        .   .   .    .     .     .       .   [Submit] -> ERR (late)
Touched pattern            .   .   .    .     .     .       .   blur -> ERR if still invalid
                                                                clears the moment it becomes valid
```

**Your task**
1. DECIDE: which timing do you choose for text fields, and which rule do you apply for clearing an error once it is shown? Justify with the two complaints above.
2. List what state you need beyond the field values.
3. Implement it for two fields.

<details>
<summary>Hints (try first without opening)</summary>

- A field has three moments: while typing, when leaving, and when the form is submitted.
- Showing an error is a different decision from computing validity.
- Pressing Submit should reveal errors on fields the user never visited.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** compute validity continuously (cheap, pure function of the values), but decide separately whether to display each error. Punish late, reward early: show an error only after the field is "touched" (blurred) or after a submit attempt, and hide it as soon as the value becomes valid. This answers both complaints: no shouting at the first letter, and no hunt after submit.

**Answer:** state beyond the values is `touched` per field (set on blur, set to all fields on submit).

```tsx
export function validate(v: Values) {
  const e: Partial<Record<keyof Values, string>> = {};
  if (!/^\S+@\S+\.\S+$/.test(v.email)) e.email = "Enter a valid email";
  if (v.password.length < 8) e.password = "Use at least 8 characters";
  return e;
}

// inside the component
const [values, setValues] = useState<Values>({ email: "", password: "" });
const [touched, setTouched] = useState<Record<string, boolean>>({});
const errors = validate(values);                       // derived, not stored
const show = (k: keyof Values) => (touched[k] ? errors[k] : undefined);

// input: onChange={(e) => setValues({ ...values, [k]: e.target.value })}
//        onBlur={() => setTouched((t) => ({ ...t, [k]: true }))}
// form:  onSubmit -> setTouched({ email: true, password: true }); block if Object.keys(errors).length
```

The test typed `ada@` (no alert), tabbed away (alert "Enter a valid email"), typed `x.io` (alert gone while typing), and clicked Create account (exactly one alert left, the password one, and `onValid` was not called). Note that `errors` is derived on each render and never stored in state, so it cannot go stale.

**Why the alternatives fail:**
- Validate on every change and display immediately: the user is told they are wrong before they could have been right.
- Validate only on submit: the feedback arrives far from the cause, and the user may re-submit several times.
- Store `errors` in state and update it in handlers: you must remember to recompute in every handler; derived values never drift.

**Trade-offs:** touched state is extra bookkeeping. For rules that cannot be fixed by typing more (for example "passwords match" across two fields) show the error on blur of the second field. For a password strength meter, live feedback on change is appropriate because it guides instead of blames.

**Common mistakes:**
- Marking a field touched on focus instead of blur.
- Not marking all fields touched on submit, so the first invalid field the user never visited stays silent.
- Using the browser's built-in validation bubbles together with custom messages (add `noValidate` to the form when you render your own).

**Follow-up twist:** a field is valid on blur, then the user returns and makes it invalid again. When should the error show? Answer: with the code above it shows at once, because `touched` stays true and `show` reads the derived error on every keystroke, so the user is told when the value turns invalid. If you prefer to wait until the next blur, keep a separate "error visible" flag that is set on blur and cleared when the value becomes valid.

</details>

---

### Scenario 4.4: The server said no, the screen said nothing

**Level:** Intermediate
**Concepts:** server validation errors, key casing, nested keys, model-level errors, never dropping an error
**Time to attempt:** 10-20 min

**Situation**
The ticketing checkout posts to an API that returns HTTP 400 with an error body in the problem-details style. A support ticket says "I click Pay, the spinner stops, nothing happens". The log shows the API answered:

```json
{
  "title": "One or more validation errors occurred.",
  "errors": {
    "Email": ["Email already registered"],
    "address.Postcode": ["Invalid postcode"],
    "Coupon": ["Coupon expired"],
    "": ["Seats are no longer held for you"]
  }
}
```

The form fields are named `email`, `postcode` and `name` and the component renders `errors[field]` below each input. The submit handler does `setErrors(body.errors)`. Server frameworks differ in key casing and nesting; this API uses property-style names with dots for nesting and an empty key for model-level problems.

```
body.errors keys:   "Email"   "address.Postcode"   "Coupon"   ""
form fields:        email     postcode              (none)    (none)
errors["email"] ->  undefined  -> nothing rendered, nothing logged
```

**Your task**
1. Explain exactly why nothing appears, per key.
2. Design a mapping function with a typed result: field errors and form-level errors. Decide how to treat keys that match no field.
3. DECIDE: should the mapping live in the component, in the API client, or in a shared helper? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Compare each server key with each field name, character by character.
- Which of the four keys can never match a field? What should happen to them?
- Who else needs this logic: just this form?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `errors["email"]` is `undefined` because the key is `"Email"`: lookups are case-sensitive. `"address.Postcode"` is a path, not a field name. `"Coupon"` has no input on this form, and `""` is a model-level error. Four errors arrive and zero are displayed; the form is "invalid" but gives no feedback, which looks like a dead button.

**Answer:** normalise keys (take the last path segment, compare case-insensitively), and route everything that does not match a field into a form-level list so no error is ever silently dropped.

```ts
export type ProblemDetails = { title?: string; detail?: string; errors?: Record<string, string[]> };
export type MappedErrors<F extends string> = {
  fieldErrors: Partial<Record<F, string>>;
  formErrors: string[];
};

export function mapServerErrors<F extends string>(pd: ProblemDetails, fields: readonly F[]): MappedErrors<F> {
  const byLower = new Map<string, F>(fields.map((f) => [f.toLowerCase(), f]));
  const fieldErrors: Partial<Record<F, string>> = {};
  const formErrors: string[] = [];
  for (const [key, messages] of Object.entries(pd.errors ?? {})) {
    const leaf = key.split(".").pop() ?? "";
    const field = byLower.get(leaf.toLowerCase());
    if (field && !fieldErrors[field]) fieldErrors[field] = messages[0];
    else formErrors.push(...messages);
  }
  if (!pd.errors && (pd.detail ?? pd.title)) formErrors.push((pd.detail ?? pd.title)!);
  return { fieldErrors, formErrors };
}
```

Observed result for the body above:

```
{"fieldErrors":{"email":"Email already registered","postcode":"Invalid postcode"},"formErrors":["Coupon expired","Seats are no longer held for you"]}
```

Put this in a shared helper next to the API client (it knows the wire format) and keep the component dumb: it receives `fieldErrors` and `formErrors` and renders them. Then every form gets the same behaviour and one unit test covers the wire format. Render `formErrors` in a visible alert region at the top of the form.

**Why the alternatives fail:**
- Mapping inside each component: duplicated, and each copy handles a slightly different set of cases.
- Lower-casing only the first letter: breaks on `PostalCode` versus `postalCode` conventions and on nesting.
- Dropping unknown keys: the exact failure in the ticket; the user can never fix what they cannot see.

**Trade-offs:** matching by leaf name can collide (`billing.name` versus `shipping.name`). When a form has repeated leaf names, match on the full path instead and give each field a path-style identifier. Showing only the first message per field is a UI choice; join them if the messages differ in kind.

**Common mistakes:**
- Treating a 400 body and a 500 body the same; only 400 and 422 carry field errors.
- Forgetting the business-failure shape (`detail` only, no `errors`).
- Not clearing server errors when the user edits the field, so a stale error blocks a corrected value.

**Follow-up twist:** the server returns 409 "Seats no longer available" with only `detail`. Where does it show? Answer: through the `formErrors` path in the alert at the top, and ideally the UI offers a recovery action (pick other seats) rather than only text.

</details>

---

### Scenario 4.5: Duplicate orders despite a disabled button

**Level:** Intermediate
**Concepts:** double submit, synchronous guard with a ref, idempotency key, retry after timeout
**Time to attempt:** 10-20 min

**Situation**
An invoicing app lets customers pay an invoice. The Pay button is disabled while a request is in flight and the client aborts requests after 8 seconds. Over a week the support team finds 18 duplicate payments out of approximately 1,200 payments (1.5%, since 18 / 1200 = 0.015). All duplicates happened within seconds of each other. The server's p99 latency was around 11 seconds that week because of a slow payment provider. A second report: some users press Enter in the amount field while a keyboard shortcut also calls the same `submit` function.

```
t=0s    click Pay -> request A sent (button disabled)
t=8s    client timeout: spinner stops, button enabled, "Something went wrong"
t=9s    user clicks Pay again -> request B sent
t=10s   server finishes A (payment 1 created)
t=12s   server finishes B (payment 2 created)       <- duplicate
```

**Your task**
1. Explain why the disabled button does not prevent these duplicates, and name a second, independent hole (hint: the Enter key plus a shortcut calling the same function).
2. DECIDE: what combination of client and server measures fixes it? Explain which protects against which hole.
3. Implement the client part as a hook and say what must happen to the key after a failure and after a success.

<details>
<summary>Hints (try first without opening)</summary>

- The client cannot know that a timed-out request failed on the server.
- State updates are applied on the next render; a second call in the same tick sees the old value.
- What would make the second request "the same request" from the server's point of view?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** two holes. Hole 1 is semantic: after the client gives up at 8 s the button is legitimately re-enabled, but the first request is still running on the server, so the retry creates a second payment. Hole 2 is mechanical: a guard like `if (busy) return` reads state from the render's closure; two calls made before the next render (Enter handler plus shortcut handler) both see `busy === false`. Test: the state-only guard sent 2 requests (observed `NAIVE calls: 2`).

**Answer:** a ref guard (synchronous) plus an idempotency key that is stable across retries of the same intent, with the server deduplicating on that key.

```tsx
export function useSubmitOnce<T>(send: (idempotencyKey: string) => Promise<T>) {
  const inFlight = useRef(false);
  const key = useRef(crypto.randomUUID());
  const [busy, setBusy] = useState(false);

  const run = useCallback(async () => {
    if (inFlight.current) return undefined;   // synchronous, visible immediately
    inFlight.current = true;
    setBusy(true);
    try {
      const result = await send(key.current);
      key.current = crypto.randomUUID();      // success: next payment is a new intent
      return result;
    } finally {
      inFlight.current = false;
      setBusy(false);
    }
  }, [send]);

  return { run, busy };
}
```

Send the key as a header such as `Idempotency-Key`. On failure (including timeout) the key is kept, so a retry carries the same key and the server returns the first result instead of creating a second payment. Test results: two calls in one tick produced 1 request; the retry after a failure reused the key (`true`); after a success the next call used a new key (`true`). The server side (store key plus result for some hours, return the stored result for repeats) is required: the client key alone does nothing.

```
t=0   click -> A (key K)            t=8  timeout, button enabled
t=9   click -> B (key K)            server: K already seen -> returns A's result, no 2nd payment
```

**Why the alternatives fail:**
- Only disabling the button: the timeout re-enables it (hole 1) and it does nothing for same-tick calls (hole 2).
- Only a client ref guard: stops hole 2 but not hole 1.
- Generating a new UUID on every click: each retry looks like a new request; the whole point is that the key identifies the intent, not the click.
- Longer client timeouts: only moves the problem; any timeout can fire before the server finishes.

**Trade-offs:** the server needs storage and expiry for keys and must handle concurrent requests with the same key (second waits or gets 409). The client must decide when an intent ends (success) and never reuse a key for a changed payload; if the user edits the amount after a failure, generate a new key.

**Common mistakes:**
- Resetting `inFlight` before the awaited call finishes.
- Keeping the key in state and reading it from a stale closure.
- Treating a network error as "not charged" and telling the user to retry without checking status.

**Follow-up twist:** the user opens the invoice in two browser tabs and pays in both. Does the hook help? Answer: no, each tab has its own ref and key. Only a server-side rule (one successful payment per invoice, enforced with a unique constraint) protects against that.

</details>

---

### Scenario 4.6: The invoice row that kept the wrong text

**Level:** Intermediate
**Concepts:** dynamic fields, `key`, index keys, uncontrolled inputs with `defaultValue`
**Time to attempt:** 10-20 min

**Situation**
An invoice editor lets users add and remove line items. The rows use uncontrolled inputs (`defaultValue`) to keep typing cheap. A user has three lines, Paper, Ink and Toner, clicks "remove Paper", and the screen still shows Paper and Ink while the total (computed from state) matches Ink and Toner. They save and the invoice contains Ink and Toner: the screen lied. The code:

```tsx
{lines.map((l, i) => (
  <div key={i}>
    <input aria-label={`line ${i}`} defaultValue={l.desc} />
    <button onClick={() => setLines(lines.filter((x) => x.id !== l.id))}>remove {l.desc}</button>
  </div>
))}
```

**Your task**
1. Predict what the three inputs show after removing the first line, and what the state holds.
2. Explain the mechanism in terms of React's reconciliation and the `defaultValue` rule.
3. DECIDE: fix with stable ids or switch to controlled inputs? Justify, and say where the id should come from.

<details>
<summary>Hints (try first without opening)</summary>

- React matches old and new children by key. With index keys, which element disappears?
- `defaultValue` is read when an input mounts, not on every render.
- What identifies a line independent of its position?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** with `key={i}` the keys before are 0, 1, 2 and after removing the first line they are 0, 1. React keeps the elements for keys 0 and 1 and unmounts the element for key 2. The DOM input that held "Paper" is reused for the new first line "Ink", but `defaultValue` is only applied at mount, so it still shows "Paper". The last DOM node (which was Toner's) is removed.

```
state before:   [Paper, Ink, Toner]     DOM inputs: [Paper] [Ink] [Toner]   keys 0 1 2
remove Paper
state after:    [Ink, Toner]
index keys:     keep key0 (shows Paper), keep key1 (shows Ink), drop key2
                screen: Paper, Ink      state: Ink, Toner      <- drift
stable keys:    drop the element with id "l1"
                screen: Ink, Toner      state: Ink, Toner
```

**Answer:** observed in the test: buggy `inputs show: Paper,Ink | state holds: Ink,Toner`; fixed `inputs show: Ink,Toner | state holds: Ink,Toner`. The fix is one line:

```tsx
{lines.map((l, i) => (
  <div key={l.id}>   {/* identity travels with the data */}
    <input aria-label={`line ${i}`} defaultValue={l.desc} />
    ...
```

Generate the id when the row is created (`crypto.randomUUID()` or a counter in the "add line" handler), or use the server's id for existing rows. Never generate ids during render, because they would change on every render and remount every row.

**Why the alternatives fail:**
- Going controlled but keeping `key={i}`: the displayed value now follows state, so the drift disappears, but focus and any per-row state (a cursor position, an open dropdown) still jump to the wrong row.
- Using `key={l.desc}`: duplicates are allowed (two "Paper" lines) and editing the text changes the key and remounts the input on each keystroke.
- Using `Math.random()` as key in render: remounts everything on every render and the input loses focus after each character.

**Trade-offs:** stable ids need a place to be created (the add handler or the server). Controlled inputs make the screen follow state automatically but cost a render per keystroke; with stable keys, uncontrolled inputs are fine as long as the data you save is read from the form at submit time.

**Common mistakes:**
- Keeping both state and DOM as "truth" for the same value.
- Using the array index as the key because "the list never reorders" (removal is enough to break it).
- Adding rows at the top with index keys, which shifts all of them.

**Follow-up twist:** rows can be re-ordered with drag and drop. Does anything else change? Answer: no, stable keys already make React move the DOM elements instead of rewriting them; the only new work is persisting the order in state.

</details>

---

### Scenario 4.7: Cover image upload

**Level:** Advanced
**Concepts:** file validation, `FormData` upload, multipart boundary header, `URL.createObjectURL` cleanup, upload strategy
**Time to attempt:** 20-40 min

**Situation**
Authors upload a book cover (PNG, at most 2 MB) in the bookstore's admin panel. Three problems arrive in one week. (1) After a refactor the API answers 400 "missing boundary" for every upload; the new code sets `headers: { "Content-Type": "multipart/form-data" }` on `fetch`. (2) A user uploads a text file renamed `evil.png` and the server's image decoder crashes. (3) The preview component leaks: after 40 re-renders of the page, memory in dev tools keeps growing. The preview code:

```tsx
export function PreviewBuggy({ file }: { file: File }) {
  const url = URL.createObjectURL(file);   // runs on every render
  return <img alt="cover preview" src={url} />;
}
```

Product also wants to allow 40 MB print-ready covers next quarter.

**Your task**
1. Explain problems 1 and 3 mechanically, and show how to validate so problem 2 is caught on the client.
2. Fix the preview component.
3. DECIDE: for 40 MB files, would you keep posting multipart through the API, or use a storage URL issued by the API? Justify with at least two concrete reasons and one cost.

<details>
<summary>Hints (try first without opening)</summary>

- The boundary string is generated when the request body is serialised. Who knows it?
- Each `createObjectURL` call allocates a reference that lives until revoked or the document unloads.
- `file.type` comes from the file extension, not from the bytes.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** problem 1: a multipart body is delimited by a random boundary string, and the `Content-Type` header must carry it: `multipart/form-data; boundary=...`. When you pass a `FormData` body the runtime sets that header itself; overriding it with the bare value removes the boundary. Verified in Node's `Request` (the same serialisation rules): automatic gave `multipart/form-data; boundary=----formdata-undici-043200343767`, manual gave just `multipart/form-data`. Problem 3: observed `BUGGY created: 5 revoked: 0` for one mount plus four re-renders; the fixed version (outside StrictMode) created 1 and revoked 1. Problem 2: `file.type` is derived from the name, so check the content: PNG files start with bytes `89 50 4E 47`.

**Answer:**

```tsx
export const MAX_BYTES = 2 * 1024 * 1024;
const PNG = [0x89, 0x50, 0x4e, 0x47];

export async function validateCover(file: File): Promise<string | null> {
  if (file.size === 0) return "File is empty";
  if (file.size > MAX_BYTES) return `File is ${(file.size / 1048576).toFixed(1)} MB; the limit is 2 MB`;
  if (file.type !== "image/png") return "Only PNG files are accepted";
  const head = new Uint8Array(await file.slice(0, 4).arrayBuffer());
  if (!PNG.every((b, i) => head[i] === b)) return "This file is not really a PNG";
  return null;
}

export async function uploadCover(bookId: string, file: File, signal?: AbortSignal) {
  const body = new FormData();
  body.append("cover", file);
  // No Content-Type header: the browser adds multipart/form-data with the boundary.
  const res = await fetch(`/api/books/${bookId}/cover`, { method: "POST", body, signal });
  if (!res.ok) throw new Error(`Upload failed: ${res.status}`);
}

export function PreviewFixed({ file }: { file: File }) {
  const [url, setUrl] = useState<string>();
  useEffect(() => {
    const u = URL.createObjectURL(file);   // create and revoke in the same effect
    setUrl(u);
    return () => URL.revokeObjectURL(u);
  }, [file]);
  return url ? <img alt="cover preview" src={url} /> : null;
}
```

Observed: a 3 MB file gave `File is 3.0 MB; the limit is 2 MB` (3 x 1,048,576 = 3,145,728 bytes), and `evil.png` gave `This file is not really a PNG`. A test confirmed `fetch` receives a `FormData` body and no headers.

For 40 MB files, use a storage URL issued by the API (a pre-signed upload URL), then send the browser's `PUT` straight to storage and tell the API the key afterwards. Reasons: the API process does not have to buffer or stream 40 MB per request (at 25 concurrent uploads that is approximately 1 GB of body traffic through your servers, since 25 x 40 MB = 1,000 MB), and request-size limits and timeouts of the API tier do not apply. A second reason is that you can resume or retry directly against storage. The cost: two round trips plus a "confirm" step, CORS configuration on the storage bucket, and a server-side re-validation of the stored object (never trust the client check). Keep the client checks anyway, because they give instant feedback.

**Why the alternatives fail:**
- Setting `Content-Type` yourself "to be explicit": removes the boundary (problem 1).
- Trusting `accept="image/png"` or `file.type`: both can be bypassed; they only improve the file dialog.
- Creating the object URL in render and revoking in a cleanup: every render makes a new URL and the cleanup revokes the previous one while the `img` may still use it; create and revoke inside one effect keyed on `file` instead.
- Creating the URL with `useMemo` and revoking it in an effect cleanup: it looks right but breaks under StrictMode. Observed in a jsdom test with mocked `createObjectURL`: the render ran twice (2 URLs created), the effect cleanup revoked the first, and the `img` kept `src` pointing at that revoked first URL, while the second URL was never revoked (still live after unmount). Creating inside the effect gave 2 created, 1 revoked, `src` on the live URL, and 0 live after unmount.
- Staying with multipart for 40 MB: works up to the proxy limit, then fails with 413 or a timeout.

**Trade-offs:** the signature check is only the first four bytes; a stricter check decodes the image (costly on the client). Upload progress is not available from `fetch` (from documentation: use `XMLHttpRequest` `upload.onprogress` or a library if progress bars are required).

**Common mistakes:**
- Forgetting `revokeObjectURL` on unmount.
- Validating only on submit so the user waits for a 40 MB upload before hearing "wrong type".
- Reading the whole file with `FileReader` just to check the type.

**Follow-up twist:** the user picks a new file while the previous upload is still running. What do you do? Answer: abort the previous request with its `AbortController` (the `signal` parameter above), clear its progress, and start the new one; otherwise a slow first upload can finish last and overwrite the newer cover.

</details>

---

### Scenario 4.8: Errors only a mouse user can see

**Level:** Advanced
**Concepts:** `aria-invalid`, `aria-describedby`, `useId`, live region, focusing the first invalid field
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking registration form shows errors as red text under the field. An accessibility audit of the first release reports: screen reader users hear only "edit text" when they land on a bad field and never learn why it is invalid; after pressing Register with errors, keyboard focus stays on the button and nothing is announced; the labels are placeholders that vanish while typing. The form has an email and a password with a hint ("At least 8 characters"). You are asked to refactor one `Field` component so every form in the app gets this right.

```tsx
<input placeholder="Email" />
{error && <span style={{ color: "red" }}>{error}</span>}
```

**Your task**
1. List what is wrong, as a table of "what a sighted user gets" versus "what assistive technology gets".
2. Design the `Field` component API and markup: label, hint, error, and how the input is linked to them.
3. DECIDE: how do you announce errors after submit: move focus, a live region, or both? Justify, and say which element gets focus.

<details>
<summary>Hints (try first without opening)</summary>

- Which attribute makes an input report "invalid"? Which one attaches extra text to it?
- Ids must be unique per field and stable between server and client render. What does React 19 give you for that?
- Think about the first and second error: what does the user need at the moment of submit?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the red text has no programmatic link to the input, the input never says it is invalid, there is a placeholder where a label should be, and nothing moves or announces on submit.

| Aspect | Sighted user | Assistive technology (from documentation) |
|---|---|---|
| Placeholder as label | sees it until typing | no stable accessible name; name disappears from the visual UI |
| Red text under field | sees it | not associated with the input; may be read only when browsing line by line |
| No `aria-invalid` | red text hints at it | field is reported as valid |
| Submit with errors | sees red text | focus stays on the button; nothing announced |

**Answer:**

```tsx
export function Field({ label, name, hint, error, type = "text" }: Props) {
  const id = useId();
  const hintId = `${id}-hint`;
  const errId = `${id}-err`;
  const describedBy = [hint && hintId, error && errId].filter(Boolean).join(" ") || undefined;
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} name={name} type={type}
        aria-invalid={error ? true : undefined} aria-describedby={describedBy} />
      {hint && <small id={hintId}>{hint}</small>}
      {error && <span id={errId}>{error}</span>}
    </div>
  );
}

// in the form: right after a synchronous setErrors in the submit handler (see Trade-offs)
queueMicrotask(() => formRef.current?.querySelector<HTMLElement>("[aria-invalid='true']")?.focus());
// plus a polite live region for a summary:
<div role="status" aria-live="polite">{count > 0 ? `${count} fields need attention` : ""}</div>
```

The test (jsdom, which computes accessible names and descriptions) confirmed: after clicking Register, the Email input has focus, is reported invalid (`toBeInvalid`), and its accessible description is `Email must contain @`; the Password description is `At least 8 characters Password needs 8 or more characters` (hint then error, in the order of the ids); the status region reads `2 fields need attention`. How a specific screen reader speaks this varies, so verify with at least one real one (from documentation).

Use both focus and a summary. Moving focus to the first invalid field puts the user on the first problem and the screen reader reads its name, state and description. The live region tells them how many problems exist, which is not otherwise obvious when only one field is visible. Do not use `role="alert"` on every error span: several simultaneous assertive announcements interrupt each other.

**Why the alternatives fail:**
- Only a live region: the user hears "2 fields need attention" but must hunt for them.
- Only moving focus: users who cannot see the screen learn about the first error only.
- `aria-label` copying the error text: replaces the field's name with the error instead of describing it.
- Hand-written ids such as `id="email-error"`: collide when the component is used twice on a page; `useId` is unique per instance.

**Trade-offs:** the focus jump can be disorienting if errors are also shown while typing, so keep it to submit. The `queueMicrotask` trick only works when `setErrors` is called synchronously inside the submit handler, because React then commits in an earlier microtask. If the handler awaits anything first (a server call), the microtask runs before the commit, finds no `aria-invalid` element and focus does not move (observed with React 19.3.1: after one `await`, the query found nothing). The robust approach, and the one to use for server errors, is to store "focus the first error" in state and do the focus in an effect.

**Common mistakes:**
- Using `aria-invalid="false"` everywhere (harmless but noisy); omit it when valid.
- Colour as the only error cue; add text and an icon with text alternative.
- Clearing `aria-describedby` when the error disappears but forgetting the hint, or the reverse.

**Follow-up twist:** the form also has a group of radio buttons that must have one selected. How do you attach the error? Answer: wrap them in `<fieldset>` with `<legend>`, and put the error id in `aria-describedby` on the fieldset (or on each radio); focus the first radio when the group is invalid.

</details>

---

### Scenario 4.9: Form actions wipe what the user typed

**Level:** Advanced
**Concepts:** React 19 form `action`, `useActionState`, automatic form reset, `defaultValue` from state, pending state
**Time to attempt:** 20-40 min

**Situation**
A library app migrated its "join the waiting list" form to React 19 actions. The action validates the email and returns an error. Users report: "I type a slightly wrong email, press Join, see the error, and the box is empty again. I have to retype everything." The team has a 5-field version of this form with a 14% drop after the first error in the old version, and now it is worse. The code:

```tsx
export async function registerNoValues(_prev: State, fd: FormData): Promise<State> {
  const email = String(fd.get("email") ?? "");
  if (!email.includes("@")) return { values: { email: "" }, error: "Enter a valid email" };
  return { values: { email }, ok: true };
}

export function ActionForm({ action }: { action: typeof registerNoValues }) {
  const [state, formAction, pending] = useActionState(action, { values: { email: "" } });
  return (
    <form action={formAction}>
      <label>Email <input name="email" defaultValue={state.values.email} /></label>
      {state.error && <p role="alert">{state.error}</p>}
      <button disabled={pending}>Join</button>
    </form>
  );
}
```

**Your task**
1. Predict the input's value after a failed submit, and explain why.
2. Fix it without turning the input into a controlled one.
3. DECIDE: when would you prefer the older `onSubmit` + controlled state instead of a form action? Give at least two situations.

<details>
<summary>Hints (try first without opening)</summary>

- What does React do to uncontrolled fields after a form action finishes?
- After a reset, what value does an uncontrolled input go back to?
- Which value of `defaultValue` is used after the reset?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** after a function passed to `<form action>` completes, React resets the form's uncontrolled fields (from documentation; it calls `requestFormReset`). A reset restores each input to its `defaultValue`. Here `defaultValue` comes from `state.values.email`, and the action returned `""`, so the field is reset to empty. The same happens on success, which is usually what you want; on failure it destroys the user's input.

**Answer:** return what the user typed in the state and feed it back into `defaultValue`. Observed output:

```
STATE DOES NOT ECHO VALUES -> input value after failed submit: ""
STATE ECHOES VALUES -> input value after failed submit: "ada.example"
```

```tsx
export async function register(_prev: State, fd: FormData): Promise<State> {
  const email = String(fd.get("email") ?? "");
  if (!email.includes("@")) return { values: { email }, error: "Enter a valid email" };
  return { values: { email }, ok: true };
}
```

The input stays uncontrolled: it types without re-rendering, the action result sets the next `defaultValue`, and the automatic reset puts the typed value back. On success you may return `values: { email: "" }` deliberately to clear the form.

Prefer `onSubmit` with controlled state when: (a) you need live validation or dependent UI while typing (the form action model is "act on submit"); (b) the form is large and you want to keep values across a failed request exactly as typed, including values not in the form's DOM (custom widgets); (c) you must support an older React version. Prefer actions when the form is mostly "fill, submit, show result", especially with progressive enhancement or server-side actions.

**Why the alternatives fail:**
- Making every input controlled to avoid the reset: works, but gives up the main appeal of actions and costs a render per key.
- Storing the typed value in a ref and writing it back in an effect: fights the reset and flickers.
- Disabling the reset by calling `preventDefault` in `onSubmit`: then the `action` prop no longer behaves as designed.

**Trade-offs:** echoing values through state means the server or action must return every field (including passwords you should not echo; return nothing for those and accept the user retypes them). Pending state is free (`pending` from `useActionState`), but progress details need extra state.

**Common mistakes:**
- Returning the previous state's values instead of the submitted ones.
- Forgetting that `FormData` values are strings, then comparing them to numbers.
- Reading `pending` to block double submit and assuming that makes the server idempotent (see Scenario 4.5).

**Follow-up twist:** the form has a "remember me" checkbox. After a failed submit it is unchecked again. Why and how do you fix it? Answer: a checkbox resets to `defaultChecked`; return `remember` in the state and set `defaultChecked={state.values.remember}`.

</details>

---

### Scenario 4.10: The username check that lies

**Level:** Expert
**Concepts:** async validation, race conditions, debounce, `AbortController`, stale response guard, derived state
**Time to attempt:** 20-40 min

**Situation**
A ticketing site checks username availability while the user types. The hook fires a request on every change. On slow mobile connections users see "taken" next to usernames that are free, and the server sees approximately 9 requests for a 9-letter username. Logs show responses arriving out of order: the answer for `ada` (taken) arrived after the answer for `adam` (available). The hook:

```tsx
export function useAvailabilityBuggy(name: string, check: Check): Status {
  const [status, setStatus] = useState<Status>("idle");
  useEffect(() => {
    if (name.length < 3) return;
    setStatus("checking");
    check(name).then((ok) => setStatus(ok ? "available" : "taken"));
  }, [name, check]);
  return name.length < 3 ? "idle" : status;
}
```

```
type "ada"  --- request 1 --------------------------> answers "taken"  (late)
type "adam" --- request 2 ----> answers "available"
UI:                               available                 taken     <- last write wins
```

**Your task**
1. Reproduce the failure in a test (hint: control the order in which two promises resolve).
2. Fix the hook so a late answer for an old text can never be shown for the new text, and cut the request count. State the delay you pick and its cost.
3. DECIDE: even with a correct hook, can you trust "available" at submit time? What must the submit path do?

<details>
<summary>Hints (try first without opening)</summary>

- The effect closes over `name`; what does its cleanup function get to do?
- Storing the checked name next to the status lets you compare it to the current text during render.
- Availability can change between the check and the submit.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the effect has no cleanup, so each run's promise handler writes to state whenever it resolves; network order is not call order. Test with two deferred promises: type `ada`, type `adam`, resolve request 2 with `true`, then request 1 with `false`. Observed: `BUGGY shows: taken for text 'adam'`.

**Answer:** debounce (wait until typing pauses), abort the previous request in the cleanup, ignore results that arrive after cleanup, and store which name a result belongs to.

```tsx
export function useAvailability(name: string, check: Check, delay = 300): Status {
  const [state, setState] = useState<{ name: string; status: Status }>({ name: "", status: "idle" });
  useEffect(() => {
    if (name.length < 3) return;
    const ctrl = new AbortController();
    let stale = false;
    const t = setTimeout(() => {
      check(name, ctrl.signal)
        .then((ok) => { if (!stale) setState({ name, status: ok ? "available" : "taken" }); })
        .catch(() => { if (!stale) setState({ name, status: "idle" }); }); // aborted: ignore; real failure: stop "checking"
    }, delay);
    return () => { stale = true; clearTimeout(t); ctrl.abort(); };
  }, [name, check, delay]);
  if (name.length < 3) return "idle";
  return state.name === name ? state.status : "checking";
}
```

With fake timers the test typed `ada`, advanced 100 ms, typed `adam`, advanced 300 ms and observed `FIXED requests sent: [ 'adam' ]`: one request instead of two, and resolving it showed `available`. The delay is a trade: 300 ms is a common choice (about the gap between keystrokes of a typical typist; a rough rule, not a measured standard) and it adds up to 300 ms of latency before feedback. The `state.name === name` comparison also protects the render itself: while the text differs from the last checked text the hook returns `checking`, not an old result.

At submit time you cannot trust "available". Between the check and the submit another user may take the name (a time-of-check to time-of-use gap). The submit must go to the server, which enforces uniqueness (a unique index) and answers 409 on a conflict; the form maps that into the username field (Scenario 4.4). Also decide what to do when submit is pressed while the status is `checking`: let it go to the server; do not block on a lookup that is only advice.

**Why the alternatives fail:**
- Debounce only: reduces requests but a slow request for an earlier text can still land last.
- Ignoring the result with a `stale` flag only: correct for ordering but does not cancel the network work.
- Awaiting the check inside `onChange`: a sequence of awaited handlers has the same ordering problem.
- Disabling submit until "available": user locked out when the check endpoint is down; the server is the authority anyway.

**Trade-offs:** debounce adds delay; abort cancels client work but the server may already have done the lookup. For many forms a validation on blur instead of on change is simpler and cheaper (1 request per field).

**Common mistakes:**
- Putting the debounce timer in state instead of an effect cleanup.
- Forgetting to swallow the `AbortError`, or swallowing every error with an empty `catch`, which leaves the field on "checking" forever when the lookup endpoint is down (the hook above falls back to `idle` and lets the server decide at submit).
- Reading `name` in the `.then` handler from an outer variable that has already changed.

**Follow-up twist:** React StrictMode in development runs the effect, its cleanup, and the effect again. Does your hook break? Answer: no. The first run's timer is cleared and its request aborted by the cleanup, and the second run behaves like a normal first run; this is exactly why the cleanup is needed.

</details>

---

### Scenario 4.11: A 200-field form that lags

**Level:** Expert
**Concepts:** re-render cost, `React.memo`, stable callbacks, functional updates, uncontrolled forms at scale
**Time to attempt:** 20-40 min

**Situation**
A warehouse inspection form has 200 text fields (a long checklist) held in one `values` object. On a low-end tablet the field lags: typing a letter takes visibly long. A profile shows every one of the 200 field components rendering on each keystroke. The simplified code:

```tsx
export function BigFormNaive() {
  const [values, setValues] = useState<Record<string, string>>(initial);
  return (
    <form>
      {names.map((n) => (
        <RowBase key={n} name={n} value={values[n]}
          onChange={(k, v) => setValues({ ...values, [k]: v })} />
      ))}
    </form>
  );
}
```

```
keystroke in f7
  -> setValues(new object)
  -> parent re-renders
  -> 200 children re-render (new inline onChange each time, no memo)
  -> 1 DOM change
```

**Your task**
1. Count the child renders for typing 3 characters in one field, in the naive form.
2. Propose and implement two alternatives: (a) keep controlled with memoisation, (b) go uncontrolled. State what each changes in the render count.
3. DECIDE which you ship for this checklist (validation runs on submit, one summary at the top shows how many fields are filled). Justify, and say what the summary forces you to do.

<details>
<summary>Hints (try first without opening)</summary>

- `React.memo` only helps if props are referentially equal between renders. Which prop breaks that?
- A functional update (`setValues(prev => ...)`) lets the handler avoid closing over `values`.
- A live "filled count" needs the values to be visible to React somewhere.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the parent re-renders on each change; every child receives a new inline `onChange` and (without `memo`) re-renders regardless. 3 keystrokes x 200 rows = 600 row renders. Measured by a render counter in the test: `NAIVE row renders for 3 keystrokes: 600`.

**Answer:**

```tsx
// (a) controlled + memo
const Row = memo(RowBase);
export function BigFormMemo() {
  const [values, setValues] = useState<Record<string, string>>(initial);
  const onChange = useCallback((k: string, v: string) => setValues((p) => ({ ...p, [k]: v })), []);
  return <form>{names.map((n) => <Row key={n} name={n} value={values[n]} onChange={onChange} />)}</form>;
}

// (b) uncontrolled: read once on submit
export function BigFormUncontrolled({ onSave }: { onSave: (v: Record<string, FormDataEntryValue>) => void }) {
  return (
    <form onSubmit={(e) => { e.preventDefault(); onSave(Object.fromEntries(new FormData(e.currentTarget))); }}>
      {names.map((n) => <input key={n} name={n} aria-label={n} defaultValue="" />)}
      <button>Save</button>
    </form>
  );
}
```

Measured: memo gave `3` row renders for 3 keystrokes (only the edited row), uncontrolled gave `0` renders and `saved f7 = abc`. The counts are renders, not milliseconds; actual time depends on the device, so measure with the profiler on the target tablet.

Ship (b) for this checklist if the filled count can be computed on demand (on blur of any field, or with a small `onInput` handler on the form that counts non-empty inputs and updates one state number only when the count changes). Reasoning: validation runs on submit, nothing needs per-keystroke state, and 0 renders per keystroke is the cheapest possible. If product insists on a live per-field status (green tick when filled), choose (a), because each tick only needs its own row. If you use the React Compiler (from documentation, it memoises automatically), (a) may need less manual code, but measure rather than assume.

**Why the alternatives fail:**
- Wrapping children in `memo` but keeping the inline `onChange`: a new function each render defeats `memo` (the count stays 600).
- Splitting `values` into 200 `useState` calls: the parent still re-renders on each of them.
- Debouncing `onChange` for a controlled input: the input then lags behind the keyboard; the displayed value must update synchronously.

**Trade-offs:** memo adds comparison work and requires disciplined stable props; uncontrolled inputs lose easy cross-field logic and need explicit reads (`FormData`, refs). With uncontrolled, resetting or pre-filling means `key`-based remounts or the form's `reset()`.

**Common mistakes:**
- Optimising without measuring; first confirm that renders (not layout or the network) are the cost.
- Passing a new object (`style={{...}}`, `rules={[...]}`) to memoised rows.
- Using `useCallback` with `values` in the dependency array, which recreates the handler each keystroke.

**Follow-up twist:** the form needs "field B visible only when field A is `yes`". Does uncontrolled still work? Answer: yes, but only A's value must live in state (a controlled single field or an `onChange` that sets one boolean); the other 199 stay uncontrolled.

</details>

---

### Scenario 4.12: Wizard rejected on step 1 while the user is on step 3

**Level:** Expert
**Concepts:** state ownership across steps, server errors mapped to steps, orphan errors, draft data
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking wizard has three steps: Patient (name, email), Slot (date, time) and Payment (card). Each step used to be its own component with local state. Incidents this month: (1) users who press Back lose what they typed on the earlier step (the earlier step remounts with empty fields); (2) at the final step the server rejects `email` ("already registered") and a `coupon` field that no step renders any more (a leftover from an old campaign). The user sees the Book button spin and stop with no message: 22 of 410 booking attempts that day (approximately 5.4%, since 22 / 410 = 0.0537) ended this way. You are asked to redesign the state ownership and the error routing.

```
Step 0 Patient      Step 1 Slot        Step 2 Payment  [Book]
fullName,email      date,time          card
   ^                                         |
   |  server: 400 { email: "...", coupon: "..." }
   +-----------------------------------------+
   "email" belongs to step 0, "coupon" belongs to no step
```

**Your task**
1. Explain incident 1 and incident 2 in terms of where state lives and where errors go.
2. Design: where do values live, which pure functions do you need for errors, and what must the UI do on a failed submit?
3. DECIDE: what do you do with a field error that belongs to no step? Justify the user experience and the logging.

<details>
<summary>Hints (try first without opening)</summary>

- A component's local state disappears when it unmounts. Who stays mounted for the whole wizard?
- Each step can declare which fields it owns. What can you derive from that?
- If you cannot show an error next to its field, where can the user still read it?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** incident 1: local state is destroyed on unmount; navigating Back mounts a new instance with initial state. Incident 2: the server's error dictionary is keyed by field, but only the fields of the current step are rendered, so `email` (step 0) and `coupon` (no step) have no place to appear.

**Answer:** the wizard owns one `values` object and one `fieldErrors` object; steps are declarative (`id`, `title`, `fields`), and two pure functions route errors.

```tsx
export const steps = [
  { id: "who", title: "Patient", fields: ["fullName", "email"] },
  { id: "when", title: "Slot", fields: ["date", "time"] },
  { id: "pay", title: "Payment", fields: ["card"] },
] as const;

export function firstStepWithError(defs: readonly StepDef[], fieldErrors: Record<string, string>): number {
  return defs.findIndex((s) => s.fields.some((f) => fieldErrors[f]));
}

export function orphanErrors(defs: readonly StepDef[], fieldErrors: Record<string, string>): string[] {
  const known = new Set(defs.flatMap((s) => s.fields));
  return Object.entries(fieldErrors).filter(([k]) => !known.has(k)).map(([, m]) => m);
}

// on a failed submit
setFieldErrors(problems.fieldErrors);
setFormErrors([...problems.formErrors, ...orphanErrors(steps, problems.fieldErrors)]);
const target = firstStepWithError(steps, problems.fieldErrors);
if (target >= 0) setStep(target);
```

The component test typed an email on step 0, went Next, Next, Back, Back and found the email still filled; then submitted with a rejecting server and observed the wizard return to the Patient step with `Email already registered` under the field, while `Coupon expired` appeared in the alert region (output: `WIZARD ok: jumped to step 'Patient', orphan error shown in alert`). The pure helpers were also unit tested (`firstStepWithError` returns 0 for `email`, `-1` for only `coupon`; `orphanErrors` returns `["Expired"]`).

For orphan errors: show the message in the form-level alert (the user at least learns the booking was refused and why), and log or report the unknown field name to your error monitoring, because it means the client and server disagree about the form (a contract drift worth a ticket). Never swallow it. If the orphan is not user-fixable ("coupon" no longer exists), the UX should offer a way forward, for example "remove coupon and retry".

**Why the alternatives fail:**
- Keeping state in each step and syncing up on Next: works for Back only if every step re-initialises from props, and it duplicates the truth.
- Rendering all steps at once and hiding with CSS: keeps the values but makes every step part of the tab order and the accessibility tree, and costs more renders.
- Staying on the final step and showing "check your details": the user cannot find which step; the jump to the first failing step is the fix.
- Showing orphan errors only in the console: the user sees a dead button, the exact incident.

**Trade-offs:** one owner means a larger component and every keystroke re-renders the wizard (acceptable for 5 fields; see Scenario 4.11 for big forms). Declarative step definitions let you derive progress bars and validation per step, but they must be kept in sync with the form fields, which is a place where drift appears.

**Common mistakes:**
- Validating only the current step on Next and never re-validating all steps before the final submit.
- Moving the user to an earlier step without focusing the first invalid field there (see Scenario 4.8).
- Keeping server errors after the user edits the field.

**Follow-up twist:** the user fills step 0 and 1, closes the tab by accident, and wants the data back. What do you add? Answer: persist the draft (without sensitive fields such as the card) to `sessionStorage` or `localStorage` guarded with try/catch, restore it on mount, clear it on success, and register a `beforeunload` warning only while the draft has unsaved changes.

</details>

---

**Topic 4 summary: patterns to remember**
- Controlled when something must react to every keystroke; uncontrolled (with `FormData` or a ref) when you only need the value at submit.
- Compute validity from the values every render, but decide separately when to display it: touched or submit attempted, hide as soon as it becomes valid.
- `FormData` omits unchecked boxes and disabled fields and returns strings; convert to a typed DTO in one boundary function.
- Never drop a server error: map known fields, route unknown keys and model-level errors to a form-level alert, and clear them when the user edits.
- Disabled buttons do not prevent double submits; use a ref guard for the same tick and an idempotency key (enforced by the server) for retries.
- Use stable ids as keys for dynamic rows; index keys plus uncontrolled inputs make the screen and state drift apart.
- Anything async that writes to state needs a cleanup (stale flag, abort); "available" is advice, the server decides at submit.
- Accessible errors need a label, `aria-invalid`, `aria-describedby` to the hint and error, and focus or announcement on submit.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Choose controlled versus uncontrolled and predict the `FormData` payload | [ ] | [ ] |
| Implement touched-based validation and map server errors to fields | [ ] | [ ] |
| Prevent double submits and race conditions in async validation | [ ] | [ ] |
| Build accessible, file-capable, multi-step forms with correct state ownership | [ ] | [ ] |


---

## Topic 5: Routing, auth and browser security

> **What this topic trains:** building route guards that do not flash, loop or leak, and reasoning about what the browser protects (and what it does not) when you store tokens, render user content, call another origin or redirect after login. The recurring lesson: the frontend can improve the experience, but only the server can enforce a rule.

*Verified with React 19.3.1, React Router 7.18.7 (`react-router-dom`), TypeScript 7.0.2, Vitest 5.1.2, jsdom 31.0.1, DOMPurify 3.5.0. Code blocks marked as working were type-checked with `tsc --noEmit` and run under Vitest + React Testing Library; the observed output is quoted. Anything that needs a real browser (CORS enforcement, cookie rules, CSP, cross-tab behaviour across real windows) is labelled "from documentation".*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Build a protected-route layout without a flash of the login page on refresh, and without redirect loops.
- [ ] Preserve the originally requested URL across login, and validate it so it cannot become an open redirect.
- [ ] Explain what React escapes automatically and what it does not (`dangerouslySetInnerHTML`, URLs, third-party scripts).
- [ ] Compare token storage options (memory, `sessionStorage`, `localStorage`, HttpOnly cookie) by the threat each one does and does not address.
- [ ] Handle expired tokens centrally: one redirect, one refresh, one retry, and never for the login call itself.
- [ ] Explain why role checks in the UI are user experience only, and what the server must still enforce.
- [ ] Decide when CSRF applies, and add the client half of a CSRF defence.
- [ ] Diagnose a CORS failure from the symptom and pick the right fix location.
- [ ] Clear per-user state on sign-out and react to sign-out in other tabs.
- [ ] Render user-supplied rich text safely with a sanitizer plus defence in depth.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 5.1 | The signed-in user who lands on the login page | Beginner | protected route, lazy state initializer, `Navigate`, return path |
| 5.2 | What does React do with a hostile review? | Beginner | XSS, JSX escaping, `dangerouslySetInnerHTML`, `javascript:` URLs |
| 5.3 | Where should the token live? | Beginner | token storage trade-offs, XSS vs CSRF, HttpOnly cookie, in-memory token |
| 5.4 | Five requests, five redirects | Intermediate | 401 handling, central API client, login-call exception, return path |
| 5.5 | The pen tester who became "Admin" | Intermediate | role-based UI vs authorization, JWT is not encrypted, forged claims |
| 5.6 | The login route that never loads | Intermediate | layout routes, redirect loop, `RequireRole`, 403 vs login redirect |
| 5.7 | The login link that sends users elsewhere | Advanced | open redirect, URL parsing, `//` and backslash tricks |
| 5.8 | Works in dev, "Failed to fetch" in staging | Advanced | CORS, preflight, dev proxy, error responses without CORS headers |
| 5.9 | Moving to cookies: do we need CSRF protection? | Advanced | SameSite, CSRF token header, double-submit cookie, credentials mode |
| 5.10 | Five parallel refreshes and a revoked session | Expert | single-flight refresh, rotating refresh tokens, retry once |
| 5.11 | Logged out in one tab, still Alice in the other | Expert | cross-tab sign-out, `storage` event, per-user cache clearing |
| 5.12 | Rendering rich-text reviews safely | Expert | DOMPurify, allow-lists, `rel="noopener"`, CSP, defence in depth |

---

### Scenario 5.1: The signed-in user who lands on the login page

**Level:** Beginner
**Concepts:** protected route, lazy state initializer, `Navigate`, return path
**Time to attempt:** 5-10 min

**Situation**
You maintain the front end of an online bookstore. Customers sign in, and the app keeps the token in `sessionStorage`. After a successful login everything works, but support gets reports: "I press F5 on My Orders and I am thrown back to the login page, even though I am signed in." The token is definitely still in `sessionStorage` (you checked in the dev tools). Here is the provider and guard:

```tsx
function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(null);
  useEffect(() => { setToken(sessionStorage.getItem("token")); }, []);
  const signOut = () => { sessionStorage.removeItem("token"); setToken(null); };
  return <AuthCtx value={{ token, signOut }}>{children}</AuthCtx>;
}

function RequireAuth() {
  const { token } = useAuth();
  const loc = useLocation();
  if (!token) return <Navigate to="/login" replace state={{ from: loc.pathname + loc.search }} />;
  return <Outlet />;
}
```

**Your task**
1. Explain, in terms of render and effect order, why the signed-in user is redirected.
2. Fix it. State whether a "loading" flag would also work and when you would prefer it.
3. The guard stores `from` in navigation state. Decide: state, query string, or `sessionStorage`? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Which value does `RequireAuth` see on the very first render, and when does the effect run relative to `Navigate`?
- `useState` accepts a function. When is it called?
- Which of the three places survives a refresh of the login page and can be tampered with by a link someone sends you?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** On the first render `token` is `null` because the restore happens in an effect. React renders the tree first, then runs effects. `RequireAuth` renders `<Navigate>` during that first render, and `Navigate` performs the navigation in its own effect. The provider's `setToken` arrives in the same effect phase, but the router has already been told to go to `/login`, and the login route does not send you back. The token was never wrong; it was read one render too late.

I reproduced it with `createMemoryRouter` at `/orders?page=2` and a token in `sessionStorage`. Observed with the buggy provider: the user ends on `/login` with state `{"from":"/orders?page=2"}`. With the fixed provider they stay on `/orders`.

**Answer:**

```tsx
function readToken(): string | null {
  try { return sessionStorage.getItem("token"); } catch { return null; }
}

function AuthProvider({ children }: { children: ReactNode }) {
  const [token, setToken] = useState<string | null>(readToken); // lazy initializer
  const signOut = () => {
    try { sessionStorage.removeItem("token"); } catch { /* storage blocked */ }
    setToken(null);
  };
  return <AuthCtx value={{ token, signOut }}>{children}</AuthCtx>;
}
```

`sessionStorage` is synchronous, so read it synchronously: the first render already knows the answer. For the `from` value use navigation state: it is not part of the URL (so a crafted link cannot inject it directly), it survives within the history entry, and it needs no cleanup. A query string such as `?returnTo=` is user-controlled input and needs validation (see 5.7). `sessionStorage` works but needs manual cleanup and can go stale.

**Why the alternatives fail:**
- A `loading` flag (render `null` until the effect ran) works, but only earns its keep when restoring is genuinely asynchronous (for example a silent refresh call). For a synchronous read it adds an extra blank render for no gain.
- Moving the read into `RequireAuth` (`sessionStorage.getItem` on every render) works for reading but bypasses the provider: sign-out would not re-render consumers, and several components could disagree.
- Delaying the redirect with `setTimeout` is a race, not a fix.

**Trade-offs:** Reading storage in the initializer assumes a client-only app (no server rendering). If you later render on the server, the initial markup and the first client render would differ, and you would need a loading state after all.

**Common mistakes:**
- Putting "restore session" in `useEffect` and treating `null` as "signed out" instead of "unknown yet".
- Forgetting `try/catch` around storage reads (blocked storage throws in some privacy modes).
- Storing `from` and never using it after login.

**Follow-up twist:** The restore becomes asynchronous (a silent `POST /auth/refresh` on startup). What changes? The state needs three values, `"loading" | "signedIn" | "signedOut"`; the guard renders a spinner while loading and only redirects when the state is `"signedOut"`.

</details>

---

### Scenario 5.2: What does React do with a hostile review?

**Level:** Beginner
**Concepts:** XSS, JSX escaping, `dangerouslySetInnerHTML`, `javascript:` URLs
**Time to attempt:** 5-10 min

**Situation**
A bookstore shows customer reviews. A reviewer's text and website are stored as plain strings from the API. A junior colleague wrote the component below and says "React escapes everything, so we are safe". You are asked to predict what each of the three outputs does before anyone ships it.

```tsx
const bio = '<img src=x onerror="alert(1)">Hi';
const url = "javascript:alert(1)";

render(
  <div>
    <p id="a">{bio}</p>
    <p id="b" dangerouslySetInnerHTML={{ __html: bio }} />
    <a id="c" href={url}>My website</a>
  </div>,
);
```

**Your task**
1. For each of `#a`, `#b`, `#c`, predict the resulting DOM and whether script could run in a real browser.
2. Decide which of the three the team may keep as is, which needs a change, and justify.
3. Name one other way untrusted data reaches the DOM that JSX escaping does not cover.

<details>
<summary>Hints (try first without opening)</summary>

- Text children and attribute values are treated differently from raw HTML strings.
- The name `dangerouslySetInnerHTML` is a warning label, not decoration.
- Think about `href`, `src`, and anything that is parsed as code or markup rather than as text.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** JSX `{value}` creates a text node, so markup characters are inert. `dangerouslySetInnerHTML` hands the string to the browser's HTML parser. URL attributes are a separate channel: the browser will follow a `javascript:` URL on click unless something blocks it.

I ran this in jsdom and observed:

```
A children: 0 | text: <img src=x onerror="alert(1)">Hi
B img elements: 1 | onerror attr: alert(1)
C href: javascript:throw new Error('React has blocked a javascript: URL as a security precaution.')
```

**Answer:**
- `#a`: safe. Zero child elements; the angle brackets show up as visible text.
- `#b`: dangerous. A real `<img onerror=...>` element exists. jsdom does not load images, so the handler did not fire in my test; in a real browser the failing image load fires `onerror` and runs the script (from documentation).
- `#c`: React 19 rewrites the `javascript:` URL to a harmless throwing stub, which is a safety net (observed above). Do not rely on it alone: validate URL schemes yourself (allow `http:` and `https:`), because the safety net does not cover every other place a URL can end up (for example `window.location = url` or a non-React link).

Keep `#a`. Replace `#b` by plain text, or sanitize first (see 5.12). Keep `#c` only with a scheme allow-list:

```tsx
function safeHref(raw: string): string | undefined {
  try {
    const u = new URL(raw);
    return u.protocol === "https:" || u.protocol === "http:" ? u.href : undefined;
  } catch { return undefined; }
}
```

Other channels JSX does not cover: HTML injected through a third-party widget, `element.innerHTML = ...` in an effect, `document.write`, and `eval`-like code (`new Function`), plus untrusted data in `<script>` tags of server-rendered templates.

**Why the alternatives fail:**
- "Strip `<script>` with a regex" misses `onerror`, `onload`, `<svg onload>` and many more vectors; blacklists lose.
- "Escape on the server and then use `dangerouslySetInnerHTML`" double-encodes visible text and still depends on every writer having done it.
- "It is only our own users" does not hold: any user who can type a review is an attacker for every other reader.

**Trade-offs:** Treating everything as text means no formatting in reviews. If formatting is required you take on a sanitizer dependency and its upkeep.

**Common mistakes:**
- Assuming "React is safe" covers `dangerouslySetInnerHTML` and URL attributes.
- Checking `startsWith("http")` for URLs (`httpx://` and `http.evil` pass such a check).
- Sanitizing on input only and rendering old, unsanitized stored values.

**Follow-up twist:** Does `<a href={url} target="_blank">` need anything extra? Yes: add `rel="noopener noreferrer"` so the opened page cannot reach back through `window.opener` (modern browsers imply `noopener` for `_blank`, but being explicit is cheap and protects older ones; from documentation).

</details>

---

### Scenario 5.3: Where should the token live?

**Level:** Beginner
**Concepts:** token storage trade-offs, XSS vs CSRF, HttpOnly cookie, in-memory token
**Time to attempt:** 10-20 min

**Situation**
A ticketing site has a React SPA at `https://tickets.example` and an API at `https://api.tickets.example`. Today the SPA stores a 24-hour JWT in `localStorage`. The security reviewer flags it: "any script that runs on your page can read it." Your options are: (A) keep `localStorage`; (B) `sessionStorage`; (C) keep the access token only in a JavaScript variable (memory) and keep a refresh token in an `HttpOnly; Secure; SameSite=Lax` cookie scoped to the refresh endpoint; (D) put the whole session in an `HttpOnly` cookie. The site loads one third-party analytics script and renders user-submitted event descriptions.

```
              readable by page JS?   survives reload?   sent automatically?
localStorage         yes                  yes                 no
sessionStorage       yes                  yes (per tab)       no
memory variable      yes (same closure)   no                  no
HttpOnly cookie      NO                   yes                 YES (by the browser)
```

**Your task**
1. For each option, say what an XSS attacker can do and what a cross-site attacker (CSRF) can do.
2. Decide on an option and justify it for this site. Name its cost.
3. State one thing that no storage choice fixes.

<details>
<summary>Hints (try first without opening)</summary>

- "Readable by JS" means exfiltration is possible. "Sent automatically" means a forged cross-site request carries it.
- An attacker running script on your origin does not need to steal the token if they can just make the requests.
- A short-lived credential limits how long a stolen copy is useful.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Two different attackers. XSS runs code on your origin: anything JavaScript can read, it can send away. CSRF runs on another site and relies on the browser attaching credentials automatically. Storage that JS can read defends against CSRF (nothing is attached automatically) but not against theft; an HttpOnly cookie defends against theft but is attached automatically, so it needs CSRF defences.

```
                 XSS can steal token   XSS can act as user   CSRF possible
localStorage          yes                   yes                  no
sessionStorage        yes                   yes                  no
memory                only while page open  yes                  no
HttpOnly cookie       no                    yes (same-origin)    yes unless mitigated
```

The "readable" column for web storage follows from the API: any script on the page, first-party or third-party, can call `localStorage.getItem("token")` or `sessionStorage.getItem("token")` with no special privilege (same origin, same API).

**Answer:** Option C. Keep a short-lived access token (for example 10 to 15 minutes) in memory and send it as `Authorization: Bearer`. Keep a rotating refresh token in an `HttpOnly; Secure; SameSite=Lax` cookie with `Path=/auth/refresh`. On page load, call refresh to get a new access token. Why it fits: the long-lived secret is not readable by script (limits theft by the analytics script or an injected snippet), the access token is not attached automatically (no CSRF on normal calls), and the refresh endpoint is the only cookie-authenticated one, so CSRF protection is concentrated there (the response body is not readable by another origin, and the endpoint can also require a custom header).

**Why the alternatives fail:**
- A or B: a stolen 24-hour token works from the attacker's machine for a day. `sessionStorage` shrinks the window (cleared when the tab closes) but any XSS in that tab still reads it.
- D: it stops theft, but every API call now needs CSRF protection (5.9), and cross-origin calls need `credentials: "include"` plus a strict CORS setup. It is a fine choice when the API is same-site and the team can run the CSRF defence consistently.
- "Encrypt the token in `localStorage`": the key must live in the page too, so the script that reads the token reads the key.

**Trade-offs:** Option C costs a refresh round trip on every page load (one extra request, approximately 50 to 200 ms depending on the network, not measured here), a second endpoint to secure, and concurrent-refresh handling (5.10). XSS can still act as the user while the page is open.

**Common mistakes:**
- Believing HttpOnly "solves XSS". It only removes theft of that cookie.
- Putting the refresh token in `localStorage` "because it is only used rarely".
- Logging tokens, or putting them in URLs (they end up in history, logs and `Referer`).

**Follow-up twist:** The analytics script is compromised. Which option still leaves you exposed? All of them for actions while a page is open, since the script runs with the page's authority; only a Content Security Policy that restricts script sources, plus dropping or sandboxing the third-party script, reduces that (see 5.12).

</details>

---

### Scenario 5.4: Five requests, five redirects

**Level:** Intermediate
**Concepts:** 401 handling, central API client, login-call exception, return path
**Time to attempt:** 10-20 min

**Situation**
In an invoicing app the dashboard fires 5 requests in parallel on load. When the 30-minute token has expired, users see the page flicker through several reloads and land on `/login` without a message. Also, typing a wrong password on the login form reloads the page and the error message disappears. The API client:

```ts
export async function buggyApi(path: string, init: RequestInit = {}, redirect = (to: string) => {}) {
  const res = await fetch(path, { ...init, headers: { ...init.headers, Authorization: `Bearer ${token}` } });
  if (res.status === 401) {
    token = null;
    redirect("/login");   // in production: window.location.href = "/login"
  }
  return res;
}
```

**Your task**
1. List every problem with this client from the symptoms above and the code.
2. Rewrite it so an expired session triggers exactly one redirect, keeps the user's place, and does not interfere with login errors.
3. Decide: should the client call `window.location.href` or a router navigation? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- How many 401 responses does one expired dashboard load produce?
- What status does the server return for a wrong password?
- A hard navigation destroys all in-memory state; what does that do to the error message?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Three bugs. (1) Five parallel calls each get a 401, so the handler runs five times; in the real app that is five hard redirects. (2) The login call itself returns 401 for a wrong password, which is not an expired session, so the user is bounced and the error is lost. (3) The caller gets a raw `Response` back after the redirect was started, so components continue to run with an error response (and often render "undefined"). Also, the return path is lost.

Observed in Vitest with a fetch stub that always answers 401: the buggy client called `redirect` 5 times; the fixed client calls the handler 1 time for 5 parallel requests.

**Answer:**

```ts
export class ApiError extends Error {
  constructor(public status: number, message: string) { super(message); }
}

type Handler = (returnTo: string) => void;
let onExpired: Handler = () => {};
let expiredFired = false;
export const setExpiredHandler = (h: Handler) => { onExpired = h; };
export const resetExpiredGuard = () => { expiredFired = false; }; // call after a new sign-in

export async function api(path: string, init: RequestInit = {}, returnTo = "/"): Promise<Response> {
  const isLogin = path.startsWith("/api/auth/login");
  const headers = new Headers(init.headers);
  if (token && !isLogin) headers.set("Authorization", `Bearer ${token}`);
  const res = await fetch(path, { ...init, headers });
  if (res.status === 401 && !isLogin) {
    if (!expiredFired) {
      expiredFired = true;
      token = null;
      onExpired(returnTo);   // the router layer navigates to /login with state
    }
    throw new ApiError(401, "Session expired");
  }
  if (!res.ok) throw new ApiError(res.status, await res.text());
  return res;
}
```

Observed: 5 rejected promises of type `ApiError`, 1 handler call carrying `"/orders?page=2"`, and the login 401 rejects with an `ApiError` without calling the handler. The handler is registered by the component layer (a small `useEffect` that calls `navigate("/login", { state: { from } })` and shows "Your session expired"), so there is no hard reload, in-memory state such as form drafts survives, and the error message can be displayed. Use `window.location` only when you need to throw away all state on purpose.

**Why the alternatives fail:**
- "Debounce the redirect": hides the symptom but still treats the login 401 as expiry.
- "Catch 401 in every component": 40 copies of the same rule, and one will be forgotten.
- "Check the token's `exp` before each call": useful as an optimisation, but the server decides (clock skew, revocation); you still need the 401 path.

**Trade-offs:** A module-level guard is simple but is global state; tests must reset it, and it must be re-armed after sign-in. Throwing means every caller needs error handling, which is the point: a failed call is an error, not data.

**Common mistakes:**
- Handling 401 and 403 the same way (403 means "signed in but not allowed": show a message, do not sign out).
- Redirecting before saving the return path.
- Retrying the login call on 401.

**Follow-up twist:** After re-login the guard stays `true`, so the next expiry is ignored. How do you fix it? Call `resetExpiredGuard()` on successful sign-in (or reset it whenever a new token is set).

</details>

---

### Scenario 5.5: The pen tester who became "Admin"

**Level:** Intermediate
**Concepts:** role-based UI vs authorization, JWT is not encrypted, forged claims
**Time to attempt:** 10-20 min

**Situation**
A security tester sends you this finding for your ticketing back office: "Edited the `role` claim in the stored JWT from `Customer` to `Admin`, reloaded, and the admin button appeared." Your toolbar reads the role from the token to decide what to show:

```tsx
export function decodeClaims(token: string): Claims {
  return JSON.parse(b64urlToUtf8(token.split(".")[1]));   // decode only
}

export function AdminToolbar({ token, onDeleteAll }: { token: string; onDeleteAll: () => void }) {
  const claims = decodeClaims(token);
  return (
    <div>
      <button>View my orders</button>
      {claims.role === "Admin" && <button onClick={onDeleteAll}>Delete all orders</button>}
    </div>
  );
}
```

A manager asks for a severity rating and says "just verify the signature in the browser". The API is an ordinary JWT-protected service that validates the signature and checks the role for the delete endpoint.

**Your task**
1. Predict exactly what the tester sees after the edit, and what happens when they click the button.
2. Decide the severity and what you change in the front end. Is client-side signature verification a fix?
3. What must be true on the server for this finding to be harmless?

<details>
<summary>Hints (try first without opening)</summary>

- A JWT has three parts. Which parts are encoded, which are signed, and who holds the signing key?
- Ask: who controls the JavaScript that runs the check?
- What does a server do with a token whose payload no longer matches its signature?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** A JWT payload is base64url-encoded, not encrypted: anyone can read it and anyone can edit it. The integrity comes from the signature, which only a party with the key (or the public key, for asymmetric algorithms) can check. The browser code only decodes, so it believes whatever the stored string says.

I built a forged token (payload edited to `Admin`, original signature kept) and rendered the toolbar. Observed: the customer token shows only "View my orders"; the forged token shows "Delete all orders" and the click handler runs. A stand-in server that compares the token to the issued one answered 401 (a real API validating the signature rejects the token for the same reason; behaviour of your real API is from documentation, test it).

**Answer:**
1. The tester sees the admin button. Clicking it sends a request with a token whose signature no longer matches, so the API answers 401 (invalid signature) and no data is deleted. Even with a valid customer token and an unforged request to the delete endpoint, a correct server answers 403.
2. Severity: low or informational as a UI finding, provided the server enforces. It becomes critical only if some endpoint trusts the UI. Front-end changes: treat role-based rendering as navigation convenience; fetch the current user (`GET /me`) instead of trusting decoded claims for anything but display; handle 401 and 403 from every action with a clear message; add API tests that call each admin endpoint with a customer token and expect 403.
3. The server must validate the signature, expiry, issuer and audience on every request, check the role or policy on every protected endpoint (not only the one the UI shows), and check ownership of data (a customer must not read another customer's order by changing an id).

**Why the alternatives fail:**
- Client-side signature verification with a public key: the attacker owns the browser and can edit or delete the check, so it protects nothing. With a shared HMAC secret it is worse: the secret ships in the bundle and anyone can sign admin tokens.
- Hiding the admin code from the bundle: lazy-loading admin code reduces download size, but the API calls it makes can be replayed by hand. Hiding is not authorization.
- Removing the role from the token: you lose a convenient hint, but the server still needs to know the role (it can read it from its own store instead).

**Trade-offs:** `GET /me` costs one request and a loading state, but it gives the UI a source of truth that cannot be forged by editing local data. UI hiding stays valuable for usability; just never rely on it.

**Common mistakes:**
- Putting secrets or sensitive data in the JWT payload because "it is signed" (signed is not secret).
- Treating a 403 as "log the user out".
- Using `atob` directly on UTF-8 payloads (it breaks on non-ASCII; decode through `TextDecoder` as the sample does).

**Follow-up twist:** The tester changes the order id in `/orders/1002` to `/orders/1001` and sees someone else's order. Whose bug is it? The server's: object-level authorization is missing. The route guard cannot know who owns an order; the API must check the owner on every read.

</details>

---

### Scenario 5.6: The login route that never loads

**Level:** Intermediate
**Concepts:** layout routes, redirect loop, `RequireRole`, 403 vs login redirect
**Time to attempt:** 10-20 min

**Situation**
A clinic-booking front end has routes for patients and an `/admin/users` area for staff. A developer wrapped all routes in one guard to "protect everything" and the app now hangs at startup for signed-out users. You are shown the route table and guard:

```tsx
function RequireAuth({ session }: { session: Session }) {
  const loc = useLocation();
  return session ? <Outlet /> : <Navigate to="/login" replace state={{ from: loc.pathname }} />;
}

const routes: RouteObject[] = [
  { element: <RequireAuth session={null} />, children: [
    { path: "/login", element: <p>Login</p> },
    { path: "/",      element: <p>Home</p> },
  ] },
];
```

Separately, the team wants `/admin/users` visible only to `Admin`.

**Your task**
1. Predict what happens for a signed-out user at `/`, and explain why.
2. Restructure the routes so the guard is declared once and the admin area is nested. Draw the route tree.
3. Decide: a signed-in `Customer` opens `/admin/users`. Redirect to `/login`, to `/`, or show a 403 page? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Which route does `Navigate` send the user to, and is that route inside the guard?
- Layout routes (no `path`) wrap their children with an `<Outlet />`.
- Consider what a signed-in user would see if "not allowed" meant "go to login".

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `/login` is a child of the guard. A signed-out visitor at `/` is redirected to `/login`; that route is also behind the guard, so the guard redirects to `/login` again, and so on. Public routes must sit outside the guard.

When I ran the broken table in a Vitest/jsdom test with an unauthenticated session, the console filled with React's "Maximum update depth exceeded" warning and the test did not finish (I stopped it after about 50 seconds), so I removed that case from the suite rather than keep a hanging test. In a browser expect a frozen or spinning page rather than a login form (the browser behaviour is from documentation, the loop in jsdom was observed).

**Answer:**

```
routes
|-- /login                      (public)
`-- <RequireAuth>               (layout route, no path)
    |-- /                       Home
    `-- <RequireRole Admin>     (layout route, no path)
        `-- /admin/users        Users admin
```

```tsx
function RequireRole({ session, role }: { session: Session; role: "Admin" }) {
  if (session?.role !== role) return <p>403 Not allowed</p>;
  return <Outlet />;
}

const routes = (session: Session): RouteObject[] => [
  { path: "/login", element: <p>Login</p> },
  { element: <RequireAuth session={session} />, children: [
    { path: "/", element: <p>Home</p> },
    { element: <RequireRole session={session} role="Admin" />, children: [
      { path: "/admin/users", element: <p>Users admin</p> },
    ] },
  ] },
];
```

Observed with `createMemoryRouter` at `/admin/users`: `null` session shows "Login", `{role: "Customer"}` shows "403 Not allowed", `{role: "Admin"}` shows "Users admin".

Decision for the signed-in customer: show a 403 page (or a short "you do not have access" screen with a link home). Sending them to `/login` is misleading: they are signed in, and a login page that redirects signed-in users back would create a new loop.

**Why the alternatives fail:**
- Repeating `<RequireAuth>` around every route element: easy to forget one, and each wrapper re-runs the same logic.
- Putting an `if (path === "/login") return <Outlet />` exception inside the guard: works, but the route table no longer tells the truth about which routes are public.
- Redirecting a customer silently to `/`: the user cannot tell why the link did nothing, and bookmarks to admin pages look broken.

**Trade-offs:** Layout routes make the structure explicit and testable, at the price of one more nesting level to understand. A 403 page reveals that the admin area exists; if that matters, return the same "not found" page for both cases.

**Common mistakes:**
- Treating "not signed in" and "signed in but not allowed" as one condition.
- Reading the session in the guard from a place that is only populated after the first render (see 5.1).
- Forgetting a catch-all `*` route, so unknown URLs render nothing.

**Follow-up twist:** A signed-in user opens `/login`. What should happen? Redirect them to the home page (or their saved `from`), with a check so this redirect does not itself fall into a loop: only redirect when the session exists, and send them to a route inside the guard that does not redirect back.

</details>

---

### Scenario 5.7: The login link that sends users elsewhere

**Level:** Advanced
**Concepts:** open redirect, URL parsing, `//` and backslash tricks
**Time to attempt:** 20-40 min

**Situation**
After sign-in, a library app sends users to `?returnTo=/loans` so they continue where they were. The check below was added after a security review: "only relative paths are allowed". An attacker sends staff phishing e-mails with `https://library.example/login?returnTo=//evil.example/library-login`. After entering real credentials on the genuine page, staff land on a look-alike site that says "session expired, please sign in again".

```ts
export function weakReturnTo(raw: string | null): string {
  return raw && raw.startsWith("/") ? raw : "/";
}
// after login:  window.location.assign(weakReturnTo(params.get("returnTo")));
```

**Your task**
1. Explain why `weakReturnTo("//evil.example/library-login")` passes the check and still leaves your site.
2. List at least four more inputs an attacker might try and which of them the check also lets through.
3. Write a validator and decide: allow-list of paths, or origin comparison? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- How does a browser interpret `//host/path` when it is used as a URL?
- Browsers remove tabs and newlines inside URLs and treat `\` like `/` for web URLs. Try the WHATWG `URL` constructor.
- A robust check lets the URL parser decide where the string points, then compares origins.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `//evil.example/x` begins with `/`, so `startsWith("/")` is true. But a string starting with two slashes is a scheme-relative URL: resolved against `https://library.example/` it becomes `https://evil.example/x`. Backslash and whitespace variants exploit the parser's normalisation. The only trustworthy check is "resolve it the way the browser will, then compare the origin".

I ran each input through both validators (origin `https://shop.example` in the test) and resolved the weak result:

```
"/orders?page=2#top"   weak -> same as input    safe -> "/orders?page=2#top"  | weak resolves to https://shop.example
"//evil.example/phish" weak -> "//evil.example/phish"  safe -> "/"  | weak resolves to https://evil.example
"/\\evil.example"      weak -> "/\\evil.example"      safe -> "/"  | weak resolves to https://evil.example
"/\t/evil.example"     weak -> "/\t/evil.example"     safe -> "/"  | weak resolves to https://evil.example
"https://evil.example" weak -> "/"   safe -> "/"
"javascript:alert(1)"  weak -> "/"   safe -> "/"
"orders"               weak -> "/"   safe -> "/orders"
```

So the weak check also passes `/\evil.example` and `/<TAB>/evil.example`. (It happens to reject absolute `https:` and `javascript:` values, because they do not start with `/`.)

**Answer:**

```ts
export function safeReturnTo(raw: string | null, appOrigin: string): string {
  if (!raw) return "/";
  let url: URL;
  try {
    url = new URL(raw, appOrigin);
  } catch {
    return "/";
  }
  if (url.origin !== appOrigin) return "/";
  const path = url.pathname + url.search + url.hash;
  // "/.//evil.example" keeps our origin, but its normalised path is "//evil.example":
  // check that the string we are about to return still points at our origin.
  if (new URL(path, appOrigin).origin !== appOrigin) return "/";
  return path;
}
// use: navigate(safeReturnTo(params.get("returnTo"), window.location.origin), { replace: true })
```

The second origin check matters. The parser removes `.` and `..` segments, so `/.//evil.example/x` and `/a/..//evil.example` both parse with your own origin and the pathname `//evil.example/x`. Returning that pathname without re-checking would hand the caller a scheme-relative URL again (checked in Node 24: without the second check the function returned `//evil.example/x`, which resolves to `https://evil.example`; with it, `/`). Validate the value you return, not only the value you received.

Decision: origin comparison after real parsing, because it is the same algorithm the browser uses. Prefer navigation state (5.1) over a query parameter where you control both sides, and still validate whatever you read. Optionally layer an allow-list of known route prefixes (`/loans`, `/books`) on top for apps with a small, stable set of destinations.

I also called `router.navigate()` with attacker strings on a memory router in React Router 7.18.7: `//evil.example/phish`, `https://evil.example/x` and `/\evil.example` (with the backslash) all threw "External navigation is not allowed". That is a useful defence in depth for router navigation, but behaviour differs across router versions and across `window.location.assign`, anchors and server redirects, so do not rely on it.

**Why the alternatives fail:**
- Blacklisting `//`: misses `/\`, tab and newline variants and whatever the next parser quirk is.
- Checking that the value does not contain `://`: `//evil.example` has no `://`.
- Allowing only `startsWith("/") && !startsWith("//")`: still lets `/\evil.example` through, which browsers normalise to `//evil.example` (resolved above with the URL parser).

**Trade-offs:** Parsing costs a few microseconds and adds a small function to test; the benefit is closing a whole class of phishing helpers. Redirecting unknown destinations to `/` quietly sometimes surprises users with a typo in the link, which is the right failure mode.

**Common mistakes:**
- Validating only on the front end while the server also issues redirects from a `next` parameter (it needs the same check).
- Returning the raw input instead of the parsed `pathname + search + hash`, or returning the parsed path without checking that it does not itself start with `//` (the `/.//evil.example` case above).
- Not testing the odd inputs (tab, backslash, mixed case, encoded slashes).

**Follow-up twist:** Is `/%2F%2Fevil.example` dangerous? In the URL parser, encoded slashes stay encoded in the path and the host remains your own, so origin comparison keeps it on your site. But if any later code decodes the string before using it as a URL, the decoded `//evil.example` becomes dangerous again: never decode and then reuse.

</details>

---

### Scenario 5.8: Works in dev, "Failed to fetch" in staging

**Level:** Advanced
**Concepts:** CORS, preflight, dev proxy, error responses without CORS headers
**Time to attempt:** 20-40 min

**Situation**
A warehouse-inventory SPA at `https://app.stock.example` calls an API at `https://api.stock.example`. In development everything works because Vite proxies `/api` to the backend, so the browser sees one origin. In staging, the first call (login) works, but the dashboard shows "Failed to fetch" for every authenticated call, and later even a 500 response from the API shows up in the console as a CORS error instead of an HTTP status. A colleague proposes `mode: "no-cors"`; another proposes a public CORS proxy; the back-end team says "we added `Access-Control-Allow-Origin: *`".

```ts
// vite.config.ts (dev only)
export default defineConfig({ server: { proxy: { "/api": "http://localhost:5080" } } });

// client
fetch("https://api.stock.example/items", {
  headers: { Authorization: `Bearer ${token}`, "Content-Type": "application/json" },
});
```

```
Browser                                             API
  |  OPTIONS /items  (preflight)                     |
  |  Origin: https://app.stock.example               |
  |  Access-Control-Request-Method: GET              |
  |  Access-Control-Request-Headers: authorization,  |
  |                                  content-type    |
  |------------------------------------------------->|
  |  204  + Access-Control-Allow-Origin: <origin>    |
  |       + Access-Control-Allow-Headers: ...        |
  |<-------------------------------------------------|
  |  GET /items   (only if preflight allowed it)     |
  |------------------------------------------------->|
```

**Your task**
1. Explain why login works and the authenticated calls fail, using the preflight picture.
2. Explain why the 500 looks like a CORS error and what the console hides.
3. Decide between: configuring CORS on the API, a same-origin reverse proxy in front of both, `no-cors`, or a public proxy. Justify.
4. Make the client report a sensible message for these failures.

<details>
<summary>Hints (try first without opening)</summary>

- Which requests are "simple" and skip the preflight, and what does an `Authorization` header do to that?
- A browser applies the CORS check to every cross-origin response, including error responses.
- `Access-Control-Allow-Origin: *` has a limit when credentials are involved.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** (All browser behaviour here is from documentation; jsdom does not implement CORS.) A cross-origin `fetch` with a header such as `Authorization`, or with `Content-Type: application/json`, is not a "simple" request, so the browser first sends an `OPTIONS` preflight. If the API does not answer the preflight with matching `Access-Control-Allow-Origin`, `Access-Control-Allow-Methods` and `Access-Control-Allow-Headers`, the real request is never sent. The login call likely worked because the server answered that route's preflight or it was a simple request (for example a form-encoded POST), while the authenticated calls ask for `authorization` and the allow-list did not include it, or the origin was not configured for the staging host. Note that a bare `Access-Control-Allow-Origin: *` is not enough on its own: the preflight must also list the requested headers, and a wildcard `*` in `Access-Control-Allow-Headers` does not cover `Authorization`, which has to be named explicitly (from documentation).

The 500 looks like a CORS error because the browser checks CORS headers on every response, and many frameworks add them in middleware that runs only on successful pipelines; an exception handler that produces the 500 skips that middleware. The page's JavaScript receives a network error (`TypeError`) and the status code is hidden from it, so only the browser's developer tools show the underlying cause. The dev proxy hid all of this: same origin means no CORS at all.

**Answer:** Decision: fix it where the policy belongs, on the server (or in front of it), not in the client. Two good options:
- Configure the API with an exact allow-list: origin `https://app.stock.example` (not `*` when credentials are used), methods `GET, POST, PUT, DELETE`, headers `Authorization, Content-Type`, `Vary: Origin`, and make sure the CORS middleware also covers error responses and answers `OPTIONS` before authentication.
- Or put both behind one origin with a reverse proxy (`/api` forwarded to the API). Then there is no CORS in staging or production, and the dev setup matches reality.

For this app pick the same-origin proxy if the hosting allows it (fewer moving parts, no preflight latency, cookies simpler); pick explicit CORS if the API serves several front ends.

The client side cannot read the reason, so say so honestly:

```ts
export async function call(url: string, init?: RequestInit): Promise<Response> {
  let res: Response;
  try {
    res = await fetch(url, init);
  } catch (e) {
    if (e instanceof TypeError) {
      throw new ApiException({
        kind: "network",
        hint: `Could not reach ${new URL(url, location.href).origin}. Check the network tab: CORS, offline or server down look the same here.`,
      });
    }
    throw e;
  }
  if (!res.ok) throw new ApiException({ kind: "http", status: res.status, detail: await res.text() });
  return res;
}
```

Observed in Vitest: a `TypeError("Failed to fetch")` becomes `{ kind: 'network', hint: 'Could not reach https://api.shop.example. Check the network tab: CORS, offline or server down look the same here.' }`, and a 403 keeps `{ kind: 'http', status: 403, detail: 'nope' }`.

**Why the alternatives fail:**
- `mode: "no-cors"`: you get an opaque response whose body and status you cannot read, and non-simple headers like `Authorization` are not allowed; it "stops the error" by making the data unusable.
- A public CORS proxy: you send your users' tokens to a third party.
- `Access-Control-Allow-Origin: *`: fine for public, credential-free data, but browsers refuse `*` for credentialed requests, and it advertises the API to every site.
- Reflecting any `Origin` header back with credentials allowed: effectively disables the protection.

**Trade-offs:** The proxy adds one network hop to maintain and makes the API's origin invisible to the front end; explicit CORS keeps a clean separation but needs each environment's origins listed and tested. CORS is a browser rule protecting users: `curl` ignores it, so it never replaces authentication on the server.

**Common mistakes:**
- Testing only in dev through the proxy.
- Adding CORS headers in the front end (they are response headers; the client cannot grant itself access).
- Allowing `localhost` origins in production configuration.

**Follow-up twist:** After the fix, the preflight succeeds but responses are not readable for one custom header you wanted to show. Why? Cross-origin responses expose only a short list of safe headers; the server must add `Access-Control-Expose-Headers` for the others (from documentation).

</details>

---

### Scenario 5.9: Moving to cookies: do we need CSRF protection?

**Level:** Advanced
**Concepts:** SameSite, CSRF token header, double-submit cookie, credentials mode
**Time to attempt:** 20-40 min

**Situation**
Following the earlier storage review, an invoicing team will move the session from `localStorage` to an `HttpOnly; Secure` cookie. The SPA (`https://app.billing.example`) and the API (`https://api.billing.example`) are same-site (same registrable domain, different subdomains). Some engineers say "cookies need CSRF tokens"; others say "SameSite fixes that, skip it". The API has `POST /invoices/{id}/send` and `DELETE /invoices/{id}`.

```
Attacker page (https://evil.example)
   <form method="POST" action="https://api.billing.example/invoices/7/send">
        |
        |  user is signed in at billing.example, clicks the attacker's link
        v
Browser sends POST to api.billing.example
   + cookies for that site?   <- depends on SameSite attribute and site relation
   + custom header X-XSRF-TOKEN?  <- a cross-site HTML form cannot set one
```

**Your task**
1. Decide whether CSRF protection is needed and which layers you add. Justify each layer.
2. Write the front-end half: the fetch wrapper that attaches the token to unsafe methods.
3. Explain what `SameSite=Lax` does and does not cover here.

<details>
<summary>Hints (try first without opening)</summary>

- "Site" and "origin" are different words. Are `app.` and `api.` the same site?
- What can an HTML form do, and what can it not do (headers, JSON content type)?
- If the double-submit cookie must be readable by your script, can it be HttpOnly?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** CSRF needs a request the browser sends with the victim's credentials without the victim's intent. Cookies are attached automatically, so yes, the risk is real after the move. Layers, from documentation: (1) `SameSite=Lax` (or `Strict`) stops the cookie from being sent on cross-site `POST` and sub-requests, which already blocks the simple form attack from `evil.example`. (2) A CSRF token sent in a custom header requires JavaScript and, cross-origin, a CORS preflight that the attacker's origin will fail. (3) The server verifies an `Origin` or `Referer` header against the allow-list on unsafe methods.

Why not rely on layer 1 only: `SameSite` defines "same site" by registrable domain, so any compromised or user-content subdomain of `billing.example` is same-site and can send cookies; older browsers and some flows (top-level GET navigations under Lax) behave differently; and a state-changing GET endpoint would be reachable from a link click.

**Answer:** Keep all three; add the token header. The standard pattern is double-submit: the server sets a readable (non-HttpOnly) cookie `XSRF-TOKEN`, the client copies it into the `X-XSRF-TOKEN` header, and the server compares header and a value it can verify (cookie, or a server-stored token). Prefer a token the server can tie to the session (stored server-side, or signed with a server secret together with the session id): a plain "header equals cookie" comparison can be defeated by anyone able to set a cookie for the parent domain, which is the same compromised-subdomain case described above (from documentation: OWASP calls the safe variant the signed double-submit cookie). The front-end half:

```ts
const SAFE = new Set(["GET", "HEAD", "OPTIONS"]);

function readCookie(name: string): string | null {
  const m = document.cookie.match(new RegExp(`(?:^|; )${name}=([^;]*)`));
  return m ? decodeURIComponent(m[1]) : null;
}

export function apiFetch(path: string, init: RequestInit = {}): Promise<Response> {
  const method = (init.method ?? "GET").toUpperCase();
  const headers = new Headers(init.headers);
  if (!SAFE.has(method)) {
    const csrf = readCookie("XSRF-TOKEN");
    if (csrf) headers.set("X-XSRF-TOKEN", csrf);
  }
  return fetch(path, { ...init, headers, credentials: "same-origin" });
}
```

Observed in Vitest with the cookie `XSRF-TOKEN=abc%3D123`: a `GET` has no `X-XSRF-TOKEN`; a `post` (lower case, normalised) sends `abc=123` with `credentials: "same-origin"`. For a cross-origin API (the stated setup uses `api.` as a different origin) use `credentials: "include"` and a CORS policy with an exact origin and `Access-Control-Allow-Credentials: true` (5.8). Note that JavaScript on `app.` cannot read a cookie set for `api.` unless the cookie's `Domain` covers both, or the token is delivered in a response body or header instead.

**Why the alternatives fail:**
- "SameSite is enough": see the subdomain and GET cases above.
- "CSRF cannot happen with JSON": an attacker can post a form with `enctype="text/plain"` that some servers parse as JSON; do not rely on content types.
- Tokens in every GET URL: leaks via history and `Referer`, and GET should not change state anyway.

**Trade-offs:** The cookie model removes script-readable credentials but adds CSRF plumbing, CORS credentials rules and a server-side token check. The bearer-in-memory model (5.3) has no CSRF surface but needs refresh handling. Pick one consciously.

**Common mistakes:**
- Making the XSRF cookie HttpOnly (the client then cannot copy it into the header).
- Applying the token to every method and breaking caching of `GET`.
- Skipping the server-side comparison and only sending the header.

**Follow-up twist:** An XSS bug exists in the app. Does the CSRF token help? No. Injected script runs on your origin, so it can read the token cookie and send authenticated, token-carrying requests. CSRF defences do not stop XSS; they stop other origins.

</details>

---

### Scenario 5.10: Five parallel refreshes and a revoked session

**Level:** Expert
**Concepts:** single-flight refresh, rotating refresh tokens, retry once
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking dashboard uses 15-minute access tokens and rotating refresh tokens: each refresh token works once; if the server sees one used twice, it assumes theft and revokes the whole session. The dashboard fires 5 requests in parallel when it mounts. After a lunch break the access token has expired. The team's wrapper refreshes on 401, retries, and works in manual tests with a single request. In production, users who come back from lunch are signed out about half the time. The wrapper:

```ts
return async function authFetch(url: string, init?: RequestInit): Promise<Response> {
  const res = await send(url, init);
  if (res.status !== 401) return res;
  try {
    await refresh();            // naive: every caller starts its own refresh
  } catch {
    tokens.current = null;
    onSessionExpired();
    return res;
  }
  return send(url, init);
};
```

```
t0   req1 --401--> refresh(R1) ----> OK -> R2
t0   req2 --401--> refresh(R1) ----> reuse detected -> session revoked
t0   req3 --401--> refresh(R1) ----> 401
t0   req4 --401--> refresh(R1) ----> 401
t0   req5 --401--> refresh(R1) ----> 401
```

**Your task**
1. Explain the failure, including why it is only "about half the time" and why single-request tests pass.
2. Implement a fix so that N parallel 401s cause exactly one refresh. Show the changed code.
3. Decide: what happens to a request that is already in flight when the refresh completes, and which requests may be retried safely?
4. What do you do when the refresh itself fails?

<details>
<summary>Hints (try first without opening)</summary>

- You want all waiting callers to share one promise.
- When should the shared promise be cleared?
- A retry loop without a limit can hammer the server forever.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Each of the five 401s starts its own refresh with the same refresh token. The server accepts the first and, on rotation, invalidates it; the other four then present a used token, which the server reads as theft and revokes the session. Whether the user gets signed out depends on timing: only when two or more refreshes overlap (a manual single-request test never overlaps; a slow server and parallel mounts make overlap likely). The fix is to share one refresh.

I implemented both versions against a fake server with rotating refresh tokens and 5 parallel requests with an expired access token. Observed:

```
naive refresh calls: 5 | statuses: 200,401,401,401,401 | expired: 4
single refresh calls: 1 | statuses: 200,200,200,200,200 | expired: 0
```

**Answer:**

```ts
let inFlight: Promise<Tokens> | null = null;

const doRefresh = async () => {
  const t = await refreshCall(tokens.current!.refresh);
  tokens.current = t;
  return t;
};
const refresh = () => {
  inFlight ??= doRefresh().finally(() => { inFlight = null; });
  return inFlight;
};
const send = (url: string, init?: RequestInit) =>
  fetch(url, { ...init, headers: { ...init?.headers, Authorization: `Bearer ${tokens.current?.access}` } });
```

The `authFetch` body is unchanged: `await refresh()` now returns the same promise to all five callers, and the retry reads `tokens.current` again, so it uses the new access token. The retry happens once (there is no loop): if the retried request is also 401, that is returned to the caller as a real failure.

Requests already in flight when the refresh finishes either succeed (token still valid on the server) or 401 and join the next refresh cycle; because `inFlight` is cleared in `finally`, a second expiry later starts a new refresh normally. Safe to retry: idempotent methods (`GET`, `PUT`, `DELETE`) and requests with a replayable body (a string or `FormData`, not a consumed stream). For a non-idempotent `POST` that already reached the server before the token expired the retry is safe only because a 401 means the server rejected it before doing work; still, use an idempotency key if the business action must not be repeated. If the refresh fails: clear tokens, call `onSessionExpired` once, and return the failure; do not retry.

**Why the alternatives fail:**
- A boolean `isRefreshing` flag without a shared promise: callers that arrive during the refresh must wait for its result, otherwise they proceed with the old token and fail.
- Refreshing proactively on a timer: reduces 401s but does not remove the race (tabs, sleeping laptops, clock skew).
- Disabling rotation: removes the race and also removes theft detection; a security decision, not a bug fix.

**Trade-offs:** Module state `inFlight` is shared across everything that imports the client, including tests (reset it between tests). With several tabs the single-flight is per tab, so rotation can still race across tabs; mitigate with a short server-side grace window for the previous refresh token, or coordinate through `BroadcastChannel` or a Web Lock (from documentation).

**Common mistakes:**
- Clearing `inFlight` only on success, so a failed refresh blocks all later refreshes.
- Retrying with the stale `Authorization` header (reading the token before the refresh).
- Retrying forever instead of once.

**Follow-up twist:** Two browser tabs wake up at once. Does single-flight help? Not across tabs, since each has its own `inFlight`. Use a cross-tab lock (`navigator.locks.request("refresh", ...)`, from documentation) or let the server tolerate the immediately previous refresh token for a few seconds.

</details>

---

### Scenario 5.11: Logged out in one tab, still Alice in the other

**Level:** Expert
**Concepts:** cross-tab sign-out, `storage` event, per-user cache clearing
**Time to attempt:** 20-40 min

**Situation**
In a shared-reception clinic, staff sign in on a front-desk PC, often with two tabs open. A receptionist, Alice, signs out in tab A and leaves. The next person, Bob, signs in in tab A. Two bugs are reported: (1) tab B still shows Alice's name and appointments after Alice signed out; (2) after Bob signs in, the appointments list for a moment shows Alice's patients. The session is kept in `localStorage`, and the app has a module-level cache:

```ts
const appointmentsCache = new Map<string, Appointment[]>();   // key: "list"

export function useAppointments() {
  const cached = appointmentsCache.get("list");
  // ... fetch if missing, then appointmentsCache.set("list", data)
}
```

This is a privacy incident, not just a UX glitch.

**Your task**
1. Explain both bugs.
2. Design the fix: a session store that notifies other tabs, and a way to clear per-user caches. Show the code.
3. Decide: what should sign-out do besides clearing the local session?
4. Would the cross-tab fix work if the app used `sessionStorage`? Why or why not?

<details>
<summary>Hints (try first without opening)</summary>

- The `storage` event is delivered to other documents of the same origin, not to the tab that made the change.
- A cache key without the user in it is shared by every user of the page.
- `useSyncExternalStore` is made for subscribing to an external store.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** (1) Tab B read the session once into React state at startup and nothing tells it that another tab changed `localStorage`. (2) The module cache lives as long as the tab; signing out removes the token but not the data, and the cache key is the same for every user, so Bob's first render reads Alice's list.

**Answer:**

```ts
const KEY = "session";
const listeners = new Set<() => void>();
const caches = new Set<Map<string, unknown>>();
export function registerCache(c: Map<string, unknown>) { caches.add(c); }

function read(): string | null { try { return localStorage.getItem(KEY); } catch { return null; } }
let snapshot = read();

function emit(next: string | null) {
  if (next === snapshot) return;
  snapshot = next;
  caches.forEach((c) => c.clear());     // never let one user's data outlive the session
  listeners.forEach((l) => l());
}

export function signIn(userId: string) { localStorage.setItem(KEY, userId); emit(userId); }
export function signOut() { localStorage.removeItem(KEY); emit(null); }

window.addEventListener("storage", (e) => {
  if (e.key === KEY || e.key === null) emit(read());   // null key = storage cleared
});

// defined once at module level: an inline subscribe function would resubscribe on every render
const subscribe = (l: () => void) => { listeners.add(l); return () => { listeners.delete(l); }; };
const getSnapshot = () => snapshot;

export function useSession(): string | null {
  return useSyncExternalStore(subscribe, getSnapshot);
}
```

Observed in Vitest: after a simulated `storage` event (`key: "session"`, `newValue: null`), a component using `useSession()` switched from "signed in as alice" to "please sign in"; after `signIn("alice")`, `signOut()`, `signIn("bob")` the registered cache had 0 entries. (jsdom lets the test dispatch the event by hand; real delivery between windows is from documentation.)

Sign-out should also: call the server to revoke the refresh token or session (clearing local storage does not invalidate a stolen copy), cancel in-flight requests with an `AbortController` so late responses are not written into the next user's cache, and navigate to the login route. In addition, include the user id in cache keys (`["appointments", userId]`) so a bug in clearing cannot leak data across users.

**Why the alternatives fail:**
- Polling `localStorage` every second: wasteful and still leaves a gap.
- Reloading the page on sign-out: fixes the cache by destroying it, but only in the tab that signed out; other tabs still need a signal.
- Clearing the cache on sign-in only: Alice's data sits in memory, readable through the dev tools, until the next sign-in.

**Trade-offs:** `localStorage` gives cross-tab consistency but the token is shared by all tabs and persists after the browser closes; `sessionStorage` isolates tabs but cannot signal them. A `BroadcastChannel` message is a cleaner signal than abusing storage events, at the cost of one more API (from documentation).

**Common mistakes:**
- Expecting the `storage` event in the tab that wrote the value.
- Clearing the token but leaving cached data, queries or form drafts.
- Forgetting responses that arrive after sign-out (they repopulate the cache).

**Follow-up twist:** With `sessionStorage`, is the original bug 1 still possible? Not in that form: each tab has its own copy, so signing out in tab A does not touch tab B at all; tab B remains signed in until its token expires or the server revokes the session. That is why server-side revocation matters.

</details>

---

### Scenario 5.12: Rendering rich-text reviews safely

**Level:** Expert
**Concepts:** DOMPurify, allow-lists, `rel="noopener"`, CSP, defence in depth
**Time to attempt:** 20-40 min

**Situation**
Product management wants bold text, lists and links in bookstore reviews, so the API now returns reviews as HTML strings. A quick prototype uses `dangerouslySetInnerHTML={{ __html: review.html }}`. Last month's stored reviews are mostly harmless, but the first red-team sample is:

```html
<p>Great <b>book</b></p><img src=x onerror="alert(1)"><script>alert(2)</script>
<a href="javascript:alert(3)">click</a><a href="https://shop.example/p/1" target="_blank">ok</a>
<svg onload="alert(4)"></svg><b onclick="alert(5)">bold</b>
```

The team can choose: (A) show reviews as plain text only; (B) convert a small Markdown subset to HTML on the client; (C) accept HTML and sanitize with DOMPurify on render, with an allow-list; plus a Content-Security-Policy.

**Your task**
1. Decide between A, B and C for this product request and justify.
2. Implement the sanitizing component with an allow-list and safe links, and show what it outputs for the sample.
3. Explain what a Content-Security-Policy adds, and what it cannot do.
4. Decide where sanitization runs (write time, render time, both).

<details>
<summary>Hints (try first without opening)</summary>

- An allow-list names what is permitted; everything else is dropped.
- Anchors need attention for the URL scheme and for `target="_blank"`.
- Which layer still helps if the sanitizer has a bug?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** The prototype passes attacker-controlled HTML straight to the parser, so each of the five payload fragments (`onerror`, `<script>`, `javascript:`, `onload`, `onclick`) is a way to run code. The feature needs formatting, so option A fails the requirement; B is safer by construction (the markup is generated by your converter, not copied from input) but needs a Markdown renderer and a migration of the API format; C keeps the API format and puts the safety in a maintained library.

**Answer:** Choose C now (it matches the API already returning HTML), with the product agreeing to a small tag allow-list, and consider B as the longer-term format. Implementation:

```tsx
import DOMPurify from "dompurify";
import { useMemo } from "react";

const ALLOWED_TAGS = ["b", "i", "em", "strong", "p", "br", "ul", "ol", "li", "a"];
const ALLOWED_ATTR = ["href", "target", "rel"];

DOMPurify.addHook("afterSanitizeAttributes", (node) => {
  if (node.tagName === "A") {
    node.setAttribute("rel", "noopener noreferrer");
    if (node.getAttribute("target")) node.setAttribute("target", "_blank");
  }
});

export function sanitize(dirty: string): string {
  return DOMPurify.sanitize(dirty, { ALLOWED_TAGS, ALLOWED_ATTR });
}

export function ReviewBody({ html }: { html: string }) {
  const clean = useMemo(() => sanitize(html), [html]);
  return <div dangerouslySetInnerHTML={{ __html: clean }} />;
}
```

Observed output for the sample (DOMPurify 3.5.0 in jsdom):

```html
<p>Great <b>book</b></p><a rel="noopener noreferrer">click</a><a href="https://shop.example/p/1" target="_blank" rel="noopener noreferrer">ok</a><b>bold</b>
```

The `<img onerror>`, `<script>`, `<svg onload>` and the `onclick` attribute are gone; the `javascript:` link survives as an anchor with no `href` (inert); the legitimate link keeps its URL and gains `rel`. The component test rendered 2 anchors, 0 `img`/`script`/`svg` elements and no `href` starting with `javascript`.

A Content-Security-Policy is a response header set by your host (from documentation), for example `default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'self'`. It blocks inline event handlers and scripts from unlisted sources even if a payload slips through, so a sanitizer bug does not become immediate script execution. It cannot: stop HTML injection itself (defacement, fake login forms, CSS tricks), protect against attacks through scripts you allow, or run without work (inline scripts, analytics and Vite's dev server need adjusting). Trusted Types can force all HTML sinks to go through a sanitizer policy, where the browser supports it (from documentation).

Where to sanitize: both. The server sanitizes on write (so stored data is clean for every client such as mobile apps and e-mail) and the front end sanitizes on render (because old rows, imports and future code paths cannot be trusted). Keep the allow-list identical or stricter on the client.

**Why the alternatives fail:**
- Regex stripping: misses new vectors, as seen in 5.2.
- A deny-list of tags ("remove script and iframe"): every missed tag or attribute is a hole. Allow-lists fail closed.
- Sanitizing once at upload only: later changes to the sanitizer, old rows and other writers are not covered.
- CSP alone: it reduces script execution but does not make injected HTML acceptable.

**Trade-offs:** DOMPurify adds a dependency (bundle size and update duty: security libraries need prompt upgrades because browsers' parsers keep revealing new bypass classes), and the `useMemo` sanitizing is a per-render cost for long lists (measure before optimising). A tight allow-list limits what reviewers can write.

**Common mistakes:**
- Sanitizing and then modifying the string (for example appending markup), which reopens the hole.
- Using `target="_blank"` links without `rel`.
- Allowing `style` or `class` attributes "for convenience", which opens CSS-based tricks.

**Follow-up twist:** A reviewer posts a link with `href="https://shop.example.evil.example/"`, which looks like your domain. Does the sanitizer help? No; this is a content problem, not an injection problem. Mitigate by showing the destination host for external links, adding a "leaving this site" step, or restricting links to a domain allow-list.

</details>

---

**Topic 5 summary: patterns to remember**
- Read synchronous session state in the initial state (lazy initializer), and treat "unknown yet" as a separate state from "signed out" when restoring is asynchronous.
- Declare guards once as layout routes, keep public routes (login) outside them, and give "signed in but not allowed" a 403 screen, not a login redirect.
- JSX text and attributes are escaped for you; `dangerouslySetInnerHTML`, URL attributes, `innerHTML` and third-party scripts are not. Use allow-lists (sanitizer, URL schemes), never deny-lists.
- Choose token storage by threat: script-readable storage loses to XSS theft, automatic cookies need CSRF defences; short-lived tokens in memory plus a refresh credential the page cannot read is the usual balance.
- Role checks in the UI are user experience; the server must enforce roles and object ownership on every request. A JWT payload is readable and editable, and only the server can verify it.
- Handle expiry in one place: one redirect, one shared refresh (single-flight), one retry, never for the login call, and keep the user's place with validated return paths (compare parsed origins, never string prefixes).
- CORS is enforced by the browser on every cross-origin response, including errors; fix it on the server or remove it with a same-origin proxy, and never with `no-cors` or public proxies.
- Treat sign-out as data deletion: clear caches, cancel in-flight requests, notify other tabs and revoke on the server.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Build a loop-free, flash-free protected route layout with role guard and safe return path | [ ] | [ ] |
| Explain what is and is not safe to render, and sanitize rich text with an allow-list | [ ] | [ ] |
| Choose token storage and the matching CSRF/XSS defences for a given architecture | [ ] | [ ] |
| Implement central 401 handling with single-flight refresh, cross-tab sign-out and cache clearing | [ ] | [ ] |


---

## Topic 6: React Performance

> **What this topic trains:** finding and fixing the real causes of slow React UIs: needless re-renders, misused memoization, large bundles, huge lists, slow typing and poor Core Web Vitals. The habit it builds is to reason about what React re-renders and why, measure, then apply the smallest fix.

*Verified with React 19.3.1, TypeScript 7.0.2, Vitest 5.1.2, Vite 8.4.0 (jsdom, React Testing Library 16.3.3). Render counts, race conditions, transition behaviour, list windowing and bundle sizes below are real observed output from a throwaway project. Statements about browser timing, Lighthouse or Core Web Vitals are marked "from documentation" because they were not measured.*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Explain why a component re-renders and predict which components in a tree will re-render after a state change.
- [ ] Recognise props that change identity on every render (inline objects, arrays, functions) and fix them.
- [ ] Decide when `memo`, `useMemo` and `useCallback` pay for themselves and when they are noise.
- [ ] Remove derived state and needless effects so each interaction renders once.
- [ ] Prevent a context value from re-rendering consumers that do not need the changed part.
- [ ] Split a bundle with `React.lazy` and per-method imports, and read a build report.
- [ ] Debounce input and cancel stale requests so old responses never overwrite new ones.
- [ ] Choose between virtualization and pagination for large lists and implement windowing.
- [ ] Use `useTransition` and `useDeferredValue` to keep input responsive during heavy renders.
- [ ] Map LCP, CLS and INP symptoms to concrete causes and fixes, and choose a state-subscription design (selectors) for fine-grained updates.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 6.1 | The memoized shelf that renders anyway | Beginner | memo, referential equality, inline objects |
| 6.2 | Who re-renders when the clock ticks? | Beginner | render propagation, children prop, state colocation |
| 6.3 | The search box that renders twice | Beginner | derived state, useEffect misuse, useMemo |
| 6.4 | Which of these deserve memo? | Intermediate | memo, useCallback, useMemo trade-offs, profiling |
| 6.5 | Provider value: who wakes up? | Intermediate | context re-renders, useMemo on value, context splitting |
| 6.6 | The dashboard that got 30% heavier | Intermediate | bundle size, tree shaking, React.lazy, code splitting |
| 6.7 | Typeahead shows the wrong results | Advanced | debounce, race conditions, AbortController, effect cleanup |
| 6.8 | Ten thousand stock rows | Advanced | list virtualization vs pagination, DOM size |
| 6.9 | Predict the tab switch | Advanced | useTransition, Suspense fallback, isPending |
| 6.10 | Typing lags in the invoice table | Expert | useDeferredValue, memo, INP, interruptible rendering |
| 6.11 | The product page fails Core Web Vitals | Expert | LCP, CLS, INP, image loading, field data |
| 6.12 | Cart updates re-render the whole page | Expert | useSyncExternalStore, selectors, store vs context |

---

### Scenario 6.1: The memoized shelf that renders anyway

**Level:** Beginner
**Concepts:** React.memo, referential equality, inline object props
**Time to attempt:** 5-10 min

**Situation**
You work on an online bookstore. The `Shelf` component renders a list of books for a genre and is wrapped in `React.memo` because the profiler showed it is somewhat costly. The page above it has a counter in the header that increments when the user clicks "inc". A teammate says "Shelf is memoized, so the counter cannot re-render it". Yet the React DevTools Profiler shows Shelf rendering on every click. The code is:

```tsx
type Filter = { genre: string }

const Shelf = memo(function Shelf({ filter }: { filter: Filter }) {
  return <p>{filter.genre}</p>
})

function Page() {
  const [n, setN] = useState(0)
  return (
    <>
      <button onClick={() => setN(n + 1)}>inc {n}</button>
      <Shelf filter={{ genre: 'sci-fi' }} />
    </>
  )
}
```

You click the button twice after the first render.

**Your task**
1. How many times does `Shelf` render in total (first render plus two clicks)? Why?
2. Fix it in the smallest way and state how many renders you expect afterwards.
3. Decide: should the fix be `useMemo`, a module-level constant or passing a primitive (`genre="sci-fi"`)? Justify your pick.

<details>
<summary>Hints (try first without opening)</summary>

- `memo` compares each prop with `Object.is`, not by deep equality.
- What does `{ genre: 'sci-fi' }` evaluate to every time `Page` renders?
- Which of the three options needs no hook at all?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** every time `Page` renders, the expression `{ genre: 'sci-fi' }` creates a brand new object. `memo` shallow-compares props with `Object.is`; two different objects with the same content are not equal, so the memo check fails and `Shelf` re-renders. The memo wrapper is paid for and never helps.

**Answer:** observed in the test run: the bad version renders `Shelf` 3 times (1 initial + 2 clicks); after the fix it renders 1 time.

Best fix for this case: pass a primitive, which compares by value.

```tsx
const Shelf = memo(function Shelf({ genre }: { genre: string }) {
  return <p>{genre}</p>
})

<Shelf genre="sci-fi" />
```

If the object really is needed and its content is constant, hoist it out of the component (`const FILTER: Filter = { genre: 'sci-fi' }`), which also gave 1 render. If the content depends on props or state, use `useMemo(() => ({ genre }), [genre])`.

**Why the alternatives fail:**
- Wrapping more things in `memo` does nothing: the problem is the unstable prop, not a missing wrapper.
- `useMemo(() => ({ genre: 'sci-fi' }), [])` works but adds a hook and a dependency array to protect a constant; a module constant is simpler.
- Deep-compare helpers on every prop cost more than the render they save for small components, and hide the real cause.

**Trade-offs:** passing primitives makes the component API flatter (more props, fewer object shapes) but is the cheapest to compare. Hoisting a constant only works when the value never depends on render-time data.

**Common mistakes:**
- Assuming `memo` means "never re-render"; it only skips when all props are `Object.is`-equal.
- Memoizing the child but leaving inline `{}`, `[]` or `() => {}` props in the parent.
- Reaching for `useMemo` first when a primitive or a constant would do.

**Follow-up twist:** the object now includes `onlyInStock: stockFilter` coming from props. What do you use? Answer: `useMemo(() => ({ genre, onlyInStock }), [genre, onlyInStock])`, or better, pass both primitives separately so no memo hook is needed.

</details>

---

### Scenario 6.2: Who re-renders when the clock ticks?

**Level:** Beginner
**Concepts:** render propagation, children prop, state colocation
**Time to attempt:** 5-10 min

**Situation**
A ticketing app has a page with a header, a body and a sidebar. A small `Clock` widget with its own state wraps the body so it can show a banner above it. Every component logs its name when it renders. Here is the code:

```tsx
function Header()  { log.push('Header');  return <h1>h</h1> }
function Body()    { log.push('Body');    return <p>b</p> }
function Sidebar() { log.push('Sidebar'); return <aside /> }

function Clock({ children }: { children: React.ReactNode }) {
  log.push('Clock')
  const [t, setT] = useState(0)
  return <div><button onClick={() => setT(t + 1)}>tick {t}</button>{children}</div>
}

function Page2() {
  log.push('Page2')
  return (
    <>
      <Header />
      <Clock><Body /></Clock>
      <Sidebar />
    </>
  )
}
```

The page has just finished its first render and the log is cleared. The user clicks the tick button once.

**Your task**
1. Predict the exact log after the click.
2. Explain why `Body` is not in the list even though it is rendered inside `Clock`.
3. Decide: if `Clock`'s state were moved up into `Page2` instead, what would change, and which structure would you prefer for a ticking widget?

<details>
<summary>Hints (try first without opening)</summary>

- A state change re-renders the component that owns the state, then its children, unless React can reuse an element.
- Who created the `<Body />` element: `Clock` or `Page2`?
- An element object that is the same reference as last time lets React skip that subtree.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the state lives in `Clock`, so only `Clock` is re-rendered by the click. `Clock` returns the same `children` value it received. That `<Body />` element object was created by `Page2`, which did not render, so it is the identical reference as before. React sees the same element and bails out of that subtree. `Header` and `Sidebar` are siblings created by `Page2`, so they are untouched.

```
Page2                      (no state change here)
 |-- Header                not rendered
 |-- Clock  <-- setT()     RENDERS
 |     '-- Body            same element reference via children -> skipped
 '-- Sidebar               not rendered
```

**Answer:** observed log after the click: `Clock` only.

If the `t` state lived in `Page2`, a click would re-render `Page2`, which creates fresh elements for `Header`, `Clock`, `Body` and `Sidebar`, so all five would render (unless wrapped in `memo`). The structure you prefer is state colocation: keep fast-changing state in the smallest component that needs it (or pass slow subtrees as `children`) so no `memo` is needed at all.

**Why the alternatives fail:**
- "Everything under the state owner re-renders" is only true for elements the owner creates itself; `children` passed from above are exempt.
- "Wrap everything in memo" works but adds comparison work and many wrappers; moving state down costs nothing.

**Trade-offs:** colocating state may require lifting it back up later when two components need it; the `children` pattern makes `Clock` a layout-like component that is slightly less obvious to read.

**Common mistakes:**
- Believing every child of a re-rendering component re-renders regardless of how it was created.
- Putting a frequently changing value (timer, mouse position, input text) in a high-level component "for convenience".
- Using `memo` to hide a state that should be lower in the tree.

**Follow-up twist:** `Clock` stops taking `children` and instead writes `<Body />` itself inside its own JSX. Does `Body` still skip? Answer: no, then `Clock` itself creates the element each render, so `Body` renders on every tick unless it is memoized.

</details>

---

### Scenario 6.3: The search box that renders twice

**Level:** Beginner
**Concepts:** derived state, useEffect misuse, useMemo
**Time to attempt:** 5-10 min

**Situation**
A library catalogue page has a text box filtering 5 books held in memory (in reality about 2,000 titles). The author keeps the filtered list in state and updates it in an effect:

```tsx
function Search() {
  const [q, setQ] = useState('')
  const [shown, setShown] = useState(books)

  useEffect(() => {
    setShown(books.filter(b => b.includes(q)))
  }, [q])

  return (
    <>
      <input value={q} onChange={e => setQ(e.target.value)} />
      <ul>{shown.map(b => <li key={b}>{b}</li>)}</ul>
    </>
  )
}
```

With the profiler open, the author sees two commits per keystroke and, on slow devices, one frame where the input shows the new text but the list is still old.

**Your task**
1. How many renders does one keystroke cause, and why?
2. Rewrite the component so one keystroke causes one render.
3. Decide whether the filter should be wrapped in `useMemo` for 2,000 titles. Justify using an estimate.

<details>
<summary>Hints (try first without opening)</summary>

- Is `shown` information that cannot be computed from `q` and `books`?
- When does an effect run relative to the render that triggered it?
- Estimate: 2,000 `includes` calls on short strings.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the keystroke sets `q`, which renders the component (render 1) with a stale `shown`. React commits, then runs the effect, which calls `setShown`, triggering render 2. This is derived state stored separately: `shown` is a pure function of `q` and `books`, so storing it creates an extra render and a window where the two values disagree.

**Answer:** observed: the effect version renders 2 times per keystroke, the fixed version 1.

```tsx
function Search() {
  const [q, setQ] = useState('')
  const shown = books.filter(b => b.includes(q))   // compute during render
  return (
    <>
      <input value={q} onChange={e => setQ(e.target.value)} />
      <ul>{shown.map(b => <li key={b}>{b}</li>)}</ul>
    </>
  )
}
```

`useMemo` is not needed for 2,000 titles: 2,000 `includes` calls at, say, a few hundred nanoseconds each is roughly 1 ms or less (approximately; an estimate, not a measurement). Rendering 2,000 `<li>` elements costs far more than filtering them. Add `useMemo(() => books.filter(...), [q])` only if a profile shows the filter itself is slow, or other state changes cause frequent re-renders with the same `q`.

**Why the alternatives fail:**
- Keeping the effect but adding `useMemo` still stores derived state and still renders twice.
- Using `useRef` for `shown` avoids the extra render but the list would not update when the ref changes.
- Debouncing the effect hides the double render only when typing fast and adds latency.

**Trade-offs:** computing in render repeats work if the component re-renders for unrelated reasons; `useMemo` fixes that at the price of a dependency array to maintain.

**Common mistakes:**
- Syncing one piece of state from another with an effect ("you might not need an effect").
- Putting the filtered result in state "so it is cached".
- Adding `useMemo` automatically around every cheap computation.

**Follow-up twist:** the source `books` array arrives from a fetch and starts as `undefined`. Does compute-in-render still work? Answer: yes, `const shown = (books ?? []).filter(...)` is derived on every render, so it also fixes the empty state with no extra effect.

</details>

---

### Scenario 6.4: Which of these deserve memo?

**Level:** Intermediate
**Concepts:** memo, useCallback, useMemo trade-offs, profiling
**Time to attempt:** 10-20 min

**Situation**
You review a pull request on an invoicing screen. The author wrapped everything in `memo`, `useCallback` and `useMemo`. The screen has an editable invoice header (changes on every keystroke), a list of 500 line-item rows, a `StatusBadge` that renders a coloured span, and a totals panel that sorts the 500 items by amount (about 500 x log2(500) = 500 x 9 = 4,500 comparisons, approximately). The line-item row looks like this:

```tsx
const Row = memo(function Row({ id, onPick }: { id: number; onPick: (id: number) => void }) {
  return <li onClick={() => onPick(id)}>row {id}</li>
})

function List() {
  const [n, setN] = useState(0)
  const [, setPicked] = useState(0)
  const pick = (id: number) => setPicked(id)     // no useCallback
  return (
    <>
      <button onClick={() => setN(n + 1)}>x</button>
      <ul>{[1, 2, 3].map(i => <Row key={i} id={i} onPick={pick} />)}</ul>
    </>
  )
}
```

The profile says one render of a Row costs about 0.05 ms and the header keystroke re-renders the list parent.

**Your task**
1. Does `memo` on `Row` help as written? Show the render count after a parent update.
2. For each item (Row, StatusBadge, the sort, the `pick` handler) say whether to memoize and why, with estimated cost.
3. Decide on a policy for the team about when to add these wrappers.

<details>
<summary>Hints (try first without opening)</summary>

- `memo` is only as good as the stability of every prop, including functions.
- Compare cost of rendering 500 rows with the cost of 500 shallow prop comparisons.
- What is the cost when the memo check fails?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `pick` is recreated every render, so `Row`'s `onPick` prop changes every time and `memo` never skips. Observed: with the inline handler, 3 `Row` renders occur after a parent update (all three rows); with `useCallback(..., [])` the count is 0.

**Answer:**

```tsx
const pick = useCallback((id: number) => setPicked(id), [])
```

Decisions:

| Item | Decision | Reason |
|---|---|---|
| `Row` (500 rows, parent re-renders every keystroke) | `memo` + stable `onPick` | 500 x 0.05 ms = 25 ms per keystroke wasted (from the stated profile); the comparison is a few shallow checks per row |
| `pick` | `useCallback` only because `Row` is memoized | A stable function matters only to a memoized child or an effect dependency |
| `StatusBadge` | none | A one-element render is cheaper than the memo check; skipping saves almost nothing |
| Sort of 500 items | `useMemo` on `items` | ~4,500 comparisons is small but runs on every keystroke for no reason; cheap to guard and easy to justify |

**Policy:** write plain code first; profile; memoize a component when it is rendered many times, re-renders with unchanged props and costs measurable time; memoize a value only when it is an expensive computation or must be referentially stable for a memoized child or a dependency array. (From documentation: the React Compiler can add much of this automatically, so manual wrappers are for cases it cannot cover.)

**Why the alternatives fail:**
- "Memoize everything" adds comparison cost and dependency arrays to maintain, and a memo with an unstable prop does pure extra work.
- "Never memoize" leaves 25 ms of wasted render per keystroke on the 500-row list.
- Memoizing only `Row` without `useCallback` gave 3 renders: no benefit.

**Trade-offs:** memoization trades CPU time for memory and complexity; stale closures can appear if a dependency array is wrong (`useCallback(..., [])` that reads state will see the first value).

**Common mistakes:**
- `useCallback` on handlers passed to plain DOM elements (nothing to bail out of).
- A dependency array that omits something the callback reads.
- Memoizing and never re-profiling to confirm a gain.

**Follow-up twist:** `pick` needs the current `selected` list. How do you keep it stable? Answer: use the functional update form (`setSelected(prev => ...)`) so the callback has no dependency on `selected`, and keep `[]` valid.

</details>

---

### Scenario 6.5: Provider value: who wakes up?

**Level:** Intermediate
**Concepts:** context re-renders, useMemo on value, context splitting
**Time to attempt:** 10-20 min

**Situation**
A clinic booking app has an `AppProvider` holding the signed-in `user` and the UI `theme`. Two components sit below it: `ThemeBadge`, which reads only `theme`, and `Static`, which uses no context. Both are wrapped in `memo`. Clicking a "rename" button inside the provider changes `user` only; `theme` never changes. You compare three provider implementations:

```tsx
const Ctx = createContext({ user: '', theme: '' })

// A: inline object
<Ctx.Provider value={{ user, theme }}>

// B: memoized object
const value = useMemo(() => ({ user, theme }), [user, theme])
<Ctx.Provider value={value}>

// C: two separate contexts
<UserCtx.Provider value={user}>
  <ThemeCtx.Provider value="dark"> ... </ThemeCtx.Provider>
</UserCtx.Provider>
```

`ThemeBadge` logs when it renders (reads `useContext(Ctx)` in A and B, `useContext(ThemeCtx)` in C).

**Your task**
1. For A, B and C, predict which of `ThemeBadge` and `Static` render after the rename click.
2. Explain the result for B, which many people expect to fix the problem.
3. Decide how you would restructure a real provider that has a dozen unrelated fields.

<details>
<summary>Hints (try first without opening)</summary>

- A context consumer re-renders when the value it reads changes by `Object.is`, regardless of `memo` on the consumer.
- In B, did `user` change? What does that do to the memoized object?
- A context only notifies consumers of that context.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `memo` blocks re-renders caused by a parent, but a context read bypasses it: when the context value changes, every consumer re-renders. In A the value is a new object every provider render. In B `useMemo` makes it stable between renders where `user` and `theme` are both unchanged, but `user` changed, so a new object is produced and `ThemeBadge` still re-renders. In C `ThemeBadge` reads a context whose value (`'dark'`) did not change.

```
rename click -> user changes
A: value = new object   -> ThemeBadge renders   (even with unrelated renders)
B: value = new object   -> ThemeBadge renders   (user is inside the object)
C: UserCtx changes only -> ThemeBadge reads ThemeCtx -> untouched
```

**Answer:** observed output after the click: A: `ThemeBadge`; B: `ThemeBadge`; C: nothing. `Static` rendered in none of them (no context, memoized, same props).

For a provider with many fields, split by update frequency or by consumer: separate contexts for independent data (user, theme, cart UI state), and keep actions (stable functions) in their own context from values. Add `useMemo` on each context value so unrelated provider renders do not notify consumers. If hundreds of consumers need different slices, move to a store with selectors (see scenario 6.12).

**Why the alternatives fail:**
- `useMemo` on the value only helps when the provider re-renders for reasons unrelated to the value; it cannot stop notifications for the fields inside it.
- `memo` on the consumer does nothing against context changes.
- One giant context "for simplicity" means every consumer re-renders for every field change.

**Trade-offs:** more contexts mean more nesting and more providers to compose; splitting is cheap but each split needs a clear owner and name.

**Common mistakes:**
- Believing `memo` shields a component from a context it reads.
- Putting a frequently changing value (mouse position, timer) in the same context as slow data.
- Memoizing the value with a dependency array that includes an inline object.

**Follow-up twist:** you cannot split the context because a library hands you one object. What can a consumer do? Answer: read the context in a thin wrapper that selects what it needs and passes primitives to a memoized inner component, so the expensive subtree renders only when the selected values change.

</details>

---

### Scenario 6.6: The dashboard that got 30% heavier

**Level:** Intermediate
**Concepts:** bundle size, tree shaking, React.lazy, code splitting
**Time to attempt:** 10-20 min

**Situation**
Your bookstore admin dashboard uses Vite. A recent pull request added `import _ from 'lodash'` to use one function, `_.debounce`, in a search box. The sales-report page also imports a heavy helper library (modelled below by the lodash `chunk` helper, standing in for a charting library) that only a few admins ever open. The build report you obtain from three variants of the entry point:

```
A1  import _ from 'lodash'                   (default import, _.debounce)
      assets/index-*.js   290.07 kB | gzip: 93.87 kB

A2  import debounce from 'lodash/debounce'
      assets/index-*.js   222.16 kB | gzip: 69.63 kB

A3  const Charts = lazy(() => import('./Charts'))   // Charts uses lodash
      assets/index-*.js   221.27 kB | gzip: 69.40 kB
      assets/Charts-*.js   70.26 kB | gzip: 25.45 kB
```

(The ~220 kB baseline is React and ReactDOM; these figures are real output from `vite build`, minified.) Lighthouse's mobile preset simulates about 1.6 Mbit/s throughput (from documentation).

**Your task**
1. How much did the default `lodash` import add to the initial bundle, minified and gzipped, and roughly how much extra transfer time does that mean on the simulated connection?
2. Fix the import for the search box, and design how the report page should load its heavy library.
3. Decide: lazy-load at route level, at component level, or not at all for this report page? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Subtract A2 from A1 and convert gzip kilobytes to bits.
- Bundlers cannot always remove unused code from a CommonJS package imported as a whole.
- What does a user who never opens the report page pay in A3?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** compare the variants. A1 minus A2: 290.07 - 222.16 = 67.91 kB minified (about 68 kB) and 93.87 - 69.63 = 24.24 kB gzipped (about 24 kB). Transfer time on 1.6 Mbit/s: 24.24 kB x 8 = about 194 kbit, divided by 1,600 kbit/s is approximately 0.12 s of extra download on the critical path, before parse and execution time on a slow phone (not measured here). The default import pulls in the whole CommonJS lodash because the bundler cannot prove which methods are unused.

**Answer:**

```tsx
// search box: import only what is used
import debounce from 'lodash/debounce'   // or lodash-es with a named import

// router: load the report page only when visited
const SalesReport = lazy(() => import('./SalesReport'))

<Route path="/reports" element={
  <Suspense fallback={<Spinner />}><SalesReport /></Suspense>
} />
```

Before/after for a user who never opens reports:

```
before:  [ index.js 290 kB (94 kB gz) ................................ ]
after :  [ index.js 221 kB (69 kB gz) ........ ]   + Charts 70 kB (25 kB gz) fetched only on /reports
```

Decision: lazy-load at route level. The report page is a separate screen reached by navigation, so the loading state is natural, and the saving (about 70 kB minified) is on every other visit. Component-level lazy loading suits heavy widgets inside a page (a rich-text editor behind a button). Do not lazy-load the key components of the landing route: it delays first paint for no gain.

**Why the alternatives fail:**
- Keeping the whole-library import and only minifying harder does not remove code the bundler must keep.
- Lazy-loading everything creates waterfalls of small chunks and flickering spinners.
- Replacing `React.lazy` with a conditional `import()` inside a click handler without a loading state leaves the UI frozen until it arrives.

**Trade-offs:** a lazy chunk adds a loading state and a network round trip on first visit; you can mitigate with prefetching on link hover or when the browser is idle. Per-method imports make imports slightly longer.

**Common mistakes:**
- Importing a whole utility library for one function.
- Rendering lazy components with no `Suspense` boundary above them. React 19 does not throw; it holds back the whole update, so on first load the root stays empty until the chunk arrives, and on a later update the old screen stays with no loading indicator (observed with React 19.3.1 in jsdom).
- Judging bundle size on the dev server instead of a production build.

**Follow-up twist:** the lazy chunk makes first navigation to /reports feel slow. What do you do without giving up the split? Answer: start the `import('./SalesReport')` early (on link hover or after idle), so the chunk is already cached when the user clicks.

</details>

---

### Scenario 6.7: Typeahead shows the wrong results

**Level:** Advanced
**Concepts:** debounce, race conditions, AbortController, effect cleanup
**Time to attempt:** 20-40 min

**Situation**
A bookstore search box calls `GET /search?q=...` on every keystroke. Support reports two problems: the API is hit 4 times while a user types "harr" quickly, and sometimes the list shows results for an older query than the text in the box. In your reproduction, the request for "a" takes 500 ms and the request for "ab" takes 100 ms, because short queries match more rows. The results component is:

```tsx
function Results({ q }: { q: string }) {
  const [r, setR] = useState('')
  useEffect(() => {
    api(q).then(setR)          // "a": 500 ms, "ab": 100 ms
  }, [q])
  return <p>{r}</p>
}
```

The user types "a" then "ab" within 50 ms.

**Your task**
1. Draw the timeline and say what the user sees at t = 700 ms and why.
2. Fix the race. Decide whether a boolean `ignore` flag or `AbortController` is better here.
3. Add debouncing so typing "h", "ha", "har", "harr" at 100 ms intervals sends one request. Decide on the delay and justify it.

<details>
<summary>Hints (try first without opening)</summary>

- Which response arrives last: the one for "a" or for "ab"?
- An effect cleanup runs before the next effect run for the same component.
- Debounce means "wait until nothing has changed for N ms".

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** two requests are in flight. The later response wins `setR`, regardless of which query it belongs to.

```
t=0     type "a"   --------- request A (takes 500 ms) ----------->  arrives t=500
t=50    type "ab"  ---- request B (takes 100 ms) ---> arrives t=150
t=150   setR("results for ab")        (correct)
t=500   setR("results for a")         (stale, overwrites the correct result)
t=700   user sees results for "a" while the box says "ab"
```

**Answer:** observed final text with the unfixed effect: `results for a`; with the cleanup fix: `results for ab`.

```tsx
useEffect(() => {
  const ac = new AbortController()
  api(q, ac.signal).then(setR, e => { if (e.name !== 'AbortError') console.error(e) }) // or set an error state
  return () => ac.abort()          // runs before the next effect and on unmount
}, [q])
```

For debounce, hold a delayed copy of the value:

```tsx
function useDebounced<T>(v: T, ms: number) {
  const [d, setD] = useState(v)
  useEffect(() => {
    const t = setTimeout(() => setD(v), ms)
    return () => clearTimeout(t)
  }, [v, ms])
  return d
}
// const dq = useDebounced(q, 300); fetch on dq
```

Observed with fake timers (keys at 100 ms apart, then 400 ms wait): the debounced values seen were `["", "harr"]`: the initial empty value and one final value, so 1 request instead of 4. A delay of about 300 ms is a common trade-off between feeling instant and avoiding wasted calls; it must be larger than the usual gap between keystrokes (100 to 200 ms for most typists) and smaller than the point where users perceive lag. Treat it as a tunable value to measure with real users.

`AbortController` is better than an `ignore` flag when the API supports `fetch` signals: it also cancels the network request, freeing the connection and server work. An `ignore` flag (`let ignore = false; ... return () => { ignore = true }`) only discards the result and is the right tool when the call cannot be cancelled.

**Why the alternatives fail:**
- Debounce alone narrows the window but does not remove the race: a slow response for one debounced value can still arrive after a fast response for the next.
- Storing a request counter in state causes extra renders; a cleanup closure is local and free.
- A longer debounce (1 s) hides the symptom by making the UI feel broken.

**Trade-offs:** debouncing adds fixed latency to every search; cancelling requests wastes server work already started (server still computes unless it observes disconnects).

**Common mistakes:**
- Creating the debounced function inside the component body without a stable reference, so each render gets a fresh timer.
- Forgetting to ignore `AbortError`, so cancelled requests surface as errors.
- Debouncing the controlled input's own value, which makes typing itself lag; debounce only the value used for the request.

**Follow-up twist:** the user presses Enter and expects an immediate search. How do you bypass the debounce? Answer: on Enter, set the committed query state directly (not through the debounced hook); the effect then fires for the new value and aborts any pending older request.

</details>

---

### Scenario 6.8: Ten thousand stock rows

**Level:** Advanced
**Concepts:** list virtualization vs pagination, DOM size
**Time to attempt:** 20-40 min

**Situation**
A warehouse screen loads all 10,000 stock items as JSON (the data is already on the client, about 1.5 MB). Each row has about 6 DOM nodes (a row, a name, a SKU, a quantity, a status badge, a button). The table renders 10,000 rows at once: about 60,000 DOM nodes. Initial render takes seconds on a mid-range laptop and scrolling stutters. Staff scroll continuously to compare neighbouring items and use a quick text filter. A teammate suggests server-side pagination; another suggests a virtualized list. Rows are all 40 px tall.

**Your task**
1. Compute how many DOM nodes a virtualized list needs for a 400 px viewport with 5 rows of overscan on each side.
2. Decide between pagination and virtualization for this screen. State the conditions under which you would flip your decision.
3. Implement a minimal fixed-height windowing component and state what it still lacks for production.

<details>
<summary>Hints (try first without opening)</summary>

- Visible rows = viewport height / row height.
- Only the rows near the scroll position are rendered; the scroll area keeps its full height with a spacer.
- Think about Ctrl+F, accessibility, variable heights and data that is not already on the client.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the cost is the number of mounted DOM nodes and React elements (render, layout, style). Visible rows = 400 / 40 = 10. With 5 rows of overscan each side: 10 + 5 + 5 = 20 rows, plus rounding at the edges, so roughly 16 to 21 rows. At 6 nodes per row that is about 100 to 130 nodes versus 60,000.

```
 full list (10,000 rows x 40 px = 400,000 px spacer)
 +--------------------+
 | rows 0..994         |  not in the DOM (space reserved by the spacer)
 |....................|
 | rows 995..1015      |  <- the only mounted rows (21), positioned at i*40 px
 |....................|
 | rows 1016..9999     |  not in the DOM
 +--------------------+
   viewport (400 px) shows rows 1000..1009
```

**Answer:**

```tsx
export function VirtualList({ count, rowHeight, height, overscan = 5, render }: Props) {
  const [top, setTop] = useState(0)
  const first = Math.max(0, Math.floor(top / rowHeight) - overscan)
  const last = Math.min(count - 1, Math.ceil((top + height) / rowHeight) + overscan)
  const rows = []
  for (let i = first; i <= last; i++) {
    rows.push(
      <div key={i} style={{ position: 'absolute', top: i * rowHeight, height: rowHeight, left: 0, right: 0 }}>
        {render(i)}
      </div>
    )
  }
  return (
    <div style={{ height, overflow: 'auto' }} onScroll={e => setTop(e.currentTarget.scrollTop)}>
      <div style={{ height: count * rowHeight, position: 'relative' }}>{rows}</div>
    </div>
  )
}
```

Observed in a jsdom test with 10,000 items, 40 px rows and a 400 px viewport: 16 rows in the DOM initially; after setting `scrollTop = 40000` there were 21 rows, from `Book 995` to `Book 1015`, and the spacer height was `400000px`. (jsdom has no layout, so the scroll position was injected; real scrolling timing was not measured.)

Decision: virtualize. The data is already on the client, staff scroll continuously and compare neighbours, and pagination would break that flow and add clicks, while rendering 21 rows instead of 10,000 removes the main cost. Flip to server pagination when the data is too large to download (hundreds of thousands of rows), when users jump to specific pages or share page URLs, or when you need native page-find, print or full accessibility with minimal effort. A hybrid (server pages plus virtualization within a page) suits 100,000-row cases.

What the sketch lacks for production: variable row heights, keyboard navigation and focus retention when a row unmounts, `aria-rowcount` and related roles for screen readers, Ctrl+F search of off-screen rows, scroll-to-index, sticky headers and throttling of scroll updates. In practice use a maintained library (for example TanStack Virtual or react-window; from documentation) rather than extending the sketch.

**Why the alternatives fail:**
- `memo` on rows reduces re-renders but does not reduce the initial 60,000 nodes or layout cost.
- CSS `content-visibility: auto` helps paint and layout cost in supporting browsers (from documentation) but the elements still exist in the DOM and React still renders them.
- Pagination alone fits when the server owns the data, but forces a click per 50 rows here.

**Trade-offs:** virtualization trades simplicity and some accessibility for speed, and breaks browser find and anchor links to off-screen rows.

**Common mistakes:**
- Using index as `key` on a list that sorts or filters while virtualized (use stable IDs for row identity inside render).
- Updating state on every scroll event without batching for expensive rows.
- Forgetting overscan, which shows blank rows when scrolling fast.

**Follow-up twist:** rows now have unknown heights. What changes? Answer: you can no longer compute positions by multiplication; you must measure rows (for example with ResizeObserver) and keep a cumulative offset table, or use a library that estimates heights and corrects after measurement.

</details>

---

### Scenario 6.9: Predict the tab switch

**Level:** Advanced
**Concepts:** useTransition, Suspense fallback, isPending
**Time to attempt:** 10-20 min

**Situation**
A clinic booking app has a patient page with a `Panel` that loads data with React's `use(promise)` inside a `Suspense` boundary. Switching from panel "A" (already loaded) to panel "B" (takes 200 ms to load) can be done two ways:

```tsx
const [k, setK] = useState('a')
const [pending, start] = useTransition()

// Version 1
onClick={() => setK('b')}

// Version 2
onClick={() => start(() => setK('b'))}

<span>{String(pending)}</span>
<Suspense fallback={<p>loading</p>}>
  <Panel k={k} />
</Suspense>
```

The user clicks "go" and you inspect the page 50 ms later and again after the data has loaded.

**Your task**
1. Predict, for Version 1 and Version 2, the value of `pending`, what the user sees in the panel area and whether the fallback is visible 50 ms after the click.
2. Predict the state after loading for both.
3. Decide when you would prefer a transition to the plain update, and when not.

<details>
<summary>Hints (try first without opening)</summary>

- A transition update is allowed to wait; it keeps the current UI instead of showing a fallback for already-revealed content.
- `isPending` is true while the transition is waiting.
- Which updates must never be wrapped in a transition?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a normal update that suspends immediately switches the boundary to its fallback. An update inside `startTransition` is marked non-urgent: React keeps showing the current committed UI (panel A) while preparing the new one in the background and reports `isPending = true`.

```
Version 1:  click -> [Panel A hidden][fallback "loading"] -> ... -> Panel B
Version 2:  click -> [Panel A stays, pending=true       ] -> ... -> Panel B, pending=false
```

**Answer:** observed (50 ms after click, then after load):

- Version 1: `pending=false`, fallback visible (`fallback=true`); the old panel is hidden by React while the fallback shows. After load: `Panel B`, no fallback.
- Version 2: `pending=true`, `Panel A` still visible, no fallback. After load: `pending=false`, `Panel B`.

Decision: use a transition for navigation-like updates where the old content is still useful and a flash of spinner is worse than a short wait (tab switches, filter changes, page changes), and use `isPending` to dim the old content or show an inline indicator. Do not use it when the user must see immediate feedback in the same element, for the value of a controlled input itself (the text must update synchronously; wrap the expensive consequence instead), or when there is no old content worth keeping (first load). A transition also does not make slow work faster: it only keeps the app interruptible and the UI responsive (from documentation).

**Why the alternatives fail:**
- Hiding old content behind a spinner on every tab click makes fast switches flicker.
- Wrapping the input's `setState` in a transition makes typing feel laggy, because transition updates are lower priority than the keystroke.
- Removing the Suspense boundary is not a fix: without one, React 19 holds back the whole root while `use` is waiting (nothing renders on first load, and you get no place to show a fallback).

**Trade-offs:** the user may wait without any spinner if you ignore `isPending`; you need an explicit pending indicator.

**Common mistakes:**
- Expecting a transition to speed up a slow render.
- Calling an async function inside `startTransition` and expecting state updates after `await` to be included without wrapping them again.
- Forgetting that only the state updates run synchronously inside the callback are marked as transitions.

**Follow-up twist:** the user clicks "c" while "b" is still loading. What happens? Answer (from documentation, not tested here): React abandons the pending transition for "b" and works toward "c", so the user does not see the stale intermediate result.

</details>

---

### Scenario 6.10: Typing lags in the invoice table

**Level:** Expert
**Concepts:** useDeferredValue, memo, INP, interruptible rendering
**Time to attempt:** 20-40 min

**Situation**
Your invoicing app has a filter box above a table of 3,000 invoices. Field monitoring reports a 75th-percentile Interaction to Next Paint (INP) of about 480 ms on the invoices page; a profile in your lab shows each keystroke triggers a 120 ms render of the table (3,000 rows, filtered to a smaller list). The fix proposals on the board:

```tsx
// current
function Invoices() {
  const [q, setQ] = useState('')
  return (
    <>
      <input value={q} onChange={e => setQ(e.target.value)} />
      <Table q={q} />
    </>
  )
}
```

A) debounce the query by 300 ms; B) `useDeferredValue` on the query; C) both B and `memo` on `Table`; D) move the table into a worker.

**Your task**
1. Explain why the input is slow, and what number would you expect INP to be dominated by.
2. Decide which proposal to ship, and justify with the rendering behaviour. Show what `memo` adds with the numbers above.
3. Implement it and say what you would still do if the table remained slow.

<details>
<summary>Hints (try first without opening)</summary>

- A render triggered by an event handler blocks painting the next frame until it finishes.
- `useDeferredValue` first renders with the old value, then re-renders with the new one in the background.
- What does the first render with the old value cost if `Table` is not memoized?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the keystroke updates `q`, which re-renders `Table` synchronously (120 ms) before the browser can paint the new character. INP measures input delay plus processing plus time to next paint (from documentation), so the 120 ms block is the processing part; the slow phones in the field multiply it (480 ms p75 versus 120 ms in the lab).

```
no deferral:
 key -> [ input state + Table render 120 ms ]-> paint        (INP includes the 120 ms)
deferred + memo(Table):
 key -> [ input renders, Table skipped ~ms ]-> paint         (urgent)
        [ Table renders in background, interruptible ]       (next key cancels it)
```

**Answer:** option C.

```tsx
const Table = memo(function Table({ q }: { q: string }) { /* filter + render rows */ })

function Invoices() {
  const [q, setQ] = useState('')
  const deferredQ = useDeferredValue(q)
  return (
    <>
      <input value={q} onChange={e => setQ(e.target.value)} />
      <Table q={deferredQ} />
    </>
  )
}
```

Observed render counts for one keystroke in the test (the `Table` stand-in is a small component): without `memo`, the deferred-value component rendered 2 times (an urgent pass with the old value, then the deferred pass); with `memo`, 1 time, because the urgent pass has the same `q` prop and is skipped. With the numbers above: without `memo` the urgent pass wastes 120 ms before the input can paint (so INP is not improved much), with `memo` the urgent work is about the cost of rendering the input, and the 120 ms render runs in the background where a new keystroke can interrupt it.

If the table is still slow after this: virtualize the rows (scenario 6.8), narrow what re-renders (memoized rows with stable ids), move filtering to the server for very large data, and re-measure INP in the field. Option D (worker) only helps non-DOM computation; React rendering must stay on the main thread.

**Why the alternatives fail:**
- A) Debounce fixes the number of renders but not the cost of each render, and adds 300 ms of fixed delay; when the debounce fires the 120 ms block still freezes the UI.
- B alone: observed 2 renders, the first with the old value: the wasted urgent render is exactly the blocking work you wanted to avoid.
- D) DOM and React rendering cannot run in a Web Worker.

**Trade-offs:** the table shows slightly stale results for a moment; combine with a dim style using `q !== deferredQ` to signal it. Deferral adds work (an extra render pass) on fast devices.

**Common mistakes:**
- Applying `useDeferredValue` without `memo` on the consumer, which makes it do the work twice.
- Deferring a value that is a new object each render (the deferred copy never equals the latest, so it keeps re-rendering).
- Measuring only in dev mode on a fast laptop, where the problem is not visible.

**Follow-up twist:** the real table is already virtualized and still janky at 20 ms per render. Is deferral still useful? Answer: yes, though less; since the cost per keystroke is small, test whether INP is already below the 200 ms "good" threshold (from documentation) before adding complexity.

</details>

---

### Scenario 6.11: The product page fails Core Web Vitals

**Level:** Expert
**Concepts:** LCP, CLS, INP, image loading, field data
**Time to attempt:** 20-40 min

**Situation**
Your bookstore is a client-rendered single-page app. The search console report for the product page (field data, 75th percentile on mobile) reads: LCP 4.1 s, CLS 0.27, INP 310 ms. Thresholds from documentation: LCP good at 2.5 s or less and poor above 4 s; CLS good at 0.1 or less and poor above 0.25; INP good at 200 ms or less and poor above 500 ms. A lab trace of the LCP element (the book cover) breaks the 4.1 s into: time to first byte 0.6 s, resource load delay 1.2 s, resource load duration 1.5 s, element render delay 0.8 s. The page code today:

```tsx
function Product({ id }: { id: string }) {
  const book = useBook(id)                 // fetch after JS runs
  if (!book) return <Skeleton />            // 400 px tall box
  return (
    <>
      <Banner />                            {/* inserted after a second fetch */}
      <img src={book.cover} loading="lazy" alt={book.title} />
      <Reviews id={id} />
    </>
  )
}
```

**Your task**
1. Check the arithmetic and say which LCP sub-part is the largest fixable cost, and why.
2. For each of the three metrics name the probable cause visible in the code and a fix.
3. Decide in what order to ship the fixes and what you would verify. Argue why you would not start with a rewrite.

<details>
<summary>Hints (try first without opening)</summary>

- 0.6 + 1.2 + 1.5 + 0.8 = ?
- The LCP image should be found by the browser early and be sized by `srcset`; never lazy-loaded.
- Layout shift comes from content that appears without reserved space.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** sum of the parts: 0.6 + 1.2 + 1.5 + 0.8 = 4.1 s, consistent with the field figure. Resource load delay (1.2 s) is the time between the first byte and the browser starting to fetch the image; in a client-rendered app the image URL is unknown until JS has loaded, run and fetched `book`, and `loading="lazy"` makes it worse by deferring the fetch further. This is the largest part that does not depend on network speed, so it is the cheapest to remove. Load duration (1.5 s) falls with a correctly sized image (`srcset`, modern format), and render delay (0.8 s) falls when JS main-thread work shrinks.

```
LCP 4.1 s
|-TTFB 0.6-|----load delay 1.2----|------load duration 1.5------|-render delay 0.8-|
             ^ fetch starts late     ^ image too big               ^ main thread busy
```

**Answer:**

| Metric | Cause in code | Fix |
|---|---|---|
| LCP | `book` fetched only after JS runs; image has `loading="lazy"`; no responsive sizes | Make the cover URL discoverable early (pre-render or server-render the product shell, or a `<link rel="preload" as="image">` in the HTML for known routes); `fetchPriority="high"`, no lazy loading for the LCP image; `srcset` and `sizes`; ship less JS to cut render delay |
| CLS | `Skeleton` is 400 px, the image has no width and height, `Banner` is inserted above content later | Reserve space: set `width`/`height` or `aspect-ratio`, size the skeleton to match the final layout, put the banner in a reserved slot or below the fold |
| INP | Handlers and renders on interaction block the main thread | Find slow interactions in field data, apply scenarios 6.4 to 6.10 (memo, transition, deferred value, virtualized reviews) |

```tsx
export function Hero({ cover }: { cover: { src: string; srcSet: string; alt: string } }) {
  return (
    <img
      src={cover.src}
      srcSet={cover.srcSet}
      sizes="(min-width: 800px) 800px, 100vw"
      width={800}
      height={450}
      alt={cover.alt}
      fetchPriority="high"
      decoding="async"
      style={{ aspectRatio: '16 / 9', width: '100%', height: 'auto' }}
    />
  )
}

export function BelowFoldImage({ src, alt }: { src: string; alt: string }) {
  return <img src={src} alt={alt} width={300} height={200} loading="lazy" decoding="async" />
}
```

This code type-checks with `tsc --noEmit`; the Web Vitals effects are from documentation and were not measured here. Order: (1) reserve space and stop lazy-loading the cover (low risk, small diff, fixes CLS and part of LCP); (2) make the image discoverable early; (3) trim JS and attack INP interactions found in field data. Re-measure in the field (data takes weeks to move because the report uses a 28-day window; from documentation) and in lab traces after each step. A rewrite to server rendering is a larger investment worth considering after the cheap fixes show how much remains.

**Why the alternatives fail:**
- Compressing the image only attacks the 1.5 s load duration, leaving the 1.2 s delay.
- Lazy-loading everything "for performance" delays the LCP image.
- Optimising for a Lighthouse score on a fast desktop ignores that the field data is mobile p75.

**Trade-offs:** preloading wrong images wastes bandwidth and can delay the real LCP; reserved space can look empty if the real content is smaller.

**Common mistakes:**
- Using `loading="lazy"` on the hero image.
- Setting dimensions in CSS only after the image loads.
- Treating a lab score as a substitute for field data.

**Follow-up twist:** after the fixes the lab LCP is 1.9 s but field p75 is still 3.4 s. What next? Answer: look at field segments (device, country, connection) for a slow cohort, because lab runs hide variance in network and CPU; target the segment with the worst p75 first.

</details>

---

### Scenario 6.12: Cart updates re-render the whole page

**Level:** Expert
**Concepts:** useSyncExternalStore, selectors, store vs context
**Time to attempt:** 20-40 min

**Situation**
A ticketing checkout keeps cart state (about 30 line items keyed by ID, plus a coupon code) in one React context. Typing in the coupon field re-renders all 30 quantity widgets, because every consumer reads the same context object. You are asked to redesign the cart state so changing one quantity re-renders only that widget and the coupon field re-renders only the coupon component. You prototype a tiny store:

```tsx
type Cart = { items: Record<string, number>; coupon: string }
let state: Cart = { items: { a: 1, b: 1 }, coupon: '' }
const subs = new Set<() => void>()
const store = {
  get: () => state,
  set(p: Partial<Cart>) { state = { ...state, ...p }; subs.forEach(s => s()) },
  sub(cb: () => void) { subs.add(cb); return () => subs.delete(cb) },
}
function useCart<T>(sel: (s: Cart) => T): T {
  return useSyncExternalStore(store.sub, () => sel(store.get()))
}
function Qty({ id }: { id: string }) { const q = useCart(s => s.items[id]); return <i>{q}</i> }
function Coupon() { const c = useCart(s => s.coupon); return <i>{c}</i> }
```

**Your task**
1. Predict which components re-render when `a`'s quantity changes, then when the coupon changes.
2. A colleague writes `useCart(s => ({ total: sum(s.items) }))`. What happens and why?
3. Decide: context split, this store with selectors, or an existing library? Justify for a 30-item cart.

<details>
<summary>Hints (try first without opening)</summary>

- `useSyncExternalStore` compares the selected snapshot with `Object.is`.
- What does a selector that returns a new object each call look like to React?
- How many contexts would per-item subscriptions need?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** each hook subscribes to the store and re-renders only if its selected value changed by `Object.is`. `Qty` for `a` selects a number that changed; `Qty` for `b` selects a number that did not; `Coupon` selects a string that did not.

```
store.set({items:{a:2,b:1}})
  Qty a : 1 -> 2        render
  Qty b : 1 -> 1        skip
  Coupon: '' -> ''      skip
store.set({coupon:'SAVE'})
  Qty a, Qty b: skip    Coupon: render
```

**Answer:** observed: after changing item `a`: `Qtya` only; after setting the coupon: `Coupon` only.

For the object selector: `getSnapshot` returns a new object on every call, so React sees a changed snapshot every time. Observed error: `The result of getSnapshot should be cached to avoid an infinite loop`, followed by `Maximum update depth exceeded`. Fix: select primitives (`useCart(s => total(s.items))` returns a number), or select the stable `s.items` reference and compute the total with `useMemo` in the component, or use a selector library that supports a custom equality function.

Decision: for 30 items with independent updates, use a store with selectors. Splitting contexts per item is impractical (30 providers, dynamic IDs); one context per slice (items versus coupon) is a decent first step if the items widgets can all re-render together. Prefer an existing library (for example Zustand, Redux Toolkit or Jotai; from documentation) over a hand-written store when you need devtools, middleware, persistence or team conventions; the prototype shows the mechanism, and the production version needs immutable updates, batching and tests.

**Why the alternatives fail:**
- `memo` on each widget with the same context does not help: context reads ignore `memo`.
- One context with `useMemo` on the value still notifies all consumers when any part changes.
- A subscription that calls `setState` in `useEffect` instead of `useSyncExternalStore` can tear (different components showing different versions of the store) during concurrent rendering.

**Trade-offs:** an external store moves state outside React's tree (harder to scope per-subtree, test isolation needs resetting the store, server rendering needs a per-request store); selectors add a rule to remember (stable snapshots).

**Common mistakes:**
- Selector returning a new object or array every call.
- Mutating `state` in place so `Object.is` sees no change.
- Subscribing at the top of the page and passing values down, which brings back the broad re-render.

**Follow-up twist:** you need both `items` and `coupon` in one component without tearing. What is the correct way? Answer: two selector calls (`useCart(s => s.items)` and `useCart(s => s.coupon)`) are fine, since each returns a stable value; or one selector returning a stable tuple only if you memoize it outside the hook.

</details>

---

**Topic 6 summary: patterns to remember**
- A component re-renders when its state changes, its parent renders and creates it anew, or a context it reads changes; elements passed down as `children` from above are reused and skipped.
- `memo` is only useful when every prop is referentially stable: inline objects, arrays and functions silently disable it (observed: 3 renders versus 1, and 3 versus 0); memoize on evidence, since wrappers on cheap components cost more than they save.
- Compute derived values during render; an effect that sets state from other state doubles every update (observed: 2 renders versus 1).
- Context ignores `memo`: split contexts by update frequency or use selectors, since memoizing the value cannot stop notifications for fields inside it.
- Ship less code first: per-method imports (about 68 kB less minified in the example) and route-level `React.lazy` for rarely used screens, always verified on a production build.
- Debounce reduces requests, cleanup (`AbortController` or an ignore flag) prevents stale responses, and you need both for typeahead.
- Keep input urgent and heavy rendering interruptible: `useDeferredValue` plus `memo` on the consumer, `useTransition` for navigation-like updates, virtualization when the real cost is the number of DOM nodes.
- Reason about Core Web Vitals from field data and sub-parts: find the largest fixable portion (for example LCP resource load delay), reserve layout space, and re-measure after each change.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Predict which components re-render and fix unstable props, derived state and context value churn | [ ] | [ ] |
| Decide where memo, useMemo and useCallback pay off, and justify with an estimate | [ ] | [ ] |
| Reduce bundle size with imports and lazy loading, and read a build report | [ ] | [ ] |
| Keep input responsive (debounce, abort, transition, deferred value, virtualization) and reason about Core Web Vitals | [ ] | [ ] |


---

## Topic 7: Frontend testing

> **What this topic trains:** writing Vitest and React Testing Library tests that describe what a user sees and does, handling async UI, mocks, timers and hooks, and deciding what is worth testing so the suite stays fast, stable and refactor-proof.
>
> Verified with React 19.3.1, TypeScript 7.0.2 (`tsc --noEmit` clean), Vitest 5.1.2, @testing-library/react 16.3.3, @testing-library/user-event 14.6.13, jest-dom 8.0.0, jsdom 31.0.1. All code below was run in a throwaway project; error text quoted is real output (trimmed). jsdom has no layout engine, so anything about real rendering, real network or real browser timing is marked "from documentation".

**Skills checklist** (what you should be able to do after this topic)
- [ ] Choose a query by priority (role, label, text, test id) and explain why role queries also check accessibility.
- [ ] Pick between `getBy`, `queryBy` and `findBy` and predict which one throws when.
- [ ] Drive the UI with `userEvent` (awaited) and know when `fireEvent` is still fine.
- [ ] Test async loading, success and error states without arbitrary sleeps.
- [ ] Mock `fetch` and whole modules, including `vi.mock` hoisting and `vi.hoisted`.
- [ ] Keep tests independent: reset mocks, timers and globals between tests.
- [ ] Test custom hooks with `renderHook`, `act` and fake timers.
- [ ] Make race conditions and StrictMode double effects deterministic in a test.
- [ ] Decide what to test and what not to (behaviour over implementation details).
- [ ] Build shared test utilities (custom render, factories) without hiding what a test does.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 7.1 | Pick the right query for a button | Beginner | Query priority, getByRole, accessible name |
| 7.2 | getBy, queryBy or findBy? Predict the failure | Beginner | Absence assertions, error messages |
| 7.3 | The click that never happened | Beginner | userEvent, await, forms |
| 7.4 | The list that is never found | Intermediate | Async UI, findBy, stubbing fetch |
| 7.5 | Mocking the API module | Intermediate | vi.mock, hoisting, vi.hoisted, partial mocks |
| 7.6 | Passes alone, fails in the full run | Intermediate | Test isolation, mock queues, mockReset |
| 7.7 | Testing a debounce hook | Advanced | renderHook, act, fake timers |
| 7.8 | Fake timers freeze the suite | Advanced | userEvent plus fake timers, timeouts |
| 7.9 | Reproducing a race condition on demand | Advanced | Deferred promises, stale responses |
| 7.10 | What deserves a test in checkout? | Expert | Behaviour vs implementation, snapshots, test portfolio |
| 7.11 | Taming 60 tests with copied setup | Expert | Custom render, wrappers, factories |
| 7.12 | StrictMode and the one-shot mock | Expert | Double effects, mockResolvedValueOnce, Response bodies |

---

### Scenario 7.1: Pick the right query for a button

**Level:** Beginner
**Concepts:** Query priority, getByRole, accessible name, brittle selectors
**Time to attempt:** 5-10 min

**Situation**
You maintain a bookstore storefront. The `BookCard` component shows a title, a stock line and an "Add to cart" button that is disabled when the book is sold out. A teammate wrote this test last week:

```tsx
test('adds to cart', async () => {
  const { container } = render(<BookCard title="Dune" stock={2} />)
  await userEvent.click(container.querySelector('.btn-primary')!)
  expect(container.querySelector('output')!.textContent).toBe('1')
})
```

Yesterday a designer renamed the CSS class to `btn-main`, and the test failed even though nothing a user can see changed. The component is:

```tsx
<button disabled={stock === 0 || qty >= stock} onClick={() => setQty(q => q + 1)}>Add to cart</button>
<output aria-label="In cart">{qty}</output>
```

**Your task**
1. Rewrite the test using the queries Testing Library recommends first.
2. Write a second test that proves the button is disabled for a sold-out book (`stock={0}`).
3. Decide: when would `getByTestId` still be the right choice, and what does it cost?

<details>
<summary>Hints (try first without opening)</summary>

- Ask what a screen reader user would use to find the button: its role and its name.
- `getByLabelText` also finds elements that carry an `aria-label`.
- `toBeDisabled()` comes from jest-dom, registered once in a setup file.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the class name is an implementation detail. The test is coupled to styling, not to what the user does. Testing Library's priority order is: queries everyone can use (role, label text, placeholder, text), then semantic queries (alt text, title), then test ids as a last resort.

```
Query priority (use the highest one that works)

  1. getByRole(role, { name })     <- what assistive tech sees
  2. getByLabelText                <- form fields
  3. getByPlaceholderText / getByText / getByDisplayValue
  4. getByAltText / getByTitle
  5. getByTestId                   <- invisible to users; last resort
  ----
  container.querySelector(...)     <- avoid: couples to markup
```

**Answer:**

```tsx
import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { BookCard } from './BookCard'

test('adds to cart', async () => {
  const user = userEvent.setup()
  render(<BookCard title="Dune" stock={2} />)
  await user.click(screen.getByRole('button', { name: /add to cart/i }))
  expect(screen.getByLabelText('In cart')).toHaveTextContent('1')
})

test('is disabled when sold out', () => {
  render(<BookCard title="Dune" stock={0} />)
  expect(screen.getByRole('button', { name: /add to cart/i })).toBeDisabled()
})
```

Both pass (observed). The setup file registers jest-dom and cleanup:

```ts
// src/setup.ts
import '@testing-library/jest-dom/vitest'
import { afterEach } from 'vitest'
import { cleanup } from '@testing-library/react'
afterEach(() => cleanup())
```

If you ask for a role that does not exist, the failure helps you: `getByRole('button', { name: /buy now/i })` throws `Unable to find an accessible element with the role "button" and name /buy now/i`, followed by a list of every accessible role and name in the DOM ("Name "Add to cart": <button />").

Decision: use `getByTestId` only when there is no accessible handle, for example a canvas, or a container whose only identity is its position (a chart wrapper). It costs you accessibility feedback: a test id test passes even if the element has no role or label for real users.

**Why the alternatives fail:**
- Keeping `querySelector('.btn-primary')`: breaks on every restyle and says nothing about accessibility.
- `getByText('Add to cart')`: works, but also matches non-interactive text, so it would pass if the button became a `div`. `getByRole('button')` fails in that case, which is the point.
- Adding `data-testid="add"` everywhere: stable, but you stop noticing when a control loses its label.

**Trade-offs:** role queries are slower than text queries on large DOMs (they compute accessibility trees; from documentation, so use `getByLabelText` or `getByText` on very large tables if you measure a problem), and they require your markup to be semantic.

**Common mistakes:**
- Regex names that are too loose (`/add/i` matches "Add to wishlist" too).
- Using `getByRole` with an implicit role that jsdom does not compute the way you expect, such as a `div` with `onClick`.
- Asserting `.textContent` strings instead of using `toHaveTextContent`, which normalises whitespace.

**Follow-up twist:** the card now renders two "Add to cart" buttons (grid and list view hidden by CSS). How do you target one? `getByRole` ignores elements that are hidden from the accessibility tree (for example `hidden`), so first check which is really visible; if both are visible use `getAllByRole(...)[0]` only as a symptom, and better scope with `within(screen.getByRole('region', { name: 'Grid' }))`.

</details>

---

### Scenario 7.2: getBy, queryBy or findBy? Predict the failure

**Level:** Beginner
**Concepts:** getBy vs queryBy vs findBy, asserting absence, reading error output
**Time to attempt:** 5-10 min

**Situation**
Below is a test for a book with 2 copies in stock. The component shows `<p>Sold out</p>` only when `stock === 0`, otherwise `<p>{stock} in stock</p>`.

```tsx
test('does not show sold out for stocked books', () => {
  render(<BookCard title="Dune" stock={2} />)
  expect(screen.getByText('Sold out')).not.toBeInTheDocument()
})
```

A junior colleague says "the assertion says NOT in document, so it must pass." You are about to approve the pull request.

**Your task**
1. Predict whether the test passes, and exactly where it fails, if it does.
2. Fix the test.
3. Decide which of `getBy`, `queryBy`, `findBy` to use for: (a) element must be present now, (b) element must be absent now, (c) element will appear after a fetch.

<details>
<summary>Hints (try first without opening)</summary>

- Which of the three families throws when nothing matches?
- The `expect(...)` call never runs if the argument throws first.
- One family returns `null` instead of throwing.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `getByText` throws immediately when no element matches, so the line fails before `.not.toBeInTheDocument()` is evaluated. The test fails for the opposite reason from the one intended: an absent element produces an error.

Observed output (trimmed):

```
TestingLibraryElementError: Unable to find an element with the text: Sold out. ...
<body> <div> <article> ... <p> 2 in stock </p> ...
 > src/s1.test.tsx:20:17
     20|   expect(screen.getByText('Sold out')).not.toBeInTheDocument()
```

**Answer:**

```tsx
test('does not show sold out for stocked books', () => {
  render(<BookCard title="Dune" stock={2} />)
  expect(screen.queryByText('Sold out')).not.toBeInTheDocument()
  expect(screen.getByText('2 in stock')).toBeInTheDocument() // positive proof too
})
```

Both lines pass (observed). Decision table:

| Need | Use | Behaviour on no match |
|---|---|---|
| Present now | `getBy...` | throws with DOM dump |
| Absent now | `queryBy...` | returns `null` |
| Appears later | `await findBy...` | waits (default 1000 ms), then throws |
| Disappears later | `await waitForElementToBeRemoved` or `waitFor(() => expect(queryBy...).not...)` | waits |

Add a positive assertion next to an absence check. A typo in the query text (`'Sold Out'` with a capital) makes `queryBy` return `null` forever and the absence test pass for the wrong reason.

**Why the alternatives fail:**
- `getBy` plus `.not`: throws, as observed.
- `findBy` for absence: waits the full timeout, then throws, and slows the suite.
- Wrapping in `try/catch`: hides real failures.

**Trade-offs:** the positive companion assertion costs a line, but it protects against typos and against the test passing on an empty render.

**Common mistakes:**
- Using `queryBy` for presence checks (you get `null` and a vague "received null" message instead of a DOM dump).
- Using `getAllBy` and asserting `length` when you meant exactly one.
- Using `expect(screen.queryByText('x')).toBeNull()` and `.not.toBeInTheDocument()` interchangeably; both work, but the jest-dom one has clearer failure text.

**Follow-up twist:** how do you assert that "Sold out" is absent while a spinner is still showing and the data has not loaded? Absence right now is meaningless before the data arrives; first `await screen.findByText('2 in stock')`, then assert the absence.

</details>

---

### Scenario 7.3: The click that never happened

**Level:** Beginner
**Concepts:** userEvent, awaiting interactions, form validation, leaking pending work
**Time to attempt:** 10-20 min

**Situation**
A `ReviewForm` lets a reader post a book review. The text must be at least 10 characters; otherwise a `role="alert"` paragraph shows "Review must be at least 10 characters" and `onSubmit` is not called. There is also a rating `<select>` (1 to 5). A developer wrote this test and says it "hangs sometimes, and when I move it above another test the other test breaks":

```tsx
test('shows an error for a short review', () => {
  const user = userEvent.setup()
  render(<ReviewForm onSubmit={vi.fn()} />)
  user.type(screen.getByLabelText('Review'), 'short')
  user.click(screen.getByRole('button', { name: 'Post review' }))
  expect(screen.getByRole('alert')).toHaveTextContent(/at least 10/)
})
```

**Your task**
1. Explain why `getByRole('alert')` fails here.
2. Rewrite it correctly and extend it to cover the happy path: after a valid review with rating 4, the error disappears and `onSubmit` is called once with the right payload.
3. Decide: would `fireEvent` be acceptable here? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- `userEvent` methods return promises.
- Typing five characters involves several events, one per key.
- Which library call models a real user more closely: dispatching one `change` event or typing key by key?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** in user-event v14 every action is asynchronous. Without `await`, the assertion runs immediately, before any key is typed, so no alert exists yet. Observed: `Unable to find an accessible element with the role "alert"`. Worse, the unawaited actions keep running after the test ends. In my run the second, correct test also failed when it ran after the buggy one in the same file, and passed when run alone (observed). That is the "breaks another test" symptom.

**Answer:**

```tsx
test('validates, then submits a good review', async () => {
  const user = userEvent.setup()
  const onSubmit = vi.fn()
  render(<ReviewForm onSubmit={onSubmit} />)

  await user.type(screen.getByLabelText('Review'), 'short')
  await user.click(screen.getByRole('button', { name: 'Post review' }))
  expect(screen.getByRole('alert')).toHaveTextContent(/at least 10/)
  expect(onSubmit).not.toHaveBeenCalled()

  await user.clear(screen.getByLabelText('Review'))
  await user.type(screen.getByLabelText('Review'), 'A wonderful read, loved it')
  await user.selectOptions(screen.getByLabelText('Rating'), '4')
  await user.click(screen.getByRole('button', { name: 'Post review' }))
  expect(screen.queryByRole('alert')).not.toBeInTheDocument()
  expect(onSubmit).toHaveBeenCalledExactlyOnceWith({ text: 'A wonderful read, loved it', rating: 4 })
})
```

Passes alone (observed). `userEvent.setup()` is called before `render`, as the library recommends.

Decision on `fireEvent`: use `userEvent` for user interactions (typing, clicking, selecting) because it fires the full sequence (focus, keydown, input, keyup, click) and respects disabled elements. `fireEvent` is acceptable for events a user cannot produce through the keyboard or mouse in jsdom, such as `scroll`, `load` or a synthetic `change` on a range input, or when you need fake timers without the user-event timer interplay (see 7.8).

**Why the alternatives fail:**
- Adding `await new Promise(r => setTimeout(r, 100))`: slow, still racy on a loaded CI machine.
- Using `findByRole('alert')` without awaiting the actions: it would eventually pass here, but only because the work continues in the background; the leak into the next test remains.
- `fireEvent.change` with `'short'`: skips keystrokes, so keystroke-driven logic (key handlers, max length) is never exercised.

**Trade-offs:** `userEvent` is slower than `fireEvent` per interaction (it simulates every event) and forces `async` tests. The realism is worth it for forms.

**Common mistakes:**
- Forgetting `await` on `user.type`, `user.click`, `user.clear`, `user.selectOptions`.
- Creating the `user` after `render` or sharing one across tests.
- Asserting on `onSubmit` with `toHaveBeenCalled()` only, so a wrong payload passes.

**Follow-up twist:** ESLint should have caught the missing await. Which rule? `@typescript-eslint/no-floating-promises` flags an un-awaited promise; enabling it in test files turns this class of bug into a lint error.

</details>

---

### Scenario 7.4: The list that is never found

**Level:** Intermediate
**Concepts:** Async rendering, findBy, stubbing global fetch, loading and error states
**Time to attempt:** 10-20 min

**Situation**
`BookList` fetches `/api/books` in an effect and renders loading text, an error alert, or the list:

```tsx
export function BookList() {
  const [books, setBooks] = useState<Book[] | null>(null)
  const [error, setError] = useState<string | null>(null)
  useEffect(() => {
    fetch('/api/books')
      .then(r => { if (!r.ok) throw new Error(`HTTP ${r.status}`); return r.json() as Promise<Book[]> })
      .then(setBooks)
      .catch(e => setError((e as Error).message))
  }, [])
  if (error) return <p role="alert">Could not load books: {error}</p>
  if (!books) return <p>Loading...</p>
  return <ul>{books.map(b => <li key={b.bookId}>{b.title}</li>)}</ul>
}
```

This test fails with "Unable to find an element with the text: Dune":

```tsx
test('shows books', () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(
    new Response(JSON.stringify([{ bookId: 1, title: 'Dune' }]))))
  render(<BookList />)
  expect(screen.getByText('Dune')).toBeInTheDocument()
})
```

**Your task**
1. Explain the failure using the order of events.
2. Write three tests: loading state, success, and a 500 response, none of which use fixed sleeps.
3. Decide: why stub `fetch` per test instead of once in the setup file?

<details>
<summary>Hints (try first without opening)</summary>

- `render` returns synchronously; a fetch promise is resolved later.
- `findBy` is `waitFor` plus `getBy`.
- Global stubs persist until you undo them.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the first assertion runs right after the first render, when the component is still in its loading state. The mocked promise resolves in a later microtask.

```
Time -->
render()  -> effect starts fetch -> [Loading...]  <- getByText('Dune') runs HERE: not found
                                   |
                       promise resolves -> setBooks -> re-render -> [Dune]
                                                         ^ findByText polls and finds it here
```

**Answer:**

```tsx
afterEach(() => vi.unstubAllGlobals())

const json = (body: unknown, status = 200) =>
  new Response(JSON.stringify(body), { status, headers: { 'Content-Type': 'application/json' } })

test('shows loading first', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(json([{ bookId: 1, title: 'Dune' }])))
  render(<BookList />)
  expect(screen.getByText('Loading...')).toBeInTheDocument()
  expect(await screen.findByText('Dune')).toBeInTheDocument()
})

test('calls the right URL', async () => {
  const fetchMock = vi.fn().mockResolvedValue(json([]))
  vi.stubGlobal('fetch', fetchMock)
  render(<BookList />)
  await waitFor(() => expect(fetchMock).toHaveBeenCalledWith('/api/books'))
})

test('shows an error on 500', async () => {
  vi.stubGlobal('fetch', vi.fn().mockResolvedValue(json({}, 500)))
  render(<BookList />)
  expect(await screen.findByRole('alert')).toHaveTextContent('Could not load books: HTTP 500')
})
```

The success and error tests pass (observed; the buggy synchronous version failed with the quoted message). Using the real `Response` class keeps `r.ok`, `r.status` and `r.json()` honest instead of hand-rolling `{ ok: true, json: () => ... }`.

Decision: stub per test (or per describe block), because the response is part of the test's story. A global stub in setup hides which data a test uses and makes it easy for tests to depend on each other. A global safety net is still useful: a setup-file `fetch` that throws "unexpected network call" makes un-mocked calls loud.

**Why the alternatives fail:**
- `await new Promise(r => setTimeout(r, 0))` then `getBy`: works by accident of scheduling, and breaks when you add a second chained await.
- `waitFor(() => screen.getByText('Dune'))`: fine, equivalent to `findBy`, just more verbose.
- Making the component synchronous for tests: changes production code to please the test.

**Trade-offs:** `findBy` waits up to 1000 ms by default; a genuinely slow render hits that and fails. You can raise it per call (`{ timeout: 3000 }`), but a long timeout often hides a performance problem.

**Common mistakes:**
- Using `getBy` after `await userEvent.click` when the result depends on a network promise.
- Putting side-effect assertions (`expect(fetch)...`) outside `waitFor` when the call happens in an effect after an async step.
- Forgetting to restore globals, so later tests see the stub.

**Follow-up twist:** the "act" warning appears even though you used `findBy`. When? If you assert and finish the test while a state update is still pending (for example an unawaited fetch from a second component), the update lands after the test body. Await something that depends on that update or unmount before the test ends.

</details>

---

### Scenario 7.5: Mocking the API module

**Level:** Intermediate
**Concepts:** vi.mock, hoisting, vi.hoisted, partial mocks with importOriginal
**Time to attempt:** 10-20 min

**Situation**
`Catalog` imports two things from `./api`: a network function `getBooks()` and a pure helper `formatPrice(cents)`:

```ts
// api.ts
export async function getBooks(): Promise<Book[]> { /* fetch /api/books */ }
export const formatPrice = (c: number) => `$${(c / 100).toFixed(2)}`
```

```tsx
// Catalog.tsx
export function Catalog() {
  const [books, setBooks] = useState<Book[]>([])
  useEffect(() => { getBooks().then(setBooks) }, [])
  return <ul>{books.map(b => <li key={b.bookId}>{b.title} {formatPrice(1999)}</li>)}</ul>
}
```

Two developers each wrote a test file. Predict what happens in each.

```tsx
// Test A
const getBooks = vi.fn()
vi.mock('./api', () => ({ getBooks }))

// Test B
import { getBooks } from './api'
vi.mock('./api', () => ({ getBooks: vi.fn() }))
// ... mockResolvedValue([{ bookId: 1, title: 'Dune' }]) then render and findByText(/Dune/)
```

**Your task**
1. Predict the result of Test A and of Test B (what error, and why).
2. Write the corrected version that keeps the real `formatPrice` and mocks only `getBooks`.
3. Decide: mock the module, stub `fetch`, or run a mock server? State when you pick each.

<details>
<summary>Hints (try first without opening)</summary>

- `vi.mock` calls are moved above the imports.
- A factory returns the whole module; anything it omits does not exist.
- `vi.hoisted` runs a function before the hoisted mocks.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Vitest hoists `vi.mock` to the top of the file, above `const getBooks = vi.fn()`. The factory runs while the module graph is being loaded, before that variable is initialised.

Observed, Test A:

```
Error: [vitest] There was an error when mocking a module. If you are using "vi.mock" factory,
make sure there are no top level variables inside, since this call is hoisted to top of the file.
Caused by: ReferenceError: Cannot access 'getBooks' before initialization
```

Observed, Test B: the factory replaces the whole module, so `formatPrice` is gone. The test fails after about one second in `findByText` with "Unable to find an element with the text: /Dune/", with a second, more useful error in the unhandled errors section:

```
Error: [vitest] No "formatPrice" export is defined on the "./api" mock. Did you forget to return it from "vi.mock"?
```

**Answer:** keep the real module, replace one export (this passed, observed):

```tsx
import { Catalog } from './Catalog'
import { getBooks } from './api'

vi.mock('./api', async importOriginal => ({
  ...(await importOriginal<typeof import('./api')>()),
  getBooks: vi.fn(),
}))

test('lists books with formatted price', async () => {
  vi.mocked(getBooks).mockResolvedValue([{ bookId: 1, title: 'Dune' }])
  render(<Catalog />)
  expect(await screen.findByText('Dune $19.99')).toBeInTheDocument()
})
```

If you need the mock function before the factory runs, create it with `vi.hoisted` (also passed, observed):

```tsx
const { getBooks } = vi.hoisted(() => ({ getBooks: vi.fn() }))
vi.mock('./api', async importOriginal => ({ ...(await importOriginal<typeof import('./api')>()), getBooks }))
```

Decision guide:

| Approach | Use when | Cost |
|---|---|---|
| `vi.mock('./api')` | Component tests where the API shape matters, not HTTP | Does not test the real fetch code or URL |
| Stub `fetch` (7.4) | You also want the API module's parsing and error mapping covered | Response objects to build |
| Mock server (MSW; from documentation, not run here) | Many tests share realistic backend behaviour, or integration-style tests | Extra dependency and handlers to maintain |

Pick module mocks for component logic, `fetch` stubs for the API module's own unit tests, and a mock server when the same fake backend serves many tests.

**Why the alternatives fail:**
- Declaring the mock fn above `vi.mock` and hoping: hoisting reorders it.
- Returning only `{ getBooks }`: removes every other export.
- Mocking everything automatically (`vi.mock('./api')` with no factory): `formatPrice` becomes a mock returning `undefined`, so price text disappears.

**Trade-offs:** a module mock decouples from HTTP but means a renamed backend field is not caught by these tests; one contract-level test or type sharing covers that.

**Common mistakes:**
- Mocking something the component does not import directly (a re-export path).
- Mocking pure helpers that are cheap and deterministic.
- Not resetting the mock between tests (see 7.6).

**Follow-up twist:** you need `getBooks` to return different data in each test of one file. How? Keep one `vi.fn()` in the factory and call `vi.mocked(getBooks).mockResolvedValue(...)` inside each test (with automatic reset from 7.6), instead of re-mocking the module.

</details>

---

### Scenario 7.6: Passes alone, fails in the full run

**Level:** Intermediate
**Concepts:** Test isolation, mock call queues, mockReset, config options
**Time to attempt:** 10-20 min

**Situation**
CI is red on `Saver.test.tsx`, but the developer says "B passes when I run it by itself." The component shows "Saved" or "Failed" after calling a `save` prop:

```tsx
const save = vi.fn()

test('A: failure shown', async () => {
  save.mockRejectedValueOnce(new Error('x')).mockRejectedValueOnce(new Error('x')) // queued twice by mistake
  render(<Saver save={save} />)
  await userEvent.click(screen.getByRole('button', { name: 'Save' }))
  expect(await screen.findByText('Failed')).toBeInTheDocument()
})

test('B: success shown', async () => {
  save.mockResolvedValue(undefined)
  render(<Saver save={save} />)
  await userEvent.click(screen.getByRole('button', { name: 'Save' }))
  expect(await screen.findByText('Saved')).toBeInTheDocument()
  expect(save).toHaveBeenCalledTimes(1)
})
```

The CI log: `B: success shown` fails with "Unable to find an element with the text: Saved" after about one second.

**Your task**
1. Explain exactly why B fails in the full file but passes alone.
2. Fix it so the suite cannot have this class of bug, ideally without touching each test.
3. Decide: `clearMocks`, `mockReset` or `restoreMocks`? Justify the choice for this project.

<details>
<summary>Hints (try first without opening)</summary>

- `mockRejectedValueOnce` adds to a queue of one-time behaviours.
- `mockResolvedValue` sets the default, which is used only when the queue is empty.
- The `save` function lives at module scope.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** test A queued two one-time rejections but consumed only one call. The second rejection stays in the queue. In B, the first call to `save` consumes the leftover rejection (queue first, default second), so the component shows "Failed". Run alone, the queue is empty and the default resolves.

```
save (module scope, shared by every test in the file)

 queue after A:  [ reject ]      default: undefined
 test B calls save() -> takes from queue -> rejects -> "Failed"
 (queue empty from now on)         default (resolve) never used
```

Observed: B fails in the full run; with `-t "B:"` it passes.

**Answer:** reset mocks automatically in the config so every test starts clean:

```ts
// vitest.config.ts
test: { environment: 'jsdom', setupFiles: ['./src/setup.ts'], mockReset: true }
```

With that single option both tests pass (observed). Also fix the real mistake: queue only what the test uses (one `mockRejectedValueOnce`), and create the mock inside the test or in `beforeEach` when each test needs its own.

Decision:
- `clearMocks`: wipes call history (`mock.calls`) only; the one-time queue and implementations survive, so it would NOT fix this bug (from documentation).
- `mockReset`: clears history and resets implementations and queued behaviours; in current Vitest versions a `vi.fn(impl)` goes back to `impl`. This fixes the bug and is safest for module-level mocks.
- `restoreMocks`: restores `vi.spyOn` originals; in recent versions it no longer resets plain `vi.fn()` mocks (from documentation), so it is not enough alone.

Use `mockReset: true` plus `vi.unstubAllGlobals` / `vi.useRealTimers()` in an `afterEach` in the setup file.

**Why the alternatives fail:**
- Reordering tests to hide it: the problem returns when someone adds a test.
- Running tests with `--sequence.shuffle` only: finds the bug sooner, does not fix it (still worth enabling in CI as a detector).
- Adding `save.mockReset()` to B only: patches the victim, not the cause.

**Trade-offs:** `mockReset: true` means a `vi.fn().mockReturnValue(x)` set at module scope is wiped before each test, so shared defaults must be set in `beforeEach`. That is the right discipline, but it will surprise people at first.

**Common mistakes:**
- Assuming `toHaveBeenCalledTimes(1)` failing means a rendering bug when it is leaked history.
- Sharing mutable fixtures (arrays, objects) across tests and mutating them.
- Relying on file-level execution order.

**Follow-up twist:** the same shape of bug appears without mocks. Name one. A module-level cache or singleton (for example a memoised API client) keeps data between tests; reset it in `afterEach` or use `vi.resetModules()` and a dynamic import.

</details>

---

### Scenario 7.7: Testing a debounce hook

**Level:** Advanced
**Concepts:** renderHook, act, fake timers, rerender, restart semantics
**Time to attempt:** 10-20 min

**Situation**
A search page uses this hook to wait until the user stops typing for 300 ms:

```ts
export function useDebouncedValue<T>(value: T, delayMs: number): T {
  const [debounced, setDebounced] = useState(value)
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delayMs)
    return () => clearTimeout(id)
  }, [value, delayMs])
  return debounced
}
```

You must prove three behaviours: it returns the initial value immediately, it updates only after 300 ms of quiet, and a new value arriving at 299 ms restarts the wait. A colleague tried:

```ts
const { result, rerender } = renderHook(({ v }) => useDebouncedValue(v, 300), { initialProps: { v: 'a' } })
rerender({ v: 'b' })
vi.advanceTimersByTime(300)
expect(result.current).toBe('b')   // fails: expected 'a' to be 'b'
```

**Your task**
1. Explain why the assertion sees `'a'` although 300 ms passed.
2. Write the test for all three behaviours.
3. Decide: test the hook directly with `renderHook`, or test it only through the search component? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- React batches state updates; something has to flush them.
- `act` wraps code that triggers updates so React applies them before you read.
- Use `vi.useFakeTimers()` in `beforeEach` and restore in `afterEach`.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the timer callback calls `setDebounced` outside of `act`. React does not flush the update synchronously, so `result.current` still holds the old render. React also logs `An update to TestComponent inside a test was not wrapped in act(...)` (observed). The fix is to advance time inside `act`.

**Answer:**

```ts
import { renderHook, act } from '@testing-library/react'

beforeEach(() => vi.useFakeTimers())
afterEach(() => vi.useRealTimers())

test('settles after the delay and restarts on change', () => {
  const { result, rerender } = renderHook(({ v }) => useDebouncedValue(v, 300), { initialProps: { v: 'a' } })
  expect(result.current).toBe('a')            // immediate

  rerender({ v: 'ab' })
  act(() => { vi.advanceTimersByTime(299) })
  expect(result.current).toBe('a')            // not yet

  rerender({ v: 'abc' })                       // new value at 299 ms
  act(() => { vi.advanceTimersByTime(299) })
  expect(result.current).toBe('a')            // timer restarted: 299 ms since 'abc'

  act(() => { vi.advanceTimersByTime(1) })
  expect(result.current).toBe('abc')          // 300 ms of quiet; 'ab' was skipped
})
```

Passes (observed); the version without `act` fails with `expected 'a' to be 'b'`.

```
t=0     rerender 'ab'  -> timer T1 (fires at 300)
t=299   rerender 'abc' -> T1 cleared, timer T2 (fires at 599)
t=598   still 'a'
t=599   T2 fires -> 'abc'
```

Decision: test the hook directly when its behaviour has edge cases (timer restarts, delay changes, cleanup on unmount) and several components reuse it; one `renderHook` test covers them in milliseconds with no DOM. Then give the search component one integration test (7.8) to prove it is wired up. Testing only through the component makes each edge case need typing simulation and slow timers.

**Why the alternatives fail:**
- Real timers and `await waitFor(...)` with 300 ms delays: slow (every test pays the delay) and flaky under load.
- Mocking `setTimeout` by hand: reimplements fake timers badly.
- Asserting on `setTimeout` being called with 300: tests the implementation, not the behaviour.

**Trade-offs:** fake timers make the clock fully controlled, but you now own the clock: everything else that uses time (animations, `Date`, user-event delays) is also frozen, which is the subject of 7.8.

**Common mistakes:**
- Forgetting `vi.useRealTimers()` in `afterEach`, which freezes later test files that share the worker.
- Reading `result.current` from an earlier destructure instead of through the `result` object (it is a live ref; read it at assertion time).
- Testing the hook with a wrapper-less `renderHook` when it needs a context provider; pass `{ wrapper }`.

**Follow-up twist:** how do you test cleanup, that no state update happens after unmount? Call `unmount()`, advance the timers, and assert there is no React warning and the value is unchanged; with the cleanup `clearTimeout`, the callback never runs.

</details>

---

### Scenario 7.8: Fake timers freeze the suite

**Level:** Advanced
**Concepts:** userEvent with fake timers, shouldAdvanceTime, test timeouts, choosing a strategy
**Time to attempt:** 20-40 min

**Situation**
A `SearchBox` uses the debounce hook from 7.7 and calls `onSearch(q)` 300 ms after the user stops typing:

```tsx
export function SearchBox({ onSearch }: { onSearch: (q: string) => void }) {
  const [text, setText] = useState('')
  const q = useDebouncedValue(text, 300)
  useEffect(() => { if (q) onSearch(q) }, [q, onSearch])
  return <input aria-label="Search books" value={text} onChange={e => setText(e.target.value)} />
}
```

A developer wants a fast test using fake timers:

```tsx
test('searches after typing stops', async () => {
  vi.useFakeTimers()
  const onSearch = vi.fn()
  const user = userEvent.setup()
  render(<SearchBox onSearch={onSearch} />)
  await user.type(screen.getByLabelText('Search books'), 'dune')   // never finishes
  act(() => { vi.advanceTimersByTime(300) })
  expect(onSearch).toHaveBeenCalledExactlyOnceWith('dune')
})
```

The test ends with `Test timed out in 5000ms`. Adding `userEvent.setup({ advanceTimers: vi.advanceTimersByTime })` alone did not help either (observed: still timed out). Three engineers propose different fixes.

**Your task**
1. Explain why the test hangs rather than failing an assertion.
2. Give three working strategies, and show each in code.
3. Decide which one you would adopt as the team default and justify it.

<details>
<summary>Hints (try first without opening)</summary>

- A promise that waits for a timer that will never fire never settles.
- One option keeps fake timers but lets the fake clock tick with the real one.
- Another avoids fake timers and waits for the real 300 ms.
- A third drops `userEvent` for this one test.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** with fake timers installed, `setTimeout` never fires unless you advance the clock. Something awaited inside `user.type` or inside Testing Library's async handling waits on a timer, so the awaited promise never resolves, and the test runs into its timeout. Observed result of the naive version: timeout, not an assertion failure. (From documentation, user-event waits between actions using `setTimeout`, which is why it has an `advanceTimers` option; in my run the option alone was not enough with Vitest's fake timers.)

**Answer:** three strategies, each run and passing (observed):

```tsx
// A. Fake timers that also tick in real time
test('A: shouldAdvanceTime', async () => {
  vi.useFakeTimers({ shouldAdvanceTime: true })
  const onSearch = vi.fn()
  const user = userEvent.setup({ advanceTimers: ms => vi.advanceTimersByTime(ms) })
  render(<SearchBox onSearch={onSearch} />)
  await user.type(screen.getByLabelText('Search books'), 'dune')
  expect(onSearch).not.toHaveBeenCalled()
  act(() => { vi.advanceTimersByTime(300) })
  expect(onSearch).toHaveBeenCalledExactlyOnceWith('dune')
})

// B. Real timers, wait for the real debounce (costs about 300 ms)
test('B: real timers', async () => {
  const onSearch = vi.fn()
  const user = userEvent.setup()
  render(<SearchBox onSearch={onSearch} />)
  await user.type(screen.getByLabelText('Search books'), 'dune')
  expect(onSearch).not.toHaveBeenCalled()
  await waitFor(() => expect(onSearch).toHaveBeenCalledExactlyOnceWith('dune'))
})

// C. Fake timers, one synthetic change event (no keystrokes)
test('C: fireEvent', () => {
  vi.useFakeTimers()
  const onSearch = vi.fn()
  render(<SearchBox onSearch={onSearch} />)
  fireEvent.change(screen.getByLabelText('Search books'), { target: { value: 'dune' } })
  act(() => { vi.advanceTimersByTime(300) })
  expect(onSearch).toHaveBeenCalledExactlyOnceWith('dune')
})
```

Decision: adopt B as the default for component tests when the delay is small (here 300 ms), because it uses the real clock and no special configuration, so nothing can freeze. Move the exact timing edge cases to the hook test from 7.7, where fake timers are safe. Choose A when the delay is large (for example a 5 s auto-save) or when you need to assert the pre-delay state precisely. Choose C for a single event where keystrokes are irrelevant. Always restore with `vi.useRealTimers()` in `afterEach`.

**Why the alternatives fail:**
- Raising the test timeout to 30 s: it still never resolves.
- Calling `vi.runAllTimers()` before `user.type`: no timers are pending yet, and an infinite chain of timers would loop forever.
- Skipping the test: removes the only proof the component is wired to the hook.

**Trade-offs:** B adds about 300 ms per such test (approximately; scheduler dependent), A is faster but couples the test to timer plumbing, C is fast but less realistic.

**Common mistakes:**
- Leaving fake timers on after a failing test, so every later test in the file also hangs.
- Asserting "not called" without having advanced time, which passes trivially.
- Using `setTimeout`-based sleeps in tests to "wait for debounce".

**Follow-up twist:** the debounce becomes 5 seconds and strategy B is too slow. Which strategy now, and what extra risk? Strategy A, with the explicit `advanceTimersByTime(5000)`; the risk is `shouldAdvanceTime` letting real time leak in, so assert the pre-delay state before advancing and keep the margin explicit.

</details>

---

### Scenario 7.9: Reproducing a race condition on demand

**Level:** Advanced
**Concepts:** Deferred promises, stale responses, effect cleanup, deterministic async tests
**Time to attempt:** 20-40 min

**Situation**
Users of a library catalogue report that sometimes the results list does not match the search box. Searching "dune" shows results for "du". The component is:

```tsx
export function Results({ query, search }: { query: string; search: (q: string) => Promise<string[]> }) {
  const [items, setItems] = useState<string[]>([])
  useEffect(() => {
    search(query).then(r => setItems(r))
  }, [query, search])
  return <ul aria-label={`Results for ${query}`}>{items.map(i => <li key={i}>{i}</li>)}</ul>
}
```

On the dev machine the requests return in order and nobody can reproduce it. In production about 2 percent of searches reproduce it (approximate figure from the support tickets): the shorter query "du" is slower on the server (a wider match) than "dune".

**Your task**
1. Write a deterministic test that fails on the current code: no timeouts, no randomness.
2. Fix the component and show the same test passing.
3. Decide: ignore-flag cleanup, `AbortController`, or a request library? Justify for this component.

<details>
<summary>Hints (try first without opening)</summary>

- You need to resolve the second request first, then the first.
- Create promises you can resolve from outside (a "deferred").
- The effect cleanup runs when `query` changes.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** two requests are in flight; the first one (query "du") resolves last and overwrites the correct state.

```
time ------------------------------------------------------------>
query 'du'   : request #1 sent ----------------------------- response (slow) --> setItems(du results)  WRONG, arrives last
query 'dune' :            request #2 sent --- response (fast) --> setItems(dune results)
shown                                                           dune ........... du  <- stale wins
```

To reproduce this deterministically, hand the test control of when each promise resolves.

```ts
// deferred.ts
export function deferred<T>() {
  let resolve!: (v: T) => void
  let reject!: (e: unknown) => void
  const promise = new Promise<T>((res, rej) => { resolve = res; reject = rej })
  return { promise, resolve, reject }
}
```

```tsx
test('shows only the latest query results', async () => {
  const du = deferred<string[]>()
  const dune = deferred<string[]>()
  const search = vi.fn((q: string) => (q === 'du' ? du.promise : dune.promise))
  const { rerender } = render(<Results query="du" search={search} />)
  rerender(<Results query="dune" search={search} />)

  await act(async () => { dune.resolve(['Dune']) })
  await act(async () => { du.resolve(['Duel', 'Dumas']) })   // stale answer arrives last

  expect(screen.getAllByRole('listitem').map(li => li.textContent)).toEqual(['Dune'])
})
```

On the current code this fails: observed shown list is `[ 'Duel', 'Dumas' ]`.

**Answer:** ignore results from effects that have been cleaned up:

```tsx
useEffect(() => {
  let ignore = false
  search(query).then(r => { if (!ignore) setItems(r) })
  return () => { ignore = true }
}, [query, search])
```

The same test passes with this change (observed).

Decision: for this component the ignore flag is enough: it is three lines, needs no changes to `search`, and fixes the stale-write bug. Use `AbortController` additionally when you want to stop the work (cancel the HTTP request to save bandwidth and server load); it needs `search` to accept a signal, and an aborted `fetch` rejects with an `AbortError` you must swallow. Use a request library (for example a data-fetching cache) when many components share this problem, or you also want caching and retries.

**Why the alternatives fail:**
- Adding `await new Promise(r => setTimeout(r, 10))` to "make the slow one slower": the order is no longer controlled, so the test can pass by luck.
- Checking `query` inside the `.then` via a ref: works, but duplicates what the effect cleanup already gives you.
- Debouncing harder: reduces how often it happens, does not remove it.

**Trade-offs:** the ignore flag lets the stale request finish (wasted bandwidth); abort stops it but adds error handling. Neither fixes loading flags: if you also keep an `isLoading` state, the ignored request must not reset it either.

**Common mistakes:**
- Testing the race with `mockResolvedValueOnce` in sequence: resolves in call order, so the race never happens.
- Forgetting `act` around the manual `resolve`, which gives the not-wrapped-in-act warning.
- Fixing only the success path and leaving the error path (`catch`) writing stale errors.

**Follow-up twist:** how do you extend the test for the error path? Reject the stale deferred with `du.reject(new Error('x'))` after the new one resolves and assert the error alert is not shown, because the stale request's `catch` must also respect the ignore flag.

</details>

---

### Scenario 7.10: What deserves a test in checkout?

**Level:** Expert
**Concepts:** Behaviour vs implementation, snapshot brittleness, test portfolio, refactoring safety
**Time to attempt:** 20-40 min

**Situation**
Your team owns a bookstore checkout page and is about to refactor `Cart` from `useState` to `useReducer` and swap `<ul>` for `<ol>`. The current suite has 48 tests: 30 snapshot tests of whole-component HTML, 10 tests that spy on internal helper calls, and 8 behavioural tests. Last quarter, a similar refactor needed 26 snapshot updates and two tests that spied on a function that no longer existed. One real bug (the total did not drop after removing an item) slipped through because a reviewer clicked "update snapshots" without reading.

You have two weeks and a new cart:

```tsx
export function Cart({ lines }: { lines: Line[] }) {
  const [removed, setRemoved] = useState<string[]>([])
  const shown = lines.filter(l => !removed.includes(l.sku))
  const total = shown.reduce((s, l) => s + l.cents, 0)
  return (
    <section className="cart">
      <ul>{shown.map(l => (
        <li key={l.sku}>{l.title} ${(l.cents / 100).toFixed(2)}
          <button onClick={() => setRemoved(r => [...r, l.sku])}>Remove {l.title}</button></li>))}</ul>
      <p>Total: ${(total / 100).toFixed(2)}</p>
    </section>
  )
}
```

**Your task**
1. Write one behavioural test that survives the `useReducer` and `<ol>` refactor without edits (the refactored component is shown in the solution).
2. Show concretely what happens to a snapshot test of the old markup against the refactored component.
3. Decide how to split the next 20 tests you can afford across kinds of tests, and what you will deliberately not test.

<details>
<summary>Hints (try first without opening)</summary>

- Describe what a shopper observes: lines, total, what changes after a click.
- Which test would you trust to catch the "total did not drop" bug?
- What does a snapshot say that a human would say in words?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** snapshot and spy tests encode how the component is built; behavioural tests encode what it does. Refactoring changes the first and keeps the second.

The refactored component (same behaviour, different state tool and markup):

```tsx
const fmt = (cents: number) => `$${(cents / 100).toFixed(2)}`

export function Cart({ lines }: { lines: Line[] }) {
  const [removed, dispatch] = useReducer((s: Set<string>, a: { type: 'remove'; sku: string }) => new Set(s).add(a.sku), new Set<string>())
  const shown = lines.filter(l => !removed.has(l.sku))
  return (
    <div data-testid="cart-root" className="cart-v2">
      <ol>{shown.map(l => (
        <li key={l.sku}><span>{l.title}</span> <span>{fmt(l.cents)}</span>
          <button onClick={() => dispatch({ type: 'remove', sku: l.sku })}>Remove {l.title}</button></li>))}</ol>
      <footer><strong>Total:</strong> {fmt(shown.reduce((s, l) => s + l.cents, 0))}</footer>
    </div>
  )
}
```

**Answer:** one behavioural test, run unchanged against both versions (passes for both, observed: 2 of 2):

```tsx
const lines = [{ sku: 'a', title: 'Dune', cents: 1999 }, { sku: 'b', title: 'Emma', cents: 850 }]

test('removing a line updates the total', async () => {
  render(<Cart lines={lines} />)
  expect(screen.getByText(/Total:/).parentElement).toHaveTextContent('Total: $28.49')   // 19.99 + 8.50
  await userEvent.click(screen.getByRole('button', { name: 'Remove Dune' }))
  expect(screen.queryByText(/Dune/)).not.toBeInTheDocument()
  expect(screen.getByText(/Total:/).parentElement).toHaveTextContent('Total: $8.50')
})
```

Arithmetic: 1999 + 850 = 2849 cents = $28.49; after removing 1999, 850 cents = $8.50.

Assert the label together with the amount (`'Total: $8.50'`), not the amount alone. In the first version of the component the parent of the total is the whole `<section>`, whose text also contains the remaining line "Emma $8.50". A bare `'$8.50'` assertion therefore passes even when the total stays at $28.49, which is the exact bug this test exists to catch (checked against a cart with that bug: `'$8.50'` passed, `'Total: $8.50'` failed).

A snapshot of the old markup against the new component fails immediately (observed: `Snapshots 1 failed`): the `<section class="cart">`, `<ul>` and `<p>` no longer exist, and nothing in the diff tells a reader whether the total is still right. A reviewer sees only noise and presses update, which is how the real bug got through.

Portfolio for the next 20 tests (decision, from the test trophy idea in the documentation of Testing Library's authors, applied to this page):

```
Value of test types for this page (effort roughly equal width)

 E2E in a real browser   [ 2 tests ]   checkout happy path, payment redirect   (not jsdom; out of scope here)
 Component (RTL)         [ 12 tests ]  cart totals, remove, empty cart, quantity limits, error banner, coupon
 Unit (pure functions)   [ 6 tests ]   price math, coupon rules, rounding, tax by region
 Static (TypeScript, ESLint)  free     types for Line, no-floating-promises
```

Deliberately not tested: that React updates state, that `useReducer` is called, CSS class names, that `Array.map` renders every item, third-party component internals (test your usage of them), and exact markup. Keep one small snapshot only for stable serialisable output such as a generated CSV or a formatted email body.

**Why the alternatives fail:**
- Raising coverage with more snapshot tests: coverage goes up, safety does not; reviewers stop reading diffs.
- Testing the reducer directly in isolation as the main test: proves the reducer, not that the button is wired to it or the total is shown.
- Deleting all spy tests without replacements: some spies are legitimate when they assert a boundary the user cares about, for example "the analytics function was called once after purchase".

**Trade-offs:** behavioural tests are broader, so a failure points to a feature, not a line; you will use the DOM dump and `screen.debug()` more. They are also a little slower than pure unit tests. You gain freedom to refactor.

**Common mistakes:**
- Using snapshots as the first and only assertion because they are quick to write.
- Asserting on `useState` values through test-only props or exports.
- Testing the same rule at three levels; test each rule where it is cheapest and add one integration test to prove wiring.

**Follow-up twist:** a manager asks for 90 percent coverage. How do you respond? Treat coverage as a map of untested code, not a goal; set a floor for risky modules (price math, permissions) and review the uncovered branches, since a line can be covered by a test that asserts nothing.

</details>

---

### Scenario 7.11: Taming 60 tests with copied setup

**Level:** Expert
**Concepts:** Custom render, wrapper, context providers, factories, test utilities design
**Time to attempt:** 20-40 min

**Situation**
Your admin screen for a bookstore has 60 component tests. Each one repeats 8 to 12 lines of setup: wrap in a user context provider, build a book object with 6 fields, create a `userEvent`. When a field named `stock` was added to the book DTO, 31 tests needed edits. Another problem: some tests forget the provider and fail with `useUser must be used inside UserProvider`. The component under test:

```tsx
export function BookRow({ book, onDelete }: { book: BookDto; onDelete: (id: number) => void }) {
  const user = useUser()   // throws if there is no provider
  return (
    <tr>
      <td>{book.title}</td><td>${(book.priceCents / 100).toFixed(2)}</td>
      <td>{user.role === 'Admin' && <button onClick={() => onDelete(book.bookId)}>Delete {book.title}</button>}</td>
    </tr>
  )
}
```

**Your task**
1. Design two small helpers: a factory for `BookDto` and a render helper that supplies the user and a configured `userEvent`.
2. Write three tests using them: missing provider (error), customer cannot delete, admin can delete.
3. Decide how much to hide in the helpers, and what must stay visible in each test.

<details>
<summary>Hints (try first without opening)</summary>

- `render(ui, { wrapper })` wraps the whole tree.
- A factory takes `Partial<BookDto>` overrides and fills defaults.
- A test should still show the facts that matter to its assertion.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** repeated setup is a symptom. Move the plumbing (providers, ids, user-event creation) to one place, and keep the facts that matter to each test (role, title, price) at the call site.

```
Before                                   After
 test1: provider + book + userEvent       test1 --\
 test2: provider + book + userEvent       test2 ---+--> renderAs(ui, user)  --> <UserProvider> <ui/> </UserProvider>
 ...x60                                   test3 --/     makeBook(overrides)       defaults for 6 fields in ONE place
```

**Answer:**

```tsx
// test-utils.tsx
let nextId = 1
export const makeBook = (o: Partial<BookDto> = {}): BookDto =>
  ({ bookId: nextId++, title: `Book ${nextId}`, priceCents: 1000, stock: 5, ...o })

export function renderAs(ui: ReactElement, user: User = { name: 'Sam', role: 'Customer' }, opts?: RenderOptions) {
  return {
    user: userEvent.setup(),
    ...render(ui, { wrapper: ({ children }) => <UserProvider user={user}>{children}</UserProvider>, ...opts }),
  }
}
```

```tsx
const inTable = (ui: React.ReactElement) => <table><tbody>{ui}</tbody></table>

test('throws without a provider', () => {
  vi.spyOn(console, 'error').mockImplementation(() => {})   // silence React's error log
  expect(() => render(inTable(<BookRow book={makeBook()} onDelete={vi.fn()} />)))
    .toThrow('useUser must be used inside UserProvider')
})

test('customer cannot delete', () => {
  renderAs(inTable(<BookRow book={makeBook({ title: 'Dune' })} onDelete={vi.fn()} />))
  expect(screen.queryByRole('button', { name: /delete/i })).not.toBeInTheDocument()
})

test('admin deletes', async () => {
  const onDelete = vi.fn()
  const book = makeBook({ title: 'Dune', priceCents: 1999 })
  const { user } = renderAs(inTable(<BookRow book={book} onDelete={onDelete} />), { name: 'Ann', role: 'Admin' })
  expect(screen.getByText('$19.99')).toBeInTheDocument()
  await user.click(screen.getByRole('button', { name: 'Delete Dune' }))
  expect(onDelete).toHaveBeenCalledExactlyOnceWith(book.bookId)
})
```

Results (observed): the customer and admin tests pass. Without the provider, React fails with `Error: useUser must be used inside UserProvider` (the first draft of the test, which let the error escape, failed with exactly that message; wrapping the render in `expect(...).toThrow` is the corrected form and is the intended way to assert it). `tsc --noEmit` passes on the helpers.

Decision on how much to hide: hide plumbing that is the same in every test (provider, ids, `userEvent.setup()`, defaults for irrelevant fields). Keep visible whatever the assertion depends on: the role, the title, the price. Never hide assertions inside helpers (`expectDeleteButton()`), because failures then point at the helper and the test no longer reads as a story. Add the `stock` field once to `makeBook`; 31 edits become 1.

**Why the alternatives fail:**
- Global wrapper in the setup file: every test gets a Customer silently, and tests of "no provider" or other roles fight it.
- A giant `renderPage({ ...30 options })` helper: tests become configuration objects, and the helper grows branches no one tests.
- Copy-paste with a comment: the cost shows up in the next DTO change, as it did.

**Trade-offs:** helpers are shared code and need their own care (a bug there breaks 60 tests); keep them small and typed. The sequential `nextId` makes ids unique per file, which is good for isolation but means ids differ between runs if test order changes; assert with `book.bookId`, not with a literal.

**Common mistakes:**
- Defaulting a factory to a realistic but unique value (for example today's date) that makes tests time-dependent.
- Returning mutable shared objects from the factory (return a fresh object each call).
- Re-exporting everything from `@testing-library/react` through the helper file and then importing it from two places.

**Follow-up twist:** now the app also needs a router and a query cache in tests. Extend `renderAs` with a composed wrapper, but give each test its own fresh cache instance, otherwise cached data leaks between tests as in 7.6.

</details>

---

### Scenario 7.12: StrictMode and the one-shot mock

**Level:** Expert
**Concepts:** StrictMode double effects, mockResolvedValueOnce, Response bodies, configure reactStrictMode
**Time to attempt:** 20-40 min

**Situation**
Your app renders inside `<StrictMode>` in development, so effects run twice on mount (setup, cleanup, setup again; from React documentation). Your team enabled the same behaviour in tests so they match development:

```ts
import { configure } from '@testing-library/react'
configure({ reactStrictMode: true })
```

After that, the `BookList` test from 7.4, rewritten in two "cleaner" ways, fails in different ways. `BookList` fetches in an effect without cleanup, as in 7.4. Predict each.

```tsx
// Variant 1
const f = vi.fn().mockResolvedValueOnce(new Response(JSON.stringify([{ bookId: 1, title: 'Dune' }])))
vi.stubGlobal('fetch', f)
render(<BookList />)

// Variant 2
const f = vi.fn().mockResolvedValue(new Response(JSON.stringify([{ bookId: 1, title: 'Dune' }])))
vi.stubGlobal('fetch', f)
render(<BookList />)
await new Promise(r => setTimeout(r, 50))
```

**Your task**
1. Predict, for each variant, how many times `fetch` is called and what the screen ends up showing or which error is thrown.
2. Write a version that is correct under StrictMode.
3. Decide: should the component be changed (cleanup) or only the tests? Justify with the production behaviour.

<details>
<summary>Hints (try first without opening)</summary>

- In StrictMode the effect body runs twice for a single mount.
- `mockResolvedValueOnce` serves one call; after that the mock returns `undefined`.
- A `Response` body can be read only once.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** two effect runs mean two `fetch` calls (observed: 2 calls in both cases, where 7.4 had 1 without StrictMode).

```
Mount (StrictMode, development behaviour)

 effect run #1  -> fetch() #1
 cleanup (no cleanup written, so nothing is cancelled)
 effect run #2  -> fetch() #2

 Variant 1: call #1 gets the one-shot Response, call #2 gets undefined
            -> undefined.then(...) -> TypeError
 Variant 2: both calls get the SAME Response object
            -> first r.json() consumes the body, second throws "Body is unusable"
```

Observed:
- Variant 1: the test fails with `TypeError: Cannot read properties of undefined (reading 'then')` thrown from the effect at `fetch('/api/books')`.
- Variant 2: the DOM ends as `Could not load books: Body is unusable: Body has already been read`, because the error from the second call overwrites the list.

**Answer:** return a fresh `Response` per call, so the mock models a real server that can answer many times:

```tsx
test('lists books under StrictMode', async () => {
  configure({ reactStrictMode: true })
  const f = vi.fn().mockImplementation(async () =>
    new Response(JSON.stringify([{ bookId: 1, title: 'Dune' }]), { status: 200 }))
  vi.stubGlobal('fetch', f)
  render(<BookList />)
  expect(await screen.findByText('Dune')).toBeInTheDocument()
  expect(f).toHaveBeenCalledTimes(2)   // documents the StrictMode double run
})
// afterEach: configure({ reactStrictMode: false }); vi.unstubAllGlobals()
```

Passes (observed). Do not assert call counts as a product requirement; asserting 2 here is a deliberate note about StrictMode and should be removed if you only care about the result.

Decision: change the component as well. A fetch effect without cleanup produces duplicate requests and the stale-write risk from 7.9 in production too (route changes, fast remounts), and StrictMode in tests is revealing exactly that. Add an ignore flag (or an abort controller) so that the first run's result is discarded. Then the test needs no call-count assertion, and only the surviving request updates state. The test configuration is right to keep: matching development behaviour is the point.

**Why the alternatives fail:**
- Turning StrictMode off in tests to make them green: hides a real class of bugs, and the app still double-fetches in development.
- Adding a second `mockResolvedValueOnce`: the second `Response` is a new object, so it works here, but it ties the test to exactly two calls and breaks when the count changes (concurrent rendering, remount).
- Using `mockResolvedValue` with a shared `Response`: the body-read-once rule bites, as observed.

**Trade-offs:** StrictMode in tests catches missing cleanups and impure effects, at the price of occasionally surprising call counts and a little more mock care. From documentation, StrictMode double invocation happens only in development builds, so production does not double-fetch for this reason; the other production causes remain.

**Common mistakes:**
- Treating "called twice" as a bug in the test rather than a signal about missing cleanup.
- Forgetting to reset `configure({ reactStrictMode })`, so the option leaks into the next test file in the same worker (it is global configuration).
- Mocking responses as plain objects `{ ok: true, json: async () => data }`, which hides the body-read-once behaviour of real responses.

**Follow-up twist:** the effect also sets up a WebSocket subscription. How do you test the cleanup? Provide a fake socket whose `close` is a spy, render in StrictMode, and assert that after mount there were 2 opens and 1 close (the simulated unmount between runs); after `unmount()`, there are 2 closes.

</details>

---

**Topic 7 summary: patterns to remember**
- Query like a user: role plus accessible name first, then label, then text; test ids last, `querySelector` almost never.
- `getBy` throws, `queryBy` returns null, `findBy` waits: pick by whether the element must exist now, be absent now, or appear later.
- Always `await` `userEvent` calls and `findBy`; an unawaited interaction is a bug that can leak into the next test.
- Reset everything between tests (`mockReset: true`, restore timers, unstub globals); order-dependent failures come from leftover queues, caches and globals.
- Mock at the narrowest useful boundary: keep real pure helpers (`importOriginal`), use `vi.hoisted` for mocks the factory needs, return a fresh `Response` per call.
- Make time and async order deterministic: `act` around timer advances, deferred promises for races, and prefer real timers when the delay is small.
- Test behaviour, not implementation: tests that survive a refactor (useState to useReducer, `ul` to `ol`) are worth more than snapshots and spies on internals.
- Keep helpers for plumbing (providers, factories) but leave the facts that matter to each assertion visible in the test.

**Self-assessment:**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Choosing queries and predicting getBy / queryBy / findBy behaviour | [ ] | [ ] |
| Writing async, mocked and timer-based tests that are deterministic | [ ] | [ ] |
| Testing hooks, races and StrictMode effects | [ ] | [ ] |
| Deciding what to test and designing shared test utilities | [ ] | [ ] |


---

## Topic 8: Architecture, Accessibility and Tooling

> **What this topic trains:** structuring a React codebase so it stays changeable, making UI usable with a keyboard and a screen reader, containing failures with error boundaries, and understanding what Vite, TypeScript and ESLint really do (and do not do) in the build and deploy pipeline.

*Verified with React 19.3.1, TypeScript 7.0.2 (`tsc --noEmit`, `strict: true`), Vite 8.4.0 (real `vite build` runs), ESLint 10.16.0 and Vitest 5.1.2 with React Testing Library and user-event (jsdom). Compiler, linter and test output quoted below was observed in that setup. Anything about real browsers, screen readers or real deployments is marked "from documentation".*

**Skills checklist** (what you should be able to do after this topic)
- [ ] Give every form control a programmatic label and description, and explain why a placeholder is not a label.
- [ ] Choose a native element (`button`, `a`, `dialog`) over a clickable `div`, and say what you lose with the `div`.
- [ ] Organise a codebase by feature, with a public entry point per feature, and enforce that rule with lint.
- [ ] Design components by composition (children, slots, compound components) instead of growing prop lists.
- [ ] Place error boundaries, and state what they do and do not catch.
- [ ] Manage focus for dialogs: move in, close with Escape, return to the opener.
- [ ] Explain which environment variables Vite exposes, when they are read, and why they are never secrets.
- [ ] Know that `vite build` does not type-check, and wire `tsc` and ESLint into the pipeline.
- [ ] Recognise and break circular imports.
- [ ] Plan a major dependency upgrade (React, Vite, TypeScript) in small, reversible steps, and recover from stale lazy chunks after a deploy.

**Scenario index**

| # | Title | Level | Core concepts |
|---|---|---|---|
| 8.1 | The Placeholder That Vanished | Beginner | labels, `htmlFor`, `useId`, `aria-describedby` |
| 8.2 | Which Variables Reach the Browser? | Beginner | Vite env, `VITE_` prefix, build-time inlining |
| 8.3 | Fifty Files in components/ | Beginner | folder structure, feature folders, index entry points |
| 8.4 | The Card Nobody Could Tab To | Intermediate | native elements, keyboard access, tab order |
| 8.5 | Nine Props and a Boolean Maze | Intermediate | composition, children, compound components |
| 8.6 | One Bad Row, a White Screen | Intermediate | error boundaries, placement, what they do not catch |
| 8.7 | The Dialog That Lost the Keyboard | Advanced | focus management, Escape, restoring focus, `aria-modal` |
| 8.8 | Green Build, Red Types | Advanced | `vite build` vs `tsc`, build scripts, CI order |
| 8.9 | Staging URL in Production | Advanced | build-time vs runtime config, one artifact many environments |
| 8.10 | Upgrading React Without a Weekend Outage | Expert | major upgrades, removed APIs, `ref` as a prop, staged rollout |
| 8.11 | The Import Cycle That Returned undefined | Expert | circular imports, module boundaries, `no-restricted-imports` |
| 8.12 | Stale Chunk After Friday's Deploy | Expert | `lazy`, `Suspense`, chunk load failure, retry design |

---

### Scenario 8.1: The Placeholder That Vanished

**Level:** Beginner
**Concepts:** labels, `htmlFor`, `useId`, `aria-describedby`
**Time to attempt:** 5-10 min

**Situation**
You maintain the newsletter signup of an online bookstore. The form has one field and uses a placeholder as its only text: `<input placeholder="Email" />`. QA reports three problems: once users type, they forget what the field is for; a screen reader announces just "edit text"; and clicking the word "Email" next to a mock-up does nothing. A designer wants to keep the minimal look. You also need a hint, "We never share your email.", that assistive technology reads together with the field. The component will be reused several times on the same page (footer, popup, checkout), so hard-coded ids would collide.

```tsx
export function EmailField() {
  return <input placeholder="Email" />
}
```

**Your task**
1. Explain why a placeholder cannot replace a label.
2. Rewrite the component so it has a visible label, a linked hint, and ids that are safe when the component appears more than once.
3. Decide: visible `<label>`, `aria-label`, or placeholder for this field? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- A placeholder disappears when the user types and often has weak contrast. What does a label keep doing?
- Two attributes connect a label to its input: one on the label, one on the input (or nesting). Which?
- React has a hook that generates ids that are stable and unique per component instance.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the accessible name of a control (what a screen reader announces and what `getByLabelText` finds) is computed from, in order of strength, `aria-labelledby`, `aria-label`, an associated `<label>`, then fallbacks such as the placeholder. Browsers differ in how reliably they use the placeholder fallback, and it is gone once the field has a value, so sighted users lose the context too. The click-on-text problem is also solved by a real label: clicking a `<label>` focuses its control.

I confirmed the failure with React Testing Library: `getByLabelText('Email')` finds nothing for the placeholder-only version.

**Answer:**

```tsx
import { useId, type InputHTMLAttributes } from 'react'

type Props = { label: string } & InputHTMLAttributes<HTMLInputElement>

export function EmailField({ label, ...rest }: Props) {
  const id = useId()
  const hintId = `${id}-hint`
  return (
    <div>
      <label htmlFor={id}>{label}</label>
      <input id={id} aria-describedby={hintId} {...rest} />
      <p id={hintId}>We never share your email.</p>
    </div>
  )
}
```

Observed test result: `screen.getByLabelText('Email')` returns the input and `toHaveAccessibleDescription('We never share your email.')` passes. The designer can keep the minimal look by styling the label (small, above the field) or by a floating-label pattern that still uses a real `<label>`.

```
Accessibility tree (simplified)

  Before:  textbox  name="" (placeholder fallback only)
  After:   textbox  name="Email"  description="We never share your email."
```

**Why the alternatives fail:**
- Keeping only the placeholder: no durable name, disappears on input, fails for users who rely on speech control ("click Email").
- Hard-coded `id="email"`: the second instance on the page has a duplicate id, so the label of the popup field focuses the footer field.
- Putting the hint into the label text: the label would be read as one long name, and the hint cannot be styled or hidden independently.

**Trade-offs:** a visible label uses vertical space. `aria-label` is acceptable only when a visible text is truly impossible (an icon-only search field), because sighted users get no label and automatic translation tools often skip attributes.

**Common mistakes:**
- Using `for` instead of `htmlFor` in JSX.
- Building ids from a module-level counter, which differs between server and client renders; `useId` is built for this.
- Using `aria-describedby` for essential information that is not also visible.

**Follow-up twist:** the field can show an error message. How do you connect it? Render the error in an element with its own id and add that id to `aria-describedby` (space-separated) while the error exists; add `aria-invalid="true"` too. Announce changes with `role="alert"` on the error only if it appears after submit, not on every keystroke.

</details>

---

### Scenario 8.2: Which Variables Reach the Browser?

**Level:** Beginner
**Concepts:** Vite env, `VITE_` prefix, build-time inlining
**Time to attempt:** 5-10 min

**Situation**
A junior developer adds configuration to a Vite app for a ticketing site. The shell has two variables set when the build runs: `VITE_API_URL=https://api.staging.example.test` and `INTERNAL_TOKEN=abc123` (a token the developer intended for a "server-only" integration). The app code is below. The developer says "the token is safe, it is in an environment variable, not in the code". You are asked to predict the browser console output and review the claim.

```ts
console.log('api', import.meta.env.VITE_API_URL)
console.log('internal', import.meta.env.INTERNAL_TOKEN)
console.log('mode', import.meta.env.MODE, import.meta.env.PROD)
```

**Your task**
1. Predict the three console lines after `vite build`, when the bundle runs in a browser.
2. State what happens to a variable that has the `VITE_` prefix, and whether it can ever be a secret.
3. Decide where a real secret belongs, and justify.

<details>
<summary>Hints (try first without opening)</summary>

- Vite only exposes variables matching a prefix; which one is the default?
- Does `import.meta.env.X` look up a value at run time in the browser, or is it replaced during the build?
- Anyone can open the downloaded JavaScript file.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Vite replaces `import.meta.env.*` expressions statically while bundling. Only variables starting with `VITE_` (the default `envPrefix`) are included; everything else is `undefined`. There is no process environment in a browser, so nothing is looked up at run time.

I ran a real `vite build` with both variables in the shell, then inspected the output file. The minified code contained:

```
console.log(`api`,`https://api.staging.example.test`),
console.log(`internal`,void 0),
console.log(`mode`,`production`,!0)
```

**Answer:** the browser prints `api https://api.staging.example.test`, `internal undefined`, `mode production true`. The URL is written as a literal string into the bundle. `INTERNAL_TOKEN` was not exposed (good, by the prefix rule), but that is a guard against accidents, not a place for secrets: anything with `VITE_` is a public literal in a file every visitor downloads. A secret (payment key, database credential, signing key) belongs on a server you control; the browser calls your API, and the API holds the secret.

```
  shell env / .env files
          |
          v   (build time, once)
   +-------------+      VITE_*  -> inlined as literals
   |  vite build |      others  -> void 0
   +-------------+
          |
          v
     dist/assets/index-<hash>.js   (public, readable by anyone)
```

**Why the alternatives fail:**
- "Rename it `VITE_INTERNAL_TOKEN` so it works": it now works and is published to everyone.
- "Minification hides it": the string is a plain literal in the output; minifying does not encrypt.
- "Read it at run time in the browser": there is no runtime environment; a different environment needs a different build or a runtime config file (see 8.9).

**Trade-offs:** build-time inlining gives dead-code elimination and zero runtime cost, but ties each build to one environment.

**Common mistakes:**
- Committing `.env` files that hold real secrets; use `.env.example` and git-ignore the real ones.
- Adding new variables without declaring their types in `vite-env.d.ts` (`interface ImportMetaEnv`), so typos compile as `any`-like access.
- Believing `MODE`, `PROD` and `DEV` are custom; they are built in.

**Follow-up twist:** the team sets `envPrefix: ''` to "make everything available". What happens? Every variable in the build environment, including tokens and unrelated shell variables, becomes eligible for inlining. Never do this; keep a deliberate prefix.

</details>

---

### Scenario 8.3: Fifty Files in components/

**Level:** Beginner
**Concepts:** folder structure, feature folders, index entry points
**Time to attempt:** 10-20 min

**Situation**
A small bookstore front end (about 50 source files, 3 developers) is organised by file type: `components/`, `hooks/`, `api/`, `utils/`, `types/`. Adding "wishlist" means touching a file in each of five folders. `components/` holds 31 files whose names start with `Order`, `Catalog` or `Wishlist`. A new developer asks which components are safe to change when removing the old "gift card" feature, and nobody can answer without searching. The team lead asks you to propose a structure and a rule for imports between areas.

```
src/
  components/ OrderTable.tsx CatalogGrid.tsx WishlistButton.tsx ... (31 files)
  hooks/      useOrders.ts useCatalog.ts useWishlist.ts ...
  api/        orders.ts catalog.ts wishlist.ts
  utils/      formatPrice.ts formatDate.ts orderTotals.ts
```

**Your task**
1. Propose a folder structure and place `formatPrice.ts` and `orderTotals.ts`.
2. Decide: keep type-based folders, switch fully to feature folders, or a hybrid? Justify for a team of 3 and about 50 files.
3. Define the one import rule that keeps feature folders from turning into a tangle.

<details>
<summary>Hints (try first without opening)</summary>

- Things that change together should live together. What changes together when "wishlist" changes?
- Some code is truly shared (a button, a date formatter). Where do those go, and who may import them?
- Each feature can expose a small public surface and hide the rest.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** type-based folders optimise for "find all hooks", but real changes are per feature, so each change spreads across folders and ownership is unclear. Feature folders optimise for the change. Shared, feature-agnostic code gets its own area.

**Answer:** a hybrid, with feature folders as the main axis:

```
src/
  app/            routes, providers, root layout
  features/
    orders/
      OrderTable.tsx
      useOrders.ts
      ordersApi.ts
      orderTotals.ts      <- only orders uses it: stays here
      index.ts            <- public entry point
    catalog/
    wishlist/
  shared/
    ui/           Button, Dialog, FormField (no business knowledge)
    lib/          formatPrice, formatDate, apiClient
```

`formatPrice` is used by several features and knows nothing about orders, so it goes to `shared/lib`. `orderTotals` encodes order rules, so it moves into `features/orders`. Import rule: **a feature may import from `shared/` and from another feature only through that feature's `index.ts`; `shared/` never imports from features.** Dependencies then flow one way: `app` -> `features` -> `shared`.

```ts
// features/orders/index.ts - the public surface
export { OrderTable } from './OrderTable'
export type { Order } from './ordersApi'
// useOrders and orderTotals stay private
```

Removing "gift cards" now means deleting one folder and fixing the imports that fail.

**Why the alternatives fail:**
- Keep type folders: the five-folder change problem stays, and `utils/` becomes a dumping ground.
- Pure feature folders with no `shared/`: features copy the same helpers, or import each other's internals.
- A deeper nesting scheme (atoms/molecules/pages layers) for 50 files: ceremony without benefit at this size.

**Trade-offs:** deciding "is this shared or feature-specific?" takes judgement; start private and move to `shared` only when a second feature needs it. Cross-feature needs may reveal that two features are really one.

**Common mistakes:**
- Moving everything into `shared/` "because it might be reused".
- Barrel files that re-export every internal file, which defeats the private/public split (see 8.11).
- Renaming and restructuring in the same commit as behaviour changes; move files in a separate commit so history stays readable.

**Follow-up twist:** the checkout feature needs `Order` data and the wishlist feature needs checkout's "add to cart" button, which needs wishlist data. What now? That is a cycle between features; extract the shared concept (a cart store or a `cart` feature both depend on) or pass the component in through props/children from `app`, so neither imports the other.

</details>

---

### Scenario 8.4: The Card Nobody Could Tab To

**Level:** Intermediate
**Concepts:** native elements, keyboard access, tab order
**Time to attempt:** 10-20 min

**Situation**
In an invoicing app, each invoice row on a mobile-first dashboard is a clickable card. A customer who navigates by keyboard cannot open any invoice, and a screen-reader user hears plain text with no hint it is interactive. The code is below. A colleague proposes adding `role="button"` and `tabIndex={0}` and calling it done. You must decide how to fix it, and what a correct fix includes.

```tsx
export function InvoiceCard({ onOpen }: { onOpen: () => void }) {
  return <div className="card" onClick={onOpen}>Open invoice</div>
}
```

**Your task**
1. Explain precisely which behaviours the `div` is missing.
2. Decide between `<button>` and `div role="button" tabIndex={0}`, and justify.
3. Write the test that proves keyboard access.

<details>
<summary>Hints (try first without opening)</summary>

- Press Tab: what gets focus in the page? Press Enter and Space on a focused real button: what happens that a div does not do by itself?
- Adding `role` changes what is announced, not what the browser does.
- `userEvent.tab()` and `userEvent.keyboard('{Enter}')` simulate a keyboard user.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a `div` is not focusable, so it is not in the tab order; it has no role, so assistive technology does not announce a control; and it does not react to Enter or Space. A native `<button>` provides focusability, role, Enter and Space activation, a disabled state and focus styles for free.

**Answer:**

```tsx
export function InvoiceCard({ onOpen }: { onOpen: () => void }) {
  return <button type="button" className="card" onClick={onOpen}>Open invoice</button>
}
```

Test, which I ran with the bad and good card rendered together:

```tsx
const user = userEvent.setup()
render(<><BadCard onOpen={a} /><GoodCard onOpen={b} /></>)
await user.tab()
expect(screen.getByRole('button')).toHaveFocus()   // only the real button
await user.keyboard('{Enter}')
expect(b).toHaveBeenCalledTimes(1)
expect(screen.queryAllByRole('button')).toHaveLength(1) // the div is not a button
expect(a).not.toHaveBeenCalled()
```

All assertions passed: the first Tab stopped on the real button, Enter fired its handler, and the `div` was never exposed as a button. If you must navigate (not act), render an `<a href>` instead, so users get "open in new tab", middle click and a real URL.

```
Tab order        Before                After
                 [ search ]            [ search ]
                 (card skipped)        [ card button ]  <- reachable
                 [ footer link ]       [ footer link ]
```

**Why the alternatives fail:**
- `role="button"` plus `tabIndex={0}` only: it is now focusable and announced, but Enter and Space still do nothing until you add `onKeyDown` handling (Space must also prevent page scroll, and activate on key up for buttons). You re-implement the platform, usually with bugs.
- Wrapping a `div` in a link with `onClick`: two interactive targets for one action; screen readers announce both.
- Adding a visible "Open" link beside the clickable card: duplicates actions and still leaves the card inaccessible.

**Trade-offs:** native buttons carry default styles you must reset, and block-level content inside a `<button>` has limited HTML validity (no nested interactive elements). Large "whole card is clickable" designs are better done with a link on the title that stretches to cover the card by CSS.

**Common mistakes:**
- Forgetting `type="button"`; inside a form a button defaults to `submit`.
- Removing the focus outline (`outline: none`) without a replacement style.
- Making icon-only buttons without an accessible name; add `aria-label`.

**Follow-up twist:** the card contains a "Mark paid" button inside the clickable area. Why is that a problem, and what do you do? Nesting interactive elements is invalid and confusing; make the card non-interactive, give it one primary link (the title) and keep the secondary button as a sibling.

</details>

---

### Scenario 8.5: Nine Props and a Boolean Maze

**Level:** Intermediate
**Concepts:** composition, children, compound components
**Time to attempt:** 10-20 min

**Situation**
A warehouse dashboard has a `Panel` component. Over eight months it grew to nine props, and every feature request added another. Call sites look like the one below. Last week a bug appeared because `showFooter` was true while `footerContent` was undefined, rendering an empty bar. Different teams want a different header layout (a title with an action button, or a title with tabs), and the component's `if` tree is already hard to read.

```tsx
<Panel
  title="Low stock" subtitle="Updated 2 min ago" showHeader showFooter
  footerContent={<a href="/stock">See all</a>} headerAction={<RefreshButton />}
  compact bordered loading={false}
>
  <StockTable />
</Panel>
```

**Your task**
1. Name the design smell and the invalid states it allows.
2. Refactor to composition and show the new call site and component.
3. Decide: when are props the right tool, and when is composition? Give a rule.

<details>
<summary>Hints (try first without opening)</summary>

- What if the parts of the panel were passed as children rather than described by flags?
- React elements are values; a parent can render whatever structure it is given.
- Small, scalar choices (size, variant) are different from structural slots (header, footer).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** the component describes layout through flags (`showHeader`, `showFooter`) and content through props (`footerContent`), so combinations like "show footer, no content" are representable but meaningless. Each new layout adds another flag. Composition lets the caller place the parts; no flags are needed, and absent parts simply are not rendered.

**Answer:** a compound component. This compiled under `strict` and rendered correctly in a test:

```tsx
import type { ReactNode } from 'react'

export function Card({ children }: { children: ReactNode }) {
  return <section className="card">{children}</section>
}
Card.Header = function Header({ children }: { children: ReactNode }) {
  return <h3>{children}</h3>
}
Card.Footer = function Footer({ children }: { children: ReactNode }) {
  return <footer>{children}</footer>
}

// call site
<Card>
  <Card.Header>Low stock <RefreshButton /></Card.Header>
  <StockTable />
  <Card.Footer><a href="/stock">See all</a></Card.Footer>
</Card>
```

The test asserted `getByRole('heading', { name: /Low stock/ })` and that the footer link rendered. The invalid state "footer with no content" is gone: no `Footer` element, no footer. Tabs in the header? The caller puts them inside `Card.Header`; the component never needs to know.

```
Props style                     Composition style
Panel(9 props, ifs inside)      Card
   |                              +-- Card.Header  (caller decides content)
   +-- decides everything         +-- children
                                  +-- Card.Footer
```

**Rule of thumb:** use props for small, closed choices (`variant="compact"`, `size`) and for data the component renders itself; use children or slots for structure and arbitrary content. If you add a prop named `xxxContent`, `renderXxx` or `showXxx`, ask whether it should be a child.

**Why the alternatives fail:**
- Adding more props (`footerSlot`, `headerLayout="tabs"`): the matrix of combinations grows and tests must cover it.
- Render props everywhere (`renderHeader={() => ...}`): works but is noisier than children for static structure.
- Context-based compound components for a stateless layout: more machinery than needed; use context only when the parts must share state (an accordion's open item).

**Trade-offs:** callers write more JSX and could omit the header. You gain flexibility and lose enforced consistency; wrap common layouts in a ready-made component (`StockPanel`) built from the primitives.

**Common mistakes:**
- Attaching sub-components as properties and forgetting to export types, so callers cannot type wrappers.
- Cloning children with `cloneElement` to inject props; it breaks as soon as someone wraps a child.
- Making the primitive know about business concepts (`isLowStock`).

**Follow-up twist:** designers require that the footer always sits at the bottom even when the body is short. Is that a prop? No: the card is a flex column and the footer is `margin-top: auto`; layout belongs in CSS, not in boolean props.

</details>

---

### Scenario 8.6: One Bad Row, a White Screen

**Level:** Intermediate
**Concepts:** error boundaries, placement, what they do not catch
**Time to attempt:** 10-20 min

**Situation**
A clinic-booking app shows a dashboard with four widgets: today's appointments, a revenue report, a waiting-room list and a notices panel. After a data import, one clinic has zero rows for the revenue report, and the widget does `rows[0]!.total`. In production the entire page turns white for that clinic: all four widgets vanish and users must reload. Separately, a "Pay" button handler sometimes throws when the card service times out; the team thought their top-level error boundary would handle it, but the console shows an uncaught error and the page just does nothing.

```tsx
export function Report({ rows }: { rows: { total: number }[] }) {
  return <p>Total: {rows[0]!.total}</p>   // rows is [] for this clinic
}
```

**Your task**
1. Explain why the whole page went white and why the boundary did not help with the Pay button.
2. Write a reusable error boundary and decide where to place boundaries in this page.
3. State what error boundaries do not catch and what to use instead.

<details>
<summary>Hints (try first without opening)</summary>

- When a component throws during render, React unmounts the tree up to the nearest boundary. If there is none?
- Boundaries catch errors thrown while React renders, in lifecycle methods and constructors. A click handler runs outside that.
- Error boundaries still need a class component (or a library wrapping one).

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** an error thrown during render with no boundary above it unmounts the whole React root, which leaves an empty page. Event handlers are not part of rendering; React does not route their errors to boundaries, so they behave like ordinary uncaught errors (and you must use `try/catch`).

**Answer:** a small boundary with a reset function, tested here:

```tsx
import { Component, type ErrorInfo, type ReactNode } from 'react'

type Props = {
  fallback: (reset: () => void, error: Error) => ReactNode
  children: ReactNode
  onError?: (e: Error, info: ErrorInfo) => void
}
export class ErrorBoundary extends Component<Props, { error: Error | null }> {
  state = { error: null as Error | null }
  static getDerivedStateFromError(error: Error) { return { error } }
  componentDidCatch(e: Error, info: ErrorInfo) { this.props.onError?.(e, info) }
  reset = () => this.setState({ error: null })
  render() {
    return this.state.error ? this.props.fallback(this.reset, this.state.error) : this.props.children
  }
}
```

Observed behaviour in tests: with `<Report rows={[]} />` inside the boundary, "Report failed" rendered and `onError` was called once; for a `ClickBomb` whose `onClick` throws, the fallback did NOT render, and a window `error` event fired once (the uncaught error).

Placement, widest to narrowest:

```
<Root boundary>              last resort: "Something went wrong, reload"
  <Route boundary>           one page broken, navigation still works
    <Widget boundary> Appointments
    <Widget boundary> Revenue report   <- the bad row only breaks this box
    <Widget boundary> Waiting room
    <Widget boundary> Notices
```

For the Pay button: wrap the handler body in `try/catch`, set an error state, and show a message (`role="alert"`). Also fix the root cause: handle the empty case (`rows.length === 0 ? 'No data' : ...`); a boundary is a safety net, not validation. Send `onError` to your logging service.

**What boundaries do not catch:** event handlers, async code (`setTimeout`, promises, `fetch` callbacks), server-side rendering errors and errors in the boundary itself. For async data, keep an error state in your data layer, or rethrow into render deliberately (`setState(() => { throw e })`) if you want a boundary to take over.

**Why the alternatives fail:**
- One boundary at the root only: a single widget error still replaces the entire page.
- A boundary around every component: noisy, repeated fallbacks, hard-to-read UI, and no meaningful recovery for tiny pieces.
- Catching in `window.onerror` and hiding the error: the UI stays broken with no message.

**Trade-offs:** a fallback hides a failure from users but can also hide it from the team unless you log it. Fine-grained boundaries show partial pages that might mislead (a missing widget looks like zero data); the fallback text must say "could not load".

**Common mistakes:**
- Resetting without changing anything: the same bad props re-throw immediately. Reset when inputs change (for example key the boundary by the clinic id).
- Putting the boundary inside the component that throws; it must be above it.
- Showing `error.message` to end users.

**Follow-up twist:** the Revenue widget throws after the user switches clinics and the fallback stays. Why? The boundary keeps its error state while mounted; give it `key={clinicId}` so a new clinic mounts a fresh boundary.

</details>

---

### Scenario 8.7: The Dialog That Lost the Keyboard

**Level:** Advanced
**Concepts:** focus management, Escape, restoring focus, `aria-modal`
**Time to attempt:** 20-40 min

**Situation**
A clinic-booking app opens an "Edit address" dialog from a button. Keyboard users report: after opening, focus stays on the button behind the dialog, so pressing Tab moves through the hidden page; Escape does nothing; and after closing, focus jumps to the top of the page, so a user with 40 tab stops above has to start over. A screen-reader user hears nothing when the dialog opens because it has no name. The current implementation is below. Product wants the minimum correct behaviour without adding a library.

```tsx
export function Dialog({ open, onClose, children }: {
  open: boolean; onClose: () => void; children: ReactNode
}) {
  if (!open) return null
  return (
    <div className="dialog">
      {children}
      <button onClick={onClose}>Close</button>
    </div>
  )
}
```

**Your task**
1. List the behaviours a modal dialog must provide for keyboard and screen-reader users.
2. Fix the component with focus-in, Escape-to-close, restore-focus and a name.
3. Decide: custom `div` dialog, or the native `<dialog>` element with `showModal()`? Justify, and state the remaining gap in your fix.

<details>
<summary>Hints (try first without opening)</summary>

- Where should focus be right after opening? Where should it return after closing?
- An effect's cleanup runs when the dialog closes: what could it do?
- `aria-modal="true"` tells assistive technology the rest of the page is inert; does it also stop Tab from leaving the dialog?

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** a modal must (1) have `role="dialog"` and an accessible name, (2) move focus into itself when opened, (3) keep keyboard interaction inside while open, (4) close on Escape, (5) return focus to the element that opened it. The code does none of this.

**Answer:** this version passed an interaction test (click opener, dialog has focus and name, Escape closes it, opener has focus again):

```tsx
import { useEffect, useRef, type ReactNode } from 'react'

export function Dialog({ open, onClose, title, children }: {
  open: boolean; onClose: () => void; title: string; children: ReactNode
}) {
  const panelRef = useRef<HTMLDivElement>(null)
  useEffect(() => {
    if (!open) return
    const previous = document.activeElement as HTMLElement | null
    panelRef.current?.focus()
    return () => previous?.focus()
  }, [open])
  if (!open) return null
  return (
    <div role="dialog" aria-modal="true" aria-label={title} tabIndex={-1} ref={panelRef}
      onKeyDown={e => { if (e.key === 'Escape') onClose() }}>
      {children}
      <button type="button" onClick={onClose}>Close</button>
    </div>
  )
}
```

Observed: `getByRole('dialog', { name: 'Edit address' })` had focus after the click, Escape removed it, and the opener regained focus.

```
Open:   [Edit address]* ----click----> [ Dialog (focus here) ]
                                          Tab is NOT trapped yet (see gap below)
Close:  [Edit address]* <----Esc/Close--- (focus restored)
         * = focus
```

**Remaining gap and the native option:** this fix does not trap Tab; with `aria-modal` alone, browsers differ in how well they confine focus, so keyboard users may still tab out into the page behind. The native `<dialog>` opened with `showModal()` makes the rest of the page inert, handles Escape, and returns focus to the previously focused element (from documentation; it is not usable in jsdom tests here, so I did not verify it). For new work I would choose native `<dialog>` and call `showModal()` from an effect or ref; if the design needs it, a custom dialog needs a Tab-trap or `inert` on the background.

**Why the alternatives fail:**
- `autoFocus` on the first input only: focus moves in, but nothing returns it on close, and Escape is still missing.
- Trapping focus with a hand-written Tab handler and no tests: easy to break with shift-Tab and dynamic content.
- Relying on `aria-modal="true"` alone: it informs screen readers but is not a keyboard trap.

**Trade-offs:** native `<dialog>` brings the behaviour and renders in the browser's top layer, so it needs no portal or z-index management; the price is that the backdrop is styled through `::backdrop` and open/close animations take more care (from documentation). A library gives a battle-tested trap at the cost of a dependency.

**Common mistakes:**
- Capturing `document.activeElement` inside the cleanup instead of at open time, so you restore to the wrong element.
- Closing on any keydown that bubbles from inputs; here only Escape is handled.
- Scroll-locking the page without restoring the scroll position.

**Follow-up twist:** the dialog opens another dialog (a date picker) on top. What breaks? The inner effect captures the outer dialog's button as "previous", which is correct; but Escape inside the inner dialog bubbles to the outer one and closes both. Call `e.stopPropagation()` in the inner handler.

</details>

---

### Scenario 8.8: Green Build, Red Types

**Level:** Advanced
**Concepts:** `vite build` vs `tsc`, build scripts, CI order
**Time to attempt:** 10-20 min

**Situation**
A ticketing front end deploys automatically when `npm run build` succeeds. The script is `"build": "vite build"`. Last Tuesday a developer renamed a field in the event API type from `startsAt` to `startTime` but missed two components. CI was green, the site deployed, and the event list rendered "Invalid Date" for every event. The editor showed red squiggles locally, but the developer pushed anyway. The team lead asks you to predict how this is possible and redesign the scripts and CI order so it cannot happen again, without making local development slower.

```ts
// src/main.ts
const total: number = '42'      // an obvious type error
console.log(total)
```

**Your task**
1. Predict what `vite build` does with the file above, and what `tsc` does.
2. Design the `package.json` scripts and the CI order.
3. Decide: should type checking run inside the dev server too? Justify.

<details>
<summary>Hints (try first without opening)</summary>

- Vite transpiles TypeScript file by file; does it need the whole program to do that?
- Which tool actually understands types across files?
- Dev feedback and CI gates have different goals.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** Vite strips types (it only transpiles each file), so it never reports type errors. Type checking is the job of `tsc`.

I ran both in a throwaway project containing exactly that file. `vite build` finished successfully and emitted `console.log(\`42\`)`. `tsc --noEmit` printed:

```
src/main.ts(1,7): error TS2322: Type 'string' is not assignable to type 'number'.
```

**Answer:** make type checking and linting explicit gates:

```json
{
  "scripts": {
    "dev": "vite",
    "typecheck": "tsc --noEmit",
    "lint": "eslint .",
    "test": "vitest run",
    "build": "tsc --noEmit && vite build"
  }
}
```

(With project references, use `tsc -b` instead.) CI order, cheapest and fastest-failing first:

```
install --> typecheck --+--> lint --+--> test --> build --> deploy
                         |           |
              any failure stops the pipeline: nothing deploys
```

Typecheck can also run in parallel with lint to save time. For the dev server, keep Vite's speed, and let the editor plus an optional `tsc --noEmit --watch` in a second terminal (or a checker plugin) show errors; blocking the dev server on every type error slows the inner loop for little gain because CI is the real gate. Add a pre-push hook if the team often forgets.

**Why the alternatives fail:**
- Trusting the editor: squiggles are not enforced; a developer can ignore them.
- Only adding type checking to deploy: failure is found late; run it on every pull request.
- Running only lint: ESLint is not a type checker (unless you use type-aware rules, which are slower and still not a replacement).

**Trade-offs:** `tsc` on a big project may take tens of seconds (project-dependent); incremental builds and project references reduce it. Stricter flags such as `noUncheckedIndexedAccess` catch more bugs but force more handling code.

**Common mistakes:**
- Using `// @ts-ignore` to turn the build green; prefer `@ts-expect-error` with a reason, because it fails when the error disappears.
- Leaving `"skipLibCheck": false` on a project with huge type dependencies, then disabling the whole check as "too slow".
- Treating `any` in API types as a pass; the renamed field above would not have been caught if the response type were `any`.

**Follow-up twist:** the build is green and types are correct, but the API really returns `start_time`. Did the pipeline fail? No: types describe what you believe the API returns. Validate responses at the boundary (a schema parse) or generate types from the API contract.

</details>

---

### Scenario 8.9: Staging URL in Production

**Level:** Advanced
**Concepts:** build-time vs runtime config, one artifact many environments
**Time to attempt:** 20-40 min

**Situation**
Your team builds a library-booking app once in CI, runs tests against the staging deployment, then "promotes" the same `dist/` folder to production by copying it. After the first promotion, production users see bookings from staging data and writes go to the staging API. The CI build ran with `VITE_API_URL=https://api.staging.example.test`. About 3,000 users hit production for 40 minutes before it was rolled back. The release manager rejects "rebuild for every environment" because the tested artifact must be the deployed artifact. Config also needs to change without a redeploy (for example, switching a feature flag).

**Your task**
1. Explain why the promoted build used the staging URL.
2. Design a way to deploy one artifact to many environments.
3. Decide: build-per-environment or runtime config? Justify, and list what must be validated.

<details>
<summary>Hints (try first without opening)</summary>

- From 8.2: when is a `VITE_` value read?
- Which file could the host serve differently per environment, next to the same JavaScript?
- Config is untrusted input too.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `import.meta.env.VITE_API_URL` is replaced by a literal during `vite build`. I verified it: building with `VITE_API_URL=https://api.staging.example.test` produced `console.log(\`api\`,\`https://api.staging.example.test\`)`; rebuilding with the production URL produced the production literal. A promoted artifact therefore carries staging forever; nothing in the browser can change it.

**Answer:** load configuration at run time from a file the host serves per environment (a `config.json` that is not part of the hashed assets), and read it before rendering:

```ts
export type AppConfig = { apiUrl: string }

function isConfig(v: unknown): v is AppConfig {
  return typeof v === 'object' && v !== null && typeof (v as { apiUrl?: unknown }).apiUrl === 'string'
}

export async function loadConfig(fetchFn: typeof fetch = fetch): Promise<AppConfig> {
  const res = await fetchFn('/config.json', { cache: 'no-store' })
  if (!res.ok) throw new Error(`config.json: HTTP ${res.status}`)
  const data: unknown = await res.json()
  if (!isConfig(data)) throw new Error('config.json: "apiUrl" missing or not a string')
  return data
}
```

Three Vitest cases passed: a valid file returns the config, `{}` rejects with a message naming `apiUrl`, and a 404 rejects with `HTTP 404`. In `main.tsx`, `await loadConfig()` before `createRoot(...).render(...)`, show a plain "cannot start: configuration missing" screen on failure, and pass the config via context or a module-level `apiClient`.

```
CI: build once --> dist/ (no env values)
                      |
          +-----------+-----------+
          v                       v
   staging host              production host
   /config.json              /config.json
   apiUrl=staging            apiUrl=production
```

**Why the alternatives fail:**
- Build per environment: simple and fine for small teams, but the artifact that was tested is not the one deployed (a different build can differ through dependency drift or env bugs).
- Edit `dist/` with `sed` during deploy: brittle; breaks on minifier changes and hashed filenames.
- Hard-code by hostname (`location.hostname === ...`): works until a preview domain or a new region appears, and mixes config into code.

**Trade-offs:** one extra request before first render (small file, cacheable with short TTL; the `no-store` above prevents stale config but costs a request each load). Types are weaker: the file is data, so validate. Do not put secrets in it; it is still public.

**Common mistakes:**
- Caching `config.json` for a year with the hashed assets.
- No fallback or error screen, so a missing file shows a blank page.
- Reading config at import time of a module, before the async load finished.

**Follow-up twist:** the CDN caches `config.json` for 10 minutes after you change the API URL. Mitigate: serve it with `Cache-Control: no-cache` (revalidate each time) or a short max-age, and keep old and new API hosts both working during the changeover.

</details>

---

### Scenario 8.10: Upgrading React Without a Weekend Outage

**Level:** Expert
**Concepts:** major upgrades, removed APIs, `ref` as a prop, staged rollout
**Time to attempt:** 20-40 min

**Situation**
A bookstore admin app (about 400 components, 180 npm dependencies, one release per week) runs React 18. Management wants React 19 for the new features, and the TypeScript and Vite majors are also behind. A previous attempt, "bump everything and fix what breaks", produced 600 type errors and was abandoned after three days. You must plan the upgrade. Two things you know about the code: many function components set `Component.defaultProps` for fallbacks, and a shared input component uses `forwardRef`. Below is a typical case.

```tsx
export function Greeting({ name }: { name?: string }) { return <p>Hello {name}</p> }
Greeting.defaultProps = { name: 'guest' }
```

**Your task**
1. Predict what `<Greeting />` renders in React 19 and what a new `ref` pattern looks like.
2. Design the upgrade plan (order, size of steps, verification, rollback).
3. Decide: one big-bang upgrade, or staged? Justify with risk reasoning.

<details>
<summary>Hints (try first without opening)</summary>

- Release notes for a major list removed APIs; which of them does your code use? Search for them first.
- Changing one variable at a time makes failures attributable.
- Defaults can be expressed in plain JavaScript or TypeScript.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** first measure the blast radius, then change one thing at a time, behind passing tests.

I ran the example on React 19.3.1: `render(<Greeting />)` produced the text `"Hello "`. The `defaultProps` on a function component is ignored, so `name` is `undefined`. Because the type says `name?: string`, TypeScript did not complain, which is why it can survive until runtime. `ref` is an ordinary prop on function components in React 19, and this compiled and worked in a test (`createRef` attached to the input):

```tsx
import type { Ref } from 'react'

export function Greeting({ name = 'guest' }: { name?: string }) {
  return <p>Hello {name}</p>
}
export function Field({ ref, label }: { ref?: Ref<HTMLInputElement>; label: string }) {
  return <label>{label}<input ref={ref} /></label>
}
```

**Answer:** _the plan_
1. Before touching versions: make `tsc`, lint and tests green on React 18 (baseline), and add a smoke test for the main flows. Search the code for removed or changed APIs named in the official upgrade guide (`defaultProps` on function components, legacy context, string refs, `ReactDOM.render`, `findDOMNode`). Count them.
2. Upgrade to the latest React 18.x first and fix its warnings, because that release prints deprecation warnings for what 19 removes (from documentation; not run here).
3. Replace `defaultProps` with default parameter values (mechanical, lint-enforceable), one feature folder per pull request. `forwardRef` still works in 19 (from documentation), so convert it later, gradually.
4. Bump React and `@types/react` together in one pull request; use the project's package-manager overrides if a library pins the old types.
5. Upgrade the other majors (TypeScript, Vite, test tooling) in separate pull requests, one per PR, each releasable.
6. Roll out behind the normal weekly release; keep the previous lockfile commit as the rollback, and watch error rates for a few days.

```
React 18 -> 18.latest -> [codemod PRs] -> React 19 -> then TypeScript -> then Vite
 (baseline)  (warnings)   (small, safe)   (one PR)     (own PR)         (own PR)
```

**Why the alternatives fail:**
- Big-bang: errors from React, type definitions, TypeScript and the bundler mix together; you cannot tell which change caused which failure (that is exactly what happened to the abandoned attempt).
- "Fix as warnings appear": runtime-only issues such as the ignored `defaultProps` do not warn at type level and surface as wrong UI in production.
- Never upgrading: dependencies drift until security fixes require a larger jump.

**Trade-offs:** staging costs calendar time (weeks instead of days) and extra review overhead, but each step is reversible. Pin versions with the lockfile and avoid `latest` ranges so builds stay reproducible.

**Common mistakes:**
- Upgrading `react` but not `@types/react` (or vice versa).
- Ignoring third-party libraries' peer-dependency ranges; check them before the bump.
- Running the test suite only after all bumps.

**Follow-up twist:** one critical UI library does not support React 19 yet. Options: wait and stay on 18 for that app, replace the library, or fork/patch it. If it is critical, wait and keep upgrading everything else that is compatible with 18; do not use `--force` to hide the peer conflict, because its failure would appear at runtime.

</details>

---

### Scenario 8.11: The Import Cycle That Returned undefined

**Level:** Expert
**Concepts:** circular imports, module boundaries, `no-restricted-imports`
**Time to attempt:** 20-40 min

**Situation**
In a warehouse app two modules were split during a refactor. `stock.ts` imports from `pricing.ts`, and `pricing.ts` imports a constant from `stock.ts`. Everything worked in development, but after an unrelated import reordering, one page crashes at startup with "Cannot access 'A_NAME' before initialization" in one environment while another environment prints `undefined-b` and silently shows wrong labels. The team also finds that features reach into each other's private files (`features/catalog/internal.ts`), which made the cycle possible. Below is a reduced version of the two files.

```ts
// a.ts
import { B_NAME, snapshot } from './b'
export const A_NAME = 'a'
export const combined = () => A_NAME + B_NAME + snapshot

// b.ts
import { A_NAME } from './a'
export const B_NAME = 'b'
export const snapshot = A_NAME + '-' + B_NAME   // runs when b.ts is evaluated
```

**Your task**
1. Predict the result when `a.ts` is the entry that starts first, and explain the evaluation order.
2. Fix it structurally.
3. Decide: how do you prevent new cycles and private-file imports across features? Show the rule.

<details>
<summary>Hints (try first without opening)</summary>

- ES modules evaluate dependencies first. Who is evaluated first when `a` imports `b` and `b` imports `a`?
- `snapshot` uses `A_NAME` at module top level, not inside a function.
- Look for the shared piece both files need and move it down a level.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** starting at `a.ts`, the engine first evaluates `b.ts` (a dependency). `b.ts` imports `a.ts`, which is already "in progress", so it is not re-run. When `b.ts` reaches `snapshot`, `A_NAME` has not been initialised yet.

I ran the reduced files as plain ES modules in Node with `a.mjs` as the entry: it threw `ReferenceError: Cannot access 'A_NAME' before initialization` (the temporal dead zone for `const`). Under Vitest the same files, loaded through its own module transform, did not throw; `snapshot` was `undefined-b`. The two environments differ in how they implement live bindings, so cycles can behave differently in dev, test and production bundles. The Vitest result also depends on which module the test imports first (importing `a` first gave `abundefined-b` from `combined()`). Only the real browser or Node output is authoritative; treat any cycle as a bug.

**Answer:** break the cycle by moving the shared value to a module neither depends on:

```ts
// names.ts (no imports)
export const A_NAME = 'a'
export const B_NAME = 'b'
// a.ts imports from ./names ; b.ts imports from ./names
```

Lint rule that blocks reaching into another feature's private files, tested with ESLint 10.16.0 on files `features/orders/total.ts`:

```js
// eslint.config.js
export default [{
  files: ['src/features/orders/**/*.ts'],
  rules: {
    'no-restricted-imports': ['error', { patterns: [{
      regex: '^@/features/[^/]+/.+',
      message: 'Import another feature through its index only: "@/features/<name>".',
    }] }],
  },
}]
```

A file importing `'@/features/catalog'` passed; one importing `'@/features/catalog/internal'` failed with:

```
2:1  error  '@/features/catalog/internal' import is restricted from being used by a pattern.
Import another feature through its index only: "@/features/<name>"  no-restricted-imports
```

Two cautions I hit while testing: patterns match the import specifier text, so a relative `../catalog/internal` slips past a rule written for `features/...` (use an alias for cross-feature imports, and forbid relative `../` imports across features); and this rule as written also blocks the orders feature from importing its own files through the alias, so import your own files relatively. Generate one such block per feature, or use a dedicated plugin (for example an import-cycle or boundaries rule) for cycle detection, since `no-restricted-imports` blocks private access but does not detect cycles.

```
Before:  a.ts <------> b.ts          After:   a.ts --> names.ts <-- b.ts
         (cycle)                              (dependencies point one way)
```

**Why the alternatives fail:**
- Reordering imports until it works: the order is fragile and breaks on the next refactor or in another bundler.
- Moving the failing statement into a function (lazy use): hides the symptom, but the cycle still makes initialisation order matter.
- Dynamic `import()` to dodge the cycle: it defers the problem to run time and makes errors async.

**Trade-offs:** an extra small module and stricter lint rules slow down quick hacks but make the dependency graph a tree-like layering. Rules that are too narrow get worked around.

**Common mistakes:**
- Barrel files (`index.ts` re-exporting everything) that import siblings, creating cycles the moment one sibling imports the barrel.
- Importing a type only with `import { X }` where `import type { X }` would erase the edge at build time (no runtime cycle for types).
- Disabling the lint rule per line instead of moving the code.

**Follow-up twist:** a cycle exists only through types (`import type`). Is it a problem? Not at run time, since type imports are erased, but it signals tangled design; breaking it still helps readability.

</details>

---

### Scenario 8.12: Stale Chunk After Friday's Deploy

**Level:** Expert
**Concepts:** `lazy`, `Suspense`, chunk load failure, retry design
**Time to attempt:** 20-40 min

**Situation**
A ticketing app splits routes with `React.lazy`. Every Friday at 16:00 a new build is deployed, and the host deletes the previous build's files (hashed names such as `Reports-3fa91c.js`). Within minutes support sees a spike: about 120 users report that opening "Reports" shows an error screen with a "Retry" button, but clicking Retry does nothing, and only a full browser reload fixes it. The logs show `ChunkLoadError` (a failed dynamic import) for the old hashed filename, because those users loaded the old main bundle before the deploy and it references the old chunk. (`ChunkLoadError` is the webpack name; with Vite the browser error is typically "Failed to fetch dynamically imported module", and Vite dispatches a `vite:preloadError` event on `window` when a preload fails, from documentation, so match on either in real code.) The error boundary from 8.6 is in place. Below is the current shell.

```tsx
type Loader = () => Promise<{ default: () => ReactNode }>
export function Shell({ loader }: { loader: Loader }) {
  const [Lazy] = useState(() => lazy(loader))
  return (
    <ErrorBoundary fallback={(reset) => <button onClick={reset}>Retry</button>}>
      <Suspense fallback={<p>Loading...</p>}><Lazy /></Suspense>
    </ErrorBoundary>
  )
}
```

**Your task**
1. Explain why Retry does nothing even if the network works.
2. Fix the retry so a second attempt really loads again, and say what you would do about the stale-bundle cause.
3. Decide: retry only, auto-reload the page, or keep old assets for a while? Justify with a recommendation.

<details>
<summary>Hints (try first without opening)</summary>

- What does `lazy()` store after its loader promise rejects?
- A new call to `lazy(loader)` creates a fresh cache.
- Consider what the host does with old files, and what a reload does to a stale main bundle.

</details>

<details>
<summary>Solution and explanation</summary>

**Diagnosis / approach:** `lazy` calls the loader once and caches the result, including a rejection. Resetting the boundary re-renders the same `Lazy` component, which immediately throws the cached error again. The loader is never called a second time.

I proved this with a loader that rejects on the first call and resolves on the second: with the current `Shell`, after clicking Retry the page still showed "Retry" and the loader had been called exactly 1 time.

**Answer:** create a new lazy component for each attempt:

```tsx
export function ShellFixed({ loader }: { loader: Loader }) {
  const [attempt, setAttempt] = useState(0)
  const Lazy = useMemo(() => lazy(loader), [loader, attempt])
  return (
    <ErrorBoundary fallback={(reset) => (
      <button onClick={() => { setAttempt(a => a + 1); reset() }}>Retry</button>
    )}>
      <Suspense fallback={<p>Loading...</p>}><Lazy /></Suspense>
    </ErrorBoundary>
  )
}
```

With the same flaky loader, clicking Retry loaded "Reports page" and the loader had been called 2 times. `loader` must be a stable reference (defined outside the render), or the memo recreates on every render.

That fix only helps when the second request can succeed, for example a flaky network. In the Friday case the file is gone from the server, so every retry fails. The cause is a stale main bundle. Recommendation:

```
Friday 16:00 deploy
  old tab: main.old.js -> asks for Reports-3fa91c.js -> 404 (deleted)
  fix A: keep the previous build's assets ~ 1-7 days  (host/CDN setting)
  fix B: on ChunkLoadError, after one failed retry, do ONE full reload
         (guard with sessionStorage flag so it cannot loop)
```

**Why the alternatives fail:**
- Retry only: handles flaky networks but cannot recover from a deleted chunk.
- Always reload automatically on any error: an unrelated bug would reload forever and lose the user's unsaved form; reload only for chunk-load errors, once.
- Disabling code splitting: fewer chunk errors, but a larger first load for everyone and the same stale-bundle issue for other assets.

**Trade-offs:** keeping old assets costs storage and means old clients may talk to a newer API (needs API backward compatibility for the overlap window). Auto-reload may interrupt a user mid-task; show a "A new version is available, reload" banner instead if forms are common.

**Common mistakes:**
- Recreating `lazy(...)` inside render without memoisation, which remounts the page on every render.
- Not distinguishing a network error from a code error in the fallback text.
- Caching `index.html` for a long time, so users keep requesting old chunk names.

**Follow-up twist:** the reload guard uses `sessionStorage`, which is blocked in the user's private window and throws. What do you do? Wrap storage access in `try/catch` and, if it fails, skip the auto-reload and show the manual banner; never let the recovery code create a second failure.

</details>

---

**Topic 8 summary: patterns to remember**
- A control's accessible name comes from a real `<label>` (or `aria-labelledby`), not from a placeholder; use `useId` to link labels, hints and errors safely.
- Use native elements (`button`, `a`, `dialog`) before ARIA; `role` changes what is announced, never what the browser does; dialogs must move focus in, close on Escape, restore focus and have a name (native `<dialog>` with `showModal()` is the lowest-effort route, from documentation).
- Organise by feature, keep `shared/` free of business knowledge, and allow cross-feature imports only through each feature's index; enforce with lint.
- Prefer composition (children, slots, compound components) to boolean and `xxxContent` props; keep props for small, closed choices.
- Error boundaries catch render-time errors only; place them at root, route and widget level, log from `onError`, and reset by changing a `key`; handle event and async errors explicitly.
- `VITE_` variables are inlined as public literals at build time; for one artifact in many environments load validated config at run time.
- `vite build` does not type-check; make `tsc`, lint, tests and build explicit CI gates, and upgrade majors one at a time behind a green baseline.
- Cycles and stale lazy chunks are failures of structure and deployment: break cycles with a lower module, and create a new `lazy` on retry plus keep old assets or reload once.

**Self-assessment**

| Skill | I can do it blind | Need practice |
|---|---|---|
| Label, describe and keyboard-enable a form and a clickable card correctly | [ ] | [ ] |
| Structure a codebase by feature and enforce import boundaries | [ ] | [ ] |
| Place error boundaries and handle what they do not catch | [ ] | [ ] |
| Explain Vite env, build vs type-check, and plan a safe upgrade and deploy | [ ] | [ ] |


---
