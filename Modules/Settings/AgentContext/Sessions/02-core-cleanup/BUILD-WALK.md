# 02 Core cleanup: Rally build walk (checker part B, 2026-12-03)
Build: Rally development player, Mono, one level, `Builds/SettingsDogfood/Dev` (BuildOneLevelPlayer copy, output path changed).
Rally HEAD 045ea3011, library clone ad74ddce. Backend, development toggle, stripping and the Pipeline config restored after
(`git status ProjectSettings`: only the owner's own ProjectSettings.asset change, hash unchanged). Steam closed all runs.
Values read from inside the player with `eval` (reflection: `SettingsManager.CaptureData`, `Screen`, `QualitySettings`):
`build-walk/*.txt`, scripts `build-walk/dump.cs`, `change.cs`.

| Step | Result | Evidence |
|---|---|---|
| 1 First launch, no save | PASS: 31 Settings incl. Rally's CarVolume and RunTimer, defaults; no Settings error | walk1-fresh.txt, Player.log run 1 |
| Ticket row: owner's shipped save (copy) in the player | PASS: every one of the 31 values equals SettingsProfile.json; old file kept in `Backups/v1-original` | walk2-owner.txt |
| 2 Change resolution 1280x720, Windowed, VSync, preset Low, master 0.5 | PASS: Screen 1280x720 Windowed, quality level 0; preset Low also set VSync 0 and 30 FPS (preset rule) | walk3-changed.txt |
| 4 Quit, launch again | PASS: every value identical; file holds `"ResolutionSetting":"1280 x 720"` | walk4-relaunch.txt |
| 5 Player.log | PASS: no `[Settings]` error or warning, no missing Setting type, no Steam write allowed | runs 1-3 |
| Owner save restored | PASS: hashes match backup s02chk-20261203-154914 | |

Limits (said plainly): values were changed through the Settings face (`TrySetFromBoxed` + apply + `SaveActions.Save`),
not by gamepad in the menu: part A did the menu walk with real gamepad input in Play mode. No stills from the player
(values read back instead). Quit used `Application.Quit` via eval, not the menu's Quit button.

Notes: saved Screen Mode 0 = Exclusive Fullscreen, but the player runs Borderless. Unity has no exclusive fullscreen on
DirectX 12, so it falls back. Not a Settings bug; the menu still says "Exclusive Fullscreen".
