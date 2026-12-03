# Mega ticket M6: Docs

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through the
normal per-ticket loop with its own header, checks and close, exactly as in single-ticket mode.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 14 | [Docs pages and the sample](../tickets/14-docs-pages-and-sample.md) | ~12% |
| 15 | [Docs window hookup](../tickets/15-docs-window.md) | ~6% |
| 16 | [Owner walk: what only a person can check](../tickets/16-owner-walk.md) | ~3% |

Ticket 15 is usually still blocked by game management's 12b: the group then runs only 14 and reports 15.

## How the orchestrator runs it

1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Per ticket: builder, gate, checker, hand-off, close, exactly as BRIEF.md says. The map's Status column is the only
   state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), or a bug list fails twice. Write the ledger line and stop; any mode resumes from the map.
5. **End of group:** no development build. Ticket 16 is the owner walk: the orchestrator prints its steps and stops; the owner closes it.

Usage guide: about 21% of a 5-hour window. If the window resets mid-group, carry on after the reset.
