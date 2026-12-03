# Workflow inbox (append only)

Any role adds one line when something cost time or went wrong: what happened, what it cost, the change you suggest, the
file it affects. Rules never change mid-ticket. At a ticket close the retro lists each line as promote to a rule, turn
into a script, or drop, and the owner approves the list once. Lessons for every project go to
`~/.claude/skills/feature-run/IMPROVEMENTS.md` instead.

| Date | Line |
|---|---|
| 2026-11-29 | Planner: estimates are guesses from the game management ledger (one medium ticket, builder plus checker plus hand-off, used about 20 to 25% of a 5-hour window, about 4% of the week). After the first closed ticket, compare real usage with the header and re-size the rest. Affects BRIEF.md and every ticket header. |
| 2026-11-29 | Planner: the plan's ticket count is 12 (two of them owner tickets, one blocked by game management's 12b). The owner asked for few tickets and at most 1.5 weekly usage windows; re-check both after mega group M1. Affects BRIEF.md. |
| 2026-11-29 | Planner: ticket 02's Opus checker stops the M1 mega run for one owner click (the Sonnet orchestrator cannot start Opus). If that proves annoying, the owner may run M1 as two single tickets instead. Affects mega/M1-core.md. |
| 2026-11-29 | Planner: rounds 3 and 4 grew the plan to 16 tickets (hardening and a README split out) and about 285% of a 5-hour window, about 60 to 75% of a week. Ticket 11 (Opus code read) stops the run once more for an owner click. Re-check after M1 as the earlier line says. Affects BRIEF.md. |

- 2026-12-03 (planning): editor stills for UI look work need Rally (Unity 6.3): open the window floating and read it with `InternalEditorUtility.ReadScreenPixel` via `unity command eval`. The Lab crashes on `capture editor_window`; a runtime-panel mock looked nothing like the Editor and the owner rejected it. Prototype editor looks as a real EditorWindow with the real style sheets.
- 2026-12-03 orchestrator (owner decided): lint rules added by a builder during ticket 04, new/changed code only (--since), each with a failing test first. See Sessions/lint-rules/PROMPT-builder.md. Checkers then skip these and review architecture, naming sense, coupling and readability.
- 2026-12-03 orchestrator (owner decided): checker priority is stability first (builder's work complete, works through real input in Play and build, nothing broken around it); code and architecture review second. Orchestrator adds this line to every checker prompt; CHECKER.md should say it at the next rules change.
