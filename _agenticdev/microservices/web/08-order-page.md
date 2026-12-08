# web 08 — Order page

**Status:** Done (fb0ba82)

## Goal
Show a placed order at `/orders/{id}`. The checkout page redirects here, so this page is built first and can be checked with an order created by hand. It is the first page to call Ordering, so it adds that reference.

## Depends on
web/01, ordering-api/03

## Context
- **Today:** `EshopClaude.Web` has typed clients `CatalogClient` and `BasketClient` (`https+http://<svc>`), registered in `Program.cs`; pages load data in `OnInitializedAsync` (see `Basket.razor`).
- **Today:** `App.razor` sets a global `InteractiveServer` render mode; `Routes.razor` has no `<NotFound>`.
- **Today:** `ordering-api` `GET /orders/{id}` returns `OrderDto(Id, CreatedAt, CustomerName, CustomerEmail, ShippingAddress, Status, Total, Lines)` with `OrderLineDto(ProductId, Name, UnitPrice, Quantity)`; an unknown GUID or non-GUID is 404 (ordering-api/03).
- **Today:** the AppHost `webfrontend` registration references `catalog` and `basket` only.
- **Decisions:**
  - Typed client in `src/EshopClaude.Web/OrderingClient.cs` (`https+http://ordering-api`), registered in `Program.cs` as the others are. Web's own records `Order` and `OrderLine` mirror the DTOs; no shared contracts project.
  - `GetOrderAsync(Guid id)` calls `GET /orders/{id}` and returns `Order?`, `null` on 404 — a narrow exception to §8 for this call, like `BasketClient.RemoveItemAsync`. Any other failure throws.
  - Route is `@page "/orders/{Id}"` with a `string` id; the page `Guid.TryParse`s it. A parse failure shows the not-found state and never calls Ordering; a well-formed GUID that returns `null` shows the same state. Forced by the DoD (`/orders/not-a-guid`) and by `Routes.razor` having no `<NotFound>`.
  - No `@rendermode` on the page: the global `InteractiveServer` already applies.
  - `data-testid` values: `order-id`, `order-date`, `order-customer`, `order-line`, `order-total`, `order-status`, mirroring the `basket-*` names.
  - The date shows as UTC: `CreatedAt.ToString("yyyy-MM-dd HH:mm 'UTC'")`.
  - The status badge is one Bootstrap class (`badge bg-secondary`) showing whatever status string Ordering returns.
  - No automated tests: the Playwright test is Phase 6 (as in web/01); verification here is manual.

## Scope
- [x] Typed `OrderingClient` (`https+http://ordering-api`) with Web's own records and `GetOrderAsync(id)`, which calls `GET /orders/{id}`.
- [x] `/orders/{id}` shows the order id, date, customer, lines, total and a status badge. `data-testid` on the id, lines, total and status badge.
- [x] An unknown id, or an id that is not a GUID, shows a "not found" state with a link to `/`.
- [x] AppHost: `webfrontend` adds `WithReference(ordering).WaitFor(ordering)`.

## Data model
`Order` and `OrderLine` are read-only DTO records mirroring Ordering's response; nothing is stored.

| Record | Properties |
|---|---|
| `Order` | `Id` (`Guid`), `CreatedAt` (`DateTime`, UTC), `CustomerName` (`string`), `CustomerEmail` (`string`), `ShippingAddress` (`string`), `Status` (`string`), `Total` (`decimal`), `Lines` (`List<OrderLine>`) |
| `OrderLine` | `ProductId` (`int`), `Name` (`string`), `UnitPrice` (`decimal`), `Quantity` (`int`) |

## Explicit non-goals
- No **Advance status** button.
- No orders list page and no nav link in this spec (added by web/11). The page is reached by its URL, by the checkout redirect (web/10) and from the orders list (web/11).
- No edit, cancel or delete of an order.
- Every amount shown comes from Ordering's response. No page asks Catalog for a price again and no price is sent to any service.
- Checkout is one call to Basket. No page calls Ordering to create anything.
- No page reads a database.
- Nothing from the PROJECT.md "Out of scope" list is added: no login or identity, no payments, no deployment.
- No change to Catalog.Api, Basket.Api, Ordering.Api or any project other than `EshopClaude.Web`, apart from the `webfrontend` registration in the AppHost.

## Tasks
1. **Client:** add `OrderingClient.cs` with the `Order` and `OrderLine` records and `GetOrderAsync(Guid)` (calls `GET /orders/{id}`, returns `null` on 404 as in Decisions); register it in `Program.cs` with `AddHttpClient<OrderingClient>(c => c.BaseAddress = new Uri("https+http://ordering-api"))`.
2. **Order page:** add `Components/Pages/Order.razor`, route `/orders/{Id}` (string param), parse with `Guid.TryParse`, and load in `OnInitializedAsync`. Show the id, date, customer (name, email, address), lines, total and a status badge with the `data-testid` values from Context. A bad id or a `null` result shows the not-found state with a link to `/`.
3. **AppHost:** add `.WithReference(ordering).WaitFor(ordering)` to the `webfrontend` registration; leave every other registration unchanged.
4. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/OrderingClient.cs` | New: `Order`/`OrderLine` records and typed client |
| `src/EshopClaude.Web/Program.cs` | Modified: registers `OrderingClient` |
| `src/EshopClaude.Web/Components/Pages/Order.razor` | New: `/orders/{id}` page |
| `src/EshopClaude.AppHost/AppHost.cs` | Modified: `webfrontend` adds the ordering reference |
| `_agenticdev/microservices/web/08-order-page.md` | Status only |
| `_agenticdev/microservices/README.md` | Status only |

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln --no-build` → all existing tests pass.
- [x] `aspire run` from `src/` → every resource Running and Healthy on the dashboard.
- [x] Dashboard → `webfrontend` → Environment variables: `services__catalog-api__…`, `services__basket-api__…` and `services__ordering-api__…` are all present.
- [x] Setup, sent by you and not by a page: `DELETE http://localhost:5202/basket`, `POST http://localhost:5202/basket/items` with `{"productId":1,"quantity":2}`, then `POST http://localhost:5202/basket/checkout` with `{"name":"Ada Lovelace","email":"ada@example.com","address":"1 Analytical Way, London"}` → `200` with `{"orderId":"<guid>"}`.
- [x] Browser, `/orders/<guid>`: shows the id, the date, Ada Lovelace with the email and address, one line for product 1 × 2, total `$39.98` and status `Submitted`. The values match `GET http://localhost:5203/orders/<guid>`.
- [x] Browser: `/orders/00000000-0000-0000-0000-000000000000` and `/orders/not-a-guid` each show the "not found" state with a link to `/`.
- [x] Dashboard → Traces: the `GET /orders/<guid>` page load shows `webfrontend` → `GET /orders/{id}` on `ordering-api` → a postgres span.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/`, `src/EshopClaude.AppHost/` and `_agenticdev/`. `git diff main...HEAD -- src/EshopClaude.AppHost` changes only the `webfrontend` registration.

## References
- PROJECT.md §7 (Storefront: the Order page), §8 (cross-cutting rules, error handling), §9 (the e2e test and its `data-testid` selectors).
- PLAN.md 5.4 (Order page).
- `ordering-api/03` (the `GET /orders/{id}` endpoint and the DTO shape these records mirror); `web/01` (typed-client and page pattern).
