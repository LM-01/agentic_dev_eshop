---
name: new-spec
description: Prepare one feature spec (create it from the template, or sharpen an existing one) for the spec-driven workflow in _agenticdev/WOW.md. Markdown only; no branch, commit or code.
argument-hint: <service> <NN> [slug] ["title"] | <service> <NN> <service> <NN> ...
disable-model-invocation: true
allowed-tools: Read Write Edit Glob Grep
---

Prepare spec `$ARGUMENTS` = `<service> <NN> [slug] ["title"]`. `<service>` is a service named in `_agenticdev/PROJECT.md` §1 (an AppHost resource name, also its folder under `services/`); `<NN>` is two digits. Several `<service> <NN>` pairs means backlog mode (step 5).

## Rules
- Write only Markdown under `_agenticdev/`. Never create a branch, commit, or touch `src/` or `tests/`.
- Never overwrite an existing spec file; change it only with Edit, section by section.
- Leave `**Status:**` as `Not started`. Do not edit the Status of a Done spec; report it and stop.
- Do not invent answers. Anything not in the documents or in my answers, including any behaviour you would add and any exception to PROJECT.md, goes in Open questions as `agent: needs confirmation`, never into Decisions as mine.

## Steps
1. **Resolve.** Glob `_agenticdev/microservices/<service>/<NN>-*.md`. More than one match: list them and stop.
2. **No match, so create it.** Needs a slug (from the arguments, else derive from the title, else ask). Copy `_agenticdev/templates/spec-template.md` to `<NN>-<slug>.md`: heading `# <service> <NN> — <Title>`, Status `Not started`, every template section drafted from the matching parts of `_agenticdev/PROJECT.md` and `_agenticdev/PLAN.md` (name the sections you used under References).
   - Do not read those two files whole. Grep their headings (`^#{1,4} `), then Read only the sections this spec needs (by line range): this service's PROJECT.md §5.x and its PLAN.md phase entry, PROJECT.md §2 (architecture rules) and §8, and any section the feature touches (for example a PROJECT.md §6 cross-service flow, or the frontend page that calls the endpoint). If PROJECT.md §1 does not name `<service>`, or still has `_TBD_` in the sections you need, stop and say PROJECT.md must be filled in first.
3. **Match, so audit it.** Read it and report each section as complete, a stub, or too vague to build from. Then carry on with the steps below to fill the gaps only.
4. **README.** Read `_agenticdev/microservices/README.md`. Set `Depends on` as `<service>/NN` entries: the previous spec of the same service (the table has no dependency column), plus cross-service specs PLAN.md names, or `nothing`. If the table has no row for this spec, add one in service order: `| <service> | [<NN> — <Title>](<service>/<NN>-<slug>.md) | `feature/<service>-<NN>-<slug>` | Not started |`.
5. **Ask before writing.** Ask me every design question the documents cannot answer (field names and types, schema creation, connection string, anything else the spec needs), plus its **Plan review**: recommend `skip` only when a Done spec already built the same pattern (name it), else `required`. One question per decision, recommended option first. Wait for the answers. No questions left: skip this step.
   - **Backlog mode.** When I give several `<service> <NN>` pairs, run steps 1–4 for each, ask all step-5 questions in one message grouped by spec, then write each spec. This is the one question round for the whole backlog.
6. **Write the spec** from the template: header (Status, Covers, Plan review), then Goal, Depends on, Context, Open questions, Scope, Data model, Explicit non-goals, Tasks, Files touched, Definition of Done, Docs affected, References. "None" is a valid answer for Open questions, Data model, non-goals, Manual DoD and Docs affected.
   - **Context:** today, and the decisions, each tagged with its source (`PROJECT.md §x`, `user`, `agent: needs confirmation`). Behaviour and contracts only: no queries, method names, test names or test counts.
   - **Tasks:** numbered, ending with a "verify and close" task per WOW.md cycle steps 7–8.
   - **Definition of Done:** do not restate WOW.md's standard DoD. **Automated (required)** lines are commands the agent runs, each with its expected result; tests run as `npm test -- src/<file>.test.ts` or `npm test -- -t "<name>"`. **Manual (optional, demo)** lines are dashboard, browser or trace checks. One form per check.
   - **Docs affected:** grep PROJECT.md, PLAN.md and CLAUDE.md for what the spec changes; list each stale section, or "None".
   - **Keep it lean: at most 4 KB** (cut, don't split). The spec is re-read several times per cycle.
     - Context "Today": at most four bullets naming the types, endpoints and helpers the spec builds on, not how they behave.
     - State each decision once. Non-goals list only spec-specific items a builder might plausibly add; WOW.md's standing non-goals are never restated.
     - Files touched lists the paths and one short phrase each; it does not repeat the Tasks.7. **Report.** Print the spec path, the README change, and the spec's Open questions (a spec with any is not buildable). Remind me the next step is WOW.md cycle step 2: create the feature branch, then commit the spec as its first commit.
