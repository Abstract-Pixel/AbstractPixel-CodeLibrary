# A4 owner summary

## Builder (Sonnet medium)
The save config no longer has to sit in a Resources folder: the library keeps it in Preloaded Assets, like Game Management and Scenes.
Your Lab config moved to Assets/Settings/SaveSystem with the same GUID, so nothing that points at it broke.
Preferences > Abstract Pixel > Save System now has the two Hierarchy label switches.
It removed the Create Config menu, which made setup harder for a beginner; the checker puts it back.

## Checker (Sonnet high)
Every row passed: samples 01 and 03 save and load with the config in its new folder, and the Hierarchy follows both switches.
It put the Create Config menu back, so setup is one menu pick again, and the error message points to a menu that exists.
It checked that only the save config is added to Preloaded Assets; your other preloaded settings were not touched.
Some new names were bare words like Find or Changed; a small fix round renames them and clears the old Unity 7 warnings.

## Fix round and close
The bare names now say what they do, for example FindSaveSystemConfig and HierarchyLabelSwitchChanged.
All 61 old Unity 7 warnings about statics in the save module are gone, behind a 6.7 version check so 6.3 still compiles.
All save tests pass and lint is clean; the stage is closed and pushed.
The development build check moves to the final check on all of mega A.
