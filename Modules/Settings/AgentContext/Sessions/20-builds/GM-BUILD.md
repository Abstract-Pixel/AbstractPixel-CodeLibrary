# GM-BUILD: Settings in a release player (GmStrangerTest, Unity 6.7)

Library: Lab main 23d6d4be. Build: release (Development Build OFF), Windows x64, `Builds/Release/GmStrangerTest.exe`. Compile: 0 errors. Build: Succeeded, 0 errors.

## What I had to do first
- The project's Settings screen was only the game-management one (title and Back). The library menu (`Assets/GameSettings/Settings Menu.prefab`) was in no scene. I swapped it into `RollABall` the way the "Moving the menu to game management" page says: State Menu Reactor and Back Requester for the Settings state, Back button to `BackRequester.Back`. Not committed (Gm project is not part of this commit).

## Result
| Check | Result | Still |
|---|---|---|
| Settings from the start menu (real mouse) | PASS | gm-02 |
| Every tab opens: Display, Graphics, Audio, Gameplay, Controls | PASS | gm-02, gm-03-tab-* |
| Rows show visible labels | PASS: every row on every tab has its label. The last stranger's "no labels" did not reproduce in a release player. Not a library bug here. | gm-02, gm-03 |
| Change brightness (0% to 1%), master volume (98% to 33%), resolution (1920x1080 to 1600x900), preset (Medium to High; rows follow) | PASS | gm-04 to gm-08 |
| Quit, relaunch: values kept | PASS: brightness 1%, volume 33%, 1600x900, High and its rows | gm-10 to gm-12 |
| Settings from the pause menu | NOT VERIFIED: Esc sent by the OS did not pause the player (twice). The Controls tab says "Your rebinding controls go here." | gm-09 |
| Player.log errors | None. Two lines: "Failed to change display to ExclusiveFullscreen, reverting to FullscreenWindow" (the default Screen Mode) and URP stripped Depth of Field / Panini shader notes. | Player-run1.log |

## Things I saw (not fixed, no library change)
- The Graphics Preset caption reads "Meduim" while the list reads "Medium": the spelling is in this Registry's preset data (copied from Rally), not in code.
- Gameplay tab shows two "Horizontal Sensitivity" and two "Vertical Sensitivity" rows with no way to tell them apart; the two Invert toggles render as tall white boxes.
- Volume slider handles do not sit at the percent shown (100% at the middle). Looks like a volume curve; not checked.
- First click on a button in the player often did nothing; a second click worked (OS mouse). The player is not at fault as far as I can tell.
- Stills are a copy of the player window rectangle (CopyFromScreen), so they can include desktop toasts.

## Not checked
- Real gamepad. Resolution change shown on screen (window stays 1920x1080 borderless; only the stored value and dropdown were checked).
