You are the builder for ticket 14 (Docs pages and the sample) on the Settings run.
Read ~/.claude/skills/feature-run/BUILDER.md by path (not the Skill tool). Ticket: Modules/Settings/AgentContext/Wayfinder/tickets/14-docs-pages-and-sample.md (read it fully, incl. "From planning").
Work from the Lab repo root C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab. Library: LocalPackages/AbstractPixelLibrary (main, do not push). Session folder: Modules/Settings/AgentContext/Sessions/14-docs/.
You now drive the Lab Editor (Unity 7, port 7860); nobody else uses it during this job.
Stay inside the Lab folder. Never touch Windows Security, sign-in or UAC boxes. Answer Unity pop-ups with the data-keeping choice; never get around a refused permission.
Lint before staging: bash Modules/GameManagement/AgentContext/Tools/lint_gm.sh --since 1a8aa143 --module Settings (0 errors). Readable plain-English pages, glossary words, zero new warnings.
Stage by path only (never Prefabs/IndividualPrefabs churn, never WORKFLOW-INBOX.md); try to commit with message "14: ..." and trailer Co-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>; if the commit is refused, leave it staged.
Never end a turn to wait on an Editor: wait in the turn with a run_in_background loop. Stuck Editor: close and reopen it with the unity CLI.
Write BUILD-NOTES.md as you go. Done: pages + contents tree, README links, sample 01 runs in Play mode (Game-view still saved here), page check (every page exists, links resolve). Last message: four plain lines, then STATUS.
