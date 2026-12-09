# 27: Move the test projects to Unity 6.7 LTS

Steps 1 to 4 of `NEXT-6.7-LTS.md`. Editor: Unity 6.7 LTS `6000.7.0f1` (Windows, IL2CPP). Rules as ticket 26: Unity-only stills,
commit by path, no push. Stills: `27-stills/`. Helper scripts (not library code): `AgentScripts/E27/` in the Lab.

## PASS / FAIL

| # | What | Result | Proof |
|---|---|---|---|
| 1 | Install 6.7 LTS with the same modules as the beta | **PASS** | `unity install 6000.7.0f1 -m windows-il2cpp` |
| 2 | Move `SettingsStrangerTest`, `GmStrangerTest` (and the wipe copy) from the 6.7 beta | **PASS** | Both open on `6000.7.0f1`, 0 compile errors, 0 console errors on open. Rally Shift is on 6.3 and was not touched. |
| 3 | Zero new warnings | **PARTLY** | Fixed in library code: statics cleanup attribute on 3 Save System test classes, loaded-assemblies helper, `Dictionary` field attribute. **Not fixed: UAC0009** ("DEVELOPMENT_BUILD is deprecated", 7 places in Game Management: `GameStateDriver.cs` x5, `GameWatchdog.cs`, `UnityWatchdogWorld.cs`). The replacement symbol changes when the debug tools exist in a player, so it needs a Development Build to prove. Also left: CS0414 in a Settings sample and BroAudio's own warnings (third party, were there on the beta). |
| 4 | Upscalers (first): each option listed only when supported, switches with no errors, changes the picture | **PASS** | List on this GPU: Off, FSR 1, STP, FSR 2, FSR 3, DLSS 4. Unity logs "FSR4 is not available on this device" and FSR 4 is not listed. `s50-*.png` (one still each, render scale 50%), `sheet-s50.png`. |
| 5 | Upscaler with render scale, hardware AA (MSAA) and software AA | **PASS** | `s50-msaa4x-*.png`, `saa-*.png` (SMAA, TAA). Temporal upscalers (STP, FSR 2/3, DLSS) need Post Processing on the camera; the Settings scene setup adds it. |
| 6 | Every other Setting does its job in Play (probe: set the value, read what Unity did) | **PASS, 3 need a build** | Works: Graphics Preset, Lighting, Shadow, Texture, Render Scale, Motion Blur (Settings Volume), Brightness (exposure follows after one frame), FOV, UI Scale, VSync, FPS Counter, Frame Rate (see note 1). **Needs a build:** Screen Resolution, Screen Mode, Monitor Display Output (the Editor Game view cannot change them). Read by game code, not by the scene: sensitivities, invert, camera shake, volumes (see note 2). Terrain Quality needs a Terrain in the scene. |
| 7 | Settings setup and scene setup from a wiped copy | **PASS** | Second clean run: 0 errors (`SettingsStrangerTest-27-wipe`, product name `SettingsWipe27`). |
| 8 | Menu at 1280x800, 1920x1080, 1280x720, 2560x1080, all five tabs | **PASS** | `menu-<size>-<Tab>.png`, `sheet-menu-<size>.png`. Controls shows its empty spot by design. |
| 9 | Game Management: sample 01 in Play (menus, Pause, Esc, Backspace, gamepad) with no errors | **PASS** | `MinimalGameFlowTests` (PlayMode, queued keyboard and gamepad events) passes and matches `Parity/baseline.json`. GM PlayMode tests 3/3. Console 0 errors. |
| 10 | GM setup window title at the smallest width | **PASS** | `.gm-page-header` now wraps (`Onboarding.uss`). `gm-page4-small-after.png` (460x360): "How to set up each menu" on two lines, nothing cut. Before: `26-stills/72-gm-page4-small.png`. |
| 11 | Library EditMode tests | **PARTLY** | See the test table below. Settings, Onboarding and Save System pass. Game Management has 4 known failures and the scene-system sample guard has 11 (both older than LTS). |
| 12 | Settings PlayMode tests (original project, with BroAudio) | **PASS** | 16 of 16. |
| 13 | "Mismatched state in DefaultScenario" note | **PASS (removed)** | Not seen in any Play session or test run on LTS (3 projects). Section removed from `guide/troubleshooting.md`. |
| 14 | Both stranger-test clones fast-forwarded to the library's latest commit (`git log -1` in each shows the same hash as the library) | **PASS** | `SettingsStrangerTest` and `GmStrangerTest` |
| 15 | Throwaway wipe copy deleted | **PASS** | `SettingsStrangerTest-27-wipe` removed |
| 16 | Uninstall the 6.7 beta Editor (`6000.7.0b11`) | **NOT DONE: needs an administrator** | `unity uninstall 6000.7.0b11 -y` stops: `C:\Program Files\Unity\Hub\Editor\6000.7.0b11` holds files this user cannot delete. Nothing was removed. Run it once in an administrator terminal. Only `SettingsStrangerTest-C24-check` and `SettingsStrangerTest-G58-run` (copies) still say beta. |

