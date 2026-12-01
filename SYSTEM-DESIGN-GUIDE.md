# System Design Guide: Basic to Advanced

A general learning guide to system design, from basics to advanced topics. It is independent of any particular codebase. Examples come from a range of everyday domains (an online bookstore, ride sharing, a social feed, ticket booking, notifications, invoicing SaaS) so each idea is tied to something concrete. Suggestions here are for learning, not prescriptions.

Companion document: the database design guide (the same journey for databases).

## How to use this guide

| Level | Theme | You will be able to |
|---|---|---|
| 1 | Foundations (HTTP, PUT vs PATCH, status codes) | Explain what happens when you click "Login" |
| 2 | Building a solid single-server app (sessions vs JWT, OAuth2/OIDC with PKCE) | Design a clean, secure, paginated API |
| 3 | Scaling out (HTTP caching, cache avalanche, webhooks, queue failure handling) | Add load balancers, caches, CDNs, queues |
| 4 | Distributed systems (life of one write, concurrency control, sagas and outbox, CDC) | Reason about consistency, replication, sharding, microservices |
| 4B | Theory deep dives | Explain ACID, CAP/PACELC, quorums, clocks, consensus, sharding maths, data structures, processing models, erasure coding |
| 5 | Reliability and operations (queueing maths, pool sizing, cost, chaos, multi-tenancy, STRIDE) | Survive failures, deploy safely, observe, secure |
| 6 | Case studies and interview method (two full worked studies: ticket booking, social feed) | Design full systems end to end |

Read in order (Level 4B can be a second pass over Level 4 whenever a term feels fuzzy). Each level ends with a scenario and exercises. The exercises are numbered by level (`1-1`, `2-3`, `4B-7`, `6-2`), and the answers are **not** shown next to them: each level closes with a collapsed **Answers** block under its own heading. Do the exercises on paper before opening it.

---

# Level 1: Foundations

## 1.1 What is system design?

System design is choosing the **components** (clients, servers, databases, caches, queues), how they **connect**, and the **trade-offs** that result, so that a system meets its **requirements**.

Two kinds of requirements:

- **Functional:** what it does. "A customer can add books to a cart and place an order."
- **Non-functional:** how well it does it. Latency, throughput, availability, durability, security, cost, maintainability.

Every design decision trades one for another. There are no perfect designs, only justified ones.

## 1.2 Client and server

```
+-----------+      HTTP request       +-------------+       SQL        +------------+
|  Browser  | ----------------------> |  Web API    | ---------------> |  Database  |
| (SPA)     | <---------------------- | (backend)   | <--------------- |   (SQL)    |
+-----------+      HTTP response      +-------------+      rows        +------------+
   client                                 server                          database
```

- The **client** asks and displays. It is untrusted: anyone can edit JavaScript in their browser.
- The **server** decides and enforces. All rules (who may delete what) must live here.
- The **database** remembers.

**Rule of thumb:** validate in the browser for friendliness, validate on the server for safety. A well-built backend does both.

## 1.3 What happens when you open a page (end to end)

```
1. You type https://app.example.com
2. DNS:        name -> IP address (e.g. 203.0.113.10)
3. TCP + TLS:  open a connection, agree on encryption keys (HTTPS)
4. HTTP:       GET /index.html
5. Server:     returns HTML/JS/CSS (static files)
6. Browser:    runs the SPA, which calls GET /api/orders with a bearer token
7. API:        checks the token, queries the DB, returns JSON
8. SPA:        renders the table
```

Each step can be slow or fail. System design is mostly about making these steps fast, cheap and resilient.

