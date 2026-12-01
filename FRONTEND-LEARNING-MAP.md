# Frontend Learning Map

A list of topics worth learning, grouped into tracks, for working on this project's React frontend (`EmpMagement-Frontend/`) and its API. It is a menu to plan from later, not a schedule. Each track says **what to learn**, **why it helps here**, **where to learn it**, and gives one **practice task** that uses this app.

**How it was made.** The resources were checked by web search in November 2026. Where a search returned only a mirror, a blog or a snippet, or could not confirm a detail (price, full contents, exact wording), that is stated in the entry and collected in [Part 3](#3-what-could-not-be-confirmed). Check the linked page itself before relying on a detail.

**Related documents:** `FRONTEND-ENHANCEMENT-GUIDE.md` (the problems and fixes this map prepares you for), `EmpMagement-Frontend/FRONTEND-IMPROVEMENT-IDEAS.md`, `CLAUDE.md`, `PLAN.md`.

## Contents
1. [The tracks](#1-the-tracks)
   - [Track 1: How the browser and the web platform work](#track-1-how-the-browser-and-the-web-platform-work)
   - [Track 2: HTTP and networking](#track-2-http-and-networking)
   - [Track 3: Web performance](#track-3-web-performance)
   - [Track 4: JavaScript and TypeScript in depth](#track-4-javascript-and-typescript-in-depth)
   - [Track 5: React internals and patterns](#track-5-react-internals-and-patterns)
   - [Track 6: Data fetching, caching and state](#track-6-data-fetching-caching-and-state)
   - [Track 7: Web security](#track-7-web-security)
   - [Track 8: Reliability and failure handling](#track-8-reliability-and-failure-handling)
   - [Track 9: System design thinking](#track-9-system-design-thinking)
   - [Track 10: Accessibility](#track-10-accessibility)
   - [Track 11: Testing](#track-11-testing)
   - [Track 12: Build tooling, delivery and observability](#track-12-build-tooling-delivery-and-observability)
   - [Track 13: API design from the client's side](#track-13-api-design-from-the-clients-side)
   - [Track 14: Working habits](#track-14-working-habits)
2. [Suggested order (optional)](#2-suggested-order-optional)
3. [What could not be confirmed](#3-what-could-not-be-confirmed)
4. [All sources](#4-all-sources)

---

## 1. The tracks

Priority hint: Tracks 1, 2 and 3 come first because the current Lighthouse problem (LCP 5,722 ms, FCP 3,105 ms, Speed Index 3,416 ms) sits where the browser, the network and the build meet. Understanding that boundary fixes more than any single tool.

### Track 1: How the browser and the web platform work

| Topic | Why it helps here |
|---|---|
| The rendering pipeline: parse, style, layout, paint, composite | Explains FCP, LCP and layout shift (CLS) |
| The event loop: tasks, microtasks, when the browser renders | Explains why a long task freezes the page and hurts INP |
| What blocks rendering (scripts, CSS) | Explains why an empty `<div id="root">` cannot paint until the JavaScript arrives |
| The DOM and events | Basis for the modal, table and keyboard behaviour |
| CSS layout: flexbox, grid, container queries, custom properties, nesting | The layout shift fix (`grid-template-rows: auto 1fr`) came from here |

**Where to learn**
- [web.dev Learn CSS](https://web.dev/learn/css): refreshed on 8 September 2025 with nine new modules (including container queries, CSS nesting, custom properties). Has quizzes and a badge. Pricing not confirmed.
- [MDN CSS layout](https://developer.mozilla.org/en-US/docs/Learn/CSS/CSS_layout): the reference.

**Practice:** Record a page load of the dashboard in Chrome DevTools and name every segment on the timeline (HTML, JS download, parse and execute, first paint, API call, render).

### Track 2: HTTP and networking

| Topic | Why it helps here |
|---|---|
| Latency vs bandwidth, TCP, TLS handshakes, HTTP/2 and HTTP/3 | For small apps, round trips dominate; explains `preconnect` and Early Hints |
| HTTP caching: `Cache-Control`, ETag, `stale-while-revalidate`, `immutable` | The hosting-level fixes for FCP and LCP are caching and compression headers |
| Compression: gzip and brotli | The entry script is 326,528 B raw, 101,441 B gzip, 87,334 B brotli |
| CORS and preflight requests | The API is cross-origin; preflights add a round trip on the first call |
| Cookies: `HttpOnly`, `Secure`, `SameSite` | Needed to evaluate token-storage options |
| Conditional requests: `If-Match`, ETag, 412 | The standard guard against two admins overwriting each other |
| Status codes: 401, 403, 404, 409, 412, 422, 429, 503 | The client's error handling maps these |

**Where to learn**
- [MDN HTTP guides](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides): caching, CORS, cookies, authentication, CSP.
- [High Performance Browser Networking](https://hpbn.co/) by Ilya Grigorik: free online; covers latency and bandwidth, TCP, TLS, HTTP/1.x, HTTP/2 and browser APIs. Written 2013 to 2015, so read it for fundamentals, not for the newest protocols (HTTP/3).
- [web.dev: stale-while-revalidate](https://web.dev/articles/stale-while-revalidate) and [RFC 5861](https://datatracker.ietf.org/doc/rfc5861/).
- [MDN: If-Match](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/headers/if-Match) and [HTTP conditional requests](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Conditional_requests).
- [Chrome: Early Hints](https://developer.chrome.com/docs/web-platform/early-hints).

**Practice:** Run `curl -sI -H "Accept-Encoding: br, gzip" <url>/assets/<file>.js` against the built app and explain every header in the answer (`Content-Encoding`, `Cache-Control`, `ETag`, `Content-Type`).

### Track 3: Web performance

| Topic | Why it helps here |
|---|---|
| Core Web Vitals: LCP, INP, CLS (and FCP, TTFB, TBT, Speed Index) | These are the scores being measured. "Good" at the 75th percentile: LCP at most 2.5 s, INP at most 200 ms, CLS at most 0.1 |
| LCP's four parts: TTFB, resource load delay, resource load duration, element render delay | Shows which part of the 5.7 s is which |
| INP, long tasks, yielding to the main thread | The responsiveness metric that replaced FID |
| Loading strategies: preload, preconnect, `modulepreload`, `fetchpriority`, lazy loading, code splitting, prerendering | Tools for fixing a request waterfall |
| Lab vs field data; Lighthouse simulated throttling | Lab finds causes; field shows whether users are hurt |
| Lighthouse score weights: LCP 25 %, TBT 30 %, CLS 25 %, FCP 10 %, Speed Index 10 % | With TBT and CLS already perfect, LCP is nearly all of the remaining score |
| Real-user monitoring and the `web-vitals` library | Measures real INP and LCP, not only the lab |

**Where to learn**
- [Web Vitals thresholds (web.dev)](https://web.dev/articles/defining-core-web-vitals-thresholds): confirms the numbers above and the 75th-percentile method.
- [Optimize Largest Contentful Paint (web.dev)](https://web.dev/optimize-lcp/).
- [Optimize Interaction to Next Paint (web.dev)](https://web.dev/articles/optimize-inp) and the [Trendyol React case study](https://web.dev/case-studies/trendyol-inp) (a `yieldToMain` helper using `scheduler.yield` with a `setTimeout` fallback, reported INP down about 50 %).
- [web.dev Learn Performance](https://web.dev/learn/performance): modules on images, fonts, JavaScript (code splitting, web workers), HTML, the critical rendering path, resource hints, video and prefetching or prerendering. The search described it as an initial offering with more modules planned and did not show it naming Core Web Vitals, so pair it with the articles above.
- [Lighthouse performance scoring](https://developer.chrome.com/docs/lighthouse/performance/performance-scoring?hl=en).
- [Lighthouse throttling](https://raw.githubusercontent.com/GoogleChrome/lighthouse/HEAD/docs/throttling.md) (a mirror of the official doc) and [how simulated throttling works](https://calendar.perfplanet.com/2021/how-does-lighthouse-simulated-throttling-work/): the mobile profile is about 1.6 Mbps down, 750 Kbps up, 150 ms round trip, 4x CPU slowdown, simulated from an unthrottled load, so it can be inaccurate.
- [Chrome DevTools: Analyze runtime performance](https://developer.chrome.com/docs/devtools/performance) and its [Performance reference](https://developer.chrome.com/docs/devtools/performance/reference/): how to read a flame chart. The tutorial was written against Chrome 129, so the interface may differ.
- [Debug performance in the field (web.dev)](https://web.dev/articles/debug-performance-in-the-field): the `web-vitals` attribution build exposes the slow element and long animation frames (about 600 bytes brotli extra).
- [Client-side rendering and LCP (Unlighthouse)](https://unlighthouse.dev/learn-lighthouse/lcp/client-side-rendering) and [Adding SSG to a Vite + React SPA](https://robertmarshall.dev/blog/adding-ssg-to-a-vite-react-spa-that-works/) for the single-page-app specifics. These are blog-level sources; the quoted gains are anecdotal.

**Practice:** Take the LCP report and write the four-part breakdown by hand. Predict how much each fix saves, apply it, re-measure (3 runs, median) and compare.

### Track 4: JavaScript and TypeScript in depth

| Topic | Why it helps here |
|---|---|
| Promises, `async` and `await`, error propagation | `apiClient` and `useFetch` are built on them |
| `AbortController`, `AbortSignal.timeout`, `AbortSignal.any` | Used in `apiClient`; also the reason GETs are never aborted (design note in `useFetch`) |
| Race conditions and stale answers | The bug class `useFetch` already protects against |
| Closures, references, immutability, equality | Explains stable-fetcher rules and why a new function per render reloads forever |
| TypeScript narrowing, generics, discriminated unions, utility types | Typed error kinds, typed API clients, `Record<TaskStatus, number>` |
| TypeScript 6 defaults | TypeScript 6.0 (released 23 March 2026) made `strict` default to true; the release is described as the last built on the JavaScript codebase, with 7.0 as the Go-native successor |

**Where to learn**
- [Announcing TypeScript 6.0](https://devblogs.microsoft.com/typescript/announcing-typescript-6-0/): the primary source. Secondary blogs also report other changed defaults (module resolution, `types`, `skipLibCheck`); verify those in the release notes.
- The official TypeScript Handbook: not confirmed by search; look it up directly.

**Practice:** Replace `getErrorMessage(error): string` with a discriminated union (`{ kind: 'network' } | { kind: 'conflict', ... }`) and let the compiler list every place that now needs a decision.

### Track 5: React internals and patterns

| Topic | Why it helps here |
|---|---|
| The rendering model: what triggers a re-render, keys, identity | Explains the table flicker on reload |
| Effects: when they are needed and when they are not | `useFetch` is an effect-based loader. Effects synchronise with external systems; user events belong in event handlers |
| Error boundaries and Suspense | The missing safety net (no boundary exists today) |
| Concurrent features: `useTransition`, `use`, `useOptimistic` | Candidates for optimistic status changes |
| React Compiler | Already enabled; learn what it memoises so manual `memo` is only added after measuring |
| `use()` and Suspense for data | Needs a `<Suspense>` boundary above the component that calls it |

**Where to learn**
- [react.dev Escape Hatches](https://react.dev/learn/escape-hatches.md), [You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect.md), [Synchronizing with Effects](https://react.dev/learn/synchronizing-with-effects.md). Several search results were translations or third-party mirrors; use the react.dev pages themselves.
- Official react.dev pages for `useOptimistic` and `useTransition`: not found by search; open them directly.

**Practice:** Rewrite one fetch-in-effect pattern without the effect, using the alternatives on those pages, and compare it with `useFetch`.

### Track 6: Data fetching, caching and state

| Topic | Why it helps here |
|---|---|
| Server state vs URL state vs UI state | The pages mix all three |
| Stale-while-revalidate, invalidation, request deduplication | What `useFetch` lacks; several pages fetch the same project list |
| Optimistic updates and rollback | Status change today sends the request and reloads the page |
| TanStack Query (or SWR) | A standard library for the above; has `useSuspenseQuery` and `QueryErrorResetBoundary` |
| Pagination: offset vs keyset, infinite scroll | The Tasks page uses offset paging |
| Forms: validation, dirty state, drafts, `react-hook-form` and `zod` | Every form repeats the same state |

**Where to learn**
- [TanStack Query: Suspense guide](https://tanstack.com/query/latest/docs/framework/react/guides/suspense) and the rest of its documentation.
- Opinion pieces comparing `use()` with TanStack Query exist (blogs, not official); read them as opinions.

**Practice:** On a throwaway branch, load the Tasks list through a query library and count requests in the Network panel before and after.

### Track 7: Web security

| Topic | Why it helps here |
|---|---|
| OWASP Top 10 (2025) | Broken Access Control stayed first; Security Misconfiguration is second; two new categories: Software Supply Chain Failures (A03) and Mishandling of Exceptional Conditions (A10); Injection is no longer in the top three |
| XSS, CSRF, clickjacking, CORS, open redirects | The attacks that headers, cookies and token choices defend against |
| Tokens, sessions and cookies | `sessionStorage` has the same XSS exposure as `localStorage`. The common SPA pattern is a short-lived in-memory access token plus an HttpOnly, Secure, SameSite refresh cookie. An HttpOnly cookie does not stop an XSS attacker from making requests as the user; a backend-for-frontend is the stronger option |
| Content-Security-Policy | Strict CSP uses nonces or hashes (often with `'strict-dynamic'`); test in Report-Only mode first. A static host usually needs hashes because a nonce must differ per response. CSP is defence in depth, not a replacement for output encoding |
| Access control, IDOR | Sequential ids in URLs (`/projects/42`) need server-side ownership checks |
| Supply chain: lockfiles, audit, install scripts | The project has three runtime dependencies, which is a strength |

**Where to learn**
- [OWASP Top 10:2025](https://owasp.org/Top10/2025/0x00_2025-Introduction/) and [The Register's summary](https://www.theregister.com/2025/11/11/new_owasp_top_ten_broken/). The search did not return all ten names; read the OWASP page for the full list. Release details differ between sources (a November 2025 release candidate, a final version reported later).
- [OWASP Session Management cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html).
- [OWASP Content Security Policy cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html), [Mitigate XSS with a strict CSP (web.dev)](https://web.dev/articles/strict-csp), [MDN: CSP](https://developer.mozilla.org/docs/Web/Security/CSP).
- [PortSwigger Web Security Academy](https://portswigger.net/web-security): free, with an account to track progress; labs graded Apprentice, Practitioner and Expert; topics include XSS, CSRF, clickjacking, CORS, SSRF, access control and authentication. A community repository counts about 30 XSS, 12 CSRF, 13 access-control and 14 authentication labs (unofficial, possibly out of date). [All labs](https://portswigger.net/web-security/all-labs).
- Token-storage discussions: [OpenReplay](https://blog.openreplay.com/cookies-vs-localstorage-jwt-auth/) and [Casdoor](https://www.casdoor.com/blog/where-to-store-jwt). Blog-level sources; OWASP's own SPA-specific token page was not found, so also read OWASP's HTML5 and OAuth-for-browser-apps guidance.
- Trusted Types: only secondary sources were found; read the W3C specification.

**Practice:** Do the beginner XSS and access-control labs, then try the same ideas against your own app on a test database (a task title containing a script tag; another user's project id in the URL).

### Track 8: Reliability and failure handling

| Topic | Why it helps here |
|---|---|
| Timeouts, retries, exponential backoff and jitter | The client has a 30 s timeout but no retries |
| Retry limits | Backoff, jitter and a cap work together: backoff and jitter without a cap let backlogs grow; a cap without backoff still overloads the backend. Retry only errors a retry can fix |
| Idempotency keys | The `Idempotency-Key` header is an IETF draft (latest version found: 07, October 2025, expiry April 2026; check its status). It makes POST and PATCH retry-safe; missing key 400, key reused with a different payload 422, retry while the first is running 409; servers need not honour it |
| Optimistic concurrency | `If-Match` plus ETag gives 412 on a lost update; strong comparison only; a server without an ETag may ignore the header |
| Circuit breakers | Sources disagree: AWS's Builders' Library warns they add hard-to-test behaviour and prefers limiting retries; AWS Prescriptive Guidance suggests them for non-transient errors |
| SLOs, error budgets, monitoring | Needed to know whether the app is reliable enough |
| Typed error handling and error boundaries | Today an error is only a message string |

**Where to learn**
- [AWS Architecture Blog: Exponential backoff and jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/).
- [AWS Builders' Library: Timeouts, retries and backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter).
- [AWS Well-Architected REL05-BP03: Control and limit retry calls](https://docs.aws.amazon.com/wellarchitected/latest/framework/rel_mitigate_interaction_failure_limit_retries.html).
- [IETF draft: Idempotency-Key HTTP header field](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/).
- [Google SRE Workbook](https://sre.google/workbook/table-of-contents/) and the free online SRE book: SLOs, error budgets, toil, monitoring, alerting and incident management.
- No source was found describing retry budgets; treat any percentage as a starting guess.

**Practice:** Mock the API to return 500, 429, a timeout and an HTML 200, and write down what each page does today.

### Track 9: System design thinking

| Topic | Why it helps here |
|---|---|
| Consistency, replication, partitioning, transactions, distributed-system faults | The "two admins edit the same task" and "two admins deactivate each other" problems |
| Caching layers: browser, CDN, server, database | Decides where each fix belongs |
| Realtime: polling vs SSE vs WebSocket; reconnection; ordering | The decision that shapes cache design and backend |
| Offline: service workers, IndexedDB, sync and conflict resolution | One of three offline stances (none, read-only, full) |
| Rendering patterns: CSR, SSR, SSG | The CSR choice is why first paint waits for JavaScript |
| Multi-tenancy, permissions models | Touches every route, cache key and query |

**Where to learn**
- *Designing Data-Intensive Applications* (Martin Kleppmann). A search found only a one-line description (reliability, scalability, maintainability). From memory, its parts cover data models and query languages, storage and retrieval, encoding and evolution, replication, partitioning, transactions, distributed-system faults, consistency and consensus, and batch and stream processing; check the publisher's table of contents.
- [GreatFrontEnd: front-end system design question types](https://www.greatfrontend.com/front-end-system-design-playbook/types-of-questions): groups prompts by product (chat, collaborative documents). Interview-oriented; topic lists across the sources found are community consensus, not an official syllabus.

**Practice:** Pick one scenario (two admins edit one task) and write a one-page design: what breaks, the HTTP headers involved, the UI states, the backend change.

### Track 10: Accessibility

| Topic | Why it helps here |
|---|---|
| Semantic HTML, keyboard operation, focus management | The base exists (native `<dialog>`, skip link) |
| ARIA only when needed; live regions | Announcing notices, loading, pagination |
| WCAG 2.2 (a W3C Recommendation since October 2023; nine new criteria) | Most relevant: Target Size (Minimum) 2.5.8 AA, 24 by 24 CSS pixels; Focus Not Obscured (Minimum) 2.4.11 AA; Dragging Movements 2.5.7 AA; Accessible Authentication (Minimum) 3.3.8 AA (allow paste into password fields); Redundant Entry 3.3.7 A; Consistent Help 3.2.6 A. Parsing (4.1.1) was removed |
| Testing: automated, manual, with assistive technology | Screen reader testing aims to find code problems, not to emulate a user |

**Where to learn**
- [web.dev Learn Accessibility](https://web.dev/learn/accessibility): modules on automated, manual and [assistive technology testing](https://web.dev/learn/accessibility/test-assistive-technology), plus a glossary. Pairings listed: VoiceOver with iOS Safari, ChromeVox with Chrome on ChromeOS; popular screen readers JAWS, NVDA and VoiceOver (desktop), VoiceOver and TalkBack (mobile).
- [W3C: What is new in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/): the authority for exact wording and levels (secondary sources disagree on level counts).
- WebAIM: its own screen-reader testing pages were not confirmed by search; check webaim.org directly.

**Practice:** Complete "create a task" using only the keyboard, then again with NVDA or VoiceOver, and list what was hard.

### Track 11: Testing

| Topic | Why it helps here |
|---|---|
| Testing Library's principle: the more tests resemble real use, the more confidence they give | Tests that survive refactors |
| The testing trophy: static checks as the base, mostly integration tests, few end-to-end | Where to spend effort |
| Playwright: test user-visible behaviour; built-in locators with auto-waiting and retry | The end-to-end layer, which does not exist yet |
| Mocking the network (MSW), contract tests, resilience tests | The only practical way to test the failure paths in Track 8 |
| Accessibility and performance checks in CI | Keeps earlier work fixed |

**Where to learn**
- [Testing Library](https://testing-library.com).
- [Playwright best practices](https://playwright.dev/docs/best-practices).
- The testing trophy claims came from third-party blogs; read the original article by Kent C. Dodds before relying on exact wording.

**Practice:** Write one Playwright test for "log in as an Employee and change a task status," then one for "the API returns 500 on the dashboard."

### Track 12: Build tooling, delivery and observability

| Topic | Why it helps here |
|---|---|
| Vite 8 and Rolldown | Rolldown handles production bundling; Lightning CSS minifies CSS by default (can be switched back with `build.cssMinify: 'esbuild'`); manual chunk configuration changed from earlier versions |
| Vite build options | `modulePreload` defaults to `{ polyfill: true }`; `cssCodeSplit` defaults to true; `chunkSizeWarningLimit` defaults to 500 kB; `target` defaults to `'baseline-widely-available'` in current docs; `sourcemap` accepts `true`, `'inline'` or `'hidden'` |
| Bundle analysis | Shows what the 326 KB is made of |
| CI/CD: pipelines, budgets, canary and blue-green deploys, rollback, runtime configuration | Keeps performance and security work from regressing |
| Observability: error tracking, real-user monitoring, tracing | Without it, field problems are invisible |

**Where to learn**
- [Vite build options](https://vite.dev/config/build-options), [Announcing Vite 8](https://vite.dev/blog/announcing-vite8) and the [migration guide](https://vite.dev/guide/migration.html). Defaults differ between Vite major versions; match the docs to the version in `package.json`.
- [web.dev: debug performance in the field](https://web.dev/articles/debug-performance-in-the-field) for the `web-vitals` attribution build. Note: INP is only reported when the user leaves the page unless `reportAllChanges` is used (for debugging, not recommended in production).
- OpenTelemetry for browsers: no usable result was found; look up the OpenTelemetry JavaScript documentation.

**Practice:** Add a bundle visualiser to a local build and explain what the 326 KB consists of.

### Track 13: API design from the client's side

| Topic | Why it helps here |
|---|---|
| Error formats (ProblemDetails) and status codes | `ApiError` maps them to messages |
| OpenAPI and generated types | Removes hand-copied types and drift |
| Pagination, filtering, partial responses, embedded collections | Why `ProjectDetailsDto` should not embed every task |
| Concurrency and idempotency headers | See Track 8 |
| Versioning and backwards compatibility | A deploy otherwise breaks open tabs |

**Where to learn:** MDN's HTTP guides (Track 2), the backend's own `BACKEND-CODE-GUIDE.md` and `BACKEND-IMPROVEMENT-IDEAS.md`, and the project's `backend-frontend-compatibility-guard` skill.

**Practice:** Compare the TypeScript types in `types/` with the API's OpenAPI document and list every mismatch.

### Track 14: Working habits

- **Measure before and after.** The project skill already requires it: 3 runs, report the median, same conditions.
- **Read primary sources.** Several claims during this research came from blogs or mirrors and were flagged; checking the standard or vendor page is what separates a confirmed fact from a plausible one.
- **Debug by reading evidence:** a network waterfall, a flame chart, a Lighthouse report.
- **Write decisions down** as short records (context, decision, alternatives, consequences, what would make you revisit). The recorded "code splitting measured worse" is a good example.
- **Learn the backend you depend on:** .NET, EF Core and PostgreSQL basics, so you ask for the right API.

---

## 2. Suggested order (optional)

A possible 12-week pacing, to adjust when planning. Each week should end with the practice task of the track.

| Weeks | Tracks | Deliverable |
|---|---|---|
| 1-2 | 1, 2 | A written explanation of the app's page load, from request to first paint |
| 3-4 | 3 | The LCP report broken into four parts, with a ranked, measured fix list |
| 5 | 4, 5 | Typed errors; one effect removed |
| 6 | 6 | A query-library branch with before and after request counts |
| 7-8 | 7 | PortSwigger beginner labs; a CSP in Report-Only mode on a test host |
| 9 | 8 | Failure handling tested with mocked 500, 429, timeout and HTML responses |
| 10 | 10, 11 | A keyboard and screen-reader pass; one Playwright test |
| 11-12 | 9, 12, 13 | A one-page design for concurrent edits; a CI pipeline with budgets |

---

## 3. What could not be confirmed

| Item | Status |
|---|---|
| Whether the web.dev courses (Performance, CSS, Accessibility) are free | Not stated on the pages found; check each course page |
| web.dev Learn Performance naming Core Web Vitals | Not shown in the module list found |
| The full OWASP Top 10 2025 list of ten names | Only the first two, the two new ones and the dropped-from-top-three note were confirmed |
| Contents of *Designing Data-Intensive Applications* | From memory; verify with the publisher |
| Official TypeScript Handbook pages | Search returned nothing useful |
| Official react.dev pages for `useOptimistic` and `useTransition` | Not found by search |
| OpenTelemetry for browsers | No result |
| WebAIM's screen-reader testing pages | Not confirmed; only listed as a resource by a third party |
| The testing trophy's original wording | Only blogs and skill pages found |
| Current status of the `Idempotency-Key` draft | Latest version found expired April 2026 |
| OWASP's SPA-specific token-storage guidance | Not in the results |
| Trusted Types syntax and support | Secondary sources only |
| Whether `hpbn.co` has been updated since 2015 | Not confirmed |
| `Cache-Control: immutable` (RFC 8246) and RFC 9111 | Not covered by the searches; general knowledge only |

---

## 4. All sources

Performance and web vitals
- [Web Vitals thresholds](https://web.dev/articles/defining-core-web-vitals-thresholds)
- [Optimize LCP](https://web.dev/optimize-lcp/)
- [Optimize INP](https://web.dev/articles/optimize-inp)
- [Trendyol INP case study](https://web.dev/case-studies/trendyol-inp)
- [Learn Performance](https://web.dev/learn/performance)
- [Lighthouse performance scoring](https://developer.chrome.com/docs/lighthouse/performance/performance-scoring?hl=en)
- [Lighthouse throttling (mirror)](https://raw.githubusercontent.com/GoogleChrome/lighthouse/HEAD/docs/throttling.md)
- [How Lighthouse simulated throttling works](https://calendar.perfplanet.com/2021/how-does-lighthouse-simulated-throttling-work/)
- [Chrome DevTools: Analyze runtime performance](https://developer.chrome.com/docs/devtools/performance)
- [Chrome DevTools: Performance reference](https://developer.chrome.com/docs/devtools/performance/reference/)
- [Debug performance in the field](https://web.dev/articles/debug-performance-in-the-field)
- [Fix client-side rendering for better LCP](https://unlighthouse.dev/learn-lighthouse/lcp/client-side-rendering)
- [Adding SSG to a Vite + React SPA](https://robertmarshall.dev/blog/adding-ssg-to-a-vite-react-spa-that-works/)

HTTP, caching and networking
- [MDN HTTP guides](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides)
- [High Performance Browser Networking](https://hpbn.co/)
- [stale-while-revalidate (web.dev)](https://web.dev/articles/stale-while-revalidate)
- [RFC 5861](https://datatracker.ietf.org/doc/rfc5861/)
- [MDN If-Match](https://developer.mozilla.org/en-US/docs/Web/HTTP/Reference/headers/if-Match)
- [MDN HTTP conditional requests](https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/Conditional_requests)
- [Chrome: Early Hints](https://developer.chrome.com/docs/web-platform/early-hints)

Languages, frameworks and tooling
- [Learn CSS](https://web.dev/learn/css)
- [MDN CSS layout](https://developer.mozilla.org/en-US/docs/Learn/CSS/CSS_layout)
- [Announcing TypeScript 6.0](https://devblogs.microsoft.com/typescript/announcing-typescript-6-0/)
- [react.dev: Escape Hatches](https://react.dev/learn/escape-hatches.md)
- [react.dev: You Might Not Need an Effect](https://react.dev/learn/you-might-not-need-an-effect.md)
- [react.dev: Synchronizing with Effects](https://react.dev/learn/synchronizing-with-effects.md)
- [TanStack Query: Suspense](https://tanstack.com/query/latest/docs/framework/react/guides/suspense)
- [Vite build options](https://vite.dev/config/build-options)
- [Announcing Vite 8](https://vite.dev/blog/announcing-vite8)
- [Vite migration guide](https://vite.dev/guide/migration.html)

Security
- [OWASP Top 10:2025](https://owasp.org/Top10/2025/0x00_2025-Introduction/)
- [The Register: OWASP Top 10 2025](https://www.theregister.com/2025/11/11/new_owasp_top_ten_broken/)
- [OWASP Session Management cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Session_Management_Cheat_Sheet.html)
- [OWASP CSP cheat sheet](https://cheatsheetseries.owasp.org/cheatsheets/Content_Security_Policy_Cheat_Sheet.html)
- [Strict CSP (web.dev)](https://web.dev/articles/strict-csp)
- [MDN: CSP](https://developer.mozilla.org/docs/Web/Security/CSP)
- [PortSwigger Web Security Academy](https://portswigger.net/web-security) and [all labs](https://portswigger.net/web-security/all-labs)
- [Cookies vs localStorage for JWT (OpenReplay)](https://blog.openreplay.com/cookies-vs-localstorage-jwt-auth/)
- [Where to store a JWT (Casdoor)](https://www.casdoor.com/blog/where-to-store-jwt)

Reliability and system design
- [AWS: Exponential backoff and jitter](https://aws.amazon.com/blogs/architecture/exponential-backoff-and-jitter/)
- [AWS Builders' Library: timeouts, retries, backoff with jitter](https://aws.amazon.com/builders-library/timeouts-retries-and-backoff-with-jitter)
- [AWS Well-Architected REL05-BP03](https://docs.aws.amazon.com/wellarchitected/latest/framework/rel_mitigate_interaction_failure_limit_retries.html)
- [IETF Idempotency-Key draft](https://datatracker.ietf.org/doc/draft-ietf-httpapi-idempotency-key-header/)
- [Google SRE Workbook](https://sre.google/workbook/table-of-contents/)
- [GreatFrontEnd: front-end system design question types](https://www.greatfrontend.com/front-end-system-design-playbook/types-of-questions)

Accessibility and testing
- [Learn Accessibility](https://web.dev/learn/accessibility)
- [Assistive technology testing](https://web.dev/learn/accessibility/test-assistive-technology)
- [W3C: What is new in WCAG 2.2](https://www.w3.org/WAI/standards-guidelines/wcag/new-in-22/)
- [Testing Library](https://testing-library.com)
- [Playwright best practices](https://playwright.dev/docs/best-practices)
