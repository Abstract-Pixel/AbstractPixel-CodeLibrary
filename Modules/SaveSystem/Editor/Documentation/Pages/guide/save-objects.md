# Save plain classes, ScriptableObjects and spawned copies <!-- level 1 -->

<!-- layout new -->

A plain class, a ScriptableObject, and a [spawned copy](term:spawned-copy) each save with one line beyond `[Save]`.

## Save a plain C# class <!-- level 1 -->

#### Register

Any class can save. It registers itself, and needs no [save ID](../api/SavableBridge.md#save-id) of its own.

```cs
public class Backpack
{
    [Save] List<string> items = new List<string> { "Wooden Sword" };

    public Backpack()
    {
        SaveActions.Register(this);
    }
}
```

#### Register last, unregister when done

Register on the last line, because saved data may arrive inside that call. The owner unregisters it when it's done, which captures the latest values for the next save:

```cs
void OnDestroy() => SaveActions.Unregister(backpack);
```

The class name is the [save ID](term:save-id). A second live instance gets "Inventory 2", then "Inventory 3", in the order they register; see [Saving complex data with ISavable](custom-data.md#inventory-inventory-2-inventory-3) for an example. Renaming the class would change its save ID, so put `[SaveId("Backpack")]` on it first and old saves keep their data.

> [!WARNING]
> **Two live objects with the same save ID in one save file would overwrite each other.** The save system refuses to register the second one and names both in the Console. Give one a different save ID. Do not remove and re-add a Savable Bridge to get a new ID: the object then saves under the new ID and its old saved data no longer loads.

<details><summary>If it goes wrong</summary>

- **"can't register... another object already uses save ID" in the Console:** Two live objects share a save ID. Pass a custom ID to `Register`, or fix the duplicate Savable Bridge.
- **Data isn't there after Register:** Register runs last in the constructor on purpose. Read saved values after it returns, not before.

</details>

## Save a ScriptableObject <!-- level 1 -->

An asset registers itself, like a plain class, from its own `OnEnable`.

```cs
public class GameProgress : ScriptableObject
{
    [Save] public int LevelsCompleted;
    [Save] public int Stars;

    void OnEnable() => RegisterWithSaveSystem();
    void OnDisable() => SaveActions.Unregister(this);

    public void RegisterWithSaveSystem()
    {
        SaveActions.Register(this, "game-progress");
    }
}
```

> [!NOTE]
> In the editor, Unity can load the asset before play mode starts the save system, so that first `OnEnable` call does nothing. A scene script calls `RegisterWithSaveSystem()` again in its own `Awake` to cover that; registering twice with the same ID is harmless.

## Save spawned copies <!-- level 1 -->

Every copy of a prefab starts with the same [save ID](../api/SavableBridge.md#save-id), so give each [spawned copy](../api/SavedScriptExtensions.md#spawned-copy) its own right after `Instantiate`.

```cs
Goblin goblin = Instantiate(goblinPrefab, spawnPoint.position, spawnPoint.rotation);
goblin.SetSaveId($"goblin-{spawnPoint.name}");
```

The ID must be the same every time the game runs, which is why it comes from the spawn point's name instead of a random number. `SetSaveId` restores the copy's saved data inside that call, right after `Instantiate` and before its own `Start`.

> [!WARNING]
> **A copy spawned with no `SetSaveId` isn't saved** and logs one warning naming it.

`SaveActions.Forget` on a spawned copy removes its data outright, unlike a scene object's [gone marker](../api/SaveDestroyed.md#gone-marker); see [Forgetting saved data for good](remove-for-good.md).
