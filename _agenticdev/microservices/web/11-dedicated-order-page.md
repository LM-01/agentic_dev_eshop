# web 11 — Dedicated order page

**Status:** Done (4393179)
**Covers:** An `/orders` list page and a nav link to it, so placed orders can be found in the UI.
**Plan review:** required

## Goal
The order page (web/08) is reachable only by its URL or the checkout redirect, so placed orders cannot be found in the UI. This adds an Orders list page and a nav link; each row opens the existing order page.

## Depends on
web/10, web/08, ordering-api/04

## Context
- **Today:** `NavMenu.razor` lists Products and Basket (`nav-basket`); `Order.razor` serves `/orders/{Id}` and needs a GUID.
- **Today:** `ordering-api` has `GET /orders` (ordering-api/04): all orders as `OrderDto[]`, newest first. Web does not call it yet.
- **Today:** `OrderingClient` has `GetOrderAsync` and the `Order` record (web/08); `webfrontend` already references `ordering-api`.
- **Decisions:**
  - A new `/orders` page lists orders, and the nav gets an **Orders** link to it with `data-testid="nav-orders"`: `user`.
  - It lists all orders (no identity to filter by): `user`.
  - Each row shows id, date (UTC, as web/08), customer name, total (`C`) and status; the id links to `/orders/{id}`: `user`.
  - No orders shows a "no orders yet" message with a link to `/`: `user`.
  - A failed Ordering call throws: `PROJECT.md §8`.
  - Web keeps Ordering's order and does not re-sort: `user`.
  - `data-testid` values `orders-row` (each row) and `orders-empty` (empty message): `user`.
  - Exception to PROJECT.md §1, §5.3, §7 (no "my orders" page), updated here: `user`.

## Open questions
None.

## Scope
- [x] `OrderingClient.GetOrdersAsync()` calls `GET /orders` and returns `List<Order>`.
- [x] `/orders` page with the rows (`orders-row`) and empty state (`orders-empty`) from Context.
- [x] Nav link **Orders** (`nav-orders`) in the layout.
- [x] Fix the stale docs below.

## Data model
None: the list reuses web/08's `Order` record; nothing is stored.

## Explicit non-goals
- No filter, search or paging (PROJECT.md §1) and no per-visitor list.
- No edit, cancel, delete or advance-status of an order (web/09 is Dropped).
- No change to `/orders/{id}`, to Ordering.Api or to the AppHost.

## Tasks
1. Add `GetOrdersAsync()`, the `/orders` page and the nav link.
2. Fix each section under Docs affected.
3. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` and commit them on the branch before the merge (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/OrderingClient.cs` | `GetOrdersAsync` |
| `src/EshopClaude.Web/Components/Pages/Orders.razor` | New: `/orders` list |
| `src/EshopClaude.Web/Components/Layout/NavMenu.razor` | Orders link |
| `_agenticdev/PROJECT.md`, `PLAN.md`, `microservices/web/08-order-page.md`, `microservices/ordering-api/04-list-orders.md` | Docs listed below |
| `_agenticdev/microservices/web/11-…md`, `microservices/README.md` | Status only |

## Definition of Done
**Automated (required):**
- [x] `git diff main...HEAD -- src/EshopClaude.AppHost src/EshopClaude.Ordering.Api` → empty.

**Manual (optional, demo):**
- Place two orders as in web/08. Browser: **Orders** in the nav opens `/orders`, listing both newest first, matching `GET http://localhost:5203/orders`; an id opens `/orders/<guid>`.
- Fresh `aspire run`, no orders: `/orders` shows the empty message with a link to `/`.
- Traces: the `/orders` load shows `webfrontend` → `GET /orders` on `ordering-api` → postgres.

## Docs affected
- PROJECT.md §1 ("my orders" page left out), §5.3 (`GET /orders` "not used by the storefront"; last sentence), §7 (nav line; add the Orders row).
- PLAN.md 5.1 (nav: brand, Products, Basket).
- `web/08` non-goals (no orders list, no nav link); `ordering-api/04` Goal ("not used by the storefront").

## References
- PROJECT.md §1, §5.3, §7, §8; PLAN.md 5.1, 5.4; `web/08`; `ordering-api/04`.
