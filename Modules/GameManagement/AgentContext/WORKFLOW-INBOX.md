# Workflow inbox (append only)

Any role adds one line when something cost time or went wrong: what happened, what it cost, the change you suggest, the
file it affects. Rules never change mid-ticket. At a ticket close the retro lists each line as promote to a rule, turn
into a script, or drop, and the owner approves the list once. Lessons that hold for every project go to
`~/.claude/skills/feature-run/IMPROVEMENTS.md` instead.

| Date | Line |
|---|---|
| 2026-11-29 | The lint is manual. A script for the mechanical rules in PIPELINE.md ("Lint") would remove a whole review pass. Suggest `Tools/lint_gm.sh`. Affects PIPELINE.md. |
| 2026-11-29 | DEFINITION-OF-DONE.md gave the wrong test command (`run_tests`, `--filter_type`). The Lab command is `test run`, `--filter-type`. Fixed in this planning pass; check the command in Rally's older Pipeline package before use. |
| 2026-11-29 | `/feature-run` has no cold-start tester role: its orchestrator templates cover only builder, checker and hand-off. Ticket 11c works around it through the brief (the stranger starts from its own prompt file with a `cwd`). A "stranger" mode in `~/.claude/skills/feature-run` would serve every project. Affects ORCHESTRATOR.md and SKILL.md; belongs in IMPROVEMENTS.md. |
| 2026-11-29 | Estimates for tickets 10 to 12h are planner guesses with no history. After the first closed ticket, compare real tokens with the header and re-size the rest. Affects every ticket header. |
| 2026-11-29 | Ticket 10 retro, owner approved 7, 4, 2, 1: lint script `Tools/lint_gm.sh` (replaces the manual lint line above), `Tools/check_known_failures.sh` with `KNOWN-FAILURES.md`, orchestrator commits the hand-off, checker skips real-input PASS rows. PIPELINE.md is rules version 2. Not taken: 3 (retro step), 5 (per-session tokens), 6 (cwd on woken turns). The wrong-test-command line is dropped (fixed). |
