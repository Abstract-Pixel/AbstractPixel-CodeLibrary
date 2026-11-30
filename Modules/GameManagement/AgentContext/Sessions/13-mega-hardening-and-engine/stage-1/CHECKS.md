START-READ: 114905
| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| A1 | Module EditMode tests 449/449 | PASS | c734a71 | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Runtime Modules/GameManagement/Tests | console TestResultCollector |
| A2 | Lab compile clean after merge | PASS | c734a71 | 7.0 | none | Modules/GameManagement/Editor Modules/SceneManagement/Editor | wait_compile FRESH, compilationFailed false |
| A3 | Lint on changed files | PASS | c734a71 | n/a | none | Modules/GameManagement/Editor | one old error, HelpEditors folder 9 scripts, not mine |
| A4 | Setup last page shows manual steps and TMP warning by eye | UNVERIFIED | c734a71 | 7.0 | none | Modules/GameManagement/Editor/Onboarding | not looked at |
| A5 | Compile without Timeline package | UNVERIFIED | c734a71 | 7.0 | none | Modules/SceneManagement/Editor/Documentation | guard read, not run |
| A6 | Rally compile | NOT CHECKED | c734a71 | 6.3 | none | Modules/GameManagement | Rally still on 4b836e1 |
| B1 | START-READ 115k, batch B ctx at end ~175k | n/a | b828afd | n/a | none | none | get_usage |
| B2 | Module EditMode tests 453/453 | PASS | b828afd | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Runtime | test run |
| B3 | SaveSystem tests 396 pass, 1 old docs failure | PASS | b828afd | 7.0 | code call | Modules/SaveSystem/Runtime | glossary-data.js stale, not mine |
| B4 | Setup last page by eye | PASS | b828afd | 7.0 | none | Modules/GameManagement/Editor/Onboarding | setup-last-page.png |
| B5 | Row 13 real key in Play | UNVERIFIED | b828afd | 7.0 | none | Modules/GameManagement/Editor/Inspector | text only, no Play run |
| B6 | Inspector note by eye | UNVERIFIED | b828afd | 7.0 | none | Modules/GameManagement/Editor/Inspector/Lists | not looked at |
| B7 | Lint on changed files | PASS | b828afd | n/a | none | Modules/GameManagement/Editor | only old folder-size errors |
| B8 | Row 13 state toggle: 6 EditMode tests (open and leave, rank refusal, no action no listening, requester plus state one press, always-on map, broken action warns) and module tests 458/458 | PASS | see git log | 7.0 | code call | Modules/GameManagement/Runtime/Requesters Modules/GameManagement/Runtime/Unity/Driver | test run |
| B9 | Row 13 real Esc in Play opens and leaves Pause with the state setting only | UNVERIFIED | see git log | 7.0 | none | Modules/GameManagement/Runtime/Requesters | appFocused False twice, no key reached the game |
| B10 | Setup last page list formatting (owner addition) | NOT DONE | see git log | 7.0 | none | Modules/GameManagement/Editor/Onboarding | out of budget |
