You are the builder for ticket C4, batch 4b (rows 22 and 25: upgrading page rewritten, styled word card tooltips).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (latest "# C4 batch" handover and the Trap lines of batches 3b, 3c, 3d: DISPLAY1, reopen the window, Refresh + RequestScriptCompilation when unfocused). Library main is at ab4081fb or later.
Your rows ONLY: 22, 25. Everything else in the ticket belongs to other batches.
The look reference is the C1 prototype in the Lab, Assets/SaveDocsLookPrototype (menu Tools/Prototype/Save Docs Look), plus AC/DECISIONS.md "Docs and onboarding look": copy what it shows, never its styles.
Owner's words (2026-12-03, shortened): the migration / file version part is extremely confusing: why do we need a function and write the old name as a string to replace it? It needs better explanation and properly formatted steps. The updated tooltips should show the word name and its definition, with styling.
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
- ffmpeg: for row 25 zoom-crop a real hover card; for row 22 a frame sheet if you add a step-through.
- Row 22: read the real upgrade code first (UpgradeStep, DataVersion, the loader) and quote file:line for every claim in BUILD-NOTES.
- Budget your context: builders have used about 120k per UI row. Keep reads narrow.
- Leftover from row 19 (small, do it first): the history separator must line up with the "On this page" panel edge below it (owner: "not aligned properly"). Make the history row width follow that panel's width (one shared width, dragging either moves both), engine-wide. Zoom-crop still at 1300 px.
