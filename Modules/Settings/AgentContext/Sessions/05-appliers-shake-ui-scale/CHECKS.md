| id | kind | result | commit | evidence | Stale if |
|---|---|---|---|---|---|
| tests-lint-compile | TEST | PASS | 51165620 | EditMode 49/49, PlayMode 6/6, lint 0, Lab + Rally compile fresh | LIB/Modules/Settings/Runtime |
| appliers-rally | PLAY | PASS | 51165620 | builder 2: scenarios/s05_appliers.json, stills/s05_fov_before_menu_after.png | LIB/Modules/Settings/Runtime |
| camera-shake | PLAY | PASS | 51165620 | builder 2: s05_shake_0/50/100.json, videos/05_level2_camera_shake_* | LIB/Modules/Settings/Runtime |
| ui-scale-look | LOOK | PASS | 51165620 | stills/s05_menu_*, s05_hud_* (130% overflow is OWNER) | LIB/Modules/Settings/Runtime |
| rows-in-registry | LOOK | PASS | 51165620 | stills/s05_rows_* | LIB/Modules/Settings/Runtime |
| ui-scale-child-spawn | TEST | FAIL | 51165620 | BUG-LIST B1 | LIB/Modules/Settings/Runtime |
| rally-settings-walk | PLAY | UNVERIFIED | - | not run | LIB/Modules/Settings/Runtime |
| unity-6-7-compile | BUILD | UNVERIFIED | - | not run | LIB/Modules/Settings/Runtime |
| rally-build-walk | BUILD | UNVERIFIED | - | not run | LIB/Modules/Settings/Runtime |
