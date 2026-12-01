You are the checker for ticket A3 (mega A, stage A3, tier big: one checker session covers rows 1-8; LOOK/PLAY rows 4, 7, 8). Model: Sonnet high.
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A3-api-trim.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A3/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs (`Samples/01 Save A Field/Save A Field.unity` with git checkout).
- Warnings (owner, 2026-12-01): follow PIPELINE.md Save rule 6, "Warnings, fixed as you go": fix warnings in the scripts you review, then and there; no extra files; list any you leave, with the reason.

Builder notes: `Sessions/A3/BUILD-NOTES.md` (batch 1, rows 1-4 and 8, commit 6a488d3) and `Sessions/A3/BUILD-NOTES-2.md` (rows 5-7 and the Hierarchy test gate, commit 0b50a5c). Also `API-BEFORE.md`, `API-AFTER.md`, `MESSAGES.md`. Diff to check: 03c7cda..0b50a5c, save module code only (ignore AgentContext/; 0b50a5c is mostly git mv folder splits, so use `git diff -M` and check moves kept their `.meta`).
Already checked by the orchestrator (do not repeat): lint `--module SaveSystem --all` returns 0 (246 files); the save EditMode assembly run (result in your notes from the orchestrator if it fails, otherwise it passed).

Row 8, the novice read (the owner's rule, top of the ticket): for this row read ONLY `Modules/SaveSystem/README.md` and the public API (public types and members with their XML summaries), as a novice engineer who never saw the library. Do not read the builder notes or internal code first for this row. List every confusing name, overlap, missing summary or step the Quick start leaves out. A finding that is a small doc or summary fix (within SMALL_BUG) you fix; a public API rename goes to the bug list, not changed by you.
Row 7: no agent tool presses IMGUI/UI buttons. The builder drove Save All by code; the real mouse press is OWNER, never PASS.
Row 4: open each sample scene and the Lab config asset and show the Console has no missing-field warning.
Builder surprise to judge: samples 03 and 08 hold stray `Tests::` objects left by old tests (out of scope for A3); put it on the bug list as a follow-up, do not fix it here.

Forget anything from earlier conversations in this session: this is a new task.
