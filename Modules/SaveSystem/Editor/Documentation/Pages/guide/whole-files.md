# Read or write a whole file <!-- level 3 -->

<!-- layout new -->

`SaveStorage` reads or writes a whole [save file](term:save-file) as JSON text in one line.
Game code should save through `[Save]` fields and `SaveActions` instead.
This is for editor tools and debug buttons.

## Read, write, and find the file

**SaveFileViewer.cs**: the open game profile's file.

```cs
bool found = SaveStorage.ReadText<SaveFiles.GameProfileData>(out string json);
bool written = SaveStorage.WriteText<SaveFiles.GameProfileData>(json);
SaveStorage.Delete<SaveFiles.GameProfileData>();
string path = SaveStorage.GetFilePath<SaveFiles.GameProfileData>();
```

`ReadText`, `WriteText`, `Delete` and `GetFilePath` all take the same four shapes: nothing, a [game profile](../api/GameProfile.md#game-profile), a scene, or both.
A Scene file always needs its scene, as a `SceneField` picked in the inspector, so the save system never has to guess which one.

### The other shapes

```cs
SaveStorage.ReadText<SaveFiles.GameProfileData>(out string json, null, otherProfile);
SaveStorage.ReadText<SaveFiles.Scene>(out string json, forestScene);
SaveStorage.ReadText<SaveFiles.Scene>(out string json, forestScene, otherProfile);
```

> [!NOTE]
> **Works in edit mode too.** An editor window can read and fix a save file without pressing Play.
> In play mode, `WriteText` and `Delete` also update the running game: the registered objects in that file restore from the new text, so you don't need to call `Reload`.

<details><summary>If it goes wrong</summary>

- **One error names the right call, and nothing happens.** A wrong combination, such as a scene argument for a Global file. Match the save file's own [save location](../api/SaveLocation.md#save-location).
- **Pasted text does nothing.** The text isn't a whole, valid save file. `WriteText` logs an error and leaves the file untouched.

</details>

See also: [Choose where data goes](save-files.md), [Files on disk](debug.md#files-on-disk).
