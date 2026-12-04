You are the builder for ticket 07c-ultra-preset.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07c-ultra-preset.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07c-ultra-preset/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 1 = first the two "From ticket 08b" fixes (slider Defaults show 1 instead of 100; the picker must not offer a Setting the Registry already has), then must-haves 1-3. Must-haves 4-7 come in a later builder.
Owner rule: every Setting must work with Ultra; a project without an Ultra Unity quality level gets one added (the action, and later onboarding).
6.7 testing: GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest, 6000.7.0b4).
