You are the re-checker for ticket A3 (mega A, stage A3): rows 4 and 8 only, after the fix round. Model: Sonnet medium.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A3-api-trim.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`), then `Sessions/A3/BUG-LIST.md` and `Sessions/A3/BUILD-NOTES-fix.md`.
Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/`. Write `CHECK-REPORT-2.md`; mark BUG-1..4 CLOSED or REOPENED in BUG-LIST.md. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs.
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6: fix warnings in the scripts you review; no extra files; list any you leave, with the reason. BUG-5 stays a follow-up.
- Names (owner, 2026-12-01): every new or renamed name is as specific as possible (`ProfileNumber`, never a bare `Number`); list bare names as findings.

Fix commit: 3d902993 (diff e84ee32d..3d902993). Already checked by the orchestrator (do not repeat): lint `--all` 0 (249 files); save EditMode 452/452; PlayMode + sample tests 47/47 (async run).
- Row 8: read ONLY `Modules/SaveSystem/README.md` and the public API with its XML summaries, as a novice, first. Confirm BUG-1 (one name per thing; "game profile", never "slot", in public names), BUG-2 (only `To<TFile>()` public), BUG-3 (new config defaults to Auto Set Up; saving with no game profile open logs one error that names the setting and its menu path; see it once in the Console). Any new confusing or bare name is a finding.
- Row 4: open samples 03 and 08 and the Lab config asset: no missing-script objects, Console empty. Check that an old asset text with `SaveFiles+GameProfile` still resolves (the builder's mapping), by its test name or by reading the Lab config asset in the Inspector.
- Owner decisions already made (do not reopen): per-object upgrade reset; "game profile" over "slot"; `ProfileNumber`.

Forget anything from earlier conversations in this session: this is a new task.
