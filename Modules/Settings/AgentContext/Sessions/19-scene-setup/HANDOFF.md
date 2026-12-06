# 19 scene setup handoff

## Result
Built and tested, not closed. The code is in library commit `a53f8b01` (main, not pushed). Tests pass on Unity 7 and 6.7. Still open: stills of the toolbar item and card 4 (blocked by a stray window), a real click on the toolbar and button, and the Console line seen on screen.

## What you can do now
- Settings toolbar dropdown with three items (Unity 6.3 and newer only).
- "Set up this scene now" adds the missing parts to the open scene. One Undo removes them. A second press adds nothing.
- A tick (off by default) makes every scene save add the missing parts too.
- The tick is stored in `ProjectSettings/AbstractPixelSettingsSceneSetup.json`.
- The Needs column and the In scenes foldout say "OK in X" or "missing in X".

## Surprises
- On a toolbar layout that already exists, Unity adds the new "Settings" item hidden. Right-click the toolbar and turn it on.
- A scene with no Terrain or Input Axis Controller no longer warns on every save. "Nothing missing" prints instead.
- The FOV Applier goes only on the MainCamera-tagged camera when a scene has two cameras.

## Verification
- Compile clean on Unity 7 (Lab) and 6.7 (GmStrangerTest).
- EditMode Settings tests: 189/189 on both (8 new).
- Real scene save in the Lab: tick off adds nothing, tick on adds the FOV Applier, second save adds nothing.
- Real call of the set-up runner in a scratch scene: adds, prints one line, Undo removes it. Not a click.
- Card 4 still and toolbar still: taken. Readability: PASS (eight small files, longest 109 lines).
- Lint: 0 errors. One old warning (two types in a test file).
- Not run: Core tests, PlayMode tests.
- Counts: PASS 4 (rows 2, 3, 4 and the column of row 5), PASS with finding 1 (row 1), UNVERIFIED 2 (row 5 foldout, toolbar menu open on screen), NEEDS BUILD 0, OWNER 2 (see below).

## What changed
- Library code: `SettingsToolbar.cs`, scene setup plan and runner, save hook, the switch file, card 4 changes, Needs column changes.
- `[NeedsApplier(..., OnMainCamera = true)]` on FOVSetting is the one rule source. The page and the set-up both read it.
- Developer effect: scenes can get their Settings parts with one button or a tick.

## Repo and editor state
- Library repo: branch `main`, commit `a53f8b01`. Session notes uncommitted (the orchestrator commits).
- Lab: a scratch scene named `_ProbeSaveOn` is open from the builder's probe. Close it or delete it. Do not keep its edits.

## Decided without you
- The save hook skips Prefab Mode with a log.
- Only the MainCamera-tagged camera gets the FOV Applier when there are two cameras.
- Dock index 1 for the dropdown. Its position on screen has not been seen.

## Not done / not verified
- Stills of the open toolbar menu and its three items. Reason: the screen read hit another floating window. Steps: close floating windows in GmStrangerTest, then take the stills with `AgentScripts/Still19.cs`. Owner item.
- Real click on "Set up this scene now" and on the toolbar item in Play and Edit mode. Owner item.
- Finding F1: a hidden toolbar item on existing layouts. Only an internal Unity call shows it. Decide: explain it in the docs, or find a public way. Owner item.
- The In scenes foldout was not opened. Steps: open Settings in the Lab, open In scenes, check the lines read OK or missing.
- Prefab Mode: checked by code only (skips with a log).
- README (ticket 10): add a scene setup part with the line "Not in the toolbar? Right-click the toolbar and turn on Settings." Carried to ticket 10.

## Traps found
- Run from the Lab folder, `unity command` hits the Lab Editor. From GmStrangerTest, it hits that Editor.
- Unity hides a new toolbar item on an existing layout.

## Next session
- Ticket 10 (per TICKETS.md): README gets the scene setup part and the right-click line.
- Before any new still: close floating windows and the `_ProbeSaveOn` scene.
- Do not redo the set-up runner or the save hook. Their tests pass.