### Test table (EditMode, on 6.7 LTS)

| Assembly | Result |
|---|---|
| `AbstractPixel.Settings.Tests` | PASS |
| `AbstractPixel.EditorModules.Onboarding.Tests.Editor` | PASS |
| `AbstractPixel.SaveSystem.Tests` | PASS |
| `AbstractPixel.GameManagement.Tests` | 4 of 606 fail in the wipe copy, 5 in `GmStrangerTest`. Same tests as the ticket 23 audit and ticket 24 list (they read a project's own GM assets): `OnboardingBuilderTests.CopiedMenus_KeepTheLibraryNamesAndPointAtTheirState` ("Settings Menu.prefab was not copied"), `UseMyOwn_WithAnInactiveRoot_SaysTheReactorCannotRun`, `UseMyOwn_WithAPrefabThatAlreadyHasAReactor_LeavesItAsItIs` (count 2, expected 1), `OnboardingMenuButtonTests.SettingsMenu_BackLeavesSettings` (menu prefab null), and in `GmStrangerTest` also `Find_PrefersTheProjectsSettingsOverAPackageSample`. Not caused by LTS and not touched here. |
| Scene system sample tests (`Sample04StartUpRuleTests` 1, `Sample10LaunchSceneTests` 2) | 3 fail in both test projects: "the project has scene system settings" is null, the launch scene group is `DoNothing`, and in the wipe copy Timeline is missing ("PlayableAsset type mismatch"). They read a project's own scene system settings and groups, which these test projects do not have (the Lab does). **Not proven on LTS**: the Lab is on the Unity 7 alpha and was not opened. Rest of the scene system, transitions, core and docs groups: 1254 passed, 14 failed (these 3 and the 11 below). |
| `LibrarySamplesReferenceOnlyTheLibraryTests` (scene system assembly) | 11 fail: the Save System sample scenes and `Goblin.prefab` carry URP components (`UniversalAdditionalCameraData`, `UniversalAdditionalLightData`, `Lit.mat`). The check reads the saved text, so it fails on any Unity version. Needs the Save System sample assets cleaned. Not touched here. |

## Notes

1. **Frame Rate while VSync is on:** the frame limit is not applied while VSync is on (probe at VSync 2: 120, 30 and Unlimited left `Application.targetFrameRate` at 30). With VSync Off it applies at once (30 FPS read back). Checker traced it: by design. The Registry template gives Frame Rate a rule on VSync, so Frame Rate is locked while VSync is on (its description says so), and Unity ignores the frame limit with VSync on anyway. No change needed.
2. **Audio:** the volume Settings push to BroAudio and Audio Mixer Groups. The wipe copy has neither, so nothing can change there. The 16 Settings PlayMode tests in the original project (BroAudio installed) pass. Listening to a real sound is still the owner's check.
3. **Edit-mode churn reverted:** the 6.7 Editor re-saved `BaseUiDropDownSetting.prefab` and `BaseUiSliderSetting.prefab` (TMP field `m_isRightToLeft` became `m_TextDirection`). I put both back with `git checkout`; they will change again whenever a 6.7 Editor saves them.

## Log

- Closed the beta Editors by saving open scenes (`EditorSceneManager.SaveOpenScenes`) then `unity close --if-saved`; the Settings Editor had no graceful channel and was closed with `editor quit`.
- **Wrong-Editor incident (my mistake):** my wipe script was sent with `--project-path` of the throwaway copy but a different Editor answered, and it ran in the original `SettingsStrangerTest`. It deleted untracked setup files (`Assets/ProjectServices`, `Assets/SaveSystem`, the Ultra level asset, the setup JSON) and changed `QualitySettings` and the preloaded assets list. I restored all of them from `SettingsStrangerTest-G58-run` and the project opens clean (0 errors, 0 warnings). `AgentScripts/E27/run.sh` now refuses to run when the answering Editor's `projectPath` is not the named project, and `Wipe27.cs` refuses to run outside a folder named `-27-wipe`.
- `set_autotick` is `editor set_auto_tick --enabled true --persist true` in this CLI. Without it setup-window calls hang.
- A modal "Scene(s) Have Been Modified" dialog blocked the throwaway Editor twice (test runner). It cannot be answered through the CLI; I closed that one throwaway Editor process and reopened it (the "Scene Backup Detected" dialog got "Delete").
- First wipe run left a stale `SampleScene` with a missing prefab and an Ultra level with a missing asset ("Problem detected while importing Settings Menu.prefab"): left over from the first attempt, not library bugs. The second clean run had 0 errors.
- Upscaler stills were first identical for several upscalers: the camera had no Post Processing and the Game view was not focused. Fixed by running the library's scene setup on the Look scene and focusing the Game view before each capture.

## Follow-ups (not done here)

- Clean the Save System sample assets of URP components (11 failing sample guard tests).
- Game Management Onboarding tests: 4 to 5 failing tests that need their own prefab fixtures.
- UAC0009: replace `DEVELOPMENT_BUILD` in the 7 Game Management places and prove it with a Development Build.
