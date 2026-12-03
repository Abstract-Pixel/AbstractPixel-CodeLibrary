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
| unity-6-7-compile | BUILD | PASS | 828e11dd | 6000.7.0b4 batch compile, throwaway project: Settings, .Editor, .Tests, .PlayModeTests built, 0 errors in Settings, 0 Settings warnings; only NavMeshAgent errors in SceneManagement (AI module missing in the throwaway project) | LIB/Modules/Settings/Runtime |
| ui-scale-child-spawn | TEST | PASS | 828e11dd | B1 fixed, SpawnedChildCanvasScales test; EditMode 50/50, PlayMode 6/6 (checker B) | LIB/Modules/Settings/Runtime |
| ui-scale-look | LOOK | PASS | 828e11dd | checker C rerun after B1: stills/checker-c (80/130%, menu, Settings, in-level) and stills/build-walk | LIB/Modules/Settings/Runtime |
| rally-settings-walk | PLAY | PASS | 828e11dd | checker C: scenarios/checker-c, stills/checker-c, PROGRESS-CHECK.md | LIB/Modules/Settings/Runtime |
| rally-build-walk | BUILD | PASS | 828e11dd | BUILD-WALK.md, stills/build-walk | LIB/Modules/Settings/Runtime |
| camera-shake-build-feel | OWNER | OWNER | 828e11dd | BUILD-WALK.md "OWNER" steps; Gain proven in the build | LIB/Modules/Settings/Runtime |
