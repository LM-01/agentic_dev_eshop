# basket-api 05 — Clear basket

**Status:** Done (ff68856)

## Goal
Let a caller empty the whole basket, so the storefront's basket page can clear it.

## Depends on
basket-api/04

## Context
- **Today:** Basket.Api maps `GET /`, `GET /basket`, `POST /basket/items`, `PUT /basket/items/{productId:int}` and `DELETE /basket/items/{productId:int}` in `Program.cs`. `BasketStore` (a singleton over the key `basket:demo`) has `LoadAsync`, `SaveAsync` and `DeleteAsync`; `DeleteAsync` deletes the key and is a no-op when the key is absent, and it has had no caller until now (reserved for clear-basket and checkout). `BasketDto.From(Basket)` computes the total, so `BasketDto.From(Basket.Empty)` is `{"items":[],"total":0}`. `GET /basket` returns an empty basket when the key is absent (`LoadAsync` returns `Basket.Empty`).
- **AppHost today:** unchanged by this spec. Clear needs no Catalog or Ordering call, so `basket-api` needs nothing new.
- **Tests today:** `tests/EshopClaude.Tests/BasketApiTests.cs` is in the `AppHost` collection and holds 14 integration tests, each calling a private `ResetBasketAsync` helper first; that helper deletes `basket:demo` through its own raw Redis connection (not through an endpoint) and carries a now-stale comment that there is "no DELETE /basket yet". It also has `AssertBasketIsEmptyAsync` and `AddLineAsync` helpers and a private `BasketResponse` record. `BasketTests.cs` holds the plain xUnit rule tests (6 tests).
- **Decisions:**
  - Success response: `200 OK` with the empty `BasketDto` (`{"items":[],"total":0}`), consistent with `POST /basket/items`, `PUT /basket/items/{productId}` and `DELETE /basket/items/{productId}`.
  - Idempotent: `DELETE /basket` always succeeds (`200 OK`) whether or not a basket exists, because `DeleteAsync` is a no-op on a missing key. There is no 404 for clear.
  - Implementation: the endpoint calls `store.DeleteAsync(ct)` and returns `Results.Ok(BasketDto.From(Basket.Empty))`. It does not load the basket first.
  - No rule seam: clear is a pure store operation with no per-line logic, so there is no new method on the `Basket` record and no new unit test in `BasketTests.cs`.
  - Route: `app.MapDelete("/basket", ...)`, no route parameter and no request body.
  - Test reset helper stays a raw Redis delete; only its stale comment is updated. `ResetBasketAsync` is not refactored to call the new endpoint, to keep the reset path every test depends on unchanged.
  - `.http` file: add a `DELETE {{Basket_HostAddress}}/basket` request to the existing `EshopClaude.Basket.Api.http`.

## Scope
- [x] `DELETE /basket` clears the basket (deletes the `basket:demo` key via `BasketStore.DeleteAsync`) and returns `200 OK` with the empty basket `{"items":[],"total":0}`.
- [x] Clearing is idempotent: `DELETE /basket` on an already-empty basket also returns `200 OK` with the empty basket.
- [x] Add a `DELETE /basket` request to `EshopClaude.Basket.Api.http`.
- [x] Add integration tests for clearing a non-empty basket and clearing an already-empty basket, and update the stale comment on `ResetBasketAsync`.

## Data model
No new stored data, no request record and no response record (the response reuses `BasketDto`). `DELETE /basket` has no body and no route parameter. The stored value stays `Basket { Items: [BasketItem] }` under `basket:demo` (basket-api/01); clearing removes the key, after which `LoadAsync` returns `Basket.Empty`. No change to the `Basket` record: clear has no per-line rule.

## Explicit non-goals
- No checkout (basket-api/06).
- No new method on the `Basket` record and no new `BasketTests.cs` unit test: clear has no per-line rule to test.
- No 404 and no "already empty" error: clear is idempotent.
- No refactor of `ResetBasketAsync` to use the new endpoint; it stays a raw Redis delete (only its stale comment changes).
- No request body and no route parameter.
- No concurrency control on the clear; the demo has one shared basket and one user.
- No changes to the AppHost or any other service.

## Tasks
1. **Endpoint:** map `DELETE /basket` in `Program.cs`, after `DELETE /basket/items/{productId:int}`. It takes `(BasketStore store, CancellationToken ct)`, calls `await store.DeleteAsync(ct)`, and returns `Results.Ok(BasketDto.From(Basket.Empty))`. It does not load the basket first.
2. **HTTP file:** add to `EshopClaude.Basket.Api.http`, after the existing requests, a `###`-separated `DELETE {{Basket_HostAddress}}/basket` request (expect 200 with `{"items":[],"total":0}`, with a comment to add a line first to see it cleared).
3. **Integration tests:** in `BasketApiTests.cs` add (each calls `ResetBasketAsync` first):
   - `Clear_basket_empties_a_non_empty_basket`: add product 1 × 2 and product 3 × 1, then `DELETE /basket` gives `200 OK` with no items and `total` 0, and `GET /basket` is empty (use `AssertBasketIsEmptyAsync`).
   - `Clear_basket_on_empty_basket_returns_200`: with no lines added, `DELETE /basket` gives `200 OK` with no items and `total` 0 (idempotent), and `GET /basket` is empty.
4. **Reset comment:** update the stale comment on `ResetBasketAsync` in `BasketApiTests.cs` so it no longer says there is no `DELETE /basket`; the helper keeps deleting the key through its own Redis connection.
5. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: maps `DELETE /basket` |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | Modified: one request |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | Modified: two new tests, stale comment updated |
| `_agenticdev/microservices/basket-api/05-clear-basket.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change and no csproj change are expected. No new `.cs` file (no request/response body and no new rule), and no `BasketTests.cs` change.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketApiTests"` → 16 tests passed: the 14 from basket-api/04 plus the clear-non-empty and clear-already-empty cases.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketTests"` → 6 tests passed (unchanged from basket-api/04; clear adds no unit test).
- [x] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [x] On that fresh run, add two lines: `POST {{Basket_HostAddress}}/basket/items` with `{"productId":1,"quantity":2}` then `{"productId":3,"quantity":1}` → `200 OK` each. CLI equivalent: `curl -s -X POST http://localhost:5202/basket/items -H "Content-Type: application/json" -d '{"productId":1,"quantity":2}'`.
- [x] `EshopClaude.Basket.Api.http` → `DELETE {{Basket_HostAddress}}/basket` → `200 OK` with `{"items":[],"total":0}`, and `GET {{Basket_HostAddress}}/basket` afterwards returns the empty basket. CLI equivalent: `curl -s -i -X DELETE http://localhost:5202/basket`.
- [x] Idempotent: a second `DELETE {{Basket_HostAddress}}/basket` on the now-empty basket → `200 OK` with `{"items":[],"total":0}` (no 404).
- [x] Dashboard → Traces → the `DELETE /basket` trace shows a `basket-api` span and no `catalog-api` or `ordering-api` span.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`. `git diff --stat main...HEAD -- src/EshopClaude.AppHost` prints nothing.

## References
- PROJECT.md §5.2 (Basket.Api: `DELETE /basket` clears the basket), §8 (cross-cutting rules: records, `decimal` money, Aspire defaults only).
- PLAN.md 3.3 (Basket.Api specs), 5.2 (the basket page's clear-basket button is the `DELETE /basket` caller).
