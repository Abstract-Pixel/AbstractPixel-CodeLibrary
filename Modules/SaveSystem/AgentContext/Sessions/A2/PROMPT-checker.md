You are the checker for ticket A2 (mega A, stage A2, tier big: one checker session covers rows 1-7).
Read ~/.claude/skills/feature-run/CHECKER.md by path (do not use the Skill tool), then your ticket: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/A2-migration-chain.md` (paths from the Lab root `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab`).
Read nothing else until the ticket says so. Session folder: `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/A2/`. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines, 1 file.

Builder notes: `Sessions/A2/BUILD-NOTES.md` (batch 1, rows 1-4, commit 917580d) and `Sessions/A2/BUILD-NOTES-batch2.md` (rows 5-7, commits 4b26128 and f1797e3). Diff to check: b9366f0..f1797e3 (A1 close to now), save module only (ignore AgentContext/ and the GameManagement commit 6a2e92f).
Already checked by the orchestrator (do not repeat): lint `--since 917580d --module SaveSystem` returns 0; the save EditMode assembly run passes 438 of 438.
Judge one design choice against `AgentContext/DECISIONS.md`: a failed data upgrade step resets only that one object to defaults (the ticket row said the whole file). Say plainly whether it matches the owner's decisions; if not, it is a bug-list item, not something you change.
Row 7 was done by code (script eval), not by pressed buttons, because no agent tool presses the samples' IMGUI buttons. Do not mark it PASS for real input; OWNER is the right result for the button part.

Owner, 2026-12-01: Unity dialogs (for example "Scene(s) Have Been Modified") block every `unity command`. Follow PIPELINE.md "Unity pop-ups" whenever a command hangs, and after tests or scene changes. After any test or Play run, revert churn in `Samples/01 Save A Field/Save A Field.unity` with git checkout.

Forget anything from earlier conversations in this session: this is a new task.
