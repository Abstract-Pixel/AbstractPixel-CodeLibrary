# VERIFY-1 11b-E (checker part A, no verdict)

Library `main` 447c3ed (code last changed d91e04a). Lab Unity 7.0 alpha, Rally clone on 04a8d7e (6.3). 7 passes (state/compile, editor UI, real keys, PlayMode, scratch project, Rally, Play check of row 11), context 130k to about 215k.

## Passes (what I did myself, input in brackets)
| Row | Result | How |
|---|---|---|
| 1 Inspector split | PASS | Folder has 5 scripts plus `Effects`, `Lists`, `Parents`, `Values`; lint `--all` no folder error; my own Inspector stills at 480 and 760 draw all parts (no missing style sheet). [real UI] |
| 2 CS0108 | PASS | Lab compile 0 errors; Rally clone compile fresh, owner hashes equal. [compile] |
| 3 `StateProblemKind` file | PASS | Lint `--since 944cf12`: 40 files, 0 errors, 0 warnings. |
| 4 failure list | PASS | `check_stale`: VALID. |
| 5 F27 markers | PASS | 4 `EditorHookStaticsTests` inside the 442; Play twice, domain reload off: hooks set at start and after Stop, both sessions. [Play] |
| 6 F22 | PASS | My still `stills/chk-row6-760.png`: yellow box "When Pause leaves, this asks for Pause again, so it opens right back up. Pick another state in Go To." [real Inspector] |
| 7 F29 | PASS | Stills `chk-row7-after-760.png`, `chk-row7-after-480.png`: note under Is sub-state, one line, fits at 480. `Undo.PerformUndo` brings the parent and the sub-state view back, note gone (`chk-row7-undo-480.png`). Real Ctrl+Z key: NOT POSSIBLE UNATTENDED (ticket 11h). |
| 8 PendingRequests | PASS | `PendingRequestsTests` inside the 442 (red proof in CHECKS e8). [test] |
| 9 Reason column | PASS with a note | Stills `chk-row9-760.png`, `chk-row9-480.png` with two real refusals in Play: at 760 the full Reason wraps over 4 lines, no "..." cut. At 480 the Reason is off-screen to the right (side scroll, as before) and the two rows are tall and empty on the visible side. 1200 not redone (the builder's still shows it). |
| 10 Settings test asmdef | PASS | Scratch project `GmNoBroAudioTest`: Unity 7 batch run exit 0, 0 `error CS`, no Settings or BroAudio runtime DLL built. The Lab (with BroAudio) builds the PlayMode test assembly. |
| 11 F23 | PASS | `StateWatchTests.F23_...` in the 442; Play check in Sample 01: a throwing `Entered` handler on `StateWatch.Bind` logs "A Entered handler ... threw an exception while its component was enabling. The component still enabled and the other handlers ran. Fix that handler.", `Bind` returns, the second handler runs once. [Play, script, not a real reactor component] |
| 12 F26 | PASS | Play twice: both sessions Main Menu cursor free and visible (a mouse player), after the Play request Locked and hidden; same numbers twice. 2 `CursorControllerResetTests` inside the 442. |
| 13 F30 PlayMode | PASS | `SceneStartOrderingPlayTests` 2 of 2 with the Lab in front. |
| 14 Esc | PASS | 3 runs x 6 cycles, 18 of 18 `Play>Pause` then `Play`; every run logged `appFocused=True focusedWindow=GameView`. [real queued keys] |
| 15 copied Start menu | PASS | Down, Down, Up, Down: Start Game Button, Quit Game, Start Game Button, Quit Game: 4 of 4, `appFocused=True`. [real queued keys] |
| 16 F28 | PASS; Steam Deck cost UNVERIFIED (no device) | F8 in Sample 01 Play: at start `builtView=False`, F8 builds and shows, F8 hides (view kept), F8 shows. PlayMode `F28_...` green. [real key] |
| 17 F24 | PASS (logic); real failed or cancelled build NOT redone | `DebuggerPreloadCleanupTests` in the 442; `ProjectSettings.asset` now has no debugger asset line. I did not run a failed build myself (the builder's evidence stands: 1 asset right after, 0 a moment later). Cancel by click: NOT POSSIBLE UNATTENDED. |
| 18 F25 | PASS (logic); player run UNVERIFIED | `DebuggerSettingsLinkTests` in the 442. Overlay key in a running player: NOT POSSIBLE UNATTENDED (cannot send keys to a player). |
| 19 F12 | PASS; real BroAudio sound NOT POSSIBLE UNATTENDED | `GameStateAudioTriggerPlayTests` 3 of 3 with the Lab in front. Loop of the covered state keeps playing (ticket 11b-A decision), not "stops when a sub-state opens" as the ticket text says. |
| 20 Rally main | Library part PASS; Rally on `main` still fails (owner decision, ticket 11f) | Rally clone on 04a8d7e, compile fresh, every owner hash in the manifest equal, `git status` equal to the backup list. |

Whole-suite checks: 442 of 442 EditMode tests; PlayMode 6 of 7, the one failure is BUG-LIST B1 (green again after a script reload); lint 0; Lab compile 0 errors; Rally compile fresh.

## Found and fixed
Nothing fixed by me (no small bug found).

## Still open
- B1 (low, Core, not stage E): flow test depends on the leftover last-used device. See `BUG-LIST.md`.
- Cosmetic notes: row 9 at 480 px has the Reason off-screen with tall rows; the sub-state line reads "Opens over  nothing" (two spaces) on a main state. Neither breaks a must-have.
- `ProjectSettings/ProjectSettings.asset` has two extra preload lines (the Input System actions asset and the Sample 01 settings asset). The Sample 01 settings line comes back after Play and test runs. Left alone (owner file mixture).
- Part B: see below.
- Stays-open list of the ticket stays open on purpose.

## Part B (review and close)
Library main 84f1206 (B1 fix 1741864 merged). B1 rechecked by me: real keys (6 of 6 Esc cycles, app focused) then the flow test 1 of 1. Module EditMode 442 of 442, Core EditMode 8 of 8, PlayMode 3 of 3 plus BroAudio 3 of 3, Lab compile clean, lint `--since 944cf12` 0/0. Code review of the full diff: nothing to fix, nothing to list. Rally clone on 04a8d7e, owner files match the backup. Pushed library `main` and `game-management-rework`; Lab pointer commit 814a17b.

Every must-have row 1 to 19 is PASS or PASS with a named UNVERIFIED part (Steam Deck cost, cancelled build by click, overlay key in a running player, real BroAudio sound by ear, Ctrl+Z by real key). Row 20: the library part is clean (0 errors from the library); Rally on `main` fails on 18 errors in Rally's own save v1 code, an owner decision (ticket 11f) and listed under Stays open. No open bug.

VERDICT: PASS
