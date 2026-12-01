# Checks: ticket 14 stage 1 (builder, one pass)

| # | Check | Result | Evidence |
|---|---|---|---|
| 1 | Compile of the Lab (Unity 7) | PASS | Console had no GameManagement error after `script recompile`; the docs assembly dll is newer than its newest source |
| 2 | 15 new docs tests | PASS | 15 of 15 |
| 3 | Full module EditMode tests | PASS | 567 of 567 |
| 4 | Scene docs tests (guard) | PASS | 31 of 31 |
| 5 | Lint | PASS | `lint_gm.sh`: 19 files, 0 errors, 0 warnings |
| 6 | Menu opens the window | PASS | `ExecuteMenuItem` then window title "Game Management documentation" (through `script eval`, not a mouse click) |
| 7 | `GameManagementDocs.Open(topic)` opens the window | PASS | same eval, one window |
| 8 | Quality tests fail on a seeded bad page | PASS | `TheSeededBadPageFailsTheWordingAndAccuracyRules` |
| 9 | Five real clicks (settings "?", a problem row, onboarding, inspector, Preferences) with stills | UNVERIFIED | not run, context limit |
| 10 | Window docked, after script reload, 480/760/1200 px | UNVERIFIED | not run |
| 11 | Rally 6.3 compile | UNVERIFIED | not run |
