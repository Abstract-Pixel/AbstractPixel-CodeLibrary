START-READ: ~95k (CHECKER.md, VERIFY.md, ticket, PIPELINE.md, TRAPS.md, BUILD-NOTES.md, code under review)

# A4 checks (checker, Sonnet high)
Library main 48e1199e (builder e3b6ee7a plus 3 checker commits). Lab config move: Lab commit 62fc92a.

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | TEST | PASS | 48e1199e | grep `Resources.Load` in Modules/SaveSystem: none. SaveSystemConfigSourceTests. EditMode 469/469 (my run, after my edits) | Modules/SaveSystem/Runtime/Config/**, Runtime/Core/SaveStartup.cs |
| 2 | TEST | PASS | 48e1199e | PreloadedAssetsListTests (4), SaveSystemConfigAssetsTests.EnsurePreloaded_* | Editor/Config/**, Core/Editor/PreloadedAssetsList.cs |
| 3 | TEST | PASS | 48e1199e | SaveSystemConfigAssetsTests.MoveOutOfResources_* (GUID kept, preloaded) | Editor/Config/** |
| 4 | PLAY | PASS (buttons called as code, no mouse click; see report) | 48e1199e | stills/check-row4-s01-1, s01-2, s03-1, s03-2; Lab config GUID 8e91af49 in Assets/Settings/SaveSystem | Runtime/Config/**, Runtime/Core/SaveStartup.cs |
| 5 | LOOK | PASS | 48e1199e | stills/check-row5-hierarchy-5-states.png, check-row5-prefs-480-3-states.png, check-row5-prefs-1200-*.png | Editor/HierarchyBadge/**, Editor/Preferences/** |
| 6 | BUILD | NEEDS BUILD (mega A exit checker, AX4) | - | steps in BUILD-NOTES.md "Not checked" | - |

Other results: lint `--module SaveSystem --all` 0 (257 files) after my edits. PlayMode 34/34 and samples 13/13 (my run, before the last text edits; those touch strings and docs only). Compile 0 errors.
