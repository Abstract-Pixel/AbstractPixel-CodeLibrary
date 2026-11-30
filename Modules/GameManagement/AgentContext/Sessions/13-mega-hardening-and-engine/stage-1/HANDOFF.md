# Ticket 13 stage 1 handoff
## Result
Stage 1 (hardening) is built and checked. The checker verdict is TESTED, with no big bugs open. The stranger test was partial: 22 difficulties (D01 to D22), and only rule 1 passed. No second stranger ran; that gap goes to OWNER-WALK.md (stage 4).
## Verification
- Verdict: TESTED. Passes: 34 PASS, 7 UNVERIFIED, 1 NOT CHECKED, 2 moved to stage 2, 1 n/a (45 rows in CHECKS.md).
- Commits: library main, 039cc58 to 714a6ae (714a6ae is the orchestrator's figure; not in the session files). Nothing pushed.
- Files: stage-1 FIX-LIST.md, PROGRESS.md, CHECKS.md, MESSAGES.md, API-CHECK.md, BUG-LIST.md.
## Checks run
- Counts: 34 PASS, 7 UNVERIFIED, 1 NOT CHECKED, 2 moved, 1 n/a.
- Real input in Play: Esc and a queued gamepad Start open and close Pause, P leaves Play alone while Pause is on top, Back leaves Settings only (B2a-1, B2a-2, B2e-4 to B2e-7, C1-14).
- Gates: module EditMode tests 548 pass; lint 0 errors (87 files); Lab compile clean; Unity 6.7 compile clean in scratch project GmBreakTest.
## What changed
- A state owns its input. "Toggle input actions" open or close it (one action can hold Esc and Start). "Leave State input actions" only close it, and only when it is on top.
- "Input maps" group: Project default or Own asset, then each map Leave / On / Off. Iron rule: Game Management never changes a map the state did not list. Old action lists still work, with a "Convert to map rules" fix.
- Closable help boxes with a Show help switch.
- Setup creates working defaults and has an "Add a Pause action" button.
- 12 break cases with exact messages in MESSAGES.md. README, GLOSSARY and NAMING updated.
## Repo and editor state
- Library main: stage 1 commits, nothing pushed. Uncommitted docs on main (DECISIONS.md, ORCH-STATE.md, ticket 13, FIX-LIST.md, other session files) are committed by the orchestrator.
- Branch game-management-rework is at 31011ad and was NOT moved to main (the move was blocked by the auto-mode permission check).
- Samples/01 Minimal Game/States/Pause.asset: revert before every commit; never commit it.
- Rally was on 4b836e1 when last recorded. Lab idle, not in Play.
- GmBreakTest and the stranger project stay in place, outside every repo.
## Decisions made without you
- Row 14 uses per-map rules (Project default or Own). Row 15 added several Toggle actions and a Leave list. Owner decisions are in DECISIONS.md "2026-11-30: input belongs on the state".
- A Toggle only closes a state that is on top. A Play key while Pause is open does nothing.
- Not defects: D02 (Unity 6.7 beta package), D12 to D15 (test focus and CLI flags), D22 (by reading code, not replayed).
- The ticket's fix reserve (150k) is spent. Stages 2 to 4 have none.
## Not done / not verified
- UNVERIFIED (7, all in CHECKS.md): A4 Setup last page by eye (later stills B2a-3 and C1-13 cover it); A5 and C1-2 no-Timeline compile (Unity 6.7 has Timeline built in, so it cannot be tested there); B5 real key (superseded by B2a-1); B6 inspector note by eye; B2a-6 row 14 real Play with a Rally state copy (not run); C1-6 break cases 3, 8, 11, 12 text only.
- NOT CHECKED: A6 Rally compile on Unity 6.3 (stage 2 step 0).
- Not looked at: 12-map and long map name stills; Setup Input page stills.
- Not appended to the hardening list (this writer was told to write one file only).
- API-CHECK for ticket 14: Request and Leave return void, so a refusal cannot be seen in code; there is no "leave top" call.
## Traps found
- Key events in Play are dropped unless the Editor is focused: use focus_unity_project.ps1 (D12).
- Write the manifest without a BOM (PowerShell Set-Content -Encoding utf8 breaks it).
- Unity writes .meta files into the read-only package (D03); t:StateSO finds states twice (D09).
- Never capture editor_window; use EditorProbe.
- The Lab's InputSystem_Actions has no Pause action; the Setup button adds one.
## Next session
Next: stage 2 (Rally dev player).
First three things for the stage 2 builder:
1. Step 0: compile Rally on Unity 6.3 and record it in CHECKS.md. Before Rally runs on the library, move game-management-rework to main (it is at 31011ad); check with git first.
2. Read DECISIONS.md "2026-11-30: input belongs on the state" and the two input groups in the README. Build the Rally dev player with the new setup: Pause on Esc and Start, Back leaves, no Input Toggle Requester.
3. Do not redo the stage 1 checks (548 tests, lint, break cases, Play key checks). Start from library main at 714a6ae.
Files: stage-1 CHECKS.md, MESSAGES.md, API-CHECK.md.
