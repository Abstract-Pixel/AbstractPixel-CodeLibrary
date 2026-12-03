# SaveFiles <!-- level 1 -->

<!-- layout new -->

A static class. The five built-in save files every game has.

<!-- type-header AbstractPixel.SaveSystem.SaveFiles -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Files/SaveFiles.cs" "Select the script" -->

Part of [Save files](../guide/save-files.md).

## The built-in files

### Built-in save file

The five built-in save files every game has: [GameProfile](../api/GameProfile.md#game-profile) and Scene, which live in their own save locations, and Settings, Input and Achievements, which live in Global.
Library modules and game code both use them, such as `SaveActions.Save<SaveFiles.Settings>()`.
Only GameProfile's name and [save location](../api/SaveLocation.md#save-location) are locked. Every other built-in file can be renamed, moved and backed up like any row in the save file list.

- `SaveFiles.GameProfileData`: Data about one playthrough, such as health and inventory. Saved objects with no save file choice use it. It lives in the [game profile](../api/GameProfile.md#game-profile)'s own save location.
- `SaveFiles.Scene`: Data about one scene within one game profile, such as which chests in the Forest scene are open.
- `SaveFiles.Settings`: The player's settings. It lives in Global, so every game profile shares it.
- `SaveFiles.Input`: The player's input bindings. It lives in Global.
- `SaveFiles.Achievements`: The player's achievements. It lives in Global.

### Game save file

A **game save file** is one the game adds to the save file list, such as Ghosts.
The game's own save files live in `GameSaveFiles`, a class the editor writes from the config's save file list.

## In code

Using a built-in save file class:

```cs
public class Chest : MonoBehaviour, ISavable<ChestData, SaveFiles.Scene>
{
    // Your ISavable members go here. The second type argument picks the save file.
}

SaveActions.Save<SaveFiles.Settings>();
```

Sample 04 Pick A Save File uses these files.

## If it goes wrong

<details><summary>Show fixes</summary>

- **Data saved to `SaveFiles.Scene` doesn't show up for another scene.** That's expected. Each scene gets its own Scene save file within a [game profile](../api/GameProfile.md#game-profile).

</details>

See also: `ISaveFile`, `SaveLocation`, [Choose where data goes](../guide/save-files.md).

<!-- members AbstractPixel.SaveSystem.SaveFiles -->
