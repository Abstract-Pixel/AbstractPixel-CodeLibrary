| Id | Check | Result | Commit | Tool | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| S2-0 | Rally compiles in Unity 6.3 with 0 errors | PASS | lib 6c79128 (rally-save-v1) | Unity 6000.3.15f1 | n/a | Modules/GameManagement/Runtime; Modules/SaveSystem | recompile_status failed:false; before: 20 errors CS0246/CS0103 in Rally save v1 code on 4b836e1 |
| S2-1 | Steam closed before any run (safety) | BLOCKED | n/a | tasklist | n/a | n/a | steam.exe and steamwebhelper.exe running at 15:08; no run started |
