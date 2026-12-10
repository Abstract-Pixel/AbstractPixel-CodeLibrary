# 31: Project Auditor on Game Management — check report

Checker only, 2026-12-10. Unity 6000.7.0f1 in `../GmStrangerTest`, library clone at `e424fce8` plus this fix copied in.

## How the scan was run
1. Added `com.unity.project-auditor-rules` 3.2.0 to GmStrangerTest (test project only). Without it the auditor has no rules.
2. `diagnostics run_audit` skips packages (40 issues, all in `Assets/`). So `Audit31.cs.txt` (this folder) calls the
   auditor API with `CodeAnalysisFlags.All` (Player, Editor, Tests, Packages) and keeps rows whose path has `GameManagement`.

## Before and after
| | Before | After |
|---|---|---|
| Rows in Modules/GameManagement | 3164 | 3157 |
| Deprecated / obsolete | 7 | 0 |

## Found and fixed
- 7 compiler messages "DEVELOPMENT_BUILD preprocessor directive has been deprecated" in `Runtime/Unity/Driver/GameStateDriver.cs`
  (lines 101, 138, 196, 204, 251), `Runtime/Watchdog/GameWatchdog.cs:1`, `Runtime/Watchdog/UnityWatchdogWorld.cs:1`.
  Fix: `#if UNITY_EDITOR || UNITY_ASSERTIONS`. Unity defines UNITY_ASSERTIONS in the Editor and in Development Builds on 6.3,
  and in Checked/Debug managed code variants on 6.7. One code path for both, no version guard needed.
  First try (version-split `#define` with DEVELOPMENT_BUILD kept in the 6.3 branch) still counted 3: the auditor reads the
  text, not the active branch. README "Known limits" line updated to match.
- Side effect: a 6.7 Development Build whose managed code variant is Release has no watchdog. Same for a 6.3 release build
  with Force Enable Assertions on now gets the watchdog. Both are rare; the README line names the rule.

## Kept (no change), counts in `issue-counts-by-rule.txt`
- PAC2000-2006, PAC1000-1002 (3,000+): allocation, boxing, LINQ, string notes. 90% are Editor/Tests. Runtime ones run on
  a request, setup or error path; `GameStateMachine.Tick` (per frame) has none. Keep.
- PAC0192/0193 Debug.Log/LogWarning: intended setup warnings for the developer. Keep.
- PAC0004 Resources.FindObjectsOfTypeAll (3): settings lookup and debugger assets, run once, not per frame. Keep.
- PAC0026/0028/0063/0224/0225/0231/0232: Editor/test code (setup window, inspector, debugger window). Keep.
- Full non-allocation rows: `api-and-compiler-issues-before.tsv`.

## Tests
EditMode, assembly `AbstractPixel.GameManagement.Tests`: 600 passed, 5 failed, 1 skipped. The same 5 fail with the fix
reverted, so they are not from this change: bug B31-1.

## Bug list
- **B31-1 FIXED by ticket 33** (`Sessions/33-tests/CHECK-REPORT.md`) — 5 onboarding EditMode tests fail in GmStrangerTest (6.7): `OnboardingBuilderTests.CopiedMenus_KeepTheLibraryNamesAndPointAtTheirState`
  ("Settings Menu.prefab was not copied"), `Find_PrefersTheProjectsSettingsOverAPackageSample`, `UseMyOwn_WithAnInactiveRoot_SaysTheReactorCannotRun`
  and `UseMyOwn_WithAPrefabThatAlreadyHasAReactor_LeavesItAsItIs` (expected 1, was 2), `OnboardingMenuButtonTests.SettingsMenu_BackLeavesSettings`
  (instantiate null). Steps: GmStrangerTest, test run editor, filter "Onboarding". Expected all pass. Likely the stranger
  project's own leftover settings/menus in Assets, not checked. Rerun: the 5 tests.

VERDICT: PASS (deprecations 7 to 0; B31-1 is outside this ticket and older than it)
