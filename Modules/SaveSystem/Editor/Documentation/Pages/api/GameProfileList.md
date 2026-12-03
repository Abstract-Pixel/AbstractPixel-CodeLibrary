# GameProfileList <!-- level 2 -->

<!-- layout new -->

A sealed class. Every `GameProfile`, as `SaveActions.GameProfiles`. Never null: without a save system config it is an empty list whose methods log one clear error.

<!-- type-header AbstractPixel.SaveSystem.GameProfileList -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/GameProfiles/GameProfileList.cs" "Select the script" -->

Used in [Sample 03: Save slots and Continue](../samples/save-slots-and-continue.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/03 Save Slots And Continue/Save Slots And Continue.unity" "Select the sample scene" -->

Part of [Game profiles and save slots](../guide/save-slots.md).

## In code

A Continue button:

```cs
GameProfile last = SaveActions.GameProfiles.LastOpened;
if (last != null)
{
    last.Open();
}
```

## Properties

- `All`: Every game profile, sorted by number.
- `Count`: How many game profiles exist. For a save slot screen that only needs the count.
- `Current`: The open game profile, or null when none is open.
- `LastOpened`: The game profile that was open the last time the game quit, or null for a first launch or if it was deleted since. For a Continue button. A New Game button uses `CreateNew` instead.

## Methods

- `CloseCurrent()`: Closes the open game profile, for example when the player goes back to the main menu.
- `CreateNew()`: Creates a game profile named with the default game profile name and number, with the lowest free number. It doesn't open it. An overload takes a custom `displayName` instead.
- `Get(int profileNumber)`: The game profile with this number, or null if there is none.

## If it goes wrong

<details><summary>Show fixes</summary>

- **All is always empty.** There's no save system config yet. Run Tools > External Project Tools > Save System > Create Config.
- **CreateNew reuses a slot you just deleted.** That's by design: deleting a slot frees its number, and the next `CreateNew` takes the lowest free one.

</details>

See also: [GameProfile](GameProfile.md), [SaveActions](SaveActions.md), [Game profiles and save slots](../guide/save-slots.md).
