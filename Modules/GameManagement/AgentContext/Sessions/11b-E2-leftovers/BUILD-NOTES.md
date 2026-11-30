START-READ: 109k
# 11b-E2 build notes

## Built
All 8 rows. Library code on `game-management-rework`, merged into `main`. Docs and SaveSystem on `main`.

## Commits
- Row 1: c9366bd (main). Row 5: 6478cff, f2a5b9e (gmr), merges 54ddd39 and later.
- Row 7: a tests-first commit, b91561f, then two fixes, last 4b836e1 (gmr tip).
- Row 6: 64f06d6 (main only). Rows 2, 3, 4: checks, no code.
- Row 8: hand-off table (main, committed with these notes).

## My one check
See `CHECKS.md`. Stills in `stills/`.

## Known gaps
- `Modules/SaveSystem/Samples/Tests/Support/ExpectedSaveLogs.cs` still has one `var` and 2 types in a file (old, not in the ticket).
- Row 4: Rally console not cleared, so the zero-errors claim rests on fresh DLLs.
- One SaveSystem sample test (`TheCrateLampAndCoin_KeepTheirState_AfterSavingWithAButton`) failed in 2 full runs, then passed 4 of 4: flaky.
- No still of the "Opens over nothing" line in the Inspector (covered by a test).
- Rally clone is on gmr 4b836e1, which is not pushed; the re-checker pushes at close.

## Decisions made without you
- New subfolders have no asmdef of their own (same as the Inspector split in stage E).
- Narrow layout threshold 740 px; header hidden when narrow.
- Rally clone goes to the current gmr tip (4b836e1), fetched from the Lab library, not the old B1 commit.

## Repo and editor state
Lab learn 814a17b: owner files as before (see HANDOFF). Library main: orchestrator docs still modified (not mine). Worktree for gmr at `scratchpad/wt` (remove with `git worktree remove`). Rally clone detached 4b836e1; Rally owner files equal to backup. Lab and Rally Editors open, Play stopped.

## Traps found
- `git reset --hard` after a trial revert is refused (right: it would drop the orchestrator's docs). Use `git revert --quit` then `git restore --source=HEAD --staged --worktree -- <path>`.
- A DebuggerWindow list needs a `Rebuild` after its layout class changes, or the rows keep the old height.
- A PlayMode test run rewrites `ProjectSettings.asset` preload lines again.

## Push
NOT PUSHED: the permission check denied `git push origin main game-management-rework`. Local only: main 64f06d6 (16 ahead of origin 84f1206), game-management-rework 4b836e1 (5 ahead of origin 1741864). The session notes and the 11b-E hand-off edit are uncommitted (the orchestrator commits them).
