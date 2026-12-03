# Progress: 03-one-change-path

Start ctx 95k (above START_MAX 80k: tools and system prompt ~65k; my biggest reads: PIPELINE.md, SaveSession.cs, BaseSetting.cs).
Start commit: library cc40c583. Rally save version: v2 (RallyV1SaveConverter writes SaveFiles.Settings; no v1 calls left).

- [x] R1 SettingsActions API: Get<T>, Get(Type), Set<T>(object), AnySettingChanged, ResetToDefaults x2, WhenLoaded; GetSetting/GetValue/SetValue/ApplySetting removed. TEST pass. ctx 200k
- [x] R2 Set order (set, apply, rules, Changed+Any, save request); Rows call Set; no Row saves. TEST pass
- [x] R3 WhenLoaded now-or-once; new Play forgets listeners. TEST pass
- [x] R4 SettingsSaveDelay 1 s + quit (runner OnApplicationQuit). TEST pass (logic). PlayMode count test written, NOT RUN
- [x] R5 SettingsSaveAdapter.cs holds every save call (v2, no #if); toolbar goes through it. Built, compiles
- [x] R6 library main only; no version bump; no define
- [~] R0 code done (SettingsStartup, SettingsRegistrySource + Editor SettingsRegistryLookup, SettingsRunner, save started first via SaveStartup.EnsureStarted). Library + Rally callers moved. ctx 234k
- [ ] R7 PlayMode tests + Rally walk not run

## Handover (WRAP_AT reached at 234k+)

Done: all code above, Lab compile clean (0 errors, no new Settings warning), EditMode 31/31 pass.
Next row: finish R0 and R7.
1. Lab Editor closed during the first PlayMode run (cause unknown: the crash report found was Rally's). It was being
   reopened with `unity open .`. Run PlayMode tests: `unity command test run --mode playmode --filter AbstractPixel.Settings.PlayModeTests --filter-type Assembly --async-tests true --project-path .`
   (connection drops on Play enter; poll `test status`). If the Editor dies again, suspect SettingsStartup in PlayMode tests.
2. Remove the old Settings Manager object (script GUID 2a7d477988ee2bc479ae5a334d9de8b2, now a missing script) from
   Lab `Assets/SaveSystemLab/Settings/Settings Lab.unity` and Rally `ManagerBootScene.unity`, through the Editor. Then grep proves none left.
3. Rally (uncommitted, all mine): RunTimerUI.cs, StateAudioVolumeController.cs, DevBuildGpuProbeHeaviest.cs,
   DevBuildGpuProbePreset.cs moved to Get/Set; SettingsRegistry.asset got `saveId: aee16383-.../27e1748e-...`
   (the old bridge save ID, so players' converted saves keep loading); ProjectSettings.asset got ONE Preloaded Assets line
   (guid bb1fb79c...). Rally's submodule must point at this library commit, then compile Rally and run the Rally settings walk.
4. Lab: LabSettingsRegistry is the only Registry in Lab Assets, found by type in the Editor. Lab ProjectSettings is the owner's file: not touched.
Open findings: Rows' Set now uses the slider value every frame; check sliders still feel right (PLAY).
5. The Lab Editor did NOT come back: `unity open .` ran, but the Editor still had not answered after 10 min (no Pipeline instance found). Check that it is running first, and reopen it if not.
