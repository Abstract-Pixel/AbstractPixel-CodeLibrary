# 04 Settings Volume: bug list

## B1 Gamepad cannot leave the top row of the Graphics tab when Settings is opened from the pause menu (CLOSED, not a bug)
- Where: Rally level 9, pause menu > Settings > Graphics (RightShoulder).
- Steps: check-a/scenarios/s04_explore_pause.json (DpadDown x8 after opening Graphics).
- Expected: selection moves down to Motion Blur. Actual: "Graphics Preset Quality" stays selected; the builder saw the same with arrow keys. Mouse works.
- Rows to rerun: rally-settings-walk (gamepad step). Belongs to the settings page / navigation, not the Settings Volume.

## B2 Local Volume twin does not follow its Volume after scene load (FIXED 10e807ff)
- Where: Runtime/PictureVolume/LocalVolumeOffsets.cs (AddTwin copies weight once; twin is a separate enabled component).
- Expected: if a game disables or fades a local Volume, its brightness twin follows. Actual (by reading): the twin keeps darkening; a local Volume enabled after load gets no twin.
- Rows to rerun: tunnel-camera-inside.

### Checker B notes
- B1: the selection wraps from the last Graphics row back to the top. With MSAA on there are 8 usable rows, so part A's 8 presses wrapped (and the old walk's 9 presses only hit Motion Blur while MSAA was on). 3 presses from the pause menu reach Shadow Quality; 8 presses from the main menu (MSAA off) reach Motion Blur.
- B2: twins now copy their local Volume's on/off state and weight every frame. Still not handled: a local Volume switched on only after its scene loaded gets no twin (Rally has none).
