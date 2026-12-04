You are the checker for ticket 08a-settings-page-list.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/08a-settings-page-list.md
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/08a-settings-page-list/ (PROGRESS.md Handover 2 lists what is open). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner's priority: stability first (the builder's work complete, works through real input in Play mode, nothing around it broken); code review second. Skip anything the lint covers; run lint once.
Commit by path with the 08a prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20). Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Unsaved scene you did not make: save it.
This is checker B (ticket: code review and close). Start from checker A's handover in CHECK-REPORT.md and BUG-LIST.md.
1. Fix B1-B4 (each is small, one file) and rerun each bug's Rerun row with a still.
2. Any rows checker A left open (see its handover).
3. Code review (stability first, then names, coupling, readability), then close: map row 08a done, commit by path, push library main.
