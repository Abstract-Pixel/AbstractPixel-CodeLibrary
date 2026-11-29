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
