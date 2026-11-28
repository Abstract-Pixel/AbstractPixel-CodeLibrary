# Verify S2 (ticket 08 debugger overlay), final commit ddee154 (LIB gmr)

## Passes
8 in two parts. Part A, 6 passes: input pass-through, edge cases, Debugger settings card, Rally Editor, Mono builds
(Dev, Release, Release with opt-in), Rally dev player P1. Part B, 2 passes: code review of the whole diff, then a
rerun of every row the review fix or `check_stale.sh` made stale, plus the close checks.

Lab Sample 01: toggle action and key at time 1 and 0, no input stolen (mouse click on Play, Esc, 36 elements none
pickable or focusable), two Play sessions, scene reload, long names at 3 sizes with measurements, empty and no-machine
cases, 6-colour rule, script recompile in Play (F1, seen twice). Real OS F8 with the Game view focused (3 presses)
and with the Scene view focused (2 presses). Settings card in Lab and Rally (F2). Rally Editor Play with overlay.
Release builds B1, B2 and the dev search control; a release-style assembly set starts clean (V-b-start).

## Checks
Rows live in CHECKS.md: 32 PASS, 8 SUPERSEDED, 3 NOT POSSIBLE UNATTENDED, 1 UNVERIFIED (a baseline observation of an
old build, not a check of this ticket). 0 FAIL, 0 NOT CHECKED. `check_stale.sh`: every PASS row VALID. The one
STALE row (V-play-dead-baseline) is the pre-feature baseline and is stale by design.

NOT POSSIBLE UNATTENDED, all caused by Rally's catalog order, not by the overlay:
- V-P2-P8: Rally dev player Play to level, pause, game over, win. Play never leaves the main menu, with or without
  the overlay, also in a build of the pre-feature library commit.
- V-owner-catalog: the owner's uncommitted catalog (Play outranks Start) gives no input-ready menu.
- V-parity-close: with that catalog 8 of 9 parity scenarios stop at the menu step; `parity_lone_level` passes. The
  9/9 PASS at ad5e7aa (with HEAD's catalog, byte-restored) still stands: runtime code is unchanged since.

## Found and fixed
| Id | What | How reproduced | Fix commit | Rechecked |
|---|---|---|---|---|
| F1 | Overlay dead after a script recompile in Play | recompile in Play | a525836 | yes (V-F1, V-F1-reload) |
| F2 | Debugger card field 38 px out of line | measured in Project Settings | ad5e7aa | yes (4 widths) |
| R1 | Editor F8 read in the Game view looked up the shortcut, parsed an enum and built strings every frame (allocations in a per-frame path) | code review | ddee154 | yes (V-f8-gameview, V-f8-shortcut, tests 206/206) |

## Code review
Against CODING_STANDARDS.md and the library CLAUDE.md, whole diff `bbbf10e..ddee154` (Runtime/Debugger, Editor/Debugger,
settings card, machine hooks, tests):
- No `var`, no one-line `if`, no `GetInstanceID`, no commented-out code. One type per file; largest file 242 lines;
  folders hold at most 6 scripts.
- Runtime asmdef references only Runtime and the Input System; the Editor asmdef references it, never the reverse.
  `internal` for everything game code does not need; `InternalsVisibleTo` limited to Editor, Debugger and Tests.
- Statics reset in `SubsystemRegistration`; the toggle's input action copy is disposed in `OnDestroy`; no event
  left subscribed (the view's callbacks live on elements it rebuilds). Per-frame path allocates nothing (R1 fixed);
  a redraw happens only when the journal version moves.
- The `Debug.LogWarning` is one message at start-up that says what, where and how to fix it.
- Settings: serialized field names are new, so nothing to migrate. Release exclusion by assembly filter and preload
  step, proven in real builds (B1, B2, dev control, V-b-start).
- Tests: one failing-first test for each rule (colour, snapshot, fit, toggle copy, build rule, picking). None weakened.
- Left as is, by design: `DebuggerEditorHookup` finds the assets by a package path string (a path, not a setting).

## Still open
- Rally P2-P8 in the dev player, gamepad Submit comparison, parity with the owner's catalog: need Rally's Start/Play
  state order settled by the owner. Carried to ticket 11 and S4.
- Four owner font assets in Rally had their atlases emptied by earlier player builds; originals lost (see HANDOFF).
- Unity 6.7 not run (not possible unattended).

VERDICT: PASS
