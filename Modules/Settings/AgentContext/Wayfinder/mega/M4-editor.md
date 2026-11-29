# Mega ticket M4: Settings Page, Create Settings and the README

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through the
normal per-ticket loop with its own header, checks and close, exactly as in single-ticket mode.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 08 | [Settings Page and Preset table](../tickets/08-settings-page.md) | ~28% |
| 09 | [Create Settings, Game Copy, Fill Rows, game management hook](../tickets/09-create-settings.md) | ~24% |
| 10 | [README: the front door the stranger reads](../tickets/10-readme.md) | ~6% |

Ticket 08 is blocked by ticket 01 (the owner's look). If 01 is not done, this group skips 08, 09 and 10 and reports it.

## How the orchestrator runs it

1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Per ticket: builder, gate, checker, hand-off, close, exactly as BRIEF.md says. The map's Status column is the only
   state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), or a bug list fails twice. Write the ledger line and stop; any mode resumes from the map.
5. **End of group:** no development build (editor-only group). Rally compiles clean and the Rally settings walk passes once.
   Then the orchestrator stops: ticket 11, the code read, runs on Opus, which the owner starts.

Usage guide: about 58% of a 5-hour window. If the window resets mid-group, carry on after the reset.
