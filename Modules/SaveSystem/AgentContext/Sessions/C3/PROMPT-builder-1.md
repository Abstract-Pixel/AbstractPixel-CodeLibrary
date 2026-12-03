You are the builder for ticket C3 batch 1: rows 1, 2, 3, 6 and 8 (settings page, problems with fix buttons, Undo, icon and accent, docs config image). Sonnet.
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C3-settings-and-onboarding.md, AC/DECISIONS.md "Docs and onboarding look", and Sessions/C2/BUILD-NOTES.md (the framework you build on).
Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C3 (BUILD-NOTES.md there; continue the previous batch's ## Handover if one exists). Last message: the four plain lines, then STATUS.
Numbers: START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file. Check get_usage after each row.
Rules:
- Look from the owner: match the C1 approved stills (Lab Assets/SaveDocsLookPrototype, menu Tools/Prototype/Save Docs Look) with the real engine formatting, never the prototype's styles; gentle Unity-like tints, dim separators white only on hover/drag, side panels darker than the middle, sharp text, long names readable at 480/760/1200 px.
- ffmpeg (PIPELINE.md "Verify UI with ffmpeg"): hstack of your still next to the approved still; frame sheets for anything animated. Read every still you cite (2x, EditorProbe.ScaleUp).
- Generic pieces go in the shared modules (EditorModules/Onboarding, EditorModules/Documentation); Save content stays in the Save module.
- PLAY rows use real input (SendEvent or the unity CLI); a method call is not PASS; if impossible, OWNER with exact steps.
- Use `--timeout 90` on every `unity command script run`. Unity pop-ups: PIPELINE.md. Revert churn; owner files untouched.
- Readable code, zero new warnings, tests first for logic. Tests and lint before you end.
- At 250k: commit what passes, write ## Handover, end. Never pass 275k. Never ask; log choices. Never end your turn to wait.
- Commit on library main by path, task id C3 first.
- Row 8 last: retake the docs config image from the finished page.
