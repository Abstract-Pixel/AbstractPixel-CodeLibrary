# 11a build notes

## Built
- `FAILURE-SCENARIOS.md`: 29 rows (10 high, 11 medium, 8 low), ten area sections, statics table, `#if` list, clean list.
- `WORKFLOW-SCENARIOS.md`: 69 scenarios in groups a to g.
- `PROGRESS.md`, `CHECKS.md`, this file. No code changed.

## Commits
- Library `main`: one docs commit by path (session folder only), message starts `11a:`. Not pushed (orchestrator closes and pushes).

## My one check
Files exist, every row has file:line (14 sampled against source), areas covered, `git status` clean of code. Nothing was run in an Editor.

## Known gaps
- Editor view files (`Settings/StateListView`, `StateRowDrag`, onboarding pages, inspector sections, debugger window views) were read by their write and refresh paths only, not line by line. Areas 9 and 10 may hide more there.
- Samples, Tests and the Rally scenes were not read (ticket says skip); F01's scene order is unproven.
- Whether Unity resets `Time.timeScale` and the cursor on Stop (area 4) is not established.
- Re-size gate: high + medium = 21, above 18. Ticket 11b should be split by area before it builds (planner, `/feature-plan`).

## Decisions made without you
- Ranked F10 (NRE in `OnEnable`) as high by the ticket's rule ("an exception").
- Wrote workflow rows as templates with "expected" and "bug looks like"; results are filled by 11c2 and 11d.
- Did not start `budget` (PIPELINE: nobody calls it inside a run).

## Repo and editor state
`repo_status.sh --no-editors`: Lab `learn` `abb7d6e` with the owner's prototype deletions (not mine, untouched). Library `main`: `ORCH-STATE.md` modified (orchestrator's), the ticket `.meta` untracked (not mine), this folder (committed by me). Editors not touched.

## Traps found
- `cat -n` over several files numbers them continuously; use `awk '{print FNR": "$0}'` per file before citing lines.
- The runtime asmdef carries a `ABSTRACTPIXEL_BROAUDIO` define constraint (F03).
