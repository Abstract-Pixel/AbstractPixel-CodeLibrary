You are the builder for ticket 08a-settings-page-list.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/08a-settings-page-list.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/08a-settings-page-list/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 2 = rows 6-9 of the ticket, plus batch 1 leftovers in BUILD-NOTES.md (a real mouse drag by the handle, the 6.7 compile in GmStrangerTest, the owner clip). Batch 1 is in 0d314723..279c6357.
Owner clip (low-res, about 480p, under 2 MB, recorded inside Unity, save in videos/ here): the Settings Page in Project Settings: search "fov", switch a Category tab, drag a row by its handle.
6.7 testing: GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest, 6000.7.0b4).
