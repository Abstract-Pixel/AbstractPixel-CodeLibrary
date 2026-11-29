# Ticket 10 progress (checker, medium tier, one session)

Library HEAD fa52d4a = builder's commit. Stale-check at start: b1, b12 stale (Debugger card edit); b4, b7, b10, b11 open.

## Pass list (5 passes; the watchdog touches Play flow, Editor focus, reload, and two Preferences pages)

| # | Angle | Why |
|---|---|---|
| 1 | State, compile, whole suite | rerun stale b1, b12 |
| 2 | Player: Sample 01 flows with real keys (Pause, Resume, Back, Settings, Play again), then focus loss / Esc unlock of the cursor | false positives are the main risk of a warn-only tool |
| 3 | Developer breaks things on purpose: (a) time 0, (b) cursor, (c) map off, (d) no state at 0; read each message | must-have, wording |
| 4 | Domain reload off: second Play, and a forced recompile during Play | must-have 5, b10 |
| 5 | Preferences pages through the real menu, flip, reopen, setup window agrees (GM and Scenes); Project Settings card; old asset reads on | must-have 4, 6, 7, b11 |

Then a code review of judgement calls (names, null, unsubscribed events, tests that pass without the code).

## Log
- Pass 1 done: HEAD fa52d4a, suite 292/293 (environment failure proved), compile clean.
- Pass 2 done: real keys through every flow, scene reload, gamepad active: no warning.
- Pass 3 done: four problems on purpose, one warning each, re-armed; messages read.
- Pass 4 done: second and third Play, a real script reload during Play, no errors.
- Pass 5 done: both Preferences pages, welcome page both ways, Project Settings card (still read).
- Code review done: nothing to fix. Verdict in VERIFY-1.md.
