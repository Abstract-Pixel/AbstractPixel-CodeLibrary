# Owner request (2026-12-03): short low-res videos of post-processing changing live

For ticket 04 (and every later ticket that touches post-processing: brightness, motion blur, anti-aliasing, any Volume setting):
- In Rally, open the pause menu during a level and change the setting with real input (gamepad or keys). Record it so the change is seen live behind the menu.
- One short clip per setting, 5-15 seconds: brightness low -> high -> back; motion blur off -> on while moving; AA on/off if visible.
- Low resolution and small: about 480p or less, 10-15 fps, under 2 MB each, mp4 (H.264) or gif. Quality does not matter; seeing that it works does.
- Capture from inside Unity (ScreenCapture frames from the game or Unity Recorder in Editor Play, or frames from a probe in the dev build), then join the frames with ffmpeg. No Windows screen capture. No screenshots needed for the owner.
- Save them in this session folder under videos/ and list their paths in your last message. The orchestrator sends them to the owner.
- Do it in the levels the ticket names (3, 5, 10) where it fits; at least one level is enough per setting.

## Still to record (owner requests 2026-12-03, left by checker B at its context limit)
1. **Tunnel brightness clip** (level 10, camera inside the tunnel): pause menu > Settings (Display tab opens first) > Game Brightness slider fully low, hold ~2 s, fully high, hold ~2 s, back to the middle. Put the car in the tunnel with `check-a/probes/S04TunnelCheck.cs` (it places the car in the tunnel's collider and can freeze when the camera is inside), then record with `probes/S04Recorder.cs` and join frames with ffmpeg.
   Slider position from a 1280x800 still (check-b/stills/s04b_settings_walk_display_changed.png): row y about 0.44 from the bottom; low end x about 0.29, high end x about 0.38, middle about 0.335 (the runner's mouseClick x/y are fractions, y from the bottom, as in check-a/scenarios/s04_blur_video.json).
2. **Death and win fade clip**: set brightness clearly high from the pause menu, resume, then a death (bomb/crash) and a level win (`teleportToFinish` / `finishLevel` steps exist in the runner). Watch that the death screen Volume (priority 200, exposure 0) and the win Volume (exposure -1) still fade with the brightness offset on top. If either looks wrong, it is a bug: add it to BUG-LIST.md.
Skip motion blur and AA clips (not visible at low res). Use the throwaway save; restore the player's brightness afterwards.

**Done 2026-12-03 (checker C):** both recorded in the dev player: `videos/level10_tunnel_brightness_pause_menu.mp4`, `videos/level3_high_brightness_death_and_win.mp4`.
