# Reference: EShopClaude on .NET (example only)

**Not a source of truth.** Nothing here applies to the current project. It is a finished example of the spec-driven workflow in `_agenticdev/WOW.md`, kept so you can see what the artifacts looked like in practice.

What it was: a small e-commerce demo (Catalog, Basket, Ordering APIs and a Blazor storefront) on .NET 10 and a C# Aspire AppHost, built spec by spec.

| Path | Worth reading for |
|---|---|
| `_agenticdev/PROJECT.md` | a fully filled-in project document (scope, architecture, service design, failure table) |
| `_agenticdev/PLAN.md` | a phased build plan |
| `_agenticdev/microservices/**` | real specs: how small one spec is, how Decisions name their source, how DoD lines read |
| `_agenticdev/microservices/README.md` | the status table at the end of the project |
| `_agenticdev/retrospective-2026-12-07.*` | a retrospective and the actions that came out of it |
| `_agenticdev/design/`, `PRODUCT.md`, `_agenticdev/ui-redesign-plan.md` | design direction work |
| `CLAUDE.eshop.md` (renamed so Claude Code does not auto-load it), `.claude/` | the .NET versions of the repo rules, the spec skills and the agents (the current ones are ported from these) |

The full source code is not copied here. To browse it: `git show eshop-dotnet-final:<path>` or `git worktree add ../eshop-dotnet eshop-dotnet-final` (the tag is local to the machine that made it).
