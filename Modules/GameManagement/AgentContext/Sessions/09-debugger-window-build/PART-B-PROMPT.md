You are the verifier session for step S3 of the game management mega ticket. Part B (close). Read, in order:
CONTEXT/Wayfinder/mega-07-09/VERIFIER-BRIEF.md (your part: B, sections 4 and 5, plus "Handoff" and "Report"), then
CONTEXT/Wayfinder/tickets/09-debugger-window-build.md (its "Mega run" section wins), then
CONTEXT/Sessions/09-debugger-window-build/VERIFY-1.md, PROGRESS-VERIFY.md and CHECKS.md.
CONTEXT = LocalPackages/AbstractPixelLibrary/Modules/GameManagement/AgentContext. Work from the Lab
(C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab); Rally is C:\Users\avig7\Desktop\AllUnity\ActiveProjects\ProjectRallyShift.
Never ask the owner anything; answer Unity pop-ups by the "Pop-ups" rules in SESSION-BRIEF.md.

State when Part A ended (2026-11-29):
- Library: gmr ccaab49, main 08116e8 (merge). NOT pushed. Part A fixes F1-F4 are in; tests 258/258 in the Lab.
- Rally library is on 021f7ee: move it to ccaab49 before any Rally check (RALLY-DOGFOOD.md), and recompile Rally.
  Rally owner files and the 4 fonts matched s3-backup hashes at the end of Part A; re-check at the end.
- Part A PASS rows are valid unless check_stale.sh says otherwise. The reactor fix (F3) touched Runtime/Reactors, so
  rerun: module tests, Sample 01 PlayMode flow test, clean compile Lab and Rally. Do not repeat the window passes.
- Lab untracked `Assets/GameManagement/` (New State.asset, from 2026-11-28) is not S3's: leave it.
- NOT POSSIBLE UNATTENDED (evidence in CHECKS.md v10, v22): docked layout kept over reload; Rally Play (R7, R8, parity)
  because Start outranks Play in the owner's uncommitted catalog.

Your work: (1) code review of the S3 diff (LIB ddee154..HEAD, Runtime/Debugger, Editor/Debugger, Tests/Debugger,
Reactors fix) against CODING_STANDARDS.md; fix what you find and rerun what it touches. (2) Decide, and write in
VERIFY-1.md, the open note: requester names differing only after ~28 characters look alike in the list row and
overlay (window has tooltip + footer; overlay has no input). Either accept it as the spec's "cut with …", or build a
middle cut for the overlay only if it is small and tested. (3) Close ticket 09 per brief section 5: ENGINEERING-RULES
"always rerun at ticket close", remove the verified window's prototype menu entry and class from Lab
Assets/GameManagementUIPrototype/Editor (keep USS/UXML, leave that change uncommitted), push the library branches,
keep Rally's library on the final gmr commit, commit Lab and Rally pointers only, mark ticket 09 done in
Wayfinder/map.md with a "Decisions so far" line, add "## From ticket 09" notes to later tickets, complete VERIFY-1.md
with the VERDICT, write HANDOFF.md (all headings), commit docs on main by path. Do not touch
Sessions/mega-07-09/LEDGER.md (chief's; a stash `s3-ledger` exists in the library: leave it).
Next after S3 per map.md: S4 (no ticket: skips brief steps 2 and 4). Report with the brief's STATUS block (STATUS: DONE).
