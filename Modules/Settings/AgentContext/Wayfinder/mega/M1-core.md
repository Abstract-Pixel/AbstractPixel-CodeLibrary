# Mega ticket M1: Core cleanup and one change path

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through the
normal per-ticket loop with its own header, checks and close, exactly as in single-ticket mode.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 02 | [Core cleanup](../tickets/02-core-cleanup.md) | ~30% |
| 03 | [One change path, saving, WhenLoaded, save v1 and v2](../tickets/03-one-change-path.md) | ~20% |

Ticket 02's checker is Opus medium: the orchestrator cannot start it (model ceiling). It prints the one-line prompt
and stops; the owner starts that session and says "continue" when it reports.

## How the orchestrator runs it

1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Per ticket: builder, gate, checker, hand-off, close, exactly as BRIEF.md says. The map's Status column is the only
   state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), or a bug list fails twice. Write the ledger line and stop; any mode resumes from the map.
5. **End of group:** no extra build: each ticket's checker already ran the Rally build walk (PIPELINE.md).

Usage guide: about 64% of a 5-hour window. If the window resets mid-group, carry on after the reset.
