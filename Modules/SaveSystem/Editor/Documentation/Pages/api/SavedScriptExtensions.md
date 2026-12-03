# SavedScriptExtensions <!-- level 2 -->

<!-- layout new -->

A static class. Lets any saved script on a spawned copy's GameObject give it its own [save ID](../api/SavableBridge.md#save-id), without finding the Savable Bridge first.

<!-- type-header AbstractPixel.SaveSystem.SavedScriptExtensions -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SavedScriptExtensions.cs" "Select the script" -->

Used in [Sample 05: Spawned copies](../samples/spawned-copies.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/05 Spawned Copies/Spawned Copies.unity" "Select the sample scene" -->

Part of [Save objects](../guide/save-objects.md).

## Spawned copies

### Spawned copy

A **spawned copy** is a saved object created from a prefab while the game runs.
It needs its own save ID because every copy of a prefab starts with the same one.

## In code

Giving a spawned copy its own save ID, in Goblin.cs:

```cs
Goblin goblin = Instantiate(goblinPrefab);
goblin.SetSaveId($"goblin-{spawnPoint.name}");
```

Call it right after `Instantiate`, before the copy's `Start`.
Every copy of a prefab starts with the same [save ID](../api/SavableBridge.md#save-id), so each one needs its own before it registers.

`SetSaveId` is an extension method on any `MonoBehaviour`.
It finds the [Savable Bridge](../api/SavableBridge.md#savable-bridge) on the same GameObject and forwards the call to its `SetSaveId`.

Sample 05 Spawned Copies shows this at work.

## If it goes wrong

<details><summary>Show fixes</summary>

- **"SetSaveId... needs a Savable Bridge on the same GameObject".** The GameObject has no saved script with a `[Save]` field yet, so the editor hasn't added a Savable Bridge. Add one manually, or add a `[Save]` field first.

</details>

See also: `SavableBridge`, [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md).

<!-- members AbstractPixel.SaveSystem.SavedScriptExtensions -->
