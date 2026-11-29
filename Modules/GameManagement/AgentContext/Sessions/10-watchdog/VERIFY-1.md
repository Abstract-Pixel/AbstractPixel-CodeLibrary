# Ticket 10 verify (checker, one session)

Library HEAD fa52d4a (the builder's commit). Check rows: `CHECKS.md` c1 to c12.

## Passes (5)

| # | Angle | Result |
|---|---|---|
| 1 | State, compile, whole suite | 292/293; the one failure is the owner's untracked Lab settings asset, not this ticket (the test passes with that file moved aside). Compile clean in Lab (Rally row b13 still valid) |
| 2 | Player, Sample 01, real keys: Pause, Resume, Settings, Back, Play again, scene reload, gamepad active | no warning anywhere, each state held 5 s or more |
| 3 | Developer breaks things: time 0 under Play, cursor shown under Play, a map turned off, no state and time 0 | one warning each, again after a match; wording read: names the state, observed against wanted, how to fix, how to switch off |
| 4 | Domain reload off: second and third Play; a real script reload during Play | each session warns; reload threw nothing (codeLoadCount 12 to 13, console 0 errors) |
| 5 | Preferences: Game Management and Scenes pages in a real SettingsWindow, flipped, closed, reopened; welcome page both ways; Project Settings card | all agree; card has "Warn when effects differ" and no setup toggle |

Code review of judgement calls: no `var`, one type per file, Watchdog folder at the 8-script limit, events unsubscribed on stop and on detach, a null watchdog after a reload means no step and no throw, no writes anywhere in the watchdog, no statics to reset. No findings to fix.

## Found and fixed

None.

## Still open (not bugs)

- Nit: the rule A line for maps reads "input maps is none but the state wants Menus". Wording only.
- Real Esc in Game view unlocks the cursor in the Editor. If the Editor then reports the cursor as free, the watchdog warns once after 3 s while Play is on top. Queued keys cannot do the Editor's own Esc, so this is `NOT POSSIBLE UNATTENDED`. Carry to ticket 11h (owner's walk): press real Esc in the Game view during Play, wait 5 s, read the console. If it warns, the cursor rule needs to skip that case.
- Simulated gamepad events do not reach Sample 01's actions (pad East does not Back out of Settings; Backspace does). Same as ticket 08 saw. Real pad: 11h.
- The Scene setup window's own "Don't show again" checkbox is not shown in the Lab (a Scene settings asset exists), so only the Preferences page and the stored value were checked live there; the window side is covered by `SetupWindowPreferenceTests` (2/2).
- Rally Play (watchdog on Rally's real flows): tickets 11f and 11g.
- The Lab's `ProjectSettings.asset` gained a dead preload line from the test runs; the checker removed it. The file stays modified only by line endings, as before.

## What I did to owner files

The Lab's `Assets/GameManagement/GameManagementSettings.asset` (and `.meta`) were moved aside twice (welcome page check; one test) and put back; hashes equal to before. Nothing else touched.

VERDICT: PASS
