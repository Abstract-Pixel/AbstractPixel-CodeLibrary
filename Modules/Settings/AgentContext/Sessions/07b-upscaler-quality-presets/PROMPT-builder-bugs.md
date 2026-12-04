You are the builder for ticket 07b-upscaler-quality-presets, bug round.
Read ~/.claude/skills/feature-run/BUILDER.md by path (do not use the Skill tool), then this folder's BUG-LIST.md. Read only what the bugs need.
Session folder: LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Sessions/07b-upscaler-quality-presets/. Last message: the four plain lines, then STATUS.
Numbers: START_MAX 80000, WRAP_AT 250000, STOP_AT 275000.
Fix B07b-1 (Controls tab does not scroll) and B07b-2 (pad reveal stops half a row short). Check each once in Rally Play mode through the virtual pad and mouse wheel, per the bug's Steps. Re-record rally_pause_settings_scroll.mp4 to show the Controls tab scrolling by wheel, bar and pad (480p, under 2 MB, inside Unity).
Readable code, zero new warnings. Commit by path with the 07b prefix. Note what you did in BUG-LIST.md (mark FIXED, not verified).
Never end a turn to wait on an Editor: wait inside the turn with a run_in_background loop (sleep 20). Stuck Editor or pop-up: close and reopen with the unity CLI yourself (Steam closed).
