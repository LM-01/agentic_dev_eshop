# improvement 01 — TypeScript template

**Status:** Done (9756936)
**Branch:** `improvement/01-typescript-template`

## Goal
Restart the repo as a blank Aspire + TypeScript template that keeps the spec-driven workflow (source: user). The finished .NET EShop moves to `_reference/` as an example only, tagged `eshop-dotnet-final`.

## Scope
- [x] Move the old docs, specs, workflow skills and agents to `_reference/eshop-dotnet/`; delete `src/`, `tests/` (C#) and the Blazor skills.
- [x] TypeScript AppHost (`aspire init --language typescript`) with the placeholder `sample-api` (Hono, `/health`, OpenTelemetry).
- [x] npm workspaces, `tsconfig.base.json`, Node `.gitignore`, repo `NuGet.Config` with nuget.org.
- [x] Vitest harness: starts `aspire run`, waits for every resource's `/health`, tears down.
- [x] Rewrite CLAUDE.md and WOW.md; blank PROJECT.md and PLAN.md; TS spec templates; fresh status table.
- [x] Port `/new-spec`, `/start-spec`, `/finish-spec`, `/auto-spec`, `/prompt` and the spec-compliance reviewer to npm commands, with project-agnostic service names.

## Explicit non-goals
No real services, frontend, containers or Playwright (PLAN.md phases 2–5).

## Files touched
| Path | Change |
|---|---|
| `_reference/eshop-dotnet/**` | archive |
| `src/**`, `tests/**` (C#), `.claude/skills/{blazor,plan-ui-change}` | deleted |
| `aspire-apphost/**`, `aspire.config.json`, `NuGet.Config` | AppHost |
| `services/sample-api/**`, `tests/**`, `package*.json`, `tsconfig.base.json`, `.gitignore` | skeleton |
| `CLAUDE.md`, `README.md`, `_agenticdev/**`, `.claude/**`, `skills-lock.json` | workflow |

## Definition of Done
**Automated (required):** `npm run build` exits 0. `npm test` passes twice in a row. `git grep -i -E "dotnet|EshopClaude|blazor|csproj" -- . ':(exclude)_reference' ':(exclude).claude/skills/[iu]*'` → only pointers to `_reference/`.

**Manual (optional):** `aspire run` → dashboard shows `sample-api` Running/Healthy with traces.

## Docs affected
All of `_agenticdev/` and `CLAUDE.md` are replaced.
