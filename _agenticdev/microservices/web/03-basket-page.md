# web 03 — Basket page

**Status:** Not started

## Goal
Let a visitor review what is in the shared basket at `/basket`. It is read-only, so the controls that change the basket can each be built and verified on their own afterwards.

## Depends on
web/02, basket-api/01

## Context

## Scope
- [ ] `BasketClient.GetBasketAsync`, which calls `GET /basket` and reads it into Web's own records.
- [ ] `/basket` lists each line: name, unit price, quantity and line total (unit price × quantity from Basket's response), plus the basket total from Basket's response. `data-testid` on the lines, their quantity and the total.
- [ ] Empty state with a link back to `/`.
- [ ] A Basket link in the nav.

## Data model

## Explicit non-goals
- No quantity input, remove button or clear button (web/05, 06, 07).
- No Checkout link (web/10 adds it with the checkout page).
- No nav count (web/04).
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
- [ ] Dashboard → `webfrontend` → Environment variables: unchanged from web/02 (catalog-api and basket-api, no ordering-api).
- [ ] Setup: `DELETE http://localhost:5202/basket`. Browser, `/basket`: the empty state shows with a link that goes to `/`.
- [ ] Browser: on `/`, click **Add to cart** on product 1 twice and product 3 once. Click the Basket link in the nav → `/basket` shows two lines (quantities 2 and 1) with unit prices, line totals and a basket total equal to `total` from `GET http://localhost:5202/basket`.
- [ ] Browser: the page has no quantity input, remove button, clear button or Checkout link.
- [ ] Dashboard → Traces: the `GET /basket` page load shows `webfrontend` → `basket-api`, and no `catalog-api` span.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
