# UpgradeStep <!-- level 2 -->

<!-- layout new -->

An abstract generic class. One upgrade step for a saved data class: it turns the saved JSON of one object from one [data version](../api/DataVersionAttribute.md) to the next (text in, text out).
The save system finds every step by itself and runs them in order, oldest first, before the JSON becomes your class.

<!-- type-header AbstractPixel.SaveSystem.UpgradeStep`1 -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Upgrades/UpgradeStep.cs" "Select the script" -->

Part of [Migration: keep old saves working](../guide/migration.md).

## In code

Name the class for what it upgrades.
Before any upgrade, the save file as it was is copied to `Backups/before-<Class>-v<old>-to-v<new>/`. The library never deletes that copy.

PlayerDataUpgradeStepFrom1To2.cs: version 1 called the coins "Gold".

```cs
public class PlayerDataUpgradeStepFrom1To2 : UpgradeStep<PlayerData>
{
    public override int FromDataVersion => 1;

    public override string Upgrade(string json)
    {
        JObject data = JObject.Parse(json);
        data["Coins"] = data["Gold"];
        data.Remove("Gold");
        return data.ToString();
    }
}
```

`FromDataVersion` is the data version this step upgrades from. It upgrades to the next one.

`Upgrade(string json)` returns the JSON of one saved object at the next data version.

## If it goes wrong

<details><summary>Show fixes</summary>

- **The Console says the upgrade step failed.** The error names the save file, the step and the backup copy. That object keeps its new-game values. The next save does not write over its saved data, so the live file keeps the old text, and a copy is in the `Backups/before-<Class>-v<old>-to-v<new>/` folder. Fixing the step and restarting loads it.

</details>

See also: `DataVersionAttribute`, [Migration: keep old saves working](../guide/migration.md).

<!-- members AbstractPixel.SaveSystem.UpgradeStep`1 -->
