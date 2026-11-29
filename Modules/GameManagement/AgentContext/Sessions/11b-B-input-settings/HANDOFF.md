# 11b-B handoff

## Result
Stage B of the 11b mega ticket is built and checked. Rows F06, F10, F11, F16, F17, F18, F19, F20 and F21 are FIXED, and row 4 (ticket 07, copied Main Menu) has a decision: not a bug in the window. Checker verdict PASS (part A and part B, 6 passes). 361 of 361 module EditMode tests pass. Nothing is committed from this hand-off; the orchestrator commits it. Two checks cannot be done unattended (mouse presses of the Problems fix buttons, the F19 refusal box by eye); they are listed under "For stage E". Low rows F28 and F29 stay OPEN.

## Verification
- VERDICT: PASS (`VERIFY-1.md`). Six passes: (1) player with keys in Sample 01 Play, (2) developer, first time (F19 text read in source; mouse parts not possible unattended), (3) developer with data (settings page at 480, 760, 1200; two-asset clash), (4) breaking things in Play (no-action requesters; a state with only a deleted action), (5) Rally 6.3 compile, owner files byte-equal, (6) code review since 2a80261 plus the F11, F16, F17, F20 tests run against the old code (9 of 361 fail on old code, all pass on real code).
- Found and fixed by checker part B: N1 (one line, `InputToggleRequester.OnDisable` now always unsubscribes from `InputSystem.onAfterUpdate`), commit 577ca71 on `game-management-rework`, merged into `main` as b240f24.
- Verified commit: library `main` 72825c7 (docs-only commit on top of b240f24). Code identical to `game-management-rework` 577ca71.
- Files: `Sessions/11b-B-input-settings/` BUILD-NOTES.md, CHECKS.md, PROGRESS.md, PROGRESS-CHECK.md, VERIFY-1.md, BUG-LIST.md, stills (*.png), this HANDOFF.md. Code under `Modules/GameManagement/Runtime`, `Editor`, `Tests`.

## Checks run
`CHECKS.md` has 33 rows across the builder and both checker parts. 10 of them are superseded by later rows with the same check (the table says which). The 23 current rows:

| Result | Count | Rows |
|---|---|---|
| PASS | 20 | b-suite, b-oldcode, b1-F06, b2-F10, b3-F11, b4-F16, b5-F17, b6-F18, b8-F19, b8-F20, b9-F21, b-lint, b-rally, b-owner, b-low, b-review, b-keys, k4-page, k5-F18-page, k6-F19-text (PASS by reading source) |
| NOT POSSIBLE UNATTENDED | 1 | k7-F17-F16-mouse |
| UNVERIFIED (not superseded) | 2 | r4-copy-menu, r6-F17-editor |
| FAIL | 0 | none |

- Input: Sample 01 Play used real queued keyboard events (Game view focused, keys held 40 to 45 frames) for k1 and b-keys (three full runs). F10 and F06 were also run in real Play (k2, k3) with components and states added by script. Settings was requested by code in every run, not opened by a click. All other rows are code calls, reflection counts, file reads or stills.
- Old-code proof: 9 of 361 tests fail on the code from before each fix (F11 x3, F16, F17 x2, F20 x2, plus `StateListValidatorTests.SomeParentsMissingIsAWarningAndTheFixAddsThem`). All pass on the real code.
- Lint (`--since 2a80261`): one error (old, `Editor/Inspector` has 14 scripts), one warning (`StateProblem.cs` holds an enum and its class; accepted). b-lint is recorded as PASS with that one error, which is the old finding the orchestrator carries to stage E.

## What changed
- Code, library `game-management-rework` (builder): 75a495f, a7cce95, 887aabb (rows 1, 2, 3, 5), 81e86a2 (F17), 47918af (F18), 7d2b827 (F19), 7950a01 (F20), 3a73a58 (F21), 3f5908f (settings page split), 577ca71 (N1, checker part B).
- Library `main` merges and docs: cca3eed, 08d4bdb, 11bc65b, df54de1, b240f24 (merge with N1), 72825c7 (checker close, docs and review notes).
- Developer-facing effects:
  - An input state whose only input-action references are deleted keeps the input maps as they were and logs one warning (Problems row `BrokenInputAction`). An empty list still means all maps off.
  - `BackRequester` and `InputToggleRequester` log one warning naming the object when the action is missing; nothing throws.
  - One Escape press closes one step: a press a Back uses is not also used by a Pause toggle in the same frame.
  - "Add to list" and the empty-slot Add fix append at the last index (lowest rank). Other ranks unchanged.
  - Problems fixes and list edits check the slot and the state before acting. A stale fix logs one "the state list changed" message and changes nothing. A fix is still one undo step.
  - Two project settings assets: the preloaded one is used in the Editor and in builds; the settings page shows a warning row naming the used and the other path, with a "Show other asset" button.
  - A ticked, locked menu with no state in the list makes the onboarding builder refuse with one message naming the menu and state; the existing rollback removes what was made.
  - The watchdog builds no text on matching frames; text is built only when a warning fires.
  - The settings page keeps one asset watcher and disposes serialized objects on each rebuild. Counts stay equal over 20 saves at 100 states (watcher 101, page data 2, before and after).
