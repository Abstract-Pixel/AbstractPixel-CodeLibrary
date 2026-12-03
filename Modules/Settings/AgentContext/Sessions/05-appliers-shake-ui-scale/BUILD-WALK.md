# 05 Appliers, Camera Shake, UI Scale: Rally build walk (checker C, 2026-12-04)

Dev player (Mono, development) built from library 62395b93 (code 828e11dd) with level 2 added to this build's scene list
only (`scenarios/checker-c/BuildSettingsDogfood05C.cs.txt`). Build: Succeeded, 0 errors. Rally's build settings untouched.
Steam closed. Owner save backed up (scratchpad + Lab `Logs/mega-07-09/save-backup/s05chkC-20261204-011850`), moved aside,
restored after; hashes match. The build rewrote 4 owner TMP fonts and `MainMenuSkyboxMat.mat`; restored from backup, all
15 owner files match.

Values read from the player (`SettingsActions` by reflection, `Screen`, `QualitySettings`, Cinemachine components).
Changes made with `SettingsActions.Set` (the call the menu makes); menus opened and left with the virtual gamepad.

| Step | Check | Result |
|---|---|---|
| 1 | First launch, no save: defaults (FOV 70, UI Scale 1, Camera Shake 1), Settings opens from the main menu by gamepad | PASS (`stills/build-walk/b1_settings_default.png`) |
| 2 | Resolution 1280x720 then 1280x800, Windowed / Borderless / Windowed | PASS, `Screen` matches each time (`b2_res_1280x720.png`) |
| 2 | Graphics preset Low | PASS, quality level 0/Low |
| 2 | VSync on | PASS, vSyncCount 1 (see note) |
| 2 | Master volume 0.5 | PASS (value read back; the mixer is not read) |
| 3 | FOV 100 on the car camera (level 2, FreeLook Camera) | PASS, Lens FOV 70 -> 100 (`b3_level2_fov100.png`) |
| 3 | Gamepad X sensitivity 2 on the car camera | PASS, Look X (Pan) gain 1.25 -> 2 |
| 3 | Camera Shake 0% / 100% on the car camera's Impulse Listener | PASS for Gain (0 and 1). Camera movement at the finish gate in the build: OWNER (see below) |
| 3 | UI Scale 80% and 130% at 1280x800 | PASS, game-over screen smaller / bigger (`b3_pause_ui80.png`, `b3_pause_ui130.png`); 130% overflow is the known OWNER item |
| 4 | Quit with the game's Quit button, launch again | PASS, all 9 changed values back; window restored 1280x800 Windowed from the save |
| 5 | Player.log | PASS: no Settings error or warning, no Steam write. Only: Steam init failed (closed on purpose), a Game Management "input maps" warning (not Settings), and a Pipeline HTTP stack cut off by Quit during my probe call |

Note: changing VSync moves the Graphics preset to Custom and Unity's quality level from Low to Medium. Preset code from
an earlier ticket, not this one; listed for the owner.

## OWNER: Camera Shake at the finish gate in the build
My outside probe could not see the short impulse (eval calls are too slow, and the gate impulse fades with distance
from the car). The builder's Editor clips show it (`videos/05_level2_camera_shake_*`). Owner steps: run
`Builds/SettingsDogfood/Dev/RallyShift.exe` (Steam closed, save moved aside), Settings > Gameplay > Camera Shake 0%,
drive level 2 through the finish gate: the camera must not jolt. Repeat at 100%: it jolts.
