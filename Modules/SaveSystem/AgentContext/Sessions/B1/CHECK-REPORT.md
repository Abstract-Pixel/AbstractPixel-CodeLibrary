# B1 check report (checker, 2026-12-02)

## Row 4: why the main menu never shows (cause found: the owner's uncommitted RallyGameStateCatalog.asset)
Read only, the catalog was never changed. Fresh save (real save moved aside, then restored, hashes match).
1. Play from MainMenu. MainMenu.unity asks for StartStateSO. Journal at 1.25 s: "Entered StartStateSO by StartState".
2. Same frame, the GameManagment.prefab scene-start requester (unchanged by B1 except a default `fireOnEverySceneChange: 0` field) asks for PlayStateSO.
3. GameStateMachine.RunEnter (library GameStateMachine.cs:281) refuses a new main state only if the open one ranks higher in the catalog.
   - Committed catalog order: Start, GameOver, Settings, GameWin, Pause, Play. Start ranks highest, so Play waits. Menu shows.
   - Owner's working copy: Pause, GameOver, GameWin, Play, Start (Settings removed). Play now ranks above Start, so Play closes Start.
4. Journal: "Left StartStateSO by PlayState", "Entered PlayStateSO". Stack = [PlayStateSO]. MainMenuRoot inactive.
Also: MainMenu.unity still points at SettingsStateSO (9ef073a3...) 4 times, which the owner's catalog removed, so the Settings button will be refused as "not in catalog".
B1's code is not the cause: none of B1's changed files take part in steps 1 to 4.

### Owner steps (walk sheet)
1. Open RallyGameStateCatalog in Rally. Put StartStateSO back above PlayStateSO (top, as committed), and add SettingsStateSO back if the menu still uses it.
2. Move the real save aside (LocalLow/Abstract Pixel Studios/RallyShift/SaveFiles), Play from MainMenu.
3. Finish a level, change a setting, rebind a key, unlock an achievement locally (keyboard, then gamepad). Stop, Play again: all restored. Play a second time.
4. Put the real save back.

## Rows
1, 2, 3, 6 PASS. 5 PASS with 10 KNOWN balancing failures (RunTimeRulesTests). 4 OWNER (above).

## Review (part B)
- AgentScripts/B1UpdateSaveFileClasses.cs: one-off helper committed in 788824fb4; can be deleted later (not a bug).
- DevBuildFinishEvent reads `configs[0]` from FindObjectsOfTypeAll: fine with one config; noted.
- No unsubscribed events or null paths found in the changed scripts.

## Found and fixed: none. Still open: none (row 4 waits on the owner's catalog).
Real save: backup LocalLow/.../SaveFiles.checker-backup-20261202-002930 (+ .hashes); my fresh Play files kept at SaveFiles.checker-fresh-20261202-002930.

VERDICT: PASS (row 4 OWNER)
