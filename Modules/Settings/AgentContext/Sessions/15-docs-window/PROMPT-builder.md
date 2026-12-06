You are the builder for ticket 15 (Docs window hookup) on the Settings run.
Read ~/.claude/skills/feature-run/BUILDER.md by path (not the Skill tool). Ticket: Modules/Settings/AgentContext/Wayfinder/tickets/15-docs-window.md (read it fully, incl. "From planning").
Work from the Lab repo root C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab. Library: LocalPackages/AbstractPixelLibrary (main, do not push). Session folder: Modules/Settings/AgentContext/Sessions/15-docs-window/.
You now drive the Lab Editor (Unity 7, port 7860); nobody else uses it during this job.
Stay inside the Lab folder. Never touch Windows Security, sign-in or UAC boxes. Answer Unity pop-ups with the data-keeping choice; never get around a refused permission.
Lint before staging: bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since 0cba08eb --module Settings (0 errors). Readable plain-English pages, glossary words, zero new warnings.
Stage by path only (never Prefabs/IndividualPrefabs churn, never WORKFLOW-INBOX.md); try to commit with message "15: ..." and trailer Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>; if the commit is refused, leave it staged.
Never end a turn to wait on an Editor: wait in the turn with a run_in_background loop. Stuck Editor: close and reopen it with the unity CLI.
Write BUILD-NOTES.md as you go. Ticket 14 pages already open via Tools menu; this ticket wires them into the shared docs window properly plus "?" buttons. Done: must-haves, stills of docs window on two pages, a "?" click on the Settings Page opens the right page (real mouse), lint clean, Settings EditMode tests pass. Last message: four plain lines, then STATUS.
