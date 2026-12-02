You are the builder for ticket C4, batch 3a (rows 8, 9, 10, 11 and 14b: try-it engine block with the save lessons, Scenes status demo on that block, animated step-through, file format live preview, history row overlap bug).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4/BUILD-NOTES.md (## Handover). Append your notes under "# C4 batch 3a"; replace the ## Handover for batch 3b (rows 12, 13, 14, 17, 15).
- Only rows 8, 9, 10, 11, 14b. Row 16 (generic engine) applies to everything you build: blocks live in EditorModules/Documentation and know nothing about saving; the Save module only gives content and data. Also move `DocsIcons.SaveDisk` out of the engine into the Save docs module.
- Row 11 says "Auto's reason", but batch 2 found the code has only Readable and Compact. Before building row 11, read the format setting as A1 and B3 left it (AC/DECISIONS.md, the save settings code) and show what the code really does; log the choice.
- Look reference: Assets/SaveDocsLookPrototype/ (never copy its styles). Read AC/DECISIONS.md "Docs and onboarding look".
- Stills with EditorProbe.ScaleUp (2x), see TRAPS.md. Read every still you cite.
- Watch your own context: hand over at WRAP_AT 250000, never pass STOP_AT.
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs. Prefer a script reload over quitting the Editor (TRAPS.md: quit can crash 7000.0.0a16).
- Never start a background or endless focus loop (TRAPS.md).
- Fix warnings in scripts you write or edit; readable code, zero new warnings. Names as specific as possible.
- Never end your turn to wait for tests or helpers: poll in a background Bash loop.
- Stuck Editor: close and reopen via the unity CLI yourself. Stills from the Unity Editor only.
- Never ask questions; choose the safest reversible option and log it in the session folder.
- Model: Sonnet medium. Commit on library main by path, task id first.
