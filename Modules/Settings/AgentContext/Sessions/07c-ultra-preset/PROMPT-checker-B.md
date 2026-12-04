You are the checker for ticket 07c-ultra-preset.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07c-ultra-preset.md
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07c-ultra-preset/ (PROGRESS.md Handover 2 lists what is open). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner's priority: stability first (the builder's work complete, works through real input in Play mode, nothing around it broken); code review second. Skip anything the lint covers; run lint once.
Commit by path with the 08b prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20). Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Unsaved scene you did not make: save it.
This is checker A of two (ticket: A = tests and stills; B = code review and close). Do every must-have row by its Verify kind in the Lab and in Rally, 6.7 in GmStrangerTest, plus the ticket's "From ticket 08a" and "Seen by the orchestrator" sections (fix the small ones: each within SMALL_BUG; else bug list).
Real input: PIPELINE.md "Real mouse and keyboard" (os_input.ps1; minimize the other Unity window first).
Clips: if you change something visible, re-record its clip from inside Unity and check your frames.
Stop after your rows with a handover in CHECK-REPORT.md for checker B. Do not close the map row.
This session: RE-CHECK of the bug round only (B1 Ultra shadows). Read BUG-LIST.md, BUILD-NOTES-bugs.md, CHECK-REPORT.md. Code from b1f13151 to HEAD.
Input: do NOT use computer-use access cards (owner away, they time out). For clicks and keys in Unity windows use AgentContext/Tools/os_input.ps1 (PIPELINE.md "Real mouse and keyboard"), or drive the Editor with the unity CLI. Never touch Windows Security, sign-in or UAC boxes.
Check: Rally Play, pick Ultra, mainLightShadowmapResolution 4096; pick High, 2048; an old save holding High still loads High; Lighting/Terrain Ultra options apply. The clip videos/graphics_preset_low_to_ultra.mp4 is recorded and seen by the orchestrator. Then close the ticket: CHECK-REPORT VERDICT, map row 07c done, push library main if PASS.
