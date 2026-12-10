# 33: Game Management onboarding EditMode tests fail in GmStrangerTest

Checker-only ticket (no builder), 2026-12-10. Bug B31-1 from `Sessions/31-auditor/CHECK-REPORT.md`; ticket 24 and the
2026-12 audit listed the same kind of failure.

## Do
1. In `../GmStrangerTest` (6000.7.0f1, library clone fast-forwarded to library main), run the whole Game Management
   EditMode suite once. Write the counts.
2. For each failing test, find the real cause with evidence (message, the file it reads, what is in the project).
3. If a test depends on what happens to be in the project's Assets, make it set up and clean up its own files.
   If the code is wrong, fix the code. Never weaken or delete a test to make it pass.
4. Rerun the whole suite; write the counts before and after.
5. Readable code, no var, zero new warnings. Commit by path with "33:" first; fast-forward only the GmStrangerTest clone.

## Rows
| Id | Kind | What |
|---|---|---|
| R1 | TEST | `OnboardingBuilderTests.CopiedMenus_KeepTheLibraryNamesAndPointAtTheirState` passes |
| R2 | TEST | `OnboardingBuilderTests.Find_PrefersTheProjectsSettingsOverAPackageSample` passes |
| R3 | TEST | `OnboardingBuilderTests.UseMyOwn_WithAnInactiveRoot_SaysTheReactorCannotRun` passes |
| R4 | TEST | `OnboardingBuilderTests.UseMyOwn_WithAPrefabThatAlreadyHasAReactor_LeavesItAsItIs` passes |
| R5 | TEST | `OnboardingMenuButtonTests.SettingsMenu_BackLeavesSettings` passes |
| R6 | TEST | Whole GM EditMode suite: no failure; counts before and after |

## Result (checker, 2026-12-10)
| Row | Result | Evidence |
|---|---|---|
| R1–R5 | PASS | Each passes in GmStrangerTest; cause per test in `Sessions/33-tests/CHECK-REPORT.md` |
| R6 | PASS | GM EditMode before 600 passed / 5 failed / 1 skipped; after 605 / 0 / 1. Settings EditMode 313/313 |

Cause: all five read what GmStrangerTest already had in Assets (its own Settings menu copy and its own Game Management
settings). No code bug. Fix: the setup's search for an existing Settings screen can be narrowed
(`SettingsScreenHook.SearchFolders`, passed through `ISettingsScreenMaker.MakeSettingsScreen(folder, searchFolders)`),
and the tests narrow it to their own folder; the Find test preloads the package sample itself. Decision logged: interface
change instead of a new GM-tests-to-Settings asmdef reference (allowlist needs the owner's OK). B31-1 FIXED. VERDICT: PASS.
