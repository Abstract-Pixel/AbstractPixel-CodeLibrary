# Verify S3 (debugger window), final commit 23fa5c5 (gmr), main after merge, docs on main
## Passes
5 passes (Part A, one per must-have group plus the owner feedback): window lifecycle; live journal at size 8 and 128 with stills at 480/760/1200; long and similar requester names; navigation and breakage (destroyed, renamed, deleted, spam, time scale 0); Rally Edit mode.
Part B added no window pass (the chief's instruction: do not repeat them). It did a code review, reran the module tests, Sample 01's flow test and both clean compiles after its own fixes, and closed the ticket.
## Checks
CHECKS.md at close: PASS v1-v9, v11-v21, p1-p6 and builder b1-b8; NOT POSSIBLE UNATTENDED v10 (dock kept over reload), v22 and p7 (Rally Play, R7/R8, parity); b9 superseded by v4-v21.
`check_stale.sh` lists b1-b8, v1-v9, v11-v13, v16 and v20 as STALE. Why that is accepted: v1-v3 and v20 are superseded by p1-p4 on the final commit. v4-v13 and b4-b8 ran on the builder's window code before F1/F2 (header scroll, Reason column, 0.5 s rebinding); v14, v15 and v17-v19 ran on the final window code (021f7ee, unchanged since: only a test-folder move and a one-field clear in the machine came after). v16 predates only the `NoAutoStaticsCleanup` attribute on `RequesterLabel`. The window passes were not repeated, as instructed.
## Found and fixed
| Id | What | How reproduced | Fix commit | Rechecked |
|---|---|---|---|---|
| F1 | Column headers did not scroll with rows at 480 px; long reason stretched the row | still at 480 px, scrolled sideways | 021f7ee | v14 |
| F2 | Destroyed requester left a blue link that did nothing | destroyed object while row shown | 021f7ee | v15 |
| F3 | StateMenuReactor and StateAudioReactor threw NullReferenceException in OnEnable/OnDisable after a script reload (plain C# watch lost) | new test ReactorCodeReloadTests, 4 cases failed before the fix | ccaab49 | tests 258/258 |
| F4 | RequesterLabel static cache raised UAL0010 | warning list | ccaab49 | `NoAutoStaticsCleanup` behind `UNITY_7000_0_OR_NEWER`; not in the clean-build warnings |
| F5 | The machine kept a strong reference to the last requester after each step (`stepRequesterObject`), against "holding these references must not keep objects alive" | new test `TheMachineLetsGoOfTheRequesterOnceTheRequestIsDone` failed (field still held `Play Button`) before the fix | 0498cb8 | p1 259/259, p2 |
| F6 | `Tests/Debugger/` had 12 scripts; NAMING.md allows 8 | file count | 23fa5c5 | p1 259/259 (4 window tests moved to `Tests/DebuggerWindow/`, `git mv` with metas) |
## Code review
Read the whole Runtime diff and every changed Editor/Debugger file, skimmed the 6 new test files and `ReactorCodeReloadTests`, and ran grep checks over all 35 changed `.cs` files (Runtime/Debugger, Runtime/Machine, Runtime/Requesters, Runtime/Reactors, Editor/Debugger, Tests) against CODING_STANDARDS.md and CLAUDE.md. The USS and UXML were not reviewed line by line (their looks were checked in Part A's stills).
- Clean: no `var`, no one-line `if`, no `GetInstanceID`, no commented-out code, no new debug logs (the two `Debug.LogWarning` calls in the diff context are older, user-facing messages that say what and how to fix). Largest file 338 lines. One type per file (`GameStateMachine.cs` holds its private step struct and enum, which belong to it). No runtime asmdef references an editor asmdef. Unity 7-only attribute is guarded. Record data: requester object held by `WeakReference` and only under `UNITY_EDITOR`; the type is stored as a plain `Type`.
- Window: the poll runs on `rootVisualElement.schedule`, so it dies with the window (no leaked subscription); redraws only when the machine or `Journal.Version` moved; the 0.5 s rebind only re-binds rows; selection follows the record object. Colours come from `StateColors.IndexFor` (not a second rule). `RequesterLabel` and `DebuggerSnapshot.NameOf` are reused by overlay, window and footer.
- Tests: each new rule has one that fails without the code (checked for F3 and F5; F1/F2 have view tests; navigation, rows, details, label and requester object have their own). None weakened or deleted.
- Fixed: F5, F6. Left alone (not defects): `DebuggerWindow` is `public` like `OnboardingWindow`; `FolderPath` is a package path constant, the same way the other windows load their UXML.
## Open note: requester names that differ only after about 28 characters
Decision (Part B): accept it as the spec's "cut with ...". The window already gives the full text in the row tooltip and the footer. The overlay has no input, so a hover is impossible, and a middle cut ("Start...Name 1") needs the label's measured width at each resolution (the cut point is a pixel width, not a character count), a layout pass per name and new tests with a fake measurer. That is not small, and the overlay's job is a glance at recent transitions; the window is where names are compared. Recorded in ticket 11's notes in case the owner wants it.
## Still open
- Rally Play checks (R7, R8) and the parity scenarios: NOT POSSIBLE UNATTENDED until the owner settles Rally's Start/Play order (v22, p7).
- Docked layout kept over a script reload: NOT POSSIBLE UNATTENDED (v10).
- Unity 6.7 not run.
- The rest of the library still prints about 400 UAL0010/UAL0013 static-field warnings (not S3).
VERDICT: PASS
