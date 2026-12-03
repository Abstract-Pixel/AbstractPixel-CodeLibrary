# Checks: 03-one-change-path (checker part A, 2026-12-03)

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| tests-edit | TEST | PASS | 7c878e3f | `unity command test run --mode editor` AbstractPixel.Settings.Tests: 31/31 | Modules/Settings/Runtime Modules/Settings/Tests |
| tests-play | TEST | PASS | 7c878e3f | PlayMode AbstractPixel.Settings.PlayModeTests: 6/6 (both start orders, WhenLoaded once, drag write count, restart restore) | Modules/Settings/Runtime Modules/Settings/Tests |
| compile | TEST | PASS | 7c878e3f | wait_compile.sh lab and rally: FRESH, no errors | Modules/Settings/Runtime Modules/Settings/Editor |
| lint | TEST | PASS | 7c878e3f | lint_gm.sh since cc40c583: 26 files, 0 errors, 0 warnings | Modules/Settings/Runtime Modules/Settings/Editor |
| no-manager-in-scenes | TEST | PASS | 7c878e3f | grep of GUID 2a7d4779... in every Lab and Rally .unity/.prefab: none | Modules/Settings/Runtime |
| rally-walk-1 | PLAY | PASS | 7c878e3f | Settings opened by virtual gamepad, 5 tabs, rows named with values: check-a/stills | Modules/Settings/Runtime |
| rally-walk-2 | PLAY | PASS | 7c878e3f | Real d-pad: resolution 1680x1050, FOV 94, brightness 1.2, master 0.925, preset Medium (children followed), motion blur 0.3 (preset went Custom); Settings.json diffs | Modules/Settings/Runtime |
| rally-walk-3 | PLAY | PASS | 7c878e3f | New Play: values back (check-a/stills/s03_settings_graphics_display_reopened.png) | Modules/Settings/Runtime |
| rally-walk-4 | PLAY | PASS | 7c878e3f | Level 7 (the level the save offers; 2 and 9 not reachable unattended from level select): overlay postExposure -1+1.2=0.2, blur 0.3 in the volume stack | Modules/Settings/Runtime |
| rally-walk-5 | PLAY | PASS | 7c878e3f | Settings.json and its backup moved aside: Defaults (0, 0, 70, 1), HasLoaded true in level, no Settings error | Modules/Settings/Runtime |
| rally-drag-writes | PLAY | PASS | 7c878e3f | 3 s d-pad hold on FOV (120 to 40): Settings.json written once (mtime log) | Modules/Settings/Runtime |
| rally-build-walk | BUILD | PASS | 7c878e3f | BUILD-WALK.md, build-walk/ | Modules/Settings/Runtime |
