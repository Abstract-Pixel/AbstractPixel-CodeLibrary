# SaveTransform <!-- level 0 -->

<!-- layout new -->

A component. Saves this GameObject's position, rotation and local scale, with no other code.

<!-- type-header AbstractPixel.SaveSystem.SaveTransform -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SaveTransform.cs" "Select the script" -->

Used in [Sample 02: Buttons with no code](../samples/buttons-with-no-code.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Select the sample scene" -->

Part of [Save objects](../guide/save-objects.md).

## Ready-made savers

A **ready-made saver** is a component that saves one common thing about a GameObject with no code.
The ready-made savers are Save Transform, `SaveActiveState` and `SaveDestroyed`.

## In code

Adding Save Transform:

```cs
GameObject enemy = Instantiate(enemyPrefab);
enemy.AddComponent<SaveTransform>();
```

Add the component in the Inspector. Nothing else to call: it saves on every save and restores itself through `IOnRestored`.

A scene object usually gets it from the Inspector instead.
A spawned copy, like the enemy above, still needs its own [save ID](../api/SavableBridge.md#save-id). See [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md).

`OnRestored()` copies the saved position, rotation and local scale back onto this GameObject's Transform.
It implements `IOnRestored`. It runs right after a restore, including when new-game values apply.

Sample 02 Buttons With No Code uses this component.

## If it goes wrong

<details><summary>Show fixes</summary>

- **The GameObject snaps to its old position for one frame, then moves.** Something else sets `transform.position` in `Start`, after `OnRestored` already set it. Move that code to read the Transform instead of a hardcoded value.
- **A spawned copy doesn't restore.** Give it a [save ID](../api/SavableBridge.md#save-id) with `SetSaveId` right after `Instantiate`. See [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md).

</details>

See also: `SaveActiveState`, `SaveDestroyed`, [React after a restore: IOnRestored](../guide/save-data.md#react-after-a-restore-ionrestored).

<!-- members AbstractPixel.SaveSystem.SaveTransform -->
