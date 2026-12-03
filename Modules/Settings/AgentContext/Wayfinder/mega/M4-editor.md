# Mega ticket M4: the Settings Page

Run: `/feature-run run <path to this file>`. Brief: [../BRIEF.md](../BRIEF.md). Route and status: [../map.md](../map.md).

This file is only a list. It holds **no status, no gate and no "Blocked by"**. Each ticket below runs through the
normal per-ticket loop with its own header, checks and close, exactly as in single-ticket mode.

## Tickets, in order

| # | Ticket | Guide |
|---|---|---|
| 08a | [Settings Page: setup card and the Settings list](../tickets/08a-settings-page-list.md) | ~24% |
| 08b | [The opened Setting, Add Setting and the Preset table](../tickets/08b-opened-setting-and-presets.md) | ~26% |

Milestone: the approved Settings Page works on Rally's real Registry. Ticket 01 (the look) is done; the style is `AC/SETTINGS-PAGE-STYLE.md`.
Exit rows: 08a and 08b closed; stills at three widths match the approved stills.

## How the orchestrator runs it

1. Run `Tools/next_ticket.sh`. If a ticket is half done, finish it first (any group).
2. Take each ticket above that is not `done` on the map, in order. Skip one whose "Blocked by" is not done, leave it
   `open`, and report it.
3. Per ticket: builder, gate, checker, hand-off, close, exactly as BRIEF.md says. The map's Status column is the only
   state.
4. Stop at a ticket boundary when the 5-hour window reaches `USAGE_WAIT_5H` or the week reaches `USAGE_STOP_WEEKLY`
   (LIMITS.md), or a bug list fails twice. Write the ledger line and stop; any mode resumes from the map.
5. **End of group:** no development build (editor-only group). Rally compiles clean and the Rally settings walk passes once.
   Then show the owner the Preset table stills (never prototyped) and continue with M7.

Usage guide: about 50% of a 5-hour window. If the window resets mid-group, carry on after the reset.
