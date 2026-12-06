# ORCH-STATE (run started 2026-12-03)
Order: M1 (02, 03), M2 (04, 05), M3 (06, 07), M4 (08a, 08b), M7 (09, 17, 19), M8 (18, 10), 11, M5 (12, 13), M6 (14, 15, 16)
Current: 02 builder (Sonnet, session local_ea5eded8-4e84-44b9-b0e4-be1a243b42ab). Library start commit: 49451985
Gate 10:25: 5h 26%, weekly 4%. Rally Editor not running (builder opens it via unity CLI when needed).
## Ledger
- 02 open, estimate 33
## Decided without you
- Orchestrator runs on Opus high (session model); it starts no Opus child.
## NEXT-PROMPT
(after builder) Opus medium checker for 02: owner starts it.
- 02 builder part 1: rows 1-9, 7d607eb6, ctx 229k, pts 26->34, CONTINUE
- Owner yes 2026-12-03: ticket 03 trimmed to save v2 only (rows 0, 5-7, Done list, Stale-if); brief row renamed.
- 02 builder part 2: rows 10-11, library d4a8ca82..a37d21ce, Rally 045ea3011, ctx 200k, pts 34->44, DONE. Gate: lint 1 pre-existing error; builder cost 18 pts so far vs estimate 33.
Current: 02 checker (Opus medium, session local_8ae6665b-fd7a-48e6-9c9f-1071ec728c3c), started by orchestrator.
- Owner 2026-12-03: orchestrator starts Opus children itself (02 checker, 11 code read); no owner gate for them.
- 02 checker A (Opus): all run rows PASS, Rally walk PASS, 1 small bug (BUG-01 Custom preset blocks DpadDown), build walk UNVERIFIED -> part B. ctx 188k, pts 44->53. Commit f0e142a1.
- Decided: fix builder = builder session (Sonnet), then checker B on Sonnet high (build walk + BUG-01 rerun are mechanical; one step down from Opus).
Current: 02 fix builder (session local_ea5eded8...), then checker B from PROMPT-checker-B.md.
- 02 fix builder: BUG-01 not a bug (Software AA row skipped while Hardware AA on), no code, edc8a1ff. Checker B started on same checker session, model switched to Sonnet.

## Paused 2026-12-05 (weekly 94%, owner away until 2026-12-06 evening)
Done and pushed today: 09, 09b, 09d, 09c. Ticket 17 in progress, NOT pushed (library main ahead of origin):
- Built: B5 + arrows start a selection + select on open (17a59a67); Back in line, scroll bar always shown, Row background hover/selected/pressed (ebbc31d7); rows 7 + 8 (843abdae, 3b00860b, compile clean).
- Checked: scroll bar and Row background stills only (35541f17).
- Blocked, needs the owner:
  1. Windows Security windows take focus: real-input checks and the clip can't run.
  2. GmStrangerTest "save MenuUnderCanvas scene?" box blocks its test runner (Don't Save was refused by the permission check). Rows 7-8 tests not run.
  3. Lab Editor "save Settings Lab scene?" box.
- Left in 17: tests for rows 7-8, row 6 (card 3 + Fix navigation), rows 1-3 PLAY, rows 4-5 Rally (spatial, build walk), checker real-input walk + clip, checker B, hand-off, push.
Next after 17: 19, then M8 (18, 10), M5, M6.

## Session pool (2026-12-06, owner request)
Standing sessions, reuse with clear_session + "Read <path>/PROMPT-xxx.md and follow it." Pick by ticket difficulty; never change effort.
- Opus medium local_67a14f67-0800-4792-af49-ced93c644ed4 | Opus low local_68783dea-eeee-40d3-8fdb-178414a3df3d
- Sonnet high local_0949bab7-a8f0-46fe-a2f6-57b13dd059c8 | Sonnet medium local_0792f575-f62f-42c8-a5e2-72abf1a975de | Sonnet low local_7e2262d6-377a-4817-8378-6f28381cc169
- Haiku high local_15b766d1-9947-400c-a75b-7597d6833752 | Haiku medium local_59e8d7f6-b9e5-41ef-84b4-ede483035ad5
- Old builder/checker ids are gone. App may not apply effort for some; check get_session.
Owner fixes first: Sessions/17o-owner-fixes (Sonnet high), then resume 17.
After all tickets: ask owner to confirm deleting extra folders in ActiveProjects (keep Abstract_Pixel_Lab, ProjectRallyShift, AbstractPixelTesting, SlotMachineMalware, GmStrangerTest).
