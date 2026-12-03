You are the builder for ticket C4, batch 4g (row 15: make first page visits fast; row 17: retake the 3 remaining Save and Game Management guide images).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (latest "# C4 batch" handover and the Trap lines of batches 3b, 3c, 3d: DISPLAY1, reopen the window, Refresh + RequestScriptCompilation when unfocused). Library main is at 5e1afeb3 or later. Read the "# C4 batch 4e" and "# C4 batch 4f" handovers (timings, traps, staging).
Your rows ONLY: 15 (first: first visit of save-data 1141 ms, migration 945 ms, quick-start 483 ms; target under 0.2 s; profile first, fix the slowest part in the engine, generic, keep the look identical; before/after timings in BUILD-NOTES), then 17 for these 3 images only: Hierarchy badge, Savable Bridge inspector, GM debugger (Play-mode staging as in the 4e handover). The 7 Scenes images left (scene setup, override-from-set, override-on, spawn-point, relocatable, relocation-label) and the GM state inspector are deferred by the orchestrator; row 13 PLAY is OWNER steps already. Do not touch them.
The look reference is the C1 prototype in the Lab, Assets/SaveDocsLookPrototype (menu Tools/Prototype/Save Docs Look), plus AC/DECISIONS.md "Docs and onboarding look": copy what it shows, never its styles.
Owner's words (2026-12-03, shortened): the images inside the documentation are not taken properly; retake them again when we are done. This is the last build batch: every page change is in, so retake every guide image now.
Rules:
- Row 16 (generic engine) applies to every row: the tab control, JSON coloring, subpart heading, header tints and history drag live in EditorModules/Documentation and know nothing about saving.
- Use `--timeout 90` on every `unity command script run`. Prefer a script reload over quitting the Editor (TRAPS.md).
- Stills with EditorProbe.ScaleUp (2x), see TRAPS.md and the 3a handover. Read every still you cite. Return the docs window to normal size at the end.
- Context: check `get_usage` after each row. At 250k: commit what passes, write ## Handover (rows left), end. Never pass 275k.
- Unity pop-ups: PIPELINE.md "Unity pop-ups"; revert sample scene churn. No background or endless focus loops.
- Readable code, zero new warnings. Docs and Save tests before you end; lint by hand if the script prints nothing.
- Never end your turn to wait for tests: poll in a background Bash loop. Never ask questions; log choices.
- Model: Sonnet medium. Commit on library main by path, task id first.
- Budget your context: the last builder used ~250k on two rows. Keep reads narrow (grep, line ranges), don't reread big files, and don't read stills you won't cite.
- ffmpeg: for row 17 a before/after pair per module (hstack) and a zoomed crop of text.
- Do not retake the config inspector image (it moves to Project Settings in C2); fix its import and drawing only.
- Row 13 PLAY: real warning, real Console click, real hover; if the link cannot be clicked for real, mark OWNER with exact steps; never PASS from a method call.
- Budget your context: builders have used about 120k per UI row. Keep reads narrow.
- Each retake keeps the same logical size and content as the old picture so the page marks stay right; compare old and new side by side (ffmpeg hstack, old scaled up 2x) and read it.
