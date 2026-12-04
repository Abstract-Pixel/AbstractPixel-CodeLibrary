You are the builder for ticket 09-create-settings.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Wayfinder/tickets/09-create-settings.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/09-create-settings/. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Never end a turn to wait on an Editor or a build: wait inside the turn with a run_in_background loop (sleep 20) that exits when ready. Editor check: `unity command editor status`. Stuck Editor or pop-up: close and reopen it with the unity CLI yourself (Steam closed). Before any Rally player build, back up Rally's uncommitted font and material files (TRAPS.md). Take small stills of what the player sees.
Lint (new rules, PIPELINE.md "Lint rules"): run `bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since <your start commit> --module Settings` from the library root before each commit; the orchestrator's gate fails on any ERROR.
Owner's priority: stability first, then clean code. The lint is your first code reviewer: 0 errors before each commit.
This session: batch 1 = must-haves 1-4 plus the "Ultra quality level" section at the end of the ticket (Create Settings adds Ultra when missing; game management setup never does). Rows 5-9 come later.
Input: never computer-use access cards (they time out, owner away). Use AgentContext/Tools/os_input.ps1 for real clicks in Unity windows, or the unity CLI. Never touch Windows Security, sign-in or UAC boxes.
Owner priority: stability and ease of use first. Owner clip of every Create Settings step only once it all works (low-res, inside Unity, videos/ here).
6.7 testing: GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest, 6000.7.0b4). It already has Ultra from 07c: restore its QualitySettings and delete "PC_RPAsset Ultra.asset" first (07c CHECK-REPORT says how).
