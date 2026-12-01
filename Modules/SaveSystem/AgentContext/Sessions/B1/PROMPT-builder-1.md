You are the builder for ticket B1 (mega B), batch 1: rows 1-3.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/B1-rally-code-v2.md.
Read nothing else until the ticket says so. Session folder: C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/B1. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
- Library base: library main 1bc14ffc (mega A closed and pushed). Do not redo mega A checks.
- Steam is closed (orchestrator shut it down). Keep it closed. Never launch a release build.
- Before touching Rally: record git status --porcelain and hashes of every modified/untracked Rally file (PIPELINE.md). Rally already has owner changes in MainMenu.unity, a TMP font, two skybox .mat files and RallyGameStateCatalog.asset: leave them alone, never commit them.
- Never touch: DebugDataBase.asset, Lab Assets/GameManagementUIPrototype/, Lab Assets/GameManagement/, Lab ProjectSettings/, Lab DefaultVolumeProfile.asset, Rally fonts, catalog, SteamWriteGuard files.
- Saved data must survive: FormerlySerializedAs, MovedFrom, git mv with .meta. Never weaken or delete tests.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs.
- Warnings: follow PIPELINE.md Save rule 6, "Warnings, fixed as you go".
- Names: every new or renamed name is as specific as possible; no bare names.
- Never end your turn to wait for tests or compiles: wait in a background Bash loop that polls until done, then carry on.
- Commit by path, task id first. Do not push; the orchestrator pushes at stage close.
