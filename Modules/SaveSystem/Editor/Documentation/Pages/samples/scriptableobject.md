# Sample 08: ScriptableObject <!-- level 1 -->

<!-- layout new -->

A `GameProgress` asset with `[Save]` fields that registers itself in OnEnable.

## Find it in <!-- level 1 -->

Open the scene, then use Select to find the object in the Hierarchy.

<!-- locate "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/08 ScriptableObject/ScriptableObject.unity" "Progress Screen" "GameProgressScreen" -->

## Try it in Play mode <!-- level 1 -->

Open `08 ScriptableObject/ScriptableObject.unity` and press Play.

1. Press Complete a level and Earn a star, then Save.
2. Stop, then press Play again.

You should see: The levels and stars come back.

## What to look at in the code <!-- level 1 -->

`GameProgress` is a ScriptableObject asset (`Game Progress.asset`). It registers itself with a fixed save ID, so renames never lose data. In the Editor, Unity can load the asset before Play mode starts the save system, so `GameProgressScreen.Awake` registers it again. Registering twice is harmless.

```cs source=lib:Modules/SaveSystem/Samples/08 ScriptableObject/Scripts/GameProgress.cs
```

Values you change on an asset in Play mode stay in the Editor's memory after you stop, until the save system restores the saved ones on the next Play.

## Read more

The guide: [Save plain classes, ScriptableObjects and spawned copies](../guide/save-objects.md).

Previous: [Sample 07: Whole files with SaveStorage](whole-files-with-savestorage.md)
