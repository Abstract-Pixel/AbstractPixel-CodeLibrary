# 11b Fixes from the code read, and random-sequence tests

Type: implement      Blocked by: 11a
Risk: big (game logic and saved data)
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 260000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP (2 sessions) · orchestrator 80000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history: about 15000 tokens per high or medium finding for up to 18 findings, plus the random-sequence rig. Re-sized by the planner after 11a if the count is above 18.

## Read first

- `../../PIPELINE.md`, `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md` (your task list),
  `../../Sessions/11a-code-read/HANDOFF.md`.
- `Tests/Machine/MachineTestRig.cs`, `FakeGameClock.cs`, `RecordingEffectSink.cs` (the rigs to reuse).
- Method to copy: Rally `.scratch/scene-coordinator/plan.md` section "5B. Hardening", and `SceneSystemHardeningTests`.

## Must-haves

1. Every row of FAILURE-SCENARIOS.md with severity high or medium is fixed, each with a test written first and seen
   failing. Mark the row `FIXED <commit>`. Low rows stay `OPEN` and go in the hand-off.
2. F01 (a menu state leaves on a scene change and the level's Play is still entered) is fixed in the module if the cause
   is in the module, so every project gets it without extra setup. If the cause is Rally's own setup, write the cause and
   the exact Rally change in the hand-off for ticket 11f, and add a Problems row or onboarding default that would have
   caught it in any project.
3. Random-sequence tests for the state machine (pure C#, with the fake clock and recording sink):
   - A seeded generator fires random Request, Leave, Back, SkipDelay, scene change and clock steps over a catalog of 6 to
     12 states with sub-states (one with two parents, one nested).
   - After the queue drains and any delay ends, these always hold:
     (a) no soft-lock: some sequence of Leave calls reaches a state whose wanted time scale is not 0, or no state;
     (b) a sub-state is on the stack only above one of its allowed parents;
     (c) the applied effects equal the wanted effects of the stack (this is watchdog rule A as an invariant);
     (d) a refused request leaves the stack and the effects unchanged;
     (e) the journal never grows past its size.
   - At least 2000 sequences of length 30 per run, a fixed seed in the test and a printed seed on failure, so a failure
     replays. The default run stays under 10 seconds.
4. A regression test beside each fix, named for the scenario Id (for example `F07_...`), in the folder of its area.
5. Nothing weakened or deleted to make a test pass.

## Done and verified

- Every high and medium row is `FIXED` with a commit and a test that failed first (the checker re-runs three of the
  tests against the parent commit to see them fail).
- The random tests pass over 20 different seeds, and the checker adds 3 seeds of its own.
- Module tests pass in the Lab (full) and compile in Rally. Sample 01's PlayMode flow test passes (Lab in the foreground).
- No existing test changed meaning. Saved data survives: old settings and state assets still load (test with the Rally
  state assets as fixtures if a serialized field changed).

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests

## From ticket 07 (S1, no verifier)

- Keyboard arrows on a copied Main Menu pick the second button first (Core `AutoSpatialNavigation` behaviour, not
  changed). Decide in the code read whether this is a bug in the copied menu prefab (no explicit first selection) and
  fix it in the prefab if so.
