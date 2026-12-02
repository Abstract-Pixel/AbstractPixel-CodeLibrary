# React to loads and saves <!-- level 2 -->

<!-- layout new -->

`SaveEventBus` tells scripts when data has loaded or saved.
A [load event](../api/SaveEventBus.md#load-event) is sticky: a script that subscribes after it already happened is called right away.

## Hear one save file load

**A typed load listener**

```cs
SaveEventBus.AddLoadListener<GameSaveFiles.Ghosts>(ShowGhosts);
SaveEventBus.RemoveLoadListener<GameSaveFiles.Ghosts>(ShowGhosts);
```

`AddLoadListener<TFile>` calls `handler` every time that [save file](term:save-file)'s load event fires: once per scene for a Scene file, otherwise once.
A Scene file raises its load event one frame after that scene's scripts start.

## Hear everything load

**Every file, and the whole game profile**

```cs
SaveEventBus.OnLoadAllCompleted += Refresh;
SaveEventBus.OnGameProfileOpened += profile => { };
```

`OnLoadAllCompleted` runs each time a [game profile](../api/GameProfile.md#game-profile) opens, once global data and that [game profile](term:game-profile) are fully restored.

## Hear saves and failures

**SaveEventBus: the save side**

```cs
SaveEventBus.OnSaveCompleted += file => { };
SaveEventBus.OnSaveFailed += (file, reason) => ShowError(reason);
```

`OnSaveCompleted` means the file is on disk.
A write that fails raises `OnSaveFailed` with a reason instead, so a "Saved" message never shows for a lost save.
`SaveAll` fires `OnSaveCompleted` only for the files it really wrote.

> [!WARNING]
> **If one handler throws, the others still run.** The save system catches the exception, logs which handler and event, and keeps calling the rest.

<details><summary>If it goes wrong</summary>

- **"Saved" shows, but the file didn't change.** A failed write can't raise `OnSaveCompleted`; it raises `OnSaveFailed` instead. Listen for that too.
- **A load listener never fires.** Check the save file class matches exactly, including a Scene file's scene. See [Choose where data goes](save-files.md).

</details>
