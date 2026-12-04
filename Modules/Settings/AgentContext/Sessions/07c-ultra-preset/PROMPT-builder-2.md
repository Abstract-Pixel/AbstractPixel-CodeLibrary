You are the builder for ticket 07c-ultra-preset.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07c-ultra-preset.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07c-ultra-preset/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 2 = must-haves 4-7. Read BUILD-NOTES.md here first (batch 1). Write BUILD-NOTES-batch2.md.
Must fix: an old save holding Custom (index 3) must still load as Custom after Ultra is inserted (row 5), with a test first.
Picker check: Rally's working copy (uncommitted 07b/08b changes) may already hold an Upscaler Quality row; check the working copy, not only the committed file. If it does, the picker must not offer it.
Close the batch 1 UNVERIFIED rows too: Rally Add Ultra + Play Graphics tab choosing Ultra (still), slider Default reads 100 (still), 6.7 compile on GmStrangerTest.
Owner clip (low-res, about 480p, under 2 MB, recorded inside Unity, in videos/ here): Graphics Preset Low to Ultra in Play, the rows changing. Only record it once it works.
