You are the checker part B for ticket 03-one-change-path.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/03-one-change-path.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/03-one-change-path/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Continues: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/03-one-change-path/PROGRESS-CHECK.md (only the Rally build walk is left). Commit your files by path with the S03 prefix.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
