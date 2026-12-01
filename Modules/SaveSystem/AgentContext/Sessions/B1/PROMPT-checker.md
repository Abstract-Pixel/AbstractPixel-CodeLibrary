You are the checker for ticket B1 (mega B).
Read ~/.claude/skills/feature-run/CHECKER.md and VERIFY.md by path (do not use the Skill tool), then your ticket: C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/B1-rally-code-v2.md, then C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/B1/BUILD-NOTES.md (both batches).
Session folder: C:/Users/avig7/Desktop/AllUnity/ActiveProjects/Abstract_Pixel_Lab/LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/B1. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Builder commits: Rally game-management-rework ab51ec2d3 and 788824fb4 (not pushed). Library main 1bc14ffc.
Main job beyond rows 1-3, 5, 6: row 4 is UNVERIFIED because in Play the main menu never shows (MainMenuRoot off, top state PlayStateSO). Find the cause.
- Suspect A: the owner's uncommitted RallyGameStateCatalog.asset (removes state 9ef073a3..., reorders). Suspect B: B1's changes (ManagerBootScene, GameManagment.prefab bridges, InputSettingsSavable etc.). Compare against git: read code and assets, read the Console and Play logs, inspect at runtime by reading only.
- NEVER modify, swap, restore or edit in memory the owner's files (catalog, fonts, MainMenu.unity, skyboxes, SteamWriteGuard files, DebugDataBase.asset). ScriptableObject changes made in Play mode persist, so do not set fields on them either.
- If the cause is B1's code: fix it if within SMALL_BUG, else bug list. Then do row 4 fully (fresh save, keyboard and simulated gamepad, enter Play twice).
- If the cause is the owner's catalog: row 4 = OWNER with exact steps and the evidence; do every other row you can.
- Real save: a backup already exists at save-backup-b2-20261201-223351 (never overwrite it). Before any Play that may touch the real save, make your own NEW backup with hashes, restore after, compare.
- Rally tests: only Rally's own assemblies (--filter Assembly-CSharp-Editor), never unfiltered. The 10 RunTimeRulesTests failures are balancing, not save: confirm and mark KNOWN.
- Rally Editor stays open. If it stops answering the CLI ~20 min, quit it via a unity command and reopen with unity open; never wait for the owner.
- Steam may stay open; never -allowSteamWrites; never a release build.
- Unity pop-ups: PIPELINE.md "Unity pop-ups". Warnings: fix as you go in files you touch. Never end your turn to wait; wait in a Bash loop. Fully autonomous: the owner is away, never ask.
