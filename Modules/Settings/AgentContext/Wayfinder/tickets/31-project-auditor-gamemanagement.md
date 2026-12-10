# 31: Project Auditor pass on Game Management (Unity 6.7 LTS only)

Owner request 2026-12-10. Checker-only ticket (no builder): run Unity 6.7's Project Auditor on `Modules/GameManagement` and fix what it finds.

## Do
1. In `../GmStrangerTest` (6000.7.0f1, library clone fast-forwarded to library main), run Project Auditor through the unity CLI (code analysis; read its report as data). Filter to issues in `Modules/GameManagement` (Runtime, Editor, Samples, Tests).
2. Table every issue: id, message word for word, file:line, verdict (fix / keep with reason).
3. Fix deprecated / obsolete API use with the real new API. Guard 6.7-only APIs with `#if UNITY_6000_7_OR_NEWER` and keep a working 6.3 branch. No suppression.
4. Fix small performance/correctness issues it names when the fix is clear; larger ones go to a bug list.
5. Rerun the module's EditMode tests and Project Auditor; show the issue count before and after.
6. Code quality per `CODING_STANDARDS.md`: readable, no var, one type per file, zero new warnings.

## Table
| Issue id | Message | File:line | Verdict | Fix |
|---|---|---|---|---|
| (compiler) | DEVELOPMENT_BUILD preprocessor directive has been deprecated. Please use one of the managed code variant directives (such as DEBUG, UNITY_ENABLE_CHECKS or UNITY_INCLUDE_INSTRUMENTATION) if different code paths are desired for different managed code variants. Checking for development build is possible at runtime using Debug.isDebugBuild. See the Conditional Compilation manual page for more details. | Runtime/Unity/Driver/GameStateDriver.cs:101, :138, :196, :204, :251; Runtime/Watchdog/GameWatchdog.cs:1; Runtime/Watchdog/UnityWatchdogWorld.cs:1 | fix | `#if UNITY_EDITOR \|\| UNITY_ASSERTIONS` (6.3 and 6.7, one path) |
| PAC2000-2006, PAC1000-1002 (3,000+) | allocation / boxing / LINQ / string notes | many, 90% Editor and Tests | keep | not per frame; `Tick` allocates nothing |
| PAC0192, PAC0193 (23) | Use of Debug.Log / Debug.LogWarning in '…' | Runtime setup warnings | keep | intended developer warnings |
| PAC0004 (3) | 'UnityEngine.Resources.FindObjectsOfTypeAll<…>' usage | GameManagementSettingsSource.cs:31, DebuggerOverlay.cs:114, a PlayMode test | keep | one-off lookups |
| PAC0026, 0028, 0063, 0224, 0225, 0231, 0232 | GetComponentsInChildren / AnimationCurve.keys / Instantiate / AddComponent / Object.name / FindAssets usage | Editor and Tests only | keep | Editor tools, not game frames |

Result (2026-12-10, checker): deprecated rows 7 → 0; all GM rows 3164 → 3157. Report and evidence: `Modules/Settings/AgentContext/Sessions/31-auditor/`. Bug B31-1 (5 onboarding tests already failing in GmStrangerTest) logged there.
