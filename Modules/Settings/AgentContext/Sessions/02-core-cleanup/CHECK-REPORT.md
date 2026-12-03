# 02 Core cleanup: check report (part A, no verdict)
Passes: A state, B rows 1-9, C Rally settings walk, E surprises. D (Rally build walk) handed over.
## Found and fixed
None.
## Still open
- BUG-01 (BUG-LIST.md).
- Rally build walk not run (UNVERIFIED).
## Surprises (beyond BUILD-NOTES)
- Defaults now live in constructors, but a Registry's saved values win over them: changing a default in code does not
  change a Setting already in a Registry. Nobody wrote this down.
- Graphics preset "Custom" is a pickable item; moving motion blur also flips the preset to Custom (old behaviour).
- The save system loads `Backups/Global/Settings.json` when the settings file is missing (a "delete the save" test must
  remove both).
- Rally Play left two Unity-made untracked `.meta` files (Assets/BroAudio/Documentation/Images/Logo*.png.meta).
- Builder's "PlayMode tests printed nothing": the async run returns at once; `unity command test status` has the result.
