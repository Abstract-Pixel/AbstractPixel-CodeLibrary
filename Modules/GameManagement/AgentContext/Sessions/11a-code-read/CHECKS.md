# 11a checks (builder b-rows, checker c-rows)

Read-only ticket: no code changed, so no row needs a Play pass. Rows about tables are `none` input; rows that ran machine code are `code call` and say so.

| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| b1 | Both files exist | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | `FAILURE-SCENARIOS.md`, `WORKFLOW-SCENARIOS.md` |
| b2 | Every area 1 to 10 has a section | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | table "By area: what was read" |
| b3 | Every failure row has a `file:line` | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | F01 to F29; checker added lines to F30 |
| b4 | F01 written first, high, names the requester that fires when and why nothing asks again | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | F01 and F30 |
| b5 | Cited lines match source | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | builder sampled 14; checker 8 more (F06, F10, F11, F16, F07, F08, F13) |
| b6 | Severity count at the top; clean list present | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | 11 high, 11 medium, 8 low |
| b7 | Workflow groups a to g covered, each with steps, expected, bug sign | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | W01 to W71 |
| b8 | No code changed | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | `git status` of the library: only this folder (and the orchestrator's `ORCH-STATE.md`) |
| b9 | Top five rows reproduced | PASS | 0b8f87a | Unity 7 (Lab) | code call | Modules/GameManagement/Runtime Modules/GameManagement/Editor | F01, F02, F04, F05 by scratch EditMode tests on the real machine and test rig (deleted); F03 by reading the asmdef. Not a Play run: the five are machine rules |
| b10 | Rally scene order for F01 (does a level's Play request fire before the active scene change) | UNVERIFIED | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | needs a Rally run, ticket 11f. Data read: levels 5 to 13 have no `SceneStartRequester` (F30) |
| b11 | Compile and module tests | PASS | 0b8f87a | Unity 7 (Lab) | code call | Modules/GameManagement/Runtime Modules/GameManagement/Editor | 293 of 293 module EditMode tests passed after the scratch test was deleted; no code changed, so no lint run |
| c1 | Eight more citations checked against source | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | F10 `BackRequester.cs:43`, `InputToggleRequester.cs:25` read as claimed |
| c2 | The twelve ticket 11c2 cases all appear in W33 to W44 | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | case 3 disagrees with W35: added as W71 |
| c3 | Owner's files unchanged | PASS | 0b8f87a | none | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | `DebugDataBase.asset` and `Assets/GameManagement/` hashes equal before and after. `ProjectSettings.asset` got the known dead preload line from the test run; removed (diff against HEAD empty) |
