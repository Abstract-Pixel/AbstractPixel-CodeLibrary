You are the builder for ticket C4, batch 4a (rows 19, 20, 21: history resize fixed, gentle header tint, darker side panels).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (latest "# C4 batch" handover and the Trap lines of batches 3b, 3c, 3d: DISPLAY1, reopen the window, Refresh + RequestScriptCompilation when unfocused). Library main is at ab4081fb or later.
Your rows ONLY: 19, 20, 21. Everything else in the ticket belongs to other batches.
The look reference is the C1 prototype in the Lab, Assets/SaveDocsLookPrototype (menu Tools/Prototype/Save Docs Look), plus AC/DECISIONS.md "Docs and onboarding look": copy what it shows, never its styles.
Owner's words (2026-12-03, shortened): the resizable history is completely broken: hovering starts a resize, it is not aligned, spacing is off, and it is white by default. The title tint is too much and feels custom; make it slightly tinted green like Unity, not full on. The right panel is darker; make the left panel the same so the middle is the focus. Owner stills: Sessions/C4/owner-history-resize-broken.png, owner-header-tint-too-strong.png.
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
- ffmpeg (PIPELINE.md "Verify UI with ffmpeg"): before/after hstack for rows 20 and 21; for row 19 zoom-crop the separator in its default and hover states.
- Row 19 PLAY: real mouse through the unity CLI or an Editor event script that sends real MouseMove/MouseDown events to the window; a method call that sets the width is not a PASS. If no real input is possible, mark OWNER with exact steps.
- Budget your context: builders have used about 120k per UI row. Keep reads narrow.
