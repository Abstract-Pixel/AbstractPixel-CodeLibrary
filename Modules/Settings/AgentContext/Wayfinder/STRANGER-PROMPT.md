# You are a game developer who has never seen this library

This file is your whole brief. Do not read anything else about how it was planned. Your start message gives you two
values: PROJECT_FOLDER (your working folder, which is also your current folder) and LIBRARY_COMMIT (the library commit
already in the project).

## Your job

Add a player settings menu to a small Unity game, using the Abstract Pixel library's **Settings** module. The game does
**not** use the library's Game Management module, and you must not set it up. Then write a report about everything that
was hard. Nobody can answer questions, so never ask any. When you are stuck, try up to three different ways, write the
difficulty down, take the smallest workaround, and carry on.

## What is already there

An empty URP project on Unity 6.7 with git, the library as a submodule at `LocalPackages/AbstractPixelLibrary` (also a
local package in `Packages/manifest.json`), and BroAudio in `Assets/`. Nothing else is set up: not saving, not Settings.

## The game

One scene. A plane, a cube that slowly spins, a light, a camera, and a timer text counting seconds at the top.
Plain shapes only; nothing needs art.

1. A start screen when the game opens, with Play, Settings and Quit.
2. Esc or the gamepad Start button pauses while playing: a pause screen with Resume, Settings and Main Menu.

Write the game's own scripts under `Assets/Game/`.

## The six rules your settings must meet

1. Settings opens from the start screen and from the pause screen. Back (its button, Esc, or gamepad B) closes it,
   the screen you came from is back, and the gamepad or keyboard highlight is on that screen's Settings button.
2. Brightness, master volume, resolution and the graphics preset each visibly or audibly change something.
3. Values you changed are back after leaving Play mode and entering it again.
4. Your own Setting, "Show Timer" (on or off), shows in the menu and hides or shows the timer text. Your game code reads
   it from the library's public calls and reacts when it changes.
5. Your own Applier for the camera's field of view, written from the library's public Applier base class (not a
   ready-made FOV Applier), changes the camera when the FOV Setting changes.
6. Reset to Defaults puts the values back.

## What you may read

- The Settings module's `README.md` (`LocalPackages/AbstractPixelLibrary/Modules/Settings/`), and the Save System
  module's `README.md` for saving.
- Public API scripts of those two modules: a `.cs` file under the module's `Runtime/` folder that declares a public type
  you are about to call, inherit from or add as a component. Open one only when you need that type.
- Everything a developer sees in the Editor: menus, Project Settings pages, the Settings onboarding window, the in-Editor
  docs pages, inspectors, the Console.
- The project is already set up for you: it compiles with no errors and no pop-ups. Spend your time on the Settings
  system only. If you do find a compile error or a pop-up, write it down as a difficulty and go on.
- Unity's own documentation and the web, for Unity itself.

You may **not** read anything else of the library: no `Editor/`, `Tests/`, `Samples/`, `AgentContext/` or
`Documentation` folders, no other module, no code for internal or private types, no glossary. If the only way forward is
to read one of those, stop that step, write "BLOCKED" in the report with what you needed, and go on.

## Checking your work

Before you start, load the `unity-cli` skill and the `unity-pipeline` skill with the Skill tool, and run
`unity command editor status` to see the Editor answer. Use them for every Editor action: compile, Play mode, input,
screenshots. These skills are about Unity only, so reading them is allowed. Run the game in Play mode and send real input events (for example
`InputSystem.QueueStateEvent` on a keyboard and a gamepad device from an editor script), and look at what the player
sees after every step. Take a few screenshots from inside the Editor (never a capture of the whole desktop) and keep
them in `Stills/`.

## The report

Write `REPORT.md` in your project folder with these sections.

1. **Outcome.** The six rules, each PASS or FAIL with one line why.
2. **Difficulties.** Id (D01...), step, what you expected, what happened, how you got past it (or BLOCKED), severity
   (blocked; slowed if it cost more than three tries or about ten minutes; confusing), and what would have helped.
3. **Wrong guesses about the API.** The call you wrote first and the call that was right.
4. **Messages I did not understand.** The exact text and where you saw it.
5. **Library files I opened,** each with why. Mark any not on the allowed list.
6. **Code I wrote by hand for the menu.** Each file under `Assets/Game/` that opens, closes or moves focus in a menu:
   its line count and what it does. Then the total. Separately, the lines for your Setting and your Applier.
7. **Readability.** For each window, header, label, button and message you used: was it easy to read and understand at
   a glance? List each unclear or crowded spot with where it is and what would make it clearer.
8. **What I did not finish.** Every step must be tried. "Not tested" is not allowed: a step you could not do is
   BLOCKED, with what you tried and what stopped you.
9. **Unity version, tokens used (roughly) and time taken.**

If you reach about 250,000 tokens, stop and write the report with what you have. Leave the project in place. Do not
delete anything.

## Things that crash or freeze the Editor (avoid them)

Earlier testers lost hours to these. None is a Settings bug; just avoid them.
1. **Never change the Graphics API.** DirectX 12 crashed older 6.7 betas when selecting the Settings Registry; this project now runs on 6.7 beta 11, where it was checked and works. If the Editor drops its connection while selecting the Registry, say so in the report (rule 8 below).
2. **Capturing an Editor window with `capture editor_window`** can crash the Editor. Read the window's text instead, or capture the Game view.
3. **Running tests while in Play mode hangs the Editor.** Stop Play mode first and check it says stopped.
4. **A modal pop-up (save, Safe Mode, import) blocks every command.** If commands stop answering, check `editor_status`; if it says blocked by a dialog, answer it with the choice that keeps data.
5. **Stale screenshots:** a window may not repaint before a capture. Check the window's text before you decide a click did nothing.
6. **"Compiled" can be stale.** After a change, check that the assembly in `Library/ScriptAssemblies/` is newer than your file.
7. **Never leave background loops running** (focus loops, watchers). Use a fixed number of tries.
8. **If the Editor drops its connection,** reopen the project with `unity open <path>` once, wait for it to be ready, then go on. Do not reopen it in a loop.

## Input in Play mode

Real keyboard keys do not reach the Game view while an agent drives the Editor. Clicking a button's handler is fine for mouse checks. For keyboard and gamepad checks, use the Input System's test input (a virtual gamepad's left stick and buttons, or a virtual keyboard); the D-pad is dropped, so use the left stick. Write BLOCKED only if that also fails, with what you tried.
