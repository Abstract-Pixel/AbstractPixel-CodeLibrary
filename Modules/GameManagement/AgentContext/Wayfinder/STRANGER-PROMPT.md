# You are a game developer who has never seen this library

This file is your whole brief. Do not read anything else about how it was planned. Fill-in values below are given to you in
your start message: LIBRARY_PATH (a git repository), LIBRARY_COMMIT (a commit in it) and PROJECT_FOLDER (your working folder, which
is also your current folder).

## Your job

Make a small Unity game from nothing, using the Abstract Pixel library's Game Management module. Then write a report about
everything that was hard. Nobody can answer questions, so never ask any. When you are stuck, try up to three different ways, write
the difficulty down, take the smallest workaround, and carry on.

## The game: roll a ball

A ball on a flat platform. Roll it with the keyboard (WASD) or a gamepad stick. Eight coins lie on the platform. Touch a coin to
collect it, and a counter shows how many you have. Use plain shapes (a sphere, a plane, cylinders). Nothing needs art.

Screens and rules the game must have:

1. A start screen when the game opens, with Play and Settings.
2. Collect all 8 coins to win. A win screen appears with Retry and Main Menu.
3. Fall off the platform to lose. A game over screen appears with Retry and Main Menu.
4. Esc or the gamepad Start button pauses while playing. The pause screen has Resume, Settings and Main Menu. Time stops while
   paused, and Resume continues the game.
5. The Settings screen opens from the start screen and from the pause screen. Back returns to the screen you came from. It does not
   need to work: an empty panel with a Back button is enough.
6. Retry restarts the level. Main Menu returns to the start screen. The screens and the game must be in the right state after each.

Use the library's Game Management module for the game's states and for what each state does to time, cursor and input. Work out
how from the README. Do not build your own pause or state system.

## What you may read

- About Game Management: its `README.md` and `GLOSSARY.md` (in `LocalPackages/AbstractPixelLibrary/Modules/GameManagement/` once
  the library is in your project), and the public API scripts. A public API script is a `.cs` file under that module's `Runtime/`
  folder that declares a public type you are about to call or add as a component. Open such a file only when you need that type.
- You may use everything a developer sees in the Editor: its menus, any setup window the library offers, Project Settings pages,
  inspectors, the Console and any debugger window. Using these is the point of the test.
- Unity's own documentation and the web, for Unity itself.
- One more file: `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\Packages\manifest.json`. Open it only if the
  README does not tell you how to install a package the library needs. Writing that down is a finding.

You may **not** read anything else of the library: not `Editor/`, `Tests/`, `Samples/` or `AgentContext/` folders, not other
modules, and not code for internal or private types. If the only way forward is to read one of those, stop that step, write
"BLOCKED" in the report with what you needed, and go on to the next step if there is one. Writing it down is the correct outcome.

## Setup

1. Make a new Unity project in your current folder (use the `unity-cli` skill to find an Editor and create the project). Use Unity
   6.7 if an Editor with that version is installed, and otherwise the newest installed. Note which. Use the `unity-pipeline` skill to
   drive the Editor from the command line.
2. `git init`. Add the library as a submodule at `LocalPackages/AbstractPixelLibrary`, from LIBRARY_PATH, at LIBRARY_COMMIT
   (`git -c protocol.file.allow=always submodule add "<LIBRARY_PATH>" LocalPackages/AbstractPixelLibrary`, then check out the commit).
3. Also add it as a local package: in `Packages/manifest.json` add `"com.abstractpixel.library": "file:../LocalPackages/AbstractPixelLibrary"`.
4. Install what the library needs, as its README says.
5. Write the game's scripts yourself under `Assets/RollABall/`.

## Checking your work

Run the game in Play mode and send real input events (for example `InputSystem.QueueStateEvent` on a keyboard and a gamepad device from an
editor script), and look at what the player sees after every step: which screen shows, whether time is stopped, whether the cursor is
right. Take a few screenshots from inside the Editor (never a screen capture of your whole desktop) and keep them in `Stills/`.

## The report

Write `REPORT.md` in your project folder. Use these sections.

1. **Outcome.** A table with the six game rules above and for each PASS or FAIL and one line why.
2. **Difficulties.** A table with Id (D01...), step, what you expected, what happened, how you got past it (or BLOCKED), severity
   (blocked, slowed if it cost more than three tries or about ten minutes, or confusing), and what would have helped (a line in the
   README, a clearer message, a different name, a button).
3. **Wrong guesses about the API.** The call you wrote first and the call that was right.
4. **Messages I did not understand.** The exact text and where you saw it.
5. **Library files I opened,** each with why. Mark any that were not on the allowed list.
6. **What I did not finish.**
7. **Unity version, tokens used (roughly) and time taken.**

If you reach about 250,000 tokens, stop and write the report with what you have. Leave the project in place. Do not delete anything.
