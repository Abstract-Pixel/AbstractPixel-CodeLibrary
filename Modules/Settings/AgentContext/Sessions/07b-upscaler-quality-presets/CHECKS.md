# 07b checks

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| Lab compile | BUILD | PASS | f26b9950 | console status 0 errors | Modules/Settings/Runtime |
| Lint | TEST | PASS | f26b9950 | lint_gm 0/0 since aae825d9 | Modules/Settings |
| EditMode 72 | TEST | PASS | 189d0b76 | UpscalerForCardTests, UpscalerQualityModesTests in run | Modules/Settings |
| PlayMode 6 | TEST | PASS (was 0/6 at 04cfac76) | 189d0b76 | test status summary 6/6 | Modules/Settings |
| MH2 vendor rule, 6.7 | PLAY | PASS | 189d0b76 | GmStrangerTest Play: vendor 0x10DE RTX 5070 Ti, offered off..nvidia.dlss4, at start dlss4, after preset Low dlss4 | Upscaler/ |
| MH2 Rally 6.3 | PLAY | PASS | 189d0b76 | Rally offers Off/FSR1/STP, picks FSR 1 (`stills/c07b_graphics_grid.jpg`) | Upscaler/ |
| MH3 preset sets rows | PLAY | PASS | 189d0b76 | Low/Medium/High child rows and Upscaler, grid row 1 | GraphicsPresetSetting/ |
| MH4 hand change -> Custom | PLAY | PASS | 189d0b76 | `g_hand_texture_custom` | GraphicsPresetSetting/ |
| MH7 Rally Upscaling group, Quality greyed while Off | PLAY | PASS | 189d0b76 | `g_upscaler_off`, `g_down_from_upscaler_off` (pad skips Quality and Render Scale) | SettingsMenu.prefab (Rally) |
| MH8 Rally every tab scrolls | PLAY | PASS (checker B) | 089ec7e2 | `stills/c07b2_pad_grid.jpg`, `c07b2_mouse_grid.jpg`, `c07b2_bar_drag.jpg`, `c07b2_controls_vibration_pad.jpg`: Display, Graphics, Controls scroll by wheel, bar and pad; Audio, Gameplay fit | TabPanel.cs, SettingsMenu.prefab |
| MH7/8 library template prefabs | OWNER | OWNER-deferred to tickets 18/09 (orchestrator) | | PROGRESS Handover 2 | |
| MH6 clips | LOOK | PASS | | three clips show what their names say (frames checked) | videos/ |
| Owner clip 3 GmStrangerTest | OWNER | OWNER-deferred to tickets 18/09 | | | |
| B1 BroAudio volume after restart | BUILD | NEEDS BUILD | f26b9950 | Rally dev player: Master 0.5 -> BroAudio mixer -6 dB after fresh launch | AudioVolumeSetting.cs |
| Image at each render scale | OWNER | UNVERIFIED | | clips are 480p | |
| B07b-2 pad reveal whole row | PLAY | PASS (checker B) | 089ec7e2 | `stills/c07b2_pad_grid.jpg` (graphics down6, down7) | ScrollSelectionIntoView.cs |
| Review | - | PASS (checker B), one small fix B07b-4 | see BUG-LIST | | |
