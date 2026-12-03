# SaveActiveState <!-- level 0 -->

<!-- layout new -->

A component. Saves whether this GameObject is active, with no other code.

<!-- type-header AbstractPixel.SaveSystem.SaveActiveState -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SaveActiveState.cs" "Select the script" -->

Used in [Sample 02: Buttons with no code](../samples/buttons-with-no-code.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Select the sample scene" -->

Part of [Save, restore and react to data](../guide/save-data.md#react-after-a-restore-ionrestored).

## In code

Add the component in the Inspector. Nothing else to call.

Adding Save Active State from code:

```cs
door.AddComponent<SaveActiveState>();
```

> [!WARNING]
> Only an object that starts active can be turned off and restored. An object that starts inactive never runs its `Awake`, so it never registers with the save system at all.

## Methods

- `OnRestored()`: Sets this GameObject active or inactive to match the saved value. Implements [IOnRestored](IOnRestored.md). Skips itself for one restore right after you turn the object back on at runtime, so it can't immediately turn itself off again.

## If it goes wrong

<details><summary>Show fixes</summary>

- **An object that starts inactive in the scene never saves.** Expected: its `Awake` never runs, so it never registers. Start it active, or save its state from a parent object instead.
- **Turning the object on in code doesn't stick after a reload.** Make sure you're turning it on through normal GameObject activation, not by disabling this component.

</details>

See also: [SaveTransform](SaveTransform.md), [SaveDestroyed](SaveDestroyed.md), [React after a restore: IOnRestored](../guide/save-data.md#react-after-a-restore-ionrestored).
