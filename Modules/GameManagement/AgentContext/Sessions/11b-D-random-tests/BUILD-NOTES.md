# Build notes, 11b-D random tests (builder 1)

## Built
- `Tests/RandomSequences/`: `MachineInvariants.cs` (the five rules as plain checks), `RandomMachineTests.cs` (fixed seed, 20 seeds, coverage, seed printed on failure, replay), `MachineInvariantTests.cs` (each rule says no to a bad case).
- `Tests/RandomSequences/Rig/`: `RandomCatalog.cs` (10 states: Rally's six plus Loading, Cutscene, Confirm, Inventory; Settings has two parents, Confirm gives a stack Play > Pause > Settings > Confirm; Loading and Cutscene have delays), `RandomSequenceGenerator.cs` (seeded; Request, Leave, Back, SkipDelay, scene change, clock; now and then a null or catalog-foreign state), `RandomStep.cs`, `SequenceState.cs`, `RandomSequenceRunner.cs`, `EffectWorld.cs` (the test's own model of what the game sees, so rule (c) does not trust the machine's own record).
- Rules: (b), (d), (e) after every step; (c) after every step with no delay waiting; at the end of each sequence the delay is skipped and (c) is checked again, then (a) Leave calls must reach no state or a time scale that is not 0.
- 2000 sequences of length 30 take about 0.15 s. Journal size is set to 8 in the generator so it fills inside a sequence.
- No change to any runtime file.

## Commits
- Library `game-management-rework` a165d69 (tests), merged into `main` as dc433dd. Not pushed.

## My one check
- `CHECKS.md` d1 to d9 PASS. 412 of 412 module tests, 0 lint errors, clean compile.
- One mutation (Leave no longer re-applies effects) was caught at seed 11042, sequence 4, then restored.

## Known gaps
- No new machine bug found in 20 seeds x 2000 sequences, so there is no `RAND_` regression test and no new OPEN row for the hand-off.
- Rule (a) is weak by design: Leave of the top state always ends at no state, so it fails only if Leave stops working or a delay blocks it.
- Back is modelled as `Leave(Top)`. The `alsoLeave` list of the Back requester is not generated.
- No input maps in the generated states (they need Input System assets).
- Rally compile and the Sample 01 PlayMode test were not run (d10, d11 UNVERIFIED). Runtime code did not change.
- The 11b hand-off is not written (the orchestrator's hand-off writer does it).

## Decisions made without you
- Test files go in a new folder `Tests/RandomSequences/` with a `Rig/` subfolder, because the lint allows 8 scripts per folder.
- Generated catalog has 10 states (the ticket asks 6 to 12). It is built on `MachineTestRig`, reusing its six Rally states, `FakeGameClock` and `RecordingEffectSink`.
- Seeds for the 20-seed test are 7919 x 1 to 20. The fixed seed is 11042.
- Code went on `game-management-rework` through a worktree, then merged into `main` (TRAPS recipe).
- Did not call the `codebase-design` skill: the work is test code with no new public interface.

## Repo and editor state
Library `main` dc433dd, `game-management-rework` a165d69. Uncommitted in the library: `Wayfinder/ORCH-STATE.md` (orchestrator's), and this session folder (`BUILD-NOTES.md`, `CHECKS.md`, `PROGRESS.md`; docs left for the orchestrator). Lab: `learn` fab1b7f; library pointer modified, `ProjectSettings.asset` line endings and the owner's prototype deletions are not mine. Rally untouched. Lab Editor: compiled, Play stopped, console 0 errors.

## Traps found
- `wait_compile.sh lab AbstractPixel.GameManagement.Tests` only looks at the Tests sources. After a Runtime change, wait on `AbstractPixel.GameManagement` too. I first saw a mutation "pass" because of this.
- A long Bash heredoc with several files failed (quote trap in TRAPS.md). Use the Write tool.
