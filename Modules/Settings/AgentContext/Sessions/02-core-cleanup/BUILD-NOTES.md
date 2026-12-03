# 02 Core cleanup: build notes (builder, part 1 of 2)

## Built
Rows 1-9. One face (`ISettingBackend`), optional hooks, defaults in constructors, Save Keys (`SettingSaveKey`),
resolution saved as "width x height", `SettingsCatalog` (duplicate and missing-Setting bugs), `IsAvailable`,
`OptionsSetting<TOption>`, typo folders and "Pannel" prefabs renamed with their GUIDs. Rows 10-11 not started.

## Commits
Library main 7d607eb6 (not pushed: ticket not closed).

## Checked
- 1-9 TEST: 17/17 pass, `Tests/EditMode` (ShippedSaveTests loads a copy of Rally's real SettingsProfile.json, sha256 164f4b8c...).
- Compile: Lab clean (0 errors, compilationFailed false) after `editor invoke_menu Assets/Refresh`.
- Lint: 1 error, pre-existing (CameraSensitivity folder 9 scripts); 2 warnings pre-existing.
- Grep: no `is BaseSetting<` in the module.

## Not checked
- UNVERIFIED: PlayMode `SettingsSaveTests` (the run printed nothing). Steps: stop Play mode, run the PlayMode command in PIPELINE.
- UNVERIFIED: tests were not run red first; they failed only by not compiling (missing API).
- Rows 10, 11, Rally compile, Rally settings walk, build walk: next builder (see PROGRESS.md Handover).
- Rumble and Rally Settings in the shipped save (CarVolume, RunTimer, ControllerVibration, AdaptiveTriggers): not in the test (other assemblies).

## Surprises
- A duplicate Setting in the Registry now always logs a warning (before: only with debug logs on).
- A missing Setting always logs an error, including Preset mappings that point at a Setting not in the Registry.
- The Settings Manager's "Show Debug Logs" box is gone.
- "Reset To Default" in the inspector no longer regenerates option lists; it only resets the value.
- Old inspector-only values that validate used to overwrite are kept as saved in the asset (VSync, frame rate, screen mode, texture lists were re-written on every validate before).
- Brightness's three "Exposure Bounds" fields are gone; MinValue/MaxValue hold the limits (Rally asset: same values, -2..2, 0).
- Motion blur clamp values are no longer forced into order on validate.
- Hooks renamed: OnApplySettingLogic -> Apply, OnBackendActiveStatusChanged -> OnAvailabilityChanged; event OnActiveStatusChanged -> AvailabilityChanged.
- New event `BoxedValueChanged` on every Setting (the Preset needs it to watch any Setting).

## Decided without you
- `OnInitialize` stays as a fifth optional hook (for runtime lists: resolution, monitors, Preset tiers).
- Category is given to each Setting from its Registry group when the Settings Manager starts.
- An unknown saved resolution keeps the current value.
- Prefab files with "Pannel" were renamed too (GUIDs kept).

## Repo state
Library main 7d607eb6. ` M Modules/Settings/AgentContext/Wayfinder/RUN-LOG.tsv` (orchestrator's, was modified at start) plus SaveSystem session `.meta` files (untracked before I started). Lab: unchanged by me.
