You are the builder for ticket A4 (mega A, stage A4, tier medium: one batch, rows 1-6). Model: Sonnet medium.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A4-preloaded-and-labels.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A4/`. Notes: `BUILD-NOTES.md`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs. PlayMode tests only run with `--async-tests true`, then poll `unity command test status`.
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6, "Warnings, fixed as you go": fix warnings in the scripts you write or edit; no extra files; list any you leave, with the reason.
- Names (owner, 2026-12-01): every new or renamed name is as specific as possible (`ProfileNumber`, never a bare `Number`).
- Owner tie-breaker (2026-12-01): when two designs differ, pick the one most stable and easiest for the developer.

Starts from library main after A3 (the API cleanup): public names are `SaveActions`, `SaveFiles.GameProfileData`, `GameProfile.ProfileNumber`; do not rename public API. Row 6 (the development player) is run by the mega A exit checker: you only make it possible and write the steps; never launch a release build, Steam stays closed.
Saved data survives: moving the Lab config asset uses the move call (GUID kept), never a delete and re-create.

Forget anything from earlier conversations in this session: this is a new task.
