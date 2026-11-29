# 11a-code-read handoff
## Result
Done, verified, PASS (checker, `VERIFY-1.md`). Read-only code read; no code changed. Two tables written:
- `FAILURE-SCENARIOS.md`: 30 rows. 11 high, 11 medium, 8 low. F01 first.
- `WORKFLOW-SCENARIOS.md`: 71 workflow rows, groups a to g.

**Re-size gate FAILED:** high + medium = 22, over 18. Ticket 11b must be split by area (`/feature-plan`) before it builds. 11b was not started.

## Verification
- VERDICT: PASS. Checker ran 3 passes plus close (`VERIFY-1.md`). Code review: nothing to review (no code).
- Verified commit: library `main` `742982e` (checker close). Earlier: builder `0b8f87a`, checker part A `41d536c`.
- Files: `Sessions/11a-code-read/` `FAILURE-SCENARIOS.md`, `WORKFLOW-SCENARIOS.md`, `VERIFY-1.md`, `CHECKS.md`, `PROGRESS-CHECK.md`, `BUILD-NOTES.md`, `PROGRESS.md`.
- Reproduced by scratch EditMode tests (deleted after): F01, F02, F04, F05 (REAL). F03 read only (asmdef `defineConstraints`).
- F30 added by checker: Rally levels 5 to 13 have no `SceneStartRequester`, so Play is never requested there (data read).
- Module suite in Lab: 293 of 293 after the scratch test was deleted. Clean compile.

## Checks run
`CHECKS.md`: 14 rows.

| Result | Count | Rows |
|---|---|---|
| PASS | 13 | b1 to b9, b11, c1 to c3 |
| UNVERIFIED | 1 | b10 (Rally scene order, needs 11f) |
| SUPERSEDED | 0 | none |
| NOT POSSIBLE UNATTENDED | 0 | none |

Input: none (tables). b9 and b11 are code calls on the real machine (Lab, Unity 7 alpha). No Play run, no real keys or gamepad.

## What changed
- Library (docs only): `Sessions/11a-code-read/` (session files, 3 commits) and the `map.md` row for 11a set to done.
- Developer-facing effect: none.
- Headline findings (for 11b planning):
  - F01 (high): a menu state leaves on scene change; nothing asks for Play again. Rally's Start outranks Play, so Play is refused.
  - F30 (high): Rally levels 5 to 13 never request Play.
  - F02, F04, F05 (high): throwing or looping handlers leave the stack or machine out of step.
  - F03 (high): without BroAudio the module does not compile.
- Builder numbers (29 rows, 69 workflows, 21 high+medium) are superseded by the checker's 30, 71 and 22.

## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| Library | main | `742982e` | 5 commits ahead of `origin/main`. Not pushed: checker push denied by classifier. Includes 11a's 3 commits and ticket 10 close commits `983db07`, `a568845`. |
| Lab | learn | `abb7d6e` | Library pointer modified: Lab records `7468446`, library checkout is `742982e`. Not recorded whether the owner wants it moved. |
| Rally | game-management-rework | `de6ce5477` | Library pointer `f48c739` (matches checkout). Owner's dirty files, not touched by 11a. |

Uncommitted, not this ticket's, left on purpose:
- Library: `Wayfinder/ORCH-STATE.md` (orchestrator). Untracked `.meta` files for the 11a session folder and other session folders.
- Lab: owner's prototype deletions in `Assets/GameManagementUIPrototype/Editor/`. Untracked `Assets/GameManagement/` and `Assets/GameManagement.meta` (owner's settings asset, see Traps). `ProjectSettings/ProjectSettings.asset` shows M, but `git diff` is empty (CRLF warning only).
- Rally: owner's font assets, `MainMenu.unity`, `RallyGameStateCatalog.asset`, `ProjectRallyShift.slnx`, untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs`.

Editors: Lab idle, Play stopped, not compiling. Not touched by this hand-off.

## Decisions made without you
- Used the checker's final counts (30 / 11 / 11 / 8; 71 workflows), not the builder's.
- No hardening-list file exists in the project. Carried UNVERIFIED b10 as `## From ticket 11a (code read)` in `Wayfinder/tickets/11f-rally-start-to-play.md` (same pattern as ticket 10).
- `WORKFLOW-INBOX.md`: the session recorded no inbox lines. None added.
- Nothing committed or pushed by this hand-off.

## Not done / not verified
| Item | Why | Carried |
|---|---|---|
| b10: F01 scene order, levels 2 to 4 and 5 to 13 | needs a Rally run | 11f (note added) |
| F30: Rally levels 5 to 13 never request Play | data read, not run | 11f, 11b |
| F11, F16, F17, F19, F21 (confidence medium or low) | unproven; checker did not reproduce | 11b |
| Areas 3, 6, 10 read, never run; Editor view files read by write and refresh paths only | no run in 11a | 11b to 11g |
| F03 BroAudio constraint | read only; needs the package removed to run | 11b |
| Whether Unity resets `Time.timeScale` and cursor on Stop (area 4) | not established | not carried; 11b area 4 should check |
| Library push (5 commits) | classifier denied | owner or orchestrator |
| Samples, Tests, Rally scenes | ticket said skip | none |

## Traps found
- `cat -n` over several files numbers them continuously. Cite per file with `awk 'FNR'` or similar.
- Runtime asmdef carries `ABSTRACTPIXEL_BROAUDIO` on the whole runtime assembly (F03).
- The scratch test run added a dead preload line to Lab `ProjectSettings.asset`. Removed by checker.
- `PROGRESS-CHECK.md` says "CHECKS c4". `CHECKS.md` has no c4 row (only c1 to c3). Not recorded in the table.
- Owner's untracked Lab asset `Assets/GameManagement/GameManagementSettings.asset` is still present (ticket 10 trap). It can make one module test fail.

## Next session
Next ticket per `Wayfinder/map.md`: 11b (open, blocked by 11a, now done). Do not start it as written.
1. Run `/feature-plan` on `Wayfinder/tickets/11b-fixes-and-random-tests.md` to split it by area (1 to 10) in `Sessions/11a-code-read/FAILURE-SCENARIOS.md`.
2. Read first: `FAILURE-SCENARIOS.md` (rows F01 to F30, all `OPEN`), `VERIFY-1.md` (unproven rows), `CHECKS.md`.
3. Do not redo: F01, F02, F04, F05 reproduction; 293 of 293 suite; clean compile. Valid until a code change.
4. Owner decisions before 11b: (a) push library `main` (5 commits, push denied last time); (b) move Lab library pointer `7468446` to `742982e`, or leave; (c) keep or move Lab `Assets/GameManagement/GameManagementSettings.asset`; (d) commit 11a's untracked `.meta` files and the session folder by path, ticket ID first.
5. Nothing is half set up.
