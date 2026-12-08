# Quick start <!-- level 0 -->

<!-- layout new -->

Five steps to a settings menu that works and saves. About 5 minutes.

## Before you start

Your project needs URP and the Input System package. Both come with Unity's 3D (URP) template.

## Five steps

1. **Set up saving.** Press the button below and follow its steps. Settings are saved with the Save System, so it comes first. The setup makes the config and checks the rest for you, so it is safer than making the config by hand.
   <!-- action menu "Tools/External Project Tools/Save System/Set Up Save System" "Set Up Save System" -->
2. **Run the Settings setup.** Press the button below. The setup has nine steps. On "Pick the folder", choose a folder inside Assets and press Next: it copies your own Settings list and menu there.
   <!-- action menu "Tools/External Project Tools/Settings/Set Up Settings" "Set Up Settings" -->
3. **Choose your Settings.** On "Which Settings do you want?", tick the ones your game needs and press Next. The setup builds your list and one line (Row) in the menu for each. Go back and pick again any time before you finish.
4. **Put the menu in a scene.** On "Where the menu goes", press **Select the menu**. Make a Canvas in your scene (**GameObject > UI > Canvas**) and drag the menu onto it. Your scene also needs an **EventSystem** (making the Canvas from the GameObject > UI menu adds one). Without it the menu gets no mouse, keyboard or controller input, and Settings does not add one for you. The menu already has a **Settings Menu Opener**: drag your own Settings button into its **Open Button** field and the menu opens and closes with no code (the Back button is found for you): [details](menu-without-game-management.md). The setup page "Where the menu goes" says the same, and asks whether game management opens the menu instead.
5. **Press Play.**
   <!-- action play-stop -->

> [!TIP]
> The menu shows its tabs. Move the Master Volume slider, stop Play and press Play again: the slider is where you left it.

> [!NOTE]
> Prefer to look at a finished menu first? Open the sample: a button opens the menu and Escape closes it.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scenes/Settings Menu.unity" "Select the sample scene" -->

## Next

- Keep the options your game needs: [Settings catalog](../catalog/catalog.md).
- Open and close the menu from your own button: [without game management](menu-without-game-management.md) or [with game management](menu-with-game-management.md).
- Make it look like your game: [Make a copy](make-a-copy.md).

## The parts

You'll meet these words in the rest of the docs.

- A [Setting](term:setting) is one option with one value, such as field of view or master volume.
- The [Registry](term:registry) is the list of every Setting your game offers, grouped by [Category](term:category): Display, Graphics, Audio, Gameplay or Controls. The setup made yours in step 2.
- The [Settings Manager](term:settings-manager) starts by itself before the first scene. It finds the Registry, gives each Setting the player's saved value, applies it, and saves after changes. You place nothing in a scene for it.

## Optional packages

- **Cinemachine:** without it, field of view works on a plain Camera, but camera speed, camera inversion and Camera Shake change nothing.
- **BroAudio:** without it, the volume sliders only change the Unity Audio Mixer groups you list on them. Install it from the Asset Store or as the package `com.ami.broaudio`.

A Setting that needs a missing package changes nothing and writes one message in the Console that names the package.
