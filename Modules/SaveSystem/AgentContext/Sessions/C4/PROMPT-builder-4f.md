You are the builder for ticket C4, batch 4f (finish row 17: retake the 14 guide images at 2x; row 13 PLAY proof; row 15 page open time).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (latest "# C4 batch" handover and the Trap lines of batches 3b, 3c, 3d: DISPLAY1, reopen the window, Refresh + RequestScriptCompilation when unfocused). Library main is at b785539b or later. The import rule and @2x drawing are DONE; follow the "# C4 batch 4e" handover exactly (staging list, sizes, the split-and-vstack plan for tall images, opener names).
Your rows ONLY: 13 (PLAY proof only; code is done), 17, 15. Everything else in the ticket belongs to other batches.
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
- Order: the 6 images that fit in one grab first, commit; then the 8 tall ones with the vstack plan, commit after each 2-3. Then row 15 (timing is cheap). Row 13 PLAY last; if real input fails, OWNER steps.
- Each retake keeps the same logical size and content as the old picture so the page marks stay right; compare old and new side by side (ffmpeg hstack, old scaled up 2x) and read it.
