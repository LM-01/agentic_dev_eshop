# <Project name> — Build Plan

> **Template.** This plan puts `PROJECT.md` into build order. When the two disagree on order, follow this plan; when they disagree on design, follow PROJECT.md. Fill in the `_TBD_` phases once PROJECT.md §1–§5 are written. For a filled-in example see `_reference/eshop-dotnet/_agenticdev/PLAN.md` (example only).

## How to use this plan
- One spec = one feature branch (`WOW.md`), named after the spec file: `_agenticdev/microservices/<service>/NN-<slug>.md` → `feature/<service>-<NN>-<slug>`.
- Non-service work (skeleton, tooling, docs) is an improvement item: `improvement/NN-<slug>`.
- A spec is done only when its whole Definition of Done passes. Merge it before starting the next spec.
- On every step, in addition to its own checks: `npm run build` passes, `npm test` is green (all resources healthy), and `aspire run` shows every resource the step adds as Running/Healthy on the dashboard.
- Verification tools: **dashboard** (resources, console logs, env vars, traces), **HTTP checks** (`curl` against the endpoint the dashboard shows), **browser** (manual, or Claude in Chrome).

## Assumptions (override at approval if wrong)
1. Each service's schema, seed and store are built in that service's own specs, not in a separate data phase.
2. A service's calls to other services are that service's specs.
3. Every API step adds Vitest tests in `tests/` that call the service through its fixed port in `tests/src/resources.ts`.
4. No data volumes: every run starts with empty stores.

---

## Phase 1 — Skeleton (done)
### 1.1 TypeScript template
- **Item:** `improvement/01-typescript-template`
- TypeScript AppHost, placeholder `sample-api` (Hono, `/health`, OpenTelemetry), Vitest harness that starts `aspire run` and waits for health, workflow docs and skills.

## Phase 2 — Infrastructure
### 2.1 _TBD_ Data resources
- **Item:** improvement, or the first spec of each service (decide here).
- `aspire add postgres` / `aspire add redis`, containers and databases in `apphost.mts`, no volumes.
- **Verify:** dashboard shows the containers running; `npm test` still green.

## Phase 3 — Services
Build order: _TBD_ (e.g. the services nobody depends on first).
Cross-service dependencies: _TBD_ (e.g. `basket-api/02` needs `catalog-api/04`).

### 3.1 _TBD_ <service>
- **Owns:** _TBD_
- **Specs:** `_agenticdev/microservices/<service>/` — `01-…`, `02-…`

## Phase 4 — Frontend
### 4.1 _TBD_ Layout and first page
- React + Vite app under `services/web`, registered with `addViteApp`, references the APIs it calls.

## Phase 5 — End-to-end
### 5.1 Playwright e2e (PROJECT.md §9)
- Add `@playwright/test` to `tests/`, reuse the AppHost global setup, walk the happy path with `data-testid` selectors.
- **Verify:** passes twice in a row (clean state each run).

---

## Step summary
| Step | Branch | Main paths | Key verification |
|---|---|---|---|
| 1.1 | `improvement/01-typescript-template` | everything | build, `npm test` health |
| _TBD_ | | | |
