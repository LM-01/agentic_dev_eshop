# web 07 — Clear basket

**Status:** Not started

## Goal
Let a visitor empty the whole basket with one button on the basket page, and see the empty state and a nav count of 0.

## Depends on
web/03, web/04, basket-api/01, basket-api/05

## Context

## Scope
- [ ] `BasketClient.ClearAsync`, which calls `DELETE /basket`.
- [ ] `/basket` has a **Clear basket** button (`data-testid`) when the basket has lines.
- [ ] After the call the page shows the empty state, and `BasketState` is refreshed.

## Data model

## Explicit non-goals
- No quantity input (web/05), no per-line remove (web/06), and no Checkout link (web/10).
- No confirmation dialog and no undo.
- Every amount shown comes from Basket's response. No page asks Catalog for a price again and no price is sent to any service.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks

## Files touched

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [ ] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [ ] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: click **Clear basket** → the empty state shows with its link to `/`, and the nav count shows 0, with no page reload.
- [ ] `GET http://localhost:5202/basket` → `{"items":[],"total":0}`. Reload `/basket` → still the empty state.
- [ ] Browser: with an empty basket, `/basket` shows no **Clear basket** button.
- [ ] Dashboard → Traces: the click shows `webfrontend` → `DELETE /basket` on `basket-api`, and no `catalog-api` or `ordering-api` span.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
