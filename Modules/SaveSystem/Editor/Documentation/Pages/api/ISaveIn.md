# ISaveIn&lt;TFile&gt; <!-- level 2 -->

<!-- layout new -->

An interface (generic). It picks the save file a class's data goes in.

<!-- type-header AbstractPixel.SaveSystem.ISaveIn`1 -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Interfaces/ISaveIn.cs" "Select the script" -->

Used in [Sample 04: Pick a save file](../samples/pick-a-save-file.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/04 Pick A Save File/Pick A Save File Forest.unity" "Select the sample scene" -->

Part of [Choose where data goes](../guide/save-files.md).

## Save file choice

### Save file choice

Picks the save file a class's data goes in, for a class whose saved data is its [Saved field](SaveAttribute.md#saved-field) (`[Save]`) fields. With neither this nor `ISavable<TData, TFile>`, the data goes in `SaveFiles.GameProfileData`.

It has no members. Writing `: ISaveIn<SaveFiles.Scene>`, as `Chest` does below, is the whole API: the save system reads which file class fills in `TFile`. There's no method to call.

## In code

`Chest.cs`: saving into the Scene file instead of GameProfile:

```cs
public class Chest : MonoBehaviour, ISaveIn<SaveFiles.Scene>
{
    [Save] bool isOpen;
}
```

## If it goes wrong

<details><summary>Show fixes</summary>

- **"TFile must implement `ISaveFile`" at compile time.** Pass a real save file class, such as `SaveFiles.Scene` or one from `GameSaveFiles`, not an arbitrary type.

</details>

See also: [ISaveFile](ISaveFile.md), [ISavable](ISavable.md), [Choose where data goes](../guide/save-files.md).
