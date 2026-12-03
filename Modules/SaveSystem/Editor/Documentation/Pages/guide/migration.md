# Migration: keep old saves working <!-- level 2 -->

<!-- layout new -->

Players keep their save files for years. When you change a saved class, old files must still load. By the end of this page you can change a saved class and write one small step that upgrades old files.

## Why you need a step <!-- level 2 -->

A save file is text. It stores your data with the **names** your class had on the day it was written.

1. You ship version 1 of the game. The file says `"health": 100`.
2. You change the class. The field is now called `healthFraction`.
3. A player loads their old file. The class has no `health` field, and the file has no `healthFraction`. The save system cannot know that the two are the same thing, because a name is all it has.

So you tell it once, in code: "an old file at data version 1 has `health`. Turn it into the new shape." That small piece of code is an **upgrade step**. The steps are not about your running game. They only change the old text, before it is turned into your class.

Two things you may expect, and what really happens:
- The step never changes the file on disk. It only edits a copy of the text in memory. The file is written in the new shape at the next save.
- Old names are written as text, such as `"health"` or `Formerly = "hp"`, because the old field no longer exists in your code. Text is the only way left to name it.
- You write no code to call it. The save system finds every step by itself, and calls it when it meets an old file.

## Two version numbers <!-- level 2 -->

- **Format version** is the layout of the save file itself. The library owns it. It upgrades older layouts by itself, and a game never writes steps for it.
- **Data version** is the shape of one saved class that you wrote. You own it. A class without a number is at data version 1.

Each saved object is stored with the data version it was written at. Each saved object in the file has a `dataVersion` key. An object written at data version 1 has no such key.

Before any upgrade, the library copies the file into its own folder under `Backups/`, named `before-<Class>-v<old>-to-v<new>` (a **before-upgrade backup**), next to the normal backup copies. It never replaces a copy that is already there.

## When you need a step <!-- level 2 -->

Ask one question: **can the new class still read the old text as it is?**

- **Yes.** You only renamed a field that has `[Save]`. Use `[Save(Formerly = "hp")]` and write no step (see [Save data](save-data.md#rename-without-losing-data)).
- **No.** A field was split in two, or changed its type, unit or meaning, or a field was renamed on an `ISavable` data class. Raise the data version and write a step. This holds for both kinds of saved class: the data class of an `ISavable<TData>`, and a script with `[Save]` fields (put `[DataVersion(2)]` on the script).

## A worked upgrade step <!-- level 2 -->

Version 1 of the player data stores health as a whole number. Version 2 stores it as a fraction between 0 and 1. These are the old and the new JSON of one saved object:

**Old file** (data version 1)

```json
{
  "name": "Player",
  "data": { "health": 100 }
}
```

**New file** (data version 2, written at the next save)

```json
{
  "name": "Player",
  "data": { "healthFraction": 1.0 },
  "dataVersion": 2
}
```

Follow the four steps below.

#### Step 1: raise the data version

Put the new number on the class. Old files stay at 1, so the save system knows they are old.

The class is the data class of a saved object, for example the `TData` in `ISavable<PlayerData>` on your player script. Each saved object of that class (each save ID) gets the step on its own.

```cs
[DataVersion(2)]
public class PlayerData
{
    public float healthFraction;
}

public class Player : MonoBehaviour, ISavable<PlayerData>
{
    // ...
}
```

#### Step 2: add the step class

Extend `UpgradeStep<PlayerData>` and say which version it upgrades **from**.

```cs
public class PlayerDataUpgradeStepFrom1To2 : UpgradeStep<PlayerData>
{
    public override int FromDataVersion => 1;
}
```

#### Step 3: write Upgrade

It gets the old data of one object as JSON text and returns the new text. It never sees the whole file, only the `data` part.

The step needs `using Newtonsoft.Json;` and `using Newtonsoft.Json.Linq;`. It must be a public class with no constructor arguments.

```cs
public override string Upgrade(string json)
{
    JObject data = JObject.Parse(json);
    float oldHealth = (float)data["health"];
    data["healthFraction"] = oldHealth / 100f;
    data.Remove("health");
    return data.ToString(Formatting.None);
}
```

`JObject` is from the Newtonsoft JSON package, which the save system already uses. A plain `json.Replace("\"health\":", "\"healthFraction\":")` also works for a pure rename, but it cannot change the value, so use `JObject` when anything more than the name changes.

#### Step 4: run it

Save, play, and load an old file. You write no other code. Look in the Console: the save system tells you it upgraded the object and where the backup is.

## What happens on load <!-- level 2 -->

<!-- steps "upgrade" -->

1. The library reads the file and sees one object is at data version 1, and the class is at 2.
2. It copies the file to `Backups/before-PlayerData-v1-to-v2/`.
3. It runs your step, then any later steps, oldest first. Each step gets the text the step before it returned.
4. The text becomes `PlayerData`. Nothing is written to disk yet.
5. At the next save, the object is stored at data version 2, so the steps do not run again.

> [!NOTE]
> A file that is newer than the game is never overwritten. An older build of the game leaves it alone and says so in the Console.

> [!WARNING]
> A step that throws, or returns text that is not JSON, leaves the file untouched. The Console names the file, the class and the version. Fix the step and load again: the backup is still there.

## Try it <!-- level 2 -->

Run the same upgrade for real. It writes an old file in the project's `Temp` folder, upgrades it and shows the result. Pick the `UpgradeStep` lesson, then the good way or the common mistake.

<!-- try-it -->

## Other kinds of change <!-- level 2 -->

Every kind of change has the same four steps. Only `Upgrade` differs.

#### Rename a field

Version 2 renames `name` to `playerName`.

```cs
public override string Upgrade(string json)
{
    JObject data = JObject.Parse(json);
    data["playerName"] = data["name"];
    data.Remove("name");
    return data.ToString(Formatting.None);
}
```

#### Split a field

Version 2 splits `fullName` into `first` and `last`.

```cs
public override string Upgrade(string json)
{
    JObject data = JObject.Parse(json);
    string[] parts = ((string)data["fullName"]).Split(' ', 2);
    data["first"] = parts[0];
    data["last"] = parts.Length > 1 ? parts[1] : "";
    data.Remove("fullName");
    return data.ToString(Formatting.None);
}
```

#### Change a type

Version 2 stores `volume` as a number from 0 to 1. Version 1 stored it as the text "80%".

```cs
public override string Upgrade(string json)
{
    JObject data = JObject.Parse(json);
    string oldText = (string)data["volume"];
    data["volume"] = float.Parse(oldText.TrimEnd('%')) / 100f;
    return data.ToString(Formatting.None);
}
```

#### Remove a field

Version 2 removes `oldScore`. The class would ignore the extra field anyway, so a step is optional. Add one only if you want it gone from the file.

```cs
public override string Upgrade(string json)
{
    JObject data = JObject.Parse(json);
    data.Remove("oldScore");
    return data.ToString(Formatting.None);
}
```

## Old v1 save files <!-- level 3 -->

Save files from the first save system (v1) use a different folder layout. A game that shipped on v1 runs a one-time converter on first start. The converter keeps the old folders. See [Platforms](platforms.md) for where the folders live.

If something goes wrong, [Problems](../reference/problems.md) lists every save message with its cause and fix.
