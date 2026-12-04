# 07 Optional packages and Unity 6.7: owner summary

## What changed for you
- The Settings code no longer needs Cinemachine or BroAudio to compile. Those parts switch on only when the package is in the project.
- A project missing one of those packages gets one clear error per Play, naming the package. Turn the Setting off on the Settings page to silence it.
- Render Scale now shows 10 to 150 percent. It was showing 1 percent for a value of 0.96 before.
- On a gamepad, opening Settings selects the first row. It used to select Reset to Defaults, so a quick press of A reset the Display tab.
- The code compiles on Unity 6.7, Unity 6.3 (Rally) and Unity 7 (Lab).

## What was checked
- Rally: compile clean, Settings walk steps 1 to 5 pass, dev build with Cinemachine and BroAudio works (resolution, mode, VSync, preset, master volume, FOV, Camera Shake, all back after a restart).
- Lab: compile clean, EditMode 61/61, PlayMode 6/6.
- Unity 6.7: compile clean in GmStrangerTest (no errors in Settings).
- Your save and Settings files in Rally and Lab match their hashes after all runs.

## Known problem, not fixed here
- After a restart, the saved master volume does not reach BroAudio. The player hears music and sound effects at full volume until a volume slider is moved, though the menu shows 50 percent. This was there before 07. It is carried to ticket 07b, because the fix needs a design choice.

## Needs you
- Play Settings on Unity 6.7 in GmStrangerTest (compile passes; Play has not been run there).
- Decide the FSR on NVIDIA choice. FSR 2, 3 and 4 are listed on NVIDIA cards but do nothing yet.

## Small things you may notice (not fixed)
- Field of View shows "64%" for FOV 70. The display range maps to a percent.
- On the Gameplay tab, the "Reset to Defaults" text sits over the Horizontal Sensitivity row.
- Every Play on your real save logs an Achievements format-version message. That is the save system, not Settings.
- Changing Hardware Anti Aliasing in Rally's Play mode writes into Rally's QualitySettings.asset.
