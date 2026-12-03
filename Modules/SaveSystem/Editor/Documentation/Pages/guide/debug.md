# Debug and inspect <!-- level 0 -->

<!-- layout new -->

Four places show what the save system holds.
None of them has a button that changes your data.

## On the object

Select a GameObject with a [Savable Bridge](../api/SavableBridge.md).
Its inspector draws one card per saved script, in component order.
Each header reads like "Chest · Scene · 3 fields".
A script that appears twice reads "Chest (1)" and "Chest (2)".

![A Player with Health and a Savable Bridge. The bridge card reads Health, GameProfile, 1 field, and lists current (int) = 90.](../../Images/save-system-bridge-inspector.png)

[Sample 01](../samples/save-a-field.md) in play mode: the bridge card lists Health's [saved field](term:saved-field) and its current value.

Open a card to see each saved field with its type.
A field renamed with `[Save(Formerly = "hp")]` shows "was: hp" under it.
In play mode, an open card also shows each field's current value, refreshed twice a second.
The *Show [save ID](term:save-id)* button reveals the ID the object registered under, with a *Copy save ID* button next to it.

## Saved objects

Open **Tools > External Project Tools > Save System > Saved Objects**.
This is the Saved Objects window.
In edit mode it only says to enter play mode.
In play mode it lists every registered [saved object](term:saved-object), grouped by [save file](term:save-file), with Scene files split by scene.

![The Saved Objects window: a GameProfile group with two cards, Backpack with items = Wooden Sword, and Health on Player with current = 90.](../../Images/save-system-saved-objects-window@2x.png)

[Sample 01](../samples/save-a-field.md) in play mode. Backpack is a plain C# class, so it shows here but on no GameObject.

Each object is the same card as on the GameObject, named "Chest on Chest 2" for a script on a GameObject or by class name for a plain class.
Objects that are Unity objects get a *Ping* button.
Plain classes and ScriptableObjects show up here and nowhere else.
The window is read only.

## In the Hierarchy

A GameObject with at least one saved script gets a small *Saved* badge at the right of its row.
Its tooltip lists what it saves, such as "Saves: Chest, Save Transform (Scene)".
The badge turns red when a saved script on that GameObject has a mistake.

![The Hierarchy window showing a small Saved badge at the right edge of a GameObject's row.](../../Images/save-system-hierarchy-badge.png)

The Saved badge in the Hierarchy.
A parent that saves nothing itself but has saving children gets a grey dot, with the children named in its tooltip.

## Editor tools

Every save system tool lives under **Tools > External Project Tools > Save System**.

| Menu item | What it does |
|---|---|
| Open Guide | Opens this guide. |
| Create Config | Creates the save system config, or selects it if it already exists. |
| Update Glossary Data | Writes `assets/glossary-data.js` (the term tooltips) from `GLOSSARY.md`. Run it after editing the glossary. |
| Saved Objects | Opens the window above. |
| Save All, Load All | Saves or reloads everything. Play mode only. |
| Open Release Folder, Open Debug Folder | Opens the save folder for that build type. |
| Delete All Save Files | Asks first, then deletes every save file and backup. |

The **?** button in a component's inspector header opens this guide at the right page, the way Unity's own components open their manual page.
It's also in the Saved Objects window's tab bar.

## Files on disk

A save never leaves a half-written file.
The save system writes a temporary file first, then swaps it in.
Backups sit in their own folder with the same layout. Before an upgrade, a copy goes in a separate `Backups/before-<Class>-v<old>-to-v<new>/` folder (see [Migration](migration.md)).

**Folder layout**

```text
SaveFiles/
  Global/
    Settings.json
    SaveSystemMetaData.json
  GameProfiles/
    a1b2c3/
      GameProfileManifest.json
      GameProfile.json
      Scenes/Forest/Scene.json
  Backups/
    Global/Settings.json
    GameProfiles/a1b2c3/GameProfile.json
```

**One save file**

```json
{
  "FormatVersion": 2,
  "ProfileID": "a1b2c3",
  "FileName": "GameProfile",
  "Entries": {
    "5eecb91f.../27062df3...": {
      "name": "Assets/Scenes/Level.unity/Player/Health",
      "data": { "current": 40 }
    },
    "9b1c44d0.../a7e2f310...": {
      "name": "Assets/Scenes/Level.unity/Coin (3)/Coin",
      "gone": true
    }
  }
}
```

The save system matches entries by [save ID](../api/SavableBridge.md#save-id).
The `name` field is only for people reading the file.
With Backup ticked, a broken file loads its backup and logs a warning.
With Backup unticked, a broken file logs one error and loads nothing.

## Mistakes the editor blocks

A [blocking mistake](../api/SaveAttribute.md#blocking-mistake) logs one error naming the type, the field and the fix.
It stops play mode from starting, and it fails the build.
The save system blocks:

- `[Save]` on a field holding a GameObject, a component or an asset.
- `[Save]` on a `static`, `const` or `readonly` field.
- `[Save]` on a delegate, an interface, an abstract class or an `object` field.
- A class with both `[Save]` fields and [`ISavable`](../api/ISavable.md).

The same text appears on the saved script's card in the inspector, as a red box.
