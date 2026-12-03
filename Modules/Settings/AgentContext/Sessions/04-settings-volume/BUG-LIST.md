# 04 Settings Volume: bug list

## B1 Gamepad cannot leave the top row of the Graphics tab when Settings is opened from the pause menu (OPEN, likely older than ticket 04)
- Where: Rally level 9, pause menu > Settings > Graphics (RightShoulder).
- Steps: check-a/scenarios/s04_explore_pause.json (DpadDown x8 after opening Graphics).
- Expected: selection moves down to Motion Blur. Actual: "Graphics Preset Quality" stays selected; the builder saw the same with arrow keys. Mouse works.
- Rows to rerun: rally-settings-walk (gamepad step). Belongs to the settings page / navigation, not the Settings Volume.

## B2 Local Volume twin does not follow its Volume after scene load (OPEN, design gap, not seen in Rally)
- Where: Runtime/PictureVolume/LocalVolumeOffsets.cs (AddTwin copies weight once; twin is a separate enabled component).
- Expected: if a game disables or fades a local Volume, its brightness twin follows. Actual (by reading): the twin keeps darkening; a local Volume enabled after load gets no twin.
- Rows to rerun: tunnel-camera-inside.
