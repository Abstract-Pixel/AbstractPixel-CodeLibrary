# Settings

The game's options (graphics, audio, controls, gameplay): one **Registry** lists every Setting, a settings menu shows them
as Rows, and values are saved with the save system (v2). Words used here are in [GLOSSARY.md](GLOSSARY.md).

## Set up

Open **Tools > External Project Tools > Settings > Set Up Settings**. The Settings setup window walks six steps, like the
save system and game management setup windows:

1. **Pick the folder.** Next ("Create Settings") copies the Registry, the Settings Menu, its Rows and the description
   panel there (the Game Copy), puts the Registry in Preloaded Assets, and adds an Ultra quality level if missing.
2. **Registry and Game Copy:** what was made, with Select buttons.
3. **Ultra quality level:** what changed in Project Settings > Quality.
4. **The menu and Fill Rows:** one button fills every tab of the menu with a Row per Setting.
5. **Where the menu goes:** under a Canvas; game management's setup uses this same menu as its Settings screen.
6. **All set:** what was made and what is left.

The window opens by itself once per Editor session while the project has no Game Copy (tick "Do not open this setup by
itself again" to stop it). Game management's setup and this window share one Game Copy, in either order: the second one
finds the first one's menu and copies nothing.

## Afterwards

Edit Settings on the **Settings Page**: Project Settings > Abstract Pixel > Settings. Without a Registry it shows one
button, "Open Settings setup". With one it lists every Setting, and card 5 "Your own look" points at your menu prefab.

The menu has an empty **Controls** tab for rebinding. Put your rebinding UI (for example from the InputRebinding module)
under its "Controls Content - put your rebinding UI here" object. Fill Rows leaves this tab alone.

A Row whose Setting cannot bind (the Setting is missing from the Registry or its type is gone) is hidden, not shown empty.
