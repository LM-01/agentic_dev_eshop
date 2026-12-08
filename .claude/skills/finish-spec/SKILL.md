---
name: finish-spec
description: Finish one spec per WOW.md cycle steps 5-9. Implements it on its feature branch, has the spec-compliance-reviewer agent (Opus) check the branch against the spec, verifies the Definition of Done, marks it Done, then after confirmation merges to main, deletes the branch and pushes main.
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
3. **Review.** Before any Definition of Done edit, so the working tree is clean (`git status --porcelain` prints nothing; if not, commit the pending work by explicit path first). Call the Agent tool with `subagent_type: "spec-compliance-reviewer"` and `model: "opus"` (the current Opus). The prompt gives exactly the three inputs the agent needs: the service, the spec number and the branch name. Do not add your own opinion of the code, and do not tell it what to find.
   - Show me the agent's answer unchanged.
   - `PASS`: carry on. Its NOT CHECKABLE items are the ones step 4 covers.
   - `FAIL`: fix each violation that is inside the spec's scope on this branch, commit with explicit paths (subject `Implement <service>/<NN> <title>: review fixes`), then call the agent once more the same way. Still `FAIL`, or a violation you cannot fix inside the spec's scope (a spec or architecture problem): stop here, report the findings, merge nothing.
   - The agent refuses (dirty tree or wrong branch): fix that and call it again. Any other failure to get an answer: stop and report it. Never skip this step.
4. **Verify.** Run `dotnet build src/EshopClaude.sln -nologo -v q -clp:ErrorsOnly`; stop on any error (rerun without the quiet flags only if you need the detail to understand a failure). An `MSB3027`/`MSB3021` "file is locked" error means an `aspire run` is still running: ask me to stop it, then build again; do not retry before that. Then walk the Definition of Done line by line:
   - Run every check you can (`dotnet test`, `git diff --stat main...HEAD`, and so on). Add `--no-build` to every `dotnet test`: the solution was just built, and each rebuild costs time on top of the AppHost the integration tests start.
   - For checks you cannot run (`aspire run` healthy, a table or row in pgAdmin, an `.http` request, a trace), ask me in a single message: a numbered checklist with each check's exact command or request and its expected result. Wait for my answer to all of them; ask again only about any I left unanswered.
   - Tick `- [x]` the Scope items and each DoD line as it passes. Any failure or "no" stops the skill here; report it, merge nothing.
5. **Mark Done.** Only after Verify passes, and before the merge so `main` gets no direct commit, change the spec's `**Status:**` from `In progress` to `Done (<sha>)` using `git rev-parse --short HEAD`.
6. **README.** Change this spec's row in `_agenticdev/microservices/README.md` from `In progress` to the same status.
7. **Commit** those two files only, by explicit path: subject `Mark <service>/<NN> Done`.
8. **Confirm, then merge.** Show me the branch, the target `main`, and what will run: `git checkout main`, `git merge --no-ff <branch>`, `git branch -d <branch>`, then `git push <remote> main` (`<remote>` from `git remote`; if it is not exactly one, stop and ask). List what the push will send: the branch's commits plus any commits already ahead of the remote on main (`git log --oneline <remote>/main..main`). Wait for my yes; on no, stop and say Status is Done on the branch only. Run the commands in order and stop at the first failure: a merge conflict (run `git merge --abort`, list the conflicting files), a refused `-d`, or a rejected push.
9. **Report.** The merge commit SHA, the files changed (`git diff --stat HEAD^1 HEAD`), the push result, the spec-compliance review verdict (`PASS` or `FAIL`, and how many review rounds it took), and each Definition of Done line with how it was verified (ran it, or you confirmed it).
