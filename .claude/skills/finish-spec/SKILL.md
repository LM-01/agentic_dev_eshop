---
name: finish-spec
description: Finish one spec per WOW.md cycle steps 5-9. Implements it on its feature branch, has the spec-compliance-reviewer agent (Sonnet) check the branch against the spec, verifies the Definition of Done, marks it Done, merges to main, deletes the branch, then pushes main after confirmation.
argument-hint: <service> <NN>
disable-model-invocation: true
allowed-tools:
  - Agent
  - Read
  - Write
  - Edit
  - Glob
  - Bash(git status:*)
  - Bash(git branch:*)
  - Bash(git log:*)
  - Bash(git diff:*)
  - Bash(git rev-parse:*)
  - Bash(git remote:*)
  - Bash(git checkout:*)
  - Bash(git add:*)
  - Bash(git commit:*)
  - Bash(git merge:*)
  - Bash(git push:*)
  - Bash(dotnet build:*)
  - Bash(dotnet test:*)
---

Repository state at invocation (empty means none):
- Current branch: !`git branch --show-current`
- Commits so far: !`git log --oneline main..HEAD`
- Working tree: !`git status --porcelain`

Finish spec `$ARGUMENTS` (`<service> <NN>`), following `_agenticdev/WOW.md` cycle steps 5 to 9.

## Rules
- Never push a feature branch, never force-push, never resolve a merge conflict yourself, never `git add -A` or `git add .` (stage explicit paths).
- Never run on `main`. Print `Refused: <check>. Next: <action>` and change nothing when a preflight check fails.

## Steps
1. **Preflight.** Glob `_agenticdev/microservices/<service>/<NN>-*.md` and derive the branch `feature/<service>-<NN>-<short-name>` (filename without `NN-` and `.md`). Refuse if:
   - the current branch is `main` (next: `/start-spec <service> <NN>`), or is not that branch (next: switch to it);
   - the branch does not exist (`git branch --list`) or has no spec commit in "Commits so far" (next: `/start-spec <service> <NN>`);
   - the spec's Status is not `In progress` (`Done`: already finished; `Not started`: next `/start-spec <service> <NN>`).
2. **Develop.** Implement the spec's Tasks on this branch, following the plan approved in this conversation (none: follow the Tasks in order). Honour Explicit non-goals, Files touched and CLAUDE.md conventions. Stay inside one service and its AppHost registration; note anything else as a follow-up. Build no behaviour the spec does not ask for (no extra validation rule, no exception to PROJECT.md): stop and ask me instead. Commit as you go with explicit paths, subject `Implement <service>/<NN> <title>`.
3. **Review.** Before any Definition of Done edit, so the working tree is clean (`git status --porcelain` prints nothing; if not, commit the pending work by explicit path first). Call the Agent tool with `subagent_type: "spec-compliance-reviewer"` and `model: "sonnet"`. The prompt gives exactly the three inputs the agent needs: the service, the spec number and the branch name. Do not add your own opinion of the code, and do not tell it what to find.
   - Show me the agent's answer unchanged.
   - `PASS`: carry on. Its NOT CHECKABLE items are the ones step 4 covers.
   - `FAIL`: fix each violation that is inside the spec's scope on this branch, commit with explicit paths (subject `Implement <service>/<NN> <title>: review fixes`), then call the agent once more the same way. Still `FAIL`, or a violation you cannot fix inside the spec's scope (a spec or architecture problem): stop here, report the findings, merge nothing.
   - The agent refuses (dirty tree or wrong branch): fix that and call it again. Any other failure to get an answer: stop and report it. Never skip this step.
4. **Verify.** Run `dotnet build src/EshopClaude.sln -nologo -v q -clp:ErrorsOnly`; stop on any error (rerun without the quiet flags only if you need the detail to understand a failure). An `MSB3027`/`MSB3021` "file is locked" error means an `aspire run` is still running: ask me to stop it, then build again; do not retry before that. Then run the standard Definition of Done (WOW.md) and every Automated line of the spec:
   - Add `--no-build` to every `dotnet test`: the solution was just built. The test run's `AppHostFixture` is the `aspire run` health check.
   - Do not ask me about Manual lines; they are optional demos. List them in the report as `manual, not run`. A spec without the Automated/Manual split: `aspire run`, dashboard, pgAdmin, `.http`, browser and trace lines count as Manual, every other line as Automated.
   - Tick `- [x]` the Scope items and each Automated line as it passes. Any failure stops the skill here; report it, merge nothing.
5. **Mark Done.** Only after Verify passes, and before the merge so `main` gets no direct commit, change the spec's `**Status:**` from `In progress` to `Done (<sha>)` using `git rev-parse --short HEAD`.
6. **README.** Change this spec's row in `_agenticdev/microservices/README.md` from `In progress` to the same status, and update its **Reviewer trial** line: one more spec, plus the number of violations in the first review round. At 5 specs with 0 findings, say in the report that the trial says to drop the review step.
7. **Commit** those two files only, by explicit path: subject `Mark <service>/<NN> Done`.
8. **Merge, then confirm the push.** Reaching this step means the review returned PASS and every Automated line passed, so merge without asking: `git checkout main`, `git merge --no-ff <branch>`, `git branch -d <branch>`. Stop at the first failure: a merge conflict (run `git merge --abort`, list the conflicting files) or a refused `-d`. Then show me `git push <remote> main` (`<remote>` from `git remote`; if it is not exactly one, stop and ask) and what it will send (`git log --oneline <remote>/main..main`), and wait for my yes. On no, stop and say main is merged locally but not pushed. A rejected push also stops.
9. **Report.** The merge commit SHA, the files changed (`git diff --stat HEAD^1 HEAD`), the push result, the spec-compliance review verdict (`PASS` or `FAIL`, and how many review rounds it took), each Automated line as passed, and each Manual line as `manual, not run`.
