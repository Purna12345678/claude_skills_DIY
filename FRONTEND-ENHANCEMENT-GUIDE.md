# Frontend Enhancement Guide

A detailed, self-contained guide to improving the React frontend (`EmpMagement-Frontend/`) in four areas: **scaling and optimisation, speed and reliability, security, and failure handling**. It has three kinds of content:

- **Project findings**: problems and opportunities found by reading the current code (Parts 2 to 9). Each has an id, evidence, a fix and an impact rating.
- **General situations**: scenarios that hit almost any web application, whether or not this project has them yet (Part 10 and the "General" subsections). They are included so the team recognises them before they appear.
- **Playbooks and reference**: measurement recipes, checklists, sample configurations and a roadmap (Parts 11 to 16).

> **Status of this document.** It is a menu, not a plan. Nothing here has been implemented. Feasibility, effort and the project's own rules (`CLAUDE.md`, `PLAN.md`) were deliberately **not** used as filters, so some items conflict with them (listed in [Part 14](#14-items-that-conflict-with-current-project-rules)). Move an item into `PLAN.md` before building it. A shorter, table-only version of the project findings is in `EmpMagement-Frontend/FRONTEND-IMPROVEMENT-IDEAS.md`; this guide supersedes it where they differ.

**Evidence tags used throughout**

