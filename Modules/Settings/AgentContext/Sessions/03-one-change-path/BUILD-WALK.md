# 03 One change path: Rally build walk (checker part B, 2026-12-03)

Build: Rally development player, Mono, one level, `Builds/SettingsDogfood/Dev` (copy of BuildOneLevelPlayer with the
output path changed: `build-walk/BuildSettingsDogfood.cs.txt`). Rally HEAD 4fa94bf4b, library 7c878e3f. Succeeded,
0 errors, 0.8 min. Backend, development toggle, stripping and the Pipeline config were restored by the script
(`git status ProjectSettings`: clean). Steam closed for every run.

The build emptied three of the owner's uncommitted font/material files (TRAPS.md); I put them back from my backup.
All 9 owner asset hashes match the pre-build ones.

Values were read inside the player over the Pipeline runtime (HTTP eval, reflection): `build-walk/rt.sh`, outputs
`build-walk/*.txt`. Changes went through the new public call `SettingsActions.Set<T>`.

| Step | Result | Evidence |
|---|---|---|
| 1 First launch, no save | PASS: `HasLoaded` True in MainMenu, all 31 Settings at Defaults, no Settings error in Player.log | walk1-fresh.txt, run 1 log |
| Ticket: no Settings Manager object in the player | PASS: 0 `SettingsManager` components; the hidden `Settings Runner` exists | walk1-fresh.txt |
| 2 Resolution 1280x720 + Windowed, then 1920x1080 + Fullscreen | PASS: Screen read back 1280x720 Windowed, then 1920x1080 FullScreenWindow | console output in session log |
| 2 Preset Low, VSync, master 0.5 | PASS: preset Low gives quality 0 and 30 FPS; VSync on after it turns the preset to Custom (preset rule); master 0.5 | walk3-changed.txt, still |
| Ticket: slider drag writes at most twice | PASS: 15 `Set` calls of master volume over about 4 s; `Global/Settings.json` time stamp changed once | drag-mtimes.txt |
| Ticket: save on quit | PASS: VSync changed and quit in the same call (no 1 s wait); file holds `"VSyncSetting":1` | run 1 |
| 4 Quit, launch again | PASS: every changed value back, `HasLoaded` True at the first read | walk4-relaunch.txt |
| Ticket: Settings exist from the first scene; WhenLoaded after the read | PASS by evidence: at relaunch the first read in MainMenu already shows the saved (non-Default) values and `HasLoaded` True. The exact first-`Awake` moment cannot be read from outside the player; the Lab PlayMode test covers it | walk4-relaunch.txt |
| 5 Player.log | PASS: no `[Settings]` error or warning, no exception, no Steam write allowed (both runs) | run 1, run 2 logs |
| Owner save restored | PASS: sha1 of all 20 files match backup `save-backup-s03chkB-20261203-201548` | |

Limits (said plainly): values were changed with `SettingsActions.Set` through eval, not with a gamepad in the menu
(part A did the menu walk with real gamepad input in Play mode). Quit used `Application.Quit`, not the menu's Quit
button. The "drag" was repeated `Set` calls, which is what a Row does while a slider moves.

Notes (no bug): after relaunch with preset Custom the quality level is 1 (it was 0 right after choosing Low). Custom
seems to use the Medium quality asset with the saved pieces on top. Older than this ticket (preset logic unchanged);
worth one look by the owner. `AudioListener.volume` stays 1 because Rally plays audio through BroAudio.
