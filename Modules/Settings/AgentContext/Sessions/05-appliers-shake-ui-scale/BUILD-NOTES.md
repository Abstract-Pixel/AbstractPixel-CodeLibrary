# 05 build notes (CONTINUE at STOP_AT)
Built: SettingApplier<TSetting> + SettingBinding; FOV/Terrain/camera-axis Appliers (same names, GUIDs); NeedsApplier attribute on FOV, Terrain, sensitivity and inversion Settings (the one place scene setup reads); CameraShakeSetting (ImpulseListenerGains via CinemachineCore camera list); UIScaleSetting (CanvasScalerSizes, LoadedSceneObjects, IgnoreUIScale).
Commits: library 51165620 (code), plus this notes commit.
Checked: TEST 49/49 Lab EditMode; compile clean Lab + Rally; lint 0 errors; LOOK UI Scale 80/130 in Rally Play (stills/).
Checked (builder 2): PLAY Camera Shake 0/50/100% Gain 0/0.5/1 + finish clips (videos/05_level2_camera_shake_*); PLAY Appliers load and FOV widens car camera (stills/s05_fov_before_menu_after.png); OWNER clip videos/05_level2_ui_scale_pause_menu.mp4.
Not checked: sensitivity feel in Play; Rally settings walk; build walk (checker); 6.7 compile; Steps in PROGRESS.md Handover.
Surprises: camera inversion is now player-switch XOR device default (before, Invert did nothing on a gamepad); FOVSetting lost its targetType field and does nothing without a FOV Setting Applier; Terrain Quality applies to Terrain.activeTerrains always; UI Scale searches scenes each frame only when the root object count changes and the scale is not 100%; Template Registry re-serialized (old unused fields dropped).
Decided without you: designed Gain / reference resolution memory lives in a helper owned by each Setting (not a list of registered objects); Camera Shake row placed above the sensitivity section (the panel's sensitivity groups have zero height).

Trap: the throwaway save keeps values between runs; scenarios set the slider from a known end. Slider steps are 10%. Start does not close Settings; East twice does.
