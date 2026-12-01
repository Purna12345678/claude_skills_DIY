# Backend Learning Roadmap

Last updated: 2026-11-24.

A map of the topics worth learning to become a strong backend engineer, ordered so that each layer supports the next. It is not tied to this project's guides: it is a general curriculum, with a "practice on this project" exercise for many topics so the learning sticks (the project is a small ASP.NET Core and PostgreSQL system, which is a good lab).

**How to use it**
- Pick the **next 2-3 topics** from the earliest area where you feel unsure. Do not try to cover everything at once; breadth comes over years.
- For every topic use the same loop: **read the idea, build a small thing, measure or break it, write a short note** about what you learned.
- Depth beats coverage: knowing one database, one language and one framework really well transfers to all others.
- Resource names marked ✔ were confirmed to exist while preparing this document (links given); the rest are well-known titles to look up yourself. Check dates and editions, because technology moves quickly.

## Contents
1. [How to prioritise](#1-how-to-prioritise)
2. [Foundations](#2-foundations)
3. [Programming craft and C# / .NET depth](#3-programming-craft-and-c--net-depth)
4. [Databases](#4-databases)
5. [APIs and protocols](#5-apis-and-protocols)
6. [Security](#6-security)
7. [Architecture and design](#7-architecture-and-design)
8. [Distributed systems](#8-distributed-systems)
9. [Reliability, operations and cloud](#9-reliability-operations-and-cloud)
10. [Performance engineering](#10-performance-engineering)
11. [Testing and quality](#11-testing-and-quality)
12. [Data, search and messaging technologies](#12-data-search-and-messaging-technologies)
13. [Privacy, compliance and ethics](#13-privacy-compliance-and-ethics)
14. [Professional skills](#14-professional-skills)
15. [Adjacent skills worth a little time](#15-adjacent-skills-worth-a-little-time)
16. [A 24-month study plan](#16-a-24-month-study-plan)
17. [Practice projects](#17-practice-projects)
18. [Resources](#18-resources)
19. [Self-assessment questions](#19-self-assessment-questions)

---

## 1. How to prioritise

| If you want to... | Learn first |
|---|---|
| Stop writing bugs in your own features | Testing, SQL and transactions, HTTP, error handling, debugging |
| Become trusted with production systems | Observability, Linux basics, deployment, databases in operation, incident handling |
| Build secure systems | HTTP and TLS, authentication, the OWASP lists, cryptography basics |
| Handle growth | Indexes and query plans, caching, queues, concurrency, load testing |
| Design larger systems | Architecture styles, domain-driven design, distributed-systems basics, data modelling |
| Move into senior roles | All of the above plus writing, estimating, reviewing and teaching |

Rule: **learn the thing that currently limits you**, then the thing that will limit you in six months.

---

## 2. Foundations

### 2.1 How the web works (HTTP, TCP, TLS, DNS)
- **Learn:** the request/response cycle; methods, status codes, headers, cookies, content negotiation; HTTP/1.1 versus HTTP/2 versus HTTP/3 (multiplexing, QUIC); TCP handshake, slow start, keep-alive; TLS handshake, certificates, certificate chains, HSTS; DNS (records, TTL, caching, failure modes); proxies, load balancers, CDNs; CORS and the same-origin policy; caching headers (`Cache-Control`, `ETag`, `Vary`).
- **Why it helps:** most "mysterious" production problems (timeouts, CORS errors, slow first request, stale responses) are protocol problems.
- **Practice:** use browser developer tools and `curl -v` to follow one request from the front end to the API; break CORS on purpose and explain each header; inspect your API's response headers and fix one.

### 2.2 Operating systems and Linux
- **Learn:** processes, threads, scheduling; memory (virtual memory, paging, stack versus heap); file descriptors and sockets; signals; permissions; the shell, pipes, `grep`, `awk`, `sed`, `jq`, `curl`, `ss`, `top`, `journalctl`; environment variables; cron; basic networking tools (`ping`, `dig`, `traceroute`, `tcpdump`).
- **Why it helps:** servers run Linux; incidents are debugged in a shell.
- **Practice:** run your API and PostgreSQL in a Linux container; find which process holds a port; read the API's memory and CPU with `top`.

### 2.3 Computer science essentials
- **Learn:** complexity (Big-O) and how it shows up in queries and loops; hash tables, trees (B-trees especially), heaps, queues, graphs; sorting and searching; string handling and Unicode; bit basics; recursion; concurrency basics (race, deadlock, atomicity); caching theory (LRU); probability for reasoning about failures and sampling.
- **Why it helps:** you will choose indexes, data structures and algorithms constantly; B-tree knowledge explains why indexes work.
- **Practice:** implement an LRU cache and a simple B-tree search; predict, then check, how a query's time changes as rows grow.

### 2.4 Tools every day
- **Git** (branching, rebase, bisect, reflog, resolving conflicts, writing good commits and pull requests), the command line, an IDE debugger (breakpoints, conditional breakpoints, watch, stepping), a terminal multiplexer, package managers, reading logs, using a REST client.
- **Practice:** find a regression with `git bisect`; debug a failing request by stepping through the controller, service and repository.

---

## 3. Programming craft and C# / .NET depth

### 3.1 Clean, readable code
- **Learn:** naming, small functions, cohesion and coupling, SOLID as guidance (not law), DRY versus premature abstraction, immutability, null handling, error-handling strategies (exceptions versus results), comments that explain why, refactoring in small safe steps, code smells, reading other people's code.
- **Practice:** refactor one duplicated rule in this project (for example the "employee exists and is active" check) behind tests.

### 3.2 C# language depth
- **Learn:** value versus reference types, `struct`, `record`, `readonly`; generics and constraints; delegates, events, lambdas; LINQ (deferred execution, `IEnumerable` versus `IQueryable`, expression trees); pattern matching; nullable reference types; `Span<T>` and `Memory<T>`; `IDisposable` and `using`; extension methods; attributes and reflection; source generators; collection expressions and primary constructors (recent C#); exceptions and `when` filters.
- **Practice:** write a LINQ query, then print the SQL EF Core generates and explain the difference between `Where` before and after `ToList()`.

### 3.3 Async, threading and memory
- **Learn:** `async`/`await` and state machines; `Task` versus `ValueTask`; the synchronisation context; cancellation tokens; `ConfigureAwait`; thread pool and starvation; `Task.WhenAll`, `Parallel`, channels, `SemaphoreSlim`; `lock`, `Interlocked`, concurrent collections; the garbage collector (generations, large object heap, server versus workstation GC); finalisers; memory leaks (events, statics, caches); `BenchmarkDotNet`.
- **Why it helps:** async mistakes cause deadlocks and thread-pool starvation, the commonest hard-to-diagnose .NET production bugs.
- **Practice:** deliberately block on an async call in a request and watch throughput collapse under k6; fix it and compare.

### 3.4 ASP.NET Core internals
- **Learn:** the host and `Program.cs`; dependency injection and lifetimes (captive dependency); the middleware pipeline and its order; routing; model binding and validation; filters; controllers versus minimal APIs; configuration providers and the options pattern; logging abstractions; `HttpClient` and `IHttpClientFactory`; background services; health checks; rate limiting; output caching and `HybridCache`; authentication and authorisation handlers; Problem Details and exception handling; OpenAPI generation; SignalR; gRPC.
- **Practice:** draw the pipeline of this project from `Program.cs`; add a middleware that adds a correlation id and prove its order matters.

### 3.5 Entity Framework Core and data access
- **Learn:** DbContext lifetime; change tracking and `AsNoTracking`; query translation and client evaluation; projections versus `Include`; split queries; global query filters (and EF Core 10 named filters); concurrency tokens; transactions and execution strategies; migrations (and how to review them); value converters; owned and complex types; bulk operations (`ExecuteUpdate`, `ExecuteDelete`); raw SQL safely; interceptors; compiled queries; understanding what SQL is produced and why.
- **Practice:** turn on SQL logging in Development and count queries per request for each endpoint; find and fix one N+1.

### 3.6 Other languages and ecosystems (breadth)
Learn the basics of one more backend language (Go, Java/Kotlin, Python, Rust, or TypeScript with Node) to see different concurrency and tooling models; it makes you better in your main language.

---

## 4. Databases

### 4.1 SQL fluency
- **Learn:** joins (inner, left, anti-join), aggregates, `GROUP BY`/`HAVING`, window functions, CTEs and recursive CTEs, subqueries (correlated and not), set operations, `CASE`, `NULL` semantics, `UPSERT` (`ON CONFLICT`), `RETURNING`, JSON operators, date and time handling, `EXISTS` versus `IN`.
- **Practice:** write the dashboard queries by hand in SQL and compare with what EF generates.

### 4.2 Data modelling
- **Learn:** normalisation to 3NF and when to denormalise; keys (natural versus surrogate; int, bigint, UUID, UUIDv7); relationships; constraints as business rules (`UNIQUE`, `CHECK`, `FOREIGN KEY`, exclusion constraints); soft delete trade-offs; auditing and history tables; multi-tenancy models; hierarchies; money, time zones, enumerations; schema evolution.
- **Practice:** add a `TaskStatusHistory` table design on paper, including constraints and indexes, then argue its trade-offs.

### 4.3 Indexes and query plans (high payoff)
- **Learn:** B-tree structure; composite index order; covering and partial indexes; expression indexes; GIN/GiST/BRIN; `EXPLAIN (ANALYZE, BUFFERS)` reading; statistics and the planner; sequential versus index versus bitmap scans; join algorithms (nested loop, hash, merge); why a predicate is not sargable; index cost on writes; `CREATE INDEX CONCURRENTLY`.
- **Practice:** with the 20,000-task test database, measure the paged task list with and without a `CreatedAt` index and explain the plan change.

### 4.4 Transactions, isolation, locking, MVCC
- **Learn:** ACID; isolation levels and their anomalies (dirty, non-repeatable, phantom, write skew); how PostgreSQL's MVCC works (snapshots, tuple versions, `xmin`/`xmax`, vacuum); row and table locks; `SELECT ... FOR UPDATE`, `SKIP LOCKED`; advisory locks; deadlocks; serialization failures and retries; optimistic versus pessimistic concurrency.
- **Practice:** reproduce a lost update with two `psql` sessions, then fix it with `FOR UPDATE` and, separately, with a version check.

### 4.5 Operating a database
- **Learn:** connection pooling and `max_connections`; autovacuum and bloat; WAL, checkpoints; backups, point-in-time recovery, restore testing; replication (streaming, logical), failover, replication lag; monitoring (`pg_stat_*` views, slow query log); configuration tuning; upgrades; partitioning; security (roles, least privilege, row-level security); extensions (`pg_trgm`, `pg_stat_statements`, PostGIS, pgvector).
- **Practice:** take a backup, drop a table in a scratch database, restore it, and measure the time.

### 4.6 Beyond relational (know when to choose what)
Key-value (Redis), document (MongoDB), wide-column (Cassandra), graph (Neo4j), time-series, search engines (OpenSearch/Elasticsearch), vector search, object storage; the CAP and PACELC trade-offs; polyglot persistence and its operational cost. **Default:** start with PostgreSQL; add a specialised store only for a measured need.

---

## 5. APIs and protocols

- **REST done well:** resources, methods, status codes, idempotency, pagination (offset versus keyset), filtering and sorting, versioning, error format (Problem Details), conditional requests and concurrency (`ETag`, `If-Match`), HATEOAS (know it, rarely needed), long-running operations (202 plus status resource), bulk operations, rate limiting, webhooks.
- **OpenAPI:** reading, writing, generating clients, linting and diffing for breaking changes.
- **Alternatives:** GraphQL (schema, resolvers, N+1 and data loaders, query cost), gRPC and Protocol Buffers, WebSockets, Server-Sent Events, SignalR, message-based APIs, OData; the backend-for-frontend pattern.
- **Serialisation:** JSON details (numbers, dates, enums, null versus missing), JSON Merge Patch and JSON Patch, Protocol Buffers, MessagePack, schema evolution.
- **Practice:** design a `PATCH /api/tasks/{id}` with `If-Match` on paper, write its OpenAPI, then implement it behind tests.

---

## 6. Security

### 6.1 Core web and API security
- **Learn:** the OWASP Top 10 and the **OWASP API Security Top 10 (2023)**; injection (SQL, command, log, header); broken object-level and function-level authorisation; mass assignment; SSRF; XSS and CSRF (and why bearer tokens change the CSRF picture); CORS; security headers; file upload risks; deserialisation risks; rate limiting and abuse; secrets management; dependency and supply-chain risks; secure defaults.
- **Practice:** write an automated test that signs in as user A and tries to read and change user B's resources on every endpoint.

### 6.2 Authentication and authorisation
- **Learn:** password storage (Argon2id, bcrypt, PBKDF2; salts; rehash on login); session cookies versus tokens; JWT structure, signing algorithms, validation rules, pitfalls (algorithm confusion, long lifetimes, no revocation); refresh tokens with rotation; OAuth 2.0 and OpenID Connect flows (authorisation code with PKCE, client credentials); SSO and SAML; MFA (TOTP, WebAuthn, passkeys); account recovery pitfalls; RBAC, ABAC, ReBAC; policy-based and resource-based authorisation; multi-tenancy; API keys and service accounts.
- **Practice:** add a change-password flow with rehash support, and write the tests for wrong old password, reuse of the old password and token behaviour after the change.

### 6.3 Cryptography for application developers
- **Learn:** hashing versus encryption versus signing; symmetric versus asymmetric; HMAC; key derivation; random number generation (use the platform's secure RNG); AEAD (AES-GCM, ChaCha20-Poly1305); certificates, PKI, TLS configuration; key management and rotation; never invent your own cryptography.

### 6.4 Secure development practice
- **Learn:** threat modelling (STRIDE), secure code review, static and dynamic analysis, dependency scanning, secret scanning, penetration-testing basics, security logging, incident response, responsible disclosure, the OWASP ASVS (version 5.0 was released in 2025) as a verification checklist.

---

## 7. Architecture and design

### 7.1 Structure
- **Learn:** layered, clean/onion/hexagonal, vertical slices, modular monolith, microservices (and when not to), serverless; coupling, cohesion, boundaries; dependency inversion; ports and adapters; screaming architecture; evolutionary architecture and fitness functions (architecture tests).
- **Practice:** read this project's dependency rule and write an architecture test that fails if Application references Infrastructure.

### 7.2 Domain-driven design (the useful parts)
- **Learn:** ubiquitous language, bounded contexts, entities versus value objects, aggregates and invariants, repositories, domain services, domain events, anti-corruption layers, context maps. Use the strategic parts early; use the tactical parts where rules are complex.

### 7.3 Patterns
- **Learn:** the Gang of Four patterns that matter in backends (Strategy, Decorator, Factory, Adapter, Observer, Template Method); enterprise patterns (Repository, Unit of Work, Specification, Data Mapper, Identity Map, Service Layer, DTO); resilience patterns; messaging patterns (outbox, inbox, saga, competing consumers); CQRS and event sourcing (and their costs); mediator and pipeline behaviours.
- **Practice:** for each pattern write down "the problem it solves", "the cost" and "a sign you do not need it".

### 7.4 Design documents and decisions
- **Learn:** writing a one-page design with goals, non-goals, options, trade-offs and a decision; architecture decision records; C4 diagrams; sequence diagrams; reviewing a design; estimating risks.

---

## 8. Distributed systems

- **Learn:** why distribution is hard (partial failure, unreliable networks, no shared clock); latency numbers and the cost of network calls; the CAP theorem and PACELC; consistency models (strong, linearizable, causal, eventual); replication (leader-follower, multi-leader, leaderless); partitioning and sharding; consensus ideas (Raft/Paxos at a conceptual level); logical clocks; idempotency; retries, timeouts and backoff; delivery guarantees (at-most-once, at-least-once, "exactly-once"); distributed transactions, two-phase commit, sagas, the outbox pattern; leader election and distributed locks (and their dangers); rate limiting algorithms; back-pressure; gossip and failure detection; caching at scale; consistent hashing; event streams and logs.
- **Practice:** simulate a retry storm against your own API with k6 and implement backoff with jitter; implement an outbox table and a worker for one side effect.

---

## 9. Reliability, operations and cloud

### 9.1 Packaging, deployment and infrastructure
- **Learn:** Docker (images, layers, multi-stage builds, networking, volumes, security basics); Docker Compose; Kubernetes concepts (pods, deployments, services, ingress, config maps, secrets, probes, resource limits, autoscaling); CI/CD pipelines; deployment strategies (rolling, blue/green, canary); infrastructure as code (Terraform, Bicep, Pulumi); configuration and secrets management; reverse proxies (nginx, YARP, Envoy); TLS termination; environment parity.
- **Practice:** containerise this API, run it with PostgreSQL in Compose, add a readiness check and a non-root user.

### 9.2 Cloud fundamentals (pick one provider first: Azure, AWS or Google Cloud)
- **Learn:** compute options (VMs, containers, functions), managed databases, object storage, queues and topics, networking (VPC/VNet, subnets, security groups, load balancers), identity and access management (least privilege, managed identities), secrets and key vaults, CDN, monitoring services, cost model and budgets, regions and availability zones, shared responsibility.

### 9.3 Observability
- **Learn:** structured logging; metrics (counters, gauges, histograms, cardinality); distributed tracing and context propagation; OpenTelemetry; Prometheus and Grafana or a hosted APM; dashboards that answer questions; alert design (symptoms, burn rates, runbooks); profiling and dumps; synthetic monitoring and real-user monitoring; audit logging.
- **Practice:** add OpenTelemetry to this API, view traces for one request through the database call, and build a dashboard of request rate, errors and latency percentiles.

### 9.4 Site reliability engineering
- **Learn:** service-level indicators, objectives and agreements; error budgets; toil and automation; incident management (roles, severity, communication); blameless post-mortems; on-call practice; capacity planning; chaos engineering and game days; disaster recovery (RPO, RTO, backup tests); change management; release engineering.

---

## 10. Performance engineering

- **Learn:** the scientific method for performance (measure, hypothesise, change one thing, re-measure); latency percentiles and why averages mislead; throughput, saturation, queues and Little's Law; Amdahl's Law and scalability limits; load-test types (smoke, load, stress, spike, soak); coordinated omission; profiling (CPU, allocation, lock contention) with `dotnet-trace`, `dotnet-counters`, `dotnet-gcdump`, PerfView and BenchmarkDotNet; database performance (plans, indexes, pooling); caching strategies and invalidation; serialisation and payload size; compression; connection reuse; batching and pagination; async I/O; GC tuning; front-end performance basics (Core Web Vitals).
- **Practice:** run the project's k6 scenarios, change one thing (an index, paging, compression), re-run and record the difference.

---

## 11. Testing and quality

- **Learn:** the test pyramid and its limits; unit tests with test doubles (mocks, stubs, fakes); integration tests with real databases (Testcontainers) and `WebApplicationFactory`; contract tests (OpenAPI diff, consumer-driven contracts); end-to-end tests; property-based testing; mutation testing; fuzzing; performance and security tests in pipelines; deterministic tests (fake time, seeded randomness); flaky-test handling; test data builders; testing concurrency; TDD as a design tool; coverage as a diagnostic; code review as a quality practice; static analysis and analyzers; refactoring safely under tests.
- **Practice:** write the first 20 tests for this project: five per service rule, one authorisation matrix, and one concurrency test, then run mutation testing on one service to see which assertions are weak.

---

## 12. Data, search and messaging technologies

- **Caching and key-value:** Redis (data structures, persistence, eviction, pub/sub, streams, locks and their caveats).
- **Messaging and streaming:** RabbitMQ or a cloud queue, Kafka (topics, partitions, consumer groups, offsets, retention), delivery semantics, dead-letter queues, schema registries, event-driven design.
- **Search:** inverted indexes, tokenisation and analysers, relevance scoring, OpenSearch/Elasticsearch, PostgreSQL full-text and trigram search, typo tolerance, faceting.
- **Analytics and data engineering basics:** ETL and ELT, change data capture, data warehouses and columnar stores, batch versus stream processing, data quality, slowly changing dimensions.
- **Object storage and files:** pre-signed URLs, multipart upload, content delivery, virus scanning, lifecycle policies.
- **Job scheduling and workflows:** Hangfire, Quartz.NET, workflow engines, idempotent jobs.
- **Vector search and AI features (optional):** embeddings, similarity search (for example with pgvector), retrieval patterns, safe use of LLM APIs (prompt injection, data leakage, cost and latency control, evaluation).

---

## 13. Privacy, compliance and ethics

- **Learn:** personal data and its classification; lawful basis, minimisation, retention; data-subject rights (access, erasure, portability); anonymisation versus pseudonymisation; breach notification duties; encryption at rest and in transit; audit logging; data residency; security standards (ISO 27001, SOC 2) at a conceptual level; accessibility and fairness in the systems you build; open-source licences and your obligations; responsible disclosure.
- **Practice:** design an anonymisation job for soft-deleted employees and write down what it must keep and what it must remove.

---

## 14. Professional skills

- **Requirements and product thinking:** ask what problem a feature solves, who uses it, how success is measured; turn vague requests into testable rules; negotiate scope; write acceptance criteria.
- **Communication:** concise written updates, design documents, pull-request descriptions, post-mortems; explaining trade-offs to non-engineers; asking good questions; disagreeing with evidence.
- **Estimation and planning:** break work into small slices, estimate with ranges, track risk, deliver incrementally, say no early.
- **Debugging method:** reproduce, isolate, hypothesise, test one change at a time, write down what you tried; use logs, metrics and traces before guessing; bisect.
- **Working in a team:** code review (giving and receiving), pairing, mentoring, ownership, on-call etiquette, documentation habits, handling disagreement.
- **Career habits:** keep a learning log, build side projects, read other people's production code, follow release notes and security advisories, teach what you learn (blog, talks, internal sessions).

---

## 15. Adjacent skills worth a little time

- **Front-end basics** (HTML, CSS, JavaScript/TypeScript, React or similar, browser developer tools, accessibility): you will design better APIs if you have built a client; Core Web Vitals show how API shape affects users.
- **Networking and infrastructure basics:** subnets, NAT, firewalls, VPNs, load-balancer types (L4 versus L7).
- **Mobile and API clients:** offline sync, retry behaviour, token storage.
- **Product analytics and experimentation:** feature flags, A/B tests, funnels.
- **Business basics:** cost of cloud resources, unit economics, SLAs and contracts.

---

## 16. A 24-month study plan

| Period | Focus | Output you can show |
|---|---|---|
| **Months 1-3** | HTTP in depth, SQL fluency, EF Core internals, async/await, Git, debugging, the first 20 tests | An API with tests and a short write-up of three bugs found and fixed; a SQL cheat sheet in your own words |
| **Months 4-6** | Indexes and query plans, transactions and isolation, authentication and the OWASP API Top 10, error contracts, CI | An authorisation test matrix; a measured indexing before/after; a change-password and rehash flow |
| **Months 7-9** | Docker and Compose, observability (OpenTelemetry), load testing, caching, background jobs and the outbox pattern | A containerised service with dashboards and a load-test report |
| **Months 10-12** | Architecture styles, domain modelling, design documents, optimistic concurrency and idempotency, migrations in production | A design document with trade-offs; a safe expand-and-contract migration done on a real table |
| **Months 13-15** | Distributed-systems fundamentals, messaging (a broker), resilience patterns, one cloud provider's core services | A two-service system with a queue, retries and a failure-injection test |
| **Months 16-18** | Kubernetes basics, infrastructure as code, SRE practices (SLOs, incident drills), security hardening against ASVS level 1 | A deployment pipeline, an SLO dashboard and a recorded game day |
| **Months 19-21** | Performance engineering depth (profiling, GC), search or analytics store, multi-tenancy, privacy engineering | A profiling report that found a real bottleneck; an anonymisation job |
| **Months 22-24** | Leadership skills: reviews, mentoring, estimation, cost awareness; revisit weak areas from the self-assessment | A talk or written guide you taught to others |

Adjust the pace to your time; consistency matters more than speed (five hours a week for two years beats a burst of cramming).

---

## 17. Practice projects

Build small things that exercise several topics at once:

1. **Task API hardening:** add tests, a first-Admin bootstrap, password change, rate limiting, optimistic concurrency and a unified error format to a CRUD API.
2. **URL shortener:** key generation, redirects, caching, rate limiting, analytics counters, hot-key handling, load testing.
3. **Notification service:** outbox, a queue, retries with backoff, a dead-letter queue, idempotent consumers, email through an abstraction.
4. **Rate limiter and API gateway:** token bucket and sliding window in memory and in Redis, with tests for fairness and bursts.
5. **Job scheduler:** persistent jobs, single-run guarantees across instances, retries, observability.
6. **Search over tasks:** PostgreSQL full-text and trigram, relevance, paging, then compare with a search engine.
7. **Audit and history service:** append-only audit tables, status history, "who changed what" API, retention and anonymisation.
8. **Multi-tenant version of the task system:** tenant id everywhere, row-level security, tenant-aware caching, isolation tests.
9. **Chaos lab:** kill the database, slow it down, expire a certificate, rotate the signing key, and write the runbook for each.
10. **Read a production codebase** (an open-source API) and write an architecture summary with the three design decisions you would change.

---

## 18. Resources

Checked while preparing this document (✔):
- ✔ **Designing Data-Intensive Applications, 2nd edition** (Martin Kleppmann and Chris Riccomini, O'Reilly, early 2026): databases, replication, partitioning, transactions, consensus, streams. [Author's page](https://martin.kleppmann.com/2026/03/24/designing-data-intensive-applications-2e.html), [O'Reilly](https://www.oreilly.com/library/view/designing-data-intensive-applications/9781098119058/).
- ✔ **Google SRE books** (Site Reliability Engineering, The Site Reliability Workbook, Building Secure & Reliable Systems): free to read online at [sre.google/books](https://sre.google/books/).
- ✔ **roadmap.sh backend roadmap:** a community map of backend topics and project ideas: [roadmap.sh/backend](https://roadmap.sh/backend).
- ✔ **Microsoft .NET architecture guides** (free): [Architect Modern Web Applications with ASP.NET Core and Azure](https://learn.microsoft.com/dotnet/architecture/modern-web-apps-azure) and the .NET microservices guide, listed at [dotnet.microsoft.com/architecture](https://dotnet.microsoft.com/architecture).
- ✔ **PostgreSQL documentation** (excellent and free): MVCC and [transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html), `EXPLAIN`, indexes, backup and replication chapters.
- ✔ **OWASP:** [API Security Project](https://owasp.org/www-project-api-security/), [Cheat Sheet Series](https://cheatsheetseries.owasp.org/), [ASVS](https://github.com/OWASP/ASVS).
- ✔ **EF Core documentation:** [what's new in EF Core 10](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) and the [Npgsql provider docs](https://www.npgsql.org/efcore/).
- ✔ **ASP.NET Core documentation:** [release notes for 10.0](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0), rate limiting, error handling, caching, authentication.

Well known (not verified in this session; check the current editions):
- *Use The Index, Luke* (SQL indexing, free online, use-the-index-luke.com); *The Art of PostgreSQL*; *SQL Performance Explained*.
- *Release It!* (Michael Nygard): stability patterns and production failure stories.
- *Domain-Driven Design Distilled* and *Implementing Domain-Driven Design*; Martin Fowler's *Patterns of Enterprise Application Architecture* and *Refactoring*; Robert Martin's *Clean Architecture*.
- *Unit Testing: Principles, Practices, and Patterns* (Vladimir Khorikov).
- *Concurrency in C# Cookbook* and *C# in Depth* (Jon Skeet); Stephen Toub's .NET performance blog posts.
- *Building Microservices* (Sam Newman); *Enterprise Integration Patterns*.
- *Web Application Security* (Andrew Hoffman); *The Web Application Hacker's Handbook* (older, still instructive).
- *Systems Performance* (Brendan Gregg); *High Performance Browser Networking* (Ilya Grigorik; free online).
- *Accelerate* and the DORA research for delivery metrics; *The Phoenix Project* for operations culture.
- Blogs and docs worth following: Microsoft .NET blog, Andrew Lock's blog, Milan Jovanović, Nick Chapsas, the Npgsql blog, the PostgreSQL mailing list archives, Julia Evans' zines, High Scalability, engineering blogs of large companies.
- Hands-on platforms: exercism.io, SQL practice sites, Hack The Box and OWASP Juice Shop (security, in a legal sandbox), k6 and Grafana tutorials.

---

## 19. Self-assessment questions

Answer these without looking anything up. Every "no" is a topic to study next.

**HTTP and APIs**
- What is the difference between 401 and 403? When would you return 404 instead of 403?
- Why is `PUT` idempotent and `POST` not? How do you make a `POST` safely retryable?
- What does `ETag` plus `If-Match` protect against?
- Why does a browser send an `OPTIONS` request, and what happens if the server does not answer it?

**Databases**
- Why can a query use an index on `(a, b)` for `WHERE a = 1 ORDER BY b` but not for `WHERE b = 2`?
- What does `EXPLAIN ANALYZE` tell you that `EXPLAIN` does not?
- Describe a lost update and two ways to prevent it.
- Why is `OFFSET 100000` slow, and what replaces it?
- What does a partial unique index do, and why does soft delete need one?

**Security**
- What is BOLA and how would you test for it?
- Why must "unknown email" and "wrong password" behave identically (including timing)?
- What are the risks of a JWT with a 24-hour lifetime and no revocation?
- Where should a browser store a token, and what attacks does each option invite?

**.NET**
- What is a captive dependency and why is it dangerous?
- Why must you not call `.Result` on a task inside a request?
- What happens to a tracked entity when you call `SaveChanges`, and what does `AsNoTracking` change?
- In what order should middleware be added, and why does CORS go before authentication?

**Distributed systems and reliability**
- Why is "exactly-once delivery" not achievable end to end, and what do you build instead?
- What is the outbox pattern, and what problem does it solve?
- What do timeouts, retries with jitter and circuit breakers each protect against?
- What are RPO and RTO, and how do they decide the backup strategy?

**Performance**
- Why is p99 more important than the average?
- What does Little's Law say about queues when latency rises under constant arrival rate?
- How do you decide whether a bottleneck is CPU, database, network or a lock?

**Practice and judgement**
- When is a new interface or pattern not worth it?
- How would you roll out a database change that renames a column without downtime?
- How would you explain a production outage to a non-technical manager in five sentences?
