# ordering-api 01 — Order schema

**Status:** Not started

## Goal
Give Ordering.Api its own database schema in `orderingdb`, so later specs can store and read orders. The AppHost wiring and the DbContext are in one spec because `AddNpgsqlDbContext` fails at startup without the `orderingdb` connection string, so neither can be verified alone.

## Depends on
nothing

## Scope
- [ ] AppHost: `ordering-api` gets `.WithReference(orderDb).WaitFor(orderDb)`.
- [ ] `Order` entity: `Id` (Guid), `CreatedAt` (UTC), `CustomerName`, `CustomerEmail`, `ShippingAddress`, `Status`, `Lines`, `Total`.
- [ ] `OrderLine`: `ProductId`, `ProductName`, `UnitPrice`, `Quantity`, a snapshot with no FK to Catalog.
- [ ] `OrderStatus` enum: `Submitted`, `Processing`, `Shipped`, `Delivered`, stored as a readable string.
- [ ] Explicit decimal precision for money.
- [ ] `OrderingDbContext`, registered with `AddNpgsqlDbContext` against `orderingdb`, and `EnsureCreated()` at startup.

## Explicit non-goals
- No seed data.
- No endpoints (ordering-api/02 to ordering-api/06).
- No EF migrations and no data volume.
- No changes to any other service or its AppHost registration.

## Definition of Done
- `dotnet build` passes and `dotnet test` is green.
- `aspire run`: every resource healthy, and ordering-api starts after orderingdb.
- Dashboard: ordering-api env vars show `ConnectionStrings__orderingdb`.
- pgAdmin: `orderingdb` has the order and order-line tables, both empty.

## References
