# web 10 — Checkout page

**Status:** Not started

## Goal
Let a visitor place an order from the basket at `/checkout`: show a summary, take name, email and address, make one call to Basket, and land on the order page. The Checkout link on the basket page arrives here, with the page it points to.

## Depends on
web/03, web/04, web/08, basket-api/01, basket-api/06

## Context

## Scope
- [ ] `BasketClient.CheckoutAsync(name, email, address)`, which calls `POST /basket/checkout` with `{name, email, address}` only and reads `{orderId}`.
- [ ] `/checkout` shows a basket summary (lines and total from `GET /basket`) and a form with name, email and address, all required, and **Place order**. `data-testid` on each field and on the button.
- [ ] Empty fields show validation messages and send nothing.
- [ ] On success, refresh `BasketState` and go to `/orders/{orderId}`. On an error, show a message and leave the basket as it is.
- [ ] With an empty basket, `/checkout` shows a message with a link to `/`.
- [ ] A **Checkout** link on `/basket` that goes to `/checkout`.

## Data model

## Explicit non-goals
- No call to Ordering from this page: checkout is one call to Basket, and no page calls Ordering to create anything.
- No price or total in the request. The summary shows what Basket returns, and no page asks Catalog for a price again.
- No email-format or length checks in Web beyond "required". Ordering owns those.
- No retry, idempotency key or double-click guard beyond the Aspire defaults (the known gap in PROJECT.md §12, F19).
- No orders list and no "my orders" page.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`.

## Tasks

## Files touched

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [ ] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [ ] Setup: `DELETE http://localhost:5202/basket`. Browser, `/checkout` → the empty-basket message with a link to `/`.
- [ ] Browser: add product 1 × 2 and product 3 × 1 on `/`, open `/basket`, click **Checkout** → `/checkout` shows both lines and the same total as `/basket`.
- [ ] Browser: click **Place order** with every field empty → a validation message shows for each field, the URL stays `/checkout`, Dashboard → Traces shows no `POST /basket/checkout`, and `GET http://localhost:5202/basket` still has both lines.
- [ ] Browser: fill Ada Lovelace, `ada@example.com`, `1 Analytical Way, London`, click **Place order** → the URL becomes `/orders/<guid>`, the order page shows the two lines, the same total as the summary and status `Submitted`, and the nav count shows 0. `GET http://localhost:5202/basket` → `{"items":[],"total":0}`.
- [ ] Dashboard → Traces: the submit shows `webfrontend` → `POST /basket/checkout` on `basket-api` → `POST /orders` on `ordering-api` → postgres, and no `POST` from `webfrontend` straight to `ordering-api`.
- [ ] pgAdmin Query Tool on `orderingdb`: `SELECT "CustomerName", "Status" FROM "Orders";` → includes `Ada Lovelace`, `Submitted`.
- [ ] Failure: add a line, stop `ordering-api` in the dashboard, submit the form → an error message shows on the page, the URL stays `/checkout`, and `GET http://localhost:5202/basket` still has the line (it can take a while for the resilience retries to give up). Restart `ordering-api` afterwards.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`. `src/EshopClaude.AppHost/` is untouched.

## References
