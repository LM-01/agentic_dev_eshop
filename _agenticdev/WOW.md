# EShopClaude — Way of Working

How the team and Claude Code deliver work on this repository. Scope is in `PROJECT.md`, build order in `PLAN.md`, repo rules in `CLAUDE.md`.

## Principles
- One spec covers one or more related sub-features of one service (its **Covers** line), on one feature branch, with one merge to main.
- A spec changes exactly one microservice and its own AppHost registration.
- main always builds and runs. Every merge leaves a working solution.
- Every spec is self-contained, so a fresh session only needs to read that one file.
- A spec's Definition of Done lists checks you can run, each with the exact command or request and the expected result. "It works" is not a Definition of Done. Automated lines are required; manual lines are optional demos.

## Branches and merges
- One spec is one feature branch, named `feature/<service>-<NN>-<short-name>`, branched from main.
  - Example: `feature/catalog-api-01-product-schema`.
- The spec is the first commit on the branch, before any code.
- Merge into main with `git merge --no-ff`, then delete the branch.
- Feature branches stay local and are never pushed.
- Work that is not a spec (tooling, docs, process) goes on `chore/<short-name>`, branched from main, merged with `--no-ff` and deleted the same way.
- A chore that drops, renames or changes the scope of something greps `PROJECT.md`, `PLAN.md`, `CLAUDE.md` and the open specs for every name it changes, and fixes each hit in the same chore.
- No direct commits to main.

## Folder layout
```
_agenticdev/
  templates/spec-template.md        # every spec follows this
  microservices/
    README.md                       # status table for all specs
    <service>/NN-<short-name>.md    # e.g. catalog-api/01-product-schema.md
```
- `<service>` is one of `catalog-api`, `basket-api`, `ordering-api`, `web`, matching the AppHost resource names for the APIs.
- Specs are numbered per service (`01`, `02`, …) in build order. Once a spec is merged, its number never changes.
- A dropped spec keeps its number and is marked `Dropped (<reason>)`.
- Every spec follows `_agenticdev/templates/spec-template.md` and stays at or under 4 KB.
- `_agenticdev/microservices/README.md` holds the status table for all specs. Update it in the same change as any spec that is added, split or renamed.

## Standing rules for every spec
Specs reference these and do not restate them.

**Standard Definition of Done** (automated, required):
- `dotnet build src/EshopClaude.sln` → `Build succeeded` with 0 errors.
- Docker running, `dotnet test src/EshopClaude.sln --no-build` → all tests pass. `AppHostFixture` starts the AppHost and waits until every project resource (`catalog-api`, `ordering-api`, `basket-api`, `webfrontend`) is healthy, so this is the automated `aspire run` health check. Postgres and Redis are covered through the APIs that depend on them.
- `git diff --stat main...HEAD` → changes only in the spec's service, its AppHost registration, `tests/EshopClaude.Tests/` and `_agenticdev/`.

**Standing non-goals:**
- Nothing from the PROJECT.md "Out of scope" list: no login or identity, no payments, no deployment.
- No change to another service, and no read of another service's database (no page reads a database).
- No price sent by a caller, and no product data re-fetched after Basket snapshots it.
- No behaviour the spec does not ask for (CLAUDE.md, Decisions).

## The cycle, per spec
1. **Pick the next spec.**
   - Lowest-numbered open spec in its service whose dependencies are all Done (see Ordering rules).
2. **Create the feature branch from main.**
   - `git switch main`, then `git switch -c feature/<service>-<NN>-<short-name>`.
   - New spec: copy `_agenticdev/templates/spec-template.md` and fill in every section.
   - Commit the spec file as the first commit.
3. **Start a fresh Claude Code session.**
   - `/clear` or a new session. Point it at the spec file only.
4. **Plan.**
   - Claude reads the spec and proposes a plan. With Plan review `required`, a human approves it in plan mode; with `skip`, the plan is printed and work goes on.
   - If the plan touches another service, stop and split or fix the spec.
5. **Implement in auto mode.**
   - Stay inside the spec's scope; note anything else as a follow-up, don't build it.
6. **Verify.**
   - Run the standard Definition of Done and every Automated line of the spec; all must pass. Manual lines are optional demos.
7. **Commit on the branch and merge to main.**
   - Make the step 8 status edits first and include them in the branch's last commit, so main gets no direct commit.
   - Then `git switch main` and `git merge --no-ff feature/<service>-<NN>-<short-name>`. No prompt when every Automated line passed and the review returned PASS; pushing `main` always asks first.
8. **Mark the spec Done.**
   - Status is Done in the spec file and in the `microservices/README.md` status table (committed in step 7).
9. **Delete the feature branch.**
   - `git branch -d feature/<service>-<NN>-<short-name>`.

## Ordering rules
- Specs run in number order inside a service.
- A spec does not start until every spec it depends on is merged to main.
- Each spec lists its dependencies (`<service>/NN`) in its header.

## Session hygiene
- One spec, one fresh session. Clear the context between specs.
- Plan before implementing; a human approves the plan when Plan review is `required`.
- Before any commit: the standard Definition of Done and the spec's Automated lines pass.
