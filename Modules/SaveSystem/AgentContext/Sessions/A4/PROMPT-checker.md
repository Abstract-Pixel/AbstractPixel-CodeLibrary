You are the checker for ticket A4 (mega A, stage A4, tier medium: one session, rows 1-5; row 6 BUILD goes to the mega A exit checker). Model: Sonnet high.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A4-preloaded-and-labels.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A4/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs. PlayMode tests only run with `--async-tests true`, then poll `unity command test status`.
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6: fix warnings in the scripts you review; no extra files; list any you leave, with the reason.
- Names (owner, 2026-12-01): every new or renamed name is as specific as possible; list bare names as findings.
- Never end your turn to wait for tests: wait in a background Bash loop that polls `unity command test status` until done, then carry on.

Builder notes: `Sessions/A4/BUILD-NOTES.md`. Diff: library 147353a5..e3b6ee7a (save module plus `Core/Editor/PreloadedAssetsList` and the scene system's use of it); Lab commit 62fc92a (config move).
Already checked by the orchestrator (do not repeat): lint `--module SaveSystem --all` 0 (257 files); the save EditMode run and the PlayMode + sample run (result added below only if they fail).

## Decided by the orchestrator (owner tie-breaker: most stable and easiest for the developer)
The builder removed the "Tools > External Project Tools > Save System > Create Config" menu. A novice cannot "call" `SaveSystemConfigCreator.CreateConfig()`, and the no-game-profile error (`Runtime/Core/NoGameProfileOpenError.cs`) still names that menu. Put the menu item back at the same path, calling `SaveSystemConfigCreator.CreateConfig()` (it makes the config in `Assets/Settings/SaveSystem/`, preloads it, and selects it; if one exists, it selects that one). Make the README Quick start say "pick Tools > External Project Tools > Save System > Create Config" again. This is your small fix (one menu file plus the README line); commit it as `A4: checker: ...`.

## Check closely
- Row 4: by hand in Play mode, samples 01 and 03 save, stop Play, enter Play, values back, with the config in `Assets/Settings/SaveSystem/` (stills). Revert scene churn after.
- Row 5: open a scene with saved objects, flip each switch in Preferences, and see the Hierarchy follow both at once (stills at 480 and 1200 px). The builder could not see it on screen.
- The Editor writes the config into ProjectSettings.asset Preloaded Assets by itself on load: say whether it adds only that one entry and never touches other preloaded assets (Game Management's and Scenes' settings must stay).
- Saved data: the Lab config GUID is unchanged after the move (compare to 147353a5).

Forget anything from earlier conversations in this session: this is a new task.
