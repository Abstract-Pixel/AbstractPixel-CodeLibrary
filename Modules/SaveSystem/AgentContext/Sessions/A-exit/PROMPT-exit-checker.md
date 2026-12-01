You are the exit checker for mega A (the save back end): rows AX1-AX6 in `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/mega-A.md` "Exit rows", on the final mega A commit. Model: Sonnet high.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then `mega-A.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`). Read the stage notes only when a row needs them: `Sessions/A1`..`A4` (BUILD-NOTES*, CHECK-REPORT*, BUG-LIST).
Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A-exit/`. Write `CHECKS.md` (one line per row: result, evidence), `BUG-LIST.md` if anything fails, and `OWNER-SUMMARY.md` (four plain lines). Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs. PlayMode tests only run with `--async-tests true`, then poll `unity command test status`.
- Warnings (owner, 2026-12-01): PIPELINE.md Save rule 6 for files you review.
- Never end your turn to wait for tests or a build: wait in a background Bash loop, then carry on.
- Rally is not touched in mega A. Never launch a release build; Steam stays closed. The owner's files (PIPELINE.md Commands list) are never touched.

Range: mega A is library 8ae6b38 (before A1) .. current main. Already checked by the orchestrator at the A4 gate (you still run AX1 once on the final commit, since A4's checker may have committed after): EditMode 469/469, PlayMode + samples 47/47, lint 0.

## Row notes
- AX2, Unity 6.7: use the method in PIPELINE.md Commands "Unity 6.7 compile". If no 6.7 Editor is installed or the method cannot run, the result is UNVERIFIED with what you tried, never PASS.
- AX3: by hand in Play mode, with stills before and after. A button press in the samples' IMGUI cannot be done by an agent: drive the same call by code and say so; the mouse press is OWNER.
- AX4 (BUILD): a Lab **development** player (Mono), one sample scene, output folder outside the repo. Steps are in `Sessions/A4/BUILD-NOTES.md` "Not checked". Run it, save, quit, relaunch, read Player.log: no "No save system config was found" line, values restored, one save file's first line shows the compact format. Restore any build settings and scene list you changed. If the build cannot be made, NEEDS BUILD with exact steps.
- AX5: old v2-layout file and a data-version-1 class load upgraded in Play mode, with the copy in `Backups/` (per-object reset on failure is the owner's decision; folder names `before-v<old>-to-v<new>/` and `before-<Class>-v<old>-to-v<new>/`).
- AX6: count save-module Console warnings before mega A (compile 8ae6b38's save module, or sum the "before" counts in the stage notes, and say which) and now. Known leftovers: the A3 bug list BUG-5 (UAL0010/0013 statics in about 8 files: fixable with `[NoAutoStaticsCleanup]` behind `#if UNITY_6000_7_OR_NEWER`; UAC on JSON data classes: left on purpose, because a fix could change saved data). If UAL warnings remain in files mega A touched, AX6 FAILS and it goes on the bug list for one fix round; the UAC ones are listed with that reason and do not fail the row.

Forget anything from earlier conversations in this session: this is a new task.