- **DNS** is a phone book. Results are cached, so changes take time to spread (the record's TTL, see the glossary).
- **TLS** gives encryption and server identity.
- **Latency** is the time for one request. **Throughput** is requests per second. They are different: a highway can have high throughput and still take an hour to cross.

## 1.4 HTTP and REST in five minutes

| Method | Meaning | Safe? | Idempotent? | Example (bookstore) |
|---|---|---|---|---|
| GET | Read | yes | yes | `GET /api/orders?page=1` |
| POST | Create / action | no | no | `POST /api/orders` |
| PUT | Replace the whole resource | no | yes | `PUT /api/orders/{id}` |
| PATCH | Change some fields | no | not guaranteed | `PATCH /api/orders/{id}` |
| DELETE | Remove | no | yes | `DELETE /api/wishlist-items/{id}` |

- **Safe** = does not change data. **Idempotent** = doing it twice has the same effect as once.

**PUT vs PATCH.** PUT sends the **complete** new representation; fields you leave out are reset or rejected. Repeating it gives the same result, so it is idempotent. PATCH sends only the **changes**:

```
PUT   /orders/12   { "status": "Shipped", "address": "5 Elm St", "note": "gift" }   all fields, replaces
PATCH /orders/12   { "status": "Shipped" }                                          one field, rest untouched
```

PATCH is idempotent when it says "set status to Shipped" and not idempotent when it says "add 1 to the quantity" (repeating it adds twice). Two concurrent PUTs of a stale full copy can silently erase each other's fields (a lost update, see 4.12); PATCH of different fields avoids that, and a version check (`If-Match`, 3.9) protects both.

Status code families:

| Code | Meaning | Example |
|---|---|---|
| 200/201/204 | Success / created / no content | normal responses |
| 202 | Accepted: work queued, not finished | `POST /reports` returns a job id; poll `GET /jobs/{id}` (3.6) |
| 304 | Not modified | conditional GET with `If-None-Match` (3.9) |
| 400 | Bad input | malformed JSON, validation errors (`errors` by field) |
| 401 | Not authenticated | missing or expired token |
| 403 | Authenticated but not allowed | a customer calling a staff-only endpoint |
| 404 | Not found | unknown id |
| 409 | Conflict | duplicate email, cancelling an already shipped order |
| 422 | Well-formed but semantically invalid | syntactically valid JSON that breaks a business rule (some teams use 400 instead; pick one and stay consistent) |
| 429 | Too many requests | rate limit hit; send `Retry-After` (3.7) |
| 500 | Server bug | unhandled exception |
| 503 | Service unavailable | overloaded or in maintenance; send `Retry-After`; clients should back off |

REST principle: URLs name **things** (`/customers`), methods say **what to do**. Use plural nouns, no verbs in paths.

## 1.5 Stateless vs stateful

- **Stateful server:** remembers you between requests (session in memory). If it restarts or you hit another server, you are logged out.
- **Stateless server:** every request carries everything needed (a JWT). Any server instance can answer.

A well-designed API is stateless. That single property is what makes horizontal scaling (Level 3) easy.

```
Stateful:   User -> Server A (has the session)    Server B has never heard of you
Stateless:  User -> Server A or B or C (all verify the same signed token)
```

## 1.6 Layered architecture

A common backend shape is Clean (onion) Architecture:

```
+--------------------------------------------------------+
| Api              controllers, middleware, DI wiring    |
|  +--------------------------------------------------+  |
|  | Infrastructure   ORM, repositories, migrations   |  |
|  |  +--------------------------------------------+  |  |
|  |  | Application   services, DTOs, validation   |  |  |
|  |  |  +--------------------------------------+  |  |  |
|  |  |  | Domain      entities, enums, rules   |  |  |  |
|  |  |  +--------------------------------------+  |  |  |
|  |  +--------------------------------------------+  |  |
|  +--------------------------------------------------+  |
+--------------------------------------------------------+
        Dependencies point INWARD only.
```

Why it matters for system design:

- Business rules do not depend on the database or web framework, so you can change either without rewriting rules.
- Application logic is testable with mocked repositories.
- It is the stepping stone to splitting into services later (Level 4), because the boundaries already exist.

## 1.7 Level 1 scenario

> **Scenario.** A customer of an online bookstore clicks "Login", then opens "My Orders". Trace every component.

1. Browser sends `POST /api/auth/login` with email and password over HTTPS.
2. API validates input (400 on failure), loads the customer, verifies the password hash.
3. API signs a JWT containing the customer id and role, returns it.
4. The SPA keeps the token client-side (memory, browser storage or a cookie, each with trade-offs: see 5.5) and attaches `Authorization: Bearer <token>` to later calls through a shared HTTP client wrapper.
5. `GET /api/orders?customerId=7` arrives. Middleware validates the token signature and expiry. The service checks that a customer may only see their own orders. The repository queries the database. DTOs (not entities) go back as JSON.

## 1.8 Level 1 exercises

**Exercise 1-1.** Which of the scenario steps above would break if the server kept sessions in memory and you ran two instances?

**Exercise 1-2.** A user opens `https://shop.example.com` for the first time. The round trip to the server is 50 ms. Ignoring DNS and server think time, roughly how long until the first byte of the HTML arrives, assuming TCP then TLS 1.3 then HTTP each cost one round trip? How long for the *next* request on the same connection?

**Exercise 1-3.** Pick the best status code: (a) registering an email that already exists, (b) an expired token, (c) a customer calling a staff-only endpoint, (d) a request body that is not valid JSON, (e) `POST /reports` that starts a 2-minute job and returns a job id.

### Answers to Level 1 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**1-1.** Login would "work" (instance A creates the session) and then the next request lands on instance B, which has no session, so the user appears logged out. The step that breaks is step 5 (every authenticated call). A signed JWT avoids this because any instance can verify it. Anything else stored in instance memory (caches, rate-limit counters, local uploads) has the same problem: move it to shared stores (3.2).

**1-2.**

```
t=0     client                                   server
t=50    TCP handshake    SYN ----------------->  (1 RTT = 50 ms)
t=100   TLS 1.3 setup    ClientHello ---------> (1 RTT = 50 ms)
t=150   HTTP request     GET /index.html ----->  (1 RTT = 50 ms)  first byte arrives
```

About 150 ms (approximate; plus DNS and server time). The next request on the same open connection needs only the HTTP round trip: about 50 ms. That is why connection reuse and CDNs (which shorten the RTT) matter.

**1-3.** (a) 409 (conflict); (b) 401; (c) 403; (d) 400; (e) 202 Accepted with the job id (and a status endpoint to poll).

</details>

---

# Level 2: A solid single-server application

## 2.1 API design that ages well

- **Resource-oriented routes:** `/customers/{id}/orders` or a filter `?customerId=`.
- **DTOs, never entities:** the wire format is a contract. If you return the database entity directly, a column rename breaks clients and you may leak fields (like a password hash).
- **Consistent errors:** a standard error body (for example RFC 7807 Problem Details) with a `detail` message, and `errors` by field for validation. Clients can then show field errors generically.
- **Versioning:** when you must break the contract, add `/api/v2/...` or a header. Never silently change a response shape.
- **Naming contract:** consistent ids (`orderId`, `customerId`), enums as text, dates in ISO format (`YYYY-MM-DD`, timestamps in UTC). Small conventions, applied everywhere, remove whole classes of bugs.

## 2.2 Authentication vs authorization

- **Authentication (authn):** who are you? Password check, JWT.
- **Authorization (authz):** what may you do? Roles and ownership.

Example rules for a bookstore: staff can manage the catalogue and see all orders. A customer can see only their own orders and addresses.

Two layers of authorization:

1. **Role check** (a role check on the endpoint, for example "only Staff") is coarse.
2. **Ownership check** (does this order belong to me?) is fine-grained and must be in the service layer. Forgetting this is the classic **IDOR** bug: a customer changes `/orders/99` to someone else's order id and it works.

JWT basics:

```
header.payload.signature
payload = { sub: 7, role: "Customer", exp: 1735000000 }
```

- Signed, not encrypted. Do not put secrets in the payload.
- Short expiry, because you cannot "log out" a stateless token before it expires without extra machinery (a deny-list or refresh-token rotation).
- The signing key lives in a secret manager or environment variables, never in git.

## 2.3 Pagination, filtering, sorting

Never return unbounded lists.

```
GET /api/orders?page=2&pageSize=25&status=Shipped
Response header: X-Total-Count: 1312     (or a "total" field in the body)
```

- **Offset pagination** (`page`, `pageSize`) is simple and gives page numbers. It gets slower deep into the list because the DB still walks past the skipped rows.
- **Keyset (cursor) pagination** (`?after=<lastId>`) is constant-speed but cannot jump to page 50. Details in the database guide.
- Cap `pageSize` (for example 200) so a client cannot ask for a million rows.

## 2.4 Validation and error handling

Three places, three purposes:

| Where | Purpose | Trust it? |
|---|---|---|
| Browser | Friendly, instant feedback | No |
| API input validation | Reject malformed requests (400) | Yes |
| Domain/service rules | Business rules (cannot cancel a shipped order) | Yes (409/400) |

A global exception middleware turns unexpected exceptions into a safe 500 without leaking stack traces.

## 2.5 Configuration and secrets

- Config differs per environment (dev, test, prod). Use per-environment config files plus environment variables.
- Secrets never go in the repo. Committed config files hold placeholders only.
- **12-factor rule:** config in the environment, logs to stdout, processes stateless, dependencies declared.

## 2.6 CORS in one paragraph

Browsers stop a page at `https://shop.example.com` from **reading** the response of a call to `https://api.example.com` unless the API says it is allowed (CORS headers). Three details people get wrong:

- CORS protects the user's browser, not the server. A "simple" cross-site request (for example a form POST) is still **sent** and may change data; only reading the response is blocked. That is why CSRF defences exist (5.5).
- Allow only the specific frontend origin, not `*`.
- Browsers reject `Access-Control-Allow-Origin: *` on requests that carry credentials (cookies), so credentialed calls need an explicit origin anyway.

## 2.7 Basic performance habits (before any "scaling")

1. **Measure first** (load-testing tools, logs, profilers). Guessing wastes weeks.
2. Fix **N+1 queries** (one query per row in a loop) with joins, eager loading or projection.
3. Add **indexes** for the columns you filter and join on.
4. **Select only needed columns** (projection into DTOs).
5. **Gzip/Brotli** compression and static-file caching headers.
6. Frontend: code-splitting, avoid re-fetching, debounce search inputs.

Most apps never need more than these.

## 2.8 Sessions vs tokens (JWT)

Two ways to remember who is calling between requests.

```
Server-side session                          Self-contained token (JWT)
-------------------                          --------------------------
login -> server stores {sid: 8f2.. -> user 7} login -> server signs {sub:7, role, exp}
client keeps cookie "sid=8f2.."              client keeps the token
each request: look sid up in a shared store  each request: verify signature + exp (no lookup)
logout / revoke: delete the row (instant)    logout / revoke: wait for expiry, or keep a deny-list
```

| | Server-side session | JWT access token |
|---|---|---|
| State on the server | Yes (a store such as Redis) | None (only the signing key) |
| Revoke one user now | Easy: delete the session | Hard: deny-list or short expiry |
| Scaling | Needs a shared store; one extra lookup per request | Any instance verifies alone |
| Size on the wire | Tiny id | Larger (claims and signature, often 500 bytes or more) |
| Stale permissions | Always current (read at lookup) | Stale until expiry (the role inside is a snapshot) |
| Typical client storage | `HttpOnly` cookie | Memory, browser storage or cookie (5.5) |
| Good for | Classic web apps, strong revocation needs | APIs, mobile apps, service-to-service |

Worked numbers (approximate): 1 million signed-in users x 1 KB of session data = about 1 GB of memory in the session store. That is cheap, so "sessions do not scale" is mostly a myth; the real cost is the lookup on every request and keeping the store highly available. A common compromise is a **short-lived access token** (5 to 15 minutes) plus a **rotating refresh token** kept server-side, so the server can still cut a user off within minutes.

## 2.9 OAuth 2.0 and OpenID Connect: authorization code with PKCE

You rarely write your own login any more. **OAuth 2.0** lets an app get limited access to an API on a user's behalf without seeing the password; **OpenID Connect (OIDC)** is a thin layer on top that also tells the app *who the user is* (an ID token). The flow for browser and mobile apps is the **authorization code flow with PKCE** (Proof Key for Code Exchange, "pixie").

```
 Browser app (client)              Authorization server (login page)         Resource API
        |                                       |                                  |
 1. make random code_verifier V; code_challenge C = BASE64URL(SHA-256(V))          |
        |--- 2. redirect: /authorize?client_id&redirect_uri&scope&state&C --------->|
        |                                       | 3. user logs in, consents        |
        |<-- 4. redirect back to redirect_uri?code=ABC&state ----|                  |
        |--- 5. POST /token  code=ABC + code_verifier=V --------->|                  |
        |                                       | 6. checks SHA-256(V) == C        |
        |<-- 7. access token (+ refresh token, + ID token for OIDC) ---|             |
        |--- 8. GET /orders   Authorization: Bearer <access token> ---------------->|
```

Why PKCE: the `code` travels through the browser URL, where another app or script might copy it. Without `V`, a stolen code is useless, because only the app that created `V` can redeem it. `state` is a random value the app checks on return, to stop forged callbacks (CSRF). Do not use the old *implicit* flow (tokens in the URL).

Vocabulary: **scope** = what access is requested (`orders:read`); **access token** = short-lived key to the API; **refresh token** = longer-lived, exchanged for new access tokens, stored carefully and rotated; **ID token** (OIDC) = a JWT describing the user.

Scenario: a bookstore wants "Sign in with a company account". It registers the SPA with the identity provider, uses the flow above, and validates each access token's signature, issuer, audience and expiry at the API. No password ever touches the bookstore.

## 2.10 Level 2 scenario

> **Scenario.** The Orders page takes 6 seconds to load with 20,000 orders.

Diagnosis path:

```
Is it the network?   -> check payload size. Returned all 20,000? -> add pagination (25/page)
Is it the API?       -> time it in logs. 4.8s in handler?        -> look at queries
Is it the DB?        -> EXPLAIN ANALYZE. Seq scan on orders?     -> add index on customer_id
Is it N+1?           -> 25 orders => 1 + 25 queries for titles?  -> join / eager load / projection
Is it the browser?   -> render of 20,000 rows?                   -> paginate; virtualise if needed
```

## 2.11 Level 2 exercises

**Exercise 2-1.** A customer requests `GET /api/orders/12` for an order that belongs to someone else. Which status code and why: 403 or 404?

**Exercise 2-2.** Your API uses 15-minute JWTs with no deny-list. A staff member is fired at 10:00 and you disable the account. Until when can their existing token still work, and name two ways to shorten that window.

**Exercise 2-3.** A listing uses `?page=N&pageSize=25` on a 1,000,000-row table. Roughly how many rows must the database step over to serve page 40,000, and what is the alternative?

**Exercise 2-4.** In the PKCE flow, an attacker's app on the same phone intercepts the redirect and gets `code=ABC`. Why can it not obtain tokens?

### Answers to Level 2 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**2-1.** 404 is often preferred so you do not reveal that the id exists; 403 is more explicit. Either is defensible if used consistently, but the ownership check must happen in the service layer (IDOR protection, 2.2).

**2-2.** Up to about 10:15 at worst: a token issued just before 10:00 stays valid for its full 15 minutes because the API verifies only the signature and expiry. Shorten it by (1) a shorter access-token lifetime with a server-side refresh token that you revoke, and (2) a deny-list of token ids (or a per-user "tokens valid after" timestamp) checked on each request.

**2-3.** Page 40,000 at 25 per page means skipping 39,999 x 25 = 999,975 rows (nearly the whole table) before returning 25. Use keyset pagination: `WHERE id > :lastSeenId ORDER BY id LIMIT 25`, which uses the index and is constant-time, at the cost of no "jump to page N".

**2-4.** To redeem the code at `/token` the app must present the `code_verifier` whose SHA-256 equals the `code_challenge` sent at the start. The attacker saw only the code (and maybe the challenge, which is a one-way hash), never the verifier, so the token request fails.

</details>

---

# Level 3: Scaling out

| Section | Topic |
|---|---|
| 3.1 to 3.2 | Vertical vs horizontal scaling, load balancing |
| 3.3 to 3.5 | Caching, CDN, connection pooling |
| 3.6 to 3.8 | Queues, rate limiting, API idempotency |
| 3.9 | HTTP caching: ETag, `Cache-Control`, 304 |
| 3.10 | Cache avalanche and the cache-aside write race |
| 3.11 | Webhooks |
| 3.12 | Queue failure handling: visibility timeout, poison messages, retries, lag |
| 3.13 to 3.14 | Level 3 scenario and exercises |

## 3.1 Vertical vs horizontal scaling

```
Vertical (scale up):          Horizontal (scale out):
+------------+                +-----+ +-----+ +-----+
|  BIGGER    |                | API | | API | | API |
|  SERVER    |                +-----+ +-----+ +-----+
+------------+                     \     |     /
 simple, has a ceiling,             +----------+
 single point of failure            |   Load   |
                                    | balancer |
                                    +----------+
```

- Vertical: add CPU/RAM. No code change, but a hard limit and one machine to lose.
- Horizontal: add machines. Needs stateless servers. Cost grows linearly, resilience improves.

## 3.2 Load balancing

A load balancer spreads requests across instances and removes unhealthy ones.

```
Client --> [ Load balancer ] --+--> API instance 1
                (health checks)+--> API instance 2
                               +--> API instance 3 ---> PostgreSQL
```

Algorithms:

| Algorithm | Idea | Good when |
|---|---|---|
| Round robin | Take turns | Similar requests |
| Least connections | Send to the least busy | Uneven request cost |
| IP/consistent hash | Same client, same server | You need stickiness (try to avoid) |

Layers: **L4** balances TCP connections (fast, simple); **L7** balances HTTP (routes by path, terminates TLS). The comparison table is in 4B.11.

Anything stored in one instance's memory (sessions, caches, rate-limit counters, uploaded files on local disk) breaks when requests alternate between instances (Exercise 1-1). Move it to shared stores (Redis, object storage).

## 3.3 Caching

Store the result of expensive work closer to the user.

```
Browser cache -> CDN -> API gateway cache -> App cache (Redis) -> DB buffer cache -> Disk
   fastest/closest                                                         slowest/furthest
```

### Cache patterns

| Pattern | How | Trade-off |
|---|---|---|
| **Cache-aside** (lazy) | App checks cache; on miss, reads DB, fills cache | Most common. First request is slow. Can be stale |
| **Write-through** | Write goes to cache and DB together | Reads fresh, writes slower |
| **Write-behind** | Write cache, flush DB later | Fast writes, risk of data loss |
| **Read-through** | Cache itself loads from DB on miss | Simpler app, cache must know the DB |

Cache-aside flow:

```
GET bestsellers:fiction
   |
   v
 [Redis hit?] --yes--> return (fast)
   |no
   v
 query DB -> store in Redis with TTL 60s -> return
```

### The hard part: invalidation

"There are only two hard things in computer science: cache invalidation and naming things."

- **TTL:** expire after N seconds. Simple. Accept N seconds of staleness.
- **Explicit invalidation:** delete the key when data changes. Accurate, but easy to forget a code path.
- **Versioned keys:** `catalogue:v123`. Change the version, old entries die naturally.

### Failure modes

- **Cache stampede:** a hot key expires and 1,000 requests hit the DB at once. Fix: let one request refill while others wait, and add jitter to TTLs (full treatment in 4B.12; the many-keys-at-once variant, the cache **avalanche**, is in 3.10).
- **Cache penetration:** requests for keys that never exist bypass the cache every time. Fix: cache the "not found" briefly, or put a **Bloom filter** (a compact set-membership test with no false negatives, 4B.9) in front.
- **Hot key:** one key gets all traffic. Fix: replicate it locally, or shard the key.
- **Eviction:** when memory fills, entries are dropped (LRU = least recently used is typical).

### What to cache in a shop

| Data | Cacheable? | Notes |
|---|---|---|
| Best-seller and category counts | Yes, TTL 30-60s | Expensive aggregation, tolerance for slight staleness |
| Category list for menus | Yes | Invalidate on category create/update/delete |
| Stock level at checkout | No | Users must see fresh data |
| Auth tokens/permissions | Careful | Stale permissions are a security risk |

## 3.4 CDN (Content Delivery Network)

Servers around the world cache your **static files** (JS, CSS, images) near users.

```
User in Pune  -> CDN edge in Mumbai (cache hit, 20ms)
                      | miss
                      v
                origin server (hosting, 300ms)
```

Modern frontend build tools output hashed filenames (`app.3f9a1c.js`). Because the name changes when the content changes, you can cache them for a year (`Cache-Control: public, max-age=31536000, immutable`) and never serve stale code. `index.html` itself should be short-cached or revalidated on each load (3.9).

## 3.5 Database connection pooling

Opening a DB connection is expensive and PostgreSQL has a limited number (each is a process). Apps keep a **pool** of reusable connections.

Common trap when scaling out: 10 API instances x pool of 100 = 1,000 connections, which can exceed PostgreSQL's limit. Fix: smaller per-instance pools, or a pooler like PgBouncer in front.

## 3.6 Message queues and asynchronous work

Do not make the user wait for work they do not need to wait for.

```
Synchronous:   Place order -> save -> send email -> update stats -> respond   (slow, fragile)

Asynchronous:  Place order -> save -> put "OrderPlaced" on queue -> respond  (fast)
                                              |
                                              v
                                       [ Queue ] ---> Worker: send email
                                                 ---> Worker: update stats
```

Benefits:

- **Faster responses.**
- **Decoupling:** the email service being down does not break checkout.
- **Buffering:** a spike of 10,000 events is absorbed and processed at a steady rate.
- **Retries:** failed jobs are retried automatically.

Costs: more moving parts, eventual consistency, and you must handle duplicates.

Delivery guarantees:

| Guarantee | Meaning | Reality |
|---|---|---|
| At-most-once | May lose messages | Fire-and-forget |
| At-least-once | May deliver duplicates | **Most common**, so make consumers idempotent |
| Exactly-once | Delivered once | Exactly-once *delivery* is impossible; exactly-once *effect* (at-least-once + idempotent consumer) is achievable (4B.8) |

**Idempotent consumer example:** the email worker records `processedMessageIds`. If the same message arrives twice, it sees the id and skips. Failure handling for queues (visibility timeouts, poison messages, retries) is in 3.12.

Queue vs pub/sub:

- **Queue:** each message goes to **one** worker (work distribution).
- **Pub/sub (topic):** each message goes to **every** subscriber (broadcast). "OrderPlaced" might fan out to email, audit-log and analytics.

Tools: RabbitMQ, Azure Service Bus, AWS SQS/SNS, Kafka (a log, better for streaming and replay), Redis streams. In most frameworks, an in-process background worker plus a channel or queue is the simplest start.

## 3.7 Rate limiting and throttling

Protect the system from abuse and from buggy clients of your own.

| Algorithm | Idea |
|---|---|
| Fixed window | N requests per minute, counter resets on the minute. Allows a burst of 2N at the boundary |
| Sliding window | Smoother, a bit more memory |
| **Token bucket** | Bucket refills at a steady rate; each request spends a token; allows controlled bursts |
| Leaky bucket | Requests drain at a constant rate |

Return **429 Too Many Requests** with `Retry-After`. Login endpoints deserve stricter limits (brute-force protection). With many instances, counters must be shared (Redis), otherwise each instance allows its own N.

## 3.8 Idempotency in APIs

Network retries mean the same POST may arrive twice (the client timed out but the server succeeded). A duplicate "place order" means the customer is charged twice.

Solution: the client sends an `Idempotency-Key: <uuid>` header. The server stores the key and the response. A repeat with the same key returns the stored response instead of creating again. Details that matter: store keys with an expiry (for example 24 hours), and make "check the key and do the work" atomic (a unique constraint on the key, in the same transaction as the work), otherwise two simultaneous retries both pass the check. Used again for consumers in 4B.8 and webhooks in 3.11.

## 3.9 HTTP caching: ETag, Cache-Control and 304

HTTP has caching built in; using it well removes load before any Redis is involved.

| Header | Direction | Meaning |
|---|---|---|
| `Cache-Control: max-age=60` | response | Any cache may reuse this for 60 seconds without asking |
| `Cache-Control: no-store` | response | Never store (sensitive data) |
| `Cache-Control: no-cache` | response | May store, but **revalidate** before each reuse |
| `Cache-Control: private` / `public` | response | Only the browser may keep it / shared caches (CDN) may too |
| `ETag: "v7-a91c"` | response | An opaque version tag of this representation |
| `If-None-Match: "v7-a91c"` | request | "Send the body only if the tag differs" |
| `If-Match: "v7-a91c"` | request (writes) | "Apply my change only if the tag still matches" (optimistic concurrency, 4.12) |

Conditional GET flow:

```
Browser                                   Server
  | GET /api/books/5 ------------------------>|
  |<-- 200 OK  ETag: "v7"  Cache-Control: no-cache   (body: 2 KB)
  |  ... later, user reopens the page ...
  | GET /api/books/5   If-None-Match: "v7" -->|  server recomputes the tag, it is still "v7"
  |<-- 304 Not Modified  (no body, about 200 bytes)
  |  browser reuses its stored copy
```

Worked numbers (approximate): a 2 KB response asked for 1,000 times per minute with 95% unchanged: 950 x about 0.2 KB instead of 950 x 2 KB. Per minute that is 950 x 0.2 + 50 x 2 = 290 KB instead of 1,000 x 2 = 2,000 KB, a saving of roughly 85% of the bytes. The server still does work to decide "unchanged", so the saving is bandwidth and rendering more than CPU, unless the tag is cheap (a version column or `updated_at`).

Rules of thumb: versioned static files get a year and `immutable` (3.4); `index.html` gets `no-cache` plus an ETag; API reads that vary per user must be `private`; never put personal data in a `public` response.

## 3.10 Cache avalanche and the cache-aside write race

**Avalanche vs stampede.** A *stampede* is one hot key expiring. An *avalanche* is **many keys expiring together** (a cache restart, or a batch loaded with the same TTL), or the whole cache going down, so the database receives the full read load at once.

```
All keys loaded at 00:00 with TTL 3600           With jitter: TTL = 3600 + random(0..600)
 DB load                                          DB load
   |        ____                                    |
   |       |    |                                   |   ___ ___ ___ ___   (gentle ripple)
   |_______|    |______                             |__/   V   V   V  \__
  00:00          01:00 (everything expires)
```

Numbers: 100,000 keys, each recomputed with a 5 ms query. If all expire in the same second the database faces 100,000 queries (500 seconds of single-connection work, queueing the whole site). With TTL jitter spread over 600 seconds the load is about 167 recomputes per second, which a database absorbs. Fixes: jittered TTLs, staggered warm-up, a second small in-process cache, keep the cache highly available (replicas), and load shedding so the database is protected when it does fall.

**The write race in cache-aside.** When data changes, should you update the cache or delete the key? Both orders can go wrong with concurrent requests. Timeline of the classic bug (**update the DB, then update the cache**, two writers):

```
time   Writer A                     Writer B                     DB      Cache
t1     UPDATE price=10 ----------->                              10
t2                                  UPDATE price=20 ----------->  20
t3                                  SET cache price=20 -------->          20
t4     SET cache price=10 -------->                                       10   <- stale forever
```

DB says 20, cache says 10 until the TTL ends. The usual fix is **update the DB, then delete the cache key** (let the next read refill). A smaller race remains on the read side:

```
time   Reader R                     Writer W
t1     cache miss; SELECT price -> 10 (old)
t2                                  UPDATE price=20; DELETE cache key
t3     SET cache price=10  <- stale value written AFTER the delete
```

It needs a read to be slower than a write, so it is rare; defences: a short TTL as a backstop (always), a **delayed second delete** a second or so after the write ("double delete"), or versioned values (never overwrite a newer version with an older one). Never delete the cache *before* updating the DB: a reader refills the old value between the two steps and it sticks.

## 3.11 Webhooks

A **webhook** is the provider calling *your* endpoint when something happens (a payment succeeded), instead of you polling. It is an event over plain HTTP, and it has the same problems as any at-least-once message.

```
Provider                                     Your endpoint
  | event created (id evt_42) -----------------> |
  |   POST /hooks/payments                       |  1. verify signature
  |   X-Signature: t=1700000000,v1=<hmac>        |  2. check timestamp is recent
  |   {"id":"evt_42","type":"payment.ok",...}    |  3. dedupe on id (idempotency, 3.8)
  |                                              |  4. enqueue the work, return 200 FAST
  |<--------------------------- 200 OK ---------|
  |  no 2xx within the timeout? retry: 1m, 5m, 30m, 2h ... (exponential), then give up
```

- **Signing:** the provider computes `HMAC-SHA256(secret, timestamp + "." + body)`; you recompute and compare in constant time. Without it anyone can POST fake "payment succeeded" events. Reject old timestamps to stop **replays**.
- **Retries:** if you answer slowly or with a 5xx, the provider resends. So you **will** see duplicates and out-of-order events.
- **Idempotency:** store the event id (unique constraint) and skip repeats; make handlers safe to run twice.
- **Respond fast:** do the real work from a queue (3.6), not inside the HTTP call, or timeouts cause retries of half-done work.
- **Ordering:** do not rely on arrival order; use the event's timestamp or version, or fetch the current state from the provider's API when the event arrives.
- **Operations:** let the provider's dashboard replay events; keep your own log of received payloads; alert if no webhook arrives for an unusual time.

## 3.12 Queue failure handling: visibility timeout, poison messages, retries, lag

Level 3.6 said "failed jobs are retried". The details decide whether that works.

**Visibility timeout (leases on messages).** When a worker receives a message it is not deleted; it becomes **invisible** to other workers for a timeout. The worker deletes it after success. If the worker crashes, the timeout expires and the message reappears for another worker.

```
t=0    worker W1 receives M (invisible for 30 s)
t=12   W1 crashes
t=30   M becomes visible again          t=31 worker W2 receives M, processes, deletes it
Choosing the timeout: if processing normally takes 20 s (p99 = 25 s), a 30 s timeout is tight; if it is too short, M
reappears while W1 is still working and is processed TWICE. If too long, a crashed job waits a long time.
Rule of thumb (approximate): a few times the p99 processing time, with a heartbeat that extends it for long jobs.
```

**Poison messages.** A message that always fails (bad data, a bug) would be retried forever and block the queue (or burn CPU). Count deliveries; after N attempts (say 5) move it to a **dead-letter queue (DLQ)**, alert, and inspect it.

**Retry topology with delays.** Immediate retries hammer a struggling dependency. Use retry queues with growing delays:

```
 main queue --> worker --fails--> retry-1 (delay 10 s) --> worker --fails--> retry-2 (delay 2 min)
      ^                                                                           |
      |                                                                       fails again
      +------------------- replay after the bug is fixed <------ DLQ <-----------+ (after N attempts)
```

Delays can be implemented with per-delay queues, a broker's delayed-delivery feature, or a `not_before` timestamp. Only retry **transient** errors (timeouts, 503); send permanent errors (validation failure) straight to the DLQ. **Replay** from the DLQ only after the cause is fixed, and only if handlers are idempotent.

**Ordering vs parallelism.** More workers means higher throughput but no ordering. To keep events for one entity in order, route by a **partition key** (all events of order 99 go to one partition and are handled by one consumer at a time), accepting that one very busy key cannot be parallelised (4B.10).

```
events: A1 B1 A2 C1 B2 A3   partition key = entity id
  partition 0 (A): A1 A2 A3  ---> consumer 1   (in order)
  partition 1 (B): B1 B2     ---> consumer 2
  partition 2 (C): C1        ---> consumer 3        max useful consumers = number of partitions
```

**Consumer lag.** Lag is how far consumers trail the newest message (a message count, or the age of the oldest unprocessed message). Monitor it and alert on **age**, not just depth. Worked example: producers add 500 msg/s; each worker does 100 msg/s; 4 workers handle 400 msg/s, so lag grows by 100 msg/s, i.e. 6,000 more waiting messages every minute and 360,000 after an hour. Fix by adding two workers (600 msg/s > 500 msg/s, leaving about 17% headroom) or reducing work per message. With a log-based broker, lag is the difference between the latest offset and the group's committed offset.

**Inbox pattern (for consumers).** The mirror of the outbox (4.13): the consumer records each processed message id in an `inbox` table **in the same transaction** as its own database changes. A redelivered message hits the unique key and is skipped, which turns at-least-once delivery into an exactly-once *effect* (4B.8).

```
BEGIN;
  INSERT INTO inbox(message_id) VALUES ('evt_42');   -- unique: duplicate -> error -> skip
  UPDATE stock SET qty = qty - 1 WHERE sku = 'X';    -- the real work
COMMIT;                                              -- ack the message AFTER the commit
```

## 3.13 Level 3 scenario

> **Scenario.** Flash sale at noon: 5,000 shoppers log in and open the sale page within 5 minutes. The single API server hits 100% CPU.

Design:

```
                    +-------+
Users --> CDN ----> |  SPA  | (static, cached at edge)
   |                +-------+
   +--> Load balancer --> API x4 (stateless, autoscale on CPU)
                              |        |
                              |        +--> Redis: cache sale page (TTL 30s)
                              v
                         PgBouncer --> PostgreSQL (primary)
```

- Static assets from the CDN take load off the API entirely.
- Sale-page product list and counts cached 30s: 5,000 users cause about 2 DB queries per minute, not 5,000.
- 4 stateless API instances share the login burst (password hashing is CPU-heavy by design).
- Rate-limit login to slow attackers.
- Stampede protection on the cache so 12:00:30 (TTL expiry) does not hit the DB with 1,000 simultaneous recomputes.

## 3.14 Level 3 exercises

**Exercise 3-1.** The "place order" endpoint must email the customer a receipt. Draw the queue-based version and say what happens if the email provider is down for an hour.

**Exercise 3-2.** A cache holds 200,000 product pages, all loaded at 00:00 with a 1-hour TTL. The database can serve 500 queries per second. What happens at 01:00 if traffic touches every key within a few seconds, and how do you fix it? Give the numbers.

**Exercise 3-3.** A payment provider's webhook times out after 5 seconds. Your handler takes 8 seconds (it sends emails and updates reports before answering). What goes wrong, and what is the fix?

**Exercise 3-4.** Producers add 300 messages per second. Each worker handles 80 per second. How many workers do you need, and is the bare minimum enough?

### Answers to Level 3 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**3-1.** Order endpoint saves the order and puts `OrderPlaced` on a queue, then returns. An email worker consumes it. If the provider is down for an hour the messages wait in the queue (buffering); the worker retries with exponential backoff and jitter (3.12); after N failed attempts a message goes to the **dead-letter queue** for inspection and later replay. The consumer must be idempotent (no double receipts), for example with an inbox table.

**3-2.** At 01:00 all 200,000 keys expire together (an avalanche): up to 200,000 queries arrive in a few seconds against 500 per second, so a backlog of 200,000 / 500 = 400 seconds, during which the site is effectively down and the database may fall over. Fix: add random jitter to TTLs (say 3,600 s plus 0 to 1,200 s). Recomputes then spread over 1,200 s: 200,000 / 1,200 = about 167 per second, well under 500. Also: staggered warm-up, one request refills while others wait (coalescing), and a highly available cache.

**3-3.** After 5 seconds the provider counts a failure and retries, while your first attempt is still running. You get duplicate processing (double emails) and the provider eventually disables the endpoint. Fix: verify the signature, record the event id (unique), put the work on a queue, and return 200 within milliseconds; make the worker idempotent.

**3-4.** 300 / 80 = 3.75, so at least 4 workers. Four workers give 320 per second, only 20 spare (about 6% headroom): any slowdown or spike makes lag grow without bound. Five workers (400 per second, 25% headroom) is a safer start, plus an alert on message age.

</details>

---

# Level 4: Distributed systems

| Section | Topic |
|---|---|
| 4.1 to 4.3 | Why distribution is hard, CAP/PACELC, consistency models |
| 4.4 to 4.5 | Replication, sharding |
| 4.6 to 4.8 | Monolith vs services, communication, events |
| 4.9 to 4.10 | Sagas and outbox (intro), search and polyglot persistence |
| 4.11 | Life of one write: where each guarantee can be lost |
| 4.12 | Concurrency control: two buyers, one last ticket |
| 4.13 | Saga and outbox in depth |
| 4.14 | Change data capture (CDC) |
| 4.15 to 4.16 | Level 4 scenario and exercises |

Each section points to the matching deep dive in Level 4B (4.3 to 4B.3, 4.4 to 4B.6 and 4B.7, 4.5 to 4B.4, 4.9 to 4B.5).

## 4.1 Why distribution is hard

The **eight fallacies** engineers wrongly assume: the network is reliable, latency is zero, bandwidth is infinite, the network is secure, topology does not change, there is one owner of the whole network, transport cost is zero, the network is homogeneous.

In a single process a function call either returns or throws. Across a network there is a third outcome: **you do not know** (timeout). Did the payment go through? Design for that uncertainty.

## 4.2 CAP theorem and PACELC

During a network **P**artition, a system must pick between:

- **C**onsistency: every read sees the latest write (or an error).
- **A**vailability: every request gets a response (maybe stale).

```
        Consistency
           /\
          /  \
   CP    /    \    CA  (only without partitions: single node)
        /______\
 Partition-    Availability
 tolerance        AP
```

Partitions are a fact of life, so the real choice is CP vs AP. The triangle is a first approximation (it hides latency, and "pick two" is misleading); 4B.2 refines it.

- **CP example:** seat or inventory allocation. Better to refuse a booking than sell the same seat twice. (Money is more nuanced: a single bank's ledger is CP, but flows *between* banks are often AP with later reconciliation.)
- **AP example:** a social "like" count. Showing 1,203 vs 1,205 for a few seconds is fine.

**PACELC** adds: even with no partition (**E**lse), you trade **L**atency against **C**onsistency (waiting for replicas costs time).

A single database node has no partition problem. The questions start when you add replicas. Formal definitions, a partition timeline and a classification of real systems are in 4B.2.

## 4.3 Consistency models (weak to strong)

| Model | Guarantee | Example |
|---|---|---|
| Eventual | Replicas converge "eventually" | DNS, replica reads |
| Read-your-writes | You see your own updates | After editing your profile, you see your edit |
| Monotonic reads | You never see time go backwards | No flip-flopping between old and new |
| Causal | Cause appears before effect | A reply never appears before its question |
| Linearizable (strong) | Behaves like one copy | Leader election, locks, money |

Scenario: a user edits their shipping address, the page reloads from a **read replica** that is 2 seconds behind, and the old address shows. Fixes: read from the primary for a short window after a write, or route that user to the primary ("sticky after write").

Deeper: the full ladder, quorum maths and clocks are in 4B.3.

## 4.4 Replication

Copy data to more than one node.

```
              writes
Client ------------------> [ Primary ] ---- WAL stream ----> [ Replica 1 ]  <--- reads
                               |                       \---> [ Replica 2 ]  <--- reads
```

- **Why:** high availability (promote a replica if the primary dies), read scaling, backups without load, geographic proximity.
- **Synchronous replication:** primary waits for the replica to confirm. No data loss on failover, but slower writes and a blocked primary if the replica is down.
- **Asynchronous:** primary does not wait. Fast, but a failover can lose the last few transactions, and replicas lag.
- **Topologies:** single-leader (most common, simplest), multi-leader (conflicts must be resolved), leaderless (Dynamo-style quorums).

**Quorum:** with N replicas, write to W and read from R. If `R + W > N`, a read overlaps at least one up-to-date node. Worked tables are in 4B.3.

**Split brain:** two nodes both believe they are primary after a partition and accept different writes. Prevented by consensus-based leader election (4B.7) and **fencing**: a number that only grows is issued with each leadership grant, and the storage layer rejects requests carrying an older number (4B.6).

Deeper: replication modes, conflict resolution and failover in 4B.6; consensus in 4B.7.

## 4.5 Partitioning and sharding

When one machine cannot hold or serve all the data, split it.

```
              Router (knows the mapping)
             /          |            \
        Shard A      Shard B      Shard C
      users 1-1M    users 1M-2M   users 2M-3M     (range)
      hash(id)%3=0  hash(id)%3=1  hash(id)%3=2    (hash)
```

Four strategies exist: **range**, **hash**, **directory** and **consistent hashing** (the last one moves only about K/N keys when a node is added, where K is the number of keys and N the node count after the change). Their pros, cons, the shard-key checklist and resharding methods are compared in 4B.4, and how many logical shards to choose is in 4B.4.1.

Costs of sharding (why you delay it): cross-shard joins and transactions are painful, re-sharding is hard, every query needs the **shard key**, and operations multiply. First exhaust: indexes, caching, read replicas, archiving old data, bigger hardware, and PostgreSQL native partitioning (which is one database, covered in the DB guide).

For a multi-tenant SaaS product, a natural shard key is `tenantId`, because queries almost always stay inside one customer company.

## 4.6 Monolith, modular monolith, microservices

```
Monolith:                    Microservices:
+--------------------+       +------+   +---------+   +--------+
| Auth    | Catalog  |       | Auth |   | Catalog |   | Orders |
| Orders  | Payments |       +--+---+   +----+----+   +----+---+
| Shipping           |          |            |             |
| (one deployable)   |        own DB       own DB        own DB
+---------+----------+
          |
       one DB
```

| | Monolith | Microservices |
|---|---|---|
| Deploy | One unit | Independent per service |
| Team scaling | Hard past about 20-30 devs | Teams own services |
| Complexity | In the code | In the network and operations |
| Data consistency | ACID transactions | Eventual, sagas |
| Latency | In-process calls | Network calls |
| Debugging | Stack trace | Distributed tracing |

A **modular monolith** is the sensible default: strict module boundaries inside one deployable. Extract a service only when you have a concrete reason: different scaling profile, different team, different release cadence, or fault isolation.

Signs you are ready for microservices: many teams stepping on each other, one module needs 50x the capacity, or a module must use a different technology. Signs you are not: "it sounds modern".

## 4.7 Service communication

- **Synchronous:** REST, gRPC. Simple request/response, but the caller is coupled to the callee's availability. If service A calls B calls C, availability multiplies: 99.9% x 99.9% x 99.9% is about 99.7%.
- **Asynchronous:** events through a broker. Loose coupling, resilient, harder to follow.
- **API gateway:** one front door for external clients (auth, rate limits, routing, aggregation). Compared with reverse proxies and service meshes in 4B.11.
- **Service discovery:** how services find each other when addresses change (DNS, Consul, Kubernetes services).
- **BFF (Backend for Frontend):** a thin API per client type (web, mobile) that shapes data for it.

## 4.8 Event-driven architecture

Services publish **events** (facts that happened: `OrderPlaced`), and others react.

```
Order service --publishes--> [ Event bus ] --> Notification service
                                          --> Audit service
                                          --> Reporting service
```

Patterns:

- **Event notification:** a small event, consumers call back for details.
- **Event-carried state transfer:** the event has the data; consumers keep their own copy.
- **Event sourcing:** store the **sequence of events** as the source of truth; current state is a replay. You get a full audit trail and time travel, at the cost of complexity (schema evolution, projections).
- **CQRS:** separate the **write model** (commands) from the **read model** (queries). The read side can be a denormalised, cached, or search-optimised copy.

```
Command --> [ Write model / primary DB ] --events--> [ Projector ] --> [ Read model: report tables / Elasticsearch ]
Query   ------------------------------------------------------------>  [ Read model ]
```

Use CQRS when reads and writes have very different shapes or scale (a sales dashboard with heavy aggregates vs simple order updates). Do not use it for a CRUD app that is fine as it is.

## 4.9 Distributed transactions: Saga and Outbox

You usually cannot (and rarely should) use one ACID transaction across services. Two practical tools:

**Saga:** a sequence of local transactions, each with a **compensating action** to undo it.

```
Place-order saga (inventory, payment and shipping are separate services):
1. Inventory service: reserve stock       (compensate: release the stock)
2. Payment service:   charge the card     (compensate: refund)
3. Shipping service:  create the shipment (the last step that can fail)
If step 3 fails -> run compensations in reverse order: refund the card, then release the stock.
```

Some steps are **compensable** (can be undone), one is the **pivot** (the point of no return: after it succeeds the saga must run forward to the end), and later steps are **retriable** (they must eventually succeed, so you retry them rather than undo them, for example "send confirmation email"). Walkthrough and sequence diagram in 4.13.

- **Choreography:** each step reacts to events. Simple but hard to follow.
- **Orchestration:** a coordinator tells each step what to do. Easier to reason about.

Deeper: 2PC, 3PC and the comparison table in 4B.5.

**Transactional outbox:** the dual-write problem. You save to the DB **and** publish an event; if the process crashes between them, one happened and the other did not.

```
BEGIN;
  UPDATE orders SET status = 'Paid' WHERE id = 99;
  INSERT INTO outbox(event_type, payload) VALUES ('OrderPaid', '{...}');   -- same transaction
COMMIT;
-- A separate relay reads outbox rows and publishes them, marking them sent.
-- At-least-once delivery, so consumers must be idempotent.
```

## 4.10 Search, analytics and polyglot persistence

Different data stores for different jobs:

| Need | Tool |
|---|---|
| Transactions, relations | PostgreSQL |
| Cache, counters, rate limits, sessions | Redis |
| Full-text search, fuzzy match, faceting | Elasticsearch/OpenSearch (or PostgreSQL full-text first) |
| Huge write streams, time series | Cassandra, TimescaleDB, ClickHouse |
| Files, exports, backups | Object storage (S3/Blob) |
| Analytics over history | Data warehouse (BigQuery, Snowflake, Redshift) |

Rule: start with PostgreSQL. It does a surprising amount (JSON, full-text, queues via `SKIP LOCKED`). Add a store when you can name the specific limit you hit.

**Single source of truth:** one system owns each fact. Other stores are derived copies that can be rebuilt.

## 4.11 Life of one write: where each guarantee can be lost

This section ties Level 4 together and is the bridge to Level 4B. Follow one `INSERT` from the user's click to a replica, and ask at each step: if something dies *here*, what do I lose?

```
 1            2           3              4                              5
Client --> Load balancer --> API --> Primary database ----------------------------> ack to client
                                       | a. change the page in memory
                                       | b. append to WAL buffer, fsync WAL to disk   (durable on THIS machine)
                                       | c. stream WAL records ------> Replica 1 (same zone)   ---+
                                       |                       \-----> Replica 2 (other zone)  ---+-- how many must confirm?
                                       v                                                        |
                                 reply "committed"  <---- waits for 0, 1, or a quorum of acks --+
```

| Step | What happens | If it fails here | Guarantee at risk |
|---|---|---|---|
| 1 | Request leaves the client, may time out | Client does not know if it was processed: retry needs an idempotency key (3.8) | Consistency of the outcome (duplicates) |
| 2 | Load balancer picks a healthy API instance | All instances unhealthy: errors | **Availability** |
| 3 | API validates, opens a transaction | Crash before commit: transaction rolls back, nothing happened | None (atomicity, 4B.1) |
| 4a-b | Primary writes the WAL and fsyncs | Crash before the fsync: the commit was not acknowledged, so nothing is lost. Crash after: recovery replays the WAL | **Durability** is created here |
| 4c | WAL streams to replicas | Async: a replica trails; a failover now loses the recent commits | **Durability** (across machines) |
| 5 | Primary decides when to answer (own fsync only, 1 replica, or a quorum) | The more acks you wait for, the fewer commits can be lost but the slower and less available the write | The durability / latency / availability trade |
| after | A reader hits a replica that is behind | Stale read | **Consistency** (4.3) |
| after | Primary dies; a replica is promoted | Writes stop during detection and promotion; async-acked writes may be gone | **Availability** and **durability** |
| after | Network splits and two nodes both accept writes | Divergent data | **Consistency** (split brain; fencing and quorum fix it, 4B.6 and 4B.7) |

Worked numbers (approximate, same-region): client to load balancer to API 3 ms; transaction work 2 ms; WAL fsync on SSD 1 ms; reply 1 ms. Async replication answers in about 7 ms. Waiting for one same-zone replica adds a round trip (0.5 ms) plus its fsync (1 ms): about 8.5 ms. Waiting for a replica in another zone (2 ms round trip) adds about 3 ms: about 10 ms. A replica on another continent (100 ms round trip) makes every write about 100 ms slower, which is why long-distance synchronous replication is rare.

Failover timeline (typical numbers, approximate):

```
t=0 s    primary dies
t=0-9 s  replicas notice: 3 missed heartbeats at 3 s intervals (shorter = faster, but more false alarms)
t=9-14 s one replica is promoted (the most up to date one is chosen)
t=14-19 s clients and the load balancer learn the new address, connection pools reconnect
          writes failed for about 20 s (RTO ~ 20 s). Async lag of 200 ms at 1,000 writes/s means about 200 commits may be lost (RPO).
```

Reading guide: durability is decided at 4a-4c and 5; consistency is decided by which node a *read* may use; availability is decided by how many nodes a write needs. Level 4B opens each: ACID and the WAL (4B.1), CAP (4B.2), quorums (4B.3), replication (4B.6) and consensus (4B.7).

## 4.12 Concurrency control: two buyers, one last ticket

The most common concurrency bug in real applications is the **lost update**. One ticket is left (`stock = 1`). Buyer A and buyer B click "Buy" at the same moment.

```
Table tickets(event_id, stock, version)     row: (1, 1, 7)

time   Buyer A                              Buyer B                          row now
t1     SELECT stock ... -> 1                                                 stock=1
t2                                          SELECT stock ... -> 1            stock=1
t3     (app: 1 > 0, ok) UPDATE SET stock=0                                   stock=0
t4                                          (app: 1 > 0, ok) UPDATE SET stock=0   stock=0
t5     "Confirmed!"                         "Confirmed!"           TWO tickets sold, ONE existed
```

Both transactions read before either wrote, then each wrote a value computed from stale data. Fixing it means making the "check and decrement" atomic. Three standard fixes, then a distributed variant.

### Fix 1: optimistic locking (version column)

Do not hold a lock; **detect** that someone else changed the row, and retry or fail.

```
t1  A: SELECT stock, version  -> (1, 7)
t2  B: SELECT stock, version  -> (1, 7)
t3  A: UPDATE tickets SET stock = stock - 1, version = version + 1
         WHERE event_id = 1 AND version = 7 AND stock > 0;      -> 1 row affected  (A wins)
t4  B: same statement with version = 7                           -> 0 rows affected (version is now 8)
    B must re-read (sees stock 0) and report "sold out".
```

Always check the **rows-affected** count: 0 means you lost the race. Good when conflicts are rare (most edits to different rows, documents, profiles). Under contention the retries waste work: with 100 buyers racing for 100 tickets on one row, one buyer wins per round, so total attempts are 100 + 99 + ... + 1 = 5,050 instead of 100.

### Fix 2: pessimistic lock (`SELECT ... FOR UPDATE`)

```
BEGIN;
SELECT stock FROM tickets WHERE event_id = 1 FOR UPDATE;   -- B blocks here until A commits or rolls back
-- app checks stock > 0 ...
UPDATE tickets SET stock = stock - 1 WHERE event_id = 1;
COMMIT;                                                    -- releases the lock
```

After A commits, B's `SELECT` returns `stock = 0` and B stops. Correct and simple, but the lock is held while your application code runs and across the network round trips, so throughput on a hot row is limited by lock hold time (next table). Keep such transactions short and always lock rows in the same order to avoid deadlocks.

### Fix 3: one atomic conditional UPDATE (usually best)

```
UPDATE tickets
   SET stock = stock - 1
 WHERE event_id = 1 AND stock > 0;
-- rows affected = 1: you got a ticket.   rows affected = 0: sold out. No separate read, no race.
```

The database takes a brief row lock, re-evaluates `stock > 0` against the latest committed row, and decrements, all in one statement. It cannot oversell and holds the lock for the shortest time.

### Comparison

| | Optimistic (version) | `FOR UPDATE` | Atomic conditional `UPDATE` |
|---|---|---|---|
| Round trips | 2 (read, write) plus retries | 3 to 4 (begin, lock, update, commit) | 1 |
| Lock held | None while thinking | Whole transaction | One statement |
| Under heavy contention | Many failed attempts | Queue forms, orderly | Queue forms, shortest |
| Needs retry logic | Yes | No (but handle deadlocks) | No |
| Best for | Rare conflicts, long user "think time" (editing a form) | Multi-row logic that must see a stable state | Counters, stock, balances |

Worked numbers (approximate): if the row lock is held 5 ms per buyer (`FOR UPDATE` with app logic and round trips), the row can serve at most 1 / 0.005 = 200 purchases per second. If the atomic `UPDATE` holds it 0.5 ms, the same row can serve about 2,000 per second. Ten times the throughput from changing how long the lock lives. For a really hot row (a flash sale on one product), split the stock into several rows (10 rows of 10 tickets, pick one at random) as in the hot-key trick of 4B.4.

### Distributed variant: hold (reservation) with expiry

Ticket buying is not instant: the user picks a seat, enters card details (minutes), then pays. You cannot hold a database lock that long. Instead create a **hold** that expires:

```
 AVAILABLE --(user selects seat; INSERT hold with expires_at = now+10 min)--> HELD
 HELD --(payment succeeds in time)--> SOLD
 HELD --(10 minutes pass, or user abandons)--> AVAILABLE again
```

```
INSERT INTO holds(seat_id, user_id, expires_at)
VALUES (:seat, :user, now() + interval '10 minutes')
ON CONFLICT (seat_id) DO UPDATE
   SET user_id = :user, expires_at = now() + interval '10 minutes'
 WHERE holds.expires_at < now();          -- only take over an EXPIRED hold
-- rows affected 1 = you hold the seat.   0 = someone else holds it.
```

The unique constraint on `seat_id` makes the database the single arbiter. At payment time re-check that the hold is still yours and unexpired, then mark the seat sold in the same transaction. If the hold lives in Redis instead (`SET seat:42 user7 NX EX 600`), Redis is only a fast gate: the database remains the source of truth, and the payment step still verifies against it (and ideally carries a fencing token, 4B.6) because a Redis key can vanish on failover.

| | Atomic `UPDATE` (instant buy) | Hold with expiry (multi-step buy) |
|---|---|---|
| Time the item is reserved | Milliseconds | Minutes |
| State to manage | None | Expiry, cleanup, "who owns the hold" |
| Failure to handle | Sold out | Payment after hold expired, abandoned holds, clock skew (use the database's `now()`, not the app server's) |
| Typical use | Stock decrement | Seats, hotel rooms, flash-sale carts |

Scenario: 10,000 users hit a 100-seat concert at once. Each seat selection runs the hold `INSERT`; 100 succeed, 9,900 get "seat taken" instantly and choose again; abandoned holds expire after 10 minutes and return to the pool. No oversell is possible because the unique key admits one holder per seat. The surrounding payment steps are a saga (4.13).

## 4.13 Saga and outbox in depth

4.9 introduced the two tools. Here is how a forward saga actually runs.

**Orchestrated place-order saga** (state kept in a `sagas` table so the orchestrator can resume after a crash):

```
Client      Orchestrator        Inventory        Payment          Shipping
  |--POST order-->|                 |               |                |
  |          save saga STARTED      |               |                |
  |               |--reserve(saga42,#1)-->|         |                |
  |               |<--reserved------------|         |                |
  |               |--charge(saga42,#2)------------->|                |
  |               |<--charged-----------------------|                |
  |               |--createShipment(saga42,#3)---------------------->|   <- PIVOT
  |               |<--FAILED: no courier available-------------------|
  |               |--refund(saga42,#2)------------->|   compensate in reverse order
  |               |<--refunded----------------------|
  |               |--release(saga42,#1)-->|         |
  |               |<--released------------|         |
  |<--order FAILED (customer told, can retry)|
```

**Step classes**

| Step | Class | Action | Compensation |
|---|---|---|---|
| 1 Reserve stock | Compensable | Decrement available, create reservation | Release the reservation |
| 2 Charge card | Compensable | Capture payment | Refund (semantic: money returns in days) |
| 3 Create shipment | **Pivot** | The last step that can fail; success commits the saga to finish | none: after it succeeds nothing is undone |
| 4 Send confirmation email | Retriable | Notify the customer | none: retry until it works |
| 5 Award loyalty points | Retriable | Credit points | none: retry until it works |

**Rules that make it safe**

- **Idempotent steps:** every command carries `(saga_id, step)` as an idempotency key (3.8). A resent `charge` returns the first result and never charges twice. Compensations are idempotent too (two refunds for one charge is a bug).
- **Persist before you act:** the orchestrator writes "about to send charge" to the saga table, then sends. After a crash it re-sends from the recorded state. The send uses the outbox below so the write and the message cannot diverge.
- **Compensations can arrive before the action:** a timeout makes the orchestrator ask for a refund while the charge is still in flight. The payment service records "saga42 cancelled" so a late `charge` is rejected.
- **Visible intermediate states:** between steps the order is `PENDING`. Show that to users; do not pretend atomicity.
- **Failed compensations** go to retry and then to a human queue (alert), never silently dropped.

**Outbox relay: two ways to ship the rows**

```
Polling publisher                                  Log-based CDC (4.14)
App --> DB [orders][outbox]                        App --> DB [orders][outbox] --> WAL
         ^   |                                                                      |
         |   | SELECT ... WHERE sent=false                                          | read the change log
         |   v      publish, then UPDATE sent=true                                  v
         +-- Relay process ----------> Broker                  CDC connector -------------> Broker
```

| | Polling publisher | Log-based CDC |
|---|---|---|
| Latency | Poll interval (for example 1 s) | Typically well under a second |
| Load on DB | Repeated queries and updates | Reads the log; almost no query load |
| Ordering | Per outbox id, needs care with several relays | Log order preserved |
| Complexity | Simple, a small loop | A connector to run and monitor |
| Risk | Relay crashes between publish and `sent=true`: duplicate publish (fine, consumers are idempotent) | A stalled connector makes the database retain log files (watch disk) |

Either way delivery is at-least-once, so consumers use the **inbox** pattern (3.12).

## 4.14 Change data capture (CDC)

**CDC** turns a database's changes into a stream of events so other systems (search index, cache, warehouse, outbox relay) stay in sync **without dual writes** (writing to the database and to another system in application code, which can half-fail).

| | Polling (`updated_at > :last`) | Triggers | Log-based |
|---|---|---|---|
| How | Query for rows changed since the last run | A trigger copies each change into a changes table | Read the database's own write-ahead/replication log |
| Sees deletes? | No (unless soft delete or tombstones) | Yes | Yes |
| Extra write cost | None | Every write does extra work (roughly 10 to 30% overhead, approximate) | Almost none on the write path |
| Delay | Polling interval (every 5 s: average 2.5 s) | Near instant | Near instant |
| Misses intermediate states | Yes (two updates between polls look like one) | No | No |
| Operational cost | Lowest | Triggers are easy to forget and hard to migrate | Needs a connector; a slow consumer forces the database to keep log files |

```
 DB [WAL / binlog] --> CDC connector --> topic "orders.changes" --> search indexer
        (committed changes only,                                 --> cache invalidator
         in commit order)                                        --> warehouse loader
```

Practicalities: first take a consistent **snapshot** of existing rows, then stream changes from the log position where the snapshot was taken; per-key ordering is preserved if the key chooses the partition (4B.10); handle schema changes with versioned event schemas; events show **after-images** (and often before-images) of rows, not business intent, so name consumers carefully ("row changed" is not "order was cancelled"; that is what outbox events express).

Worked numbers (approximate): 2,000 row changes per second at about 1 KB each is 2 MB/s, about 170 GB per day of change events: size broker retention (say 3 days = about 520 GB) and consider filtering columns.

## 4.15 Level 4 scenario

> **Scenario.** An invoicing SaaS grows to 200 business customers (multi-tenant), each with about 2M invoices. The revenue dashboard is slow and searching invoices by text is slower still.

Reasoned design:

1. **Tenancy:** add `tenant_id` to every table, and to every index as the leading column. All queries filter by it. (Row-level security in PostgreSQL as a safety net.)
2. **Dashboard:** a CQRS-style read model, a `revenue_stats` table updated by an event consumer (InvoiceCreated/InvoicePaid), instead of aggregating 2M rows per request. Cache on top.
3. **Search:** begin with PostgreSQL `tsvector` + GIN index. If relevance, typo tolerance, and faceting matter, project invoices to OpenSearch through the outbox.
4. **Scaling the DB:** read replicas for reports. Partition `invoice` by `tenant_id` hash or by created date. Shard by tenant only when a single primary cannot cope, with big tenants possibly on dedicated shards ("noisy neighbour" isolation).
5. **Trade-off accepted:** dashboard and search are eventually consistent (seconds behind). Creating and editing an invoice stays strongly consistent on the primary.

## 4.16 Level 4 exercises

**Exercise 4-1.** An invoice is "issued" and the customer must be notified. Which is better here: a synchronous call to the notification service, or an outbox event? Defend your choice.

**Exercise 4-2.** A primary replicates asynchronously. The replica lags by 300 ms and the system does 2,000 writes per second. The primary's disk dies. About how many acknowledged commits can be lost, and which two settings would reduce that?

**Exercise 4-3.** A concert has 100 seats and 50,000 users arrive within a minute. Choose a concurrency-control approach for (a) decrementing a "general admission" counter and (b) choosing numbered seats with a 10-minute payment window. Say how each avoids overselling.

**Exercise 4-4.** In the place-order saga of 4.13 the shipment step fails, the refund succeeds, but the "release stock" compensation times out. What should the orchestrator do, and why must the compensation be idempotent?

**Exercise 4-5.** Why can a polling CDC job (`WHERE updated_at > :last`) miss changes that log-based CDC sees? Give two cases.

### Answers to Level 4 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**4-1.** Outbox event. Issuing the invoice must not fail or slow down because notifications are down, and the "invoice issued" event must not be lost if the process crashes between the commit and the publish: write the event to the outbox in the same transaction, relay it at-least-once, and make the notification consumer idempotent (inbox).

**4-2.** 0.3 s x 2,000 writes/s = about 600 commits at risk (approximate). Reduce with synchronous or semi-synchronous replication (wait for one replica; costs latency and availability) or by keeping the replica close and fast so lag stays small; also a shared storage or quorum-replicated log so no single disk holds the only copy.

**4-3.** (a) One atomic conditional `UPDATE ... SET remaining = remaining - 1 WHERE remaining > 0`, checking rows affected; at extreme peaks split the counter across rows. (b) A hold per seat with a unique constraint and a 10-minute expiry; payment confirms the hold and marks the seat sold in one transaction. Both let the database admit exactly one winner per unit, so overselling is impossible; for a 50,000-user stampede add a waiting-room queue in front so the database sees a trickle.

**4-4.** Retry the compensation with backoff (it is a retriable-by-design step); if it still fails, alert a human queue. The saga must not report "done" until all compensations complete. The compensation must be idempotent because the first attempt may have succeeded in the inventory service even though the reply was lost, so the retry would otherwise release the stock twice (freeing stock that someone else has since reserved).

**4-5.** Polling cannot see (1) hard deletes, because the row no longer exists to match `updated_at`, and (2) intermediate states: two updates between polls collapse into one. It can also miss rows whose `updated_at` was set by a transaction that committed after a later poll window began (commit order differs from timestamp order), and it needs an index on `updated_at`.

</details>

---

# Level 4B: Theory deep dives

Level 4 introduced the ideas. This level opens each one up: what the words formally mean, how they fail, and the numbers behind them. Rough figures are **approximate** and only meant to build intuition; always measure your own system. Read it after Level 4 and before Level 5, or come back to it when a term in a design discussion feels fuzzy.

| Section | Topic |
|---|---|
| 4B.1 | ACID and BASE (includes the MVCC version-chain diagram) |
| 4B.2 | CAP and PACELC in depth |
| 4B.3 | Consistency models, quorums and clocks |
| 4B.4 | Sharding in depth (4B.4.1: how many shards? choosing and changing the shard count) |
| 4B.5 | Distributed transactions: 2PC, 3PC, saga |
| 4B.6 | Replication in depth |
| 4B.7 | Consensus: Raft and Paxos (includes a Raft timeline) |
| 4B.8 | Distributed coordination |
| 4B.9 | Data structures and algorithms |
| 4B.10 | Storage and processing models (includes erasure coding vs replication) |
| 4B.11 | Networking and API depth |
| 4B.12 | Other concepts you will meet |
| 4B.13 | Which concept solves which problem |
| 4B.14 | Level 4B exercises and answers |

Related worked sections in Level 4: 4.11 (life of one write), 4.12 (concurrency control), 4.13 (saga and outbox), 4.14 (CDC).

## 4B.1 ACID and BASE

A **transaction** groups several operations so they behave as one unit. ACID describes four promises a transactional database makes about it.

### A: Atomicity (all or nothing)

```
Bank transfer: move 100 from Alice (balance 500) to Bob (balance 200)

 BEGIN
   UPDATE accounts SET balance = balance - 100 WHERE id = 'alice';   -- Alice 400
   *** server crashes here ***
   UPDATE accounts SET balance = balance + 100 WHERE id = 'bob';     -- never runs
 COMMIT
```

Without atomicity, 100 vanishes (Alice 400, Bob 200, total 600 instead of 700). With atomicity the database rolls back the first update on restart, so Alice is back at 500. It is done with an **undo log** or by never exposing uncommitted versions (MVCC). Atomicity is about *failure*, not about concurrency.

### C: Consistency (invariants hold)

The database moves from one **valid** state to another. "Valid" means your declared rules: primary keys, foreign keys, `CHECK (balance >= 0)`, unique emails. Example: the transfer above fails with a check violation if Alice had only 50, and the whole transaction rolls back.

Honest note: the "C" in ACID is mostly the *application's* job. The database enforces the constraints you declare; it cannot know rules you never wrote down. It is also a different "C" from the one in CAP (see 4B.2).

### I: Isolation (concurrent transactions do not trip over each other)

Perfect isolation means the result equals running transactions one after another (serializable). That is expensive, so databases offer weaker levels. Each level permits some **anomalies**:

| Anomaly | What happens | Example |
|---|---|---|
| Dirty read | Reading another transaction's uncommitted data | T1 sets price to 0 (uncommitted), T2 reads 0 and quotes it, T1 rolls back |
| Non-repeatable read | The same row read twice gives different values | T1 reads balance 500; T2 commits a withdrawal; T1 reads 400 |
| Phantom read | The same query returns a different set of rows | T1 counts 3 open seats; T2 inserts a seat; T1 counts 4 |
| Lost update | Two read-modify-write cycles overwrite each other | Both read stock 10, both write 9; one sale disappears |
| Write skew | Two transactions read overlapping data and write different rows, breaking a rule | See below |

Typical levels. The SQL standard defines only dirty, non-repeatable and phantom reads; **snapshot isolation**, **lost update** and **write skew** come from the research literature, and real engines differ in detail, so read your database's documentation. The table shows common behaviour:

| Level | Dirty read | Non-repeatable | Phantom | Lost update | Write skew |
|---|---|---|---|---|---|
| Read uncommitted | possible | possible | possible | possible | possible |
| Read committed | no | possible | possible | possible | possible |
| Repeatable read / snapshot | no | no | engine-dependent | PostgreSQL: prevented (the second writer aborts with a serialization error); MySQL InnoDB: possible | possible |
| Serializable | no | no | no | no | no |

**Write skew worked example.** A hospital rule says at least one doctor must be on call. Two doctors are on call (Asha and Ben). Both feel ill and click "go off call" at the same moment.

```
T1 (Asha): SELECT count(*) FROM on_call WHERE on_call = true;   -> 2  (safe to leave)
T2 (Ben) : SELECT count(*) FROM on_call WHERE on_call = true;   -> 2  (safe to leave)
T1: UPDATE on_call SET on_call = false WHERE doctor = 'Asha';
T2: UPDATE on_call SET on_call = false WHERE doctor = 'Ben';
COMMIT both  -> nobody is on call. Each transaction was valid alone; together they broke the rule.
```

Snapshot isolation does not catch this because the two transactions wrote **different rows**. Fixes: run at serializable isolation (and retry on serialization failure), lock the rows that were read, or enforce the rule in a single constraint or a single guarded statement.

Locking the rows that were read looks like this. Note that PostgreSQL does not allow `FOR UPDATE` together with an aggregate such as `count(*)`, so lock the rows first and count them in the application (or lock one parent row that represents the rule):

```
BEGIN;
SELECT doctor FROM on_call WHERE on_call = true FOR UPDATE;   -- locks every on-call row; returns Asha, Ben
-- the application counts the returned rows: 2 -> safe to leave
UPDATE on_call SET on_call = false WHERE doctor = 'Asha';
COMMIT;      -- the second transaction blocked on the SELECT, then sees only Ben on call and refuses
```

**How isolation is implemented:** locks (pessimistic: readers and writers block each other), or **MVCC** (multi-version concurrency control: readers see a snapshot, writers create new row versions, so reads do not block writes). Optimistic approaches use a version column and retry on conflict (worked example in 4.12).

MVCC version chain (simplified; each row version records the transaction that created it and the one that replaced it):

```
Row "stock" for ticket 1.   Transaction ids grow over time.

 version   value   created by   replaced by
   v1       10        tx 100        tx 120      <- visible to snapshots taken before tx 120 committed
   v2        9        tx 120        tx 135      <- visible to snapshots taken between tx 120 and tx 135
   v3        8        tx 135        (none)      <- the current version

Reader R began at tx 125 (its snapshot): sees v2 (created before 125 and not yet replaced when R began).
Writer tx 135 commits v3; R still sees v2 until it finishes, and is never blocked.
Old versions that no snapshot can still see (v1) are cleaned up later by the database's background garbage collection.
```

Snapshot isolation = every statement or transaction reads from such a consistent snapshot. Two writers of the same row conflict (first committer wins), which is why lost updates are prevented; two writers of *different* rows do not, which is why write skew survives.

### D: Durability (committed means it survives a crash)

```
 write path of one commit
 app --COMMIT--> [ memory: change the page ]
                      |
                      v
              [ WAL (write-ahead log) buffer ] --fsync--> [ WAL on disk ]  <- commit is acknowledged AFTER this
                      |
              (later, in the background)
                      v
              [ data files on disk ]   (checkpoint)
```

- **WAL (write-ahead log):** append the change to a sequential log first, flush it, then acknowledge. Sequential appends are fast. After a crash the database **replays** the log to rebuild any change that had not reached the data files.
- **fsync:** the operating system call that forces buffered bytes onto the physical device. Without it, "written" data may still sit in an OS cache and be lost on power failure. Two different relaxations are often confused:
  - **Asynchronous commit** (for example PostgreSQL `synchronous_commit = off`): the database acknowledges before the WAL is flushed. A crash can lose the last few commits (a fraction of a second or so of work), but the database stays **consistent**: it recovers to a valid earlier state. A legitimate trade for logs, metrics or throwaway data.
  - **Disabling fsync** (`fsync = off`): the database no longer even *tries* to put data on disk in a safe order. A power loss can **corrupt the whole database**, not just lose recent commits. Acceptable only for disposable data (for example a throwaway test database rebuilt on every run), never for anything you must keep.
- Durability against *disk loss* needs more than a WAL: replication to another machine and backups.

### Failure walkthrough

| Failure | Which letter saves you |
|---|---|
| Crash between two updates of a transfer | Atomicity |
| Negative balance attempted | Consistency (constraint) |
| Two buyers grab the last ticket | Isolation |
| Power cut right after "Order placed" is shown | Durability |

### BASE and ACID

Many large distributed stores trade some ACID for availability and scale. The playful opposite acronym is **BASE**:

- **B**asically **A**vailable: the system answers even when parts are down.
- **S**oft state: data may change over time without new input (replicas catching up).
- **E**ventual consistency: replicas converge when writes stop.

| | ACID | BASE |
|---|---|---|
| Priority | Correctness | Availability and scale |
| Typical store | Relational databases | Many key-value and wide-column stores |
| Reads after writes | Latest value | Possibly stale |
| Best for | Money, inventory, bookings | Feeds, counters, carts, telemetry |

It is a spectrum, not a binary: many modern systems offer ACID inside one shard or one key and weaker guarantees across them.

**Trade-offs:** stronger isolation means more blocking or more retries; stronger durability means more fsync latency; ACID across machines needs coordination (4B.5), which costs latency and availability.

## 4B.2 CAP and PACELC in depth

### The formal meanings

CAP (Brewer's conjecture, proved by Gilbert and Lynch) uses very specific definitions, narrower than everyday words:

- **Consistency** here means **linearizability**: every read returns the most recent completed write, as if there were one copy of the data. (Not the "C" of ACID.)
- **Availability** means **every request to a non-failing node gets a non-error response**, with no promise that it is fresh. (Not "99.99% uptime".)
- **Partition tolerance** means the system keeps working when the network drops or delays messages between nodes.

### Why "pick 2 of 3" is misleading

- You do not get to *choose* partitions; networks fail. A system that is not partition tolerant is just a single node (or fails whenever the network misbehaves).
- So the real statement is: **when a partition happens, you must choose between consistency and availability.** When there is no partition, you can have both.
- The choice is not global or permanent. A system can be CP for one operation (placing an order) and AP for another (reading a recommendation list), and many allow tuning per request.
- Latency is invisible in CAP: an "available" system that answers after 30 seconds is formally available. PACELC fixes that omission.

### Behaviour during a partition

Setup: **three** nodes, N1, N2 and N3, each holding a copy of `stock = 10`. (Three, not two: with two nodes there is no majority on either side, so the interesting CP behaviour cannot be shown.) The network splits them into **N1 alone** and **N2 + N3**. Client X talks to N1; client Y talks to N2.

```
        before                    during the partition                     after healing
   N1 --- N2 --- N3           N1  |  N2 --- N3                        N1 --- N2 --- N3
        (all linked)       (minority) | (majority: 2 of 3)             (links restored)
time ->   t0                  t1: link breaks    t2: X writes, Y reads       t3: link heals

CP system (refuse rather than be wrong):
  N1 (minority, 1 of 3): cannot reach a majority, so it REJECTS reads and writes from X
      (error or timeout).
  N2 + N3 (majority, 2 of 3): keep their leader, or elect one if the old leader was on N1,
      and CONTINUE serving Y, including writes (stock=9 commits on 2 of 3 nodes).
  t3: N1 catches up from the majority's log. No conflicting data ever existed.
  Result: consistent, but the clients stuck on the minority side got errors (less available).

AP system (answer rather than be strict):
  Both sides keep accepting writes: X writes stock=9 on N1 while Y (or another client)
  writes stock=8 on N2/N3. Reads on either side answer immediately, possibly stale.
  t3: the sides exchange data, detect the divergence, and reconcile
      (last-write-wins, version-vector merge, or ask the application).
  Result: everybody got answers, but some reads were stale and conflicting writes needed repair.
```

### PACELC

> If there is a **P**artition, choose **A** or **C**; **E**lse (normal operation), choose **L**atency or **C**onsistency.

Even with a healthy network, a strongly consistent write must wait for replicas to confirm (slower), while an eventually consistent write returns after one node accepts it (faster). Systems are described as PA/EL (available and low latency, weaker consistency), PC/EC (consistent in both modes), PA/EC, or PC/EL.

### Classification of real systems (approximate; behaviour depends on configuration)

| System | Typical CAP stance | PACELC (typical) | Notes |
|---|---|---|---|
| PostgreSQL, single node | Not distributed (no partition inside) | n/a | Strong consistency; with async replicas, reads from replicas are stale |
| PostgreSQL with sync replica + failover manager | CP-leaning | PC/EC | Waiting for the replica costs write latency |
| MongoDB (replica set, majority write and read concern) | CP-leaning | PC/EC | A minority side cannot elect a primary; with weaker concerns it behaves more like PA |
| Dynamo (the paper), Cassandra, Riak | AP, tunable | PA/EL | Leaderless, quorum-style replication; in Cassandra the consistency level per query (ONE, QUORUM, ALL) moves it along the spectrum |
| DynamoDB (the managed service) | Leader per partition with quorum writes; not the same design as the Dynamo paper | Reads are eventually consistent by default; strongly consistent reads on request | To the best of public knowledge; the service's internals are not fully published, so treat this row as approximate. Transactions and strong reads cost extra |
| Spanner | CP | PC/EC | Uses consensus and synchronized clocks (TrueTime) for external consistency; heavy availability engineering makes partitions rare, but it still chooses C |
| etcd / ZooKeeper | CP | PC/EC | Consensus based; the minority side stops accepting writes. etcd reads are linearizable by default; in ZooKeeper, reads served by a follower can be stale unless the client calls `sync` first |
| Redis (single node) | Not distributed | n/a | Fast, in-memory |
| Redis replication / Sentinel / Cluster | Neither cleanly CP nor AP | EL (favours latency) | Asynchronous replication: acknowledged writes can be lost on failover; a minority partition stops accepting writes after a timeout |

**Trade-offs in practice:** choose CP when wrong data is worse than no data (payments, locks, leader election). Choose AP when being down is worse than being briefly stale (shopping carts, feeds, presence).

## 4B.3 Consistency models, quorums and clocks

### The ladder (strong at the top)

```
  Linearizable                 "one copy, real-time order"       <- strongest, slowest
        |
  Sequential                   one global order, not tied to real time
        |
  Causal                       cause precedes effect everywhere
        |
  Session guarantees           read-your-writes, monotonic reads, monotonic writes
        |
  Eventual                     replicas converge eventually      <- weakest, fastest
```

Session guarantees, concretely:

- **Read-your-writes:** after you post a comment, your next page load shows it. Implement by reading from the leader for a short time after a write, or by tracking the write's position (log offset or timestamp) and only reading from a replica that has reached it.
- **Monotonic reads:** you never see a newer value and then an older one. Implement by pinning a user to one replica.
- **Causal consistency:** if B was written after reading A, nobody sees B without A (a reply never before its question). Implemented with version vectors or hybrid clocks (below).

### Linearizability vs serializability (often confused)

| | Linearizability | Serializability |
|---|---|---|
| About | A **single object** (a register, a key) | **Transactions** touching many objects |
| Guarantee | Operations appear instant, in real-time order | Transactions behave as if run one at a time in *some* order |
| Real-time order? | Yes | Not required (the order may differ from wall-clock order) |
| Strongest combination | **Strict serializability** (both together) | |

Linearizability is what locks and leader election need. Serializability is what multi-row business rules need (the write-skew example).

### Quorum maths

With **N** replicas of a value, a write must be acknowledged by **W** nodes and a read consults **R** nodes. If **R + W > N**, every read set overlaps every write set in at least one node, so a read sees the latest acknowledged write (assuming versions let you pick the newest).

| N | W | R | R+W | Meaning |
|---|---|---|---|---|
| 3 | 2 | 2 | 4 > 3 | Balanced; tolerates 1 node down for both reads and writes |
| 3 | 3 | 1 | 4 > 3 | Fast reads, slow writes; one dead node blocks writes |
| 3 | 1 | 3 | 4 > 3 | Fast writes, slow reads |
| 3 | 1 | 1 | 2 <= 3 | Fastest, but reads can be stale (eventual) |
| 5 | 3 | 3 | 6 > 5 | Tolerates 2 nodes down |

Worked example (N=3, W=2, R=2): nodes A, B, C hold version 7. A write of version 8 reaches A and B (W=2 satisfied); C is slow. A read asks any 2 nodes: {A,B} gives 8, 8; {A,C} gives 8, 7 and picks the higher version 8; {B,C} gives 8, 7 and picks 8. Every pair contains A or B, so version 8 is always seen. With R=1 you could ask only C and get 7 (stale).

Caveats: quorums do not give full linearizability by themselves (concurrent writes, sloppy quorums and clock skew can still bite). Read repair and anti-entropy fix stale replicas in the background.

### Clocks and ordering

Machines disagree about the time. Wall clocks drift (typically milliseconds apart even with NTP; sometimes more), can jump backwards, and a "later" timestamp on machine A may be causally earlier than an "earlier" timestamp on B. So distributed systems often avoid wall clocks for ordering.

- **Physical clock:** real time (NTP). Good for humans and logs, unsafe for ordering events across machines.
- **Logical clock (Lamport):** each node keeps a counter. Increment on every local event; stamp messages; on receipt set `counter = max(local, received) + 1`. If A happened before B then `L(A) < L(B)`, but the converse is not true: a smaller number does not prove causality.
- **Vector clock:** each node keeps a counter *per node*. Comparing two vectors tells you "before", "after", or **concurrent** (neither dominates).

```
Vector clocks for nodes [A, B]:
  A writes x                      -> [1,0]
  B (has seen it) writes          -> [1,1]     dominates [1,0]: B's event is after A's
  Meanwhile A writes again, unaware of B -> [2,0]
  Compare [2,0] and [1,1]: neither dominates -> CONCURRENT -> conflict to resolve
```

- **Hybrid logical clock (HLC):** combines a physical timestamp with a logical counter, so timestamps stay close to real time yet respect causality. Used by several modern distributed databases.
- **Spanner TrueTime (overview):** Google's API returns an *interval* `[earliest, latest]` guaranteed to contain true time (using GPS and atomic clocks). Before committing, a transaction **waits out the uncertainty** (a few milliseconds, approximate), so commit timestamps are ordered in real time. That gives external consistency across the planet, bought with special hardware and a small commit wait.

**Trade-offs:** stronger models cost latency and availability; weaker models push conflict handling onto the application.

## 4B.4 Sharding in depth

### Strategies

```
RANGE      A: a-f | B: g-m | C: n-z        (or ids 1-1M | 1M-2M | ...)
HASH       shard = hash(key) mod N
DIRECTORY  lookup table: tenant 17 -> shard 3, tenant 18 -> shard 1
GEO        EU users -> Frankfurt shard, US users -> Virginia shard
```

| Strategy | Strength | Weakness | Good for |
|---|---|---|---|
| Range | Efficient range scans; easy to split a range | Hot spots on monotonic keys (new timestamps all hit the last shard) | Time-ordered or alphabetical access |
| Hash | Even distribution | Range queries scatter to all shards; `mod N` reshuffles almost everything when N changes | Point lookups by id |
| Directory | Total flexibility; move one tenant alone | The lookup service is a dependency and must be cached and replicated | Multi-tenant SaaS with uneven tenants |
| Geo | Low latency, data residency laws | Uneven load; users who travel; cross-region queries | Compliance and locality |

### Why `hash mod N` hurts, and consistent hashing

With 4 shards, key 10 goes to `10 mod 4 = 2`. Add a fifth shard and it goes to `10 mod 5 = 0`. In general about (N-1)/N of the keys, N being the node count after the change (here roughly 80%), change shard, causing a huge data move.

**Consistent hashing:** place both nodes and keys on a ring (hash space, say 0 to 99). A key belongs to the first node clockwise from its position.

```
Ring (0..99, wraps from 99 back to 0). Nodes: A=10, B=40, C=70

 pos:  0 ---- A10 ---------- B40 ---------- C70 ---------- 99 -> wraps to 0
 key:        k15 -> B       (first node clockwise from 15 is 40)
             k35 -> B
             k55 -> C       (first node clockwise from 55 is 70)
             k85 -> A       (past 99, wraps around to 10)
```

**Adding a node:** insert D at position 55. Only keys in the arc (40, 55] that used to go to C (70) move to D. Keys k15, k35 and k85 are untouched, and **k55 moves from C to D**: before, the first node at or after 55 going clockwise was C (70); now it is D (55). A key at 50 moves too. In general, with K keys, adding one node moves about K/N keys, where N is the node count **after** the change (here N = 4, so the ideal is a quarter; with only four points the real share depends on arc lengths, and D takes the 15 positions of (40, 55], so 15%; vnodes below even this out), instead of nearly all of them as with `hash mod N`.

**Virtual nodes (vnodes):** with only 3 points on the ring, arcs are uneven (one node might own 60% of the keys). Give each physical node many (for example 100 to 256) points on the ring. Load evens out, a new node takes small slices from many nodes (so many nodes help in parallel), and stronger machines can own more vnodes.

```
Physical A -> vnodes A1 A7 A12 ...   Physical B -> B3 B9 B20 ...   scattered around the ring
```

### Choosing a shard key

Ask five questions:

1. **Cardinality:** are there many distinct values? `country` (about 200 values) is a poor key for 100 shards; `user_id` is better.
2. **Distribution:** will data and traffic spread evenly, now and as you grow? Beware monotonic keys (timestamps, auto-increment ids) with range sharding.
3. **Query pattern:** do your most frequent queries include the key? If most queries must hit every shard (scatter-gather), latency becomes the slowest shard's latency.
4. **Hot spots:** is one value much busier than others?
5. **Mutability:** a key that changes (a user's country) forces a row to move shards. Prefer immutable keys.

**Celebrity / hot key problem:** one user with 50 million followers, or one viral product, overloads one shard even with perfect hashing. Mitigations: cache that key aggressively; **split the hot key** by appending a random suffix (`key#0` to `key#9`), write to a random suffix and read all ten and merge; replicate the hot item to many nodes; handle celebrities with a separate code path (pull model instead of fan-out on write).

### 4B.4.1 How many shards? Choosing and changing the shard count

Rough figures here are **approximate** and exist to teach the method; replace them with measurements from your own system. The question is easy to get wrong because it hides two different numbers: how many **servers** you run today, and how many **logical shards** the key space is cut into.

**Terms used below.** A *logical shard* is a numbered bucket of keys (shard 0 to L-1). A *physical shard* or *server* is a machine (or replica set) that stores some logical shards. A *shard map* (or directory) is the table saying which server holds which logical shard.

#### 1. The key idea: logical shards vs physical servers

**Naive approach: `hash(key) % servers`.** The server count is baked into the formula, so changing it changes the answer for most keys. Ten keys (their hash values are simply 0 to 9), 4 servers growing to 5:

```
key (hash)   0  1  2  3  4  5  6  7  8  9
% 4          0  1  2  3  0  1  2  3  0  1
% 5          0  1  2  3  4  0  1  2  3  4
moves?       -  -  -  -  Y  Y  Y  Y  Y  Y      6 of these 10 move
```

Ten keys is a small sample. The two formulas agree only when `k % 4 == k % 5`, which over one full cycle of 20 values happens for just k = 0, 1, 2, 3, so 16 of 20 keys (80%) move. In general, going from N to N+1 servers keeps about 1/(N+1) of the keys in place and moves about **N/(N+1)** of them: 4 to 5 moves 4/5 = 80%, 11 to 12 still moves 11/12, about 92%. Nearly the whole data set is copied just to add one machine.

**Over-sharding (also called pre-sharding or logical sharding).** Fix a number of logical shards L once, and map keys to logical shards with `shard = hash(key) % L`. A separate **shard map** says which server hosts each logical shard. Adding a server moves whole logical shards to it and edits the map; no key is ever rehashed, because L does not change.

```
key --hash--> hash(key) % 480 --> logical shard 0..479 --shard map--> server

BEFORE: 12 servers, 40 logical shards each          AFTER: 16 servers, 30 each

S1  [  0..39 ]   S7  [240..279]                     S1  [  0..29 ]   S9  [ moved in ]
S2  [ 40..79 ]   S8  [280..319]                     S2  [ 40..69 ]   S10 [ moved in ]
S3  [ 80..119]   S9  [320..359]                     ...
S4  [120..159]   S10 [360..399]                     S12 [440..469]
S5  [160..199]   S11 [400..439]                     S13..S16 new: 30 shards each,
S6  [200..239]   S12 [440..479]                              taken 10 at a time from S1..S12

Shard map (the only thing that changes):
  logical shard | server before | server after
  0..29         | S1            | S1
  30..39        | S1            | S13        <- moved (10 shards)
  40..69        | S2            | S2
  70..79        | S2            | S13..S14   <- moved
  ...
```

The arithmetic: 480 / 12 = 40 and 480 / 16 = 30. Each old server gives away 40 - 30 = 10 shards, so 12 x 10 = 120 shards move, and the 4 new servers receive 4 x 30 = 120. That is 120 / 480 = **25%** of the data, the theoretical minimum (the new servers should hold 4/16 = 25%). With `hash % servers`, 12 to 16 servers keeps a key only when `h mod 12 == h mod 16`, which holds for 12 of every 48 hash values, so 75% of keys move (checked by enumeration). And the shard-map move is a plain copy of 120 known units, one shard at a time, online.

```
hash(key) % servers  : [##############################          ] 75% of keys move (12 -> 16)
hash(key) % 480 + map: [##########                              ] 25% of data moves
```

#### 2. How to size the shard count

Work from capacity, then add headroom.

```
By storage     : 60 TB / 500 GB per shard           = 120 shards
By throughput  : 240,000 writes/s / 2,000 per shard = 120 shards
Needed today   : max(120, 120)                      = 120
Headroom       : x 3 to 4 (years of growth + skew)  = 360 to 480  -> choose 480
```

The "500 GB" and "2,000 writes/s" per shard are approximate planning figures that depend on hardware and workload; measure a real node. Take the larger of the storage and throughput results (the tighter constraint), then multiply by 3 to 4 so that data growth over several years, uneven shards and hot spots fit without ever changing L. This is how you arrive at a number in the hundreds.

Constraints that bound the choice:

- **L must comfortably exceed the largest server count you will ever need.** Each server should hold many shards (ideally dozens) so load can be smoothed and rebalanced in small steps. L = 16 shards can never use more than 16 servers; L = 480 can reach 480 in theory and 100 or more with ease.
- **Per-shard size bounds the slow operations.** Backup, restore, rebuild of a replica and rebalancing all take time proportional to the shard size. At an approximate 100 MB/s effective copy speed, a 200 GB shard restores in about 2,000 s (roughly 33 minutes); a 20 TB shard needs about 200,000 s (roughly 2.3 days), during which that slice of data has reduced redundancy. Smaller shards also make failures cheaper: a lost server is recovered by many peers copying small pieces in parallel.
- **Per-shard overhead grows with the count.** Every logical shard costs something: open connections or pools, memory for caches and indexes, metadata and catalog rows, monitoring series, replication streams, and background jobs. Queries that lack the shard key must **fan out** to all shards (or to every server holding some), so their cost and their tail latency grow with the count. Too many shards means thousands of tiny databases to run.

```
Too few shards  <------------------- sweet spot -------------------->  Too many shards
cannot add servers                  hundreds                            overhead, fan-out,
huge restores, lumpy load           (64 to a few thousand)              metadata, tiny shards
```

#### 3. Which numbers work

| Choice | Example | Strengths | Weaknesses |
|---|---|---|---|
| Power of two | 256, 512, 1024, 16,384 | `hash & (L-1)` replaces modulo (a bit mask, very fast); halving and doubling are clean (see section 4 below); Redis Cluster uses 16,384 **hash slots** | Few divisors, only 2s: 512 shards on 12 servers is lumpy (43 or 42 each) and on 7 servers 74 or 73 |
| Highly divisible | 360, 480, 720, 840 | Splits evenly across many server counts | Not a power of two, so a real modulo and no clean split-in-two |
| Prime | 509, 1009 | Valid, spreads keys well | Divides evenly across **no** server count (except 1 and itself): always lumpy |
| Very small | 8, 16 | Little overhead | Caps the server count at L, coarse and lumpy |
| Very large | 10,000+ | Very smooth, huge headroom | Overhead per shard, big maps, many tiny files and connections |

Divisors of 480 = 2^5 x 3 x 5. The number of divisors is (5+1) x (1+1) x (1+1) = 24:

```
1  2  3  4  5  6  8  10  12  15  16  20  24  30  32  40  48  60  80  96  120  160  240  480
```

So 480 shards spread **exactly** over 1, 2, 3, 4, 5, 6, 8, 10, 12, 15, 16, 20, 24, 30, 32, 40, 48, 60, 80, 96, 120, 160, 240 or 480 servers. Other examples (approximate counts of divisors): 360 has 24, 720 has 30, 840 has 32, and 512 has only 10 (the powers of two up to 512, so 1 to 512 in doubling steps: 1, 2, 4, 8, 16, 32, 64, 128, 256, 512).

**Worked imbalance.**

```
480 shards on 7 servers : 480 = 7 x 68 + 4  -> 4 servers hold 69, 3 hold 68
                          busiest vs lightest = 69 / 68 = +1.5%      (almost flat)
  8 shards on 3 servers : 8 = 3 x 2 + 2     -> shards per server 3, 3, 2
                          busiest holds 3 / 2 = 50% more than the lightest
                          (and 3 / 2.67 = 12.5% above the average)
```

More shards per server smooths load by the law of large numbers: each shard's load is random, and the sum of 68 random shards varies far less in relative terms than the sum of 3 (relative spread falls roughly with 1 / sqrt(shards per server)). And moving one shard changes a server's load by only about 1/68, not 1/3.

**Skew caveat.** This smoothing only helps when load is spread across many keys. A **hot key** lives in exactly one logical shard no matter how large L is; 480 or 48,000 shards will not cool it. Hot keys need caching, key splitting (`key#0` to `key#9`) or a dedicated shard (see "Celebrity / hot key problem" above).

#### 4. Why the count is hard to change

L is part of the key-to-shard formula. Changing L from 480 to 600 changes `hash % L` for most keys (a key stays only when `h mod 480 == h mod 600`; over a cycle of 2,400 values only 480 of them, 20%, satisfy that, so 80% move), exactly the `% servers` problem again but now inside the data layout. The migration is a full data copy and a cutover:

1. Build the new layout with the new L (a second cluster or new shards).
2. Backfill all history; stream changes from the change log (CDC) or **dual-write** to old and new.
3. **Dual-read** or shadow-read and compare; fix mismatches.
4. Switch reads, then writes; keep the old copy for rollback; delete later.

It costs a full copy of the data (60 TB in our example), temporary double storage and double write load, application changes (routers must know both layouts), and weeks of careful verification. So **choose L once, with headroom**.

If you must change it anyway:

- **Split every shard in two (power-of-two counts).** When L doubles from L to 2L, a key with hash h had shard `h mod L` and now has `h mod 2L`, which is either the same number `i` or `i + L`. So shard i splits cleanly into shard i (keeps about half the keys) and shard i+L (receives the other half). With L = 256, shard 37 becomes shards 37 and 293. Half of all data moves, each split is local to one shard, and it can be done one shard at a time online: copy the half that leaves, catch up from the log, flip the map entry, delete the leftovers.
- **Online resharding steps (any layout):** create target shards; copy a snapshot; replay the change log until the lag is tiny; briefly pause or fence writes to the shard; verify (row counts, checksums or Merkle trees); switch the shard map entry; keep the old shard read-only for a while for rollback. Do one shard (or a few) at a time and watch the load.

#### 5. Alternatives that avoid fixing a number

- **Consistent hashing with virtual nodes** (above): there is no L; the key space is a ring and a new node takes slices from its neighbours, moving about K/N keys (K keys, N nodes after the change). The ring points per node play the role of logical shards (100 to 256 vnodes per node is common), and they too are a number you choose, but it is much less critical.
- **Range or directory sharding with automatic splitting and merging.** The key space is a set of contiguous ranges; when a range grows or becomes hot, the system splits it and moves one half; cold neighbours are merged. Examples: HBase regions, MongoDB chunks, Spanner splits, CockroachDB and TiKV ranges. The number of shards simply follows the data.

| | Fixed logical shards (`hash % L` + map) | Consistent hashing + vnodes | Auto-splitting ranges |
|---|---|---|---|
| Rebalancing cost | Move whole shards; no rehash; about 25% of data for 12 to 16 servers | Moves about K/N keys; many small slices | Split a range, move one half; incremental |
| Changing the count | Hard (rehash every key) or a clean split for powers of two | Add or remove nodes freely; tune vnode count rarely | Automatic and continuous |
| Hot-spot handling | Poor for one hot key; move the hot shard to a strong server | Poor for one hot key; vnodes smooth many mild hot spots | Good: a hot range is split further (a single hot key still cannot be split) |
| Range scans | Scatter to all shards | Scatter to all | Efficient (contiguous ranges) |
| Complexity | Low: a static map | Medium: ring and vnode bookkeeping | High: split/merge machinery and metadata service |
| Examples | Redis Cluster (16,384 slots), Vitess-style keyspaces, many DIY setups | Cassandra, DynamoDB-style systems, Riak | HBase, MongoDB (chunks), Spanner, CockroachDB, TiKV |

#### 6. Decision checklist and a "start small" warning

**Most systems should not shard at all.** Sharding multiplies operational work (maps, rebalancing, cross-shard queries and transactions, backups per shard). Exhaust these first: proper indexes and query tuning, caching, read replicas, archiving old data, partitioning inside one database, and a bigger machine. A single well-tuned server holds many terabytes and tens of thousands of operations per second.

If you must shard, a sensible approximate starting point is **64 to 512 logical shards** (a highly divisible or power-of-two number), enough headroom without drowning in overhead.

Checklist:

1. Is a single bigger database, replicas or in-database partitioning really not enough (measured, not guessed)?
2. Shard key: high cardinality, immutable, present in the common queries, spreads load evenly.
3. Storage-based and throughput-based shard counts computed, take the max, multiply by 3 to 4.
4. L is far above the future server count, and each server will hold dozens of shards.
5. L has many divisors (or is a power of two if you want clean splitting).
6. Restore, rebuild and rebalance time of one shard is acceptable (set a maximum shard size, for example a few hundred GB).
7. The shard map is stored in a strongly consistent place and cached by routers, with a way to refresh the cache on a miss or a "wrong shard" reply.
8. A tested online rebalance procedure exists before you need it.

Common mistakes:

- **Picking a prime** (509, 1009): never divides evenly over server counts, so rebalancing is always lumpy.
- **Fewer shards than future servers:** with L = 12 you cannot use a 13th server at all.
- **Equating shards with servers** (`% servers`): every scale-out rehashes nearly everything.
- **Forgetting that the mapping table must be strongly consistent and cached by routers.** If two routers disagree about where shard 37 lives, writes go to the wrong place. Store it in a consensus-backed store (4B.8), version it, and have shards reject requests for shards they no longer own.
- **A low-cardinality shard key** (`country`, `status`, `boolean`): 200 distinct values cannot fill 480 shards, and one giant value ("US") makes one giant shard.
- **Choosing too many tiny shards "to be safe":** 100,000 shards of 1 GB each is an operations problem.

#### 7. Scenario: a messaging app with 200M users

Step by step (all figures are approximate assumptions).

1. **Load.** 200M registered users, about 20% active daily (40M), 40 messages sent per active user per day: 1.6 billion messages per day, about 18,500 per second on average (1.6 x 10^9 / 86,400), say 55,000 per second at peak (3x). Stored data today: about 60 TB.
2. **Shard key.** Candidates: `user_id` (high cardinality, immutable) and `conversation_id`. Conversation history is read as "the last 50 messages of one conversation", so `conversation_id` keeps one conversation's messages together on one shard. Its weakness is a giant group chat (a hot key, handled by caching or splitting by time bucket). "All my conversations" is served by a separate per-user inbox index. Choose `conversation_id`.
3. **Count.** Storage: 60 TB / 500 GB = 120 shards. Throughput: 55,000 / 2,000 = about 28 shards. Take the max, 120, multiply by 4: 480 (highly divisible: 24 divisors, including 12, 16, 20, 24, 30, 40). One shard is then about 60 TB / 480 = 125 GB today, and would reach the 500 GB planning limit only after 4x growth (240 TB total).
4. **Mapping.** `shard = hash(conversation_id) % 480`. Start with 12 servers x 40 shards each (5 TB per server). The shard map lives in a replicated, strongly consistent store; routers cache it with a version number.

```
shard map (start)                      shard map (after growing 12 -> 20 servers)
 0..39    -> S1                         0..23    -> S1      24..39   -> S13
 40..79   -> S2                         40..63   -> S2      64..71   -> S13
 80..119  -> S3                         72..79   -> S14     80..103  -> S3
 ...                                    104..119 -> S14 ...
 440..479 -> S12                        (each of S1..S12 keeps 24 and gives 16 away;
                                         S13..S20 receive 24 shards each)
```

5. **Growing from 12 to 20 servers.** 480 / 20 = 24 shards per server. Each old server keeps 24 and gives away 40 - 24 = 16, so 12 x 16 = 192 shards move, and the 8 new servers receive 8 x 24 = 192. That is 192 / 480 = 40% of the data, which is 192 x 125 GB = 24 TB (also the ideal: new servers hold 8/20 = 40%). At an assumed combined copy speed of about 1 GB/s (many source servers in parallel) it takes roughly 24,000 s, about 6.7 hours, done a few shards at a time. For each shard: copy, replay the log, fence, flip the map entry, bump the map version, delete the old copy. No key is rehashed, the application code does not change, and routers pick up the new map. Had the team used `hash % servers`, going from 12 to 20 servers would have moved 80% of keys (a key stays only when `h mod 12 == h mod 20`, true for 12 of every 60 hash values, checked by enumeration), versus 40% of the data with the shard map.

### Cross-shard joins, queries and transactions

- **Cross-shard join:** avoid by **co-locating** related rows on the same shard (shard orders and order lines by `customer_id`), by denormalising, or by copying small reference tables to every shard.
- **Scatter-gather query:** ask all shards, merge results. Cost grows with shard count; `ORDER BY ... LIMIT 10` needs the top 10 from each shard, merged.
- **Cross-shard transactions:** need 2PC or a saga (4B.5). Best design: choose the shard key so the common transaction stays inside one shard.

### Global vs local secondary indexes

Searching by something other than the shard key (find a user by email when sharded by `user_id`):

| | Local index | Global index |
|---|---|---|
| Where | Each shard indexes only its own rows | One index over all rows, itself partitioned (by the indexed value) |
| Write | Fast, stays on one shard | A write may update an index on another shard (cross-shard) |
| Read | Must query **all** shards (scatter-gather) | Goes to **one** index partition, then to the row's shard |
| Typical consistency | Immediate | Often asynchronous (eventually consistent) |

### Resharding strategies

1. **Pre-shard:** create many more logical shards than machines (say 1,024 logical shards on 8 servers). Growing means moving whole logical shards between machines; the key-to-logical-shard mapping never changes. How to pick the number is in 4B.4.1.
2. **Split and move:** when a range gets too big or hot, split it in two and migrate one half online (copy, then catch up from the change log, then switch).
3. **Double-write migration:** write to old and new layout, backfill history, verify, switch reads, stop old writes.
4. **Consistent hashing with vnodes:** a new node steals slices incrementally.

Always migrate **online** with a verification step and a rollback path.

**Trade-offs:** sharding buys scale and costs simplicity. Exhaust indexes, caches, replicas, partitioning inside one database, and bigger hardware first.

## 4B.5 Distributed transactions: 2PC, 3PC, saga

### Two-phase commit (2PC)

A **coordinator** asks all participants to commit atomically.

```
Phase 1 (prepare / vote):
  Coordinator --"can you commit?"--> P1, P2, P3
  Each participant makes the change durable but not visible, locks resources, replies YES or NO.
Phase 2 (decide):
  all YES -> Coordinator logs COMMIT, sends COMMIT to all
  any NO  -> Coordinator sends ABORT to all
```

**Weakness:** if the coordinator crashes after participants voted YES, they are **in doubt**: they hold locks and cannot decide alone until the coordinator returns. 2PC is blocking, and it adds latency (two round trips plus durable logging).

### Three-phase commit (3PC)

Adds a **pre-commit** phase so participants can time out and decide safely if the coordinator disappears, reducing blocking in some failure cases. It assumes a network with bounded delays and no partitions, which real networks do not guarantee, so 3PC is rarely used in practice. Modern systems get non-blocking behaviour by running 2PC over a **consensus-replicated** coordinator (Spanner style).

### Saga

A chain of local transactions with **compensating actions** (see 4.9). No distributed locks, so it stays available; but the intermediate states are visible (a trip is booked while the hotel is not yet) and compensations must be designed, idempotent, and sometimes semantic ("refund", not "undo").

| | 2PC | 3PC | Saga |
|---|---|---|---|
| Atomicity | True all-or-nothing | True (under assumptions) | Eventual, via compensation |
| Isolation | Locks held during protocol | Same | None across steps (visible intermediate states) |
| Blocking on coordinator crash | Yes | Reduced | No |
| Latency | Higher | Higher still | Low per step |
| Complexity | Protocol is simple; operations are hard | More complex | Business logic for compensations |
| Typical home | Inside one database cluster, XA, Spanner-like systems | Mostly academic | Microservices, long-running business flows |

Worked numbers (approximate): a 3-participant 2PC with 5 ms round trips needs about 2 round trips (10 ms) plus 2 durable log writes, so a transaction that took 3 ms locally may take 15 to 25 ms, while holding row locks for the whole time, which limits throughput on hot rows.

**Rule of thumb:** keep a transaction inside one shard or service if you can. Use sagas across services; use 2PC only where the platform provides it and you accept its costs.

## 4B.6 Replication in depth

### Synchronous, asynchronous, semi-synchronous

```
Sync:        client -> Leader -> (wait for Follower ack) -> client OK     no loss, slow, blocked if follower dies
Async:       client -> Leader -> client OK  ... follower catches up later  fast, can lose recent writes on failover
Semi-sync:   wait for ONE of several followers, others async              a bounded compromise
```

Worked numbers (approximate): leader commits in 2 ms; a same-zone follower adds about 1 ms (sync), a far region adds about 80 ms. Async leader acknowledges in 2 ms; if it dies while a follower is 500 ms behind at 1,000 writes per second, about 500 writes are at risk.

### Topologies

```
Single-leader:      one writer, many readers. Simple, no write conflicts. Leader is the write bottleneck.

Multi-leader:       a leader per region/office.   Local writes are fast and each region survives
   [L-EU] <-> [L-US]                             alone, but concurrent writes to the same item
                                                  CONFLICT and must be reconciled.

Leaderless:         any node accepts writes; clients write to W and read from R nodes (quorums).
   (Dynamo style)   High availability, tunable consistency; needs read repair, anti-entropy, conflict handling.
```

### Conflict resolution

When two replicas accept concurrent writes to the same item:

- **Last-write-wins (LWW):** keep the value with the higher timestamp. Simple, but silently **drops** a write and depends on clocks (a skewed clock wins wrongly). Acceptable for caches and "latest location".
- **Version vectors:** detect that writes were concurrent (4B.3), keep **both** siblings, and let the application or user merge them (a shopping cart: union of items).
- **CRDTs (conflict-free replicated data types):** data structures designed so that concurrent updates **merge automatically** and converge regardless of order. Examples: a **G-counter** (each node increments its own slot; total = sum; merge = per-slot max), an OR-set (add/remove set), collaborative text structures. Cost: limited operations and growing metadata.
- **Application-level rules / operational transform:** domain-specific merging (collaborative editing).
- **Avoid conflicts:** route all writes for a given item to one home region.

G-counter example: nodes A and B start at [0,0]. A increments twice -> [2,0]; B increments three times -> [0,3]. Merge by per-slot max -> [2,3]; value 5. No increment lost, regardless of order.

### Failover, split brain and fencing tokens

Failover steps: detect the leader is gone (timeouts), choose a new leader (the most up-to-date follower), reconfigure clients, make the old leader step down when it returns.

Dangers: wrongly declaring a slow leader dead; losing async writes; the old leader waking up and still thinking it leads (**split brain**), causing two writers and corrupted or diverged data.

**Fencing token:** each time leadership (or a lock) is granted, issue a number that only grows. The storage layer rejects any request carrying a lower number than one it has already seen.

```
t1: Client 1 gets lock, token 33. Then it pauses (long GC pause).
t2: lock expires. Client 2 gets lock, token 34, writes to storage (storage records "highest token = 34").
t3: Client 1 wakes up, still believes it holds the lock, writes with token 33
    -> storage REJECTS (33 < 34). Corruption avoided.
```

Other defences: quorum-based elections (a leader needs a majority), STONITH ("shoot the other node in the head": power off the old leader), leases with safe margins.

## 4B.7 Consensus: Raft and Paxos

**Consensus** = several nodes agree on a value (or an ordered log of values) even though nodes crash and messages are lost or delayed. It is the foundation under replicated state machines, leader election, and configuration stores. It needs a **majority** (quorum) alive: 3 nodes tolerate 1 failure, 5 tolerate 2. (The FLP result: in a fully asynchronous network, no deterministic algorithm can guarantee termination if even one node may fail; real algorithms stay safe always and make progress when the network is reasonably behaved.)

### Raft in simple steps

Nodes are **followers**, **candidates** or **leaders**; time is divided into numbered **terms**.

```
Leader election:
  1. Followers expect heartbeats from a leader. A follower that hears none within a random
     timeout (say 150-300 ms, randomised to avoid ties) becomes a CANDIDATE:
     it increments its term and asks everyone for a vote.
  2. Each node votes for at most one candidate per term (and only if the candidate's log is
     at least as up to date as its own).
  3. A candidate with votes from a MAJORITY becomes leader and starts sending heartbeats.

Log replication:
  1. Client sends a command to the leader.
  2. Leader appends it to its log and sends AppendEntries to followers.
  3. When a MAJORITY have stored the entry, it is COMMITTED: the leader applies it
     and answers the client; followers learn the commit index and apply it too.
  4. A follower with a missing or conflicting log is brought into line by the leader.
```

Worked example: 5 nodes (L, F2, F3, F4, F5); leader L in term 3 dies. A recent write was stored only on L and F3 (2 of 5), so it was **never committed**. F2, F4 and F5 do not have that entry. F2's timer fires first; it becomes a candidate in term 4 and asks for votes:

```
voter   own log vs F2's log                          vote for F2?
F2      (itself)                                      yes
F4      same length as F2                             yes
F5      same length as F2                             yes      -> 3 of 5 = majority, F2 leads term 4
F3      LONGER than F2's (it holds the extra entry)   NO: it votes only for a candidate whose
                                                       log is at least as up to date as its own
```

F2 leads with votes from itself, F4 and F5. The write that lived only on L and F3 is lost (it was never acknowledged to the client, since it was not committed), and when F3 follows F2 its extra uncommitted entry is **overwritten** by F2's log. Contrast a write stored on 3 nodes: it is committed and survives, because every majority of 5 contains at least one of those 3 nodes, and that node refuses to vote for any candidate whose log lacks the entry, so such a candidate can never win.

Footnote: a leader decides that an entry is committed by counting replicas only for entries **from its own term**. Older-term entries become committed indirectly, when a current-term entry after them is committed. Counting replicas of old-term entries can let an already-"majority-stored" entry be overwritten (Raft paper, Figure 8).

Raft timeline (election, replication, leader crash). Time runs downward; `[t3:1]` means "term 3, log index 1":

```
          L (leader)        F2             F3             F4             F5
  term 3  heartbeat ------> o              o              o              o        everyone follows L
          client: set x=1
          append [t3:1] --> [t3:1]         [t3:1]         [t3:1]         [t3:1]   acks from F2,F3,F4: majority
          COMMIT idx1, reply to client      (apply)        (apply)        (apply)
          client: set y=2
          append [t3:2] -----------------------> [t3:2]  (message to others lost)
          *** L crashes ***                                                       [t3:2] only on L and F3: NOT committed
          ...no heartbeat...
  term 4                    timeout fires
                            candidate: RequestVote(term 4, last=[t3:1])
                            votes: F2, F4, F5 (granted); F3 REFUSES (its last entry [t3:2] is newer)
                            F2 = leader (3 of 5)
                            heartbeat/AppendEntries ----> F3: "your [t3:2] conflicts with my log" -> F3 truncates it
          client: set z=3
                            append [t4:2] --> F3,F4,F5 [t4:2], majority -> COMMIT
  later   L restarts, sees term 4 > 3, becomes a follower, discards its uncommitted [t3:2]
```

**Paxos:** the older, famous family (Lamport) with proposers, acceptors and learners, using a prepare/accept two-phase exchange. It is correct but notoriously hard to understand and to extend into a full replicated log (Multi-Paxos); Raft was designed to be understandable. Related protocols: Multi-Paxos, Zab (ZooKeeper), Viewstamped Replication.

**Where consensus is used:** etcd and Consul (configuration, discovery, locks), ZooKeeper, the Kubernetes control plane (via etcd), Kafka's newer metadata quorum (KRaft), distributed SQL databases (replicating each shard with Raft or Paxos), Spanner. Cost: every write needs a majority round trip, so each consensus group is small (3 to 7 replicas). Coordination stores (etcd, ZooKeeper) hold metadata only. Distributed SQL databases scale by running **many small groups, one per shard**, each replicated with Raft or Paxos, rather than one big group.

## 4B.8 Distributed coordination

### Distributed locks and leases

A lock stops two workers doing the same job. In a distributed system a plain lock is dangerous because the holder can pause or die. Use a **lease**: a lock with an expiry, renewed by the holder.

```
worker takes lease (30 s) -> does work -> renews every 10 s -> releases
if the worker dies, the lease expires and another worker takes over
```

Problem: the holder may stall past expiry without knowing (GC pause, slow disk), then act on a lock it no longer owns. The safe pattern is the **fencing token** above: the resource itself rejects stale holders.

**Why Redlock is debated:** Redlock acquires a lock on a majority of several independent Redis nodes. Critics (notably Kleppmann) argue it depends on timing assumptions (bounded clock drift and pauses) and gives no fencing token, so it is unsafe when correctness (not just efficiency) depends on mutual exclusion. Defenders (the Redis author) argue the assumptions are acceptable in practice. A balanced rule: a Redis lock is fine for **efficiency** (occasional duplicate work is tolerable); for **correctness** use a consensus-based lock (etcd, ZooKeeper) plus fencing tokens, or make the operation idempotent so duplicates are harmless.

### Leader election

Pick one node to do singleton work (run the scheduler, own a shard). Do it with a consensus store (create an ephemeral key; whoever holds it leads; watchers react when it vanishes) or a built-in election (Raft). Always combine with fencing, and keep the leader's work resumable.

### Idempotency keys

The request-side pattern (an `Idempotency-Key` header, stored result, expiry, atomic check) is described in 3.8, and the consumer-side version (the inbox table) in 3.12. Coordination angle: the "check key and do the work" step is itself a tiny critical section, so it must be atomic (a unique constraint), otherwise two concurrent retries both pass the check.

### The exactly-once myth

Over an unreliable network you can have **at-most-once** (send once, maybe lost) or **at-least-once** (retry, maybe duplicates). **Exactly-once delivery is impossible** (the two generals problem below); **exactly-once effect is achievable**: at-least-once delivery plus an idempotent consumer (or deduplication, or transactional writes of the result and the consumed offset together). Be suspicious of claims of "exactly once" that do not state their boundaries.

### Ordering guarantees

| Guarantee | Meaning | Cost |
|---|---|---|
| No ordering | Any order | Cheapest, most scalable |
| Per-key / per-partition order | Events with the same key stay in order | Typical broker design; choose the key well |
| Causal order | Cause before effect | Needs metadata (vector clocks) |
| Total order | Everyone sees one order | Needs consensus or a single sequencer; throughput limited |

### The two generals problem

Two armies must attack together, communicating by messengers who may be captured. General A sends "attack at dawn"; B acknowledges; but B cannot know whether the acknowledgement arrived, so A acknowledges the acknowledgement... no finite exchange makes both certain. Lesson: with unreliable links you can never be perfectly certain the other side received your last message, which is why exactly-once delivery cannot exist and why we use retries plus idempotency.

### Failure detectors and gossip

- **Failure detector:** you cannot tell a dead node from a slow one; you only suspect it after a timeout. Simple heartbeats with a fixed timeout are crude; the **phi-accrual** detector outputs a suspicion level based on the observed heartbeat arrival pattern, adapting to a noisy network. Trade-off: short timeouts detect fast but cause false alarms; long timeouts are calm but slow.
- **Gossip protocol:** each node periodically tells a few random peers what it knows (membership, state). Information spreads like a rumour in about log(N) rounds, with no central coordinator and tolerance to failures. Used for membership and failure information in Dynamo-style databases. Cost: eventual, with some redundant traffic.

```
round 0: 1 node knows   round 1: ~2   round 2: ~4   round 3: ~8 ...   (about log2(N) rounds to reach N nodes)
```

## 4B.9 Data structures and algorithms used in system design

### LSM tree vs B-tree

| | B-tree | LSM tree (log-structured merge tree) |
|---|---|---|
| Write path | Update the page in place (random I/O); WAL for safety | Append to a memory table (memtable) plus WAL, flush as sorted immutable files (SSTables) |
| Read path | Few page reads (tree depth about 3 to 4) | May check memtable and several files; Bloom filters skip files |
| Background work | Page splits and rebalancing | **Compaction** merges files, drops old versions |
| Strength | Fast reads, predictable latency, range scans | Very high write throughput, good compression (sorted, immutable files compress well) |
| Weakness | Write amplification from random in-place page writes (plus the WAL) | Write amplification too (each byte is rewritten several times by compaction), read amplification, compaction latency spikes, and **temporary extra space during compaction** (old and new files coexist) |
| Used by | Most relational databases | Cassandra, RocksDB, LevelDB, HBase |

```
LSM write:  put(k,v) -> [WAL] + [memtable (sorted, RAM)] --full--> flush --> SSTable L0
            background compaction: L0 files + L1 files --merge--> bigger sorted L1 ...
LSM read:   memtable -> newest SSTable -> older ... (Bloom filter says "definitely not here" to skip files)
```

### Bloom filter

A compact structure answering "is x in the set?" with **no false negatives** but some **false positives**. A bit array of `m` bits and `k` hash functions. Add: set the `k` bits. Query: if any of the `k` bits is 0, "definitely not present"; if all are 1, "probably present".

```
index:  0 1 2 3 4 5 6 7 8 9 10 11        m = 12 bits, k = 3 hash functions
bits:   0 1 0 0 1 0 1 0 0 1 0  1         after both adds below

add("cat") -> bits 1, 6, 9  set
add("fox") -> bits 4, 6, 11 set          (bit 6 is shared)

query("dog") -> hashes to 1, 4, 7 : bit 7 is 0   -> definitely NOT in the set
query("emu") -> hashes to 1, 4, 9 : all three are set (1 and 9 by "cat", 4 by "fox")
                                     -> "probably in the set": a FALSE POSITIVE, since "emu" was never added
```

The false-positive rate is about `(1 - e^(-kn/m))^k` for `n` items. Rule of thumb (approximate): about 10 bits per item with 7 hashes gives roughly a 1% false-positive rate; each extra 5 bits per item cuts it by roughly 10x. A million items at 10 bits each is about 1.2 MB. Use: skip disk reads for missing keys, avoid caching one-hit wonders, check "have I seen this URL". It cannot delete items (counting Bloom filters can).

### HyperLogLog

Estimates the **number of distinct elements** (unique visitors) using tiny memory. Idea: hash each item; if the hash values you have seen include one starting with many leading zeros, you have probably seen many distinct items (like needing about 2^k coin flips to see k heads in a row). Many small registers are averaged to reduce variance. Typical figure (approximate): about 12 KB gives roughly 1% error for counts into the billions. Mergeable across servers. It cannot list the items.

### Count-min sketch

A small 2D array of counters with several hash functions; to count an item, increment one counter per row; to estimate, take the **minimum** across rows. It **never undercounts but may overcount** (collisions). Use: top-K trending hashtags, heavy-hitter detection, counting at huge scale in fixed memory.

### Skip list

A sorted linked list with extra "express lane" levels, built randomly, giving about O(log n) search, insert and delete, and it is simpler to make concurrent than a balanced tree.

```
L3:  1 ------------------------> 17
L2:  1 -------> 9 -------------> 17
L1:  1 -> 5 -> 9 -> 12 -> 17 -> 23
```

Used for in-memory sorted structures (Redis sorted sets, LSM memtables).

### Geohash and quadtree

- **Geohash:** encodes latitude/longitude into a short string where a shared prefix means nearby (`9q8yy` and `9q8yz` are neighbours). Turns "find nearby drivers" into a prefix range lookup on an index. Caveat: points near a cell edge can have different prefixes, so also query the neighbouring cells.
- **Quadtree:** recursively split a map into four quadrants, subdividing only crowded cells (a city centre gets deep cells, a desert stays coarse). Good for uneven density. Other options: S2 and H3 cell systems.

### Merkle tree

A tree of hashes: leaves hash data blocks, parents hash their children, the root summarises everything.

```
            root = H(H12 + H34)
           /                     \
     H12 = H(h1+h2)         H34 = H(h3+h4)
      /      \               /      \
    h1       h2            h3       h4        (hash of each data block)
```

Two replicas compare roots; if equal, they are identical. If not, descend only into differing subtrees to find exactly which blocks differ. Used for **anti-entropy** repair in Dynamo-style stores, for Git, for blockchains, and for verifying downloads.

## 4B.10 Storage and processing models

### Row store vs column store

```
Table: (id, name, country, amount)
Row store    : [1,Asha,IN,50] [2,Ben,US,70] [3,Chen,CN,20]     one row together on disk
Column store : id:[1,2,3]  name:[Asha,Ben,Chen]  country:[IN,US,CN]  amount:[50,70,20]
```

| | Row store | Column store |
|---|---|---|
| Good at | Fetch or update one whole row | Scan and aggregate a few columns across millions of rows |
| Compression | Moderate | Excellent (similar values together) |
| Typical use | OLTP | OLAP |
| Examples | PostgreSQL, MySQL | ClickHouse, BigQuery, Redshift, Parquet files |

`SELECT sum(amount) FROM sales` reads only the `amount` column in a column store, but every full row in a row store.

### OLTP vs OLAP

| | OLTP (transactions) | OLAP (analytics) |
|---|---|---|
| Queries | Many small reads and writes by key | Few huge scans and aggregations |
| Users | Customers, apps | Analysts, dashboards |
| Data | Current state | History |
| Optimised for | Latency, concurrency, integrity | Throughput over large data |

Do not run heavy analytics on the OLTP primary. Feed a warehouse through **ETL/ELT** or change data capture (CDC).

### Batch vs stream processing

- **Batch:** process a big bounded dataset on a schedule (nightly revenue report). High throughput, high latency (minutes to hours). Tools: Spark, warehouse SQL.
- **Stream:** process an unbounded flow of events continuously (fraud alerts within seconds). Low latency, harder (late events, ordering, state, exactly-once effects). Tools: Flink, Kafka Streams, Spark Streaming. Key ideas: **event time** vs processing time, **windows** (tumbling, sliding, session), **watermarks** (how long to wait for late events).

**Lambda architecture:** run a batch layer (accurate, slow) and a speed layer (approximate, fast) and merge results at query time. Downside: two code paths to build and keep consistent.
**Kappa architecture:** keep everything as a replayable log and use **one** stream-processing code path; reprocess by replaying the log. Simpler, but needs a retained log and a capable stream engine.

```
Lambda:   events --> [batch layer ] --\
                 \-> [speed layer ] ---+--> serving layer / query merges both
Kappa:    events --> [ durable log ] --> [ stream processor ] --> serving store   (replay log to recompute)
```

### Kafka-style log concepts

A **log** is an append-only, ordered sequence of records. Brokers keep logs and consumers read them at their own pace.

```
Topic "orders" (3 partitions)
 P0: [0][1][2][3][4] ...      each record has an OFFSET (position) within its partition
 P1: [0][1][2] ...            order is guaranteed ONLY within a partition
 P2: [0][1][2][3] ...
 Producer chooses partition by key hash: all events for order 99 land in one partition, in order.

Consumer group "billing" (2 consumers): C1 reads P0,P1   C2 reads P2     (a partition has one reader per group)
Consumer group "analytics": separate group, reads ALL partitions independently, own offsets.
```

- **Partitions** = unit of parallelism and ordering. Max useful consumers in a group = number of partitions.
- **Offsets:** consumers commit the offset they have processed; after a crash they resume from it (at-least-once unless processing and offset commit are made atomic).
- **Consumer groups:** each group gets the full stream; inside a group, partitions are divided. Adding or losing a consumer triggers a **rebalance**.
- **Retention:** records are kept for a time or size (for example 7 days), not deleted when read, so you can **replay**.
- **Log compaction:** instead of time-based deletion, keep only the **latest record per key** (turns a log into a changelog/table snapshot).
- **Replication:** each partition has a leader and followers; a write is acknowledged per a setting (leader only, or all in-sync replicas).

Difference from a classic queue: a queue deletes a message when consumed and one consumer takes it; a log retains it and many independent consumers read it.

### Erasure coding vs replication

Both protect data against disk and node loss. **Replication** keeps full copies. **Erasure coding** splits an object into `k` data chunks, computes `m` parity chunks, and stores all `k + m` chunks on different nodes; **any `k` of the `k + m`** chunks can rebuild the object.

```
3x replication:        object O  -> copy 1 | copy 2 | copy 3            survives 2 lost copies
                       storage used = 3.0 x size

Erasure code 10+4:     O -> d1 d2 ... d10  + p1 p2 p3 p4                 (14 chunks, each 1/10 of O)
                       any 10 of the 14 rebuild O                        survives any 4 lost chunks
                       storage used = 14 / 10 = 1.4 x size
```

| | 3x replication | Erasure coding 10+4 |
|---|---|---|
| Storage overhead | 3.0x (200% extra) | 1.4x (40% extra) |
| Failures tolerated | 2 copies | 4 chunks |
| Cost for 1 PB of data | 3 PB raw | 1.4 PB raw |
| Read | Read one copy (fast) | Read at least 10 chunks and, if one is missing, decode (slower) |
| Repair after one failure | Copy 1 object's worth of data | Read about 10 chunks to rebuild 1 (more network and CPU) |
| Small objects, hot data | Good | Poor (many tiny chunks) |
| Typical use | Hot data, databases, small objects | Cold or large data: object storage, backups, archives |

Worked numbers: 1 PB stored 3x needs 3 PB of disk; 10+4 needs 1.4 PB, saving 1.6 PB (about 53%). A middle path is replication for recent hot data and erasure coding once data cools.

## 4B.11 Networking and API depth

### TCP vs UDP

| | TCP | UDP |
|---|---|---|
| Connection | Handshake first | None |
| Delivery | Reliable, ordered, retransmits | Best effort, may drop or reorder |
| Flow/congestion control | Yes | No (the application's job) |
| Overhead / latency | Higher (head-of-line blocking after loss) | Lower |
| Use | Web, databases, email | Live video/voice, games, DNS queries, QUIC |

### HTTP/1.1 vs HTTP/2 vs HTTP/3

| | HTTP/1.1 | HTTP/2 | HTTP/3 |
|---|---|---|---|
| Transport | TCP | TCP | QUIC (over UDP) |
| Requests per connection | One at a time (browsers open about 6 connections) | Many multiplexed streams | Many multiplexed streams |
| Head-of-line blocking | At HTTP level | Fixed at HTTP level, still at TCP level | Removed: a lost packet stalls only its stream |
| Headers | Text, repeated | Compressed (HPACK) | Compressed (QPACK) |
| Connection setup | TCP + TLS round trips | TCP + TLS | Faster (about 1 round trip, 0-RTT resume) |
| Strength | Simple, universal | Fewer connections, faster pages | Better on lossy mobile networks |

### REST vs gRPC vs GraphQL

| | REST | gRPC | GraphQL |
|---|---|---|---|
| Format | JSON over HTTP, resource URLs | Protocol Buffers (binary) over HTTP/2 | One endpoint, query language, JSON |
| Contract | OpenAPI (optional) | `.proto` schema, generated code | Typed schema |
| Strength | Simple, cacheable, universal | Fast, streaming, strong typing | Client picks exact fields, one round trip |
| Weakness | Over/under-fetching, many round trips | Hard from browsers, less human-readable | Caching harder, N+1 server queries, query-cost control needed |
| Best for | Public APIs | Internal service-to-service | Varied clients (mobile and web) |

### WebSockets vs SSE vs long polling

| | WebSocket | Server-Sent Events | Long polling |
|---|---|---|---|
| Direction | Two-way | Server to client only | Client asks, server holds the reply |
| Transport | Upgraded HTTP, own framing | Plain HTTP stream, auto-reconnect | Plain HTTP |
| Best for | Chat, games, live collaboration | Live feeds, notifications, progress | Fallback, rare events |

All three keep connections open, so plan connection limits and sticky routing or a pub/sub fan-out (see 6.5).

### Proxies, gateways, meshes, load balancer layers

- **Forward proxy:** sits in front of **clients**, speaks for them to the internet (corporate filtering, anonymity, caching).
- **Reverse proxy:** sits in front of **servers**, speaks for them to clients (TLS termination, caching, compression, load balancing, hiding internals). Nginx, HAProxy, Envoy.
- **API gateway:** a reverse proxy plus API concerns: authentication, rate limits, routing by path, request transformation, aggregation. Faces **external** clients (north-south traffic).
- **Service mesh:** a sidecar proxy beside every service instance, managed by a control plane, handling mutual TLS, retries, timeouts, traffic splitting and telemetry for **service-to-service** traffic (east-west). Adds operational weight; worth it with many services.
- **L4 vs L7 load balancing:**

| | L4 (transport) | L7 (application) |
|---|---|---|
| Sees | IP and port | HTTP path, headers, cookies |
| Speed | Faster, simple | Slower, smarter |
| Can do | Spread TCP connections | Route by URL, terminate TLS, sticky by cookie, rewrite |

### DNS record types

| Record | Purpose | Example |
|---|---|---|
| A | Name to IPv4 | `shop.example.com -> 203.0.113.10` |
| AAAA | Name to IPv6 | `shop.example.com -> 2001:db8::10` |
| CNAME | Alias to another name | `www -> shop.example.com` (not allowed at the zone apex) |
| MX | Mail servers | priority + host |
| TXT | Free text (domain verification, SPF) | `"v=spf1 ..."` |
| NS | Which servers are authoritative for the zone | `ns1.example.com` |
| SRV | Host and port of a service | used for service discovery |
| PTR | IP to name (reverse lookup) | `10.113.0.203.in-addr.arpa` |

TTL controls caching: a long TTL means fewer lookups but slow changes; lower it before a planned migration. DNS-based routing (geo, weighted, failover) is a common coarse traffic-steering tool.

## 4B.12 Other concepts you will meet

### Unique ID generation

Needed when many nodes create records without asking one database.

| Approach | Pros | Cons |
|---|---|---|
| Auto-increment per database | Simple, compact | Single writer; leaks counts; collisions when sharded |
| UUID v4 (random, 128 bit) | No coordination | Not sortable; random index inserts hurt B-tree locality |
| **UUID v7** (timestamp prefix + random) | Roughly time-sortable, no coordination | Reveals creation time; 128 bit |
| **Snowflake-style 64-bit** | Sortable, compact, fits in a bigint | Needs a worker-id assignment and a sane clock |

Snowflake layout (typical): `1 unused bit | 41 bits timestamp (ms) | 10 bits worker id | 12 bits sequence`. That gives up to 4,096 ids per millisecond per worker (about 4 million per second per worker) and about 69 years of timestamps. Risk: if the clock moves backwards, refuse to issue ids until it catches up.

### Back-pressure

When a consumer is slower than the producer, something must give. Without a plan, queues grow without bound and memory runs out. Options: block or slow the producer, use **bounded queues**, drop (load shedding), sample, or return 429/503 to callers. Example: a queue limited to 10,000 messages; when full, the API returns "try again" rather than accepting work it cannot finish.

### Thundering herd and cache stampede

Many clients act at the same moment (the basic cache version is introduced in 3.3 and the many-keys variant, the avalanche, in 3.10): a hot cache key expires and 5,000 requests hit the database together; a service restarts and every client reconnects; a cron job at 9:00 sends to everyone. Defences: **jitter** (random delay added to TTLs, retries and schedules), **request coalescing** (one request rebuilds the value while others wait), early/probabilistic refresh, locks around the rebuild, exponential backoff with jitter, cache warming.

### Tail latency and hedged requests

Averages hide pain; **p99** matters because of **tail latency amplification**: a page that calls 100 backends in parallel is slow if *any* is slow. If each call is slower than 200 ms only 1% of the time, the chance that at least one of 100 calls is slow is `1 - 0.99^100`, about 63%. So a 1% tail per backend becomes a majority problem at the page level.

**Hedged requests:** if a request has not finished by about the p95 latency, send a duplicate to another replica and use whichever answers first; cancel the other. It cuts the tail at the cost of a few percent extra load (only safe for idempotent reads). Related: timeouts, load shedding, and avoiding slow nodes.

### Data locality

Move **computation to the data** or keep related data **close together**: co-locate a user's rows on one shard, run queries next to the storage, serve from a region near the user, keep a service in the same zone as its database, schedule batch jobs on the nodes holding the files. Network hops cost far more than local memory access (typical latency numbers are in the table in 5.7).

### Cell-based architecture

Split the whole system into independent, identical **cells**, each a complete stack serving a slice of customers. A router maps a customer to a cell.

```
Router --> Cell 1 (app + DB + cache) : customers A-F
       --> Cell 2 (app + DB + cache) : customers G-M
       --> Cell 3 ...
```

A failure or bad deploy hits one cell (limiting the **blast radius** to its share, for example 1/10 of users). Cells have a known maximum size, so they are easy to test and capacity-plan. Cost: a routing layer, duplicated overhead, and cross-cell features are hard.

### Strangler fig migration

Replace a legacy system gradually instead of rewriting it at once. Put a **facade** (proxy) in front; route one feature at a time to the new implementation; the old system shrinks until it can be switched off.

```
clients -> [ facade / router ] --> new service (migrated features)
                              \--> legacy monolith (remaining features)   (shrinks over time)
```

Benefits: continuous delivery, easy rollback, early feedback. Risks: data synchronisation between old and new, living with two systems for a long time.

### Also worth knowing

- **Bulkhead, circuit breaker, retries with backoff:** see Level 5.
- **Change data capture (CDC):** stream a database's change log to other systems (search index, cache, warehouse) without dual writes (details in 4.14).
- **Anti-entropy:** background processes that compare and repair replicas (Merkle trees).
- **Tombstones:** a delete marker kept so replicas learn about the delete; removed after a grace period.
- **Rate-limit algorithms:** token bucket, leaky bucket, sliding window (see 3.7).

## 4B.13 Which concept solves which problem

| Problem | Concept(s) that help |
|---|---|
| Crash halfway through a multi-step update | Atomicity (transaction, WAL) |
| Two users change the same row | Isolation level, locks/MVCC, optimistic versioning |
| Business rule broken by concurrent writes (write skew) | Serializable isolation, `FOR UPDATE`, single guarded statement |
| Two buyers, one last item (lost update) | Atomic conditional `UPDATE`, optimistic version column, holds with expiry (4.12) |
| Many cache keys expire together | TTL jitter, staggered warm-up (3.10) |
| Message keeps failing | Visibility timeout, retry queues, DLQ (3.12) |
| Store cold data cheaply but durably | Erasure coding (4B.10) |
| Committed data lost on power failure | Durability: WAL + fsync, replication, backups |
| Need availability during a network partition | AP design, eventual consistency, conflict resolution |
| Wrong data is unacceptable | CP design, quorum, consensus, linearizability |
| User does not see their own edit | Read-your-writes, read from leader after write |
| Order of events matters | Per-key ordering, causal consistency, vector clocks |
| One database too big or too busy | Sharding, consistent hashing, vnodes |
| One tenant or key overloads a shard | Hot-key splitting, directory sharding, caching |
| Add nodes without reshuffling everything | Consistent hashing, pre-sharding (how many logical shards: 4B.4.1) |
| Atomic change across services | Saga, outbox, (2PC where supported) |
| Lose an event between DB write and publish | Transactional outbox, CDC |
| Two nodes think they are leader | Quorum election (Raft), fencing tokens, leases |
| Agree on one value among nodes | Consensus (Raft, Paxos) |
| Run a job on exactly one worker | Leader election, lease + fencing |
| Retried request charges twice | Idempotency key |
| Detect failed nodes without a central server | Heartbeats, phi-accrual detector, gossip |
| Check membership cheaply | Bloom filter |
| Count unique visitors in tiny memory | HyperLogLog |
| Find the most frequent items | Count-min sketch |
| Compare large replicas efficiently | Merkle tree |
| Heavy write throughput | LSM tree, append-only log, batching |
| Fast analytics on huge history | Column store, warehouse, batch/stream processing |
| Many independent consumers of events | Log with consumer groups (Kafka style) |
| Nearby search | Geohash, quadtree, S2/H3 |
| Unique ids without coordination | UUID v7, Snowflake |
| Producer faster than consumer | Back-pressure, bounded queues, load shedding |
| Everyone hits the system at once | Jitter, coalescing, backoff |
| Slow tail latency | Hedged requests, timeouts, fewer fan-out calls |
| Limit damage from one failure | Bulkheads, cells, circuit breakers |
| Replace a legacy system safely | Strangler fig |

## 4B.14 Level 4B exercises

**Exercise 4B-1 (ACID).** A checkout reserves stock, charges a card, and writes an order. The process crashes after the card is charged. Which ACID property is relevant inside one database, and why does it not fully help here?

**Exercise 4B-2 (isolation).** Two clerks each check "at least 1 manager is active" (2 are) and each deactivates a different manager. What anomaly is this and how do you stop it?

**Exercise 4B-3 (CAP).** A shopping cart service must stay usable during a regional network split; the inventory allocator must never oversell. Which side of CAP does each choose, and what does the user see during the split?

**Exercise 4B-4 (quorum).** With N=5, what W and R give strong reads and tolerate 2 failed nodes for both operations? Is W=2, R=2 enough?

**Exercise 4B-5 (consistent hashing).** Ring 0 to 99, nodes at 20, 50, 80. Which node owns keys 5, 30, 60, 95? Then add a node at 65: which keys move?

**Exercise 4B-6 (shard key).** A chat app shards messages by `conversation_id`. Name one benefit and one problem.

**Exercise 4B-7 (transactions).** Booking a trip needs flight, hotel and car services. Choose 2PC or a saga and explain compensation for a failed car booking.

**Exercise 4B-8 (failover).** An old leader recovers after a long pause and writes to storage. How do you stop it corrupting data?

**Exercise 4B-9 (probabilistic structures).** Which tool for each: (a) have I crawled this URL, (b) unique daily visitors, (c) top 10 hashtags in a firehose.

**Exercise 4B-10 (tail latency).** A page fans out to 50 services, each slower than 300 ms 2% of the time. Roughly how often is the page slow, and what two measures help?

**Exercise 4B-11 (processing).** Compare lambda and kappa for a fraud-detection pipeline that must also be recomputable when rules change.

**Exercise 4B-12 (design).** Generate order ids for 30 services with no central database, roughly sortable by time, fitting in 64 bits.

**Exercise 4B-13 (Raft).** In a 5-node Raft cluster the leader and one follower hold an entry that no one else has, then the leader crashes. Can the surviving follower that holds it win the election? Is the entry safe?

**Exercise 4B-14 (storage).** You must store 400 TB of archive data durably. Compare raw disk needed for 3x replication and for 10+4 erasure coding.

**Exercise 4B-15 (modulo remap).** A cluster grows from 3 to 4 servers using `hash(key) % servers`. What fraction of keys change server, and how do you check it with a small enumeration?

**Exercise 4B-16 (sizing).** You need to hold 90 TB at about 400 GB per shard and sustain 150,000 writes/s at about 1,500 writes/s per shard. Compute the shard count by storage and by throughput, apply a 3x headroom, and pick a highly divisible number. Why is a prime near your result a poor choice?

**Exercise 4B-17 (balance).** Compare 480 and 512 logical shards on 12 servers: how many shards does each server hold, and what is the busiest-to-lightest ratio?

**Exercise 4B-18 (changing L).** A system uses 256 logical shards. Doubling to 512: which shard numbers does the data of shard 37 end up in, and what share of all data moves? Why is going from 256 to 300 far worse?

### Answers to Level 4B exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**4B-1.** Atomicity protects the database writes; the card charge is an external system outside the transaction. Use an idempotency key on the charge, an outbox or saga, and reconciliation.

**4B-2.** Write skew. Serializable isolation with retry, or lock the checked rows (select them `FOR UPDATE` and count in the application), or a single guarded update/constraint.

**4B-3.** Cart: AP, allows adds on both sides and merges later (union). Inventory allocator: CP, the minority side rejects reservations with an error (it is better to say "try again" than to sell the same seat twice).

**4B-4.** W=3, R=3: R+W=6>5 and 3 nodes survive 2 failures. W=2, R=2 gives 4<=5: reads may miss the latest write.

**4B-5.** Owners: 20, 50, 80, 20 (95 wraps around to 20). Adding 65: keys in (50, 65] move from 80 to the new node; key 60 moves, key 95 does not.

**4B-6.** Benefit: a conversation's messages are on one shard, fast history reads. Problem: a huge group or channel becomes a hot shard; "all my unread messages" becomes scatter-gather; mitigate with per-user inbox projections.

**4B-7.** Saga: cancel hotel and flight with idempotent compensations; accept that the customer may briefly see a pending trip. 2PC across independent vendors is unrealistic.

**4B-8.** Fencing tokens: storage rejects lower tokens; plus quorum-based leadership.

**4B-9.** (a) Bloom filter, (b) HyperLogLog, (c) count-min sketch plus a small heap.

**4B-10.** 1 - 0.98^50 is about 64%. Hedged requests, timeouts with partial results, reducing fan-out, caching.

**4B-11.** Kappa: replay the retained log through the new stream job, one code path. Lambda needs two implementations kept in sync.

**4B-12.** Snowflake-style: timestamp + worker id + sequence; handle clock regression; assign worker ids via a coordinator or configuration.

**4B-13.** Yes, it can win: the 3 other nodes will grant it their votes because its log is longer, hence at least as up to date as theirs, so it gets itself plus those 3. But a node lacking the entry can also win if its timer fires first, because the holder refuses it and the other two lacking nodes accept it (itself plus two others is 3 of 5). So the entry is **not** guaranteed to survive: it was stored on only 2 of 5 nodes, so it was never committed. If the holder wins, it replicates the entry and it becomes committed; if another node wins, the entry is discarded. Either way nothing acknowledged is lost, because the client never received an acknowledgement for an uncommitted entry.

**4B-14.** 3x replication: 400 x 3 = 1,200 TB. 10+4 erasure coding: 400 x 1.4 = 560 TB. Saves 640 TB (about 53%), at the cost of heavier reads and repairs; suitable for cold archive data.

**4B-15.** About N/(N+1) = 3/4 = 75% move. Over one cycle of 12 hash values (0 to 11), `k % 3 == k % 4` holds only for k = 0, 1, 2, so 3 of 12 stay and 9 of 12 (75%) move.

**4B-16.** Storage: 90,000 GB / 400 = 225 shards. Throughput: 150,000 / 1,500 = 100 shards. Take the max, 225; x3 = 675. Choose 720 (= 2^4 x 3^2 x 5, 30 divisors, so it divides evenly over 12, 15, 16, 18, 20, 24, 30, 36, 40, 45, 48 and many more servers). A prime near 675 (for example 677) divides evenly over no server count except 1 and itself, so every server count leaves some servers with one more shard than others, and clean rebalancing steps do not exist.

**4B-17.** 480 / 12 = 40 on every server, ratio 1.0. 512 = 12 x 42 + 8, so 8 servers hold 43 and 4 hold 42; ratio 43 / 42, about 2.4% more on the busiest. Small, but 480 is exact and also divides over 16, 20, 24 and more servers.

**4B-18.** Shard 37 splits into shards 37 and 37 + 256 = 293 (`h mod 512` is either `h mod 256` or that plus 256). About half of all data moves (the half that goes to shards 256 to 511), each split is local to one shard, and it can be done online one shard at a time. From 256 to 300 there is no such relation: a key stays only when `h mod 256 == h mod 300`, which is true for only 256 of every 19,200 hash values (about 1.3%, checked by enumeration), so about 99% of keys move and the whole data set must be copied.

</details>

---

# Level 5: Reliability, operations and security

| Section | Topic |
|---|---|
| 5.1 to 5.3 | Availability and SLOs, resilience patterns, observability |
| 5.4 to 5.6 | Deployment, security architecture, data protection |
| 5.7 to 5.8 | Capacity planning, multi-region |
| 5.9 | Utilisation, queueing, Amdahl and USL |
| 5.10 | Pool sizing (Little's law) and autoscaling lag |
| 5.11 | Cost: egress and cache sizing |
| 5.12 | Chaos engineering and game days |
| 5.13 | Multi-tenancy, service-to-service auth, secrets, STRIDE |
| 5.14 to 5.15 | Level 5 scenario and exercises |

## 5.1 Availability and SLOs

Availability is the share of time a system works.

| Availability | Downtime per year | Per month |
|---|---|---|
| 99% | 3.65 days | 7.3 hours |
| 99.9% ("three nines") | 8.76 hours | 43.8 minutes |
| 99.99% | 52.6 minutes | 4.4 minutes |
| 99.999% | 5.26 minutes | 26 seconds |

Each extra nine costs far more. Vocabulary:

- **SLI:** a measurement (percentage of requests under 300ms).
- **SLO:** the target (99.5% of requests under 300ms over 30 days).
- **SLA:** a contract with penalties.
- **Error budget:** `100% - SLO`. If you have budget left, ship features. If it is spent, fix reliability.

Redundancy math: components in **series** multiply availability (worse). Components in **parallel** (redundant) improve it: two 99% nodes in parallel give 1 - 0.01 x 0.01 = 99.99%.

Eliminate **single points of failure (SPOF)**: one load balancer, one DB, one region, one person who knows the deploy.

## 5.2 Resilience patterns

| Pattern | Problem it solves | How |
|---|---|---|
| **Timeout** | A slow dependency hangs the caller's threads | Always set one; never wait forever |
| **Retry with exponential backoff + jitter** | Transient failures | Wait 1s, 2s, 4s... plus random offset so clients do not retry in lockstep |
| **Circuit breaker** | Hammering a dead service | After N failures, stop calling for a while, fail fast, then probe |
| **Bulkhead** | One slow feature starves everything | Separate thread/connection pools per dependency |
| **Fallback** | Dependency down | Return cached or default data instead of an error |
| **Load shedding** | Overload | Reject low-priority requests early to keep the core working |
| **Backpressure** | Producer faster than consumer | Slow or reject the producer, bounded queues (4B.12) |

Circuit breaker states:

```
                 1. failures >= threshold
        +--------------------------------------+
        |                                      v
   +--------+                              +--------+
   | CLOSED |                              |  OPEN  |   (calls fail fast, no traffic sent)
   +--------+                              +--------+
        ^                                      |   ^
        |                  2. after cool-down  |   | 4. probe fails
        |                                      v   |
        |   3. probe succeeds             +-----------+
        +---------------------------------| HALF-OPEN |   (let a few trial calls through)
                                          +-----------+
```

Four transitions only: CLOSED to OPEN (failures reach the threshold), OPEN to HALF-OPEN (after the cool-down), HALF-OPEN to CLOSED (the probe succeeds), HALF-OPEN to OPEN (the probe fails, so wait again). There is no direct OPEN to CLOSED.

**Retry storm warning:** if 1,000 clients each retry 3 times, an overloaded service sees 4x the load and never recovers. Backoff, jitter, retry budgets, and circuit breakers prevent this. Most ecosystems have a resilience library for this (for example Polly, Resilience4j).

## 5.3 Observability

Three pillars, plus how they connect:

- **Logs:** discrete events. Use **structured logging** (JSON fields, not sentences), with a **correlation id** on every line of one request.
- **Metrics:** numbers over time. Watch the **RED** method for services (**R**ate, **E**rrors, **D**uration) and **USE** for resources (**U**tilisation, **S**aturation, **E**rrors).
- **Traces:** one request's path across services, as spans. (OpenTelemetry is the standard.)

Alert on **symptoms** users feel (error rate, p99 latency), not on every cause (CPU 70%).

**Percentiles over averages.** If 99 requests take 100ms and 1 takes 10s, the average is 199ms, which hides the pain. p99 shows it. Latency tails matter, and in fan-out systems the slowest call dominates (the arithmetic is in 4B.12).

Health endpoints: **liveness** (is the process alive: restart if not), **readiness** (can it serve traffic: remove from the load balancer if not).

## 5.4 Deployment strategies

| Strategy | How | Risk | Rollback |
|---|---|---|---|
| Recreate | Stop old, start new | Downtime | Redeploy |
| **Rolling** | Replace instances gradually | Mixed versions during rollout | Roll forward/back |
| **Blue-green** | Two full environments, switch traffic | Double the cost | Instant switch back |
| **Canary** | 1%, then 10%, then 100% of traffic | Slow | Stop the rollout |
| Feature flags | Deploy code dark, enable per user | Flag debt | Turn off |

**Backward-compatible database migrations** are the key to zero-downtime. During a rolling deploy, old and new code run against the same schema. Use **expand and contract**:

1. **Expand:** add the new column (nullable). Old code ignores it.
2. **Deploy code that writes both** columns and still **reads the OLD one**. Old and new instances can coexist, and the old column remains the truth.
3. **Backfill** old rows into the new column (in small batches).
4. **Deploy code that reads the new column**, still writing both so you can roll back to the previous version safely.
5. **Stop writing the old column** once you are confident (the previous version is no longer needed for rollback).
6. **Contract:** drop the old column in a later release.

Never rename or drop a column in the same release that stops using it.

## 5.5 Security architecture

Defence in depth: assume each layer can fail.

```
Internet --> WAF/DDoS shield --> TLS termination --> API gateway (authn, rate limit)
         --> API (authz, validation) --> DB (least-privilege account, encryption at rest)
```

Checklist mapped to the OWASP Top 10 ideas:

- **Broken access control:** ownership checks in services (see 2.2). Deny by default.
- **Injection:** parameterised queries only (ORMs do this by default; never string-concatenate SQL).
- **Cryptographic failures:** HTTPS everywhere; hash passwords with a slow salted algorithm (bcrypt, Argon2, PBKDF2), never encrypt or fast-hash them.
- **Security misconfiguration:** no default credentials, no verbose errors, CORS to a specific origin, security headers (CSP, HSTS).
- **Vulnerable components:** dependency scanning, updates.
- **Identification failures:** brute-force protection, short-lived tokens, refresh-token rotation.
- **Logging failures:** log security events, never log passwords or tokens.
- **Secrets:** a secret manager (vault) or environment variables, rotated; never in git (rotation in 5.13).
- **Least privilege:** the app's DB user cannot drop tables.
- **Audit trail:** who refunded which order, and when.

**Token storage:** browser storage (`localStorage` or `sessionStorage`) is reachable by any XSS script. An `HttpOnly` cookie is not readable by JavaScript but then needs CSRF protection. Neither is universally better. Know the trade-off and make XSS prevention a priority either way.

## 5.6 Data protection

- **Backups:** the 3-2-1 rule (3 copies, 2 media, 1 offsite). **A backup you have never restored is not a backup.**
- **RPO** (Recovery Point Objective): how much data you can afford to lose (for example 5 minutes). **RTO** (Recovery Time Objective): how long you can be down (for example 1 hour). These drive the design: RPO of 0 needs synchronous replication; RTO of minutes needs automated failover.
- **Disaster recovery tiers:** backup and restore (cheap, slow), pilot light, warm standby, multi-region active-active (expensive, fast).
- **Privacy:** personal data (customer emails and addresses) is regulated (GDPR-style rights to erasure). **Soft delete** (marking a row as deleted with a flag or timestamp instead of removing it) conflicts with "right to be forgotten", so you may need an anonymisation or hard-delete job. Encrypt at rest and in transit, and minimise what you store.

## 5.7 Capacity planning and back-of-envelope maths

Useful numbers:

| Item | Approximate value |
|---|---|
| Seconds per day | 86,400 (about 100,000) |
| Requests/day to requests/second | divide by about 100,000 |
| 1 million requests/day | about 12 requests/second |
| Memory read | about 100 ns |
| SSD random read | about 100 microseconds |
| Same-datacentre round trip | about 0.5 ms |
| Cross-continent round trip | about 100-150 ms |
| Single PostgreSQL node (simple queries) | thousands to tens of thousands of QPS, depending on hardware and query |

**Estimation example.** An online shop with 50,000 active customers, each making 100 requests/day, with a 5x peak:

```
requests/day  = 50,000 x 100 = 5,000,000
avg RPS       = 5,000,000 / 86,400 = ~58 RPS
peak RPS      = 58 x 5 = ~290 RPS        --> one or two API instances plus one DB is plenty
storage       = 50,000 users x 40 orders x 1 KB = ~2 GB   --> trivial for PostgreSQL
```

The point: many "scalability" worries evaporate after a two-minute calculation. Estimate before you architect.

**Little's Law:** concurrent requests in the system = arrival rate x average time in system. 290 RPS x 0.2 s = about 58 concurrent requests, so size thread and connection pools accordingly (worked pool sizing in 5.10; the cost side of capacity in 5.11).

## 5.8 Multi-region and global systems

- **Active-passive:** one region serves, another waits. Simple, with an RTO of minutes.
- **Active-active:** both serve. Lower latency and better availability, but writes must be reconciled (conflicts, CRDTs, last-write-wins with its dangers, or partition users to a home region).
- **GeoDNS / anycast** route users to the nearest region.
- **Data residency** laws may force certain users' data to stay in a region.

## 5.9 Utilisation, queueing and scalability laws

**Why a server at 90% CPU feels broken.** Requests that arrive while the server is busy must wait in a queue. The simplest model (M/M/1: random arrivals, random service times, one server) gives the average time a request spends in the system:

```
W = S / (1 - u)        S = average service time (time to do the work), u = utilisation (0 to 1)
```

The response time of this idealised queue is exponentially distributed, so its 99th percentile is about `W x ln(100)`, roughly `4.6 x W`. Take S = 10 ms:

| Utilisation u | Mean latency W | Multiple of S | p99 (about 4.6 x W) |
|---|---|---|---|
| 50% | 20 ms | 2x | 92 ms |
| 70% | 33 ms | 3.3x | 154 ms |
| 80% | 50 ms | 5x | 230 ms |
| 90% | 100 ms | 10x | 461 ms |
| 95% | 200 ms | 20x | 921 ms |
| 99% | 1,000 ms | 100x | 4,605 ms |

The curve is flat, then a wall:

```
latency
   |                                           *   <- 99%
   |                                      *
   |                                  *
   |                           *               (hockey stick)
   |  *   *   *   *   *    *
   +--------------------------------------------- utilisation
     10  20  30  40  50   70 80  90 95
```

Lessons (the model is idealised, so the numbers are approximate intuition, not predictions): from 50% to 80% utilisation the mean grows 2.5x but the p99 goes from 92 ms to 230 ms; from 80% to 95% it grows another 4x. Plan to run steady-state load at **about 50 to 70%** of capacity so spikes and failures of one instance do not push you up the wall. With 3 instances, losing one moves the rest from 60% to 90% (60 x 3/2), which is the difference between fine and a p99 blow-up.

**Amdahl's law.** If a fraction `p` of the work can be parallelised and the rest `(1-p)` is serial, the speed-up on `n` workers is `1 / ((1-p) + p/n)`. With p = 0.95:

| n workers | Speed-up | Note |
|---|---|---|
| 1 | 1.0x | |
| 8 | 5.9x | 1 / (0.05 + 0.11875) |
| 64 | 15.4x | 1 / (0.05 + 0.0148) |
| 1,000 | 19.6x | the limit is 1 / 0.05 = 20x |

A 5% serial part (a single lock, one primary database, one leader) caps you at 20x no matter how many servers you add.

**Universal Scalability Law (USL).** Adds the cost of workers **talking to each other** (coherency): `C(N) = N / (1 + a(N-1) + b N (N-1))`, where `a` is contention (queueing for a shared resource) and `b` is coherency (crosstalk, for example cache-sync or lock traffic). With a = 0.05 and b = 0.001 (illustrative):

| N | C(N) |
|---|---|
| 1 | 1.0 |
| 8 | 5.7 |
| 16 | 8.0 |
| 32 | 9.0 |
| 64 | 7.8 |

Throughput peaks near `N = sqrt((1-a)/b)`, about 31 here, and then **falls**: adding machines makes things worse. It is why sharing less (shared-nothing, sharding, partitioned queues) scales better than adding nodes to a shared-everything design.

## 5.10 Pool sizing with Little's law, and autoscaling lag

**Little's law:** `L = lambda x W`. The number of requests in the system equals the arrival rate times the time each spends there. It works for any stable system and gives pool sizes.

```
API: 400 requests/s. Each request holds a DB connection for 20 ms.
Connections busy on average = 400 x 0.020 = 8.
Pool size ~ 8 / target utilisation (50%) = 16 per ALL instances combined,
not 100 per instance. With 4 instances: 4 connections each (plus a little headroom).
```

Why not more? Beyond the point where the database's cores and disks are busy, extra connections only add queueing and memory (each PostgreSQL connection is a process, 3.5). A classic rule of thumb (approximate) is a few connections per CPU core of the database, not hundreds. The mirror mistake is too few: if the 8 busy connections are served by a pool of 6, utilisation exceeds 100%, a queue grows without bound, and callers time out.

The same law sizes thread pools: 400 RPS x 0.2 s average request = 80 requests in flight, so you need about 80 worker threads (or an async server that is not tied to one thread per request). If a downstream call slows from 20 ms to 2 s, the same 400 RPS now needs 800 concurrent slots, and a fixed pool of 100 exhausts in about 0.25 s: this is how one slow dependency takes everything down (bulkheads and timeouts, 5.2).

**Autoscaling lag.** Autoscaling is not instant:

```
t=0      traffic jumps from 300 to 700 req/s       capacity: 4 instances x 100 = 400 req/s
t=60 s   metric (CPU averaged over 1 min) crosses the 70% threshold
t=90 s   the scaler decides and requests new instances
t=180 s  instances are created, started, pass health checks (cold start: image pull, JIT, cache warm-up)
t=180 s  capacity becomes 700 req/s

During 180 s demand exceeds capacity by 300 req/s: 300 x 180 = 54,000 requests are delayed, failed or shed.
```

Mitigations: scale on a lower threshold (about 50%), use scheduled scaling for known peaks (noon sale), keep **headroom** (run at 50 to 60% so a jump of 1.5x is absorbed), reduce boot time (smaller images, pre-warmed instances), buffer with a queue for work that can wait, and load-shed low-priority traffic during the gap.

## 5.11 The cost dimension: egress and cache sizing

Designs have a bill. Two numbers that are easy to estimate early:

**Egress (data leaving the provider).** Illustrative price: US$0.08 per GB (check your provider; this is not a quote).

```
10 million page views/day x 2 MB each = 20 TB/day = 600 TB/month = 600,000 GB
Served directly from origin:   600,000 GB x $0.08 = $48,000 / month
CDN absorbs 90% (cache hit):   origin egress 60,000 GB x $0.08 = $4,800 / month (plus the CDN's own fee, usually lower per GB)
```

Compression (about 70% smaller for text) and image formats shrink it further; cross-region and cross-zone replication traffic is billed too, so chatty designs across zones cost money as well as latency.

**Cache size.** `memory = items x (average value size + key and metadata overhead) x safety factor`.

```
5 million products x (2 KB value + 100 B overhead) = about 10.5 GB; x 1.5 allocator/fragmentation factor = about 16 GB.
Access is usually skewed (roughly 20% of items get 80% of reads, approximate). Cache only the hot 20%:
1 million items x 2.1 KB x 1.5 = about 3.2 GB gives most of the benefit.
```

Rules: size the cache for the **hot set**, not the whole data; model hit ratio versus size by measuring; compare the cost of cache memory with the cost of the database capacity it saves; set budgets and alerts so a design change does not silently double the bill.

## 5.12 Chaos engineering and game days

**Chaos engineering** deliberately injects failures into a system to find weaknesses before real incidents do. A **game day** is a scheduled exercise where the team rehearses a failure together.

```
 1. Define steady state    "p99 < 300 ms, error rate < 0.5%, orders/min near normal"
 2. Form a hypothesis      "if one API instance dies, users see no errors"
 3. Limit the blast radius start in staging, or 1% of production traffic; have a stop button
 4. Inject the failure     kill an instance / add 300 ms latency to a dependency / drop a zone / expire a certificate
 5. Observe                dashboards, alerts: did the steady state hold? did alerts fire? did anyone notice?
 6. Learn and fix          write down surprises; fix; repeat the experiment until it passes
```

Example experiments: kill the primary database and time the failover (is it really about 20 s, 4.11?); make a payment provider return 503 for 5 minutes (does the circuit breaker open, does the fallback work?); fill a disk; stop the cache (does the database survive the avalanche, 3.10?); drop the message broker; rotate a secret (5.13). Good practice: run during working hours with the on-call team present, announce it, have an abort condition (error rate above a threshold), record timings, and turn every finding into a ticket. A game day without follow-up fixes is theatre. Only run in production once the same experiment passes safely in staging and you have observability (5.3) good enough to see the effect.

## 5.13 Security architecture II: multi-tenancy, service-to-service auth, secrets, threat modelling

### Tenant isolation models

In a multi-tenant SaaS, many customers (tenants) share your system. Three data-isolation models:

```
Shared schema                Schema per tenant              Database per tenant
+-----------------+          +-----------------+            +--------+ +--------+ +--------+
| one database    |          | one database    |            | DB t1  | | DB t2  | | DB t3  |
| invoices        |          | schema t1       |            +--------+ +--------+ +--------+
|  tenant_id col  |          |  invoices       |
+-----------------+          | schema t2       |
                             |  invoices       |
                             +-----------------+
```

| | Shared schema (`tenant_id` column) | Schema per tenant | Database per tenant |
|---|---|---|---|
| Isolation strength | Weakest: one missed `WHERE` leaks data (mitigate with row-level security) | Medium | Strongest |
| Cost per tenant | Lowest | Low to medium | Highest |
| Tenants supported | Millions of small ones | Hundreds to a few thousand (catalog size, migrations per schema) | Tens to hundreds (connections, operations) |
| Per-tenant backup/restore | Hard | Medium | Easy |
| Schema migration | Once | Once per tenant (slow, can partially fail) | Once per tenant |
| Noisy neighbour | Highest risk | Medium | Lowest (dedicated resources) |
| Typical use | Self-serve SaaS, many small customers | Mid-size B2B | Regulated or very large customers, data residency |

Connection arithmetic: 200 tenants x a pool of 5 = 1,000 connections for database-per-tenant, versus one shared pool for the shared schema, which is why databases per tenant are usually pooled or limited to big customers. Many products use a **hybrid**: shared schema by default, dedicated databases for the largest or most regulated tenants. Whatever the model, carry the tenant id in the authenticated identity, apply it in one central place (a repository filter or row-level security policy), and test cross-tenant access explicitly.

### Service-to-service authentication

Inside your network, "internal" does not mean "trusted".

```
mTLS (mutual TLS)                                    Token exchange (on behalf of a user)
Service A ---- cert A ----> Service B                User --> Gateway: user token
          <--- cert B ----                           Gateway --> Auth server: "exchange for a token for service Orders, aud=orders, scope=read"
 both prove identity with certificates                Orders accepts only tokens whose audience is "orders"
 (issued by an internal CA, rotated automatically,    and passes a narrower token downstream
  often by a service mesh, 4B.11)
```

- **mTLS:** both sides present certificates; you learn *which service* is calling, and traffic is encrypted. Certificates are short-lived and rotated automatically.
- **Token exchange / service tokens:** the caller gets a short-lived token with a specific **audience** and **scope**, so a leaked token cannot be replayed against other services. Forward the end user's identity (not just the calling service's) when the callee must authorise by user.
- Deny by default: network policies and per-service authorisation rules (A may call B's `read` endpoints only).

### Secret rotation

Rotate secrets (database passwords, API keys, signing keys) regularly and immediately after exposure. The trick is an **overlap window** so nothing breaks:

```
day 0   old key K1 active
day 1   add K2 (both K1 and K2 accepted)          <- deploy verifiers first
day 2   switch signers/clients to K2
day 9   all clients and tokens issued with K1 have expired
day 10  remove K1
```

For database passwords use two credentials alternately (user_a, user_b). For token signing keys publish a key id (`kid`) so verifiers pick the right key. Automate it: a rotation that is manual is skipped, and a secret that never changes gets old in every laptop and log file. Never log secrets.

### Threat modelling with STRIDE: a checkout flow

STRIDE lists six threat types: **S**poofing (pretending to be someone), **T**ampering (changing data), **R**epudiation (denying an action), **I**nformation disclosure, **D**enial of service, **E**levation of privilege. Walk each element of the flow and ask: how could each apply?

```
Browser --1--> API gateway --2--> Checkout service --3--> Payment provider
                                        |4
                                        v
                                    Orders DB
```

| Element | Threat (STRIDE) | Example | Mitigation |
|---|---|---|---|
| 1 Browser to gateway | Spoofing | Stolen session token used from another device | Short-lived tokens, secure cookies, step-up auth for payment |
| 1 | Tampering | Client changes the price in the request | Never trust client prices; look up price server-side |
| 2 Gateway to service | Spoofing | A rogue internal service calls Checkout | mTLS, service tokens with audience |
| 2 | Elevation of privilege | User A changes `/orders/99` to B's order (IDOR) | Ownership check in the service (2.2) |
| 3 Payment call | Repudiation | Customer claims "I never paid" or an operator refunds without trace | Audit log of who did what, payment-provider receipts, idempotency keys |
| 3 | Information disclosure | Card data in logs | Use the provider's hosted fields, never store or log card numbers |
| 4 Database | Information disclosure | SQL injection reads other customers' data | Parameterised queries, least-privilege DB account, encryption at rest |
| Whole flow | Denial of service | Bot floods checkout | Rate limits, WAF, queue and shed load (3.7, 5.2) |

Output of a modelling session: a ranked list of threats, each with an owner, a mitigation, and a test. Repeat when the design changes.

## 5.14 Level 5 scenario

> **Scenario.** A deploy at 2pm renames the `orders.ship_to` column to `shipping_address_id`. For 4 minutes, half the requests return 500 and checkout breaks.

Root cause: a rolling deploy meant old instances (expecting the old column) and new instances (expecting the new) ran together against one schema.

Postmortem fixes:

1. Use expand-contract migrations (5.4).
2. Canary deploy plus automatic rollback on error-rate SLO breach.
3. Alert: error rate above 2% for 2 minutes pages the on-call.
4. Add API contract tests between client and server to CI.
5. Blameless postmortem: record timeline, impact, root cause, and action items with owners.

## 5.15 Level 5 exercises

**Exercise 5-1.** A service has an SLO of 99.9% monthly. A single 30-minute outage occurs. Is the error budget spent?

**Exercise 5-2.** One worker takes 20 ms per request. You want a mean latency of at most 100 ms. Using `W = S / (1 - u)`, what is the highest utilisation you can allow, and how many requests per second can that worker carry?

**Exercise 5-3.** Describe the release steps to rename `orders.ship_to` to `shipping_address_id` with zero downtime.

**Exercise 5-4.** A service handles 1,200 requests per second and each holds a database connection for 30 ms. How many connections are busy on average, and what total pool size would you configure (target 50% pool utilisation)?

**Exercise 5-5.** Name two STRIDE threats for a "reset my password by email" flow and a mitigation for each.

### Answers to Level 5 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

**5-1.** Budget is 43.8 min per month; 30 min used, 13.8 min left, so about 68% consumed. Not spent, but one more incident that size would exhaust it; freeze risky releases and prioritise reliability.

**5-2.** 100 = 20 / (1 - u) gives 1 - u = 0.2, so u = 80%. Throughput = u / S = 0.8 / 0.020 = 40 requests per second. In practice choose lower (about 60 to 70%) so spikes do not hit the wall (5.9), and remember p99 is about 4.6 x the mean in this model.

**5-3.** (1) Expand: add `shipping_address_id` (nullable). (2) Deploy code that writes both columns and still reads the old one. (3) Backfill old rows in batches. (4) Deploy code that reads the new column, still writing both. (5) Stop writing the old column. (6) Contract: drop `ship_to` in a later release. Never rename in one step (5.4).

**5-4.** Little's law: 1,200 x 0.030 = 36 busy connections on average. At 50% target utilisation the pool is about 72 in total across all instances (for example 6 instances x 12). Check that the database can actually run 72 active sessions; if not, add a pooler and reduce work per request.

**5-5.** Spoofing/elevation: an attacker guesses or intercepts the reset token. Mitigation: long random single-use token, short expiry (for example 15 minutes), stored hashed. Information disclosure: the response reveals whether an email exists. Mitigation: always answer "if the address exists, we sent an email". Denial of service: mass reset requests flood a victim's inbox. Mitigation: rate limits per account and per IP. Repudiation: log reset events.

</details> |

---

# Level 6: Case studies and the interview method

| Section | Topic |
|---|---|
| 6.1 | The six-step method |
| 6.2 to 6.5 | Short case studies: URL shortener, notifications, scaling a shop, real-time tracking |
| 6.6 | Worked end to end: ticket booking |
| 6.7 | Worked end to end: social feed (fan-out on write vs read, celebrities) |
| 6.8 to 6.9 | Trade-off cheat sheet, common mistakes |
| 6.10 | Final exercises and answers |
| 6.11 to 6.12 | Glossary, further study |

## 6.1 A repeatable method (use it every time)

1. **Clarify requirements** (5 min): functional, non-functional, out of scope. Ask about scale, read/write ratio, consistency needs, latency targets.
2. **Estimate** (3 min): users, RPS, storage, bandwidth.
3. **API and data model** (5 min): main endpoints and entities.
4. **High-level design** (10 min): boxes and arrows, end to end.
5. **Deep dive** (15 min): the bottleneck or the interesting component.
6. **Trade-offs, failure modes, evolution** (5 min): what breaks, how to monitor, what you would build next.

Say trade-offs aloud: "I chose X over Y because Z; if requirement W changes I would switch."

## 6.2 Case study A: URL shortener

**Requirements.** Create short links, redirect fast. 100M new links/month, 100:1 read:write, links live 5 years.

**Estimate.**

```
writes: 100M / 30 / 86,400  = ~40 writes/s
reads : 40 x 100            = ~4,000 reads/s (peak maybe 20,000)
storage: 100M x 12 x 5 yrs  = 6 billion links x ~500 B = ~3 TB
```

**Key design question: generating the short code.**

- Hash the URL, take 7 chars: collisions need handling.
- **Counter + base62 encoding:** 62^7 = 3.5 trillion codes. Use a distributed ID generator (ranges leased to each app server so there is no per-request coordination).
- Random + uniqueness check: simple but retries.

**Architecture.**

```
Client --> CDN/Edge --> LB --> Redirect service --> Redis (code -> URL)  (cache-aside, 99% hit)
                                      |  |                  | miss
                                      |  |                  v
                                      |  +-------------> DB (code PK, key-value / sharded by code)
                                      |
                                      +--(async) click events --> Kafka --> analytics store

Create API --> ID generator --> DB write
```

**Decisions.** 301 (permanent, cacheable, loses analytics) vs 302 (temporary, every click hits you). Read-heavy, so cache and replicate. Shard by hash of code. Analytics via an async queue so redirects stay fast. Abuse: rate limit creation, scan for malicious URLs.

## 6.3 Case study B: notification system

**Requirements.** Email, push, and SMS notifications from many services. Millions per day, respect user preferences, no duplicates, retry on failure, rate limit per provider.

```
Producers (Order service, Billing...) --> [ Notification API ] --> validates, checks prefs
                                                  |
                                                  v
                              [ Topic: notifications ] --partition by userId-->
                       +-----------+--------------+-------------+
                       | Email Q   |   Push Q     |    SMS Q    |
                       +-----+-----+------+-------+------+------+
                             v            v              v
                        Email workers  Push workers  SMS workers --> Provider (SES/FCM/Twilio)
                             |                                           |
                       retry w/ backoff, DLQ                       delivery receipts --> status store
```

Deep dive points:

- **Idempotency:** a `notificationId` and a dedup table, so queue redeliveries and worker retries do not double-send.
- **Priority:** OTPs on a high-priority queue, marketing on a low one (separate queues = bulkheads).
- **Rate limiting:** respect provider quotas with a token bucket per provider.
- **Templates and localisation:** stored separately from code.
- **User preferences and quiet hours:** checked before enqueueing.
- **Failure:** provider down leads to a circuit breaker, then failover to a secondary provider.

## 6.4 Case study C: scaling a small e-commerce shop from 50 users to 5 million

A staged evolution. Never build stage 5 on day 1.

| Stage | Users | Architecture | What changes |
|---|---|---|---|
| 1 | up to 1k | One API + one PostgreSQL | Indexes, pagination, good queries |
| 2 | up to 20k | 2-3 API instances behind an LB, CDN for the frontend and product images, Redis cache | Stateless API, shared cache, connection pool limits |
| 3 | up to 200k | Read replica(s), background worker, queue for receipts/reports, table partitioning | Async work, report queries off the primary |
| 4 | up to 2M | Separate catalogue, order and payment modules, CQRS read models, search engine, autoscaling, observability stack | Product search and sales dashboards decoupled from OLTP |
| 5 | 5M+ | Sharding by customer or region, multi-region, extracted services where justified, event bus | Org and operational complexity grows too |

```
Stage 1            Stage 2                    Stage 3
[API]--[DB]        CDN                         CDN
                   LB--[API x3]--[Redis]       LB--[API x6]--[Redis]
                        |                           |   \--> [Queue]--[Workers]
                      [DB]                       [Primary]--repl-->[Replica]
```

Each upgrade is triggered by a **measured** bottleneck, not a guess.

## 6.5 Case study D: real-time ride tracking (WebSockets)

**Requirement.** In a ride-sharing app, when the driver's position changes or the ride status changes, the rider's open screen updates without refresh.

Options: **polling** (simple, wasteful), **long polling**, **Server-Sent Events** (one-way, simple, works over HTTP), **WebSockets** (two-way). Libraries such as Socket.IO or SignalR wrap these with fallbacks.

Scaling problem: connections are **stateful**. With 3 API instances, the rider's socket is on instance B but the event is raised on instance A. Solution: a **backplane** (Redis pub/sub) so every instance hears the event and forwards it to its own connected sockets.

```
Instance A (handles update) --publish--> Redis pub/sub --fan-out--> Instance B (holds rider's socket) --> app
```

Also: reconnect logic, auth on the socket, and per-connection memory limits (each socket costs memory, so one node typically holds tens to hundreds of thousands of connections depending on memory and tuning, not millions).

## 6.6 Case study E (worked end to end): ticket booking

Applying the 6.1 method in full. The scenario: a platform sells tickets for concerts and sports. A stadium event has **60,000 seats** and the on-sale starts at 10:00.

### Step 1: requirements

- **Functional:** browse events; see a seat map with live availability; select seats; hold them for 10 minutes; pay; receive tickets; cancel and refund within rules.
- **Non-functional:** a seat is **never sold twice** (strong consistency for seat state); browsing stays available even when booking is overloaded; handle a spike of **600,000 users** in the first 10 minutes for 60,000 seats (10x oversubscribed); p99 under 500 ms for seat selection; fairness (no queue jumping by bots).
- **Out of scope:** resale marketplace, dynamic pricing.

### Step 2: estimates (back of envelope)

```
Normal day: 20 million tickets/year / 365 = ~55,000 tickets/day = under 1 ticket/second. Trivial.
The spike is the design problem:
  600,000 users x about 30 requests each in 10 minutes = 18,000,000 requests / 600 s = 30,000 requests/s (mostly seat-map reads)
  Hold attempts: about 5 attempts per seat finally held = 60,000 x 5 = 300,000 over 10 min = 500/s
  Purchases: 60,000 over about 20 minutes = 50/s
Seat map payload: a JSON with every seat is ~200 KB: 30,000/s x 0.2 MB = 6 GB/s (48 Gbit/s)  <- impossible to serve from origin
Availability as a bitmap: 60,000 seats x 1 bit = 7.5 KB: 30,000/s x 7.5 KB = ~225 MB/s  <- fine via CDN/cache
Storage: 20 million tickets/year x 1 KB = ~20 GB/year. Tiny.
```

Conclusions from the numbers: reads dominate by about 60:1 over hold attempts (30,000 vs 500 per second), so cache aggressively; writes are modest (500/s) so **one primary per event is enough**; the danger is the instantaneous stampede, so protect the database with a waiting room.

### Step 3: API

```
GET  /events/{id}                         static details (CDN, long cache)
GET  /events/{id}/availability            bitmap or compact list of free seats (cached 1-2 s, 3.9)
POST /events/{id}/holds   {seatIds:[...]} -> 201 {holdId, expiresAt}   or 409 {unavailable:[...]}
POST /orders  {holdId}    Idempotency-Key -> 202 {orderId, status:"PENDING"}   (3.8)
GET  /orders/{id}                         poll status; or push via SSE
POST /hooks/payments                      provider webhook (3.11)
```

### Step 4: data model

```
seats(event_id, seat_id, section, price_cents, status {available|held|sold}, hold_id, hold_expires_at)   PK (event_id, seat_id)
holds(hold_id, event_id, user_id, expires_at)
orders(order_id, user_id, event_id, hold_id, status {pending|paid|failed|refunded}, amount_cents, idempotency_key UNIQUE)
order_items(order_id, seat_id)
outbox(id, type, payload, created_at, sent)             (4.13)
```

Shard key: `event_id` (everything about an event stays in one shard, so a booking never crosses shards; 4B.4). A mega-event may get a dedicated shard (noisy-neighbour isolation).

### Step 5: high-level design

```
Users --> CDN (event pages, static, seat bitmap cached 1 s)
   |
   +--> Waiting room (virtual queue: admits N users/min, gives each a signed pass)
            |
            v
      API gateway (auth, rate limit per user/IP) --> Booking service --> Seat DB primary (+ sync replica)
                                                         |   ^                (source of truth)
                                                         |   +-- Redis: availability bitmap, hold gate
                                                         v
                                                  Order/Payment service --> Payment provider
                                                         |  ^                     |
                                                  outbox |  +-- webhook ---------+
                                                         v
                                              Broker --> email / ticket-PDF workers
```

### Step 6: deep dive: holding seats without overselling

Holding several seats must be **all or nothing**. Use one conditional statement, check rows affected, sort seat ids to avoid deadlocks:

```
BEGIN;
UPDATE seats
   SET status = 'held', hold_id = :h, hold_expires_at = now() + interval '10 minutes'
 WHERE event_id = :e AND seat_id IN (:ids)                    -- ids sorted ascending
   AND (status = 'available' OR (status = 'held' AND hold_expires_at < now()));
-- rows affected must equal the number of requested seats, else ROLLBACK and return 409
COMMIT;
```

This is the atomic conditional update of 4.12, extended with expiry. Payment flow: when the user pays, extend the hold briefly (`paying` state) so a slow card does not lose the seat; on success, mark seats `sold` and the order `paid` **in one transaction** that also writes the outbox row. A sweeper (or the `hold_expires_at < now()` condition) frees expired holds, so no cleanup is needed for correctness. The waiting room admits users at a rate the booking path can serve: if one booking transaction takes about 20 ms and the database handles about 500 holds/s comfortably, admitting 2,000 users per minute is very safe, and the other 598,000 wait with a cheap static page rather than hammering the database.

### Step 7: failure modes

| Failure | Effect | Handling |
|---|---|---|
| Cached availability says "free", seat was just taken | User clicks a taken seat | The DB statement affects 0 rows, return 409 with fresh availability |
| Payment succeeds after the hold expired | Customer paid, seat maybe gone | Mark the hold `paying` before calling the provider; if lost anyway, refund automatically (compensation, 4.13) |
| User double-clicks "Pay" or the network retries | Duplicate order | `Idempotency-Key` unique on orders |
| Payment provider down | Orders stuck pending | Circuit breaker (5.2), keep holds extended, queue and retry, show "processing" |
| Primary dies mid-sale | Writes stop for about 20 s (4.11) | Sync replica so no sold seat is lost (RPO 0); clients retry with idempotency keys |
| Bots grab all seats | Unfair | Waiting room, per-user seat limit, CAPTCHA, rate limit (3.7) |
| Webhook lost or duplicated | Order stuck or double processed | Reconciliation job against the provider; dedupe on event id |

### Step 8: evolution

v1: one PostgreSQL, a single API, no cache (fine below a few hundred concurrent buyers). v2: CDN plus availability cache plus waiting room. v3: shard by event, dedicated shard for mega-events. v4: multi-region read replicas for browsing; each event's writes stay in one home region (4B.6) to avoid conflicts. v5: resale, dynamic pricing, search (CDC, 4.14).

**Exercise 6-6** and **6-7** (below) practise this method.

## 6.7 Case study F (worked end to end): social feed

The scenario: a short-post social network with 100 million daily active users (DAU).

### Step 1: requirements

Functional: post (text plus media), follow/unfollow, a home feed of posts from people you follow (newest first to start), like and comment. Non-functional: feed loads in under 300 ms; a new post appears in followers' feeds within a few seconds (eventual consistency is fine, 4.3); highly available; handle celebrities (tens of millions of followers).

### Step 2: estimates

```
Posts:    100M DAU x 0.5 posts/day = 50M posts/day  / 86,400 = ~580 posts/s average (peak 3x = ~1,700/s)
Feed reads: 100M DAU x 10 opens/day = 1 billion/day / 86,400 = ~11,600 reads/s average (peak ~35,000/s)    read:write ~ 20:1
Graph:    average 200 followers per user
Storage:  50M posts/day x 1 KB (text + metadata) = 50 GB/day = ~18 TB/year (media goes to object storage and a CDN)
Feed cache: keep the latest 800 post ids per active user: 800 x 8 bytes = 6.4 KB; x 100M users = 640 GB in memory
            (about 10 nodes of 64 GB, doubled for replicas; sharded by user id)
```

### Step 3: fan-out on write vs on read

```
FAN-OUT ON WRITE (push)                           FAN-OUT ON READ (pull)
post --> store --> for each follower:             post --> store only
         insert post id into follower's feed list
read feed = read ONE precomputed list             read feed = look up each followee's recent posts, merge, sort
```

| | Push (on write) | Pull (on read) |
|---|---|---|
| Write cost per post | 200 inserts (avg followers) | 1 insert |
| Read cost per feed open | 1 list read (fast, about 1 ms from cache) | ~200 lookups and a merge |
| Total per day (numbers above) | 50M posts x 200 = **10 billion feed inserts/day** (about 115,700/s) | 1 billion reads x 200 = **200 billion lookups/day** (about 2.3 million/s) |
| Feed freshness | Near real-time once fan-out finishes | Always fresh |
| Wasted work | Inserts into feeds of users who never open the app | None |
| Weak point | **Celebrities**: one post means millions of inserts | Slow reads, hard to meet 300 ms |

Push moves cost from 2.3 million lookups/s to 115,700 inserts/s: about 20x less work in total, because reads are far more frequent than posts.

**The celebrity problem.** A user with 50 million followers who posts once triggers 50 million inserts. At 100,000 inserts/s of fan-out capacity that is 500 s (over 8 minutes) of delay and queue pressure for everyone else's fan-out. Fix: **hybrid**. Use push for ordinary users (say under 100,000 followers); do **not** fan out celebrity posts. At read time, the feed service takes the precomputed list and merges the recent posts of the few celebrities the viewer follows (average maybe 5, each a hot cached key that is the same for all viewers, so it is cheap).

### Step 4: API and data model

```
POST /posts {text, mediaIds}            -> 201 {postId}
GET  /feed?cursor=<postId>&limit=20     -> {items:[...], nextCursor}       (keyset/cursor pagination, 2.3)
POST /users/{id}/follow  /  DELETE

posts(post_id [time-sortable id, 4B.12], author_id, body, created_at)             sharded by author_id
follows(follower_id, followee_id)  +  reverse index (followee_id, follower_id)    two copies: who do I follow / who follows me
feed:{user_id}  -> sorted list of (post_id)   (Redis sorted set, trimmed to the latest 800)
```

### Step 5: high-level design

```
Write path:
 client --> API --> Post service --> posts DB --> event "PostCreated" (outbox, 4.13)
                                                       |
                                                       v
                                              [ fan-out queue ]  partition by author_id
                                                       |
                                          Fan-out workers: get followers (batches of 1,000),
                                          skip if author is a celebrity, ZADD post_id into each follower's feed

Read path:
 client --> API --> Feed service --> feed cache (precomputed ids)
                                 +-> celebrity posts cache (merge by time)
                                 +-> post cache / posts DB (hydrate ids into full posts)
                                 --> JSON page + nextCursor
```

### Step 6: failure modes and trade-offs

| Issue | Handling |
|---|---|
| Fan-out backlog (queue lag grows) | Monitor lag by age (3.12); add workers; prioritise active users' feeds first |
| Feed cache node lost | Rebuild a user's list on demand by pulling from followees (the "pull" path is the fallback), then cache it |
| User deletes a post or blocks someone | Filter at read time (a tombstone check), clean feeds lazily |
| Duplicate fan-out delivery | `ZADD` of the same id is idempotent (a set) |
| Follow graph hot key (celebrity) | Cache the celebrity's recent posts; shard the follower list into chunks |
| Ranking added later | Fetch more candidates (say 800 ids), score, trim; keeps the architecture, changes the read path |

Trade-offs to say aloud: eventual consistency of feeds (4.3) for latency; storage and write amplification for fast reads; a hybrid for the celebrity tail.

### Step 7: evolution

v1: one PostgreSQL with `follows` and `posts`, pull on read (fine for thousands of users). v2: cache per-user feeds. v3: queue-based fan-out workers. v4: shard by user id, hybrid celebrity handling. v5: ML ranking, notifications, multi-region.

## 6.8 Trade-off cheat sheet

| Decision | Choose A when... | Choose B when... |
|---|---|---|
| SQL vs NoSQL | Relations, transactions, ad-hoc queries (A) | Massive scale on simple access patterns, flexible schema (B) |
| Cache vs always-fresh | Read-heavy, tolerates staleness (A) | Money/permissions/correctness-critical (B) |
| Sync vs async | The caller needs the result now (A) | Work can finish later, spikes, flaky dependencies (B) |
| Monolith vs services | Small team, unclear boundaries (A) | Many teams, divergent scaling (B) |
| Strong vs eventual consistency | Money, inventory, auth (A) | Feeds, counters, analytics (B) |
| Push vs pull | Low latency needed, so push (A) | Simplicity, consumer-paced, so pull (B) |
| Normalise vs denormalise | Write-heavy, integrity matters, so normalise (A) | Read-heavy, joins too costly, so denormalise (B) |
| Build vs buy | Core differentiator, so build (A) | Commodity (auth, email, search), so buy (B) |

## 6.9 Common mistakes

1. Designing for 100x scale you do not have.
2. Ignoring the failure path ("what if the queue is down?").
3. Treating the cache as the source of truth.
4. Caching without an invalidation story.
5. No pagination, no limits, no timeouts.
6. Distributed transactions without sagas or outbox.
7. Microservices sharing one database (distributed monolith).
8. No observability, so you cannot tell whether a change helped.
9. Hiding trade-offs: every choice has a price, so say it.
10. Skipping the numbers.

## 6.10 Final exercises (design on paper)

**Exercise 6-1. Design a rate limiter** used by 20 API instances. Choose an algorithm, say where the counters live, and say what happens when Redis is down (fail open or fail closed, and why).

**Exercise 6-2. Design the audit log** ("who changed what, when") for an e-commerce back office: schema, write path (sync vs outbox), retention, and how a support agent searches it.

**Exercise 6-3. Design file attachments** on support tickets (up to 20 MB). Where are the files stored? Pre-signed upload URLs? Virus scanning? Cleanup of orphaned files?

**Exercise 6-4. Design a weekly digest email** for 100,000 subscribers. Cover scheduling, fan-out, retries, and avoiding the 9:00 am thundering herd.

**Exercise 6-5. Zero-downtime change:** split `customers.full_name` into `first_name` and `last_name` with no downtime. List each release step.

**Exercise 6-6. Ticket booking numbers.** A theatre event has 2,000 seats and 40,000 users arrive in the first 5 minutes, each making about 20 requests. Compute the request rate, decide whether one primary database is enough, and say what you put in front of it.

**Exercise 6-7. Feed threshold.** In the social feed (6.7), average followers are 200 and 1 in 100,000 users has more than 1 million followers. A user with 2 million followers posts 4 times a day. Compare the daily fan-out inserts under pure push with the extra read-time work under the hybrid approach, and say where you would set the "celebrity" threshold.

**Exercise 6-8. Choose and justify.** For each, pick push or pull: (a) a chat message to an online user, (b) a monthly bank statement, (c) a stock price shown to 1 million watchers.

### Answers to Level 6 exercises

<details>
<summary>Open the answers (try the exercises first)</summary>

These are design prompts, so the answers are sketches; yours may differ if you justify the trade-offs.

**6-1.** Token bucket (allows controlled bursts, cheap to compute) with counters in Redis, keyed by user or API key; use an atomic script (read, refill, spend) so 20 instances do not race. If Redis is down: **fail open** for ordinary endpoints (better to serve than to block everyone, with a small per-instance local fallback limiter), **fail closed** for abuse-sensitive ones such as login or payment, where uncontrolled traffic is worse than an error.

**6-2.** Append-only table `audit(id, at, actor_id, action, entity_type, entity_id, before_json, after_json, request_id)`, indexed by `(entity_type, entity_id, at)` and by `actor_id, at`. Write path: if the audit record must never be lost, write it in the **same transaction** as the change (or via the outbox so it is guaranteed); asynchronous logging risks losing events. Retention by policy (for example 7 years), partitioned by month and archived to cheap storage. Search: indexed filters in the database for recent data, a search index fed by CDC for free text.

**6-3.** Files in object storage, not the database; the client uploads directly with a short-lived **pre-signed URL** (the API only authorises and records metadata); a scanner service reads the object after upload and marks it `clean` or `quarantined` (downloads only if clean); a metadata row in `PENDING` state is deleted with its object by a sweeper if never confirmed (orphan cleanup); enforce size and type limits server-side and serve downloads through signed URLs.

**6-4.** A scheduler enqueues one job per subscriber (or per batch of 500) rather than looping in one process; workers send with a provider rate limit (token bucket) and retries with backoff to a DLQ; mark progress with an idempotency key (digest id, subscriber id) so a restart does not double-send. Avoid the 9:00 herd by spreading sends over a window (for example 8:30 to 10:30) with random jitter or by time zone; 100,000 emails over 2 hours is about 14 per second.

**6-5.** (1) Add `first_name` and `last_name` (nullable). (2) Deploy code that writes all three columns and still reads `full_name`. (3) Backfill by splitting existing names in batches (and review awkward names). (4) Deploy code that reads the new columns, still writing `full_name`. (5) Stop writing `full_name`. (6) Drop `full_name` in a later release (5.4).

**6-6.** 40,000 x 20 = 800,000 requests in 300 s = about 2,700 requests per second, mostly reads. Seat state writes are far fewer (at most 2,000 successful holds plus retries, perhaps a few thousand over 5 minutes, under 20 per second), so one primary is enough. Put a CDN or cache for event pages and availability (1 to 2 second TTL) in front, and a waiting room if the arrival burst is sharper than the average suggests; use the atomic conditional hold update for correctness.

**6-7.** Pure push: 2,000,000 followers x 4 posts = 8,000,000 inserts per day for this one user (about 93 per second, though bursty: each post is 2 million inserts at once, which at 100,000 per second takes 20 seconds of fan-out capacity). Hybrid: no inserts; each follower's feed read does one extra cached lookup for this author (a hot key). If followers open the app 10 times a day, that is 20 million cheap cache reads per day, versus 8 million inserts, but the cache reads are served from one tiny hot key. Set the threshold where one post's fan-out becomes noticeable against your fan-out capacity, for example 100,000 followers (one post then takes about 1 second of fan-out); tune from monitoring.

**6-8.** (a) Push over a persistent connection (low latency, the recipient is connected). (b) Pull or scheduled batch: generated on a schedule and fetched or emailed; nobody needs sub-second delivery. (c) Push through a fan-out (pub/sub or SSE) with throttling or batching, because 1 million pollers would hammer the origin; a CDN or edge cache can distribute updates.

</details>

## 6.11 Glossary

| Term | Meaning |
|---|---|
| Latency / throughput | Time per request / requests per second |
| p50 / p95 / p99 | Percentile latencies (99% of requests are faster than p99) |
| SPOF | Single point of failure |
| Idempotent | Repeating has the same effect as once |
| Back-pressure / load shedding | Slowing (or rejecting) the producer when the consumer cannot keep up / dropping excess work to protect the core (4B.12) |
| Sharding | Splitting data across databases by key |
| Replication lag | How far a replica trails the primary |
| Eventual consistency | Replicas converge given time without writes |
| Saga | A chain of local transactions with compensations |
| Outbox | Writing events in the same transaction as the data |
| CQRS | Separate write and read models |
| CDN | Edge cache for static content |
| TTL | Time to live: how long a cached item may be reused. Applies to cache entries, to DNS records (how long resolvers may cache a lookup before asking again), and to idempotency keys or sessions that expire |
| DLQ | Dead-letter queue: where undeliverable messages go |
| RPO / RTO | Acceptable data loss / acceptable downtime |
| SLI / SLO / SLA | Measurement / target / contract |
| Blue-green / canary | Safe deployment strategies |
| Noisy neighbour | One tenant degrading others on shared resources |
| ACID | Atomicity, Consistency, Isolation, Durability: transaction guarantees |
| BASE | Basically available, soft state, eventual consistency |
| WAL / fsync | Write-ahead log / flush bytes to the physical device |
| MVCC | Multi-version concurrency control: readers see snapshots |
| Write skew | Concurrent transactions write different rows and break a shared rule |
| CAP / PACELC | Partition: choose C or A; else choose latency or consistency |
| Linearizability | Behaves like one copy, real-time order (single object) |
| Serializability | Transactions behave as if run one at a time (multi-object) |
| Quorum (R+W>N) | Read and write sets overlap so reads see the latest write |
| Lamport / vector clock | Logical clocks for ordering; vectors also detect concurrency |
| HLC / TrueTime | Hybrid logical clock / Spanner's bounded-uncertainty clock |
| Consistent hashing / vnode | Ring placement that moves about K/N keys when a node is added or removed (K keys, N the node count after the change) / many ring points per node |
| Hot key | One key receiving disproportionate traffic |
| Logical shard | A numbered bucket of the key space (`hash(key) % L`); the unit that is moved between servers (4B.4.1) |
| Physical shard / server | A machine or replica set that stores one or more logical shards |
| Shard map (directory) | Table from logical shard to server; strongly consistent, cached by routers |
| Over-sharding (pre-sharding) | Creating many more logical shards than servers so scaling moves whole shards and never rehashes keys |
| Hash slot | Redis Cluster's logical shard: 16,384 slots, `slot = CRC16(key) mod 16384`, each assigned to a node |
| Local vs global index | Per-shard index / index spanning all shards |
| 2PC / 3PC | Two/three-phase atomic commit protocols |
| LWW / CRDT | Last-write-wins / conflict-free replicated data type |
| Split brain / fencing token | Two leaders at once / growing number that rejects stale holders |
| Raft / Paxos | Consensus algorithms for agreeing on a replicated log |
| Lease | Lock with an expiry |
| Gossip / phi-accrual | Random peer information spreading / adaptive failure detector |
| LSM tree / B-tree | Write-optimised (append, compact) / read-optimised (in-place pages) index |
| Bloom filter | Set test with false positives, no false negatives |
| HyperLogLog / count-min sketch | Approximate distinct count / approximate frequency count |
| Merkle tree | Hash tree for efficient comparison of data |
| OLTP / OLAP | Transactional workload / analytical workload |
| Lambda / kappa | Batch plus speed layers / single replayable stream path |
| Partition / offset / consumer group | Log shard / record position / readers sharing a stream |
| Partition (three meanings) | **Network partition**: nodes cannot talk to each other (the P in CAP). **Table or data partition**: a table or dataset split into pieces, within one database (native partitioning) or across servers (sharding). **Log partition** (Kafka-style): one ordered shard of a topic |
| Consistency (two meanings) | **ACID consistency**: a transaction leaves the database satisfying its declared rules (constraints). **CAP consistency**: linearizability, every read sees the latest completed write. Also used loosely for "replicas agree" (eventual vs strong) |
| JWT | JSON Web Token: a signed (not encrypted) token carrying claims such as user id and expiry (2.2) |
| IDOR | Insecure direct object reference: changing an id in a request to reach someone else's data because ownership is not checked |
| CORS | Browser rule controlling whether a page may read responses from another origin (2.6) |
| DTO | Data transfer object: the shape sent over the wire, separate from the database entity |
| N+1 | One query for a list plus one extra query per row; fixed by joins, eager loading or batching |
| Cache stampede / avalanche | One hot key expiring and being recomputed by many requests at once (3.3, 4B.12) / many keys expiring together (3.10) |
| CDC | Change data capture: streaming a database's changes to other systems (4.14) |
| BFF | Backend for Frontend: a thin API tailored to one client type |
| Service mesh | Sidecar proxies plus a control plane handling mTLS, retries and telemetry for service-to-service traffic |
| Circuit breaker | Stops calling a failing dependency for a while; states CLOSED, OPEN, HALF-OPEN (5.2) |
| Bulkhead | Separate resource pools so one failing part cannot starve the rest |
| Error budget | 100% minus the SLO: the amount of unreliability you may spend (5.1) |
| Event sourcing | Storing the sequence of events as the source of truth; state is a replay (4.8) |
| Tombstone | A delete marker kept so replicas and consumers learn about a deletion |
| Anti-entropy | Background comparison and repair of replicas (for example with Merkle trees) |
| STONITH | "Shoot the other node in the head": forcibly powering off a suspected old leader so it cannot corrupt data |
| Idempotency key | A client-chosen unique key that lets the server recognise and ignore a repeated request (3.8) |
| Soft delete | Marking a row deleted (flag or timestamp) instead of removing it |
| ETag / 304 | Version tag of a response / "not modified" reply to a conditional request (3.9) |
| PKCE | Proof Key for Code Exchange: protects the OAuth authorization code flow for public clients (2.9) |
| Visibility timeout / poison message | How long a received message is hidden from other consumers / a message that always fails and must be dead-lettered (3.12) |
| Inbox pattern | Consumer records processed message ids in the same transaction as its changes, to dedupe (3.12) |
| Little's law | Requests in the system = arrival rate x time in system (5.10) |
| Amdahl / USL | Speed-up limited by the serial fraction / scalability model adding contention and coherency costs (5.9) |
| Erasure coding | Store k data chunks plus m parity chunks; any k rebuild the data, for example 10+4 = 1.4x overhead (4B.10) |
| STRIDE / mTLS | Threat categories (Spoofing, Tampering, Repudiation, Information disclosure, Denial of service, Elevation of privilege) / mutual TLS between services (5.13) |
| Fan-out on write / on read | Precompute each follower's feed at post time / assemble at read time (6.7) |
| Game day | A rehearsed failure exercise (5.12) |
| Log compaction | Keep only the latest record per key |
| Snowflake id / UUID v7 | Time-ordered unique id schemes |
| Thundering herd | Many clients acting simultaneously |
| Hedged request | Duplicate request to cut tail latency |
| Cell-based architecture | Independent full-stack slices limiting blast radius |
| Strangler fig | Gradual replacement of a legacy system behind a facade |

## 6.12 Further study order

1. This guide, then the companion database design guide.
2. Read: *Designing Data-Intensive Applications* (Kleppmann), the single best book on this topic.
3. Practise: pick 3 systems you use daily (WhatsApp, Uber, YouTube) and run the 6-step method on each.
4. Build: make a small practice shop API, then add a Redis cache and a background worker to it as a lab, measuring with a load-testing tool before and after.
5. Review: the AWS Well-Architected and Google SRE book chapters on SLOs and postmortems.
