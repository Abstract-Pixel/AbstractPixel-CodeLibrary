# Save System

The words the team uses when talking about saving and loading player data. Use these words in code names, docs, tooltips and issues.

## Where data lives

**Save location**:
One of exactly three places saved data can live: Global, Game Profile or Scene. There are never more than three, and developers can't add new ones.
_Avoid_: scope, directory scope, save path

**Global**:
The save location for data that belongs to the player's machine rather than to any playthrough, such as settings and input bindings. Every game profile shares it. Global is only ever a save location, never the name of a save file.
_Avoid_: system data, shared data, the Global save file

**Game profile**:
One playthrough of the game, such as "Game Profile 1", and the save location for data about that playthrough, such as the player's health and inventory. Game Profile is the default save location. In code, a game profile is a `GameProfile` you hold and call `Open()` or `Delete()` on; you never type its ID.
_Avoid_: game, profile, save slot

**Game profile number**:
The number a game profile shows in a game profile list: 1, 2, 3. It never changes. Deleting number 2 leaves number 3 as number 3, and the next new game profile takes the lowest free number.
_Avoid_: index, profile index

**Default game profile name**:
The name the config gives every new game profile, followed by its number, such as "Game Profile 2". A custom name is optional.
_Avoid_: profile name template

**Scene**:
The save location for data about one scene within one game profile, such as which chests in the Forest scene are open. It always sits inside a game profile.
_Avoid_: scene-specific, level data

**Save file**:
A named file of saved data that lives in exactly one save location. Every game has the built-in save files, and designers add game save files of their own.
_Avoid_: category, save category

**Built-in save file**:
One of the five save files every game has: GameProfile and Scene, which live in their own save locations, and Settings, Input and Achievements, which live in Global. Each row keeps its class by BuiltIn, not by name, so it can be renamed, moved and backed up like any row. Only GameProfile's name and save location are locked, since every game needs it there.
_Avoid_: default file, system file

**Game save file**:
A save file the game adds to the save file list, such as Ghosts. Its save file class is written for the game, such as `GameSaveFiles.Ghosts`.
_Avoid_: custom file, user file

**Save file list**:
The list of save files in the save system config: the built-in save files first, then the game save files and any a library module adds. Each row has a name, a save location and a Backup checkbox.
_Avoid_: category list, category definitions

**Save file class**:
The class that stands for one save file in code. You write it wherever you mean that file, so a typo doesn't compile. Built-in save files are `SaveFiles.Settings` and its siblings, game save files are `GameSaveFiles.Ghosts` and the like, and a library module that needs a file of its own ships its own class.
_Avoid_: save file name, category enum, file key

**Backup**:
The previous good copy of a save file, kept in the `Backups` folder. Only save files with Backup ticked have one, and each has exactly one. If a save file is corrupt, its backup loads instead.
_Avoid_: bak file, fallback file

**Game profile manifest**:
The summary of one game profile that a game profile list screen shows, such as its name, number, last saved time, playtime and last scene.
_Avoid_: slot details, profile metadata

**Save system metadata**:
Facts about the save system as a whole, kept in Global, such as which game profile was opened most recently so the game can reopen it at startup.
_Avoid_: last profile, system metadata

**Save system config**:
The one settings asset for the save system, in any folder under `Assets` (`Assets/Settings/SaveSystem` by default), kept in Player Settings > Preloaded Assets. It is the source of truth for folders, file type, the save file list and game profile names. The menu item Create Config makes it.
_Avoid_: save settings, save manager config

## What gets saved

**Saved object**:
Anything whose data the save system captures and restores: a MonoBehaviour, a plain C# class or a ScriptableObject.
_Avoid_: savable, participant, save target

**Saved script**:
A MonoBehaviour with saved fields or ISavable. Each saved script on a GameObject is its own saved object with its own save ID, and the GameObject's Savable Bridge connects them all. A GameObject can hold any number of saved scripts, including two of the same script.
_Avoid_: savable component, save target

**Saved field**:
A field marked `[Save]`. The save system captures and restores it with no other code.
_Avoid_: persistent field, serialized field

**Former field name**:
The name a saved field had before it was renamed, written as `[Save(Formerly = "hp")]`. Saved data under the former name still loads, so a rename never loses it.
_Avoid_: alias, old key

**Save file choice**:
The save file a saved object's data goes in, picked with `ISaveIn<TFile>`. With no choice the data goes in the GameProfile save file.
_Avoid_: target file, file binding

**Blocking mistake**:
A mistake in saved code the editor can see, such as `[Save]` on a GameObject field or on a class that also implements ISavable. It logs one error naming the fix, stops play mode from starting and fails the build.
_Avoid_: validation warning, lint

**Ready-made saver**:
A component that saves one common thing about a GameObject with no code: Save Transform, Save Active State or Save Destroyed.
_Avoid_: save component, preset

**Save ID**:
The name a saved object's data is filed under in its save file. Only one live object can hold a given save ID in a given save file at a time. A plain class's save ID is its class name by default ("Inventory", then "Inventory 2" for a second live instance); a scene object's comes from its Savable Bridge; a spawned copy needs one from `SetSaveId`.
_Avoid_: unique ID, GUID, composite key

