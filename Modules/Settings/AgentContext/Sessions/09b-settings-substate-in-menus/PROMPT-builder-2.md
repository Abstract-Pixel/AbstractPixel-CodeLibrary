You are the builder for ticket 09b-settings-substate-in-menus.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/09b-settings-substate-in-menus.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/09b-settings-substate-in-menus/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
Lint also covers GameManagement: run it with --module GameManagement too; only new errors count.
This session: batch 2 of ticket 09b. Read PROGRESS.md Handover and DECISIONS.md first. Do:
1. The 2 lint ERRORs in StateMenuReactor.cs: use the library's Core logger (`SuperLogger`, grep it) instead of Debug.LogWarning, as other GM code does; don't add a new logger.
2. Row 5 (asmdef check + debugger still) and row 6 (Rally compiles clean on its branch rules; game management save v1 untouched).
3. One self-check of row 3 in Play if room is left. All other PLAY rows (1, 2, 3, 4 real input, 7 clip) go to the checker: do not start them.
Update BUILD-NOTES-batch2.md and PROGRESS.md Handover, commit by path, report.
