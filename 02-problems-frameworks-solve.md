# The Problems Frameworks Solve, and Can We Do Without Them?

> Prerequisite: [01-why-javascript-and-frameworks.md](./01-why-javascript-and-frameworks.md)
> Runnable companion: [02-mini-framework.html](./02-mini-framework.html), which you open directly in a browser.

**Short answer: yes, you can build anything without a framework.**
Frameworks are written in plain JavaScript, so anything they do, you can do by hand.
The real question is **how much work it takes, and when that work stops being worth it.**

---

## Table of Contents

- [Part 1: The Problems Frameworks Solve](#part-1-the-problems-frameworks-solve)
  1. [Keeping the screen in sync with the data](#problem-1-keeping-the-screen-in-sync-with-the-data)
  2. [Updating the DOM efficiently](#problem-2-updating-the-dom-efficiently)
  3. [Reusable components](#problem-3-reusable-components)
  4. [Knowing who changed what (data flow)](#problem-4-knowing-who-changed-what-data-flow)
  5. [Navigation in a single-page app](#problem-5-navigation-in-a-single-page-app)
  6. [Security (XSS)](#problem-6-security-xss)
  7. [Memory leaks and lifecycle](#problem-7-memory-leaks-and-lifecycle)
  8. [Large teams and consistency](#problem-8-large-teams-and-consistency)
  9. [Speed of building](#problem-9-speed-of-building)
- [Part 2: Can We Do Without It?](#part-2-can-we-do-without-it)
- [Part 3: When to Use Which](#part-3-when-to-use-which)
- [A Note on JavaScript Itself](#a-note-on-javascript-itself)
- [Summary](#summary)
- [Exercises](#exercises)

---

# Part 1: The Problems Frameworks Solve

For each problem: **what it is → how you'd handle it without a framework → why that hurts → what the framework does instead.**

---

## Problem 1: Keeping the Screen in Sync with the Data

### The problem
Your app has data (**state**). The screen shows that data in many places. Every time the data changes, **every** place that shows it has to update correctly.

### Without a framework

```js
function addToCart(product) {
  cart.push(product);

  // Update every place the cart is shown, by hand:
  document.querySelector('#cart-count').textContent = cart.length;
  document.querySelector('#cart-total').textContent = '$' + total(cart);
  document.querySelector('#checkout-btn').disabled = cart.length === 0;
  document.querySelector('#empty-cart-msg').hidden = cart.length > 0;
  document.querySelector('#header-badge').textContent = cart.length;
  renderCartItem(product);
}

// removeFromCart(), changeQuantity(), applyCoupon(), clearCart()...
// each one has to repeat the right subset of these updates.
```

### Why it hurts

- Every **action** has to know about every **place on screen**.
  5 actions × 6 display spots ≈ **30 connections** to keep correct.
- Add a new display spot, such as a mini-cart in the footer, and you have to find and edit **every** action.
- Forget one and the screen shows something false (cart says 3, header says 2).
- The data lives in **two places**: your JS variables **and** the DOM. Keeping two copies of the truth in step is a classic source of bugs.

```
            count   total   checkout-btn   empty-msg   badge   list
add           ✔       ✔          ✔             ✔         ✔       ✔
remove        ✔       ✔          ✔             ✔         ✔       ✔
quantity              ✔                                          ✔
coupon                ✔
clear         ✔       ✔          ✔             ✔         ✔       ✔
```

### What the framework does

You write **one description** of the screen for *any* state. When state changes, the framework works out the screen again and updates the DOM for you.

```jsx
<span id="header-badge">{cart.length}</span>
<button disabled={cart.length === 0}>Checkout</button>
```

Actions only change data. **N × M connections become N + M.**

> ⭐ **This is the main problem frameworks solve.** Most of the others follow from it.

---

## Problem 2: Updating the DOM Efficiently

### The problem
The simple fix for Problem 1 is to **redraw everything whenever anything changes**:

```js
function render() {
  app.innerHTML = `
    <ul>${todos.map(t => `<li>${t.text}</li>`).join('')}</ul>
    <input id="search" value="${query}">`;
}
```

### Why it hurts

This goes wrong in practice, and the reasons are worth knowing well:

1. **You lose focus and cursor position.**
   If the user is typing in `#search` and `render()` runs on every keystroke, the input element is **destroyed and recreated**. The cursor jumps out after each letter, so typing stops working.
2. **Scroll position, text selection, and open dropdowns reset**, because they all belonged to the elements you just destroyed.
3. **CSS animations restart** for the same reason.
4. **Event listeners are lost**, since they were attached to the old elements.
5. **It's slow.** Rebuilding 5,000 table rows because one cell changed makes the browser recreate and re-lay out all of them.

> 🧪 You can see this for yourself in [02-mini-framework.html](./02-mini-framework.html): type in the **"Filter (broken)"** box.

### What the framework does

It compares the old UI with the new one and changes **only what differs**:

| Framework | Technique |
|---|---|
| React, Preact, Vue | **Virtual DOM diffing** (reconciliation) |
| Svelte | **Compiler** generates exact update code at build time |
| SolidJS, Angular Signals, Vue refs | **Fine-grained reactivity**: each DOM node subscribes to exactly the values it uses |

Either way, the input you're typing in is **never recreated**, so focus, cursor, and scroll stay put.

### The key insight

| Approach | Easy to write and correct? | Smooth user experience? |
|---|---|---|
| "Redraw everything" (`innerHTML`) | ✅ Yes | ❌ No (focus loss, slow) |
| "Update by hand" (`querySelector` + patch) | ❌ No (error-prone, N × M) | ✅ Yes |
| **Framework** | ✅ Yes | ✅ Yes |

> Frameworks give you both: **you write code as if everything is redrawn, and only the changes are applied.**

---

## Problem 3: Reusable Components

### The problem
You need the same UI piece (a date picker, modal, card, dropdown) in 40 places, each with slightly different data.

### Without a framework
You copy HTML, CSS, and JS around, or write functions that return HTML strings:

```js
function Card(title, body) {
  return `<div class="card"><h3>${title}</h3><p>${body}</p></div>`;
}
```

### Why it hurts

| Missing piece | Consequence |
|---|---|
| **Behavior** | A string has no behavior of its own. Click handlers have to be wired up separately after it's inserted. |
| **Private state** | Each dropdown can't easily remember whether it's open. |
| **Scoped CSS** | `.card` styles are global and can clash with another team's `.card`. |
| **Cleanup** | When a card is removed, its timers and listeners keep running (memory leaks). |

### What the framework does

A **component** bundles **markup + logic + private state + styles + lifecycle** (setup and cleanup) into one unit you can use like an HTML tag:

```jsx
<Card title="Hi" body="Welcome" />
<Dropdown options={countries} onSelect={setCountry} />
```

---

## Problem 4: Knowing Who Changed What (Data Flow)

### The problem
In a big app, many parts read and write shared data.

### Without a framework
Any function anywhere can do `user.name = 'x'` or `$('#price').text(...)`.
When the price shows wrong, **which of the 200 handlers caused it?**

### What the framework does

- Enforces **one-way data flow**: data passes **down** (parent → child via props), and changes go **up** (child calls a function the parent gave it).
- State tools such as **Redux, Zustand, Pinia, NgRx, and Signals** put changes in **one traceable place**.
- **Devtools** let you see and even replay every state change step by step ("time-travel debugging").

```
        ┌──────────── State ────────────┐
        │                               │
        ▼  (data flows down as props)   │ (changes go up via actions)
     Parent ──────► Child ──────► Grandchild
```

---

## Problem 5: Navigation in a Single-Page App

### The problem
In a single-page app, "going to another page" is really JavaScript swapping out content. By default:

- the **URL doesn't change**, so you can't bookmark or share the view
- the browser's **Back button** leaves your app entirely
- **refreshing** the page sends you back to the start

### Without a framework
You handle all of this by hand:

- `history.pushState()` to change the URL
- listening for the `popstate` event (Back/Forward)
- matching URL patterns like `/users/:id` and extracting parameters
- 404 pages
- protecting pages behind login
- lazy-loading code per page
- restoring scroll positions

### What the framework does
A **router** (React Router, Vue Router, the Angular Router, or file-based routing in Next.js / Nuxt / SvelteKit) handles all of the above.

---

## Problem 6: Security (XSS)

### The problem
Putting user input into `innerHTML` lets attackers run scripts:

```js
li.innerHTML = `<span>${comment}</span>`;

// If a user submits this comment:
//   <img src=x onerror="steal(document.cookie)">
// it runs in every visitor's browser. That's an XSS attack.
```

### Without a framework
You have to remember to **escape every interpolation, every time**. Forgetting once is enough for an attack.

### What the framework does

- `{comment}` in JSX and `{{ comment }}` in Vue or Angular are **escaped automatically**.
- To insert raw HTML you have to opt in explicitly, and the names are a deliberate warning:
  - React: `dangerouslySetInnerHTML`
  - Vue: `v-html`
  - Angular: `[innerHTML]` (still sanitized by default)

---

## Problem 7: Memory Leaks and Lifecycle

### The problem
When UI is removed, everything it set up has to be torn down:

- timers (`setInterval`)
- event listeners on `window` / `document`
- WebSocket or server subscriptions
- observers (`IntersectionObserver`, `ResizeObserver`)

### Without a framework
You track every resource and remember to release it. In a single-page app **the page never reloads**, so leaks build up for hours and the tab gets slower and slower.

```js
// Easy to write...
setInterval(updateClock, 1000);
window.addEventListener('resize', relayout);

// ...easy to forget when the widget is removed:
clearInterval(id);
window.removeEventListener('resize', relayout);
```

### What the framework does
**Lifecycle hooks** run cleanup automatically when a component is removed:

| Framework | Cleanup hook |
|---|---|
| React | `useEffect(() => { ...; return () => cleanup(); })` |
| Vue | `onUnmounted()` |
| Angular | `ngOnDestroy()` |
| Svelte | `onDestroy()` |

---

## Problem 8: Large Teams and Consistency

### The problem
With 30 developers, each one has their own way of building UI, storing state, and wiring events.

### What the framework does

- **Shared conventions**: one way to make a component, fetch data, handle a form
- **Shared vocabulary**: "make it a component, pass it as a prop, lift the state up"
- **A hiring pool** that already knows it
- **Documentation**, tutorials, and Stack Overflow answers
- **Testing tools and devtools**
- **An ecosystem** of ready-made parts: tables, forms, charts, date pickers, UI kits

> This is an **organizational** benefit as much as a technical one, and it's a big reason companies use frameworks.

---

## Problem 9: Speed of Building

Each of these is already solved in a framework's ecosystem:

- routing
- forms with validation
- data fetching with caching, loading states, and error states
- animations and transitions
- accessibility-tested widgets (menus, dialogs, comboboxes)
- server-side rendering and SEO

Without a framework, you build or wire up each piece yourself.

---

# Part 2: Can We Do Without It?

**Yes, at three levels.**

## Level 1: No JavaScript at All

Modern HTML does more than most people realize:

| Need | Built-in HTML |
|---|---|
| Accordion / expand | `<details><summary>` |
| Modal dialog | `<dialog>` |
| Tooltip / popup menu | `popover` attribute |
| Form validation | `required`, `type="email"`, `pattern`, `min` / `max` |
| Date / color picker | `<input type="date">`, `<input type="color">` |
| Autocomplete list | `<datalist>` |
| Lazy-loading images | `loading="lazy"` |
| Hover, transitions, animations | CSS |

```html
<details>
  <summary>What is a framework?</summary>
  <p>A structure that calls your code and manages the UI for you.</p>
</details>

<input type="email" required placeholder="you@example.com">
```

For **blogs, documentation, and marketing pages**, this together with server-rendered HTML is often **the best** choice: fastest to load, most accessible, and nothing to break.

---

## Level 2: Plain JavaScript

For pages with **a few interactive parts** (a search filter, an image slider, a "like" button), plain JS is perfectly fine and often better than a framework.

Modern browser APIs made jQuery mostly unnecessary:

| Need | Plain JS |
|---|---|
| Select elements | `document.querySelector()`, `querySelectorAll()` |
| Network requests | `fetch()` |
| Classes | `el.classList.add / remove / toggle` |
| Events | `el.addEventListener()` |
| Store data locally | `localStorage` |
| Reusable custom elements | **Web Components** (`customElements.define`) |

---

## Level 3: Build a Small "Framework" Yourself (try this to learn)

This is the clearest way to see that **frameworks aren't magic**.
The full runnable version is in [02-mini-framework.html](./02-mini-framework.html). Here are the core ideas in about 40 lines:

```html
<div id="app"></div>
<script>
// 1. A store: one place for state, which notifies listeners on every change
function createStore(initial) {
  let state = initial;
  const listeners = new Set();
  return {
    get: () => state,
    set(update) {
      state = { ...state, ...update };
      listeners.forEach(fn => fn(state));
    },
    subscribe(fn) { listeners.add(fn); return () => listeners.delete(fn); }
  };
}

// 2. Escaping: protection against XSS
const esc = s => String(s).replace(/[&<>"']/g, c =>
  ({ '&':'&amp;', '<':'&lt;', '>':'&gt;', '"':'&quot;', "'":'&#39;' }[c]));

// 3. A view: UI = f(state), written as a pure function
function view({ todos }) {
  const left = todos.filter(t => !t.done).length;
  return `
    ${todos.length === 0 ? '<p>Nothing to do!</p>' : ''}
    <ul>
      ${todos.map(t => `
        <li data-id="${t.id}" class="${t.done ? 'completed' : ''}">
          <input type="checkbox" class="toggle" ${t.done ? 'checked' : ''}>
          ${esc(t.text)}
          <button class="delete">x</button>
        </li>`).join('')}
    </ul>
    <span>${left} items left</span>`;
}

// 4. Render whenever state changes
const store = createStore({ todos: [] });
const app = document.getElementById('app');
store.subscribe(s => {
  app.innerHTML = view(s);
  document.title = `(${s.todos.filter(t => !t.done).length}) Todos`;
});

// 5. Event delegation: one listener on the parent survives every re-render
app.addEventListener('click', e => {
  const li = e.target.closest('li');
  if (!li) return;
  const id = Number(li.dataset.id);
  const { todos } = store.get();
  if (e.target.matches('.toggle'))
    store.set({ todos: todos.map(t => t.id === id ? { ...t, done: !t.done } : t) });
  if (e.target.matches('.delete'))
    store.set({ todos: todos.filter(t => t.id !== id) });
});

// Actions only change state; the UI follows automatically
store.set({ todos: [{ id: 1, text: 'Learn the DOM', done: false }] });
</script>
```

### What each piece corresponds to in real frameworks

| Our mini-framework | Real-world equivalent |
|---|---|
| `createStore` + `subscribe` | Redux store, Zustand, Pinia, Signals |
| `store.set(...)` | `setState`, `dispatch`, `signal.set()` |
| `view(state)` returning a description of the UI | A React component, Vue template, Svelte component |
| `esc()` | Automatic escaping in JSX and templates |
| Event delegation on `#app` | React attaches its event listeners at the root in much the same way |
| Immutable updates (`{ ...t, done: !t.done }`) | The React / Redux immutability pattern |

This already solves:
- ✅ **Problem 1**: one view function, no N × M updates
- ✅ **Problem 4**: all changes go through `store.set`
- ✅ **Problem 6**: `esc()`

It has the same structure as React and Redux, just smaller.

### Where it breaks down

Now try to grow it:

| You try to... | What goes wrong | The fix you'd need | ...which is |
|---|---|---|---|
| Add a text input inside `#app` | Every keystroke → `innerHTML` → input destroyed → **focus is lost after each letter** | Compare old and new UI and patch only differences | **A virtual DOM** (React) |
| Show 5,000 rows | Every toggle rebuilds all rows, and the page lags | Match list items across renders by `id` | **Keyed reconciliation** (React's `key` prop) |
| Make reusable widgets with their own state | No private state, no cleanup | Component system with lifecycle | **Vue / React components** |
| Add pages with real URLs | Back button and bookmarks break | History API wrapper with route matching | **A router** |
| Onboard five teammates | Nobody knows your homemade framework | Documentation, conventions, hiring | **An established framework** |

> **Every serious "no framework" app ends up growing its own framework**, usually a less tested one.
> Frameworks are what you get when thousands of developers solve the same problems once, together.

### The middle ground: small, focused libraries

| Library | What it does |
|---|---|
| **lit-html / Lit** | Efficient templates on top of standard **Web Components** |
| **Alpine.js** | Sprinkle reactivity into server-rendered HTML (`x-data`, `x-show`) |
| **htmx** | The server returns HTML fragments and you swap them in, with almost no JS |
| **Preact** | A 3 KB React alternative with the same API |

---

# Part 3: When to Use Which

| Situation | Recommendation | Why |
|---|---|---|
| Blog, docs, landing page | **HTML + CSS** (maybe a static site generator) | No state to sync; speed and SEO matter most |
| Server-rendered site with a few interactive parts | **Plain JS**, Alpine, or htmx | A few parts don't justify a framework's size and complexity |
| Small widget embedded in someone else's page | **Plain JS** or Web Components / Preact | Must be tiny and must not conflict with the host page |
| Interactive app: dashboards, editors, chat, email, admin panels | **Framework** | Lots of shared state, many screens, high UI complexity |
| Large team, long-lived product | **Framework** | Conventions, hiring, ecosystem, maintainability |
| App that also needs SEO and a fast first load | **Meta-framework** (Next.js, Nuxt, SvelteKit) | Server rendering plus client interactivity |
| **Learning** | **Plain JS first, then a framework** | You'll understand what the framework does for you, and debug it when it fails |

### A quick decision guide

```
Does the page need to react to the user without reloading?
├── No  → HTML + CSS (server-rendered or static)
└── Yes → Is it a few isolated interactive parts?
          ├── Yes → Plain JS / Alpine / htmx
          └── No  → Lots of shared state, many screens, a team?
                    ├── Yes → Framework (add a meta-framework if SEO matters)
                    └── Unsure → Start simple; move to a framework when you
                                 catch yourself writing a router, a diffing
                                 algorithm, or a component system
```

---

## A Note on JavaScript Itself

**Can you do without JavaScript?**

- For **documents**: often yes (Level 1 above).
- For **applications**: no. Anything that has to react instantly, remember things on the client, or update without a reload (live chat, maps, drag-and-drop, editors, games) needs JavaScript.

JavaScript is the **only programming language browsers run natively**. WebAssembly lets you run C, C++, Rust, Go, and others in the browser, but it still relies on JS to touch the DOM.

---

## Summary

> **Frameworks mainly solve one problem: keeping a complex UI correctly and efficiently in sync with changing data.**
> Reusable components, predictable data flow, routing, security, cleanup, and team consistency come along with that.
>
> **You can do without them**, and for simple sites you *should*.
> But as an app grows, a no-framework codebase gradually turns into a homemade framework.
> The skill to build is knowing which side of that line your project is on.

| # | Problem | Without a framework | With a framework |
|---|---|---|---|
| 1 | State ↔ UI sync | Manual updates in every action | UI = f(state), automatic |
| 2 | Efficient DOM updates | Full redraw (breaks focus) or hand-patching | Diffing / fine-grained reactivity |
| 3 | Reusable components | HTML strings, global CSS, no cleanup | Components with state, styles, lifecycle |
| 4 | Data flow | Anything changes anything | One-way flow, stores, devtools |
| 5 | Navigation | Hand-written History API code | Router |
| 6 | Security (XSS) | Remember to escape every time | Auto-escaping |
| 7 | Memory leaks | Track and release everything by hand | Lifecycle cleanup hooks |
| 8 | Team consistency | Everyone's own style | Shared conventions and ecosystem |
| 9 | Speed of building | Build every piece | Ecosystem of solved problems |

---

## Exercises

1. **Open [02-mini-framework.html](./02-mini-framework.html)** in a browser. Add, toggle, and delete todos.
2. **Type in the "Filter (broken)" box.** Watch focus get lost after each letter. That's Problem 2 in action.
3. **Type in the "Filter (works)" box.** It lives *outside* the re-rendered area. Why does that fix it, and why isn't it a general solution?
4. **Add a todo containing** `<img src=x onerror=alert('hacked')>`. Nothing happens because of `esc()`. Remove `esc()` temporarily and try again to see XSS happen.
5. **Add a "Clear completed" button** using only `view()` and the event handler. Notice you don't touch any other code.
6. **Stretch goal:** try to fix the broken filter *without* moving it, for example by saving and restoring focus and cursor position around each render. Notice how quickly this becomes framework-like code.
