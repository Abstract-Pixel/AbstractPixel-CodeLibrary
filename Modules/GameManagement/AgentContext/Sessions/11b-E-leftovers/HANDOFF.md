# 11b-E-leftovers handoff

## Result
Stage E of mega ticket 11b is closed. All 20 rows are built. Each row is FIXED, or FIXED with a named part still open (see the table below). No row failed. The checker's verdict is PASS on library `main` 84f1206. Module EditMode tests: 442 of 442. Lint since 944cf12: 0 errors, 0 warnings. The checker found one extra bug (B1, a Core input tracker). It was fixed in 1741864 and merged to `main` as 84f1206. Nothing is committed by this hand-off. Rally on `main` still does not compile (owner decision, see the table).
Round 2 (11b-E2): the leftovers a machine can do are done and merged into `main` (see `../11b-E2-leftovers/`): F22 to F29 cells set FIXED, e11 and e10 checked, Rally clone on the `game-management-rework` tip with owner files unchanged, lint `--all` 0 and 0, SaveSystem sample tests split, debugger fits at 480 px. The table below lists only what a person must still do.

## Verification
- Checker part A: 7 passes, no verdict, found B1 (`VERIFY-1.md`, `BUG-LIST.md`, `PROGRESS-CHECK.md`).
- Fix builder: B1 fixed, 1741864 on `game-management-rework`, merged to `main` as 84f1206.
- Checker part B (review and close): VERDICT PASS (`VERIFY-1.md`, "Part B"). Verified commit: `main` 84f1206 (code 1741864). The checker's review of the full diff found nothing to fix.
- Files: `CHECKS.md` (46 rows), `VERIFY-1.md`, `PROGRESS-CHECK.md`, `BUG-LIST.md`, `BUILD-NOTES.md`.

## Checks run
From `CHECKS.md` (46 rows):
- PASS with no open part: 38
- PASS with a named open part: 7 (rows e7, e11, e16, e17, e18, e19, e20)
- RECORDED, no pass or fail: 1 (e-projectsettings, the Lab preload lines)
- FAIL: 0

Input used:
- Real keys in Play, Game view focused, `appFocused=True`: Esc 18 of 18 (row 14), copied Start menu 4 of 4 (row 15), F8 overlay (row 16), Esc 6 of 6 after the B1 fix.
- Scripted Play (script, not real input): cursor and hooks after two Play sessions (rows 5, 12), a throwing handler (row 11).
- Code and tests: the rest. No real mouse, gamepad or ear checks were run (see the table).
- Suites at close: module EditMode 442 of 442; Core EditMode 8 of 8; PlayMode 3 of 3 (GameManagement) and 3 of 3 (BroAudio); Lab compile 0 errors; Rally compile 0 errors on clone 04a8d7e (before B1).

## What changed
Library code, all on `main`:
- Row 1, Inspector split into `Effects/`, `Lists/`, `Parents/`, `Values/` (GUIDs kept): 1fefd8c.
- Row 2, `StateInputActionList.panel` renamed `listPanel` (CS0108 gone): 1fefd8c.
- Row 3, `StateProblemKind` in its own file: 1fefd8c.
- Row 4, `FAILURE-SCENARIOS.md`: F03, F06, F10, F11, F16 to F21 set to FIXED. F22 to F29 not set (see the table).
- Row 5, `[NoAutoStaticsCleanup]` on four Editor hook statics: 1fefd8c.
- Row 6, F22: yellow warning in the Next State Requester Inspector; runtime unchanged: 62aa6f1.
- Row 7, F29: note under "Is sub-state" when parents are removed; Undo still brings them back: 3c2cd08.
- Row 8, nameless refusals kept one per target state: 424893a.
- Row 9, Debugger Reason column wraps: 512cf4c.
- Row 10, Settings PlayMode test assembly gets the BroAudio constraints: 9cc3812 (`main` only).
- Row 11, F23: `StateWatch.Bind` guards `Sync`; a throwing handler is logged once, the others run: 634ac67.
- Row 12, F26: cursor statics reset at SubsystemRegistration: 104daae.
- Row 13, F30: new `Tests/PlayMode` assembly with an ordering test: 4495a04.
- Rows 14 and 15: no code change (checks only).
- Rows 16, 18, F28 and F25: overlay builds on first show; settings re-read on scene load and on show: 29c4414.
- Row 17, F24: debugger preload assets removed after a failed build: ab642c4.
- Row 19, F12: test seam `GameStateAudioTrigger.ActivationSoundsForTest` (internal) and BroAudio PlayMode tests: 04a8d7e.
- Row 20, two SaveSystem sample tests use the two-argument `FindObjectsByType`: d91e04a (`main` only).
- B1: `InputDeviceTracker` forgets its last device at SubsystemRegistration: 1741864, merged as 84f1206.

