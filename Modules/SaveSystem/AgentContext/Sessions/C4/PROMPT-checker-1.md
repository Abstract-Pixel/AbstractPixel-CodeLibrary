You are checker 1 for ticket C4 (the Save docs on the shared docs engine), Opus low.
Read ~/.claude/skills/feature-run/CHECKER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md, AC/DECISIONS.md "Docs and onboarding look", and Sessions/C4/BUILD-NOTES.md (each batch's "Checked / Not checked / Surprises" lines; read only what your areas need).
Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Write results to CHECKS-1.md (exact command or still and result per row). Last message: the four plain lines, then STATUS.
Numbers: START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file. Check get_usage after each area.
Owner stills of what was wrong before: Sessions/C4/owner-*.png. The owner is picky about look: compare with the C1 prototype in the Lab (Assets/SaveDocsLookPrototype, menu Tools/Prototype/Save Docs Look) and with how Unity's own windows look; gentle tints, dim separators, sharp text.
Your areas (at most 5 LOOK/PLAY areas; the rows in one area are checked together):
1. Try-it (rows 8, 8b, 9): each lesson, both ways, Run, code shown and colored, JSON colored, tab row looks like one joined control; Scenes status demo unchanged in look.
2. Step-throughs (rows 10, 10b, 24): every step-through on every page (save, load order, startup, profiles, autosave, forget, upgrade on load): frame sheet with mid-move frames at 760 and 1200 px, nothing overlaps, the story matches the real code (10b: DiskStorageService.cs write order).
3. History row (rows 14, 14b, 19): fits pages, "N earlier", no overlap at 480/760/1200, separator dim by default and white only on hover/drag, hovering the trail does not start a resize, lines up with the "On this page" edge, real drag, width kept after reopening the window.
4. Header, tints, panels (rows 12, 20, 21): gentle tint (compare owner-header-tint-too-strong.png), lighter section headings, both side panels darker than the middle.
5. Word cards and Console links (rows 13, 25): real hover on a glossary word shows the styled card; a real save warning in the Console has the link and a real click opens its Problems entry.
Also TEST: docs and Save test suites; row 16 grep (no Save names in EditorModules/Documentation outside tests) and the non-save reuse page.
Rules:
- Take your own 2x stills (EditorProbe.ScaleUp, TRAPS.md; window on DISPLAY1; reopen the docs window after code changes). Use ffmpeg (PIPELINE.md "Verify UI with ffmpeg"): frame sheets for every animation including mid-move frames, hstack pairs, zoom crops. Read every still you cite.
- PLAY means real input: Editor events sent to the window (SendEvent MouseMove/MouseDown/MouseDrag) or the unity CLI; a method call is never PASS. If real input is impossible, mark OWNER with exact steps.
- Fix SMALL_BUG items yourself and commit by path on library main (task id C4 first). Bigger ones go to BUGS.md with steps, for one fix round.
- Code quality is a pass/fail row: read the new engine and Save docs code your areas touch for readability (plain names, no var, one type per file, files about 400 lines, comments say why, no dead code) and zero new warnings.
- Use `--timeout 90` on every `unity command script run`. Unity pop-ups: PIPELINE.md. Revert scene/asset churn. Never ask; log choices. Never end your turn to wait; poll in a Bash loop.
