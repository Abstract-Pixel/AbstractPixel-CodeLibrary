You are the builder for ticket 08b-opened-setting-and-presets.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/08b-opened-setting-and-presets.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/08b-opened-setting-and-presets/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 1 = rows 1-5 of the ticket (rows 6-12 come in a later builder; 11 and 12 are new owner rows).
Owner clip, only if its parts exist after this batch (low-res, about 480p, under 2 MB, recorded inside Unity, save in videos/ here): the Settings Page: open a Setting (its boxes and the min/max/Default slider), Add Setting, edit the Preset table.
6.7 testing: GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest, 6000.7.0b4).
