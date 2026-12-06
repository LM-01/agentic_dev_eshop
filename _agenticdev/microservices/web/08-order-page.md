# web 08 — Order page

**Status:** Not started

## Goal
Show a placed order at `/orders/{id}`. The checkout page redirects here, so this page is built first and can be checked with an order created by hand. It is the first page to call Ordering, so it adds that reference.

## Depends on
web/01, ordering-api/03

## Context

## Scope
- [ ] Typed `OrderingClient` (`https+http://ordering-api`) with Web's own records and `GetOrderAsync(id)`, which calls `GET /orders/{id}`.
- [ ] `/orders/{id}` shows the order id, date, customer, lines, total and a status badge. `data-testid` on the id, lines, total and status badge.
- [ ] An unknown id, or an id that is not a GUID, shows a "not found" state with a link to `/`.
- [ ] AppHost: `webfrontend` adds `WithReference(ordering).WaitFor(ordering)`.

## Data model

## Explicit non-goals
- No **Advance status** button (web/09).
- No "my orders" or orders list page, and no link to this page from the nav. It is reached by its URL, and later by the checkout redirect (web/10).
- No edit, cancel or delete of an order.
- Every amount shown comes from Ordering's response. No page asks Catalog for a price again and no price is sent to any service.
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
- [ ] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…`, `services__basket-api__…` and `services__ordering-api__…` are all present.
- [ ] Setup, sent by you and not by a page: `DELETE http://localhost:5202/basket`, `POST http://localhost:5202/basket/items` with `{"productId":1,"quantity":2}`, then `POST http://localhost:5202/basket/checkout` with `{"name":"Ada Lovelace","email":"ada@example.com","address":"1 Analytical Way, London"}` → `200` with `{"orderId":"<guid>"}`.
- [ ] Browser, `/orders/<guid>`: shows the id, the date, Ada Lovelace with the email and address, one line for product 1 × 2, total `$39.98` and status `Submitted`. The values match `GET http://localhost:5203/orders/<guid>`.
- [ ] Browser: `/orders/00000000-0000-0000-0000-000000000000` and `/orders/not-a-guid` each show the "not found" state with a link to `/`.
- [ ] Dashboard → Traces: the `GET /orders/<guid>` page load shows `webfrontend` → `GET /orders/{id}` on `ordering-api` → a postgres span.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
