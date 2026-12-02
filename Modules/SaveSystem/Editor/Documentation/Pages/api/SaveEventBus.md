# SaveEventBus <!-- level 2 -->

<!-- layout new -->

A static class. Raises load events and save events.

<!-- type-header AbstractPixel.SaveSystem.SaveEventBus -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SaveEventBus.cs" "Select the script" -->

Part of [Events](../guide/events.md).

## In code

Add a typed load listener for one save file, or subscribe to an event directly for all of them.

Listening for a save file's load event:

```cs
SaveEventBus.AddLoadListener<GameSaveFiles.Ghosts>(ShowGhosts);

void ShowGhosts()
{
    // Runs once this file's data has restored, and right away if it already has.
}
```

See [React to loads and saves](../guide/events.md) for `OnSaveFailed` and the whole-save events.

### Load event

A **load event** fires when saved data is ready: one save file restored, or everything restored.
Load events and `OnGameProfileOpened` are sticky. A script that subscribes after the event already happened is called right away.
A Scene save file raises its load event once per scene, one frame after that scene's scripts start.

### Typed load listener

A **typed load listener** is a load event handler for one save file class.

`AddLoadListener<TFile>(handler)` calls `handler` every time `TFile`'s load event fires.
It is sticky like every load event: subscribing after the file already loaded calls `handler` right away.

`RemoveLoadListener<TFile>(handler)` stops `handler` from hearing about `TFile`'s load event.

## Save and load events

- `OnLoadAllCompleted`: Global data and the open game profile are restored. Sticky. Raised each time a [game profile](../api/GameProfile.md#game-profile) opens.
- `OnGameProfileOpened`: A game profile opened. Sticky. Subscribing while one is already open calls the handler right away.
- `OnSaveSystemStarted`: The save system started and read the Global save files. Not sticky. No game profile is open yet.
  Use it to import a game's save files from an older layout, once, before anything restores.
  It is kept when the save system restarts, so subscribe from `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]`.
- `OnSaveCompleted`: One save file was written. `Save<TFile>()` raises it for that file. `SaveAll` raises it once per file it wrote.
- `OnSaveFailed`: A save file could not be written. It gives the save file class and a reason to show the player. The previous good save on disk is untouched.

## If it goes wrong

<details><summary>Show fixes</summary>

- **A handler never runs.** Check it subscribed to the right save file class with `AddLoadListener<TFile>`, not a different one.
- **An error names a handler and "threw".** That handler threw an exception. The save system logs it and keeps calling the other handlers. Fix the one named in the message.

</details>

See also: [React to loads and saves](../guide/events.md), `SaveActions`, `ISaveFile`.

<!-- members AbstractPixel.SaveSystem.SaveEventBus -->
