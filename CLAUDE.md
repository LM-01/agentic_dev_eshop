# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Architecture rules

- Three microservices — `Catalog.Api`, `Basket.Api`, `Ordering.Api` — plus a Blazor storefront, orchestrated by the Aspire AppHost.
- Database per service: one PostgreSQL server with `catalogdb` for Catalog and `orderingdb` for Ordering, and Redis for Basket. No service reads another service's database.
- Checkout is owned and orchestrated by `Basket.Api`.
- Services talk over synchronous HTTP through Aspire service discovery. No API gateway, no message broker, no events.
- Out of scope: login, identity, payments, deployment. Don't propose them.

## Decisions

- Never build behaviour a spec does not ask for, and never add an exception to `_agenticdev/PROJECT.md` on your own. Put it in the spec's Open questions as `agent: needs confirmation` and ask.
- Never write an agent suggestion as the user's decision (no "by my decision"). Each decision in a spec names its source: `PROJECT.md §x`, `user`, or `agent: needs confirmation`.

## Workflow

- Foundation work is committed on `main`. From the first spec, one spec covers one or more related sub-features of one service (its Covers line) on one feature branch, merged locally into `main` with `git merge --no-ff` (see WOW.md). Pull requests are not used yet; they come later.
- Before committing, the solution must build and `aspire run` must start every resource healthy. `dotnet test src/EshopClaude.sln --no-build` checks both: `AppHostFixture` waits until every project resource is healthy (WOW.md, Standard Definition of Done).
- The detailed scope lives in `_agenticdev/PROJECT.md` and the build order in `_agenticdev/PLAN.md`. Reference them, don't copy them.

## Way of working

The spec-driven delivery rules (branches, merges, the per-spec cycle, session hygiene) live in this file:

@_agenticdev/WOW.md

## Commands

```bash
dotnet build EshopClaude.sln   # from src/
aspire run                     # from src/ — starts the full distributed app + dashboard
```

- Single test: `dotnet test --filter "FullyQualifiedName~TestClassOrMethodName"`.
- No data volumes on Postgres/Redis — every `aspire run` and test run starts from a clean state. Don't add volumes.

## Conventions

- All projects target `net10.0`.
- Minimal APIs in `Program.cs`; DTOs are records.
- Every API project calls `builder.AddServiceDefaults()` and `app.MapDefaultEndpoints()` in `Program.cs`.
- No shared contracts project — each consumer defines its own DTO records for the services it calls.

## Naming

- Projects: `EShopClaude.<Name>` (e.g. `EShopClaude.Catalog.Api`).
- AppHost resources: `catalog-api`, `basket-api`, `ordering-api`, `webfrontend`.
