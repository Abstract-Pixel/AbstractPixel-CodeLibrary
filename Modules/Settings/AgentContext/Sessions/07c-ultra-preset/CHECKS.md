# 07c checks (checker A; re-check rows by checker B at the end)
START-READ: 120k

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| owner-fix | TEST | FIXED | 861650c9 | Owner correction 2026-12-05: Ultra step out of game management setup (revert of d82993b6 + 5d77ac1c: UltraOnboardingStep, OnboardingFinishSteps, All set card, Settings.Editor -> Onboarding reference and allowlist line). Lab compile 0 errors | LIB/Modules/Settings/Editor LIB/Modules/GameManagement/Editor/Onboarding |
| lint | TEST | PASS | 861650c9 | lint_gm --since fd5d283c on Settings Runtime/Editor/Tests/Samples: 15 files, 0 errors, 0 warnings | LIB/Modules/Settings |
| suite | TEST | PASS | 861650c9 | Lab (7a16) Settings EditMode 124/124 (UltraTierTests, UltraSaveTests, UltraHandChangeTests, SliderDisplayTextTests among them), PlayMode 6/6 | LIB/Modules/Settings |
| 1 | TEST + PLAY | PASS | 861650c9 | tests; Rally Play, virtual gamepad through the pause menu: dropdown lists Low/Meduim/High/Ultra/Custom (stills/play-dropdown-open.png), Ultra chosen (play-ultra-top.png); live asserts: URP asset "PC_RPAsset Ultra", MSAA 4; SMAA (High) + MSAA 4x on screen (play-ultra-lower-rows.png). OS mouse/keys blocked by a Windows Firewall prompt (see report) | LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting |
| 2 | TEST + LOOK | PASS, with B1 | 861650c9 | UltraTierTests; Editor preset table (stills/rally-preset-opened-760.png) and Play stills: Lighting High, Shadow High, Texture Full, Terrain High, Render Scale 1.1, SMAA High, MSAA 4x, Motion Blur 0 (= High), Frame Rate 90 (= High). No Settings error from any driven row. B1: Ultra shadows end up equal to High (see BUG-LIST) | LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting |
| 3 | TEST + PLAY | PASS | 861650c9 | Rally Settings Page > Setup > Add Ultra (Unity mouse events at the button; OS click blocked): Console "Added Ultra to the project's quality levels and to the Graphics Preset."; Quality shows Low/Meduim/High/Ultra (stills/rally-quality-ultra-760.png); "PC_RPAsset Ultra.asset" made (shadow maps 4096); Registry Ultra tier at Unity index 3, Custom 4. One Undo removes level + tier, Redo brings both back. Second click: "Ultra was already ..." | LIB/Modules/Settings/Editor/Ultra |
| 4 | PLAY | MOVED | 861650c9 | Owner correction: onboarding Ultra moves to ticket 09 (Create Settings). Code removed here | - |
| 5 | TEST | PASS | 861650c9 | UltraSaveTests (OldCustomLoadsAsCustom, OldHighLoadsAsHigh, NamedUltraLoadsAsUltra), UltraHandChangeTests.HandChangeMakesCustom | LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting/GraphicsPresetSetting |
| 6 | OWNER | NOT DONE | - | Clip not recorded (context wrap). Scenario ready: probes/c07c_ultra.json shows the way (Rally recorder: recordStart/recordStop steps, 854x480) | - |
| 7 | REVIEW | PARTIAL | 861650c9 | lint 0; Lab 7a and Rally 6.3 compile 0 errors / no library warning; 6.7 at 861650c9 not run (d82993b6 was clean on 6.7; 861650c9 only removes files). Readability review: checker B | LIB/Modules/Settings |
| 6.3 | BUILD | PASS | 861650c9 | Rally (6000.3.15f1) library at 861650c9: AbstractPixel.Settings* rebuilt 00:08, 0 errors, no AbstractPixel warning | LIB/Modules/Settings |
| 08b-slider | LOOK | PASS | 861650c9 | Rally: volumes' row Default 100 (stored 1), Master Volume opened marker "Default 100" (stills/rally-master-opened-760.png). Render Scale reads 1 in Rally because Rally's Registry display range is 0..1.5 (library template 10..150): correct for Rally's data, see report | LIB/Modules/Settings/Editor/SettingsPage |
| 08b-picker | PLAY | PASS (no change) | 861650c9 | Rally Registry (HEAD, working copy, backup) has no UpscalerQualitySetting, so offering it is right. Rally's menu prefab asks for 4 Settings the Registry lacks (B2) | LIB/Modules/Settings/Editor/SettingsPage/List/Add |
| asmdef | REVIEW | GONE | 861650c9 | Settings.Editor -> EditorModules.Onboarding reference removed by the owner correction; nothing to approve | - |

