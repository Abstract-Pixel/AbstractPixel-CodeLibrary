# Sample 01: Save a field <!-- level 1 -->

<!-- layout new -->

The daily way to save. Put `[Save]` on a field and it is saved. A MonoBehaviour needs nothing more. A plain C# class also calls `SaveActions.Register(this)`.

## Find it in <!-- level 1 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/01 Save A Field/Save A Field.unity" "Player" "Health" -->

## Try it in Play mode <!-- level 1 -->

Open `01 Save A Field/Save A Field.unity` and press Play.

1. Press Take 10 damage a few times and Find an item once or twice, then press Save.
2. Press Reload scene, or stop and press Play again.

You should see: The health and the backpack come back. "Health read in Start" shows the saved health, not 100.

## What to look at in the code <!-- level 1 -->

`Health` is a MonoBehaviour, so its `[Save]` field is saved with no more code. The Savable Bridge on Player connects it to the save system, and the editor adds the bridge for you. `Backpack.cs` is a plain class: it registers itself on the last line of its constructor and its owner unregisters it when the scene ends.

```cs source=lib:Modules/SaveSystem/Samples/01 Save A Field/Scripts/Health.cs
```

A field's starting value is its new-game value. Saved data comes back after every Awake and before any Start, so never reset a saved field in Start.

## Read more

The guide: [Save a field on a script](../guide/save-data.md), [Save plain classes](../guide/save-objects.md).

Next: [Sample 02: Buttons with no code](buttons-with-no-code.md)
