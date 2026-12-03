You are the builder for ticket C2 (shared onboarding framework; Game Management onboarding moved onto it), all rows 1-5, Opus low.
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C2-onboarding-framework.md, and AC/DECISIONS.md "Docs and onboarding look" (onboarding line).
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C2 (write BUILD-NOTES.md there). Last message: the four plain lines, then STATUS.
Numbers: START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file. Check get_usage after each row.
Order: take the BEFORE stills of every Game Management onboarding step and the run-again view FIRST (760 px, 2x, EditorProbe.ScaleUp, TRAPS.md), before any code change. Then rows 1-3 (framework, tests first for the logic), commit; then rows 4-5 (move Game Management, git mv to keep GUIDs), commit.
Rules:
- The framework is generic (EditorModules/Onboarding, asmdef AbstractPixel.EditorModules.Onboarding, Core editor only); no Game Management or Save names inside it. C3 builds the Save onboarding on it next (steps rail on the left with ticks, live preview of what the step changes: leave room for that, do not build it).
- Look rules from the owner: gentle Unity-like tints, dim separators that turn white only on hover/drag, side panels darker than the middle, sharp text.
- ffmpeg (PIPELINE.md "Verify UI with ffmpeg"): before/after hstack per step; read every pair you cite.
- Game Management onboarding tests pass unchanged; never weaken a test. Its folder's line count must drop.
- Use `--timeout 90` on every `unity command script run`. Prefer a script reload over quitting the Editor. Unity pop-ups: PIPELINE.md. Revert scene/asset churn; the Lab's ProjectSettings and the owner's files stay untouched.
- Readable code (plain names, no var, one type per file, about 400 lines max), zero new warnings. Tests and lint before you end.
- At 250k: commit what passes, write ## Handover (rows left), end. Never pass 275k. Never ask; log choices. Never end your turn to wait; poll in a Bash loop.
- Commit on library main by path, task id C2 first.
