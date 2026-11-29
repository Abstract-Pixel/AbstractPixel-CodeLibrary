# Settings module: analysis (2026-11-29)

What is weak today and why it matters. The fixes are in [DESIGN.md](DESIGN.md); the owner's choices are in
[DECISIONS.md](DECISIONS.md). Paths are under `LIB/Modules/Settings/Runtime/` unless stated. Words follow the
[glossary](../GLOSSARY.md).

The shape is good and stays: a Registry asset holding plain-class Settings, one Settings Manager, uGUI Rows bound to a
Setting, Dependency Rules, a Preset. The problems are in the details: copied code, forced boilerplate, hidden bugs, and
setup that needs too many hand steps.

## 1. Code quality

### Bugs found while reading

1. **One duplicate stops every later Setting from loading.** `Core/SettingsManager .cs:83-84`: on a duplicate, `if (!ShowDebugLogs) return;` leaves the whole loop, so every Setting after the duplicate is never initialised or found. With logs off (the normal case) this is silent.
2. **Missing Settings fail silently.** `SettingsManager .cs:95` returns `null` with no message when logs are off. A Row or Applier then does nothing and nobody knows why.
3. **Rows write the save file on every slider tick.** `UI/UIImplementations/AbstractSettingUI.cs:115-124` calls `SaveActions` from `PushValueToBackend`. Dragging a slider writes the file every frame (Steam Deck cost; a crash mid-write risks the file).
4. **The game's Registry lives inside the library.** `Modules/Settings/SettingsRegistry.asset` holds Rally's own classes (`CarVolumeSetting`, `RunTimerSetting`, from Rally's `Assembly-CSharp`). In the Lab those are missing types; saving the asset there can drop them.
5. **The resolution is saved as a list position.** `Implementations/DisplaySettinga/ResolutionSetting.cs`: the value is an index into this monitor's list. A different monitor (or a new driver) turns "1920x1080" into whatever is at that position.
6. **A dead script reference.** Rally's `Settings/IndividualPrefabs/UiDropdownSetting.prefab` points at `IntSettingUI`, which no longer exists.
7. **Possible project-asset writes in Play mode (unproven).** Shadow, MSAA, render scale and lighting Settings write straight into the active URP asset (`ShadowQualitySetting.cs:80`, `RenderScaleSetting.cs:37`). In the Editor those are project assets; the change may stay after Play. A ticket checks it.
8. **Race conditions from the scene singleton** (owner, round 3). `SettingsManager` is a `PersistentSingleton` in the boot scene: it builds its list in `Awake` and applies Defaults in `Start`. A script that asks earlier gets nothing ("not initialized"), and one that reads before the save is restored gets Defaults ("not loaded"). Save v2 and the scene system already start in code before the first scene; Settings does not.

### Copied code (the main reason the module feels long)

- **The same "list of scene objects" code six times.** Brightness, motion blur, FOV, software anti-aliasing, terrain and camera sensitivity each keep their own register/unregister lists and prune destroyed entries (`BrightnessSetting.cs:32-147` keeps three parallel lists). Appliers exist only to add themselves to these lists.
- **The same type switch (int, float, bool, string) in seven places.** `BaseSetting.cs:150-213` (save and load), `GraphicsPresetSetting.cs` four times (push, subscribe, compare, average), `SettingsDescriptionBroadcaster.cs:15-22`. The cause: the non-generic `ISettingBackend` does not expose a Setting's metadata or value, so every caller casts to each generic type.
- **Two "options" base classes.** `StringOptionsSetting` repeats `BaseOptionsSetting`'s fields.
- **Seven nearly identical appliers and Row base classes.** Each Applier repeats bind, unbind and "wait for load" (`SettingAppliers/AbstractSettingApplier.cs`).

### Boilerplate every Setting is forced to write

- `OnInitialize`, `OnApplySettingLogic` and `OnValidateInEditor` are abstract (`BaseSetting.cs:50, 69, 229`). Rally's `RunTimerSetting` is 21 lines, three of them empty methods.
- Defaults are generated in code by `ConfigureSliderLimits` / `GenerateDefaultOptions`, then re-written on validate through a hidden `isDefaultValuesPreGenerated` flag (`BaseSetting.cs:41-42, 223-247`). Brightness keeps its limits twice (`minimumPostExposure` and `MinValue`). FOV's `OnInitialize` resets limits whenever any of them is 0 (`FOVSetting.cs:94-99`). A reader cannot tell which value wins: the inspector's or the code's.

### Hard to read

- Folder and file typos: `DisplaySettinga`, `DescriptionPannel`, `BaseSettingPannel`, a space in `SettingsManager .cs`.
- `IsEnabled` and `IsActive` sit side by side with no explanation (now: Enabled and **Available**).
- A stray line break inside `ReevaluateAllDependencies` (`SettingsManager .cs:111-115`); "CRITICAL FIX" and "EDGE CASE FIX" comments that describe history, not why.
- The applier's `HandleValueChanged` is commented out (`AbstractSettingApplier.cs:76`), so who applies a change is not obvious.
- `GraphicsPresetSetting` (392 lines) averages child option indexes to pick a Unity quality level for Custom: clever, undocumented, and wrong when option lists differ in length.

### Hard to test

One PlayMode test exists (`Tests/PlayMode/SettingsSaveTests.cs`). There is no EditMode test assembly, so none of the bugs above would have been caught.

### Tied to optional packages

`AbstractPixel.Settings.asmdef` requires URP **and** Cinemachine **and** BroAudio (`defineConstraints`). A project
without any one of them loses the whole module, including Display and Gameplay Settings that need none of them.

## 2. Public API

- Reading needs two type arguments: `SettingsActions.GetValue<FOVSetting, float>()`.
- `SettingsActions.SetValue` sets and re-checks rules but does **not** apply or save, while a Row's change does all four. Two paths, two behaviours.
- No "any Setting changed" event, no reset, and `OnSettingsLoaded` is not sticky (a late listener misses it and must check `HasLoaded` itself).

## 3. Missing features (only what players use)

From the research ([Research/settings-research.md](Research/settings-research.md)) and the owner's answers:

| Missing | Why it matters |
|---|---|
| Upscaler (FSR 1 and STP on 6.3; DLSS 4 and FSR 2/3/4 on 6.7+) | Render scale today does nothing useful without one. 6.7 adds DLSS and FSR to URP for the first time. |
| Reset to Defaults per Category | Players expect it on every tab. |
| Camera Shake strength | An Xbox accessibility guideline (motion sickness); a racing game shakes a lot. |
| UI Scale | Steam Deck Verified recommends adjustable text size. |
| FPS counter | Players without the NVIDIA overlay have no way to see it. |

Not added: the 15-second display confirm (owner), HDR, mono audio, separate film grain / bloom / vignette toggles.

## 4. User experience (developer and designer)

- **Per-level post-processing setup.** Rally has 14 `BrightnessSettingApplier` and 13 `MotionBlurSettingApplier` components across its level scenes, each with the Setting picked again from a dropdown, although the class name already says which Setting. Motion blur silently does nothing in a level whose volume has no Motion Blur override (`SettingsOverlayVolume.cs:21-24`).
- **One drawer with 30 Settings.** The Registry inspector is a polymorphic list of 31 entries in 5 groups (`SettingsRegistry.asset`, 2,727 lines). Finding one Setting means scrolling; the Preset's mappings are a nested list of structs with four value fields each (`SettingOverrideMapping.cs`), of which only one is used.
- **Duplicates are possible** and break loading (bug 1).

## 5. Onboarding and workflow

Setting up a new game today (counted from the Rally setup):

1. Find the library's Registry (or make one from the Create menu).
2. Add each Setting by hand from a type dropdown, in the right group.
3. Configure the Preset's mappings by hand.
4. Put a `SettingsManager` in the boot scene and drag the Registry in.
5. Make sure a `SavableBridge`/save setup exists for the settings file.
6. Copy the library's menu and row prefabs by hand (Rally did, then restyled them).
7. For every Row, pick its Setting from a dropdown.
8. Set up tabs, the description panel, controller navigation.
9. For every level: add a brightness and a motion blur Applier to the level's volume and pick their Settings again.
10. For every camera: add FOV, anti-aliasing and camera-axis Appliers and pick their Settings.
11. For every Terrain: add a Terrain Applier.
12. Write a class for each custom Setting, including empty methods.

Steps 1-3, 6-7 and 9-11 are the pain. Game management's onboarding step 4 ("include a Settings screen") copies a
placeholder `Settings Menu.prefab` from game management with no Rows in it.

## 6. Lessons from the Scene and Game Management plans

What paid off, and what cost more than it gave. This plan copies the first list and avoids the second.

| Kept (necessary) | Avoided (cost more than it gave) |
|---|---|
| Tests first; a lint script; a known-failures rule | 30+ tickets after repeated re-splits; a budget plan spent 127% of 77% |
| Builder and checker in separate sessions | A route kept in several files (PLAN-OVERVIEW, map, hand-offs, budget plan) that drifted |
| Rally as the real-game check | Three debug tools (overlay, window, watchdog) for one module |
| Look approved before building UI | A docs engine inside one module that another module could not reuse |
| One map that alone picks the next ticket | Ten samples, each with its own test assembly, for the Scene module |
| Hand-offs that report, never order | "Run scope" lines and gates written into state files, which blocked mode switches |
