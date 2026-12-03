# GameProfile <!-- level 2 -->

<!-- layout new -->

A sealed class. One game profile is one playthrough of the game.

<!-- type-header AbstractPixel.SaveSystem.GameProfile -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/GameProfiles/GameProfile.cs" "Select the script" -->

Used in [Sample 03: Save slots and Continue](../samples/save-slots-and-continue.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/03 Save Slots And Continue/Save Slots And Continue.unity" "Select the sample scene" -->

Part of [Game profiles and save slots](../guide/save-slots.md).

## Game profile

### Game profile

One game profile, such as "Game Profile 1": one playthrough of the game, and the [save location](SaveLocation.md#save-location) for data about that playthrough, such as the player's health and inventory. Hold it, show it on a game profile list screen, and call `Open()` or `Delete()` on it. You never type its ID.

## Game profile manifest

### Game profile manifest

The properties below are the game profile manifest: the summary a game profile list screen shows for one game profile, such as its name, slot number, last saved time, playtime and last scene.

- `Custom`: Your own fields for the game profile list screen, such as difficulty or chapter. Written on the next save. Read and write it like any dictionary.
- `DisplayName`: The name players see, such as "Game Profile 1" or a custom name.
- `IsOpen`: True while this is the open game profile.
- `LastScene`: The scene that was active at the last save.
- `LastSaved`: When this game profile was last saved, in local time, or null if it was never saved.
- `Playtime`: How long this game profile has been played, counted up to its last save.
- `ProfileNumber`: The number a game profile list shows: 1, 2, 3. It never changes.

### Default game profile name

"Game Profile" plus its number is the default game profile name, set by the config. Call `Rename` to give it a custom name instead.

### Game profile number

Deleting number 2 leaves number 3 as number 3: numbers never shift. The next new game profile takes the lowest free number.

## Methods

- `Delete()`: Deletes this game profile and all of its save files. If it was open, no game profile is open afterwards.
- `Open()`: Opens this game profile: its saved objects are restored and its data is saved from now on.
- `Rename(string newDisplayName)`: Changes the name players see. The number stays the same.

## In code

Opening a game profile from a game profile list screen:

```cs
foreach (GameProfile profile in SaveActions.GameProfiles.All)
{
    Debug.Log($"Game profile {profile.ProfileNumber}: {profile.DisplayName}");
}

GameProfile first = SaveActions.GameProfiles.Get(1);
first?.Open();
```

A `GameProfileList` (from `SaveActions.GameProfiles`) hands out every `GameProfile` instance. You never construct one yourself.

## If it goes wrong

<details><summary>Show fixes</summary>

- **`Open()` seems to do nothing.** Check there's a save system config (Tools > External Project Tools > Save System > Create Config). Without one, `SaveActions.GameProfiles` is always empty.
- **`Delete()` removes slot 2, and slot 3 becomes slot 2.** It doesn't. Slot numbers never shift; the next new game profile takes the lowest free number instead.

</details>

See also: [GameProfileList](GameProfileList.md), [SaveActions](SaveActions.md), [Game profiles and save slots](../guide/save-slots.md).
