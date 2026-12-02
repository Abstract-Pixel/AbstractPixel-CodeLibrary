# SaveFileDefaultsAttribute <!-- level 3 -->

<!-- layout new -->

An attribute. Gives a library module's [save file class](../api/ISaveFile.md#save-file-class) its starting row in the config's [save file list](../api/SaveSystemConfigSO.md#save-file-list).
The editor adds the row by itself. The owner can still change its [save location](../api/SaveLocation.md#save-location) and Backup box.

<!-- type-header AbstractPixel.SaveSystem.SaveFileDefaultsAttribute -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Attributes/SaveFileDefaultsAttribute.cs" "Select the script" -->

Part of [Save files](../guide/save-files.md).

## In code

Use it only when no built-in save file fits, on a class that implements `ISaveFile`.

GhostRunsSaveFile.cs: a module's own save file.

```cs
[SaveFileDefaults("Ghost Runs", SaveLocation.GameProfile)]
public sealed class GhostRunsSaveFile : ISaveFile
{
}
```

The attribute has two properties.
`Name` is the row's name in the save file list.
`Location` is the row's starting [save location](../api/SaveLocation.md#save-location).

## If it goes wrong

<details><summary>Show fixes</summary>

- **The row doesn't appear in the config.** Open the save system config once in the Inspector. The editor adds missing default rows on validate.
- **The row keeps reappearing after the owner removes it.** That's expected the first time. Removing a default row again after Update Save File Classes keeps it removed.

</details>

See also: `ISaveFile`, `SaveLocation`, [Choose where data goes](../guide/save-files.md).

<!-- members AbstractPixel.SaveSystem.SaveFileDefaultsAttribute -->
