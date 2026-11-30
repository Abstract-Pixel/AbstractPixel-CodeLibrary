# 11d Player walk in the Lab, domain reload off

> **2026-11-30: CUT.** Not run. See ticket 13 for why.

Type: implement      Blocked by: 11c2
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 200000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Sample 01 flows by three input kinds, plus reload tests.

## Read first

- `../../PIPELINE.md`, `../../Sessions/11a-code-read/WORKFLOW-SCENARIOS.md` (groups e and f),
  `../../Sessions/11c2-developer-checks/HANDOFF.md`, `../../Sessions/11b-fixes-and-random-tests/HANDOFF.md`.
- `Samples/01 Minimal Game` (scenes, scripts, its PlayMode flow test), `Tests/Unity/GameStateDriverTests.cs`.

## Must-haves

1. **Every player flow in Sample 01** by keys, by gamepad and by mouse (UI buttons through pointer events), one flow per
   row in `WORKFLOW-SCENARIOS.md` group e: start, play, pause (Esc, Start button, left Share), resume, settings from
   pause, Back one step and Back with `alsoLeave`, game over after its delay, restart, win, main menu. After every step
   check what the player sees: which menu shows, time scale, cursor, enabled maps. The Lab Editor must be in the
   foreground (`focus_unity_project.ps1`) or the cursor-lock check fails.
2. **Domain reload off.** Two Play sessions in a row: the second produces the same journal sequence as the first. Every
   static in the module is reset (use the list from ticket 11a area 4). A script recompile during Play throws nothing,
   and menus still react afterwards (`ReactorCodeReloadTests` is the model).
3. **Edit, Play, stop, edit again:** settings and states are unchanged afterwards; no stray objects remain in the scene;
   the debugger window and overlay still work in the second session.
4. The watchdog (ticket 10) stays silent in every flow above, and the debugger overlay and window show the right
   stack, effects and refusals in each.
5. A new PlayMode test for each flow that had no real-input test (key, gamepad button, UI button), added beside
   Sample 01's flow test.
6. A real-use check of Back versus Pause in the same frame, and of two quick Pause presses during a delay.

## Done and verified

- Every scenario in groups e and f of `WORKFLOW-SCENARIOS.md` has a result and PASSES. Real input is marked `real` or
  `simulated device` in `CHECKS.md`.
- A bug found gets a failing test first, then the fix, and the affected checks are rerun.
- The full module tests and Sample 01's PlayMode flow test pass in the Lab. Clean compile in Rally.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Samples Modules/GameManagement/Tests

## From ticket 09 (S3)

- The Lab flow test (Sample 01 PlayMode) fails on cursor lock unless the Lab Editor is in the foreground. Focus it first
  (`focus_unity_project.ps1 -Project Abstract_Pixel_Lab`) and wait 5 seconds.
- The debugger window staying docked across a script reload cannot be checked by script (a docked Profiler window also
  undocks). That is for ticket 11h.
