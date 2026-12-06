# Build notes, ticket 19 scene setup

## Built
- Toolbar "Settings" dropdown (3 items), guarded for versions without the toolbar API.
- Scene setup: plan, runner (Undo, dirty, one Console line), save hook that never fails a save.
- Tick in `ProjectSettings/AbstractPixelSettingsSceneSetup.json`, off by default.
- Card 4 with tick, status line and button. Needs column and In scenes foldout show OK or missing.
- One rule source: `[NeedsApplier(..., OnMainCamera = true)]` on FOVSetting. Page and setup both read it.

## Commits
- a53f8b01 (library main)

## Checked
- Compile clean on Unity 7 and 6.7. EditMode Settings tests 189/189 on both (8 new).
- Save hook in the Lab through a real scene save: tick off adds nothing, tick on adds the FOV Applier.
- Lint: 0 errors (Settings and GameManagement).

## Not checked
- BLOCKED: stills of the toolbar dropdown and card 4. My screen read returned another floating window.
- Real click on the toolbar items and the button; Console line seen on screen.
- Core tests, PlayMode tests. Prefab Mode angle only by code.

## Surprises
- Run from the Lab folder, `unity command` hits the Lab; from GmStrangerTest, that Editor.

## Decided without you
- Hook skips Prefab Mode with a log. Two cameras: only the MainCamera-tagged one gets the Applier.
- Dock index 1 for the dropdown (position not yet seen).

## Repo state
- Library main at a53f8b01 plus the session notes. Not pushed.

## Follow-ups
- For ticket 10 (README): the Settings README has no scene setup part. Add it, with the line "Not in the toolbar? Right-click the toolbar and turn on Settings." (Unity hides a new toolbar button on an existing layout.)
- Card 4 still: card4.png (Lab, Settings Lab open, line shown).
