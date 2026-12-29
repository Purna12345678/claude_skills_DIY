# 06 — Modern React: The Mentor's Guide (React 19.3 + React Compiler 1.0)

> Written as a mentor talking to a mentee. Companion notes: `01`–`03` (history, why frameworks exist, React internals such as virtual DOM / Fiber / hook slots), [`04-javascript-modern-syntax.md`](./04-javascript-modern-syntax.md) and [`05-typescript-guide.md`](./05-typescript-guide.md).
> **Version covered:** this guide teaches the **latest React — React 19.3 (current release 19.3.1)** — together with **React Compiler 1.0**. That is how you write React *today*. It deliberately does not walk through older versions.
> **Recommended modern setup:** **Vite + React + TypeScript** for SPAs (`npm create vite@latest my-app -- --template react-ts`, or `react-compiler-ts` to get the compiler pre-configured), or **Next.js 16** (App Router) / **React Router v8 framework mode** when you need server rendering and React Server Components.
> All examples are **TypeScript (TSX)** and are meant to run in a Vite `react-ts` app unless noted. They were type-checked with `tsc --strict` against `react@19.3.1` and `@types/react@19.3`. Reference date: **2026-12-23**; final review **2026-12-24**. A claim that could not be confirmed against official sources would be marked **⚠️ Verify**; after the final review none remain.

---

## Introduction — how to use this guide

React is small on the surface (components, props, state, effects) and deep underneath (rendering, scheduling, servers). The fastest way to become an expert is **not** to memorise every hook; it is to build a correct mental model:

1. **UI = f(state).** You describe *what* the screen should look like for a given state; React figures out *how* to update the DOM.
2. **Rendering is just calling your function.** A render is React calling your component function to get a description (elements). It is not "painting".
3. **State is a snapshot.** Each render sees the values of props/state *as they were for that render*.
4. **Effects synchronise with the outside world.** They are not "lifecycle callbacks"; they're for things outside React (network, timers, DOM APIs, subscriptions).

The guide is split into **importance tiers**:

| Tier | Meaning | When you need it |
|---|---|---|
| **Tier 1 – Must know** | Daily use | Day 1 of a React job |
| **Tier 2 – Important** | Used on every real project, including the bugs every project has | Within your first months |
| **Tier 3 – Advanced** | Expert territory: concurrency, React 19 features, servers, compiler | When you own architecture/performance |
| **Tier 4 – Legacy & gotchas** | Old code you will meet; anti-patterns | When reading/maintaining older code |

Each feature follows the same template: **Purpose** (the problem it solves) → **Example** → **How it works** → **Pitfalls** → **Mentor tip**.

> **Marker legend:** 🆕 **New** = introduced in React 19 / 19.x or the React Compiler. Everything unmarked is stable, long-standing React that you write the same way today. ⚠️ **Verify** = a claim I could not confirm against official docs; check it before relying on it (after the final review, none remain in this guide).

