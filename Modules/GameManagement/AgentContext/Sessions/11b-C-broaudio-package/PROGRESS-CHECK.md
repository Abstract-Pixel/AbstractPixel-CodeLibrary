# Progress, 11b-C checker (one session: part A and part B)

## Section 1 result
- Library HEAD d0bc502 (main). Builder commits 811be3c (gmr) and be4e0eb (main merge). Code files equal since be4e0eb; d0bc502 is the F03 row text only.
- `check_stale.sh` was wrong for c3, c6, c11, c12 (the Commit column held text or nothing). Fixed in CHECKS.md: Commit now `811be3c`, "Stale if" has real paths. c8 Result text was `PASS (see note)`; changed so the script reads it.
- Rows VALID and not rerun: c1 (the 8 F03 tests are the check), c2, c4, c5, c7, c10.
- Rows whose Input is weaker than real use, redone below with real input: c8 (code call, not Esc key).
- c9 (volume): judged, see Pass 3.

## Pass list (why 5: the ticket is a build and package change; the real risk is the stranger project and the trigger still working)
1. Parent-commit test: the F03 text rules run against the parent commit 5c3b607 and fail (no Unity needed).
2. Stranger without BroAudio (second project): my own compile in the scratch project, with a user script in `Assets` that uses `GameStates`. Looks at what the stranger sees.
3. Volume (c9) judged against the code; replaced by a check that the trigger's sound call really runs in Play on a state change.
4. Lab Play with a real key (Esc) for Pause, trigger from the new assembly in the scene (redo of c8 with real input).
5. Rally: prefab with the trigger still resolves its script (no missing script); Rally compile was c5 (VALID).

## Pass log
1. Parent-commit rules: done. On 5c3b607 all four asmdefs hold `ABSTRACTPIXEL_BROAUDIO` (2 hits each), the runtime asmdef references `BroAudio`, no BroAudio asmdef, trigger in the main folder. On HEAD all are the other way. ctx 150k
2. Stranger scratch project with a user script: found B1 (no Assembly-CSharp.dll). ctx 165k
3. Volume (c9): judged, no volume in the code; replaced by the c8 key check. ctx 170k
4. Lab Play, real Esc, trigger in scene: Pause opens and closes once, 0 errors and 0 warnings. Later Esc presses did not reopen (same without trigger), note N1. ctx 185k
5. Rally prefab: same script GUID in `GameManagment.prefab` (file check only; Rally Editor not opened by me, Rally compile is c5).
Part B (code review) done in the same session, see VERIFY-1.md. ctx ~195k

## Re-check (main 7ea75e3)
Rows rerun: c1 to c8, c10, c13 and B1. All PASS (see CHECKS.md, "RE-CHECK" in Evidence). ctx 141k.
