# Owner request (2026-12-03): short low-res videos of post-processing changing live

For ticket 04 (and every later ticket that touches post-processing: brightness, motion blur, anti-aliasing, any Volume setting):
- In Rally, open the pause menu during a level and change the setting with real input (gamepad or keys). Record it so the change is seen live behind the menu.
- One short clip per setting, 5-15 seconds: brightness low -> high -> back; motion blur off -> on while moving; AA on/off if visible.
- Low resolution and small: about 480p or less, 10-15 fps, under 2 MB each, mp4 (H.264) or gif. Quality does not matter; seeing that it works does.
- Capture from inside Unity (ScreenCapture frames from the game or Unity Recorder in Editor Play, or frames from a probe in the dev build), then join the frames with ffmpeg. No Windows screen capture. No screenshots needed for the owner.
- Save them in this session folder under videos/ and list their paths in your last message. The orchestrator sends them to the owner.
- Do it in the levels the ticket names (3, 5, 10) where it fits; at least one level is enough per setting.
