# Start here <!-- level 0 -->

<!-- layout new -->

Install what Settings need, run the Settings setup, and press Play. This page lists the parts and the steps.

## What to install

- **Required:** Universal Render Pipeline (URP), Input System and the library's Save System. Settings are saved with it. Set the Save System up first: **Tools > External Project Tools > Save System > Create Config**.
- **Optional, Cinemachine:** without it, field of view works on a plain Camera, but camera sensitivity, camera inversion and Camera Shake do nothing.
- **Optional, BroAudio:** without it, the volume Settings do nothing. Install it from the Asset Store or as the package `com.ami.broaudio`. For a copy in `Assets/`, the library adds the scripting define `ABSTRACTPIXEL_BROAUDIO` by itself.

A Setting that needs a missing package does nothing and writes one message in the Console that names the package.

## The parts

- A [Setting](term:setting) is one player option with one value, such as field of view or master volume.
- The [Registry](term:registry) is the list of every Setting your game offers, grouped by [Category](term:category): Display, Graphics, Audio, Gameplay or Controls.
- The [Settings Manager](term:settings-manager) starts by itself before the first scene. It finds the Registry, restores the player's values, applies them and saves after changes. You place nothing in a scene for it.

## Set up

1. Open **Tools > External Project Tools > Settings > Set Up Settings** and press Next on "Create Settings". Pick a folder inside Assets. This makes your [Game Copy](term:game-copy) and puts the Registry in Player Settings > Preloaded Assets.
2. Open **Project Settings > Abstract Pixel > Settings**. Tick off the Settings your game does not want.
3. Put the menu prefab from your Game Copy under your Canvas, select it, pick a tab and press **Fill Rows**. Repeat for each tab.
4. Show and hide the menu: [without game management](menu-without-game-management.md) or [with game management](menu-with-game-management.md).
5. Press Play.

> [!NOTE]
> Brightness, motion blur, anti-aliasing, Camera Shake and UI Scale need nothing in the scene. Field of view and terrain quality need an [Applier](term:applier): see [Settings Page and Settings setup](settings-page.md#scenes-what-the-settings-need).

## Next

[Daily API](daily-api.md) shows the five calls game code uses. The [sample](../../../../Samples/01%20Settings%20Menu/README.md) shows a working menu.
