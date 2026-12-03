# Save, restore and react to data <!-- level 1 -->

<!-- layout new -->

Set up the config once, as [Set up a project](set-up-a-project.md) shows. Then put `[Save]` on the fields you want to keep.

## Which way to save

Most saved objects just need `[Save]` fields. Reach for the others only when they solve a real problem below.

| Way | Use it when |
|---|---|
| `[Save]` fields | The default. Your data is already plain fields: numbers, Vector3, lists, or your own `[Serializable]` classes. |
| `[Save]` fields + `ISaveIn<TFile>` | Same as above, but this data belongs in a specific file, not the default [game profile](../api/GameProfile.md#game-profile) one: a Global setting, or a Scene file. See [Choose where data goes](save-files.md). |
| `IOnRestored` | You need to run code right after this object's data comes back, such as pushing a loaded value onto a Transform. Add it alongside `[Save]` fields or `ISavable`; it doesn't hold data on its own. |
| `ISavable<TData>` | Your data isn't plain fields: it needs converting on the way in or out, or holds something JSON can't store. See [Saving complex data with ISavable](custom-data.md). |

## Save a field on a script <!-- level 1 -->

Put `[Save]` on each field you want to keep. Public, private and inherited fields all work, on numbers, text, bools, enums, and the types below.

```cs
public class Health : MonoBehaviour
{
    [Save] int current = 100;
    [Save] Vector3 lastCheckpoint;
    [Save] Quaternion lastFacing;
    [Save] List<Vector3> visitedCheckpoints = new List<Vector3>();
    [Save] Dictionary<string, Quaternion> savedPoses = new Dictionary<string, Quaternion>();
}
```

Saved fields also work on arrays, `Color`, `Rect`, and any `[Serializable]` class. The editor adds a [Savable Bridge](../api/SavableBridge.md) to the GameObject, which connects every saved script on it to the save system. The editor adds it when a script is added in the Editor. If you add a saved script with `AddComponent` or from a tool, add a `SavableBridge` to the GameObject yourself.

The order matters. The save system restores saved data between two Unity calls:

1. `Awake` sets starting values.
2. Restore: the saved value loads into the variable.
3. `Start` uses the restored value. Don't reset it here.

Saved data arrives between Awake and Start. A [saved field](term:saved-field) set in Start loses what was just restored. Step through it:

<!-- steps "load-order" -->

> [!WARNING]
> **Don't reset a saved field in Start.** The save system restores saved data after every `Awake` and before any `Start`, so resetting it in `Start` overwrites the value just loaded. Set new-game values in the field's initializer or in `Awake` instead.

<details><summary>Show the result</summary>

- After Play, the Savable Bridge's inspector lists `Health` and its save ID. The saved JSON holds a field named "current", not "Health" or "100" alone:

```json
{ "current": 70, "lastCheckpoint": { "x": 2, "y": 0, "z": -4 } }
```

</details>

<details><summary>If it goes wrong</summary>

- **The field keeps its new-game value after Reload scene:** Something in `Start` or `OnEnable` is setting the field back to its new-game value, after the save system already restored the loaded one there. Move that assignment to the field's initializer or to `Awake`.
- **No Savable Bridge appears on the GameObject:** The editor only adds the bridge to a GameObject if its script has a [save attribute](../api/SaveAttribute.md) or implements [ISavable](../api/ISavable.md). Add one of the two for the bridge to appear.

</details>

## Try it <!-- level 1 -->

Pick a lesson, pick the good way or the common mistake, and press Run. Each run writes a real file in the project's `Temp` folder, never a real save.

<!-- try-it -->

## Save, reload and autosave <!-- level 1 -->

Game code calls [SaveActions](../api/SaveActions.md). There is no Load call: a script gets its data when it registers.

```cs
SaveActions.SaveAll();
SaveActions.Save<SaveFiles.Settings>();
SaveActions.Reload<SaveFiles.Settings>();
SaveActions.Forget(coin.gameObject);
```

A [save file](term:save-file) on disk holds data for objects that aren't loaded right now too, such as a boss in another scene: saving one file never touches data for objects outside it.

Destroying a GameObject (or one of its saved scripts) without calling `Forget` first leaves its last saved values on disk untouched. The next time something tries to capture its data, there's no live object left to read, so the save system logs that and keeps what was already saved instead of overwriting it with nothing. To make the data actually go away, call `Forget` before destroying it, as the samples do.

For buttons and UnityEvents, add [MonoSaveActions](../api/MonoSaveActions.md) instead of writing this code. The config's autosave checkboxes can save on quit, on focus loss, when a scene unloads, or every few minutes; all are off by default.

<details><summary>If it goes wrong</summary>

- **SaveAll writes nothing:** Nothing changed since the last save. SaveAll only writes a file that changed.
- **`SaveEventBus.OnSaveFailed` fires:** See [React to loads and saves](events.md). The previous good file stays on disk.

</details>

## Rename without losing data <!-- level 1 -->

Renaming can lose saved data in three ways. Each has its own fix.

#### Renaming a field

A saved field's name is part of its save data, so renaming a field can lose data. `Formerly` keeps it, on a MonoBehaviour exactly as on any other saved class:

```cs
public class Health : MonoBehaviour
{
    [Save(Formerly = "hp")] int current;
}
```

#### Renaming a class

A class's automatic [save ID](../api/SavableBridge.md#save-id) is its class name, so renaming the class can lose data too, unless it has `[SaveId]`. This only matters for a class registered with `SaveActions.Register`, a plain class or an [ISavable](../api/ISavable.md) one: both kinds work the same way.

```cs
[SaveId("Backpack")]
public class PlayerBag
{
    [Save] int gold;
}
```

> [!NOTE]
> A MonoBehaviour placed in a scene never needs `[SaveId]`. Its save ID comes from its Savable Bridge, not its class name, so renaming the class changes nothing.

#### Moving from ISavable to [Save]

Moving a class from `ISavable<TData>` to `[Save]` fields keeps its data too, as long as each field's name matches what `ISavable` wrote:

```cs
// Before: an ISavable class.
public class Settings : ISavable<int>
{
    int volume;
    public Settings() => SaveActions.Register(this);
    public int CaptureData() => volume;
    public void RestoreData(int data) => volume = data;
}

// After: one [Save] field, same data, same Register call.
public class Settings
{
    [Save] int volume;
    public Settings() => SaveActions.Register(this);
}
```

Renaming a save file row in the config keeps its data too; see [Choose where data goes](save-files.md).

## React after a restore: IOnRestored <!-- level 1 -->

Implement `IOnRestored` to run code right after your [saved object](term:saved-object)'s data comes back. Its `OnRestored()` runs after every restore: after `Awake`, when [new-game values](term:new-game-values) apply, and when a different [game profile](../api/GameProfile.md#game-profile) opens.

```cs
public class SaveTransform : MonoBehaviour, IOnRestored
{
    [Save] Vector3 position;
    [Save] Quaternion rotation;
    [Save] Vector3 localScale;

    public void OnRestored()
    {
        transform.position = position;
        transform.rotation = rotation;
        transform.localScale = localScale;
    }
}
```

`SaveTransform` and `SaveActiveState` both use `OnRestored` this way: the fields hold the saved numbers, and `OnRestored` is where those numbers reach the GameObject.

> [!WARNING]
> **An exception in OnRestored is logged, not thrown.** The save system catches it, logs the saved object's type and [save ID](../api/SavableBridge.md#save-id), and keeps the data it already restored. The rest of the restore continues.

<details><summary>If it goes wrong</summary>

- **OnRestored runs with fields still at their new-game values:** A field without `[Save]` never gets restored. Check the field has the attribute.
- **An error names your type and "OnRestored... failed":** Your `OnRestored` threw. Fix the exception. The saved data underneath it is still intact.

</details>
