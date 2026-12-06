# web 02 — Add to cart

**Status:** Not started

## Goal
Let a visitor add a product to the shared basket from the Products page, without a page reload. This is the first web spec with a button, so it turns on interactive server rendering for the whole app so that later specs share one circuit. It is the first page to call Basket, so it adds that reference.

## Depends on
web/01, basket-api/02

## Context

## Scope
- [ ] Interactive server render mode set globally (`Routes` and `HeadOutlet` in `App.razor`).
- [ ] Typed `BasketClient` (`https+http://basket-api`) with Web's own records and `AddItemAsync(productId, quantity)`, which calls `POST /basket/items` with `{productId, quantity}` only.
- [ ] Each product card has an **Add to cart** button (`data-testid`) that adds quantity 1 without a page reload.
- [ ] AppHost: `webfrontend` adds `WithReference(basket).WaitFor(basket)`.

## Data model

## Explicit non-goals
- No basket count, toast or other feedback after the click (web/04 adds the nav count).
- No basket page, quantity picker or other basket controls.
- No price in the request and no price taken from Catalog by this page. Basket snapshots name and price from Catalog itself, and no page asks Catalog for a price again.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`, apart from the `webfrontend` registration in the AppHost.

## Tasks

## Files touched

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [ ] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [ ] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…` and `services__basket-api__…` are present, and there is no `services__ordering-api__…`.
- [ ] Setup: `DELETE http://localhost:5202/basket`. Browser, `/`: click **Add to cart** on product 1. DevTools → Network shows no new document request after the click, and a WebSocket connection to `/_blazor` is open.
- [ ] `GET http://localhost:5202/basket` → one line for product 1, quantity 1, with the name and price Catalog returns for product 1. Click it again → quantity 2. Click **Add to cart** on product 3 → two lines, and `total` equals the sum of unit price × quantity.
- [ ] Dashboard → Traces: the click shows `webfrontend` → `POST /basket/items` on `basket-api` → `GET /products/{id}` on `catalog-api`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
