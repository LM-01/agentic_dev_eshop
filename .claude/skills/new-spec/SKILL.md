---
name: new-spec
description: Prepare one feature spec (create it from the template, or sharpen an existing one) for the spec-driven workflow in _agenticdev/WOW.md. Markdown only; no branch, commit or code.
argument-hint: <service> <NN> [slug] ["title"]
disable-model-invocation: true
allowed-tools: Read Write Edit Glob Grep
---

Prepare spec `$ARGUMENTS` = `<service> <NN> [slug] ["title"]`. `<service>` is `catalog-api`, `basket-api`, `ordering-api` or `web`; `<NN>` is two digits.

## Rules
- Write only Markdown under `_agenticdev/`. Never create a branch, commit, or touch `src/` or `tests/`.
- Never overwrite an existing spec file; change it only with Edit, section by section.
- Leave `**Status:**` as `Not started`. Do not edit the Status of a Done spec; report it and stop.
- Do not invent answers. Anything not in the documents or in my answers, including any behaviour you would add and any exception to PROJECT.md, goes in Open questions as `agent: needs confirmation`, never into Decisions as mine.

## Steps
1. **Resolve.** Glob `_agenticdev/microservices/<service>/<NN>-*.md`. More than one match: list them and stop.
2. **No match, so create it.** Needs a slug (from the arguments, else derive from the title, else ask). Copy `_agenticdev/templates/spec-template.md` to `<NN>-<slug>.md`: heading `# <service> <NN> — <Title>`, Status `Not started`, every template section drafted from the matching parts of `_agenticdev/PROJECT.md` and `_agenticdev/PLAN.md` (name the sections you used under References).
   - Do not read those two files whole. Grep their headings (`^#{1,4} `), then Read only the sections this spec needs (by line range): this service's PROJECT.md §5.x and PLAN.md 3.x, PROJECT.md §8, and any section the feature touches (for example PROJECT.md §6 for checkout, or the PLAN.md Phase 5 page that calls the endpoint).
3. **Match, so audit it.** Read it and report each section as complete, a stub, or too vague to build from. Then carry on with the steps below to fill the gaps only.
4. **README.** Read `_agenticdev/microservices/README.md`. Set `Depends on` as `<service>/NN` entries: the previous spec of the same service (the table has no dependency column), plus cross-service specs PLAN.md names, or `nothing`. If the table has no row for this spec, add one in service order: `| <service> | [<NN> — <Title>](<service>/<NN>-<slug>.md) | `feature/<service>-<NN>-<slug>` | Not started |`.
5. **Ask before writing.** Ask me every design question the documents cannot answer: field names and types, how the database schema is created, how the service gets its connection string, and anything else the spec needs. One question per decision, with a recommended option first. Wait for the answers.
6. **Write the spec.** Section order: Goal, Depends on, Context, Scope, Data model, Explicit non-goals, Tasks, Files touched, Definition of Done, References (see `catalog-api/04` and `catalog-api/01` as models).
   - **Context:** what exists today and the decisions from my answers.
   - **Data model:** field, type, constraints; write "None" if the spec has no data.
   - **Tasks:** numbered, ending with a "verify and close" task per WOW.md cycle steps 7–8.
   - **Files touched:** table of path and change; one service only, plus its AppHost registration.
   - **Definition of Done:** each line is a check with the exact command or request and its expected result (build, `aspire run` healthy, `.http` request, tests, `git diff --stat main...HEAD` limited to the service). Give one form per check (the `.http` request or the `curl`, not both). Every `dotnet test` line uses `--no-build`, since the build line runs first.
   - **Keep it lean.** The spec is read five or six times per cycle (plan, review, verify), so every repeated line costs several times. Aim for 4–6 KB, like `catalog-api/04`.
     - Context "Today": at most four bullets naming the types, endpoints and helpers the spec builds on. Do not describe how they behave; the plan reads the code.
     - State each decision once. A decision in Context is not restated in Explicit non-goals; non-goals list only what a builder might plausibly add and the decisions do not already rule out.
     - Files touched lists the paths and one short phrase each; it does not repeat the Tasks.
7. **Report.** Print the spec path, the README change, and a list of anything still to be decided by hand. Remind me the next step is WOW.md cycle step 2: create the feature branch, then commit the spec as its first commit.
