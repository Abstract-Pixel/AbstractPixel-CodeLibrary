You are the builder for ticket 17-controller-navigation.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/17-controller-navigation.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/17-controller-navigation/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
Lint also covers GameManagement: run it with --module GameManagement too; only new errors count (about 50 older ones exist).
This session: batch 2 of ticket 17. Read PROGRESS.md Handover and the two "Owner request (2026-12-05)" sections at the end of the ticket. Do, in order:
1. Right from Back jumps to Audio (09c finding): fix with explicit navigation.
2. Owner: scroll bar always visible on every tab, short and long.
3. Owner: background on every Setting Row with hover, selected and pressed feedback (Selectable transition on one named background object).
4. Further must-have rows if room is left.
Weekly usage is at 92%: read only what you need. One self-check still per change in GmStrangerTest. Real-input PLAY, the Rally walk and the clips go to the checker. Update BUILD-NOTES-batch2.md and PROGRESS.md Handover, commit by path, report.
