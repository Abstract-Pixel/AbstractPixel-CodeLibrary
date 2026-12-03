# Mega ticket M5: Hardening

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through its own
loop with its own header, checks and close, exactly as in single-ticket mode.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 11 | [Code read: bugs, simpler code, slower code (no fixes)](../tickets/11-code-read.md) | ~22% |
| 12 | [Stranger test](../tickets/12-stranger-test.md) | ~12% |
| 13 | [Hardening fixes](../tickets/13-hardening-fixes.md) | ~30% |

Ticket 11 is an owner gate inside the group: it runs on Opus, which only the owner can start. The orchestrator prints
its one-line prompt and runs 12 meanwhile (12 does not need 11). Ticket 13 waits until 11 and 12 are both done.

## How the orchestrator runs it

1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Ticket 12 uses its own loop (prepare the project, start the stranger in that folder, gate by `REPORT.md`). Ticket 13
   uses the normal loop with two checkers. The map's Status column is the only state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), when ticket 12's re-size gate fires, or when a bug list fails twice. Write the ledger line and stop;
   any mode resumes from the map.
5. **End of group:** no extra build: ticket 13's checker already ran the Rally build walk (PIPELINE.md).

Usage guide: about 67% of a 5-hour window (11 runs in the owner's own session). If the window resets mid-group, carry on after the reset.