**Spawned copy**:
A saved object created from a prefab while the game runs. It needs its own save ID because every copy of a prefab starts with the same one.
_Avoid_: runtime instance, clone

**Savable Bridge**:
The script on a GameObject that connects the saved scripts on that GameObject to the save system. The editor adds it.
_Avoid_: save bridge, save component

## What happens

**Capture**:
Reading the current data out of a saved object so it can be written to a save file.
_Avoid_: serialize, collect

**New-game values**:
A saved object's values when it registers, before anything is restored. They are put back when a game profile with no data for that object opens.
_Avoid_: defaults, initial state, reset values

**Restore**:
Putting saved data back into a saved object. It happens as soon as both the object and its data exist, whichever comes second: normally right after every Awake and before any Start.
_Avoid_: deserialize, load into, apply

**Reload**:
Reading one save file from disk again and restoring every saved object in it, throwing away changes that weren't saved.
_Avoid_: load, refresh

**Forget**:
Making one saved object's data go away on purpose, such as a coin that was picked up. Forgetting a scene object writes a gone marker, so the object turns itself off the next time its scene loads. Forgetting a spawned copy or a plain class removes its data.
_Avoid_: delete entry, clear data

**Gone marker**:
What Forget writes under a scene object's save ID: a note that the object was removed during play. It belongs to one game profile, like any other data.
_Avoid_: tombstone, deleted flag

**Load event**:
An event the save system raises when saved data is ready: one save file restored, or everything restored. Load events are sticky: a script that subscribes after the event already happened is called right away. A Scene save file raises its load event once per scene, one frame after that scene's scripts start.
_Avoid_: callback, data ready signal

**Typed load listener**:
A load event handler for one save file class, added with `SaveEventBus.AddLoadListener<TFile>`. It is sticky like every load event.
_Avoid_: file filter, typeof check

**Restored notice**:
The call a saved object gets through `IOnRestored.OnRestored()` after each restore, including a restore of new-game values.
_Avoid_: after-load hook, post-deserialize

**Save failed**:
A save file that could not be written, reported with the reason through `SaveEventBus.OnSaveFailed`. The previous good file stays on disk.
_Avoid_: write error

**Autosave**:
Saving every save file without the game asking: on quit, on focus loss, when a scene unloads, or every few minutes, as the config's checkboxes choose.
_Avoid_: auto-persist, background save

## Code names

| Word | Class |
|---|---|
| Saving, reloading, forgetting, game profiles | `SaveActions` |
| Load and save events | `SaveEventBus` |
| Reading or writing a save file directly, in play mode or editor tools | `SaveStorage` |
| Game profile | `GameProfile`, listed by `SaveActions.GameProfiles` |
| Save file class | `ISaveFile` |
| Built-in save file | `SaveFiles.GameProfileData`, `SaveFiles.Scene`, `SaveFiles.Settings`, `SaveFiles.Input`, `SaveFiles.Achievements` |
| Game save file | `GameSaveFiles.<Name>`, written by the editor into `GameSaveFiles.cs` |
| Save system config | `SaveSystemConfigSO` |
| Saved field, former field name | `[Save]`, `[Save(Formerly = "...")]` |
| Custom save ID that survives a class rename | `[SaveId("...")]` |
| Save file choice | `ISaveIn<TFile>` |
| Restored notice | `IOnRestored` |
| Spawned copy's save ID | `SetSaveId` |
| Ready-made saver | `SaveTransform`, `SaveActiveState`, `SaveDestroyed` |
| Buttons and events with no code | `MonoSaveActions` |

## Keeping old saves working

**Format version**:
The version of the library's own file layout, written in every save file. A file with no number is format version 1, so it goes through the upgrade steps from 1. The library upgrades older layouts by itself; a game never writes steps for it. An upgraded file is marked changed when it is read, so the next save writes it in the current format and the steps do not run again on the next load.
_Avoid_: save version, schema version

**Data version**:
The version of one saved data class in a game, set by the game on that class (1 when not set). When a game changes the shape of the class, it raises the number and adds one upgrade step.
_Avoid_: class version, model version

**Upgrade step**:
A small class that turns saved text from one version to the next (text in, text out): a game's step turns the JSON of one saved object of its data class, a library step turns a whole save file. Steps run in order, oldest first, before the text becomes typed data. A game step extends `UpgradeStep<TData>` and is named for what it upgrades, such as `PlayerDataUpgradeStepFrom1To2`.
_Avoid_: migrator, converter (except for a whole old save layout, such as Rally's v1 converter)

**Before-upgrade backup**:
The copy of a save file taken just before an upgrade, kept in `Backups/before-v<old>-to-v<new>/` for a format version upgrade and `Backups/before-<DataClass>-v<old>-to-v<new>/` for a data version upgrade. The library never deletes it, and never replaces one that is already there.
_Avoid_: migration backup

**Save file format**:
The setting that writes save files readable (indented) or compact. Two settings choose it: Editor File Format (used in the Editor) and Build File Format (used in every build, development or release).
_Avoid_: pretty print, JSON formatting
