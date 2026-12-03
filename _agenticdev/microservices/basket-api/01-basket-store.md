# basket-api 01 — Basket store

**Status:** Not started

## Goal
Give Basket.Api its Redis-backed basket and a way to read it, so later specs can change the basket. The store and `GET /basket` are in one spec because the store has no observable behaviour until an endpoint reads it.

## Depends on
nothing

## Scope
- [ ] AppHost: `basket-api` gets `.WithReference(cache).WaitFor(cache)`.
- [ ] `AddRedisClient("cache")` in Basket.Api.
- [ ] `Basket` and `BasketItem` records (`ProductId`, `Name`, `UnitPrice`, `Quantity`) with a computed total.
- [ ] A basket store that loads, saves and deletes the JSON value under the fixed key `basket:demo`. A missing key means an empty basket.
- [ ] `GET /basket` returns the basket with its computed total.
- [ ] `EshopClaude.Basket.Api.http`, an integration test and a unit test for the total.

## Explicit non-goals
- No add-to-cart (basket-api/02), update quantity (basket-api/03), remove line (basket-api/04), clear (basket-api/05) or checkout (basket-api/06).
- No basket rules beyond the total. Each rule comes with the spec that uses it.
- No per-visitor baskets and no basket id in any route.
- No data volume.
- No changes to any other service or its AppHost registration.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy, and basket-api starts after cache.
- Dashboard: basket-api env vars show `ConnectionStrings__cache`, and the Redis health check is green.
- Integration test: on a fresh run, `GET /basket` returns an empty basket with total 0.
- Unit test: the total is the sum of unit price × quantity over the lines.

## References
