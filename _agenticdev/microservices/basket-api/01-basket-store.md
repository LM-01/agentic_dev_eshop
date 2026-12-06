# basket-api 01 — Basket store

**Status:** Done (afb2cf1)

## Goal
Give Basket.Api its Redis-backed basket and a way to read it, so later specs can change the basket. The store and `GET /basket` are in one spec because the store has no observable behaviour until an endpoint reads it.

## Depends on
nothing

## Context
- **Today:** Basket.Api is an empty minimal API. `Program.cs` calls `AddServiceDefaults()` and `MapDefaultEndpoints()` and maps a placeholder `GET /`. It already references `Aspire.StackExchange.Redis` 17.0.0 (PLAN.md 2.1.4), but no code uses it yet.
- **AppHost today:** `cache` (Redis, no volume) is declared, but `basket-api` only references `catalog-api` and `ordering-api`, so it receives no `ConnectionStrings__cache` (expected after PLAN.md 2.1).
- **Tests today:** `tests/EshopClaude.Tests` has `AppHostFixture` (starts the AppHost, waits for healthy resources) and the `AppHost` collection used by `CatalogApiTests` and `OrderingApiTests`. The Tests project references only the AppHost and Web, not any API project.
- **Decisions:**
  - Connection string: Aspire only. `WithReference(cache)` injects `ConnectionStrings__cache`. There is no fallback in `appsettings*.json`, so Basket.Api fails fast when run without the AppHost (same as catalog-api/01).
  - Registration: `builder.AddRedisClient("cache")` right after `AddServiceDefaults()`. It registers `IConnectionMultiplexer` and a Redis health check, so `/health` also covers Redis.
  - Stored vs returned: the stored JSON is `Basket { Items }` with no total (PROJECT.md §5.2). `GET /basket` returns a separate `BasketDto(Items, Total)`, as ordering-api does with `Order` and `OrderDto`. Total = sum of `UnitPrice × Quantity`, computed when the DTO is built.
  - Store: a concrete `BasketStore` class, no interface, registered as a singleton. It takes `IConnectionMultiplexer` and has `LoadAsync`, `SaveAsync` and `DeleteAsync` over the string key `basket:demo`, using System.Text.Json web defaults (camelCase). A missing key (or a null value) loads as an empty basket.
  - Visibility: `Basket`, `BasketItem` and `BasketDto` are `public`, so the Tests project can reference them for the unit test.
  - Unit test: `tests/EshopClaude.Tests/EshopClaude.Tests.csproj` gets a `ProjectReference` to `EshopClaude.Basket.Api`. The unit test is plain xUnit, with no AppHost fixture.
  - `SaveAsync` and `DeleteAsync` have no caller and no automated test in this spec. They are exercised by basket-api/02 and basket-api/05.
  - `.http` file: new `EshopClaude.Basket.Api.http` with `@Basket_HostAddress = http://localhost:5202` (the `http` launch profile port) and `GET {{Basket_HostAddress}}/basket`.

## Scope
- [x] AppHost: `basket-api` gets `.WithReference(cache).WaitFor(cache)`.
- [x] `AddRedisClient("cache")` in Basket.Api.
- [x] `Basket` and `BasketItem` records (`ProductId`, `Name`, `UnitPrice`, `Quantity`) and a `BasketDto` that carries the computed total.
- [x] A basket store that loads, saves and deletes the JSON value under the fixed key `basket:demo`. A missing key means an empty basket.
- [x] `GET /basket` returns the basket with its computed total.
- [x] `EshopClaude.Basket.Api.http`, an integration test and a unit test for the total (the latter needs a `ProjectReference` to Basket.Api in the Tests project).

## Data model
Stored in Redis as one JSON string under the key `basket:demo` (no TTL, no volume). Nothing is stored for an empty basket; the key does not exist.

`Basket` (the stored value):

| Field | Type | Rules |
|---|---|---|
| `Items` | `List<BasketItem>` | Never null; empty when the key is missing |

`BasketItem`:

| Field | Type | Rules |
|---|---|---|
| `ProductId` | `int` | Catalog product id; one line per product (merge rule comes in basket-api/02) |
| `Name` | `string` | Snapshot taken at add time (basket-api/02) |
| `UnitPrice` | `decimal` | Snapshot taken at add time; money is `decimal` |
| `Quantity` | `int` | No validation in this spec (≥ 1 comes with basket-api/02 and basket-api/03) |

`BasketDto` (the `GET /basket` response only, never stored): `Items` (`List<BasketItem>`) and `Total` (`decimal`, the sum of `UnitPrice × Quantity`; 0 for no items).

Example empty response: `{"items":[],"total":0}`.

