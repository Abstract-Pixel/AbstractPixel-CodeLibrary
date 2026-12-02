# DataVersionAttribute <!-- level 2 -->

<!-- layout new -->

An attribute. Sets the data version of a saved data class: the `TData` of `ISavable<TData>`, or a script with `[Save]` fields. A class without it is at data version 1.

<!-- type-header AbstractPixel.SaveSystem.DataVersionAttribute -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Upgrades/DataVersionAttribute.cs" "Select the script" -->

Part of [Save data](../guide/save-data.md).

## In code

When you change the shape of a saved class, raise the number by one and add one `UpgradeStep` that turns the old saved JSON into the new shape. Old saves then load upgraded.

The second shape of the class in `PlayerData.cs`:

```cs
[DataVersion(2)]
public class PlayerData
{
    public int Coins;
}
```

## Version

The `Version` property is the data version of the class today.

## If it goes wrong

<details><summary>Show fixes</summary>

- **The Console says there is no upgrade step from data version N.** Add a class that extends `UpgradeStep<YourClass>` with `FromDataVersion` N. Until then that object keeps its new-game values, and its saved data stays in the file.

</details>

See also: [UpgradeStep](UpgradeStep.md), [SaveAttribute](SaveAttribute.md).
