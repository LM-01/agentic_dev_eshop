# ordering-api 07 — Null order line validation

**Status:** Not started

## Goal
Make the null-line validation rule in `POST /orders` an official, tested part of Ordering.Api. ordering-api/02 shipped a rule its spec does not list: a `null` entry in `lines` is rejected with 400 under the key `lines[{i}]`. The spec-compliance review of ordering-api/02 flagged it under the non-goal "No validation beyond the basics listed above". The rule stays, because without it `"lines": [null]` would most likely throw in the validator and return 500 instead of 400. This spec records the rule, covers it with a test, and adds a manual `.http` check. ordering-api/02 is Done and is not edited.

## Depends on
ordering-api/06

## Context
- **Today:** `src/EshopClaude.Ordering.Api/CreateOrderValidator.cs:31-35` already rejects a `null` line. In the per-line loop, `if (line is null)` sets `errors[$"lines[{i}]"] = ["A line must not be null."]` and skips that line's other checks. `POST /orders` (`Program.cs`) returns `Results.ValidationProblem(errors)`, which gives 400 `application/problem+json` with an `errors` object. No test and no `.http` request covers this rule, and no existing validation test asserts error keys, only status codes.
- **Tests:** `tests/EshopClaude.Tests/OrderingApiTests.cs` is in the `AppHost` collection. It has the `ValidOrderFields()` and `Line(int quantity = 1)` helpers and the style of `Create_order_with_zero_quantity_returns_400`.
- **Decisions:**
  - Keep the rule exactly as it is: a `null` element in `lines` → 400, error key `lines[{i}]` (the element's index), message `A line must not be null.`. The other lines are still validated in the same pass. Together with the rules in ordering-api/02 Decisions, this rule makes up Ordering's validation basics.
  - No change to `CreateOrderValidator.cs`, `Program.cs`, the DTOs or the error message.
  - Test: `Create_order_with_null_line_returns_400` sends one valid line followed by a `null` line, then asserts status 400, content type `application/problem+json`, and an `errors` object containing the key `lines[1]`.
  - `.http`: one more invalid create request with `"lines": [null]`, placed after the "Quantity 0" request and before the GET requests, expecting 400 with `lines[0]`.

## Scope
- [ ] The null-line rule (`lines[{i}]`, "A line must not be null.") is documented here as part of Ordering's validation basics, with the code unchanged.
- [ ] An integration test asserts the 400, the problem-details content type and the `lines[1]` error key.
- [ ] A null-line request is added to `EshopClaude.Ordering.Api.http`.

## Data model
None. No schema, entity or DTO changes.

## Explicit non-goals
- No change to `CreateOrderValidator.cs`, `Program.cs` or any DTO, and no new or changed validation rule beyond the null-line rule already in the code.
- No edits to the Done spec ordering-api/02.
- No retrofitting of error-key assertions onto the existing spec 02 validation tests.
- No DataAnnotations, `AddValidation()` or JSON serializer option changes (such as `RespectNullableAnnotations`).
- No schema change, no migration, no seed.
- No changes to the AppHost or any other service.

## Tasks
1. **Integration test:** in `OrderingApiTests.cs`, after `Create_order_with_zero_quantity_returns_400`, add `Create_order_with_null_line_returns_400`:
   - Build the body with `ValidOrderFields()` and set `order["lines"] = new object?[] { Line(), null }`.
   - POST it to `/orders`.
   - Assert `HttpStatusCode.BadRequest` and media type `application/problem+json`.
   - Parse the body with `JsonDocument` and assert that `errors` has a `lines[1]` property.
2. **HTTP file:** in `EshopClaude.Ordering.Api.http`, after the "Quantity 0" request, add a request under the `###` comment `Null line: expect 400 with an error for lines[0]`. Send the usual Ada Lovelace customer fields with `"lines": [null]` and `Content-Type: application/json`.
3. **Verify and close:** run the Definition of Done, then set Status to Done here and in `_agenticdev/microservices/README.md` (WOW.md cycle steps 7–8).

## Files touched
| File | Change |
|---|---|
| `tests/EshopClaude.Tests/OrderingApiTests.cs` | Modified: one test |
| `src/EshopClaude.Ordering.Api/EshopClaude.Ordering.Api.http` | Modified: one null-line request |
| `_agenticdev/microservices/ordering-api/07-null-order-line-validation.md` | Status only (after this spec) |
| `_agenticdev/microservices/README.md` | Status only |

No AppHost change.

## Definition of Done
- [ ] `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- [ ] Docker running, `dotnet test src/EshopClaude.sln` → all tests pass.
- [ ] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~Create_order_with_null_line_returns_400"` → 1 test passed.
- [ ] `dotnet test src/EshopClaude.sln --filter "FullyQualifiedName~OrderingApiTests"` → all pass, and the count is one more than on main before this branch.
- [ ] `aspire run` from `src/` → `postgres`, `catalogdb`, `orderingdb`, `cache`, pgAdmin, `catalog-api`, `ordering-api`, `basket-api` and `webfrontend` all Running and Healthy on the dashboard.
- [ ] `EshopClaude.Ordering.Api.http` → the null-line request returns `400 Bad Request` with `application/problem+json` and an `errors` object with the key `lines[0]` and the message `A line must not be null.`. CLI equivalent: `curl -s -i -X POST http://localhost:5203/orders -H "Content-Type: application/json" -d '{"customerName":"Ada Lovelace","customerEmail":"ada@example.com","shippingAddress":"1 Analytical Way, London","lines":[null]}'`.
- [ ] pgAdmin Query Tool on `orderingdb`: `SELECT COUNT(*) FROM "Orders";` before and after sending the null-line request → the count is unchanged.
- [ ] `git diff --stat main...HEAD` → changes only under `src/EshopClaude.Ordering.Api/`, `tests/EshopClaude.Tests/` and `_agenticdev/`; `CreateOrderValidator.cs`, `Program.cs` and `src/EshopClaude.AppHost/` are untouched.

## References
- PROJECT.md §5.3 (Ordering.Api `POST /orders`), §1 "Deliberately left out" (input validation beyond basics, including required fields and quantity ≥ 1).
- PLAN.md 3.2 (Ordering.Api specs).
- `ordering-api/02` (the validation rules and error keys this spec adds to; the spec-compliance review that flagged the rule); `catalog-api/04` (test and `.http` style).
