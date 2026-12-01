START-READ: 100k (above START_MAX 80k: big reads were the ticket's source files and the Lab status dump)

# A4 build notes (config through Preloaded Assets, label switches)

## Built
- Runtime finds the config through `SaveSystemConfigSource` (editor lookup, then loaded objects). No `Resources.Load` left in the save module. `SaveSystemConfigName` deleted.
- `SaveSystemConfigAssets` (editor): sets the lookup, keeps one config in Preloaded Assets (on editor idle and before a build), `MoveOutOfResources()` moves a Resources config to `Assets/Settings/SaveSystem` keeping the GUID.
- Shared helper `Core/Editor/PreloadedAssetsList` (WithOnly, AreSame). Scene system now uses it (one copy gone). Game Management has a similar method with different ordering: not changed.
- Create Config menu removed. `SaveSystemConfigCreator.CreateConfig()` (and the drawer button) makes the config in the default folder and preloads it.
- Preferences > Abstract Pixel > Save System: "Show save labels in the Hierarchy" (on), "Only show problems" (off), EditorPrefs. The badge cache applies them on read, so no re-work.
- Lab: config moved to `Assets/Settings/SaveSystem/SaveSystemConfig.asset`, GUID 8e91af49... unchanged, in Preloaded Assets.
- New asmdef references (Save rule 4): SaveSystem.Editor and SaveSystem.Tests now reference AbstractPixel.Core.Editor, for the shared preload helper.

## Commits
Library main 46bfc478.

## Checked
- Row 1 TEST PASS: SaveSystemConfigSourceTests; grep: no Resources.Load in SaveSystem.
- Row 2 TEST PASS: PreloadedAssetsListTests (4), SaveSystemConfigAssetsTests.EnsurePreloaded_*.
- Row 3 TEST PASS: SaveSystemConfigAssetsTests.MoveOutOfResources_* (GUID kept, preloaded).
- Row 4 PLAY partly: PlayMode suite 34/34 passed with the config in Assets/Settings/SaveSystem. Samples run by hand in Play with stills: UNVERIFIED.
- Row 5 LOOK: Preferences page stills at 480 and 1200 (stills/prefs-*.png); first still showed checkboxes clipped at 480 (label width 320), fixed to 210, rechecked. The Hierarchy obeying both switches on screen: UNVERIFIED (no scene with labels open). Logic covered by HierarchyLabelPreferencesTests (8 cases).
- EditMode 469/469 passed. Lint 0 on my changes. Compile clean (0 errors).

## Not checked
- Row 6 BUILD (exit checker): dev player build of the Lab, then Player.log must show NO line "[SaveSystem] No save system config was found" and a save must write a file. Steps: save_all; `unity command build run --options '["Development"]' --output-path <folder outside repo> --confirm`; run, press a sample save; read Player.log.
- Row 5 Hierarchy by eye: open a scene with a Savable Bridge, flip each switch in Preferences, expect labels vanish / only red remain.
- Sample EditMode tests (`AbstractPixel.SaveSystem.Samples.Tests`) not run.

## Surprises
- A project that only has a config in Resources: the Editor still finds it and now puts it in Preloaded Assets too (no error in the Editor). Only a player with no preloaded config gets the one message naming `MoveOutOfResources()`.
- There is no menu to create a config any more; until C3's page, use `SaveSystemConfigCreator.CreateConfig()` or the drawer button.
- Editor puts the config into Preloaded Assets by itself on load, which edits ProjectSettings.asset.
- `StartFromResources` renamed `StartFromConfig` (internal).

## Decided without you
- Message wording and the `MoveOutOfResources()` name (public, no arguments).
- Left Game Management's own preload method (different ordering, own tests).
- Docs pages under Documentation/ still mention the Create Config menu: left for the docs stage.
- Only-show-problems also hides the grey children dot.

## Warnings
Before/after in my files: 2 UAL0010/0013 static-event warnings in HierarchyLabelPreferences fixed with NoAutoStaticsCleanup (6.7 guard). Left: UAL warnings in 8 older test scripts (not my files). Lint finding left: SceneManagement/Editor/Settings has 20 scripts (old).

## Repo state
Library main 46bfc478 (not pushed; stage close pushes). Lab commit 62fc92a: only the config move (ProjectSettings.asset preload entry left uncommitted, mixed with other sessions edits; the Editor re-adds it on load).
