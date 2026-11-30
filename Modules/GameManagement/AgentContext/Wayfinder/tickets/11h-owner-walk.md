# 11h Owner walk: what only a person can do

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: task (the owner runs it)      Blocked by: 11g
Risk: small
Models: none. The orchestrator stops here and shows the owner this ticket. Hand-off claude-haiku-5-5 high writes the result.
Budgets (tokens): builder 0 · checker 0 · orchestrator 20000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE (for fixes the owner's findings need)
Estimate basis: about 30 to 45 minutes of the owner's time. A finding goes to a fix builder as a bug list.

Checks no agent can do (a physical mouse and gamepad, hearing audio, a hand-set dock layout) must still pass. They
land here as a checklist. The owner ticks each, writes what they saw, and any failure becomes a bug-list entry.

## Read first

`../../PIPELINE.md` ("Unattended limits"), the hand-offs of 11c, 11c2, 11d, 11f and 11g, the stills in their session folders.

## 1. Your own dogfood walk (about 20 minutes)

Start a project (or a scratch folder) with no game management settings. Use only the README and the onboarding window.
Build the states you would in a real game: Main Menu, Play, Pause, Settings, Game Over. Make a sub-state with two parents.
Press Play and use keys, a gamepad and the mouse. Then break one thing on purpose and see if the tools tell you why. Write
down every place you were stuck. Each one is a bug.

## 2. Things only a person can check

| # | Check | Result |
|---|---|---|
| 1 | Drag and reorder parents and input actions in the state inspector, with the mouse | |
| 2 | Drag and drop a state onto a field, and use the object picker, in the inspector and drawer | |
| 3 | The "Choose..." folder dialog, and real typing in the folder field of the setup window | |
| 4 | Project Settings keeps focus while you type in a field | |
| 5 | The table after you rename a state and an input map in the Project window | |
| 6 | The debugger window stays docked across a script reload (change a script while it is docked) | |
| 7 | Dock and resize the debugger footer by hand | |
| 8 | A physical gamepad: menu navigation, Pause, Back, and the Submit comparison with the overlay shown and hidden | |
| 9 | Hear it: state audio ducking when Pause opens and closes (Rally) | |
| 10 | The settings page, inspector, onboarding, debugger window and overlay on Unity 6.7: do they look right? | |
| 11 | The "Play ended" hint (if ticket 11c2 built it): clear and not in the way? | |
| 12 | Narrow windows (about 275 px and 375 px) for the inspector table | |

## 3. Rally, only you

The four TMP font assets in Rally lost their atlases to earlier player builds. Restore them if they still look wrong.
Confirm Rally plays the way it did before: Main Menu to a level, Pause, Settings, Game Over, Win.

## Must-haves

1. The owner completes section 1 (own dogfood walk), every row of section 2 and the Rally check in section 3.
2. Each failure is written down with the exact steps, so a fix builder can reproduce it without asking.

## Done and verified

- Every row has a result. Every failure is a bug-list entry that a fix builder closes, and the row is then rerun by you.
- The hand-off lists what you ticked and what you wrote.

## Stale if

Modules/GameManagement

## From tickets 05, 06, 07 and the mega run

These were not verified then: mouse drag and drop, the object picker, the physical gamepad, rumble, real Steam, hearing
audio and Unity 6.7. They are rows 1 to 10 above. Rumble and real Steam are not part of game management and are out of
this walk.

## From ticket 10 (watchdog)

These are UNVERIFIED rows from ticket 10 (`Sessions/10-watchdog/CHECKS.md`). Each needs a real check:

- Real Esc in the Game view during Play: the cursor unlocks in the Editor. Press it, wait 5 s, read the console. If
  `[Game management]` warns, the cursor rule must skip that case (check c12).
- Real gamepad: Start pauses Sample 01 (not bound in the sample; simulated pad events did not reach its actions), and
  the gamepad hides the cursor in Settings and Play with no warning for over 5 s (check b4, and c4 with the real pad).
- Watchdog message wording: rule A's map line reads "input maps is none but the state wants Menus". Fix the wording.
