# 11b-D Random-sequence tests and the 11b hand-off (stage D)

Type: implement (stage 4 of mega ticket 11b)      Blocked by: 11b-C-broaudio-package
Risk: big (game logic: the state machine's invariants)
Models: builder claude-sonnet-5-5 high · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (owner's rule, 2026-11-29: Sonnet on high; LIMITS.md default for builders is medium)
Budgets (tokens): builder 300000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP (2 sessions, CHECKER_MAX_SESSIONS) · orchestrator 80000 ≤ ORCHESTRATOR_CAP · fix reserve 100000 (FIX_RESERVE)
Estimate basis: planner guess, no history: a new generator rig (the largest single piece), plus the 11b hand-off, which collects the 22 rows and the stages' commits.

## Read first

- `../../PIPELINE.md`.
- The stages' hand-offs: `../../Sessions/11b-A-state-machine/HANDOFF.md`, `../../Sessions/11b-B-input-settings/HANDOFF.md`, `../../Sessions/11b-C-broaudio-package/HANDOFF.md` (read "Repo and editor state" and "Not done / not verified" only).
- `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md`: the whole table, to write the hand-off and to check that every row is `FIXED` or `OPEN`.
- `../../Sessions/11a-code-read/VERIFY-1.md`: the rows the verifier did not reproduce (F11, F16, F17, F19, F21). Each is now confirmed by its stage's tests, or left `UNVERIFIED`.
- Rigs to reuse: `Tests/Machine/MachineTestRig.cs`, `Tests/Machine/FakeGameClock.cs`, `Tests/Machine/RecordingEffectSink.cs`. Pure C#; the generator needs no Editor.
- Method to copy (read only; Rally is not changed here): Rally's `.scratch/scene-coordinator/plan.md`, section "5B. Hardening", and the `SceneSystemHardeningTests` class.

## Must-haves

1. A seeded generator fires random Request, Leave, Back, SkipDelay, scene change and clock steps over a catalog of 6 to 12 states with sub-states (one sub-state with two parents, one nested).
2. After the queue drains and any delay ends, these always hold:
   (a) no soft-lock: some sequence of Leave calls reaches a state whose wanted time scale is not 0, or no state;
   (b) a sub-state is on the stack only above one of its allowed parents;
   (c) the applied effects equal the wanted effects of the stack (watchdog rule A as an invariant);
   (d) a refused request leaves the stack and the effects unchanged;
   (e) the journal never grows past its size.
3. At least 2000 sequences of length 30 per run, a fixed seed in the test, and the seed printed on failure so that a failure replays. The default run stays under 10 seconds.
4. The random tests pass over 20 different seeds, and the verifier adds 3 seeds of its own.
5. If the tests find a new bug, the builder fixes it here, with a regression test named `RAND_<short name>_...`, within FIX_RESERVE. If it cannot, it adds a row to the 11b hand-off with the seed and status `OPEN`.
6. Nothing is weakened or deleted to make a test pass.
7. The 11b hand-off, `Sessions/11b-fixes-and-random-tests/HANDOFF.md`, lists: each of the 22 rows with its status and commit; the commits of stages A, B, C and D; the low rows still `OPEN` and the ticket that sees each one (F22, F23, F24, F25, F26, F28 and F29 stay `OPEN`; F27 goes to ticket 11e); and the rows the verifier did not reproduce, with whether 11b's tests now confirm them.

## Done and verified

- The random tests pass for the 20 seeds and the verifier's 3 seeds. The verifier re-runs the generator with a deliberately broken rule (one line) to prove it finds the break, then reverts it.
- Module EditMode tests in the Lab pass, or every failure is `KNOWN`. Lint clean on the changed files.
- Clean compile in the Lab (Unity 7) and in Rally (Unity 6.3), because the shared test code changed.
- Full module tests in the Lab pass. Sample 01's PlayMode flow test passes with the Lab in the foreground.
- No existing test changed meaning. Old settings and state assets still load (use the Rally state assets as fixtures if a serialized field changed).
- The 11b hand-off is written per item 7. This stage closes the mega ticket, and the map row 11b is `done`.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests
