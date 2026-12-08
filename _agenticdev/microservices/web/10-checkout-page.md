# web 10 — Checkout page

**Status:** Done (b4ac37f)
**Covers:** the checkout call, the `/checkout` form, its empty state, and the link from `/basket`.
**Plan review:** required

## Goal
Let a visitor place an order from the basket at `/checkout`: a summary, name, email and address, one call to Basket, then the order page.

## Depends on
web/03, web/08, basket-api/01, basket-api/06

## Context
- **Today:** `BasketClient`, `BasketResponse` (web/03) and `/orders/{Id}` (web/08). `POST /basket/checkout` returns `{orderId}`, 400 on a blank field or empty basket (basket-api/06).
- **Decisions:**
  - `EditForm` with `[Required]` on a form model and a `ValidationMessage` per field; whitespace-only counts as empty. Source: `user`.
  - `CheckoutAsync` throws on any non-success; the page shows an error and keeps the basket. Source: `PROJECT.md §6, §8`.
  - No automated Web test: Playwright is Phase 6, as in web/01–08. Source: `PROJECT.md §9`.

## Open questions
None.

## Scope
- [x] `BasketClient.CheckoutAsync(name, email, address)` calls `POST /basket/checkout` with `{name, email, address}` only and reads `{orderId}`.
- [x] `/checkout` shows a basket summary (lines and total from `GET /basket`) and a form with name, email and address, all required, and **Place order**. `data-testid` on each field and the button.
- [x] Empty fields show validation messages and send nothing.
- [x] On success, go to `/orders/{orderId}`. On an error, show a message and leave the basket as it is.
- [x] With an empty basket, `/checkout` shows a message with a link to `/`.
- [x] A **Checkout** link on `/basket`.

## Data model
Web's own records `CheckoutRequest(Name, Email, Address)` and `CheckoutResponse(OrderId)`. Nothing is stored.

## Explicit non-goals
- No call to Ordering from this page, and no price or total in the request.
- No email-format or length checks in Web beyond "required". Ordering owns those.
- No retry, idempotency key or double-click guard beyond the Aspire defaults (PROJECT.md §12, F19).

## Tasks
1. **Client:** the two records and `CheckoutAsync` in `BasketClient.cs`.
2. **Page:** `Checkout.razor` at `/checkout`: summary, `EditForm`, error message, empty-basket state, redirect.
3. **Link:** the **Checkout** link in `Basket.razor`.
4. **Verify and close:** run the Definition of Done, set Status to Done here and in the README, commit before the merge (WOW.md steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Web/BasketClient.cs` | Modified: records and `CheckoutAsync` |
| `src/EshopClaude.Web/Components/Pages/Checkout.razor` | New: `/checkout` page |
| `src/EshopClaude.Web/Components/Pages/Basket.razor` | Modified: Checkout link |
| `_agenticdev/microservices/` spec and README | Status only |

## Definition of Done
**Automated (required):**
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Web/` and `_agenticdev/`; `src/EshopClaude.AppHost/` is untouched.

**Manual (optional, demo):**
- [ ] `aspire run` from `src/` → every resource Running and Healthy.
- [ ] `DELETE http://localhost:5202/basket`, then `/checkout` → the empty-basket message with a link to `/`.
- [ ] Add product 1 × 2 and 3 × 1 on `/`, click **Checkout** on `/basket` → `/checkout` shows both lines and the same total.
- [ ] **Place order** with empty fields → a message per field, no `POST /basket/checkout` in Traces, the basket keeps both lines.
- [ ] Submit Ada Lovelace, `ada@example.com`, `1 Analytical Way, London` → `/orders/<guid>` shows the two lines and status `Submitted`; `GET http://localhost:5202/basket` → `{"items":[],"total":0}`. Traces: `webfrontend` → basket-api → `POST /orders` on ordering-api, and no direct `POST` from `webfrontend` to ordering-api.
- [ ] Stop `ordering-api`, add a line, submit → an error message, the URL stays, the basket keeps the line. Restart `ordering-api`.

## Docs affected
None.

## References
PROJECT.md §6, §7, §8, §9; PLAN.md 5.3; basket-api/06; web/03, web/08.
