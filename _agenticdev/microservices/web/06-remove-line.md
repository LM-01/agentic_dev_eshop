# web 06 — Remove line

**Status:** Not started

## Goal
Let a visitor remove one product line from the basket on the basket page, and see the totals, the nav count and the empty state follow.

## Depends on
web/03, web/04, basket-api/01, basket-api/04

## Context

## Scope
- [ ] `BasketClient.RemoveItemAsync(productId)`, which calls `DELETE /basket/items/{productId}`.
- [ ] Each line on `/basket` has a **Remove** button (`data-testid`).
- [ ] After the call the page shows the basket Basket returns (the line gone, a new total, or the empty state), and `BasketState` is refreshed.

## Data model

## Explicit non-goals
- No quantity input (web/05) and no clear-all (web/07), and no Checkout link (web/10).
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
- [ ] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: click **Remove** on product 3 → the line disappears, the basket total drops to 2 × the price of product 1, and the nav count shows 2, with no page reload.
- [ ] `GET http://localhost:5202/basket` → only product 1 remains and `total` matches the screen.
- [ ] Browser: click **Remove** on product 1 → the empty state shows with its link to `/`, and the nav count shows 0. `GET http://localhost:5202/basket` → `{"items":[],"total":0}`.
- [ ] Dashboard → Traces: the click shows `webfrontend` → `DELETE /basket/items/3` on `basket-api`, and no `catalog-api` span.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
