# web 04 — Nav basket count

**Status:** Not started

## Goal
Show how many items are in the basket in the nav on every page, and keep it current after the visitor adds a product. A scoped state service that the layout and the pages share is what the later basket controls refresh. It is a separate spec from the basket page because it needs the shared circuit from web/02 and nothing on the basket page.

## Depends on
web/02, web/03, basket-api/01

## Context

## Scope
- [ ] Scoped `BasketState` that holds the item count (the sum of line quantities), reads it from `GET /basket`, and raises a change event.
- [ ] The nav shows the count next to the Basket link on every page, loaded on first render. `data-testid` on the count.
- [ ] The **Add to cart** button on `/` refreshes `BasketState` after a successful add.

## Data model

## Explicit non-goals
- No refresh from the basket page controls or checkout (web/05, 06, 07 and 10 call the refresh).
- No polling, and no push from other visitors. The basket is shared, so the count is correct at page load and after this visitor's own actions.
- No new Basket endpoint: the count is computed in Web from `GET /basket`.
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
- [ ] Setup: `DELETE http://localhost:5202/basket`. Browser, any page: the nav count shows 0.
- [ ] Setup: `POST http://localhost:5202/basket/items` with `{"productId":1,"quantity":2}`, then with `{"productId":3,"quantity":1}`. Reload `/` and `/basket` → the nav count shows 3 on both.
- [ ] Browser, `/`: click **Add to cart** on product 2 → the nav count changes from 3 to 4 with no page reload (DevTools → Network shows no document request).
- [ ] Browser: go to `/basket` and back to `/` → the count stays 4.
- [ ] Dashboard → Traces: the add click shows `POST /basket/items` followed by one `GET /basket` on `basket-api`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
