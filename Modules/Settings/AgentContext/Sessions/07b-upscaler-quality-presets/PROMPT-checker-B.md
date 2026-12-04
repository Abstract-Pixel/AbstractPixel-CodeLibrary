You are the checker for ticket 07b-upscaler-quality-presets.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07b-upscaler-quality-presets.md
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07b-upscaler-quality-presets/ (PROGRESS.md Handover 2 lists what is open). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner's priority: stability first (the builder's work complete, works through real input in Play mode, nothing around it broken); code review second. Skip anything the lint covers; run lint once.
Scope decision (orchestrator): must-haves 7/8 in the LIBRARY TEMPLATE prefabs and owner clip 3 (GmStrangerTest) move to the placeholder-prefab tickets (18/09): mark them OWNER-deferred, not FAIL. Check them in Rally only.
Your rows: Rally Play walk of the Graphics tab (Upscaling group, greyed Upscaler Quality, Preset Low->Ultra sets Upscaler, Upscaler Quality and Anti-aliasing, hand change -> Custom), scroll in EVERY tab by wheel, bar drag and virtual pad to an off-screen row; GmStrangerTest 6.7: DLSS picked on this NVIDIA card; review; close (map row 07b done, note the deferral in the map/ticket).
Watch the three clips in videos/ (extract a few frames with ffmpeg) and say in CHECK-REPORT whether each shows what its name says. If one is wrong, re-record it (480p, under 2 MB, inside Unity).
Commit by path with the 07b prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20). Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Unsaved scene you did not make: save it.
PART B (re-check after the bug round). Continue from CHECK-REPORT.md's handover and BUG-LIST.md.
1. Re-check B07b-1 and B07b-2 in Rally Play (pad steps before mouse steps, see the test note). Watch the new rally_pause_settings_scroll.mp4 (frames by ffmpeg).
2. B07b-3 (Controls pad Down wraps, vibration rows unreachable): fix it if within SMALL_BUG, else leave it on the bug list.
3. Finish the review, then close: map row 07b done (note the deferral of template rows and the GmStrangerTest clip to 18/09), commit by path.
