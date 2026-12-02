# Sample 04: Pick a save file <!-- level 2 -->

<!-- layout new -->

Each saved script picks its save file with `ISaveIn<TFile>`. The volume goes in the Global settings file every game profile shares, the coins in the GameProfile file, and the chests in the Scene file, across two scenes (Forest and Cave).

## Find it in <!-- level 2 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/04 Pick A Save File/Pick A Save File Forest.unity" "Chest 1" "Chest" -->

## Try it in Play mode <!-- level 2 -->

Open `04 Pick A Save File/Pick A Save File Forest.unity` and press Play.

1. Press Volume up, Add 5 coins and Open Chest 1, then Save everything.
2. Press Go to Pick A Save File Cave, then go back. Chest 1 is still open: each scene keeps its own chests.
3. Press New game profile. The volume stays, the coins go back to 0 and the chests are closed.
4. Press Next game profile to go back. The coins and the open chest return.

You should see: Global data survives a new game profile. GameProfile and Scene data do not.

## What to look at in the code <!-- level 2 -->

`Chest` names the Scene file with `ISaveIn<SaveFiles.Scene>`. `PlayerCoins` names no file, so it uses the GameProfile file. `VolumeSetting` names `SaveFiles.Settings`, the Global file. The config decides where each file lives: a script only names the file's class.

```cs source=lib:Modules/SaveSystem/Samples/04 Pick A Save File/Scripts/Chest.cs
```

Reload the scene after opening another game profile. Objects from the old profile never write into the new one.

## Read more

The guide: [Save files](../guide/save-files.md).

Previous: [Sample 03: Save slots and Continue](save-slots-and-continue.md) · Next: [Sample 05: Spawned copies](spawned-copies.md)
