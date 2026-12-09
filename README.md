# Aspire + TypeScript, spec-driven

A template for building distributed apps with **Aspire** (TypeScript AppHost) and **TypeScript** services, delivered spec by spec with Claude Code.

- Stack: Aspire TypeScript AppHost, Hono APIs, React + Vite frontend, Vitest and Playwright, npm workspaces.
- Workflow: `_agenticdev/WOW.md`. What to build: `_agenticdev/PROJECT.md`. In what order: `_agenticdev/PLAN.md`.
- A finished example project that used this workflow: `_reference/eshop-dotnet/` (example only).

## Prerequisites
- Node.js ≥ 22.13
- Docker (for container resources such as Postgres or Redis)
- Aspire CLI: `irm https://aspire.dev/install.ps1 | iex` (Windows) or `curl -sSL https://aspire.dev/install.sh | bash`

## Run
```bash
npm run setup     # once
npm run build
aspire run        # dashboard link is printed in the console
npm test          # starts the AppHost, waits for every resource to be healthy, runs the tests
```

## Start a project
1. Fill in `_agenticdev/PROJECT.md` (scope, services, architecture rules) and `_agenticdev/PLAN.md` (build order).
2. `/new-spec <service> 01` to draft the first spec, `/start-spec` to branch and plan, `/finish-spec` to build, review and merge. `/auto-spec` runs all three.
