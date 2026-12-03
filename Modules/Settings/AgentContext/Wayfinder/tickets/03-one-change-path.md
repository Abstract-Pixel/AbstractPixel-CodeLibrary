# 03 The Settings Manager starts itself; one way to change a Setting; the manager saves; WhenLoaded; save v1 and v2

Type: implement      Blocked by: 02
Risk: big (start order, saving, two branches, a second project)
Models: builder claude-sonnet-5-5, high · checker claude-sonnet-5-5, high · hand-off claude-haiku-5-5, high
Budgets (tokens): builder 260000 ≤ BUILDER_CAP · checker 290000 ≤ CHECKER_CAP (1 session) · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve 100000
Estimate basis: a code start like the save system's, a small API, one adapter file, Rows switched to one call, a
package version bump, Rally on v1 with its boot scene and Preloaded Assets changed.
Usage guide: about 31% of a 5-hour window (3% is the Rally build walk).

## Read first

- `AC/DESIGN.md` sections 3 and 4, `AC/DECISIONS.md` Q8, Q9, Q18, Q23, Q27 to Q30.
- The patterns to copy: `LIB/Modules/SaveSystem/Runtime/Core/SaveStartup.cs` (starts in code before the first scene),
  `LIB/Modules/SceneManagement/Runtime/StartUp/SceneSystemSettingsSource.cs` (finds a settings asset through Preloaded
  Assets, with an Editor lookup), `LIB/Core/Runtime/CommonUtilities/StaticsResetter.cs`.
- `AC/Research/save-v1-v2.md` (the three save spots and the v1 and v2 calls).
- `Runtime/Public API/SettingsActions.cs`, `Runtime/Core/SettingsManager.cs`, `Runtime/UI/UIImplementations/AbstractSettingUI.cs`,
  `Editor/SettingDebugToolbarDrawer.cs`, `LIB/package.json`, the Settings asmdefs.
- `AC/PIPELINE.md`, "Branches".

## Must-haves

Tests first (EditMode where possible; PlayMode for the save timing and the start order).

0. **No singleton** (Q27 to Q30). `SettingsManager` is no longer a `PersistentSingleton` or any scene object. Code
   started before the first scene finds the Registry through Preloaded Assets (Editor: by type), builds every
   Setting, applies Defaults and reads the save. A hidden helper object made in code (kept across scenes) does the
   per-frame work. Settings makes sure the save system has started before reading (test for both start orders).
   Statics reset on Play mode start. Every `SettingsManager.Instance` caller (Graphics Preset, Dependency Rules,
   Rally) goes through `SettingsActions`. Lab (save v2): `HasLoaded` is true in the first scene's `Awake` (PlayMode
   test). Rally (save v1): `Get` before Loaded returns the Default with no error, and `WhenLoaded` fires once v1
   has read the file. No Registry in Preloaded Assets: one clear error naming the fix, and every call is safe.
   Rally: the Settings Manager object leaves `ManagerBootScene`; Rally's Registry goes into Rally's Preloaded Assets
   (change only that line of `ProjectSettings.asset`; the owner's-files hash check covers the rest).
1. `SettingsActions`: `Get<TSetting>()`, `Set<TSetting>(value)`, `AnySettingChanged`, `ResetToDefaults(category)`,
   `ResetToDefaults()`, `WhenLoaded(Action)`; `OnSettingsLoaded` and `HasLoaded` kept. `GetValue`, `SetValue` and
   `ApplySetting` are removed and every caller (library and Rally) moved to `Get` / `Set`.
2. `Set` does, in order: set, apply, re-check Dependency Rules, raise the Setting's `Changed` and `AnySettingChanged`,
   ask the manager to save. Rows call `Set`; no Row touches the save system.
3. `WhenLoaded` runs the callback at once when Loaded, otherwise exactly once on load. Statics reset on Play mode
   start (domain reload off).
4. The Settings Manager saves about 1 second after the last change and on quit. Dragging a slider for 3 seconds writes
   the file at most twice (test counts writes).
5. **One save adapter file** (`Runtime/Core/SettingsSaveAdapter.cs` or similar) holds every save-system call, with
   `#if ABSTRACTPIXEL_SAVE_V2`. The debug toolbar's file actions go through it.
6. On library `main` only: `package.json` version 2.0.0 and a versionDefine on `com.abstractpixel.library` (≥ 2.0.0)
   that sets `ABSTRACTPIXEL_SAVE_V2` in the Settings assemblies. `game-management-rework` stays 1.x. After the merge to
   `main`, the Settings folders are identical on both branches except `package.json`'s version (diff proves it).
7. Rally (v1) and the Lab (v2) both save and restore every Setting (PlayMode test in the Lab; the Rally walk in Rally).

## Done and verified

- **Rally build walk** (PIPELINE.md) passes, plus: no Settings Manager object in the player, Settings exist from the
  first scene, `WhenLoaded` fires once the save is read; a slider drag in the player writes the save file at most
  twice (file time stamps in the player's save folder).
- Tests pass in the Lab; lint clean; Lab and Rally compile clean.
- `git diff game-management-rework main -- Modules/Settings` shows no difference; `package.json` differs only in version.
- Rally settings walk passes; a slider drag in Rally writes the settings file at most twice (file time stamps).
- No `SettingsManager` component in any Lab or Rally scene or prefab (search proves it).

## Stale if

LIB/Modules/Settings/Runtime LIB/Modules/Settings/Editor LIB/package.json ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings ProjectRallyShift/ProjectSettings/ProjectSettings.asset

## From ticket NN

## From planning 2026-12-03

The owner says the save system migration is done: Rally now runs save system v2, like the Lab. Build only the v2 path.
Drop the save v1 adapter and the `game-management-rework` branch step for Settings; code goes on library `main`. Before
starting, the builder confirms Rally's save version in Rally's code and writes the result in BUILD-NOTES; if Rally is
still on v1, stop and report it instead of building v1 support.
