START-READ: 114905
| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| A1 | Module EditMode tests 449/449 | PASS | c734a71 | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Runtime Modules/GameManagement/Tests | console TestResultCollector |
| A2 | Lab compile clean after merge | PASS | c734a71 | 7.0 | none | Modules/GameManagement/Editor Modules/SceneManagement/Editor | wait_compile FRESH, compilationFailed false |
| A3 | Lint on changed files | PASS | c734a71 | n/a | none | Modules/GameManagement/Editor | one old error, HelpEditors folder 9 scripts, not mine |
| A4 | Setup last page shows manual steps and TMP warning by eye | UNVERIFIED | c734a71 | 7.0 | none | Modules/GameManagement/Editor/Onboarding | not looked at |
| A5 | Compile without Timeline package | UNVERIFIED | c734a71 | 7.0 | none | Modules/SceneManagement/Editor/Documentation | guard read, not run |
| A6 | Rally compile | NOT CHECKED | c734a71 | 6.3 | none | Modules/GameManagement | Rally still on 4b836e1 |
