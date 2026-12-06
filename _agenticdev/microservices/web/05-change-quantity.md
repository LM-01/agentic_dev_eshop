# web 05 — Change quantity

**Status:** Not started

## Goal
Let a visitor change a line's quantity on the basket page and see the line total, the basket total and the nav count update.

## Depends on
web/03, web/04, basket-api/01, basket-api/03

## Context

## Scope
- [ ] `BasketClient.UpdateQuantityAsync(productId, quantity)`, which calls `PUT /basket/items/{productId}` with `{quantity}` only.
- [ ] Each line on `/basket` has a quantity input (minimum 1) that sends the PUT on change. `data-testid` on the input.
- [ ] After the call, the line total and basket total shown are the ones Basket returns, and `BasketState` is refreshed.

## Data model

## Explicit non-goals
- No remove or clear (web/06, 07), and no Checkout link (web/10).
- No plus and minus buttons, and no quantity of 0 meaning remove. Removing a line is web/06.
- No price in the request. The new line total and basket total come from what Basket returns, and no page asks Catalog for a price again.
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
- [ ] Setup: `DELETE http://localhost:5202/basket`, then add product 1 × 2 and product 3 × 1 with `POST http://localhost:5202/basket/items`. Browser, `/basket`: set product 1's quantity to 3 → its line total, the basket total and the nav count (4) update with no page reload.
- [ ] `GET http://localhost:5202/basket` → product 1 has quantity 3 and `total` equals the basket total on screen. Reload `/basket` → same values.
- [ ] Browser: enter 0 in the quantity input → `GET http://localhost:5202/basket` still shows the previous quantity, and the nav count is unchanged.
- [ ] Dashboard → Traces: the change shows `webfrontend` → `PUT /basket/items/1` on `basket-api`, and no `catalog-api` span.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
