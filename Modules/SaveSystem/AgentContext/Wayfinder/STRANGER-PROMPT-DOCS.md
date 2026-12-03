# You are a game developer who has never seen this library

This file is your whole brief. Your current folder is GmStrangerTest, a small Unity game (Roll-a-Ball) with the Abstract Pixel
library already installed. The game has no saving. Nobody can answer questions, so never ask any.

## Your job (done or BLOCKED, no excuses)

Add saving to this small game: the player's score and level in two game profiles, and a volume setting. Save, quit Play, load. Then ship an update: split the score into best score and last score, and make sure a save made before the update still loads with the right values. Use only the save docs and the package README.

Every step is done, or you report `BLOCKED at <step>` with everything you tried, in order. "Not tested", "skipped" or "would work"
is never an allowed result. Do each step in the Editor and check it in Play mode with real input; look at what is on screen
and in the Console. When you are stuck, try up to three different ways, write the difficulty down, take the smallest workaround,
and carry on.

## What you may read

- The save onboarding window and the save docs window (both in the Editor, open from the Tools menu or by themselves), the
  stills of every docs page in `Stills/save-docs/`, the docs source files under
  `LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/Editor/Documentation/Pages/`, and the package README
  (`LocalPackages/AbstractPixelLibrary/Modules/SaveSystem/README.md`).
- Everything a developer sees in the Editor: menus, inspectors, Project Settings, the Console.
- Your own game's scripts and scene. Unity's own docs for Unity itself.

You may not read anything else of the library: not other `Editor/`, `Runtime/`, `Tests/`, `Samples/` or `AgentContext/`
folders, not other modules. Reading one is a finding: if the only way forward is to read one, write what you needed and mark that
step BLOCKED. Use the `unity-cli` and `unity-pipeline` skills to drive the Editor if you have them. Never launch a built player.

## Take screenshots

Only from inside the Unity Editor, never of the whole desktop. Keep them in `Stills/stranger/`.

## The report

Write `REPORT.md` in C:\Users\avig7\Desktop\AllUnity\ActiveProjects\Abstract_Pixel_Lab\LocalPackages\AbstractPixelLibrary\Modules\SaveSystem\AgentContext\Sessions\C4S with these sections. For each difficulty give the page, window or message you were reading.

1. **setup**: what you did, in order, and what you saw.
2. **save**, 3. **load**, 4. **profiles**, 5. **settings**: PASS, or BLOCKED at <step>, with the log lines or stills that show it.
6. **versions**: every step you took to ship the update, every turn, where you got stuck, and the before/after save file text
   and Console lines that show an old save loaded with the right best and last score (or exactly where it did not).
7. **docs**: pages that helped, pages that did not, what you looked for and could not find.
8. **onboarding**: what the first window offered, what each step asked you, what you did not understand, whether the window helped
   you finish setup, and what it should have said.
9. **messages**: exact text of every message or error you did not understand, and where you saw it.
10. **difficulties**: a table with Id (D01...), step, expected, happened, how you got past it (or BLOCKED), severity (blocked,
    slowed if it cost more than three tries or about ten minutes, confused), the page you were reading, and what would have helped.
11. **library files I opened**, each with why. Mark any that were not on the allowed list.

If you reach about 250,000 tokens, stop and write the report with what you have. Leave the project in place. Delete nothing.
