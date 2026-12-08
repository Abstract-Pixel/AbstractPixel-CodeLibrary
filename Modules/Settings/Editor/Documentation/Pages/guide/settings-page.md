# Settings Page and Settings setup <!-- level 0 -->

<!-- layout new -->

The Settings setup makes your menu files. The Settings Page is where you choose and configure the Settings of your game.

## Settings setup

Open **Tools > External Project Tools > Settings > Set Up Settings**. The [Settings setup](term:settings-setup) window opens by itself once per Editor session while the project has no Game Copy.

1. **Create Settings:** pick a folder inside Assets. It makes your [Game Copy](term:game-copy): the Registry, the settings menu prefab, one Row prefab per Row type (slider, dropdown, toggle) and the description panel.
2. It puts the Registry in Player Settings > Preloaded Assets, and adds an Ultra quality level if there is none.
3. The later steps let you pick your Settings (the setup builds one Row for each), say how the menu opens, and set up the scene.

You restyle the Game Copy. The library's own originals never change.

## The Settings Page

Open **Project Settings > Abstract Pixel > Settings**.

- Left: a search box, the Categories and their Settings. Click a Setting to see its fields on the right.
- A Setting with a problem (not in Preloaded Assets, a Row pointing at a missing Setting) shows it in place.
- A Setting that is not [Enabled](term:enabled) is never applied or shown. A [Dependency Rule](term:dependency-rule) can make a Setting not [available](term:available): it is greyed out.
- A slider Setting has Min and Max (what is stored) and Display Min and Max (the number the player sees).
- Change a Setting's Default and limits by clicking it.
- Fill the Preset table (the Graphics Presets) on the same page.
- Without a Registry, the page shows one button, **Open Settings setup**.

## Current value

An opened Setting's **Value** section has a **Current value** line. It is locked, because the game owns that value. Press Play and it follows the running game. Tick **Edit** to change it while the game plays: the game applies and saves it as if the player had moved the Row.

## Fill Rows

A [Row](term:row) is one line of the menu: a name plus a slider, dropdown or toggle. Select the menu in the scene or the prefab, pick a tab and press **Fill Rows**. It makes one Row per Enabled Setting of that tab. Repeat for each tab.

Faster ways to the same thing:

- After **+ Add Setting**, press **Add its Row to your menus** next to it. It fills every tab of your menu.
- **Fill Rows on every tab** sits on card 3 (Menus) and card 5 (Your own look).
- In the Settings setup window, **Next** on "Which Settings do you want?" builds the Rows for the Settings you ticked. Going back and picking fewer removes the old Rows.

A Row whose Setting cannot be found is hidden, not shown empty. The menu has an empty **Controls** tab for rebinding: put your rebinding UI under its "Controls Content - put your rebinding UI here" object. Fill Rows leaves that tab alone.

## Scenes: what the Settings need

A few Settings need a component in the scene: the FOV Setting Applier on the camera, the Terrain Setting Applier on terrains, and camera sensitivity Appliers on Cinemachine cameras. Add them by hand, or let the Editor do it:

- On the Settings Page, card "4. Scenes": tick **Set up scenes on save** (saving a scene then adds what is missing and says so in the Console), or press **Set up this scene now**.
- The same tick is in the toolbar next to Play, in a **Settings** drop-down. Not there? Right-click the toolbar and turn on Settings. Its **Set up this scene now** entry says how many parts are missing, and turns grey ("This scene is set up") when nothing is.

## Keyboard and controller navigation

Card "3. Menus with keyboard and controller" lists your Settings menus. If one cannot be used with a keyboard or gamepad, or uses the retired navigation, press **Fix navigation**.
