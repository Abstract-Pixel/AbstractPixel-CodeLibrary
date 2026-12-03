# SaveSystemConfigSO <!-- level 0 -->

<!-- layout new -->

A ScriptableObject. The one settings asset for the save system, in any folder under `Assets` (the Create Config menu item uses `Assets/Settings/SaveSystem`), kept in Player Settings > Preloaded Assets. It is the source of truth for folders, file type, the save file list and [game profile](../api/GameProfile.md#game-profile) names.
**Tools > External Project Tools > Save System > Create Config** makes it.

<!-- type-header AbstractPixel.SaveSystem.SaveSystemConfigSO -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Config/SaveSystemConfigSO.cs" "Select the script" -->

Part of [Set up a project](../guide/set-up-a-project.md).

## Save system metadata

Facts about the save system as a whole, not any one game profile, are **save system metadata**.
One example is which game profile was opened most recently, so the game can reopen it at startup.
It's kept in Global, separately from this config asset.

## In the Inspector

| Inspector label | API member | What it does |
|---|---|---|
| Use Debug Path | `UseDebugPath` | Saves into a folder inside the project instead of the player's save folder, so you can read the files while you work. |
| [Game Profile](../api/GameProfile.md#game-profile) Guid Length | `GameProfileGuidLength` | How many characters a game profile's folder name has. |
| Default Game Profile Name | `DefaultGameProfileName` | The name every new game profile gets, followed by its number. |
| Startup Policy | `StartupPolicy` | Whether the save system opens a game profile on its own at startup. |
| Primary File Extension | `PrimaryFileExtension` | The file type save files are written as. |
| Editor File Format | `EditorFileFormat` | Readable or compact save file text in the Editor. Default readable. |
| Build File Format | `BuildFileFormat` | Readable or compact save file text in every build, development or release. Default compact. |
| Save On Quit | `SaveOnQuit` | Saves every save file when the game quits. |
| Save On Focus Loss | `SaveOnFocusLoss` | Saves every save file when the game loses focus. |
| Save On Scene Unload | `SaveOnSceneUnload` | Saves every save file when a scene unloads. |
| Autosave Interval Minutes | `AutosaveIntervalMinutes` | Saves every save file on this interval while the game runs. 0 turns it off. |
| Game Save Files Script Path | `GameSaveFilesScriptPath` | Where the editor writes `GameSaveFiles.cs`. |

`FileFormat` is the format used now: the Editor setting in the Editor, and the build setting in any build.

**Autosave** is saving every save file without the game asking. It happens on quit, on focus loss, when a scene unloads, or every few minutes. The four checkboxes above are all off by default.

### Save file list

The **save file list** itself is drawn below these fields. The built-in save files come first, then the game save files and any a library module adds.
Each row has a name, a [save location](../api/SaveLocation.md#save-location), and a **Backup** checkbox.
Tick Backup to keep the previous good copy of that save file in the `Backups` folder. The copy is loaded instead if the file on disk is corrupt.
See [Choose where data goes](../guide/save-files.md).

## If it goes wrong

<details><summary>Show fixes</summary>

- **"Can't find the save system config" in the Console.** Run Create Config. With no config, save calls do nothing and the game keeps running.
- **Two configs after a merge.** Keep only one config asset, the one in Preloaded Assets. A config left in a `Resources` folder is not the one the game reads: move it out with `AbstractPixel.SaveSystem.Editor.SaveSystemConfigAssets.MoveOutOfResources()` from the Editor.

</details>

See also: [Set up a project](../guide/set-up-a-project.md), [Choose where data goes](../guide/save-files.md), `SaveStartupPolicy`, `FileExtension`.

<!-- members AbstractPixel.SaveSystem.SaveSystemConfigSO -->
