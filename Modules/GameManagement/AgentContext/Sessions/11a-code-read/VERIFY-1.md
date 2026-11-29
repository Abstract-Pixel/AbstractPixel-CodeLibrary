# 11a verify, part A

## Passes (3)

| Pass | Angle | Result |
|---|---|---|
| 1 | Reproduce the five highest rows with the real machine and the test rig | F01 (machine half), F02 (stack half closed and a stale queued step), F04 (the loop has no bound), F05 (sink throws, `lastApplied` stays old, no `Applied` event): all REAL. F03: REAL by reading `AbstractPixel.GameManagement.asmdef` (a `defineConstraints` on the whole runtime assembly; only `GameStateAudioTrigger` uses BroAudio). Not run, because it means removing the package from the Lab |
| 2 | F01's Rally scene order | Not provable without a Rally run (`SetActiveScene` is called after the awaited load in `DefaultSceneLoader.cs:191`, so a level's `Start()` can run first). New finding: only levels 2 to 4 have a `SceneStartRequester`; levels 5 to 13 have none, so for nine levels Play never returns whatever the order is (F30) |
| 3 | Thin areas and other rows | 8 more citations match source. Every Editor `SetDirty`, `Undo` and `AssetDatabase` write read: nothing missing in area 9 beyond F17, F21, F29. Journal handles a null state (`RowDetails`, `JournalRowView`). Workflow table covers groups a to g and all twelve 11c2 cases |

## Found and fixed

- None to fix (no code in this ticket). Added to the tables: F30 (high), W70, W71. Status text of F01 to F05 now says reproduced.
- The test run added the known dead preload line to `ProjectSettings/ProjectSettings.asset`; removed again.

## Still open

- Which areas are too thin: 3 (destroyed objects), 6 (input) and 10 (scale) were read, never run, and the Editor view files by their write paths only. 11b to 11g should run each row. Treat F11, F16, F17, F19, F21 (confidence medium or low) as unproven until 11b reproduces them.
- F01's scene order for levels 2 to 4 (ticket 11f).
- Re-size gate: high + medium is now 22, above 18. Ticket 11b is split by area before it builds.
- `BUG-LIST.md`: none (this ticket lists scenarios, not bugs).

## Close (medium ticket, one checker)

- Code review (section 5): no code changed, nothing to review.
- Close checks: full module EditMode suite 293 of 293 in the Lab after the scratch test was deleted; clean compile; owner hashes equal; stale-check: every row VALID except b10 (UNVERIFIED, not a must-have: F01 scene order is proven by ticket 11f, as DECISIONS says).
- Every must-have has a valid PASS row (files, ten areas, F01 first, workflow groups a to g, severity count, five rows reproduced, re-size gate reported, no code changed).
- `NOT POSSIBLE UNATTENDED`: none. `NOT CHECKED`: F03 was read, not run (needs the package removed).

VERDICT: PASS
