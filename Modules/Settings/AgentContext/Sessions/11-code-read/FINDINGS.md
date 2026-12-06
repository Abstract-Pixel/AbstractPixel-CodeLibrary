# 11 Code read: findings

Reader: Opus medium, 2026-12-07. Read only; no code, scene or asset changed. Library `main` in the Lab
(`Modules/Settings/`, runtime fully, editor by search) and Rally's `ProjectServices/Settings` (4 scripts).
All findings come from reading code. None was run; the checker reproduces the high ones.

Ranked by the owner's order: stability, then ease of use, then architecture. Paths are under `Modules/Settings/Runtime/`
unless they start with `Editor/`.

## Findings

| Id | File:line | Kind | Sev | Scenario (input or state → wrong result) | Smallest fix |
|---|---|---|---|---|---|
| C01 | `Implementations/GraphicsSetting/GraphicsPresetSetting/GraphicsPresetSetting.cs:118` | bug | high | Quality levels with their own URP assets. Player sets Render Scale 50% (or MSAA 4x), then picks Preset "Low". `SetQualityLevel` swaps the active URP asset; Render Scale and MSAA wrote into the old asset and are not in Low's mappings, so the screen uses Low's asset values while the Rows still say 50% / 4x. Same at start: `RestoreData` applies in Registry order, so a Preset listed after Render Scale wipes it. | After `SetQualityLevel`, re-apply every Setting that writes the URP asset (or all Settings), not only the tier-0 mappings (`ReapplyLiveSettings`). |
| C02 | `Core/SettingsManager.cs:117` (`RestoreData`) | bug | medium | One Setting's `Apply` throws while loading (a game's own Setting, or an out-of-range index in a custom Options Setting). The loop stops: later Settings keep their Defaults, `MarkLoaded` is skipped, and `FinishLoadingWithDefaults` then marks Loaded. The next save writes those Defaults over the player's saved values: saved data lost. | try/catch per Setting in the loop, log the Setting's name, carry on. |
| C03 | `BackEnd/BaseSetting.cs:286`, `BackEnd/DataTypes/FloatSliderSetting.cs`, `IntSliderSetting.cs`, `OptionsSetting.cs:22` | bug | medium | Corrupt or hand-edited save: `MasterVolumeSetting = 50`, `RenderScaleSetting = 9`, `TextureQualitySetting = 99`. Loaded as is, no clamp: render scale 9 is applied to URP (huge GPU cost), the slider shows out of range, a dropdown shows index 99. `Set<…>(value)` has the same gap. | Clamp in one place: `FloatSliderSetting`/`IntSliderSetting` override `TryReadSavedValue` and the store path to `Mathf.Clamp(Min, Max)`; `OptionsSetting` rejects an index outside `OptionValues` (keeps the Default). |
| C04 | `Implementations/DisplaySettings/UIScale/UIScaleSetting.cs:44`, `GameplaySettings/CameraShake/CameraShakeSetting.cs:46,52` | bug | medium | Developer switches UI Scale (or Camera Shake) off in the Registry after players saved 130%. `LoadFromSaveData` still reads 1.3, and the scene-load and camera-activated handlers call `ApplyToAll(CurrentValue)` directly, skipping the `IsEnabled`/`IsAvailable` check: every menu is scaled 130% and there is no Row to change it back. | Handlers call `ApplySettingLogic()` (which checks Enabled and Available) instead of `scalerSizes.ApplyToAll` / `listenerGains.ApplyToAll`. |
| C05 | `Implementations/GraphicsSetting/Upscaler/UrpUpscaler.cs:68`, `UrpAssetGuard/UrpAssetSnapshot.cs` | bug | medium | Unity 6.3 (Rally), Editor: pick FSR 1 or STP in Play. `Use` writes `upscalingFilter` into the project's URP asset; the snapshot does not record `upscalingFilter`, so the asset stays changed after Play (git churn, the project's own upscaler changed). | Add `upscalingFilter` to `UrpAssetSnapshot.Record`/`Restore`. |
| C06 | `GraphicsPresetSetting.cs:118,262` (`SetQualityLevel`) | bug | medium (guess) | Editor Play: picking a Preset calls `QualitySettings.SetQualityLevel`; the Editor keeps that level after Play and writes it into `ProjectSettings/QualitySettings.asset` (the Lab's git status shows this file changed). Not proven to come from this line. | Record `QualitySettings.GetQualityLevel()` in `UrpAssetPlayModeGuard` at Play start and set it back on `EnteredEditMode`. Checker: confirm first. |
| C07 | `PictureVolume/LocalVolumeOffsets.cs:30`, `SettingsVolume.cs:110` | bug | medium | A local Volume that is switched off when the scene loads (a tunnel turned on by a trigger) is skipped by `Rebuild`, because `GetVolumes` and the `isActiveAndEnabled` check only see active ones. When it turns on later it has no twin: Brightness has no effect inside it. Local Volumes spawned after load have the same gap. | In `Rebuild`, also take inactive local Volumes of loaded scenes (`LoadedSceneObjects.CollectAll<Volume>()`); `FollowLocalVolumes` already copies enabled and weight. |
| C08 | `UI/UIImplementations/AbstractSettingUI.cs:51` | bug | medium | A Row whose Target Setting is empty (new Row added by hand, or its class deleted: `PolymorphicType` gives `TBaseType == null`). `SettingsActions.Get(null)` reaches `Dictionary.TryGetValue(null)` in `SettingsCatalog.Find` → `ArgumentNullException` in `Start`; the Row is left half-built with no message saying which Row. | In `BindToBackendSetting`: if `targetSetting == null || targetSetting.TBaseType == null`, log "Row '<path>' has no Target Setting" and hide it. Also null-guard `SettingsActions.Get(Type)`. |
| C09 | `Core/SettingsManager.cs:62` (`ResetToDefaults`) | bug | medium (guess) | Reset to Defaults on the Graphics tab: each Setting is `Set` in Registry order. Preset reset pushes its tier, then each child is reset to its own Default, which may not match that tier, so the Preset flips to Custom (and `SetQualityLevel` runs again, C01). Each `Set` also re-checks every rule and saves: n² rule checks. | Store every Default first without events, then apply once, re-check rules once, raise Changed per Setting, save once. |
| C10 | `PictureVolume/SettingsVolume.cs:126`, `SceneVolumes.cs:29` | faster | medium | Every frame (and per render context, so the Scene view too): `VolumeManager.GetVolumes(~0)` builds a new array and `GlobalExposureSources` a new `List`. Garbage every frame on Steam Deck, against the project rule. | Keep one `List<Volume>`/`List<ExposureSource>` and refill it; only re-read the Volume list on scene load or when a Volume count changes. |
| C11 | `Implementations/DisplaySettings/ResolutionSetting.cs:80` | bug | low (guess) | Old save holds a list position (int). The list is now built from the end of `Screen.resolutions` and de-duplicated, so the old position likely points at another size. The player's resolution changes once after the update. | Read an old int only when it is inside the list, and prefer the Default (no change) — or drop the old-int path if no shipped save used it. Checker: confirm against Rally's backed-up save. |
| C12 | `BackEnd/BaseSetting.cs:24` (`[field: SerializeField] CurrentValue`) | bug | low | `CurrentValue` is serialized on Settings that live in the Registry asset, so values from Play mode are written into the Registry and show up in git (`LabSettingsRegistry.asset` is changed in the Lab now). Behaviour is fine: `Initialize` resets it. | Mark `CurrentValue` not serialized (keep a read-only view on the Settings Page), or reset it on `EnteredEditMode`. |
| C13 | `HardwareAntiAliasingSetting.cs` `OnAvailabilityChanged`, `RenderScaleSetting.cs` `OnAvailabilityChanged` | bug | low | A Setting switched off in the Registry still writes the URP asset when its rule turns it back on (`Apply()` / `WriteRenderScale` without the Enabled check). | Call `ApplySettingLogic()` from `OnAvailabilityChanged`, which checks Enabled. |
| C14 | `GraphicsPresetSetting.cs:20,101` (`isSilentlyUpdatingPresetUI`) | simpler | low | The flag guards `Apply`, but the only code that sets it calls `SetValue`, which never calls `Apply`. The flag never changes anything. | Delete the field and its two uses (lines 20, 101-104, 255, 270). |
| C15 | `GraphicsPresetSetting.cs:278-340` (`DominantBaselineTier`, `ReapplyLiveSettings`) | simpler | medium | Custom picks a Unity quality level by averaging dropdown indexes of different Settings (MSAA index 3 = 8x, Texture index 3 = Eighth: opposite meanings), and only reads tier 0's mappings. A novice cannot predict which level Custom uses. | Custom keeps the current Unity quality level (no `SetQualityLevel`), so both methods go (about 60 lines). Fixes C01's Custom half too. |
| C16 | `GraphicsPresetSetting.cs` (399 lines) | simpler | low | At the 400-line limit, with three jobs: tiers from quality levels, push down, match up. | Split "match children to a tier" (`MatchingTierIndex`, `TierMatchesChildren`) into its own file. |
| C17 | `Implementations/**/VSyncSetting.cs:33`, `FrameRateLimitSetting.cs`, `ScreenModeSetting.cs`, `TextureQualitySetting.cs`, `HardwareAntiAliasingSetting.cs`, `DisplayOutputSetting.cs`, `GraphicsPresetSetting.cs:106` | simpler | low | Seven copies of `OptionValues != null && CurrentValue >= 0 && CurrentValue < OptionValues.Length`, though `HasSelectedOption` exists. | Use `if (HasSelectedOption == false) { return; }` and `SelectedOption` (the DESIGN.md VSync example shape). With C03 clamping, most can go. |
| C18 | `Core/SettingsManager.cs:22` and `Core/SettingsStartup.cs:117` | simpler | low | `SettingsStartup.Current` is set in two places (the manager's constructor and `StartWith`). A reader must work out why. | Keep one: set it in `StartWith` before `catalog.InitializeAll()` by splitting construction from `InitializeAll`. |
| C19 | `UI/UIImplementations/FloatSettingUISlider.cs:15`, `AbstractSettingUI.cs:24`, `DropdownSettingUI.cs:20` | simpler | low | Readability: `DISPLAY_TEXT_PREFIX` is a suffix ("%") and named like a constant; `liveBindedSetting`; stale `// FIX:` comment; `// ====` banners. | Rename to `valueSuffix` (`FormerlySerializedAs`), `boundSetting`; drop the FIX comment and banners. |
| C20 | `Implementations/AudioSettings/AudioVolumeSetting.cs:55` | simpler | low | Comment says "Unity overwrites it with the values saved in the asset", while DESIGN.md says Defaults live in the constructor. A novice does not know which one wins. | Say in one line that inspector values in the Registry win, and why (designers tune volumes). Same note in the README's "Make your own Setting". |
| C21 | `UI/RowBackground/SettingRowBackground.cs:41` | faster | low | Every Row runs `Update` every frame, even when the menu is closed but the object active, picking and writing a colour. 20 Rows = 20 writes per frame. | Change colour from `OnPointerEnter/Exit`, `OnSelect/OnDeselect` instead of `Update`. |
| C22 | `Implementations/GameplaySettings/CameraShake/CameraShakeSetting.cs:52` | faster | low | Every Cinemachine camera activation (every blend in Rally) searches all loaded scenes for Impulse Listeners. | Apply only to the activated camera's listeners. |
| C23 | `Implementations/DisplaySettings/UIScale/CanvasScalerSizes.cs:41` | faster | low | When UI Scale is not 100%, `FindObjectsByType` allocates an array 4 times a second for the whole game; `skippedScalers` keeps destroyed canvases until the next scene load. | Search only on `sceneLoaded` and from a small `OnEnable` hook on spawned canvases, or accept and note it. |
| C24 | `AgentContext/DESIGN.md` §4 | simpler | low | DESIGN says one save adapter with an `#if ABSTRACTPIXEL_SAVE_V2` v1 half. The code has v2 only, and Rally's library now has `SaveStartup` too, so the v1 half is not needed. Docs disagree with code. | Update DESIGN §4 (and the README if it mentions v1). |

## PIPELINE edge-case table

| Area / case | Result |
|---|---|
| Saved data: no save file | No problem found, because `SettingsStartup.Start` calls `FinishLoadingWithDefaults` when nothing was restored; Resolution, Screen Mode and Monitor skip their Default on purpose. |
| Saved data: old save from before the plan | C11 (resolution list position). Keys are class names as before, so other values load. |
| Saved data: a renamed setting | No problem found, because `KeysToRead` reads `[SettingSaveKey]` old names and `SaveToSaveData` removes them after converting. |
| Saved data: a removed setting | No problem found, because its key is never read; it stays in the file (harmless, it is not cleaned up). |
| Saved data: corrupt value (out of range, wrong type) | Out of range: C03. Wrong type: no problem found, because `TryReadSavedValue` refuses it and the Default stays. A throwing Setting: C02. |
| Registry: empty | No problem found, because the catalog is empty and `FinishLoadingWithDefaults` marks Loaded; Rows hide with one error each. |
| Registry: duplicate setting | No problem found, because `SettingsCatalog.Add` warns once and keeps the first copy. |
| Registry: missing type (class deleted) | `SerializeReference` gives a null entry, skipped by `Add`. The Row for it: C08. |
| Registry: setting from another assembly (Rally's `CarVolumeSetting`) | No problem found, because lookup is by `Type`; save key is the class name (two classes with one name in different namespaces would share a key: not the case today). |
| Packages: no BroAudio / no Cinemachine | No problem found, because both are behind versionDefines and report once through `MissingPackageReport`. |
| Packages: URP present | No problem found, because URP is required by the asmdef; non-URP pipeline casts give null and are skipped. |
| Scenes: no Volume | No problem found, because the Settings Volume is global and made in code. |
| Scenes: local Volume | C07 (inactive at load). Active ones get a twin. |
| Scenes: two global Volumes | No problem found, because `LevelExposure.Resolve` weighs by priority and weight; cost per frame is C10. |
| Scenes: domain reload off, second Play | No problem found, because statics reset at `SubsystemRegistration` (`SettingsStartup`, `SettingsActions.ForgetListeners`, `SettingsVolume`, `LocalVolumeOffsets`, URP guard). Registry Setting objects are reused, and `Initialize` resets value and availability. Side effect: C12. |
| Input: mouse, keyboard, gamepad on every Row type | Not checked by reading (needs Play). Code paths: Rows all go through `SettingsActions.Set`; nothing found. |
| Versions: 6.3 / 6.7 / 7 | 6.3: C05. 6.7 and 7: upscaler and statics guards are in place; nothing found. |
| Editor widths, Editor stills, Settings Page look | Not a code-reading row: left to the checker's stills. |

## Things DESIGN.md said would go

- **Type switches:** gone from runtime save and Preset (they use `ISettingBackend`). Left on purpose in the editor:
  `Editor/Menu/RowFiller.cs:93` and `Editor/SettingsPage/List/Row/SettingRowText.cs:17`, `Opened/ValueFoldout.cs:27`
  pick a Row or field by Setting kind. Fine: three small `is` checks, one per tool.
- **Scene-object lists in Settings:** none found. `CanvasScalerSizes` and `ImpulseListenerGains` keep caches of
  designed values, not lists the developer fills.
- **Forced overrides / `isDefaultValuesPreGenerated`:** gone.
- **A second change path:** none for game code. The Preset uses `TrySetFromBoxed` for its children (internal push-down),
  which skips the per-child rule check until the Preset's own `Set` re-checks: acceptable.
- **`SettingsManager.Instance`:** none in the library or Rally's Settings folder.
- **Files near 400 lines:** `GraphicsPresetSetting.cs` 399 (C16), `TabController.cs` 313, `BaseSetting.cs` 311.
- **Names against the glossary:** `AbstractSettingUI` and `*SettingUI*` are the glossary's **Row**; `BackEnd/` and
  `ISettingBackend` are fine. `SettingsDTO` / `dataTransferObject` is not a glossary word; "Settings save data" would read
  better (rename needs `MovedFrom`; low, not in the table).

## Rally's Settings folder

`CarVolumeSetting` (16 lines) and `CarAudioChannel` are fine. `SettingsRowSelectionHighlight` (227 lines) has its own
`Update` per Row, same cost as C21; it is game code and out of this ticket's fix scope.
