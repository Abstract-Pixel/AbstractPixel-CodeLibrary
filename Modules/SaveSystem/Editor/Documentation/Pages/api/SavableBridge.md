# SavableBridge <!-- level 0 -->

<!-- layout new -->

A component. It connects the saved scripts on this GameObject to the save system.

<!-- type-header AbstractPixel.SaveSystem.SavableBridge -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/SavedObjects/SavableBridge.cs" "Select the script" -->

Used in [Sample 01: Save a field](../samples/save-a-field.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/01 Save A Field/Save A Field.unity" "Select the sample scene" -->

Part of [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md).

## Savable Bridge

### Savable Bridge

Connects the saved scripts on this GameObject to the save system. A saved script implements `ISavable<TData>`, or puts `[Save]` on a field. The editor adds this component by itself, and it gives each saved script a save ID.

### Save ID

A **save ID** is the name a saved object's data is filed under in its save file. Only one live object can hold a given save ID in a given save file at a time. A plain class's save ID is its class name by default ("Inventory", then "Inventory 2" for a second live instance); a scene object's comes from its Savable Bridge; a spawned copy needs its own from `SetSaveId`, below.

## In the Inspector

![The Savable Bridge inspector, showing a card per saved script with its save ID](../../Images/save-system-bridge-inspector.png)

One card per saved script on the GameObject, in component order.

| Inspector label | API member | What it does |
|---|---|---|
| Unique Id | `UniqueId` | This GameObject's part of every saved script's save ID. Read-only. |
| (each saved script's card) | — | Shows that script's save ID and its saved fields, read from the save system's own view of it. |

The editor adds this component by itself, the first time a script on the GameObject gets a `[Save]` field or implements `ISavable`.

## In code

A scene object never needs to call this directly. A spawned copy calls `SetSaveId` so it doesn't share its prefab's save ID.

Giving a spawned copy its own save ID:

```cs
Goblin goblin = Instantiate(goblinPrefab);
goblin.GetComponent<SavableBridge>().SetSaveId($"goblin-{spawnPoint.name}");
```

Most scripts call `SetSaveId` through `SavedScriptExtensions` instead, directly on the saved script.

## Properties and methods

- `UniqueId`: This GameObject's part of every saved script's save ID. Read-only.
- `SetSaveId(this MonoBehaviour savedScript, string saveId)`: Gives a spawned copy its own save ID. Call it right after `Instantiate`, before the copy's `Start`. The bridge waits for it instead of registering with the prefab's shared ID.

## If it goes wrong

<details><summary>Show fixes</summary>

- **"was spawned after its scene was already loaded, with no `SetSaveId` call" in the Console.** Call `SetSaveId` right after `Instantiate`, before the copy's `Start`.
- **No Savable Bridge appears on a GameObject with a `[Save]` field.** Enter or exit Play Mode once, or re-save the scene, so the editor's scan runs again.

</details>

See also: [SavedScriptExtensions](SavedScriptExtensions.md), [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md), Debug and inspect (saved objects).
