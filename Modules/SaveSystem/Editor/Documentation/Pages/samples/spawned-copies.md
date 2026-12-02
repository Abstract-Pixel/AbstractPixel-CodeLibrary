# Sample 05: Spawned copies <!-- level 2 -->

<!-- layout new -->

Goblins spawned from one prefab, each saving its own health. A defeated goblin stays defeated.

## Find it in <!-- level 2 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/05 Spawned Copies/Spawned Copies.unity" "Goblin Spawner" "GoblinSpawner" -->

## Try it in Play mode <!-- level 2 -->

Open `05 Spawned Copies/Spawned Copies.unity` and press Play.

1. Play. Three goblins spawn. Hit one once and another twice. Defeat the third. Press Save.
2. Press Reload scene, or stop and press Play again.

You should see: Each goblin has the health it had, and the defeated one does not come back. Bring every goblin back spawns it again with full health.

## What to look at in the code <!-- level 2 -->

Every copy of a prefab has the same Savable Bridge, so `GoblinSpawner` gives each copy its own save ID with `SetSaveId` right after `Instantiate`. The ID comes from the spawn point's name, so it is the same every run. When a goblin is defeated, `SaveActions.Forget` removes its data, and the spawner keeps its own `[Save]` list of defeated spawn points so it knows who not to spawn again.

```cs source=lib:Modules/SaveSystem/Samples/05 Spawned Copies/Scripts/Goblin.cs
```

A copy spawned with no `SetSaveId` is not saved and logs one warning. Never use a random number as the ID.

## Read more

The guide: [Save objects](../guide/save-objects.md).

Previous: [Sample 04: Pick a save file](pick-a-save-file.md) · Next: [Sample 06: Custom data with ISavable](custom-data-with-isavable.md)
