# Quick start <!-- level 0 -->

<!-- layout new -->

By the end of this page one [saved field](term:saved-field) keeps its value after you stop and press Play again.

## Three steps <!-- level 1 -->

1. Create the config. Choose Tools > External Project Tools > Save System > Create Config. [Set up a project](set-up-a-project.md) has the details.
2. Add `[Save]` to a field on a script in your scene. The editor adds a [Savable Bridge](../api/SavableBridge.md) next to it.
3. Press Play, press **Take 10 damage** twice, then **Save**. Stop, then press Play again. The health is back at 80.

<!-- action menu "Tools/External Project Tools/Save System/Create Config" "Create Config" -->

## Install <!-- level 0 -->

The save system is already part of this project, as a module of the Abstract Pixel Library. The one setup step is creating its config: see [Set up a project](set-up-a-project.md).

The eight sample scenes ship with the module under `Modules/SaveSystem/Samples/`, next to its own `Runtime/` and `Editor/` folders. Their scripts sit in one Editor-only assembly, so a sample scene left in a build's scene list fails the build instead of shipping.

## Your first saved value <!-- level 1 -->

One script, one saved field, one check that it worked.

1. Add this script to any GameObject in a scene. The editor adds a [Savable Bridge](../api/SavableBridge.md) next to it.
2. Press Play, press **Take 10 damage** twice, then **Save**.
3. Stop, then press Play again.

```cs
using AbstractPixel.SaveSystem;
using UnityEngine;

public class Health : MonoBehaviour
{
    [Save] int current = 100;

    void OnGUI()
    {
        GUILayout.Label($"Health: {current}");
        if (GUILayout.Button("Take 10 damage")) current -= 10;
        if (GUILayout.Button("Save")) SaveActions.SaveAll();
    }
}
```

<details><summary>Show the result</summary>

- "Health: 80" on the second Play. The field came back before `Start`, with no load call.

</details>

Next, read [The ladder](#the-ladder) for what to learn after this. Play [Sample 01 Save A Field](../samples/save-a-field.md) to see it working in a scene.

## The ladder <!-- level 0 -->

The save system has four levels. Most of a game only needs the first two. Each level builds on the one below it.

| Level | Who | What you use | Sample |
|---|---|---|---|
| 0 No code | Designers | `SaveTransform`, `SaveActiveState` and `SaveDestroyed` ready-made savers; `MonoSaveActions` on buttons; autosave in the config. | 02 |
| 1 Daily code | Developers | `[Save]` on a field. A plain class also calls `SaveActions.Register(this)`. `SaveActions.Forget(gameObject)` for picked-up things. | 01, 08 |
| 2 Choices | Developers | `ISaveIn<TFile>` to pick the save file, `IOnRestored`, `SetSaveId` for spawned copies, save slots with `SaveActions.GameProfiles`. | 03, 04, 05 |
| 3 Full control | Tools, unusual cases | `ISavable<TData>` for data that isn't plain fields, `SaveStorage` for whole files. | 06, 07 |

Every how-to page carries its level, so you can skip what you don't need yet.

## Samples <!-- level 0 -->

Eight small scenes that follow the ladder. Each has a one-page README, a scene, and a PlayMode test. Start with the samples overview.

- [Sample 01 Save A Field](../samples/save-a-field.md) (level 1): `[Save]` on a MonoBehaviour, and on a plain class with `Register(this)`.
- [Sample 02 Buttons With No Code](../samples/buttons-with-no-code.md) (level 0): Save Transform, Save Active State, Save Destroyed, and buttons wired to MonoSaveActions.
- [Sample 03 Save Slots And Continue](../samples/save-slots-and-continue.md) (level 2): A save slot screen with a Continue button.
- [Sample 04 Pick A Save File](../samples/pick-a-save-file.md) (level 2): `ISaveIn<TFile>` for Global, GameProfile and Scene files.
- [Sample 05 Spawned Copies](../samples/spawned-copies.md) (level 2): Goblins from one prefab with `SetSaveId`; defeated ones stay defeated.
- [Sample 06 Custom Data With ISavable](../samples/custom-data-with-isavable.md) (level 3): An inventory that moves its own data with `ISavable<T>`.
- [Sample 07 Whole Files With SaveStorage](../samples/whole-files-with-savestorage.md) (level 3): A debug screen that reads, copies, pastes and deletes a save file.
- [Sample 08 ScriptableObject](../samples/scriptableobject.md) (level 1): A saved progress asset with `[Save]` fields.