For the developer: a state whose Go To equals When Leaves now shows a warning. Turning off Sub-state shows a note. The Reason column wraps. A stale device no longer carries into the next Play session.

## Repo and editor state
| Repo | Branch | HEAD | Uncommitted and why |
|---|---|---|---|
| Lab | learn | 814a17b | Library pointer modified (owner has not said whether to move it). `ProjectSettings.asset` has two preload lines. `DefaultVolumeProfile`, `GraphicsSettings`, `MultiplayerManager`, `UnityConnectSettings` were already changed before stage E. Owner's prototype deletions in `Assets/GameManagementUIPrototype/Editor/` and untracked `Assets/GameManagement/`. All left alone. |
| Library | main | 84f1206 (pushed) | 20 modified docs files (Wayfinder tickets, `ORCH-STATE.md`, `map.md`, `BRIEF.md`, `PIPELINE.md`, `TRAPS.md`): the orchestrator's replanning, not stage E code. Untracked `.meta` and session files from earlier stages. Left alone. |
| Library | game-management-rework | 1741864 (pushed) | Same code as `main`, except rows 10 and 20 (`main` only). |
| Rally | game-management-rework | de6ce5477 | Owner files changed before stage E: fonts, `MainMenu.unity`, `RallyGameStateCatalog.asset`. `BuildOneLevelPlayer.cs` is the owner's, untracked. Left alone. |
| Rally library clone | detached at 4b836e1 (round 2) | 4b836e1 | Moved in round 2 to the `game-management-rework` tip (has B1). `DebuggerOverlayPanel.asset` changed (Unity rewrote it, a known trap). Untracked `.meta` files. |

Owner-file backup: `ActiveProjects/_gm-backups/rally-11bE` (`manifest.sha256`, `porcelain-before.txt`). At hand-off I checked the manifest tail only: its OK lines were all OK.

## Decisions made without you
- Row 6: a warning box in the requester's own Inspector, no fix button (a scene component has no state list slot). Not in the build checks.
- Row 8: nameless requests keyed by target state (nothing else identifies them).
- Row 9: wrap with dynamic row height, not widening.
- Rows 10 and 20: committed on `main` only, because `game-management-rework` has no such tests.
- Row 14: no code change. The earlier failed runs came from the check script pulling Unity forward; the script was fixed (`Tools/PlayChecks11bE.cs.txt`).
- Row 16 and 18: overlay re-reads settings on scene load and on show; one warning if none.
- Row 19: internal test seam, because the Lab has no BroAudio sound.
- Row 20: only the two sample tests changed. Rally stays on the `game-management-rework` tip, not `main`.
- B1: fixed in Core (reset at SubsystemRegistration), not in the flow test.
- `ProjectSettings.asset` left alone.

