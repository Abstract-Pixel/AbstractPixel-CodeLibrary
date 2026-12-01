# A3 owner summary

## Builder batch 1 (rows 1-4 and 8), Opus low
- WHAT YOU CAN DO NOW: save and load a field with `[Save]` plus `SaveActions.SaveAll()`, following the new README Quick start (8 lines of game code). Each save tool is one call; the scene and save slot are optional extra arguments.
- IT ALSO: SaveAll no longer fires OnSaveCompleted (or MonoSaveActions OnSaved) for a file with nothing new to save, so a "Saved" label stays quiet then. Code that calls SaveStorage needs a reference to AbstractPixel.Core (game code already has it). Removed two tests whose subject was cut and changed two to the new SaveAll rule.
- NOT SURE ABOUT: new tests not seen failing first; sample tests, lint and the 6.7/6.3 compiles not run. The orchestrator's own run found 3 Hierarchy badge tests failing (sent to batch 2).
- YOU NEED TO: nothing.
