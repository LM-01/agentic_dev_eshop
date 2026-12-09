# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Architecture rules

- Microservices written in TypeScript, orchestrated by the Aspire **TypeScript AppHost** (`aspire-apphost/apphost.mts`). The services, their data stores and who calls whom are defined in `_agenticdev/PROJECT.md` §1–§2; the template ships with only the placeholder `sample-api`. This file stays project-neutral: project specifics go in PROJECT.md, not here.
- Database per service: no service reads another service's data store.
- Services talk over synchronous HTTP through Aspire service discovery unless PROJECT.md says otherwise.
- Out of scope unless PROJECT.md says otherwise: login, identity, payments, deployment. Don't propose them.

## Decisions

- Never build behaviour a spec does not ask for, and never add an exception to `_agenticdev/PROJECT.md` on your own. Put it in the spec's Open questions as `agent: needs confirmation` and ask.
- Never write an agent suggestion as the user's decision (no "by my decision"). Each decision in a spec names its source: `PROJECT.md §x`, `user`, or `agent: needs confirmation`.

## Working style

- Aim for working, verified results. Finish what you start, or say plainly what is left and why.
- Treat problems as solvable: when something fails, find the cause and try the next reasonable fix before stopping.
- Keep an even tone. No flattery, hype or filler apologies; report good and bad news the same way.
- Report what happened, not what was hoped: a failed check comes with its output, a skipped step is named.
- Decide on evidence (the spec, the code, test output), not habit or preference. When there is a choice, give one recommendation and its main trade-off.
- If a request conflicts with a spec or a rule here, or looks like a mistake, say so once with the reason, then follow the user's decision.
- Ask only when blocked on a decision that is the user's (see Decisions); otherwise take the conventional default and say which one.
- Keep changes small and in scope. Anything else becomes a noted follow-up, not extra work.

## Workflow

- Foundation work is an agile improvement item (WOW.md). From the first service spec, one spec covers one or more related sub-features of one service (its Covers line) on one feature branch, merged locally into `main` with `git merge --no-ff` (see WOW.md). Pull requests are not used yet.
- Before committing, the workspace must build and `aspire run` must start every resource healthy. `npm test` checks the second: its global setup starts the AppHost and waits until every resource in `tests/src/resources.ts` answers `/health` (WOW.md, Standard Definition of Done).
- The detailed scope lives in `_agenticdev/PROJECT.md` and the build order in `_agenticdev/PLAN.md`. Reference them, don't copy them.
- `_reference/` holds a finished example project (EShop on .NET) that used this workflow. Read it to see how specs, plans and retros looked. It is **not** a source of truth for this project.
- `_research/` holds cited research notes written by `/research` (the `researcher` agent). They are reference material, not scope: decisions still name their source per Decisions.

## Way of working

The spec-driven delivery rules (branches, merges, the per-spec cycle, session hygiene) live in this file:

@_agenticdev/WOW.md

## Commands

```bash
npm run setup        # once: installs the workspace and the AppHost packages
npm run build        # type-checks the AppHost (tsc) and builds every service
npm run typecheck    # tsc --noEmit on every workspace
aspire run           # from the repo root: starts the full distributed app + dashboard
npm test             # Vitest: starts the AppHost, waits for health, runs tests/src/**/*.test.ts
```

- Single test: `npm test -- -t "<test name>"` or `npm test -- src/<file>.test.ts`.
- Prerequisites: Node ≥ 22.13, Docker (for containers such as Postgres/Redis), the Aspire CLI (`irm https://aspire.dev/install.ps1 | iex`).
- No data volumes on any container: every `aspire run` and test run starts from a clean state. Don't add volumes.
- `NuGet.Config` stays: the Aspire CLI restores the AppHost's hosting packages from nuget.org even for a TypeScript AppHost.

## Stack and conventions

- TypeScript everywhere, `strict`, ESM (`"type": "module"`), shared compiler options in `tsconfig.base.json`.
- npm workspaces: `services/*` and `tests`. The AppHost (`aspire-apphost/`) is its own npm package, managed by the Aspire CLI; `aspire-apphost/.aspire/` is generated (never edit or commit it; `aspire restore` regenerates it).
- APIs: **Hono** on `@hono/node-server`, run with `tsx`. Routes live in `src/index.ts` until a service outgrows one file. Read the port from `PORT`. Every service serves `GET /health` and imports `src/telemetry.ts` (OpenTelemetry to the Aspire dashboard).
- Frontend (when PROJECT.md adds one): **React + Vite**, registered with `addViteApp`.
- Request and response shapes are TypeScript types owned by each service. **No shared contracts package**: each consumer declares its own types for the services it calls.
- Service discovery: a consumer reads the URL of a referenced service from the env var Aspire injects (`services__<name>__http__0`), never a hard-coded port.
- Tests: **Vitest** for API and integration tests (`tests/`), **Playwright** for browser e2e when a frontend exists.

## Naming

- Service folder `services/<name>` = AppHost resource name `<name>` = spec folder `_agenticdev/microservices/<name>/`, kebab-case (e.g. `catalog-api`, `web`).
- Package name `@app/<name>`.
