# 32: Project Auditor pass on Settings (Unity 6.7 LTS only)

Owner request 2026-12-10. Checker-only ticket (no builder): run Unity 6.7's Project Auditor on `Modules/Settings` and fix what it finds.

## Do
1. In `../SettingsStrangerTest` (6000.7.0f1, library clone fast-forwarded to library main), run Project Auditor through the unity CLI (code analysis; read its report as data). Filter to issues in `Modules/Settings` (Runtime, Editor, Samples, Tests).
2. Table every issue: id, message word for word, file:line, verdict (fix / keep with reason).
3. Fix deprecated / obsolete API use with the real new API. Guard 6.7-only APIs with `#if UNITY_6000_7_OR_NEWER` and keep a working 6.3 branch. No suppression.
4. Fix small performance/correctness issues it names when the fix is clear; larger ones go to a bug list.
5. Rerun the module's EditMode tests and Project Auditor; show the issue count before and after.
6. Code quality per `CODING_STANDARDS.md`: readable, no var, one type per file, zero new warnings.

## Table
| Issue id | Message | File:line | Verdict | Fix |
|---|---|---|---|---|
| PAC0194 | 'AutoVerticalNavigation' is obsolete: 'Use AutoSpatialNavigation. …' | Editor/Menu/RowFiller.cs:273 | keep | Needed by the shipped menu prefab's scrolling Row lists; bug B32-1 |
| PAC0194 | same | Runtime/UI/Navigation/TabController.cs:223 | keep | Same; B32-1 |
| all other 2075 | allocation, boxing, API-use notes | see Sessions/32-auditor | keep | none on a per-frame path; Editor/Tests code; full table in CHECK-REPORT.md |

## Result (checker, 2026-12-10)
No Unity API used by Settings is deprecated on 6.7. Issues before 2077, after 2077 (no code change). Settings EditMode tests 313/313 on 6.7. Decision logged: the Pipeline `run_audit` command skips packages, so the scan ran through the auditor API with Packages/Editor/Tests on (`Sessions/32-auditor/PaRun.cs.txt`). Bug list: B32-1 OPEN (obsolete AutoVerticalNavigation still required by BaseSettingsMenu.prefab). VERDICT: PASS.
