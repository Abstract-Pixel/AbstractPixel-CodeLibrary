You are the builder (batch 1 of 2: rows 1-4) for ticket A2 (mega A, stage A2).
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A2-migration-chain.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A2/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
Owner, 2026-12-01: Unity dialogs (for example "scene modified externally, Reload?") block every `unity command`. Follow PIPELINE.md "Unity pop-ups" whenever a command hangs, and after any scene or asset file changes on disk.

Background: stage A1 (write each file once, one address module, Save file format setting) is closed and pushed on library `main` (b9366f0). You build the core of the upgrade chain: format and data versions, before-upgrade backups, a failing step. You run on Opus because a wrong design here would corrupt every future game's saves. A Sonnet high builder does rows 5-7 from your `## Handover`. Forget anything from earlier conversations in this session: this is a new task.
