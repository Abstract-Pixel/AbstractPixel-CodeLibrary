# 04 Settings Volume: Rally build walk (checker C, 2026-12-03)

Dev player (Mono, development) rebuilt from library 10e807ff with levels 5 and 10 added to this build's scene list only
(`check-c/BuildSettingsDogfood04C.cs.txt`; Rally's build settings and Addressables untouched). Checker B's player had
level 3 only: loading level 5 fell back to the main menu ("not in the build").
Steam closed. Owner save backed up (`save-backup-s04chkC-20261203-224719` + Lab `Logs/mega-07-09/save-backup/`), moved
aside for every run, restored after; hashes match. The build rewrote the 4 owner TMP font assets; restored from backup,
all 13 owner files match.

Values read from the player (camera's Volume stack, every camera's URP data). Settings changed with
`SettingsActions.Set` (the call the menu makes); the pause-menu path by mouse is in the two clips below.

| Level | Setting | Shown exposure | Expected | Result |
|---|---|---|---|---|
| 3 | brightness 0 -> +1 | 0 -> 1 | level has no exposure | PASS |
| 3 | motion blur 0.5 | 0.5 | 0.5 | PASS |
| 3 | software AA FXAA (hardware MSAA off) | FXAA on all 6 cameras | every camera | PASS |
| 5 (three global volumes) | brightness +1 / 0 / -1 | -0.08 / -1.08 / -2.08 | level -1.08 + offset | PASS |
| 10 start | brightness +1 | 1.35 | level + 1 (so level 10 is 0.35, not read separately) | PASS |
| 10 tunnel (camera inside, local volume) | +1 / 0 / -1 | 0 / -1 / -2 | tunnel -1 + offset | PASS |
| 3 death screen (priority 200, exposure 0) | brightness 1.84 | 1.84 | 0 + 1.84 | PASS |
| 3 win screen (exposure -1) | brightness 1.84 | 0.84 | -1 + 1.84 | PASS |

Blur 0.5 and FXAA carried into levels 5 and 10. Stills: `check-c/stills/` (sheet: `build_walk_sheet.png`); the tunnel
gets darker at each lower value and stays darker than level 10's open road.

Player.log: no Settings error or warning, no Steam write allowed. Errors seen: `InvalidOperationException: Invalid
target player` from BroAudio `SoundManager.RemoveFromPreventer` (audio plugin, not this ticket) and Steam init failed
(Steam closed on purpose).

Owner clips (pause menu, mouse clicks in the dev player):
- `videos/level10_tunnel_brightness_pause_menu.mp4`: camera in the tunnel, Game Brightness low -> high -> middle.
- `videos/level3_high_brightness_death_and_win.mp4`: brightness set high in the pause menu, bomb death, restart, win.
