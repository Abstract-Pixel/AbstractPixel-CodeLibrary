You are the checker for ticket 08a-settings-page-list.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/08a-settings-page-list.md
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/08a-settings-page-list/ (PROGRESS.md Handover 2 lists what is open). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner's priority: stability first (the builder's work complete, works through real input in Play mode, nothing around it broken); code review second. Skip anything the lint covers; run lint once.
Commit by path with the 08a prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20). Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Unsaved scene you did not make: save it.
This is checker A of two (ticket: A = tests and stills; B = code review and close). Do every must-have row by its Verify kind in the Lab and in Rally, 6.7 in GmStrangerTest. The builder could not try the tick box and handle drag with the real mouse (click permission timed out): try them through Unity's own input (UI Toolkit events in the Editor window); if only the real OS mouse would prove it, mark OWNER with exact steps.
Watch videos/settings-page-fov-tab-drag.mp4 (frames by ffmpeg) and say whether it shows search "fov", a tab switch and a drag.
Stop after your rows with a handover in CHECK-REPORT.md for checker B. Do not close the map row.
