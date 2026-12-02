You are the builder for ticket C4, batch 3a part 2 (rows 8, 9, 10, 11: try-it engine block with three save lessons, Scenes status demo on that block, animated step-through, file format live preview).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
Continues: Sessions/C4/BUILD-NOTES.md (## Handover, "# C4 batch 3a").

The previous builder was stopped at its context limit in the middle of rows 8-11 and left UNCOMMITTED work in the library (run `git status` there):
- new `EditorModules/Documentation/Rendering/Blocks/`, `Styles/DocsBlocks.uss`, `Tests/DocsBlocksTests.cs`, `Modules/SaveSystem/Editor/Documentation/Blocks/`
- edits in `DocsStyles.cs`, `SaveSystemDocsHost.cs`, `SaveSystemDocsModule.cs`, `Runtime/AssemblyInfo.cs`, `SceneDocsStatusDemo.cs`, pages `guide/file-format.md`, `guide/save-data.md`, `guide/what-is-saved-where.md`
- stills `stills/b3a-tryit-*` and `b3a-steps-1-760.png`.
Step 1: read that diff, compile, run the docs and Save tests, and judge what is done. Keep what works, finish what is half done, commit by path. Do not throw it away unless it is broken; log the choice.

Rules:
- Row 16 (generic engine): blocks live in EditorModules/Documentation and know nothing about saving; the Save module only gives content and data.
- Row 11: "Auto" was removed in B3 (SaveFileFormat.cs line 6, SaveSystemConfigSO.cs line 32: build setting and Editor setting). Show the two formats and both settings; say an old Auto reads as Compact.
- Use `--timeout 90` on every `unity command script run`. Prefer a script reload over quitting the Editor (TRAPS.md).
- Stills with EditorProbe.ScaleUp (2x), see TRAPS.md. Read every still you cite.
- Context: check `get_usage` after each row. At 250k: commit what passes, write ## Handover (rows left plus batch 3b rows 12, 13, 14, 17, 15), end. Never pass 275k.
- Unity pop-ups: PIPELINE.md "Unity pop-ups"; revert sample scene churn. No background or endless focus loops.
- Readable code, zero new warnings. Lint and docs tests before you end.
- Never end your turn to wait for tests: poll in a background Bash loop. Never ask questions; log choices.
- Model: Sonnet medium. Commit on library main by path, task id first.
