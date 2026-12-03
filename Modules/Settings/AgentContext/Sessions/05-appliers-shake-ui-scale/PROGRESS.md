# 05 builder progress (start commit 1746cc06, code commit 51165620)

- [x] 1 SettingApplier<TSetting> base. TEST: SettingBindingTests 6/6 (bind logic lives in SettingBinding; Unity will not attach a test-assembly MonoBehaviour)
- [x] 2 FOV, camera axis, terrain Appliers rewritten (camera axis reads 6 Settings, so it listens to AnySettingChanged instead of the base)
- [x] 3 Settings keep no scene lists (FOV, terrain, sensitivity, inversion)
- [x] 4 Rally Appliers: PLAY scenarios/s05_appliers.json: FOV, camera axis, terrain Appliers found and enabled in level 2; FOV 100% widens the car camera (stills/s05_fov_before_menu_after.png). GUIDs still used by 5 level scenes and the car camera. (builder 2)
- [x] 5 Camera Shake: PLAY s05_shake_0/50/100.json via pause menu: listener Gain 0, 0.5, 1; finish gate jolt seen at 100%, none at 0% (stills/s05_shake_finish_100_top_0_bottom.png, videos/). (builder 2)
- [x] 6 UI Scale: TEST maths; LOOK in Rally Play at 1280x800 and 1920x1080, 80% and 130%, main menu, Settings, pause Settings in level 2 (stills/)
- [x] 7 Template Registry + Rally Registry have both; Rally SettingsMenu.prefab has Rows (UI Scale under Game Brightness; Camera Shake under the inversion Rows)

ctx 277k at stop (STOP_AT 275k).

## Handover

Done: rows 1-3, 6, 7. Lab EditMode 49/49, Lab + Rally compile clean, lint 0 errors (since 1746cc06).
Next: row 5 Play check, then row 4 Play check, then the ticket's FOV/sensitivity car-camera check, owner clips, Rally settings walk.
- Camera Shake check: scenarios/ has no shake scenario yet. Plan: level 2, pause > Settings > RightShoulder x3 (Gameplay) > DpadDown x2 (Camera Shake) > DpadLeft x15 (0%), resume (Start did NOT close Settings in s05_hud: find the right back button, likely East twice), teleportToFinish 40 m at 25 m/s, recordStart/Stop at 854x480 (owner clip), assert componentValue CinemachineImpulseListener Gain == 0. Repeat at default 100%.
Open findings:
1. At 130% Rally's Settings menu and the main-menu logo run off the left edge (stills/s05_menu_1920_settings_130.png, s05_menu_1280_main_130.png). Rally's layouts are drawn edge-tight at 100%. Owner call: smaller max, or fix Rally layouts.
2. Rally's driving HUD is World Space (in the car), so UI Scale skips it by design (stills/s05_hud_1280_*).
3. A canvas spawned as a CHILD of an existing object is not scaled until the next scene load or value change (only root spawns are noticed each frame). Rally's menus were fine.
Uncommitted (Rally, owner/orchestrator commits Rally): Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset (two new Settings), SettingsMenu.prefab (two Rows, value text no-wrap). Rally library clone is checked out at 51165620 (not pushed).

## Builder 2
Owner clip videos/05_level2_ui_scale_pause_menu.mp4 (commit 7e3c1031). Rows 4 and 5 checked in Play. Still left: Rally settings walk, build walk, 6.7 compile (checker). Open findings 1-3 above unchanged.
