# Backend Findings and Engineering Playbook

Last updated: 2026-11-24.

One document with two jobs:

- **Part A: this project.** Everything found while reviewing, testing and measuring the TaskManagement API (the real solution is at `C:\Users\PUYadav\source\repos\TaskManagement`): a register of every finding with a fix, what was measured, scaling triggers, the design review and a prioritised roadmap.
- **Part B: any backend project.** A general playbook of principles, checklists, patterns, pitfalls and situation-by-situation guidance that applies to most web APIs and services, not only this one.

Nothing in this document has been implemented. Part A items are *suggestions*, not decisions: `PLAN.md` is the source of truth, and an item must be moved into `PLAN.md` before it is built (several conflict with current decisions, for example restore, role changes and interceptor-based soft delete).

**Related documents** (backend solution root unless noted)
- `BACKEND-CODE-GUIDE.md`: how the code works, with a syntax glossary (section 17).
- `SCALING-GUIDE.md`: scaling playbooks by scenario (detail behind section A4).
- `BACKEND-IMPROVEMENT-IDEAS.md`: the long-form version of the register in section A2.
- `DATA-REFERENCE.md`: what sample data the development database holds.
- `perf/README.md` and `.claude/skills/performance-testing/` (repository root): how the load tests run.

## How to read the evidence tags
| Tag | Meaning |
|---|---|
| **[code]** | Seen directly in the source files of this project. |
| **[measured]** | Measured on this machine (Release build, localhost, 20,000 tasks, load generator, API and PostgreSQL on one PC). Relative changes are meaningful; absolute numbers are not production capacity. |
| **[framework]** | Known behaviour of ASP.NET Core, EF Core, PostgreSQL, Npgsql or a standard; **not tested** here. |
| **[estimate]** | Reasoning or arithmetic, not a measurement. |
| **[idea]** | An enhancement, not a defect. |

Severity: **H** = could cause wrong data, a security hole or an outage; **M** = a real gap or friction; **L** = polish.

