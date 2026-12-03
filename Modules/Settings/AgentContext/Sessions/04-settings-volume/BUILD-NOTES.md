# 04 Settings Volume: build notes

## Built
- `Runtime/PictureVolume/`: `SettingsVolume` (one hidden global Volume, priority 10000, made by the Settings Manager in Play only), `LevelExposure` + `ExposureSource` (Unity's global blend: by priority, lerp by weight), `SceneVolumes` (reads shared profiles; Unity's active Volume list), `LocalVolumeOffsets` (a twin Volume on each local Volume with exposure: local exposure + offset, above the Settings Volume).
- Brightness and Motion Blur Settings write only into the Settings Volume. Motion blur "off" = active override, intensity 0.
- Software AA: applied in `beginCameraRendering` to every Game camera in Play.
- `Runtime/UrpAssetGuard/`: Editor-only record of URP asset values at Play start, restored on exit.
- Deleted: BrightnessSettingApplier, MotionBlurSettingApplier, SettingsOverlayVolume, SoftwareAntiAliasingApplier, all profile/camera lists.
- Rally: components removed from 13 scenes (MainMenu + 12 levels); `SettingsTestScene` too.

## Commits
- Library main: 9d739ec8, 59b9d4f6 (not pushed). Rally main: c09edb663 (scenes + pointer 59b9d4f6).

## Checked
- TEST: LevelExposureTests 6/6; all Settings EditMode 37/37, PlayMode 6/6 (Lab). Lab and Rally compile clean; no Settings warnings on Unity 7.
- PLAY (Rally Editor, real Settings API, game time frozen): `probe-log.txt`, `stills/`.
  - Level 5 (three global Volumes): -2.08 / -1.08 / -0.08 at -1/0/+1. Level 2 (Global 0): -1/0/+1. Level 5 always 1.08 darker.
  - Level 10: road 0.35+offset; tunnel (Unity's own stack, sampled inside its collider) -2/-1/0. Tunnel always darker.
  - Level 9 motion blur: off -> stack inactive; on -> intensity 1; off again -> inactive.
  - Software AA (MSAA off first): camera FXAA, SMAA, None as chosen.
  - URP asset after Play: msaa 4, scale 1.1, shadow 150 = file values, not dirty. No leftover Settings Volume after Play.
- Grep: no old applier GUID left in Rally Assets (0 files each).

## Not checked
- NEEDS BUILD: Rally build walk with levels 5 and 10 (checker, Q41).
- UNVERIFIED: tunnel still with the camera inside (numbers only); level 9 blur still at speed (car standing); Rally settings walk; Unity 6.7 compile.

## Surprises
- Level exposure is re-read every frame (not only per scene load): Rally fades a death-screen Volume (priority 200, exposure 0) and a win Volume (exposure -1); reading once would hide them.
- While hardware MSAA is on, software AA stays unavailable (existing Dependency Rule); the last software choice stays on cameras.
- Editor: URP asset values Settings changed in Play are now put back when Play ends.
- A local Volume with priority below a full-weight global exposure Volume now shows its own exposure + offset (twin sits above everything).

## Decided without you
- Kept two old `Debug.LogError` lines in SettingsManager (lint flags them): they are real errors; SuperLogger only does opt-in debug logs.
- Rally MainMenu.unity had older uncommitted mesh churn; only the component removal was committed, the churn left as it was.

## Repo state
- Library: session notes only uncommitted before this commit. Rally: MainMenu.unity (older mesh churn, not mine), fonts/materials/GameManagment (not mine).

## Owner videos (OWNER-VIDEO.md)
- Done: `videos/level5_brightness_pause_menu.mp4` (188 KB, 640x400, 10 fps): pause menu > Settings > Display, Game Brightness slider clicked low > high > middle; level visibly darker/brighter behind the menu.
- Left for the checker: motion blur clip while driving. Notes: keys reach the game (`simulate_key`), menus need `simulate_pointer` clicks (arrow keys do not move the selection). Escape from the pause menu does not resume: click Resume (x 200, y 450 from bottom-left at 1280x800). Driving straight from level 5's start hits a rock; use level 9 or steer. Blur slider row is under the "R to reset" hint at the bottom of the Graphics tab. Recorder: `probes/S04Recorder.cs` (Run(folder) / Run("")), then ffmpeg.
- Player settings restored after recording: brightness 0, motion blur 0.
