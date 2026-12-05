| id | kind | result | commit | evidence | Stale if |
|---|---|---|---|---|---|
| state | TEST | PASS | 35dc93af | CHECK-REPORT "State" | Modules/Settings/Editor, Modules/Settings/Tests |
| 1 | LOOK | PASS (B2 open) | 35dc93af | stills/ca-r1-* | Modules/Settings/Editor/Onboarding, EditorModules/Onboarding |
| 2 | TEST+PLAY | PASS (B1 open) | 35dc93af | stills/ca-r1-f0*, suite | Modules/Settings/Editor/GameCopy, Modules/Settings/Editor/Onboarding |
| 3 | LOOK | PASS | 35dc93af | stills/ca-r3-settings-page-no-registry.png | Modules/Settings/Editor/SettingsPage |
| 4 | PLAY | PASS | 35dc93af | stills/ca-r4a-*, CHECK-REPORT row 4 | Modules/Settings/Editor/GameCopy, Modules/GameManagement/Editor/Onboarding |
| 5 | TEST | PASS | 35dc93af | SettingsOnboardingTests | Modules/Settings/Editor/Onboarding/SettingsOnboardingAutoOpen.cs |
| 6 | LOOK | PASS | 35dc93af | README.md, GLOSSARY.md | Modules/Settings/README.md |
| 7 | OWNER | DONE | 35dc93af | videos/09d-settings-setup-clean-to-play.mp4 | Modules/Settings/Editor/Onboarding |
| B-state | TEST | PASS | c77699c8 | CHECK-REPORT "Checker B": compile 0 errors, Settings EditMode 154/154 with a copy in the project, lint 25 files 0/0 | Modules/Settings/Editor, Modules/Settings/Tests |
| 1 (B2 rerun) | LOOK | PASS | c77699c8 | stills/cb-rail-folder-480/760/1200, cb-made-480/760, cb-fillrows-480/760 | Modules/Settings/Editor/Onboarding |
| 2 (B1 rerun) | TEST+LOOK | PASS | c77699c8 | CreateSettingsSummaryTests, stills/cb-allset-820, cb-fillrows-480 | Modules/Settings/Editor/GameCopy, Modules/Settings/Editor/Onboarding |
| review | REVIEW | PASS | c77699c8 | CHECK-REPORT "Readability review" | Modules/Settings/Editor/Onboarding, Modules/Settings/Editor/GameCopy |