## Contents
**Part A: this project**
1. [A1. Snapshot of the system](#a1-snapshot-of-the-system)
2. [A2. Findings register](#a2-findings-register)
3. [A3. What was measured](#a3-what-was-measured)
4. [A4. Scaling triggers and responses](#a4-scaling-triggers-and-responses)
5. [A5. Design and abstraction review](#a5-design-and-abstraction-review)
6. [A6. Roadmap](#a6-roadmap)
7. [A7. Verification status and open questions](#a7-verification-status-and-open-questions)

**Part B: general backend playbook**
8. [B1. Architecture and design principles](#b1-architecture-and-design-principles)
9. [B2. API design](#b2-api-design)
10. [B3. Authentication and authorisation](#b3-authentication-and-authorisation)
11. [B4. Security checklist](#b4-security-checklist)
12. [B5. Databases](#b5-databases)
13. [B6. Concurrency and consistency](#b6-concurrency-and-consistency)
14. [B7. Caching](#b7-caching)
15. [B8. Messaging and asynchronous work](#b8-messaging-and-asynchronous-work)
16. [B9. Resilience](#b9-resilience)
17. [B10. Performance engineering](#b10-performance-engineering)
18. [B11. Observability](#b11-observability)
19. [B12. Testing strategy](#b12-testing-strategy)
20. [B13. Delivery and operations](#b13-delivery-and-operations)
21. [B14. Data, privacy and compliance](#b14-data-privacy-and-compliance)
22. [B15. Code quality and .NET pitfalls](#b15-code-quality-and-net-pitfalls)
23. [B16. Situation catalogue](#b16-situation-catalogue-symptom-to-cause-to-action)
24. [B17. Checklists](#b17-checklists)
25. [B18. Glossary](#b18-glossary)

**Part C: research addendum**
26. [C1-C5. What the web research confirmed, changed and could not confirm](#part-c-research-addendum-checked-against-public-sources-2026-11-24)

**See also:** `BACKEND-LEARNING-ROADMAP.md` (next to this file): what to learn, in what order, with practice exercises and resources.

---

# PART A: THIS PROJECT

## A1. Snapshot of the system

**Stack:** ASP.NET Core on .NET 10, Clean Architecture (`Domain` ← `Application` ← `Infrastructure`; `Api` is the composition root), EF Core with PostgreSQL (Npgsql), JWT bearer authentication (HS256), roles `Admin` and `Employee`. React 19 + TypeScript front end (not covered here).

**Shape of the code**
- 20 endpoints: 1 auth, 6 employees, 6 projects, 6 tasks, 1 dashboard.
- 5 services (`AuthService`, `EmployeeService`, `ProjectService`, `TaskService`, `DashboardService`), each behind an interface; 3 repositories plus `IUnitOfWork`; adapters for the password hasher and JWT creation.
- One `SaveChanges` per use case (one transaction per request); reads are `AsNoTracking` projections to `*Dto` classes; writes use tracked entities.
- Soft delete (`DeletedAt`) on Employee, Project and TaskItem; global query filters on Project, TaskItem and ProjectMember; an explicit `Live()` helper for Employee; membership rows are hard-deleted.
- Rules worth remembering: deleting a project soft-deletes its tasks in the same save; deleting an employee unassigns their unfinished tasks, hands their led projects to the deleting Admin and removes their memberships (409 only for your own account); an Employee sees only their own tasks and may change only the status of those.
- Errors are domain exceptions (`ValidationException`, `UnauthorizedException`, `ForbiddenException`, `NotFoundException`, `ConflictException`) mapped to ProblemDetails by one middleware.
- CORS: one named policy; any origin in Development, otherwise only `Cors:AllowedOrigins`.
- `GET /api/tasks` has optional paging (`page`, `pageSize` up to 200, total in `X-Total-Count`).

**Things that do not exist yet** [code]: automated tests, health checks, rate limiting, caching, structured logging and metrics, optimistic concurrency, refresh tokens or token revocation, password change or reset, a bootstrap for the first Admin, audit log, background jobs, API versioning, deployment artefacts.

**Known open gaps from earlier reviews**: CMP-001 (the per-request session check in `JwtBearerSetup.ValidateSessionAsync` is commented out), CMP-006 and CMP-007, the optional `CreatedAt` index migration, the dashboard layout shift of 0.012 on the front end, the unpaged `/api/projects` payload, and a `SetStatusAsync` comment that overstates the "last Admin" protection.

---

## A2. Findings register

Every finding found during the reviews, with the fix options. Ids are stable; `BACKEND-IMPROVEMENT-IDEAS.md` has the long-form text. Status of every item: **Open** (nothing implemented).

### A2.1 Correctness and data integrity (C)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| C1 | H | The rule "an assignee is a member of the task's project" is checked only in code (`TaskService.EnsureAssigneeIsValidAsync`; `ProjectService.SetMembersAsync` counts tasks then removes members). Two concurrent requests can break it. [code] | Composite FK `TaskItems(ProjectId, AssignedToEmployeeId)` → `ProjectMembers(ProjectId, EmployeeId)` (null assignee allowed; Done tasks keeping a former member need care); or row locks (`FOR UPDATE`) on the project in both operations; or serializable isolation with retry; plus a scheduled consistency query. |
| C2 | H | No concurrency token: last write wins on every update. [code] | `xmin` (or `RowVersion`) as EF concurrency token; 409 on conflict; `ETag` / `If-Match` (412 on mismatch). |
| C3 | M | Check-then-act races: the project, lead, assignee or member may be deleted or deactivated between the check and the save. [code] | Row locks on parents inside the transaction; constraints or triggers; deferred consistency checks. |
| C4 | M | The "last Admin" rule only blocks deactivating yourself, so two Admins can deactivate each other concurrently (and the code comment promises more). [code] | Count active Admins inside the transaction with a lock; refuse the change that leaves none; or a constraint trigger. |
| C5 | H | A token keeps its role for up to 60 minutes; the session check is commented out (CMP-001). Demoted, deactivated or deleted users keep access until expiry. [code] | Re-enable the check; cache it 30-60 s; security stamp or `TokenVersion` in the token; short-lived access tokens plus refresh tokens. |
| C6 | L | The token carries `email`, which can change. [code] | Keep only id and role in the token. |
| C7 | M | `DeletedAt` is stamped by hand in four places; the rule "deleted employee must be inactive" is only a CHECK constraint. [code] | `SoftDelete(at)` methods on entities; `ISoftDeletable`; or a `SaveChanges` interceptor. |
| C8 | M | Deleting an employee silently unassigns tasks and changes project leads, with no record. [code] | Audit entry listing the affected rows; notify the new lead; let the Admin choose targets. |
| C9 | L | Led projects always go to the *deleting* Admin. [code] | Optional `newLeadId`, or a two-step delete showing affected projects. |
| C10 | M | No rules between project and task dates or states: a task may be due outside the project; a Completed project may have open tasks; tasks may be created in Completed or OnHold projects. [code] | Validate in services (warn or reject); block new tasks in completed projects; auto-complete or refuse completion with open tasks. |
| C11 | M | Any status can move to any other (Done → ToDo, Completed → Planned); no `CompletedAt`. [code] | Transition table per entity; `CompletedAt` stamped on entering Done; explicit reopen action. |
| C12 | M | Deactivating an employee leaves their open tasks assigned and memberships intact. [code] | Policy: require reassignment, or unassign like delete does. |
| C13 | L | Only the email unique index has a friendly 409 message; other unique violations get a vague one. [code] | Constraint-name to message map; machine-readable code. |
| C14 | M | `POST` is not idempotent: a retry creates duplicates (only employees are protected by the unique email). [idea] | `Idempotency-Key` header with stored responses; natural unique keys where the business allows. |

### A2.2 Security and authentication (S)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| S1 | H | No way for a user to change or reset a password; Admin cannot reset one either. [code] | `POST /api/auth/change-password`; Admin "reset" that issues a one-time link; forgot-password by email with single-use short-lived token; `MustChangePassword` flag. |
| S2 | H | No bootstrap for the first Admin: `DatabaseInitializer` only migrates and no seeding code exists; API-created accounts are always `Employee`. A fresh database has nobody who can sign in. [code] | Startup step creating the first Admin from environment variables when none exists; or a CLI command; force a password change at first sign-in. |
| S3 | M | Roles cannot be changed or an Admin created through the API. [code] | `PATCH /api/employees/{id}/role` (Admin), refusing to remove the last Admin; audit. |
| S4 | M | `PasswordHasherAdapter.Verify` treats `SuccessRehashNeeded` as plain success and never saves a stronger hash. [code] | Re-hash and save on login when the hasher asks. |
| S5 | M | Hash strength is the framework default (PBKDF2, about 100,000 iterations in recent .NET). [code, framework] | Raise `PasswordHasherOptions.IterationCount` after measuring login time, or Argon2id; combine with S4 for gradual upgrade. |
| S6 | M | An unknown email answers faster than a wrong password (no hash is verified), revealing which emails exist. [code] | Verify a dummy hash in the unknown-user path. |
| S7 | H | No login throttling or lockout. [code] | `AddRateLimiter` per IP and per email; progressive delay; temporary lockout; alerts. |
| S8 | M | Password policy is length only (8-128). [code] | Common/breached-password check (k-anonymity API), block name or email inside the password, entropy estimate. |
| S9 | M | No token revocation: no `jti`, no logout endpoint, no deny list. [code] | `jti` plus short-lived deny list; `POST /api/auth/logout`; refresh-token rotation with reuse detection; session list. |
| S10 | M | Symmetric HS256 signing key with no key id; rotation signs everyone out. [code] | `kid` and key set accepted together; asymmetric signing (RS256/EdDSA); keys in a vault. |
| S11 | L | `JwtOptionsValidator` accepts any 32+ byte key, including weak ones. [code] | Require random base64; reject placeholders outside Development. |
| S12 | M | No multi-factor authentication. [idea] | TOTP or WebAuthn for Admins; recovery codes; or an external identity provider. |
| S13 | L | No `Cache-Control: no-store` on authenticated responses. [framework, untested] | Middleware setting `no-store` or `private, no-cache` plus `Vary: Authorization`. |
| S14 | L | No `UseHsts` or security headers from the API. [code] | HSTS outside Development; `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Content-Security-Policy: default-src 'none'`. |
| S15 | M | No forwarded-headers handling: behind a proxy the API sees the proxy address and `http`. [code] | `UseForwardedHeaders` with known proxies configured. |
| S16 | L | `AllowedHosts` is `*`. [code] | Real host names per environment. |
| S17 | M | `UpdateProjectMembersDto.EmployeeIds` has a minimum but no maximum length; the default request body limit is about 30 MB. [code, framework] | `[MaxLength]` on lists; per-endpoint body size limits. |
| S18 | M | `Page` allows up to 1,000,000 with `PageSize` up to 200, so an offset near 200 million can be requested. [code] | Cap the offset or use cursor paging. |
| S19 | M | The default `GET /api/tasks` (no paging parameters) returns everything: 5.5 MB for an Admin on the test data. [code, measured] | Mandatory paging with a default; separate export endpoint with limits. |
| S20 | M | Object-level authorisation (`if (!currentUser.IsAdmin && ...)`) is repeated in services. [code] | Policy and resource-based authorisation, one visibility policy, a role x endpoint x ownership test matrix in CI. |
| S21 | M | No audit trail of sign-ins and admin actions. [code] | Append-only audit table; sign-in events; alerts on mass deletes. |
| S22 | L | Email in the token and request paths in logs. [code] | Minimal tokens; avoid personal data in logs; retention limits. |
| S23 | L | Sequential integer ids can be enumerated (authorisation protects the data). [code] | Public GUID/ULID ids if the API is ever exposed to partners; identical errors for "missing" and "not allowed". |
| S24 | M | Secrets live in user-secrets or environment variables only. [code] | Secret manager with rotation; separate DB roles for the app (DML) and migrations (DDL). |

### A2.3 API design and contract (A)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| A1 | M | Two shapes for a 400: framework `ValidationProblemDetails` (with `errors`) versus `ProblemDetails` (with `detail`) from business exceptions. [code, framework] | One contract with `type`, `title`, `status`, `detail`, `traceId`, `errors` and a stable `code`; customise `InvalidModelStateResponseFactory`. |
| A2 | M | No stable error codes; clients match on text. [code] | Documented error-code list. |
| A3 | M | No `traceId` or correlation id in error responses. [code] | Add `traceId`; accept and echo `X-Correlation-Id`. |
| A4 | M | Framework-produced 401/403 may have no body although the controllers declare ProblemDetails. [framework, untested] | `AddProblemDetails()`; `OnChallenge` and `OnForbidden` writing ProblemDetails; test the bodies. |
| A5 | M | Timeouts and transient database errors become generic 500; no 503/504; `DbUpdateConcurrencyException` not mapped. [code] | Map transient errors to 503 with `Retry-After`; concurrency to 409. |
| A6 | M | No API versioning. [code] | URL segment or header versioning, deprecation headers, per-version OpenAPI. |
| A7 | M | Lists are bare arrays; total is in a custom header. [code] | Envelope `{ items, page, pageSize, totalCount, nextCursor }` in a new version; `Link` headers. |
| A8 | M | No sorting, field selection or richer filters (employees: no active filter; tasks: no due-date range, overdue, unassigned). [code] | `sort`, `fields`, `isActive`, `dueBefore/After`, `overdue`, `assigned=none`, saved filters. |
| A9 | M | Missing endpoints: `GET /api/auth/me`, project members and tasks, employee tasks, add or remove one member, `PATCH` for partial updates. [code] | Add them; JSON Merge Patch with `If-Match`. |
| A10 | L | No bulk operations. [code] | Bulk status, assign and delete with per-item results. |
| A11 | M | No restore for soft-deleted records. [code] | `POST /{id}/restore` with re-validation, or a trash list. |
| A12 | L | OpenAPI only in Development, no examples or security scheme. [code] | Publish per environment, add examples and bearer scheme, generate clients, diff in CI. |
| A13 | M | Retry semantics undefined (see C14). [idea] | `Idempotency-Key`, `Retry-After` on 429/503. |
| A14 | L | No conditional GET. [idea] | `ETag` / `If-None-Match` → 304. |
| A15 | L | `PUT` semantics (full replace, "required" nullable fields) are not documented. [code] | Document replace versus patch; offer `PATCH`. |
| A16 | L | `UpdateEmployeeDto` cannot change role or department independently. [code] | Separate small endpoints or patch operations. |
| A17 | L | Alternatives: page-shaped BFF endpoints, GraphQL/OData, gRPC, SignalR/SSE. [idea] | Choose per client needs. |
| A18 | L | No webhooks or API keys for integrations. [idea] | Signed, retried webhooks with a delivery log; service-account keys. |

### A2.4 Data model and database (D)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| D1 | M | Employees and Projects have no created/updated timestamps; tasks lack `UpdatedAt` and `CompletedAt`. [code] | `CreatedAt`, `UpdatedAt` (set in `SaveChanges`), `CompletedAt`, `CreatedBy`, `UpdatedBy`, `DeletedBy`. |
| D2 | M | No status history. [code] | `TaskStatusHistory` table written in the same transaction, or trigger-based history tables. |
| D3 | M | `Department` is free text. [code] | `Departments` table with FK, or a validated list. |
| D4 | L | No manager hierarchy or teams. [idea] | `ManagerId`, `Teams`, `TeamMembers`. |
| D5 | L | Project names and task titles can repeat. [code] | Unique live name per lead or organisation if the business wants it. |
| D6 | M | `ProjectMember` carries no data. [code] | `Role`, `AddedAt`, `AddedBy`. |
| D7 | M | The project lead need not be a member. [code] | Enforce "lead is a member" or document it. |
| D8 | M | Missing indexes: only `Status`, `DueDate`, partial unique `Email` and foreign keys. [code] | `(CreatedAt DESC, TaskItemId DESC)`, `(ProjectId, CreatedAt DESC)`, `(AssignedToEmployeeId, Status)`, partial index for open tasks, BRIN on `CreatedAt`. |
| D9 | L | 32-bit integer keys; later change is a rewrite. [code] | Decide early on `bigint` or `uuidv7` if growth or public exposure is likely. |
| D10 | L | Case-insensitive email by lowercasing in code plus CHECK. [code] | `citext` or a `lower(email)` unique index. |
| D11 | M | Soft-deleted rows are kept forever. [code] | Retention policy, anonymisation or purge job, archive table. |
| D12 | L | No database safety net for "deleted children under a live parent". [code] | Constraints or triggers; scheduled consistency report. |
| D13 | L | Enum values are generated CHECK constraints; adding a value replaces the constraint (a lock). [code] | `NOT VALID` then `VALIDATE`; PostgreSQL enum types or lookup tables. |
| D14 | L | No row-level security. [idea] | PostgreSQL RLS as a second line of defence. |
| D15 | M | No database role split. [idea] | Migration role versus least-privilege app role. |
| D16 | M | Auto-migration in Development only; one `InitialCreate` migration; no production migration process. [code] | Migration bundle run by deployment; review for locks; migration tests in CI. |
| D17 | M | Search is `ILIKE '%x%'`. [code] | `pg_trgm` GIN, full-text search, later a search engine. |
| D18 | L | No custom fields. [idea] | `jsonb` with GIN, or a typed attribute table. |

### A2.5 Validation and business rules (V)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| V1 | L | Length is validated before trimming, so `" a"` passes a minimum of 2 and is saved as `"a"`. [code] | Trim before validating (binder or custom attribute), or validate after normalisation. |
| V2 | L | Validation is split across annotations, services and database CHECKs. [code] | Rule catalogue per field, or FluentValidation. |
| V3 | L | `[EmailAddress]` is loose. [code, framework] | Stricter parser, IDN normalisation, optional domain allow-list. |
| V4 | L | No Unicode normalisation or control-character stripping. [code] | NFC normalisation, strip control and zero-width characters. |
| V5 | M | Due dates may be past, far future or outside the project. [code] | Warn or reject by rule. |
| V6 | L | Project date edits ignore existing task due dates. [code] | Validate or require override. |
| V7 | M | "Who may change what" is code-only. [code] | Document an authorisation matrix and test it. |
| V8 | L | No quotas per parent (tasks per project, members per project). [code] | Configurable limits with clear errors. |
| V9 | M | "Today" is the UTC date; no time zone per user or project. [code] | Per-user or per-project zone for overdue. |
| V10 | M | Deactivation has no effect on assigned work (see C12). [code] | Policy and checks. |

### A2.6 Reliability and operations (R)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| R1 | M | No health endpoints. [code] | `/health/live` and `/health/ready` (database check). |
| R2 | M | No request timeouts or body size limits configured. [code] | `AddRequestTimeouts`, `[RequestSizeLimit]`, Kestrel limits. |
| R3 | M | Command timeout and pool size use defaults. [code] | Set `Command Timeout`, `Timeout`, `Maximum Pool Size` and document the connection budget. |
| R4 | M | No retry policy for transient database errors. [code] | `EnableRetryOnFailure` (execution strategy for manual transactions) or Polly. |
| R5 | L | Graceful shutdown is default only. [code] | `HostOptions.ShutdownTimeout`, drain on SIGTERM, fail readiness first. |
| R6 | L | Development startup applies migrations. [code] | Explicit opt-in flag. |
| R7 | M | No background job infrastructure. [code] | Hosted services plus a persistent queue (Hangfire, Quartz) or a broker; outbox. |
| R8 | M | No deployment artefacts. [code] | Dockerfile, compose, CI pipeline, infrastructure as code. |
| R9 | H | No backup or restore procedure in the repo (soft delete is not a backup). [code] | Scheduled `pg_dump` or continuous archiving (PITR), monthly restore test, documented RPO/RTO. |
| R10 | L | Single-instance assumptions are untested. [code] | See A4 and `SCALING-GUIDE.md` 3.3. |
| R11 | L | Only JWT options are validated at start. [code] | `ValidateOnStart` for every section. |
| R12 | L | No feature flags or kill switches. [idea] | Feature management library or configuration flags. |

### A2.7 Observability and auditing (O)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| O1 | M | Plain-text logs without correlation id. [code] | Structured logging with request id, user id, route, status, duration. |
| O2 | M | No metrics or tracing. [code] | OpenTelemetry for ASP.NET Core, EF Core, Npgsql and runtime; dashboards and alerts. |
| O3 | L | Every rejected request is logged at Information. [code] | 4xx at Debug or sampled; 5xx at Error. |
| O4 | M | No audit log (see S21). [code] | Table plus interceptor; immutable; retention. |
| O5 | M | No slow-query visibility. [code] | EF `LogTo` threshold, `pg_stat_statements`, `auto_explain`. |
| O6 | L | No business metrics. [idea] | Counters for tasks created and completed, sign-ins, active users. |
| O7 | L | No service-level objectives. [idea] | SLOs with burn-rate alerts. |

### A2.8 Code structure and maintainability (M)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| M1 | M | Duplication: `NormalizeOptionalText` twice, email normalisation three times, "employee exists and is active" three times, `IsAdmin ? null : EmployeeId` four times. [code] | Shared helpers; extension on `IEmployeeRepository`; `ICurrentUser.ScopeEmployeeId`. |
| M2 | M | Anaemic entities: rules live in services as property assignments. [code] | Behaviour methods (`SoftDelete`, `Unassign`, `Complete`), private setters, factories. |
| M3 | L | `Application.Exceptions.ValidationException` has the same name as the DataAnnotations one. [code] | Rename (for example `BusinessRuleException`). |
| M4 | L | Control flow by exception for expected failures. [code] | Result type, or keep exceptions with analyzers. |
| M5 | L | Mutable DTOs with public setters. [code] | `record` with `init`, `required` members (keep nullable plus `[Required]` for enums, bools and dates). |
| M6 | L | Projections scattered (`TaskProjections` shared; others private). [code] | `*Projections` per entity or a source-generated mapper. |
| M7 | L | Dead and commented code; block and file-scoped namespaces mixed; Domain folder `TaskManager.Domain` versus namespace `TaskManagement.Domain`. [code] | Analyzers, `dotnet format`, delete dead code, align names. |
| M8 | L | Domain enums carry `[JsonConverter]`, a serialisation concern. [code] | Remove; the global converter already covers it. |
| M9 | L | Domain enums carry `[Display]` (UI text). [code] | Move display text out of Domain. |
| M10 | M | The layering rule is enforced by convention only. [code] | Architecture tests (NetArchTest / ArchUnitNET) in CI. |
| M11 | L | `Application/Services` is flat and services grow. [code] | Feature folders or one handler per use case. |
| M12 | L | Analyzer settings could be stricter. [code] | Recommended analyzers, `TreatWarningsAsErrors`, `.editorconfig`, central package management. |
| M13 | M | No dependency or secret scanning. [code] | `dotnet list package --vulnerable`, Dependabot or Renovate, secret scanning in CI. |
| M14 | L | Commented-out code in the repository. [code] | Delete it. |
| M15 | L | Documentation can drift from the code. [code] | Generate tables from OpenAPI; "last verified" gate. |

### A2.9 Testing and quality gates (T)
| Id | Sev | Finding | Fix options |
|---|---|---|---|
| T1 | H | No automated tests exist. [code] | xUnit service tests (mocked repositories, `FakeTimeProvider`); repository tests on real PostgreSQL (Testcontainers); API tests with `WebApplicationFactory`; turn the existing contract and endpoint scripts into tests. |
| T2 | H | Business rules have no executable specification. [code] | One test per rule in `PLAN.md`, named after the rule. |
| T3 | H | Authorisation is untested. [code] | Generated matrix: every endpoint x (anonymous, Employee, Admin, owner). |
| T4 | M | Concurrency behaviour is untested (C1-C4). [code] | Parallel-operation tests against a real database. |
| T5 | M | Migrations are untested. [code] | CI job applying all migrations to an empty database, checking for pending model changes. |
| T6 | M | API/front-end contract drift is found by hand. [code] | Generate a TypeScript client from OpenAPI; OpenAPI diff in CI; consumer-driven contract tests. |
| T7 | L | No property, mutation or fuzz tests. [idea] | FsCheck, Stryker.NET, JSON fuzzing. |
| T8 | M | Performance tests are run by hand. [code] | Nightly k6 smoke and mixed run with thresholds. |
| T9 | L | No coverage or quality gate. [idea] | Coverage floor on Application; analyzers as errors; PR template. |

### A2.10 Findings in the current code that matter at scale (F)
| Id | Sev | Finding | Fix when triggered |
|---|---|---|---|
| F1 | M | `ProjectService.SetMembersAsync` runs one count query per removed member in a loop. [code] | One grouped query for all removed ids. |
| F2 | M | `ProjectRepository.ToDto` computes `MemberCount` and `TaskCount` as correlated subqueries per project row; the list is not paged. [code] | Page the list; keep counters on the project row or use a grouped join. |
| F3 | M | `GetDetailsAsync` returns every task of the project. [code] | Page or cap the tasks in details; use `GET /api/tasks?projectId=...&page=...`. |
| F4 | M | `DashboardService` runs four queries sequentially (a `DbContext` is not thread-safe, so no simple parallel await). [code] | Merge the two project counts (`COUNT(*) FILTER`); cache the summary. |
| F5 | M | `CountByStatusAsync` scans all live tasks with a `GROUP BY`. [code] | Cache 15-60 s, counters, or a materialized view. |
| F6 | M | The overdue query uses the plain `DueDate` index, then discards many Done rows. [code] | Partial index on `DueDate` where `Status <> 'Done'` and `DeletedAt IS NULL`. |
| F7 | L | Expected failures are exceptions (slow under floods). [code, estimate] | Rate limiting; change the pattern only if a profile shows it. |
| F8 | L | Every rejected request is logged at Information. [code] | Lower level or sample. |
| F9 | L | Each write re-reads its DTO after saving. [code] | Build the response from the saved entity. |
| F10 | L | 32-bit keys (see D9). [code] | Decide early if hundreds of millions of rows are possible. |
| F11 | L | Adding an enum value replaces a CHECK constraint with a lock (see D13). [code] | `NOT VALID` then `VALIDATE`. |
| F12 | M | Deleting a project or employee loads the affected rows as tracked entities. [code] | Set-based update in the same transaction, or a background job. |
| F13 | M | `GET /api/employees` returns all employees and searches two columns with `ILIKE`. [code] | Paging, lookup endpoint, trigram index. |
| F14 | M | Login hashing (PBKDF2) caps sign-ins per second per core. [code, measured] | Rate limit, longer tokens or refresh tokens, SSO. |

### A2.11 Performance ideas (P)
| Id | Idea |
|---|---|
| P1 | Combine the dashboard queries into one round trip. |
| P2 | Compiled queries (`EF.CompileAsyncQuery`) and Npgsql auto-prepare for the hottest reads. |
| P3 | Project details as one `jsonb_agg` query instead of three. |
| P4 | Stream large exports with `IAsyncEnumerable<T>` and `Utf8JsonWriter`. |
| P5 | Source-generated JSON (`JsonSerializerContext`). |
| P6 | Output caching with tags, per user and role, invalidated on write. |
| P7 | Counters maintained by triggers instead of counting on read. |
| P8 | Materialized views for dashboards and reports. |
| P9 | BRIN, partial and covering (`INCLUDE`) indexes. |
| P10 | Trigram or full-text search and keyset paging. |
| P11 | Drop the post-save re-read. |
| P12 | Read-replica routing for lists. |
| P13 | ReadyToRun or native AOT startup (trade-offs with EF Core). |

### A2.12 Feature enhancements (backend ideas)
- **Tasks and projects:** comments and @mentions; attachments (object storage, pre-signed URLs); subtasks, checklists, dependencies; labels and custom fields; estimates and time tracking; manual ordering and board positions; recurring tasks and templates; milestones, sprints, releases, calendar feed (ICS); approvals and configurable workflows; archive instead of delete; clone and move tasks.
- **People:** teams and departments as entities, manager hierarchy, delegated administration, per-project roles, guests, capacity and leave, profile (time zone, language, avatar, notification preferences).
- **Notifications and integration:** email and in-app notifications with preferences and digests, real-time updates (SignalR), webhooks, API keys, CSV and Excel import and export, chat and calendar integrations.
- **Reporting:** burndown, velocity, cycle and lead time, workload, overdue trends, scheduled reports.
- **Administration:** audit viewer, personal-data export, anonymisation, retention settings, bulk employee import, invitations, SSO and SCIM, support impersonation with audit.
- **Internationalisation:** translatable messages and labels, locale-aware formats.

---

## A3. What was measured

All numbers: Release build, no debugger, `TaskManagementDb_perf` (1 Admin, 50 employees, 200 projects, about 19,600 live tasks), warnings-only logging, load generator (k6 in Docker), API and PostgreSQL on one PC. [measured]

### A3.1 Single-request medians (15 requests each)
| Endpoint | Saved baseline | Latest run | Payload |
|---|---|---|---|
| Dashboard (Admin) | 15 ms | 10 ms | 1 KB |
| Tasks, one page of 25 (Admin) | 16 ms | 14 ms | 7 KB |
| Projects (Admin, 200) | 32 ms | 22 ms | 45 KB |
| Employees (Admin) | 5 ms | 3 ms | 7 KB |
| Tasks by project | 5 ms | 3 ms | 27 KB |
| Tasks `search=alpha` | 25 ms | 17 ms | 671 KB |
| Tasks status + priority | 10 ms | 7 ms | 476 KB |
| **Tasks, all, unpaged (Admin)** | 72 ms | 54 ms | **5.5 MB** |
| Tasks, own (Employee) | 6 ms | 4 ms | 97 KB |
| Projects, own (Employee) | 14 ms | 8 ms | 9 KB |

Every endpoint was 10-35% faster than the saved baseline. No performance-related backend change was made in between, so this is machine state or noise until repeated.

### A3.2 Smoke test (1 user)
77 of 77 checks passed, 0% failures, p95 308 ms (threshold 1 s).

### A3.3 Mixed load (3.5 minutes; 20 employees, 4 admins, 1 login per second)
| Measure | Result | Threshold | Outcome |
|---|---|---|---|
| Requests / failures | 18,382 / 0 (87 req/s) | rate < 1% | Passed |
| Reads (p95) | 130 ms | 300 ms | Passed |
| Writes (p95) | 51 ms | 500 ms | Passed |
| Login (p95) | 459 ms | 800 ms | Passed |
| Unpaged all-tasks list (p95) | 7.6 s | 3 s | **Failed** |

The unpaged list is the known hot spot (5.5 MB per response; four admins on it at once saturate CPU and memory). The Tasks page itself uses paging (about 7 KB, 14 ms). An earlier run (20 November) is **not comparable**: it used an older script version without paged requests and a lower request rate.

### A3.4 Other measurements recorded in the project
- A `(CreatedAt DESC, TaskItemId DESC)` index cut the paged list query from 7.7 ms to 0.15 ms (test only; not applied, needs a migration).
- Response compression: -84% bytes, but +50% CPU and about +45 ms on localhost (worthwhile only over a real network); gzip beat brotli at the fast level.
- Login about 96 ms single-user (PBKDF2); this caps sign-ins per second.
- Front end (Lighthouse, production build, signed in): scores 91-100 on every route; the layout-shift root cause was fixed; route-level code splitting measured worse and was reverted; `preconnect` showed no effect on localhost.

---

## A4. Scaling triggers and responses

Condensed from `SCALING-GUIDE.md`. Act only when the trigger fires.

| Scenario | Trigger | First responses |
|---|---|---|
| Data grows (200,000 to millions of tasks) | Paged list p95 over 100 ms; sequential scans in `EXPLAIN`; slow count; unpaged lists above 1 MB | Index `(CreatedAt DESC, TaskItemId DESC)`; composite indexes for real filters; page every list; keyset paging; avoid exact counts on every page; trigram or full-text search; cached counts; archive old soft-deleted rows; partitioning last |
| More concurrent users | Read p95 over 300 ms or write p95 over 500 ms in the mixed test; thread-pool queue; pool timeouts | Connection budget (`instances x pool size` below `max_connections`); PgBouncer; `AddDbContextPool`; short-lived caches; compression behind a real network; read replica; rate limits |
| Several API instances | Zero-downtime deploys or one server is not enough | Same JWT key everywhere with rotation; load balancer with health checks; migrations as a separate deploy step; one-instance background jobs; NTP |
| Login storms | Login p95 over 800 ms; CPU saturated | Rate limit per IP and email; refresh tokens or longer tokens; SSO; never weaken the hash |
| Session check cost (CMP-001) | Re-enabling it | One indexed lookup per request; cache 30-60 s; or security stamp; or refresh tokens |
| Write contention | Two editors overwriting each other | Concurrency token, `409`, `ETag`; set-based updates for large cascades; batching; idempotency keys |
| Reports slow the app | Heavy queries on the primary | Read replica or reporting copy; materialized views; statement timeouts; streamed or asynchronous exports |
| Background work and notifications | Email, reminders, real-time updates | Outbox table plus worker; scheduler with persistence; SignalR with a backplane; retries with backoff and a dead-letter queue |
| Spikes (morning peak) | Everyone signs in at 9:00; tokens all expire at 10:00 | Jittered or sliding expiry, refresh tokens, cache-stampede protection, scheduled scale-out, JIT warm-up |
| Failures | Database down or slow; instance dies; bad deploy or migration; key rotation; clock skew | Health checks, timeouts, circuit breakers, load shedding, rollback, expand-and-contract migrations, `lock_timeout`, key sets, NTP |
| Multi-tenant future | Several companies in one deployment | `TenantId` everywhere, query filters, row-level security, tenant-aware caches |

**Sizing examples [estimate]** (30% of users active at once, 6 requests per user per minute, safety factor 3): 100 users about 9 req/s; 1,000 users about 90 req/s (around the locally measured level); 10,000 users about 900 req/s (several instances, a replica, PgBouncer, caching); 100,000 users about 9,000 req/s (autoscaling, caching tier, search index, partitioning, queues). A paged list is about 7 KB (900 req/s is about 50 Mbit/s); one unpaged task list is 44 Mbit, so paging comes before almost every other optimisation.

---

## A5. Design and abstraction review

**Already correct:** repositories and a unit of work behind interfaces; `ICurrentUser`, `IJwtTokenService`, `IPasswordHasher`, `TimeProvider` as abstractions; one interface per service so controllers depend only on Application; projections instead of entities in reads; one `ApplyFilters` for both the list and its count; thin controllers; options validation at start.

**Worth doing (small, low risk):**
1. Behaviour methods on entities (`SoftDelete`, `Unassign`) so invariants such as "deleted means inactive" are visible in code (C7, M2). Note: Domain cannot throw Application exceptions; keep these to simple state changes or move the exceptions into Domain.
2. One shared guard for "employee exists, is live and active" (an extension method on `IEmployeeRepository`) (M1).
3. A data-scope property on `ICurrentUser` (`ScopeEmployeeId`, null for Admin) and one `EnsureCanAccess(task)` check (M1, S20).
4. One normalisation helper for text and email (M1).
5. Consistent `*Projections` classes (M6).
6. Cleanups: rename the clashing `ValidationException`, remove dead code, align namespaces and folder names (M3, M7).

**Not recommended yet:** a generic repository (your rules forbid it and it leaks query shape), MediatR/CQRS, AutoMapper, FluentValidation, specification pattern, a result type replacing exceptions, domain events, decorators for logging or caching, bulk `ExecuteUpdate` inside repositories (it breaks the one-save-per-use-case transaction guarantee).

**When a new interface pays off:** when you can name the second implementation or the test double (`IEmailSender`, `INotifier`, a clock, a payment gateway). If you cannot name it, wait; extracting an interface later is a small refactor.

---

## A6. Roadmap

Order matters: tests first, so every later change has a safety net.

**Tier 1: wrong data, security, safety net**
1. T1-T3 Automated tests (services, authorisation matrix, one test per rule).
2. S2 Bootstrap for the first Admin.
3. S1 Password change and reset.
4. C5 and S9 Re-enable the session check with a short cache; token revocation story.
5. S6 and S7 Login rate limiting, lockout, equal timing for unknown emails.
6. C2 Optimistic concurrency (`xmin`), `409` and `ETag`.
7. C1 Close the assignee-is-a-member race (constraint or locks).
8. C4 Last-Admin guard.
9. R9 Backups and a tested restore.

**Tier 2: robustness**
10. A1-A5 One error contract with `traceId`, codes, ProblemDetails for 401/403, 503 and 409 mappings.
11. S17-S19 Input limits, deep-paging cap, mandatory paging.
12. R1-R4 and S15 Health checks, timeouts, pool settings, retries, forwarded headers.
13. C10, C11, V1 Date rules, status transitions with `CompletedAt`, trim before validating.
14. D1 and D2 Timestamps and status history.
15. O1-O3 and S21 Structured logs, correlation id, audit log.
16. C12 Deactivation policy.

**Tier 3: structure and performance**
17. M1-M3, M7, M10 Remove duplication, entity behaviour, rename the clashing exception, delete dead code, architecture tests.
18. D8, D17, P1 and `SCALING-GUIDE.md` 3.1 Indexes, better search, merged dashboard query, batched member-removal counts.
19. Page project, employee and project-detail lists; add a lookup endpoint.
20. S4, S5, S10 Rehash on login, higher cost or Argon2id, key id and rotation.
21. A6-A9 Versioning, envelope, richer filters, relationship endpoints, `PATCH`.

**Tier 4: when a need appears**
22. Section A2.12 features.
23. Scale and platform items in A4 (Redis, replica, PgBouncer, partitioning, search engine, outbox, multi-tenancy, SSO).

**Decisions needed from the owner before building:** second Admin and role changes; restore of deleted records; interceptor-based soft delete (conflicts with the explicit-delete rule); retention and anonymisation policy; whether paging becomes mandatory (a breaking change); token strategy (short tokens plus refresh versus cached session check).

---

## A7. Verification status and open questions

**Verified in this project**
- The API builds with 0 warnings and 0 errors after the latest change (CORS).
- Contract and endpoint checks run earlier: 20/20 endpoints, the front-end-versus-API check (66), the endpoint matrix (59), and 62/62 requests in the Postman collection.
- CORS in Development: preflight 204 with `Access-Control-Allow-Origin: *` from six different origins; the paging header exposed; error responses still carry the CORS header; a Production-like run allowed only the configured origin.
- Performance numbers in A3.

**Not verified**
- Every `[framework]` item (for example whether framework 401/403 responses have a body).
- Tuning options in B-sections and `SCALING-GUIDE.md` section 15 (none tried here).
- Replicas, PgBouncer, Redis and partitioning (not set up here).
- Production capacity (all measurements are from one PC).
- Whether the saved baseline in `scenarios.md` was taken under the same machine conditions as the latest run.

**Open questions for the project owner**
1. Is the system staying local-only? Many Tier 1 and 2 items matter most when it is not.
2. Who creates the first Admin, and how should a lost Admin password be recovered?
3. How long after deactivation may a token keep working (this decides the session-check design)?
4. How long should soft-deleted data be kept, and must it be anonymised on request?
5. Do any external consumers (scripts, mobile apps, partners) exist or are planned (this decides versioning and error codes)?

---

# PART B: GENERAL BACKEND PLAYBOOK

Applies to most web APIs and services, in any language, with .NET and PostgreSQL examples where useful. Each section is: the idea, the options with trade-offs, common mistakes, and a checklist. Numbers given as "typical" are rules of thumb; check the current standard before relying on them.

## B1. Architecture and design principles

### B1.1 Pick the simplest structure that survives the next two years
| Style | What it is | Good when | Watch out |
|---|---|---|---|
| **Layered (N-tier)** | Presentation, business, data layers | Small apps, CRUD-heavy | Business logic leaking into controllers or the data layer |
| **Clean / Onion / Hexagonal** | Domain at the centre; infrastructure depends inward through interfaces | Rules matter, testability matters, infrastructure may change | Interface-per-class ceremony; mapping boilerplate |
| **Vertical slices** | Code grouped per use case (request, handler, validation, data access together) | Many independent features, several developers | Shared rules can be duplicated; needs discipline |
| **Modular monolith** | One deployable, strongly separated modules with explicit contracts | Medium systems; wish to keep microservices as an option | Boundaries erode without tests that enforce them |
| **Microservices** | Independently deployable services with their own data | Many teams, very different scaling or release needs | Distributed-system costs: network failure, consistency, observability, deployment complexity |
| **Serverless / functions** | Event-driven short-lived units | Spiky, event-based, low-ops workloads | Cold starts, limits on duration and connections, local testing |
| **Event-driven / CQRS / event sourcing** | Changes published as events; separate read models; state as an event log | High audit needs, many consumers, complex read shapes | Eventual consistency, versioning of events, operational cost; event sourcing is rarely worth it just for audit (a history table is usually enough) |

**Rule of thumb:** start with a well-structured monolith; split a module out only when a measured need (team size, scaling profile, release cadence) forces it.

### B1.2 Principles that hold up
- **Dependencies point inward** (domain knows nothing of web, database or frameworks).
- **Separate "what" from "how":** services express business rules; repositories and adapters hide storage and external systems.
- **Make invalid states unrepresentable:** types (enums, value objects), database constraints and required members beat comments.
- **One source of truth per rule;** where a rule must exist in two layers (for example validation in the API and a database constraint), the lower layer is the safety net, the upper layer gives the friendly message.
- **Fail fast, fail loudly, fail clearly:** validate configuration at start; return precise errors; never swallow exceptions.
- **Prefer boring technology** unless a clear need justifies something new.
- **Design for deletion:** code that is easy to remove is easy to change.
- **Keep operations in mind from day one:** logs, metrics, health, configuration, rollbacks.

### B1.3 Design-pattern cheat sheet (with the case against)
| Pattern | Use it for | Do not use it when |
|---|---|---|
| Repository | Hide persistence, enable testing of services | The ORM already is your abstraction and you only forward calls; a generic `IRepository<T>` that leaks `IQueryable` |
| Unit of Work | One transaction per use case | You call `SaveChanges` from many places |
| Specification / query object | Reusable, composable filters | One simple filter method is enough |
| Factory / Builder | Complex construction, invariants at creation | A constructor with named arguments is enough |
| Strategy | Swappable algorithms (pricing, notification channel) | Only one implementation exists and none is planned |
| Decorator | Cross-cutting behaviour on one interface (caching, logging, retry) | Middleware or pipeline behaviour already covers it |
| Mediator / handler per request | Pipeline of validation, logging, transaction | A few services are simpler; check licensing of the library |
| Domain events | Decouple side effects | The side effect must succeed or fail with the main change (then use the same transaction or an outbox) |
| Outbox / inbox | Reliable messaging with a database | No messaging exists |
| Saga / process manager | Multi-step work across services | A single database transaction can do it |
| Result type | Expected failures without exceptions | Few failure paths; exceptions mapped in one place are fine |
| Options pattern | Typed, validated configuration | Never skip it |
| Circuit breaker / bulkhead / retry | Remote dependencies | Local deterministic calls |
| Anti-corruption layer | Isolate a messy external model | The external model is clean and stable |

### B1.4 Layering mistakes seen everywhere
- Business rules in controllers or in SQL triggers nobody remembers.
- Entities returned from APIs (leaks columns, breaks on schema change, mass assignment risk).
- A "service" per table that only forwards to a repository.
- Static helpers with hidden dependencies (time, random, environment).
- Catching `Exception` to log and continue.
- Shared "Common" projects that become a dumping ground.

---

## B2. API design

### B2.1 Resource design
- Use nouns and hierarchy where ownership is real (`/projects/{id}/tasks`), but avoid deep nesting (two levels is usually enough).
- Use plural collections, stable identifiers, consistent casing (JSON camelCase or snake_case, never mixed).
- Verbs belong to the HTTP method. For actions that are not CRUD use a sub-resource or an action path (`POST /orders/{id}/cancel`) and document it as a command.
- **Do not leak storage:** DTOs, not entities; include only what the client needs; keep write models and read models separate when they differ.

### B2.2 HTTP methods and status codes
| Method | Meaning | Idempotent | Safe |
|---|---|---|---|
| GET | Read | Yes | Yes |
| HEAD / OPTIONS | Metadata / capabilities | Yes | Yes |
| POST | Create or run a command | No (unless an idempotency key is used) | No |
| PUT | Replace a resource | Yes | No |
| PATCH | Partial update | Not guaranteed (JSON Patch can be, depending on operations) | No |
| DELETE | Remove | Yes (a second call may return 404 or 204; be consistent) | No |

| Code | Use for |
|---|---|
| 200 OK | Success with a body |
| 201 Created | New resource; send `Location` |
| 202 Accepted | Work accepted, not finished (give a status URL) |
| 204 No Content | Success without a body (delete, some updates) |
| 304 Not Modified | Conditional GET matched |
| 400 Bad Request | Malformed or invalid input |
| 401 Unauthorized | Not authenticated (missing or bad credentials) |
| 403 Forbidden | Authenticated but not allowed |
| 404 Not Found | Missing (also used to hide existence when 403 would leak it) |
| 405 / 406 / 415 | Wrong method / not acceptable / unsupported media type |
| 409 Conflict | State conflict (duplicate, version mismatch, rule violation) |
| 410 Gone | Permanently removed |
| 412 Precondition Failed | `If-Match` / `If-Unmodified-Since` failed |
| 413 / 414 | Body or URL too large |
| 422 Unprocessable Content | Well-formed but semantically invalid (some teams use 400 instead; be consistent) |
| 423 / 428 | Locked / precondition required |
| 429 Too Many Requests | Rate limited; send `Retry-After` |
| 500 Internal Server Error | Unexpected bug; generic message, details only in logs |
| 502 / 503 / 504 | Bad gateway / unavailable (overload, maintenance; send `Retry-After`) / upstream timeout |

### B2.3 Errors
- Use **RFC 9457 (Problem Details)**: `type`, `title`, `status`, `detail`, `instance`, plus extensions: `traceId`, `errors` (field to messages), and a stable machine-readable `code`.
- One error shape for every failure, including framework-generated ones (validation, 401, 403, 404, 415, 413).
- Never expose stack traces, SQL, internal names or whether an account exists.
- Messages for humans, codes for programs; do not make clients parse text.

### B2.4 Pagination, filtering, sorting
| Pagination | How | Pros | Cons |
|---|---|---|---|
| Offset (`page`, `pageSize`) | `OFFSET n LIMIT m` | Simple, random access, "page 5 of 20" | Slow for deep pages; rows shift when data changes (duplicates or gaps) |
| Keyset / cursor | `WHERE (sort, id) < (last)` ORDER BY ... LIMIT m | Constant speed, stable under inserts | No random access; needs a unique tie-breaker and a matching index |
| Time/ID window | `since`, `until` | Good for feeds and syncing | Needs monotonic keys |
- Always cap page size; always give an explicit, stable sort (tie-break on the key); return total counts only when needed (counting is expensive); expose the next cursor or a `Link` header.
- Filtering: use explicit named parameters; validate enums; define combination rules (AND by default); escape user text in `LIKE`; limit search length.
- Sorting: whitelist fields; allow direction (`-field`); never concatenate user input into `ORDER BY`.
- Partial responses (`fields=`) and expansion (`expand=`) reduce chattiness but complicate caching and authorisation; add them only when needed.

### B2.5 Versioning and compatibility
| Strategy | Example | Notes |
|---|---|---|
| URL segment | `/api/v1/tasks` | Most visible and cache-friendly; routing changes between versions |
| Header / media type | `Accept: application/vnd.app.v2+json`, `api-version: 2` | Clean URLs; harder to test in a browser |
| Query string | `?api-version=2` | Easy; can clash with caching rules |
| No versions, additive evolution only | | Works if you only ever add optional fields and never change meaning |

**Compatibility rules:** adding an optional response field or an optional request field is safe; removing or renaming a field, changing a type, changing semantics, tightening validation, changing an error code or making a field required are breaking changes. Tolerant readers on the client side (ignore unknown fields) make additive change easy. Publish a deprecation policy (announce, `Deprecation` and `Sunset` headers, support window).

### B2.6 Reliability features of an API
- **Idempotency keys** for POST that must not duplicate (payments, orders): store key, request hash and response for a window; same key and same body returns the stored response; same key with a different body is a 422/409.
- **Optimistic concurrency:** `ETag` on GET, `If-Match` on PUT/PATCH/DELETE; 412 (or 409) on mismatch; 428 when the header is required but missing.
- **Long-running operations:** return `202 Accepted` with a `Location` of a status resource (`pending`, `running`, `succeeded`, `failed`, with result link); allow cancel; do not hold a request open for minutes.
- **Bulk operations:** per-item results (207-style body) or all-or-nothing with clear semantics; cap the batch size.
- **Rate limiting headers:** `Retry-After`, and optionally `RateLimit-Limit/Remaining/Reset`.
- **Conditional requests and caching:** `ETag`, `Last-Modified`, `Cache-Control`, `Vary`.
- **Webhooks:** signed payloads (HMAC with timestamp to prevent replay), retries with backoff, delivery log, replay endpoint, idempotent event ids.
- **File upload and download:** limit size and type, scan, store in object storage, use pre-signed URLs, stream rather than buffer, resume support for large files (range requests).
- **Time:** ISO 8601 / RFC 3339 in UTC with `Z`; dates without time as `YYYY-MM-DD`; durations as ISO 8601; never local time without an offset.
- **Money:** decimal strings or integer minor units plus currency code; never binary floating point.
- **Identifiers:** opaque strings or GUIDs for public ids; do not expose sequential ids when guessing matters.
- **Null versus missing versus empty:** define them (missing = unchanged for PATCH; null = clear); document it.
- **Content negotiation and compression:** accept `gzip`/`br`; limit request body size; reject unsupported media types with 415.

### B2.7 Documentation and tooling
OpenAPI as the contract (with examples, error responses and security schemes); generate clients and server stubs where useful; lint the spec; diff it in CI to detect breaking changes; keep a changelog; provide a sandbox and sample requests (a Postman or HTTP-file collection that is tested in CI).

### B2.8 API style alternatives
| Style | Strengths | Weaknesses |
|---|---|---|
| REST/JSON | Ubiquitous, cacheable, simple | Over- and under-fetching; many round trips for rich screens |
| GraphQL | Client-chosen shapes, one round trip | Caching, authorisation per field, query cost control, N+1 on the server |
| gRPC | Fast, typed, streaming, great service-to-service | Browser support needs a proxy; less human-friendly |
| WebSockets / SSE / SignalR | Real-time push | Connection state, scaling needs a backplane, proxies and timeouts |
| OData | Rich querying out of the box | Large surface to secure; easy to create expensive queries |
| BFF | Per-client aggregation, hides internal APIs | One more thing to run |

### B2.9 API checklist
- Consistent naming, casing, error format and pagination everywhere.
- Every list is paged and sorted deterministically; page size is capped.
- Every write validates input, authorisation and business rules in that order, and returns precise errors.
- Idempotency and concurrency stories are defined for creates and updates.
- Status codes follow the table; 401 versus 403 versus 404 is deliberate.
- No entity types in responses; no internal ids or secrets in them.
- Versioning and deprecation policy exist before the first external consumer.
- The OpenAPI document is generated, reviewed, published and diffed.

---

## B3. Authentication and authorisation

### B3.1 Choosing an approach
| Approach | How it works | Good for | Cautions |
|---|---|---|---|
| **Server-side session + cookie** | Session id in an `HttpOnly`, `Secure`, `SameSite` cookie; state on the server | Browser apps on one domain | CSRF protection needed; session store when scaling out |
| **Stateless JWT (access token)** | Signed token carries claims | APIs, mobile, service-to-service | Cannot be revoked before expiry unless you add state; token size; stale claims |
| **Opaque token + introspection** | Random token looked up at an auth server or cache | Revocation and central control | Extra hop or cache |
| **OAuth 2.0 / OpenID Connect** | Delegated authorisation and identity from an identity provider | SSO, third-party access, no password storage | Choose the right flow; operational dependency |
| **API keys** | Long random secret per client | Server-to-server, integrations | Store hashed; rotate; scope and rate-limit; never in URLs |
| **mTLS** | Client certificates | Service-to-service in a private network | Certificate lifecycle |
| **Passkeys / WebAuthn** | Public-key credentials | Phishing-resistant sign-in | Recovery and device loss flows |

**Flows to know:** Authorization Code with PKCE (browser and mobile apps), Client Credentials (machine to machine), Device Code (TVs and CLIs). Do not use the Implicit or Resource Owner Password flows for new work.

### B3.2 Tokens
- Short access tokens (5-15 minutes for sensitive systems) plus **refresh tokens** that rotate on every use, with reuse detection (a reused old refresh token revokes the whole family).
- Put only what authorisation needs in a token (subject, roles or scopes, issuer, audience, expiry, `jti`). Avoid mutable personal data.
- Validate issuer, audience, signature, algorithm (pin it), expiry and not-before; allow small clock skew only.
- Prefer asymmetric signing (RS256/ES256/EdDSA) when more than one party verifies; use `kid` and a key set so keys can rotate without outage.
- Browser storage: an `HttpOnly` cookie protects against script theft but needs CSRF defence; `localStorage`/`sessionStorage` is exposed to any injected script (XSS), so a strict Content-Security-Policy matters.
- Logout means: clear client state, revoke refresh tokens, optionally deny-list the `jti` until expiry.

### B3.3 Passwords
- Store only a slow, salted hash: **Argon2id** (preferred), **bcrypt**, **scrypt** or **PBKDF2**. Typical current guidance (verify against the current OWASP Password Storage Cheat Sheet): Argon2id with about 19 MiB memory, 2 iterations, 1 degree of parallelism as a minimum; bcrypt cost 10 or more; PBKDF2-HMAC-SHA256 about 600,000 iterations (HMAC-SHA512 about 210,000).
- Support **rehash on login** when parameters improve.
- Policy: minimum length (8+, preferably 12+), allow long passphrases and all characters, check against breached or common passwords, no forced periodic rotation without evidence of compromise, no composition rules that encourage patterns.
- Never log, return, email or store passwords in plain text; temporary passwords must be single-use and force a change.
- **Recovery:** single-use, short-lived, hashed reset tokens; do not reveal whether the account exists; invalidate other sessions after a reset.
- **Brute force:** per-account and per-IP rate limits, progressive delay, temporary lockout (beware lockout as a denial-of-service tool), alerts, optional CAPTCHA.
- **Timing:** make "unknown user" and "wrong password" take the same time and give the same message.
- **MFA:** TOTP, WebAuthn, push; protect recovery paths as strongly as the primary path (they are the weak link).

### B3.4 Authorisation models
| Model | Idea | Fits |
|---|---|---|
| RBAC | Roles grant permissions | Small, stable role sets |
| ABAC / policy-based | Decisions from attributes of user, resource and context | Rules like "same department and not archived" |
| ReBAC | Relationships (owner, member, viewer, parent) | Documents, projects, sharing |
| ACLs | Per-object lists | Fine-grained sharing |
| Scopes | Permissions granted to a client or token | OAuth APIs |

Principles: **deny by default**; check on the server on every request; authorise at the **object level** (is this user allowed to touch *this* record?) as well as at the function level; centralise rules (policies and resource handlers) and test them with a role x endpoint x ownership matrix; do not trust claims you did not verify; re-check privileges when they matter (role changes, deactivation); log authorisation failures.

### B3.5 Multi-tenancy and delegation
Tenant id from the verified token, never from a request field; apply it in query filters (and ideally row-level security); tenant-aware caches, rate limits, logs and files; impersonation only with explicit audit and a visible banner; admin actions across tenants need a separate, heavily audited path.

### B3.6 Authentication checklist
- Passwords hashed with a modern algorithm, upgradeable; reset and change flows exist.
- Rate limiting and lockout on sign-in and recovery; uniform responses and timing.
- Tokens short-lived, validated fully, revocable in a defined time; keys rotatable.
- MFA available for privileged users; recovery protected.
- Authorisation deny-by-default, object-level, centrally defined and tested.
- Sessions or tokens end on logout, password change and deactivation.
- An initial administrator can be created safely, and a lost administrator can be recovered by a documented procedure.

---

## B4. Security checklist

### B4.1 OWASP API Security Top 10 (2023) with mitigations
| # | Risk | Typical cause | Mitigation |
|---|---|---|---|
| API1 | Broken object level authorisation | Using an id from the request without checking ownership | Check access per object in one central place; automated tests with two users |
| API2 | Broken authentication | Weak passwords, no rate limit, leaky tokens, long-lived tokens | Section B3 |
| API3 | Broken object property level authorisation | Returning or accepting fields the caller should not see or set (mass assignment) | Explicit DTOs per operation; never bind entities; role-based field filtering |
| API4 | Unrestricted resource consumption | No limits on size, rate, page size, batch size, expensive queries | Rate limits, quotas, body and page caps, timeouts, cost limits, pagination |
| API5 | Broken function level authorisation | Admin endpoints reachable by normal users | Deny by default; role checks on every endpoint; test the matrix |
| API6 | Unrestricted access to sensitive business flows | Automated abuse (ticket scalping, credential stuffing, spam) | Business-level rate limits, device and behaviour checks, CAPTCHA, step-up authentication |
| API7 | Server-side request forgery | The server fetches a user-supplied URL | Allow-lists, block internal address ranges, no redirects, separate network egress |
| API8 | Security misconfiguration | Debug on, open CORS, default credentials, verbose errors, missing headers | Hardened baseline per environment, configuration validation, automated scans |
| API9 | Improper inventory management | Old versions, forgotten test endpoints, undocumented hosts | API inventory, retire old versions, one gateway, documentation per environment |
| API10 | Unsafe consumption of APIs | Trusting third-party data | Validate and limit upstream data, timeouts, TLS, treat as untrusted input |

### B4.2 Injection and input handling
- **SQL:** parameterised queries or ORM expressions only; never concatenate input; escape `LIKE` wildcards (`%`, `_`, `\`) when the user's text must be literal.
- **Command, LDAP, XPath, NoSQL, template, header and log injection:** avoid building commands from input; strip CR/LF from values written to headers or logs.
- **Deserialisation:** never deserialise untrusted data into arbitrary types; limit depth and size; use explicit contracts.
- **XML:** disable external entities and DTDs.
- **Files:** validate content type by content, not by name; generate your own file names; store outside the web root; scan; limit size; beware path traversal (`..`), zip bombs and image decoders.
- **Regular expressions:** avoid catastrophic patterns; use timeouts.
- **Output encoding:** encode for the output context (HTML, JSON, CSV: prefix cells starting with `=`, `+`, `-`, `@` to stop formula injection).
- **Mass assignment:** accept only fields in the DTO for that operation.
- **Open redirect and SSRF:** validate targets against allow-lists.

### B4.3 Transport and browser-related controls
- TLS everywhere; HSTS; modern protocol versions; automated certificate renewal and expiry alerts.
- **CORS:** list exact origins in production; never reflect arbitrary origins with credentials; `AllowAnyOrigin` only where no credentials or cookies exist and only in local development.
- **CSRF:** needed when authentication is automatic (cookies); bearer tokens in the `Authorization` header are not sent automatically, so CSRF is not the concern, XSS is.
- **Headers:** `Content-Security-Policy` (strict for browser-facing hosts), `X-Content-Type-Options: nosniff`, `Referrer-Policy`, `Permissions-Policy`, `Cache-Control: no-store` for sensitive responses.
- **Cookies:** `HttpOnly`, `Secure`, `SameSite=Lax` or `Strict`, narrow scope, short lifetime.

### B4.4 Secrets and configuration
- Never in source control, images, build logs, error messages or front-end bundles. Use a vault or environment injection; rotate; use distinct secrets per environment; give each service its own credentials with least privilege.
- Prevent leaks: pre-commit and CI secret scanning; if a secret was ever committed, treat it as compromised and rotate it.
- Separate database roles (migration, application, read-only reporting).

### B4.5 Supply chain and runtime
- Pin versions; lock files; verify package sources; scan dependencies (`dotnet list package --vulnerable`, `npm audit`, Dependabot or Renovate); generate an SBOM; keep base images small and updated; run containers as non-root with a read-only filesystem and dropped capabilities.
- Build in CI from clean checkouts; sign artefacts; restrict who can deploy.
- Patch the runtime and operating system on a schedule.

### B4.6 Threat modelling (STRIDE) in one page
For each trust boundary ask: **S**poofing (who is calling?), **T**ampering (can data change in transit or at rest?), **R**epudiation (can an actor deny an action: do we audit?), **I**nformation disclosure (what leaks?), **D**enial of service (what is unbounded?), **E**levation of privilege (what bypasses a check?). Write down the assets, the attackers, the entry points and the mitigations; revisit at every new feature that adds an entry point.

### B4.7 Logging and monitoring for security
Log authentication events, authorisation failures, admin actions and configuration changes with who, what, when and from where; never log secrets, tokens, full card numbers or passwords; alert on spikes of 401/403/429, mass deletions, new admin accounts, impossible travel and unusual data volume; keep logs tamper-resistant and retained per policy.

### B4.8 Security checklist per release
- Dependencies scanned and updated; no critical findings open.
- Authorisation matrix tests pass.
- No secrets in the repository or images.
- Error responses reviewed for leaks.
- Rate limits and size limits in place on every public endpoint.
- New endpoints added to the inventory and to the threat model.
- Penetration test or equivalent review before first public exposure and after major changes.

---

## B5. Databases

### B5.1 Modelling
- Normalise to third normal form first; denormalise deliberately, with a reason and a way to keep copies in sync.
- Every table: a primary key, created and updated timestamps, and (where useful) who changed it. Use foreign keys, unique constraints and CHECK constraints so the database rejects impossible data even if the code has a bug.
- Choose key types deliberately:
| Key | Pros | Cons |
|---|---|---|
| Auto-increment integer / bigint | Small, fast, index-friendly | Guessable; cannot be generated offline or across systems; 32-bit overflow at about 2.1 billion |
| Random UUID (v4) | Globally unique, generated anywhere | Random inserts fragment indexes; larger |
| Time-ordered UUID (v7) / ULID | Unique and roughly sorted | Slightly larger than bigint; newer library support |
- Money: `numeric(p,s)` (fixed-point) or integer minor units; never `float`. Time: store instants in UTC (`timestamptz`), dates without time as `date`, and keep the time zone as a separate field when the local meaning matters. Text: set sensible maximum lengths; consider case-insensitive types (`citext`) or functional indexes for emails.
- Enumerations: database enum types, lookup tables with foreign keys (extensible by data), or text plus CHECK (what this project does); each has migration costs when values change.
- Nullable columns mean "unknown or not applicable"; avoid using NULL to mean several things.
- Soft delete trade-offs: keeps history and allows restore, but every query must filter, unique constraints need partial indexes, data grows, and privacy erasure becomes harder. Alternatives: archive tables, temporal tables, an audit log.
- Multi-tenancy models: shared tables with a tenant id (cheapest, needs strict filters and row-level security), schema per tenant, database per tenant (strongest isolation, most operations).
- Hierarchies: adjacency list (simple, recursive queries), materialised path, nested sets, closure table; pick by read/write ratio.
- Flexible data: `jsonb` for genuinely variable attributes (indexable with GIN) but keep core fields as columns.

### B5.2 Indexes
| Index type (PostgreSQL) | Use for |
|---|---|
| B-tree (default) | Equality, range, sorting |
| Hash | Equality only (rarely better than B-tree) |
| GIN | `jsonb`, arrays, full-text, trigram |
| GiST / SP-GiST | Geometric, range, nearest-neighbour |
| BRIN | Huge append-only tables ordered by time or id (tiny index) |
| Partial | Only rows matching a condition (live rows, open tasks) |
| Expression | Searching on `lower(email)` or computed values |
| Covering (`INCLUDE`) | Index-only scans |
| Unique | Enforcing rules, not only speed |

Rules of thumb: index foreign keys and the columns you filter and sort by; **column order matters** in composite indexes (equality columns first, then range or sort columns); match the index to `WHERE` plus `ORDER BY`; every index costs write time, disk and vacuum work, so drop unused ones (`pg_stat_user_indexes`); build on live tables with `CREATE INDEX CONCURRENTLY`; wildcard searches with a leading `%` cannot use a B-tree.

### B5.3 Query practice
- Read the plan: `EXPLAIN (ANALYZE, BUFFERS)`. Look for sequential scans on big tables, large gaps between estimated and actual rows (stale statistics: run `ANALYZE`), sorts that spill to disk, nested loops over large sets.
- **N+1 queries:** load related data with a join, a projection or one batched query instead of a query per row.
- Select only needed columns; avoid `SELECT *` in application code; page everything; cap `IN` list sizes; avoid functions on indexed columns in `WHERE`.
- Use set-based statements for bulk work; batch inserts (`COPY` for very large loads).
- Avoid long transactions and interactive transactions that wait on users or remote calls.
- Know your ORM: tracked versus untracked queries, client evaluation, lazy loading, cartesian explosion with multiple includes, and what SQL it generates (log it in development).

### B5.4 Transactions and isolation (PostgreSQL)
| Level | Prevents | Still allows | Note |
|---|---|---|---|
| Read Committed (default) | Dirty reads | Non-repeatable reads, phantoms, lost updates, write skew | Each statement sees data committed before it started |
| Repeatable Read (snapshot) | Dirty and non-repeatable reads, phantoms | Write skew | May abort with a serialization failure; retry |
| Serializable (SSI) | All anomalies | (aborts instead) | Must retry on error `40001` |
Common remedies: `SELECT ... FOR UPDATE` / `FOR SHARE` to lock rows you decide on; `SKIP LOCKED` for work queues; atomic updates (`UPDATE ... SET n = n + 1`); unique constraints; advisory locks; optimistic concurrency tokens (`xmin` or a version column). Keep transactions short and always lock in a consistent order to avoid deadlocks (`40P01`: retry).

### B5.5 Migrations
Rules: schema changes only through versioned migrations stored in source control; migrations are forward-only in production (write a new one to undo); test them on an empty database and on a copy of production-sized data; never edit an applied migration.

**Safe patterns on PostgreSQL (verify per version):**
| Change | Safe approach |
|---|---|
| Add a nullable column | Instant |
| Add a column with a constant default | Instant on modern versions (11+) |
| Make a column `NOT NULL` | Add a `CHECK (col IS NOT NULL) NOT VALID`, `VALIDATE CONSTRAINT`, then set `NOT NULL` |
| Add an index | `CREATE INDEX CONCURRENTLY` (outside a transaction) |
| Add a foreign key | `ADD CONSTRAINT ... NOT VALID`, then `VALIDATE CONSTRAINT` |
| Add a CHECK constraint | `NOT VALID` then `VALIDATE` |
| Rename a column or table | Expand-and-contract: add new, write both, backfill in batches, switch reads, remove old |
| Change a column type | Often rewrites the table; use a new column and backfill, or choose a compatible change (widening `varchar` does not rewrite) |
| Drop a column | First stop all code using it, deploy, then drop |
| Backfill data | In small batches with pauses; never in one giant transaction |
Set `lock_timeout` for migrations (fail fast rather than block traffic) and `statement_timeout` for safety. Make code compatible with both the old and the new schema during rollout (expand, deploy, contract).

### B5.6 Operations
- **Connections:** each connection is a process; keep the total (instances x pool size) under `max_connections`; use a pooler (PgBouncer) at scale.
- **Vacuum and bloat:** heavy updates and deletes create dead rows; autovacuum must keep up; watch long transactions (they block cleanup); `idle_in_transaction_session_timeout` kills forgotten ones.
- **Statistics:** `ANALYZE` after bulk loads; raise statistics targets for skewed columns; extended statistics for correlated columns.
- **Memory and I/O settings:** `shared_buffers`, `work_mem`, `effective_cache_size`, `maintenance_work_mem`, `max_wal_size`, `random_page_cost` for SSD: tune from measurements.
- **Replication and high availability:** physical streaming replicas for failover and reads (watch lag); logical replication for selective copies or upgrades; automatic failover with fencing to avoid two primaries (split brain).
- **Backups:** base backup plus continuous WAL archiving for point-in-time recovery; logical dumps for portability; encrypted copies in another location; **restore tests on a schedule**; a documented recovery time and recovery point.
- **Partitioning:** by time or tenant for very large tables, to drop old data cheaply and prune scans; costs: more complex keys and migrations. **Sharding** across servers is a last resort.
- **Monitoring:** connections, replication lag, cache hit ratio, slow queries (`pg_stat_statements`), table and index size and bloat, autovacuum activity, disk and WAL growth, locks.

### B5.7 Database checklist
- Every rule that must always be true is a constraint, not only code.
- Every foreign key and every common filter or sort has a supporting index.
- Every list query is bounded (page size cap) and has a deterministic order.
- Migrations are reviewed for locks, tested on realistic data, reversible by a new migration.
- Backups run, are encrypted, and have been restored in a test within the last quarter.
- Connection budget documented; slow query log or statement statistics enabled.

---

## B6. Concurrency and consistency

### B6.1 Catalogue of races and their cures
| Problem | Example | Cure |
|---|---|---|
| **Check-then-act (TOCTOU)** | "email free?" then insert; "project exists?" then insert task | Make the database enforce it (unique or foreign key), or lock the parent row, or retry on constraint failure |
| **Lost update** | Two users edit the same record; the second silently overwrites | Optimistic concurrency token (`ETag`/version/`xmin`), 409 or 412 |
| **Double submit** | User clicks twice; client retries a timeout | Idempotency key; disable the button; natural unique key |
| **Write skew** | Two doctors both go off call because each saw the other on call | Serializable isolation, or lock the set of rows the decision depends on, or a constraint that encodes the rule |
| **Phantom read** | A count changes between two reads in one transaction | Repeatable read or serializable, or lock the range |
| **Deadlock** | Two transactions lock the same rows in different order | Consistent lock order; short transactions; retry on `40P01` |
| **Hot row / counter contention** | Everyone updates the same counter | Sharded counters, append-only events then aggregate, or buffering |
| **Stale cache** | Cache returns old data after a write | Invalidate on write, short TTL, versioned keys |
| **Duplicate processing** | A message is delivered twice; a scheduled job runs on two instances | Idempotent consumers (processed-message table), distributed lock or leader election, `SELECT ... FOR UPDATE SKIP LOCKED` |
| **Out-of-order events** | An "updated" event arrives before "created" | Sequence numbers, per-key ordering, version checks |
| **Read-your-writes violation** | A replica serves data older than the user's last write | Read from the primary after a write, or session-sticky routing, or token with the log position |
| **Clock-based bugs** | Comparing timestamps from different machines | Use database time or logical clocks; sync clocks; never rely on wall clocks for ordering across machines |
| **Check constraint on aggregates** | "no more than 5 tasks per project" | Lock the parent, or enforce with a trigger and a lock, or accept and reconcile |

### B6.2 Consistency across systems
- **Distributed transactions (2PC)** are rarely worth the cost. Prefer: one database transaction where possible; otherwise the **outbox pattern** (write the state change and the outgoing message in the same local transaction, then publish reliably) and **idempotent consumers** (inbox/processed-id table).
- **Sagas:** a sequence of local transactions with compensating actions for failure (orchestrated by a coordinator or choreographed by events). Design each step to be retryable and each compensation to be safe to run twice.
- **Exactly-once delivery does not exist** end to end; aim for at-least-once delivery plus idempotent handling.
- **Eventual consistency:** decide what users see in the gap, show state ("processing"), and provide reconciliation jobs that detect and repair drift.
- **CAP and PACELC:** under a network partition you choose consistency or availability; with no partition you still trade latency for consistency. Decide per feature (a bank balance versus a "last seen" timestamp).

### B6.3 In-process concurrency (any language)
- Treat shared mutable state as a bug: prefer immutability and per-request objects.
- Async code: never block on async calls (deadlocks and thread-pool starvation); pass cancellation tokens everywhere; limit parallelism (`SemaphoreSlim`, bounded channels); do not fire-and-forget without error handling and a lifetime owner.
- Locks: smallest scope, never hold across `await` or I/O; prefer concurrent collections or message passing; avoid double-checked locking mistakes.
- Singletons that hold state need thread safety; anything scoped to a request must not be captured by a singleton (captive dependency).

---

## B7. Caching

### B7.1 Where to cache
| Layer | Examples | Notes |
|---|---|---|
| Browser | `Cache-Control`, `ETag` | Free; `private` for user data |
| CDN / edge | Static assets, public API responses | Use `Vary` correctly; purge by key or tag |
| Reverse proxy / gateway | Shared responses | Never cache authenticated responses without user-aware keys |
| Application memory | `IMemoryCache`, Caffeine, lru | Per instance; stale across instances |
| Distributed cache | Redis, Memcached | Shared; network hop; a new failure mode |
| Database | Buffer cache, materialised views, summary tables | Precomputation as caching |

### B7.2 Patterns
| Pattern | How | Good for | Risk |
|---|---|---|---|
| Cache-aside | App reads cache, on miss loads and stores | General use | Stale data; stampede on expiry |
| Read-through | Cache loads on miss | Simpler app code | Cache library coupling |
| Write-through | Write to cache and store together | Read-after-write consistency | Slower writes |
| Write-behind | Write to cache, flush later | Very high write rate | Data loss on crash |
| Refresh-ahead | Reload before expiry | Predictable hot keys | Wasted work |
| Stale-while-revalidate | Serve stale while refreshing | Dashboards | Bounded staleness must be acceptable |

### B7.3 Problems and cures
- **Stampede (thundering herd):** many requests recompute at expiry. Use single-flight (one computation per key), jittered TTLs, locks with short timeouts, stale-while-revalidate.
- **Penetration:** requests for keys that never exist hit the database every time. Cache negative results briefly; validate ids; use a Bloom filter for huge key spaces.
- **Hot keys:** one key gets most traffic. Replicate, add a local cache in front, shard the key.
- **Invalidation:** the hard part. Options: TTL only (simple, stale), invalidate on write (precise, easy to forget), event-driven invalidation, versioned keys (`user:42:v7`). Document the maximum staleness you accept.
- **Cache poisoning and leaks:** include everything that varies the response in the key (user, role, language, tenant, query); never cache a response containing another user's data under a shared key.
- **Sizing and eviction:** set limits and an eviction policy (LRU/LFU); monitor hit ratio, evictions, memory and latency.
- **Fail open:** the system must work (slower) if the cache is down; never make the cache the only copy of important data.
- **What not to cache:** authorisation decisions beyond a short, accepted window, highly volatile data, data cheaper to compute than to fetch, secrets in shared caches.

---

## B8. Messaging and asynchronous work

### B8.1 Choosing a mechanism
| Need | Use |
|---|---|
| Do something after the response, reliably | Outbox table plus a worker, or a persistent job queue |
| Fan-out to many consumers | Topics / pub-sub |
| Work distribution to workers | Queue with competing consumers |
| Ordered, replayable history of events | Log/stream (Kafka-style) |
| Scheduled and recurring work | Scheduler with persistence and single-run guarantees |
| Real-time to browsers | WebSockets, Server-Sent Events, long polling |

### B8.2 Delivery guarantees and design rules
- **At-most-once** (may lose), **at-least-once** (may duplicate; the practical default), **exactly-once** (achievable only within one system or with idempotent processing).
- Make every consumer **idempotent**: record processed message ids, or design operations so repeats are harmless (set rather than increment).
- **Retries** with exponential backoff and jitter; cap attempts; move failures to a **dead-letter queue** with an alert and a replay tool.
- **Poison messages:** do not let one bad message block a queue; isolate and alert.
- **Ordering:** guaranteed only within a partition or key; design so global ordering is not needed.
- **Backpressure:** bound queues and concurrency; slow producers or shed load rather than run out of memory.
- **Schema evolution:** versioned messages; additive changes; consumers tolerate unknown fields; a registry for contracts.
- **Transactions and messages:** never publish inside the database transaction directly (the commit can fail after the publish); use the outbox.
- **Visibility timeouts:** the processing time must be shorter than the lock or visibility time, or extend it; otherwise work runs twice.
- **Observability:** queue depth, age of the oldest message, processing time, failure rate, retry count, DLQ size.
- **Scheduled jobs:** record last run; make them idempotent; protect with a lock or run on exactly one instance; alert when a job did not run.

---

## B9. Resilience

### B9.1 Patterns
| Pattern | Purpose | Notes |
|---|---|---|
| **Timeouts** | Never wait forever | Set one on every network call; the inner timeout must be shorter than the outer one |
| **Retries with backoff and jitter** | Survive transient faults | Only for idempotent operations; limit attempts and total retry budget; never retry non-transient errors (400, 401, 403, 404) |
| **Circuit breaker** | Stop calling a failing dependency | Open after repeated failures, probe in half-open state |
| **Bulkhead** | Isolate resources so one failure does not take all | Separate pools or limits per dependency or endpoint group |
| **Rate limiting** | Protect yourself and fairness | Per user, per key, per IP; see algorithms below |
| **Load shedding** | Reject low-priority work under overload | Return 503 or 429 with `Retry-After` |
| **Graceful degradation** | Partial results instead of failure | Show counts if the overdue list fails |
| **Fallbacks** | Cached or default values | Mark them as stale |
| **Health checks** | Tell orchestrators what to do | Liveness (restart me), readiness (send me traffic), startup (still booting) |
| **Idempotency** | Make retries safe | See B2.6 |
| **Queue-based load leveling** | Absorb bursts | Workers process at their own pace |

### B9.2 Rate-limiting algorithms
| Algorithm | Behaviour | Use |
|---|---|---|
| Fixed window | N per interval; bursts at the boundary | Simple quotas |
| Sliding window | Smooth per-interval limit | Fairness |
| Token bucket | Refill rate with burst capacity | APIs that allow short bursts |
| Leaky bucket | Constant outflow | Smoothing traffic to a slow backend |
| Concurrency limit | Maximum in-flight requests | Protecting expensive endpoints |
Apply limits at several levels (edge, per user or key, per endpoint) and return `429` with `Retry-After`.

### B9.3 Failure-mode analysis
For every dependency (database, cache, queue, identity provider, mail, payment, DNS, storage) write down: what happens if it is **down**, **slow**, **returns errors**, **returns wrong data**, and **comes back with a backlog**. Decide the user-visible behaviour and the operator alert for each. Common cascade: a slow dependency fills the thread or connection pool, which makes healthy endpoints fail, which triggers retries that multiply the load; timeouts, bulkheads and circuit breakers exist to stop that chain.

### B9.4 Disaster recovery levels
| Level | Description | Recovery time | Cost |
|---|---|---|---|
| Backup and restore | Backups in another location | Hours to days | Lowest |
| Pilot light | Minimal copy always running; scale up on disaster | Tens of minutes to hours | Low |
| Warm standby | Scaled-down full copy | Minutes | Medium |
| Active-active (multi-region) | Full capacity in several places | Seconds to none | Highest; data conflicts to solve |
Define **RPO** (data you can lose) and **RTO** (time you can be down) per system; test the plan with a game day at least yearly; keep runbooks off the system they recover.

### B9.5 Release resilience
Canary and blue/green deployments, automatic rollback on error-rate or latency regression, feature flags with kill switches, database migrations that work with the old and new code (expand-and-contract), and a rehearsed rollback.

---

## B10. Performance engineering

### B10.1 Method
1. Define **targets** from user needs (for example read p95 under 300 ms) before measuring.
2. Measure in a production-like setup (Release build, realistic data volume, no debugger, realistic network).
3. Find the **bottleneck** (one resource limits throughput: CPU, memory, disk, network, a lock, a pool, a downstream call).
4. Change **one thing**, re-measure under identical conditions, keep the numbers.
5. Repeat key runs; report the spread, not a single value.

### B10.2 Metrics that matter
- **Latency percentiles** (p50, p95, p99), never only the average; the tail is what users feel.
- **Throughput** (requests per second), **error rate**, **saturation** (queue length, pool usage, CPU).
- Frameworks: **RED** (rate, errors, duration) for services; **USE** (utilisation, saturation, errors) for resources; the four **golden signals** (latency, traffic, errors, saturation).
- **Little's Law:** concurrent requests in the system = arrival rate x average time in system. If 100 req/s each take 200 ms on average, about 20 are in flight; if latency doubles under the same arrival rate, in-flight work doubles (queues grow).
- **Amdahl's Law / Universal Scalability Law:** the serial or contended part limits speedup; adding instances stops helping once a shared resource (database, lock) saturates.
- **Coordinated omission:** a load tool that waits for slow responses before sending the next request under-reports latency; use open-model (arrival-rate) load generators for latency claims.

### B10.3 Kinds of load test
| Test | Question |
|---|---|
| Smoke | Does it work at all with one user? |
| Load | Does it meet targets at expected traffic? |
| Stress | At what load does it break, and how? |
| Spike | Does it survive and recover from a sudden surge? |
| Soak (endurance) | Does it stay healthy for hours (memory leaks, connection leaks, disk growth)? |
| Breakpoint | What is the maximum sustainable throughput? |
| Scalability | Does doubling resources double capacity? |
Warm up first (JIT, caches, pools); use realistic data distributions (skew, large records); include write mix and logins; run the generator on another machine for credible numbers.

### B10.4 Common performance problems and cures
| Problem | Cure |
|---|---|
| Unbounded or huge responses | Paging, field selection, compression, streaming |
| N+1 queries | Joins, projections, batching, `IN` queries |
| Missing or wrong index | Examine plans, add composite or partial indexes |
| Sequential calls that could be parallel | Parallelise independent calls (not on one non-thread-safe DB context) |
| Chatty protocols | Batch endpoints, aggregation (BFF), HTTP/2 |
| Serialisation cost | Source-generated serialisers, smaller payloads |
| Large object allocations | Avoid megabyte arrays per request (GC pauses); stream |
| Thread-pool starvation | Remove sync-over-async; fewer blocking calls |
| Connection-pool exhaustion | Shorter queries and transactions; budget pools; pooler |
| Lock contention | Smaller critical sections, partitioned locks, lock-free structures |
| Cache misses or stampedes | Warm caches, single-flight, jitter |
| Cold starts | Warm-up requests, ReadyToRun or AOT, minimum instances |
| Slow startup of connections (TLS, DNS) | Keep-alive, connection reuse, `HttpClient` reuse |
| Logging overhead | Appropriate levels, async sinks, sampling |
| Regex or parsing hot spots | Compiled/source-generated regex, avoid backtracking |
| Inefficient algorithms | Profile (CPU samples, allocations), fix the top frame |

### B10.5 Capacity planning
Peak requests per second = active users x requests per user per minute / 60 x safety factor (2-3). Divide by the measured throughput per instance at your latency target to get instance count; check database connections, bandwidth (payload x rate) and downstream limits; keep headroom for failure of one instance (N+1). Re-measure after every significant change; capacity numbers age quickly.

### B10.6 Frontend-facing performance
Response size and count dominate perceived speed: budget payloads; cache static assets with long, immutable lifetimes; compress text; use HTTP/2 or HTTP/3; avoid waterfalls of dependent requests; return what the screen needs in one call; use ETags; consider a CDN.

---

## B11. Observability

### B11.1 The three pillars plus context
- **Logs:** discrete events. Use structured (JSON) logs with consistent fields: timestamp (UTC), level, message template, service, environment, version, trace id, span id, request id, user id (not the email), route, status, duration. Levels: `Trace`/`Debug` (development), `Information` (normal business events, sparingly), `Warning` (unexpected but handled), `Error` (failed operation), `Critical` (system-wide failure). Do not log secrets or personal data; rate-limit repeated lines; keep retention policies.
- **Metrics:** numeric time series. Count requests, errors and latency histograms per route; resource metrics (CPU, memory, GC, thread pool, connection pools); queue depth and age; business metrics (sign-ins, tasks created); keep label cardinality low (never user id or full URL as a label).
- **Traces:** one request across components (distributed tracing with W3C `traceparent`), with spans for HTTP, database and queue operations; sample sensibly (head or tail sampling) to control cost.
- **Profiles and dumps:** CPU and allocation profiles, memory snapshots, on demand or continuously at low overhead.
- **Audit logs:** a separate, append-only record of who did what to which record, kept per compliance needs.

### B11.2 SLI, SLO and alerting
- **SLI** (indicator): measured quality, such as the share of requests under 300 ms. **SLO**: the target (99% under 300 ms over 30 days). **Error budget**: allowed failure (1%); when it is used up, slow feature work and fix reliability.
- Alert on **symptoms users feel** (error rate, latency, availability) and on **burn rate**, not on every cause (CPU 80% is a clue, not an incident). Every alert needs an owner, a runbook link and a clear action; delete alerts nobody acts on.
- Pair alerts with **dashboards** per service: traffic, errors, latency percentiles, saturation, dependencies, deployments marked on the timeline.
- **Synthetic checks** (scripted sign-in and key flows from outside) catch problems no internal metric sees. **Real-user monitoring** captures the browser's view.

### B11.3 Incident-friendly features
Correlation id echoed in every response and error; version and build id on a `/version` or header; feature-flag states in logs; health and readiness endpoints; a way to raise log levels temporarily without redeploy; slow-query logging; request replay tools for debugging in a safe environment.

---

## B12. Testing strategy

### B12.1 Layers
| Layer | Scope | Tools (examples) | Notes |
|---|---|---|---|
| Unit | One class or function, dependencies mocked | xUnit/NUnit, Moq/NSubstitute, `FakeTimeProvider` | Fast, many; test rules and edge cases |
| Integration (component) | Real database, real wiring | Testcontainers, `WebApplicationFactory` | Test repositories, migrations, constraints, middleware |
| Contract | API shape agreed between producer and consumer | OpenAPI diff, Pact | Catches breaking changes early |
| End-to-end | Whole system through the UI or API | Playwright, Cypress, k6 flows | Few, stable, critical journeys |
| Property-based | Rules hold for generated inputs | FsCheck, Hypothesis | Good for validation and parsing |
| Mutation | Do tests fail when code is broken? | Stryker | Measures test strength, not coverage |
| Fuzz | Random or malformed inputs | Schemathesis, RESTler | Finds 500s and crashes |
| Security | Authorisation matrix, injection, scanning | OWASP ZAP, custom tests | Run in CI |
| Performance | Load, stress, soak | k6, JMeter, NBomber | Thresholds in CI for regressions |
| Chaos / failure injection | Dependencies fail on purpose | Toxiproxy, fault-injection tools | Validates resilience claims |
| Migration | Apply all migrations; check no pending model changes; test on realistic data | CI job | Prevents deployment surprises |

### B12.2 Principles
- Test **behaviour and rules**, not implementation details; name tests after the rule ("deleting an employee hands their projects to the caller").
- Prefer real databases for data-access tests (in-memory fakes hide SQL and constraint behaviour); isolate tests with transactions, unique data or fresh containers.
- Control **time, randomness and IDs** through injected abstractions.
- Keep tests **deterministic**; quarantine and fix flaky tests quickly (flakiness destroys trust).
- Arrange-Act-Assert; one reason to fail per test; readable builders for test data.
- Authorisation: a generated matrix of every endpoint against anonymous, each role, owner and non-owner.
- Concurrency: tests that run two operations in parallel and assert invariants; they catch what sequential tests cannot.
- Coverage is a floor, not a goal; look at which important rules are untested.
- Run fast tests on every commit, slower suites on merge, performance and security scans nightly.
- Every production bug gets a regression test before the fix.

### B12.3 What to test in a typical CRUD API (per endpoint)
Happy path; each validation rule (min, max, required, format, enum); duplicate and conflict cases; not found; unauthorised, forbidden, wrong owner; soft-deleted resources; paging boundaries (page 0, huge page, empty result); concurrent update; idempotent retry; very long and Unicode input; time zone and date edges; large payloads; behaviour when a dependency fails.

---

## B13. Delivery and operations

### B13.1 Environments and configuration (12-factor essentials)
- Same build artefact in every environment; configuration from environment variables or a config service, never baked in; separate secrets from configuration; one codebase, explicit dependencies, stateless processes, logs to standard output, disposable processes (fast start, graceful stop), dev/prod parity as far as practical.
- Validate configuration at start and fail with a clear message; keep a documented list of every setting with a safe default or "required".
- Use feature flags to decouple deploying from releasing; remove flags when done.

### B13.2 Pipeline
Commit → build → unit tests → static analysis and security scans → integration tests (containers) → package (container image, signed) → deploy to test → smoke and contract tests → approval or automatic promotion → deploy to production with canary or rolling strategy → post-deploy checks and automatic rollback on failure. Keep the pipeline fast (minutes), reproducible and the only way to production.

### B13.3 Deployment strategies
| Strategy | Idea | Risk |
|---|---|---|
| Recreate | Stop old, start new | Downtime |
| Rolling | Replace instances gradually | Two versions run together (schema and API compatibility required) |
| Blue/green | Run two full environments, switch traffic | Cost; database shared across versions |
| Canary | Send a small share to the new version, watch metrics, then expand | Needs good metrics and routing |
| Shadow | Mirror traffic to the new version without returning its answers | Side effects must be disabled |
Always have a tested rollback; database changes must be backward compatible during the switch.

### B13.4 Containers and infrastructure
Small, pinned base images; multi-stage builds; non-root user; no secrets in layers; health checks; resource requests and limits (memory limits interact with the garbage collector); one process per container; infrastructure as code with reviews; separate environments with separate credentials; tagged, immutable images; automatic base-image updates.

### B13.5 Release checklist
Migrations reviewed and tested; backward-compatible with the running version; configuration and secrets present; feature flags set; dashboards and alerts ready; rollback plan; on-call aware; communication prepared; post-release verification (smoke test, error rate, latency) done and recorded.

### B13.6 Incident management
- **Severity levels** (for example SEV1 outage or data loss, SEV2 major degradation, SEV3 minor) with response times and who is paged.
- **Roles:** incident commander (coordinates, decides), communications (updates stakeholders), operations/technical lead (investigates), scribe (timeline).
- **Sequence:** detect, acknowledge, assess impact, mitigate first (roll back, disable a feature, scale, fail over), then diagnose root cause, communicate regularly, resolve, verify, then review.
- **Blameless post-mortem:** timeline, impact, root and contributing causes, what went well, what did not, action items with owners and dates (prevention, detection, response); share it and track the actions to completion.
- Keep runbooks current and test them in game days.

### B13.7 Cost and capacity (FinOps)
Measure cost per request or per user; right-size instances and databases; reserved or committed capacity for the base load, autoscaling or spot capacity for peaks; scale in slowly; reduce data transfer (compression, CDN); control log, metric and trace volumes with sampling and retention; archive cold data to cheaper storage; turn off non-production environments outside working hours; review monthly.

### B13.8 Documentation worth having
Architecture overview and decision records (ADRs); API reference (generated); runbooks; onboarding guide; data dictionary; threat model; disaster-recovery plan; a short "how to run, test and deploy" file that is verified by following it on a clean machine.

---

## B14. Data, privacy and compliance

### B14.1 Principles (GDPR and similar laws; this is general guidance, not legal advice)
- **Lawful basis and purpose limitation:** collect only what you need for a stated purpose; do not reuse it for unrelated purposes.
- **Data minimisation and storage limitation:** keep personal data only as long as needed; define retention periods per data type.
- **Rights of data subjects:** access (export), rectification, erasure ("right to be forgotten"), restriction, portability and objection; build tooling to find all of a person's data across tables, logs, backups, caches and search indexes.
- **Security of processing:** encryption in transit and at rest, access control, audit logs, pseudonymisation, regular testing.
- **Breach notification:** a regulator may need notice within 72 hours of becoming aware; have a plan and contact list ready.
- **Processors and transfers:** data-processing agreements with vendors; know where data is stored and the rules for cross-border transfers; data residency may require regional deployments.
- **Records of processing and impact assessments** for high-risk processing.

### B14.2 Engineering consequences
- **Soft delete is not erasure.** Keep a policy: keep business history but **anonymise** personal fields (replace name and email with placeholders) after the retention period or on request; purge from search indexes, caches and exports; handle backups through expiry rather than editing them.
- **Classify data** (public, internal, confidential, personal, sensitive) and apply controls per class; mark columns holding personal data in the data dictionary.
- **Logs and analytics** must not leak personal data; mask or hash identifiers; limit retention.
- **Consent and preferences** are data with history (who agreed to what, when).
- **Audit access to sensitive records** (who looked at what).
- **Test environments** use synthetic or anonymised data, never copies of production personal data.
- **Encryption:** TLS in transit; disk or database encryption at rest; field-level encryption for especially sensitive data with managed keys and rotation; protect backups the same way.
- **Right of access exports:** a repeatable job that gathers a person's data in a readable format.

### B14.3 Auditability
An append-only, tamper-evident audit trail: actor, action, target, before and after values (or a reference), time, source address, request id; protected from the actors it records; retained per regulation; searchable.

---

## B15. Code quality and .NET pitfalls

### B15.1 Code quality practices
- **Naming:** say what it is or does; avoid abbreviations; align names across layers (the same concept has one name).
- **Small functions and clear flow:** early returns for guard clauses; avoid deep nesting; one level of abstraction per method.
- **Errors:** do not swallow exceptions; catch what you can handle; add context when rethrowing; map expected business failures to specific types; unexpected ones become a generic 500 with details only in logs; avoid exceptions for normal control flow in hot paths.
- **Immutability and explicit state:** prefer immutable DTOs (`record`, `init`); keep mutation inside entities that guard their invariants.
- **Null discipline:** enable nullable reference types and treat warnings as errors; do not use `null` where an empty collection or an option fits.
- **Dependencies:** constructor injection; depend on abstractions at layer boundaries; avoid service locators and static state; abstract time, randomness and the environment.
- **Duplication:** extract a rule when it appears the third time or when the copies must stay in sync; do not abstract before the second use shows the real shape.
- **Comments:** explain why, not what; delete stale comments and commented-out code.
- **Review checklist:** correctness against requirements, authorisation, input validation, error handling, concurrency, transaction boundaries, performance of queries (bounded, indexed), logging (no secrets), tests, documentation, migration safety, backward compatibility.
- **Technical debt:** record it (with cost and trigger), pay it down continuously, and prioritise by risk (security and data integrity first).
- **Architecture decision records:** short notes of decision, context, alternatives and consequences.

### B15.2 ASP.NET Core pitfalls
| Pitfall | Why it hurts | Fix |
|---|---|---|
| **Captive dependency**: a singleton holds a scoped service (for example `DbContext`) | Stale data, threading bugs, memory growth | Match lifetimes; inject a factory; `ValidateScopes` and `ValidateOnBuild` in development |
| Resolving scoped services from the root provider | Exceptions or leaks | Create a scope |
| **Sync over async** (`.Result`, `.Wait()`) | Thread-pool starvation, deadlocks | `await` everywhere |
| `async void` | Unobserved exceptions crash the process | `async Task` (only event handlers use `async void`) |
| **Fire-and-forget** `Task.Run` or un-awaited tasks in requests | Lost errors; work outliving the request and its scope | Background service or queue |
| `new HttpClient()` per call | Socket exhaustion | `IHttpClientFactory` or a long-lived client with DNS refresh |
| `DbContext` shared across threads | Not thread-safe | One per scope; no parallel awaits on one context |
| Parallel `Task.WhenAll` on one `DbContext` | Concurrency exceptions | Use separate contexts or merge queries |
| Large `Include` graphs | Cartesian explosion, memory | Projections, split queries |
| `ToList()` before `Where()` | Loads everything | Filter in the query |
| Client-side evaluation of filters | Silent full scans | Keep expressions translatable; check generated SQL |
| Lazy loading | N+1 queries hidden in loops | Avoid or restrict it |
| `FirstOrDefault` without `OrderBy` | Non-deterministic result | Always order |
| Tracking queries for read-only data | Extra memory and CPU | `AsNoTracking` |
| `Contains` with huge lists | Giant parameter lists | Batch or use a temporary table or an array parameter |
| `SaveChanges` many times per request | Many transactions, partial failure | One unit of work per use case |
| Swallowing `DbUpdateException` | Hides constraint failures | Map unique and foreign key violations to 409/400 |
| `DateTime.Now` | Time zone bugs, untestable | `TimeProvider` and UTC |
| `DateTime.Kind` mismatches with `timestamptz` | Provider exceptions or shifted times | Always UTC `DateTime` or `DateTimeOffset` |
| Culture-sensitive string operations | Wrong results on other locales | Use `Ordinal`/`Invariant` comparisons |
| Throwing for every validation failure in hot paths | Cost under floods | Rate limit; return results where measured necessary |
| Model binding defaults: value types default to `0`/`false` when missing | Silent wrong data | Nullable plus `[Required]` for required enums, bools and dates |
| `[ApiController]` automatic 400 shape differs from your errors | Two formats | Customise `InvalidModelStateResponseFactory` |
| Middleware order mistakes | CORS, auth, exception handling not applied as expected | Exception handling first, then HTTPS, CORS, authentication, authorisation, endpoints |
| Large request bodies buffered in memory | Memory spikes | Streaming and size limits |
| Static mutable state | Race conditions | Remove or protect |
| Logging with string interpolation | Allocations and no structure | Message templates with named placeholders |
| Reading `HttpContext` inside background work | Context disposed after the response | Copy needed values first |
| Unbounded caches (`IMemoryCache` without limits) | Memory growth | Size limits, expirations |
| Not passing `CancellationToken` | Work continues after the client left | Pass it to every awaited call |
| Serialising cycles or entities | Exceptions or huge payloads | DTOs |

### B15.3 Middleware order (typical)
1. Exception handling (outermost, so it sees everything)
2. HTTPS redirection and HSTS (production)
3. Forwarded headers (if behind a proxy; usually first, before anything reads scheme or address)
4. Request logging and correlation id
5. Response compression (if enabled)
6. Routing
7. CORS (before authentication so preflight needs no token)
8. Rate limiting
9. Authentication, then authorisation
10. Endpoints

### B15.4 Dependency-injection lifetimes
| Lifetime | Instance | Use for | Beware |
|---|---|---|---|
| Singleton | One per application | Stateless services, caches, clients | Must be thread-safe; cannot depend on scoped services |
| Scoped | One per request | `DbContext`, repositories, unit of work, services with request data | Do not capture in singletons or background tasks |
| Transient | New each time | Lightweight, stateless helpers | Disposable transients are held until the scope ends |

---

## B16. Situation catalogue: symptom to cause to action

Use as a quick triage table. Check recent changes first (deploy, migration, config, traffic, data load, certificate, dependency).

| Situation | Likely causes | First actions |
|---|---|---|
| One endpoint is slow | Missing index, N+1, huge payload, lock wait | Look at its SQL plan and response size; compare with a copy of the query in the database |
| Everything is slow at the same moment | CPU, thread-pool starvation, pool exhaustion, database overloaded, GC pauses, noisy neighbour | Compare saturation metrics; check the database first, then the runtime counters |
| Intermittent 5xx | Timeouts, pool exhaustion, deadlocks, one bad instance, dependency flapping | Group errors by instance and exception type; check dependency health; look at retries |
| Latency grows over hours | Memory or connection leak, growing table without an index, cache filling, log disk | Soak test; trend memory, connections and table sizes; restart as a stopgap, then fix |
| Memory keeps growing | Unbounded cache, event handler leaks, static collections, large objects, tracked entities in long loops | Take a heap dump or snapshot, find the retained type; set cache limits |
| High CPU | Hot loop, regex backtracking, serialisation of huge payloads, excessive logging, GC | CPU profile (sampling); fix the top frame |
| Database CPU 100% | Missing indexes, plan changes, one runaway query, bad ORM query | `pg_stat_activity`, `pg_stat_statements`; explain the top query; cancel the offender |
| Connections exhausted | Too many instances times pool size, leaks, long transactions, a slow query holding connections | Count connections by state and source; shorten work; add pooler; set pool sizes |
| Deadlocks | Inconsistent lock order, long transactions | Read the deadlock log; unify ordering; shorten; retry |
| Duplicate records | Double submit, retries, race on check-then-insert, message redelivery | Unique constraints; idempotency keys; idempotent consumers |
| Lost updates | No concurrency control | Concurrency token, `If-Match` |
| Stale data shown | Cache not invalidated, replica lag, client cache | Check TTLs and invalidation; read from the primary after writes; add `ETag` |
| Thundering herd after a restart or expiry | All caches cold; all tokens expire together | Single-flight, jitter, warm-up, staggered expiry |
| Retry storm | Clients retry immediately on failure | Backoff with jitter, retry budget, circuit breaker, `Retry-After` |
| Cascading failure | Slow dependency exhausts shared resources | Timeouts, bulkheads, load shedding, circuit breakers |
| Queue backlog grows | Consumers slower than producers, poison message, downstream outage | Scale consumers, inspect the oldest message, check the DLQ, add backpressure |
| Scheduled job ran twice or not at all | Several instances, missed locks, clock or time zone | Single-run guarantee, record runs, alert on missing runs |
| Wrong times or dates | Time zone, daylight saving, `DateTime.Kind`, local versus UTC | Store UTC; convert at the edges; test around daylight-saving boundaries |
| Wrong money totals | Floating point, rounding order, currency mix | Decimal or minor units; define rounding rules; reconcile |
| Garbled text | Encoding mismatch, Unicode normalisation | UTF-8 end to end; normalise on input |
| Large upload fails | Body size limit, proxy timeout, memory | Streaming, pre-signed upload to object storage, chunking and resume |
| Long-running request times out | Work too long for HTTP | 202 plus status URL or background job |
| Login is slow or failing | Hashing cost under load, rate limit, expired keys, clock skew, database down | Check CPU and hashing, key and clock health, throttling rules |
| Users logged out all at once | Signing key rotated or lost, all tokens expired together, clock jump | Key sets; jittered expiry; refresh tokens |
| Privilege escalation report | Missing object-level check, trusting client fields, role caching | Reproduce with two users; add central checks; add the case to the matrix test |
| Scraping or abuse | No rate limit, enumerable ids, open endpoints | Rate limits, quotas, authentication, bot detection |
| Denial of service by input | Unbounded lists, deep pages, regex, huge bodies | Limits on size, count, depth, time |
| Certificate expired | No automation or alert | Automate renewal; alert at 30, 14 and 7 days |
| Secret leaked (committed, logged, shared) | Human error | Rotate immediately; purge history if needed; scan; review access logs |
| Third-party outage | Dependency down | Fallback or degraded mode; queue and retry; status page; contract SLAs |
| Bad deploy | Regression, config error, incompatible migration | Roll back first; then investigate; add a test or alert |
| Migration locks tables | Long `ALTER`, index build without `CONCURRENTLY` | Cancel; use `lock_timeout`; expand-and-contract |
| Accidental data deletion | Wrong query, admin mistake, bug | Point-in-time recovery to a side database; restore rows; add restore feature and audit |
| Data differs between environments | Schema drift, manual changes | Migrations only; compare schemas in CI |
| Config drift | Manual edits in production | Configuration as code; immutable deployments |
| A report request must erase a person's data | Soft delete keeps personal data | Anonymise; purge indexes, caches, exports; document backups handling |
| Region or zone outage | Single-zone deployment | Multi-zone design; tested failover; communicate status |
| Split brain after failover | Two primaries | Fencing, quorum-based failover, single writer rule |
| Clock skew between servers | NTP failure | Synchronise; tolerate skew in token checks; never order by wall clock across machines |
| Hot partition or hot row | Skewed keys, one popular tenant | Better keys, sharded counters, caching, dedicated capacity for big tenants |
| Test suite flaky | Time, ordering, shared data, real network | Fix determinism; isolate data; fake time; quarantine |
| Developers cannot reproduce a bug | Missing data or config parity, no correlation ids | Add trace ids, scrubbed production-like datasets, feature-flag state in logs |

---

## B17. Checklists

### B17.1 New endpoint
- [ ] Route, method, status codes, and error cases defined and documented in OpenAPI.
- [ ] Authentication required unless deliberately public; role and object-level authorisation implemented and tested.
- [ ] Request DTO validated (types, ranges, lengths, enums, required value types as nullable plus `[Required]`); list inputs and strings have maximums.
- [ ] Business rules in the service layer; failures mapped to the right status.
- [ ] Database access bounded (page size cap, explicit sort with tie-breaker), indexed, projected to a DTO, cancellation token passed.
- [ ] Writes are in one transaction; concurrency and idempotency considered.
- [ ] No sensitive fields in the response; no entity types.
- [ ] Logging and metrics added; no secrets or personal data in logs.
- [ ] Tests: happy path, validation, authorisation matrix, not found, conflict, boundary cases.
- [ ] Performance considered (payload size, query plan); load-test scenario updated if it is a hot path.
- [ ] Front-end contract and documentation updated.

### B17.2 New table or schema change
- [ ] Primary key, foreign keys, unique and CHECK constraints for every rule.
- [ ] Created and updated timestamps (and actor columns if audit matters); UTC instants.
- [ ] Indexes for foreign keys and the expected filters and sorts.
- [ ] Naming consistent; data type choices reviewed (money, time, text length, enums).
- [ ] Soft delete and retention decided; personal data columns marked.
- [ ] Migration reviewed for locks, tested on realistic data, compatible with the running code (expand-and-contract).
- [ ] Seed or reference data handled; rollback plan (a new forward migration).

### B17.3 New dependency (library or service)
- [ ] Needed? Could the framework or existing code do it?
- [ ] Licence and cost understood (including future changes); maintained, widely used, security history checked.
- [ ] Pinned version; vulnerability scanning enabled.
- [ ] Wrapped behind an interface at layer boundaries where replacement is plausible.
- [ ] Failure mode defined (timeouts, fallbacks, circuit breaker); monitoring added.
- [ ] Secrets and configuration handled; data-processing agreement if it handles personal data.

### B17.4 Production readiness review
- [ ] Health, readiness and version endpoints; graceful shutdown.
- [ ] Timeouts, retries, circuit breakers and limits on all external calls and inbound requests.
- [ ] Structured logs with correlation id; metrics, traces, dashboards and alerts with runbooks.
- [ ] Backups configured and a restore tested; RPO and RTO agreed.
- [ ] Configuration validated at start; secrets in a vault; least-privilege credentials.
- [ ] Capacity tested at expected and spike load; autoscaling and connection budget set.
- [ ] Security review and dependency scan complete; rate limiting on public endpoints.
- [ ] Deployment automated with rollback; migrations safe; feature flags available.
- [ ] On-call, escalation and incident process defined.
- [ ] Documentation: architecture, API, runbooks, data dictionary.

### B17.5 Code review (quick form)
Does it do what was asked, and nothing hidden? Are authorisation and validation correct? Are failures handled and mapped? Are transactions, concurrency and idempotency right? Are queries bounded and indexed? Is it testable and tested? Any secrets, personal data or new risks in logs? Is naming clear and duplication avoided? Is the change backward compatible, and does it have a safe rollback? Are docs and the OpenAPI document updated?

---

## B18. Glossary

| Term | Meaning |
|---|---|
| ACID | Atomicity, consistency, isolation, durability: guarantees of a database transaction |
| BFF | Backend for frontend: an API layer shaped for one client |
| BOLA / IDOR | Broken object-level authorisation / insecure direct object reference: accessing someone else's record by changing an id |
| BRIN | Block range index: a tiny index for huge, naturally ordered tables |
| Bulkhead | Isolating resources so one failure does not spread |
| Canary | Releasing to a small share of traffic first |
| CDN | Content delivery network: edge caches close to users |
| Circuit breaker | Stops calls to a failing dependency for a while |
| CORS | Browser rule controlling cross-origin requests |
| CQRS | Command query responsibility segregation: separate write and read models |
| CSRF | Cross-site request forgery: tricking a browser into sending an authenticated request |
| DLQ | Dead-letter queue: where failed messages go |
| DTO | Data transfer object: a shape for data crossing a boundary |
| ETag | Version identifier of a resource for caching and concurrency |
| Expand-and-contract | Schema change pattern: add new, migrate, remove old |
| Idempotent | Repeating the operation has the same effect as doing it once |
| JWT | JSON Web Token: signed claims |
| k6 | A load-testing tool |
| MFA | Multi-factor authentication |
| N+1 | One query for a list plus one per item |
| Outbox | Table storing messages in the same transaction as the state change, published afterwards |
| PgBouncer | A PostgreSQL connection pooler |
| PITR | Point-in-time recovery |
| PKCE | Proof key for code exchange: protects the OAuth code flow for public clients |
| ProblemDetails | RFC 9457 error response format |
| RBAC / ABAC / ReBAC | Role- / attribute- / relationship-based access control |
| RED / USE | Rate-errors-duration / utilisation-saturation-errors monitoring methods |
| RLS | Row-level security |
| RPO / RTO | Recovery point objective (data loss allowed) / recovery time objective (downtime allowed) |
| Saga | Multi-step workflow with compensations instead of one distributed transaction |
| SLI / SLO / SLA | Service-level indicator / objective / agreement |
| SSRF | Server-side request forgery |
| STRIDE | Spoofing, tampering, repudiation, information disclosure, denial of service, elevation of privilege |
| TOCTOU | Time of check to time of use: a race between a check and the action that relies on it |
| Unit of work | A set of changes committed as one transaction |
| WAL | Write-ahead log: PostgreSQL's change log used for recovery and replication |
| XSS | Cross-site scripting: injected script running in a user's browser |

---

---

# PART C: RESEARCH ADDENDUM (checked against public sources, 2026-11-24)

This part records what was looked up on the web to verify or sharpen claims in Parts A and B, with the source for each and what it means for this project. **Source quality is noted**: *official* = Microsoft, PostgreSQL, IETF, NIST or OWASP pages; *secondary* = blogs, vendor pages, news. The search tool returned snippets, not full pages, so anything marked "verify" should be confirmed on the primary page before it drives a decision. The project uses .NET 10, EF Core 10.0.15 and Npgsql EF provider 10.0.3 (from the project files), so .NET 10-era features are relevant.

## C1. What the research confirmed

| Claim in this document | Result | Source and quality |
|---|---|---|
| ASP.NET Core `PasswordHasher` default is 100,000 PBKDF2 iterations (S5) | Confirmed for the documented versions; Identity's default compatibility mode is "ASP.NET Identity version 3". The hash HMAC (SHA-512 versus SHA-256) was **not** confirmed by the official page in the results; a secondary source says HMAC-SHA512. | [Microsoft API docs, `PasswordHasherOptions.IterationCount`](https://learn.microsoft.com/en-gb/dotnet/api/microsoft.aspnetcore.identity.passwordhasheroptions.iterationcount?view=aspnetcore-8.0) (official); [Code Maze](https://code-maze.com/aspnetcore-default-asp-net-core-identity-password-hasher/) (secondary) |
| The hasher reports "rehash needed" when the stored iteration count is lower than the configured one (S4) | Confirmed in the framework source: `if (embeddedIterCount < _iterCount) return SuccessRehashNeeded`. This is exactly the result our `PasswordHasherAdapter` ignores. | [`PasswordHasher.cs` on source.dot.net](https://source.dot.net/Microsoft.Extensions.Identity.Core/PasswordHasher.cs.html) (source code) |
| Argon2id minimum 19 MiB, 2 iterations, parallelism 1; PBKDF2-HMAC-SHA256 about 600,000 iterations (B3.3) | Consistent across secondary sources attributing them to OWASP. The **PBKDF2-HMAC-SHA512 figure differs** (one source says 220,000; I wrote 210,000): verify on the cheat sheet. bcrypt cost 10 or more and the 72-byte input limit were given by one secondary source only. | [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html) (official, not fully retrieved); [mojoauth](https://mojoauth.com/security-guides/argon2-vs-pbkdf2) and [guptadeepak.com](https://guptadeepak.com/ebooks/build-authentication-in-house/password-hashing/) (secondary) |
| Npgsql default `Maximum Pool Size` is 100 (R3, scaling guide connection budget) | Confirmed (default 100 since Npgsql 3.1; it was 20 before). | [Npgsql connection string parameters](https://npgsql.org/doc/connection-string-parameters) (official) |
| Kestrel default request body limit is about 30 MB (S17) | Confirmed: 30,000,000 bytes (about 28.6 MB); overridable per request or with `[RequestSizeLimit]`. IIS has its own `maxAllowedContentLength` with the same default. | [`KestrelServerLimits.MaxRequestBodySize`](https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.server.kestrel.core.kestrelserverlimits.maxrequestbodysize?view=aspnetcore-8.0) and [source](https://source.dot.net/Microsoft.AspNetCore.Server.Kestrel.Core/KestrelServerLimits.cs.html) (official) |
| `xmin` can be used as the optimistic-concurrency token with Npgsql (C2) | Confirmed: map a `uint` property with `IsRowVersion()` to `xmin`; no real column is created, so the migration is empty; EF adds the token to `UPDATE`/`DELETE` `WHERE`, and a stale write raises `DbUpdateConcurrencyException`; the app decides how to retry. The older `UseXminAsConcurrencyToken()` call also appears in guides: check which one your provider version documents. | [Npgsql EF Core concurrency docs](https://www.npgsql.org/efcore/modeling/concurrency.html) (official); [Milan Jovanović article](https://milanjovanovic.tech/blog/ef-core-postgresql-xmin-concurrency) (secondary) |
| RFC 9457 replaces RFC 7807 for Problem Details (A1) | Confirmed by multiple sources; ASP.NET Core's `AddProblemDetails` and `UseExceptionHandler` produce `application/problem+json`. | [Microsoft: handle errors in web APIs](https://learn.microsoft.com/aspnet/core/web-api/handle-errors) (official) |
| OWASP API Security Top 10 (2023) structure (B4.1) | Confirmed as the 2023 list released in June 2023, BOLA at #1, "Unrestricted Access to Sensitive Business Flows" as a new entry. The wording of API3 (Broken Object Property Level Authorization) came from my knowledge, not from the results. | [OWASP API Security Project](https://owasp.org/www-project-api-security/) (official); [Akamai](https://akamai.com/blog/security/owasp-top-10-api-security-risks-2023-edition) (secondary) |
| `Idempotency-Key`: a reused key with a different payload should return 422 (B2.6) | Confirmed in the IETF draft; it is still an **Internet-Draft** (draft-07, October 2025), not an RFC. | [draft-ietf-httpapi-idempotency-key-header-07](https://www.ietf.org/archive/id/draft-ietf-httpapi-idempotency-key-header-07.html) (IETF draft) |
| Rate-limit headers (B2.6) | **Correction:** the IETF draft evolved: earlier revisions defined `RateLimit-Limit`, `RateLimit-Remaining`, `RateLimit-Reset`; later revisions use a `RateLimit-Policy` field plus a `RateLimit` field. Still a draft (revision 11, May 2026). Treat any header names as provisional and always send `Retry-After` on 429/503. | [draft-ietf-httpapi-ratelimit-headers](https://datatracker.ietf.org/doc/draft-ietf-httpapi-ratelimit-headers/) (IETF draft) |
| ASP.NET Core ships a rate-limiting middleware with four algorithms (B9.2) | Confirmed: fixed window, sliding window, token bucket, concurrency; since .NET 8 it requires `AddRateLimiter`; counters are **in memory per instance**, so with several instances the limit is per instance unless a gateway or a distributed limiter is used. | [Microsoft: rate limiting middleware](https://learn.microsoft.com/aspnet/core/performance/rate-limit) (official); [Ricardo Peres](https://weblogs.asp.net/ricardoperes/rate-limiting-in-asp-net-core) (secondary, for the in-memory note) |
| `HybridCache` offers stampede protection and tags (B7) | Confirmed: generally available since March 2025; one concurrent caller runs the factory per key; entries can be tagged and removed with `RemoveByTagAsync`. Whether stampede protection spans several instances when a distributed cache is used was **not confirmed**: assume per instance until verified. | [Microsoft .NET blog: HybridCache GA](https://devblogs.microsoft.com/dotnet/hybrid-cache-is-now-ga/) and [docs](https://learn.microsoft.com/aspnet/core/performance/caching/hybrid) (official) |
| PostgreSQL default isolation is Read Committed; Read Uncommitted behaves like Read Committed; Repeatable Read sees data committed before the transaction began (B5.4) | Confirmed. | [PostgreSQL docs: transaction isolation](https://www.postgresql.org/docs/current/transaction-iso.html) (official) |

## C2. New facts that change or add to the recommendations

### C2.1 Platform features available to this project (.NET 10, EF Core 10, PostgreSQL 18)
| Id | Fact | Source | What it means here |
|---|---|---|---|
| N1 | **EF Core 10 named query filters:** several filters per entity, each with a name; `IgnoreQueryFilters()` with no arguments disables all, and `IgnoreQueryFilters(["Name"])` disables only the named ones. Before EF 10 a second `HasQueryFilter` call overwrote the first. | [Microsoft: global query filters](https://learn.microsoft.com/ef/core/querying/filters) (official); [Tim Deschryver](https://timdeschryver.dev/blog/named-global-query-filters-in-entity-framework-core-10) (secondary) | The `TaskItem` filter combines "task not deleted" and "project not deleted" in one expression. Splitting it into two named filters would allow a future *restore* or *trash* feature (A11) to ignore only the soft-delete filter. It does **not** solve the reason `Employee` has no global filter (required navigations from Project and ProjectMember would drop rows). The current convention "never use `IgnoreQueryFilters`" would need rewording to "never call it without names". |
| N2 | **EF Core 10 `ExecuteUpdateAsync` accepts an ordinary lambda** (not only an expression tree), which makes conditional set-based updates easier; JSON column updates need complex-type mapping. One breaking-change note: existing expression-based callers should be reviewed. | [EF Core 10 what's new](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) and [breaking changes](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/breaking-changes) (official, snippets only) | Makes the set-based cascade for large deletes (F12) simpler to write; the transaction trade-off against the one-`SaveChanges` rule remains. |
| N3 | **EF Core 10 adds `LeftJoin` and `RightJoin` LINQ operators.** | [EF Core 10 what's new](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew) (official) | Cleaner outer joins when hand-written projections replace navigation lookups (for example the dashboard overdue query). Minor. |
| N4 | **ASP.NET Core 10:** OpenAPI 3.1 document generation (new default version in some reports), built-in validation for **minimal APIs** (`AddValidation()`), passkey support in **ASP.NET Core Identity**, new authentication and authorisation metrics. | [ASP.NET Core 10 release notes](https://learn.microsoft.com/aspnet/core/release-notes/aspnetcore-10.0) and [what's new](https://learn.microsoft.com/aspnet/core/whats-new) (official); [Auth0 summary](https://auth0.com/blog/authentication-authorization-enhancements-dotnet-10/) (secondary) | (a) The project calls `AddOpenApi()`: generated documents may now be OpenAPI 3.1, so any client generator or diff tool in the future must support 3.1 (T6). (b) `AddValidation()` is for minimal APIs; this project uses controllers, which already validate via `[ApiController]`. (c) Passkey support belongs to ASP.NET Core **Identity**; this project uses its own `Employee` table with a `PasswordHasher`, so passkeys (S12) would need Identity adoption or a WebAuthn library. (d) Authentication metrics can feed O2 for free. |
| N5 | **`IExceptionHandler` and `AddProblemDetails`:** handlers are registered with `AddExceptionHandler<T>`, run in registration order and stop the chain when one returns `true`. **In .NET 10, handled exceptions no longer emit diagnostics by default** (logs and metrics are suppressed when `TryHandleAsync` returns true) unless `SuppressDiagnosticsCallback` is configured. `UseStatusCodePages` with `AddProblemDetails` gives empty framework responses (401, 403, 404) a Problem Details body. | [Microsoft: handle errors](https://learn.microsoft.com/aspnet/core/fundamentals/error-handling) and [web API error handling](https://learn.microsoft.com/aspnet/core/web-api/handle-errors) (official) | The custom `ExceptionHandlingMiddleware` could be replaced by an `IExceptionHandler` plus `AddProblemDetails` + `UseStatusCodePages`, which would also fix A4 (bodies on framework 401/403/404). If migrated, the current explicit logging in the middleware must be reproduced because .NET 10 suppresses it for handled exceptions. |
| N6 | **PostgreSQL 18:** `uuidv7()` generates time-ordered UUIDs (and `uuidv4()` is an alias of `gen_random_uuid()`); **virtual generated columns** are the default for generated columns; **skip scan** lets a multicolumn B-tree serve queries that omit an equality condition on leading columns; an **asynchronous I/O** subsystem speeds sequential scans, bitmap heap scans and vacuum; OAuth 2.0 authentication support. | [PostgreSQL 18 release announcement](https://www.postgresql.org/about/news/postgresql-18-3142/) and [press kit](https://www.postgresql.org/about/press/presskit18) (official; full release notes not retrieved) | (a) If the server is 18 or newer, `uuidv7()` makes UUID keys practical (D9) without index fragmentation: check `SELECT version()` first. (b) Skip scan may reduce the number of separate composite indexes needed (D8), but only measurement shows it. (c) Async I/O may help the unpaged scans but does not remove the 5.5 MB payload cost. (d) Managed services may ship settings differently (one provider runs async I/O in a conservative mode). |
| N7 | **Npgsql provider 10.x has its own release notes** (JSON and other changes), and the provider version is already 10.0.3 here. | [Npgsql 10.0 release notes](https://www.npgsql.org/efcore/release-notes/10.0.html) (official) | Read them before the next package update; they may affect enum, JSON and `xmin` mapping. |

### C2.2 Standards and guidance
| Id | Fact | Source | What it means here |
|---|---|---|---|
| N8 | **NIST SP 800-63B-4 is final (July 2025)** and supersedes the 2020 revision. Secondary sources report a stronger emphasis on length over complexity and a "change only after compromise" model for rotation. From my own knowledge (**not confirmed in the results; verify**): a 15-character minimum when a password is the only factor, 8 when it is part of multi-factor authentication, no composition rules, no forced periodic change, and blocklist checks. | [NIST CSRC page](https://csrc.nist.gov/pubs/sp/800/63/B/4/final) (official); [Intercede](https://www.intercede.com/from-draft-to-final-whats-new-in-nists-latest-password-guidance/) and [Enzoic](https://www.enzoic.com/blog/nist-sp-800-63b-rev4/) (secondary) | The current rule (8 to 128 characters, nothing else) is acceptable only when a second factor exists. A password-only system should aim for a longer minimum and a blocklist (S8). Do not add composition rules or forced rotation. |
| N9 | **RFC 9700 (BCP 240), "Best Current Practice for OAuth 2.0 Security", was published in January 2025**; OAuth 2.1 is still described as under development, and a successor draft to the JWT best practices (RFC 8725bis) is in progress and was not yet approved in the results. | [RFC 9700](https://www.rfc-editor.org/info/rfc9700) (IETF); [draft-ietf-oauth-rfc8725bis](https://www.ietf.org/archive/id/draft-ietf-oauth-rfc8725bis-09.html) (IETF draft) | If the project moves to an identity provider (S12, 16.2) design against RFC 9700. For the current JWT usage, RFC 8725 remains the published reference. |
| N10 | **OWASP ASVS 5.0** was released on 30 May 2025: 17 chapters and about 350 requirements (4.0.3 had about 286 in 14 chapters), reorganised and reworded, with new chapters including *Web Frontend Security*, *Self-Contained Tokens*, *OAuth and OIDC*; a 4.0.3 to 5.0 mapping exists; level 1 was made easier to enter. | [OWASP ASVS](https://github.com/OWASP/ASVS) (official); [SoftwareMill](https://softwaremill.com/whats-new-in-asvs-5-0/) and [Appknox](https://www.appknox.com/cyber-security-jargons/owasp-asvs) (secondary) | A concrete, testable checklist for the security items in A2.2: use the *Self-Contained Tokens* chapter for the JWT items (S9-S11) and level 1 as the first target. |

### C2.3 Caching, resilience and libraries
| Id | Fact | What it means here |
|---|---|---|
| N11 | `HybridCache` (see C1) combines an in-memory layer, an optional distributed layer, stampede protection and tag invalidation. | Use it for the session-check cache (C5) and the dashboard summary (F4, F5) instead of hand-written `IMemoryCache` logic: it gives single-flight and tag-based eviction (for example evict `employee:{id}` on deactivation) for free. |
| N12 | The built-in rate limiter keeps counters in memory per instance. | Fine for the single-instance case (S7); with several instances put the limit at the gateway or use a shared store, otherwise each instance allows its own full quota. |

## C3. Corrections applied to earlier statements
1. **Rate-limit header names (B2.6):** the `RateLimit-Limit/Remaining/Reset` triple is from older draft revisions; later drafts use `RateLimit-Policy` and `RateLimit`. Prefer `Retry-After` plus documentation until the draft is final.
2. **PBKDF2-HMAC-SHA512 iteration figure (B3.3):** secondary sources disagree (210,000 versus 220,000); use the OWASP cheat sheet's current number.
3. **Password hashing (S5):** Microsoft documents the default as 100,000 iterations; the exact HMAC for the V3 format was not confirmed by an official page in this search.
4. **Passkeys (S12):** the .NET 10 passkey feature is part of ASP.NET Core Identity, which this project does not use.
5. **"Never use `IgnoreQueryFilters`" (convention):** with EF Core 10 named filters, a safer rule is "never call `IgnoreQueryFilters` without filter names, and only inside repository methods that need it".

## C4. What could not be confirmed (verify before relying on it)
- Whether `HybridCache` stampede protection works across instances when a distributed cache is configured.
- The final text of NIST SP 800-63B-4 (15 and 8 character minimums, composition rules, rotation): only secondary summaries were retrieved.
- OWASP's exact bcrypt and PBKDF2-SHA512 numbers.
- The V3 hash algorithm and any .NET 10 changes in `PasswordHasher`.
- OAuth 2.1 and RFC 8725bis current status (drafts change often).
- Full PostgreSQL 18 release notes (only announcements and press material were retrieved), and which PostgreSQL version the project's server actually runs.
- Details of EF Core 10 named query filters in the official page (the snippets confirmed behaviour; code samples were not verified).

## C5. Updated priority notes from the research
- **C2 (concurrency token)** is cheaper than assumed: an `xmin` mapping needs no schema change (empty migration).
- **S4 and S5 belong together:** raise `PasswordHasherOptions.IterationCount` (the adapter currently creates `new PasswordHasher<Employee>()` with defaults) and persist the rehash when the hasher reports `SuccessRehashNeeded`.
- **A4 and A1** can be solved together by moving to `AddProblemDetails()` + `UseStatusCodePages()` + an `IExceptionHandler`, remembering that .NET 10 suppresses diagnostics for handled exceptions.
- **S7** can use the built-in rate limiter for a single instance; plan the gateway or a shared limiter before scaling out.
- **C5 and F4/F5** can share `HybridCache`.
- **Before any package upgrade** read the Npgsql 10.0 and EF Core 10 breaking-change notes.

---

## Keeping this document current
- After a package upgrade or when a standard changes (NIST, OWASP, IETF drafts), re-check Part C.
- After any performance run, update section A3 with the date, build type and numbers.
- When a finding in section A2 is fixed, mark it **Done** with the date and the measured or tested effect, and update the related guides.
- When `PLAN.md` changes a rule, update the matching findings and section A5.
- Add situations to Part B when a real incident or review teaches something new; keep entries short, practical and verifiable.
