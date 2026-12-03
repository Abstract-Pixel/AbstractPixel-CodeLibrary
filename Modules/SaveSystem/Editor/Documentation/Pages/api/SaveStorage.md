# SaveStorage <!-- level 3 -->

<!-- layout new -->

A static class. Reads and writes whole save files as JSON text, for editor tools and debug buttons. The save system config says where each file lives and whether it keeps a backup.

<!-- type-header AbstractPixel.SaveSystem.SaveStorage -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Files/SaveStorage.cs" "Select the script" -->

Used in [Sample 07: Whole files with SaveStorage](../samples/whole-files-with-savestorage.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/07 Whole Files With SaveStorage/Whole Files With SaveStorage.unity" "Select the sample scene" -->

Part of [Read or write a whole file](../guide/whole-files.md).

## In code

Reading and writing a Global save file:

```cs
SaveStorage.ReadText<SaveFiles.Settings>(out string json);
SaveStorage.WriteText<SaveFiles.Settings>(json);
```

Sample 07 Whole Files With SaveStorage shows these calls at work.

Works in play mode and in edit mode.
In play mode, `WriteText` and `Delete` also update the running save system. Registered objects in that file are restored from the new text.

## Methods

- `ReadText<TFile>(out string json, SceneField scene, GameProfile profile)`: Reads a Global file, or the open game profile's GameProfile file.
- `WriteText<TFile>(string json, SceneField scene, GameProfile profile)`: Writes a Global file, or the open game profile's GameProfile file. The write is atomic.
- `EditSavedObject<TFile, TData>(Func<TData, bool> edit, SceneField scene, GameProfile profile)`: Finds one saved object in a save file, lets you change it, and writes the file back.
  Your edit returns true for the object it changed, or false to skip one that only looks like `TData`.
- `Delete<TFile>(SceneField scene, GameProfile profile)`: Deletes a save file and its backup.
- `GetFilePath<TFile>(SceneField scene, GameProfile profile)`: The full path of a save file, for "Show in Explorer".

The optional `scene` and `profile` arguments work the same in every method.
`scene` takes a `SceneField`, for Scene files only.
`profile` takes a [game profile](../api/GameProfile.md#game-profile), for a file that isn't the open profile's.

## If it goes wrong

<details><summary>Show fixes</summary>

- **`ReadText` returns false.** The file doesn't exist yet, or there's no save system config. Check `SaveSystemToolsMenu`'s Open Debug Folder to see what's on disk.
- **A Scene file call throws or returns false with no scene given.** A Scene save file always needs its scene, as a `SceneField` argument.

</details>

See also: [Read or write a whole file](../guide/whole-files.md), [Debug and inspect](../guide/debug.md).

<!-- members AbstractPixel.SaveSystem.SaveStorage -->