## Checker B: re-check of the bug round (B1), library 4307bc20 (code 52f1f35b)

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| lint-b | TEST | PASS | 4307bc20 | lint_gm --since b1f13151: 12 files, 0 errors, 0 warnings | LIB/Modules/Settings |
| suite-b | TEST | PASS | 4307bc20 | Lab (7a16) compile fresh; Settings EditMode 130/130 (UltraOptionTests, UltraTierTests.OldUltraTierMovesUp among them), PlayMode 6/6 | LIB/Modules/Settings |
| B1 / 2 | PLAY | PASS | 52f1f35b | Rally Play level 2, virtual gamepad through pause > Settings > Graphics (probes/c07c_ultra_b4.json, report probes/c07c_ultra_b4-report.txt, 49/49, 16 asserts). Ultra: PC_RPAsset Ultra, main + additional shadow maps 4096, shadow distance 250, 8 lights per object, Terrain basemap 4000, mesh trees 200, detail distance 250. Then High from the same dropdown: PC_RPAsset, 2048, 150, 8 lights, Terrain 2000 / 100 / 150. Stills stills/recheck/ultra-picked.png (Lighting, Shadow, Terrain read Ultra), high-picked-after-ultra.png. Console: only the 8 known B2 errors + Steam (closed on purpose) | LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting |
| old-save | TEST | PASS | 52f1f35b | Rally Edit mode, copy of Rally's real Registry (Ultra added; asset hash unchanged after): a pre-Ultra save holding 2 loads Graphics Preset High, Lighting High, Shadow High, Terrain High (probes/OldSaveCheck.cs.txt) | LIB/Modules/Settings/Runtime/Implementations/GraphicsSetting |
| 6 | OWNER | PASS (recorded) | 4307bc20 | videos/graphics_preset_low_to_ultra.mp4, 854x480, 1.49 MB, recorded inside Unity by builder 3; seen by the orchestrator (prompt). Owner still to watch | - |
| 6.7 | BUILD | PASS | 52f1f35b | GmStrangerTest (6000.7.0b4), library clone at 52f1f35b: AbstractPixel.Settings(.Editor).dll built 00:29 after the 00:24 commit; Editor.log 0 "error CS" | LIB/Modules/Settings |
| 6.3 | BUILD | PASS | 52f1f35b | Rally (6000.3.15f1) library clone at 52f1f35b: Play run above compiled and ran | LIB/Modules/Settings |
| 7 | REVIEW | PASS | 4307bc20 | lint 0; 6.3, 6.7, Lab compile clean; readability review in CHECK-REPORT.md (two notes, no bug) | LIB/Modules/Settings |
| build-walk | BUILD | NEEDS BUILD | 52f1f35b | Not run (re-check scope). Steps: Rally dev build per PIPELINE.md "The Rally build walk"; in the player pick Ultra, read QualitySettings level "Ultra" and mainLightShadowmapResolution 4096; quit, relaunch: Ultra is back | LIB/Modules/Settings/Runtime |
