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
| aa-every-camera | PLAY | UNVERIFIED | - | builder probe-log shows AA=None even in the "fxaa" row; needs a re-read | LIB/Modules/Settings/Runtime |
| urp-assets-unchanged | PLAY | PASS (builder) | 59b9d4f6 | BUILD-NOTES | LIB/Modules/Settings/Runtime/UrpAssetGuard |
| rally-settings-walk | PLAY | UNVERIFIED | - | not run (context) | - |
| rally-build-walk (levels 3, 5, 10) | BUILD | UNVERIFIED | - | not run (context) | - |
| unity-6-7-compile | BUILD | UNVERIFIED | - | not run (context) | - |
