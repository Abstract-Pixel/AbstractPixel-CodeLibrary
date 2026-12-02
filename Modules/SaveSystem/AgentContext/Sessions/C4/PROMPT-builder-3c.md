You are the builder for ticket C4, batch 3c (rows 10b and 14: a step-through that tells the real write story, history row that fits pages and drags). Rows 8b and 12 are done (ac27b651, a7075693).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md ("# C4 batch 3b" and its ## Handover, including its Trap line about DISPLAY1 and reopening the window). Library main is at 04cc4388 or later. Do rows 10b first, then 14. Row 18 and rows 13, 17, 15 are NOT yours.

Owner stills for this batch: Sessions/C4/owner-tryit.png (today's try-it: separate lesson buttons, no code, plain JSON) and Sessions/C4/owner-history-overlap.png. The look reference is the C1 prototype in the Lab, Assets/SaveDocsLookPrototype (menu Tools/Prototype/Save Docs Look): copy what it shows, never its styles; build into the engine's real formatting.
Owner's words for this batch (shortened): the page title has no colored title marker with a background and the headers are not colored (row 12); the history row is still not resizable (row 14); the try-it lessons should be one long tab row with separators, show each lesson's code, color the JSON (row 8b); the step-through is bare bones and looks as if the live data goes away, and it never shows the temp file in a separate folder moved and renamed into the real folder (row 10b); a section with three kinds of thing in it (rename: fields, classes, [Save] to ISavable) needs labeled subparts, everywhere (row 18, later batch).

Rules:
- Row 16 (generic engine) applies to every row: the tab control, JSON coloring, subpart heading, header tints and history drag live in EditorModules/Documentation and know nothing about saving.
- Row 10b: read the real save write code first and quote the lines in BUILD-NOTES; the animation shows that order, not a guess.
- Do not retake the config inspector image (row 17 note); rows 17, 13, 15 and 18 are later batches.
- Use `--timeout 90` on every `unity command script run`. Prefer a script reload over quitting the Editor (TRAPS.md).
- Stills with EditorProbe.ScaleUp (2x), see TRAPS.md and the 3a handover. Read every still you cite. Return the docs window to normal size at the end.
- Context: check `get_usage` after each row. At 250k: commit what passes, write ## Handover (rows left plus later rows 18, 13, 17, 15), end. Never pass 275k.
- Unity pop-ups: PIPELINE.md "Unity pop-ups"; revert sample scene churn. No background or endless focus loops.
- Readable code, zero new warnings. Docs and Save tests before you end; lint by hand if the script prints nothing.
- Never end your turn to wait for tests: poll in a background Bash loop. Never ask questions; log choices.
- Model: Sonnet medium. Commit on library main by path, task id first.
- ffmpeg (PIPELINE.md "Verify UI with ffmpeg"): for row 10b take a run of 2x stills while the step-through plays, join them into one frame sheet and a gif, and read the sheet to prove nothing overlaps mid-move. For row 14 put 480 and 1200 px side by side with hstack.
- Budget your context: the last builder used ~250k on two rows. Keep reads narrow (grep, line ranges), don't reread big files, and don't read stills you won't cite.