## Not done / not verified
| Open item | Why it is open | Carried to |
|---|---|---|
| Mouse and key checks: Problems fix buttons, Undo by mouse, F29 Ctrl+Z by key (e7), F19 refusal box by eye, dragging a state on the 100-state page, Settings opened from Pause by click, F26 cursor for a mouse player (e12) | Needs a real mouse or keyboard press in the Editor; cannot be done unattended | Ticket 13 owner walk (ticket 11h items) |
| Gamepad run | Needs a real gamepad | Ticket 13 owner walk |
| BroAudio sound by ear (e19); volume check of 11b-C c9 | Needs ears and a real sound; the Lab has none; the ticket step is wrong (the trigger sets no volume) | Ticket 13 owner walk; owner rewrites c9 |
| Steam Deck cost of the overlay (e16) | No device | Ticket 13 owner walk |
| Cancelled build by click (e17) | Needs a click on the build progress bar; same code path as the failed build | Ticket 13 owner walk |
| F8 overlay and late settings in a running player (e18) | Cannot send keys to a player; batch run logged no Game Management line | Ticket 13 owner walk |
| Rally on `main`: 18 compile errors in Rally's own save v1 code (`RunLeaderboardManager`, `LevelGhostSaveLibrary`, `AchievementSaveOrchestrator`, `RallyLevelManager`, `RallylevelUIManager`, `InputSettingsSavable`); `main` has save v2 | Only a Rally change can fix it; owner decision | Rally ticket 11f |
| F30 in Rally (stage A c5) | Rally change | Ticket 11f |
| Rally owner font assets (stage A c13 FAIL): original content lost | Unity rewrote them when the clone moved; no byte copy existed | Owner decides |
| Lab `ProjectSettings.asset`: line A `Assets/InputSystem_Actions.inputactions` (Input System preloads it); line B is a test-run asset that changes per run | Not ours to decide; neither line is in HEAD | Owner decides. Line B is safe to delete: close the Lab Editor, remove both in Project Settings > Player > Preloaded Assets |
| Lab owner files: library pointer, `Assets/GameManagement/`, prototype deletions | Owner decisions | Owner |
| N4 wording ("Add to list" at lowest rank) | Owner decision | Ticket 11h |

UNVERIFIED APPENDED: 0. No hardening list file exists in `AgentContext`. The UNVERIFIED rows are in this table and in ticket 13's stage 4 owner walk, which reads `CHECKS.md` and the stage E hand-off. No inbox lines were recorded by stage E, so `WORKFLOW-INBOX.md` is unchanged.

## Traps found
- Key runs need the Game view focused and `Application.isFocused` true. Keep the Editor main window out of the front during a run: pulling it forward drops queued keys.
- Unity does not run `OnEnable`, coroutines or key `performed` events in EditMode. Use PlayMode tests.
- Rally's Editor rewrites `GameManagment.prefab` and `ProjectRallyShift.slnx` on every compile. Restore both from backup after each compile.
- Rally's Editor rewrites TMP font assets when the clone moves. Back up owner files first.
- Checking out `main` in Rally's library clone fails on untracked `.meta` files that `main` tracks. Move them aside first.
- A built player shows the debugger assets in `ProjectSettings.asset` until Unity saves again.
- Visible sessions cannot be started from automated-event turns (ledger, `Sessions/mega-07-09/LEDGER.md`). The CLI account hit its weekly limit in that run.

## Next session
- Next per the map: mega ticket 13 (`Wayfinder/tickets/13-mega-hardening-and-engine.md`), then 14. `ORCH-STATE.md` says to start a fresh orchestrator for each after 11b-E closes.
- Done in round 2 (11b-E2): the F22 to F29 status cells are FIXED.
- Do not redo: the 442 of 442 suite, the Lab compile, the Esc and F8 key runs, the owner hash checks. They hold until the next code change.
- Before any Rally clone move: back up owner files (`_gm-backups/rally-11bE` already exists).
- Owner decisions still open: Rally font loss, Rally save v2 (11f), Lab library pointer and owner files, N4 wording, `ProjectSettings.asset` line A.
- Half set up: the Lab's library pointer is modified. The Rally clone is detached at 4b836e1 (gmr tip, round 2).
