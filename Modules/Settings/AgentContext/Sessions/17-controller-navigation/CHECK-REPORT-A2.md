# 17 checker A2: real-input walk in the Lab (rows 1 to 3)

VERDICT: PASS for keyboard, gamepad, sliders, dropdowns, Back, scroll bar and Row background, driven with virtual input. NOT DONE as asked: real OS keys and real mouse (see "Input used"). Two open questions are listed under Found.

## Input used (read this first)
- Setup: Lab Editor (Unity 7000.0.0a16). The Lab's Settings menu has no Rows, so I made a scratch copy of the scene (`Assets/Checker17A`, since deleted) and ran Fill Rows on every tab (27 Rows: Display 7, Graphics 9, Audio 5, Gameplay 6, Controls 0). The Lab scene on disk is unchanged.
- Real OS keys: sent with a guarded helper that refuses unless the Lab's Unity window is in front. Unity was in front and `Application.isFocused` was true, but no key ever changed the selection. Real mouse moves also never reached the game (the game's mouse position did not change); one real click did arrive. No Windows Security window was open.
- So everything below used virtual input as allowed: Input System keyboard and a virtual gamepad (`Drive-used.cs.txt` in `A2-logs/`), and synthetic UI pointer events (pointer enter, down, up, click on the Row objects) for the mouse. These reach the same handlers a real mouse reaches, but they are not OS mouse input. Treat the mouse part as LOOK plus synthetic, not as a real-mouse PASS.
- My driver first sent pad events to a real DualSense device that is plugged in as `Gamepad.all[0]`; nothing moved. I made it use its own virtual pad. This only affects my test driver.
- A mistake of mine: one real click at screen (480,150) landed in the user's Zen Browser (a YouTube tab), because I had guessed where the Game view was. I then added a check so no mouse action happens unless the window under the cursor is the Lab's Unity Editor. Nothing else was clicked outside Unity.

## Rows
| # | Part | Result | Evidence |
|---|---|---|---|
| 1 | Keyboard reaches every Row on every tab | PASS. Display: first Row selected on open, then Screen Resolution, Screen Mode, Monitor Output, Frame Rate, VSync, Field Of View, Brightness, Reset to Defaults, Back, then the tab bar. Graphics: Preset, Lighting, Shadow, Texture, Render Scale, Hardware AA, Terrain, Motion Blur, Reset, Back. Software Anti Aliasing is greyed out in the Lab, so it is correctly skipped. Audio: Master, Ambience, Music, SFX, UI, Reset, Back. Gameplay (6 Rows) and Controls (empty): see Not covered | `A2-logs/display-keys.txt`, `pad-graphics-audio.txt` |
| 1 | Back stays in line | PASS. Left and Right pressed on Back leave the selection on Back (keys and D-pad) | `A2-logs/graphics-long-scroll.txt` |
| 1 | Scroll bar follows the selection | PASS on a long tab. Graphics with 5 extra Rows copied in: the bar position goes 1.00, 0.50, 0.00 as Down walks to Reset. The handle also moves in the clip. Not logged: the bar moving back up | `A2-logs/clip-run.txt`, clip |
| 2 | Virtual gamepad: D-pad and stick | PASS. D-pad walks Rows the same as keys; stick right changes a slider | `A2-logs/pad-graphics-audio.txt`, `sliders.txt` |
| 2 | Shoulder tabs select the first Row | PASS with a probe, see Found 1. Next shoulder: Display to Graphics (first Row Graphics Preset), then Audio (first Row Master Volume). Previous shoulder goes back | `A2-logs/shoulders.txt` |
| 3 | Sliders | PASS. Right and Left (keys), D-pad and stick change Field Of View in steps of 8 (70, 78, 86, 94, 102, 110, 118, 120 at the end) and stay on the slider | `A2-logs/sliders.txt` |
| 3 | Dropdowns | PASS. Gamepad South opens the Screen Resolution list and moves the selection into it; East closes only the list and the selection is back on the dropdown inside the menu; a second East does nothing | `A2-logs/mouse-hover-press-dropdown.txt` |
| 4 | Row background | Alpha numbers: normal 0.04, selected 0.14, hover 0.14, pressed 0.14. Same alpha for the three, so a pressed Row is not lighter than a hovered one by alpha. Colour tint of the dropdown does change when selected. Mouse parts are synthetic | `stills/A2-row-hover.png`, `A2-row-pressed.png`, `A2-graphics-selected.png` |
| 5 | Look in prefabs | PASS. With a copy of the menu saved as a prefab in Assets, the button lists it as a second green line. The Lab's own Assets have no menu prefab (the library's is in the package), so the first press showed nothing new | `stills/A2-look-in-prefabs.png` |
| 6 | Clip | DONE. 20 seconds, 640x360. Mouse hover on three Rows, click on Screen Mode (list opens), East closes it, click on the Graphics tab, then keys down and up the long Graphics tab with the bar moving, then the shoulder to Audio and four Downs. I checked 16 frames spread over it first; no broken UI | `stills/clip-A2-menu-walk.mp4` |

## Found
1. Shoulder tabs do not work in the library menu as shipped. `BaseSettingsMenu.prefab` has `previousTabControllerAction` and `nextTabControllerAction` empty (fileID 0). The Lab's `InputSystem_Actions` has Previous and Next only on D-pad left/right and keys 1 and 2. Rally assigns its own actions. Question for the owner: should Create Settings add shoulder actions? I tested the tab code by wiring actions on the shoulders at run time; it works.
2. Down from Back is not the same on every tab. On Display it goes to the tab bar. On Graphics and Audio it jumps to the first Row of Display and the shown tab changes to Display. Looks like a bug, not confirmed in Rally.
3. Left from the Display tab button goes to the Controls tab (empty tab, shows nothing). Right from the Controls tab button goes to Display's first Row, not the Display tab button. May be by design; worth a look.
4. After a stick press, the next key about half a second later did not move the selection once (input repeat delay). Not repeated.
5. In the card 3 list the line names the menu by its Tab Controller object ("TabButtons"), not by the menu's root. A root name (like "BaseSettingsMenu") would read better. Small polish.

## Not covered
- Gameplay tab Rows and the Controls tab were not walked with keys in the Lab. Shoulder wrap at both ends (Controls to Display, Display to Controls) not run in the Lab; Rally Play checked the ends in batch 6.
- Real OS keyboard and mouse: not possible here (see Input used).
- Row background pressed look with a real mouse button.

## State left
Lab Editor: scene `Settings Lab` open, saved state, Play stopped, Game view not maximized, scratch scene and prefab deleted. `ProjectSettings/QualitySettings.asset` and `ProjectSettings.asset` show as modified in the Lab; they were already modified when this session began.
