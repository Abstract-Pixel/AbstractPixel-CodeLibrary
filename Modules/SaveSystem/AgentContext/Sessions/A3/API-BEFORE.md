# A3 public API before (Runtime/PublicAPI), with the decision per line

## SaveActions (daily calls)
- `GameProfiles` - keep (advanced entry point: one clearly named list)
- `Register<T>(ISavable<T>)` - merge into `Register(object, string saveId = null)`: 4 forms -> 1 call, ticket wants 2 at most
- `Register<T>(ISavable<T>, string)` - merge, same reason
- `Register(object)` - merge, same reason
- `Register(object, string)` - keep as `Register(object savedObject, string saveId = null)`
- `Unregister(object)` - keep
- `SaveAll()` - keep (daily)
- `Save<TFile>()` - keep
- `Save(SaveFileReference)` - make internal (ticket)
- `Reload<TFile>()` - keep
- `Reload(SaveFileReference)` - make internal (ticket)
- `Forget(object)` - keep

## SaveStorage (whole files, advanced)
- `ReadText<TFile>` x4 overloads - merge into one: `ReadText<TFile>(out json, scene = null, profile = null)`
- `WriteText<TFile>` x4 - merge into one with optional scene and profile
- `Delete<TFile>` x4 - merge into one with optional scene and profile
- `GetFilePath<TFile>` x4 - merge into one with optional scene and profile
- `GameProfiles` - remove (cut list; `SaveActions.GameProfiles` does the same)
- new: `EditSavedObject<TFile, TData>` - add (row 3: Settings toolbar reads one saved object without internals)

## SaveEventBus
- `OnLoadCompleted` (Action<Type>) - make internal (cut list: overlaps `AddLoadListener<TFile>`; still used inside)
- `OnLoadAllCompleted` - keep
- `OnGameProfileOpened` - keep
- `AddLoadListener<TFile>(Action)` - keep
- `RemoveLoadListener<TFile>(Action)` - keep
- `OnSaveCompleted` - keep; SaveAll now raises it only for files really written (row 2)
- `OnSaveAllCompleted` - remove (cut list)
- `OnSaveFailed` - keep

## MonoSaveActions (designer component)
- `SaveFailedEvent` - keep
- `OnLoaded`, `OnSaved`, `OnSaveFailed`, `OnGameProfileOpened` - keep
- `SaveAll()` - keep (sample 02 scene calls it), add summary
- `SaveChosenFile()`, `ReloadChosenFile()` - keep
- `Save(SaveFileReference)` - remove (cut list; overlaps SaveChosenFile)
- `OpenSlot(int)`, `NewGame()` - keep

## Small types
- `SaveFileReference` (`ClassFullName`, `IsSet`, ctor, `To<TFile>()`) - keep, add summaries
- `SaveFiles` (+ GameProfile, Scene, Settings, Input, Achievements) - keep
- `SavedScriptExtensions.SetSaveId(this MonoBehaviour, string)` - keep (the extension stays public)
- `ISavable<TData>`, `ISavable<TData, TFile>`, `ISaveFile`, `ISaveIn<TFile>`, `IOnRestored` - keep
- `SaveAttribute` (`Formerly`), `SaveIdAttribute` (`Id`, ctor) - keep
- `SaveFileDefaultsAttribute` (`Name`, `Location`, ctor) - keep, add summaries
- `SaveTransform`, `SaveActiveState`, `SaveDestroyed.DestroyAndForget()` - keep
- `SaveTransform.OnRestored`, `SaveActiveState.OnRestored` - make explicit interface calls (not game calls)

## Outside PublicAPI, on the cut list
- `SavableBridge.SetSaveId` - make internal (ticket)
- `SaveFileDefinition.EncryptFile` - remove
- `FileExtension` obsolete values (None, xml, bak, tmp) - remove
- `CreateAssetMenu("Utility/SaveSystemConfigSO")` - remove (Tools menu makes the config)
- `Runtime/SaveSystemConfigSO.asset` - remove (stray)