## Explicit non-goals
- No add-to-cart (basket-api/02), update quantity (basket-api/03), remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No basket rules beyond the total. Each rule comes with the spec that uses it.
- No per-visitor baskets and no basket id in any route.
- No data volume.
- No changes to any other service or its AppHost registration.
- No validation of quantity or price, and no calls to Catalog.Api or Ordering.Api.

## Tasks
1. **AppHost:** add `.WithReference(cache).WaitFor(cache)` to the `basket-api` registration. Keep its existing `catalog` and `ordering` references and every other resource unchanged.
2. **Records:** add public `BasketItem(int ProductId, string Name, decimal UnitPrice, int Quantity)` and `Basket(List<BasketItem> Items)` (with a static `Empty`) to Basket.Api, plus `BasketDto(List<BasketItem> Items, decimal Total)` with a `From(Basket)` factory that computes the total.
3. **Store:** add `BasketStore` with `LoadAsync`, `SaveAsync` and `DeleteAsync` over key `basket:demo` as described in Context. `LoadAsync` returns `Basket.Empty` for a missing key.
4. **Registration:** in `Program.cs`, call `builder.AddRedisClient("cache")` right after `AddServiceDefaults()` and register `BasketStore` as a singleton.
5. **Endpoint:** map `GET /basket` in `Program.cs`, returning `BasketDto.From(await store.LoadAsync(ct))`. Leave the placeholder `GET /` and `MapDefaultEndpoints()` as they are.
6. **HTTP file:** add `EshopClaude.Basket.Api.http` with the `GET /basket` request.
7. **Tests:** add a `ProjectReference` to `EshopClaude.Basket.Api` in `EshopClaude.Tests.csproj`. Add an integration test `BasketApiTests.Get_basket_on_fresh_run_returns_empty_basket` (in the `AppHost` collection: 200, `items` empty, `total` 0) and a unit test `BasketDtoTests.Total_is_sum_of_unit_price_times_quantity` (for example 19.99 × 2 + 5.00 × 3 = 54.98, and an empty list gives 0).
8. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `src/EshopClaude.AppHost/AppHost.cs` | Modified: the `basket-api` registration only |
| `src/EshopClaude.Basket.Api/Program.cs` | Modified: `AddRedisClient`, store registration, `GET /basket` |
| `src/EshopClaude.Basket.Api/Basket.cs` | New: `Basket` and `BasketItem` |
| `src/EshopClaude.Basket.Api/BasketDto.cs` | New |
| `src/EshopClaude.Basket.Api/BasketStore.cs` | New |
| `src/EshopClaude.Basket.Api/EshopClaude.Basket.Api.http` | New |
| `tests/EshopClaude.Tests/EshopClaude.Tests.csproj` | Modified: `ProjectReference` to Basket.Api |
| `tests/EshopClaude.Tests/BasketApiTests.cs` | New: integration test |
| `tests/EshopClaude.Tests/BasketDtoTests.cs` | New: unit test |
| `_agenticdev/microservices/basket-api/01-basket-store.md` | Status only (after this expansion) |
| `_agenticdev/microservices/README.md` | Status only |

`EshopClaude.Basket.Api.csproj` does not change, because the Redis package is already referenced.

## Definition of Done
- [x] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [x] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass, including the `/health` smoke test for `basket-api`.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketApiTests"` → 1 test passed: `GET /basket` on a fresh run returns 200 with `items` empty and `total` 0.
- [x] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~BasketDtoTests"` → passes: the total equals the sum of unit price × quantity (54.98 for the example lines, 0 for none).
- [x] `aspire run` from `src/` → the dashboard Resources page shows `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy.
- [x] Dashboard → `basket-api` → Details → its references include `cache`. In Console logs, basket-api's first log line comes after `cache` turned Healthy.
- [x] Dashboard → `basket-api` → Details → Environment variables contains `ConnectionStrings__cache`.
- [x] `curl -i <basket-api http endpoint from the dashboard>/health` → `HTTP/1.1 200 OK`, body `Healthy`.
- [x] Stop the `cache` resource from the dashboard, then repeat the same `curl` → `503 Service Unavailable`, body `Unhealthy`. This proves the Redis check is included. Start `cache` again afterwards.
- [x] `EshopClaude.Basket.Api.http` → `GET {{Basket_HostAddress}}/basket` → `200 OK` with `{"items":[],"total":0}`. CLI equivalent: `curl -s -i http://localhost:5202/basket`.
- [x] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Basket.Api/`, `tests/EshopClaude.Tests/`, in `src/EshopClaude.AppHost/AppHost.cs`, and under `_agenticdev/`.

## References
- PROJECT.md §4 (AppHost wiring), §5.2 (Basket.Api: stored shape, key `basket:demo`, `GET /basket`), §8 (cross-cutting rules: records, `decimal` money).
- PLAN.md 2.1 (data resources and client packages), 3.3 (Basket.Api specs).
