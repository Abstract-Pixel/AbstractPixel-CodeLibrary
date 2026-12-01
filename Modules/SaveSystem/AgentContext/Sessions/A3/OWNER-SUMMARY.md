# A3 owner summary

## Builder batch 1 (rows 1-4 and 8), Opus low
- WHAT YOU CAN DO NOW: save and load a field with `[Save]` plus `SaveActions.SaveAll()`, following the new README Quick start (8 lines of game code). Each save tool is one call; the scene and save slot are optional extra arguments.
- IT ALSO: SaveAll no longer fires OnSaveCompleted (or MonoSaveActions OnSaved) for a file with nothing new to save, so a "Saved" label stays quiet then. Code that calls SaveStorage needs a reference to AbstractPixel.Core (game code already has it). Removed two tests whose subject was cut and changed two to the new SaveAll rule.
- NOT SURE ABOUT: new tests not seen failing first; sample tests, lint and the 6.7/6.3 compiles not run. The orchestrator's own run found 3 Hierarchy badge tests failing (sent to batch 2).
- YOU NEED TO: nothing.

## Builder batch 2 (Sonnet medium)
The three Hierarchy tests failed because the Hierarchy window in the Lab was open but empty, not because of the API change; reopening it fixed them.
Every save warning and error now says what went wrong, where, and how to fix it, and a test checks that.
Lint is clean: long files and full folders were split, with every move keeping its .meta so nothing is lost.
The sample Save All button works when pressed by code; a real mouse press is on your walk list.

## Checker (Sonnet high)
Every row passed except the novice read: two different public things were both called GameProfile, and some names said "slot".
It fixed small README and summary gaps itself, like how to do Continue, New Game and delete.
A fix round is now renaming those names without changing anything on disk, so old saves still load.
Pressing Save All with the mouse is on your walk list.

## Fix round (Sonnet high)
The two GameProfile things now have different names: GameProfileData is the save file, GameProfile is the one you hold, and its number is ProfileNumber.
New configs set up a game profile by themselves, and saving with none open logs one error that says which setting to change.
Old saves still load: nothing on disk was renamed, and a test proves it with old save text.
The leftover test objects in samples 03 and 08 are gone, and the test that made them can no longer leave them behind.

## Re-check and close
The re-check passed: one name per thing, only the safe way to point at a save file, and the samples open clean.
I changed the last few "slot" words in one Inspector tooltip and some code comments to "game profile number".
The Quick start is 8 lines of real code (12 with blank lines and usings), with one daily call, SaveAll.
The stage is closed and the library is pushed; the old Unity 7 warnings stay as a small follow-up.
