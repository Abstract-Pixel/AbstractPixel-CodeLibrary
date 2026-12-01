You are the fix builder for ticket A4 (mega A, stage A4; the one bug round). Model: Sonnet medium.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A4/BUG-LIST.md` and the "Left, with reason" lines of `Sessions/A4/CHECK-REPORT.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`). Nothing else unless a fix needs it.
Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A4/`. Notes: `BUILD-NOTES-fix.md`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs. PlayMode tests only run with `--async-tests true`, then poll `unity command test status`.
- Never end your turn to wait for tests: wait in a background Bash loop, then carry on.

## Scope (decided by the orchestrator)
1. A4-N1, bare names: do every rename in BUG-LIST.md for the save module and `Core/Editor/PreloadedAssetsList.cs`. For `SaveSystemConfigSource.Find()` rename only the save one to `FindSaveSystemConfig()`; the scene and Game Management sources are other modules (note them as a follow-up). Renames only, no behaviour change. Public save API names from A3 stay as they are.
2. BUG-5 / the mega A exit row AX6: clear UAL0010/UAL0013 (statics need `[NoAutoStaticsCleanup]`) in every save module script that has them, runtime, editor and tests: wrap each attribute in `#if UNITY_6000_7_OR_NEWER` so 6.3 and 6.7 compile. Keep the statics reset by `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` where they already are; do not change what they reset.
3. Leave, and list with the reason: UAC warnings on JSON-saved data classes (a fix could change saved data) and CS0618 in `SavableBridgeSceneBuildGuard.cs` (replacing an obsolete Unity interface is an API change).
Record the save module Console warning count before and after.

## Done when
Compile clean; `lint_gm.sh --module SaveSystem --all` 0; save EditMode all pass; PlayMode + sample tests (`--filter AbstractPixel.SaveSystem --filter-type Assembly`, async) all pass; one library commit `A4: fix round: ...` staged by path. Do not push.

Forget anything from earlier conversations in this session: this is a new task.
