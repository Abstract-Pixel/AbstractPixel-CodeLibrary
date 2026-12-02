# Save System

Saves your game's data to disk and gives it back the next time the game runs. You mark what to save, and call
`SaveActions.SaveAll()` when the game should save. Loading happens by itself.

## Quick start

**Once per project:** in Unity, pick **Tools > External Project Tools > Save System > Create Config**. It makes
`Assets/Settings/SaveSystem/SaveSystemConfig.asset` and keeps it in Player Settings > Preloaded Assets. An old config
in a `Resources` folder moves with `SaveSystemConfigAssets.MoveOutOfResources()`. The new
config asset starts with **Startup Policy** on **Auto Set Up**, so the game is ready to save from the first scene.
Then select the config asset and press **Update save file classes**. Until you do, Play mode is blocked (the "fix before playing" window).

**In your script:** put `[Save]` on each field to keep, and call `SaveActions.SaveAll()` to save.

```csharp
using AbstractPixel.SaveSystem;
using UnityEngine;

public class Coins : MonoBehaviour
{
    [Save] int coins;                                  // saved and loaded for you

    public void Add(int amount) => coins += amount;
    public void SaveGame() => SaveActions.SaveAll();   // writes to disk
}
```

That's it. When you add the script to a GameObject, Unity also adds a **Savable Bridge** to it: leave it there, it
connects the script to the save system. Next time the game starts, `coins` has its saved value before `Start` runs.

The value you write on the field (`coins` starts at 0 here) is what a brand new game starts with. Don't reset a
`[Save]` field in `Start`: that would overwrite the value that was just loaded.

## Next steps

- A plain C# class (no GameObject): add `SaveActions.Register(this);` as the last line of its constructor.
- Save only one file: `SaveActions.Save<SaveFiles.Settings>();`. Run code after loading:
  `SaveEventBus.AddLoadListener<SaveFiles.Settings>(ApplySettings);`.
- Continue, New Game and delete a save: each save is a game profile. Use `SaveActions.GameProfiles`: `LastOpened?.Open()`
  for Continue, `CreateNew().Open()` for New Game, `Current.Delete()` to delete the open one. Set **Startup Policy** to
  **Manual** if you build your own game profile list screen. If you save while no game profile is open, the Console
  error names this setting.
- Game profiles, scenes, your own save files and whole-file tools (`SaveStorage`): see the samples in `Samples/` and the
  in-editor docs (the `?` button on any save system component).
