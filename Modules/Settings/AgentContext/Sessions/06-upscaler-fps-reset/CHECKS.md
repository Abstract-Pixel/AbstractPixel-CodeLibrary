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
| upscaler-rally-play | PLAY | UNVERIFIED | | scenario opened Graphics Preset (row 1) not Upscaler (row 2) | |
| renderscale-off | PLAY | UNVERIFIED | | B2 | |
| reset-play | PLAY | UNVERIFIED | | not reached | |
| rally-stills-0.5 | LOOK | UNVERIFIED | | not reached | |
| build-walk | BUILD | UNVERIFIED | | not started | |
| 67-dlss | PLAY | PASS | 512445d5 | builder 3: DLSS 4 runs with ENABLE_UPSCALER_FRAMEWORK + modules | |
| 67-fsr234-nvidia | PLAY | OWNER | | CHECK-REPORT "FSR 2/3/4 on NVIDIA" | |
