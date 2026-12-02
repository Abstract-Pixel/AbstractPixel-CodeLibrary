You are the builder for ticket C4, batch 3b (rows 12, 14, 8b, 10b, 18: tinted page header and section headings, resizable history row, try-it look with code and JSON colors, a step-through that tells the real write story, labeled subparts).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (## Handover of batch 3a part 2). Library main is at f7aa3a25 or later.

Owner stills for this batch: Sessions/C4/owner-tryit.png (today's try-it: separate lesson buttons, no code, plain JSON) and Sessions/C4/owner-history-overlap.png. The look reference is the C1 prototype in the Lab, Assets/SaveDocsLookPrototype (menu Tools/Prototype/Save Docs Look): copy what it shows, never its styles; build into the engine's real formatting.
Owner's words for this batch (shortened): the page title has no colored title marker with a background and the headers are not colored (row 12); the history row is still not resizable (row 14); the try-it lessons should be one long tab row with separators, show each lesson's code, color the JSON (row 8b); the step-through is bare bones and looks as if the live data goes away, and it never shows the temp file in a separate folder moved and renamed into the real folder (row 10b); a section with three kinds of thing in it (rename: fields, classes, [Save] to ISavable) needs labeled subparts, everywhere (row 18).

Rules:
- Row 16 (generic engine) applies to every row: the tab control, JSON coloring, subpart heading, header tints and history drag live in EditorModules/Documentation and know nothing about saving.
- Row 10b: read the real save write code first and quote the lines in BUILD-NOTES; the animation shows that order, not a guess.
- Do not retake the config inspector image (row 17 note); row 17, 13 and 15 are batch 3c, not yours.
- Use `--timeout 90` on every `unity command script run`. Prefer a script reload over quitting the Editor (TRAPS.md).
- Stills with EditorProbe.ScaleUp (2x), see TRAPS.md and the 3a handover. Read every still you cite. Return the docs window to normal size at the end.
- Context: check `get_usage` after each row. At 250k: commit what passes, write ## Handover (rows left plus batch 3c rows 13, 17, 15), end. Never pass 275k.
- Unity pop-ups: PIPELINE.md "Unity pop-ups"; revert sample scene churn. No background or endless focus loops.
- Readable code, zero new warnings. Docs and Save tests before you end; lint by hand if the script prints nothing.
- Never end your turn to wait for tests: poll in a background Bash loop. Never ask questions; log choices.
- Model: Sonnet medium. Commit on library main by path, task id first.
