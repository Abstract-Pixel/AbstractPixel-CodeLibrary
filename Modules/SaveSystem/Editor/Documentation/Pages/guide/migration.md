# Migration: keep old saves working <!-- level 2 -->

<!-- layout new -->

Players keep their save files for years. When you change a saved class, old files must still load. By the end of this page you can rename or reshape a saved class and write one small step that upgrades old files.

## Two version numbers <!-- level 2 -->

- **Format version** is the layout of the save file itself. The library owns it. It upgrades older layouts by itself, and a game never writes steps for it.
- **Data version** is the shape of one saved class that you wrote. You own it. A class without a number is at data version 1.

Before any upgrade, the library copies the file into `Backups/` (a **before-upgrade backup**). It never deletes that copy and never replaces one that is already there.

## When to raise the data version <!-- level 2 -->

Raise the number when the old saved text would no longer fit the class: a field changes type, a field splits in two, or a unit changes. Do not raise it for a plain rename: use `FormerlySerializedAs`-style former names instead (see [Save data](save-data.md#rename-without-losing-data)).

## A worked upgrade step <!-- level 2 -->

Version 1 of the player data stores health as a whole number. Version 2 stores it as a fraction between 0 and 1.

1. Put `[DataVersion(2)]` on the class.
2. Add one `UpgradeStep` for version 1. It gets the old JSON text and returns the new JSON text.

```cs
using AbstractPixel.SaveSystem;

[DataVersion(2)]
public class PlayerData
{
    public float healthFraction;
}

public class PlayerDataUpgradeStepFrom1To2 : UpgradeStep<PlayerData>
{
    public override int FromDataVersion => 1;

    public override string Upgrade(string json)
    {
        return json.Replace("\"health\":100", "\"healthFraction\":1.0");
    }
}
```

The save system finds the step by itself. You call nothing.

## What happens on load <!-- level 2 -->

1. The library reads the file and sees it is at data version 1.
2. It copies the file to `Backups/before-PlayerData-v1-to-v2/`.
3. It runs your step, then any later steps, oldest first.
4. The text becomes `PlayerData`. The file is marked changed, so the next save writes version 2 and the steps do not run again.

> [!NOTE]
> A file that is newer than the game is never overwritten. An older build of the game leaves it alone and says so in the Console.

> [!WARNING]
> A step that throws leaves the file untouched and logs which file, which class and which version. Fix the step and load again: the backup is still there.

## Old v1 save files <!-- level 3 -->

Save files from the first save system (v1) use a different folder layout. A game that shipped on v1 runs a one-time converter on first start. The converter keeps the old folders. See [Platforms](platforms.md) for where the folders live.

If something goes wrong, [Problems](../reference/problems.md) lists every save message with its cause and fix.
