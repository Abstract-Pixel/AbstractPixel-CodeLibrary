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
| 2026-11-29 | The 11a gate fired (22 high+medium, gate 18). The split by area kept the index file `11b-fixes-and-random-tests.md` so the references in 11c and 11f still resolve, and gave area 8 no part because it had no high or medium row. Next time: keep the umbrella name, and check every area for a row before naming parts. Affects feature-plan split steps. |
| 2026-11-29 | The `wayfinder` skill is `disable-model-invocation`, so the Skill tool refuses it. The planner read its SKILL.md and followed the rules by hand. The `feature-plan` text says this case is handled that way. Affects `feature-plan` step 1 wording only if it breaks again. |
| 2026-11-29 | The 10-part split of 11b counted bugs (22 high+medium against a gate of 18), not work, and made 9 extra tickets. The owner asked for one mega ticket with four stages (A, B, C, D), run in order, each with a verifier. This line supersedes the split line above. Next time: the gate should compare estimated tokens per stage with the caps, not the bug count. Affects `feature-plan` step 4 and the re-size gate in `Wayfinder/BRIEF.md`. The rule for every project belongs in `~/.claude/skills/feature-run/IMPROVEMENTS.md` (not changed here). |
| 2026-11-29 | 11b-A checker part B moved Rally's library clone to 11724bc with no byte copy of the owner's TMP font assets; Unity rewrote three of them (CHECKS c13 FAIL, cannot be undone). Cost: owner's old atlas data lost. Suggest: a script `Tools/rally_backup_owner_files.sh` run before any clone move, and a CHECKER.md line: back up the owner's Rally files before moving the clone. Affects CHECKER.md, PIPELINE.md (Owner's files), TRAPS.md. |
