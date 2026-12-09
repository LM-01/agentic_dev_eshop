# <Project name> — Project Document

> **Template.** Replace every `_TBD_` before writing the first service spec. `/new-spec` drafts specs from these sections, so a spec can be no sharper than this file. For a filled-in example see `_reference/eshop-dotnet/_agenticdev/PROJECT.md` (a different stack; example only).

_TBD_: one paragraph. What this is, who it is for, and what a successful demo looks like.

## 1. Scope
**Services:** _TBD_ (AppHost resource names, kebab-case, e.g. `catalog-api`, `web`).
**Data:** _TBD_ (which store each service owns: Postgres database, Redis, none).
**Communication:** synchronous HTTP via Aspire service discovery. _TBD_ (anything else, e.g. "no gateway, broker or events").
**Use cases and pages:** _TBD_ (each use case → the service that owns it → the page or endpoint that triggers it).
**Out of scope:** login/identity, payments, deployment. _TBD_ (add or remove).

### Deliberately left out
_TBD_: what a builder might plausibly add but must not (validation beyond basics, retries, admin CRUD, …).

## 2. Architecture
```
Browser ──► web (only external endpoint)
              └─► _TBD_
```
- _TBD_: who calls whom. List every dependency as `A → B`; services that call nobody say so.
- Only the frontend has external endpoints (`withExternalHttpEndpoints()`).
- Each consumer declares its own request/response types. No shared contracts package.

### Architecture rules (checked by the spec-compliance reviewer)
_TBD_: three to six numbered rules a reviewer can check in a diff, e.g. "1. `ordering-api` never calls another service." The reviewer reads this list; keep it short and checkable.

## 3. Repository layout
| Path | Type | Notes |
|---|---|---|
| `aspire-apphost/` | AppHost (TypeScript) | Wires every resource (§4) |
| `services/sample-api/` | placeholder | Template skeleton. Replace or remove in the first service spec |
| `services/<name>/` | _TBD_ | Hono API, or React + Vite for a frontend |
| `tests/` | Vitest (+ Playwright) | AppHost health harness, API and e2e tests |

## 4. AppHost wiring
```ts
// aspire-apphost/apphost.mts
// _TBD_: containers (addPostgres(...).addDatabase(...), addRedis(...)), then services:
// await builder.addNodeApp('<name>', '../services/<name>', 'src/index.ts')
//     .withRunScript('dev').withHttpEndpoint({ env: 'PORT' }).withHttpHealthCheck({ path: '/health' })
//     .withReference(<dep>).waitFor(<dep>);
```
No data volumes, so every run starts clean. Hosting integrations are added with `aspire add <name>` (records the package in `aspire.config.json`).

## 5. Service design
### 5.1 <service> (owns _TBD_)
**Data:** _TBD_ (entities, fields, types).
**Startup:** _TBD_ (schema creation, seed).
| Method | Route | Behaviour |
|---|---|---|
| GET | `/health` | 200 `{status:"ok"}` (every service) |
| _TBD_ | _TBD_ | _TBD_ |

## 6. Cross-service flows
_TBD_: any flow that spans services, step by step, including what happens on failure. Or "None".

## 7. Frontend
_TBD_: pages, routes, what each shows and does. Or "None".

## 8. Cross-cutting rules
- TypeScript strict, ESM, Hono APIs, `/health` and OpenTelemetry in every service (CLAUDE.md).
- Nothing beyond Aspire defaults for retries, fallbacks or failure handling, unless stated here.
- _TBD_ (money, dates, ids, validation conventions).

## 9. End-to-end test
_TBD_: the happy path a Playwright (or Vitest API) test walks against the running AppHost, step by step. Use `data-testid` selectors for UI.

## 10. Verification (project definition of done)
- `npm run build` succeeds.
- `npm test` passes: every resource healthy, the §9 test green.
- _TBD_
