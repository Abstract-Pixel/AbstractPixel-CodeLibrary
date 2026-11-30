# Build notes, 11b-E batches 1 to 4 (rows 1 to 20)

## Built
Batch 1 (rows 1 to 5): Inspector split into `Effects/`, `Lists/`, `Parents/`; `StateInputActionList.panel` renamed `listPanel`; `StateProblemKind` in its own file; FAILURE-SCENARIOS status cells; `[NoAutoStaticsCleanup]` on four Editor hook statics (test `Tests/Statics`).
Batch 2 (rows 6 to 10):
- Row 6 F22: new `Editor/Problems/Requesters/` with `NextStateRuleProblems.Find` (a string, or null) and `NextStateRequesterEditor` (the Inspector shows a yellow box). Runtime unchanged.
- Row 7 F29: `StateInfoSection.NoteRemovedParents(count)` plus a note label under the sub-state box; `StateInspectorView.SetSubState` sets it. Shown only while the box is off and parents were removed; Undo brings parents back and the note goes.
- Row 8: `PendingRequests.SameRequester`: two requests with no name and no object count as the same only when they ask for the same state.
- Row 9: debugger journal list uses `DynamicHeight`; the Reason column wraps (`white-space: normal`, min width 200); row and header min width 736 so 760 px shows everything.
- Row 10: `AbstractPixel.Settings.PlayModeTests.asmdef` has the same three define constraints and version defines as the Settings runtime.

Batch 3 (rows 11 to 13):
- Row 11 F23: `StateWatch.Bind` runs `Sync` with a guard: a throwing handler is logged once and the others run. Later events keep the machine's own guard.
- Row 12 F26: `GameCursorController.ResetStatics` at SubsystemRegistration, `ApplyAtStart` at BeforeSceneLoad. Tests: `Tests/Statics/CursorControllerResetTests`.
- Row 13 F30: new `Tests/PlayMode` assembly (`AbstractPixel.GameManagement.PlayModeTests`) with `SceneStartOrderingPlayTests`.
- F27 Play twice: PASS (batch 1 gap closed).

