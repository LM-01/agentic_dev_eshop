---
name: plan-project
description: After /new-project, turn the filled-in _agenticdev/PROJECT.md into a build order. Writes _agenticdev/PLAN.md, adapts _agenticdev/WOW.md to the project, and drafts the first spec of every service (via /new-spec backlog mode) with its README row. Markdown only; no branch, commit or code. Next step is /auto-spec.
disable-model-invocation: true
---

Plan the project described in `_agenticdev/PROJECT.md`.

## Rules
- Write only Markdown under `_agenticdev/`. Never create a branch, commit, or touch `services/`, `aspire-apphost/`, `tests/`, `CLAUDE.md` or package files.
- Use only services, stores, routes and flows named in PROJECT.md. Anything else, including any exception to PROJECT.md, goes in an Open questions list as `agent: needs confirmation`.
- When PLAN.md and PROJECT.md disagree, PROJECT.md wins on design; PLAN.md only orders the work.
- Every spec changes one service and its own AppHost registration (WOW.md). Nothing from the PROJECT.md "Out of scope" or "Deliberately left out" lists.

## Steps
1. **Gate.** Grep `_agenticdev/PROJECT.md` for `_TBD_`. Any hit: list them, say "Run `/new-project` first", and stop.
2. **Read.** PROJECT.md (by section: grep `^#{1,4} `, then Read §1, §2, §4, each §5.x, §6, §7, §9 by line range), the current `_agenticdev/PLAN.md` and `_agenticdev/WOW.md` (the bases you rewrite), and `_agenticdev/microservices/README.md`. If PLAN.md has no `_TBD_` left, ask whether to replace it and stop unless I say yes.
3. **Order the work.**
   - Services that call nobody first, then their consumers (PROJECT.md §2), then the frontend (§7), then e2e (§9).
   - Split each service into specs of one or more related sub-features (a **Covers** line each), numbered `01`, `02`, … per service. Spec `01` of each service creates it: folder, Hono skeleton with `/health` and telemetry, AppHost registration, its store. The first spec of the first service also replaces or removes `services/sample-api` (PROJECT.md §3).
   - A call to another service belongs to the caller's spec and depends on the spec that built the callee's route (`<service>/NN`).
   - Decide the data resources step (Phase 2): an improvement item, or inside each service's `01` spec. Say which and why.
4. **Confirm.** Print the build order as a table (step, `<service>/NN` + slug, covers, depends on) and the list of files to write. Wait for yes or changes.
5. **Write `_agenticdev/PLAN.md`.** Keep its structure (How to use, Assumptions, phases, Step summary); drop the "Template." note; keep Phase 1 as it is. Fill Phase 2 (data resources), Phase 3 (one subsection per service: Owns, Specs list with slugs, cross-service dependencies, Verify), Phase 4 (frontend, or "None" per PROJECT.md §7), Phase 5 (e2e per §9), and the Step summary row per spec with its branch `feature/<service>-<NN>-<slug>`.
6. **Adapt `_agenticdev/WOW.md`.** Start from the current file and keep every rule. Change only what this project changes, e.g. drop Playwright and frontend wording when PROJECT.md §7 is "None", or name the container resources in the Standard DoD line. If nothing changes, leave the file untouched and say so.
7. **Draft the first specs.** Read `.claude/skills/new-spec/SKILL.md` and follow its procedure in backlog mode for the `01` spec of every service in PLAN.md order (later specs stay as PLAN.md entries until `/new-spec` is run for them). That procedure writes each spec from `_agenticdev/templates/spec-template.md` at `_agenticdev/microservices/<service>/01-<slug>.md`, Status `Not started`, at most 4 KB, adds its README row in service order, and asks all design questions in one message.
8. **Report.** Print the build order, the files written, every spec's Open questions (a spec with any is not buildable), and: "Next: `/auto-spec <first service> 01`."
