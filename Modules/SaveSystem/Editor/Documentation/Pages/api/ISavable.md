# ISavable<TData>

<!-- layout new -->

An interface (generic). A saved object that hands its data to the save system and takes it back. With no save file class, its data lives in the [game profile](GameProfile.md) save file. Use `ISavable<TData, TFile>` to pick another file.

<!-- type-header AbstractPixel.SaveSystem.ISavable`1 -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Interfaces/ISavable.cs" "Select the script" -->

Used in [Sample 06: Custom data with ISavable](../samples/custom-data-with-isavable.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/06 Custom Data With ISavable/Custom Data With ISavable.unity" "Select the sample scene" -->

Part of [Saving complex data with ISavable](../guide/custom-data.md).

## In code

Use `ISavable<TData>` when your saved data isn't plain `[Save]` fields, for example a struct you build from several pieces of live state. Use `ISavable<TData, TFile>` to say what and where in one line.

`Inventory.cs`: custom capture and restore:

```cs
public class Inventory : ISavable<InventoryData>
{
    List<string> items = new List<string>();

    public Inventory()
    {
        SaveActions.Register(this);
    }

    public InventoryData CaptureData()
    {
        return new InventoryData { Items = items.ToArray() };
    }

    public void RestoreData(InventoryData loadedData)
    {
        items = new List<string>(loadedData.Items);
    }
}
```

See [Saving complex data with ISavable](../guide/custom-data.md) for the full Inventory, Inventory 2, Inventory 3 walkthrough, including how several live instances of the same class get their own save IDs.

## Capture

### Capture

`TData CaptureData()` returns this object's current data, to be written to the save file. Capture is reading the current data out of a saved object so it can be written to a save file. It is called on every save that includes this object's save file.

## Restore

### Restore

`void RestoreData(TData loadedData)` puts loaded data back into this object. Restore is putting saved data back into a saved object. It happens as soon as both the object and its data exist, whichever comes second. That is normally right after every `Awake` and before any `Start`, whether the data comes from a save file or from new-game values.

### New-game values

New-game values are this object's values when it first registers, before anything is restored. They are put back when a [game profile](GameProfile.md) with no data for this object opens.

## If it goes wrong

<details><summary>Show fixes</summary>

- **Two instances of the same class share one [save ID](SavableBridge.md#save-id).** Later instances get "ClassName 2", "ClassName 3" automatically, in registration order. Give a custom save ID if that order can change between runs.
- **`RestoreData` throws.** The save system logs it and keeps the previous saved data on disk untouched. Fix `RestoreData`, then reload.

</details>

See also: [ISaveIn](ISaveIn.md), [SaveIdAttribute](SaveIdAttribute.md), [Saving complex data with ISavable](../guide/custom-data.md).
