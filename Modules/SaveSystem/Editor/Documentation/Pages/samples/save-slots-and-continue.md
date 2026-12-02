# Sample 03: Save slots and Continue <!-- level 2 -->

<!-- layout new -->

A simple game profile list screen with a Continue button. It creates, opens, lists and deletes game profiles, and shows each one's name, last saved time and playtime.

## Find it in <!-- level 2 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/03 Save Slots And Continue/Save Slots And Continue.unity" "Save Slot Screen" "SaveSlotScreen" -->

## Try it in Play mode <!-- level 2 -->

Open `03 Save Slots And Continue/Save Slots And Continue.unity` and press Play.

1. Press Add 100 points, then Save. The open game profile (marked with >) shows a last saved time and playtime.
2. Press Create game profile, then Open on the new one. The points go back to 0.
3. Open the first one again. Its points come back.
4. Press Back to the main menu, then Continue. It opens the game profile you just left.

You should see: Each game profile keeps its own points, and Continue reopens the last one.

## What to look at in the code <!-- level 2 -->

`Score.cs` is one `[Save]` field, so every game profile has its own points. `SaveSlotScreen.cs` holds the calls: `SaveActions.GameProfiles.CreateNew()`, `Get`, `LastOpened`, `CloseCurrent`, `All` and `Delete`. You never type a game profile's ID: you hold a `GameProfile` and call its methods.

```cs source=lib:Modules/SaveSystem/Samples/03 Save Slots And Continue/Scripts/Score.cs
```

A real main menu usually sets the config's Startup Policy to Manual, so nothing opens until the player picks Continue, Load or New Game.

## Read more

The guide: [Game profiles and save slots](../guide/save-slots.md).

Previous: [Sample 02: Buttons with no code](buttons-with-no-code.md) · Next: [Sample 04: Pick a save file](pick-a-save-file.md)
