# 06 checks
START-READ: ~120k

| id | kind | result | commit | evidence | Stale if |
|---|---|---|---|---|---|
| lint | TEST | PASS | 94847f8a | lint_gm --since a1568240: 16 files, 0 errors, 0 warnings | Modules/Settings/Runtime |
| lab-compile | TEST | PASS | 94847f8a | Lab console: 0 errors; only ticket 05's 2 CS0618 in CanvasScalerSizes.cs | Modules/Settings/Runtime |
| lab-editmode | TEST | PASS | 94847f8a | 57/57 AbstractPixel.Settings.Tests | Modules/Settings/Runtime Modules/Settings/Tests |
| lab-playmode | TEST | PASS | 94847f8a | 6/6 AbstractPixel.Settings.PlayModeTests | Modules/Settings/Runtime |
| rally-compile | TEST | PASS | 94847f8a | Rally clone at 94847f8a, DLL fresh, 0 CS errors | Modules/Settings/Runtime |
| 67-compile | TEST | PASS | 1b4ab09a | builder 2 (GmStrangerTest Editor.log) | Modules/Settings/Runtime/Implementations/GraphicsSetting/Upscaler |
| rally-rows-labels | LOOK | PASS | 94847f8a | stills/c06_rows_g_upscaler_open.png (after fix) | ProjectRallyShift/Assets/[1]Project/ProjectServices/Settings |
| fps-play | PLAY | PASS | 94847f8a | stills/c06_rows_game_fsr1.png: "90 FPS" top-right; also 43 FPS over the menu | Modules/Settings/Runtime |
| upscaler-rally-play | PLAY | PASS | 5cd592a3 | list Off/FSR 1/STP (stills/c06_up_g_upscaler_list.png); c06_fsr1 PASS: asset filter=FSR, scale 0.4-0.6, MSAA on; c06_stp: filter=STP, scale 0.4-0.6, MSAA 1, then Off: Auto, 1.0, MSAA back on (all value checks passed; only the Steam error) | Modules/Settings/Runtime |
| renderscale-off | PLAY | PASS | 5cd592a3 | c06_off PASS: Off gives asset scale 1.0 (after fix 5cd592a3; before: 1.1); DpadDown from Upscaler skips Render Scale (stills/c06_off_menu_after_down.png). Row does not look greyed (Rally prefab) | Modules/Settings/Runtime |
| reset-play | PLAY | PASS | 5cd592a3 | c06_reset PASS: FPS Counter FPS -> Off, counter gone, Frame Rate 90 -> 60 (its Default) (stills/c06_reset_*.png). Survives restart: build walk | Modules/Settings/Runtime |
| rally-stills-0.5 | LOOK | PASS | 5cd592a3 | stills/c06_off_game.png (sharp), c06_fsr1_game.png (soft, sharpened edges), c06_stp_game.png (softer) at render scale about 0.52 | Modules/Settings/Runtime |
| build-walk | BUILD | FAIL | 5cd592a3 | BUILD-WALK.md: all rows PASS except STP in a build (B4, errors every frame) | Modules/Settings/Runtime |
| 67-dlss | PLAY | PASS | 512445d5 | builder 3: DLSS 4 runs with ENABLE_UPSCALER_FRAMEWORK + modules | |
| 67-fsr234-nvidia | PLAY | OWNER | | CHECK-REPORT "FSR 2/3/4 on NVIDIA" | |
| b1-save-isolation | TEST | PASS | (Rally, uncommitted) | ProbeSaveIsolation clears DebugSaveFiles next to Assets; after runs the folder is gone and UseDebugPath is 0 | ProjectRallyShift/AgentScripts/Probes/Tools |
| lab-editmode-2 | TEST | PASS | 5cd592a3 | 58/58 (new InitializeMakesTheSettingAvailableAgain failed first) | Modules/Settings/Runtime |
| lab-playmode-2 | TEST | PASS | 5cd592a3 | 6/6 | Modules/Settings/Runtime |
