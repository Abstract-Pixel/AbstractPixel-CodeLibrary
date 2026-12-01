# A3 public API after (batch 1, library commit 6a488d3)

## Kept
- SaveActions: `GameProfiles`, `Unregister`, `SaveAll`, `Save<TFile>`, `Reload<TFile>`, `Forget`
- SaveEventBus: `OnLoadAllCompleted`, `OnGameProfileOpened`, `AddLoadListener<TFile>`, `RemoveLoadListener<TFile>`, `OnSaveCompleted` (SaveAll now fires it only for files really written), `OnSaveFailed`
- MonoSaveActions: `SaveAll`, `SaveChosenFile`, `ReloadChosenFile`, `OpenSlot`, `NewGame`, the four UnityEvents, `SaveFailedEvent`
- `SaveFileReference`, `SaveFiles` (+5 classes), `SavedScriptExtensions.SetSaveId`, `ISavable<TData>`, `ISavable<TData,TFile>`, `ISaveFile`, `ISaveIn<TFile>`, `IOnRestored`, `SaveAttribute`, `SaveIdAttribute`, `SaveFileDefaultsAttribute`, `SaveTransform`, `SaveActiveState`, `SaveDestroyed.DestroyAndForget`

## Merged (old -> new)
- `SaveActions.Register<T>(ISavable<T>)` + `(ISavable<T>, string)` -> `Register<T>(ISavable<T>, string saveId = null)`
- `SaveActions.Register(object)` + `(object, string)` -> `Register(object, string saveId = null)`
- `SaveStorage.ReadText` x4 -> `ReadText<TFile>(out string json, SceneField scene = null, GameProfile profile = null)`
- `SaveStorage.WriteText` x4 -> `WriteText<TFile>(string json, SceneField scene = null, GameProfile profile = null)`
- `SaveStorage.Delete` x4 -> `Delete<TFile>(SceneField scene = null, GameProfile profile = null)`
- `SaveStorage.GetFilePath` x4 -> `GetFilePath<TFile>(SceneField scene = null, GameProfile profile = null)`

## Added
- `SaveStorage.EditSavedObject<TFile, TData>(Func<TData, bool> edit, scene = null, profile = null)` (row 3, Settings toolbar)

## Removed
- `SaveEventBus.OnSaveAllCompleted`, `MonoSaveActions.Save(SaveFileReference)`, `SaveStorage.GameProfiles`,
  `SaveFileDefinition.EncryptFile`, `FileExtension.None/xml/bak/tmp`, `CreateAssetMenu("Utility/SaveSystemConfigSO")`,
  `Runtime/SaveSystemConfigSO.asset`

## Made internal
- `SaveEventBus.OnLoadCompleted`, `SaveActions.Save(SaveFileReference)`, `SaveActions.Reload(SaveFileReference)`,
  `SavableBridge.SetSaveId`; `SaveTransform.OnRestored` and `SaveActiveState.OnRestored` became explicit interface calls

## Quick start (README.md), game code: 8 lines (10 with blank lines)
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
One-time setup before it: Tools > External Project Tools > Save System > Create Config, then Startup Policy = Auto Set Up.
