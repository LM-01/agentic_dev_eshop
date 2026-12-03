# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

EShopClaude is a minimal e-commerce demo (Products → Basket → Checkout → Order) built as .NET 10 / Aspire microservices, developed via spec-driven agentic coding. The full spec is `_agenticdev/PROJECT.md`; the step-by-step build order (which supersedes the spec's own build-order section when they conflict) is `_agenticdev/PLAN.md`. **Read both before adding or changing a service** — they define scope, endpoints, and the deliberately-omitted features (no auth, no per-visitor baskets, no stock, no EF migrations, etc. — see PROJECT.md §1 "Deliberately left out").

`_agenticdev/PLAN.md` also tracks progress: each step is its own feature branch/PR (`feature/<step-id>-<slug>`), with explicit verification criteria. Check it to see what's already built vs. what's next before starting work.

## Workflow

One plan step (from `_agenticdev/PLAN.md`) = one branch = one PR.

- Branch off `main`, named `feature/<step-id>-<slug>` (e.g. `feature/2.2-catalog-data`), matching the step's row in PLAN.md's step-summary table.
- A step is done only when **all of its verification criteria pass** (each step in PLAN.md lists its own, plus the standing checks below). Only then merge it back into `main`.
- **Every step must leave `main` green.** Before merging, confirm:
  - `dotnet build EshopClaude.sln` succeeds.
  - `dotnet test` is green (Docker running once integration tests exist).
  - `aspire run` (or F5 on AppHost) shows every resource the step adds as Running/Healthy on the dashboard — don't rely on build/test alone to confirm a step works.
- Don't start the next step until the current one is merged.

## Commands

All from `src/` unless noted.

```bash
dotnet build EshopClaude.sln          # build everything
dotnet test                           # run tests (tests/EshopClaude.Tests) — needs Docker once Aspire.Hosting.Testing / integration tests exist
aspire run                            # or F5 on AppHost — starts the full distributed app + dashboard
```

- Run a single test: `dotnet test --filter "FullyQualifiedName~TestClassOrMethodName"`.
- The e2e Playwright test (once added, Phase 6 of the plan) needs Docker running and a one-time `playwright install chromium` (run the `playwright.ps1` script from the Tests build output).
- No data volumes are configured on Postgres/Redis — every `aspire run` and every test run starts from a clean state. Don't add volumes; several verification steps and the e2e test rely on this.

## Architecture

```
Browser ──► Web (Blazor Server, the only externally-exposed endpoint)
              ├─► Catalog.Api  ──► postgres / catalogdb
              ├─► Basket.Api   ──► redis ("cache")
              │      ├─► Catalog.Api   (GET product, on add-to-cart)
              │      └─► Ordering.Api  (POST order, on checkout)
              └─► Ordering.Api ──► postgres / orderingdb
```

- **Communication is synchronous HTTP only**, via Aspire service discovery (`https+http://catalog-api`, etc.) through typed `HttpClient`s. No gateway, broker, or events. Only `Web` calls `WithExternalHttpEndpoints()`; the browser never calls an API directly, so there is no CORS.
- **No shared contracts project.** Each consumer (Basket calling Catalog/Ordering, Web calling all three) defines its own DTO records locally rather than referencing another service's types.
- **Ordering never calls out.** It's plain CRUD with no workflow logic; Basket.Api owns the checkout orchestration (loads basket from Redis → trusts the snapshotted prices/names, doesn't re-query Catalog → POSTs to Ordering → only deletes the Redis basket after Ordering confirms). See PROJECT.md §6 for the exact failure semantics (Ordering failure ⇒ 500, basket preserved, no retry/compensation beyond Aspire's default resilience handler).
- **Basket has a single hard-coded key** (`basket:demo`) — there's no login/session, so all visitors share one basket. This is a deliberate demo limitation, not a bug.
- **Snapshotting**: Basket.Api snapshots product name/price from Catalog at add-to-cart time (never trusts a caller-supplied price); Ordering.Api snapshots order lines with no FK back to Catalog.
- Projects under `src/` keep the Aspire-starter `EshopClaude.*` naming. `EshopClaude.ServiceDefaults` (service discovery, resilience, health checks, OpenTelemetry via `AddServiceDefaults()` / `MapDefaultEndpoints()`) is referenced by every service — new services must call both.
- AppHost (`src/EshopClaude.AppHost/AppHost.cs`) currently wires services with `AddDotnetProject(name, path)` (Aspire.Hosting.Dotnet), not `AddProject<Projects.X>` — this differs from the style shown in PROJECT.md §4; follow whichever the AppHost file actually uses, and check PLAN.md step 1.2 notes if this changes.
- Minimal APIs live directly in each service's `Program.cs`; DTOs are records.

## Current state vs. plan

As of the latest commits, the project skeleton exists (AppHost + 3 empty API projects + health checks, PLAN.md Phase 1 steps 1.1–1.2) but none of the services, data persistence, inter-service calls, or storefront pages are implemented yet. Consult `_agenticdev/PLAN.md`'s step summary table and recent git history to confirm the current phase before assuming any endpoint, entity, or page exists.
