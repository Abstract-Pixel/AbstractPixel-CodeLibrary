# SaveIdAttribute <!-- level 1 -->

<!-- layout new -->

An attribute. Keeps a class's automatic [save ID](../api/SavableBridge.md#save-id) the same after the class is renamed. Put it on a class registered with `SaveActions.Register(object)`.

<!-- type-header AbstractPixel.SaveSystem.SaveIdAttribute -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Attributes/SaveIdAttribute.cs" "Select the script" -->

Used in [Sample 05: Spawned copies](../samples/spawned-copies.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/05 Spawned Copies/Spawned Copies.unity" "Select the sample scene" -->

Part of [Save data](../guide/save-data.md).

## In code

Without it, renaming the class changes its automatic [save ID](../api/SavableBridge.md#save-id), and old saved data stops matching.

PlayerBag.cs: a save ID that survives a rename.

```cs
[SaveId("Inventory")]
public class PlayerBag
{
    [Save] int gold;
}
```

The `Id` property is the save ID to use instead of the class name.

## If it goes wrong

<details><summary>Show fixes</summary>

- **Data went missing after renaming a plain class.** Add `[SaveId("OldClassName")]` using the class's name before the rename, so its [save ID](../api/SavableBridge.md#save-id) doesn't change.

</details>

See also: [Rename without losing data](../guide/save-data.md#rename-without-losing-data), `SaveAttribute`.

<!-- members AbstractPixel.SaveSystem.SaveIdAttribute -->