After the tiers, [§8 Working like a senior React engineer](#8-working-like-a-senior-react-engineer) covers what an API list cannot: where state should live, how to debug, what to look for in code review, and how to keep learning.

### What lasts and what changes

| | Lasts a whole career: learn it deeply | Changes every year or two: learn where to look it up |
|---|---|---|
| **What** | UI as a function of state; one-way data flow; minimal state with a single source of truth ([§2.15](#215-thinking-in-react-mockup--components)); render as a pure calculation and state as a snapshot ([§2.7](#27-usestate), [§3.6](#36-rendering-behaviour-and-batching)); identity by type, position and key ([§4.1](#41-reconciliation-and-keys-in-depth)); effects as synchronisation with cleanup ([§2.9](#29-useeffect)); composition ([§2.11](#211-composition-over-inheritance)); the difference between server state, client state and URL state ([§3.13](#313-state-management-landscape)); accessibility ([§3.16](#316-accessibility-a11y)) | Which hook arrived in which release; router and framework APIs (React Router, Next.js); data, form and styling libraries; build tools and templates; compiler and lint configuration; version numbers and release dates |
| **How to study it** | Predict what will render and in which order before you run it; explain a bug in terms of state and identity | Read the release post once; open the library's documentation on the day you use it |
| **How it shows up at work** | Component design, debugging, code review, and every UI framework you will ever use (the same ideas appear in Vue, Svelte, Solid and SwiftUI) | An upgrade pull request, a migration guide, a new project template |

Every version number, package name and command in this guide is a snapshot from December 2026. The ideas in the left column were already true of React in 2015. If you have limited time, spend it on Tier 1, [§3.6](#36-rendering-behaviour-and-batching), [§3.17](#317-stale-closures), [§4.1](#41-reconciliation-and-keys-in-depth) and [§8](#8-working-like-a-senior-react-engineer).

**Why the tiers are ordered this way.** The tiers follow how soon you need something in a real job, and not how new or impressive it is. Stale closures are in Tier 2 because they cause bugs in the first weeks, while Server Components are in Tier 3 because you can build good applications for a long time without owning that architecture.

---

## Table of contents

1. [What React is, and how it relates to JavaScript and TypeScript](#1-what-react-is-and-how-it-relates-to-javascript-and-typescript)
   - [1.1 JS vs TS vs React](#11-js-vs-ts-vs-react)
   - [1.2 Library vs framework vs meta-framework](#12-library-vs-framework-vs-meta-framework)
   - [1.3 The same counter three ways](#13-the-same-counter-three-ways)
   - [1.4 Starting a project today](#14-starting-a-project-today)
   - [1.5 How JSX compiles](#15-how-jsx-compiles)
2. [Tier 1 — Must know (daily use)](#2-tier-1--must-know-daily-use)
   - [2.1 Components and JSX rules](#21-components-and-jsx-rules)
   - [2.2 Props (and typing them)](#22-props-and-typing-them)
   - [2.3 `children`](#23-children)
   - [2.4 Conditional rendering](#24-conditional-rendering)
   - [2.5 Lists and keys](#25-lists-and-keys)
   - [2.6 Events](#26-events)
   - [2.7 `useState`](#27-usestate)
   - [2.8 Controlled inputs and forms](#28-controlled-inputs-and-forms)
   - [2.9 `useEffect`](#29-useeffect)
   - [2.10 Lifting state up](#210-lifting-state-up)
   - [2.11 Composition over inheritance](#211-composition-over-inheritance)
   - [2.12 Fetching data](#212-fetching-data)
   - [2.13 Styling options](#213-styling-options)
   - [2.14 The Rules of Hooks](#214-the-rules-of-hooks)
   - [2.15 Thinking in React (mockup → components)](#215-thinking-in-react-mockup--components)
3. [Tier 2 — Important](#3-tier-2--important)
   - [3.1 `useRef`](#31-useref)
   - [3.2 `useContext` and avoiding prop drilling](#32-usecontext-and-avoiding-prop-drilling)
   - [3.3 `useReducer`](#33-usereducer)
   - [3.4 Custom hooks](#34-custom-hooks)
   - [3.5 `useMemo` / `useCallback` / `React.memo` and the React Compiler](#35-usememo--usecallback--reactmemo-and-the-react-compiler)
   - [3.6 Rendering behaviour and batching](#36-rendering-behaviour-and-batching)
   - [3.7 StrictMode](#37-strictmode)
   - [3.8 Error boundaries](#38-error-boundaries)
   - [3.9 `Suspense` and `lazy`](#39-suspense-and-lazy)
   - [3.10 Portals](#310-portals)
   - [3.11 Forwarding refs / `ref` as a prop](#311-forwarding-refs--ref-as-a-prop)
   - [3.12 Routing (React Router)](#312-routing-react-router)
   - [3.13 State management landscape](#313-state-management-landscape)
   - [3.14 Forms with React Hook Form + zod](#314-forms-with-react-hook-form--zod)
   - [3.15 Testing (Vitest + React Testing Library)](#315-testing-vitest--react-testing-library)
   - [3.16 Accessibility (a11y)](#316-accessibility-a11y)
   - [3.17 Stale closures](#317-stale-closures)
4. [Tier 3 — Advanced (expert territory)](#4-tier-3--advanced-expert-territory)
   - [4.1 Reconciliation and keys in depth](#41-reconciliation-and-keys-in-depth)
   - [4.2 Fiber and concurrent rendering](#42-fiber-and-concurrent-rendering)
   - [4.3 `useTransition` and `useDeferredValue`](#43-usetransition-and-usedeferredvalue)
   - [4.4 `useId`, `useSyncExternalStore`, `useLayoutEffect`, `useInsertionEffect`](#44-useid-usesyncexternalstore-uselayouteffect-useinsertioneffect)
   - [4.5 React 19 Actions, `useActionState`, `useFormStatus`, `useOptimistic` and form `action`](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action)
   - [4.6 `use()`](#46-use)
   - [4.7 React 19 DOM features](#47-react-19-dom-features)
   - [4.8 React Server Components and Server Functions](#48-react-server-components-and-server-functions)
   - [4.9 Streaming SSR and hydration](#49-streaming-ssr-and-hydration)
   - [4.10 React Compiler](#410-react-compiler)
   - [4.11 Newest additions: React 19.1, 19.2 and 19.3](#411-newest-additions-react-191-192-and-193)
   - [4.12 Performance profiling and virtualization](#412-performance-profiling-and-virtualization)
   - [4.13 Patterns: compound components, render props, HOCs](#413-patterns-compound-components-render-props-hocs)
5. [Tier 4 — Know they exist / legacy & gotchas](#5-tier-4--know-they-exist--legacy--gotchas)
   - [5.1 Class components and lifecycle methods → hooks](#51-class-components-and-lifecycle-methods--hooks)
   - [5.2 Removed or deprecated in React 19](#52-removed-or-deprecated-in-react-19)
   - [5.3 Common anti-patterns](#53-common-anti-patterns)
6. [React 19 at a glance: what's new](#6-react-19-at-a-glance-whats-new)
7. [Complete mini project walkthrough](#7-complete-mini-project-walkthrough)
8. [Working like a senior React engineer](#8-working-like-a-senior-react-engineer)
   - [8.1 How experienced engineers decide](#81-how-experienced-engineers-decide)
   - [8.2 One update, from click to screen](#82-one-update-from-click-to-screen)
   - [8.3 Debugging React](#83-debugging-react)
   - [8.4 A testing strategy](#84-a-testing-strategy)
   - [8.5 Performance and accessibility as habits](#85-performance-and-accessibility-as-habits)
   - [8.6 Code review red flags](#86-code-review-red-flags)
   - [8.7 Production bugs you will meet](#87-production-bugs-you-will-meet)
   - [8.8 How to keep learning](#88-how-to-keep-learning)
   - [8.9 Practice path: what to build next](#89-practice-path-what-to-build-next)
9. [Interview questions with answers](#9-interview-questions-with-answers)
10. [Exercises](#10-exercises)
11. [Exercise solutions](#11-exercise-solutions)
12. [One-page cheat sheet](#12-one-page-cheat-sheet)

---

# 1. What React is, and how it relates to JavaScript and TypeScript

## 1.1 JS vs TS vs React

| | **JavaScript** | **TypeScript** | **React** |
|---|---|---|---|
| What is it? | A programming language (ECMAScript) | A *superset* of JS that adds static types; compiles to JS | A **library** for building UIs out of components |
| Runs where? | Browser, Node, etc. | Never directly — it's erased to JS at build time | In JS, in the browser (and on servers for SSR/RSC) |
| Solves | General programming | Catching mistakes before runtime, better tooling | Keeping UI in sync with state declaratively |
| File extensions | `.js`, `.jsx` | `.ts`, `.tsx` | uses `.jsx` / `.tsx` for JSX syntax |
| Relationship | The foundation | Adds types on top of JS | Written in JS; you use it from JS **or** TS |

Key points:

- **React is not a language.** `useState`, `useEffect` are just JavaScript functions exported from the `react` package.
- **JSX is not HTML and not JS** — it's a syntax extension that a compiler (Babel, SWC, esbuild, TypeScript) turns into plain JS function calls.
- **TSX** = JSX inside a TypeScript file. TypeScript checks your props, state, event handlers, and hooks.
- You can write React without TS, but in 2026 almost every professional codebase uses TS. See [`05-typescript-guide.md`](./05-typescript-guide.md).

React's core idea, in one line:

```text
UI = f(state)
```

You write a function `f` (a component). Given the same props and state, it returns the same description of UI. React takes care of making the DOM match that description. (Internals of how: see notes 01–03 on virtual DOM and Fiber, and [§4.1](#41-reconciliation-and-keys-in-depth).)

## 1.2 Library vs framework vs meta-framework

| Term | Meaning | Examples |
|---|---|---|
| **Library** | You call it; it does one job. You choose the rest of the stack. | **React** (view layer), Zustand, TanStack Query |
| **Framework** | It calls *your* code ("inversion of control"), gives structure, routing, conventions, often a CLI/build. | Angular, Vue (+ its ecosystem), SvelteKit |
| **Meta-framework** | A framework built *on top of* a UI library, adding routing, data loading, SSR/SSG, bundling, deployment. | **Next.js**, **React Router v8 (framework mode)**, Expo (React Native + web), TanStack Start |

> **Where did Remix go?** Remix v1/v2 was effectively a feature branch of React Router; its ideas were merged back into React Router v7 ("framework mode"). React Router v8 (June 2026) is the React meta-framework from that team, and "Remix 3" is now a separate, different direction. Remix v2 is end-of-life.

React alone gives you: components, state, effects, context, rendering to DOM (via `react-dom`). It does **not** give you routing, data fetching conventions, forms, or a build tool. That's why the official docs (react.dev) recommend creating new apps with a framework (Next.js, React Router, Expo), and a build tool such as Vite, Parcel or Rsbuild when you want a custom setup or are learning from scratch. Their rule of thumb: *if your app needs routing, you would probably benefit from a framework.*

> **Mentor tip:** "React vs Angular" is not an apples-to-apples comparison. "React + Vite + React Router + TanStack Query" vs Angular is. "Next.js vs Angular" is closer.

## 1.3 The same counter three ways

The best way to feel what React adds is to build the same thing three times.

### (a) Vanilla JavaScript — imperative DOM

```html
<!-- index.html -->
<button id="inc">Count: 0</button>
<script type="module">
  let count = 0;                                   // state lives in a variable
  const btn = document.getElementById('inc');

  btn.addEventListener('click', () => {
    count += 1;
    btn.textContent = `Count: ${count}`;           // YOU must update the DOM by hand
  });
</script>
```

What it makes you do: find the element, attach a listener, **manually keep the variable and the DOM in sync**. With 20 pieces of state and 50 DOM nodes this becomes a web of "when X changes, also update A, B, C" — the pain described in notes 01–02.

### (b) React with JSX (plain JavaScript)

```jsx
// Counter.jsx
import { useState } from 'react';

export function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(count + 1)}>Count: {count}</button>;
}
```

What React adds: you **declare** the output for a given `count`. You never touch the DOM. Calling `setCount` tells React "state changed, re-run me and reconcile".

### (c) React with TSX (TypeScript)

```tsx
// Counter.tsx
import { useState } from 'react';

type CounterProps = {
  initial?: number;
  step?: number;
  onChange?: (value: number) => void;
};

export function Counter({ initial = 0, step = 1, onChange }: CounterProps) {
  const [count, setCount] = useState<number>(initial);

  const increment = () => {
    const next = count + step;
    setCount(next);
    onChange?.(next);
  };

  return <button onClick={increment}>Count: {count}</button>;
}
```

What TypeScript adds: `<Counter step="2" />` is now a **compile error** (string, not number); `onChange` receives a `number`; typos in prop names are caught in the editor.

### A todo, three ways (shorter)

```ts
// Vanilla: you create/remove nodes yourself
const list = document.querySelector('ul')!;
function addTodo(text: string) {
  const li = document.createElement('li');
  li.textContent = text;
  list.appendChild(li);        // and removal, editing, filtering = more manual code
}
```

```tsx
// React TSX: state is data; the list is derived from it
type Todo = { id: number; text: string };

function Todos() {
  const [todos, setTodos] = useState<Todo[]>([]);
  return (
    <>
      <button onClick={() => setTodos([...todos, { id: Date.now(), text: 'new' }])}>Add</button>
      <ul>{todos.map(t => <li key={t.id}>{t.text}</li>)}</ul>
    </>
  );
}
```

| Step | Who updates the DOM? | Who checks types? | Cost |
|---|---|---|---|
| Vanilla JS | You, by hand | Nobody | Bugs grow with UI size |
| React JSX | React | Nobody (runtime errors) | Learn component model |
| React TSX | React | TypeScript compiler | Learn types too; fewer runtime bugs |

## 1.4 Starting a project today

**Create React App (CRA) is deprecated.** The React team deprecated it for new apps on **14 February 2025** ("Sunsetting Create React App"); it only receives maintenance fixes. They recommend a framework or a build tool instead. Don't start new projects with it.

| Goal | Command | Notes |
|---|---|---|
| Learn React / SPA / internal tool | `npm create vite@latest my-app -- --template react-ts` | Fast dev server, TS template. Then `cd my-app && npm i && npm run dev`. |
| Same, with the React Compiler 🆕 | `npm create vite@latest my-app -- --template react-compiler-ts` | Pre-wires `babel-plugin-react-compiler` ([§4.10](#410-react-compiler)). |
| Full-stack, SEO, server rendering, RSC | `npx create-next-app@latest` | Next.js 16 App Router uses React Server Components; offers the compiler at setup. |
| Routing + data loaders with SSR option | `npx create-react-router@latest` | React Router v8 "framework mode" (needs React ≥ 19.2.7, Node ≥ 22.22). |

> Current `create-vite` React templates lint with **Oxlint**. If your team uses ESLint, add `eslint-plugin-react-hooks` ([§2.14](#214-the-rules-of-hooks)).

Typical Vite structure:

```text
my-app/
├─ index.html            # entry; <div id="root"></div> + <script type="module" src="/src/main.tsx">
├─ package.json
├─ tsconfig.json         # "jsx": "react-jsx"  (new JSX transform)
├─ vite.config.ts
└─ src/
   ├─ main.tsx           # createRoot(...).render(<App />)
   ├─ App.tsx
   └─ components/
```

```tsx
// src/main.tsx
import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import App from './App';

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <App />
  </StrictMode>,
);
```

## 1.5 How JSX compiles

JSX is syntax sugar. This:

```tsx
const el = <button className="btn" onClick={go}>Hi {firstName}</button>;
```

compiles (with the modern **automatic JSX runtime**, the default in Vite/Next/TS `"jsx": "react-jsx"`) to:

```js
import { jsxs as _jsxs } from 'react/jsx-runtime';   // auto-imported by the compiler
// (`jsx` is used for zero/one child, `jsxs` for a static list of several children)
const el = _jsxs('button', { className: 'btn', onClick: go, children: ['Hi ', firstName] });
```

(Older setups with `"jsx": "react"` emit `React.createElement(...)` and need `import React from 'react'` in every file — you may see that in legacy code.)

Either way the result is a plain **element object** (a description), roughly:

```js
{ $$typeof: Symbol.for('react.transitional.element'), type: 'button', key: null,
  props: { className: 'btn', onClick: go, children: ['Hi ', firstName] } }
// In React 19, `ref` is an ordinary prop (props.ref); reading element.ref is deprecated.
```

- Lowercase tag (`button`) → string → DOM element. Capitalised (`Counter`) → a function/class reference → component.
- `tsconfig.json` option: `"jsx": "react-jsx"` (new transform). `"preserve"` leaves JSX for another tool. `"react"` = old `createElement`.
- Elements are **immutable descriptions**, cheap to create. React compares old and new descriptions (reconciliation) and applies minimal DOM changes.

**Mentor tip.** Whenever JSX confuses you, mentally rewrite it as nested function calls. Everything — `{}` expressions, `&&`, `.map` — then becomes ordinary JavaScript.

---

# 2. Tier 1 — Must know (daily use)

## 2.1 Components and JSX rules

**Purpose.** Before components, UIs were built from page-wide templates plus jQuery-style DOM manipulation: markup in one place, behaviour in another, no way to reuse a "card" with its own logic. A **component** packages markup + logic + (optionally) state into a reusable unit.

**Example.**

```tsx
// A component is a function that returns JSX. Name MUST start with a capital letter.
function Greeting() {
  return <h1>Hello, React</h1>;
}

// Use it like an HTML tag
export default function App() {
  return (
    <main>
      <Greeting />
      <Greeting />
    </main>
  );
}
```

**JSX rules (memorise these):**

| Rule | Wrong | Right |
|---|---|---|
| Return **one root** (wrap in element or Fragment) | `return <h1/><p/>` | `return <><h1/><p/></>` |
| Close all tags | `<img src="a.png">` `<br>` | `<img src="a.png" />` `<br />` |
| `className`, not `class` | `<div class="x">` | `<div className="x">` |
| `htmlFor`, not `for` | `<label for="a">` | `<label htmlFor="a">` |
| camelCase attributes/events | `onclick`, `tabindex` | `onClick`, `tabIndex` |
| `{}` embeds JS **expressions** (not statements) | `{if (x) {...}}` | `{x ? <A/> : <B/>}` |
| `style` takes an **object** | `style="color:red"` | `style={{ color: 'red', fontSize: 14 }}` |
| Components are Capitalised | `<greeting />` (treated as HTML tag) | `<Greeting />` |
| Comments in JSX | `<!-- c -->` | `{/* c */}` |

**Fragments** (`<>...</>`) let you return multiple siblings without an extra DOM node.

**How it works.** Each component function is called by React during **render**; it returns elements (descriptions). React stores your component *instances* in a tree (fibers — see notes 03 and [§4.2](#42-fiber-and-concurrent-rendering)). A component must be **pure**: same props/state in → same JSX out, with no side effects during render.

**Pitfalls.**
- Defining a component *inside* another component: it is a **new function every render**, so React sees a different type and **unmounts/remounts** it (losing state, focus). Always define at module level.
- Lowercase component names silently become DOM tags.
- Mutating variables declared outside the component during render (impure).

**Mentor tip.** One component per file for non-trivial ones; name files like the component (`TodoItem.tsx`); prefer `function` declarations for components (clear stack traces, hoisting). Avoid `React.FC` — plain typed props are simpler (explained next).

---

## 2.2 Props (and typing them)

**Purpose.** Props are the **inputs** to a component: how a parent configures a child. They flow one way, parent → child ("one-way data flow"). Before props, "components" shared data through globals or DOM attributes.

**Example — typed props in TSX.**

```tsx
type ButtonProps = {
  label: string;                         // required
  variant?: 'primary' | 'secondary';     // optional, union of literals
  disabled?: boolean;
  onClick: (event: React.MouseEvent<HTMLButtonElement>) => void;
};

function Button({ label, variant = 'primary', disabled = false, onClick }: ButtonProps) {
  return (
    <button className={`btn btn-${variant}`} disabled={disabled} onClick={onClick}>
      {label}
    </button>
  );
}

// Usage
<Button label="Save" onClick={e => console.log(e.currentTarget)} />
// <Button label={42} />            // TS error: number is not assignable to string
// <Button label="x" variant="red"/> // TS error
```

Useful typing recipes:

```tsx
// Extend a native element's props
type InputProps = React.ComponentPropsWithoutRef<'input'> & { label: string };

function TextField({ label, id, ...rest }: InputProps) {
  return (
    <label>
      {label}
      <input id={id} {...rest} />
    </label>
  );
}

// Generic component
type ListProps<T> = { items: T[]; render: (item: T) => React.ReactNode };
function List<T>({ items, render }: ListProps<T>) {
  return <ul>{items.map((it, i) => <li key={i}>{render(it)}</li>)}</ul>;
}

// Discriminated union props: only valid combinations compile
type AlertProps =
  | { kind: 'info'; message: string }
  | { kind: 'error'; message: string; onRetry: () => void };
```

**How it works.** React passes a single `props` object as the function's argument; destructuring in the parameter list is just JS ([`04`](./04-javascript-modern-syntax.md)). Props are **read-only** — never mutate them.

**Pitfalls.**
- Passing a new object/array/function literal as a prop every render defeats `React.memo` (see [§3.5](#35-usememo--usecallback--reactmemo-and-the-react-compiler)).
- `{...props}` spreading everything hides what a component needs; use sparingly.
- `defaultProps` is **removed for function components in React 19** 🆕; use default parameter values (as above).

**Mentor tip.** Prefer `type` or `interface` for props, **named after the component** (`ButtonProps`). Prefer explicit unions over `string`. Use `React.ReactNode` for "anything renderable", `React.ReactElement` for "must be an element". Passing `React.FC<Props>` is no longer recommended: it used to implicitly add `children` (removed in `@types/react` 18) and complicates generics/defaults.

---

## 2.3 `children`

**Purpose.** Lets a component wrap arbitrary content (like HTML's `<div>...</div>`), enabling layout/wrapper components without the wrapper knowing its content.

**Example.**

```tsx
type CardProps = { title: string; children: React.ReactNode };

function Card({ title, children }: CardProps) {
  return (
    <section className="card">
      <h2>{title}</h2>
      <div className="card-body">{children}</div>
    </section>
  );
}

<Card title="Profile">
  <p>Any JSX here</p>
  <Button label="Edit" onClick={() => {}} />
</Card>
```

Other "slots" are just props that hold JSX:

```tsx
type PageProps = { header: React.ReactNode; sidebar: React.ReactNode; children: React.ReactNode };
function Page({ header, sidebar, children }: PageProps) {
  return (<div><header>{header}</header><aside>{sidebar}</aside><main>{children}</main></div>);
}
```

**How it works.** `children` is the content between the tags, passed as `props.children`. It can be a string, element, array, or `undefined`. `React.Children` utilities exist (`map`, `count`, `toArray`) but are rarely needed and considered legacy-ish; prefer explicit props or composition.

**Pitfalls.** Wrapper components that re-render because *their* state changes do **not** re-render `children` created by an outer parent — a handy performance trick (children elements are the same object identity). See [§3.6](#36-rendering-behaviour-and-batching).

**Mentor tip.** Type `children` as `React.ReactNode` unless you really need a single element; use named slot props (`header`, `footer`) when a component has more than one hole to fill.

---

## 2.4 Conditional rendering

**Purpose.** Show different UI for different states (loading, error, empty, data) without touching the DOM by hand — in vanilla JS you would toggle `display` or add/remove nodes yourself.

**Example.**

```tsx
function Status({ loading, error, user }: { loading: boolean; error?: string; user?: { name: string } }) {
  if (loading) return <Spinner />;                 // early return — clearest for big branches
  if (error) return <p role="alert">{error}</p>;
  if (!user) return null;                          // render nothing

  return (
    <div>
      <h3>{user.name}</h3>
      {/* && for "show or nothing" */}
      {user.name.length > 10 && <small>long name</small>}
      {/* ternary for either/or */}
      {user.name ? <b>Named</b> : <i>Anonymous</i>}
    </div>
  );
}
```

> Careful: a `// comment` placed *between JSX tags* is not a comment — it renders as literal text. Inside JSX children always use `{/* … */}`.

**How it works.** JSX is just expressions, so any JavaScript conditional works. `null`, `undefined`, `false` and `true` render nothing.

| Technique | Use when |
|---|---|
| `if` + early `return` | Whole-component branches (loading/error) |
| `cond && <X />` | Show or nothing |
| `cond ? <A /> : <B />` | Two alternatives |
| Lookup object / `switch` in a helper | Many variants (`status` → component) |
| `null`/`false`/`undefined`/`true` render nothing | Allowed; **`0` and `NaN` render as text!** |

**Pitfalls.** Classic trap: `{items.length && <List />}` renders a literal **`0`** when empty. Use `{items.length > 0 && <List />}` or a ternary.

**Mentor tip.** Don't nest ternaries more than one level — extract a small component or variable. Conditionally *rendering* differs from conditionally *calling hooks* (which is forbidden — [§2.14](#214-the-rules-of-hooks)).

---

## 2.5 Lists and keys

**Purpose.** Render a collection by mapping data to elements. Keys give React a stable identity for each item.

**Example.**

```tsx
type Todo = { id: string; text: string; done: boolean };

function TodoList({ todos }: { todos: Todo[] }) {
  return (
    <ul>
      {todos.map(todo => (
        <li key={todo.id} className={todo.done ? 'done' : ''}>
          {todo.text}
        </li>
      ))}
    </ul>
  );
}
```

**Why keys matter.** When the list changes, React must decide: which old child corresponds to which new child? With keys it matches by identity (insertion/reorder/removal done precisely); without stable keys it matches by **position**. Consequences of index keys on a reorderable/filterable list:

```tsx
// Wrong: index as key + inputs with local state
{items.map((item, i) => <Row key={i} item={item} />)}
// Delete item 0: Row component at position 0 is REUSED for the old item 1, keeping the
// OLD item 0's internal state (typed text, checkbox, focus). Visual bugs.
```

| Key choice | Verdict |
|---|---|
| Stable unique ID from your data (`todo.id`, DB id) | ✅ Best |
| Generated once when creating the item (`crypto.randomUUID()` at creation) | ✅ OK |
| Array index | Only for static lists that never reorder/insert/delete and have no state |
| `Math.random()` / `Date.now()` during render | ❌ New key each render → everything remounts |

**How it works.** Keys are **scoped to siblings**, are not passed as a prop (`props.key` is unavailable), and a change of key = destroy + recreate. That last fact is a feature: `<Profile key={userId} />` resets all of Profile's state when `userId` changes ([§2.9](#29-useeffect) "you might not need an effect"). Deep dive: [§4.1](#41-reconciliation-and-keys-in-depth).

**Pitfalls.** Put the key on the **outermost element returned by `map`** — for fragments use `<Fragment key={id}>` (not `<>`).

**Mentor tip.** If your data has no IDs, create them **when the item is created** (`crypto.randomUUID()`), never during render.

---

## 2.6 Events

**Purpose.** Respond to user input. In vanilla JS you call `addEventListener` on each node and must remember to remove listeners; in React you pass a handler as a prop and React wires (and unwires) it for you.

**Example.**

```tsx
function SearchBox() {
  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    console.log(e.target.value);
  };
  const handleSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();                 // stop browser's full-page submit
    // ...
  };
  const handleKey = (e: React.KeyboardEvent<HTMLInputElement>) => {
    if (e.key === 'Escape') (e.target as HTMLInputElement).blur();
  };

  return (
    <form onSubmit={handleSubmit}>
      <input onChange={handleChange} onKeyDown={handleKey} />
      <button type="submit" onClick={() => alert('clicked')}>Go</button>
    </form>
  );
}
```

| Concept | Detail |
|---|---|
| Naming | camelCase: `onClick`, `onChange`, `onSubmit`, `onKeyDown`, `onMouseEnter` |
| Value | Pass a **function**, don't call it: `onClick={handle}` ✅ `onClick={handle()}` ❌ |
| Event object | `SyntheticEvent`: cross-browser wrapper around the native event (`e.nativeEvent` for the raw one). Events are not pooled, so async access is safe. |
| Typing | `React.MouseEvent<HTMLButtonElement>`, `React.ChangeEvent<HTMLInputElement>`, `React.SubmitEvent<HTMLFormElement>`, `React.KeyboardEvent<…>` … (current `@types/react` marks the old `React.FormEvent` as deprecated: use `SubmitEvent` for `onSubmit`, `ChangeEvent` for `onChange`) |
| Passing args | `onClick={() => remove(todo.id)}` |
| Propagation | Events **bubble**; `e.stopPropagation()` stops; `onClickCapture` is the capture-phase variant |

**How it works.** React attaches listeners at the **root container** (event delegation) — at the root DOM node — and dispatches synthetic events through the React tree. This makes embedding several React roots on one page safe.

**Pitfalls.** Calling instead of passing; forgetting `e.preventDefault()` in forms; using `e.target` when you need `e.currentTarget` (`target` may be a child element such as an icon).

**Mentor tip.** Name handlers: `handleX` inside the component; `onX` for props. Inline arrow functions are fine — don't prematurely `useCallback`.

---

## 2.7 `useState`

**Purpose.** State used to live only in **class components** (`this.state`, `this.setState`) — verbose, `this` binding bugs, logic split across lifecycle methods. Plain variables inside a function component reset every render and changing them doesn't re-render. `useState` gives a function component **persistent state + a way to trigger re-render**.

**Example.**

```tsx
import { useState } from 'react';

type User = { id: string; name: string };
function loadUserFromStorage(): User {
  return JSON.parse(localStorage.getItem('user') ?? '{"id":"0","name":"Guest"}');
}

function Counter() {
  const [count, setCount] = useState(0);            // inferred number
  const [name, setName] = useState<string | null>(null);   // explicit type for unions/null
  const [user, setUser] = useState<User>(() => loadUserFromStorage());  // lazy initialiser

  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

### Functional updates

```tsx
function Triple() {
  const [n, setN] = useState(0);
  const bad = () => { setN(n + 1); setN(n + 1); setN(n + 1); };        // ends at 1 (all use same snapshot n=0)
  const good = () => { setN(p => p + 1); setN(p => p + 1); setN(p => p + 1); }; // ends at 3
  return <button onClick={good}>{n}</button>;
}
```

Use the updater form `setX(prev => ...)` whenever the new value **depends on the previous one**.

### Immutability: objects and arrays

State must be treated as **read-only**. Create a **new** object/array so React can detect the change (React compares with `Object.is`).

```tsx
type Todo = { id: string; text: string; done: boolean };

const [todos, setTodos] = useState<Todo[]>([]);
const [form, setForm] = useState({ name: '', address: { city: '' } });

// add
setTodos(prev => [...prev, { id: crypto.randomUUID(), text: 'new', done: false }]);
// remove
setTodos(prev => prev.filter(t => t.id !== id));
// update one
setTodos(prev => prev.map(t => (t.id === id ? { ...t, done: !t.done } : t)));
// nested object update — copy every level you change
setForm(prev => ({ ...prev, address: { ...prev.address, city: 'Paris' } }));
// Wrong: todos.push(x); setTodos(todos);   // same reference → React may skip the re-render
```

For deep nesting use **Immer** (`use-immer`, or Redux Toolkit/Zustand middleware) or flatten your state.

**How it works.** State is not stored in your function; React stores it in the component's fiber in a **hook slot** (linked list ordered by call order — see notes 03 and [§2.14](#214-the-rules-of-hooks)). `setX` enqueues an update and schedules a re-render. During that render, `useState` returns the **new value**. Each render's `count` is a constant *snapshot*:

```tsx
function Snapshot() {
  const [n, setN] = useState(0);
  const handle = () => {
    setN(n + 1);
    console.log(n);     // still the OLD value (0) — this render's snapshot
  };
  return <button onClick={handle}>{n}</button>;
}
```

Updates in the same event are **batched** (React batches *everywhere* — [§3.6](#36-rendering-behaviour-and-batching)). If you set state to the same value (`Object.is`), React bails out.

**Pitfalls.**
- Mutating state (`push`, `obj.x = 1`).
- Reading state right after `setState` and expecting the new value.
- Storing **derived data** in state (e.g. `fullName` computed from `first` and `last`) → compute during render instead ([§5](#5-tier-4--know-they-exist--legacy--gotchas)).
- Passing a function as a value: `setFn(() => myFn)` — React would call the function as an updater.
- `useState(expensive())` runs `expensive()` every render (result ignored). Use `useState(() => expensive())`.

**Mentor tip.** Keep state **minimal**; group related fields; store IDs rather than duplicated objects; model mutually exclusive states with a union (`'idle' | 'loading' | 'error' | 'success'`) instead of several booleans.

---

## 2.8 Controlled inputs and forms

**Purpose.** In vanilla JS the DOM *owns* the input's value; you read it on submit. In React you can make state the **single source of truth** ("controlled component"), enabling validation as you type, formatting, disabling the button, etc.

**Example.**

```tsx
import { useState } from 'react';

type FormState = { email: string; password: string; remember: boolean; plan: 'free' | 'pro' };

function SignupForm() {
  const [form, setForm] = useState<FormState>({ email: '', password: '', remember: false, plan: 'free' });
  const [submitted, setSubmitted] = useState(false);

  // one generic handler for many fields
  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, type, value } = e.target;
    const checked = (e.target as HTMLInputElement).checked;
    setForm(prev => ({ ...prev, [name]: type === 'checkbox' ? checked : value }));
  };

  const handleSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    setSubmitted(true);
    console.log(form);
  };

  const emailError = form.email && !form.email.includes('@') ? 'Invalid email' : '';

  return (
    <form onSubmit={handleSubmit} noValidate>
      <label htmlFor="email">Email</label>
      <input id="email" name="email" type="email" value={form.email} onChange={handleChange} aria-invalid={!!emailError} />
      {emailError && <span role="alert">{emailError}</span>}

      <label htmlFor="password">Password</label>
      <input id="password" name="password" type="password" value={form.password} onChange={handleChange} />

      <label>
        <input name="remember" type="checkbox" checked={form.remember} onChange={handleChange} /> Remember me
      </label>

      <select name="plan" value={form.plan} onChange={handleChange}>
        <option value="free">Free</option>
        <option value="pro">Pro</option>
      </select>

      <button disabled={!form.email || !form.password}>Sign up</button>
      {submitted && <p>Thanks!</p>}
    </form>
  );
}
```

| Controlled | Uncontrolled |
|---|---|
| `value` + `onChange` (state owns it) | DOM owns it; read via `ref` or `FormData` on submit |
| Best for live validation/formatting | Best for simple forms, file inputs (`<input type="file">` is always uncontrolled), huge forms |

Uncontrolled with `FormData` (very handy, and the basis of React 19 form Actions):

```tsx
function Quick() {
  const onSubmit = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    const data = new FormData(e.currentTarget);
    console.log(Object.fromEntries(data));
  };
  return <form onSubmit={onSubmit}><input name="q" defaultValue="" /><button>Search</button></form>;
}
```

**How it works.** Every keystroke → `onChange` → `setState` → re-render → the `value` prop is written back to the DOM input. If you supply `value` without `onChange`, the input is read-only (React warns).

**Pitfalls.** `value={undefined}` → `value="x"` flips from uncontrolled to controlled (warning) — initialise with `''`. Checkbox uses `checked`, not `value`. For *very* large forms controlled-everything may re-render too much → use React Hook Form ([§3.14](#314-forms-with-react-hook-form--zod)).

**Mentor tip.** Always pair inputs with a `<label>` (accessibility — [§3.16](#316-accessibility-a11y)). In React 19 you can also use `<form action={fn}>` ([§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action)).

---

## 2.9 `useEffect`

**Purpose.** Class components had `componentDidMount`, `componentDidUpdate`, `componentWillUnmount` — related logic (subscribe/unsubscribe) was split across methods, unrelated logic was mashed together. `useEffect` lets you **synchronise a component with an external system** and keep setup + cleanup together.

**Example.**

```tsx
import { useEffect, useState } from 'react';

function Clock() {
  const [now, setNow] = useState(() => new Date());

  useEffect(() => {
    const id = setInterval(() => setNow(new Date()), 1000);   // setup
    return () => clearInterval(id);                           // cleanup
  }, []);                                                      // dependency array

  return <time>{now.toLocaleTimeString()}</time>;
}
```

### Dependency array semantics

| Form | Runs |
|---|---|
| `useEffect(fn)` | After **every** render |
| `useEffect(fn, [])` | After first mount only (and cleanup on unmount). In dev under StrictMode: setup → cleanup → setup once. |
| `useEffect(fn, [a, b])` | After mount and whenever `a` or `b` changed (`Object.is`) |

**Rule:** the array must list **every reactive value** (props, state, values derived from them, functions defined in the component) that the effect reads. Don't lie to the linter (`react-hooks/exhaustive-deps`); fix the code instead.

### Cleanup

Cleanup runs **before the next effect run** and **on unmount**. It must undo what setup did.

```tsx
function WindowWidth() {
  const [w, setW] = useState(window.innerWidth);
  useEffect(() => {
    const onResize = () => setW(window.innerWidth);
    window.addEventListener('resize', onResize);
    return () => window.removeEventListener('resize', onResize);
  }, []);
  return <p>{w}px</p>;
}
```

Race condition protection when fetching in an effect:

```tsx
function User({ id }: { id: string }) {
  const [user, setUser] = useState<{ name: string } | null>(null);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const controller = new AbortController();
    setUser(null);
    setError(null);
    fetch(`/api/users/${id}`, { signal: controller.signal })
      .then(r => { if (!r.ok) throw new Error(r.statusText); return r.json(); })
      .then(setUser)
      .catch(err => { if (err.name !== 'AbortError') setError(String(err)); });
    return () => controller.abort();            // ignore stale responses when id changes
  }, [id]);

  if (error) return <p>{error}</p>;
  return <p>{user ? user.name : 'Loading…'}</p>;
}
```

**How it works.** React renders, commits DOM changes and then runs passive effects. If the update was *not* caused by a discrete interaction (a click, a key press), React generally lets the browser **paint first** and runs the effect afterwards, so effects don't block the screen; after an interaction React may flush them before paint so the result is consistent. If dependencies changed between renders, React runs the previous cleanup, then the new setup. The effect closure captures the **props/state of the render it belongs to** (see [stale closures §3.17](#317-stale-closures)). In dev with StrictMode, React mounts → unmounts → remounts once to prove your cleanup is correct ([§3.7](#37-strictmode)).

### You Might Not Need an Effect

Effects are an **escape hatch**. Most beginner effects are mistakes:

| Situation | ❌ Effect approach | ✅ Better |
|---|---|---|
| Value derived from props/state | `useEffect(() => setFull(first+' '+last), [first,last])` | `const full = first + ' ' + last;` in render (`useMemo` only if costly) |
| Reset state when a prop changes | effect that calls `setState` | `<Form key={userId} />` (remount via key) |
| Respond to a user action | effect watching a flag | do it **in the event handler** |
| Send analytics on click / POST on submit | effect | event handler |
| Subscribe to external store | manual effect | `useSyncExternalStore` ([§4.4](#44-useid-usesyncexternalstore-uselayouteffect-useinsertioneffect)) |
| Fetch data | raw effect | TanStack Query / framework loader / `use()` ([§2.12](#212-fetching-data)) |
| Chains of effects setting state to trigger more effects | effect chain | compute in a single event handler / reducer |

**Legit uses:** subscribing to browser/third-party APIs (WebSocket, `IntersectionObserver`, `addEventListener`), controlling non-React widgets (map, video player), timers, syncing `document.title`, fetching when no library is available (with cleanup).

**Pitfalls.**
- Missing/incorrect deps → stale values; infinite loops when an effect sets state that is in its own deps, or when a dep is a fresh object/array/function each render.
- Forgetting cleanup → leaks, duplicate listeners.
- `async` effect callback: `useEffect(async () => ...)` is invalid (effect must return a cleanup function or nothing). Define an inner async function.
- Using effects for things that should be in event handlers.

**Mentor tip.** Ask: "*Why* does this code run? Because the component was *displayed* (effect) or because the user *did something* (event handler)?" Only the first is an effect. For the "non-reactive piece" of an effect, use `useEffectEvent` 🆕 ([§4.11](#411-newest-additions-react-191-192-and-193)).

---

## 2.10 Lifting state up

**Purpose.** Two sibling components need the same data. They can't read each other's state (data flows down only).

**Example.** Move the state to their **closest common parent** and pass the value + setter (or handler) down.

```tsx
function TemperatureApp() {
  const [celsius, setCelsius] = useState(20);   // single source of truth lives here
  return (
    <>
      <Input label="°C" value={celsius} onChange={setCelsius} />
      <Input label="°F" value={celsius * 9 / 5 + 32} onChange={f => setCelsius((f - 32) * 5 / 9)} />
    </>
  );
}

function Input({ label, value, onChange }: { label: string; value: number; onChange: (v: number) => void }) {
  return (
    <label>{label}
      <input type="number" value={value} onChange={e => onChange(Number(e.target.value))} />
    </label>
  );
}
```

**How it works.** "Data down, events up": parent owns state; children get props and call callbacks to request changes. Keep state as **low** as possible (colocation) and lift only when needed.

**Pitfalls.** Lifting too high causes needless re-renders and **prop drilling** → use composition ([§2.11](#211-composition-over-inheritance)) or context ([§3.2](#32-usecontext-and-avoiding-prop-drilling)) when it hurts.

**Mentor tip.** Notice what the example does *not* store: there is no Fahrenheit state. One value is the source of truth and the other is calculated from it during render. Whenever two pieces of state must "stay in sync", ask whether one of them can be derived instead. State that cannot disagree needs no synchronising code.

---

## 2.11 Composition over inheritance

**Purpose.** React components do not extend each other. You build variations by **containment** (`children`/slot props) and **specialisation** (a component renders a more generic one with props).

**Example.**

```tsx
// Generic
function Dialog({ title, children }: { title: string; children: React.ReactNode }) {
  return <div role="dialog" aria-label={title}><h2>{title}</h2>{children}</div>;
}

// Specialised via props, not inheritance
function ConfirmDialog({ onYes, onNo }: { onYes: () => void; onNo: () => void }) {
  return (
    <Dialog title="Are you sure?">
      <button onClick={onYes}>Yes</button>
      <button onClick={onNo}>No</button>
    </Dialog>
  );
}
```

**Solving drilling with composition** — pass the *element*, not the data:

```tsx
// Instead of drilling `user` through Layout → Header → Avatar:
<Layout header={<Header avatar={<Avatar user={user} />} />} />
```

**How it works.** Inheritance couples behaviour to a class hierarchy; composition shares behaviour via functions (hooks) and UI via props. The original React docs put it this way: Facebook used React in thousands of components and found no use case where they would recommend component inheritance hierarchies.

**Pitfalls.** Reaching for a `BaseComponent` class or deep "wrapper of a wrapper" chains; passing ten boolean props to one generic component instead of composing small ones.

**Mentor tip.** When you feel the urge to "extend" a component, ask which part varies: the *content* (use `children`/slots), the *configuration* (use props), or the *behaviour* (extract a custom hook).

---

## 2.12 Fetching data

**Purpose.** Almost every app shows remote data. **What you'll write first (raw effect):** see the `User` example in [§2.9](#29-useeffect). It works, but you must hand-roll: loading/error states, race conditions, caching, deduplication, retries, refetch on focus, pagination, optimistic updates, SSR. That's why the community (and the React docs) recommend **not** doing it by hand in production.

| Option | What it gives you | When |
|---|---|---|
| **TanStack Query** (`@tanstack/react-query`) | Cache, dedupe, background refetch, retries, mutations, pagination, devtools | SPAs, any client-side server state |
| **SWR** | Similar, lighter | Simpler needs |
| **Framework loaders** (React Router loaders, Next.js Server Components / `fetch` in RSC) | Fetch before/while rendering on the server, no waterfalls | Meta-framework apps |
| **`use()` + Suspense** (React 19) | Read a promise in render ([§4.6](#46-use)) — promise must be **stable/cached** (from a framework/library), not created during render | Advanced / framework authors |
| Raw `fetch` in `useEffect` | Total control, lots of code | Learning, tiny apps |

**Example** — TanStack Query (v5 API; note `isPending` replaced v4's `isLoading` for "no data yet"):

```tsx
import { QueryClient, QueryClientProvider, useQuery, useMutation, useQueryClient } from '@tanstack/react-query';

type Todo = { id: number; title: string; completed: boolean };

const queryClient = new QueryClient();

function TodosPage() {
  const qc = useQueryClient();

  const { data, isPending, isError, error } = useQuery({
    queryKey: ['todos'],                       // cache key
    queryFn: async (): Promise<Todo[]> => {
      const r = await fetch('/api/todos');
      if (!r.ok) throw new Error('Failed');
      return r.json();
    },
    staleTime: 30_000,
  });

  const add = useMutation({
    mutationFn: (title: string) =>
      fetch('/api/todos', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ title }),
      }).then(r => r.json()),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['todos'] }),   // refetch
  });

  if (isPending) return <p>Loading…</p>;
  if (isError) return <p>{error.message}</p>;
  return (
    <>
      <button onClick={() => add.mutate('New')}>Add</button>
      <ul>{data.map(t => <li key={t.id}>{t.title}</li>)}</ul>
    </>
  );
}

export default function App() {
  return <QueryClientProvider client={queryClient}><TodosPage /></QueryClientProvider>;
}
```

**How it works.** Server state is *remote, async, shared, can go stale* — it deserves a cache library keyed by `queryKey`. Client state (open modal, form draft) is local. Don't copy server data into `useState`.

**Pitfalls.** Request waterfalls (parent fetches, then child fetches only after parent renders) — prefetch, hoist queries or use loaders. Forgetting that `fetch` does not reject on HTTP 404/500 — check `r.ok`.

**Mentor tip.** Learn the raw-effect version once so you understand the problems, then use TanStack Query (SPA) or your framework's loaders in real projects.

---

## 2.13 Styling options

**Purpose.** React has no opinion about CSS, so you choose a strategy. The main trade-off is *scoping* (avoiding global collisions) versus *runtime cost*.

| Approach | Example | Pros | Cons |
|---|---|---|---|
| **Plain CSS + `className`** | `import './app.css'` | Simple, standard | Global scope collisions |
| **CSS Modules** | `import s from './Btn.module.css'; <b className={s.btn}>` | Locally scoped, zero runtime, built into Vite/Next | Dynamic styles need classes/CSS vars |
| **Tailwind CSS** | `<b className="px-4 py-2 rounded bg-blue-600">` | Fast, consistent design tokens, no naming | Long class strings; learning the utilities |
| **CSS-in-JS (runtime)** — styled-components, Emotion | `` const B = styled.button`...` `` | Dynamic, co-located | Runtime cost; works only in **Client Components** in RSC frameworks (needs a style registry for SSR) |
| **Zero-runtime CSS-in-JS** — vanilla-extract, Panda, Linaria | Typed, static CSS at build | No runtime cost, RSC-friendly | More tooling |
| **Inline `style`** | `style={{ width: pct + '%' }}` | Truly dynamic values | No pseudo-classes/media queries |
| **Component libraries** — shadcn/ui, MUI, Chakra, Mantine, Radix | Prebuilt accessible parts | Speed | Library lock-in/learning |

**Example** — a helper for conditional classes:

```tsx
import clsx from 'clsx';

function ToolbarButton({ isActive, size }: { isActive: boolean; size: 'md' | 'lg' }) {
  return <button className={clsx('btn', isActive && 'btn-active', size === 'lg' && 'btn-lg')} />;
}
```

**Pitfalls.** Building class strings with template literals full of `undefined`; using runtime CSS-in-JS inside Server Components (it won't run there).

**Mentor tip.** In 2026 a safe default for new apps: **Tailwind or CSS Modules**, plus accessible unstyled primitives (Radix/React Aria) for complex widgets. Use CSS variables for runtime theming.

---

## 2.14 The Rules of Hooks

**Purpose.** Hooks give function components memory. The two rules below are what make that memory reliable.

1. **Only call Hooks at the top level** of a component or custom hook — never inside loops, conditions, nested functions, `try/catch`, or after an early `return`.
2. **Only call Hooks from React functions** — function components or custom hooks (`useSomething`). Not from plain functions or class components.

```tsx
// Wrong: hook inside a condition
function Bad({ show }: { show: boolean }) {
  if (show) {
    const [x, setX] = useState(0);   // conditional hook
  }
  return null;
}

// Wrong: early return before a hook
function Bad2({ id }: { id?: string }) {
  if (!id) return null;
  const [v] = useState(0);           // sometimes skipped
  return <p>{v}</p>;
}

// Right: condition INSIDE the hook (or in a child component)
function Good({ show }: { show: boolean }) {
  const [x, setX] = useState(0);
  useEffect(() => { if (show) { /* ... */ } }, [show]);
  return show ? <p>{x}</p> : null;
}
```

**How it works (internals, see note 03).** React keeps a component's hooks in a **linked list on the fiber, matched by call order**: first `useState` call ↔ slot 0, second ↔ slot 1, ... There are no names. If the order differs between renders, state gets attached to the wrong hook. Hence "same hooks, same order, every render".

**Pitfalls.** The one exception: the React 19 `use()` API 🆕 *can* be called conditionally and in loops ([§4.6](#46-use)) — but not inside `try/catch`, and you must always pass it the promise itself. React 19.3 adds a dev warning when a component looks like it was "unblocked" by a conditional `use()` call.

**Mentor tip — tooling.** Install `eslint-plugin-react-hooks` (current major: 7.x) and treat its warnings as errors. Its flat-config `recommended` preset (`reactHooks.configs.flat.recommended`) now includes, besides `rules-of-hooks` and `exhaustive-deps`, the **React Compiler–powered rules** (`purity`, `refs`, `immutability`, `set-state-in-render`, `set-state-in-effect`, `static-components`, …). They work even if you don't run the compiler, and they replace the old `eslint-plugin-react-compiler`.

```js
// eslint.config.js
import reactHooks from 'eslint-plugin-react-hooks';
import { defineConfig } from 'eslint/config';

export default defineConfig([reactHooks.configs.flat.recommended]);
```

---

## 2.15 Thinking in React (mockup → components)

The official 5-step method, with a concrete example: a **filterable product table** (search box, "in stock only" checkbox, table grouped by category).

**Step 1 — Break the UI into a component hierarchy.** Draw boxes around each piece; each component should do one thing (single-responsibility, like a function or a DB table).

```text
FilterableProductTable
├─ SearchBar
└─ ProductTable
   ├─ ProductCategoryRow
   └─ ProductRow
```

**Step 2 — Build a static version** (props only, no state). Data flows down; write lots of typing, little thinking.

```tsx
type Product = { category: string; price: string; stocked: boolean; name: string };

function ProductRow({ product }: { product: Product }) {
  return (
    <tr>
      <td style={{ color: product.stocked ? undefined : 'red' }}>{product.name}</td>
      <td>{product.price}</td>
    </tr>
  );
}
```

**Step 3 — Find the minimal but complete representation of UI state.** Ask for each piece of data: Does it change over time? Is it passed from a parent? Can it be computed from other state/props? Only if "changes", "not from parent", "not computable" is it state. Here: `filterText` and `inStockOnly` are state; the product list is props; the *filtered list* is derived.

**Step 4 — Identify where state should live.** Find all components that render using that state; the closest common parent owns it → `FilterableProductTable`.

**Step 5 — Add inverse data flow.** Pass `onFilterTextChange` / `onInStockOnlyChange` down so children can request updates.

```tsx
function FilterableProductTable({ products }: { products: Product[] }) {
  const [filterText, setFilterText] = useState('');
  const [inStockOnly, setInStockOnly] = useState(false);

  // derived, not state:
  const visible = products.filter(p =>
    p.name.toLowerCase().includes(filterText.toLowerCase()) && (!inStockOnly || p.stocked));

  return (
    <>
      <SearchBar filterText={filterText} inStockOnly={inStockOnly}
                 onFilterTextChange={setFilterText} onInStockOnlyChange={setInStockOnly} />
      <ProductTable products={visible} />
    </>
  );
}
```

**Mentor tip.** When you're stuck on "where does this state go", go back to step 3 and ask whether it's even state.

---

# 3. Tier 2 — Important

## 3.1 `useRef`

**Purpose.** Two jobs: (1) get a **handle to a DOM node** (focus an input, measure size, scroll, play a video) — previously `this.refs`/`createRef` in classes (string refs are legacy); (2) hold a **mutable value that persists across renders without causing a re-render** (timer IDs, previous value, "is mounted" flags) — the function-component equivalent of an instance field.

```tsx
import { useRef, useEffect, useState } from 'react';

function AutoFocusInput() {
  const inputRef = useRef<HTMLInputElement>(null);       // DOM ref: starts null
  useEffect(() => { inputRef.current?.focus(); }, []);   // available after mount
  return <input ref={inputRef} />;
}

function Stopwatch() {
  const [elapsed, setElapsed] = useState(0);
  const timerId = useRef<number | null>(null);           // mutable box, not for rendering

  const start = () => {
    if (timerId.current !== null) return;
    timerId.current = window.setInterval(() => setElapsed(e => e + 1), 1000);
  };
  const stop = () => {
    if (timerId.current !== null) { clearInterval(timerId.current); timerId.current = null; }
  };
  useEffect(() => stop, []);                              // cleanup on unmount
  return <><p>{elapsed}s</p><button onClick={start}>Start</button><button onClick={stop}>Stop</button></>;
}

// "Previous value" pattern
function usePrevious<T>(value: T): T | undefined {
  const ref = useRef<T | undefined>(undefined);
  useEffect(() => { ref.current = value; });             // runs after render
  return ref.current;
}
```

**How it works.** `useRef(init)` returns the **same object** `{ current: init }` on every render. React sets `.current` to the DOM node on commit (and back to `null` on unmount). Writing `.current` does not schedule a render.

**TypeScript notes.** With **React 19 types** 🆕 `useRef` always requires an argument (`useRef()` is a type error), and it always returns a single `RefObject` type: `useRef<HTMLInputElement>(null)` gives `RefObject<HTMLInputElement | null>`, whose `current` is mutable and nullable. For a mutable value ref use `useRef<number>(0)` or `useRef<number | null>(null)`. `MutableRefObject` is deprecated.

**Pitfalls.**
- Don't read/write `ref.current` **during render** (except lazy init) — it makes render impure. Do it in handlers/effects.
- Don't use a ref for something that should update the UI — that's state.
- Refs to *components* need forwarding ([§3.11](#311-forwarding-refs--ref-as-a-prop)).
- **Ref callbacks:** `ref={node => {...}}` is allowed; in React 19 🆕 it may return a cleanup function ([§4.7](#47-react-19-dom-features)).

**Mentor tip.** Prefer declarative solutions: `autoFocus`, `<dialog>`, CSS. Reach for refs for imperative APIs only.

---

## 3.2 `useContext` and avoiding prop drilling

**Purpose.** **Prop drilling**: passing a prop through many intermediate components that don't use it (theme, current user, locale). `createContext` + `useContext` lets any descendant read a value without it being passed through every layer.

```tsx
import { createContext, useContext, useState, useMemo, type ReactNode } from 'react';

type Theme = 'light' | 'dark';
type ThemeContextValue = { theme: Theme; toggle: () => void };

// 1. Create (null default forces consumers to be inside a provider)
const ThemeContext = createContext<ThemeContextValue | null>(null);

// 2. Provider component
export function ThemeProvider({ children }: { children: ReactNode }) {
  const [theme, setTheme] = useState<Theme>('light');
  const value = useMemo<ThemeContextValue>(
    () => ({ theme, toggle: () => setTheme(t => (t === 'light' ? 'dark' : 'light')) }),
    [theme],                                   // stable identity unless theme changes
  );
  return <ThemeContext value={value}>{children}</ThemeContext>;
  // React 19 🆕: render the context itself as the provider.
  // Older code writes <ThemeContext.Provider value={value}> — still works (see §4.7).
}

// 3. A safe custom hook to consume
export function useTheme() {
  const ctx = useContext(ThemeContext);
  if (!ctx) throw new Error('useTheme must be used within <ThemeProvider>');
  return ctx;
}

// 4. Anywhere below the provider
function ThemeButton() {
  const { theme, toggle } = useTheme();
  return <button onClick={toggle}>Theme: {theme}</button>;
}
```

**How it works.** `useContext(Ctx)` reads the value from the **nearest** matching Provider above. Every component that calls `useContext(Ctx)` **re-renders whenever the Provider's `value` changes** (by `Object.is`) — even if it only uses part of it, and even through a `React.memo` boundary.

**Pitfalls.**
- `value={{ a, b }}` creates a new object each render → all consumers re-render every time the provider re-renders. Memoise the value (or let the React Compiler do it).
- Context is **not a general state manager**: no selectors, no fine-grained subscriptions. Split into several contexts (state vs dispatch, or by domain) or use Zustand/Jotai for frequently changing data.
- Overusing context for everything couples components and hurts reuse. Try composition first ([§2.11](#211-composition-over-inheritance)).

**Mentor tip.** Context is great for low-frequency, app-wide values: theme, locale, auth user, feature flags, a router, a query client. Always wrap `useContext` in a custom hook that checks for the provider.

---

## 3.3 `useReducer`

**Purpose.** When state has many fields or many transitions, scattered `setX` calls become hard to reason about. A **reducer** centralises "how state changes in response to an action" into one pure function — the Redux idea built in.

```tsx
import { useReducer } from 'react';

type Todo = { id: string; text: string; done: boolean };
type State = { todos: Todo[]; filter: 'all' | 'active' | 'done' };

type Action =
  | { type: 'add'; id: string; text: string }   // id created by the caller: reducers stay pure
  | { type: 'toggle'; id: string }
  | { type: 'remove'; id: string }
  | { type: 'setFilter'; filter: State['filter'] }
  | { type: 'clearDone' };

function reducer(state: State, action: Action): State {
  switch (action.type) {
    case 'add':
      return { ...state, todos: [...state.todos, { id: action.id, text: action.text, done: false }] };
    case 'toggle':
      return { ...state, todos: state.todos.map(t => (t.id === action.id ? { ...t, done: !t.done } : t)) };
    case 'remove':
      return { ...state, todos: state.todos.filter(t => t.id !== action.id) };
    case 'setFilter':
      return { ...state, filter: action.filter };
    case 'clearDone':
      return { ...state, todos: state.todos.filter(t => !t.done) };
    default: {
      const _exhaustive: never = action;      // compile error if you forget a case
      return state;
    }
  }
}

function TodoApp() {
  const [state, dispatch] = useReducer(reducer, { todos: [], filter: 'all' });
  return (
    <button onClick={() => dispatch({ type: 'add', id: crypto.randomUUID(), text: 'Learn reducers' })}>
      Add ({state.todos.length})
    </button>
  );
}
```

**How it works.** `dispatch(action)` enqueues the action; on re-render React calls `reducer(currentState, action)` and stores the result. `dispatch` has a **stable identity** across renders (great to pass down or put in context without memo).

| `useState` | `useReducer` |
|---|---|
| Independent simple values | Related fields, many transitions |
| Less code up front | Logic testable in isolation (pure function) |
| Update logic in handlers | Update logic in one place; handlers just describe *what happened* |

**Pitfalls.** Reducers must be **pure** (no fetch, no `Date.now()`, no `crypto.randomUUID()`, no mutation) — that's why the example creates the `id` in the event handler and puts it in the action. In StrictMode reducers run twice to catch impurity. Don't put derived data into reducer state. TypeScript: with React 19 types, don't pass type arguments to `useReducer` — let it infer from the typed reducer.

**Mentor tip.** Pair `useReducer` + `Context` (split state context and dispatch context) for a small-scale Redux with zero libraries — we do exactly that in the mini project ([§7](#7-complete-mini-project-walkthrough)).

---

## 3.4 Custom hooks

**Purpose.** Before Hooks, sharing stateful logic required **HOCs** or **render props** (wrapper hell, indirection). A **custom hook** is just a function whose name starts with `use` that calls other hooks — each caller gets its **own independent state**.

**Example.**

```tsx
import { useState, useEffect, useCallback } from 'react';

// 1. useLocalStorage<T>
export function useLocalStorage<T>(key: string, initial: T) {
  const [value, setValue] = useState<T>(() => {
    try {
      const raw = localStorage.getItem(key);
      return raw !== null ? (JSON.parse(raw) as T) : initial;
    } catch { return initial; }
  });
  useEffect(() => { localStorage.setItem(key, JSON.stringify(value)); }, [key, value]);
  return [value, setValue] as const;       // `as const` → tuple type, not (T | Dispatch)[]
}

// 2. useDebounce
export function useDebounce<T>(value: T, delayMs = 300): T {
  const [debounced, setDebounced] = useState(value);
  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delayMs);
    return () => clearTimeout(id);
  }, [value, delayMs]);
  return debounced;
}

// 3. useToggle
export function useToggle(initial = false) {
  const [on, setOn] = useState(initial);
  const toggle = useCallback(() => setOn(o => !o), []);
  return [on, toggle, setOn] as const;
}

// 4. useFetch<T> (educational; prefer TanStack Query in real apps)
type FetchState<T> = { data: T | null; error: Error | null; loading: boolean };
export function useFetch<T>(url: string): FetchState<T> {
  const [state, setState] = useState<FetchState<T>>({ data: null, error: null, loading: true });
  useEffect(() => {
    const ac = new AbortController();
    setState({ data: null, error: null, loading: true });
    fetch(url, { signal: ac.signal })
      .then(r => (r.ok ? (r.json() as Promise<T>) : Promise.reject(new Error(r.statusText))))
      .then(data => setState({ data, error: null, loading: false }))
      .catch(error => { if (error.name !== 'AbortError') setState({ data: null, error, loading: false }); });
    return () => ac.abort();
  }, [url]);
  return state;
}

// Usage
function Search() {
  const [q, setQ] = useState('');
  const dq = useDebounce(q, 400);
  const { data, loading } = useFetch<string[]>(`/api/search?q=${encodeURIComponent(dq)}`);
  return (<><input value={q} onChange={e => setQ(e.target.value)} />{loading ? '…' : data?.length}</>);
}
```

**How it works.** A custom hook adds nothing to React; it's **code reuse via function calls**. Calling `useToggle()` twice creates two separate state slots in the *calling* component's fiber. Sharing *state* between components still requires lifting it or context.

**Pitfalls.** The name must start with `use` so the linter enforces the Rules of Hooks. Don't make "hooks" that don't use hooks. Returning unstable new objects/functions each render can break consumers' deps — memoise when it matters.

**Mentor tip.** Extract a hook when a component mixes *what it shows* with *how it gets/synchronises data*. Name by purpose (`useOnlineStatus`), not by mechanism (`useEffectAndState`). Keep them small and test them with `renderHook` ([§3.15](#315-testing-vitest--react-testing-library)).

---

## 3.5 `useMemo` / `useCallback` / `React.memo` and the React Compiler

**Purpose.** Skip unnecessary work by remembering results across renders.

| API | Remembers | Signature |
|---|---|---|
| `useMemo(fn, deps)` | a **computed value** | `const v = useMemo(() => expensive(a, b), [a, b])` |
| `useCallback(fn, deps)` | a **function identity** | `const cb = useCallback((x) => ..., [dep])` (≡ `useMemo(() => fn, deps)`) |
| `React.memo(Component)` | a **component's output** if props are shallow-equal | `const Row = memo(function Row(props) {...})` |

**Example.**

```tsx
import { memo, useMemo, useCallback, useState } from 'react';

const Row = memo(function Row({ item, onSelect }: { item: Item; onSelect: (id: string) => void }) {
  console.log('render row', item.id);
  return <li onClick={() => onSelect(item.id)}>{item.name}</li>;
});

function Table({ items }: { items: Item[] }) {
  const [query, setQuery] = useState('');
  const [selected, setSelected] = useState<string | null>(null);

  const visible = useMemo(
    () => items.filter(i => i.name.toLowerCase().includes(query.toLowerCase())),
    [items, query],
  );
  const onSelect = useCallback((id: string) => setSelected(id), []);   // stable → memo Row can skip

  return (
    <>
      <input value={query} onChange={e => setQuery(e.target.value)} />
      <ul>{visible.map(i => <Row key={i.id} item={i} onSelect={onSelect} />)}</ul>
      <p>Selected: {selected}</p>
    </>
  );
}
type Item = { id: string; name: string };
```

**How it works.** Hooks store `[deps, value]` in the hook slot and compare deps with `Object.is`; unchanged deps → return the cached value. `React.memo` shallow-compares props; if all equal, React **bails out** of re-rendering that subtree. Memoisation **is a performance hint, not a semantic guarantee** (React may discard cache).

**When it matters (and when it doesn't).**
- Worth it: A genuinely expensive calculation (measure it: >~1ms in profiler).
- Worth it: A `memo`'d child receives the value/function as a prop.
- Worth it: The value is a dependency of another hook (effect) and you want to avoid re-running it.
- Not worth it: Cheap calculations; primitives; handlers on plain DOM elements (`<button onClick>`). Memoisation has its own cost (comparison + memory) and clutters code.

**The React Compiler changes this 🆕.** The **React Compiler** (a build-time Babel plugin, `babel-plugin-react-compiler`; **v1.0 stable since 7 October 2025**) automatically memoises components and hooks by analysing your code, based on the Rules of React. With it enabled, for *new* code you mostly **stop writing** `useMemo`/`useCallback`/`memo` by hand. Existing ones keep working — the React team recommends leaving them in place (removing them can change the compiled output) and still using `useMemo`/`useCallback` as an escape hatch when you need precise control, e.g. a value used as an effect dependency. See [§4.10](#410-react-compiler).

**Pitfalls.**
- Wrong/missing deps → stale cached values.
- Memoising a child but passing it fresh inline objects/functions → memo never hits.
- Premature memoisation everywhere ("memo-itis").

**Mentor tip.** First fix **structure**: move state down, lift expensive subtree up as `children`, split components. Measure with the Profiler ([§4.12](#412-performance-profiling-and-virtualization)). Then memoise targeted spots — or let the compiler do it.

---

## 3.6 Rendering behaviour and batching

**Purpose.** Knowing *when* and *why* React re-renders is the basis of every performance decision.

**How it works — what triggers a re-render of a component?**

1. Its **own state** changed (`setState` with a different value / `dispatch`).
2. Its **parent re-rendered** (by default *all children re-render* regardless of props — this is normal and cheap, because rendering = calling functions).
3. A **context** it consumes changed value.
4. A subscribed external store changed (`useSyncExternalStore`, Redux, Zustand selector).

Props changing is **not** the trigger; the parent rendering is. `React.memo` is the opt-out for #2.

**Render vs commit.**

```text
Trigger → Render phase (call components, diff; pure, can be paused/restarted in concurrent mode)
        → Commit phase (apply DOM mutations; run layout effects)
        → Browser paint
        → Passive effects (useEffect)
```

Re-rendering ≠ DOM updates: React only touches the DOM for actual differences.

### Batching

Multiple state updates in the same tick are grouped into **one** re-render.

```tsx
function Demo() {
  const [a, setA] = useState(0);
  const [b, setB] = useState(0);
  console.log('render');            // one log per click, not two

  const handle = () => { setA(1); setB(2); };

  const later = async () => {
    await fetch('/x');
    setA(2); setB(3);                // also batched — one render
  };
  return <button onClick={handle}>{a},{b}</button>;
}
```

- Updates are batched **automatically everywhere** — event handlers, `setTimeout`, promises, native handlers (with `createRoot`, the only supported root API).
- Opt out with `flushSync` from `react-dom` (rare, e.g. to read DOM immediately after an update).

**Pitfalls.** `console.log(state)` right after `setState` shows the old snapshot. Expecting render count to equal `setState` count.

**Mentor tip.** Count renders with the Profiler instead of `console.log` hunches, and remember: *extra renders are not bugs; extra **work** or wrong output are.*

---

## 3.7 StrictMode

**Purpose.** A **development-only** wrapper that surfaces bugs early by deliberately stressing your components. It has no effect in production builds.

**Example.**

```tsx
<StrictMode><App /></StrictMode>
```

It does this by deliberately:

| Check | Effect |
|---|---|
| Double-invoking component functions, `useState`/`useMemo`/`useReducer` initialisers & updater functions | Finds impure render code |
| **Double-running effects on mount** (mount → unmount → mount) | Finds missing cleanup |
| Double-invoking ref callbacks on initial mount 🆕 | Finds ref cleanup bugs |
| Warns about deprecated APIs | Smooth migrations |

**How it works.** Features like `<Activity>` ([§4.11](#411-newest-additions-react-191-192-and-193)), concurrent rendering and Fast Refresh mean React may **mount, unmount and re-mount components** while preserving state. Effects must therefore be *resilient* — setup and cleanup symmetrical. StrictMode rehearses that in development. Since React 19.3 🆕 it also double-invokes effects for roots created with `hydrateRoot`, matching client-rendered roots.

```tsx
useEffect(() => {
  const conn = createConnection(roomId);
  conn.connect();
  return () => conn.disconnect();     // fine under StrictMode: connect, disconnect, connect
}, [roomId]);

useEffect(() => { analytics.track('page-view'); }, []);   // fires twice in dev only; not a bug in prod,
                                                           // but ask if it belongs in an effect at all
```

**Pitfalls.** "My effect runs twice! React is broken" — no; this is intentional and dev-only. Don't "fix" it with a ref guard; fix the cleanup. Since React 19, during the double render `useMemo` and `useCallback` reuse the memoised result from the first pass (so a memoised value is computed once, not twice).

**Mentor tip.** Keep StrictMode on. It's a free bug-finder.

---

## 3.8 Error boundaries

**Purpose.** Without one, a render error in any component unmounts the whole app (blank screen). An **error boundary** catches errors thrown while **rendering, in lifecycle methods, and in constructors of its descendants** and shows a fallback instead of unmounting the whole tree.

**There is still no hook for this** — boundaries must be **class components** (using `static getDerivedStateFromError` and `componentDidCatch`). In practice use the `react-error-boundary` package.

**Example.**

```tsx
import { Component, type ErrorInfo, type ReactNode } from 'react';

type Props = { fallback: ReactNode; children: ReactNode };
type State = { hasError: boolean };

class ErrorBoundary extends Component<Props, State> {
  state: State = { hasError: false };

  static getDerivedStateFromError(): State {       // render fallback on next render
    return { hasError: true };
  }
  componentDidCatch(error: Error, info: ErrorInfo) { // side effect: log
    console.error(error, info.componentStack);
  }
  render() {
    return this.state.hasError ? this.props.fallback : this.props.children;
  }
}

<ErrorBoundary fallback={<p>Something went wrong.</p>}><Widget /></ErrorBoundary>
```

With `react-error-boundary` (v6; note that `error` is typed `unknown`, because anything can be thrown):

```tsx
import { ErrorBoundary } from 'react-error-boundary';

<ErrorBoundary
  fallbackRender={({ error, resetErrorBoundary }) => (
    <div role="alert">
      <p>{error instanceof Error ? error.message : 'Something went wrong'}</p>
      <button onClick={resetErrorBoundary}>Retry</button>
    </div>
  )}
  onReset={() => queryClient.clear()}
>
  <Dashboard />
</ErrorBoundary>
```

**How it works.** When a descendant throws during render, React calls `getDerivedStateFromError` to switch the boundary into its fallback, then `componentDidCatch` for logging. Errors thrown by Actions and rejected promises read with `use()` also land in the nearest boundary.

**Pitfalls.** Boundaries do **not** catch errors in **event handlers** (use try/catch), **async code** outside React (`setTimeout`, un-awaited promises), or errors thrown by the boundary component itself (only a boundary *above* it can catch those).

**React 19 🆕:** render errors are no longer re-thrown (fewer duplicate logs): uncaught errors go to `window.reportError`, caught ones to `console.error`. For centralised reporting pass `onCaughtError`, `onUncaughtError` (both new) and `onRecoverableError` to `createRoot`/`hydrateRoot`:

```tsx
import { createRoot } from 'react-dom/client';

const root = createRoot(document.getElementById('root')!, {
  onUncaughtError: (error, info) => console.error('uncaught', error, info.componentStack),
  onCaughtError: (error, info) => console.warn('caught by a boundary', error, info.componentStack),
  onRecoverableError: (error) => console.info('React recovered from', error),
});
```

**Mentor tip.** Place boundaries at meaningful granularity: app-level (last resort), route-level, and around risky widgets (charts, third-party embeds). Pair with `Suspense` for loading and a reset key to retry.

---

## 3.9 `Suspense` and `lazy`

**Purpose.** Shipping the whole app as one JS bundle makes first load slow. And showing loading states by hand (`if (loading) ...` in every component) scatters spinner logic. **`lazy`** loads a component's code on demand; **`Suspense`** declares *"while something below me isn't ready, show this fallback"*.

**Example.**

```tsx
import { lazy, Suspense, useState } from 'react';

// dynamic import() → separate chunk, fetched on first render. Must be a default export.
const Chart = lazy(() => import('./Chart'));

export default function Dashboard() {
  const [show, setShow] = useState(false);
  return (
    <>
      <button onClick={() => setShow(true)}>Show chart</button>
      {show && (
        <Suspense fallback={<p>Loading chart…</p>}>
          <Chart />
        </Suspense>
      )}
    </>
  );
}
```

Nested boundaries give **granular loading states**:

```tsx
<Suspense fallback={<PageSkeleton />}>
  <Header />
  <Suspense fallback={<FeedSkeleton />}>
    <Feed />            {/* suspends independently */}
  </Suspense>
</Suspense>
```

**How it works.** A component that isn't ready "suspends" (throws a promise internally); React walks up to the nearest `<Suspense>` and renders its `fallback`, then retries when the promise resolves. Besides `lazy`, Suspense integrates with: `use(promise)` ([§4.6](#46-use)), Suspense-enabled data libraries (TanStack Query `useSuspenseQuery`, Relay), and framework data loading / RSC. Suspense also enables **streaming SSR** and **selective hydration** ([§4.9](#49-streaming-ssr-and-hydration)).

**Pitfalls.**
- **Don't create the promise inside the suspending component on each render** — every render gets a new promise, so React shows the fallback again and again and the content never appears. Promises must come from a cache / framework / library.
- Updating already-visible content inside a boundary would flash the fallback again; wrap the update in `startTransition` / `useTransition` to keep old UI visible ([§4.3](#43-usetransition-and-usedeferredvalue)).
- Suspense doesn't catch errors — pair with an error boundary.
- Lazy-loading everything adds request waterfalls; split by **route** first, then by heavy widgets.

**Mentor tip.** Route-level `lazy` is the 80/20 win. Analyse the bundle (`vite-bundle-visualizer`, `@next/bundle-analyzer`) before splitting blindly. Preload on hover/intent: `onMouseEnter={() => import('./Chart')}`.

---

## 3.10 Portals

**Purpose.** Modals, tooltips, dropdown menus must visually escape parents with `overflow: hidden`, `z-index` stacking contexts or `transform`. You still want them to belong to the React tree (context, events).

**Example.**

```tsx
import { createPortal } from 'react-dom';

function Modal({ open, onClose, children }: { open: boolean; onClose: () => void; children: React.ReactNode }) {
  if (!open) return null;
  return createPortal(
    <div className="backdrop" onClick={onClose}>
      <div role="dialog" aria-modal="true" className="modal" onClick={e => e.stopPropagation()}>
        {children}
        <button onClick={onClose}>Close</button>
      </div>
    </div>,
    document.body,                       // physical DOM location
  );
}
```

**How it works.** `createPortal(children, domNode)` renders children into a different DOM node but they stay **logically** where they are in the React tree: they read the same context, and **events bubble through the React tree** (a click inside the modal reaches React ancestors even though DOM ancestors differ).

**Pitfalls.** A real modal also needs focus trapping, `Escape` to close, `aria-modal`, scroll lock, restoring focus — use the native `<dialog>` element (`showModal()`) or a library (Radix Dialog, React Aria) rather than hand-rolling. SSR: `document` doesn't exist on the server; render portals only after mount, or use a framework-safe helper. Since React 19.3, portal content inside a hidden `<Activity>` is hidden too.

**Mentor tip.** Remember "DOM position ≠ React position": `stopPropagation` in a portal stops React bubbling to React ancestors, while native listeners on DOM ancestors never see the event at all.

---

## 3.11 Forwarding refs / `ref` as a prop

**Purpose.** A ref on `<MyInput ref={r} />` should give the parent the inner `<input>`, but components historically did not receive `ref` as a prop, so wrapping a component in `forwardRef` was required.

**Example — today (React 19 🆕): `ref` is just a prop for function components.**

```tsx
import { useRef } from 'react';

type TextInputProps = React.ComponentPropsWithRef<'input'> & { label: string };

function TextInput({ label, ref, ...rest }: TextInputProps) {
  return (
    <label>
      {label}
      <input ref={ref} {...rest} />
    </label>
  );
}

function Form() {
  const inputRef = useRef<HTMLInputElement>(null);
  return (
    <>
      <TextInput label="Name" ref={inputRef} />
      <button onClick={() => inputRef.current?.focus()}>Focus</button>
    </>
  );
}
```

**How it works.** React 19 passes `ref` through to function components like any other prop, so you can forward it to a DOM element or another component. `forwardRef` still works in 19.3 and is not yet formally deprecated, but the React team has announced it will be deprecated and later removed, and a codemod exists. You will still see it in older code and in libraries — see [§5](#5-tier-4--know-they-exist--legacy--gotchas).

**Exposing a limited API** instead of the raw DOM node — `useImperativeHandle`:

```tsx
import { useImperativeHandle, useRef } from 'react';

type VideoHandle = { play: () => void; pause: () => void };

function Video({ src, ref }: { src: string; ref?: React.Ref<VideoHandle> }) {
  const el = useRef<HTMLVideoElement>(null);
  useImperativeHandle(ref, () => ({
    play: () => el.current?.play(),
    pause: () => el.current?.pause(),
  }), []);
  return <video ref={el} src={src} />;
}
```

**Pitfalls.** Imperative handles should be rare ("props down, events up" first). `ref` is not part of `props` for **class** components. Type the prop as `React.Ref<T>` (or use `ComponentPropsWithRef<'input'>`), never `RefObject<T>`, so callers may pass callback refs too.

**Mentor tip.** In new code never write `forwardRef`; when you touch old components, run the codemod and move `ref` into the props type.

---

## 3.12 Routing (React Router)

**Purpose.** React draws UI but has no notion of URLs. In a SPA you need: URL ↔ screen mapping, params, nested layouts, navigation without full reloads, redirects, 404s. Vanilla JS needs manual `history.pushState` + `popstate` handling.

**React Router v8** (current major, released June 2026; latest 8.5.x) carries on the v7 design that absorbed Remix. It runs in three modes: **declarative** (`<BrowserRouter>` + `<Routes>`, plain client routing), **data** (`createBrowserRouter` with loaders/actions — shown below), and **framework** (a Vite plugin with file/route-config routing, type-safe route modules, SSR/SSG/SPA). v8 needs React ≥ 19.2.7, is ESM-only, and has **removed the `react-router-dom` package**: import from `react-router`, and DOM-specific pieces such as `RouterProvider` from `react-router/dom`.

**Example** — data mode:

```tsx
// src/main.tsx
import { createRoot } from 'react-dom/client';
import {
  createBrowserRouter, Link, NavLink, Outlet, useLoaderData, useNavigate, useRouteError,
  type LoaderFunctionArgs,
} from 'react-router';
import { RouterProvider } from 'react-router/dom';

type Post = { id: string; title: string };

async function postLoader({ params }: LoaderFunctionArgs): Promise<Post> {
  const res = await fetch(`/api/posts/${params.postId}`);
  if (!res.ok) throw new Response('Not found', { status: 404 });
  return res.json();
}

const router = createBrowserRouter([
  {
    path: '/',
    Component: Layout,
    children: [
      { index: true, Component: Home },
      { path: 'posts/:postId', loader: postLoader, Component: PostPage, ErrorBoundary: PostError },
      { path: '*', Component: NotFound },
    ],
  },
]);

createRoot(document.getElementById('root')!).render(<RouterProvider router={router} />);

function Home() { return <h1>Home</h1>; }
function NotFound() { return <h1>404 — not found</h1>; }
function PostError() {
  const error = useRouteError();                 // whatever the loader threw
  return <p role="alert">Could not load post ({error instanceof Response ? error.status : 'error'})</p>;
}

function Layout() {
  return (
    <>
      <nav>
        <NavLink to="/" end>Home</NavLink>
        <Link to="/posts/1">Post 1</Link>
      </nav>
      <Outlet />                           {/* child route renders here */}
    </>
  );
}

function PostPage() {
  const post = useLoaderData<typeof postLoader>();   // typed from the loader's return type
  const navigate = useNavigate();
  return <article><h1>{post.title}</h1><button onClick={() => navigate(-1)}>Back</button></article>;
}
```

| Concept | Meaning |
|---|---|
| `Link` / `NavLink` | Client-side navigation (no reload); `NavLink` knows if it's active |
| Nested routes + `Outlet` | Shared layouts, UI that stays mounted while children change |
| Dynamic params | `/posts/:postId` → `useParams()` |
| Search params | `useSearchParams()` — keep filters in the URL so links are shareable |
| `loader` / `action` | Fetch before render / handle mutations (data & framework modes) |
| Middleware | Runs before loaders/actions (auth, logging); always on in v8 (data & framework modes) |
| Framework mode | Vite plugin, route modules with generated types, SSR/SSG/SPA, deploy adapters — the Remix successor |

**How it works.** The router listens to the History API, matches the URL against the route tree, runs the matched routes' loaders in parallel (data mode), then renders the matched components nested through `<Outlet>`. Navigation via `<Link>` calls `history.pushState` instead of reloading the page. React Server Components support in React Router is still **unstable** as of v8.

**Alternatives.** Next.js App Router (file-system routing, RSC), TanStack Router (fully type-safe routes).

**Pitfalls.** Importing from `react-router-dom` — that package was removed in v8; use `react-router` (and `react-router/dom` for `RouterProvider`). Creating the router inside a component or React state (create it once, outside the tree). Using `<a href>` instead of `<Link>` → full page reload. Putting URL-worthy state (tab, filter, page) in `useState`.

**Mentor tip.** Start with data mode in a Vite SPA; move to framework mode when you want SSR, code-splitting per route and typed route modules for free.

---

## 3.13 State management landscape

**Purpose.** Pick the right home for each piece of state. First **classify** it — most "state management problems" are misclassification:

| Kind | Examples | Tool |
|---|---|---|
| **Local UI state** | open/closed, hover, input draft | `useState` / `useReducer` |
| **Shared client state** | cart, theme, sidebar, wizard step | Context, Zustand, Jotai, Redux Toolkit |
| **Server state** (remote, async, cacheable) | users, products, posts | **TanStack Query / SWR / loaders** — *not* Redux |
| **URL state** | filters, page, selected tab | Router search params |
| **Form state** | values, errors, touched | React Hook Form / Actions |

| Library | Style | Notes |
|---|---|---|
| **Context + `useReducer`** | built-in | Fine for low-frequency data; all consumers re-render on change |
| **Zustand** | tiny store, hooks, selectors | Minimal boilerplate; great default for shared client state |
| **Redux Toolkit (RTK)** | single store, slices, Immer, devtools, RTK Query | Large apps/teams wanting strict structure |
| **Jotai** | atoms (bottom-up), fine-grained | Derived/atomic state, avoids unnecessary re-renders |
| **Valtio / MobX** | proxies / observables | Mutable-style API |

```tsx
// Zustand v5
import { create } from 'zustand';

type CartState = {
  items: { id: string; qty: number }[];
  add: (id: string) => void;
  clear: () => void;
};

// Note the extra () — the curried form is what the Zustand docs recommend in TypeScript
export const useCart = create<CartState>()(set => ({
  items: [],
  add: id => set(s => ({ items: [...s.items, { id, qty: 1 }] })),
  clear: () => set({ items: [] }),
}));

function CartBadge() {
  const count = useCart(s => s.items.length);       // selector → re-render only when count changes
  return <span>{count}</span>;
}
// v5 pitfall: a selector that returns a NEW object/array each call (s => ({ a: s.a, b: s.b }))
// causes an infinite loop — select primitives, or wrap it with `useShallow` from 'zustand/shallow'.
```

```tsx
// Redux Toolkit slice
import { createSlice, configureStore, type PayloadAction } from '@reduxjs/toolkit';

const counter = createSlice({
  name: 'counter',
  initialState: { value: 0 },
  reducers: {
    added: (state, a: PayloadAction<number>) => { state.value += a.payload; },   // Immer: "mutation" is safe
  },
});
export const { added } = counter.actions;
export const store = configureStore({ reducer: { counter: counter.reducer } });
export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
```

```tsx
// Jotai
import { atom, useAtom, useAtomValue } from 'jotai';
const countAtom = atom(0);
const doubledAtom = atom(get => get(countAtom) * 2);     // derived atom
function C() { const [c, setC] = useAtom(countAtom); const d = useAtomValue(doubledAtom); return <button onClick={() => setC(c + 1)}>{c} / {d}</button>; }
```

**How it works.** External stores subscribe components via **`useSyncExternalStore`** ([§4.4](#44-useid-usesyncexternalstore-uselayouteffect-useinsertioneffect)) so they stay correct under concurrent rendering.

**Pitfalls.** Copying server data into a global store (it goes stale); one giant context for everything (every consumer re-renders).

**Mentor tip — decision guide.** Start with `useState` + lifting + composition → add Context for app-wide low-churn values → **TanStack Query for all server data** → Zustand/Jotai when shared client state gets busy → Redux Toolkit when you need strict conventions, middleware, time-travel debugging.

---

## 3.14 Forms with React Hook Form + zod

**Purpose.** Hand-written controlled forms re-render on every keystroke and need repetitive code for validation, errors, touched/dirty, async submit. **React Hook Form (RHF)** uses uncontrolled inputs + refs (fast), and **zod** defines one schema that gives both runtime validation *and* the TypeScript type.

**Example** (zod 4, React Hook Form 7, `@hookform/resolvers` 7):

```tsx
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';

const schema = z.object({
  email: z.email('Enter a valid email'),                     // zod 4: top-level z.email() (z.string().email() is deprecated)
  password: z.string().min(8, 'At least 8 characters'),
  age: z.coerce.number().int().min(18, 'Must be 18+'),       // coerce: input values are strings
});
type FormInput = z.input<typeof schema>;    // what the inputs hold (age: unknown before coercion)
type FormValues = z.output<typeof schema>;  // what onSubmit receives (age: number)

export function SignupForm() {
  const { register, handleSubmit, formState: { errors, isSubmitting }, reset } =
    useForm<FormInput, unknown, FormValues>({          // <input, context, output> — needed with coerce/transform
      resolver: zodResolver(schema),
      defaultValues: { email: '', password: '' },
    });

  const onSubmit = async (values: FormValues) => {
    await fetch('/api/signup', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(values),
    });
    reset();
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} noValidate>
      <label htmlFor="email">Email</label>
      <input id="email" type="email" {...register('email')} aria-invalid={!!errors.email} />
      {errors.email && <p role="alert">{errors.email.message}</p>}

      <label htmlFor="password">Password</label>
      <input id="password" type="password" {...register('password')} />
      {errors.password && <p role="alert">{errors.password.message}</p>}

      <label htmlFor="age">Age</label>
      <input id="age" type="number" {...register('age')} />
      {errors.age && <p role="alert">{errors.age.message}</p>}

      <button disabled={isSubmitting}>{isSubmitting ? 'Saving…' : 'Sign up'}</button>
    </form>
  );
}
```

**How it works.** `register('email')` returns `{ name, onChange, onBlur, ref }` — RHF reads values from the DOM through the ref at submit time, so typing does **not** re-render the whole form. For custom/controlled components (e.g. UI-library selects) use `Controller` / `useController`.

**Pitfalls.** With zod 4, a schema that uses `coerce`/`transform` has *different* input and output types; `useForm<z.infer<typeof schema>>` then fails to type-check — pass input and output types as above. Forgetting `noValidate` gives you browser bubbles *and* zod messages. Calling `reset()` without new defaults after an edit form loads data.

**Mentor tip.** Share the **same zod schema between client and server** so you validate once, in both places.

**Versus React 19 Actions** ([§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action)): Actions give you submit/pending/result plumbing with native `<form>`; RHF + zod gives you rich client-side validation UX. They combine well.

---

## 3.15 Testing (Vitest + React Testing Library)

**Purpose.** Test **what the user sees and does**, not implementation details (state variable names, internal functions). RTL queries elements by role/label/text like a user (or a screen reader) would — which also nudges you toward accessible markup.

**Example** — setup (Vite + Vitest):

```bash
npm i -D vitest jsdom @testing-library/react @testing-library/user-event @testing-library/jest-dom
```

```ts
// vite.config.ts
import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';
export default defineConfig({
  plugins: [react()],
  test: { environment: 'jsdom', setupFiles: './src/test/setup.ts', globals: true },
});
```

```ts
// src/test/setup.ts
import '@testing-library/jest-dom/vitest';
```

```tsx
// Counter.test.tsx
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, it, expect, vi } from 'vitest';
import { Counter } from './Counter';

describe('Counter', () => {
  it('increments when clicked and reports the new value', async () => {
    const user = userEvent.setup();
    const onChange = vi.fn();
    render(<Counter step={2} onChange={onChange} />);

    const button = screen.getByRole('button', { name: /count: 0/i });
    await user.click(button);

    expect(screen.getByRole('button', { name: /count: 2/i })).toBeInTheDocument();
    expect(onChange).toHaveBeenCalledWith(2);
  });
});
```

**How it works.** RTL renders into a real (jsdom) DOM and `user-event` dispatches the same sequence of events a browser would (pointer, keyboard, input). Query cheat sheet: `getBy*` (must exist, throws), `queryBy*` (may be absent → `null`), `findBy*` (async, waits). Prefer `getByRole` > `getByLabelText` > `getByText` > `getByTestId` (last resort).

**Testing a custom hook:**

```tsx
import { renderHook, act } from '@testing-library/react';
import { it, expect } from 'vitest';
import { useToggle } from './useToggle';

it('toggles', () => {
  const { result } = renderHook(() => useToggle(false));
  act(() => result.current[1]());
  expect(result.current[0]).toBe(true);
});
```

**Mocking network:** use **MSW** (Mock Service Worker) so components make real `fetch` calls against fake handlers. **E2E:** Playwright (or Cypress) for full flows.

**Pitfalls.** Querying by CSS class; asserting on state internals; forgetting `await` with `user-event`; wrapping in `act()` manually when RTL already does it; not wrapping in `QueryClientProvider`/`Router` when the component needs it (make a `renderWithProviders` helper).

**Mentor tip.** If a test is hard to write with `getByRole`, the UI is probably hard to use with a screen reader too — fix the markup, not the test.

---

## 3.16 Accessibility (a11y)

**Purpose.** Accessibility is **not optional polish**; it's a baseline quality bar (and often a legal one). React renders plain HTML, so the same rules apply — React just makes it easy to forget them.

| Rule | Do |
|---|---|
| **Use semantic HTML first** | `<button>` for actions, `<a>` for navigation, `<nav>`, `<main>`, `<h1..h6>`, `<ul>`; **never** `<div onClick>` |
| **Label every control** | `<label htmlFor>` or `aria-label`; each input has an accessible name |
| **Keyboard** | Everything operable via Tab/Enter/Space/Esc; visible `:focus-visible` styles; logical tab order; don't remove outlines |
| **Images** | `alt` text (empty `alt=""` for decorative) |
| **Dynamic content** | `role="alert"` / `aria-live="polite"` for errors/toasts |
| **Focus management** | After route change/modal open, move focus intentionally; restore on close |
| **ARIA** | Only when HTML can't express it; "no ARIA is better than bad ARIA" |
| **Contrast** | WCAG AA ≥ 4.5:1 text |
| **Unique IDs** | `useId()` for label↔input pairs ([§4.4](#44-useid-usesyncexternalstore-uselayouteffect-useinsertioneffect)) |

**Example.**

```tsx
// Wrong: not keyboard accessible, no role
<div className="btn" onClick={save}>Save</div>;
// Right
<button type="button" onClick={save}>Save</button>;

// Accessible disclosure
function Disclosure({ title, children }: { title: string; children: React.ReactNode }) {
  const [open, setOpen] = useState(false);
  const panelId = useId();
  return (
    <>
      <button aria-expanded={open} aria-controls={panelId} onClick={() => setOpen(o => !o)}>{title}</button>
      <div id={panelId} hidden={!open}>{children}</div>
    </>
  );
}
```

**How it works.** Screen readers read the browser's *accessibility tree*, built from your HTML semantics and ARIA attributes. A `<button>` gets a role, focusability and Enter/Space handling for free; a `<div>` gets none of that.

**Pitfalls.** Clickable `<div>`s, placeholder text used as the only label, `outline: none` without a replacement focus style, icon-only buttons without `aria-label`.

**Mentor tip — tooling.** `eslint-plugin-jsx-a11y` (or Oxlint's jsx-a11y rules), axe DevTools / `vitest-axe`/`jest-axe`, Lighthouse, screen readers (NVDA, VoiceOver), keyboard-only testing. For complex widgets (menus, comboboxes, dialogs) use **Radix UI / React Aria / Headless UI** — they implement the ARIA patterns correctly.

---

## 3.17 Stale closures

**Purpose.** Every render creates new functions that **close over that render's values**. If a long-lived callback (timer, listener, effect) is created in render N but runs later, it still sees render N's values.

**Example.**

```tsx
// Wrong — stale: logs 0 forever
function Bad() {
  const [count, setCount] = useState(0);
  useEffect(() => {
    const id = setInterval(() => console.log(count), 1000);   // `count` captured at mount (0)
    return () => clearInterval(id);
  }, []);                                                       // lie to the linter
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}
```

**How it works — the fixes** (pick the right one; `count`/`setCount` are the state from the example above):

```tsx
// 1. Honest deps (re-subscribe on change)
useEffect(() => { const id = setInterval(() => console.log(count), 1000); return () => clearInterval(id); }, [count]);

// 2. Functional update (when you only need to UPDATE state from previous)
useEffect(() => { const id = setInterval(() => setCount(c => c + 1), 1000); return () => clearInterval(id); }, []);

// 3. Ref holding the latest value (classic "latest ref" pattern)
const countRef = useRef(count);
useEffect(() => { countRef.current = count; });
useEffect(() => { const id = setInterval(() => console.log(countRef.current), 1000); return () => clearInterval(id); }, []);

// 4. 🆕 useEffectEvent for the non-reactive read
const log = useEffectEvent(() => console.log(count));
useEffect(() => { const id = setInterval(() => log(), 1000); return () => clearInterval(id); }, []);
```

**Pitfalls.** After `await`, handlers still see the **old snapshot** of state; use updater functions or refs for the latest. Silencing `exhaustive-deps` with `// eslint-disable-next-line` is the most common way to create a stale closure.

**Mentor tip.** Stale closures are rarely a "React bug" — they're JavaScript closures plus render snapshots. Trust the exhaustive-deps lint rule, and ask: *should this value re-sync the effect (dependency), or be read "just in time" (updater / ref / Effect Event)?*

---

# 4. Tier 3 — Advanced (expert territory)

## 4.1 Reconciliation and keys in depth

**Purpose.** After every render React has two trees of elements: previous and next. It must compute the **minimal DOM changes**. A general tree diff is O(n³); React uses two heuristics to make it O(n):

1. **Elements of different types produce different trees.** `<div>` → `<span>`, or `<A/>` → `<B/>`: destroy the old subtree (unmount, state lost) and build a new one.
2. **Keys hint which children are stable** across renders.

**Example.**

```tsx
// Same type, same position → UPDATE in place, state preserved
{isAdmin ? <Panel color="red" /> : <Panel color="blue" />}

// Different type at same position → REMOUNT, state lost
{isAdmin ? <AdminPanel /> : <UserPanel />}

// Same type but you WANT a fresh instance → change the key
<Chat key={contactId} contactId={contactId} />
```

**How it works.** **Identity = (type, position, key).** State belongs to the fiber at that identity. Consequences:

| Situation | Result |
|---|---|
| Component defined inside another component | New type every render → remount every time (state/focus loss) |
| Conditional wrapper (`cond ? <div><X/></div> : <X/>`) | `X` remounts when the wrapper appears/disappears |
| Index keys + reorder | State sticks to *position*, not item |
| Stable ID keys + reorder | Fiber moves with the item; DOM nodes are moved, not recreated |
| `key={Math.random()}` | Remount on every render |

**Children diffing algorithm (simplified).** For keyed lists React walks the new list, looks up each key in a map of old fibers; reuses matches, tracks "last placed index" to decide which nodes must **move**, creates new ones, deletes the rest. Moving the last item to the front is more costly than moving the first to the end — a known quirk.

**Mentor tip — why it matters in practice.**
- Resetting a form when switching entities → `key={entityId}`.
- Preserving state across tabs by *not* unmounting (hide with CSS or `<Activity>` — [§4.11](#411-newest-additions-react-191-192-and-193)) vs resetting by unmounting.
- Debugging "why did my state vanish?" → "did the type/position/key change?"

**Pitfalls.** Duplicate keys among siblings produce undefined behaviour (React warns).

---

## 4.2 Fiber and concurrent rendering

(See note 03 for the data structures; here is the working model.)

**Purpose.** Rendering used to be a single synchronous recursive pass. A large update (typing in a filter that re-renders 5,000 rows) blocked the main thread: input lag, dropped frames.

**How it works.** **Fiber** turns each component instance into a **unit of work** (a fiber node: type, props, state/hook list, child/sibling/return pointers, lanes). Because work is a linked structure rather than the JS call stack, React can **pause, resume, abort and prioritise** rendering.

**Concurrent rendering** (enabled by `createRoot`, **opt-in per update** via APIs below):

| Idea | Meaning |
|---|---|
| **Lanes / priorities** | Urgent updates (typing, clicks) outrank transitions (results list, route change) |
| **Time slicing** | Non-urgent render work is chunked, yielding to the browser between chunks |
| **Interruptible rendering** | A newer urgent update can throw away an in-progress low-priority render |
| **Render must be pure** | Because renders can be repeated/abandoned, side effects in render are bugs (StrictMode helps catch) |
| **Tearing** | External mutable stores can show inconsistent values across one render → `useSyncExternalStore` solves it |

```text
User types ──► urgent update: input value  ─► render+commit immediately
           └─► transition: filter results  ─► renders in background; interrupted if user types again
```

**Mentor tip.** You don't "turn on" concurrency globally. You **mark updates as non-urgent** (`startTransition`, `useDeferredValue`) and use **Suspense** boundaries. Everything else behaves as before.

**Pitfalls.** Side effects during render (logging, mutations, subscriptions) can run more than once or for renders that never commit.

---

## 4.3 `useTransition` and `useDeferredValue`

> 🆕 **New in React 19:** async Actions in transitions, and the `initialValue` argument of `useDeferredValue`. **New in 19.3:** separate transitions now render independently instead of being batched into one render, so a slow transition no longer holds up an unrelated one.

**Purpose.** Typing into a box that filters a heavy list feels sluggish because the expensive re-render blocks the keystroke. Debouncing hides the issue but adds artificial delay and still blocks when it fires. Transitions let the expensive work be **interruptible**.

### `useTransition`

**Example.**

```tsx
import { useState, useTransition } from 'react';

function Search({ items }: { items: string[] }) {
  const [query, setQuery] = useState('');          // urgent: the input
  const [filter, setFilter] = useState('');        // non-urgent: drives the heavy list
  const [isPending, startTransition] = useTransition();

  const onChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setQuery(e.target.value);                      // updates immediately
    startTransition(() => setFilter(e.target.value)); // can be interrupted
  };

  return (
    <>
      <input value={query} onChange={onChange} />
      {isPending && <span aria-live="polite">Updating…</span>}
      <HeavyList items={items} filter={filter} />
    </>
  );
}
```

🆕 In React 19, functions passed to `startTransition` may be **async** (an "Action"): `startTransition(async () => { await save(); ... })` — `isPending` stays true through the async work. State updates **after an `await`** must be wrapped in another `startTransition` — React loses the async context across `await` (a documented limitation that will go away once JavaScript gets `AsyncContext`):

```tsx
import { useState, useTransition } from 'react';

function SaveButton({ save }: { save: () => Promise<string> }) {
  const [status, setStatus] = useState('idle');
  const [isPending, startTransition] = useTransition();

  const onClick = () => {
    startTransition(async () => {
      const result = await save();                  // isPending stays true while awaiting
      startTransition(() => setStatus(result));     // Right: re-enter the transition after await
    });
  };
  return <button onClick={onClick} disabled={isPending}>{isPending ? 'Saving…' : `Save (${status})`}</button>;
}
```

### `useDeferredValue`

**Example.**

```tsx
import { useDeferredValue, memo } from 'react';

function Results({ query }: { query: string }) {
  const deferred = useDeferredValue(query);        // lags behind `query` during heavy renders
  const stale = deferred !== query;
  return (
    <div style={{ opacity: stale ? 0.6 : 1 }}>
      <SlowList text={deferred} />
    </div>
  );
}
const SlowList = memo(function SlowList({ text }: { text: string }) { /* expensive */ return null; });
```

🆕 React 19 adds an optional **initial value**: `useDeferredValue(value, initialValue)` renders `initialValue` first, then the real value in a background render.

| | `useTransition` | `useDeferredValue` |
|---|---|---|
| You control | The **setter** call | A **value** you receive (e.g. from props) |
| Gives | `isPending`, wrapper | Lagging copy of value |
| Use when | You own the state update | You can't wrap the update (prop from parent/lib) |

**How it works.** Updates inside a transition get a lower-priority lane. If urgent work arrives, React abandons the in-progress transition render, handles the urgent one, then restarts. If a transition suspends, React keeps showing the **previous UI** instead of the fallback.

**Pitfalls.** Transitions don't make slow code fast — they keep the UI responsive. Don't wrap **controlled input values** themselves in a transition (the input must update synchronously). `useDeferredValue` helps only if the child skips work when the value is unchanged (`memo`/compiler). Not for network throttling (debounce/cancel for that). After an `await` inside an Action, wrap further state updates in `startTransition` (see above).

**Mentor tip.** Reach for `useDeferredValue` first when the slow part receives a value as a prop; reach for `useTransition` when you also want an `isPending` flag or you are starting async work.

---

## 4.4 `useId`, `useSyncExternalStore`, `useLayoutEffect`, `useInsertionEffect`

### `useId`

**Purpose.** Linking `<label htmlFor>` ↔ `<input id>` needs unique IDs. Counters/random IDs differ between server and client → **hydration mismatch**.

```tsx
import { useId } from 'react';

function Field({ label }: { label: string }) {
  const id = useId();                       // stable & unique, same on server and client, e.g. "_r_1_"
  return (<><label htmlFor={id}>{label}</label><input id={id} /></>);
}
// Several related ids: `${id}-email`, `${id}-error`
```

**How it works.** The ID is derived from the component's position in the tree, so server and client compute the same value. Since React 19.2 IDs use the `_r_…_` format (earlier `:r…:` and `«r…»`), which is valid in CSS selectors, `view-transition-name` and XML names.

**Pitfalls.** Don't use it for list **keys** (keys come from data), and don't depend on the exact format.

### `useSyncExternalStore`

**Purpose.** Subscribing to a non-React store (Redux, Zustand, `window.matchMedia`, `navigator.onLine`, `localStorage`) with `useEffect` + `useState` can **tear** under concurrent rendering (different components read different values in one render) and breaks SSR.

```tsx
import { useSyncExternalStore } from 'react';

function subscribe(cb: () => void) {
  window.addEventListener('online', cb);
  window.addEventListener('offline', cb);
  return () => { window.removeEventListener('online', cb); window.removeEventListener('offline', cb); };
}

export function useOnlineStatus(): boolean {
  return useSyncExternalStore(
    subscribe,                 // how to subscribe; returns unsubscribe
    () => navigator.onLine,    // getSnapshot (client) — must return a cached/immutable value
    () => true,                // getServerSnapshot (SSR / hydration)
  );
}
```

**How it works.** React calls `getSnapshot` during render and again before commit; if the values differ it re-renders synchronously, so every component sees the same snapshot (no tearing).

**Pitfalls.** `getSnapshot` must return the **same reference** when nothing changed (don't build a fresh object each call) or you get infinite loops. State-library authors use this; app developers mostly consume hooks built on it.

### `useLayoutEffect`

**Purpose.** Runs **synchronously after DOM mutations but before the browser paints**. Use to **measure DOM and re-render before the user sees a frame** (tooltip positioning, avoiding flicker).

```tsx
import { useLayoutEffect, useRef, useState } from 'react';

function Tooltip({ children }: { children: React.ReactNode }) {
  const ref = useRef<HTMLDivElement>(null);
  const [height, setHeight] = useState(0);
  useLayoutEffect(() => { setHeight(ref.current?.getBoundingClientRect().height ?? 0); }, [children]);
  return <div ref={ref} style={{ marginTop: -height }}>{children}</div>;
}
```

**Pitfalls.** Blocks painting → keep it tiny. It doesn't run on the server (React 19 removed the old SSR warning); prefer `useEffect` unless you must measure before paint.

### `useInsertionEffect`

**Purpose.** Fires **before** layout effects, so injected styles exist before anyone measures layout — intended **only for CSS-in-JS library authors** to inject `<style>` rules. App code should never need it. It can't read refs or schedule updates.

| Effect | Timing | Typical use |
|---|---|---|
| `useInsertionEffect` | before layout effects | inject styles (libs) |
| `useLayoutEffect` | after mutations, before paint | measure/position, sync re-render |
| `useEffect` | usually after paint | subscriptions, fetch, logging |

**Mentor tip.** In application code you will call `useId` often, `useLayoutEffect` occasionally, `useSyncExternalStore` rarely and `useInsertionEffect` never. Learn what each one is *for*, so that you recognise the situation, and read the reference page when it arrives. If you reach for `useLayoutEffect` to fix a flicker, first check whether the value could simply be computed during render.

---

## 4.5 React 19 Actions, `useActionState`, `useFormStatus`, `useOptimistic` and form `action`

> 🆕 **New in React 19.**

**Purpose.** Every mutation form needed the same plumbing: `isPending` state, `error` state, `try/catch`, `e.preventDefault()`, reading inputs, resetting the form, optimistic UI, race handling. React 19 standardises it with **Actions**: *async functions used in transitions*; React manages pending state, errors, optimistic updates and form reset for you.

### The `<form action={fn}>` prop 🆕

**Example.**

```tsx
async function createNote(formData: FormData) {          // runs on form submit
  const title = String(formData.get('title') ?? '');
  await fetch('/api/notes', { method: 'POST', body: JSON.stringify({ title }) });
}

function NewNote() {
  return (
    <form action={createNote}>            {/* function, not URL; no preventDefault needed */}
      <input name="title" required />
      <button>Add</button>
    </form>
  );
}
```

**How it works.** React calls the function with a `FormData` inside a **transition**, and when the action finishes without throwing it **automatically resets the form's uncontrolled inputs** (call `requestFormReset(form)` from `react-dom` to reset manually; since 19.3 the form's `onReset` fires too). `formAction` on a `<button>`/`<input type="submit">` overrides the action per button, and since 19.3 the submitting button is included in the `FormData`. With a **Server Function** (see [§4.8](#48-react-server-components-and-server-functions)) the same form works even before JS loads (progressive enhancement, in frameworks that support it).

### `useActionState` 🆕

Returns **state, a wrapped action, and `isPending`**. It replaces `useFormState` (from `react-dom`, now deprecated) — `useActionState` is exported from **`react`**.

**Example.**

```tsx
import { useActionState } from 'react';

type FormState = { error: string | null; saved: string[] };

async function addNoteAction(prev: FormState, formData: FormData): Promise<FormState> {
  const title = String(formData.get('title') ?? '').trim();
  if (!title) return { ...prev, error: 'Title is required' };
  await new Promise(r => setTimeout(r, 500));             // pretend network
  return { error: null, saved: [...prev.saved, title] };
}

export function NoteForm() {
  const [state, formAction, isPending] = useActionState(addNoteAction, { error: null, saved: [] });
  return (
    <form action={formAction}>
      <input name="title" aria-invalid={!!state.error} />
      <button disabled={isPending}>{isPending ? 'Saving…' : 'Add'}</button>
      {state.error && <p role="alert">{state.error}</p>}
      <ul>{state.saved.map((t, i) => <li key={i}>{t}</li>)}</ul>
    </form>
  );
}
```

Signature: `useActionState(action, initialState, permalink?)`. `action(prevState, payload)` receives the previous state first. Multiple dispatches are **queued and run sequentially**, each receiving the previous result, so results can't arrive out of order. The returned action must be called from an Action: pass it to `action`/`formAction`, or wrap a manual call in `startTransition`. If it throws, React cancels the queued calls and shows the nearest error boundary. (`permalink` is for progressive enhancement with Server Functions.)

### `useFormStatus` 🆕 (from `react-dom`)

Lets a **child** of a `<form>` read the parent form's submission status — no prop drilling of `isPending`.

**Example.**

```tsx
import { useFormStatus } from 'react-dom';

function SubmitButton({ children }: { children: React.ReactNode }) {
  const { pending, data, method, action } = useFormStatus();   // must be rendered INSIDE a <form>
  return <button type="submit" disabled={pending}>{pending ? 'Working…' : children}</button>;
}
```

**Pitfalls.** It reads the *parent* form — calling it in the same component that renders `<form>` returns `pending: false`. Extract a child (as above).

### `useOptimistic` 🆕

Show the expected result **immediately**; the optimistic value disappears automatically when the Action finishes.

**Example.**

```tsx
import { useOptimistic } from 'react';

type Msg = { id: string; text: string; sending?: boolean };

function Thread({ messages, send }: { messages: Msg[]; send: (text: string) => Promise<void> }) {
  const [optimistic, addOptimistic] = useOptimistic<Msg[], string>(
    messages,
    (current, text) => [...current, { id: crypto.randomUUID(), text, sending: true }],
  );
  async function action(formData: FormData) {
    const text = String(formData.get('text'));
    addOptimistic(text);                 // instantly visible (only valid inside an Action/transition)
    await send(text);                    // parent updates `messages`; then the optimistic layer is dropped
  }                                      // (the form resets itself after the Action)

  return (
    <>
      <ul>{optimistic.map(m => <li key={m.id} style={{ opacity: m.sending ? 0.5 : 1 }}>{m.text}</li>)}</ul>
      <form action={action}><input name="text" /><button>Send</button></form>
    </>
  );
}
```

**How it works.** Actions run inside transitions, so React tracks "pending" for the whole async duration; `useOptimistic` layers a temporary state over the real state **only while the action is in flight**; when it settles, React re-renders with whatever the real state now is — the new message on success, or the unchanged list if the send failed (an error *thrown* from the Action still goes to the nearest error boundary unless you catch it).

| Hook/API | Lives in | Role |
|---|---|---|
| `<form action={fn}>` | react-dom | Submit with a function; auto reset |
| `useActionState` | `react` | State + action + `isPending` |
| `useFormStatus` | `react-dom` | Child reads form pending/data |
| `useOptimistic` | `react` | Instant UI, auto rollback |
| `startTransition(async …)` | `react` | Build your own Actions without forms |

**Pitfalls.** Actions are not a replacement for client validation UX (use RHF/zod where needed); errors thrown from an action propagate to the nearest error boundary unless you return them as state; `useOptimistic` only shows during the action; keep reducers pure. The form resets after the Action completes **even if you returned an error state** — to keep what the user typed, return it in the state and render it as `defaultValue` (the mini project in [§7](#7-complete-mini-project-walkthrough) does this).

**Mentor tip.** Think of an Action as "an async event handler that React tracks for you". Start with `useActionState` + `<form action>`; add `useFormStatus` for reusable submit buttons and `useOptimistic` only where latency is noticeable.

---

## 4.6 `use()`

> 🆕 **New in React 19.**

**Purpose.** Reading a promise or context previously required `useEffect`+state (promises) or `useContext` (restricted by hook rules). `use` is a **render-time API that reads a resource**:

1. **A Promise** → suspends until resolved (integrates with `<Suspense>`, errors → error boundary).
2. **Context** → like `useContext` but can be called **conditionally** (after early returns, in loops).

**Example.**

```tsx
import { use, Suspense, createContext } from 'react';

type User = { id: string; name: string };

// The promise must be CREATED OUTSIDE the render of the component that reads it
// (e.g. in a parent / loader / Server Component / cache) so its identity is stable.
function Profile({ userPromise }: { userPromise: Promise<User> }) {
  const user = use(userPromise);          // suspends until resolved
  return <h1>{user.name}</h1>;
}

// Module-level cache so the same id always gives the SAME promise object
const userCache = new Map<string, Promise<User>>();
function getUser(id: string): Promise<User> {
  if (!userCache.has(id)) userCache.set(id, fetch(`/api/users/${id}`).then(r => r.json()));
  return userCache.get(id)!;
}

function Page({ id }: { id: string }) {
  const userPromise = getUser(id);        // stable identity per id
  return <Suspense fallback={<p>Loading…</p>}><Profile userPromise={userPromise} /></Suspense>;
}

// Conditional context read
const ThemeContext = createContext<'light' | 'dark'>('light');
function Heading({ show }: { show: boolean }) {
  if (!show) return null;
  const theme = use(ThemeContext);        // Right: allowed after a condition
  return <h2 className={theme}>Title</h2>;
}
```

**How it works.** `use(promise)` checks whether React already knows the promise's result. If it is still pending, the component suspends and the nearest `<Suspense>` shows its fallback; when the promise settles React re-renders and `use` returns the value (or throws the rejection to the nearest error boundary). Because it does not occupy a hook slot, it can sit inside `if`s and loops.

**Server Component pattern (the typical modern use):** create the promise on the server and pass it to a Client Component, which `use()`s it — the data streams in:

```tsx
// Server Component
export default function Page() {
  const commentsPromise = fetchComments();               // not awaited
  return <Suspense fallback="…"><Comments commentsPromise={commentsPromise} /></Suspense>;
}
// 'use client' component
function Comments({ commentsPromise }: { commentsPromise: Promise<string[]> }) {
  return use(commentsPromise).map(c => <p key={c}>{c}</p>);
}
```

**Pitfalls.**
- Wrong: `const data = use(fetch('/api'))` inside a Client Component → new promise each render → the fallback shows on every render and content never appears. Use a cached promise (TanStack Query/framework/`cache`).
- `use` **cannot be called in a `try/catch`** — rely on error boundaries, or `promise.catch(...)` to provide a fallback value.
- Reading context with `use` is not supported in Server Components.
- When the value crosses from a Server Component to a Client Component, the resolved value must be serialisable.
- It's not a replacement for `useEffect` fetching; it's the *read* half of a data layer that must exist elsewhere.

**Mentor tip.** Ideally create promises *before* rendering — in an event handler, a route loader or a Server Component — and pass them down. React 19.3 also adds `use(browser())` 🆕 from `react-dom` to mark a subtree as browser-only (it suspends on the server and renders in the client), see [§4.11](#411-newest-additions-react-191-192-and-193).

---

## 4.7 React 19 DOM features

> 🆕 **New in React 19.** Each feature below is small, so they share one section; the general **Purpose** is to let components declare what they need from the document (`<head>` tags, styles, scripts, early network hints) right where they use it.

### Document metadata

**Purpose.** `<title>`/`<meta>`/`<link>` belonged in `<head>`, so components needed `react-helmet` or manual `document.title = ...` effects.

**Example.**

```tsx
function BlogPost({ post }: { post: { title: string; summary: string; slug: string } }) {
  return (
    <article>
      <title>{post.title}</title>                                 {/* hoisted to <head> */}
      <meta name="description" content={post.summary} />
      <link rel="canonical" href={`https://example.com/blog/${post.slug}`} />
      <h1>{post.title}</h1>
    </article>
  );
}
```

**How it works.** React **hoists** `<title>`, `<meta>`, `<link>` rendered anywhere to the document `<head>` (works in client rendering, SSR and streaming). Since 19.3 metadata inside a hidden `<Activity>` is not hoisted. **Pitfalls.** Frameworks still offer their own metadata APIs (Next.js `metadata`), which are preferable there.

### Stylesheets with precedence

```tsx
<link rel="stylesheet" href="/theme.css" precedence="default" />
```

**How it works.** With `precedence`, React **de-duplicates** the stylesheet, manages its insertion **order** relative to others, and **waits for it to load before revealing** content that depends on it (with Suspense) — avoiding a flash of unstyled content.

### Async scripts

```tsx
<script async src="https://example.com/widget.js" />;   // loaded and executed once, even if many components render it
```

### Resource preloading APIs (`react-dom`)

```tsx
import { prefetchDNS, preconnect, preload, preinit } from 'react-dom';

function App() {
  prefetchDNS('https://api.example.com');
  preconnect('https://fonts.gstatic.com');
  preload('/fonts/Inter.woff2', { as: 'font', type: 'font/woff2', crossOrigin: 'anonymous' });
  preinit('https://example.com/analytics.js', { as: 'script' });   // fetch + execute
  return <main>…</main>;
}
```

**How it works.** Call them during render (or in handlers); React de-duplicates and emits the hints as early as possible (including in SSR HTML). `prefetchDNS` = you may talk to this host; `preconnect` = you will, but don't know what yet; `preload` = fetch this resource now; `preinit` = fetch *and* execute/apply it.

### `ref` callback cleanup

```tsx
<input
  ref={node => {
    if (!node) return;
    const ro = new ResizeObserver(() => console.log(node.offsetWidth));
    ro.observe(node);
    return () => ro.disconnect();        // called when the element is removed / ref changes
  }}
/>
```

**How it works.** Previously ref callbacks were called again with `null` on unmount; now you may return a cleanup function instead, which React calls when the element is removed (this works for DOM refs, class-component refs and `useImperativeHandle`). **Pitfalls.** Because of this, React 19 types reject ref callbacks that return anything else — avoid implicit-return arrow bodies: write `ref={n => { x = n; }}`, not `ref={n => (x = n)}`.

### Context as a provider

```tsx
const ThemeContext = createContext('light');

function Root({ children }: { children: React.ReactNode }) {
  return <ThemeContext value="dark">{children}</ThemeContext>;   // instead of <ThemeContext.Provider value="dark">
}
```

`<Context.Provider>` still works in 19.3; the React team has said it will be deprecated in a future version (a codemod is planned). Since 19.3 a Server Component can also render `<SomeContext value={…}>` directly when the context is created in a `'use client'` module.

### Other React 19 DOM-side improvements (brief)

| Feature | Note |
|---|---|
| Custom Elements support | Passes all Custom Elements Everywhere tests. On the client, props matching an element property are set as properties, others as attributes; in SSR, primitive props become attributes and objects/functions are omitted |
| Better hydration errors | One message with a diff of the mismatch; unexpected tags injected into `<head>`/`<body>` by extensions or third-party scripts are skipped |
| `onCaughtError`/`onUncaughtError`/`onRecoverableError` | Root-level error reporting hooks |
| Trusted Types | Values such as `TrustedHTML` are passed through without string coercion, so Trusted Types policies work |
| Cleaner `ref` as prop, `useDeferredValue` initial value | Covered above |

**Mentor tip.** In a framework, prefer its metadata/asset APIs; in a Vite SPA these built-ins replace `react-helmet` and hand-written `useEffect(() => { document.title = … })`.

---

## 4.8 React Server Components and Server Functions

> 🆕 **New:** Server Components and Server Functions are stable in React 19 (they won't break between 19.x minors) and are used through a framework such as the Next.js App Router. The low-level bundler APIs that frameworks build on do *not* follow semver.

**Purpose.** Classic client-side React ships *all* component code to the browser, then fetches data via **client → API** waterfalls. Classic SSR renders HTML on the server but still ships and re-runs everything (hydration). **Server Components (RSC)** run **only on the server** (at build time or per request): they can read databases/files directly, their code is **never sent to the client**, and they stream a serialised UI description to the browser.

| | Server Component (default in Next App Router) | Client Component (`'use client'`) |
|---|---|---|
| Runs | Server only | Server (SSR pre-render) **and** browser (hydrates) |
| Can | `async`/`await`, access DB, secrets, big libs without bundle cost | `useState`, `useEffect`, event handlers, browser APIs |
| Cannot | State, effects, event handlers, browser APIs, reading context | Import Server Components (can *receive* them as `children`/props) |
| Bundle impact | 0 KB | Included in JS |

**Example** (Next.js App Router; `db` stands for your data layer, e.g. Prisma):

```tsx
// app/notes/page.tsx — Server Component (async allowed)
import { db } from '@/lib/db';
import NoteList from './NoteList';

export default async function NotesPage() {
  const notes = await db.note.findMany();         // runs on the server; never shipped
  return <NoteList initialNotes={notes} />;        // props must be serialisable
}
```

```tsx
// app/notes/NoteList.tsx — Client Component
'use client';                                     // directive at the TOP of the file: this module + its imports are client code
import { useState } from 'react';
import { addNote } from './actions';

export default function NoteList({ initialNotes }: { initialNotes: { id: string; title: string }[] }) {
  const [filter, setFilter] = useState('');
  return (
    <>
      <input value={filter} onChange={e => setFilter(e.target.value)} />
      <ul>{initialNotes.filter(n => n.title.includes(filter)).map(n => <li key={n.id}>{n.title}</li>)}</ul>
      <form action={addNote}><input name="title" /><button>Add</button></form>
    </>
  );
}
```

```tsx
// app/notes/actions.ts — Server Functions
'use server';                                      // every exported async function becomes callable from the client
import { db } from '@/lib/db';
import { revalidatePath } from 'next/cache';       // Next.js-specific

export async function addNote(formData: FormData) {
  const title = String(formData.get('title') ?? '').trim();
  if (!title) return;
  await db.note.create({ data: { title } });
  revalidatePath('/notes');
}
```

**Terminology (be precise).**
- `'use client'` marks the **boundary** where client code starts. It is *not* "this component runs only on the client" (they are also pre-rendered on the server).
- `'use server'` marks **Server Functions**. Until September 2024 the React docs called all of them "Server Actions"; now a Server Function is called a *Server Action* only when it is passed to an `action` prop or called from inside an Action. `'use server'` does **not** mean "Server Component" — a common confusion.
- Server Components are the **default** in RSC frameworks; there's no `'use server'` on them.

**How it works.** The server renders the component tree to the **RSC payload** (a streamed, serialised tree with placeholders for Client Components and their JS chunk references). The browser merges it into the React tree. Client boundaries are hydrated; Server Component output is never re-run on the client. Server Function calls are RPC over HTTP (framework-managed endpoints). Arguments/returns must be serialisable.

**Security (important).** Server Functions are **public HTTP endpoints**: always **authenticate/authorise and validate input** (zod) inside each one; never trust the client. Don't pass secrets as props to Client Components. **Keep React and your framework patched:** in December 2025 a critical remote-code-execution flaw in the RSC packages (CVE-2025-55182, fixed in 19.0.1 / 19.1.2 / 19.2.1) was followed by further denial-of-service fixes; any app that supports RSC was affected, even without Server Functions.

**Pitfalls.** Importing server-only code (DB client) into a client module leaks it/fails the build — use the `server-only` package. Passing functions/class instances as props across the boundary (not serialisable). Putting `'use client'` too high turns the whole tree into client code — push it down to the leaves (small interactive islands).

**Mentor tip.** RSC is a **framework feature** — you use it via the Next.js App Router (most mature) or other RSC-capable setups (Vite's RSC plugin, Parcel; React Router's RSC support is still unstable in v8). You don't need RSC for a Vite SPA, and SPA skills (state, effects, hooks) still apply in Client Components.

---

## 4.9 Streaming SSR and hydration

**Purpose.** The server renders components to **HTML** so users (and crawlers) see content before JS loads. The browser then **hydrates**: React attaches event handlers and state to the existing DOM using `hydrateRoot` (rather than `createRoot`).

**Example.**

```tsx
// client entry for an SSR'd app
import { hydrateRoot } from 'react-dom/client';
hydrateRoot(document.getElementById('root')!, <App />);
```

```tsx
// server.tsx (simplified Node server) — streaming with renderToPipeableStream
import { createServer } from 'node:http';
import { renderToPipeableStream } from 'react-dom/server';
import App from './App';                       // App renders the whole document: <html>…</html>

createServer((req, res) => {
  const { pipe, abort } = renderToPipeableStream(<App />, {
    bootstrapScripts: ['/client.js'],          // the bundle that calls hydrateRoot
    onShellReady() {                           // everything outside <Suspense> boundaries is ready
      res.statusCode = 200;
      res.setHeader('content-type', 'text/html');
      pipe(res);                               // start streaming; Suspense content follows later
    },
    onShellError() { res.statusCode = 500; res.end('<h1>Something went wrong</h1>'); },
    onError(error) { console.error(error); },
  });
  setTimeout(() => abort(), 10_000);           // give up on slow data after 10 s
}).listen(3000);
```

In Node prefer these Node-stream APIs (`renderToPipeableStream`, `prerenderToNodeStream`); the Web-stream versions (`renderToReadableStream`, `prerender`) also run in Node since 19.2, but are slower there and don't compress by default.

**How it works — the old problem was "all or nothing":** the server had to fetch *all* data before sending HTML; the client had to load *all* JS before hydrating *anything*.

**Streaming + Suspense fix:**
- **Streaming HTML:** content outside suspended parts is sent first; each `<Suspense>` boundary's fallback is sent, and when its data is ready the server streams the real HTML which swaps in.
- **Selective hydration:** each Suspense boundary hydrates independently, as soon as its code and HTML are there; if the user clicks a part that isn't hydrated yet, React hydrates that boundary first and replays the event.
- **Batched reveals 🆕:** React briefly groups server-rendered Suspense boundaries that resolve close together so they appear at once (matching client behaviour), and stops batching if the page approaches the 2.5 s LCP threshold.

**Pitfalls — hydration mismatches.** Server HTML must match the client's first render. Causes: `Date.now()`, `Math.random()`, `window` checks (`typeof window`), locale/timezone differences, invalid HTML nesting, browser extensions. Fixes: render differing values after mount (`useEffect` + state), `useId` for IDs, `suppressHydrationWarning` for unavoidable single-text differences.

**Static generation / prerender.** Frameworks can render at **build time** (SSG), per request (SSR), or incrementally revalidate (ISR). React's own building blocks live in `react-dom/static`: `prerender` / `prerenderToNodeStream` wait for all Suspense data and return complete static HTML. Since 19.2 they also support **partial pre-rendering**: pre-render the static shell (e.g. to a CDN), save the returned `postponed` state, then later `resume` (from `react-dom/server`) to stream in the dynamic parts, or `resumeAndPrerender` (from `react-dom/static`) to finish it as static HTML.

**Mentor tip.** You will rarely call these APIs yourself — frameworks do. Understand them so you can reason about *when* HTML is produced (build, request, or both) and why Suspense boundaries are the unit of streaming.

---

## 4.10 React Compiler

> 🆕 **New:** React Compiler 1.0 — the first stable release, 7 October 2025 (works for React and React Native).

**Purpose.** Manually writing `useMemo`/`useCallback`/`memo` is error-prone: forgotten (slow app), over-used (noise), or wrong deps (bugs). The **React Compiler** is a **build-time tool** that analyses your component and hook code and **automatically memoises** values, JSX and callbacks — at a *finer granularity* than manual hooks (it can even memoise after an early return or conditionally).

**Example — setup.** The quickest start is a template: `npm create vite@latest my-app -- --template react-compiler-ts`, or say "yes" to the compiler in `create-next-app` / `create-expo-app` (Expo SDK 54+ enables it by default). For an existing Vite project with `@vitejs/plugin-react` 6 (which dropped the inline `babel` option):

```bash
npm i -D babel-plugin-react-compiler @rolldown/plugin-babel
```

```ts
// vite.config.ts
import { defineConfig } from 'vite';
import react, { reactCompilerPreset } from '@vitejs/plugin-react';
import babel from '@rolldown/plugin-babel';

export default defineConfig({
  plugins: [react(), babel({ presets: [reactCompilerPreset()] })],
});
```

(With `@vitejs/plugin-react` 5 or older you instead write `react({ babel: { plugins: ['babel-plugin-react-compiler'] } })`.)

Next.js 16 made the option stable and top-level (install `babel-plugin-react-compiler` first; Next only runs it on files that need it):

```ts
// next.config.ts
import type { NextConfig } from 'next';

const nextConfig: NextConfig = {
  reactCompiler: true,                          // or { compilationMode: 'annotation' } to opt in per component
};

export default nextConfig;
```

**What it does.** Conceptually, this:

```tsx
type Item = { id: string; price: number };

function Cart({ items, onCheckout }: { items: Item[]; onCheckout: () => void }) {
  const total = items.reduce((s, i) => s + i.price, 0);
  return <button onClick={() => onCheckout()}>Pay {total}</button>;
}
```

is compiled to code that **caches** `total` (keyed on `items`) and the JSX/closure (keyed on `total`, `onCheckout`), skipping recomputation when inputs are unchanged. You write plain code; no manual hooks.

**How it works.** The compiler turns each component/hook into code that keeps a small memo cache (you'll see `import { c as _c } from 'react/compiler-runtime'` and `const $ = _c(n)` in the output) and only recomputes a value when one of its inputs changed. It memoises only components and hooks (not arbitrary functions), and a cache is not shared between components. It relies on the **Rules of React**: components/hooks are **pure**, props and state are **immutable**, hooks follow the Rules of Hooks. When it finds code that might break those rules, it **safely skips optimising it** rather than risk changing behaviour.

| Question | Answer |
|---|---|
| Do I delete my `useMemo`/`useCallback`? | No. For existing code the React team recommends leaving them (removing can change the compiled output) or testing carefully before removing. For *new* code rely on the compiler, and use `useMemo`/`useCallback` only as an escape hatch for precise control, e.g. a value used as an **effect dependency** |
| Does it make renders skip? | Yes, effectively: children whose inputs didn't change get the same JSX object, so React skips them — like automatic `memo`, without a different runtime |
| React version | Compatible with React 17 and up. For 17/18 set the compiler's `target` option and add `react-compiler-runtime`; React 19 needs nothing extra |
| Debugging | Optimised components show a **"Memo ✨"** badge in React DevTools. Put `'use no memo'` as the first statement of a component to opt it out while you fix it (then remove it). The `eslint-plugin-react-hooks` `recommended` rules flag code the compiler can't handle |
| Adoption | Incremental: annotation mode (`compilationMode: 'annotation'` + `'use memo'` in chosen components), or compile selected directories. Pin the exact version (`--save-exact`) if your test coverage is thin |

**Pitfalls.** Mutating props/state or objects created in an earlier render, reading or writing `ref.current` during render, and side effects in render all make the compiler bail out (or expose existing bugs). Changing memoisation can make an effect that depends on a memoised value fire more or less often — run your end-to-end tests after enabling it.

**Mentor tip.** (1) Fix correctness first: strict lint rules + StrictMode. (2) Enable the compiler on a codebase that is already pure, and measure with the Profiler before and after. (3) Look for the ✨ badge on the components you expected to be optimised; a missing badge is your hint that something breaks the rules.

---

## 4.11 Newest additions: React 19.1, 19.2 and 19.3

> 🆕 Everything in this section is new. For orientation only: Owner Stacks arrived in 19.1 (March 2025); `<Activity>`, `useEffectEvent`, `cacheSignal`, Performance Tracks and partial pre-rendering in 19.2 (October 2025); `<ViewTransition>`, Fragment refs and `browser()` in 19.3 (September 2026). All of them are available in the current 19.3.x.

### `<Activity>` 🆕

**Purpose.** To keep a hidden tab/screen's **state** alive you had to keep it mounted and hide it with CSS (it kept running effects and doing work), or unmount it (state lost). `<Activity>` gives you a third option, and lets React **pre-render** screens the user is likely to open next.

**Example.**

```tsx
import { Activity, useState } from 'react';

function Home() { return <p>Home feed</p>; }
function Inbox() { const [draft, setDraft] = useState(''); return <input value={draft} onChange={e => setDraft(e.target.value)} />; }

function Tabs() {
  const [tab, setTab] = useState<'home' | 'inbox'>('home');
  return (
    <>
      <button onClick={() => setTab('home')}>Home</button>
      <button onClick={() => setTab('inbox')}>Inbox</button>

      <Activity mode={tab === 'home' ? 'visible' : 'hidden'}><Home /></Activity>
      <Activity mode={tab === 'inbox' ? 'visible' : 'hidden'}><Inbox /></Activity>
    </>
  );
}
```

**How it works.** There are two modes, `'visible'` (default) and `'hidden'`. When hidden, React hides the children with `display: none`, **destroys their Effects** (runs cleanups), and keeps their **state and DOM**; the children still re-render when props change, but at a lower priority than visible content. When it becomes visible again, effects are re-created and the previous state is restored. A boundary that starts hidden still renders its children in the background (without effects) — that is the pre-rendering.

**Pitfalls.** Effects must have correct cleanup (exactly what StrictMode rehearses). The DOM is not destroyed, so DOM side effects persist: a hidden `<video>`/`<audio>` keeps playing unless you pause it in a `useLayoutEffect` cleanup. A hidden Activity whose child is only text renders nothing (no element to hide).

**Mentor tip.** Conceptually, think of a hidden Activity as *unmounted with its state saved*. Use it for tabs, back-navigation state and pre-rendering the next route.

### `useEffectEvent` 🆕

**Purpose.** An effect needs to read the *latest* value of a prop/state **without re-running when it changes** — e.g. a `theme` used in a notification inside a chat-connection effect. Previously you omitted it from deps (lint violation → stale closure) or used the "latest ref" pattern.

**Example.**

```tsx
import { useEffect, useEffectEvent } from 'react';

declare function showNotification(message: string, theme: 'light' | 'dark'): void;
declare function createConnection(roomId: string): {
  on(event: 'connected', cb: () => void): void; connect(): void; disconnect(): void;
};

function ChatRoom({ roomId, theme }: { roomId: string; theme: 'light' | 'dark' }) {
  const onConnected = useEffectEvent(() => {
    showNotification('Connected!', theme);           // always sees the latest `theme`
  });

  useEffect(() => {
    const conn = createConnection(roomId);
    conn.on('connected', () => onConnected());
    conn.connect();
    return () => conn.disconnect();
  }, [roomId]);                                       // `theme` is NOT a dependency; Effect Events are never listed

  return <h1>Welcome to {roomId}</h1>;
}
```

**How it works.** `useEffectEvent` is a Hook (top level only) that returns a function which, when called, runs your callback with the **latest committed** props and state. Its identity intentionally changes every render, which is why it must never be a dependency.

**Pitfalls.** Call an Effect Event **only from inside Effects** (`useEffect`, `useLayoutEffect`, `useInsertionEffect`) or other Effect Events in the same component — not during render, not from event handlers, and don't pass it to other components or hooks. Don't use it just to silence the dependency lint rule; that hides bugs. Upgrade `eslint-plugin-react-hooks` so the linter knows these rules.

**Mentor tip.** Ask of every value an effect reads: "should a change here *re-synchronise* the effect?" Yes → dependency. No, I just need its current value when something happens → Effect Event.

### `<ViewTransition>` and `addTransitionType` 🆕

**Purpose.** Animating between UI states (a list item expanding into a detail page, slides moving left/right) used to need an animation library and careful DOM juggling. The browser's View Transition API can do it, and `<ViewTransition>` connects it to React's transitions.

**Example.**

```tsx
import { ViewTransition, addTransitionType, startTransition, useState } from 'react';

const slides = ['Intro', 'Details', 'Summary'];

function Slides() {
  const [index, setIndex] = useState(0);
  const go = (dir: 'next' | 'previous') =>
    startTransition(() => {
      addTransitionType(dir);                       // lets the animation depend on *why* it happened
      setIndex(i => (dir === 'next' ? Math.min(i + 1, slides.length - 1) : Math.max(i - 1, 0)));
    });

  return (
    <>
      <ViewTransition
        key={index}                                 // new key → old slide exits, new slide enters
        enter={{ next: 'from-right', previous: 'from-left', default: 'none' }}
        exit={{ next: 'to-left', previous: 'to-right', default: 'none' }}
      >
        <h2>{slides[index]}</h2>
      </ViewTransition>
      <button onClick={() => go('previous')}>Back</button>
      <button onClick={() => go('next')}>Next</button>
    </>
  );
}
```

**How it works.** Only updates marked as **Transitions** animate (`startTransition`, a Suspense reveal, `useDeferredValue`). React classifies each `<ViewTransition>` as **enter**, **exit**, **update** or **share** (a named one removed in one place and added in another) and applies the class you gave for that kind and transition type — default is a cross-fade. You define classes such as `from-right` in CSS with `::view-transition-*` pseudo-elements, or use the `onEnter`/`onExit`/`onUpdate`/`onShare` callbacks for Web Animations.

**Pitfalls.** Plain `setState` outside a transition does not animate. It works only in the DOM. Wrapping a `<Suspense>` boundary in `<ViewTransition update="auto" default="none">` is the recommended way to animate fallback → content without animating everything else.

**Mentor tip.** Start with the default cross-fade and a `key` change; add transition types and custom CSS only when the design calls for direction-aware motion.

### Fragment refs 🆕

**Purpose.** Sometimes you need to observe, focus or measure a *group* of children that has no single wrapper element (and adding a `<div>` would break layout or semantics).

**Example.**

```tsx
import { Fragment, useLayoutEffect, useRef, useState, type ReactNode, type FragmentInstance } from 'react';

function InView({ children, onChange }: { children: ReactNode; onChange: (visible: boolean) => void }) {
  const fragmentRef = useRef<FragmentInstance>(null);
  useLayoutEffect(() => {
    const observer = new IntersectionObserver(entries => onChange(entries.some(e => e.isIntersecting)));
    fragmentRef.current?.observeUsing(observer);    // observes every first-level DOM child
    return () => observer.disconnect();
  }, [onChange]);
  return <Fragment ref={fragmentRef}>{children}</Fragment>;
}

function Feed() {
  const [visible, setVisible] = useState(false);
  return (
    <>
      <p>{visible ? 'Cards on screen' : 'Scroll down'}</p>
      <InView onChange={setVisible}><article>Card 1</article><article>Card 2</article></InView>
    </>
  );
}
```

**How it works.** A ref on `<Fragment>` gives a `FragmentInstance` with methods that act on the fragment's DOM children: events (`addEventListener`, …), focus (`focus`, `focusLast`, `blur`), observers (`observeUsing`, `unobserveUsing`) and measurement (`getClientRects`, `scrollIntoView`, …). It works even when the children are components that don't expose a `ref` prop.

**Pitfalls.** Only the shorthand `<>` can't take a ref — write `<Fragment ref={…}>`. Event listeners attach to first-level children only.

**Mentor tip.** Reach for a Fragment ref before adding a wrapper `<div>` just to get a DOM handle.

### `browser()` 🆕 (`react-dom`)

**Purpose.** Some UI can only render in the browser (it reads `window`, `localStorage`, a canvas). Before, you rendered a placeholder and swapped in the real thing in an effect, often with a hydration warning.

**Example.**

```tsx
import { use, Suspense } from 'react';
import { browser } from 'react-dom';

function LocalClock() {
  use(browser());                                   // suspends on the server, renders in the browser
  return <p>Local time: {new Date().toLocaleTimeString()}</p>;
}

export function Header() {
  return <Suspense fallback={<p>Local time: …</p>}><LocalClock /></Suspense>;
}
```

**How it works.** During server rendering `use(browser())` suspends, so the nearest Suspense fallback goes into the HTML; in the browser it resolves and the real content renders — without reporting a recoverable hydration error. Like any `use`, it may be called conditionally.

**Pitfalls.** It must be inside a `<Suspense>` boundary when server-rendered (otherwise SSR fails), and in an RSC app it must be called from a Client Component.

**Mentor tip.** Use it instead of the old `useEffect(() => setMounted(true), [])` trick.

### Smaller additions (brief)

| Item | What it is |
|---|---|
| **`cacheSignal()`** (Server Components) | Returns an `AbortSignal` tied to the lifetime of RSC `cache()`: it aborts when the render finishes, is aborted or fails, so you can cancel in-flight work: `fetch(url, { signal: cacheSignal() })` |
| **Performance Tracks** | Custom tracks in Chrome DevTools' Performance panel: a *Scheduler* track (work per priority: blocking, transition…) and a *Components* track (which components rendered or ran effects) |
| **Partial pre-rendering** | `prerender` → `postponed` state → `resume` / `resumeAndPrerender` ([§4.9](#49-streaming-ssr-and-hydration)) |
| **Batched Suspense reveals in SSR** | Server-rendered boundaries resolving close together are revealed together ([§4.9](#49-streaming-ssr-and-hydration)) |
| **`useId` format** | IDs now look like `_r_1_` — valid for CSS selectors and `view-transition-name` |
| **Owner Stacks** (`captureOwnerStack()`) | Dev-only: shows which components *rendered* the component with a problem (not just its parents); used by error overlays |
| **Independent transitions** | A slow transition no longer delays unrelated transitions |
| **Trusted Types** | React passes Trusted Types values through without coercing them to strings |
| **`<Context>` in Server Components** | A Server Component can render a client-created context as a provider directly |

---

## 4.12 Performance profiling and virtualization

**Purpose.** Find and fix what actually makes the UI slow. **Order of operations:** *measure → find the bottleneck → fix structure → memoise (or compile) → virtualise → code split.*

**How it works — React DevTools Profiler.** Install the browser extension → *Profiler* tab → record an interaction → read the flamegraph/ranked chart. Look at: **what rendered**, **why it rendered** (enable "Record why each component rendered": props/state/hooks/context/parent), and **render duration**. Profile a **production profiling build** for real numbers (development has extra checks and double renders; plain production builds strip profiling — frameworks and Vite can alias `react-dom/client` to `react-dom/profiling`). The Chrome Performance panel, with React's **Performance Tracks** 🆕 (Scheduler and Components tracks), shows the bigger picture (scripting, layout, paint).

**Example** — the `<Profiler>` programmatic API:

```tsx
import { Profiler, type ProfilerOnRenderCallback } from 'react';
const onRender: ProfilerOnRenderCallback = (id, phase, actualDuration) => {
  console.log(id, phase, actualDuration.toFixed(1) + 'ms');
};
<Profiler id="Feed" onRender={onRender}><Feed /></Profiler>
```

**Common fixes, in order of bang-for-buck:**

| Problem | Fix |
|---|---|
| Whole page re-renders on each keystroke | **Colocate state** (move input state into its own component) |
| Heavy child re-renders with unchanged props | `children` trick / `memo` / compiler |
| Giant context re-rendering consumers | Split contexts; Zustand/Jotai selectors |
| 1000s of DOM nodes | **Virtualise** the list |
| Slow typing with heavy results | `useTransition` / `useDeferredValue` |
| Big bundle | Route-level `lazy`, bundle analyser, tree-shaking, lighter libraries |
| Slow images | width/height, `loading="lazy"`, modern formats |

### Virtualization (windowing)

Render only the rows visible in the viewport (plus overscan). Libraries: **TanStack Virtual**, `react-window`, `react-virtuoso`.

```tsx
import { useVirtualizer } from '@tanstack/react-virtual';
import { useRef } from 'react';

function BigList({ rows }: { rows: string[] }) {
  const parentRef = useRef<HTMLDivElement>(null);
  const virt = useVirtualizer({
    count: rows.length,
    getScrollElement: () => parentRef.current,
    estimateSize: () => 36,
    overscan: 8,
  });

  return (
    <div ref={parentRef} style={{ height: 400, overflow: 'auto' }}>
      <div style={{ height: virt.getTotalSize(), position: 'relative' }}>
        {virt.getVirtualItems().map(v => (
          <div key={v.key} style={{ position: 'absolute', top: 0, left: 0, width: '100%', height: v.size, transform: `translateY(${v.start}px)` }}>
            {rows[v.index]}
          </div>
        ))}
      </div>
    </div>
  );
}
```

**Pitfalls.** Optimising without measuring; profiling dev mode; virtualising a list of 50 items; ignoring network (often the real bottleneck → caching, prefetching, RSC/streaming).

**Mentor tip.** Write down the number before you optimise ("typing a character takes 180 ms") and after. If you can't measure the improvement, revert the change.

---

## 4.13 Patterns: compound components, render props, HOCs

**Purpose.** Reusable components need flexible APIs. These three patterns are how React developers shared UI and logic; today you use compound components and custom hooks most.

### Compound components

Related components share implicit state via context, giving a flexible, declarative API (like `<select><option>`).

**Example.**

```tsx
import { createContext, useContext, useState, type ReactNode } from 'react';

type TabsCtx = { active: string; setActive: (id: string) => void };
const TabsContext = createContext<TabsCtx | null>(null);
const useTabs = () => { const c = useContext(TabsContext); if (!c) throw new Error('Use inside <Tabs>'); return c; };

function Tabs({ defaultId, children }: { defaultId: string; children: ReactNode }) {
  const [active, setActive] = useState(defaultId);
  return <TabsContext value={{ active, setActive }}><div>{children}</div></TabsContext>;
}
function TabList({ children }: { children: ReactNode }) { return <div role="tablist">{children}</div>; }
function Tab({ id, children }: { id: string; children: ReactNode }) {
  const { active, setActive } = useTabs();
  return <button role="tab" aria-selected={active === id} onClick={() => setActive(id)}>{children}</button>;
}
function TabPanel({ id, children }: { id: string; children: ReactNode }) {
  const { active } = useTabs();
  return active === id ? <div role="tabpanel">{children}</div> : null;
}
Tabs.List = TabList; Tabs.Tab = Tab; Tabs.Panel = TabPanel;

// Usage
<Tabs defaultId="a">
  <Tabs.List><Tabs.Tab id="a">A</Tabs.Tab><Tabs.Tab id="b">B</Tabs.Tab></Tabs.List>
  <Tabs.Panel id="a">Panel A</Tabs.Panel><Tabs.Panel id="b">Panel B</Tabs.Panel>
</Tabs>
```

### Render props

A prop that is a **function returning JSX**, letting the component delegate rendering.

```tsx
function MouseTracker({ children }: { children: (pos: { x: number; y: number }) => React.ReactNode }) {
  const [pos, setPos] = useState({ x: 0, y: 0 });
  return <div onMouseMove={e => setPos({ x: e.clientX, y: e.clientY })}>{children(pos)}</div>;
}
<MouseTracker>{({ x, y }) => <p>{x},{y}</p>}</MouseTracker>
```

### Higher-order components (HOCs)

A function that takes a component and returns an enhanced component.

```tsx
function withLoading<P extends object>(Wrapped: React.ComponentType<P>) {
  return function WithLoading({ loading, ...rest }: P & { loading: boolean }) {
    return loading ? <p>Loading…</p> : <Wrapped {...(rest as P)} />;
  };
}
```

**How it works — why hooks replaced most of them.** HOCs and render props reused logic by **wrapping** the tree: nesting ("wrapper hell"), prop-name collisions, hard-to-type, hidden data flow. A **custom hook** shares the same logic by a plain function call, flat and fully typed. Today: logic reuse → **custom hook**; flexible UI API → **composition / compound components**; render props remain handy for *render delegation* (virtualised lists, headless UI libs); HOCs survive in libraries (`connect`, `withRouter`-style) and error-boundary wrappers.

**Pitfalls.** A compound component's context value (`{ active, setActive }` above) is a new object on every render, so all its parts re-render together. That is fine for a tab bar; memoise the value (or rely on the compiler) for large trees. Do not reach for a pattern before you have the problem: a component with two props does not need to be "compound".

**Mentor tip.** Choose the pattern from the caller's point of view. Write the JSX you would *like* to type when using the component, then build the API that makes it work. If callers need to rearrange or omit parts, use compound components. If they only need to change values, plain props are simpler.

---

# 5. Tier 4 — Know they exist / legacy & gotchas

You'll meet these in existing codebases. Don't write them in new code, but be able to read and migrate them.

## 5.1 Class components and lifecycle methods → hooks

```tsx
import { Component } from 'react';

class Timer extends Component<{ start: number }, { n: number }> {
  state = { n: this.props.start };
  private id?: number;

  componentDidMount() { this.id = window.setInterval(() => this.setState(s => ({ n: s.n + 1 })), 1000); }
  componentDidUpdate(prev: { start: number }) { if (prev.start !== this.props.start) this.setState({ n: this.props.start }); }
  componentWillUnmount() { clearInterval(this.id); }
  render() { return <p>{this.state.n}</p>; }
}
```

| Class | Hook equivalent |
|---|---|
| `this.state` / `setState` | `useState` / `useReducer` |
| `componentDidMount` | `useEffect(fn, [])` |
| `componentDidUpdate` | `useEffect(fn, [deps])` |
| `componentWillUnmount` | cleanup function returned from `useEffect` |
| `shouldComponentUpdate` / `PureComponent` | `React.memo` (or the Compiler) |
| `getDerivedStateFromProps` | compute during render / `key` reset |
| `createRef` / `this.refs` | `useRef` |
| `static contextType` / `Consumer` | `useContext` / `use` |
| `getSnapshotBeforeUpdate` | `useLayoutEffect` (approx.) |
| `getDerivedStateFromError` / `componentDidCatch` | **No hook equivalent** — error boundaries remain classes |

Class components are **still supported** in React 19, not deprecated; they just get no new features (hooks, Actions and the compiler target function components).

**Mentor tip.** When you maintain a class component, do not translate lifecycle methods into effects one by one. `componentDidMount` plus `componentDidUpdate` plus `componentWillUnmount` usually describe *one* synchronisation ("stay connected to this room"), which becomes one effect with a cleanup. Migrate a class when you need to change it anyway; a working class component is not a bug.

## 5.2 Removed or deprecated in React 19

These changes arrived with React 19 🆕; if you maintain older code, this is your migration list.

| Legacy API | Status / replacement |
|---|---|
| `propTypes` (runtime checks) | Removed (silently ignored) — use TypeScript |
| `defaultProps` on **function** components | Removed — use default parameters (classes keep `defaultProps`) |
| `forwardRef` | Still works (not yet formally deprecated in 19.3); `ref` is a regular prop for function components; React plans to deprecate and remove it; codemod available |
| String refs (`ref="foo"`) | Removed — use `useRef` / callback refs |
| Legacy context (`contextTypes`, `getChildContext`) | Removed — `createContext` |
| `ReactDOM.render`, `hydrate`, `unmountComponentAtNode` | Removed → `createRoot(...).render`, `hydrateRoot`, `root.unmount()` |
| `ReactDOM.findDOMNode` | Removed → refs |
| `React.createFactory` | Removed → JSX |
| `react-test-renderer/shallow` | Removed — use RTL |
| `react-test-renderer` | Deprecated (logs a warning) — use React Testing Library |
| `react-dom/test-utils` | `act` moved to `react` (`import { act } from 'react'`); the other utilities were removed |
| `element.ref` | Deprecated — `ref` is a regular prop; read `element.props.ref` |
| `<Context.Provider>` | Works; `<Context>` preferred; React has said it will deprecate `.Provider` in a future version |
| `useFormState` (`react-dom`) | Deprecated → `useActionState` (`react`) |

```tsx
// Legacy (React ≤ 17) — these APIs no longer exist in React 19:
//   ReactDOM.render(<App />, el);
//   ReactDOM.hydrate(<App />, el);

// Modern equivalents (pick the one that matches how the page was produced):
import { createRoot, hydrateRoot } from 'react-dom/client';

const el = document.getElementById('root')!;
createRoot(el).render(<App />);   // client-rendered app
// hydrateRoot(el, <App />);      // server-rendered HTML that must be hydrated
```

Also in `@types/react` 19: the global `JSX` namespace is gone — use `React.JSX.Element` (module augmentation goes inside `declare module 'react' { namespace JSX { … } }`); `useRef` requires an argument and always returns `RefObject` (`MutableRefObject` deprecated); `ReactElement['props']` defaults to `unknown` instead of `any`; ref callbacks may only return a cleanup function; `useReducer` infers its types from the reducer. Current `@types/react` also deprecates `React.FormEvent` (use `SubmitEvent`/`ChangeEvent`). When migrating run `npx codemod@latest react/19/migration-recipe` and `npx types-react-codemod@latest preset-19 ./src`.

## 5.3 Common anti-patterns

| Anti-pattern | Why it hurts | Fix |
|---|---|---|
| **Derived data in state** (`useEffect(() => setFull(a+b), [a,b])`) | Extra render, can go out of sync | Compute in render |
| **Copying props into state** (`useState(props.value)`) | Won't follow later prop changes | Use the prop; or controlled + `key` reset |
| **Effects for event logic** ("when `submitted` flips, POST") | Hard to follow, double-fires in StrictMode | Do it in the event handler / Action |
| **Index as key** on dynamic lists | State sticks to positions | Stable IDs |
| **Mutating state** (`arr.push`, `obj.x = 1`) | No re-render / broken memo | New arrays/objects, Immer |
| **Object/array/function identity in deps** (`useEffect(..., [{a:1}])`, `[options]` created inline) | Effect runs every render | Primitives in deps, move object outside/`useMemo`, or move it inside the effect |
| **Components defined inside components** | Remount every render | Define at module scope |
| **Giant "God" components / prop drilling 6 levels** | Untestable | Split; composition; context |
| **`useEffect` + `fetch` for everything** | Races, no cache | TanStack Query / loaders |
| **Everything in global state** | Coupling | Colocate; classify state kinds ([§3.13](#313-state-management-landscape)) |
| **`any` types / `as` casts everywhere** | Defeats TS | Model unions; `zod` at boundaries |
| **`dangerouslySetInnerHTML` with user data** | XSS | Sanitise (DOMPurify) or avoid |
| **Premature memoisation** | Noise, bugs | Measure; Compiler |
| **Setting state during render unconditionally** | Infinite loop | Only conditional "adjust state on prop change" pattern, or derive |

---

# 6. React 19 at a glance: what's new

This replaces a version timeline: only *what you can use today* is listed. 🆕 sections above explain each in depth.

| New in React 19 / 19.x / Compiler | One-liner | Section |
|---|---|---|
| **Actions** (async transitions) | Async functions in `startTransition`; auto pending/error/optimistic handling | [§4.3](#43-usetransition-and-usedeferredvalue), [§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action) |
| `<form action={fn}>` | Functions as form actions; auto form reset | [§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action) |
| `useActionState` | State + action + pending for forms/Actions | [§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action) |
| `useFormStatus` (`react-dom`) | Child reads parent form status | [§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action) |
| `useOptimistic` | Optimistic UI with auto rollback | [§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action) |
| `use()` | Read promises/context in render (conditionally) | [§4.6](#46-use) |
| `ref` as a prop; ref cleanup | No `forwardRef`; ref callbacks return cleanup | [§3.11](#311-forwarding-refs--ref-as-a-prop), [§4.7](#47-react-19-dom-features) |
| `<Context>` as provider | No `.Provider` needed | [§4.7](#47-react-19-dom-features) |
| Document metadata, stylesheets (`precedence`), async scripts | Render `<title>`, `<meta>`, `<link>`, `<script>` anywhere | [§4.7](#47-react-19-dom-features) |
| Preloading APIs | `preload`, `preinit`, `preconnect`, `prefetchDNS` | [§4.7](#47-react-19-dom-features) |
| Server Components & Server Functions | Stable for frameworks (`'use client'`, `'use server'`) | [§4.8](#48-react-server-components-and-server-functions) |
| `useDeferredValue(value, initial)` | Initial value arg | [§4.3](#43-usetransition-and-usedeferredvalue) |
| Custom Elements, better hydration errors, root error callbacks | Interop & diagnostics | [§4.7](#47-react-19-dom-features) |
| **React Compiler 1.0** | Auto-memoisation at build time | [§4.10](#410-react-compiler) |
| `<Activity>` | Hide UI while keeping its state; pre-render | [§4.11](#411-newest-additions-react-191-192-and-193) |
| `useEffectEvent` | Non-reactive logic inside effects | [§4.11](#411-newest-additions-react-191-192-and-193) |
| `<ViewTransition>`, `addTransitionType` | Animate transitions with the View Transition API | [§4.11](#411-newest-additions-react-191-192-and-193) |
| Fragment refs | Observe/focus/measure a group of children | [§4.11](#411-newest-additions-react-191-192-and-193) |
| `browser()` (`react-dom`) | Browser-only subtrees with Suspense | [§4.11](#411-newest-additions-react-191-192-and-193) |
| `cacheSignal`, Performance Tracks, partial pre-rendering, Owner Stacks | Server cancellation, profiling, PPR, debugging | [§4.11](#411-newest-additions-react-191-192-and-193), [§4.9](#49-streaming-ssr-and-hydration) |

**Upgrade checklist (to the latest React):** upgrade to the latest 18.3 first and fix its deprecation warnings → update `react`, `react-dom`, `@types/react`, `@types/react-dom` to 19.3 → run the official codemods → replace `ReactDOM.render`/`propTypes`/`defaultProps`/string refs → check that third-party libraries support 19 → if you use RSC, make sure you are on a patched version (see [§4.8](#48-react-server-components-and-server-functions)) → optionally enable the React Compiler.

---

# 7. Complete mini project walkthrough

**Project:** a typed **Notes** app — add notes with a form (React 19 Action), mark them done, delete, filter by text and status, all persisted to `localStorage`. It uses: a **reducer**, **context** (state + dispatch split), a **custom hook** (`useLocalStorage`, for the filter preference), **`useActionState`** + **`useFormStatus`**, derived data without `useMemo`, keys, typed props, and tests. Every file below was type-checked, and the tests were run with Vitest.

```bash
npm create vite@latest notes-app -- --template react-ts
cd notes-app && npm i && npm i -D vitest jsdom @testing-library/react @testing-library/user-event @testing-library/jest-dom
npm run dev
```

## File structure

```text
src/
├─ main.tsx
├─ App.tsx
├─ types.ts
├─ state/
│  ├─ notesReducer.ts
│  └─ NotesContext.tsx
├─ hooks/
│  └─ useLocalStorage.ts
├─ components/
│  ├─ NoteForm.tsx
│  ├─ FilterBar.tsx
│  ├─ NoteList.tsx
│  └─ NoteItem.tsx
└─ test/
   ├─ setup.ts
   └─ NoteForm.test.tsx
```

## `src/types.ts`

```ts
export type Note = {
  id: string;
  title: string;
  done: boolean;
  createdAt: number;
};

export type Filter = 'all' | 'active' | 'done';
```

## `src/hooks/useLocalStorage.ts`

```ts
import { useEffect, useState, type Dispatch, type SetStateAction } from 'react';

export function useLocalStorage<T>(key: string, initial: T): [T, Dispatch<SetStateAction<T>>] {
  const [value, setValue] = useState<T>(() => {
    try {
      const raw = localStorage.getItem(key);
      return raw ? (JSON.parse(raw) as T) : initial;
    } catch {
      return initial;
    }
  });

  useEffect(() => {
    localStorage.setItem(key, JSON.stringify(value));   // sync with an external system (storage)
  }, [key, value]);

  return [value, setValue];
}
```

## `src/state/notesReducer.ts`

The reducer must stay **pure**: the *caller* creates the `id`/`createdAt` and passes the finished note in the action (StrictMode double-invokes reducers, so calling `crypto.randomUUID()`/`Date.now()` inside would give two different results).

```ts
import type { Note } from '../types';

export type NotesAction =
  | { type: 'added'; note: Note }                // note built by the caller (pure reducer)
  | { type: 'toggled'; id: string }
  | { type: 'removed'; id: string }
  | { type: 'clearedDone' };

export function notesReducer(notes: Note[], action: NotesAction): Note[] {
  switch (action.type) {
    case 'added':       return [action.note, ...notes];
    case 'toggled':     return notes.map(n => (n.id === action.id ? { ...n, done: !n.done } : n));
    case 'removed':     return notes.filter(n => n.id !== action.id);
    case 'clearedDone': return notes.filter(n => !n.done);
  }
}
```

## `src/state/NotesContext.tsx`

Two contexts (state and dispatch) so components that only dispatch don't re-render when notes change. The reducer is initialised **lazily** from `localStorage` (the third argument of `useReducer` runs once), and an effect writes every change back — synchronising with an external system is exactly what effects are for.

```tsx
import { createContext, useContext, useEffect, useReducer, type Dispatch, type ReactNode } from 'react';
import type { Note } from '../types';
import { notesReducer, type NotesAction } from './notesReducer';

const STORAGE_KEY = 'notes';

function loadNotes(): Note[] {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    return raw ? (JSON.parse(raw) as Note[]) : [];
  } catch {
    return [];                                              // corrupted JSON → start empty
  }
}

const NotesStateContext = createContext<Note[] | null>(null);
const NotesDispatchContext = createContext<Dispatch<NotesAction> | null>(null);

export function NotesProvider({ children }: { children: ReactNode }) {
  const [notes, dispatch] = useReducer(notesReducer, undefined, loadNotes);   // lazy initial state

  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(notes));                 // write-through on change
  }, [notes]);

  return (
    <NotesStateContext value={notes}>
      <NotesDispatchContext value={dispatch}>{children}</NotesDispatchContext>
    </NotesStateContext>
  );
}

export function useNotes(): Note[] {
  const ctx = useContext(NotesStateContext);
  if (!ctx) throw new Error('useNotes must be used inside <NotesProvider>');
  return ctx;
}

export function useNotesDispatch(): Dispatch<NotesAction> {
  const ctx = useContext(NotesDispatchContext);
  if (!ctx) throw new Error('useNotesDispatch must be used inside <NotesProvider>');
  return ctx;
}
```

(`<Context value>` is the React 19 🆕 syntax; older code writes `<NotesStateContext.Provider value>`.)

## `src/components/NoteForm.tsx` — a form using an Action

```tsx
import { useActionState } from 'react';
import { useFormStatus } from 'react-dom';
import { useNotesDispatch } from '../state/NotesContext';

type FormState = { error: string | null; title: string };

function SubmitButton() {
  const { pending } = useFormStatus();                  // must be a child of <form>
  return <button type="submit" disabled={pending}>{pending ? 'Adding…' : 'Add note'}</button>;
}

export function NoteForm() {
  const dispatch = useNotesDispatch();

  // (prevState, formData) => newState. Could be async (e.g. await fetch(...)).
  async function addNote(_prev: FormState, formData: FormData): Promise<FormState> {
    const title = String(formData.get('title') ?? '').trim();
    if (title.length < 2) {
      // React resets the form after the Action anyway; returning the text and using it as
      // defaultValue below puts what the user typed back into the input.
      return { error: 'Title must be at least 2 characters.', title };
    }
    dispatch({
      type: 'added',
      note: { id: crypto.randomUUID(), title, done: false, createdAt: Date.now() },
    });
    return { error: null, title: '' };                   // success: the input resets to empty
  }

  const [state, formAction] = useActionState(addNote, { error: null, title: '' });

  return (
    <form action={formAction}>
      <label htmlFor="title">New note</label>
      <input
        id="title"
        name="title"
        autoComplete="off"
        defaultValue={state.title}
        aria-invalid={!!state.error}
        aria-describedby="note-error"
      />
      <SubmitButton />
      <p id="note-error" role="alert">{state.error}</p>
    </form>
  );
}
```

## `src/components/FilterBar.tsx`

```tsx
import type { Filter } from '../types';

type FilterBarProps = {
  query: string;
  filter: Filter;
  onQueryChange: (q: string) => void;
  onFilterChange: (f: Filter) => void;
};

const FILTERS: Filter[] = ['all', 'active', 'done'];

export function FilterBar({ query, filter, onQueryChange, onFilterChange }: FilterBarProps) {
  return (
    <div role="search">
      <input
        type="search"
        placeholder="Search notes…"
        aria-label="Search notes"
        value={query}
        onChange={e => onQueryChange(e.target.value)}      // controlled input
      />
      <div role="group" aria-label="Filter by status">
        {FILTERS.map(f => (
          <button key={f} aria-pressed={filter === f} onClick={() => onFilterChange(f)}>{f}</button>
        ))}
      </div>
    </div>
  );
}
```

## `src/components/NoteItem.tsx` and `NoteList.tsx`

```tsx
// NoteItem.tsx
import type { Note } from '../types';
import { useNotesDispatch } from '../state/NotesContext';

export function NoteItem({ note }: { note: Note }) {
  const dispatch = useNotesDispatch();
  return (
    <li>
      <label style={{ textDecoration: note.done ? 'line-through' : 'none' }}>
        <input type="checkbox" checked={note.done} onChange={() => dispatch({ type: 'toggled', id: note.id })} />
        {note.title}
      </label>
      <button aria-label={`Delete ${note.title}`} onClick={() => dispatch({ type: 'removed', id: note.id })}>✕</button>
    </li>
  );
}
```

```tsx
// NoteList.tsx
import type { Note } from '../types';
import { NoteItem } from './NoteItem';

export function NoteList({ notes }: { notes: Note[] }) {
  if (notes.length === 0) return <p>No notes found.</p>;
  return <ul>{notes.map(n => <NoteItem key={n.id} note={n} />)}</ul>;     // stable id keys
}
```

## `src/App.tsx` — state placement and derived data

```tsx
import { useState } from 'react';
import type { Filter } from './types';
import { useLocalStorage } from './hooks/useLocalStorage';
import { NotesProvider, useNotes, useNotesDispatch } from './state/NotesContext';
import { NoteForm } from './components/NoteForm';
import { FilterBar } from './components/FilterBar';
import { NoteList } from './components/NoteList';

function NotesScreen() {
  const notes = useNotes();
  const dispatch = useNotesDispatch();

  // UI state local to this screen (lifted just high enough: FilterBar + list both need it)
  const [query, setQuery] = useState('');
  const [filter, setFilter] = useLocalStorage<Filter>('notes-filter', 'all');   // remembered across visits

  // DERIVED — not state. (With the React Compiler no useMemo is needed.)
  const visible = notes.filter(n =>
    n.title.toLowerCase().includes(query.toLowerCase()) &&
    (filter === 'all' || (filter === 'done' ? n.done : !n.done)),
  );
  const remaining = notes.filter(n => !n.done).length;

  return (
    <main>
      <h1>Notes</h1>
      <NoteForm />
      <FilterBar query={query} filter={filter} onQueryChange={setQuery} onFilterChange={setFilter} />
      <p aria-live="polite">{remaining} remaining</p>
      <NoteList notes={visible} />
      <button onClick={() => dispatch({ type: 'clearedDone' })}>Clear completed</button>
    </main>
  );
}

export default function App() {
  return <NotesProvider><NotesScreen /></NotesProvider>;
}
```

`src/main.tsx` is the same as in [§1.4](#14-starting-a-project-today).

## `src/test/NoteForm.test.tsx`

```tsx
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { beforeEach, it, expect } from 'vitest';
import App from '../App';

beforeEach(() => localStorage.clear());       // every test starts with no saved notes

it('adds a note and shows it', async () => {
  const user = userEvent.setup();
  render(<App />);

  await user.type(screen.getByLabelText(/new note/i), 'Buy milk');
  await user.click(screen.getByRole('button', { name: /add note/i }));

  expect(await screen.findByText('Buy milk')).toBeInTheDocument();
  expect(screen.getByText(/1 remaining/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/new note/i)).toHaveValue('');      // form reset after success
});

it('shows a validation error and keeps what the user typed', async () => {
  const user = userEvent.setup();
  render(<App />);
  await user.type(screen.getByLabelText(/new note/i), 'a');
  await user.click(screen.getByRole('button', { name: /add note/i }));

  expect(await screen.findByText(/at least 2 characters/i)).toBeInTheDocument();
  expect(screen.getByLabelText(/new note/i)).toHaveValue('a');
});
```

## What this project teaches (map to sections)

| Concept | Where |
|---|---|
| Typed props, unions | `FilterBar`, `types.ts` ([§2.2](#22-props-and-typing-them)) |
| Controlled input | `FilterBar` search ([§2.8](#28-controlled-inputs-and-forms)) |
| Lists + keys | `NoteList` ([§2.5](#25-lists-and-keys)) |
| Lifting state up, derived data | `NotesScreen` ([§2.10](#210-lifting-state-up), [§2.9](#29-useeffect)) |
| Reducer (pure, typed actions) | `notesReducer` ([§3.3](#33-usereducer)) |
| Context (split state/dispatch), `<Context value>` | `NotesContext` ([§3.2](#32-usecontext-and-avoiding-prop-drilling)) |
| Custom hook + effect sync with storage | `useLocalStorage`, `NotesProvider` ([§3.4](#34-custom-hooks), [§2.9](#29-useeffect)) |
| Action form (`useActionState`, `useFormStatus`) | `NoteForm` ([§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action)) |
| Accessibility | labels, `role="alert"`, `aria-pressed` ([§3.16](#316-accessibility-a11y)) |
| Testing like a user | `NoteForm.test.tsx` ([§3.15](#315-testing-vitest--react-testing-library)) |

**Stretch goals:** edit a note inline; add `useOptimistic` + a fake API; replace local persistence with TanStack Query; add React Router routes `/` and `/note/:id`; adopt the React Compiler and compare Profiler traces.

---

# 8. Working like a senior React engineer

The tiers above explain what React offers. This chapter is about judgment: where state should live, how to debug a component that misbehaves, what to look for in review, and how to keep up with an ecosystem that changes every year. Almost nothing here is tied to a React version.

## 8.1 How experienced engineers decide

Most React design questions are really one question: **where should this piece of data live, and who is allowed to change it?** Get that right and components stay small and bugs stay local.

| Decision | Default | Switch when |
|---|---|---|
| Is it state at all? | Compute it during render from props and state | It cannot be computed, and it changes over time → state ([§2.15](#215-thinking-in-react-mockup--components)) |
| Where does state live? | In the lowest component that needs it | Two components need it → the closest common parent; many distant components and it changes rarely → context; it changes often and is shared → a store ([§3.13](#313-state-management-landscape)) |
| Client state, server data or URL? | Server data in a query cache or loader; UI state in components | A reload or a shared link should restore it (filters, tabs, page) → the URL |
| State or ref? | State, if the screen shows it | The screen does not show it (timer IDs, DOM nodes, "latest value" boxes) → ref ([§3.1](#31-useref)) |
| Effect or event handler? | Event handler: something happened because the user did something | The component must stay in sync with something outside React *while it is on screen* → effect ([§2.9](#29-useeffect)) |
| `useState` or `useReducer`? | `useState` | Several fields change together, or the next state depends on "what happened" → reducer ([§3.3](#33-usereducer)) |
| Controlled or uncontrolled input? | Uncontrolled with `FormData` or a form library for plain submit forms | You must react to every keystroke (live validation, formatting, dependent fields) → controlled |
| Memoise? | No | The Profiler shows a real cost, or a memoised child or effect depends on the identity ([§3.5](#35-usememo--usecallback--reactmemo-and-the-react-compiler)) |
| Split a component? | Keep it together while it fits on one screen and has one job | A part has its own state, is reused, or needs its own name to be understood |
| Extract a custom hook? | Leave the logic in the component | The same stateful logic appears twice, or the component mixes *what it shows* with *how it gets data* |
| Built-in or library? | Built-in for local state, context and simple forms | Server data → a query library or framework loader; large forms → a form library; complex accessible widgets → a headless UI library |
| Vite SPA or a framework? | SPA for internal tools, dashboards and learning | SEO, fast first load on slow devices, or server-side data access matter → a framework ([§1.4](#14-starting-a-project-today)) |
| Server or Client Component? (RSC frameworks) | Server Component | It needs state, effects, event handlers or browser APIs → `'use client'`, as low in the tree as possible ([§4.8](#48-react-server-components-and-server-functions)) |

The principles behind the table:

1. **Fix the state, not the screen.** The UI is a function of state. When the screen is wrong, ask "which state produced this, and who set it?" If you find yourself touching the DOM to correct what React rendered, the state model is wrong.
2. **Keep state minimal, with one source of truth.** Each fact is stored once. Everything else is derived during render. Duplicated state is the most common root cause of React bugs, because the copies drift apart.
3. **Keep render pure.** Rendering reads props and state and returns JSX; it does not fetch, subscribe, mutate or write to refs. StrictMode, concurrent rendering, `<Activity>` and the React Compiler all assume this.
4. **Colocate first, lift later.** State that lives too high re-renders too much and makes components hard to reuse. Move it up only when a second consumer appears.
5. **Design four screens, not one.** Every piece of remote data has a loading, an empty, an error and a success state. Decide what each looks like before you write the success case.
6. **Compose instead of configuring.** A component with twelve boolean props is a sign to split it into smaller pieces that the caller arranges with `children`.
7. **If you are fighting React, step back.** Many refs, effects that set state, `flushSync`, and "force update" tricks in one place mean the data flow is wrong, not that React is.

## 8.2 One update, from click to screen

You can debug almost any React problem if you can replay, in your head, what happens after one `setState`. Run this once and study the log.

```tsx
import { useEffect, useLayoutEffect, useState } from 'react';

function Child({ n }: { n: number }) {
  console.log(`render Child ${n}`);
  useLayoutEffect(() => {
    console.log(`layout effect Child ${n}`);
    return () => console.log(`layout cleanup Child ${n}`);
  }, [n]);
  useEffect(() => {
    console.log(`effect Child ${n}`);
    return () => console.log(`cleanup Child ${n}`);
  }, [n]);
  return <span>{n}</span>;
}

export function Parent() {
  const [n, setN] = useState(0);
  console.log(`render Parent ${n}`);
  useEffect(() => {
    console.log(`effect Parent ${n}`);
    return () => console.log(`cleanup Parent ${n}`);
  }, [n]);

  const handleClick = () => {
    console.log('click handler starts');
    setN(n + 1);
    console.log(`click handler ends (n is still ${n})`);
  };
  return <button onClick={handleClick}>Count: <Child n={n} /></button>;
}
```

The log, recorded with React 19.3 without StrictMode (StrictMode would repeat the render logs and run the first effects twice):

```text
render Parent 0              ┐ mount: render phase, parent before child
render Child 0               ┘
layout effect Child 0          commit: the DOM exists, the browser has not painted yet
effect Child 0               ┐ passive effects: child before parent
effect Parent 0              ┘
                               ── the user clicks ──
click handler starts
click handler ends (n is still 0)   setN only queued an update; this render's n is a snapshot
render Parent 1              ┐ render phase with the new state. Pure: nothing on screen has changed yet
render Child 1               ┘
layout cleanup Child 0       ┐ commit: DOM updated, old layout effect cleaned up, new one run, before paint
layout effect Child 1        ┘
cleanup Child 0              ┐ every old passive effect is cleaned up first, with the OLD values …
cleanup Parent 0             ┘
effect Child 1               ┐ … then the new effects run
effect Parent 1              ┘
```

What to take from it:

- **Setting state does not change the variable.** It asks React for another render. The handler finishes with the old snapshot ([§2.7](#27-usestate)).
- **Render runs top-down and must be pure.** React calls `Parent`, then `Child`. Nothing visible has happened yet, and in concurrent rendering this phase may be paused, repeated or thrown away ([§4.2](#42-fiber-and-concurrent-rendering)).
- **Commit is the only moment the DOM changes.** Layout effects run right after it, before the browser paints.
- **Passive effects come last, cleanups before setups.** A cleanup sees the values of the render it belongs to. That is why "subscribe in the effect, unsubscribe in the cleanup" always pairs the right values.
- **Children's effects run before their parents'.** By the time a parent's effect runs, its children are fully set up.

## 8.3 Debugging React

**First classify the bug.** Each kind has its own place to look.

| What you observe | Where the cause usually is | First check |
|---|---|---|
| The state is right and the screen is wrong | Render logic: a condition, a `key`, a derived value | Read the JSX for that state by hand |
| The state is wrong | Whoever set it: a handler, a reducer, an effect | A breakpoint or log in the setter or reducer; in DevTools, the hook value |
| The state changed and the screen did not | Mutation instead of a new object; a stale closure; a memoised child with unchanged props | Is the new value a new reference? ([§2.7](#27-usestate), [§3.17](#317-stale-closures)) |
| State disappears | The component was remounted: its type, position or `key` changed | "Did a parent start rendering something different here?" ([§4.1](#41-reconciliation-and-keys-in-depth)) |
| An infinite loop, or an effect that runs constantly | The effect sets state that is in its own dependencies, or depends on an object created during render | The dependency array ([§2.9](#29-useeffect)) |
| It is slow | Unknown until measured | The Profiler ([§4.12](#412-performance-profiling-and-virtualization)) |

**Tools to learn properly:**

- **React DevTools, Components tab.** Select a component to see its props, state and every hook value, and edit them live. "Rendered by" shows the owner chain. You can force a Suspense fallback or an error boundary to check those states without faking a slow network.
- **React DevTools, Profiler tab.** Record an interaction and turn on "Record why each component rendered". It answers "why did this re-render?" with facts.
- **The browser debugger.** A breakpoint inside a component or handler shows the exact snapshot of props and state for that render. This is the fastest cure for stale-closure confusion.
- **The Network panel.** Check the request, the response and the status code before you suspect React. Throttle the connection to make loading states and races visible.
- **The console.** React's development warnings are precise and usually name the component. Read them fully, and treat a warning as a bug report, not as noise.

**Messages you will meet, and what they mean:**

| Message (abridged) | Meaning | Fix |
|---|---|---|
| `Each child in a list should have a unique "key" prop` | A `map` returned elements without stable keys | A stable ID from the data ([§2.5](#25-lists-and-keys)) |
| `Too many re-renders. React limits the number of renders…` | State is set *during render*, often `onClick={setOpen(true)}` instead of `onClick={() => setOpen(true)}` | Pass a function; set state in handlers |
| `Maximum update depth exceeded` | An effect sets state, which re-runs the effect, without end | Remove the derived state, or fix the dependencies |
| `Rendered more hooks than during the previous render` (or `fewer hooks than expected`) | A hook call is behind a condition or after an early `return` | Move hooks to the top ([§2.14](#214-the-rules-of-hooks)) |
| `Invalid hook call. Hooks can only be called inside of the body of a function component` | A hook in a plain function or callback; or two copies of React in the bundle | Call it from a component or custom hook; check for duplicate `react` packages |
| `Cannot update a component while rendering a different component` | A child's render calls a parent's setter | Move the call into an event handler or an effect |
| `A component is changing an uncontrolled input to be controlled` | `value` started as `undefined` and later became a string | Initialise with `''` ([§2.8](#28-controlled-inputs-and-forms)) |
| `Objects are not valid as a React child` | You rendered an object, a `Date` or a promise | Render a field or a formatted string |
| `Hydration failed because the server rendered … didn't match the client` | The first client render produced different output from the server | No `Date.now()`, random values or `window` checks during render ([§4.9](#49-streaming-ssr-and-hydration)) |
| `An update … inside a test was not wrapped in act(...)` | The test finished or asserted before an async update settled | `await` the user event; use `findBy…` ([§3.15](#315-testing-vitest--react-testing-library)) |

**"Why did this re-render?"** Only four things cause a render: the component's own state, its parent rendering, a context it reads, or an external store it subscribes to ([§3.6](#36-rendering-behaviour-and-batching)). Check them in that order. Remember that a re-render is not a bug in itself; wrong output and measurable slowness are.

## 8.4 A testing strategy

[§3.15](#315-testing-vitest--react-testing-library) shows the tools. This is how to decide *what* to test.

| Level | What to cover | How many |
|---|---|---|
| **Pure logic** (reducers, formatters, validators, selectors) | Every branch and edge case; these tests are cheap and fast | Many |
| **Components with their children** (render, interact through roles, assert on what the user sees; network faked with MSW) | The four states (loading, empty, error, success), the main interactions, keyboard use | Most of your effort belongs here |
| **End to end** (Playwright, in a real browser) | The few journeys the business depends on: sign in, checkout, save | Few |

Rules that keep a test suite useful:

- **Test behaviour, not structure.** A test should survive a refactor that does not change what the user sees. If you renamed a state variable and a test broke, the test was checking the wrong thing.
- **A bug fix starts with a failing test.** Exercise 26 shows this for the index-key bug.
- **Find elements the way a user does:** by role and accessible name. If you cannot, the markup has an accessibility problem.
- **Know what makes tests flaky:** an interaction that is not awaited, real timers, real network, order-dependent shared state such as `localStorage`. Reset shared state in `beforeEach`.
- **Do not chase a coverage number.** Ask instead: "if this broke on Friday evening, would a test tell me before a user does?"

## 8.5 Performance and accessibility as habits

**Performance: work in this order, and measure before and after each step.**

1. **Network and bundle.** Request waterfalls, missing caching, oversized images and a large JavaScript bundle cost far more than re-renders do. Fetch in parallel, split by route, check what each dependency weighs.
2. **Too much DOM.** Ten thousand rows are slow whatever React does. Paginate or virtualise.
3. **Unnecessary rendering.** Move state down, pass expensive subtrees as `children`, split contexts. Structure fixes more than memoisation does.
4. **Memoisation.** Let the React Compiler do it, or add `memo`/`useMemo` to the specific spot the Profiler pointed at.

Measure a production build with the CPU throttled; a development build on a fast laptop tells you very little. The number users feel is the delay between an interaction and the next paint: aim for 200 ms or less (the "good" threshold of the Interaction to Next Paint metric; see web.dev/vitals). Details are in [§4.12](#412-performance-profiling-and-virtualization).

**Accessibility: a definition of done that takes five minutes.**

- [ ] Every action can be performed with the keyboard alone, and the focus indicator is always visible.
- [ ] Every input, button and image has an accessible name (a label, text content, `alt` or `aria-label`).
- [ ] After a dialog opens or closes, or a route changes, focus is in a sensible place.
- [ ] Results that appear without a page load (errors, "saved", new items) are announced with `role="alert"` or `aria-live`.
- [ ] The page still works at 200% zoom, and the text has enough contrast.
- [ ] An automated check (axe, Lighthouse, the jsx-a11y lint rules) reports nothing. Automated tools find only part of the problems, so the manual checks above still matter.

Details are in [§3.16](#316-accessibility-a11y).

## 8.6 Code review red flags

| You see | Why it is a problem | Ask for |
|---|---|---|
| An effect that sets state computed from props or state | An extra render, and two values that can disagree | Compute it during render |
| `// eslint-disable-next-line react-hooks/exhaustive-deps` | Almost always a stale closure waiting to happen | Fix the dependencies; `useEffectEvent` for the non-reactive part |
| An effect that subscribes, starts a timer or fetches, with no cleanup | Leaks, duplicate handlers, results from old requests | A cleanup function; an `AbortController` |
| Raw `fetch` in an effect in a project that has a query library | No caching, no deduplication, hand-made races | The project's data layer |
| `state.push(…)`, `state.sort()`, `obj.x = …` | Mutation: React may not re-render, and memoisation breaks | New arrays and objects; `toSorted` |
| `key={index}` or `key={Math.random()}` on a list that changes | State and DOM attach to the wrong rows | Stable IDs |
| A component declared inside another component | It remounts on every render: focus and state are lost | Module-level component, props for what it needs |
| `useState(props.something)` | The copy does not follow the prop | Use the prop; or reset with `key` |
| `isLoading`, `isError`, `isSuccess` as separate booleans | Impossible combinations are possible | One status union |
| `{count && <Badge />}` | Renders a literal `0` | `count > 0 &&`, or a ternary |
| `<div onClick>`; an input with no label; an image with no `alt` | Not usable with a keyboard or a screen reader | `<button>`, `<label>`, `alt` |
| `useMemo`/`useCallback` on everything, with no measurement | Noise, and more places for stale dependencies | Measure, or rely on the compiler |
| `<Ctx value={{ a, b }}>` in a provider that renders often | Every consumer re-renders every time | Memoise the value, or split the context |
| `any` props, or `as SomeType` on API data | The types are decoration | Real prop types; validation at the boundary |
| `dangerouslySetInnerHTML` with content that is not sanitised | XSS | Sanitise it, or render text |
| A 400-line component, props drilled through five levels, ten boolean props | Hard to test, hard to change | Split; compose with `children`; a context or hook |
| `'use client'` at the top of a large tree; a Server Function without auth or input validation | Lost server benefits; a public endpoint with no checks | Push the boundary down; authenticate and validate inside each function |
| No loading, empty or error state | Users see a blank area or a spinner that never ends | All four states |
| Tests that assert on internal state or class names, or snapshot everything | They break on refactors and catch few bugs | Tests through roles and visible text |

## 8.7 Production bugs you will meet

| Symptom | Usual cause | Fix |
|---|---|---|
| After switching to another item, the form still shows the previous item's values | The same component instance was reused, with its state | `key={item.id}` to reset it ([§4.1](#41-reconciliation-and-keys-in-depth)) |
| Results from an earlier request replace newer ones | A race between requests | Abort in the effect cleanup, or use a query library ([§2.12](#212-fetching-data)) |
| An input loses focus or its text while the user types | A component defined inside a component, or unstable keys | Exercise 23; stable keys |
| The API is called in an endless loop | An effect with no dependency array, or one that depends on an object created during render | Exercise 24 |
| A counter or log shows an old value | A stale closure in a timer, listener or effect | [§3.17](#317-stale-closures) |
| A stray `0` appears in the UI | `{list.length && …}` | A real boolean condition |
| A request is sent twice, but only in development | StrictMode's double invocation, which is intended | Nothing, if the effect has a correct cleanup. If the request must not repeat (a POST), it belongs in an event handler |
| The whole page re-renders on every keystroke | State lives too high, or a context value changes identity | Colocate the state; memoise or split the context |
| What the user typed vanishes after a failed submit | A form `action` resets uncontrolled inputs when it finishes | Return the values from the Action and render them as `defaultValue` ([§4.5](#45-react-19-actions-useactionstate-useformstatus-useoptimistic-and-form-action)) |
| The list shows old data after an edit | The cache was not invalidated, or server data was copied into local state | Invalidate the query; do not copy server data |
| A hydration warning, or content that flickers on load | Server and client rendered different output (dates, random values, `window`) | Render browser-only values after mount, or with `use(browser())` ([§4.11](#411-newest-additions-react-191-192-and-193)) |
| A blank white page | An uncaught render error with no error boundary; or a lazy chunk that no longer exists after a deploy | Error boundaries at app and route level, with a "reload" action |
| It works in development and fails in production | A missing environment variable, a file-name case difference, code that needs `window` during server rendering | Test a production build before release |
| Memory grows, or handlers fire several times | An effect without cleanup | Return a cleanup from every effect that subscribes |
| A secret appears in the browser | It was passed as a prop to a Client Component, or bundled into client code | Keep secrets in server-only modules ([§4.8](#48-react-server-components-and-server-functions)) |

Like the JavaScript and TypeScript guides, this list has one message: most bugs are not about React's API. They are about duplicated state, missing cleanup, unhandled states of asynchronous work, and unchecked data.

## 8.8 How to keep learning

React's core model (components, props, state, effects, one-way data flow) has barely changed since 2013, and hooks since 2019. The ecosystem around it (routers, frameworks, data libraries, styling tools) changes every year. Learn the first deeply and the second on demand.

**Primary sources:**

| Source | Use it for |
|---|---|
| **react.dev, "Learn"** | The official course. Read it in full at least once, in particular *Thinking in React*, *You Might Not Need an Effect*, *Lifecycle of Reactive Effects* and the *Escape Hatches* chapter |
| **react.dev, "Reference"** | The exact behaviour, caveats and pitfalls of every API |
| **The React blog** (react.dev/blog) | Release posts, upgrade guides and security advisories |
| **The React repository on GitHub** (releases and changelog) | Exactly what changed in a patch or minor version |
| **Your framework's and libraries' own documentation** (Next.js, React Router, TanStack Query and others) | Their APIs change faster than React's; never rely on memory or old tutorials |
| **Source code of small libraries** (Zustand, `react-error-boundary`) | How real code uses `useSyncExternalStore`, context and error boundaries |

**A routine that works:**

- **For each React minor release**, read the release post. It takes fifteen minutes a few times a year. Upgrade on a branch, with StrictMode and the hooks lint rules on, and read every new warning.
- **Use the official codemods** for major upgrades, and fix deprecation warnings when they first appear, not when the API is removed.
- **Before you adopt a library**, ask: what does it give me that React's built-ins do not? Does it work with Server Components and the compiler? Who maintains it? What would removing it cost?
- **Verify what you read.** React advice ages quickly: a large share of what was written before 2023 (class lifecycles, `forwardRef` everywhere, manual memoisation as a default, `useEffect` for data fetching) is now outdated. Check the date, then check react.dev.
- **Build the same small app again** when a major idea arrives (Server Components, Actions, the compiler). Comparing two versions of something you know well teaches more than a new tutorial project.

## 8.9 Practice path: what to build next

| # | Project | What it trains |
|---|---|---|
| 1 | **Rebuild your plain-JavaScript store-and-render project (guide 04) in React** | What React removes, and what it asks of you in return |
| 2 | **The Notes mini project** ([§7](#7-complete-mini-project-walkthrough)), typed by hand, then its stretch goals | Tier 1 and Tier 2 together |
| 3 | **A data app:** list and detail pages with React Router and TanStack Query; filters in the URL; loading, empty and error states; one optimistic update | Server state, routing, async UI |
| 4 | **A long form:** several steps, React Hook Form and zod, accessible error messages, tests written through roles | Forms, validation, accessibility, testing |
| 5 | **A performance lab:** render 10,000 rows, measure, then fix in order: colocate state, memoise or enable the compiler, virtualise. Write the numbers down | Profiling, and trust in measurement |
| 6 | **One accessible widget from scratch** (dialog, tabs or combobox), then compare it with the Radix or React Aria source | Refs, focus management, ARIA, compound components |
| 7 | **The same data app in a framework** (Next.js App Router, or React Router framework mode) | Server Components, Server Functions, streaming, where code runs |
| 8 | **Read one small library** and explain to a colleague how it works | Reading code, external stores, the limits of your own model |

**How this guide rests on the other two:**

| React idea (this guide) | JavaScript model it rests on (guide 04) | TypeScript tool that protects it (guide 05) |
|---|---|---|
| State is a snapshot; stale closures | Closures | Types of captured values |
| Immutable updates, `Object.is`, memoisation | Values vs references | `readonly`, `as const` |
| Effects, batching, transitions, Suspense | The event loop and promises | `Promise<T>`, `Awaited<T>` |
| Props and composition | Destructuring, spread, functions as values | Prop types, generics, `ReactNode` |
| Lists and keys | Array methods | Generic inference |
| Conditional rendering | Truthiness, `&&`, `??` | Narrowing, discriminated unions |
| Reducers, request state | Plain objects, `switch` | Discriminated unions, `never` checks |
| Events | DOM event model, delegation | `ChangeEvent`, `SubmitEvent`, `MouseEvent` |
| Data from APIs and forms | `fetch`, JSON, `FormData` | `unknown`, schemas |
| Code splitting, Server Components | Modules, dynamic `import()` | `import type`, module settings |

When a React behaviour confuses you, find its row and re-read the JavaScript section. The confusion is usually one level down.

**You are ready to call yourself solid in React when you can do these without notes:**

- [ ] Decide for any value whether it is state, derived data, a ref, URL state or server data, and say where it lives.
- [ ] Replay the order of render, commit, cleanup and effect for one state update.
- [ ] Explain why a component remounted, using type, position and key.
- [ ] Name three effects you should not write, and what to write instead.
- [ ] Fix a stale closure in three ways and say when each is right.
- [ ] Fetch data with cancellation and all four UI states, then replace it with a query library and explain what you gained.
- [ ] Find the cause of a slow interaction with the Profiler before changing any code.
- [ ] Write a component test that uses only roles and accessible names.
- [ ] Operate your own UI with the keyboard alone.
- [ ] Read a release post and decide what, if anything, to change in your codebase.

---

# 9. Interview questions with answers

**Q1. What is React, and is it a framework?**
A library for building UIs from components, where UI is a function of state. It handles rendering and state; routing, data fetching and builds come from the ecosystem or a meta-framework (Next.js, React Router v8 framework mode).

**Q2. What is JSX and how does it work?**
A syntax extension compiled to function calls (`jsx()` from `react/jsx-runtime`). Each call returns a plain element object (type, props, key, ref). JSX isn't required but nearly universal.

**Q3. What is the virtual DOM / reconciliation?**
React builds a tree of element descriptions on each render, diffs it against the previous one (same type & key → update; different type → remount), and commits only the minimal DOM changes. It isn't inherently "faster than the DOM"; it enables a declarative model with acceptable cost.

**Q4. Props vs state?**
Props are inputs passed from a parent (read-only in the child). State is memory owned by the component, changed via setters, and triggers re-renders. Data flows down; events flow up.

**Q5. Why must state be immutable?**
React detects changes by reference (`Object.is`). Mutating in place doesn't change the reference, so updates can be skipped; it also breaks memoisation, time-travel debugging and concurrent rendering assumptions.

**Q6. Why does `setCount(count + 1)` three times add only 1?**
Each render has a snapshot; all three calls use the same `count`. Use updater form `setCount(c => c + 1)`.

**Q7. Why are keys needed? Why not use the index?**
Keys give list items a stable identity so React can match, move and preserve state correctly. Indexes tie identity to position, so after insert/delete/reorder state and DOM attach to the wrong items.

**Q8. Controlled vs uncontrolled components?**
Controlled: React state drives the input (`value` + `onChange`). Uncontrolled: the DOM holds the value; read via ref or `FormData`. React 19 form Actions work naturally with uncontrolled inputs.

**Q9. Explain `useEffect` and the dependency array.**
Synchronises the component with an external system; it runs after the commit (usually after the browser paints). `[]` = on mount; `[a,b]` = when they change; none = every render. Cleanup runs before the next run and on unmount. The array must include every reactive value used.

**Q10. When should you *not* use `useEffect`?**
For derived data (compute in render), responding to user events (use handlers), resetting state on prop change (use `key`), and data fetching in production apps (use TanStack Query/loaders/`use`).

**Q11. Rules of Hooks and why do they exist?**
Call hooks only at the top level of function components/custom hooks. React identifies hook state by **call order** in a linked list on the fiber, so order must be identical every render. (`use()` is the exception for conditional calls.)

**Q12. `useRef` vs `useState`?**
Both persist across renders. Changing state re-renders; changing `ref.current` doesn't. Use refs for DOM handles and non-visual mutable values (timer IDs).

**Q13. `useMemo` vs `useCallback` vs `React.memo`?**
`useMemo` caches a value; `useCallback` caches a function identity; `memo` skips re-rendering a component when props are shallow-equal. They're optimisations—measure first. The React Compiler automates much of this.

**Q14. What triggers a re-render?**
Own state change, parent re-render, consumed context change, or external store subscription change. Updates in the same tick are batched (automatic batching).

**Q15. What is StrictMode and why do effects run twice in dev?**
A dev-only checker. It double-invokes renders and mounts→unmounts→remounts effects to expose impure rendering and missing cleanup, preparing for features that preserve/discard state (e.g. `<Activity>`).

**Q16. What is Context and what are its downsides?**
Passes values down without prop drilling. Every consumer re-renders when the provider value changes; no selectors. Fine for low-churn data; use Zustand/Jotai or split contexts for hot state.

**Q17. How do error boundaries work? Is there a hook?**
Class components with `getDerivedStateFromError`/`componentDidCatch` catch render-time errors in descendants and show a fallback. No hook exists (use `react-error-boundary`). They don't catch event-handler or async errors.

**Q18. What are Suspense and `lazy`?**
`lazy` code-splits components via dynamic `import()`. `Suspense` shows a fallback while descendants aren't ready (code, data via `use`/libraries). It also underpins streaming SSR and transitions.

**Q19. What are Transitions? `useTransition` vs `useDeferredValue`?**
They mark updates as non-urgent so React can interrupt them, keeping input responsive. `useTransition` wraps the state update; `useDeferredValue` defers a value you receive.

**Q20. What are Actions in React 19?**
Async functions run inside transitions. React tracks pending state, handles errors, supports optimistic updates (`useOptimistic`) and form reset. Surface APIs: `<form action>`, `useActionState`, `useFormStatus`.

**Q21. What does `use()` do, and how does it differ from hooks?**
Reads a promise (suspends) or context in render. Unlike hooks it can be called conditionally/in loops, but not in try/catch, and the promise must be stable (cached), not created in the reading component's render.

**Q22. What are React Server Components? `'use client'` vs `'use server'`?**
Components that run only on the server, ship no JS, and can access backend resources. `'use client'` marks the boundary where client (interactive) code begins. `'use server'` marks **Server Functions** callable from the client—not Server Components.

**Q23. SSR vs hydration vs streaming?**
SSR returns HTML first; hydration attaches interactivity (`hydrateRoot`) and requires matching output. Streaming SSR with Suspense sends the shell early and fills slower parts later; selective hydration hydrates boundaries independently.

**Q24. What is the React Compiler?**
A build-time plugin that auto-memoises components/hooks based on the Rules of React, reducing the need for manual `useMemo`/`useCallback`/`memo`. It bails out on code that breaks the rules.

**Q25. What is a stale closure and how do you fix it?**
A callback captured values from an old render. Fix with honest deps, functional updates, a "latest ref", or `useEffectEvent` 🆕.

**Q26. Reconciliation: what happens when a component's type changes at the same position?**
React unmounts the old subtree (state lost) and mounts a new one. Same type & key → updated in place.

**Q27. How do you handle forms at scale?**
React Hook Form (uncontrolled, minimal re-renders) + zod for schema validation and inferred types; or React 19 Actions for submission plumbing; always label inputs and expose errors accessibly.

**Q28. How would you optimise a slow list?**
Profile first; colocate state; stable keys; memo rows (or compiler); virtualise (TanStack Virtual); transitions for filtering; avoid creating new props each render.

**Q29. Server state vs client state?**
Server state is remote, async, shared and can go stale (cache with TanStack Query/SWR). Client state is local UI state (`useState`, Zustand). Mixing them (copying server data into Redux) causes sync bugs.

**Q30. `ref` as a prop vs `forwardRef`?**
In React 19 function components receive `ref` as an ordinary prop; `forwardRef` is no longer needed, and React has announced it will be deprecated in a future version. TS: type it with `React.Ref<T>` or `ComponentPropsWithRef`.

**Q31. How do you test React components?**
Vitest/Jest + React Testing Library: render, query by role/label, interact via `user-event`, assert on visible output; MSW for network; Playwright for E2E. Avoid testing implementation details.

**Q32. How do you type event handlers and `useState` in TypeScript?**
`React.ChangeEvent<HTMLInputElement>`, `React.MouseEvent<HTMLButtonElement>`, `React.SubmitEvent<HTMLFormElement>` (the old `React.FormEvent` is deprecated in current types), etc.; `useState<User | null>(null)` when the initial value doesn't capture the union; `useReducer` with discriminated-union actions.

### Senior-level: judgment and debugging

These have no single correct answer. The interviewer is listening for trade-offs and for experience with real bugs.

**Q33. How do you decide where a piece of state lives?**
First I ask whether it is state at all, or can be derived. Then: the lowest component that needs it; the closest common parent when two need it; context for app-wide values that change rarely; a store for shared values that change often; a query cache for server data; the URL for anything a reload or a shared link should restore.

**Q34. A user reports that after switching between two customers, the edit form shows the previous customer's data. What is wrong?**
React reused the same component instance because the type and position did not change, so its state survived. Give the form `key={customer.id}` so that it remounts with fresh state. An effect that copies props into state is not the right fix. If server data was copied into local state, I would also question that.

**Q35. Walk me through what happens after `setState` is called in a click handler.**
The update is queued and the handler finishes with the old snapshot. React batches the updates from the handler, then renders: it calls the component and its children top-down and compares the result with the previous tree. In the commit phase it applies the DOM changes and runs layout effects. After the browser paints, it runs the cleanups of changed passive effects with the old values, then the new effects.

**Q36. Your teammate added `// eslint-disable-next-line react-hooks/exhaustive-deps`. What do you say?**
I ask which dependency they wanted to leave out, and why. If the effect should not re-run when that value changes, the value belongs in an Effect Event, an updater function, or outside the component. Suppressing the rule creates a stale closure that will be found in production.

**Q37. When would you not use `useEffect` for data fetching?**
In almost every production case. A raw effect has to handle races, caching, deduplication, retries, refetching and error states by hand. I use a query library in a single-page app, or the framework's loaders and Server Components. I still expect every developer to be able to write the raw version, because it explains the problems the libraries solve.

**Q38. A page feels slow when the user types. How do you approach it?**
I measure first, with the Profiler on a production build and a throttled CPU, and find which components render and why. Then, in order: move state closer to where it is used; pass heavy subtrees as `children`; split contexts; defer the heavy part with `useDeferredValue`; memoise, or enable the compiler; virtualise long lists. I record the number before and after each change.

**Q39. Do you still need `useMemo` and `useCallback` now that the React Compiler exists?**
Rarely in new code that the compiler handles. I keep existing ones, and I still use them as an explicit escape hatch when an identity must be stable, for example a value used as an effect dependency. The compiler only optimises code that follows the Rules of React, so purity matters more than before, not less.

**Q40. How do you make a custom dropdown accessible?**
Preferably I do not write one: a native `<select>`, or a tested headless library, already handles roles, keyboard navigation, focus and screen-reader announcements. If I must build it, I follow the ARIA Authoring Practices pattern for a listbox or combobox, test with the keyboard and a screen reader, and add automated checks.

**Q41. When would you choose a framework such as Next.js over a Vite single-page app?**
When first-load performance on slow devices, SEO or server-side data access matter, or when I want routing, data loading and deployment conventions decided for me. For an internal dashboard behind a login, a single-page app is simpler to build, host and reason about.

**Q42. How do you review a pull request that adds a new feature component?**
I run it and try the unhappy paths: slow network, error, empty data, double click, keyboard only. Then I read the code for state design (duplicated or derivable state), effects (necessary? cleaned up?), keys, accessibility of the markup, validation of external data, and tests that check behaviour. Style is last, and belongs to the formatter and linter.

---

# 10. Exercises

Do them in a Vite `react-ts` project. Difficulty rises; solutions are in [§11](#11-exercise-solutions).

**Easy**
1. **Greeting card.** Build `<Greeting name="..." excited? />` that renders `Hello, <name>!` (with `!!!` if `excited`). Type the props.
2. **Toggle.** A button that toggles text between "ON" and "OFF" using `useState`.
3. **List with keys.** Render an array of `{ id, name }` as a `<ul>`. Show "No items" when empty (beware of the `0` pitfall).
4. **Counter with step.** `useState` counter with +/− buttons and a `step` prop; never go below 0.
5. **Controlled input.** Show a live character count under a text field and disable the submit button when empty.

**Medium**
6. **Todo list.** Add, toggle, delete, with typed `Todo`. Use functional updates and stable keys.
7. **Filter + derived state.** Add "all/active/done" filters and a "N left" counter *without* storing them in state.
8. **`useLocalStorage` hook.** Implement the generic hook and use it to persist the todo list.
9. **Fetch with cleanup.** Fetch a user by `id` in `useEffect` with `AbortController`; show loading/error; changing `id` must not show stale data.
10. **Lifting state.** Two components (`CelsiusInput`, `FahrenheitInput`) kept in sync through a parent.
11. **`useReducer`.** Convert the todo list to a reducer with a discriminated-union action type and an exhaustive `never` check.

**Hard**
12. **Context + custom hook.** Build `ThemeProvider` and `useTheme()` that throws outside the provider; memoise the value (or reason about when the compiler would).
13. **`useDebounce` + search.** Debounce a search input 400ms and query an API; cancel stale requests.
14. **Compound component.** Build `<Accordion>` with `<Accordion.Item>`, `<Accordion.Trigger>`, `<Accordion.Panel>` and correct ARIA attributes.
15. **Error boundary + Suspense + lazy.** Lazy-load a heavy `Chart` component; show a loading fallback; if it throws, show an error fallback with a retry button.
16. **Stale closure hunt.** Fix a `setInterval` counter that logs a stale value, in three different ways.

**Advanced**
17. **Form Action.** Build a "post comment" form with `useActionState`, `useFormStatus` for the button and `useOptimistic` to show the comment instantly (simulate a 1s API that sometimes fails).
18. **Transitions.** Create a filter over 20,000 items; compare typing responsiveness with and without `useDeferredValue`, and measure the difference with the Performance panel / Profiler.
19. **`useSyncExternalStore`.** Implement `useMediaQuery(query)` on `window.matchMedia` using `useSyncExternalStore`.
20. **Tests.** Write RTL tests for the todo app: add, toggle, filter, and empty state.
21. **Virtualize.** Render 50,000 rows with TanStack Virtual; measure how many row elements are actually in the DOM and explain why.

**Debugging and review** (the work you will do most days)

Each exercise starts from code that looks plausible and is wrong. Write down *why* it is wrong before you fix it.

22. **Code review.** List every problem in this component (there are at least eight), then rewrite it in TypeScript.
```jsx
function ProductList({ category }) {
  const [products, setProducts] = useState([]);
  const [filtered, setFiltered] = useState([]);
  const [query, setQuery] = useState('');

  useEffect(() => {
    fetch(`/api/products?c=${category}`).then(r => r.json()).then(setProducts);
  });
  useEffect(() => {
    setFiltered(products.filter(p => p.name.includes(query)));
  }, [products, query]);

  const sorted = filtered.sort((a, b) => a.price - b.price);

  return (
    <div>
      <input value={query} onChange={e => setQuery(e.target.value)} />
      {sorted.length && sorted.map((p, i) => <div key={i} onClick={() => addToCart(p)}>{p.name}</div>)}
    </div>
  );
}
```
23. **The input that loses focus.** After every keystroke this input loses focus. Explain why in terms of component identity, then fix it.
```tsx
function Form() {
  const [name, setName] = useState('');
  function Field() {
    return <input aria-label="Name" value={name} onChange={e => setName(e.target.value)} />;
  }
  return <form><Field /></form>;
}
```
24. **The effect that never rests.** This chat room disconnects and reconnects on every render of its parent. Why? Fix it without disabling the lint rule.
```tsx
function ChatRoom({ roomId, serverUrl }: { roomId: string; serverUrl: string }) {
  const options = { serverUrl, roomId };
  useEffect(() => {
    const connection = connect(options);
    return () => connection.disconnect();
  }, [options]);
  return <h1>Room {roomId}</h1>;
}
```
25. **State design review.** An inbox component holds four pieces of state: `messages`, `selected` (a copy of the selected message object), `count` and `isEmpty`. After a message is marked as read, the detail view still shows the old subject. Redesign the state so that this bug cannot happen.
26. **Write the failing test first.** A shopping list renders rows with `key={index}`; each row has an uncontrolled "note" input. Users report that after deleting the first row, its note appears on the next row. Write a React Testing Library test that reproduces the bug, then fix the component and watch the test pass.

---

# 11. Exercise solutions

Every solution below was type-checked with `tsc --strict`, and the test solutions (20 and 26) and the behaviour described in 23 were run with Vitest. Try each exercise yourself before reading the answer.

**1. Greeting**
```tsx
type GreetingProps = { name: string; excited?: boolean };
export function Greeting({ name, excited = false }: GreetingProps) {
  return <h1>Hello, {name}{excited ? '!!!' : '!'}</h1>;
}
```

**2. Toggle**
```tsx
import { useState } from 'react';

export function Toggle() {
  const [on, setOn] = useState(false);
  return <button onClick={() => setOn(o => !o)}>{on ? 'ON' : 'OFF'}</button>;
}
```

**3. List with keys**
```tsx
type Item = { id: number; name: string };
export function Items({ items }: { items: Item[] }) {
  if (items.length === 0) return <p>No items</p>;          // early return avoids the `0 &&` trap
  return <ul>{items.map(i => <li key={i.id}>{i.name}</li>)}</ul>;
}
```

**4. Counter with step**
```tsx
import { useState } from 'react';

export function Counter({ step = 1 }: { step?: number }) {
  const [n, setN] = useState(0);
  return (
    <>
      <button onClick={() => setN(c => Math.max(0, c - step))}>−</button>
      <span>{n}</span>
      <button onClick={() => setN(c => c + step)}>+</button>
    </>
  );
}
```

**5. Controlled input with count**
```tsx
import { useState } from 'react';

export function Composer() {
  const [text, setText] = useState('');
  return (
    <form onSubmit={e => { e.preventDefault(); setText(''); }}>
      <label htmlFor="msg">Message</label>
      <input id="msg" value={text} onChange={e => setText(e.target.value)} />
      <small>{text.length} characters</small>
      <button disabled={text.trim() === ''}>Send</button>
    </form>
  );
}
```

**6 & 7. Todo list with filters (derived values)** — save as `Todos.tsx`; exercise 20 tests it.
```tsx
import { useState } from 'react';

export type Todo = { id: string; text: string; done: boolean };
type Filter = 'all' | 'active' | 'done';

export function Todos({ initial = [] }: { initial?: Todo[] }) {
  const [todos, setTodos] = useState<Todo[]>(initial);
  const [filter, setFilter] = useState<Filter>('all');
  const [text, setText] = useState('');

  const add = (e: React.SubmitEvent<HTMLFormElement>) => {
    e.preventDefault();
    if (!text.trim()) return;
    setTodos(t => [...t, { id: crypto.randomUUID(), text: text.trim(), done: false }]);   // functional update
    setText('');
  };
  const toggle = (id: string) => setTodos(t => t.map(x => (x.id === id ? { ...x, done: !x.done } : x)));
  const remove = (id: string) => setTodos(t => t.filter(x => x.id !== id));

  const visible = todos.filter(t => filter === 'all' || (filter === 'done' ? t.done : !t.done));  // derived
  const left = todos.filter(t => !t.done).length;                                                   // derived

  return (
    <>
      <form onSubmit={add}>
        <input aria-label="New todo" value={text} onChange={e => setText(e.target.value)} />
        <button>Add</button>
      </form>
      {(['all', 'active', 'done'] as const).map(f => (
        <button key={f} aria-pressed={filter === f} onClick={() => setFilter(f)}>{f}</button>
      ))}
      {visible.length === 0 ? (
        <p>No items</p>
      ) : (
        <ul>
          {visible.map(t => (
            <li key={t.id}>
              <label>
                <input type="checkbox" checked={t.done} onChange={() => toggle(t.id)} /> {t.text}
              </label>
              <button aria-label={`Delete ${t.text}`} onClick={() => remove(t.id)}>✕</button>
            </li>
          ))}
        </ul>
      )}
      <p>{left} left</p>
    </>
  );
}
```

**8. `useLocalStorage` hook** — generic, safe against bad JSON and private-mode storage errors, and it keeps the setter's `SetStateAction` signature so callers can still use updater functions.
```tsx
import { useEffect, useState, type Dispatch, type SetStateAction } from 'react';

export function useLocalStorage<T>(key: string, initial: T): [T, Dispatch<SetStateAction<T>>] {
  const [value, setValue] = useState<T>(() => {
    try {
      const raw = localStorage.getItem(key);
      return raw !== null ? (JSON.parse(raw) as T) : initial;   // lazy: read storage once
    } catch {
      return initial;                                          // corrupted JSON / storage blocked
    }
  });

  useEffect(() => {
    try {
      localStorage.setItem(key, JSON.stringify(value));        // sync with the external system
    } catch {
      /* quota exceeded or storage disabled: keep working in memory */
    }
  }, [key, value]);

  return [value, setValue];
}

// Usage: persist the todo list from exercise 6 by swapping one line
type Todo = { id: string; text: string; done: boolean };

export function PersistentTodoCount() {
  const [todos, setTodos] = useLocalStorage<Todo[]>('todos', []);
  return (
    <button onClick={() => setTodos(t => [...t, { id: crypto.randomUUID(), text: 'New', done: false }])}>
      {todos.length} saved todos — add one
    </button>
  );
}
```
Why the `JSON.parse(raw) as T` cast is acceptable: storage is an untrusted boundary, so in a real app validate it (e.g. with a zod schema) instead of trusting the cast.

**9. Fetch with cleanup** — the key points: one `AbortController` per effect run, abort in the cleanup, ignore `AbortError`, reset state when `id` changes so stale data is never shown.
```tsx
import { useEffect, useState } from 'react';

type User = { id: number; name: string; email: string };
type State =
  | { status: 'loading' }
  | { status: 'error'; message: string }
  | { status: 'success'; user: User };

export function UserCard({ id }: { id: number }) {
  const [state, setState] = useState<State>({ status: 'loading' });

  useEffect(() => {
    const controller = new AbortController();
    setState({ status: 'loading' });                           // never show the previous user's data
    fetch(`https://jsonplaceholder.typicode.com/users/${id}`, { signal: controller.signal })
      .then(r => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`);
        return r.json() as Promise<User>;
      })
      .then(user => setState({ status: 'success', user }))
      .catch((err: unknown) => {
        if (err instanceof DOMException && err.name === 'AbortError') return;   // we cancelled it
        setState({ status: 'error', message: err instanceof Error ? err.message : String(err) });
      });
    return () => controller.abort();                           // id changed or unmounted
  }, [id]);

  if (state.status === 'loading') return <p>Loading…</p>;
  if (state.status === 'error') return <p role="alert">Error: {state.message}</p>;
  return (
    <article>
      <h2>{state.user.name}</h2>
      <p>{state.user.email}</p>
    </article>
  );
}

export function UserBrowser() {
  const [id, setId] = useState(1);
  return (
    <>
      <button onClick={() => setId(i => Math.max(1, i - 1))}>Previous</button>
      <button onClick={() => setId(i => i + 1)}>Next</button>
      <UserCard id={id} />
    </>
  );
}
```
A discriminated-union state makes "loading *and* error at the same time" impossible to represent.

**10. Lifting state** — the parent owns one source of truth (Celsius); Fahrenheit is derived.
```tsx
import { useState } from 'react';

const toF = (c: number) => (c * 9) / 5 + 32;
const toC = (f: number) => ((f - 32) * 5) / 9;

type InputProps = { value: number; onChange: (value: number) => void };

function CelsiusInput({ value, onChange }: InputProps) {
  return (
    <label>
      Celsius{' '}
      <input type="number" value={Number(value.toFixed(1))} onChange={e => onChange(e.target.valueAsNumber || 0)} />
    </label>
  );
}

function FahrenheitInput({ value, onChange }: InputProps) {
  return (
    <label>
      Fahrenheit{' '}
      <input type="number" value={Number(value.toFixed(1))} onChange={e => onChange(e.target.valueAsNumber || 0)} />
    </label>
  );
}

export function TemperatureConverter() {
  const [celsius, setCelsius] = useState(20);                 // the only state
  return (
    <fieldset>
      <legend>Temperature</legend>
      <CelsiusInput value={celsius} onChange={setCelsius} />
      <FahrenheitInput value={toF(celsius)} onChange={f => setCelsius(toC(f))} />
      <p>{celsius >= 100 ? 'Water boils.' : 'Water does not boil.'}</p>
    </fieldset>
  );
}
```
Neither child has state of its own: "data down (value), events up (onChange)".

**11. Reducer** — the reducer is pure (ids are created in the handler), actions are a discriminated union, and the `never` check makes a forgotten case a compile error.
```tsx
import { useReducer, useState } from 'react';

type Todo = { id: string; text: string; done: boolean };
type Filter = 'all' | 'active' | 'done';
type State = { todos: Todo[]; filter: Filter };

type Action =
  | { type: 'added'; id: string; text: string }
  | { type: 'toggled'; id: string }
  | { type: 'removed'; id: string }
  | { type: 'filterChanged'; filter: Filter };

function todosReducer(state: State, action: Action): State {
  switch (action.type) {
    case 'added':
      return { ...state, todos: [...state.todos, { id: action.id, text: action.text, done: false }] };
    case 'toggled':
      return { ...state, todos: state.todos.map(t => (t.id === action.id ? { ...t, done: !t.done } : t)) };
    case 'removed':
      return { ...state, todos: state.todos.filter(t => t.id !== action.id) };
    case 'filterChanged':
      return { ...state, filter: action.filter };
    default: {
      const unreachable: never = action;                      // add an Action member → error here
      throw new Error(`Unknown action: ${JSON.stringify(unreachable)}`);
    }
  }
}

export function TodoReducerApp() {
  const [state, dispatch] = useReducer(todosReducer, { todos: [], filter: 'all' });
  const [text, setText] = useState('');                       // input draft stays local UI state

  const visible = state.todos.filter(t =>
    state.filter === 'all' || (state.filter === 'done' ? t.done : !t.done));

  return (
    <>
      <form
        onSubmit={e => {
          e.preventDefault();
          if (!text.trim()) return;
          dispatch({ type: 'added', id: crypto.randomUUID(), text: text.trim() });
          setText('');
        }}
      >
        <input aria-label="New todo" value={text} onChange={e => setText(e.target.value)} />
        <button>Add</button>
      </form>
      {(['all', 'active', 'done'] as const).map(f => (
        <button key={f} aria-pressed={state.filter === f} onClick={() => dispatch({ type: 'filterChanged', filter: f })}>
          {f}
        </button>
      ))}
      <ul>
        {visible.map(t => (
          <li key={t.id}>
            <label>
              <input type="checkbox" checked={t.done} onChange={() => dispatch({ type: 'toggled', id: t.id })} />
              {t.text}
            </label>
            <button aria-label={`Delete ${t.text}`} onClick={() => dispatch({ type: 'removed', id: t.id })}>✕</button>
          </li>
        ))}
      </ul>
    </>
  );
}
```

**12. ThemeProvider + `useTheme`**
```tsx
import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';

type Theme = 'light' | 'dark';
type ThemeContextValue = { theme: Theme; toggle: () => void };

const ThemeContext = createContext<ThemeContextValue | null>(null);   // null = "no provider"

export function ThemeProvider({ children, initial = 'light' }: { children: ReactNode; initial?: Theme }) {
  const [theme, setTheme] = useState<Theme>(initial);

  // Memoise so consumers only re-render when `theme` changes, not whenever the provider re-renders.
  // With the React Compiler enabled this useMemo is unnecessary: the compiler caches the object
  // and the toggle function for you, keyed on `theme`.
  const value = useMemo<ThemeContextValue>(
    () => ({ theme, toggle: () => setTheme(t => (t === 'light' ? 'dark' : 'light')) }),
    [theme],
  );

  useEffect(() => {
    document.documentElement.dataset.theme = theme;           // sync with the outside world (CSS)
  }, [theme]);

  return <ThemeContext value={value}>{children}</ThemeContext>;
}

export function useTheme(): ThemeContextValue {
  const ctx = useContext(ThemeContext);
  if (!ctx) throw new Error('useTheme must be used inside <ThemeProvider>');
  return ctx;                                                 // type is narrowed: never null here
}

function ThemeToggle() {
  const { theme, toggle } = useTheme();
  return <button onClick={toggle} aria-pressed={theme === 'dark'}>Dark mode</button>;
}

export function ThemedApp() {
  return (
    <ThemeProvider>
      <ThemeToggle />
    </ThemeProvider>
  );
}
```
Rendering `<ThemeToggle />` outside the provider now fails fast with a clear message instead of a confusing `Cannot read properties of null`.

**13. Debounced search with cancellation**
```tsx
import { useEffect, useState } from 'react';
import { useDebounce } from './useDebounce';                // from §3.4

export function Search() {
  const [q, setQ] = useState('');
  const dq = useDebounce(q, 400);
  const [results, setResults] = useState<string[]>([]);

  useEffect(() => {
    if (!dq) { setResults([]); return; }
    const ac = new AbortController();
    fetch(`/api/search?q=${encodeURIComponent(dq)}`, { signal: ac.signal })
      .then(r => r.json() as Promise<string[]>)
      .then(setResults)
      .catch((e: unknown) => { if (!(e instanceof DOMException && e.name === 'AbortError')) console.error(e); });
    return () => ac.abort();
  }, [dq]);

  return (
    <>
      <input aria-label="Search" value={q} onChange={e => setQ(e.target.value)} />
      <ul>{results.map(r => <li key={r}>{r}</li>)}</ul>
    </>
  );
}
```

**14. Accordion (compound)**
```tsx
import { createContext, useContext, useId, useState, type ReactNode } from 'react';

const ItemCtx = createContext<{ open: boolean; toggle: () => void; id: string } | null>(null);
const useItem = () => { const c = useContext(ItemCtx); if (!c) throw new Error('Use inside <Accordion.Item>'); return c; };

function Root({ children }: { children: ReactNode }) { return <div className="accordion">{children}</div>; }
function Item({ children }: { children: ReactNode }) {
  const [open, setOpen] = useState(false);
  const id = useId();
  return <ItemCtx value={{ open, toggle: () => setOpen(o => !o), id }}><div>{children}</div></ItemCtx>;
}
function Trigger({ children }: { children: ReactNode }) {
  const { open, toggle, id } = useItem();
  return <h3><button id={`${id}-t`} aria-expanded={open} aria-controls={`${id}-p`} onClick={toggle}>{children}</button></h3>;
}
function Panel({ children }: { children: ReactNode }) {
  const { open, id } = useItem();
  return <div id={`${id}-p`} role="region" aria-labelledby={`${id}-t`} hidden={!open}>{children}</div>;
}
export const Accordion = Object.assign(Root, { Item, Trigger, Panel });

// <Accordion><Accordion.Item><Accordion.Trigger>Q</Accordion.Trigger><Accordion.Panel>A</Accordion.Panel></Accordion.Item></Accordion>
```

**15. Error boundary + Suspense + lazy**
```tsx
import { lazy, Suspense } from 'react';
import { ErrorBoundary } from 'react-error-boundary';

const Chart = lazy(() => import('./Chart'));                // Chart.tsx must `export default`

export function ChartSection() {
  return (
    <ErrorBoundary fallbackRender={({ resetErrorBoundary }) => (
      <div role="alert">Chart failed. <button onClick={resetErrorBoundary}>Retry</button></div>
    )}>
      <Suspense fallback={<p>Loading chart…</p>}><Chart /></Suspense>
    </ErrorBoundary>
  );
}
```

**16. Stale closure hunt** — the bug and three fixes, each as a complete component.
```tsx
import { useEffect, useEffectEvent, useRef, useState } from 'react';

// The bug: the interval callback closed over count = 0 from the first render.
export function StaleLogger() {
  const [count, setCount] = useState(0);
  useEffect(() => {
    const id = setInterval(() => console.log('count is', count), 1000);   // always logs 0
    return () => clearInterval(id);
  }, []);                                                                   // eslint warns here
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}

// Fix 1 — honest dependencies: re-create the interval whenever count changes.
export function HonestDeps() {
  const [count, setCount] = useState(0);
  useEffect(() => {
    const id = setInterval(() => console.log('count is', count), 1000);
    return () => clearInterval(id);
  }, [count]);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}

// Fix 2 — "latest ref": the interval lives forever and reads the newest value through a ref.
export function LatestRef() {
  const [count, setCount] = useState(0);
  const countRef = useRef(count);
  useEffect(() => { countRef.current = count; }, [count]);                 // update after each commit
  useEffect(() => {
    const id = setInterval(() => console.log('count is', countRef.current), 1000);
    return () => clearInterval(id);
  }, []);
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}

// Fix 3 — Effect Event 🆕: the non-reactive read is separated from the reactive effect.
export function WithEffectEvent() {
  const [count, setCount] = useState(0);
  const logCount = useEffectEvent(() => console.log('count is', count));  // always sees the latest count
  useEffect(() => {
    const id = setInterval(() => logCount(), 1000);
    return () => clearInterval(id);
  }, []);                                                                   // Effect Events are not deps
  return <button onClick={() => setCount(c => c + 1)}>{count}</button>;
}

// (If the interval only needed to *update* count, the functional updater setCount(c => c + 1)
//  would be a fourth fix: it never reads the stale variable at all.)
```
Which to choose: fix 1 when restarting is cheap and correct; fix 3 (or fix 2 in older code) when the effect must not restart.

**17. Action form with optimistic UI**
```tsx
import { useActionState, useOptimistic, useState } from 'react';
import { useFormStatus } from 'react-dom';

type Comment = { id: string; text: string; pending?: boolean };

function postComment(text: string): Promise<Comment> {
  return new Promise((res, rej) =>
    setTimeout(() => (Math.random() < 0.3 ? rej(new Error('Failed to post')) : res({ id: crypto.randomUUID(), text })), 1000));
}

function Submit() { const { pending } = useFormStatus(); return <button disabled={pending}>{pending ? 'Posting…' : 'Post'}</button>; }

export function Comments() {
  const [comments, setComments] = useState<Comment[]>([]);
  const [optimistic, addOptimistic] = useOptimistic<Comment[], string>(
    comments, (cur, text) => [...cur, { id: `tmp-${cur.length}`, text, pending: true }]);

  const [error, submit] = useActionState(async (_prev: string | null, fd: FormData) => {
    const text = String(fd.get('text') ?? '').trim();
    if (!text) return 'Write something';
    addOptimistic(text);                                    // shown immediately
    try {
      const saved = await postComment(text);
      setComments(c => [...c, saved]);                      // real data replaces the optimistic entry
      return null;
    } catch (e) {
      return e instanceof Error ? e.message : 'Unknown error';   // optimistic entry disappears automatically
    }
  }, null);

  return (
    <form action={submit}>
      <ul>{optimistic.map(c => <li key={c.id} style={{ opacity: c.pending ? 0.5 : 1 }}>{c.text}</li>)}</ul>
      <input name="text" aria-label="Comment" /><Submit />
      {error && <p role="alert">{error}</p>}
    </form>
  );
}
```
(The `setComments` call after `await` works here because `useActionState` keeps the Action pending until it returns; for a plain `startTransition(async …)` you would wrap it in another `startTransition` — see [§4.3](#43-usetransition-and-usedeferredvalue).)

**18. Transitions** — a heavy list, a switch to compare both versions, and a short measuring protocol.
```tsx
import { memo, useDeferredValue, useState } from 'react';

const ITEMS = Array.from({ length: 20_000 }, (_, i) => `Item ${i} — ${Math.random().toString(36).slice(2, 8)}`);

const Rows = memo(function Rows({ items, q }: { items: string[]; q: string }) {
  const lower = q.toLowerCase();
  const matches = items.filter(i => i.toLowerCase().includes(lower));
  return (
    <>
      <p>{matches.length} matches</p>
      <ul>{matches.slice(0, 2000).map(i => <li key={i}>{i}</li>)}</ul>
    </>
  );
});

export function DeferredFilter() {
  const [q, setQ] = useState('');
  const [useDeferred, setUseDeferred] = useState(true);
  const deferredQ = useDeferredValue(q);                    // lags behind q while the list re-renders
  const shownQ = useDeferred ? deferredQ : q;

  return (
    <>
      <label>
        <input type="checkbox" checked={useDeferred} onChange={e => setUseDeferred(e.target.checked)} />
        Use useDeferredValue
      </label>
      <input aria-label="Filter" value={q} onChange={e => setQ(e.target.value)} />
      <div style={{ opacity: useDeferred && deferredQ !== q ? 0.6 : 1 }}>
        <Rows items={ITEMS} q={shownQ} />
      </div>
    </>
  );
}
```
How to measure (do it yourself; results depend on your machine): (1) run a production build (`npm run build && npm run preview`); (2) in the Chrome Performance panel enable 4×–6× CPU throttling, record while typing quickly, then compare the duration of the keystroke ("blocking") work with the box ticked and unticked — React's Performance Tracks show the deferred render in the *transition* lane; (3) in the React DevTools Profiler (profiling build) compare commit durations. Expect the input to stay responsive with `useDeferredValue` while the list catches up; without it each keystroke waits for the whole list render.

**19. `useMediaQuery`**
```tsx
import { useCallback, useSyncExternalStore } from 'react';

export function useMediaQuery(query: string): boolean {
  const subscribe = useCallback((cb: () => void) => {
    const mql = window.matchMedia(query);
    mql.addEventListener('change', cb);
    return () => mql.removeEventListener('change', cb);
  }, [query]);                                              // stable unless the query changes
  return useSyncExternalStore(subscribe, () => window.matchMedia(query).matches, () => false);
}
```
(`getSnapshot` returns a boolean, a primitive, so returning a "new" value each call is safe.)

**20. Tests** — RTL + Vitest tests for the `Todos` component from exercises 6 & 7 (`src/Todos.test.tsx`; setup as in [§3.15](#315-testing-vitest--react-testing-library)).
```tsx
import { render, screen, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { describe, expect, it } from 'vitest';
import { Todos } from './Todos';

async function addTodo(user: ReturnType<typeof userEvent.setup>, text: string) {
  await user.type(screen.getByRole('textbox', { name: /new todo/i }), text);
  await user.click(screen.getByRole('button', { name: /^add$/i }));
}

describe('Todos', () => {
  it('shows the empty state when there are no todos', () => {
    render(<Todos />);
    expect(screen.getByText('No items')).toBeInTheDocument();
    expect(screen.getByText('0 left')).toBeInTheDocument();
  });

  it('adds a todo and clears the input', async () => {
    const user = userEvent.setup();
    render(<Todos />);
    await addTodo(user, 'Buy milk');

    expect(screen.getByRole('checkbox', { name: /buy milk/i })).not.toBeChecked();
    expect(screen.getByRole('textbox', { name: /new todo/i })).toHaveValue('');
    expect(screen.getByText('1 left')).toBeInTheDocument();
  });

  it('ignores blank input', async () => {
    const user = userEvent.setup();
    render(<Todos />);
    await addTodo(user, '   ');
    expect(screen.getByText('No items')).toBeInTheDocument();
  });

  it('toggles a todo', async () => {
    const user = userEvent.setup();
    render(<Todos />);
    await addTodo(user, 'Write tests');
    await user.click(screen.getByRole('checkbox', { name: /write tests/i }));

    expect(screen.getByRole('checkbox', { name: /write tests/i })).toBeChecked();
    expect(screen.getByText('0 left')).toBeInTheDocument();
  });

  it('filters by status', async () => {
    const user = userEvent.setup();
    render(<Todos initial={[
      { id: '1', text: 'Done task', done: true },
      { id: '2', text: 'Open task', done: false },
    ]} />);

    await user.click(screen.getByRole('button', { name: 'active' }));
    expect(screen.getByRole('button', { name: 'active' })).toHaveAttribute('aria-pressed', 'true');
    const list = screen.getByRole('list');
    expect(within(list).getByText('Open task')).toBeInTheDocument();
    expect(within(list).queryByText('Done task')).not.toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'done' }));
    expect(screen.getByText('Done task')).toBeInTheDocument();
    expect(screen.queryByText('Open task')).not.toBeInTheDocument();
  });

  it('deletes a todo and returns to the empty state', async () => {
    const user = userEvent.setup();
    render(<Todos />);
    await addTodo(user, 'Temporary');
    await user.click(screen.getByRole('button', { name: /delete temporary/i }));
    expect(screen.queryByText('Temporary')).not.toBeInTheDocument();
    expect(screen.getByText('No items')).toBeInTheDocument();
  });
});
```
Notice that every query goes through roles and accessible names — the tests pushed us to label the input and the delete buttons.

**21. Virtualize** — 50,000 rows, with a live count of how many row elements actually exist.
```tsx
import { useEffect, useRef, useState } from 'react';
import { useVirtualizer } from '@tanstack/react-virtual';

const ROWS = Array.from({ length: 50_000 }, (_, i) => `Row #${i + 1}`);

export function VirtualTable() {
  const parentRef = useRef<HTMLDivElement>(null);
  const [domRows, setDomRows] = useState(0);
  const virt = useVirtualizer({
    count: ROWS.length,
    getScrollElement: () => parentRef.current,
    estimateSize: () => 36,                                 // px per row (estimate; measured if you pass measureElement)
    overscan: 8,                                            // extra rows above/below the viewport
  });
  const items = virt.getVirtualItems();

  useEffect(() => {                                         // measure, don't guess: count rendered rows
    setDomRows(parentRef.current?.querySelectorAll('[data-index]').length ?? 0);
  }, [items]);

  return (
    <>
      <p>{ROWS.length.toLocaleString()} rows of data, {domRows} row elements in the DOM</p>
      <div ref={parentRef} style={{ height: 400, overflow: 'auto' }}>
        <div style={{ height: virt.getTotalSize(), position: 'relative' }}>
          {items.map(v => (
            <div
              key={v.key}
              data-index={v.index}
              style={{ position: 'absolute', top: 0, left: 0, width: '100%', height: v.size, transform: `translateY(${v.start}px)` }}
            >
              {ROWS[v.index]}
            </div>
          ))}
        </div>
      </div>
    </>
  );
}
```
Why the DOM stays small: the virtualizer renders only the rows that intersect the 400 px viewport plus `overscan` rows on each side; a tall spacer `div` (`getTotalSize()`) keeps the scrollbar honest. Measure it yourself — the counter above, or `document.querySelectorAll('[data-index]').length` in the console while scrolling. With these settings it should stay at a few dozen elements however far you scroll, instead of 50,000.

**22. Code review** — the problems, then a rewrite.

1. The fetch effect has no dependency array, so it runs after *every* render; and it sets state, which causes another render. That is an endless request loop.
2. There is no cleanup, so a slow response for an old `category` can overwrite a newer one (a race).
3. There is no `r.ok` check and no error state; a failed request leaves the user with an empty page.
4. There is no loading state.
5. `filtered` is derived data stored in state and kept "in sync" by an effect: an extra render and a second source of truth.
6. `filtered.sort(...)` mutates an array that is React state.
7. `{sorted.length && …}` renders a literal `0` when the list is empty, and there is no proper empty state.
8. `key={i}` on a list that is filtered and sorted: row state would attach to the wrong product.
9. A clickable `<div>` cannot be reached or activated with the keyboard; the search input has no label.
10. `addToCart` is an invisible global dependency, and `category` goes into the URL without encoding.

```tsx
import { useEffect, useId, useState } from 'react';

type Product = { id: string; name: string; price: number };
type Status =
  | { kind: 'loading' }
  | { kind: 'error'; message: string }
  | { kind: 'ready'; products: Product[] };

export function ProductList({ category, onAdd }: { category: string; onAdd: (product: Product) => void }) {
  const [status, setStatus] = useState<Status>({ kind: 'loading' });
  const [query, setQuery] = useState('');
  const searchId = useId();

  useEffect(() => {
    const controller = new AbortController();
    setStatus({ kind: 'loading' });
    fetch(`/api/products?c=${encodeURIComponent(category)}`, { signal: controller.signal })
      .then(r => {
        if (!r.ok) throw new Error(`HTTP ${r.status}`);
        return r.json() as Promise<Product[]>;              // validate with a schema in a real app
      })
      .then(products => setStatus({ kind: 'ready', products }))
      .catch((e: unknown) => {
        if (e instanceof DOMException && e.name === 'AbortError') return;
        setStatus({ kind: 'error', message: e instanceof Error ? e.message : 'Unknown error' });
      });
    return () => controller.abort();                        // category changed or unmounted
  }, [category]);                                           // runs when category changes, not on every render

  if (status.kind === 'loading') return <p>Loading…</p>;
  if (status.kind === 'error') return <p role="alert">Could not load products: {status.message}</p>;

  // Derived during render: no extra state, no effect, and toSorted does not mutate state
  const visible = status.products
    .filter(p => p.name.toLowerCase().includes(query.toLowerCase()))
    .toSorted((a, b) => a.price - b.price);

  return (
    <div>
      <label htmlFor={searchId}>Search products</label>
      <input id={searchId} type="search" value={query} onChange={e => setQuery(e.target.value)} />
      {visible.length === 0 ? (
        <p>No products match.</p>
      ) : (
        <ul>
          {visible.map(p => (
            <li key={p.id}>
              {p.name} <button onClick={() => onAdd(p)}>Add {p.name} to cart</button>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
```
In a real project the effect would be replaced by `useQuery` ([§2.12](#212-fetching-data)), which removes problems 1–4 in one step. (`toSorted` needs `"lib": ["ES2023", …]` in `tsconfig.json`.)

**23. The input that loses focus** — `Field` is declared inside `Form`, so each render of `Form` creates a *new function*. React identifies a component by its type; a new function is a new type, so React unmounts the old `<input>` and mounts a new DOM node, and focus is gone. With React Testing Library, typing "Ada" into the buggy version leaves the value at "A".
```tsx
import { useState } from 'react';

// Defined once, at module level. What it needs arrives as props.
function Field({ value, onChange }: { value: string; onChange: (value: string) => void }) {
  return <input aria-label="Name" value={value} onChange={e => onChange(e.target.value)} />;
}

export function Form() {
  const [name, setName] = useState('');
  return <form><Field value={name} onChange={setName} /></form>;
}
```

**24. The effect that never rests** — `options` is created during render, so it is a different object every time (guide 04, "Values, references and mutation"). React compares dependencies with `Object.is`, sees a change, and re-runs the effect: disconnect, connect.
```tsx
import { useEffect } from 'react';

declare function connect(options: { serverUrl: string; roomId: string }): { disconnect(): void };

export function ChatRoom({ roomId, serverUrl }: { roomId: string; serverUrl: string }) {
  useEffect(() => {
    const connection = connect({ serverUrl, roomId });      // build the object inside the effect
    return () => connection.disconnect();
  }, [serverUrl, roomId]);                                  // primitives: change only when the value changes
  return <h1>Room {roomId}</h1>;
}
```
The same reasoning applies to functions and arrays in a dependency list: move them inside the effect, move them outside the component, or depend on the primitive values they are built from.

**25. State design review** — `selected` was a *copy* of a message, so updating `messages` left the copy stale; `count` and `isEmpty` were derived values that had to be kept in sync by hand. Store the minimum (the list and an ID) and derive the rest.
```tsx
import { useState } from 'react';

type Message = { id: string; subject: string; body: string };

export function Inbox({ initial }: { initial: Message[] }) {
  const [messages, setMessages] = useState(initial);
  const [selectedId, setSelectedId] = useState<string | null>(null);   // store the id, not the object

  const selected = messages.find(m => m.id === selectedId) ?? null;    // derived: always current
  const count = messages.length;                                        // derived

  const markRead = (id: string) =>
    setMessages(list => list.map(m => (m.id === id ? { ...m, subject: m.subject.replace(/^\[new\] /, '') } : m)));

  return (
    <>
      <p>{count === 0 ? 'Inbox empty' : `${count} messages`}</p>
      <ul>
        {messages.map(m => (
          <li key={m.id}>
            <button aria-pressed={m.id === selectedId} onClick={() => { setSelectedId(m.id); markRead(m.id); }}>
              {m.subject}
            </button>
          </li>
        ))}
      </ul>
      {selected && <article><h2>{selected.subject}</h2><p>{selected.body}</p></article>}
    </>
  );
}
```
Four pieces of state became two, and the stale-detail bug is no longer possible to write.

**26. Write the failing test first** — the component takes a `keyBy` prop here so that one file can show both the bug and the fix.
```tsx
// ShoppingList.tsx
import { useState } from 'react';

type Item = { id: string; name: string };
const START: Item[] = [{ id: 'a', name: 'Apples' }, { id: 'b', name: 'Bread' }];

function Row({ item, onDelete }: { item: Item; onDelete: () => void }) {
  return (
    <li>
      {item.name}
      <input aria-label={`Note for ${item.name}`} defaultValue="" />   {/* uncontrolled: the DOM holds the text */}
      <button onClick={onDelete}>Delete {item.name}</button>
    </li>
  );
}

export function ShoppingList({ keyBy }: { keyBy: 'index' | 'id' }) {
  const [items, setItems] = useState(START);
  return (
    <ul>
      {items.map((item, index) => (
        <Row
          key={keyBy === 'index' ? index : item.id}
          item={item}
          onDelete={() => setItems(list => list.filter(x => x.id !== item.id))}
        />
      ))}
    </ul>
  );
}
```
```tsx
// ShoppingList.test.tsx
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { expect, it } from 'vitest';
import { ShoppingList } from './ShoppingList';

async function typeNoteThenDeleteApples(keyBy: 'index' | 'id') {
  const user = userEvent.setup();
  render(<ShoppingList keyBy={keyBy} />);
  await user.type(screen.getByLabelText('Note for Apples'), 'green ones');
  await user.click(screen.getByRole('button', { name: 'Delete Apples' }));
  return screen.getByLabelText('Note for Bread');
}

it('index keys: the deleted row\'s text jumps to the next row (the bug)', async () => {
  const breadNote = await typeNoteThenDeleteApples('index');
  expect(breadNote).toHaveValue('green ones');          // wrong: this text was typed for Apples
});

it('id keys: each row keeps its own text', async () => {
  const breadNote = await typeNoteThenDeleteApples('id');
  expect(breadNote).toHaveValue('');
});
```
Both tests pass as written: the first documents the bug, the second proves the fix. Why it happens: with index keys, "the row at position 0" survives the delete. React keeps its DOM node, including the text in the uncontrolled input, and only changes the label from Apples to Bread. With ID keys, React removes the Apples row and its input, and the Bread row keeps its own. In a real fix you would delete the `keyBy` prop, always use `item.id`, and keep the second test.

---

# 12. One-page cheat sheet

## Hooks

| Hook | Purpose | Signature | Common pitfall |
|---|---|---|---|
| `useState` | Local state | `const [v, setV] = useState<T>(init \| () => init)` | Mutating state; reading right after set; not using updater when depending on previous |
| `useReducer` | Complex state transitions | `const [s, dispatch] = useReducer(reducer, init)` | Impure reducer (random/time/fetch) |
| `useEffect` | Sync with external system (usually after paint) | `useEffect(() => { …; return cleanup }, [deps])` | Wrong/missing deps; no cleanup; using it for derived data/events |
| `useLayoutEffect` | Measure/position before paint | same as above | Blocks paint; SSR irrelevant |
| `useInsertionEffect` | Inject CSS (library authors) | same | Using it in app code |
| `useRef` | DOM handle / mutable box | `useRef<T>(init)` | Reading/writing `.current` during render; expecting re-render |
| `useContext` | Read context | `useContext(Ctx)` | Provider value identity changes re-render all consumers |
| `use` 🆕 | Read promise/context in render | `use(promiseOrContext)` | Creating the promise during render; calling in try/catch |
| `useMemo` | Cache a value | `useMemo(() => v, [deps])` | Premature use; wrong deps |
| `useCallback` | Cache a function | `useCallback(fn, [deps])` | Useless without `memo`/dep use |
| `useImperativeHandle` | Expose limited ref API | `useImperativeHandle(ref, () => api, [deps])` | Overusing imperative APIs |
| `useId` | Stable unique ID | `const id = useId()` | Using as list key |
| `useTransition` | Mark updates non-urgent | `[isPending, startTransition] = useTransition()` | Wrapping controlled-input state |
| `useDeferredValue` | Lagging copy of a value | `useDeferredValue(v, initial?)` | No benefit if child isn't memoised/skippable |
| `useSyncExternalStore` | Subscribe to external store | `useSyncExternalStore(subscribe, getSnapshot, getServerSnapshot?)` | `getSnapshot` returning new object each call |
| `useActionState` 🆕 | Form/Action state | `[state, action, isPending] = useActionState(fn, init)` | Forgetting `prevState` is first arg |
| `useFormStatus` 🆕 (`react-dom`) | Read parent form status | `{ pending, data, method, action }` | Calling in same component as `<form>` |
| `useOptimistic` 🆕 | Optimistic UI | `[opt, addOpt] = useOptimistic(state, reducer?)` | Calling outside an Action/transition |
| `useEffectEvent` 🆕 | Non-reactive logic in effects | `const ev = useEffectEvent(fn)` | Passing it down or putting it in deps |
| `useDebugValue` | Label custom hooks in DevTools | `useDebugValue(value)` | Rarely needed |

## Other APIs

| API | Use |
|---|---|
| `memo(C)` | Skip re-render if props shallow-equal |
| `lazy(() => import())` + `<Suspense>` | Code splitting + fallback |
| `createPortal(node, dom)` | Render elsewhere in the DOM |
| `<StrictMode>` | Dev checks |
| `<Profiler>` | Measure render cost |
| `<Activity mode>` 🆕 | Hide while preserving state; pre-render |
| `<ViewTransition>` + `addTransitionType` 🆕 | Animate Transitions with the View Transition API |
| `<Fragment ref>` 🆕 | Observe/focus/measure a group of children |
| `use(browser())` 🆕 (`react-dom`) | Browser-only subtree (suspends on the server) |
| `requestFormReset(form)` (`react-dom`) | Reset a form manually from an Action |
| `startTransition(fn)` | Non-urgent update without hook |
| `flushSync(fn)` | Force synchronous update (rare) |
| `createRoot` / `hydrateRoot` | Client entry points |
| `'use client'` / `'use server'` | RSC boundaries / Server Functions |

## Rules to tattoo on your brain

1. UI = f(state); render must be **pure**.
2. State is a **snapshot**; update with **new** objects/arrays; use **updater** functions.
3. **Keys**: stable IDs; changing a key resets state.
4. **Hooks**: top level, same order, only in components/custom hooks.
5. Effects are for **synchronising with outside**, with cleanup; everything else → render or handlers.
6. Derive, don't duplicate: **no state you can compute**.
7. Lift state **only as high as needed**; colocate; compose before context.
8. Server state → **query library/loader**; client state → hooks/Zustand; URL state → router.
9. Measure before optimising; the **Compiler** handles most memoisation.
10. Accessible HTML first: `button`, `label`, `alt`, keyboard.

---

*End of guide. Next steps: follow the [practice path](#89-practice-path-what-to-build-next). Build the mini project, rebuild it with TanStack Query and React Router, then build it once more with the Next.js App Router to feel the Server Component model. When something in React confuses you, go back to [`04-javascript-modern-syntax.md`](./04-javascript-modern-syntax.md) (closures, references, the event loop) or [`05-typescript-guide.md`](./05-typescript-guide.md) (unions, narrowing, generics): the explanation is usually one layer down.*
