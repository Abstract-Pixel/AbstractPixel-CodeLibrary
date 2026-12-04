You are the checker for ticket 08b-opened-setting-and-presets.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/08b-opened-setting-and-presets.md
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/08b-opened-setting-and-presets/ (PROGRESS.md Handover 2 lists what is open). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner's priority: stability first (the builder's work complete, works through real input in Play mode, nothing around it broken); code review second. Skip anything the lint covers; run lint once.
Commit by path with the 08b prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20). Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Unsaved scene you did not make: save it.
This is checker B (ticket: code review and close). Start from checker A's handover in CHECK-REPORT.md and BUG-LIST.md.
1. Fix the open bugs (squashed list fields, the picker choice) if each is within SMALL_BUG; rerun each with a still.
2. Rows checker A left: 08a's real-mouse tick and drag (PIPELINE.md "Real mouse and keyboard", minimize the other Unity window first), the 6.7 compile in GmStrangerTest, the Rally recheck. Confirm Render Scale's Default (1 or 100) and that the picker lists each type once.
3. Code review (stability first, then names, coupling, readability), then close: map row 08b done, commit by path, push library main.
