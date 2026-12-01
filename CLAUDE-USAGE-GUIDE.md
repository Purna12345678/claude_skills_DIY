# Claude Usage Guide

How to use Claude Code on this project, and on any project. It explains which files configure Claude, why each one exists, how it helps, and which habits give good results.

> **Status legend** used in this guide
> - **EXISTS**: already in this repository.
> - **PROPOSED**: recommended, not created yet. Create it only after deciding it is worth it.
> - **GENERAL**: applies to any project, not only this one.
>
> `CLAUDE.md` stays the source of truth for project rules. `PLAN.md` stays the source of truth for requirements. This guide explains how to *work with Claude*; it does not replace either file.

---

## Table of contents

1. [The mental model](#1-the-mental-model)
2. [Map of Claude-related files](#2-map-of-claude-related-files)
3. [Files that exist today](#3-files-that-exist-today)
4. [Files to add (proposed)](#4-files-to-add-proposed)
5. [Daily workflow](#5-daily-workflow)
6. [Writing good prompts](#6-writing-good-prompts)
7. [Situation playbook (this project)](#7-situation-playbook-this-project)
8. [Situation playbook (any project)](#8-situation-playbook-any-project)
9. [Managing context and cost](#9-managing-context-and-cost)
10. [Safety, secrets and permissions](#10-safety-secrets-and-permissions)
11. [Verifying AI-written code](#11-verifying-ai-written-code)
12. [Git and review habits](#12-git-and-review-habits)
13. [Common mistakes and fixes](#13-common-mistakes-and-fixes)
14. [Maintaining this setup](#14-maintaining-this-setup)
15. [Quick reference](#15-quick-reference)
16. [Claude Code slash commands](#16-claude-code-slash-commands)

---

## 1. The mental model

Claude Code is an assistant that can read your files, run commands and edit code, working inside your terminal or IDE. Three facts shape everything else:

1. **It starts every session knowing nothing about your project except what it can read.** `CLAUDE.md`, memory and the files it opens are its whole knowledge. Whatever you want it to "just know" must be written down.
2. **Its working memory (the context window) is limited.** Long sessions fill up, quality drops, and old instructions get diluted. Short, focused sessions beat marathon ones.
3. **Advice and enforcement are different.** `CLAUDE.md` is advice the model may occasionally miss. Permissions and hooks are enforced by the program itself. Put important guarantees (never read secrets, always build after edits) into enforced settings, not only into prose.

A good setup therefore has four layers:

| Layer | Purpose | Strength |
|---|---|---|
| Instructions (`CLAUDE.md`, memory) | What the project is and its rules | Advice |
| Skills and commands | Repeatable, multi-step workflows | Advice, but structured |
| Subagents | Heavy reading or review in a separate context | Isolation |
| Settings (permissions, hooks) | Guarantees | Enforced |

---

## 2. Map of Claude-related files

| Path | Shared via git? | Status | One-line purpose |
|---|---|---|---|
| `CLAUDE.md` (root) | Yes | EXISTS | Project rules loaded every session |
| `PLAN.md` | Yes | EXISTS | Requirements and out-of-scope list |
| `.claude/skills/<name>/SKILL.md` | Yes | EXISTS (5 skills) | Specialised workflows |
| Auto-memory folder under `~/.claude/projects/...` | No (your machine) | EXISTS | Facts Claude remembers about you and the project |
| `.claude/settings.json` | Yes | PROPOSED | Shared permissions, hooks, env |
| `.claude/settings.local.json` | **No** (git-ignored) | PROPOSED | Personal overrides |
| `.claude/commands/*.md` | Yes | PROPOSED | Slash commands for repeated tasks |
| `.claude/agents/*.md` | Yes | PROPOSED | Subagents (reviewers, researchers) |
| Backend `CLAUDE.md` (in the real solution, `sourceepos\TaskManagement`, imported from the root file) | In the backend repository | EXISTS (2026-11-24) | Backend-only rules |
| `EmpMagement-Frontend/CLAUDE.md` | Yes | EXISTS (2026-11-24) | Frontend-only rules |
| `.mcp.json` | Yes (no secrets!) | PROPOSED, optional | External tool connections |
| `AI-Usage.md` | Yes | PROPOSED, required by `CLAUDE.md` | Record of AI help and verification |
| `~/.claude/CLAUDE.md` | No | GENERAL | Your personal rules for all projects |
| `~/.claude/settings.json` | No | GENERAL | Your personal settings for all projects |

Note: the real backend solution lives at `C:\Users\PUYadav\source\repos\TaskManagement` (see memory). Paths in commands, hooks and permissions must point to the right place; confirm before writing them.

---

## 3. Files that exist today

### 3.1 `CLAUDE.md`

**What:** the project's standing instructions. Claude loads it automatically at session start.

**Why it helps:** without it you would repeat "use Clean Architecture, DTOs only, no `IgnoreQueryFilters`..." in every prompt. With it, Claude follows conventions from the first message.

**What belongs in it**
- What the project is, its stack and folder layout.
- Rules that are *not obvious from reading the code*: soft delete behaviour, naming decisions, "never rename folders".
- How to build, test and lint.
- The definition of done.

**What does not belong**
- Anything Claude can read from the code in seconds (a list of every file).
- Long reference material (move it to a sibling file and link it).
- History and changelog text ("Last reviewed: ..." belongs in git or a docs file).
- Secrets, ever.

**Health check:** if it is longer than roughly 150-200 lines, split it (see section 4.4). Every line costs context in every session.

### 3.2 `PLAN.md`

The requirements, derived from the assignment. Claude is told to build only what it requires and to check the out-of-scope list. **Habit:** when a request seems to conflict with `PLAN.md`, ask Claude to point out the conflict and wait for your decision instead of silently choosing.

### 3.3 Skills in `.claude/skills/`

A skill is a folder with a `SKILL.md` (name, description, instructions) plus optional helper files. Claude loads a skill when the task matches its description, or when you type `/skill-name`.

| Skill | Use it when | Typical prompt |
|---|---|---|
| `code-review` | You finished a change and want a severity-ranked review against `PLAN.md` | "/code-review the changes in the working tree" |
| `unit-test-writing` | A service, component or rule has no tests | "/unit-test-writing add tests for TaskService status transitions" |
| `performance-testing` | An endpoint feels slow or you want load numbers | "/performance-testing check GET /api/tasks with 20,000 tasks" |
| `backend-frontend-compatibility-guard` | A DTO, route, enum or auth rule changed | "/backend-frontend-compatibility-guard after my DTO change" |
| `frontend-performance-optimizer` | The UI loads slowly or Lighthouse scores are low | "/frontend-performance-optimizer measure the dashboard" |

**Why skills instead of long prompts:** the workflow is written once, reviewed once, and reused identically. Results become consistent.

### 3.4 Auto-memory

Claude keeps small notes (for example "the real backend is at `source\repos\TaskManagement`") so you do not repeat them. Use it for facts about *you and your environment*, not for rules that belong in `CLAUDE.md`.

- Tell Claude "remember that ..." to save something.
- Tell it "forget ..." if a note is wrong or outdated.
- Treat memory as possibly stale: it records what was true when written.

---

## 4. Files to add (proposed)

Nothing in this section exists yet. Each item states what it is, why, how it helps and a starter example.

### 4.1 `.claude/settings.json`: shared permissions and guarantees

**What:** project settings checked into git. Controls which commands Claude may run without asking, which it may never run, and which files it may never read.

**Why:** two problems at once. Constant permission prompts for safe commands slow you down. And `CLAUDE.md` only *asks* Claude not to touch secrets; it cannot *prevent* it.

**How it helps:** safe commands run silently; secrets and destructive commands are blocked by the program.

Starter (adjust to your real paths and tools):

```json
{
  "permissions": {
    "allow": [
      "Bash(dotnet build:*)",
      "Bash(dotnet test:*)",
      "Bash(dotnet ef migrations list:*)",
      "Bash(npm run dev:*)",
      "Bash(npm run build:*)",
      "Bash(npm run lint:*)",
      "Bash(npm test:*)",
      "Bash(git status:*)",
      "Bash(git diff:*)",
      "Bash(git log:*)"
    ],
    "deny": [
      "Read(./**/.env)",
      "Read(./**/appsettings.Development.json)",
      "Read(./**/secrets.json)",
      "Bash(git push --force:*)",
      "Bash(git reset --hard:*)",
      "Bash(rm -rf:*)"
    ]
  }
}
```

Guidelines:
- Allow only **read-only or easily reversible** commands. Never allow-list `git push`, `dotnet ef database update` against a shared database, or anything that deletes.
- Deny rules win over allow rules.
- Syntax details change between versions; if a rule does not behave as expected, check the current docs (`/help`, or ask Claude to read the Claude Code settings documentation).

### 4.2 `.claude/settings.local.json`: personal overrides

**What:** the same format as above, but ignored by git.

**Why:** your personal paths, extra allowances or experiments should not be forced on teammates.

**Must do:** add this line to `.gitignore`:

```
.claude/settings.local.json
```

Never put secrets here either; use user-secrets or environment variables (see section 10).

### 4.3 Hooks: automatic checks that cannot be forgotten

**What:** commands the harness runs automatically at fixed moments (for example after Claude edits a file, or before it runs a command). They live in `settings.json` under `"hooks"`.

**Why:** "always build after changing C#" in `CLAUDE.md` is a request. A hook makes it automatic.

**Useful hooks for this project**

| Hook idea | Moment | Effect |
|---|---|---|
| Build after backend edits | After Edit/Write on `*.cs` | Broken builds and nullable-warning errors are caught immediately |
| Lint after frontend edits | After Edit/Write on `*.ts`/`*.tsx` | ESLint problems surface right away |
| Block editing applied migrations | Before Edit/Write on `Migrations/*` | Prevents rewriting history that already ran on a database |
| Block secret files | Before Read/Edit on `.env` | A second line of defence next to deny rules |

Shape of a hook (illustrative; confirm the current schema in the docs before using):

```json
{
  "hooks": {
    "PostToolUse": [
      {
        "matcher": "Edit|Write",
        "hooks": [
          { "type": "command", "command": "echo file changed" }
        ]
      }
    ]
  }
}
```

Guidelines:
- Keep hooks **fast**. A 2-minute test run after every edit makes sessions miserable. Prefer build and lint; run tests on demand.
- Hooks run with your permissions. Read every hook command as carefully as you would read a script from the internet.
- Easiest way to create one: ask Claude "set up a hook that runs `npm run lint` after I edit frontend files" (the `update-config` skill handles this), then read the result.

### 4.4 Folder-level `CLAUDE.md` files

**What:** `EmpManagment-Backend/CLAUDE.md` and `EmpMagement-Frontend/CLAUDE.md`. Claude loads a folder's file when it works in that folder, in addition to the root file.

**Why:** the root `CLAUDE.md` mixes backend rules, frontend rules and housekeeping. When Claude edits a React component it does not need the repository rules, and vice versa.

**How it helps:** less context used in every session, and rules appear exactly where they apply.

Suggested split:

| Keep in root `CLAUDE.md` | Move to backend `CLAUDE.md` | Move to frontend `CLAUDE.md` |
|---|---|---|
| Project summary and folder table | Clean Architecture dependency rules | `apiClient`, `useFetch`, `getFormErrors` rules |
| Skills table and how to maintain it | Repository, soft-delete and DTO conventions | Folder layout (`features/`, `components/ui`, ...) |
| Secrets, commit and "done means" rules | Plumbing (JWT, CORS, paging, compression) | Session storage, API address, layout notes |
| Pointers to the guides | Guide files to update | Performance notes |

Also remove the "Last reviewed ..." history line from the root file; git already records it.

### 4.5 Slash commands in `.claude/commands/`

**What:** a Markdown file per command; the file name becomes `/name`. Use `$ARGUMENTS` to pass text in.

**Why:** tasks you do repeatedly (add an endpoint, add a migration, run final checks) have fixed steps and a fixed order. Writing them once removes forgotten steps.

**How it helps:** the same checklist every time, even weeks later.

Example `.claude/commands/new-endpoint.md`:

```markdown
---
description: Add a backend endpoint end to end following project conventions
argument-hint: <short description of the endpoint>
---
Add this endpoint: $ARGUMENTS

Steps, in order:
1. Check PLAN.md: is it required and not out of scope? Stop and ask if unclear.
2. Domain/Application: DTOs (one class per file, ending Dto), service method, repository method.
3. Api: controller action, correct status codes, authorization.
4. Tests: service tests with mocked repositories; repository or API tests on real PostgreSQL.
5. Frontend: service method and types matching the DTO JSON names.
6. Update BACKEND-CODE-GUIDE.md.
7. Run build and tests, report the results.
```

Other worthwhile commands:
- `/add-migration <name>`: create the EF Core migration, review the generated SQL, never apply to a shared database without asking.
- `/done-check`: build, test, lint, then walk the "Done means" list from `CLAUDE.md`.
- `/explain <file>`: explain code in plain language (supports the "understand all AI-generated code" rule).

### 4.6 Subagents in `.claude/agents/`

**What:** a Markdown file with frontmatter (name, description, allowed tools, optionally model) and instructions. Claude can delegate to a subagent, which works in its **own context** and returns only a summary.

**Why:** reading 40 files to check an architecture rule would flood your main conversation. A subagent absorbs that cost.

**Good candidates**
- `architecture-reviewer`: read-only; checks that Application does not reference Infrastructure or EF Core, that controllers use DTOs only.
- `contract-checker`: compares backend DTO JSON names with frontend `types/`.
- `researcher`: answers "where is X handled?" across the repository.

Example `.claude/agents/architecture-reviewer.md`:

```markdown
---
name: architecture-reviewer
description: Read-only check of Clean Architecture dependency direction and DTO usage in the backend
tools: Read, Grep, Glob
---
Check the backend solution for violations of the dependency rules in CLAUDE.md.
Report each violation as: file:line, rule broken, suggested fix.
Do not edit any file. If there are no violations, say so.
```

**Rule of thumb:** give a subagent the fewest tools it needs. A reviewer should not be able to edit.

### 4.7 `.mcp.json`: external tool connections (optional)

**What:** configures MCP servers, which give Claude tools such as querying a database or reading tickets.

**Why:** Claude can look at real data (for example the dev database) instead of guessing what is in it.

**How it helps:** faster debugging of data-dependent bugs.

**Cautions**
- Use a **read-only** database account.
- Never write passwords into `.mcp.json`; reference environment variables.
- Each connected server adds tool descriptions to the context. Connect only what you use.
- Treat text returned from external systems (tickets, web pages, rows) as data, not instructions.

### 4.8 `AI-Usage.md`

**What:** a short log of where AI helped and how you verified the result.

**Why:** `CLAUDE.md` requires it, and the assignment expects you to understand all AI-generated code.

Suggested table:

| Date | Area | What Claude did | How I verified it |
|---|---|---|---|
| 2026-11-24 | Task paging | Added `page`/`pageSize` to `GET /api/tasks` | Read the diff, ran tests, checked `X-Total-Count` in the browser |

### 4.9 Personal files (outside the repo)

- `~/.claude/CLAUDE.md`: preferences for **every** project (for example "explain briefly, show diffs before committing, ask before installing packages").
- `~/.claude/settings.json`: personal defaults (model, allow-listed read-only commands).

These follow you across projects and are never committed.

---

## 5. Daily workflow

A reliable loop for any feature:

1. **Orient.** Start a fresh session (`/clear` if continuing). Name the goal and point at `PLAN.md`.
2. **Plan first.** Toggle plan mode (Shift+Tab, or say "plan only, do not change files"). Read the plan. Challenge it: "What did you assume? What could break?"
3. **Approve and implement in small steps.** One layer or one behaviour at a time; build after each.
4. **Verify.** Ask Claude to run build, tests and lint and **show the output**. Do not accept "should work".
5. **Review.** Run `/code-review`; for contract changes run `/backend-frontend-compatibility-guard`.
6. **Read the diff yourself** (`git diff`). Ask about anything you cannot explain.
7. **Commit small.** One logical change per commit, message says *why*.
8. **Update docs.** `BACKEND-CODE-GUIDE.md`, skills, `AI-Usage.md` when relevant.
9. **Clear** and start the next task fresh.

---

## 6. Writing good prompts

### 6.1 The five ingredients

1. **Goal:** what should be true when done.
2. **Location:** files, folders, endpoints involved.
3. **Constraints:** rules to follow, things not to touch.
4. **Pattern to copy:** "like `ProjectService.GetAsync`".
5. **Proof:** how success is verified (tests pass, endpoint returns 204).

### 6.2 Weak vs strong

| Weak | Strong |
|---|---|
| "Fix the bug in tasks" | "Creating a task with an empty title returns 500. Expected: 400 with a ProblemDetails error on `title`. Reproduce with a test first, then fix in `TaskService`." |
| "Add search" | "Add a `search` query parameter to `GET /api/employees`, case-insensitive on name and email, using `ILike` with escaping in the repository. Add repository tests on PostgreSQL." |
| "Make it faster" | "`GET /api/tasks` takes 900 ms with 20,000 tasks. Use `/performance-testing` to find the cause, report evidence before changing code." |
| "Clean this up" | "Refactor `TaskService.UpdateAsync` into smaller private methods. Behaviour must not change; existing tests must still pass." |

### 6.3 Useful phrases

- "Plan only; do not edit files yet."
- "List your assumptions before you start."
- "Show me the diff, do not commit."
- "Ask me if anything is ambiguous instead of guessing."
- "Find the root cause; do not just make the symptom disappear."
- "Do not touch anything outside `X`."
- "Explain this as if I were new to it."
- "What are the two other ways to do this, and why did you choose this one?"

### 6.4 Giving context cheaply

- Mention files with `@path/to/file` so Claude reads exactly what you mean.
- Paste the **exact error text**, not a paraphrase.
- Give the steps you took to reproduce, and what you expected.

---

## 7. Situation playbook (this project)

### 7.1 Add a new endpoint
1. State it in `PLAN.md` terms; check it is not out of scope.
2. Plan mode: DTOs, service method, repository method, controller action, status codes.
3. Implement layer by layer, building after each.
4. Tests: service (mocked repositories), repository and API (real PostgreSQL) via `/unit-test-writing`.
5. Frontend service and types using the exact JSON names (`taskItemId`, not `id`).
6. `/backend-frontend-compatibility-guard`, then update `BACKEND-CODE-GUIDE.md`.

### 7.2 Change a DTO or enum
Highest-risk change: backend and frontend can silently disagree. Always run the compatibility guard afterwards. Remember: required enum/bool/date in a request DTO must be nullable with `[Required]`.

### 7.3 Add or change a database column
1. Change the entity and Fluent configuration (never edit the database by hand).
2. Create a migration; **read the generated SQL**.
3. Never edit a migration that has already been applied; add a new one.
4. Check soft-delete rules (`DeletedAt`, partial unique index) still hold.
5. Apply to a local/dev database only, after you confirm.

### 7.4 A test fails
Paste the failing output. Ask: "Is the test wrong or the code wrong? Explain before changing anything." Never accept "I made the test pass" without understanding which side was wrong, and never allow weakened assertions to make a test green.

### 7.5 A page is slow
Measure first: `/frontend-performance-optimizer` (Lighthouse on the production build) for the UI, `/performance-testing` (k6) for the API. Decide whether the cause is frontend, backend or hosting from evidence, then fix the largest item.

### 7.6 Login or authorization problems
Give Claude the request, the response status and body, and the user role. Ask it to trace: fallback policy -> `[AllowAnonymous]` -> role attributes -> `OnTokenValidated` check. Do not paste real tokens or passwords into prompts.

### 7.7 A CORS error in the browser
Provide the browser console message and the origin. Check `Cors:AllowedOrigins` and whether the environment is Development. Ask Claude to explain which rule rejected the request before changing config.

### 7.8 Preparing a pull request or submission
Run `/done-check` (or do it by hand): build, tests, lint, `/code-review`, compatibility guard, docs updated, `AI-Usage.md` updated, no secrets, no build output staged.

---

## 8. Situation playbook (any project)

These apply to any codebase and any language.

### 8.1 Starting on an unfamiliar codebase
- Ask: "Give me a map: entry points, main modules, how a request flows, how to build and test."
- Ask it to find the three most important files and explain them.
- Run `/init` to generate a first `CLAUDE.md`, then edit it by hand; remove anything generic.
- Build and run the tests *before* changing anything, so you know the baseline.

### 8.2 Fixing a bug
1. Reproduce it (ideally as a failing test).
2. Ask for the **root cause** with evidence (logs, stack trace, code path).
3. Make the smallest fix.
4. Confirm the failing test now passes and nothing else broke.
5. Ask: "Where else could the same mistake exist?"

### 8.3 Refactoring safely
- Make sure tests exist first; if not, write characterisation tests (they pin current behaviour).
- State "behaviour must not change".
- Refactor in small steps, running tests after each.
- Do not mix refactoring and feature work in one commit.

### 8.4 Adding a feature
Requirements -> plan -> smallest vertical slice -> tests -> review -> docs. Resist adding "while I'm here" extras; they enlarge the diff and hide bugs.

### 8.5 Writing tests
- Ask for the **cases first** (happy path, boundaries, invalid input, permissions, concurrency), then the code.
- Prefer testing behaviour over implementation details.
- Review that assertions actually assert something; AI tests sometimes pass vacuously.
- Mutate on purpose: break the code briefly and confirm the test fails.

### 8.6 Debugging performance
Never optimise by guessing. Measure, find the bottleneck, change one thing, measure again. Ask Claude to present before/after numbers.

### 8.7 Security review
Ask for a review of: input validation, authentication and authorization, injection (SQL, command, XSS), secrets handling, dependency risks, error messages leaking internals. Use the `security-review` skill on pending changes. Treat findings as leads to verify, not verdicts.

### 8.8 Upgrading dependencies or frameworks
- One major upgrade at a time, on a branch.
- Ask Claude to read the official migration notes (not rely on memory) and list breaking changes that affect *your* code.
- Build, test and run the app after each step.

### 8.9 Working with legacy or undocumented code
- Ask for explanations first, changes later.
- Capture what you learn in `CLAUDE.md` or a docs file so the next session starts smarter.
- Wrap risky areas with tests before touching them.

### 8.10 Writing documentation
Let Claude draft from the code, then check every claim against the code. Wrong documentation is worse than none. Keep docs next to the code they describe.

### 8.11 Database and data work
- Review every generated migration or SQL statement.
- Test destructive changes on a copy.
- Never point Claude at production data; use a local copy or read-only access.

### 8.12 Working on several things at once
Use separate sessions, or git worktrees, so each task has its own folder and context. Do not interleave two unrelated tasks in one conversation.

### 8.13 Long or repetitive changes (many files)
Define the pattern on one file, review it, then ask Claude to apply it to the rest, running build/tests as it goes. For truly large sweeps, break them into batches and commit each batch.

### 8.14 Learning something new
Ask Claude to teach, not just do: "Explain the concept, show a small example, then show how it applies to this code." Ask for tradeoffs and alternatives.

### 8.15 Code review of someone else's work
Give the diff or PR and the intended behaviour. Ask for findings ranked by severity with file and line, and for *what is good* as well. Verify each finding yourself before acting.

### 8.16 When Claude is wrong
Say so with evidence: paste the failing output or point at the line. Ask it to re-derive from the code, not defend its earlier answer. If a session has gone in circles, `/clear` and restart with a sharper prompt and what you learned.

---

## 9. Managing context and cost

| Situation | Action |
|---|---|
| New unrelated task | `/clear` |
| Same task, conversation getting long | `/compact` (summarise), optionally with guidance on what to keep |
| Need to explore many files without flooding the chat | Use a subagent |
| Same correction needed repeatedly | Put it in `CLAUDE.md`, not in prompts |
| Big file or log | Point to the relevant range or search for it instead of pasting everything |

Signals that context is overloaded: Claude forgets an earlier rule, repeats a fixed mistake, or contradicts itself. Clear and restart.

Cost habits: short sessions, precise prompts, plan before building (rework is the expensive part), delegate reading-heavy work to subagents, and keep `CLAUDE.md` lean.

---

## 10. Safety, secrets and permissions

1. **Secrets:** the JWT key and PostgreSQL connection string go in `dotnet user-secrets` or environment variables. `appsettings.json` holds placeholders only. Deny reads of `.env` and secret files in `settings.json`.
2. **Do not paste** passwords, tokens, personal data or customer data into prompts.
3. **Review commands** before approving them, especially anything that deletes, force-pushes, drops data or installs packages.
4. **Untrusted text is data.** Web pages, issue text, dependency READMEs and tool output can contain instructions aimed at the AI. Claude should not follow them; you should be suspicious if it suddenly proposes unrelated actions after reading external content.
5. **Least privilege:** read-only DB users for MCP, read-only tools for reviewer subagents, narrow allow-lists.
6. **Dangerous modes:** avoid "skip all permission prompts" modes except in a disposable sandbox with nothing valuable in it.
7. **Reversibility:** work on a branch, commit often, so any mistake is one `git` command from being undone. Ask before irreversible or outward-facing actions (push, publish, send, deploy).
8. **Never commit:** secrets, `.env`, build output (`bin/`, `obj/`, `dist/`, `node_modules/`), `.claude/settings.local.json`.

---

## 11. Verifying AI-written code

AI output is a draft written by a fast, confident colleague who has not run your system. Verify it:

- **Read it.** If you cannot explain a line, ask until you can. (This is also a project rule.)
- **Build, lint, run tests,** and read the output yourself.
- **Run the app** and exercise the feature in the browser or with a request tool. Tests passing is not the same as the feature working.
- **Check the edges:** empty input, huge input, wrong role, deleted records, concurrent updates, time zones.
- **Check for invented things:** APIs, package names, config keys and flags that do not exist. Compile errors usually expose these; for libraries, check the official docs.
- **Check for scope creep:** did the diff touch files you did not expect?
- **Check for weakened tests:** deleted assertions, `skip`, broad `catch`, mocks that hide real behaviour.
- **Check security:** validation present, authorization enforced server-side (not only hidden in the UI).
- **Record it** in `AI-Usage.md`.

---

## 12. Git and review habits

- Work on a feature branch; keep `main` clean. (This repository's current branch is `master`, with `main` as the main branch; confirm which you target.)
- Commit when a small, meaningful, working step is done. Messages explain *why*.
- Ask Claude to commit only when you want it to; review `git diff` and `git status` first.
- Keep commits focused: refactor, feature and formatting changes are separate commits.
- Before opening a PR: `/code-review`, compatibility guard, tests green, docs updated.
- Do not let Claude force-push, rewrite shared history or skip hooks unless you explicitly decide so.

---

## 13. Common mistakes and fixes

| Mistake | Why it hurts | Fix |
|---|---|---|
| One giant session for a whole week | Context fills, rules get lost | `/clear` per task |
| Vague prompts | Claude guesses; you get plausible but wrong work | Use the five ingredients (section 6.1) |
| Skipping plan mode on big changes | Rework after the code is written | Plan, review, then implement |
| Trusting "it should work" | Untested code | Require build and test output |
| Giant `CLAUDE.md` | Costs context every session, instructions diluted | Split by folder; link long references |
| Putting enforcement in prose | Can be forgotten | Use permissions and hooks |
| Approving permission prompts blindly | Risky commands slip through | Read the command; allow-list only safe ones |
| Letting Claude "fix" tests by editing them | Hides real bugs | Ask which side is wrong first |
| Mixing refactor and feature | Unreviewable diff | Separate commits |
| Not recording decisions | Next session repeats the debate | Put durable rules in `CLAUDE.md` |
| Copying generated code you do not understand | You cannot maintain or defend it | Ask for explanations before accepting |

---

## 14. Maintaining this setup

- **When a rule changes** in `PLAN.md`, update `CLAUDE.md`, the guides and the matching skill checklists in the same change.
- **When Claude makes the same mistake twice,** add a short, specific rule to `CLAUDE.md` (or the folder file).
- **When a rule is never used,** delete it. Stale instructions cost context and can mislead.
- **Review the setup monthly:** skills still accurate? hooks still fast? allow-list still minimal? memory notes still true?
- **Keep this file honest.** When you create a PROPOSED item, change its status to EXISTS and add the real details.
- **Commands change between versions.** If a command, setting or schema here no longer works, trust the current official documentation.

---

## 15. Quick reference

### Starting and ending
| Do this | To get this |
|---|---|
| `/init` | Generate a first `CLAUDE.md` for a new project |
| `/clear` | Fresh context for the next task |
| `/compact` | Summarise a long session and continue |
| Shift+Tab | Cycle modes, including plan mode |
| `/help` | See commands available in your version |

### Project skills
`/code-review` | `/unit-test-writing` | `/performance-testing` | `/backend-frontend-compatibility-guard` | `/frontend-performance-optimizer`

### Project build and check commands
- Backend: `dotnet build`, `dotnet test` (from the backend solution root)
- Frontend (in `EmpMagement-Frontend/`): `npm run dev`, `npm run build`, `npm run lint`

### The ten-second checklist before you accept any change
1. Do I understand it?
2. Did it build, and did tests and lint pass (I saw the output)?
3. Did I run the feature myself?
4. Is the diff only what I asked for?
5. Any secrets, build output or personal files staged?
6. Are docs and `AI-Usage.md` updated?

### Suggested adoption order
1. `.gitignore` entry and `AI-Usage.md` (minutes, removes risk).
2. `.claude/settings.json` with allow and deny rules.
3. Build and lint hooks.
4. Split `CLAUDE.md` into root, backend and frontend files. (Done 2026-11-24; the backend file lives in the real solution and is imported by the root file because the backend is outside this repository.)
5. `/new-endpoint`, `/add-migration`, `/done-check` commands.
6. Subagents for architecture and contract checks.
7. `.mcp.json` for read-only database access, only if you need it.

---

## 16. Claude Code slash commands

Type `/` in the prompt to see the list for your version. Commands change between versions, so run `/help` and trust the current official documentation if one here is missing or behaves differently.

### Session and context
| Command | What it does |
|---|---|
| `/clear` | Starts a fresh conversation with empty context. Use it between unrelated tasks |
| `/compact [guidance]` | Summarises the conversation to free space and continues. Optional text says what to keep |
| `/context` | Shows how much of the context window is used, by category (system, tools, memory, skills, messages) |
| `/cost` | Shows token usage and cost for the session |
| `/resume` | Reopens an earlier conversation |
| `/rewind` | Goes back to an earlier point in the conversation, and optionally undoes file changes made after it |
| `/export` | Saves the conversation to a file or the clipboard |

### Project setup and memory
| Command | What it does |
|---|---|
| `/init` | Generates a first `CLAUDE.md` for the project. Edit it by hand afterwards |
| `/memory` | Opens and edits the memory files (`CLAUDE.md`, auto-memory) |
| `/add-dir` | Adds another folder to the session (for example the backend solution outside this repo) |
| `/permissions` | Shows and changes allow and deny rules for tools |
| `/hooks` | Shows the configured hooks |
| `/mcp` | Shows and manages MCP server connections |
| `/agents` | Manages subagents |

### Settings and models
| Command | What it does |
|---|---|
| `/config` | Opens settings such as theme and defaults |
| `/model` | Switches the model for the session |
| `/fast` | Toggles fast mode |
| `/status` | Shows version, model, account and connection status |
| `/doctor` | Checks the installation and setup for problems |

### Working with code and Git
| Command | What it does |
|---|---|
| `/code-review` | Reviews the current changes (also a project skill, see section 3.3) |
| `/security-review` | Security review of the pending changes on the current branch |
| `/simplify` | Reviews changed code for reuse and simplification, then applies the fixes |
| `/run` | Launches the app to confirm a change works in the real app |
| `/loop` | Repeats a prompt or command on an interval |
| `/schedule` | Creates or manages cloud scheduled tasks |

### Project skills (this repository)
| Command | What it does |
|---|---|
| `/code-review` | Review against the rules in `PLAN.md` |
| `/unit-test-writing` | xUnit (backend) and Vitest (frontend) tests |
| `/performance-testing` | k6 load tests of the API |
| `/backend-frontend-compatibility-guard` | Checks that the React app and the API agree |
| `/frontend-performance-optimizer` | Lighthouse and Core Web Vitals audit |

### Help
| Command | What it does |
|---|---|
| `/help` | Lists commands available in your version |

### Keyboard shortcuts worth knowing
| Key | What it does |
|---|---|
| Shift+Tab | Cycles modes, including plan mode |
| Esc | Stops what Claude is doing |
| `!` at the start of a prompt | Runs a shell command and puts the output in the conversation |
| `@` before a path | Adds that file to the prompt |
