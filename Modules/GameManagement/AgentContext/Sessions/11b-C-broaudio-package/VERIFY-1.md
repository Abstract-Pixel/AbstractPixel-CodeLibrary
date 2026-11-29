# Verify 1, 11b-C (checker, parts A and B in one session)

## Passes (5)
1. F03 rules against the parent commit 5c3b607: fail there, pass on HEAD (4 define constraints, the runtime `BroAudio` reference, the missing assembly, the trigger in the old folder).
2. Second project without BroAudio (`GmNoBroAudioTest`), my own batch compile with a plain user script: see B1.
3. Volume row judged: the trigger sets no volume (grep, code read). Replaced by pass 4.
4. Lab Play of Sample 01 with the trigger from the new assembly and real queued Esc: Pause opened (`timeScale 0`) and closed (`timeScale 1`), 0 errors, 0 warnings.
5. Rally: `GameManagment.prefab` points at the unchanged script GUID; Rally compile is the builder's c5 (VALID).
Builder rows reused (VALID by the stale-check): c1, c2 (369 of 369), c4, c5, c6, c7, c10, c11, c12.

## Found and fixed
- CHECKS.md columns the stale-check could not read (c3, c6, c11, c12, c8 result text): fixed. No code changed.
- FAILURE-SCENARIOS.md row F03 said `FIXED`; changed to `PARTLY FIXED` until B1 closes.

## Still open
- B1 (big): without BroAudio the stranger's own scripts do not compile (no `Assembly-CSharp.dll`), because the new assembly has no define constraint and its `#error` fails it. It also tells the developer to delete a folder inside the library, which is impossible for a package from a git URL. Fix is a choice (silent skip with the constraint back, as the other optional assemblies do) and touches 3 files, so not small. Details and steps in BUG-LIST.md.
- N1 (note, for 11h): Esc did not reopen Pause after one cycle in my key script, with or without the trigger; unclear if the game or my script. N2 (note): 2 Settings test errors in the scratch project, not GameManagement.
- NOT POSSIBLE UNATTENDED: sound by ear (c9); the Lab has no BroAudio library with a sound. The trigger code is the parent's plus 4 guard lines.

## Code review (part B)
- Glossary and names: fine. No copy of something that exists. Seam is small and right: the trigger is the only BroAudio user, the loop book and handle stay in the main assembly behind `InternalsVisibleTo`.
- Tests: the 8 `F03_` tests fail on the parent (checked). They only read file text, so they cannot see B1; the new test for B1 must compile a project without BroAudio or check the constraint.
- Judgement call B1 above is the one finding. No null or event problems: the trigger body is unchanged.

## Re-check (re-checker, main 7ea75e3)
Reran B1 and every STALE or OPEN row of `check_stale.sh` (c1 to c8, c10, c13), with my own runs:
- Tests: 374 of 374 pass; the 13 `F03_` tests pass; the new constraint test cannot pass on 811be3c (empty constraint there).
- B1 closed: batch compile of the scratch project `GmNoBroAudioTest` makes `Assembly-CSharp.dll`; no BroAudio DLL; no GameManagement error. The 2 Settings PlayMode errors (N2) remain, not this ticket.
- Lab compile clean; Rally compile clean (clone on 2c5b816, same code as main); owner's Rally files unchanged; lint 0.
- Lab Play, real Esc with the trigger in the scene: 4 of 4 open and close cycles. This suggests N1 was lost focus in the first run; left for the orchestrator.
- NOT POSSIBLE UNATTENDED: c9 (sound and volume by ear; the trigger sets no volume).
- Not checked: prefabs holding the trigger (the Editor warning scans scenes only), as the builder noted.

VERDICT: PASS
