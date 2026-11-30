# Stage 2 bug list (checker)

## B1. Two Settings menus show at once in the main menu (BIG, Rally data, owner decision, not built)
- What the player sees: the main menu Settings page is drawn twice, one copy slightly offset behind the other (ghosted text, doubled drop-downs). Rally Shift (old system) showed one. The owner also found it by hand. Evidence: `c-evidence/main_menu_settings_doubled.png`; the parity snapshot lists `Settings:SettingsMenu` twice in `parity_menu` and `parity_pause_quit`.
- Cause: Session 4 merged the old StartSettings and PauseSettings states into one `Settings` state. Rally still has two `StateMenuReactor`s on it: one in `MainMenu.unity` (content object 1452525040) and one in `GameManagment.prefab` (the pause settings menu in ManagerBootScene, content 2091679438575577). When Settings is on, both menus open. In a level only the manager one exists, so pause settings look right.
- Fix (Rally data, owner): keep one Settings menu. Either delete the main menu reactor and let the manager menu serve both, or give each reactor its own state. Not changed here.
- Library idea (optional): the Problems page could warn when two reactors on one state show a menu with the same name.

## B2. Watchdog warning at the main menu in a player (Rally data, owner, small)
- `PlayerInputProvider.Awake` (ManagerBootScene) calls `Player.Enable()`, which turns on all 8 Player actions after the Start state turned the map off. `PlayerInputFollowsStates` only reacts to later state changes. Fix: let `PlayerInputFollowsStates` sync once in `OnEnable`, or drop the Awake enable. Old Rally had the same maps; the new watchdog only shows it. The earlier guess (RallyPauseRequest) is wrong: it would enable 1 of 8 actions, I saw 8 of 8.

## B3. "PlayState asked for PlayStateSO, not in the state catalog" in a player (Rally data, owner, likely, not proven)
- Level scenes are Addressables, the state assets are not, so the level bundle probably holds its own copy. Make the state assets and the catalog Addressable in one shared group, or run Analyze, Check Duplicate Bundle Dependencies.

## B4. HUD toggle on `Container` does nothing (Rally data, known)
- Old Rally hid the whole HUD for good after the first pause (a bug). The library now warns instead. Put the HUD toggle on a child object.

## For the owner, not bugs
- Rally library clone `rally-save-v1` (6c79128) does not hold fix 8573468. Without it, Start cannot open Pause if Start is also a Leave key of Pause and no requester is used.
- No library commit has stage 1 code and save v1; Rally needs save v2 code or a v1 branch.
