# SaveActions <!-- level 1 -->

<!-- layout new -->

A static class. The one class game code calls to save and load.

<!-- type-header AbstractPixel.SaveSystem.SaveActions -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SaveActions.cs" "Select the script" -->

Used in [Sample 01: Save a field](../samples/save-a-field.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/01 Save A Field/Save A Field.unity" "Select the sample scene" -->

Part of [Save, restore and react to data](../guide/save-data.md).

Register a saved object once, and it gets its data back as soon as both the object and its data exist, whichever comes second. Until the save system has started, every call is a safe no-op.

## In code

The calls you'll use most:

```cs
SaveActions.SaveAll();
SaveActions.Save<SaveFiles.Settings>();
SaveActions.Reload<SaveFiles.Settings>();
SaveActions.Forget(coin.gameObject);
```

There is no Load call. A script gets its data when it registers, which for a `[Save]` field happens automatically through its [Savable Bridge](SavableBridge.md#savable-bridge).

## Properties

- `GameProfiles`: Every game profile, plus `CreateNew`, `Current` and `Get(profileNumber)`. Never null. Without a save system config it is an empty list whose methods log one clear error.

## Methods

### Forget

`Forget(object savedObject)` makes one saved object's data go away on purpose, so it doesn't come back. Pass the saved object itself: a plain class, a saved script, or its GameObject. Call it before `Destroy`. Forgetting a scene object writes a gone marker, so the object turns itself off the next time its scene loads; forgetting a spawned copy or a plain class removes its data outright. See Forgetting saved data for good.

### Reload

`Reload<TFile>()` reads one save file from disk again and restores every saved object in it, throwing away unsaved changes.

- `Register(object savedObject, string saveId = null)`: Registers a plain class whose saved data is its `[Save]` fields. Its [save ID](SavableBridge.md#save-id) is its class name, unless `SaveIdAttribute` names one. A second form takes an `ISavable<T>` object. The save ID is optional. Call it last in the constructor, after new-game values are set.
- `SaveAll()`: Captures every registered object, then writes every save file that changed.
- `Save<TFile>()`: Like SaveAll, for one save file only.
- `Unregister(object savedObject)`: Captures the object's current data, then stops tracking it. Its data is still written on the next save.

## If it goes wrong

<details><summary>Show fixes</summary>

- **Every call silently does nothing.** There's no save system config. Run Tools > External Project Tools > Save System > Create Config.
- **Two live instances of the same plain class swap data.** Their registration order changed between runs. Give each a custom [save ID](SavableBridge.md#save-id) instead of relying on the automatic "ClassName 2", "ClassName 3" numbering.

</details>

See also: [MonoSaveActions](MonoSaveActions.md), [GameProfileList](GameProfileList.md), [Save, restore and react to data](../guide/save-data.md).
