# 11 Code read: checker report

Checker: Sonnet high, 2026-12-07. No runtime code was changed. One new test file was added:
`Tests/EditMode/Ticket11KnownBugTests.cs` (7 tests, all `[Explicit]`, category `Ticket13`: ticket 13 makes them pass and removes the mark).
Run them with: `unity command test run --filter Ticket11KnownBugTests --include-explicit true --mode editor`.
Play steps ran in the Lab Editor (Unity 7) and the GmStrangerTest Editor (it has 2 quality levels with different URP assets on Standalone). Probe scripts: `AgentScripts/Check11*.cs` (Lab folder, not committed).

| Id | Verdict | Evidence |
|---|---|---|
| C01 | **NOT REAL** as written (only real if a tier leaves out a URP-writing Setting) | GmStrangerTest Play: levels PC and Ultra use different URP assets. Ultra preset → Render Scale 0.7 → pick PC preset: asset scale 0.5 and the Setting says 0.5 (they agree). MSAA: Ultra, AA index 3 (asset 8x), pick PC: asset 1x, Setting index 0 (agree). Reason: tier 0 maps Render Scale, MSAA, Shadows, Lighting, Texture and others, so a preset push rewrites them after `SetQualityLevel`. The Lab has only one Standalone level (Mobile is excluded), so it cannot show the swap at all. Not tried: a Registry whose tiers leave out a URP-writing Setting (BLOCKED: no such Registry exists here). Ticket 13: keep as a hardening idea, not a high bug. |
| C02 | **REAL** | Test `C02_ThrowingSettingDoesNotStopTheRestOfTheLoad` fails now: `RestoreData` throws `InvalidOperationException` from the first Setting's `Apply`, so the later Setting and `MarkLoaded` never run. |
| C03 | **REAL** | Tests `C03_SavedSliderValueAboveMaxIsClamped` (saved 50, max 1: loads 50) and `C03_SavedOptionIndexPastTheListFallsBackToDefault` (saved 99: `HasSelectedOption` false) fail now. |
| C04 | **REAL** | Test `C04_DisabledUiScaleDoesNotScaleCanvasesOnSceneLoad` fails now: UI Scale switched off, saved 1.3, scene-load handler changes a 1920 wide canvas to 1476.9. |
| C05 | **REAL by code, not run** | `UrpUpscaler.Use` (Unity 6.3 branch, `#else`) writes `upscalingFilter`; `UrpAssetSnapshot` records and restores 7 fields and not `upscalingFilter` (read in full). BLOCKED for a Play step: it needs Unity 6.3, and Rally's Editor is not one of mine; the Lab and GmStrangerTest are Unity 7, which uses `SetUpscaler`. |
| C06 | **NOT REAL** | Lab: level 1 before Play, in Play the Preset set level 0, after Stop level 1 again. The Lab `QualitySettings.asset` git change is line endings only (`git diff --ignore-cr-at-eol` is empty). |
| C07 | **REAL** | Play (Lab): one inactive and one active local Volume with an Exposure override, then the scene-load read: 1 twin (the active one). After the inactive one turns on, with no rebuild: still 1 twin (2 is right). Control with both active: 2 twins. |
| C08 | **REAL** | Test `C08_GetWithNullTypeReturnsNull` fails now: `SettingsActions.Get(null)` throws `ArgumentNullException` from `SettingsCatalog.Find`. The Row path (`AbstractSettingUI.Start`) was not driven (BLOCKED: building a Row with an empty Target Setting by hand was not done); it calls the same `Get`. |
| C09 | **REAL** (cost half) | Test `C09_ResetToDefaultsAsksForOneSave` fails now: three Settings reset, three save requests (and one rule pass each). The "Preset flips to Custom" half was not seen (UNSURE). |
| C10 | **REAL, small** | Play (Lab): `HandleBeforeRendering` allocates about 120 bytes per call (100 calls measured, includes a little reflection cost). It runs per frame and per render context. |
| C15 | **REAL** | GmStrangerTest Play: Low preset has Texture "Eighth" (index 3, the worst). Setting only Texture: Unity level stays 0. Then AA "8x" (index 3): Preset becomes Custom and the Unity level jumps to 1 (Ultra asset). Index 3 counts as "high" for both, though Eighth textures are the lowest quality. A newcomer cannot predict this. |

## Spot-checks of low findings

- **C12 NOT REAL (Play half):** `CurrentValue` is serialized (27 `<CurrentValue>` fields in `LabSettingsRegistry.asset`). But in GmStrangerTest, Render Scale was 0.5 in Play and the Registry file still says 1 after Stop, and its folder shows no change from Play. The Lab Registry's git change is an older migration (`saveId`, `isDefaultValuesPreGenerated`), not Play values. Ticket 13 can drop this finding or only note the serialized field.
- **C14 REAL:** `isSilentlyUpdatingPresetUI` is set at lines 266/283 and read only at line 105 (`Apply`); `BaseSetting.SetValue` (the only call between) never calls `Apply`. The flag has no effect.

## Notes for ticket 13

- C01 should be demoted. C06 and C12 (Play half) should be dropped.
- GmStrangerTest shows git changes after my Play runs (`Assets/Settings/PC_RPAsset.asset`, `ProjectSettings/QualitySettings.asset` and others). I did not check which came from me; the orchestrator should review them before any commit there.
- Everything else not listed (C11, C13, C16 to C24) was not checked: only two lows were asked for.
