# web 09 — Advance status

**Status:** Not started

## Goal
Let a visitor move an order along on the order page with an **Advance status** button, as a demo control (status is changed by hand, for show).

## Depends on
web/08, ordering-api/03, ordering-api/05

## Context

## Scope
- [ ] `OrderingClient.UpdateStatusAsync(id, status)`, which calls `PATCH /orders/{id}/status` with `{status}`.
- [ ] **Advance status** button (`data-testid`) on `/orders/{id}` that sends the next value in the order `Submitted`, `Processing`, `Shipped`, `Delivered`.
- [ ] The status badge shows the status Ordering returns. The button is hidden once the status is `Delivered`.

## Data model

## Explicit non-goals
- No going back, no choosing a status, and no transition rules in Web beyond "next value".
- No orders list, no edit, cancel or delete of an order.
- Every amount shown comes from Ordering's response. No page asks Catalog for a price again and no price is sent to any service.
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
- [ ] Setup, sent by you and not by a page: create an order as in web/08 (add a line, then `POST http://localhost:5202/basket/checkout`) and note its `orderId`.
- [ ] Browser, `/orders/<guid>`: status `Submitted`. Click **Advance status** → the badge shows `Processing` with no page reload, and `GET http://localhost:5203/orders/<guid>` returns `"status": "Processing"`.
- [ ] Browser: click twice more → `Shipped`, then `Delivered`, and the button is gone. Reload the page → still `Delivered` with no button.
- [ ] pgAdmin Query Tool on `orderingdb`: `SELECT "Id", "Status" FROM "Orders" WHERE "Id" = '<guid>';` → one row with `Status` equal to `Delivered`.
- [ ] Dashboard → Traces: each click shows `webfrontend` → `PATCH /orders/{id}/status` on `ordering-api`.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
