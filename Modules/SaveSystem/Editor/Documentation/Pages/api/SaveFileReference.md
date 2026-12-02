# SaveFileReference <!-- level 2 -->

<!-- layout new -->

A struct. A save file picked in the Inspector from a dropdown of the config's save file list. It stores the save file class's full name, the same name the list's rows are found by.

<!-- type-header AbstractPixel.SaveSystem.SaveFileReference -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Files/SaveFileReference.cs" "Select the script" -->

Part of [Save files](../guide/save-files.md).

## In the Inspector

A field of this type draws as a dropdown of the save files in the config's save file list, through `SaveFileReferenceDrawer`. Picking "(none)" leaves it unset.

| Inspector label | API member | What it does |
|---|---|---|
| (the field's own label) | `ClassFullName` | The picked save file's full class name, or empty. |

Sample 04 Pick A Save File uses this field.

## In code

Building one in code:

```cs
SaveFileReference reference = SaveFileReference.To<GameSaveFiles.Ghosts>();
```

`ClassFullName` is the picked save file class's full name. It is the same name the save file list's rows are found by.
`IsSet` is true once a save file has been picked.
`To<TFile>()` builds a reference to `TFile` in code.

## If it goes wrong

<details><summary>Show fixes</summary>

- **The dropdown only shows "(none)".** There's no save system config yet, or its save file list is empty. Use the Create Config button the drawer shows.
- **`IsSet` is false after picking a file.** The field was set from code with `default` instead of `SaveFileReference.To<TFile>()`.

</details>

See also: `SaveFiles`, [Choose where data goes](../guide/save-files.md).

<!-- members AbstractPixel.SaveSystem.SaveFileReference -->
