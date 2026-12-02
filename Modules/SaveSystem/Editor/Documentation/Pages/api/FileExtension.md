# FileExtension <!-- level 2 -->

<!-- layout new -->

An enum. The file type of save files on disk. The save system writes JSON either way, so `json` and `txt` are the real choices.

<!-- type-header AbstractPixel.SaveSystem.FileExtension -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Config/FileExtension.cs" "Select the script" -->

Part of [Choose where data goes](../guide/save-files.md).

## The values

- `json`: The default. A save file written as formatted JSON. Use this unless you have a reason to read the file as plain text elsewhere.
- `txt`: The same JSON content, with a .txt extension. Useful when a platform or a support tool expects a .txt file.

## In code

Picked per save file row in the `SaveSystemConfigSO` inspector, not usually read in code.

Reading a save file row's extension:

```cs
FileExtension extension = saveFileDefinition.Extension;
string path = $"{fileName}.{extension}";
```

## If it goes wrong

<details><summary>Show fixes</summary>

- **A compiler warning names this enum.** You (or a save file row) picked an obsolete value. Switch to `json` or `txt`.

</details>

See also: [SaveSystemConfigSO](SaveSystemConfigSO.md), [SaveFileReference](SaveFileReference.md), [Choose where data goes](../guide/save-files.md).
