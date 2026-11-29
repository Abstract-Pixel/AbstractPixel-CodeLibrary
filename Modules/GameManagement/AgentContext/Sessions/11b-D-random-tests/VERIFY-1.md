# 11b-D verification, part A

## Passes
1. State, compile, tests: Lab `main` dc433dd matched the builder. Stale rows d1 to d9 were rerun after my change (419 of 419, 0 console errors).
2. Break proof: four one-line breaks in the real machine, one per rule (b), (c), (d), (e), each run through the `RAND_` tests and reverted (`git status` clean after each). (b), (c) and (e) were caught at once. The builder's single break (c) was real: seed 11042, sequence 4.
3. Three checker seeds: 31337, 90210, 424242, 2000 sequences each, pass. The default run is about 0.15 s per seed (limit 10 s).
4. Rally 6.3: compile clean at 121cde1. Owner files (four font assets, `MainMenu.unity`, `RallyGameStateCatalog.asset`, `BuildOneLevelPlayer.cs`) byte-equal to `_gm-backups/rally-11bD` after the compile (`GameManagment.prefab` and the slnx restored from the backup).
5. Sample 01 PlayMode flow test: 1 of 1, Lab in front.

## Found and fixed
- Rule (d) had a hole. It compared a refusal with the last journal record. A machine that closed the stack before refusing wrote its own record, which reset the baseline, so the break passed. Fixed in tests (no runtime change): `MachineInvariants.RefusedRequestDidNothingElse` plus a per-step check in `SequenceState.Fire`, with 4 new tests. The same break now fails at seed 11042, sequence 1. My first version also flagged a kept request that comes back refused after an accepted request; that is allowed and has a test.
- Lint WARN on `RandomStep.cs`: judged not small enough to leave (the enum is used by three files), so `RandomStepKind` has its own file. Lint is 0 warnings.
- Commits: gmr 121cde1, merged into `main` as 1653eee. Not pushed.

## Still open
- Rule (a) (no soft-lock) is weak by design (Leave of the top state always ends at no state). It fails only if Leave stops working or a delay blocks it. Not a bug; left as the builder wrote it.
- `Back` is modelled as `Leave(Top)`, so the `alsoLeave` list of a Back requester is never generated. No input maps in the generated states.
- Part B: code review of judgement calls, close checks (push, map row).
- No bug list: nothing open.

# 11b-D verification, part B (close)

## Code review (judgement calls)
- Names match the glossary (Request, Leave, Journal, Stack, Refused). No second copy of an existing helper: the rig reuses `MachineTestRig`, `FakeGameClock` and `RecordingEffectSink`.
- Journal size: the rule uses `Math.Max(8, settings.JournalSize)`, the same floor the machine uses (`GameStateMachine.cs:46`), so it is not weaker than the machine.
- Back: the real Back goes through the static `GameStates` class (`StateRequestRules.GoBack`), which a pure-machine test cannot use. Modelling it as Leave on the top state is a fair choice. Only the `alsoLeave` list is never generated (known gap, not a bug).
- Destroyed objects: every test fixture is destroyed in `TearDown` through `RandomCatalog.Dispose`, which calls the rig's `Dispose` (it destroys everything it made). `Changed` is subscribed on a machine that dies with its sequence, so nothing leaks.
- Tests that would pass without the code: the coverage tests (`RAND_Generator_*`) fail if the generator stops reaching depth 4, 1000 refusals or 500 delay steps. Part A broke each of rules (b), (c), (d), (e) in the real machine and the random run failed each time. Rule (a) is weak by design (see below).
- Small nit fixed: a redundant variable in `RAND_Failure_ReplaysTheSameStepsFromTheSeed` (commit 44d1684, merged as 696a173).
- Seen in passing, outside this ticket: `StateRequestRules.cs` lines 34 and 35 have two `<summary>` comments on one method (the first belongs to `IsGateOpen`). Left for a docs or cleanup pass.

## Close checks (rerun at 44d1684)
- Lab compile clean: DLL newer than the source, `compilationFailed` false. 419 of 419 module EditMode tests pass (45 are `RAND_`). Lint 10 files, 0 errors, 0 warnings.
- Rally 6.3 compile: not rerun after the nit. It passed at 121cde1 (d10). The only change since is the body of one test method with the same calls (a removed local variable), and the Lab compiled it clean.
- Sample 01 PlayMode: not rerun. Passed at 121cde1 (d11), and no runtime file changed in this ticket.
- Pushed: see COMMITS in the report.

## Must-haves
1 generator and catalog (10 states, Settings with two parents, Confirm nested): PASS. 2 rules (a) to (e): PASS (a is weak by design). 3 2000 x 30, fixed seed 11042, seed printed on failure, about 0.15 s per seed: PASS. 4 20 builder seeds + 3 checker seeds: PASS. 5 no new machine bug, so no `RAND_` regression test and no new OPEN row: PASS. 6 nothing weakened: the one rule change (d) made the rule stronger. 7 the 11b hand-off: written by the hand-off session after this one.

## Rows of `11a-code-read/FAILURE-SCENARIOS.md` that are not FIXED (for the 11b hand-off)
The status column of that table is stale: it still says OPEN for stage B's rows (F06, F10, F11, F16 to F21) and `PARTLY FIXED` for F03. Stage B's hand-off says F06, F10, F11, F16 to F21 are FIXED (commits 75a495f, a7cce95, 887aabb, 81e86a2, 47918af, 7d2b827, 7950a01, 3a73a58). Stage C's hand-off says F03 is FIXED (811be3c, bug B1 closed on 7ea75e3). The table needs those updates.

Truly not FIXED (all low, all OPEN, none touched by stages A to D):
| Row | Name | Ticket that sees it |
|---|---|---|
| F22 | `NextStateRequester` with `whenLeaves == goTo` re-enters the state | stays OPEN |
| F23 | Reactor `OnEnable` runs handler code and can build the machine | stays OPEN |
| F24 | A failed build leaves the debugger assets in Preloaded Assets | stays OPEN (stage C also lists it for stage E) |
| F25 | Overlay reads settings once, so a late settings asset leaves it unable to toggle | stays OPEN (stage C also lists it for stage E) |
| F26 | Cursor controller resets at BeforeSceneLoad, not SubsystemRegistration | stays OPEN |
| F27 | Editor hook statics carry no Unity 7 static-field marker | ticket 11e |
| F28 | The overlay is built in every Play session, shown or not | stays OPEN |
| F29 | Turning "Sub-state" off clears the parents without a message | stays OPEN |

Not reproduced by the 11a verifier (F11, F16, F17, F19, F21), now: F11, F16, F17, F19, F21 are covered by stage B's tests, which fail on the old code (F11 x3, F16, F17 x2). F17 and F16 by mouse, and the F19 refusal box by eye, are `NOT POSSIBLE UNATTENDED` (stage B, "For stage E"). The random tests of this ticket do not touch these rows (they test the state machine only).

## Still open
- Rule (a) is weak by design. `Back` has no `alsoLeave`. No input maps in the generated states (they need Input System assets).
- No bug list: nothing open.

VERDICT: PASS
