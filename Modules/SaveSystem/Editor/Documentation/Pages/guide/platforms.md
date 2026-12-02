# Platforms <!-- level 0 -->

<!-- layout new -->

Where save files live and what each platform needs. By the end of this page you know that saving works the same on PC, Steam Deck and Web, and where to look when it does not.

## Where files are written <!-- level 0 -->

| Where the game runs | Folder |
|---|---|
| A build on PC or Steam Deck | `SaveFiles/` inside Unity's `persistentDataPath` (the player's own user data folder). |
| The Unity Editor | `DebugSaveFiles/` next to the project's `Assets` folder, so test saves never mix with a real player's. |

Tools > External Project Tools > Save System > Open Release Folder and Open Debug Folder show both.

## PC and Steam Deck <!-- level 0 -->

Nothing to set up. A save is written to a temporary file first and swapped in when complete, so a crash in the middle of a write never destroys the old save. Every file also has a backup.

Steam Cloud: the save folder is under `persistentDataPath`. Add that folder to the game's Steam Cloud rules if you want saves to follow the player.

## Web <!-- level 1 -->

Saving and loading work in the browser. Web builds run on one thread, so the save system waits for the file swap with short retries instead of blocking. Players of a web game may lose saves if they clear the browser's site data.

## Consoles <!-- level 3 -->

No console code ships. The storage is an adapter (`IDataStorageService`), so a console storage can be added later without changing your game code.

Next: [Save file format](file-format.md).
