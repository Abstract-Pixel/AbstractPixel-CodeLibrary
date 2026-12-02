# ISaveFile <!-- level 2 -->

<!-- layout new -->

A marker interface. It marks a save file class.

<!-- type-header AbstractPixel.SaveSystem.ISaveFile -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Interfaces/ISaveFile.cs" "Select the script" -->

Part of [Save system config](../guide/save-files.md).

## Save files

### Save file class

Marks a save file class, such as `SaveFiles.Settings` or `GameSaveFiles.Ghosts`. You write the class wherever you mean that save file, so a typo doesn't compile.

### Save file

A **save file** is a named file of saved data that lives in exactly one [save location](SaveLocation.md#save-location). Every game has the built-in save files; designers add game save files of their own.

No members. `ISaveFile` is a marker interface: a save file class implements it with an empty body, and its type is the only thing the save system reads.

## In code

The built-in save files:

```cs
SaveActions.Save<SaveFiles.Settings>();
SaveActions.Save<GameSaveFiles.Ghosts>();
```

The built-in save files ship with the library in [SaveFiles](SaveFiles.md). Game save files come from `GameSaveFiles.cs`, which the editor writes from the config's save file list. A library module ships its own class with `SaveFileDefaultsAttribute`.

## If it goes wrong

<details><summary>Show fixes</summary>

- **"No such save file" at runtime.** The class implements `ISaveFile` but isn't in the config's save file list. Add a row for it.

</details>

See also: [SaveFiles](SaveFiles.md), [ISaveIn](ISaveIn.md), [SaveFileReference](SaveFileReference.md).
