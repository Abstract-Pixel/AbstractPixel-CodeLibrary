# Build notes, 11b-B rows 1 to 10 (batches 1 to 3, builder)

## Built
- Row 1 F06: `StateEffectResolver.MapsOf` skips unusable input references. Only unusable ones: keep maps and warn once. Empty list still means all off. Problems row `BrokenInputAction`.
- Row 2 F10: `BackRequester` and `InputToggleRequester` check `action` for null in `OnEnable` and `OnDisable`; one warning names the object.
- Row 3 F11: `BackPressLedger`; the toggle waits for `InputSystem.onAfterUpdate` and skips a press a Back used.
- Row 5 F16: `StateListEdits.Add` appends (lowest rank).
- Row 6 F17: the empty-slot fix checks the slot still holds nothing; `StateListEdits.RemoveAt`, `Replace` and `Move` check the index. Otherwise one warning "the state list changed" and nothing changes.
- Row 7 F18: `GameManagementSettingsAssets.Pick` (the one choice for the Editor and the build step): preloaded first, else the first path in ordinal order. Problems box `SettingsAssetClash` on the settings page names the used and the other `Assets/` paths, with a "Show other asset" button.
- Row 8 F19: `OnboardingBuilder` throws one message when a ticked, locked menu has no state in the list; the run's existing rollback removes everything made.
- Row 9 F20: the watchdog reads the frame without text; `WatchdogRule.Evaluate` asks for a frame with text only when a warning fires. `GameWatchdog.TextBuildCount` (internal) is the test hook.
- Row 10 F21: `StateAssetWatcher` disposes the serialized objects it opens (when its list changes, on `Release`, when it leaves the panel) and does nothing for an unchanged list. The settings page keeps ONE watcher outside the page, so a rebuild makes none. New `SerializedObjectBag` disposes the page's bound objects on every rebuild. `OpenObjects` and `Count` are test hooks.
- Row 4: run, PASS (see My one check). Decision: not a bug in the window; the window wires the first button, a hand-copied prefab has no keyboard component.

## Commits (library)
- gmr: 75a495f, a7cce95, 887aabb (batch 1), 81e86a2 (F17), 47918af (F18), 7d2b827 (F19), 7950a01 (F20). 3a73a58 (F21), 3f5908f (page split). `main`: cca3eed, 08d4bdb (batch 2 merge), 11bc65b (F21 merge), df54de1 (split merge). Nothing pushed.

## My one check
- Module EditMode 361 of 361 (344 + 13 + 4 F21). Lint --since 2a80261: the old Inspector folder error only. Lab compile clean; Rally (6.3) compile clean on 7950a01 (not rerun at 11bc65b: F21 is Editor-only).
- Row 4 Play (keyboard only, menu wired by `OnboardingMenuPrefab.Wire`): first Down press picks Start Game Button, second picks Quit Game.
- Row 10 Editor: 100-state catalog, 20 saves: watcher 101 and page data 2 open objects, before and after.
- Stills in this folder: `still-settings-page-760.png` (the Lab's package settings), `still-100-states-clash.png` (100 states, F18 clash box, empty-slot Problems row), `still-add-pause-fix.png`.
- Sample 01 Play with real keys: Esc opens Pause; with Escape also bound to Back at run time, one Esc closes Settings only (F11 proven). See CHECKS b2-keys.

## Known gaps
- Not done by eye or mouse: pressing a Problems fix after removing a state, then Undo (row 6); pressing "Add Pause" (row 5); the F19 refusal message in the onboarding window; dragging a state on the 100-state page. Mouse presses are NOT POSSIBLE UNATTENDED. The tests cover the code paths.
- Row 9 Play: "no watchdog warning in the normal flow" was not looked at on its own (UNVERIFIED).
- Rally not recompiled at 11bc65b (Editor-only change).
- Lint: only the old 14-script `Editor/Inspector` folder is left (a later ticket). The provider was split at the orchestrator's request: Between scenes, Input and Debugger cards moved to `Editor/Settings/Cards/SettingsCards.cs` (a subfolder, because `Editor/Settings` already holds 8 scripts); the provider is now 364 lines.
- I did not count the 20 page rebuilds themselves, only that the open object counts stay the same.
- F17: the settings page still rebuilds on the next editor tick, not inside the click. F18: only `Assets/` copies count as a clash. F19 refuses at the ticked locked menu after Play may have been made; the rollback removes it.
- F28 and F29 stay OPEN.

## Decisions made without you
- F06: empty list = all off; non-empty with none usable = keep. One Problems row per state.
- F11: the toggle defers to the end of the input update.
- F16: append, as the ticket says.
- F17: the guard sits in the fix and the edit methods, not in the page, so every caller is safe.
- F18: ties broken by ordinal path; clash row is a warning with a "Show other asset" button, no auto-delete.
- F19: refuse (throw) instead of skipping the parent.
- F20: text stays in `WatchdogReading` but is null on normal frames.
- F21: the watcher lives on the page root, not in the page; the projectChanged rebuild stays (it also catches a changed settings asset) but is now cheap.
- Row 4: no prefab change made; the library `StartMenu.prefab` stays as is because the window adds the component.

## Repo and editor state
- Library `main` df54de1, not pushed. repo_status (git only) at the end: LIB `M .../Wayfinder/ORCH-STATE.md` (orchestrator's) and `?? Sessions/11b-B-input-settings/` (this folder; the orchestrator commits it). Lab: `M LocalPackages/AbstractPixelLibrary` (pointer), `M ProjectSettings/ProjectSettings.asset` (CRLF, not mine), owner prototype deletions, `?? Assets/GameManagement/` (owner's, hashes in CHECKS r-owner). Rally: clone on 7950a01 (detached), its modified files are the owner's.
- Lab `learn`: library pointer M, `ProjectSettings.asset` M (CRLF, not mine), owner prototype deletions, untracked `Assets/GameManagement*` (owner's). Hashes from batch 1 unchanged in meaning; not touched.
- Rally: library clone moved to 7950a01 (detached, gmr). Owner files byte-identical to the backup in `ActiveProjects/_gm-backups/rally-11bB/` (manifest.sha256 inside). `GameManagment.prefab` restored from the backup after the compile.
- Lab Play stopped, compiled, an unsaved temporary scene is open; temporary `Assets/ZZ_Stills` deleted; probes lived in the scratchpad only.

## Traps found
- Sample 01 binds Pause to Esc/Start and Back to Backspace/East/Select, so Esc closes Pause and Settings together there. Test F11 in Play by adding Escape to the Back action at run time.
- A merge or stash touches file times and Unity recompiles in Play: F09's "script reload" warning then empties the stack. Recompile and wait before a Play check.
- Unity does not run `OnEnable` in EditMode; fake key events do not fire `performed` in EditMode.
- After a script change wait for Runtime, Editor and Tests DLLs; a Rally recompile needs the Rally Editor focused (`focus_unity_project.ps1`).
- A new file is not imported while the Editor sits idle: run `unity command editor invoke_menu --path "Assets/Refresh"` and then wait_compile.
- A Graph Toolkit "Graph removed from project" dialog can block every `unity command`. I pressed Cancel (Discard was refused by the permission check and may hold the owner's work).
- `script run` cannot see internal types; reach them by reflection (Assembly.GetType) or call `EditorProbe` only from its own file.
