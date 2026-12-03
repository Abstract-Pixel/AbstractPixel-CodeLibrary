# SaveAttribute <!-- level 1 -->

<!-- layout new -->

An attribute. It saves and restores a field with no other code.

<!-- type-header AbstractPixel.SaveSystem.SaveAttribute -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/Attributes/SaveAttribute.cs" "Select the script" -->

Used in [Sample 01: Save a field](../samples/save-a-field.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/01 Save A Field/Save A Field.unity" "Select the sample scene" -->

Part of [Core restore pipeline](../guide/save-data.md).

## Saved field

### Saved field

Marks a field to save and restore automatically, keyed by its name, with no other code. Works on a MonoBehaviour, a ScriptableObject, or a plain class registered with `SaveActions.Register`.

## In code

`Health.cs`: a saved field:

```cs
public class Health : MonoBehaviour
{
    [Save] int current = 100;
}
```

Renaming the field? Keep its data with `Formerly`, set to the field's old name:

`Health.cs`: renaming "current" to "health" without losing saved data:

```cs
public class Health : MonoBehaviour
{
    [Save(Formerly = "current")] int health = 100;
}
```

Data isn't plain fields? Use `ISavable<TData>` instead.

## Properties

### Former field name

The **former field name** is the name a saved field had before it was renamed. `Formerly` is the field's old name. It is read when the new name is missing from a save file. Set `Formerly` to it once, right after the rename, and leave it: saved data under the old name still loads, so the rename never loses it.

## If it goes wrong

### Blocking mistake

A **blocking mistake** is one the editor can see at a glance, such as `[Save]` on a GameObject field, or on a class that also implements `ISavable`. It logs one error naming the fix, stops play mode from starting, and fails the build.

<details><summary>Show fixes</summary>

- **"[Save] on a GameObject field" error, play mode won't start.** The save system can't serialize a GameObject or Component reference. Save an ID or index instead.
- **A renamed field reset to its new-game value.** Add `Formerly` with the field's old name so older saves still load into it.

</details>

See also: [SaveIdAttribute](SaveIdAttribute.md), [SavableBridge](SavableBridge.md), [Save, restore and react to data](../guide/save-data.md).
