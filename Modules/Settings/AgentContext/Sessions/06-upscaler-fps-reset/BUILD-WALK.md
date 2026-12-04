# 06 Upscaler, FPS counter, Reset: Rally build walk (checker C, 2026-12-04)

Dev player (Mono, development) built from library 5cd592a3 with `scenarios/checker-c/BuildSettingsDogfood06C.cs.txt`
(ticket 05's script, level 2 added to this build's scene list only). Build: Success. Rally's build settings untouched.
Steam closed. Owner save backed up (scratchpad + Lab `Logs/mega-07-09/save-backup/s06chkC-20261204-093037`), moved
aside, restored after: 20/20 files match. The build rewrote 4 owner TMP fonts; restored, all 17 owner files match.

Values read inside the player by reflection (`SettingsActions`, the URP asset, `Screen`, `QualitySettings`).
Changes with `SettingsActions.Set` (the call every menu row makes); Settings opened, Reset to Defaults pressed and the
game quit with real mouse clicks (`simulate_pointer`). Stills in `stills/build-walk/`.

| Step | Check | Result |
|---|---|---|
| 1 | First launch, no save: Upscaler Off, Render Scale unavailable, URP scale 1.0, MSAA 4. Settings opens from the main menu by mouse; Display shows FPS Counter row and Reset to Defaults | PASS (`b1_settings_open.png`) |
| 3 | Upscaler FSR 1: URP filter FSR, Render Scale available again, MSAA stays 4 | PASS |
| 3 | Upscaler STP: URP filter STP, MSAA 1 (forced off), scale 0.5 | Values PASS, **rendering FAIL**: 554 `NullReferenceException` in `STP.Execute`, one per frame (bug B4) |
| 3 | Upscaler Off: filter Auto, scale 1.0, MSAA back to 4, Render Scale unavailable | PASS (`b3_off.png`) |
| 3 | Stills at render scale 0.5: FSR 1 is visibly softer than Off | PASS (`b3_fsr1_scale05.png`, `b3_off.png`) |
| 3 | FPS counter shows "90 FPS"; my count 569 frames in 6.34 s = 89.7 FPS (steady main menu scene) | PASS, within 1 FPS (`b3_fps_counter.png`) |
| 3 | Reset to Defaults button (Display tab, real click): FPS Counter Off and overlay gone, resolution 1920x1080, mode back, Frame Rate 60; Graphics values (FSR 1, scale 0.5) and master volume untouched | PASS (`b3_after_reset_display.png`) |
| 2 | Graphics preset Low (quality Low), master volume 0.5 | PASS. VSync set to on read back 0 after the preset change (preset code, older ticket) |
| 4 | Quit with the game's Quit button, launch again: Upscaler FSR 1 (URP filter FSR), render scale 0.5, FPS Off (the reset survived), master 0.5, Frame Rate 60 | PASS |
| 5 | Player.log: no `[Settings]` error or warning, no Steam write. Run 2: 0 exceptions | PASS except the STP errors (B4) |

Not done this time (ticket 05's walk passed them on the same Settings code): resolution 1280x720, windowed/fullscreen by
hand. Reset to Defaults did change the screen to 1920x1080 fullscreen and it came back after restart.

## Surprises
- Reset to Defaults on Display also resets resolution and screen mode, so the window jumps to fullscreen 1920x1080.
  That is what "Defaults" means, but a player pressing it in a window may not expect it.
- Frame Rate: first launch with no save gave 90 FPS, Reset gives 60 FPS (its Default). Known from checker B (`reset-play`).
- The development console sits over the main menu's Quit icon in a dev build after errors; my first click hit the console.

## STP row rerun (checker D, library 9256226d, 2026-12-04)
Rebuilt the dev player with the same script (Build Finished, Result: Success). Owner save copied, hashed and moved
aside, then restored: 20/20 match. The build rewrote 4 owner TMP fonts again; restored, all 17 owner files match.
- Fresh launch: Upscaler options `Off | FSR 1`, `StpCanRun` False, URP filter Auto. PASS.
- Set FSR 1, quit with `Application.Quit`, edited the save's `UpscalerSetting` to `unity.stp`, launched: Upscaler Off,
  URP filter Auto, one line "[Settings] The saved Upscaler 'unity.stp' cannot run on this machine, so the Upscaler is
  Off." Player.log: 0 NullReferenceException, 0 Render Graph errors, no other `[Settings]` warning or error. PASS.
