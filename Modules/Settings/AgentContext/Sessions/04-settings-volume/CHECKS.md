# 04 Settings Volume: checks (checker A)

Library 389d1a57. Rally library clone moved 59b9d4f6 -> 389d1a57 (Rally pointer not committed).

| id | kind | result | commit | evidence | Stale if |
|---|---|---|---|---|---|
| compile-lab | BUILD | PASS | 389d1a57 | wait_compile FRESH, 0 errors | LIB/Modules/Settings/Runtime |
| compile-rally | BUILD | PASS | 389d1a57 | wait_compile FRESH after recompile | LIB/Modules/Settings/Runtime |
| lint | TEST | PASS | 389d1a57 | lint_gm since 67b06dcd: 13 files, 0 errors, 0 warnings | LIB/Modules/Settings |
| tests-edit | TEST | PASS | 389d1a57 | 37/37 | LIB/Modules/Settings |
| tests-play | TEST | PASS | 389d1a57 | 6/6 | LIB/Modules/Settings |
| offset-level5-level2 | PLAY | PASS (builder) | 59b9d4f6 | probe-log.txt, stills/level5_*, level2_* | LIB/Modules/Settings/Runtime/PictureVolume |
| tunnel-camera-inside | PLAY | PASS | 389d1a57 | check-a/stills/level10_tunnel_inside_b-1/0/1.png: exposure -2/-1/0, camera inside BoxCollider after autopilot drive | LIB/Modules/Settings/Runtime/PictureVolume |
| blur-level9-at-speed | PLAY | PASS | 389d1a57 | check-a/stills/level9_driving_blur_off.png (128 km/h, sharp), level9_driving_blur_on.png (162 km/h, blurred, set 83% in pause menu by mouse) | LIB/Modules/Settings/Runtime |
| owner-video-blur | OWNER | done | 389d1a57 | videos/level9_motion_blur_pause_menu.mp4 (150 KB, 640 wide, 12 fps) | - |
| no-missing-scripts | PLAY | PASS for touched scenes | 389d1a57 | check-a/probes/S04Missing.cs: no level/menu scene has a missing script; only Car scene + CarTest (not touched). 3 "missing script" warnings at runtime from an unknown object | Rally Assets |
| aa-every-camera | PLAY | PASS | 389d1a57 | checker B, level 2 Play: FXAA, SMAA Medium, None reached all 6 cameras a few frames after Set; with MSAA on software AA turns unavailable (old rule). Builder's AA=None was read before any frame rendered. check-b/S04Checks.cs.txt | LIB/Modules/Settings/Runtime |
| urp-assets-unchanged | PLAY | PASS (builder) | 59b9d4f6 | BUILD-NOTES | LIB/Modules/Settings/Runtime/UrpAssetGuard |
| rally-settings-walk | PLAY | PASS | 10e807ff | 1-2: virtual gamepad from main menu changed resolution 1680x1050, FOV 94, brightness 2, master 0.925, preset (Low/Medium), software AA FXAA, motion blur 0.3 (Settings.json diff, check-b/stills). 3: values back on next Play. 4: level 2 and level 9 stack exposure 2.00, blur 0.30. 5: Settings.json moved aside: Defaults, no Settings line in console. Owner save restored, hashes match | LIB/Modules/Settings/Runtime |
| twin-follows-local-volume (B2) | PLAY | PASS | 10e807ff | level 10: TunnelVolume off -> twin off; weight 0.5 -> twin 0.5 | LIB/Modules/Settings/Runtime/PictureVolume |
| tests-after-fix | TEST | PASS | 10e807ff | EditMode 37/37, PlayMode 6/6, lint 0/0, Lab and Rally compile FRESH | LIB/Modules/Settings |
| rally-build-walk (levels 3, 5, 10) | BUILD | PASS | 10e807ff | BUILD-WALK.md, check-c/stills: level 3 +1, level 5 -0.08/-1.08/-2.08, level 10 tunnel 0/-1/-2, FXAA on every camera, death/win screens keep the offset | LIB/Modules/Settings/Runtime |
| unity-6-7-compile | BUILD | PASS | 10e807ff | 6000.7.0b4 batch compile of a throwaway project: AbstractPixel.Settings, .Editor, .Tests, .PlayModeTests built, 0 errors, 0 Settings warnings. Addressables 2.7.6 left out (does not compile on 6.7); SceneManagement errors only from the AI module missing in the throwaway project | LIB/Modules/Settings/Runtime |
| owner-video-tunnel | OWNER | done | 10e807ff | videos/level10_tunnel_brightness_pause_menu.mp4 (86 KB) | - |
| owner-video-death-win | OWNER | done | 10e807ff | videos/level3_high_brightness_death_and_win.mp4 (361 KB) | - |
| lint-close | TEST | PASS | d1ee47ce | lint_gm since 67b06dcd: 13 files, 0/0 | LIB/Modules/Settings |