Batch 4 (rows 16 to 18): `DebuggerOverlay` builds its UI on first show (F28); `DebuggerSettingsLink` re-reads settings on scene load and on show (F25); `DebuggerPreloadCleanup` takes the assets out of Preloaded Assets after a failed build, at build end and at Editor load (F24).
Batch 4b (rows 19, 20, 18 build): `GameStateAudioTrigger.ActivationSoundsForTest` (internal seam) and `Tests/PlayMode/BroAudio/` (own assembly, same define constraint as the BroAudio runtime assembly): 3 PlayMode tests with a real machine and a fake loop (F12). Two SaveSystem sample tests use the two-argument `FindObjectsByType` (Rally 6.3). One Windows development build of the Lab succeeded and ran; its churn was reverted.
Batch 3b (rows 14, 15, no library code change): Esc 6 cycles x 3 runs, 18 of 18 OK (the earlier failures were my script's focus pulling); the copied Start menu keys 4 of 4.

## Commits
Batch 4: ab642c4 (row 17), 29c4414 (rows 16, 18) on gmr, merged main b0008f7. Code on `game-management-rework`, merged into `main` as 9877488: 62aa6f1 (row 6), 3c2cd08 (row 7), 424893a (row 8), 512cf4c (row 9). Row 10 on `main` only: 9cc3812 (gmr has no `Modules/Settings/Tests`). Batch 1: 721ebb1, 801bfbd, fbac523, 9179f17, 1fefd8c. Batch 3: 634ac67 (row 11), 104daae (row 12), 4495a04 (row 13), merged into `main` as b64c625. Row 19: 04a8d7e on gmr, merged main 1ebd128. Row 20: d91e04a on `main` only (gmr has no such sample tests). Nothing pushed (ticket not closed).

## My one check
Batch 4: 442 of 442 tests, lint 0, F8 real key Play check, a real failed build cleaned. Batch 4b: row 19 PlayMode 3 of 3 (red with the old bug put back), 442 of 442 again, lint 0, Lab compile 0 errors, Rally clone on 04a8d7e compiles with 0 errors, owner hashes equal. Earlier: Lab compile 0 errors; 432 of 432 module tests; lint `--since 9179f17` 0 findings; Rally compile 0 errors on 512cf4c; scratch project without BroAudio exits 0 with no `error CS`; owner hashes equal. Stills of rows 6, 7 and 9 in `stills/`. See `CHECKS.md`.

## Known gaps
- Rows 6 and 7: tests were not run red first (a missing type fails the compile). Row 8 was run red once with the fix removed.
- Row 7: Ctrl+Z by real key not pressed. Row 9: at 480 px the Reason is off-screen to the right (side scroll, as before); rows with a long reason are taller.
- Row 19: the ticket said the loop "stops when a sub-state opens"; ticket 11b-A decided the covered state's loop keeps playing, so the test checks that. No real BroAudio sound (the Lab has none): UNVERIFIED.
- Row 20: Rally on `main` still does not compile: 18 errors, all in Rally's own scripts (`Savable`, `SaveCategory`, `SaveScope` are save v1; `main` has v2). Only a Rally change can fix that (needs the owner). Row 18: F8 in a running player UNVERIFIED.
- Old findings stay (2 lint errors with `--all`, 2 warnings, Unity 7 UAL warnings on other types).

## Decisions made without you
- Row 6: a plain warning box in the requester's own Inspector, no fix button (the ticket says "pick another target"; no state list slot exists for a scene component). Not added to the build check.
- Row 8: key by target state for nameless requests (not by object): nothing else identifies them.
- Row 9: wrap with dynamic row height instead of widening, so no text is cut at any width above 736.
- Row 10 and row 20 were committed on `main` only. Rally stays on the library branch tip (now 04a8d7e) because Rally cannot compile `main`.
- Row 19: a test-only internal seam on the trigger (no BroAudio sound exists in the Lab).
- `ProjectSettings.asset` left alone; what its preload lines are is in CHECKS.md (e-projectsettings).

## Repo and editor state
```
LAB  learn 185a033: M library pointer, M DefaultVolumeProfile, GraphicsSettings, MultiplayerManager, ProjectSettings.asset (+2 preload lines, see CHECKS e-projectsettings), UnityConnectSettings (all there before me); ?? Assets/GameManagement/ (owner's); owner prototype deletions left alone
LIB  main d91e04a: M ORCH-STATE.md (orchestrator's); ?? session folders (for the orchestrator to commit)
RALLY game-management-rework: owner files as in the backup manifest; ?? AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs (owner's)
RALLY LIB detached 04a8d7e: M DebuggerOverlayPanel.asset (Unity 6.3 rewrite, known trap), untracked metas
```
Lab Editor: compiled, Play stopped, console 0 errors. Temporary worktree removed. The temporary assets I made for stills were deleted.

## Traps found
- Key runs need `Application.isFocused` true; plain `yield return` of an IEnumerator is skipped by a naive runner (fixed in `Tools/PlayChecks11bE.cs.txt`).
- Never pull the Editor main window forward during a key run: Play opens a floating Game window that takes the keyboard; pulling the main window forward makes `isFocused` False and the Input System drops queued keys (the cause of batch 3's five failed runs).
- Rally cannot compile library `main` (SaveSystem differs); check Rally out on the gmr tip.
- Checking out `main` in Rally's library clone fails on untracked `.meta` files that `main` tracks; move them aside first.
Batch 4 gaps: rows 16/17/18 tests were not run red first (new types). Row 16 Steam Deck cost UNVERIFIED (no device). Row 17 cancelled build UNVERIFIED (needs a click). Row 18 player build UNVERIFIED; late settings in a real player not seen. A player with settings that load after every scene load still has no key until they appear (the Editor key works).
Batch 4 decisions: F25 = look again on scene load and on show, one warning if there are still none; the "assets not found" warning now names the build rule.
Batch 4b traps: Rally on `main` fails on its own save v1 code, not on the library (18 errors); a built player shows the debugger assets in `ProjectSettings.asset` on disk until Unity saves again.
