You are the builder for ticket C4, batch 1 (rows 1, 2, 3: engine items (a) toolbar collapse, (b) per-module accent and icon, (e) copy button; type-name links; Scenes and Game Management docs unchanged otherwise).
Read ~/.claude/skills/feature-run/BUILDER.md and ~/.claude/skills/feature-run/VERIFY.md by path (do not use the Skill tool), then your ticket: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Wayfinder/tickets/C4-docs.md.
Read nothing else until the ticket says so. Session folder: LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/AgentContext/Sessions/C4. Last message: the four plain lines, then STATUS.
Numbers (from SKILL.md): START_MAX 80000, WRAP_AT 250000, STOP_AT 275000, SMALL_BUG 90 lines 1 file.
- Only rows 1-3 in this batch. End with a ## Handover for rows 4-7 (pages) and 8-15 (new blocks).
- Look reference for later rows: Assets/SaveDocsLookPrototype/ (never copy its styles). Read AC/DECISIONS.md "Docs and onboarding look".
- Unity pop-ups: follow PIPELINE.md "Unity pop-ups"; revert sample scene churn after test or Play runs.
- Fix warnings in scripts you write or edit; readable code, zero new warnings. Names as specific as possible.
- Never end your turn to wait for tests: poll `unity command test status` in a background Bash loop.
- Stuck Editor: close and reopen via the unity CLI yourself. Stills from the Unity Editor only (EditorProbe).
- Never ask questions; choose the safest reversible option and log it in the session folder.
- Model: Sonnet medium. Commit on library main by path, task id first.
