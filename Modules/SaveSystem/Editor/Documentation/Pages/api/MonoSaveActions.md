# MonoSaveActions <!-- level 0 -->

<!-- layout new -->

A component. Lets designers save, load and manage [game profiles](GameProfile.md#game-profile) from UnityEvents, with no code.

<!-- type-header AbstractPixel.SaveSystem.MonoSaveActions -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/MonoSaveActions.cs" "Select the script" -->

Used in [Sample 02: Buttons with no code](../samples/buttons-with-no-code.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Select the sample scene" -->

Part of [Save, restore and react to data](../guide/save-data.md).

## In the Inspector

| Inspector label | API member | What it does |
|---|---|---|
| Chosen Save File | `SaveChosenFile`, `ReloadChosenFile` | The save file those two buttons and the four events below act on. |
| On Loaded | `OnLoaded` | The chosen save file loaded, or was reloaded. Fires right away if it already happened. |
| On Saved | `OnSaved` | The chosen save file was written successfully. |
| On Save Failed | `OnSaveFailed` | The chosen save file could not be written. Carries a reason string to show the player. |
| On [Game Profile](GameProfile.md#game-profile) Opened | `OnGameProfileOpened` | A game profile opened. |

## Events

- `OnGameProfileOpened`: A game profile opened.
- `OnLoaded`: The chosen save file loaded, or was reloaded. Sticky: fires right away if it already loaded.
- `OnSaved`: The chosen save file was written successfully.
- `OnSaveFailed`: The chosen save file could not be written. Gives a reason to show the player.

## Methods

- `NewGame()`: Creates a new game profile in the lowest free slot and opens it.
- `OpenGameProfile(int profileNumber)`: Opens the game profile with this number. Does nothing, and logs a warning, if there is none.
- `ReloadChosenFile()`: Reloads the save file picked in the inspector, throwing away unsaved changes.
- `SaveAll()`: Saves every save file that changed.
- `SaveChosenFile()`: Saves the save file picked in the inspector.

## In code

Usually wired entirely in the Inspector. A UI script can still read its events directly:

```cs
monoSaveActions.OnSaveFailed.AddListener(reason => errorLabel.text = reason);
```

## If it goes wrong

<details><summary>Show fixes</summary>

- **"was asked to SaveChosenFile, but no save file is picked"** Open the component's inspector and pick a save file under Chosen Save File.
- **On Loaded never fires.** It's sticky but still only fires for the chosen save file. Check it's the one your game actually loads.

</details>

See also: [SaveActions](SaveActions.md), [SaveFileReference](SaveFileReference.md), [Save, restore and react to data](../guide/save-data.md).
