# Sample 06: Custom data with ISavable <!-- level 3 -->

<!-- layout new -->

When `[Save]` fields are not enough, a class implements `ISavable<TData>` and moves its data in and out itself. This Inventory is a plain C# class that saves a copy of its items.

## Find it in <!-- level 3 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/06 Custom Data With ISavable/Custom Data With ISavable.unity" "Inventory Screen" "InventorySampleScreen" -->

## Try it in Play mode <!-- level 3 -->

Open `06 Custom Data With ISavable/Custom Data With ISavable.unity` and press Play.

1. Press Find an item a few times, then Save.
2. Press Reload scene, or stop and press Play again.

You should see: The same items come back.

## What to look at in the code <!-- level 3 -->

`CaptureData` hands the save system a copy of the items as an `InventoryData`. `RestoreData` puts them back. The class registers itself on the last line of its constructor, and its owner unregisters it when the scene ends.

```cs source=lib:Modules/SaveSystem/Samples/06 Custom Data With ISavable/Scripts/Inventory.cs
```

A class uses either `ISavable` or `[Save]` fields, never both. The editor blocks Play mode if it finds both.

## Read more

The guide: [Custom data](../guide/custom-data.md).

Previous: [Sample 05: Spawned copies](spawned-copies.md) · Next: [Sample 07: Whole files with SaveStorage](whole-files-with-savestorage.md)
