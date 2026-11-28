# Verify S2 (ticket 08 debugger overlay), final commit ad5e7aa (LIB gmr), part A (no verdict yet)
## Passes
6 passes (input, edge, card, Rally Editor, builds, dev player). Lab Sample 01: toggle (action + key) at time 1 and 0, no input stolen (mouse, Esc), two Play sessions, scene reload, long names at 3 sizes with measurements, empty and no-machine cases, 6-colour rule, script recompile in Play (F1). Settings card in Lab and Rally (F2). Rally Editor Play with overlay, parity 9/9. Rally Mono dev player P1 (hidden at start, F8 and R3 show/hide, look read) and pad navigation unchanged. Release builds B1 B2 and dev search control.
## Checks
Rows in CHECKS.md: see file (PASS rows, 2 FAIL->fixed, V-P2-P8 NOT POSSIBLE with evidence, V-owner-catalog NOT USABLE).
## Found and fixed
| Id | What | How reproduced | Fix commit | Rechecked |
| F1 | Overlay dead after a script recompile in Play | recompile in Play | a525836 | yes (V-F1) |
| F2 | Debugger card field 38 px out of line | measured in Project Settings | ad5e7aa | yes (measured at 4 widths) |
## Code review
Part B.
## Still open
- Rally dev player P2-P8 (Play to level, pause, game over, win) cannot run: PLAY never leaves the main menu in Rally on gmr, with or without the overlay (baseline dev build from library 68c65b1 with a real mouse click: dead; pre-feature build Builds/DevProfile: works; in the overlay build the journal shows "PlayStateSO refused (PlayState): StartStateSO is higher."). Cause is Rally's states/catalog, not ticket 08. With the owner's uncommitted catalog (Play outranks Start) the menu never appears. Needs a decision for Rally (not Part A scope). Overlay pass-through in game states beyond the menu is covered by the Lab (mouse, Esc, time 0) and Rally Editor R7 only.
- Gamepad Submit comparison shown/hidden not done (menu dead); navigation identical.
- Owner font assets: their atlases were emptied by earlier player builds (originals lost before backup); chief to tell the owner.
VERDICT: (Part B)
