You are the builder for ticket 09-create-settings.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/09-create-settings.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/09-create-settings/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 2. Read BUILD-NOTES.md and PROGRESS.md Handover here first (batch 1 stopped at its context limit). Write BUILD-NOTES-batch2.md.
1. Do batch 1's UNVERIFIED rows: every PLAY and LOOK row of must-haves 1-4, the Ultra PLAY row in a fresh GmStrangerTest, Rally compile.
2. Then must-haves 5 and 6 (cold setup in a scratch project; hand-over path).
Lint: also run lint_gm.sh --module GameManagement. Its 26 errors are mostly older; but OnboardingBuilder.MakeMenus now has a 45-line body (limit 40): split it, since batch 1 grew it. Add no new errors in either module.
Input: never computer-use access cards. Use AgentContext/Tools/os_input.ps1 for real clicks in Unity windows, or the unity CLI. Never touch Windows Security, sign-in or UAC boxes.
6.7 testing: GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest, 6000.7.0b4); restore it fresh first (07c CHECK-REPORT says how).
