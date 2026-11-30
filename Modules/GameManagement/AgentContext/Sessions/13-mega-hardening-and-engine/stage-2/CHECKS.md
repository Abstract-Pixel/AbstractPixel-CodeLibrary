| Id | Check | Result | Commit | Tool | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| S2-0 | Rally compiles in Unity 6.3 with 0 errors | PASS | lib 6c79128 (rally-save-v1) | Unity 6000.3.15f1 | n/a | Modules/GameManagement/Runtime; Modules/SaveSystem | recompile_status failed:false; before: 20 errors CS0246/CS0103 in Rally save v1 code on 4b836e1 |
| S2-1 | Steam closed before any run (safety) | BLOCKED | n/a | tasklist | n/a | n/a | steam.exe and steamwebhelper.exe running at 15:08; no run started |
| S2-2 | Steam guard class covers Editor Play and Development builds | PASS | n/a | read SteamWriteGuard.cs | n/a | Steam/SteamWriteGuard.cs | blocks leaderboard upload and achievement/stat writes unless toggle or -allowSteamWrites; toggle absent |
| S2-3 | parity_menu default mode | FAIL | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime | main menu top state Play, baseline Start; TIMEOUT step 4; suspect owner catalog order |
| S2-3 | parity_menu default mode | PASS | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime | after the committed catalog order replaced the owner's reorder (Play first state was the cause); supersedes the FAIL |
| S2-4 | Nine parity scenarios default mode vs baseline | PASS | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime | 9/9 PASS; diffs listed in PROGRESS.md (merged Settings intended) ; pause_quit 1 flake |
| S2-5 | Owner addition 3: old-list Rally states, same maps as before stage 1 | PASS (menu, pause) | lib 1741864 vs 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime/Machine/InputRules | topState, inputMaps, timeScale, cursor, menus SAME on both |
| S2-6 | SetToOne 1,2,5; P1-P8; R1-R8; owner additions 2, 2b; F30 proof | UNVERIFIED | n/a | n/a | n/a | n/a | not run, see Handover |
| S2-7 | SetToOne, scenarios 1 and 5 (parity_gameover) and 2 (parity_win) | PASS | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime/Machine/Effects | 60/60 and 48/48; same states, maps, cursor, ease as default; b2-evidence/*_setToOne.txt |
| S2-8 | Game over ease and win cursor same as pre-stage-1 code | PASS | lib 1741864 vs 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime/Machine | ease 0.6, 0.5x, 0 on both; win cursor Locked on both; earlier None was only the first snapshot |
| S2-9 | F30: Play in a level with no requester (level 6) after Next Level and after a second start from the menu | PASS | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime/Requesters | f30_level_replay 53/53; no Rally change needed |
| S2-10 | F30 for levels 5 to 13 in a dev player | UNVERIFIED | n/a | dev player | n/a | n/a | Scene 'level 6' is not in the build; Editor proof only |
| S2-11 | P1 to P7 flows | PASS | lib 6c79128 | dev player | queued gamepad, simulated keyboard | GameManagement/Runtime | b2-evidence/dev-player-flows.log |
| S2-12 | P4 pause by Esc and gamepad Start, East back (Rally committed setup) | PASS | lib 6c79128 | dev player | keyboard and queued gamepad | GameManagement/Runtime/Machine/InputRules | Esc and Start open and close Pause; East closes Settings then Pause; East in Play does nothing |
| S2-13 | Owner additions 2 and 2b with NO Input Toggle Requester | UNVERIFIED | n/a | n/a | n/a | n/a | see Handover item 3 |
| S2-14 | P8 and R1 to R8 | UNVERIFIED | n/a | n/a | n/a | n/a | not run |
| S2-15 | Nine parity scenarios in the dev player | Editor, because the runner is Editor code | lib 6c79128 | Rally Editor | n/a | n/a | see S2-4 |
| S2-16 | Watchdog silent in normal flows, dev player | FAIL | lib 6c79128 | dev player | n/a | GameManagement/Runtime/Watchdog | warns at the main menu: input maps UI+Player, state wants UI; Editor runs silent |
| S2-17 | Player log clean | FAIL | lib 6c79128 | dev player | n/a | n/a | PlayState not in the catalog (once); HUD Toggle warning; BroAudio exceptions |
| S2-18 | Final restore: owner catalog hash, fonts, save, ProjectSettings, Steam guard, no player, compile 0 errors | PASS | n/a | git, sha256 | n/a | n/a | PROGRESS.md Builder 2 report |
| S2-19 | Owner additions 2 and 2b: Pause opens and closes by the state's own Toggle (Esc, gamepad Start), East closes Settings and Pause only, never opens, no requester in the scene | PASS (Editor, not dev player) | lib 8573468 fix applied by hand in Rally clone | Rally Editor | probe gamepad, simulated keyboard | GameManagement/Runtime/Requesters/KeyPresses | own_toggle_13 56/56; b3-evidence; first run FAIL before the fix |
| S2-20 | Loading-scene pause spam with the state's own Toggle | PASS (Editor) | same | Rally Editor | probe gamepad | GameManagement/Runtime/Requesters/KeyPresses | parity_loading_pause_spam 65/65 |
| S2-21 | Stacked case: Play key with Pause open leaves Play alone | UNVERIFIED in Rally (no Play key); library tests only | lib 8573468 | Lab EditMode | n/a | Requesters/Shared/StateRequestRules.cs | StackedToggleKeyTests |
| S2-22 | Leave and Toggle on the same key (Start): open when closed, close once when open | PASS (module tests) | lib 8573468 | Lab EditMode | n/a | Requesters/KeyPresses/StateToggleInput.cs | 550 passed, 0 failed |
| S2-23 | Watchdog warning at main menu in the dev player: cause | FOUND, not proven in a player; old behaviour; Rally data | lib 6c79128 vs 1741864 | dev player log, Editor | n/a | Rally RallyPauseRequest | PROGRESS builder 3 |
| S2-24 | PlayState not in catalog in the dev player: cause | FOUND by config (Addressables scene, state not Addressable), bundle not opened; Rally data | lib 6c79128 | dev player log | n/a | Rally Addressables groups | PROGRESS builder 3 |
| S2-25 | P8 and R1 to R8 | UNVERIFIED, goes to OWNER-WALK | n/a | n/a | n/a | n/a | not run |
| S2-26 | Final restore builder 3: catalog hash, fonts, save, ProjectSettings, Steam guard, no player, compile | PASS | n/a | sha256, git | n/a | n/a | PROGRESS builder 3 |
