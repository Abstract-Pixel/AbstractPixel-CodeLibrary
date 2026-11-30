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
| B9 | Row 13 real Esc in Play opens and leaves Pause with the state setting only | PASS (see B2a-1) | see git log | 7.0 | none | Modules/GameManagement/Runtime/Requesters | appFocused False twice, no key reached the game |
| B10 | Setup last page list formatting (owner addition) | PASS (see B2a-3) | see git log | 7.0 | none | Modules/GameManagement/Editor/Onboarding | out of budget |
| B2a-1 | Row 13 REAL Esc in Play, Sample 01, PauseKey object OFF, Pause.ToggleAction = Menus/Pause (in memory): press1 Play>Pause timeScale 0, press2 Play timeScale 1, press3 Play>Pause timeScale 0, isFocused True before each press | PASS | 0b6eb85 | 7.0 | real key (Keyboard device, Input System) | Modules/GameManagement/Runtime/Requesters | console "ESC press1..3", script Tools/EscProof.cs.txt |
| B2a-2 | Same with PauseKey object ON: one press = one toggle (no double request) | PASS | 0b6eb85 | 7.0 | real key | Modules/GameManagement/Runtime/Requesters | console "ESC press1..3" same results |
| B2a-3 | Setup last page: numbered steps, 10 px between boxes, warning icon, left aligned; looked at 700 and 400 px wide (Editor only) | PASS | b89490b | 7.0 | none | Modules/GameManagement/Editor/Onboarding | setup-b2a-700.png, setup-b2a-400.png |
| B2a-4 | Module EditMode tests 458/458, lint 0 on changed files | PASS | b89490b | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Tests | test run |
| B2a-5 | Row 14 (a): 10 new tests (rules on/off, unlisted map untouched across a state change, no rules touches nothing, Own asset vs project asset, missing map warns, no asset warns and keeps, legacy list unchanged, rules beat legacy, keep, rule text, old state reads as legacy); module 468/468; lint 0 | PASS | 238c2ef | 7.0 | code call | Modules/GameManagement/Runtime/Machine Modules/GameManagement/Runtime/Unity | test run |
| B2a-6 | Row 14 (a) in Play with real keys, Rally state copy | UNVERIFIED | 238c2ef | 7.0 | none | Modules/GameManagement/Runtime/Machine | planned in B2b step (d) |
