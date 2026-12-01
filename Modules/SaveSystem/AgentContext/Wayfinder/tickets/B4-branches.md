# Ticket B4: merge and delete the rework branches

Tier: small. Models: builder Sonnet medium; no checker (the orchestrator runs the gate rows itself).
Estimate: 2 weekly points.

## Why
With Rally on v2, every rework branch is in `main` or obsolete. Keeping them invites the 2026-11-26 mistake again
(a commit on the wrong branch pulling v2 into Rally).

## What you will see
In all three repos, `main` holds all the work and the listed branches are gone, locally and on GitHub. Rally's library
copy follows library `main`. Archive tags stay.

## Defaults and side effects
- Runs only if every mega B exit row BX1 to BX5 is `PASS`. confirmed by owner
- Library: delete `game-management-rework` (local and GitHub); delete Rally clone's local `rally-save-v1`. confirmed by owner
- Rally: merge `game-management-rework` into `main` (no fast-forward needed; a merge commit is fine), push `main`, then delete `game-management-rework`, `scene-system-rework`, `scene-system-rework-3c`, `backup/pre-5a-sample-cleanup` locally and on GitHub. confirmed by owner
- Lab: merge `save-system` and `learn` into `main`, push, then delete both. confirmed by owner
- All `archive/*` tags are kept. confirmed by owner
- Before any delete, the builder records each branch's tip commit in BUILD-NOTES.md so it can be restored. assumed
- A merge conflict in Rally or the Lab: stop, write the conflicting files, do not resolve by guessing; the orchestrator reports it to the owner. assumed

## Preconditions
- BX1 to BX5 `PASS`. Every repo clean apart from the owner's files. The owner's uncommitted files in Rally stay uncommitted across the merge (stash is not allowed if it could drop them: check `git status` before and after, hashes equal).

## Reuse
- `bash $T/repo_status.sh --no-editors` before and after.

## Read first
- `AC/DECISIONS.md` "Branches (round 1)"; memory rule: merge direction was one way; it ends here.

## Rules that bite
- Never force-push. Never delete a branch whose tip is not reachable from `main` after the merge (check with `git branch --merged main`).
- The Lab commits only the submodule pointer for library changes.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Each branch's tip recorded before deletion | TEST | BUILD-NOTES.md |
| 2 | Every deleted branch was in `git branch --merged main` first | TEST | command output |
| 3 | Mega B exit row BX6 | TEST | `git branch -a` in all three, Rally console excerpt |
| 4 | Owner's Rally files hashes equal before and after | TEST | hash list |
