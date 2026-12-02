# V1 parity, development player (Mono, dev build, Steam closed). Shots in shots/, logs Player-run1..3.log
Evidence base: player started on a copy of the real v1 save (converted on first start: Player-run1.log "Converted 4 v1 save files").
| V1-FEATURES line | Result | Evidence |
|---|---|---|
| Config: AutoSetUp first profile | PASS | new profile 69c764 made and opened on its own; SaveSystemMetaData.json |
| Config: boot scenes ignored | PASS | no scene file for ManagerBootScene/GameBootScene in GameProfile.json |
| Config: five categories / no encryption / no backups | PASS | files: GameProfile, Ghosts (profile), Achievements, Settings, SaveSystemMetaData (global); Backups/ holds only the v1 copy |
| Level progress (unlocked, completed, times, last played) | PASS | shots/04: Level8 (v1 scene "Level 7") best 00:35.1, S rank, same as v1 Profile.json 35.1987 / rank 4 |
| Level finish writes only the game file | PASS | GameProfile.json 09:25:16, Ghosts.json later at scene change 09:25:48 |
| Level finish progress after relaunch | PASS | shots/12: Level1 best 00:41.5, S rank after quit and relaunch; level 6 unlocked |
| Run leaderboard (My Runs) | PASS | shots/05 (1 converted v1 run), shots/13 (two runs after relaunch) |
| Leaderboard duplicate repair on load | NOT CHECKED | covered by B2 tests, no duplicate data in this save |
| Ghosts: best ghost per level | PASS (weak) | Ghosts.json 316 KB written at scene change; relaunch: GhostPlayer/CarGhost active in level (shots/14). Ghost car not seen driving: a visible race with the ghost is NOT POSSIBLE UNATTENDED here |
| Ghosts written behind loading screen or on quit only | PASS | Ghosts.json time 09:25:48 = scene change, after finish at 09:25:16 |
| Old ghost in Profile.json moved to ghost library | PASS | converted Ghosts.json from v1 Ghosts.json; v1 had no ghost inside Profile |
| Input rebinds | NOT POSSIBLE UNATTENDED | the real save has no Input.json; changing a rebind needs the rebind UI with a real pad (owner walk sheet) |
| Achievements (local record) | PASS (weak) | Achievements.json converted; log "[Achievements] Steam is not running. Using the local save". Unlock not triggered |
| Achievements: no overwrite before load | PASS | converted file kept v1 timestamp 2026-11-23 after 3 runs |
| Settings | PASS | checker run 3, Steam closed: menu shows v1 values (FOV 64% = v1 FOVSetting 70, brightness 0, vsync off) shots/c21-settings.png; mouse click FOV -> 96%, Esc wrote Settings.json FOVSetting 99.1 (shots/c22-crop.png). Relaunch (run 4): still 96% shots/c23-crop.png |
| Boot scenes ignored, AutoSetUp, repeated leaderboard repair | see lines above | |
| Editor tools (Clear My Local Runs, probes) | NOT CHECKED | Editor only, not part of the player |
Keyboard: PASS (L, Q keys, shots 05/06). Pointer clicks on Play, Play Level, Main Menu: PASS. Gamepad: only through the Editor scenario f30_level_replay (ProbeGamepad), PASS 53/53. Real pad: owner.
Result: no FAIL.
| Input rebinds (second checker, run 5-6) | PASS | keyboard CarRecovery R->T and pad Y->X through the rebind UI, Global/Input.json saved, both kept after relaunch (CHECKS.md "Second checker") |
| Achievements state | PASS | converted file = v1 (12 unlocks, 4 stats); game loaded "12 unlocked, 4 stats" |
| Gamepad menu + rebind | PASS (virtual pad) | D-pad/A drive menus, pad rebind saved; real hardware pad not tried |
| Visible ghost race | NOT POSSIBLE UNATTENDED | v1 ghost is Level 7, not in the one-level dev build; converted ghost data identical to v1 |
