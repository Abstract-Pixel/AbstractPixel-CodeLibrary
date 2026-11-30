| Id | Check | Result | Commit | Tool | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| S2-0 | Rally compiles in Unity 6.3 with 0 errors | PASS | lib 6c79128 (rally-save-v1) | Unity 6000.3.15f1 | n/a | Modules/GameManagement/Runtime; Modules/SaveSystem | recompile_status failed:false; before: 20 errors CS0246/CS0103 in Rally save v1 code on 4b836e1 |
| S2-1 | Steam closed before any run (safety) | BLOCKED | n/a | tasklist | n/a | n/a | steam.exe and steamwebhelper.exe running at 15:08; no run started |
| S2-2 | Steam guard class covers Editor Play and Development builds | PASS | n/a | read SteamWriteGuard.cs | n/a | Steam/SteamWriteGuard.cs | blocks leaderboard upload and achievement/stat writes unless toggle or -allowSteamWrites; toggle absent |
| S2-3 | parity_menu default mode | FAIL | lib 6c79128 | Rally Editor | probe gamepad | GameManagement/Runtime | main menu top state Play, baseline Start; TIMEOUT step 4; suspect owner catalog order |