- Assets: none. The `Settings page` split moved the lower cards to `Editor/Settings/Cards/SettingsCards.cs`.
- Files under 400 lines: `GameManagementSettingsProvider.cs` is 364 lines after the split.

## Repo and editor state
| Repo | Branch | HEAD | State |
|---|---|---|---|
| Library | main | 72825c7 | Origin `main` is at 72825c7 (the checker pushed it). Uncommitted, not this hand-off's: `Tools/TRAPS.md` (M), `Wayfinder/ORCH-STATE.md` (M, orchestrator's), many untracked `.meta` files and session folders. Left alone. |
| Library | game-management-rework | 577ca71 | Branch exists on origin. Code identical to main at 72825c7 except docs. |
| Lab | learn | fab1b7f (read now; 11b-A recorded abb7d6e) | Library pointer modified (owner decision, not recorded whether to move it). `ProjectSettings.asset` M, line endings only (dead preload line removed by the checker). Owner prototype deletions in `Assets/GameManagementUIPrototype/Editor/`. Untracked `Assets/GameManagement/` and `Assets/GameManagement.meta` (owner's; sha256 first 12 unchanged, see CHECKS b-owner). Temporary `Assets/ZZ_Stills` and `Assets/ZZ_Chk` deleted. Play stopped, compiled, an unsaved temporary scene open. |
| Rally | game-management-rework | de6ce5477 (Rally's own) | Library clone detached at 577ca71, so the pointer shows modified. Owner files modified against Rally's commit (`MainMenu.unity`, `RallyGameStateCatalog.asset`, `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Black/Bold/Regular SDF.asset`); their bytes equal the owner backup (below). Untracked `AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs` (not this stage's). `GameManagment.prefab` restored from backup after the compile (known Unity churn). |

Backups (owner files, Rally): `ActiveProjects/_gm-backups/rally-11bB/` (manifest.sha256 inside) and `ActiveProjects/_gm-backups/rally-11bB-close/` (byte copy taken by part B before its compile). Checker part B: all 7 files equal to rally-11bB after the compile, except `GameManagment.prefab`, which was restored from the copy.

## Decisions made without you
- F06: empty list = all off; non-empty with none usable = keep maps, one warning, one Problems row per state.
- F11: the toggle waits for the end of the input update and skips a press a Back used (`BackPressLedger`).
- F16: append, as the ticket says. Index 0 is the highest rank, so the new state is last (lowest rank).
- F17: the guard is in the fix and edit methods, not in the page, so every caller is safe. The page rebuilds on the next editor tick.
- F18: ties broken by ordinal path; the clash row is a warning with "Show other asset", no auto-delete. Only `Assets/` copies count.
- F19: the builder refuses (throws) rather than skipping the parent; null never enters `Parents`.
- F20: `WatchdogReading` text stays but is null on normal frames.
- F21: the watcher lives on the settings page root; the projectChanged rebuild stays (it also catches a changed settings asset), now cheap.
- Row 4 (ticket 07, copied Main Menu, first arrow-key press selects the second button): decided NOT a bug in the window. The onboarding window adds `SelectOnKeyboardNavigation` with the first button. A hand-copied prefab has no such component (library `StartMenu.prefab` has none). The copy in the check was a temporary unsaved scene. Library `StartMenu.prefab` left unchanged. Play check: first Down press selects Start Game Button, second selects Quit Game. Recorded in CHECKS r4-copy-menu (UNVERIFIED label, see below).
- N1 (checker part B): one-line fix to `InputToggleRequester.OnDisable` (always unsubscribes). No test added: OnEnable/OnDisable do not run in EditMode; the Play run covers it.

## Not done / not verified
| Item | Reason | Where carried |
|---|---|---|
| r4-copy-menu (row 4 check) | Labelled UNVERIFIED in CHECKS (stale after N1). The Play run was done (PROGRESS batch 3, PASS). N1 touches only the toggle requester, not the menu path. Not listed by the orchestrator as pending work; not appended to any list | Decision above; the owner walk (11h) may confirm |
| r6-F17-editor (stale Problems fix, then Undo, by mouse) | Real mouse presses; NOT POSSIBLE UNATTENDED. The F17 tests call the same methods | "For stage E" below |
| k7-F17-F16-mouse (pressing a Problems fix and "Add Pause" by mouse) | NOT POSSIBLE UNATTENDED | "For stage E" below |
| k6 F19 refusal box, seen by eye | Read in source only (`OnboardingBuilder.cs:115`, `OnboardingReadyPage.cs:47-53`). Reaching the Ready page needs mouse clicks | "For stage E" below |
| Dragging a state on the 100-state settings page | NOT POSSIBLE UNATTENDED (page responsiveness by drag) | 11h |
| Physical gamepad checks | NOT POSSIBLE UNATTENDED | 11h (ticket per map) |
| Settings opened from Pause by a real click | Not done (keys only) | 11d or 11h (as in 11b-A) |
| Low rows F28, F29 | OPEN by design | 11e notes |
| Superseded UNVERIFIED rows (r1, r2, r3, r5, r6, r7, r8, r9-F20-play, r10-F21, r10-F21-editor, r-suite, r-lint, r-lab, r-rally, r-owner, r-low; k0, k1, k2, k3, k8, k9) | Replaced by later PASS rows (the table names each). NOT pending work | Not appended |
| UNVERIFIED APPENDED: 0 | No project hardening list file exists in this project (searched AgentContext: `Tools/KNOWN-FAILURES.md` is the test-failure list, not for checks). The two current UNVERIFIED rows are carried in this hand-off instead. Not recorded whether the owner wants a list | Orchestrator to confirm where the hardening list lives |

## Traps found
- Sample 01 binds Pause to Esc/Start and Back to Backspace/East/Select, so one Esc closes Pause and Settings together there. The F11 check adds Escape to the Back action at run time.
- A merge or stash changes file times and Unity recompiles in Play; F09's script-reload warning then empties the stack. Recompile and wait before a Play check.
- Unity does not run `OnEnable` in EditMode; fake key events do not fire `performed` in EditMode.
- Queued keys need the Game view focused and held 40+ frames, or `PointersAndKeyboardsRespectGameViewFocus` drops them. Run a whole key sequence in one script (EditorApplication.update steps); separate `script run` calls can time out.
- A new file is not imported while the Editor is idle: run `unity command editor invoke_menu --path "Assets/Refresh"`, then wait for compile.
- A Graph Toolkit "Graph removed from project" dialog can block every `unity command`. Cancel was pressed; Discard was refused by the permission check and may hold the owner's work.
- `script run` cannot see internal types; reach them by reflection or call `EditorProbe` from its own file.
- N5 (not reproduced): in run 1 of three key runs, the Esc right after Backspace did not open Pause; runs 2 and 3 were fine. If it shows again, check `BackPressLedger` and the deferred toggle.
- N4 (for the owner walk): "Add to list" appends at the last index, which the settings page shows at its TOP as rank 1. The tooltip "bottom of the main states" reads right for the list; the owner decides whether the wording should say "lowest rank".
- Rally's Editor rewrites `GameManagment.prefab` on every compile (adds `fireOnEverySceneChange` and a new UniqueId). Restore from the backup after each compile.

## For stage E
- Carried from the orchestrator's gate (not new): lint shows only `Editor/Inspector has 14 scripts` (error, old) and the WARN for `StateProblem.cs` (2 types). Carry both into 11b-E-leftovers. Also carry Rally warning CS0108 `StateInputActionList.panel` (hides `VisualElement.panel`, old file, ticket 06; checker note N3) with the 14-script Inspector folder.
- Truly pending, and NOT POSSIBLE UNATTENDED (need real mouse presses in the Editor):
  - k7 / r6-F17-editor: press a Problems fix from before a state was removed, then Undo. Expect "the state list changed" and nothing else removed; take a still.
  - k7: press the "Add Pause" fix on the onboarding window (F16); check the row is added last.
  - k6: see the F19 refusal box on the Ready page (message text already read; box by eye).
  - Dragging a state on the 100-state settings page (responsive).
  - Mouse press of the Problems fix buttons (k7 "Problems fix buttons by mouse").
- Unattended? None of the above can be done unattended. A script can call the fix methods (the tests do), but that does not prove the button or the Undo path.
- Owner walk questions (11h): N4 wording, N5 Esc, gamepad checks.
- Owner Rally font files are byte-equal to the backup in `ActiveProjects/_gm-backups/rally-11bB`. Keep them as they are unless the clone moves again.
- Ask the owner whether the `Assets/GameManagement/` and the Lab's library pointer stay as they are (open from 11b-A).

## Next session
- Next ticket per `Wayfinder/map.md`: 11b-C (BroAudio package, row open, blocked by 11b-B, now done). Read `tickets/11b-C-broaudio-package.md` first, then the stage E ticket the orchestrator writes (11b-E-leftovers, with the "For stage E" items above).
- Do not redo: the 361 of 361 module suite; the Lab and Rally (6.3) compiles at 577ca71; the Sample 01 key runs (b-keys); the old-code proof (9 tests fail on old code); the owner-file hash checks (b-owner, b-rally). All hold until the next code change.
- Half set up: Rally's library clone is detached at 577ca71; Rally must stay on `game-management-rework`, because `main` (72825c7) does not compile in Rally. Before any clone move, back up the owner's Rally files (`_gm-backups/rally-11bB` exists; take a new copy first).
- Lab: Play stopped; library pointer modified; owner's prototype deletions and `Assets/GameManagement/` are the owner's (leave them).
- Nothing from this hand-off is committed. The orchestrator commits this folder by path on library `main` (task ID first in the message).
