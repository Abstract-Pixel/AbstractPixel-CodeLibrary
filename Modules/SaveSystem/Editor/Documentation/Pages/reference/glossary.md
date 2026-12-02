# Glossary <!-- level 0 -->

<!-- layout new -->

The words of Save System. The full list is in the module GLOSSARY.md file.

- **Save location**: One of exactly three places saved data can live: Global, Game Profile or Scene.
- **Global**: The save location for data that belongs to the player's machine rather than to any playthrough, such as settings and input bindings.
- **Game profile**: One playthrough of the game, such as "Game Profile 1", and the save location for data about that playthrough, such as the player's health and inventory.
- **Game profile number**: The number a game profile shows in a game profile list: 1, 2, 3.
- **Default game profile name**: The name the config gives every new game profile, followed by its number, such as "Game Profile 2".
- **Scene**: The save location for data about one scene within one game profile, such as which chests in the Forest scene are open.
- **Save file**: A named file of saved data that lives in exactly one save location.
- **Built-in save file**: One of the five save files every game has: GameProfile and Scene, which live in their own save locations, and Settings, Input and Achievements, which live in Global.
- **Game save file**: A save file the game adds to the save file list, such as Ghosts.
- **Save file list**: The list of save files in the save system config: the built-in save files first, then the game save files and any a library module adds.
- **Save file class**: The class that stands for one save file in code.
- **Backup**: The previous good copy of a save file, kept in the `Backups` folder.
- **Game profile manifest**: The summary of one game profile that a game profile list screen shows, such as its name, number, last saved time, playtime and last scene.
- **Save system metadata**: Facts about the save system as a whole, kept in Global, such as which game profile was opened most recently so the game can reopen it at startup.
- **Save system config**: The one settings asset for the save system, in any folder under `Assets` (`Assets/Settings/SaveSystem` by default), kept in Player Settings > Preloaded Assets.
- **Saved object**: Anything whose data the save system captures and restores: a MonoBehaviour, a plain C# class or a ScriptableObject.
- **Saved script**: A MonoBehaviour with saved fields or ISavable.
- **Saved field**: A field marked `[Save]`.
- **Former field name**: The name a saved field had before it was renamed, written as `[Save(Formerly = "hp")]`.
- **Save file choice**: The save file a saved object's data goes in, picked with `ISaveIn<TFile>`.
- **Blocking mistake**: A mistake in saved code the editor can see, such as `[Save]` on a GameObject field or on a class that also implements ISavable.
- **Ready-made saver**: A component that saves one common thing about a GameObject with no code: Save Transform, Save Active State or Save Destroyed.
- **Save ID**: The name a saved object's data is filed under in its save file.
- **Spawned copy**: A saved object created from a prefab while the game runs.
- **Savable Bridge**: The script on a GameObject that connects the saved scripts on that GameObject to the save system.
- **Capture**: Reading the current data out of a saved object so it can be written to a save file.
- **New-game values**: A saved object's values when it registers, before anything is restored.
- **Restore**: Putting saved data back into a saved object.
- **Reload**: Reading one save file from disk again and restoring every saved object in it, throwing away changes that weren't saved.
- **Forget**: Making one saved object's data go away on purpose, such as a coin that was picked up.
- **Gone marker**: What Forget writes under a scene object's save ID: a note that the object was removed during play.
- **Load event**: An event the save system raises when saved data is ready: one save file restored, or everything restored.
- **Typed load listener**: A load event handler for one save file class, added with `SaveEventBus.AddLoadListener<TFile>`.
- **Restored notice**: The call a saved object gets through `IOnRestored.OnRestored()` after each restore, including a restore of new-game values.
- **Save failed**: A save file that could not be written, reported with the reason through `SaveEventBus.OnSaveFailed`.
- **Autosave**: Saving every save file without the game asking: on quit, on focus loss, when a scene unloads, or every few minutes, as the config's checkboxes choose.
- **Format version**: The version of the library's own file layout, written in every save file.
- **Data version**: The version of one saved data class in a game, set by the game on that class (1 when not set).
- **Upgrade step**: A small class that turns saved text from one version to the next (text in, text out): a game's step turns the JSON of one saved object of its data class, a library step turns a whole save file.
- **Before-upgrade backup**: The copy of a save file taken just before an upgrade, kept in `Backups/before-v<old>-to-v<new>/` for a format version upgrade and `Backups/before-<DataClass>-v<old>-to-v<new>/` for a data version upgrade.
- **Save file format**: The setting that writes save files readable (indented) or compact.