| Tag | Meaning |
|---|---|
| **[code]** | Seen directly in the source of this project |
| **[measured]** | Measured on this project's build or reported by the team |
| **[framework]** | Known behaviour of the browser, React, Vite, HTTP or a standard; not tested in this project |
| **[research]** | From the web sources listed in [Part 16](#16-sources) |
| **[general]** | A situation common to web applications; not claimed to exist in this project |
| **[idea]** | An enhancement, not a defect |

**Impact:** **H** = could cause wrong data, a security hole, an outage or a large score effect. **M** = a real gap or friction. **L** = polish.

## Contents
1. [Snapshot of the current frontend](#1-snapshot-of-the-current-frontend)
2. [Bugs and weak spots in the current code](#2-bugs-and-weak-spots-in-the-current-code)
3. [Core Web Vitals and loading performance](#3-core-web-vitals-and-loading-performance)
4. [Runtime performance and scaling the UI](#4-runtime-performance-and-scaling-the-ui)
5. [Reliability and failure handling](#5-reliability-and-failure-handling)
6. [Security](#6-security)
7. [Data, state and caching](#7-data-state-and-caching)
8. [Accessibility and UX](#8-accessibility-and-ux)
9. [Testing, quality and delivery](#9-testing-quality-and-delivery)
10. [System-design scenarios](#10-system-design-scenarios)
11. [Observability and operations](#11-observability-and-operations)
12. [Architecture decisions to make early](#12-architecture-decisions-to-make-early)
13. [Roadmap](#13-roadmap)
14. [Items that conflict with current project rules](#14-items-that-conflict-with-current-project-rules)
15. [Appendices: samples and checklists](#15-appendices-samples-and-checklists)
16. [Sources](#16-sources)
17. [Research addendum: verified findings, corrections and new guidance](#17-research-addendum-verified-findings-corrections-and-new-guidance)

---

## 1. Snapshot of the current frontend

### 1.1 Stack and structure [code]

| Area | Fact |
|---|---|
| Framework | React 19, TypeScript 6, Vite 8, React Router 7 (declarative `BrowserRouter`, not data routers), React Compiler plugin on |
| Dependencies | Only `react`, `react-dom`, `react-router-dom` at runtime; no data library, no form library, no UI library |
| Source size | About 4,400 lines in `src/` |
| Layers | `services/` (one `apiClient`, one service per area), `features/` (pages and forms), `components/ui` (reusable primitives), `hooks/`, `context/` (auth), `routes/` (guards), `types/` (hand-written DTO shapes), `utils/` |
| Session | `sessionStorage` key `taskmanagement.session` holding `{ token, expiresAt, user }` |
| API address | `VITE_API_BASE_URL` baked in at build time (`.env`, template `.env.example`) |
| Data loading | One hook, `useFetch`; fetchers must be stable; GETs are never aborted; stale answers are ignored; request starts after `setTimeout(0)` |
| Paging | Only the Tasks page (25 per page, `X-Total-Count`); projects and employees are unpaged |
| Tests | None |
| CI | None described |

### 1.2 Build output [measured]

| File | Raw | Gzip | Brotli |
|---|---|---|---|
| `dist/assets/index-*.js` | 326,528 B | 101,441 B | 87,334 B |
| `dist/assets/index-*.css` | 12,613 B | 3,186 B | 2,738 B |
| `dist/index.html` | tiny: `<div id="root">` plus one module script and one stylesheet |

The `public/` folder holds `favicon.svg` and `icons.svg` (about 5 KB). There are no web fonts and no images.

### 1.3 What is already good [code]

Several things I first suggested turned out to exist. Keep them:

- `loadSession()` already rejects an expired token before any request.
- A skip-to-content link exists in `AppLayout`.
- `Alert` uses `role="alert"` for errors and `role="status"` otherwise.
- Forms, delete dialogs and the inline status select are disabled while a request runs (double submits are mostly covered).
- `apiClient` has a 30 s timeout, covers body download with the same timeout, reports an empty base URL clearly, and distinguishes timeout from abort.
- A 401 on a signed-in request logs out; login is excluded from that handler.
- `useFetch` ignores stale answers, so a slow old answer can never overwrite a newer one.
- `Modal` uses the native `<dialog>` (focus trap, Esc, inert background).
- `getFormErrors` makes sure an API error is never silent (field or form alert).
- Tasks are paged, filters are debounced, API search is escaped on the server.
- CLS is 0.00 and TBT is 29 ms in the latest report; the layout-shift fix (`grid-template-rows: auto 1fr`) is in place.
- Route-level code splitting was tried and measured worse; the decision is recorded.

### 1.4 Latest Lighthouse report [measured]

| Metric | Value | Rating given |
|---|---|---|
| LCP | 5,722 ms | Critical |
| FCP | 3,105 ms | High |
| Speed Index | 3,416 ms | Medium |
| TBT | 29 ms | Excellent |
| CLS | 0.00 | Excellent |

The project's first Lighthouse run (see `.claude/skills/frontend-performance-optimizer/SKILL.md`) had every route scoring 91-100, `/login` LCP 0.76 s and `/tasks` about 2.45 s. **The two runs disagree, so the conditions differ** (route, hosting, compression, throttling or API state). Part 3 starts with finding out which.

---

## 2. Bugs and weak spots in the current code

| Id | Observation | Why it matters | Solution | Impact |
|---|---|---|---|---|
| B1 | **Every reload blanks the table** [code]. `useFetch` reports `isLoading` whenever `version` changes, and `Table` then renders only "Loading…" instead of the rows (`hooks/useFetch.ts`, `components/ui/Table.tsx`). | Changing one task's status replaces the whole list with a spinner: flicker, lost scroll position, layout shift. | Keep the previous data while revalidating; expose `isRefreshing` separately; dim the rows or show a thin progress bar. | M |
| B2 | **A non-JSON success crashes `getPage`** [code]. `send` sets `data = null` when the body is not JSON; `getPage` then reads `data.length`; `get` returns `null as T`. | A proxy or captive portal answering 200 with HTML produces a raw `TypeError` instead of a readable error. | Check `Content-Type` on a 2xx and throw `ApiError('Unexpected response from the server')`; validate the shape of critical responses. | M |
| B3 | **The task form loads whole projects to read the members** [code]. `TaskForm` calls `projectService.get(projectId)` (`ProjectDetailsDto`, which embeds every task) and keeps only `.members`. | Payload grows with the project's task count to deliver a list of names. | Backend: `GET /projects/{id}/members`, or include members in the project list. Never embed unbounded collections in a parent DTO. | M |
| B4 | **A filter change causes a wasted request** [code]. `changeFilter` resets `page` immediately, but the fetcher changes only after the 300 ms debounce, so page 1 is requested with the old search, then again with the new one. | Double requests and a flash of wrong results. | Debounce the whole filter object; reset the page in the same state transition. | L |
| B5 | **The stored session is trusted blindly** [code]. `JSON.parse(raw) as StoredSession` has no shape check. An unparsable `expiresAt` gives `NaN <= Date.now()`, which is `false`, so the session is accepted; `AuthProvider` then calls `setTimeout(logout, NaN)`, which fires at once. | Tampered or corrupt storage causes odd behaviour (accepted session, immediate logout). | Validate with a small schema; treat an unparsable date as expired. | L |
| B6 | **`setTimeout` overflow and sleep drift** [code][framework]. A delay above 2^31 ms (about 24.8 days) fires immediately; timers pause while a laptop sleeps, so the UI can stay "signed in" after the token died. | Wrong logout timing. Tokens are short (60 minutes), so latent today. | Clamp the delay; re-check `expiresAt` on `visibilitychange` and `focus`. | L |
| B7 | **The role comes from the stored login payload** [code]. `isAdmin` reads `session.user.role`; nothing re-validates it; only 401 is handled, not 403. | A demoted user keeps seeing admin pages until a request fails; editing storage in devtools shows admin UI (cosmetic: the API still refuses). | `GET /me` on start and on focus; treat 403 as "refresh identity"; have the API return per-row `allowedActions`. | M |
| B8 | **A backdrop click can close a modal by accident** [code]. `Modal` closes when `event.target === event.currentTarget` on `click`, so selecting text in an input and releasing the mouse outside the panel closes the dialog. | Lost user input. | Track `mousedown` and `mouseup` targets; add an unsaved-changes guard for Esc, backdrop and X. | M |
| B9 | **Types and validation limits are copied by hand** [code]. `types/*.ts`, the `200` and `2000` limits in `TaskForm`, and the enum lists mirror the backend manually. | The backend changes and the frontend breaks at runtime, or accepts what the API rejects. | Generate types from OpenAPI (`openapi-typescript`); share limits as generated constants; contract test in CI (the `backend-frontend-compatibility-guard` skill). | M |
| B10 | **Pickers do not scale** [code]. `useAllEmployees` fetches every employee when a form opens; `CheckboxList` renders every option and calls `selected.includes` inside a map (O(n²)); the employees and projects lists are unpaged. | Slow and heavy at thousands of employees. | Async search combobox with server-side search; a `Set` of selected ids; virtualised lists; paging for employees and projects. | M |
| B11 | **Session expiry loses work** [code]. The logout timer fires while a form is open. | Lost input, no warning. | Warn 60 s before expiry ("Stay signed in?"), refresh the token, keep a draft of the open form. | M |
| B12 | **"Today" differs between server and browser** [code]. The API computes overdue against the UTC date; users see local dates. | A task due today can look overdue in some time zones. | Send the client's date, or label the dashboard as UTC. | L |
| B13 | **Pagination edge cases** [code]. Only `tasks.length === 1 && page > 1` is handled after a delete; if others delete tasks, the current page can become empty. | "This page is empty" with no automatic recovery. | Clamp the page whenever `totalCount` falls below it. | L |
| B14 | **The error model is a string** [code]. `useFetch` stores `getErrorMessage(error)` and drops the `ApiError`, so pages cannot tell 404 from 500 from offline. | No page can choose the right recovery (retry, redirect, field error, "deleted by someone else"). | Keep the error object; define a typed taxonomy (Part 5.1). | M |
| B15 | **Tidy-ups** [code]. `getFieldErrors` in `services/apiError.ts` duplicates `getFormErrors`; the `setTimeout(0)` in `useFetch` is a StrictMode workaround; clickable `tr[tabindex]` has no role; confirm `SidebarNavItem` renders a real `<a>` (middle-click, open in new tab). | Dead code and weaker semantics. | Remove the unused helper; use a real link in the first cell of clickable rows. | L |
| B16 | **Debounce is applied but not paired with cancellation** [code]. `useFetch` never aborts, so rapid typing still leaves several requests in flight on the server; only their answers are ignored. | Server work is wasted (accepted by design: aborting caused `OperationCanceledException` noise). | Keep the decision; reduce the cost by raising the debounce, by a minimum search length, or by fixing the backend noise (treat client abort as non-error, which `CLAUDE.md` says already happens) and then allowing aborts. | L |
| B17 | **Dates and numbers are formatted with the browser locale only** [code]. `formatDate` uses `toLocaleDateString(undefined, ...)`; labels are English. | Mixed language and format for non-English users. | Pick one locale policy; use `Intl` with an explicit locale; i18n later (Part 10.5). | L |

---

## 3. Core Web Vitals and loading performance

### 3.1 The metrics, in plain words [general]

| Metric | What it measures | "Good" threshold (field, p75) | Notes |
|---|---|---|---|
| **TTFB** | Time until the first byte of the HTML arrives | at most 0.8 s | Not a Core Web Vital but feeds every other metric |
| **FCP** | First time any text or image paints | at most 1.8 s | In a client-rendered app, cannot happen before the JavaScript runs |
| **LCP** | When the largest visible element finishes painting | at most 2.5 s | Poor above 4 s. Dominated by render delay in SPAs |
| **Speed Index** | How quickly the visible area fills in | Lighthouse lab only | Improves with early paint of real content |
| **TBT** | Main-thread blocking between FCP and interactive | Lighthouse lab proxy for responsiveness | The field metric is **INP** |
| **INP** | Latency of interactions (click, tap, key) across the visit | at most 200 ms; poor above 500 ms | A Core Web Vital since 2024; replaced FID |
| **CLS** | Unexpected layout movement | at most 0.1 | Poor above 0.25 |

**Lighthouse score weights** [research]: LCP 25 %, TBT 30 %, CLS 25 %, FCP 10 %, Speed Index 10 %. With TBT and CLS already perfect, **LCP is almost all of the remaining score**; FCP and Speed Index together are 20 % and usually improve with the same fixes.

**Lab versus field** [general]: Lighthouse is a lab test on a simulated slow phone (mobile preset: about 1.6 Mbps, 150 ms RTT, 4x CPU slowdown). Real users have a spread of devices and networks. The lab is for finding causes; the field (Real User Monitoring, CrUX) is for knowing whether users are affected. Both are needed (Part 11).

### 3.2 How LCP is made of four parts [research]

| Subpart | What it is | In this app |
|---|---|---|
| TTFB | Navigation start to first HTML byte | Small for a static host; large if redirects, distance, or a cold server |
| Resource load delay | Gap between TTFB and when the browser starts fetching the LCP resource | For text there is no separate resource; the "resource" is the data that fills the element |
| Resource load duration | Download of that resource | The JS bundle, then the API response |
| Element render delay | From resource ready to element painted | **The big one here**: nothing can paint until JS has downloaded, parsed, run, and the API has answered |

The LCP element here is text or a table cell, not an image. Its path is: HTML, then JS and CSS, then React renders, then the API call, then the data renders.

### 3.3 First step: find out what produced the numbers

Before changing anything, record:

1. **Which route** (login, dashboard, tasks, employees, projects)?
2. **How was it served** (`vite preview`, nginx, a cloud host, a CDN)?
3. **Which Lighthouse settings** (mobile or desktop, throttling profile, cold cache)?
4. **API state** (warm or cold, local or remote, data volume)?
5. **Signed in or not?** (`/login` is the only route Lighthouse can audit without a session; the skill's `lighthouse-run.mjs` signs in first.)

Then follow the project's workflow: 3 runs per route, report the median, same conditions before and after.

### 3.4 Findings and fixes

| Id | Observation | Solution | Expected effect | Impact |
|---|---|---|---|---|
| P1 | **Compression and caching are hosting settings, and `vite preview` is not a production server** [code][framework]. On the mobile profile, 326 KB raw is about 1.6 s of download; gzip is about 0.5 s; brotli about 0.45 s. **Hypothesis, not yet verified: this alone may explain most of FCP 3.1 s.** | Verify with `curl -sI -H "Accept-Encoding: gzip, br" <url>/assets/<file>.js` and look for `Content-Encoding`. Serve brotli or gzip for JS, CSS and SVG; `Cache-Control: public, max-age=31536000, immutable` on `/assets/*`; `no-cache` on `index.html`; HTTP/2 or 3. | FCP, LCP and Speed Index together; about 70 % less JS transfer | H |
| P2 | **The first HTML is empty** [code]. FCP in a client-rendered app cannot happen before the JS runs [research]. | **Cheap:** inline the critical CSS and a static app shell in `index.html` (header bar, sidebar, skeleton) with dimensions identical to the real layout so CLS stays 0.00. **Fuller:** prerender at build time (render the React tree to HTML and inject it); server and client trees must match, and `React.lazy` inside a prerendered route causes hydration bailouts [research]. | FCP and Speed Index. **Honest limit:** a skeleton does not move LCP if the largest element still arrives by JS and API. Reported gains vary (LCP 8.1 s to 3.4 s in one write-up; FCP 3.53 s to 2.92 s in another) and are anecdotal. This app is behind a login with no SEO need, so the shell route fits better than full prerendering. | H |
| P3 | **A request waterfall gates the LCP element** [code]. The data request starts only after the whole bundle has downloaded, parsed and mounted, then waits one tick (`setTimeout(0)`); the dashboard makes two calls (`/api/dashboard/summary`, `/api/projects`). | Start the first request from a tiny inline script in `index.html` when a session exists, keep the promise on `window`, and let `useFetch` adopt it; merge the dashboard's two calls into one; remove the `setTimeout(0)` once a data layer replaces it; render cached data first (stale-while-revalidate), then refresh. | LCP | H |
| P4 | **326 KB of JS blocks first render** [code]. About 273 kB of the entry is React, React Router and shared UI (project notes). Route-level `React.lazy` was tried and measured **worse**: do not repeat it. | Split vendor code with Rolldown's chunk-splitting controls (Vite 8 changed the manual-chunk configuration: read the migration guide) for cross-deploy caching, not for first load; list the first screen's chunks as `modulepreload`; inspect the bundle with a visualiser. "Unused JavaScript" in Lighthouse is mostly framework code here: do not chase it. | Small on first load | M |
| P5 | **No Early Hints and no preconnect** [code][research]. | If the host supports it, send `103 Early Hints` with `Link: </assets/index-xxx.js>; rel=modulepreload` and `rel=preconnect` to the API origin (nginx, Apache, Cloudflare, Fastly and Node support it). Project notes recorded preconnect as noise on plain-HTTP localhost; re-measure over real HTTPS. A same-origin `/api` reverse proxy removes the TLS handshake and the CORS preflight on the first call. | TTFB and discovery | M |
| P6 | **The API shapes LCP** [code]. `GET /api/projects` returned 46 kB for 117 test projects; response compression is off by default (`ResponseCompression:Enabled`); the first query after a cold start is slow. | Backend: enable response compression, add a lighter lookup endpoint for pickers, cache the summary for 10-30 s, warm the JIT and the connection pool (see the backend's `SCALING-GUIDE.md`). | LCP | M |
| P7 | **Small things** [framework]. The CSS is 3 KB gzip. | Inline it or `preload as="style"` (one round trip); `fetchpriority="high"` only if an image ever becomes the LCP element (it targets images); always run 3 times and report the median; close other heavy programs while measuring. | Small | L |

### 3.5 What the research says not to do [research]

- **Speculation Rules** (`<script type="speculationrules">`): Chrome advises against them for single-page apps; they are built for document navigations and do not cover in-app route changes.
- **Optimising TBT or CLS:** both are already excellent. Do not trade them away.
- **A framework migration** (Next.js, Remix, Astro): many posts recommend it, but for an authenticated dashboard without SEO needs it costs far more than P1 to P3 and gains little beyond them.
- **Hiding content until after load** or other tricks that only fool Lighthouse (the project skill forbids them).

### 3.6 Not confirmed

Lighthouse 13's new "insights" audits and any built-in critical-CSS inlining in Vite 8 were not found in official sources, so nothing specific is recommended. The "1 to 3 s" gains quoted for prerendering are vendor or personal benchmarks, not controlled studies. Measure on this app.

### 3.7 Order of work

1. P1: check `Content-Encoding` and cache headers on whatever serves the page.
2. P2: inline shell and critical CSS.
3. P3: early dashboard request and one merged dashboard call.
4. P6: API response compression and a smaller project payload.
5. P5: Early Hints, preconnect or a same-origin proxy, re-measured over HTTPS.

Re-measure after each step; stop when the targets in the skill are met (FCP at most 1.8 s, LCP at most 2.5 s, Speed Index at most 3.4 s, TBT at most 200 ms, CLS at most 0.1).

### 3.8 General loading-performance situations [general]

These do not exist in this project today, but any web app meets them. Keep them as a checklist when the app grows.

| Situation | Problem | Remedy |
|---|---|---|
| **Large hero image is the LCP element** | Late discovery and a big download | Preload it, `fetchpriority="high"`, never `loading="lazy"` on it, responsive `srcset`, AVIF or WebP, correct dimensions |
| **Web fonts** | Invisible text (FOIT) or layout shift when the font swaps | `font-display: swap` or `optional`, preload the one critical font, subset it, self-host, match fallback metrics (`size-adjust`) |
| **Third-party scripts** (analytics, chat, tag managers) | Block the main thread, add connections, can break privacy and CSP | Load after interaction or idle, `async` or `defer`, self-host where licence allows, budget them, review regularly |
| **Images below the fold** | Wasted bytes | `loading="lazy"` and explicit `width` and `height` to reserve space |
| **Layout shift from late content** | CLS regressions | Reserve space with skeletons of the final size, set media dimensions, avoid inserting content above existing content |
| **Long main-thread tasks** | Poor INP and TBT | Break work into chunks (`scheduler.yield`, `requestIdleCallback`), move heavy work to a Web Worker, virtualise long lists |
| **Hydration cost** (if SSR is ever added) | Page looks ready but does not respond | Partial or selective hydration, streaming, server components, smaller islands |
| **HTTP cache misuse** | Users re-download unchanged files, or get stale files after a deploy | Hashed filenames with `immutable`; `no-cache` plus ETag on HTML; never cache API responses with user data publicly |
| **Back and forward navigation** | Reloads from scratch | Keep pages eligible for the back-forward cache: use `pagehide` instead of `unload`, and avoid `Cache-Control: no-store` on the HTML document unless it holds sensitive data (details and current Chrome behaviour in Part 17.3) |
| **Service workers** | Stale app shells after a deploy, hard-to-debug cache bugs | Versioned caches, an update-and-reload prompt, a kill switch |
| **CDN misconfiguration** | Wrong content type, no compression, cache fragmentation by query string | Test with `curl -I` from several regions; normalise the cache key |
| **Cold starts** (serverless or scaled-to-zero backends) | First request is slow | Keep minimum instances, warm-up pings, loading UI that says what is happening |
| **Resource hints misuse** | Too many preloads compete with the critical ones | Preload only what is used within seconds; prefer one or two hints; measure |
| **Performance budgets** | Regressions creep in | Fail CI when the bundle or a metric crosses a limit (Part 9.4) |

---

## 4. Runtime performance and scaling the UI

### 4.1 Project findings

| Id | Observation | Solution | Impact |
|---|---|---|---|
| V1 | **Lists are rendered in full** [code]. The projects and employees lists render every row; TBT was 50-157 ms with 117 project rows (project notes). | Page them, or virtualise (render only visible rows) | M |
| V2 | **`CheckboxList` is O(n²) and renders every option** [code]. | `Set` for selection, a search box, and virtualisation | M |
| V3 | **Every row action refetches a whole page** [code]. | Return the updated entity and patch the cache; refetch in the background | M |
| V4 | **Duplicate fetches across pages** [code]. Dashboard, projects and tasks each fetch the project list; tasks and forms fetch employees. | A shared cache with deduplication (Part 7) | M |
| V5 | **React Compiler is on** [code]. | Measure before adding `memo` or `useMemo` by hand; use the React Profiler on the Tasks page with 25 rows and on the member list | L |
| V6 | **Memory over a long session** [general]. No clean-up problems were seen: timers are cleared on unmount; check any future listeners and subscriptions | Add a leak test (open and close a page 50 times, watch heap) when realtime is introduced | L |

### 4.2 General scaling situations for the UI [general]

| Situation | Problem | Remedy |
|---|---|---|
| **A table with 100,000 rows** | Rendering and memory | Server-side paging first; virtualisation when the user needs continuous scrolling; avoid per-row heavy components |
| **Search over a large dataset** | Typing floods the API | Debounce, minimum length, cancel or ignore stale results, cache recent queries, server-side indexes |
| **Charts and big visualisations** | Main-thread cost | Canvas or WebGL for many points, downsample on the server, render off-screen |
| **Rich-text or large forms** | Input lag | Uncontrolled inputs, field-level state, avoid re-rendering the whole form per keystroke |
| **Drag and drop with hundreds of cards** (Kanban) | Jank | Virtualise columns, use transforms not layout properties, throttle |
| **Infinite lists with live updates** | Scroll jumps | Preserve scroll anchoring; show "N new items" instead of inserting under the user |
| **Heavy computation** (sorting, grouping, export) | Blocks input | Web Worker, chunked processing, do it on the server |
| **Many simultaneous timers or polls** | Battery and server load | One shared scheduler; pause when the tab is hidden; back off when idle |
| **Large JSON** | Parse cost on the main thread | Smaller payloads, field selection, pagination, streaming where supported |
| **Mobile, low-end devices** | CPU and memory limits | Test with CPU throttling, avoid layout thrash, keep the DOM small |

---

## 5. Reliability and failure handling

### 5.1 A typed error taxonomy (the foundation) [idea]

Today an error is a message string (B14). Replace it with a small set of kinds, and let each UI decision key off the kind.

| Kind | Typical cause | Retry automatically? | UI response |
|---|---|---|---|
| `Network` | No connection, DNS, CORS failure, proxy block | Yes for GET, with backoff | "Cannot reach the server" plus Retry; offline banner if the browser reports offline |
| `Timeout` | No answer in time | Yes for GET; **no** for writes | For writes: "may still have been saved, check before retrying" or verify with a read-back |
| `Unauthenticated` (401) | Expired or revoked token | No | Sign out, keep a draft, go to login |
| `Forbidden` (403) | Role changed, rule refusal | No | "You are not allowed to do this"; refresh identity |
| `NotFound` (404) | Deleted by someone else, wrong link | No | "This was deleted or moved"; navigate away |
| `Conflict` (409) | Business rule, duplicate, concurrent edit | No | Show the rule message; offer reload or overwrite for edit conflicts |
| `PreconditionFailed` (412) or `PreconditionRequired` (428) | `If-Match` mismatch or missing | No | "Changed by someone else": reload, diff, overwrite |
| `Validation` (400, 422) | Bad input | No | Field errors under fields, anything else in the form alert (`getFormErrors` already does this) |
| `RateLimited` (429) | Too many requests | After `Retry-After` | Countdown, then retry |
| `Server` (500, 502, 503, 504) | Fault or overload | GET yes, writes no | "Service problem, try again" with a reference (trace id) |
| `Aborted` | Caller left the page | n/a | Silent |

### 5.2 Findings and fixes

| Id | Observation | Solution | Impact |
|---|---|---|---|
| R1 | **No error boundary** [code]. `main.tsx` has none; a render error gives a blank page. | Boundary at the root and per route with a recovery card, "copy details" and reload; the sidebar survives a page crash. | H |
| R2 | **No retry** [code]. The first network blip or 502, 503 or 504 fails the call. | Retry idempotent GETs 2 times with jittered exponential backoff on network errors, 408, 429, 502, 503, 504; honour `Retry-After`; never retry POST, PUT, PATCH, DELETE automatically; add a global concurrency cap and a retry budget to avoid retry storms. | H |
| R3 | **A timed-out write may have succeeded** [code]. The UI only says so. | `Idempotency-Key` header on POSTs (the server dedupes within a window) and a read-back "verify" call so the UI can answer definitively. | M |
| R4 | **Only 401 is handled** [code]. | 403 → "not allowed" and identity refresh; 429 → countdown from `Retry-After`; 409 or 412 → "changed by someone else" with reload or overwrite; 404 on an open page → "this was deleted" and navigate away. | M |
| R5 | **No offline or reconnect handling** [code]. | `online` and `offline` banner; reload on reconnect; refetch on `visibilitychange` when data is older than about 60 s; fail writes fast with a clear message or queue them. | M |
| R6 | **No client circuit breaker** [idea]. | After N consecutive failures, stop hammering and show "service unavailable" with a countdown. **Caution [research]:** AWS's Builders' Library warns that circuit breakers add hard-to-test modal behaviour and can lengthen recovery, and prefers limiting retries instead. For a browser client, a bounded retry count with backoff and jitter (R2) is the safer default; add a breaker only if measurements show it helps (Part 17.3). | L |
| R7 | **A slow API shows only "Loading…" until 30 s** [code]. | Skeletons; a "taking longer than usual" hint at 5 s; per-call budgets (reads 8 s, writes 30 s); a cancel button. | M |
| R8 | **No global handlers** [code]. | `window.onerror` and `unhandledrejection` feeding one `reportError()`; show a reference (`traceId` from ProblemDetails) on every error and send an `X-Request-Id` per request. | M |
| R9 | **A deploy during use breaks open tabs** [framework]. Old tabs request chunks that no longer exist; a new API may not suit an old client. | A version header and a "new version available, reload" prompt; keep old hashed assets for N days; additive-only API changes with `/v1`. | M |
| R10 | **The bundle fails to load (CDN blip, ad blocker)** [framework]. A blank page. | A `noscript` and load-failure fallback in `index.html`, plus the error boundary. | M |
| R11 | **Blocked or full storage is swallowed** [code]. `saveSession` ignores errors; the session then lives only in memory and vanishes on refresh without explanation. | Detect it and tell the user "sessions cannot be saved in this browser". | L |
| R12 | **Delete is final in the UI** [code]. Soft delete exists on the backend, but `CLAUDE.md` says "no restore". | Undo toast and a trash view, if a restore endpoint is approved (a product decision). | M |
| R13 | **No optimistic updates** [code]. | Optimistic update with per-entity request sequencing and rollback on failure; the server returns the updated entity. | M |

### 5.3 Retry policy (recommended defaults) [idea]

| Request type | Retry? | Attempts | Backoff | Conditions |
|---|---|---|---|---|
| GET | Yes | 2 retries (3 total) | 300 ms, 900 ms, plus up to 50 % random jitter | Network error, timeout, 408, 429 (after `Retry-After`), 502, 503, 504 |
| PUT, DELETE (idempotent by definition) | Only with an idempotency or version check | 1 | Same | Only after confirming the first did not apply, or with `If-Match` |
| POST, PATCH | No (unless an `Idempotency-Key` is sent) | 0 or 1 | Same | Never blind |
| Login | No | 0 | n/a | Surface the error; never retry credentials automatically |

Cap total concurrent retries across the app (a **retry budget**, for example at most 10 % of recent requests) so a struggling server is not buried by its own clients. *The 10 % figure is a starting guess of mine, not a sourced value; the sources I found support backoff, jitter and a hard limit on attempts, and did not describe retry budgets (Part 17.3).*

### 5.4 Timeouts (recommended) [idea]

| Call | Budget |
|---|---|
| Reads (lists, details) | about 8 s, with a hint at 5 s |
| Writes | 30 s (current), with an explicit "may have been saved" message |
| Login | 15 s |
| Exports and long jobs | Do not hold a request open: start a job, poll or subscribe |

### 5.5 General failure situations [general]

| Situation | Problem | Remedy |
|---|---|---|
| **Partial page failure** | One widget fails and the whole page looks broken | Independent boundaries and per-widget retry; keep the rest usable |
| **Stale data shown as fresh** | The user acts on old information | Show "updated 2 min ago", refetch on focus, optimistic concurrency on writes |
| **Retry storms** | Clients retry in lockstep and take the server down again | Jitter, budgets, circuit breakers, server-side `Retry-After` |
| **Poison state in storage** | A bad cached value crashes the app on every load | Version stored data, validate on read, fall back to defaults, offer "reset local data" |
| **Clock changes** (user sets the wrong time) | Token and "today" logic misbehave | Use server time where it matters; tolerate skew |
| **Browser extensions** (ad blockers, translators, password managers) | Break requests, mutate the DOM, cause hydration or React errors | Do not rely on class names that blockers hide (for example "ad", "tracking"); catch errors at boundaries; test with common extensions |
| **User double-clicks, mashes Enter, uses Back during submit** | Duplicate writes, lost state | Disable while pending, idempotency keys, confirm before leaving with unsaved changes |
| **Slow or lost responses to mutations** | Unknown outcome | Idempotency plus read-back; show "pending" state, never a silent success |
| **Dependency outage** (identity provider, CDN, analytics) | The app fails because a non-critical service failed | Make third parties non-blocking; timeouts and fallbacks; do not load critical code from third-party CDNs |
| **Partial deploy** (new frontend, old API, or the reverse) | Mismatched contract | Backwards-compatible API changes, version checks, deploy order rules |
| **Failed lazy chunk load after deploy** | "Loading chunk failed" errors | Catch the import error, offer reload once, keep old assets for a while |
| **Disk, memory or storage pressure** | Storage writes fail, tabs are discarded | Handle quota errors; do not assume `localStorage` or `sessionStorage` always works |
| **Unhandled promise rejections** | Silent failures | Global handler plus lint rule `no-floating-promises` |
| **Error messages that leak details** | Stack traces or SQL shown to users | Show friendly text plus a trace id; log details server-side |

---

## 6. Security

### 6.1 Findings and fixes

| Id | Observation | Solution | Impact |
|---|---|---|---|
| S1 | **The token lives in `sessionStorage`** [code]. Readable by any script that runs on the page (XSS). Acceptable for a local-only assignment. | A short-lived access token in memory plus an HttpOnly, `Secure`, `SameSite=Strict` refresh cookie (needs backend work); until then keep tokens short-lived. | M |
| S2 | **No security headers in the repo** [code]. A Vite SPA has no server of its own. | At the host: Content-Security-Policy, `X-Content-Type-Options`, `Referrer-Policy`, `Permissions-Policy`, `frame-ancestors` (clickjacking), Trusted Types. No `dangerouslySetInnerHTML` was found, so a strict CSP should work. See the sample in Part 15.2. | H |
| S3 | **Logout is local only** [code]. The token stays valid server-side. | A revoke endpoint or a token-version claim (the backend already checks the token per request). | M |
| S4 | **The token goes to whatever `VITE_API_BASE_URL` says** [code]. | Fail the production build unless it is `https` or same-origin; attach the token only to the configured origin. | M |
| S5 | **Login hardening** [idea]. | Handle 429 and lockout with a countdown; `autocomplete="username"` and `"current-password"`; show/hide password; CAPTCHA after repeated failures; identical message and timing for unknown user and wrong password (backend). | M |
| S6 | **Role checks are scattered `isAdmin` tests** [code]. UI-only. | A permission map (`can('task.delete', task)`) fed by claims or per-row `allowedActions` from the server; the UI never decides data access. | M |
| S7 | **Account lifecycle** [idea]. | Password policy and strength meter, "change my password", forced change on first login, forgot and reset, idle timeout with a warning, "sign out of all devices", MFA or OIDC SSO if this ever leaves local use. | M |
| S8 | **Supply chain** [idea]. Caret ranges everywhere. | Lockfile review, `npm ci --ignore-scripts`, Dependabot or `npm audit` in CI, pinning, provenance checks, an SBOM. | M |
| S9 | **Lint and secret scanning** [idea]. | `eslint-plugin-security`, a rule banning `dangerouslySetInnerHTML` and `innerHTML`, gitleaks, and a CI check that no `VITE_*` variable looks like a secret. | L |
| S10 | **Future features reopen old holes** [idea]. | Sanitise any HTML or Markdown (DOMPurify); escape leading `= + - @` in CSV exports; accept only same-origin relative paths for any `returnTo`; keep PII out of query strings and logs (the email search currently goes in the URL); scrub tokens and emails from client error reports; `Cache-Control: no-store` for authenticated responses; clear caches and drafts on logout. | M |
| S11 | **Sequential ids in URLs** [code]. `/projects/42`. | The API must enforce ownership (check with `backend-frontend-compatibility-guard`); consider opaque ids. | M |
| S12 | **Server error text is shown verbatim** [code]. `toApiError` shows `problem.detail`. | Make sure the backend never puts stack traces or SQL in `detail`; show a trace id instead of internals for 5xx. | M |

### 6.2 Token storage options compared [general]

| Option | XSS can read it? | CSRF risk? | Survives reload? | Notes |
|---|---|---|---|---|
| `sessionStorage` (current) | Yes | No | Per tab; ends when the tab closes | Simple; limited to one tab |
| `localStorage` | Yes | No | Yes, across tabs | Same exposure, longer lifetime |
| In-memory access token plus HttpOnly refresh cookie | Access token yes (short-lived), refresh token **no** | Mitigated with `SameSite` and a CSRF token | Yes, via silent refresh | The common recommended pattern; needs backend support |
| HttpOnly session cookie only | No | Yes: needs `SameSite` and a CSRF defence | Yes | Simplest secure option when frontend and API share a site |
| Backend-for-frontend (BFF) holding tokens | No | Mitigated | Yes | Strongest for browser apps; most infrastructure |

### 6.3 Threat scenarios [general]

| Threat | How it could happen here | Defence |
|---|---|---|
| **XSS (stored or reflected)** | A task title or description containing script; a future Markdown feature | React escapes text; add CSP and Trusted Types; sanitise any HTML |
| **Token theft** | XSS reads `sessionStorage` | Move toward HttpOnly cookies; short lifetimes; revocation |
| **Clickjacking** | The app framed by another site | `frame-ancestors 'none'` |
| **CSRF** | Only relevant if cookies carry auth | `SameSite`, CSRF tokens, custom headers |
| **Open redirect** | A future `returnTo` parameter | Same-origin relative paths only |
| **Credential stuffing, brute force** | Login endpoint | Rate limits, lockout, CAPTCHA, breached-password checks, MFA |
| **Account enumeration** | Different messages for unknown user and wrong password | Identical message and timing |
| **IDOR** (guessing ids) | Changing `/projects/42` to `/projects/43` | Server-side ownership checks on every endpoint |
| **Privilege escalation via UI tampering** | Editing stored role | The API is the authority; the UI only hides things |
| **Dependency compromise** | A malicious package update | Lockfile, review, scripts disabled, provenance, minimal dependencies (this project has three) |
| **Sensitive data in logs and URLs** | Search by email in the query string | Keep PII out of URLs; scrub client error reports |
| **Mixed content, downgrade** | API over HTTP in production | Enforce `https`, HSTS at the host |
| **CORS misconfiguration** | Any origin allowed in production | Allow-list only (the backend policy already does this outside Development) |
| **Clipboard and paste attacks** | Pasting untrusted text into fields | Treat all input as data; validate on the server |
| **Subresource tampering** | A CDN script changed | Self-host, or SRI hashes |
| **Cache poisoning, shared caches** | A CDN caches an authenticated response | `Cache-Control: private` or `no-store` on user-specific responses; `Vary: Authorization` where needed |
| **Session fixation and shared computers** | A user leaves a session open | Idle timeout, sign-out on tab close (current behaviour), "sign out everywhere" |

### 6.4 OWASP-style checklist for a frontend [general]

- [ ] Output encoding everywhere (framework default), no raw HTML injection
- [ ] CSP deployed and tested; no `unsafe-inline` scripts
- [ ] Authentication tokens stored with the least exposure the architecture allows
- [ ] Logout invalidates server-side state
- [ ] All requests over HTTPS; HSTS enabled at the host
- [ ] CORS allow-list is exact, not `*`, in production
- [ ] Rate limiting and lockout handled in the UI (429, `Retry-After`)
- [ ] Error messages do not reveal internals
- [ ] No secrets in the bundle or `.env` variables prefixed `VITE_`
- [ ] Dependencies audited; lockfile committed; install scripts disabled in CI
- [ ] Sensitive pages sent with `Cache-Control: no-store`
- [ ] File uploads (if added) validated by type, size and content on the server
- [ ] Authorisation decisions only on the server; UI checks are cosmetic
- [ ] Security headers verified with an external scanner

---

## 7. Data, state and caching

### 7.1 Findings and fixes

| Id | Observation | Solution | Impact |
|---|---|---|---|
| D1 | **`useFetch` re-implements a small part of a data library** [code]. No cache, deduplication, retry, focus refetch, keep-previous-data or mutation invalidation. | TanStack Query or SWR: stale-while-revalidate caching, request deduplication, retries, focus and reconnect refetch, `keepPreviousData` (fixes B1 and B4), mutation invalidation, optimistic updates, prefetching, devtools. | H |
| D2 | **Filters and page are component state** [code]. A refresh loses them, links cannot be shared, Back does not work. | Put filters, page and sort in the URL query string. | M |
| D3 | **Offset paging and a `COUNT(*)` per list** [code]. Deep pages cost more and rows shift while paging. | Keyset (cursor) paging; make the exact total optional or approximate; server-side sorting and search-as-you-type on every list; page employees and projects. | M |
| D4 | **Every row action refetches the page** [code]. | Return the updated entity from mutations and patch the cache; prefetch the next page and row details on hover or focus. | M |
| D5 | **Forms repeat the same state** [code]. `values/errors/formError/isSubmitting` in every form; each page repeats `formTarget/deleteTarget/isDeleting/deleteError/notice`. | `react-hook-form` plus `zod` (blur validation, dirty flag for the unsaved-changes guard, one schema shared with generated types); extract `useCrudPage`, `useConfirmedAction`, `useMutation`. | M |
| D6 | **Server, URL and UI state are mixed in page components** [code]. | Separate them: server-state cache, URL state, local UI state (modals). That separation is what lets realtime, offline and optimistic updates be added without rewrites. | M |
| D7 | **Stringly error handling** [code]. `getFormErrors` depends on English text and key casing. | A stable `code` per error from the backend, mapped to messages on the client (also enables localisation and tests). | M |

### 7.2 Three kinds of state [general]

| Kind | Examples | Where it should live |
|---|---|---|
| **Server state** (data owned by the API) | Tasks, projects, employees, dashboard summary | A cache with freshness rules (query library) |
| **URL state** (what the user can bookmark or share) | Current route, filters, page, sort, selected tab | The URL query string |
| **UI state** (local, short-lived) | Open modal, form drafts, hover | Component state; persisted only when worth recovering |
| **Session state** | Who is signed in | Auth context plus a server check (`/me`) |

### 7.3 Caching strategies [general]

| Strategy | How it behaves | Good for | Risk |
|---|---|---|---|
| **No cache** (current) | Always fetch on mount and after actions | Always-correct simple apps | Slow, wasteful, flickers |
| **Stale-while-revalidate** | Show cached data at once, refresh in the background | Lists, dashboards | A brief stale view |
| **Time-to-live** | Trust for N seconds | Reference data | Stale within the window |
| **Invalidate on mutation** | After a write, mark related queries stale | CRUD screens | Forgetting a related key |
| **Optimistic update** | Apply the change locally before the server confirms | Toggles, status changes | Needs rollback and conflict handling |
| **Normalised cache** | Store entities by id, reference from lists | Apps where one entity shows in many places | More machinery |
| **HTTP caching** (ETag, `Cache-Control`) | The browser or CDN reuses responses | Static and reference data | Never for user-specific data on shared caches |
| **Persisted cache** (IndexedDB) | Survives reload and enables offline reads | Offline-capable apps | Versioning and privacy: clear on logout |

### 7.4 Pagination styles [general]

| Style | Pros | Cons | Use when |
|---|---|---|---|
| **Offset (page, pageSize)** (current for Tasks) | Easy, supports "go to page N" | Slow for deep pages; rows shift under concurrent edits | Small to medium data, admin screens |
| **Keyset (cursor)** | Stable and fast at any depth | No random page jump; needs a stable sort key | Large or fast-changing lists, feeds |
| **Infinite scroll** | Smooth browsing | Harder footer, accessibility and Back behaviour; memory growth without virtualisation | Feeds, search results |
| **Load more button** | Simple, accessible | Manual | Mixed use |

### 7.5 Forms [general]

| Concern | Guidance |
|---|---|
| **Validation placement** | Validate on submit and on blur; show errors under the field; mirror server rules but treat the server as the authority |
| **Dirty state** | Warn before discarding unsaved edits (Esc, backdrop, navigation, tab close) |
| **Drafts** | Save long forms locally so a session expiry or crash does not lose work (clear on logout) |
| **Input quality** | `autocomplete`, `inputmode`, `type`, `maxLength`, character counters, trim on submit |
| **Dates** | Treat date-only values as strings (as this project does); never convert them through time zones |
| **Numbers and money** | Store as integers or decimals on the server; format with `Intl.NumberFormat`; never use floating point for money |
| **Submit state** | Disable and show progress; make the server idempotent |
| **Error summary** | Focus the first invalid field or a summary on submit failure |
| **Accessibility** | Visible labels, `aria-describedby` for hints and errors, `aria-invalid`, required marked in text, not colour only |

---

## 8. Accessibility and UX

A good base exists (Part 1.3). Items to add:

### 8.1 Findings and ideas

| Id | Idea | Impact |
|---|---|---|
| U1 | **Route changes:** move focus to the main heading, set `document.title` per page (it is always "Task Manager"), announce navigation to screen readers. | M |
| U2 | **Clickable rows:** put a real link in the first cell; keep the row click as a convenience. | M |
| U3 | **Pagination:** an `aria-live` "Page 2 of 8", a page-size selector, "go to page". | L |
| U4 | **Forms:** focus the first invalid field on submit; `aria-describedby` for form-level errors; `autocomplete` and `inputmode` attributes; character counters; check end date is not before start date before submit. | M |
| U5 | **Tables:** sorting, column chooser, density toggle, sticky header, row selection with bulk status change or reassign, CSV or Excel export, card layout on narrow screens. | M |
| U6 | **Tasks:** overdue highlighting in the list, a detail drawer, comments, attachments, activity history, due-soon badges, a Kanban board, calendar or Gantt view, "my tasks" shortcuts. | M |
| U7 | **Feedback:** stacked toasts instead of one banner, skeleton loaders instead of "Loading…" (also avoids layout shift), Undo on deletes. | M |
| U8 | **Navigation:** breadcrumbs on project details, a command palette (Ctrl+K), keyboard shortcuts, saved filters. | L |
| U9 | **Preferences:** manual dark and light toggle (today it follows the OS only), locale and date format, a profile page, i18n with RTL. | L |
| U10 | **Content:** friendlier 404, 403 and "API not reachable" screens with a retry button; honour `prefers-reduced-motion`; in-app and email notifications for assignments and due dates. | L |
| U11 | **Modal:** focus the first field, restore focus on close, unsaved-changes guard (B8). | M |

### 8.2 General accessibility checklist (WCAG 2.2 style) [general]

- [ ] Every interactive element is reachable and operable by keyboard; visible focus indicator
- [ ] No keyboard traps; Esc closes dialogs; focus returns to the trigger
- [ ] Colour is never the only signal (badges also carry text, as they do here)
- [ ] Text contrast at least 4.5:1 (3:1 for large text and UI boundaries), in light and dark mode
- [ ] Touch targets at least 24 by 24 CSS pixels (44 by 44 is better on mobile)
- [ ] Zoom to 200 % and reflow at 320 px width without horizontal scroll
- [ ] Headings form a logical outline; landmarks (`main`, `nav`, `header`) are present
- [ ] Form controls have labels; errors are announced; required fields are indicated in text
- [ ] Dynamic updates (toasts, loading, results) are announced with live regions
- [ ] No content flashes more than three times per second; respect `prefers-reduced-motion`
- [ ] Page language set (`lang="en"`); change it for translated content
- [ ] Time limits (session expiry) can be extended and are announced in advance
- [ ] Drag-and-drop has a keyboard alternative
- [ ] Tables use `th scope`, captions and no layout tables
- [ ] Tested with a screen reader (NVDA, VoiceOver) and with `axe` in CI

### 8.3 General UX situations [general]

| Situation | Remedy |
|---|---|
| **Empty states** | Explain why it is empty and give the next action (the Table already does) |
| **Destructive actions** | Confirm with the consequence in words; offer Undo where possible |
| **Long operations** | Show progress, allow cancel, never freeze the screen |
| **Errors the user can fix** | Say what happened, what to do next, and keep their input |
| **First-time use** | Onboarding hints, sample data, checklists |
| **Power users** | Keyboard shortcuts, bulk actions, saved views, export |
| **Mobile** | Responsive layouts, thumb-reachable actions, no hover-only features |
| **Multiple languages** | Externalise text, pluralisation, number and date formats, text expansion room, right-to-left |
| **Printing** | A print stylesheet for reports |
| **Notifications fatigue** | Preferences, batching, quiet hours |

---

## 9. Testing, quality and delivery

### 9.1 Findings

| Id | Idea | Impact |
|---|---|---|
| Q1 | **No tests exist** [code]. Start with Vitest and React Testing Library for `apiClient` (timeout, 401, `getPage` header, error mapping), `useFetch` (stale answers), `getFormErrors`, route guards and session loading; MSW to mock the API; Playwright end-to-end for login, create task, role gating, session expiry; `axe` accessibility checks; visual regression. The `unit-test-writing` skill covers this. | H |
| Q2 | **Stricter TypeScript:** `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes`, `noImplicitOverride`; state `strict` explicitly in `tsconfig.app.json` (TypeScript 6 enables it by default, but the file does not say so). | L |
| Q3 | **More lint:** `eslint-plugin-jsx-a11y`, import order, typed linting with `no-floating-promises`. | L |
| Q4 | **CI:** lint, `tsc -b`, tests, build, `npm audit` and a bundle-size budget on every push; Lighthouse CI against the `_perf` API so regressions fail the build; Husky or lint-staged locally. | M |
| Q5 | **Docs and tooling:** Storybook for `components/ui`; an ADR log for decisions such as "no abort of GETs" and "eager imports". | L |
| Q6 | **Runtime validation (optional):** zod on critical responses (auth, task list) if contract drift keeps happening. | L |

### 9.2 Test plan: priority cases for this project [idea]

| Area | Cases |
|---|---|
| `apiClient` | Timeout produces the timeout message; abort is passed through; 401 on a signed-in request calls the handler, but not on login; 204 returns no body; non-JSON success (B2); `X-Total-Count` parsed, missing header falls back to `data.length`; empty `VITE_API_BASE_URL` reports clearly; query building skips empty values |
| `useFetch` | Stale answer ignored; `reload` refetches; a new fetcher resets loading; error is exposed; unmount cancels the timer |
| `getFormErrors` | Known field under the field; unknown or `$.x` key to the alert; empty errors fall back to the message; casing conversion |
| Session | Valid session loads; expired is removed; corrupt JSON returns null; invalid date (B5); storage blocked |
| Routes | Unauthenticated redirects to login; non-admin redirected from `/employees`; authenticated user on `/login` redirected |
| Auth provider | Logout on 401; logout at expiry; login stores the session |
| Tasks page | Filter changes reset the page; deleting the last item on the last page steps back; status change shows success and error; Employee sees no admin buttons |
| Forms | Required and length rules; API field error under the field; business rule in the alert; submit disabled while pending |
| Accessibility | `axe` on each page; modal focus and Esc; table captions |
| End to end (Playwright) | Admin login → create employee → create project → add member → create task → Employee login sees only their tasks → status change → session expiry |

### 9.3 Test types [general]

| Type | Purpose | Tooling |
|---|---|---|
| **Unit** | Pure functions, hooks, utilities | Vitest |
| **Component** | Rendering and interaction in isolation | React Testing Library |
| **Integration** | Several units with a mocked network | RTL plus MSW |
| **Contract** | Frontend and API agree on shapes | OpenAPI diff, Pact, generated types |
| **End-to-end** | Real browser, real or staging API | Playwright |
| **Visual regression** | Unintended UI changes | Playwright screenshots, Chromatic |
| **Accessibility** | Automatic WCAG checks | axe, Lighthouse |
| **Performance** | Budgets and regression | Lighthouse CI, bundle-size check |
| **Resilience** | Behaviour when the API fails | MSW or Playwright route interception returning 500, 429, slow, offline, HTML |
| **Security** | Headers, dependency issues | Header scanner, `npm audit`, secret scanning |

**Resilience tests worth writing** [idea]: API returns 500 on each page; API times out; API returns 200 HTML; token expires mid-form; 403 after a role change; two quick status changes; offline then online; the chunk file is missing after a deploy.

### 9.4 CI/CD and release engineering [general]

| Stage | Checks |
|---|---|
| **Pre-commit** | Format, lint, type-check changed files |
| **Pull request** | Lint, `tsc -b`, unit and component tests, build, bundle-size budget, `npm audit`, secret scan, accessibility tests, preview deployment |
| **Merge to main** | Full build, end-to-end tests, Lighthouse CI against the `_perf` API, contract check against the backend OpenAPI |
| **Release** | Immutable, versioned artefact; runtime config injected, not built in; canary or blue-green; smoke test after deploy; instant rollback |
| **After release** | Real-user metrics watched, error rate compared with the previous release, source maps uploaded privately |

**Performance budget (suggested starting values)** [idea]: JS at most 110 KB gzip for the entry, CSS at most 10 KB gzip, LCP at most 2.5 s and FCP at most 1.8 s on the mobile profile, TBT at most 200 ms, CLS at most 0.1; fail the build when exceeded.

---

## 10. System-design scenarios

Each table row is a situation, what the project does today, and the design answer. Sections 10.9 and 10.10 are general scenarios not tied to this project.

### 10.1 Scale: data volume

| Scenario | Today | Fix |
|---|---|---|
| 50,000 tasks in one project | `ProjectDetailsDto` embeds all tasks; `TaskForm` fetches it for the members | Split into `/projects/{id}`, `/projects/{id}/members`, `/projects/{id}/tasks?page=` |
| 10,000 employees | `listAll` fetches everyone; `CheckboxList` renders 10k checkboxes | Server-side search with keyset paging; async combobox; virtualised list; `Set` of selected ids |
| Dashboard on a huge dataset | Counts computed per request | Pre-aggregated counters or a materialised view, server cache 10-30 s |
| Wide rows and long text | Rows render fully (descriptions up to 2,000 characters) | Truncate, show a detail drawer, fetch the full text on demand |
| Deep history (comments, audit) | Absent | Design as append-only paged streams from the start |

### 10.2 Scale: users and traffic

| Scenario | Today | Fix |
|---|---|---|
| 1,000 users open the dashboard at 9:00 | Two uncached requests per visit; each navigation re-fetches | Short `Cache-Control: private` with ETag and 304; client cache; server-side summary cache |
| Thundering herd after an outage | No retries, or all retries at once if added naively | Jittered backoff, circuit breaker, `Retry-After` |
| Many tabs per user | Each tab loads everything itself | `BroadcastChannel` or a shared worker for one cache and one realtime connection per browser |
| Realtime for 5,000 viewers | None; data is stale until a user acts | SSE or WebSocket with a broker backplane; send "invalidate X" events, not payloads, and refetch through the cache; polling fallback while the tab is visible |
| Global users | One API origin | CDN for assets, regional API or edge caching for reads, HTTP/2 or 3 |
| Asset delivery | Vite output only | Hashed assets with `immutable`, `index.html` as `no-cache`, brotli, CDN with origin shield |

### 10.3 Consistency and concurrency

| Scenario | Today | Fix |
|---|---|---|
| Two admins edit the same task | The second `PUT` silently overwrites the first (backend item C2 in `BACKEND-IMPROVEMENT-IDEAS.md`) | Row version or ETag with `If-Match`; on 412 or 409 show "changed by someone else" with a diff and reload or overwrite |
| A project is deleted while someone has it open | The next action returns 404 or a generic error | Typed errors; "This project was deleted" and navigate away |
| A user is deactivated mid-session | 401 on the next request, form state lost | Realtime "session revoked" event or a `/me` poll on focus; save drafts before redirecting |
| Status change races | Send, then reload the page; two quick changes or two users can leave the older state last | Optimistic update with sequencing per entity and rollback |
| Assignee removed from the project while the form is open | Members were fetched when the form opened; the API rejects with a rule message | Keep as the backstop; also refresh members on submit failure and highlight the field |
| Clock skew | Expiry timer uses the client clock; the server decides "today" in UTC | Use the server `Date` header or a `serverTime` field |
| Read replicas later | Absent | Read-your-own-writes: return the updated entity, or pin the user to the primary for N seconds |
| Duplicate create after a timeout | A timed-out POST that succeeded can be re-submitted | `Idempotency-Key` |

### 10.4 Availability and failure modes

| Scenario | Today | Fix |
|---|---|---|
| API is down | Each page shows its own red message; manual refresh | Global degraded-mode banner, per-widget retry, auto-retry with backoff |
| Partial failure on the dashboard | The project list still works if the summary fails | Make it the rule: independent widgets with independent boundaries and their own retry |
| Database failover (503 for 30 s) | Errors on every call | Retry idempotent calls only; keep user writes in a visible "pending" state |
| Retry storms from the client itself | Not applicable yet | A global concurrency cap and a retry budget |
| Dependency vulnerability announced | Manual | Dependabot with auto-PRs and CI gates |

### 10.5 Network and client environment

| Scenario | Today | Fix |
|---|---|---|
| Flaky mobile network | No retries, no offline notice | Retry, offline banner, write queue |
| Slow device | React Compiler helps; lists are small | Virtualise long lists, skeletons against layout shift, budget main-thread work |
| Proxy rewrites a response | 200 HTML becomes `data = null`, then `TypeError` | Content-type and shape validation (B2) |
| Proxy blocks the API origin | CORS or network error: "Cannot reach the server." | Same-origin reverse proxy (`/api`), removing CORS; Vite proxy in dev |
| Browser Back and Forward | State not in the URL | URL-synced state (D2) |
| Several windows | Independent sessions per tab (`sessionStorage`) | Document it, or sync logout via `BroadcastChannel` |
| Old browsers | `AbortSignal.any` and `AbortSignal.timeout` need recent browsers | Declare a browserslist target and show an unsupported-browser screen |
| Time zones and DST | Dates are `yyyy-MM-dd` strings (safe); `createdAt` not shown | Keep dates as plain strings; show timestamps in the user's zone with an explicit label |
| Locale and RTL | English only | i18n with ICU messages, locale-aware formats, logical CSS properties |

### 10.6 Multi-tenancy, organisation scale, authorisation

| Scenario | Today | Fix |
|---|---|---|
| Several companies on one deployment | Single tenant | Tenant in the token and subdomain; tenant-scoped cache keys; clear caches on logout and tenant switch |
| More roles (Manager, Viewer, Project Lead) | `isAdmin` boolean in many pages | A permission model driven by server claims (S6) |
| Per-row permissions | Edit and Delete are shown to every Admin; an Employee's change on someone else's task fails after the fact | The API returns `allowedActions` per entity; the UI never offers an action that will fail |
| Project leads manage their own project | Not supported | Contextual (per-project) roles read from the project DTO |
| Support impersonation | Absent | Audited "view as" with a visible banner and read-only enforcement on the server |
| Departments and teams | `department` is free text | A normalised directory with filters and a picker |
| SSO and SCIM | Local password accounts | OIDC login; provisioning and deprovisioning from the identity provider |

### 10.7 Data lifecycle and integrity

| Scenario | Today | Fix |
|---|---|---|
| Accidental delete | Soft delete exists on the backend; the UI says it is final | Undo toast, trash view, restore endpoint (product decision) |
| Mass operations (reassign 500 tasks) | Employee delete does it server-side; no bulk UI | Bulk endpoints with background jobs, a progress UI, idempotent and resumable |
| Import and export | Absent | Async export jobs (request, poll, download); imports with preview, dry run, per-row errors |
| Audit trail | Absent | An append-only log (who, what, when, before and after) with an Admin viewer |
| Retention and privacy | Soft-deleted rows stay forever | Retention windows, purge jobs, "download my data", "erase me" |
| Schema evolution | Hand-written types | OpenAPI contract tests in CI, generated types, runtime validation of critical responses (B9) |
| Long-running work | Absent | A job queue; the UI polls or subscribes and shows progress, cancel, retry |
| Attachments | Absent | Pre-signed direct-to-storage uploads, virus scan, size and type limits, resumable |
| Notifications | Absent | An event-driven service with preferences, batching and an in-app inbox |

### 10.8 Delivery, environments, operations

| Scenario | Today | Fix |
|---|---|---|
| One build, many environments | The API URL is baked in at build time (`VITE_API_BASE_URL`) | A runtime `/config.json` so one artefact is promoted dev → staging → prod |
| A bad release | No pipeline described | Canary or blue-green, instant rollback by switching the asset pointer, feature flags |
| Frontend and API drift | Nothing checks it | `X-Client-Version` header ("client too old" reply); a contract-test gate in CI |
| Source maps | Default Vite settings | `sourcemap: 'hidden'`, uploaded to the error tracker only |
| Secrets in the frontend | `.env` holds config only (correct) | CI check against secrets in `VITE_*` |
| Cost | Not a concern locally | CDN offload, compression, caching; cap polling; sample telemetry |
| Developer experience | `.env` default is empty, so a fresh checkout fails until configured | Default dev to a Vite proxy; a one-command start (docker compose with API, DB, seed data) |
| Disaster recovery | Backend concern | Document RTO and RPO; a static host with multi-region replication |

### 10.9 General scenarios: common features and how they should be designed [general]

| Scenario | Design guidance |
|---|---|
| **File upload** | Upload straight to object storage with a pre-signed URL; validate type, size and content server-side; show progress and allow cancel and resume; scan for malware; never trust the file name or MIME type from the client |
| **File download or export** | Prefer a short-lived signed URL; for big exports use a job and notify; set `Content-Disposition`; neutralise CSV formula characters |
| **Realtime updates** | Choose polling (simplest), SSE (one-way, easy through proxies) or WebSocket (two-way); send invalidations, not full payloads; reconnect with backoff and resume from a last-event id; stop when the tab is hidden |
| **Search** | Debounce, minimum length, highlight matches, show recent searches, handle "no results" and errors, keep the query in the URL; use server-side full-text search at scale |
| **Autosave** | Save on a debounce or on blur; show "saved" or "saving" state; handle conflicts; do not overwrite newer server data |
| **Undo and redo** | Prefer soft delete with restore; for edits keep a short local history; make destructive actions reversible instead of confirming everything |
| **Bulk actions** | Select all on page versus all matching; run server-side; show per-item results; make them idempotent |
| **Notifications** | A server-side event stream; user-controlled preferences; badge counts that cannot drift (derive from the server) |
| **Feature flags** | Evaluate on the server or fetch with the session; never ship secrets in flags; remove old flags; plan for the flag service being down (safe defaults) |
| **A/B testing** | Stable assignment per user; avoid layout shift from late assignment; measure with the same metrics as the rest of the app; respect consent |
| **Internationalisation** | Externalise strings; ICU plural and gender rules; `Intl` for dates, numbers, currency and relative time; test with long strings and right-to-left |
| **Time and time zones** | Store UTC instants; keep date-only values as plain dates; display in the user's zone with a label; beware DST, week starts and "end of day" |
| **Money and numbers** | Integers in minor units or decimals; server-side rounding rules; formatted with `Intl.NumberFormat`; never floating point for currency |
| **Large forms and wizards** | Save progress per step; allow Back without data loss; validate per step and at the end; deep-link to steps |
| **Pagination with filters** | Reset the page when a filter changes; keep filters in the URL; show the active filters and a clear button |
| **Drag and drop** | Keyboard alternative; optimistic reorder with rollback; persist order with fractional indexes or server-side ranking |
| **Permissions UI** | Server returns capabilities; hide what cannot be done, or show it disabled with a reason; never rely on hiding for security |
| **Payments** | Use the provider's hosted fields; never touch card data; confirm on the server via webhooks; idempotency keys everywhere |
| **Embedding in an iframe or as a widget** | Decide the framing policy (`frame-ancestors`); use `postMessage` with origin checks; isolate styles |
| **Print and PDF** | Print stylesheet; server-rendered PDF for official documents |
| **Copy, paste and clipboard** | Sanitise pasted HTML; do not read the clipboard without a user gesture |
| **Deep links and sharing** | Stable URLs for entities; handle "no access" and "not found" pages distinctly; do not leak data in the title or preview |
| **Onboarding and empty accounts** | A useful first screen with sample data or a checklist |
| **Admin tools** | Audit logging, dangerous-action confirmations, read-only "view as", rate limits on bulk operations |
| **Maintenance and read-only mode** | A server flag the UI reads; disable writes with a clear banner |
| **Legal and consent** | Cookie and tracking consent, privacy policy links, data export and erasure flows |

### 10.10 General scenarios: unusual or hostile conditions [general]

| Scenario | What goes wrong | Defence |
|---|---|---|
| **User is on a captive Wi-Fi portal** | API calls return the portal's HTML | Content-type checks (B2); a clear "network needs sign-in" message |
| **Corporate TLS inspection or proxy** | Unexpected certificates, blocked WebSockets, stripped headers | Support polling fallback; avoid depending on custom headers surviving |
| **Browser storage cleared mid-session** | Session vanishes | Treat it as logout gracefully; do not loop |
| **Private browsing or strict tracking protection** | Storage blocked or limited | Detect and explain; keep working in memory |
| **Tab discarded by the browser** | State lost after restore | Persist what matters (URL state, drafts) |
| **Device sleeps and wakes** | Timers late, sockets dead | Re-validate on `visibilitychange`; reconnect realtime |
| **Very large or very small screens** | Layout breaks | Responsive design, max widths, test at 320 px and 2560 px |
| **User with 5,000 items in a list** | Slow rendering | Paging and virtualisation |
| **User with a very long name or title** | Overflowing layouts | Truncate with a tooltip, wrap, test with long strings |
| **Emoji, RTL text, combining characters** | Length checks and truncation miscount | Use `Intl.Segmenter` for grapheme-aware length and truncation |
| **Concurrent sessions of the same user** | Conflicting edits | Version checks; notify of changes |
| **Replayed or reordered requests** | Older response arrives last | Sequence numbers and ignoring stale answers (already done in `useFetch`) |
| **Automated clients and scrapers** | Load and data harvesting | Server rate limits, bot detection, pagination caps (the API caps `pageSize` at 200) |
| **Developer tools tampering** | Edited storage, replayed requests | Server authority for every decision |
| **Time-of-check to time-of-use** | A permission changes between display and action | Re-check on the server; handle 403 gracefully |
| **Third-party outage or slow script** | Page hangs | Load non-critical scripts async; set timeouts; keep the core usable without them |
| **Extremely slow disk or low memory** | Crashes or jank | Keep the bundle and DOM small; avoid large in-memory caches |
| **Locale mismatch** (browser language versus account language) | Confusing formats | An explicit user preference overrides the browser |
| **Accessibility settings** (large text, high contrast, reduced motion) | Layout or contrast break | Use relative units, honour media queries, test |

---

## 11. Observability and operations

### 11.1 Findings

| Id | Idea | Impact |
|---|---|---|
| O1 | **Client error reporting** (Sentry or similar): release, route, hashed user id, breadcrumbs; hidden source maps; a correlation id linking a client error to the server log line. | H |
| O2 | **Real-user monitoring:** `web-vitals` reported to an endpoint, API timings per endpoint and region, error rate, slow-render profiling; complements the lab Lighthouse runs. | M |
| O3 | **SLOs and alerts:** for example 99.5 % of GETs under 800 ms and an error rate under 1 %; burn-rate alerts; a synthetic check that signs in and loads the dashboard every minute. | M |
| O4 | **Feature flags** to ship risky changes dark and roll back without a deploy. | M |
| O5 | **Privacy-respecting analytics** (which screens and filters are used) to decide where optimisation effort goes. | L |
| O6 | **Health UX:** a status indicator that pings `/health`; a maintenance-mode page. | L |

### 11.2 What to measure [general]

| Signal | Examples | Why |
|---|---|---|
| **Experience** | LCP, INP, CLS, FCP, TTFB at p75 by route, device and country | Are users happy? |
| **Reliability** | JS error rate, failed API call rate by status and endpoint, crash-free sessions | Is it working? |
| **Latency** | API duration by endpoint (p50, p95, p99), time to first data on each page | Where is it slow? |
| **Usage** | Route views, feature use, filters used, search terms (privacy-reviewed) | What matters? |
| **Business** | Tasks created, completed, logins | Is the product used? |
| **Release health** | Error rate and vitals per release, adoption of the new version | Was the deploy safe? |
| **Resource** | Bundle size, number of requests, transfer size | Regression guard |

### 11.3 Logging and privacy [general]

- Log structured events with a session id, route, release and trace id; no tokens, passwords or raw personal data.
- Send the trace id the API returns with every error so support can join client and server logs.
- Sample high-volume events; keep retention short and documented.
- Honour consent where required.

---

## 12. Architecture decisions to make early

| # | Decision | Why it matters | Options |
|---|---|---|---|
| 1 | **Contract ownership** | A single source of truth removes a class of production bugs (B9) | OpenAPI → generated client and types; shared package in a monorepo |
| 2 | **State model** | Lets realtime, offline and optimistic updates be added later (D6) | Server-state cache, URL state, local UI state |
| 3 | **Error model** | Drives retry, redirect, field error and banner decisions (B14) | The typed taxonomy in Part 5.1 |
| 4 | **Permission model** | The server returns what the user can do (S6) | Per-row `allowedActions`; claims; policy service |
| 5 | **Realtime strategy** | Changes the cache design, the backend and the scaling plan | Polling, SSE, WebSocket |
| 6 | **Tenancy and identity** | Touches every query, cache key and route | Single or multi-tenant; local accounts or OIDC SSO |
| 7 | **Offline stance** | Three different architectures | Online only; read-only offline; offline-first with sync |
| 8 | **Deployment topology** | Shapes the security design directly | Same-origin behind a reverse proxy (no CORS, simpler cookies and CSP) or separate origins (CORS, bearer tokens) |
| 9 | **Rendering model** | Affects first paint and cost | Client-rendered shell (current), prerendered shell, SSR or server components |
| 10 | **Configuration model** | Affects release safety | Build-time variables (current) or a runtime `/config.json` |

**The two decisions that shape most of the rest: realtime or not, and single-tenant or multi-tenant.**

**Decision record template (ADR)** [general]:

```
# ADR-NNN: <short title>
Status: proposed | accepted | superseded by ADR-MMM
Context: what forces are at play; what we measured
Decision: what we will do
Options considered: A, B, C with trade-offs
Consequences: what becomes easier, what becomes harder
Revisit when: a measurable trigger (for example "p75 LCP above 2.5 s", "more than 5,000 employees")
```

---

## 13. Roadmap

Phases are ordered by value for effort. Each has an exit test so the team knows when to stop.

| Phase | Work | Exit test |
|---|---|---|
| **0. Measure** | Record route and serving setup behind LCP 5.7 s and FCP 3.1 s; check `Content-Encoding` and cache headers (P1); run the 3-run median workflow and save the JSON | A written baseline per route with conditions |
| **1. Hosting settings** | Compression, immutable caching, HTTP/2 or 3, security headers and CSP (P1, S2) | `curl -I` shows brotli or gzip, cache headers and CSP; Lighthouse re-run shows the change |
| **2. Small local fixes** | B1 (blanking table), B2 (non-JSON crash), B5 and B6 (session shape and timer), B8 (modal data loss), B4 (double request) | Manual and unit checks pass |
| **3. Safety net** | Error boundary, global handlers, trace id in errors (R1, R8); GET retry with 403, 429 and offline handling (R2, R4, R5) | Resilience tests (Part 9.3) pass |
| **4. First-paint work** | Inline shell and critical CSS (P2); early dashboard request and one merged dashboard call (P3) | FCP at most 1.8 s, LCP at most 2.5 s on the mobile profile, CLS still at most 0.1 |
| **5. Data layer** | TanStack Query or SWR (D1) with filters in the URL (D2); optimistic status change (R13) | No table blanking; duplicate fetches gone in the network panel |
| **6. Contract and concurrency** | Generated types from OpenAPI (B9); ETag and `If-Match` handling and idempotency keys (R3, R4) | CI fails on contract drift; conflict UI works against the API |
| **7. List scale** | Members endpoint (B3), paged and searchable pickers (B10), keyset paging (D3) | Smooth with 10,000 employees and 50,000 tasks in the test database |
| **8. Identity** | `/me` refresh, per-row `allowedActions`, session-expiry warning and refresh token, server-side logout (B7, B11, S3, S6) | Role change and revocation reflected without re-login |
| **9. Tests and CI** | `apiClient`, session, forms, one Playwright smoke test; CI gates and budgets (Q1, Q4) | Pipeline green; budgets enforced |
| **10. Later** | Realtime invalidation, audit, undo, bulk, export, notifications, i18n (Part 10.7 and 10.9) | Per feature |

**Quick wins, if only one afternoon is available:** check compression and caching (P1), add an error boundary (R1), fix B1 and B2, set `document.title` per route (U1).

---

## 14. Items that conflict with current project rules

These ideas are good candidates but need an explicit decision or a `PLAN.md` change first.

| Idea | Conflicts with |
|---|---|
| TanStack Query, `react-hook-form`, `zod`, `openapi-typescript`, Sentry, any new dependency | The skills' "no new dependency without asking" |
| A new reusable component (async combobox, toasts, skeleton, virtualised list) | "Agree a new reusable component before adding it" |
| Route-level code splitting | The recorded measurement that it made things worse (revisit only if pages grow much larger) |
| Aborting superseded GET requests | `useFetch` design note (an abort that reaches the API surfaces as `OperationCanceledException`) |
| Returning to the previous page after login (`returnTo`) | "Login always lands on the dashboard" |
| Undo or restore for deletes | "No restore" in the soft-delete decision |
| Generating types or changing `types/` layout | `CLAUDE.md` frontend layout, and `PLAN.md` as the source of truth |
| Cookie-based refresh tokens, `/me`, `allowedActions`, members endpoint, idempotency keys, ETags | Backend changes outside this folder (see `BACKEND-IMPROVEMENT-IDEAS.md`) |
| Realtime, audit log, notifications, attachments, export, Kanban, i18n | `PLAN.md`'s out-of-scope list (check before building) |
| Hosting settings (compression, cache headers, CSP, Early Hints) | Not code in this repo; the skill classes them as hosting findings to report |

---

## 15. Appendices: samples and checklists

> The samples are **illustrative and untested** in this project. Check each against the actual host and framework version before use.

### 15.1 Compression and caching (nginx-style sketch)

```nginx
# Static files for the built app (dist/)
location /assets/ {
    add_header Cache-Control "public, max-age=31536000, immutable";
    gzip on;
    gzip_types text/css application/javascript image/svg+xml application/json;
    # brotli on;  # needs the brotli module; or precompress at build time
}

location = /index.html {
    add_header Cache-Control "no-cache";   # always revalidate the shell
}

location / {
    try_files $uri /index.html;            # SPA fallback for client-side routes
}
```

Verify with `curl -sI -H "Accept-Encoding: br, gzip" https://host/assets/<file>.js` and look for `Content-Encoding`, `Cache-Control` and `ETag`.

### 15.2 Content-Security-Policy and related headers (starting point)

```
Content-Security-Policy:
  default-src 'self';
  script-src 'self';
  style-src 'self';
  img-src 'self' data:;
  connect-src 'self' https://api.example.com;
  frame-ancestors 'none';
  base-uri 'self';
  form-action 'self'
X-Content-Type-Options: nosniff
Referrer-Policy: strict-origin-when-cross-origin
Permissions-Policy: camera=(), microphone=(), geolocation=()
Strict-Transport-Security: max-age=31536000; includeSubDomains
```

Start in `Content-Security-Policy-Report-Only` mode, collect violations, then enforce. If an inline critical-CSS or inline start-up script is added for P2 or P3, use a hash or nonce instead of `'unsafe-inline'`.

### 15.3 Typed error and retry sketch (TypeScript)

```ts
export type ApiErrorKind =
  | 'network' | 'timeout' | 'unauthenticated' | 'forbidden' | 'notFound'
  | 'conflict' | 'preconditionFailed' | 'validation' | 'rateLimited' | 'server' | 'aborted'

export function kindOf(status: number): ApiErrorKind {
  if (status === 0) return 'network'
  if (status === 401) return 'unauthenticated'
  if (status === 403) return 'forbidden'
  if (status === 404) return 'notFound'
  if (status === 409) return 'conflict'
  if (status === 412 || status === 428) return 'preconditionFailed'
  if (status === 400 || status === 422) return 'validation'
  if (status === 429) return 'rateLimited'
  return status >= 500 ? 'server' : 'validation'
}

const RETRYABLE = new Set([0, 408, 429, 502, 503, 504])

export async function getWithRetry<T>(run: () => Promise<T>, attempts = 3): Promise<T> {
  for (let attempt = 1; ; attempt++) {
    try { return await run() }
    catch (error) {
      const status = (error as { status?: number }).status ?? 0
      if (attempt >= attempts || !RETRYABLE.has(status)) throw error
      const delay = 300 * 3 ** (attempt - 1) * (0.5 + Math.random())  // jitter
      await new Promise((resolve) => setTimeout(resolve, delay))
    }
  }
}
```

Apply it to GET only. Respect `Retry-After` when present, and share a global retry budget.

### 15.4 Runtime configuration sketch

```html
<!-- index.html: load before the app so one build works in every environment -->
<script src="/config.js"></script>   <!-- sets window.__APP_CONFIG__ = { apiBaseUrl: '...' } -->
```

`apiClient` reads `window.__APP_CONFIG__.apiBaseUrl` first and falls back to `VITE_API_BASE_URL`. The file is served with `Cache-Control: no-cache` and is generated per environment at deploy time.

### 15.5 Early session request sketch (for P3)

```html
<script>
  // Inline, tiny, runs before the bundle. Start the dashboard request when a session exists.
  try {
    const s = JSON.parse(sessionStorage.getItem('taskmanagement.session') || 'null')
    if (s && s.token && new Date(s.expiresAt) > new Date() && location.pathname === '/') {
      window.__early = fetch(API + '/api/dashboard/summary', { headers: { Authorization: 'Bearer ' + s.token } })
    }
  } catch {}
</script>
```

`useFetch` would adopt `window.__early` for the first call and then delete it. Needs a CSP hash for the inline script, a known API address (runtime config), and care that the early response is not used for a different user or after logout.

### 15.6 Measurement recipe (matches the project skill)

1. Build: `npm run build`; serve the **production build** from a server that behaves like the real host (compression, cache headers).
2. Point the app at the **`_perf` API** (20,000 tasks), never real data; add the origin to `Cors:AllowedOrigins`.
3. Run `lighthouse-run.mjs` (it signs in first; use a copy of Lighthouse installed outside the project, after asking).
4. **3 runs per route; report the median**; record raw scores; same machine state before and after.
5. Clear the HTTP cache per run when you want cold-cache numbers (`disableStorageReset` also keeps the cache).
6. Save the JSON reports; note the conditions (route, host, throttling, other programs running).

### 15.7 Pre-release checklist [general]

- [ ] Build, lint, type-check and tests pass
- [ ] Bundle size and Lighthouse budgets met on the mobile profile for each route
- [ ] Compression, cache headers and security headers verified with `curl -I` on the real host
- [ ] CSP in enforce mode with no violations in the report
- [ ] Source maps uploaded privately; not served publicly
- [ ] Runtime configuration points at the right API; `https` only
- [ ] Contract check against the deployed API passes
- [ ] Error boundary and global handlers verified by forcing an error
- [ ] Offline, slow-network and 500 behaviours checked manually
- [ ] Accessibility scan clean; manual keyboard pass
- [ ] Rollback procedure tested; previous assets still available
- [ ] Monitoring and alerts watching error rate and vitals for the new release

### 15.8 Glossary

| Term | Meaning |
|---|---|
| **CSR** | Client-side rendering: the browser builds the page with JavaScript (current approach) |
| **SSR, SSG** | Server-side rendering, static site generation: HTML built on a server or at build time |
| **Hydration** | Attaching React to server-rendered HTML |
| **Core Web Vitals** | Google's user-experience metrics: LCP, INP, CLS |
| **p75** | The 75th percentile: 75 % of visits are at least this good |
| **SWR** | Stale-while-revalidate: show cached data, refresh in the background |
| **ETag, If-Match** | A version tag for a resource, and a header that makes a write conditional on it |
| **Idempotency key** | A client-chosen id that makes a retried write safe |
| **CSP** | Content-Security-Policy: a header that restricts what the page may load and run |
| **BFF** | Backend-for-frontend: a server that holds tokens and serves one frontend |
| **SSE** | Server-sent events: one-way streaming from server to browser |
| **SLO** | Service-level objective: a measurable reliability target |
| **ADR** | Architecture decision record |
| **Keyset paging** | Paging by "after this key" instead of by page number |

---

## 16. Sources

Performance research (searched during this review; the quoted gains are anecdotal where noted above):

- [Optimize Largest Contentful Paint (web.dev)](https://web.dev/optimize-lcp/)
- [How Lighthouse calculates your Performance score](https://developer.chrome.com/docs/lighthouse/performance/performance-scoring?hl=en)
- [Fix Client-Side Rendering for Better LCP (Unlighthouse)](https://unlighthouse.dev/learn-lighthouse/lcp/client-side-rendering)
- [Adding SSG to a Vite + React SPA](https://robertmarshall.dev/blog/adding-ssg-to-a-vite-react-spa-that-works/)
- [Prerendering a Vite app, Lighthouse 30 to 80](https://dev.to/shreyashtripathi/how-i-made-my-react-portfolio-2x-faster-lighthouse-30-to-80-by-prerendering-a-vite-app-3j03)
- [Vite + React CSR to SSG case study](https://www.alikaraki.me/blog/vite-react-ssg-lighthouse)
- [Speculative loading (MDN)](https://developer.mozilla.org/en-US/docs/Web/Performance/Guides/Speculative_loading)
- [Prerender pages in Chrome](https://developer.chrome.com/docs/web-platform/prerender-pages)
- [Announcing Vite 8](https://vite.dev/blog/announcing-vite8)
- [Vite migration guide](https://vite.dev/guide/migration.html)

The Web Vitals thresholds in Part 3.1 and the Lighthouse throttling profile were checked in a second research round (Part 17). Items tagged **[framework]** and **[general]** otherwise come from general web-platform knowledge; Part 17.4 lists which of them are still unverified. Confirm current values on web.dev and MDN before using them in a report or a budget.

Related project documents: `CLAUDE.md`, `PLAN.md`, `.claude/skills/frontend-performance-optimizer/SKILL.md`, `EmpMagement-Frontend/FRONTEND-IMPROVEMENT-IDEAS.md`, and in the backend solution root `BACKEND-IMPROVEMENT-IDEAS.md`, `SCALING-GUIDE.md`, `BACKEND-CODE-GUIDE.md`.

---

## 17. Research addendum: verified findings, corrections and new guidance

A second research round checked the claims in this guide that had been marked as unverified, and looked for guidance on topics the first round did not cover. Each search result was read for what it actually says; where a result was a blog or a mirror rather than the standard or vendor documentation, that is noted. The research was done through web search snippets, not by reading every page in full.

### 17.1 Claims now confirmed

| Claim in this guide | Result | Source |
|---|---|---|
| Web Vitals "good" thresholds: LCP at most 2.5 s, INP at most 200 ms, CLS at most 0.1; "poor" above 4 s, 500 ms and 0.25 | **Confirmed.** Pages are judged at the 75th percentile of page views, segmented by mobile and desktop; a page passes only if all three metrics meet their targets at p75. A p75 LCP of 2 s is "good" and 5 s is "poor". | [web.dev: how the thresholds were defined](https://web.dev/articles/defining-core-web-vitals-thresholds) |
| Lighthouse mobile profile is about 1.6 Mbps down, 750 Kbps up, 150 ms RTT, with 4x CPU slowdown | **Confirmed, with a caveat.** The default is "Slow 4G" with simulated throttling: Lighthouse loads the page unthrottled, then models what a slow load would look like. Simulation can be inaccurate; packet-level accuracy needs a traffic shaper with Lighthouse's own network throttling off. Most results were mirrors of Lighthouse's `throttling.md`, not the official page. | [Lighthouse throttling doc (mirror)](https://raw.githubusercontent.com/GoogleChrome/lighthouse/HEAD/docs/throttling.md), [Web Performance Calendar: how simulated throttling works](https://calendar.perfplanet.com/2021/how-does-lighthouse-simulated-throttling-work/) |
| Lighthouse weights: LCP 25 %, TBT 30 %, CLS 25 %, FCP 10 %, Speed Index 10 % | **Confirmed** (same weights since Lighthouse 10, still used by Lighthouse 13 according to a secondary source). | [Chrome: Lighthouse performance scoring](https://developer.chrome.com/docs/lighthouse/performance/performance-scoring?hl=en) |
| Early Hints support `preload` and `preconnect` | **Confirmed** for Chrome 103 and later, top-level navigations only. | [Chrome: Early Hints](https://developer.chrome.com/docs/web-platform/early-hints) |
| `build.sourcemap: 'hidden'` exists in Vite | **Confirmed**: `boolean \| 'inline' \| 'hidden'`, default `false`; `'hidden'` writes the map but removes the `sourceMappingURL` comment from the bundle. | [Vite build options](https://vite.dev/config/build-options) |
| Stale-while-revalidate | **Confirmed**: a `Cache-Control` extension from RFC 5861; the response should also carry `max-age`; supported since Chrome 75 and Firefox 68. | [web.dev: stale-while-revalidate](https://web.dev/articles/stale-while-revalidate), [RFC 5861](https://datatracker.ietf.org/doc/rfc5861/) |
| WCAG 2.2 target size of 24 by 24 CSS pixels | **Confirmed** (criterion 2.5.8, level AA), with an exception when there is enough spacing around smaller targets. | [W3C: what is new in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/) |

### 17.2 Corrections to earlier statements in this guide

| Earlier statement | Correction |
|---|---|
| "Avoid `unload` handlers and `Cache-Control: no-store` to keep pages bfcache-eligible" (Part 3.8) | Partly outdated. web.dev now advises **never to use `unload`** and to listen to `pagehide` instead; one version of the page says Chrome has deprecated `unload` (except on iOS), so the older "desktop Chrome and Firefox make pages with `unload` ineligible" claim may be stale. Separately, Chrome is **relaxing the `no-store` restriction** in limited, safe cases, but a page is still evicted if a fetch or XHR on it returns `Cache-Control: no-store`, and its time in the cache is shorter (3 minutes instead of 10). Other browsers may still block bfcache for `no-store`. Part 3.8 has been updated. |
| "Add a circuit breaker" (R6) | AWS's Builders' Library cautions that circuit breakers add modal behaviour that is hard to test and can add recovery time, and prefers limiting retries. AWS Prescriptive Guidance, by contrast, suggests breakers for fail-fast handling of non-transient errors. The sources disagree, so R6 now treats a breaker as optional. |
| "Retry budget of about 10 %" (Part 5.3) | Not sourced. The AWS material supports backoff, jitter and a cap on attempts together ("backoff and jitter without a cap still let backlogs grow; a cap without backoff still overloads the backend"), and I found no source describing retry budgets. Treat the number as a starting guess. |
| "`Idempotency-Key` header" as if standard (R3) | It is an **IETF draft**, not an RFC. The latest version I found is `draft-ietf-httpapi-idempotency-key-header-07` (October 2025) with an expiry date of April 2026, so its current status needs checking on the Datatracker. Servers are not obliged to honour the header. See 17.3. |
| "412 or 428 for conditional writes" | 412 (`If-Match` failed) is confirmed. **428 Precondition Required was not covered by any result**, so its use here is unverified. |
| "Early Hints help TTFB and discovery" (P5) | True but narrower than I wrote: see the limits in 17.3. |

### 17.3 New findings, with what they mean for this project

#### Interaction to Next Paint (INP) [research]
- INP replaced FID as the responsiveness Core Web Vital; the good threshold is 200 ms at p75.
- web.dev's main advice is to **break long tasks up and yield to the main thread**, and especially to yield right after the event callback that updates the UI.
- Trendyol's case study (a React app) traced its worst task (about 737 ms) to a `setState` inside an Intersection Observer callback. A small `yieldToMain` helper using `scheduler.yield` with a `setTimeout` fallback split the task, and INP fell by about 50 %. They were on React 16.9, so they could not use React 18 concurrency.
- A web-vitals discussion thread notes that React can only time-slice **between component renders**: a single long component render (heavy library call or big loop) cannot be split by `startTransition` alone, and transitions deliberately defer updates, so use them only where a delay is acceptable. (This is a mailing-list thread, not official guidance.)
- **For this project:** TBT is 29 ms, so no long tasks are visible in the lab today. The risk grows with unpaged lists (V1, B10): rendering hundreds of rows or thousands of checkboxes on one click is the likely first INP problem. Measure INP in the field (Part 11) before optimising, and prefer paging or virtualising over scheduling tricks.

#### Token storage and sessions [research]
- Secondary sources agree: `sessionStorage` carries the **same XSS exposure as `localStorage`**; the commonly recommended SPA pattern is a **short-lived access token in memory plus a refresh token in an HttpOnly, Secure, SameSite cookie**.
- OWASP's Session Management cheat sheet describes `HttpOnly` as preventing scripts from reading the cookie, and notes it protects confidentiality only.
- Important limit: **an HttpOnly cookie does not stop an XSS attacker from making requests as the user**, and cookie-based auth brings CSRF back into play (needs `SameSite` and often a CSRF token). For a SPA that talks to its own backend, one source suggests a **backend-for-frontend (BFF)** with a session cookie so the browser never holds a bearer token.
- I did not find OWASP's own SPA-specific JWT page in the results; check OWASP's HTML5 and OAuth-for-browser-apps guidance before choosing.
- **For this project:** S1 stands as written (acceptable for a local assignment; the target pattern needs backend support). Add to S1: moving to cookies means re-checking CORS (credentials), CSRF, and the same-origin proxy option.

#### Content-Security-Policy on a static single-page app [research]
- OWASP frames CSP as **defence in depth** on top of output encoding, not a replacement.
- A **strict CSP** uses nonces or hashes (often with `'strict-dynamic'`) instead of host allow-lists; `Content-Security-Policy-Report-Only` lets you test before enforcing. A nonce must be unique per response, so a purely static host (no server code) usually has to use **hashes** for any inline script or style.
- Trusted Types (`require-trusted-types-for 'script'`) guard DOM-XSS sinks; the sources I found for this were secondary, so read the W3C and web.dev pages before relying on exact syntax.
- **For this project:** the sample in Part 15.2 has no inline script, which is the easy case. P2 (inline critical CSS) and P3 (inline early-request script) both add inline content, so each needs a hash computed at build time. Plan the CSP and the inline additions together.

#### Idempotency and optimistic concurrency [research]
- The draft `Idempotency-Key` header lets a client make `POST` and `PATCH` retry-safe: a unique key (for example a UUID) per logical operation. Per the draft: a missing key where one is required should get **400**; reusing a key with a different payload **422**; a retry while the first request is still running **409**. Clients cannot assume a server honours it.
- `If-Match` with an ETag is the standard guard against the **lost update** problem on `PUT` and `DELETE`: the write succeeds only if the ETag still matches, otherwise **412 Precondition Failed**. `If-Match` uses **strong** comparison only (weak `W/` ETags do not qualify). A server that has no ETag for a resource may ignore the header, so the client cannot assume the condition was enforced.
- **For this project:** R3 and the concurrency rows in Part 10.3 need both a backend change and a frontend change. On the frontend: read the `ETag` from GET and keep it with the entity, send `If-Match` on update and delete, show the "changed by someone else" screen on 412, and generate one idempotency key per form submission (not per attempt).

#### Retries, backoff and jitter [research]
- AWS: the fix for synchronised retries is **adding jitter to backoff, not removing backoff**; "equal jitter" keeps part of the delay so sleeps never get very short; capped exponential backoff multiplies the delay each attempt up to a maximum.
- AWS Well-Architected REL05-BP03: use **backoff, jitter and a retry limit together**; retry only errors a retry can resolve.
- The sketch in Part 15.3 already follows this (capped attempts, exponential delay, jitter, retryable statuses only). Add a maximum delay cap to it.

#### HTTP caching [research]
- `stale-while-revalidate` must be paired with `max-age`; example from web.dev: `max-age=1, stale-while-revalidate=59`; a Chromium post suggests `max-age=86400, stale-while-revalidate=604800` for assets that may be served stale while refreshing.
- Fastly's example combines `max-age=300, stale-while-revalidate=60, stale-if-error=86400`, and warns that content is not guaranteed to be stored for the whole lifetime.
- `immutable` (RFC 8246) and RFC 9111 were **not** confirmed by the search; my statement that hashed assets should be `immutable` comes from general practice.
- **For this project:** hashed files in `dist/assets/` can use a long `max-age` with `immutable`; `index.html` should revalidate. `stale-while-revalidate` is more useful for the *API's* reference data (project and employee lists, summary) than for the static files.

#### Early Hints [research]
- Chrome supports `preload` and `preconnect` in `103 Early Hints` for **top-level navigations**; it ignores hints on subresource requests, on iframe navigations, on **HTTP/1.1 or earlier**, and any second or later `103` response.
- Cloudflare reported improvements of up to 30 % in early benchmarks; I found no independent Chrome-side figure. Chrome's guidance warns that **naively copying the `preload` and `preconnect` hints from the HTML** may not be optimal.
- **For this project:** P5 depends on the host speaking HTTP/2 or HTTP/3 and supporting `103`. Because the page is a small static shell, the server has almost no "think time" to hide, so the likely gain is small; test before investing.

#### Single-page-app loading [research]
- Reinforcing P2: in client-rendered apps LCP is delayed until the JavaScript downloads, parses, executes and renders; one source noted that a skeleton alone does not move LCP if the content still arrives through JavaScript; another found the LCP timer **reset** when an element disappeared and reappeared during hydration.
- A prerender or SSR route needs a sync-render preload wrapper instead of `React.lazy` for prerendered routes (consistent with this project's decision not to code-split).

#### Vite 8 specifics [research]
- `build.modulePreload` defaults to `{ polyfill: true }`; `build.cssCodeSplit` defaults to `true`; `build.chunkSizeWarningLimit` defaults to 500 kB (the entry here is 326 kB raw, so no warning); `build.target` defaults to `'baseline-widely-available'` in current docs (older major versions used `'modules'`).
- Vite 8 uses **Rolldown** for production builds and **Lightning CSS** for CSS minification by default (switch back with `build.cssMinify: 'esbuild'`); CSS output can grow slightly because of better syntax lowering. Manual chunk configuration changed, so read the migration guide before copying older `manualChunks` examples.
- Check the Vite version in `package.json` (`^8.3.6`) against the doc version you read.

#### React 19 data patterns and TanStack Query [research]
- TanStack Query documents `useSuspenseQuery` (suspends while fetching, always returns defined data, errors go to an error boundary, use `QueryErrorResetBoundary` for retry) and shows that a query's promise can be passed to React's `use()`.
- React 19's `use()` suspends a component until a promise resolves, must be called inside a component or hook, and needs a `<Suspense>` boundary **above** the calling component.
- Community opinion (blog posts, not official): for client-side data with mutations, background sync and optimistic rollback, TanStack Query is still the better fit; `use()` is strongest for the server-to-client data pipeline. I did not find official React documentation for `useOptimistic` or `useTransition` in these results, so verify them on react.dev before relying on them for D1 or R13.
- **For this project:** this supports D1 (adopt a query library rather than extending `useFetch`) and suggests pairing it with route-level `Suspense` and the error boundary from R1 once adopted.

#### Back and forward cache [research]
- Use `pagehide`, not `unload`. Test eligibility in Chrome DevTools: Application, then Background services, then Back/forward cache. See the correction in 17.2.
- **For this project:** a signed-in SPA that serves its HTML without `no-store` and has no `unload` handler should be eligible already; check once with the DevTools tester. Note that **authenticated API responses sent with `Cache-Control: no-store`** (S10) can evict a page from the cache in Chrome, a trade-off between privacy and Back-button speed to decide deliberately.

#### WCAG 2.2 [research]
WCAG 2.2 (a W3C Recommendation since October 2023) added nine success criteria. Those most relevant to this app:

| Criterion | Level | Meaning | Check in this project |
|---|---|---|---|
| 2.5.8 Target Size (Minimum) | AA | Pointer targets at least 24 by 24 CSS px, unless spaced enough apart | The `size="sm"` buttons and the compact status select in table rows; the `×` close buttons |
| 2.4.11 Focus Not Obscured (Minimum) | AA | A focused element is not entirely hidden by other content | Sticky headers or toasts added later; the modal; the skip link target |
| 2.5.7 Dragging Movements | AA | Anything done by dragging also works with a single pointer without dragging | Any future Kanban or reorder feature |
| 3.3.8 Accessible Authentication (Minimum) | AA | Login must not depend on a cognitive test (memorising, transcribing) unless an exception applies | Allow paste into the password field and password managers (`autocomplete`); do not add puzzle CAPTCHAs without an alternative |
| 3.3.7 Redundant Entry | A | Do not ask users to re-enter information already given in the same process | Multi-step forms or wizards if added |
| 3.2.6 Consistent Help | A | Help mechanisms appear in the same place across pages | Any future help link or contact |
| 2.4.13 Focus Appearance | AAA | Stronger focus indicator | Optional |

Criterion 4.1.1 (Parsing) was removed in WCAG 2.2. The summaries come from search snippets; the W3C "What is new in WCAG 2.2" page is the authority for exact wording and levels (sources disagree on level counts).

#### What the Lighthouse numbers imply, as arithmetic [measured and research]
At 1.6 Mbps, the transfer time of the entry script alone is about:

| Encoding | Size | Time at 1.6 Mbps |
|---|---|---|
| Uncompressed | 326,528 B | about 1.63 s |
| Gzip | 101,441 B | about 0.51 s |
| Brotli | 87,334 B | about 0.44 s |

This ignores round trips, parsing and execution (which the 4x CPU slowdown stretches) and the fact that Lighthouse **simulates** the throttled load from an unthrottled one. It supports the P1 hypothesis (an uncompressed bundle may explain a large part of FCP 3.1 s) but does not prove it: confirm with the `Content-Encoding` check before acting.

### 17.4 Still unverified (needs a primary source before relying on it)

| Topic | Why unverified | Where to check |
|---|---|---|
| `Cache-Control: immutable` (RFC 8246) and RFC 9111 semantics | The search returned only RFC 5861 material | RFC 9111, RFC 8246, MDN `Cache-Control` |
| `428 Precondition Required` for missing `If-Match` | No result covered it | RFC 6585 and RFC 9110 |
| `useOptimistic`, `useTransition` behaviour in React 19 | No official react.dev result | react.dev reference pages |
| Trusted Types syntax and browser support | Only secondary sources | W3C Trusted Types spec, web.dev |
| Retry budgets | No source found | AWS SDK retry-behaviour docs, Google SRE book |
| Lighthouse 13 "insights" audits | No official source found in either round | Lighthouse changelog and release notes |
| Vite built-in critical-CSS inlining | Not found | Vite docs and plugin ecosystem |
| Current status of the Idempotency-Key draft | Draft expiry was April 2026 | IETF Datatracker |
| Independent size of the Early Hints gain | Only a vendor benchmark | Chrome case studies, your own measurement |
| OWASP's SPA-specific token guidance | Not in the results | OWASP HTML5 Security and OAuth-for-browser-apps guidance |

### 17.5 Sources for this addendum

- [Web Vitals thresholds (web.dev)](https://web.dev/articles/defining-core-web-vitals-thresholds)
- [Optimize Interaction to Next Paint (web.dev)](https://web.dev/articles/optimize-inp)
- [Trendyol INP case study (web.dev)](https://web.dev/case-studies/trendyol-inp)
- [Lighthouse throttling (mirror of the Lighthouse doc)](https://raw.githubusercontent.com/GoogleChrome/lighthouse/HEAD/docs/throttling.md)
- [How Lighthouse simulated throttling works (Web Performance Calendar)](https://calendar.perfplanet.com/2021/how-does-lighthouse-simulated-throttling-work/)
- [OWASP Session Management cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [Cookies vs localStorage for JWT authentication (OpenReplay)](https://blog.openreplay.com/cookies-vs-localstorage-jwt-auth/)
- [Where to store a JWT in the browser (Casdoor)](https://www.casdoor.com/blog/where-to-store-jwt)
- [OWASP Content Security Policy cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html)
- [Mitigate XSS with a strict CSP (web.dev)](https://web.dev/articles/strict-csp)
- [MDN: Content Security Policy](https://developer.mozilla.org/docs/Web/Security/CSP)
- [IETF draft: The Idempotency-Key HTTP header field](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [MDN: If-Match header](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/headers/if-Match)
- [MDN: HTTP conditional requests](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Conditional_requests)
- [AWS Architecture Blog: Exponential backoff and jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [AWS Builders' Library: Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter)
- [AWS Well-Architected REL05-BP03: Control and limit retry calls](https://docs.aws.amazon.com/wellarchitected/latest/framework/rel_mitigate_interaction_failure_limit_retries.html)
- [web.dev: stale-while-revalidate](https://web.dev/articles/stale-while-revalidate)
- [RFC 5861](https://datatracker.ietf.org/doc/rfc5861/)
- [Chrome: Early Hints](https://developer.chrome.com/docs/web-platform/early-hints)
- [Cloudflare: Early Hints performance](https://blog.cloudflare.com/early-hints-performance/)
- [web.dev: Back/forward cache](https://web.dev/bfcache)
- [Chrome: bfcache and Cache-Control: no-store](https://developer.chrome.com/docs/web-platform/bfcache-ccns)
- [Vite build options](https://vite.dev/config/build-options)
- [TanStack Query: Suspense guide](https://tanstack.com/query/latest/docs/framework/react/guides/suspense)
- [W3C: What is new in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/)
