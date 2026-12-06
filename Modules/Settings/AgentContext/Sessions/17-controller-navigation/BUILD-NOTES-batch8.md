# Batch 8 notes (ticket 17 fix batch)

Done, each with its check:
- B1 AutoSelectUIOnEnable keeps a selection only inside its own screen (root canvas); else first item. 4 tests (AutoSelectScreenTests). Also: a panel that opens behind a tab button the player just moved to no longer clears or steals the selection (found in the Lab Play walk: Right on Audio/Display/Gameplay tab buttons left nothing selected).
- B2 Fix navigation on a prefab file uses LoadPrefabContents / SaveAsPrefabAsset / UnloadPrefabContents. Log says Undo does not cover prefab files. 2 tests. NOT clicked by hand on a real prefab (only the tests).
- B3 card 3 skips destroyed prefab entries.
- A2-1 menu makes default Previous/Next tab actions (gamepad shoulders + keys 1/2) when none set; a game's own actions win. 3 tests. Lab Play: RightShoulder switched Display to Graphics with nothing wired.
- A2-2 Down from Back goes to the shown tab's button on every tab, never switches tab (Lab Play: Graphics, Display, Controls).
- A2-3 Left/Right on tab buttons stays on the tab bar and wraps tab buttons only (Lab Play: Display>Graphics>Audio>Gameplay>Controls>Display, Left back to Controls).
- A2-5 card 3 names the menu by its root. B4 README line added.
- Settings tests allowlist: Unity.InputSystem added for the Settings tests assembly (needed for the shoulder-default test).

Checks: Lab (Unity 7) compile clean, Core 23/23, Settings 173/173, lint 0 errors.
Not done: clip not re-recorded; Rally unchanged.
