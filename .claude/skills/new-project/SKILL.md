---
name: new-project
description: Start a new project from this template. Turns a short idea into a filled-in _agenticdev/PROJECT.md (every _TBD_ replaced) and a CLAUDE.md adapted to it, after one round of questions. Markdown only; no branch, commit or code. Next step is /plan-project.
argument-hint: <idea>
disable-model-invocation: true
---

Set up the project described by `$ARGUMENTS`.

## Rules
- Write only `_agenticdev/PROJECT.md` and `CLAUDE.md`. Never create a branch, commit, or touch `services/`, `aspire-apphost/`, `tests/` or package files.
- Do not invent. Every decision names its source: `user` (from the idea or my answers), `PROJECT.md §x`, or `agent: needs confirmation`. A suggestion I did not confirm is never written as mine.
- Never propose what `CLAUDE.md` puts out of scope: login, identity, payments, deployment.
- Names: services are kebab-case AppHost resource names (e.g. `catalog-api`, `web`), the same as `services/<name>` and `_agenticdev/microservices/<name>/`.
- Stack is fixed by `CLAUDE.md`: TypeScript strict ESM, Hono APIs with `GET /health` and OpenTelemetry, React + Vite frontend via `addViteApp`, database per service, synchronous HTTP via Aspire service discovery, no shared contracts package, no data volumes. Don't offer alternatives.

## Steps
1. **Input.** If `$ARGUMENTS` is empty, ask "What is the project? One or two sentences." and stop.
2. **Check the current state.** Grep `_agenticdev/PROJECT.md` for `_TBD_`. If none is left, the project is already set up: ask whether to replace it, and stop unless I say yes. Read `_agenticdev/PROJECT.md` (the template, its section structure is the output's structure) and `CLAUDE.md`. Optionally skim `_reference/eshop-dotnet/_agenticdev/PROJECT.md` for the level of detail; it is a different stack and never a source of truth.
3. **Ask once.** In one message, ask at most 5 numbered questions, each with a suggested default drawn from the idea:
   1. Product and users: one paragraph, and what a successful demo looks like.
   2. Services: names and what each owns (its use cases).
   3. Data: the store each service owns (Postgres database, Redis, none) and its main entities.
   4. Calls: who calls whom (`A → B`), or "none".
   5. Frontend: a `web` app (React + Vite) with which pages, or none.
   Skip a question the idea already answers. Wait for the answers. An unanswered question takes its default, tagged `agent: needs confirmation`.
4. **Confirm the files.** List the two files to write and a five-line summary (services, stores, calls, frontend, open items). Wait for yes.
5. **Write `_agenticdev/PROJECT.md`.** Keep the template's headings and order; replace every `_TBD_`:
   - Title and summary paragraph; drop the "Template." note.
   - §1 Scope: Services, Data, Communication, Use cases and pages (use case → service → page or endpoint), Out of scope (keep login/identity, payments, deployment), Deliberately left out (what a builder might plausibly add but must not).
   - §2 Architecture: the diagram, every dependency as `A → B` (services that call nobody say so), and 3–6 numbered rules a reviewer can check in a diff (the spec-compliance reviewer reads them).
   - §3 Repository layout: one row per service. Keep the `sample-api` row, noting the first service spec replaces or removes it.
   - §4 AppHost wiring: the `apphost.mts` sketch with containers, then services with `withReference`/`waitFor`; only the frontend gets `withExternalHttpEndpoints()`.
   - §5.x per service: owned data (entities, fields, types), startup (schema, seed), route table starting with `GET /health`.
   - §6 Cross-service flows, §7 Frontend, §9 End-to-end test: content, or "None".
   - §8 and §10: keep the existing lines; add the project's conventions (ids, money, dates, validation) and checks.
   - Any `agent: needs confirmation` item goes inline where it applies and in a closing "Open questions" list.
6. **Rewrite `CLAUDE.md`.** Start from the current file and keep every rule, command and convention. Change only project-specific lines, e.g. replace "Until PROJECT.md names them, the only service is the placeholder `sample-api`" with the services from §1, and drop the frontend/Playwright wording if there is no frontend.
7. **Report.** Print the services, the open `agent: needs confirmation` items, and: "Next: answer the open items, then run `/plan-project`."
