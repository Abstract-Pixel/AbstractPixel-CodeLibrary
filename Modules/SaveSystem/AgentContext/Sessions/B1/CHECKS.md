# B1 checks (checker, 2026-12-02)
| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | TEST | PASS | ab51ec2d3 | V1-FEATURES.md | Rally save call sites |
| 2 | TEST | PASS | 788824fb4 | console-rally-2.json; my Play 2026-12-02 00:30: no compile error, no save warning | Rally save call sites, SaveSystem/Runtime |
| 3 | TEST | PASS | 788824fb4 | grep-row3.txt; checker regrep: only a GameObject named "SaveManager" in ManagerBootScene and a .md plan | Rally save call sites |
| 4 | PLAY | PASS (weaker angles: settings, rebind and achievement set by eval not UI; gamepad only; progress file written, not read back in Play) | 788824fb4 | BUILD-NOTES batch 3b; b1_save_finish 14/14; real save restored, hashes match | catalog, save call sites |
| 5 | TEST | PASS (10 KNOWN) | 788824fb4 | BUILD-NOTES batch 2; RunTimeRulesTests expects S62/A66/B69, cutoffs changed in f8c7c0155 "level balncing" 2026-11-09, file not touched by B1 | Rally tests |
| 6 | TEST | PASS | - | SteamWriteGuard.cs 14b803ab..., SteamWriteGuardMenu.cs 8b8ada3b... equal to rally-hashes-b2-before.txt; real save restored, 6 hashes equal (LocalLow/.../SaveFiles.checker-backup-20261202-002930.hashes) | - |
