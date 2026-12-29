# Frontend Feature Evolution: Stage by Stage, Framework by Framework

> Prerequisites: [01-why-javascript-and-frameworks.md](./01-why-javascript-and-frameworks.md), [02-problems-frameworks-solve.md](./02-problems-frameworks-solve.md)

Each stage is broken down into the **features it introduced**. For every feature:

- 🎯 **Solves:** the pain that made someone build it
- ⚙️ **How it works:** what actually happens under the hood
- ⚠️ **Left behind:** the new problem it created (which the *next* stage solves)

---

## Table of Contents

| Stage | Years | What arrived |
|---|---|---|
| [Stage 0: The Static Web](#stage-0-the-static-web-19911995) | 1991–1995 | Hyperlinks, forms, CGI |
| [Stage 1: Early JavaScript and CSS](#stage-1-early-javascript-and-css-19951997) | 1995–1997 | Scripts, inline events, DOM Level 0, CSS |
| [Stage 2: DHTML and the Standard DOM](#stage-2-dhtml-and-the-standard-dom-19972004) | 1997–2004 | DOM Level 1/2, innerHTML, event bubbling |
| [Stage 3: AJAX](#stage-3-ajax-19992006) | 1999–2006 | XMLHttpRequest, JSON, async callbacks |
| [Stage 4: DOM Libraries (Prototype, jQuery)](#stage-4-dom-libraries-20052010) | 2005–2010 | Selector engines, chaining, normalization, plugins, Deferreds, templates |
| [Stage 5: Organizing Code: Modules](#stage-5-organizing-code-module-patterns-20062012) | 2006–2012 | IIFE, namespaces, CommonJS, AMD |
| [Stage 6: MV* Frameworks](#stage-6-mv-frameworks-20102013) | 2010–2013 | Backbone, Knockout, AngularJS, Ember |
| [Stage 7: React and the Declarative Revolution](#stage-7-react-and-the-declarative-revolution-2013present) | 2013–now | JSX, virtual DOM, Flux/Redux, Fiber, Hooks, Server Components, Compiler |
| [Stage 8: Vue](#stage-8-vue-2014present) | 2014–now | Reactive templates, SFCs, Proxy reactivity, Composition API |
| [Stage 9: Angular (2+)](#stage-9-angular-2-2016present) | 2016–now | TypeScript, DI, RxJS, Zone.js, Ivy, Signals, zoneless |
| [Stage 10: The Build Tool Revolution](#stage-10-the-build-tool-revolution-2009present) | 2009–now | npm, bundlers, Babel, TypeScript, ES Modules, Vite, HMR |
| [Stage 11: Compilers and Signals](#stage-11-compilers-and-signals-2016present) | 2016–now | Svelte, SolidJS, signals everywhere |
| [Stage 12: Back to the Server](#stage-12-back-to-the-server-meta-frameworks-2016present) | 2016–now | SSR, hydration, SSG/ISR, islands, resumability, RSC |
| [Stage 13: The Platform Catches Up](#stage-13-the-platform-catches-up-2008present) | 2008–now | querySelector, Promises, fetch, async/await, Web Components, modern CSS |
| [Master Summary Table](#master-summary-table) | | |

---

# Stage 0: The Static Web (1991–1995)

The web was a **document system**. The browser was a document viewer.

### Feature 0.1: Hyperlinks (`<a href>`)

- 🎯 **Solves:** connecting documents across different computers.
- ⚙️ **How it works:**
  1. You click a link.
  2. The browser sends an **HTTP GET** request to the URL.
  3. The server finds a file on disk and returns it.
  4. The browser **discards the current page** and renders the new one.

```
Browser  ── GET /about.html ──►  Server
Browser  ◄── 200 OK + HTML ───   Server (reads file from disk)
```

- ⚠️ **Left behind:** every page is a fixed file. Nothing is personalized or dynamic.

### Feature 0.2: HTML Forms (`<form>`, `<input>`)

- 🎯 **Solves:** sending user input to a server (search, sign-up, orders).
- ⚙️ **How it works:** the browser collects `name=value` pairs from inputs and sends them:
  - `method="GET"` → appended to the URL: `/search?q=shoes`
  - `method="POST"` → sent in the request body

```html
<form action="/search" method="GET">
  <input name="q">
  <button>Search</button>
</form>
```

- ⚠️ **Left behind:** **all** validation happens on the server, which means a full round trip for every mistake.

### Feature 0.3: CGI, Server-Generated Pages (1993)

- 🎯 **Solves:** static files can't show "Hello, Purna" or search results.
- ⚙️ **How it works:** the **Common Gateway Interface** lets a web server run a program (Perl, C, later PHP, ASP, JSP) per request. The program's printed output **is** the HTML.

```perl
#!/usr/bin/perl
print "Content-type: text/html\n\n";
print "<h1>Hello, $name</h1>";
```

- ⚠️ **Left behind:** the page is dynamic **only on the server**. Once it reaches the browser it's frozen. Any change means another full round trip.

---

# Stage 1: Early JavaScript and CSS (1995–1997)

### Feature 1.1: The `<script>` Tag and a Browser-Embedded Language

- 🎯 **Solves:** running logic in the browser so not everything needs the server.
- ⚙️ **How it works:**
  - The browser contains a **JavaScript engine** (interpreter).
  - When the HTML parser hits `<script>`, it **pauses parsing**, runs the script, then continues. That's why scripts in `<head>` used to block the page, and why `defer` / `async` were later added.
  - JS is **single-threaded**: one piece of code runs at a time. User events are queued and handled one by one through the **event loop**.

```
┌─────────────── Event Loop ───────────────┐
│  Call stack runs one task to completion  │
│        ▲                                 │
│        │ next task                       │
│  Task queue: [click, timer, keypress...] │
└──────────────────────────────────────────┘
```

- ⚠️ **Left behind:** a 10-day language with quirks (`==`, global scope, `this`), and no standard for how it touches the page.

### Feature 1.2: Inline Event Handlers (`onclick="..."`)

- 🎯 **Solves:** reacting to user actions without a server.
- ⚙️ **How it works:** the browser compiles the attribute string into a function and calls it when the event fires.

```html
<button onclick="alert('Hi!')">Click</button>
<a href="page.html" onmouseover="this.style.color='red'">Hover me</a>
```

- ⚠️ **Left behind:** behavior mixed into markup, one handler per event per element, everything in global scope.

### Feature 1.3: DOM Level 0 (the "Legacy DOM")

- 🎯 **Solves:** JS needs to reach page elements.
- ⚙️ **How it works:** the browser exposed **only certain collections**: `document.forms`, `document.images`, `document.links`. You couldn't reach a `<p>` or `<div>`.

```js
document.forms[0].email.value;           // read a form field
document.images['logo'].src = 'b.gif';   // image rollover effect
```

- ⚠️ **Left behind:** most of the page was unreachable, and each browser exposed different things.

### Feature 1.4: CSS (1996)

- 🎯 **Solves:** styling was done with presentational HTML (`<font color="red">`, `<center>`, tables for layout), mixing content and design.
- ⚙️ **How it works:** rules with **selectors** match elements; the **cascade** (specificity + order + inheritance) decides which rule wins.
- ⚠️ **Left behind:** browsers implemented CSS inconsistently for years (the IE box model). CSS is also **global**, so every rule can affect every element, which later becomes a scaling problem.

---

# Stage 2: DHTML and the Standard DOM (1997–2004)

"**Dynamic HTML**" = HTML + CSS + JS used together to change pages live (menus, animations, drag and drop).

### Feature 2.1: DOM Level 1 (W3C, 1998): The Full Tree

- 🎯 **Solves:** JS could only reach forms and images; now it can reach **every** node.
- ⚙️ **How it works:** the parser builds a tree of **Node objects**. Each has `parentNode`, `childNodes`, `nextSibling`. You can walk, create, insert, and remove nodes.

```js
const p = document.createElement('p');
p.appendChild(document.createTextNode('Hello'));
document.getElementById('content').appendChild(p);
```

- ⚠️ **Left behind:** verbose code (5 lines to add a paragraph), only `getElementById` / `getElementsByTagName` for finding things, and IE still deviated.

### Feature 2.2: `innerHTML` (IE4, 1997; later adopted by all)

- 🎯 **Solves:** building UI node by node is painfully verbose.
- ⚙️ **How it works:** you assign an HTML **string**; the browser runs its HTML parser on it, **destroys all existing children**, and builds new nodes.

```js
el.innerHTML = '<ul><li>One</li><li>Two</li></ul>';
```

- ⚠️ **Left behind:**
  - **XSS** if strings contain user input
  - destroys existing nodes → loses focus, listeners, and state (we saw this in `02-mini-framework.html`)

### Feature 2.3: DOM Level 2 Events (2000): `addEventListener`, Bubbling, Capturing

- 🎯 **Solves:** only one `onclick` per element, and no control over event order.
- ⚙️ **How it works:** an event travels in **three phases**:

```
1. CAPTURE  window → document → html → body → div → button   (top-down)
2. TARGET   the button itself
3. BUBBLE   button → div → body → html → document → window   (bottom-up)
```

```js
button.addEventListener('click', handlerA);
button.addEventListener('click', handlerB);   // multiple handlers are fine
div.addEventListener('click', e => console.log('bubbled up from', e.target));
```

**Bubbling enables event delegation:** put **one** listener on a parent and check `e.target`. This handles thousands of children, including ones added later. jQuery, React, and our mini-framework all rely on this.

- ⚠️ **Left behind:** IE didn't support `addEventListener` until **IE9 (2011)**. It had `attachEvent`, a different event object (`window.event`, `srcElement`), and no capture phase. Developers wrote branches for each browser.

---

# Stage 3: AJAX (1999–2006)

### Feature 3.1: `XMLHttpRequest` (XHR)

- 🎯 **Solves:** every data change required a full page reload.
- ⚙️ **How it works:**
  1. JS creates a request object and opens a connection.
  2. `send()` returns **immediately**, so the page stays responsive.
  3. The browser does the network work on a separate thread.
  4. When the response arrives, a callback is **queued on the event loop** and runs when the call stack is free.

```js
const xhr = new XMLHttpRequest();
xhr.open('GET', '/api/messages');
xhr.onreadystatechange = function () {
  if (xhr.readyState === 4 && xhr.status === 200) {   // 4 = DONE
    const data = JSON.parse(xhr.responseText);
    renderMessages(data);                              // update PART of the page
  }
};
xhr.send();
```

`readyState`: `0` unsent → `1` opened → `2` headers received → `3` loading → `4` done.

- ⚠️ **Left behind:** callback-based async code. Several dependent requests lead to **"callback hell"**:

```js
getUser(id, function (user) {
  getOrders(user, function (orders) {
    getDetails(orders[0], function (details) {
      // ...nesting forever, and error handling at each level
    });
  });
});
```

### Feature 3.2: JSON

- 🎯 **Solves:** XML (the "X" in AJAX) is verbose and awkward to parse in JS.
- ⚙️ **How it works:** popularized by Douglas Crockford (~2001), JSON is a text format using JS object syntax. Native `JSON.parse` / `JSON.stringify` arrived in **ES5 (2009)**. Before that, people used `eval()`, which was dangerous.

```json
{ "id": 1, "name": "Purna", "skills": ["js", "css"] }
```

### Feature 3.3: The Same-Origin Policy → JSONP → CORS

- 🎯 **Solves:** security. A malicious page shouldn't be able to read your bank's API using your cookies.
- ⚙️ **How it works:** the browser only lets JS read responses from the **same origin** (protocol + domain + port).
  - **JSONP (hack, ~2005):** `<script>` tags are exempt, so load data as a script that calls your function: `callback({...})`.
  - **CORS (standard, ~2009+):** the server sends headers like `Access-Control-Allow-Origin: https://myapp.com` to explicitly permit cross-origin reads.

- ⚠️ **Left behind for the whole stage:** JS now owns large parts of the UI, but the DOM API is verbose, browsers are inconsistent, and there's no structure. That sets up Stage 4.

---

# Stage 4: DOM Libraries (2005–2010)

## Prototype.js (2005)

### Feature 4.1: Extending Native Objects

- 🎯 **Solves:** JS lacked basic utilities (`Function.bind`, `Array.each`, element helpers).
- ⚙️ **How it works:** added methods directly to built-in prototypes, so **every** array, function, and element got them.

```js
Array.prototype.each = function (fn) { for (var i = 0; i < this.length; i++) fn(this[i]); };
[1, 2, 3].each(alert);
$('menu').hide();   // $ = getElementById + extended element
```

- ⚠️ **Left behind:** **"prototype pollution."** Two libraries adding the same method clash, and if the language later adds a method with that name but different behavior, the web breaks. This is literally why ES2019's `Array.prototype.flatten` had to be renamed to **`flat`**: a library had already defined `flatten` incompatibly ("SmooshGate", 2018).

## jQuery (2006)

jQuery took the opposite approach: **don't touch native objects; wrap them.**

### Feature 4.2: `$()`, the Wrapper Object

- 🎯 **Solves:** native DOM nodes have inconsistent, verbose APIs across browsers.
- ⚙️ **How it works:** `$(selector)` returns a **jQuery object**, an array-like wrapper around matched elements. All methods live on `jQuery.fn` (the wrapper's prototype), never on native objects.

```js
const $items = $('.item');   // { 0: el, 1: el, 2: el, length: 3, __proto__: jQuery.fn }
$items.hide();               // internally: loop over all elements and hide each
```

Methods operate on **all** matched elements implicitly ("set-based" operations). No explicit loops.

### Feature 4.3: CSS Selector Engine (Sizzle, 2008)

- 🎯 **Solves:** finding elements by anything other than ID or tag required manual loops.
- ⚙️ **How it works:**
  1. If the browser supports `querySelectorAll` (added ~2008–2009) and the selector is valid → use it (fast, native).
  2. Otherwise, Sizzle **parses the selector** and matches **right to left**: for `#menu .item a`, find all `a`, then keep those with an ancestor `.item`, inside `#menu`. Right-to-left is faster because it starts from the most specific part and filters down.

### Feature 4.4: Method Chaining

- 🎯 **Solves:** repetitive code and temporary variables.
- ⚙️ **How it works:** every method that doesn't return a value **returns `this`** (the same jQuery object).

```js
$('#box').addClass('active').css('color', 'red').fadeIn(300);

// how it's built:
jQuery.fn.addClass = function (cls) {
  for (let i = 0; i < this.length; i++) this[i].classList.add(cls);
  return this;   // ← enables chaining
};
```

### Feature 4.5: Cross-Browser Normalization

- 🎯 **Solves:** the `addEventListener` / `attachEvent` mess, different event objects, the XHR vs ActiveX split.
- ⚙️ **How it works:** **feature detection** once at startup, then one unified API. jQuery creates its own **normalized event object**, so `e.target`, `e.preventDefault()`, and `e.which` work everywhere.

```js
$('#btn').on('click', e => e.preventDefault());   // works in IE6 and Firefox alike
$.ajax({ url: '/api', success: render });          // XHR or ActiveX, chosen internally
```

### Feature 4.6: Event Delegation Made Easy (`.live()` 2009 → `.on()` 2011)

- 🎯 **Solves:** elements added later (via AJAX) didn't have handlers.
- ⚙️ **How it works:** one listener on a parent; on each bubbled event, jQuery checks whether `e.target` (or an ancestor) matches the selector.

```js
$('#list').on('click', '.delete', function () { $(this).parent().remove(); });
```

### Feature 4.7: Animations (`.animate()`, `.fadeIn()`)

- 🎯 **Solves:** CSS transitions didn't exist yet.
- ⚙️ **How it works:** a timer (`setInterval` at ~13 ms) changes a CSS property bit by bit using an easing function. (Later replaced by CSS transitions and `requestAnimationFrame`.)

### Feature 4.8: Plugins (`$.fn.myPlugin`)

- 🎯 **Solves:** sharing reusable widgets (sliders, date pickers, modals).
- ⚙️ **How it works:** because all methods live on `jQuery.fn`, anyone can add one:

```js
$.fn.highlight = function (color) { return this.css('background', color); };
$('p').highlight('yellow');
```

This created the first huge frontend **ecosystem**, an early form of "components."

### Feature 4.9: Deferreds (jQuery 1.5, 2011)

- 🎯 **Solves:** callback hell.
- ⚙️ **How it works:** an object representing a **future value** with `.done()`, `.fail()`, `.then()`. Callbacks can be attached even after the value arrives. This was a precursor to standard **Promises** (ES2015).

```js
$.when($.get('/user'), $.get('/settings')).then((user, settings) => render(user, settings));
```

## Client-Side Templating (Mustache 2009, Underscore templates, Handlebars 2010)

### Feature 4.10: String Templates

- 🎯 **Solves:** building HTML with string concatenation (`'<li>' + name + '</li>'`) is unreadable and error-prone.
- ⚙️ **How it works:** a template is **compiled into a function** that takes data and returns an HTML string, escaping values by default.

```html
<script id="tpl" type="text/x-handlebars-template">
  <ul>{{#each todos}}<li>{{text}}</li>{{/each}}</ul>
</script>
```
```js
const template = Handlebars.compile($('#tpl').html());
$('#app').html(template({ todos }));   // still innerHTML under the hood
```

- ⚠️ **Left behind for the whole stage:**
  - You still decide **when** to re-render and **what** to update (the state-sync problem).
  - Re-rendering via `.html()` destroys DOM state.
  - jQuery apps grew into **spaghetti**: handlers anywhere modifying anything.

---

# Stage 5: Organizing Code: Module Patterns (2006–2012)

JS had **no module system**. Every `<script>` shared one global scope.

### Feature 5.1: IIFE and the Module Pattern

- 🎯 **Solves:** global variable collisions between scripts.
- ⚙️ **How it works:** an **Immediately Invoked Function Expression** creates a private scope (a closure). Only what you return is public.

```js
var Counter = (function () {
  var count = 0;                         // private, invisible outside
  return {
    increment: function () { return ++count; }
  };
})();

Counter.increment();   // 1
Counter.count;         // undefined (private)
```

### Feature 5.2: Namespaces

- 🎯 **Solves:** even module objects collide if named the same.
- ⚙️ **How it works:** nest everything under one global object: `MyApp.models.User`, `MyApp.views.UserList`.

### Feature 5.3: CommonJS (2009, via Node.js)

- 🎯 **Solves:** real dependency management for server-side JS.
- ⚙️ **How it works:** `require()` **synchronously** reads and runs a file, caching its `module.exports`.

```js
const fs = require('fs');
module.exports = { greet };
```

- ⚠️ Synchronous loading works on a server's disk but would freeze a browser waiting on the network.

### Feature 5.4: AMD / RequireJS (~2010)

- 🎯 **Solves:** modules in the browser with **asynchronous** loading.
- ⚙️ **How it works:** declare dependencies; the loader fetches them in parallel via `<script>` tags and calls your factory when all are ready.

```js
define(['jquery', 'models/user'], function ($, User) {
  return { /* module */ };
});
```

- ⚠️ **Left behind:** two incompatible module formats, verbose syntax, many network requests. These were later resolved by **ES Modules** (2015) and **bundlers** (Stage 10).

---

# Stage 6: MV* Frameworks (2010–2013)

The first real **application frameworks**. They borrowed architecture patterns from desktop GUI development.

## Backbone.js (2010): "Give your app a backbone"

### Feature 6.1: Models with Change Events

- 🎯 **Solves:** data scattered in DOM attributes and global variables; no way to know when data changed.
- ⚙️ **How it works:** the **Observer pattern** (pub/sub). You must use `.set()`, which compares old and new values and **triggers** `change` events.

```js
const todo = new Backbone.Model({ title: 'Learn', done: false });
todo.on('change:done', () => console.log('done changed!'));
todo.set('done', true);   // fires 'change:done' and 'change'
todo.done = true;         // ❌ won't fire anything; must use .set()
```

Internally: `set()` loops over the new attributes, records which differ, then calls `this.trigger('change:' + key)` for each listener registered with `on()`.

### Feature 6.2: Collections

- 🎯 **Solves:** managing lists of models (add, remove, sort, filter).
- ⚙️ **How it works:** an ordered array of models that fires `add`, `remove`, `reset`, and `sort` events, and **re-broadcasts** each model's events.

### Feature 6.3: Views with a Declarative Event Map

- 🎯 **Solves:** jQuery handlers scattered everywhere with no ownership.
- ⚙️ **How it works:** each View owns one DOM element (`el`). The `events` hash is turned into **delegated jQuery handlers** on `el`.

```js
const TodoView = Backbone.View.extend({
  tagName: 'li',
  events: { 'click .toggle': 'toggle', 'click .delete': 'remove' },
  initialize() { this.listenTo(this.model, 'change', this.render); },
  toggle() { this.model.set('done', !this.model.get('done')); },
  render() { this.$el.html(template(this.model.toJSON())); return this; }
});
```

### Feature 6.4: Router

- 🎯 **Solves:** single-page apps broke the URL, Back button, and bookmarks.
- ⚙️ **How it works:** listens to `hashchange` (`#/todos/5`) or, with `pushState: true`, the **History API** (`popstate`), and maps URL patterns to functions.

```js
const AppRouter = Backbone.Router.extend({
  routes: { 'todos/:id': 'showTodo' },
  showTodo(id) { /* render view */ }
});
```

### Feature 6.5: REST Sync

- 🎯 **Solves:** repetitive AJAX code for CRUD.
- ⚙️ **How it works:** `model.save()` → `POST`/`PUT /todos/5`, `model.destroy()` → `DELETE`, `collection.fetch()` → `GET /todos`.

- ⚠️ **Left behind:**
  - **You still write `render()`**, and it usually redraws the whole view with `innerHTML`.
  - **"Zombie views":** removed views whose event listeners kept firing (memory leaks).
  - A **tangle of events**: model → view → another model → another view. Hard to trace.

## Knockout.js (2010): MVVM and Automatic Dependency Tracking

Knockout is historically underrated: **its core idea is what modern Signals are.**

### Feature 6.6: Observables

- 🎯 **Solves:** Backbone's `.set()` / `.on()` boilerplate.
- ⚙️ **How it works:** an observable is a **function** that stores a value. Call with no arguments to read; call with an argument to write and notify subscribers.

```js
const name = ko.observable('Purna');
name();           // read  → 'Purna'
name('Ravi');     // write → notifies subscribers
```

### Feature 6.7: Computed Observables with Automatic Dependency Tracking

- 🎯 **Solves:** manually declaring "this depends on that."
- ⚙️ **How it works:**
  1. While a computed function runs, Knockout sets a **global "currently evaluating" pointer**.
  2. Each observable read during that time **registers itself** as a dependency of the current computed.
  3. When any dependency changes, the computed re-runs.

```js
const first = ko.observable('Purna');
const last = ko.observable('Yadav');
const full = ko.computed(() => first() + ' ' + last());   // dependencies detected automatically
first('Ravi');   // full becomes 'Ravi Yadav' automatically
```

This "read registers a dependency" trick is exactly how **Vue, MobX, SolidJS, Svelte 5, Preact Signals, and Angular Signals** work today.

### Feature 6.8: Declarative Bindings (`data-bind`)

- 🎯 **Solves:** manually pushing values into the DOM.
- ⚙️ **How it works:** Knockout scans for `data-bind` attributes, creates a computed for each binding, and updates **only that DOM node** when its observables change. That's fine-grained updates, with no `innerHTML` re-render.

```html
<input data-bind="value: first, valueUpdate: 'input'">
<h1 data-bind="text: full"></h1>
```

This pattern is **MVVM** (Model–View–ViewModel): the ViewModel exposes observables, and the View binds to them declaratively.

## AngularJS (2010): The "Superheroic" Framework from Google

### Feature 6.9: Two-Way Data Binding

- 🎯 **Solves:** synchronizing form inputs and display with zero code.
- ⚙️ **How it works:** `ng-model` listens to input events and writes to the model; `{{ }}` and other bindings register **watchers** that update the DOM when the model changes.

```html
<div ng-app ng-init="name='Purna'">
  <input ng-model="name">
  <h1>Hello {{ name }}</h1>
</div>
```

### Feature 6.10: Dirty Checking and the Digest Cycle

- 🎯 **Solves:** detecting changes to **plain JS objects** (no `.set()`, no observable functions).
- ⚙️ **How it works:**
  1. Every binding registers a **watcher**: `{ getValue: () => scope.name, last: 'Purna', update: fn }`.
  2. After any AngularJS-aware event (click, `$http` response, `$timeout`), Angular runs a **digest**:
     - loop over **all** watchers, compare `getValue()` with `last`
     - if different → run `update`, mark "dirty"
  3. If anything was dirty, **loop again** (an update might have changed other values).
  4. Stop when a full pass finds no changes, or throw after **10 passes** (`"10 $digest() iterations reached"`) to prevent infinite loops.

```
event → $apply() → $digest:
  pass 1: check 2,000 watchers → 3 changed
  pass 2: check 2,000 watchers → 1 changed
  pass 3: check 2,000 watchers → 0 changed → done, DOM updated
```

- ⚠️ Cost grows with the **number of watchers × number of passes**. The common guideline was to stay under ~2,000 watchers. Changes made **outside** Angular (a jQuery plugin, a native `setTimeout`) weren't detected unless you called `$scope.$apply()`, a constant source of bugs.

### Feature 6.11: Directives

- 🎯 **Solves:** extending HTML with reusable custom behavior and elements.
- ⚙️ **How it works:** Angular's **compiler** walks the DOM, matches element and attribute names against registered directives, and runs their `link` functions to attach behavior and watchers.

```html
<li ng-repeat="todo in todos" ng-class="{ done: todo.done }">{{ todo.text }}</li>
<date-picker ng-model="birthday"></date-picker>
```

### Feature 6.12: Dependency Injection (DI)

- 🎯 **Solves:** components creating their own dependencies (hard to test, tightly coupled).
- ⚙️ **How it works:** you **declare** what you need by parameter name; the **injector** finds or creates singletons and passes them in. In tests you inject fakes.

```js
app.controller('TodoCtrl', function ($scope, $http, todoService) { /* ... */ });
// The injector reads parameter names → provides $scope, $http, todoService
// (minification renamed parameters, so the array syntax was needed:
//  ['$scope', '$http', function (a, b) {...}])
```

### Feature 6.13: Services, Filters, `$http`, Routing

- **Services:** singletons for shared logic and data.
- **Filters:** formatting in templates: `{{ price | currency }}`, `{{ list | orderBy:'name' }}`.
- **`$http`:** promise-based AJAX integrated with the digest.
- **`ngRoute`:** URL → template + controller.

- ⚠️ **Left behind:**
  - **Performance** limits from dirty checking.
  - **Two-way binding** made data flow hard to follow (A → B → C → A).
  - Confusing **scope inheritance** (prototypal scopes; the "always use a dot in ng-model" rule).
  - Steep, Angular-specific concepts (transclusion, `$compile`, `$apply`).
  - Google **rewrote it completely** as Angular 2 (Stage 9), with no upgrade path at first.

## Ember.js (2011): Convention over Configuration

### Feature 6.14: Strong Conventions and Router-First Design

- 🎯 **Solves:** every Backbone app was structured differently.
- ⚙️ **How it works:** file names and locations **are** the wiring. A route named `posts` automatically finds the `posts` template, controller, and model hook. The URL is treated as the primary source of app state.

### Feature 6.15: Computed Properties, Ember Data, Ember CLI

- **Computed properties** with declared dependencies: `fullName: computed('first', 'last', ...)`.
- **Ember Data:** an ORM-like client-side data store with relationships and caching.
- **Ember CLI (2014):** the first **full official toolchain** (generators, build, test runner, addons). It strongly influenced later CLIs like Angular CLI, Create React App, and Vite templates.

- ⚠️ **Left behind:** large framework size and a steep learning curve. Its "batteries included" approach lost popularity to React's "just the view layer" approach.

---

# Stage 7: React and the Declarative Revolution (2013–present)

## React Core (2013)

### Feature 7.1: Components as Functions of State: UI = f(state)

- 🎯 **Solves:** the N × M manual sync problem and tangled event chains.
- ⚙️ **How it works:** a component returns a **description** of the UI. When its state changes, React **calls it again** and figures out the DOM changes itself.

```jsx
function Counter() {
  const [count, setCount] = useState(0);
  return <button onClick={() => setCount(count + 1)}>Clicked {count} times</button>;
}
```

You never write "update the button text." You write "the button text **is** `count`."

### Feature 7.2: JSX

- 🎯 **Solves:** string templates (Handlebars) are separate from logic, aren't type-checked, and must be parsed at runtime.
- ⚙️ **How it works:** JSX is **syntax sugar**, compiled at build time (Babel, TypeScript, SWC) into plain function calls that create JS objects:

```jsx
<div className="box">Hello {name}</div>

// compiles to (modern JSX transform):
jsx('div', { className: 'box', children: ['Hello ', name] })

// which returns a plain object (a "React element"):
{ type: 'div', props: { className: 'box', children: ['Hello ', 'Purna'] } }
```

Benefits: full JS power (`map`, ternaries), compile-time errors, editor autocomplete, and **automatic escaping** of `{name}` (no XSS).

### Feature 7.3: Virtual DOM and Reconciliation

- 🎯 **Solves:** re-rendering everything is easy to write but destroys DOM state and is slow (the focus-loss problem from our mini-framework).
- ⚙️ **How it works:**
  1. Render produces a tree of **plain JS objects** (the "virtual DOM"). That's cheap compared to real DOM nodes.
  2. On update, React builds a **new** tree and **diffs** it against the previous one.
  3. Only the **differences** are applied to the real DOM.

A general tree diff costs O(n³). React makes it **O(n)** with two heuristics:

| Heuristic | Meaning |
|---|---|
| **Different type → replace** | `<div>` changed to `<span>`, or `<Profile>` changed to `<Settings>`, means the whole subtree is destroyed and rebuilt (no deeper comparison) |
| **Keys identify list items** | `key={todo.id}` lets React match items across renders, so a reordered list **moves** nodes instead of recreating them |

```jsx
{todos.map(t => <TodoItem key={t.id} todo={t} />)}
// Without stable keys, inserting at the top would make React
// "update" every item's content instead of inserting one node.
```

Same type + same position → React **keeps the real DOM node** and only patches changed attributes and text. That's why your `<input>` keeps focus.

### Feature 7.4: One-Way Data Flow (Props Down, Events Up)

- 🎯 **Solves:** AngularJS two-way binding made it impossible to tell who changed what.
- ⚙️ **How it works:** parents pass data as read-only **props**. Children request changes by calling **callback props**. The state owner is always the one that changes it.

```jsx
function App() {
  const [todos, setTodos] = useState([]);
  return <TodoList todos={todos} onDelete={id => setTodos(todos.filter(t => t.id !== id))} />;
}
function TodoList({ todos, onDelete }) {
  return todos.map(t => <li key={t.id}>{t.text} <button onClick={() => onDelete(t.id)}>x</button></li>);
}
```

### Feature 7.5: Synthetic Events

- 🎯 **Solves:** browser event inconsistencies, and the cost of thousands of listeners.
- ⚙️ **How it works:** React attaches **one listener per event type at the root** (document before React 17, the root container since). When an event bubbles up, React finds which component's handler should run and calls it with a **normalized `SyntheticEvent`**. This is event delegation, built in.

### Feature 7.6: Batched State Updates

- 🎯 **Solves:** three `setState` calls in one handler shouldn't cause three renders.
- ⚙️ **How it works:** `setState` doesn't render immediately. It **queues** the update. React processes the queue once at the end of the event. (React 18 extended this "automatic batching" to promises and timeouts too.)

```js
setCount(c => c + 1);
setFlag(true);
setName('x');
// → one render, not three
```

## Flux (2014) and Redux (2015): Managing App-Wide State

### Feature 7.7: Unidirectional Data Flow Architecture (Flux)

- 🎯 **Solves:** Facebook's phantom notification bug. Shared state updated from many places drifted out of sync.
- ⚙️ **How it works:** a strict loop; data only moves one way:

```
 ┌────────┐    ┌────────────┐    ┌───────┐    ┌──────┐
 │ Action │ ─► │ Dispatcher │ ─► │ Store │ ─► │ View │
 └────────┘    └────────────┘    └───────┘    └──┬───┘
      ▲                                          │
      └──────────── user interaction ────────────┘
```

Views **never** modify stores directly. They dispatch **actions** (plain objects describing what happened).

### Feature 7.8: Redux: Single Store + Pure Reducers

- 🎯 **Solves:** Flux had multiple stores and boilerplate; debugging was still hard.
- ⚙️ **How it works:** three principles:
  1. **Single source of truth:** the whole app state in one object tree.
  2. **State is read-only:** the only way to change it is to dispatch an action.
  3. **Changes via pure functions:** a **reducer** `(state, action) => newState` never mutates; it returns a new object.

```js
function todosReducer(state = [], action) {
  switch (action.type) {
    case 'todos/added':   return [...state, action.payload];
    case 'todos/removed': return state.filter(t => t.id !== action.payload);
    default:              return state;
  }
}
store.dispatch({ type: 'todos/added', payload: { id: 1, text: 'Learn Redux' } });
```

Because every change is a logged action, and reducers are pure, **Redux DevTools** can show every action, diff state, and **time-travel**: step backward and forward through app history.

- ⚠️ Heavy boilerplate (action types, action creators, reducers, `connect`). **Redux Toolkit (2019)** cut most of it; lighter libraries like **Zustand, Jotai, and TanStack Query** (for server data) took over many use cases.

## React Fiber (React 16, 2017)

### Feature 7.9: Interruptible Rendering

- 🎯 **Solves:** React's original reconciler (the "stack reconciler") was **recursive and synchronous**. Rendering a large tree blocked the main thread for hundreds of milliseconds, so typing and animations stuttered.
- ⚙️ **How it works:**
  - Each component instance becomes a **fiber**: a JS object (a unit of work) linked to its child, sibling, and parent.
  - React walks the fiber tree with a **loop** instead of recursion, so it can **pause** after any unit, let the browser handle input or paint, and **resume** later.
  - Work is split into two phases:
    1. **Render phase:** compute changes. Interruptible; can be thrown away and restarted.
    2. **Commit phase:** apply changes to the DOM. Synchronous and fast, so users never see half an update.

```
Old (stack):   [=========== render 300ms, page frozen ===========]
Fiber:         [render][input][render][paint][render][commit]
```

Fiber is the foundation for everything after it: Hooks, Suspense, and concurrent rendering.

## Hooks (React 16.8, 2019)

### Feature 7.10: `useState`, `useEffect`, and Custom Hooks

- 🎯 **Solves:**
  - **Class components** were verbose and confusing (`this`, binding methods, `constructor`).
  - Related logic was **split across lifecycle methods** (subscribe in `componentDidMount`, unsubscribe in `componentWillUnmount`).
  - Reusing stateful logic required **Higher-Order Components** or **render props**, which caused "wrapper hell":

```jsx
<WithRouter><WithTheme><WithAuth><WithData><MyComponent/></WithData></WithAuth></WithTheme></WithRouter>
```

- ⚙️ **How it works:**
  - Each fiber has a **linked list of hook slots** (`memoizedState`).
  - On each render, React walks the list **in call order**: the first `useState` call reads slot 1, the second reads slot 2, and so on.
  - That's why the **Rules of Hooks** exist: never call hooks inside conditions or loops, because the order must be identical on every render or the slots get mismatched.

```jsx
function useOnlineStatus() {                 // a custom hook: reusable stateful logic
  const [online, setOnline] = useState(navigator.onLine);
  useEffect(() => {
    const on = () => setOnline(true), off = () => setOnline(false);
    window.addEventListener('online', on);
    window.addEventListener('offline', off);
    return () => {                           // cleanup lives next to the setup
      window.removeEventListener('online', on);
      window.removeEventListener('offline', off);
    };
  }, []);
  return online;
}
```

- ⚠️ **Left behind:** stale closures, dependency arrays that are easy to get wrong, and manual memoization (`useMemo`, `useCallback`, `React.memo`) to avoid re-rendering.

## Concurrent React (React 18, 2022)

### Feature 7.11: Transitions and Suspense

- 🎯 **Solves:** urgent updates (typing) and slow updates (filtering 10,000 rows) competed equally, and loading states were handled ad hoc everywhere.
- ⚙️ **How it works:**
  - **`startTransition` / `useTransition`:** marks an update as **low priority**. Fiber can interrupt that render if urgent input arrives, then restart it.
  - **`<Suspense fallback={...}>`:** a component that isn't ready (code still loading, data still fetching) "suspends"; React shows the nearest fallback and retries when it's ready. Loading UI becomes declarative.

```jsx
const [isPending, startTransition] = useTransition();
<input value={query} onChange={e => {
  setQuery(e.target.value);                              // urgent: input stays responsive
  startTransition(() => setFilter(e.target.value));      // can be interrupted
}} />

<Suspense fallback={<Spinner />}>
  <Comments />   {/* suspends until its data is ready */}
</Suspense>
```

## React 19 (2024) and the React Compiler (2025)

### Feature 7.12: Server Components (RSC)

- 🎯 **Solves:** every component's code was shipped to the browser, even ones that just display data, and data fetching created client → server request waterfalls.
- ⚙️ **How it works:**
  - **Server Components** run **only on the server** (they can query databases directly). Their output is serialized into a special format (the "RSC payload") and streamed to the browser. **Their JS code is never shipped.**
  - Components marked `'use client'` are regular interactive components that ship JS and hydrate.

```jsx
// Server Component: zero JS sent to the browser
async function ProductPage({ id }) {
  const product = await db.products.find(id);   // direct DB access
  return <div><h1>{product.name}</h1><AddToCartButton id={id} /></div>;
}

// Client Component
'use client';
function AddToCartButton({ id }) { const [added, setAdded] = useState(false); /* ... */ }
```

### Feature 7.13: Actions and Form Hooks

- 🎯 **Solves:** boilerplate for every form submit (pending state, errors, optimistic UI).
- ⚙️ **How it works:** pass an async function to `<form action={...}>`; React tracks pending and error state (`useActionState`, `useFormStatus`) and supports instant optimistic UI (`useOptimistic`).

### Feature 7.14: React Compiler (stable 1.0 in 2025)

- 🎯 **Solves:** manual `useMemo`, `useCallback`, and `React.memo` everywhere to prevent unnecessary re-renders.
- ⚙️ **How it works:** a **build-time compiler** analyzes components and automatically inserts memoization, caching values and JSX that don't depend on changed inputs.

> React's direction: **declarative code you write, plus a compiler and a server that optimize it for you.**

---

# Stage 8: Vue (2014–present)

Evan You worked on AngularJS at Google and wanted "the parts I liked, without the weight."

### Feature 8.1: HTML-Based Templates with Directives

- 🎯 **Solves:** JSX felt foreign to designers and HTML-first developers; AngularJS was heavy.
- ⚙️ **How it works:** templates look like HTML with directives (`v-if`, `v-for`, `v-bind` → `:`, `v-on` → `@`). Vue **compiles templates into render functions** that produce virtual DOM.

```html
<template>
  <input v-model="query">
  <ul><li v-for="t in filtered" :key="t.id" :class="{ done: t.done }">{{ t.text }}</li></ul>
</template>
```

### Feature 8.2: Automatic Reactivity, Vue 2 Style (`Object.defineProperty`)

- 🎯 **Solves:** AngularJS dirty-checked everything; Knockout required wrapping values in functions.
- ⚙️ **How it works:**
  1. When you create a component, Vue walks your `data` object and replaces each property with a **getter/setter pair** using `Object.defineProperty`.
  2. **Getter (during render):** records "the current render depends on this property" (dependency tracking, like Knockout).
  3. **Setter (on change):** notifies exactly the components that depend on it.
  4. Updates are **queued and batched** to the next microtask (`nextTick`), so many changes cause one re-render.

```js
// Simplified Vue 2 reactivity
function defineReactive(obj, key, val) {
  const deps = new Set();
  Object.defineProperty(obj, key, {
    get() { if (currentWatcher) deps.add(currentWatcher); return val; },
    set(newVal) { val = newVal; deps.forEach(w => w.update()); }
  });
}
```

You write `this.count++` (plain JS), and the UI updates. Only components that **actually use** `count` re-render, so no global digest is needed.

- ⚠️ **Limitations:** `defineProperty` only works on properties that **exist at setup time**. Adding a new property (`this.user.age = 30`) or setting an array index (`arr[0] = x`) wasn't detected, which is why `Vue.set()` existed.

### Feature 8.3: Single-File Components (`.vue`)

- 🎯 **Solves:** a component's template, logic, and styles lived in three different files.
- ⚙️ **How it works:** one file with `<template>`, `<script>`, and `<style scoped>`. A build tool (vue-loader, Vite) compiles it. **`scoped` CSS** adds a unique attribute (`data-v-7ba5bd90`) to elements and rewrites selectors to match, solving **global CSS leakage**.

```vue
<template><button class="btn">{{ label }}</button></template>
<script setup>defineProps(['label'])</script>
<style scoped>.btn { color: green; }</style>
<!-- compiles to: .btn[data-v-7ba5bd90] { color: green; } -->
```

### Feature 8.4: Vue 3 Reactivity with Proxies (2020)

- 🎯 **Solves:** Vue 2's add-property and array-index blind spots.
- ⚙️ **How it works:** a JS **`Proxy`** wraps the whole object and intercepts **any** property access, including new properties, deletions, and array indices.

```js
// Simplified Vue 3 reactivity
const targetMap = new WeakMap();   // object → Map(key → Set(effects))

function reactive(obj) {
  return new Proxy(obj, {
    get(target, key) { track(target, key); return Reflect.get(target, key); },
    set(target, key, value) { Reflect.set(target, key, value); trigger(target, key); return true; }
  });
}
// track(): add the currently running effect to targetMap[target][key]
// trigger(): re-run every effect stored at targetMap[target][key]
```

Plus `ref()` for single values, `computed()` for derived values, and `watch()` / `watchEffect()` for side effects.

### Feature 8.5: Composition API (Vue 3)

- 🎯 **Solves:** the Options API (`data`, `methods`, `computed`, `mounted`) split one feature's logic across sections, and code reuse via **mixins** caused name clashes and hidden sources.
- ⚙️ **How it works:** use reactive functions directly inside `setup()` / `<script setup>`, and extract reusable logic into **composables** (Vue's version of custom hooks). Unlike React hooks, `setup` runs **once**, so there are no call-order rules and no stale closures.

```js
// useMouse.js: a composable
export function useMouse() {
  const x = ref(0), y = ref(0);
  const update = e => { x.value = e.pageX; y.value = e.pageY; };
  onMounted(() => window.addEventListener('mousemove', update));
  onUnmounted(() => window.removeEventListener('mousemove', update));
  return { x, y };
}
```

### Feature 8.6: Compiler-Informed Virtual DOM (Vue 3)

- 🎯 **Solves:** virtual DOM diffing compares everything, even parts that can never change.
- ⚙️ **How it works:** because templates are analyzable, Vue's compiler marks things at build time:
  - **Static hoisting:** never-changing nodes are created once and skipped during diffs.
  - **Patch flags:** each dynamic node is tagged with **what** can change (text only, class only, ...), so the diff checks only that.
  - **Block tree:** dynamic nodes are collected into a flat array; the diff walks that array instead of the whole tree.

- 🔭 **Next:** **Vapor Mode** (in development) compiles templates to direct DOM operations with no virtual DOM, Svelte/Solid-style.

---

# Stage 9: Angular (2+) (2016–present)

A **complete rewrite** of AngularJS, built for large enterprise teams.

### Feature 9.1: TypeScript by Default

- 🎯 **Solves:** large JS codebases broke in unpredictable ways during refactors; there was little IDE help.
- ⚙️ **How it works:** TypeScript adds static types checked at **compile time**, then is compiled to plain JS. Angular uses its types for DI, templates, and tooling.

### Feature 9.2: Components with Decorators

- 🎯 **Solves:** AngularJS's controllers, directives, scopes, and transclusion were confusing.
- ⚙️ **How it works:** a class plus metadata via **decorators**:

```ts
@Component({
  selector: 'app-todo',
  template: `<li [class.done]="todo.done" (click)="toggle.emit(todo.id)">{{ todo.text }}</li>`,
})
export class TodoComponent {
  @Input() todo!: Todo;
  @Output() toggle = new EventEmitter<number>();
}
```

Binding syntax shows **direction**: `[prop]` = data in, `(event)` = events out, `[(ngModel)]` = two-way ("banana in a box"), used explicitly and sparingly.

### Feature 9.3: Hierarchical Dependency Injection

- 🎯 **Solves:** sharing services, testability, and scoping service instances.
- ⚙️ **How it works:** **injector trees** mirror the component tree. A service can be app-wide (`providedIn: 'root'`) or scoped to a component subtree. Types (not parameter names) are the lookup keys, so minification is safe.

```ts
@Injectable({ providedIn: 'root' })
export class TodoService { constructor(private http: HttpClient) {} }
```

### Feature 9.4: RxJS Observables

- 🎯 **Solves:** promises handle **one** future value; UIs deal with **streams** (keystrokes, WebSocket messages, repeated requests) and need cancelation.
- ⚙️ **How it works:** an **Observable** is a lazy stream of values over time, transformed with operators:

```ts
this.searchInput.valueChanges.pipe(
  debounceTime(300),                                      // wait for typing to pause
  distinctUntilChanged(),                                 // skip if same as last
  switchMap(q => this.http.get(`/api/search?q=${q}`))     // cancel previous request
).subscribe(results => this.results = results);
```

### Feature 9.5: Zone.js Change Detection

- 🎯 **Solves:** AngularJS's `$apply()` problem: changes made from outside the framework weren't detected.
- ⚙️ **How it works:**
  1. **Zone.js monkey-patches** every async browser API: `setTimeout`, `addEventListener`, `Promise`, XHR, and others.
  2. Whenever any async task finishes, Angular is notified automatically.
  3. Angular then runs **change detection**: it walks the component tree **top-down** and compares each template binding's current value with its previous value.
  4. Unlike AngularJS: it's a **single pass** (one-way, top-down), so no repeated digest loops.
  5. The **`OnPush`** strategy lets a component skip checking unless its inputs change (by reference) or it fires an event.

- ⚠️ Patching globals adds bundle size and debugging noise, and still checks many components that didn't change.

### Feature 9.6: AOT Compilation and Ivy (default 2020)

- 🎯 **Solves:** compiling templates in the browser at startup was slow and required shipping the compiler.
- ⚙️ **How it works:** **Ahead-of-Time** compilation turns templates into JS instructions at build time. **Ivy** (the rewritten compiler/runtime) generates "locality-based" code per component that is **tree-shakable**: unused framework features are removed from the bundle.

### Feature 9.7: Standalone Components (v14–15, 2022)

- 🎯 **Solves:** `NgModule` declarations were mandatory boilerplate and confused newcomers.
- ⚙️ **How it works:** `standalone: true` (now the default) lets components import their own dependencies directly.

### Feature 9.8: Signals (v16, 2023) and the New Control Flow (v17)

- 🎯 **Solves:** Zone.js plus tree-walking is coarse; Angular wanted **fine-grained** knowledge of exactly what changed.
- ⚙️ **How it works:** signals track dependencies automatically (the Knockout/Solid model). Angular knows exactly which components read a changed signal and updates only those.

```ts
count = signal(0);
double = computed(() => this.count() * 2);
increment() { this.count.update(c => c + 1); }
```
```html
@if (count() > 0) { <p>Double: {{ double() }}</p> } @else { <p>Zero</p> }
@for (t of todos(); track t.id) { <li>{{ t.text }}</li> }
```

### Feature 9.9: Zoneless Change Detection (experimental v18, stable 2025)

- 🎯 **Solves:** Zone.js overhead and monkey-patching.
- ⚙️ **How it works:** with signals (plus explicit notifications such as events and `markForCheck`), Angular knows **when** to update without intercepting every async API, so Zone.js can be removed entirely.

---

# Stage 10: The Build Tool Revolution (2009–present)

Frameworks needed tooling: JSX, TypeScript, and `.vue` files can't run in browsers as written.

### Feature 10.1: Node.js (2009) and npm (2010)

- 🎯 **Solves:** build tools couldn't be written in JS, and sharing libraries meant downloading files by hand and ordering `<script>` tags.
- ⚙️ **How it works:** Node runs V8 (Chrome's JS engine) outside the browser. npm is a registry plus CLI: `package.json` lists dependencies with **semantic version ranges**, `npm install` resolves the dependency tree into `node_modules`, and a **lockfile** pins exact versions for reproducible installs.

### Feature 10.2: Bundlers (Browserify 2011, webpack 2012, Rollup 2015)

- 🎯 **Solves:** browsers couldn't understand `require()` / `import`, and hundreds of separate files meant hundreds of requests.
- ⚙️ **How it works:**
  1. Start from an **entry** file (`main.js`).
  2. Parse it, find its imports, recursively build a **dependency graph**.
  3. Transform each file through **loaders/plugins** (TS → JS, JSX → JS, SCSS → CSS, images → URLs).
  4. Output one or more optimized **bundles**.

Key optimizations:

| Optimization | What it does |
|---|---|
| **Minification** | Removes whitespace, shortens variable names |
| **Tree shaking** | Removes exports nobody imports (relies on static ES `import`) |
| **Code splitting** | `import('./Chart.js')` creates a separate chunk, loaded only when needed |
| **Content hashing** | `main.a83f2c.js` filenames, so browsers can cache forever and get new files when content changes |

### Feature 10.3: Babel (2014)

- 🎯 **Solves:** developers wanted ES2015+ features (arrow functions, classes, `let`, modules) and JSX, but browsers like IE11 didn't support them.
- ⚙️ **How it works:** a **compiler pipeline**:
  1. **Parse** source code into an **AST** (Abstract Syntax Tree).
  2. **Transform** the AST with plugins (arrow function → regular function, JSX → `jsx()` calls).
  3. **Generate** new code from the modified AST.
  Plus **polyfills** (e.g. core-js) to add missing built-ins like `Promise` or `Array.prototype.includes` at runtime.

```js
// in:   const add = (a, b) => a + b;
// out:  var add = function (a, b) { return a + b; };
```

### Feature 10.4: TypeScript (2012)

- 🎯 **Solves:** JS's dynamic typing makes large codebases fragile: typos, wrong argument shapes, unsafe refactors.
- ⚙️ **How it works:** a **superset** of JS with type annotations. The compiler checks types and then **erases** them, outputting plain JS. Types exist only at development time; there is zero runtime cost.

```ts
interface Todo { id: number; text: string; done: boolean }
function toggle(todo: Todo): Todo { return { ...todo, done: !todo.done }; }
toggle({ id: 1, text: 'x' });   // ❌ compile error: property 'done' is missing
```

### Feature 10.5: Native ES Modules (spec 2015; in browsers ~2017–2018)

- 🎯 **Solves:** the CommonJS vs AMD split. A single standard module system.
- ⚙️ **How it works:** `import` / `export` are **static** (analyzable without running code, which enables tree shaking). Browsers load them with `<script type="module">`; they are deferred, strict mode, and scoped by default.

```js
// math.js
export const add = (a, b) => a + b;
// main.js
import { add } from './math.js';
```

### Feature 10.6: Vite (2020) and Fast Native Tools (esbuild, SWC, Rolldown)

- 🎯 **Solves:** webpack dev servers in big apps took **30–60+ seconds** to start and seconds to reflect each change, because they **bundled the whole app** before serving.
- ⚙️ **How it works:**
  - **Dev:** **no bundling.** Vite serves your source files as **native ES modules**; the browser requests only the modules it needs, and Vite transforms each one **on demand**. Dependencies (`node_modules`) are pre-bundled once with **esbuild** (written in Go, 10–100× faster than JS-based tools).
  - **Production:** bundles with Rollup (and now Rolldown, written in Rust) for optimized output.
  - Startup is nearly instant regardless of app size.

### Feature 10.7: Hot Module Replacement (HMR)

- 🎯 **Solves:** every code change reloaded the page and lost app state (form inputs, open modals, scroll position).
- ⚙️ **How it works:** the dev server watches files → on save, it sends a message over a **WebSocket** → the browser fetches **only the changed module** and swaps it in place; framework plugins (React Fast Refresh, the Vue HMR runtime) re-render affected components while **preserving their state**.

---

# Stage 11: Compilers and Signals (2016–present)

## Svelte (2016; Svelte 3 in 2019; Svelte 5 in 2024)

### Feature 11.1: The Framework Is a Compiler

- 🎯 **Solves:** virtual DOM frameworks ship a runtime (diffing engine) to every user and do diffing work in the browser on every update.
- ⚙️ **How it works:** the Svelte compiler reads your component at **build time** and generates JS that updates **exactly** the DOM nodes affected by each piece of state. There's no virtual DOM and no diffing at runtime.

```svelte
<script>
  let count = $state(0);
</script>
<button onclick={() => count++}>Clicked {count} times</button>
```

Compiled output (conceptually):

```js
const button = document.createElement('button');
const text = document.createTextNode('');
button.append('Clicked ', text, ' times');
button.addEventListener('click', () => set(count, get(count) + 1));
effect(() => { text.data = get(count); });   // updates ONLY this text node
```

### Feature 11.2: Svelte 3's Assignment-Based Reactivity → Svelte 5 Runes

- 🎯 **Solves (Svelte 3):** reactivity with **no API at all**; just assign: `count += 1`.
- ⚙️ **How it worked:** the compiler rewrote assignments into `$$invalidate(0, count += 1)`, setting a **bitmask** of dirty variables; a generated `update` function checked bits and patched only matching DOM nodes.
- ⚠️ It only worked at the top level of `.svelte` files; reactivity couldn't easily move into shared `.js` files, and `$:` reactive statements had subtle ordering issues.
- 🎯 **Svelte 5 runes** (`$state`, `$derived`, `$effect`, `$props`) switched to **signals under the hood**. They work anywhere (including `.svelte.js` files) and give fine-grained updates for nested objects and arrays.

```svelte
<script>
  let todos = $state([]);
  let left = $derived(todos.filter(t => !t.done).length);
  $effect(() => { document.title = `(${left}) Todos`; });
</script>
```

### Feature 11.3: Scoped Styles and Built-In Transitions

- Styles in a component are **scoped automatically** (by hashed class), and unused CSS selectors are flagged and removed.
- `transition:fade`, `animate:flip`: animation primitives built into the compiler.

## SolidJS (1.0 in 2021)

### Feature 11.4: Components Run Once + Fine-Grained Signals

- 🎯 **Solves:** React's model re-runs the whole component function on every state change, so it needs memoization and dependency arrays and has stale-closure bugs.
- ⚙️ **How it works:**
  - A component function **runs exactly once** to set things up.
  - JSX is compiled into **real DOM templates** (cloned with `cloneNode`, which is very fast) plus small **effects** bound to specific nodes.
  - When a signal changes, **only the effects reading it re-run**. That's typically one text node or one attribute.

```jsx
function Counter() {
  const [count, setCount] = createSignal(0);
  console.log('runs once');                         // never logs again
  return <button onClick={() => setCount(count() + 1)}>{count()}</button>;
  //                                                  ↑ only this text node updates
}
```

## Signals: The Shared Model (2020s)

### Feature 11.5: Signals Everywhere

- 🎯 **Solves:** virtual DOM re-rendering and dirty checking both do **more work than necessary**. Signals know **exactly** what depends on what.
- ⚙️ **How it works** (the Knockout idea from 2010, refined). Here's a working signals system in about 25 lines:

```js
let currentObserver = null;

function signal(value) {
  const subscribers = new Set();
  const read = () => {
    if (currentObserver) subscribers.add(currentObserver);   // 1. reading = subscribing
    return value;
  };
  const write = next => {
    value = next;
    [...subscribers].forEach(fn => fn());                   // 2. writing = notifying
  };
  return [read, write];
}

function effect(fn) {
  const run = () => {
    currentObserver = run;      // mark "I am the one reading now"
    fn();
    currentObserver = null;
  };
  run();
}

// usage
const [count, setCount] = signal(0);
effect(() => { document.getElementById('out').textContent = count(); });
setCount(5);   // only that one effect re-runs
```

**Who uses signals today:** SolidJS, Preact Signals, Vue (`ref` is a signal), Angular Signals, Svelte 5 runes, Qwik. A **TC39 proposal** aims to add signals to JavaScript itself so frameworks could share one implementation.

---

# Stage 12: Back to the Server: Meta-Frameworks (2016–present)

**Meta-frameworks** (Next.js, Nuxt, SvelteKit, Remix / React Router v7, Astro, Analog, SolidStart) build on a UI framework and add routing, server rendering, data loading, and deployment conventions.

### Feature 12.1: Server-Side Rendering (SSR)

- 🎯 **Solves:** client-rendered SPAs send an empty `<div id="root">`, so users see a blank screen until JS downloads and runs, and early search crawlers saw no content.
- ⚙️ **How it works:**
  1. A request hits the server.
  2. The server **runs your components** (in Node) and produces a complete **HTML string**.
  3. The browser displays real content **immediately** (fast First Contentful Paint).
  4. JS loads in the background and **hydrates** (next feature).

### Feature 12.2: Hydration

- 🎯 **Solves:** server HTML is just a picture; buttons don't work until JS takes over.
- ⚙️ **How it works:** in the browser, the framework **runs the components again**, builds its internal tree, matches it against the existing server-rendered DOM (instead of recreating it), and attaches event listeners.

```
Server: render components → HTML                     (work #1)
Client: download ALL component JS → render again →
        match DOM → attach listeners                 (work #2, the cost)
```

- ⚠️ **The hydration problem:**
  - The same work is done **twice**, and **all** component JS still ships.
  - The page **looks** ready but **isn't interactive** until hydration finishes (the "uncanny valley").
  - **Hydration mismatches:** if server and client render differently (dates, `Math.random()`, `window` checks), you get errors and flickers.

### Feature 12.3: Static Site Generation (SSG) and Incremental Static Regeneration (ISR)

- 🎯 **Solves:** SSR renders **on every request**, which costs server CPU, even when content rarely changes.
- ⚙️ **How it works:**
  - **SSG:** render all pages to HTML **at build time**; serve plain files from a CDN (very fast, very cheap).
  - **ISR (Next.js):** serve the static page, and **regenerate it in the background** after a time limit or on demand, so content stays fresh without full rebuilds.

### Feature 12.4: Streaming SSR

- 🎯 **Solves:** with classic SSR, the slowest data fetch delays the entire page.
- ⚙️ **How it works:** the server sends HTML in **chunks** over one HTTP response. The shell and fast parts go first, with `<Suspense>` fallbacks for slow parts. When slow data resolves, the server streams that HTML plus a tiny inline script that swaps it into place.

### Feature 12.5: File-Based Routing and Data Loaders

- 🎯 **Solves:** route configuration boilerplate and client-side fetch waterfalls (component renders → then fetches → child renders → then fetches...).
- ⚙️ **How it works:**
  - The **folder structure is the router**: `app/blog/[slug]/page.tsx` → `/blog/my-post`.
  - **Loaders** (Remix / React Router, SvelteKit `load`, Nuxt `useFetch`) fetch data for **all** matched nested routes **in parallel**, on the server, **before** rendering.
  - **Actions** handle form `POST`s on the server, then the framework re-runs loaders automatically. Forms work even before JS loads (progressive enhancement).

### Feature 12.6: Islands Architecture / Partial Hydration (Astro, 2021)

- 🎯 **Solves:** most pages (blogs, docs, stores) are **mostly static**, yet SPAs hydrate the **entire** page.
- ⚙️ **How it works:** the page is rendered to static HTML with **zero JS by default**. You mark only interactive components as "islands"; each island ships and hydrates **independently**, on a schedule you choose.

```astro
<Header />                                  <!-- static HTML, 0 KB JS -->
<Article />                                 <!-- static HTML, 0 KB JS -->
<ImageCarousel client:visible />            <!-- hydrates when scrolled into view -->
<BuyButton client:load />                   <!-- hydrates immediately -->
```

Astro is also **framework-agnostic**: islands can be React, Vue, Svelte, or Solid on the same page.

### Feature 12.7: Resumability (Qwik)

- 🎯 **Solves:** even islands **re-run** component code on the client to hydrate.
- ⚙️ **How it works:** the server **serializes** the app state **and** the location of every event handler into the HTML. The browser loads a tiny (~1 KB) loader with one global listener. When you click, it downloads **only that handler's code** and runs it. Nothing re-executes; the app **resumes** where the server left off.

```html
<button on:click="./chunk-abc.js#handleClick">Add to cart</button>
```

### Feature 12.8: React Server Components in Meta-Frameworks (Next.js App Router, 2023)

- 🎯 **Solves:** SSR still shipped and hydrated **every** component's JS.
- ⚙️ **How it works:** covered in **Feature 7.12**. Server Components render on the server and send **no JS**; only `'use client'` components hydrate. Combined with streaming, the page arrives progressively, and the JS bundle contains only the interactive parts.

```
         SSR (classic)              Islands / RSC              Resumability
Ships:   all component JS           only interactive parts     only handlers, on demand
Client:  re-runs everything         re-runs islands            re-runs nothing
```

---

# Stage 13: The Platform Catches Up (2008–present)

While frameworks evolved, **browsers absorbed the best ideas** as standards.

| Feature (year) | Replaced / inspired by | What it solves | How it works |
|---|---|---|---|
| `querySelector` / `querySelectorAll` (~2008–09) | jQuery's `$()` / Sizzle | Find elements with CSS selectors | Native selector engine in the browser |
| `classList` (~2011) | `.addClass()` | Easy class manipulation | `el.classList.add/remove/toggle` |
| `JSON.parse` (ES5, 2009) | `eval()` | Safe JSON parsing | Native strict parser |
| CSS transitions/animations (~2012) | `.animate()` | Smooth animations | GPU-accelerated, declarative CSS |
| `requestAnimationFrame` (~2012) | `setInterval` animations | Smooth, battery-friendly animation | Callback runs right before the browser's next repaint |
| Promises (ES2015) | jQuery Deferreds | Composable async | `.then()` chains, `Promise.all`; callbacks queued as **microtasks** |
| `let` / `const`, classes, arrow functions (ES2015) | IIFE, prototype boilerplate | Block scope, readable OOP, lexical `this` | Language-level syntax |
| ES Modules (2015; browsers ~2018) | CommonJS / AMD | Standard modules | Static `import` / `export` |
| `fetch()` (~2015) | `$.ajax`, XHR | Simpler, promise-based network requests | `const res = await fetch(url)` |
| `async` / `await` (ES2017) | Promise chains, callback hell | Async code that reads like sync code | Syntax sugar over promises; function pauses at `await` |
| Web Components (v1, ~2018–2020) | jQuery plugins, framework components | Native reusable elements | Custom Elements + Shadow DOM (encapsulated DOM and CSS) + `<template>` |
| CSS Grid (2017), Flexbox (~2015) | Float hacks, table layouts | Real layout systems | Native 1D / 2D layout |
| CSS custom properties (~2017) | Sass variables | Runtime theming | `--brand: blue; color: var(--brand)` |
| Optional chaining `?.`, `??` (ES2020) | `a && a.b && a.b.c` | Safe property access | Short-circuit on null/undefined |
| `<dialog>`, `popover` (2022–2024) | Modal and tooltip libraries | Accessible overlays | Native top layer, focus handling, Esc to close |
| `:has()`, container queries (2023) | JS-based styling logic | Parent selectors, component-responsive CSS | `.card:has(img)`, `@container (min-width: 400px)` |
| View Transitions API (2023–2025) | Animation libraries, SPA routers | Animated page and state transitions | Browser snapshots old/new states and animates between them |

**A Web Components example:**

```js
class MyCounter extends HTMLElement {
  #count = 0;
  connectedCallback() {
    this.attachShadow({ mode: 'open' }).innerHTML = `
      <style>button { color: green; }</style>   <!-- scoped to this component -->
      <button>0</button>`;
    const btn = this.shadowRoot.querySelector('button');
    btn.addEventListener('click', () => btn.textContent = ++this.#count);
  }
}
customElements.define('my-counter', MyCounter);
// usage in any HTML, any framework: <my-counter></my-counter>
```

> Web Components give you **encapsulation and reuse** natively, but **not** reactive state management or declarative rendering. That's why libraries like **Lit** add reactive properties and efficient templates on top.

---

# Master Summary Table

| Stage / Framework | Key feature | Problem it solved | How it works (one line) | Problem it left behind |
|---|---|---|---|---|
| Static web | Links, forms | Sharing documents, sending input | HTTP request → new page | Every action = full reload |
| CGI / PHP | Server-generated HTML | Personalized pages | Program prints HTML per request | Dynamic only on the server |
| JavaScript | In-browser scripts | Instant feedback (validation) | Engine + single-threaded event loop | Quirky language, no DOM standard |
| DOM L1/L2 | Full tree, `addEventListener`, bubbling | Reach and react to every element | Node tree + 3-phase event propagation | Verbose API, IE differences |
| `innerHTML` | String → DOM | Verbose node creation | Browser parses string, replaces children | XSS, destroys DOM state |
| AJAX | `XMLHttpRequest` | Update without reload | Async request, callback via event loop | Callback hell, JS owns the UI |
| Prototype.js | Native extensions | Missing utilities | Modify built-in prototypes | Prototype pollution |
| jQuery | `$()`, chaining, normalization, plugins | Browser chaos, verbose DOM | Wrapper object + feature detection + `return this` | Spaghetti code, manual state sync |
| Templates | Handlebars / Mustache | String concatenation | Template compiled to function → HTML string | Still `innerHTML`, still manual |
| Module patterns | IIFE, CommonJS, AMD | Global scope collisions | Closures / module loaders | Competing formats |
| Backbone | Models + events, Views, Router | No structure | Observer pattern, `.set()` triggers events | Manual render, zombie views |
| Knockout | Observables + auto dependency tracking | Manual DOM updates | Reads register dependencies (signals ancestor) | Verbose function-call syntax |
| AngularJS | Two-way binding, DI, directives | Sync with zero code | Dirty checking digest loop | Slow at scale, unclear data flow |
| Ember | Conventions, router-first, CLI | Inconsistent app structure | File names = wiring | Heavy, steep learning curve |
| React | Components, JSX, virtual DOM, one-way flow | N × M sync, unpredictable flow | Re-render → diff → patch minimal DOM | Runtime cost, needs ecosystem |
| Flux / Redux | Single store, pure reducers | Shared state drift | Actions → reducer → new state | Boilerplate |
| React Fiber | Interruptible rendering | UI freezes on big renders | Linked fibers, pausable work loop | Complexity |
| React Hooks | `useState`, `useEffect`, custom hooks | Classes, wrapper hell | Hook slots by call order | Stale closures, manual memo |
| React 18 | Transitions, Suspense | Urgent vs slow updates | Priority scheduling | |
| React 19 + Compiler | Server Components, Actions, auto memo | Shipping all JS, memo boilerplate | Server-only components, build-time optimization | |
| Vue 2 | Templates, getter/setter reactivity, SFCs | AngularJS weight, dirty checking | `defineProperty` tracks reads/writes | Can't detect new props |
| Vue 3 | Proxy reactivity, Composition API, compiler hints | Vue 2 blind spots, mixins | Proxy + patch flags + static hoisting | |
| Angular 2+ | TS, DI, RxJS, Zone.js, AOT/Ivy | Enterprise scale, `$apply` | Patched async APIs trigger top-down checks | Zone overhead, checks too much |
| Angular 16+ | Signals, control flow, zoneless | Coarse change detection | Fine-grained dependency tracking | |
| Build tools | npm, webpack, Babel, TS, Vite, HMR | Modules, new syntax, slow dev | Dependency graph, AST transforms, native ESM dev server | Config complexity (eased by Vite) |
| Svelte | Compiler, runes | Runtime + diffing overhead | Compile to direct DOM updates | Smaller ecosystem |
| SolidJS | Run-once components + signals | Re-render cost, stale closures | Effects bound to exact DOM nodes | Smaller ecosystem |
| SSR | Server HTML | Blank screens, SEO | Run components on the server | Hydration cost |
| SSG / ISR | Prebuilt pages | SSR cost per request | Render at build / regenerate in background | Not for highly dynamic pages |
| Streaming | Chunked HTML | Slowest fetch blocks page | Send shell first, stream rest | |
| Islands (Astro) | Partial hydration | Hydrating static content | Zero JS default, hydrate islands only | Cross-island state is harder |
| Qwik | Resumability | Hydration re-execution | Serialize state + handler refs, lazy-load on interaction | New mental model |
| Platform | `fetch`, Promises, ESM, Web Components, modern CSS | Need for jQuery and many libraries | Built into browsers | Still no built-in reactive rendering |

---

## The Big Patterns to Remember

1. **Every feature exists because of a specific pain.** Learn the pain first, and the API makes sense.
2. **Three ways to detect changes**, a theme that keeps returning:

   | Approach | Who | Idea |
   |---|---|---|
   | **Dirty checking** | AngularJS, Angular (Zone.js) | Compare everything after events |
   | **Virtual DOM diffing** | React, Vue, Preact | Re-render a description, diff it, patch the DOM |
   | **Fine-grained reactivity (signals)** | Knockout → Vue, Solid, Svelte 5, Angular Signals, Qwik | Track exactly who reads what; update only them |

3. **Work keeps moving earlier**: runtime → **compile time** (JSX, AOT, Svelte, React Compiler) and client → **server** (SSR, RSC, resumability).
4. **The platform absorbs the best ideas**: jQuery → `querySelector`/`fetch`; components → Web Components; signals → a TC39 proposal.
5. **Old ideas return in better forms**: server-rendered HTML (1995) → SSR / RSC (2020s); Knockout observables (2010) → signals everywhere (2020s).

---

*Next suggested topics: the browser rendering pipeline in depth, the JavaScript event loop (tasks vs microtasks), and building a tiny virtual DOM with keyed diffing from scratch.*
