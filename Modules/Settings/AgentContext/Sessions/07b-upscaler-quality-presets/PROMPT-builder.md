You are the builder for ticket 07b-upscaler-quality-presets.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/07b-upscaler-quality-presets.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07b-upscaler-quality-presets/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner videos: per Sessions/04-settings-volume/OWNER-VIDEO.md rules, the Graphics Preset clip (ticket must-have 6) and a short clip of a tab scrolling (must-have 8), from Rally pause menu.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
6.7 testing: GmStrangerTest (Desktop/AllUnity/ActiveProjects/GmStrangerTest, 6000.7.0b4). Also fix bug B1 carried from ticket 07 (../07-optional-packages/BUG-LIST.md, BroAudio volume at start) with a test first if logic.
