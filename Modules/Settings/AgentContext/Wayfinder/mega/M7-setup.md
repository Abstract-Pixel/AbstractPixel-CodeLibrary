# Mega ticket M7: setup that does itself

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through the
normal per-ticket loop with its own header, checks and close, exactly as in single-ticket mode.

Milestone: a new game gets a working Settings menu, usable with keyboard and controller, and scenes set up, from buttons only.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 09 | [Create Settings, Game Copy, Fill Rows, game management hook](../tickets/09-create-settings.md) | ~24% |
| 09b | [Settings as a sub-state of the Main Menu and Pause menu](../tickets/09b-settings-substate-in-menus.md) | ~20% |
| 09d | [Settings onboarding in its own window](../tickets/09d-settings-onboarding-window.md) | ~14% |
| 09c | [An empty Controls tab, ready for rebinding UI](../tickets/09c-controls-tab.md) | ~6% |
| 17 | [Keyboard and controller navigation that sets itself up](../tickets/17-controller-navigation.md) | ~20% |
| 19 | [Scene setup: toolbar button and set up on save](../tickets/19-scene-setup.md) | ~18% |

## How the orchestrator runs it


1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Per ticket: builder, gate, checker, hand-off, close, exactly as BRIEF.md says. The map's Status column is the only
   state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), or a bug list fails twice. Write the ledger line and stop; any mode resumes from the map.
5. **End of group:** one Rally development build walk (ticket 17 runs it), Rally compiles clean, the Rally settings walk passes once.

Usage guide: about 62% of a 5-hour window. If the window resets mid-group, carry on after the reset.
