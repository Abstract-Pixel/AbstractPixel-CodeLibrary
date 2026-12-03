# Choose where data goes <!-- level 2 -->

<!-- layout new -->

With no choice, data goes in the built-in [game profile](../api/GameProfile.md#game-profile) file. Pick another with `ISaveIn<TFile>`.

## Choose the save file

Add [ISaveIn](../api/ISaveIn.md) to a script to name its [save file choice](../api/ISaveIn.md#save-file-choice). A typo in the file's class name won't compile.

```cs
public class VolumeSetting : MonoBehaviour, ISaveIn<SaveFiles.Settings>
{
    [Save] int volume = 5;
}

public class Chest : MonoBehaviour, ISaveIn<SaveFiles.Scene>
{
    [Save] bool isOpen;
}
```

Which [save location](../api/SaveLocation.md#save-location) each file lives in is under [Save locations](#save-locations) below. The list of files themselves is under [Save files](#save-files).

## Save files

The config holds a [save file list](../api/SaveSystemConfigSO.md#save-file-list). Each row is one [save file](../api/ISaveFile.md#save-file), with a name, a [save location](../api/SaveLocation.md#save-location), and a Backup box.

Every game has five [built-in save files](../api/SaveFiles.md#built-in-save-file). Their classes ship with the library, so library modules and game code can both use them. You can't remove them. Only the Game Profile file is fully locked (its name and save location can't change); you can rename, move and back up the other four like any row.

| Built-in save file | Save location | For |
|---|---|---|
| `SaveFiles.GameProfileData` | Game Profile | One playthrough. The default when a script names no file. |
| `SaveFiles.Scene` | Scene | One scene in one playthrough. |
| `SaveFiles.Settings` | Global | Volume, graphics. The Settings module uses it. |
| `SaveFiles.Input` | Global | Input bindings. |
| `SaveFiles.Achievements` | Global | Achievements. |

#### Add your own save file

Add rows for your own [game save files](../api/SaveFiles.md#game-save-file), such as Ghosts. The editor writes their classes into `GameSaveFiles.cs`.

```cs
public static class GameSaveFiles
{
    public sealed class Ghosts : ISaveFile { }
}
```

#### Save one file

Name the file when you save:

```cs
SaveActions.Save<SaveFiles.Settings>();
SaveActions.Save<GameSaveFiles.Ghosts>();
```

Renaming a row keeps its old data, because each row remembers the name it was saved under. A library module brings its own [SaveFileDefaults](../api/SaveFileDefaultsAttribute.md) file when no built-in one fits, and the editor adds its row for you.

> [!WARNING]
> **Two rows that would share a file on disk get a warning on each row.** "Ghost Runs" and "Ghost_Runs" count as the same file, because Windows file names ignore case and turn spaces into underscores. `GameSaveFiles.cs` isn't written until you fix it.

## Save locations

Each [save file](term:save-file) lives in one of three [save locations](../api/SaveLocation.md#save-location). The row in the config decides which.

- **Global** holds files every game profile shares: Settings, Input, Achievements.
- **Game Profile 1** (one playthrough) holds its [GameProfile](../api/GameProfile.md) file (coins, inventory) and one Scene file per scene, such as Forest: open chests and Cave: open chests.

Opening another [game profile](term:game-profile) keeps Global and swaps the game profile's own files.

| [Save location](../api/SaveLocation.md#save-location) | Holds | Example |
|---|---|---|
| [Global](../api/SaveLocation.md#global) | Data every game profile shares | Settings, input bindings, achievements |
| [Game Profile](../api/GameProfile.md#game-profile) | One playthrough | Coins, inventory |
| [Scene](../api/SaveLocation.md#scene) | One scene in one playthrough | Open chests in the Forest |

Switching game profiles keeps Global data and swaps the rest. An object in an additive scene saves into its own scene's file.

## Config fields

Open **Project Settings > Abstract Pixel > Save System**. The page edits [SaveSystemConfigSO](../api/SaveSystemConfigSO.md), which lives in the folder it was made in (`Assets/Settings/SaveSystem` by default). If the project has no config, the page's Problems list has a Create config button; [Set up a project](set-up-a-project.md) shows the other way.

![The Save System page in Project Settings: the config, then the save file list with the five built-in rows, each with a Backup box and its SaveFiles class.](../../Images/save-system-settings-page@2x.png)

The Save System page with the five built-in save file rows. Autosave, file format and game profile fields follow below the list; the table lists them.

| Config field | What it does |
|---|---|
| Use Debug Path | Saves into a folder inside the project instead of the player's save folder, so you can read the files while you work. |
| Startup Policy | `AutoSetUp` opens the last [game profile](../api/GameProfile.md#game-profile) before the first scene. `Manual` waits for your own game profile list screen. A new config starts on `AutoSetUp`. With no game profile saved yet, `AutoSetUp` creates one named "Game Profile 1" and opens it. |
| Default Game Profile Name | The name every new game profile gets, followed by its number, such as "Game Profile 2". |
| Game Profile Guid Length | How many characters a game profile's folder name has. |
| Primary File Extension | The file type save files are written as. |
| Save On Quit, Save On Focus Loss | Autosave on quit, and when the game loses focus. Both off by default. |
| Save On Scene Unload, Autosave Interval Minutes | Autosave when a scene unloads, and every this many minutes. Both off by default. |
| Game Save Files Script Path | Where the editor writes `GameSaveFiles.cs`. |
| Save file list | One row per save file. See [Save files](#save-files) above. |

The four autosave boxes all end in the same save:

<!-- steps "autosave" -->
