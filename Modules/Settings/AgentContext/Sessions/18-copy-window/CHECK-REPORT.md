# Ticket 18 check report (checker)

## Main question: menu or tool?
**The tool.** Same left-stick walk (InputSystem virtual gamepad, 8 presses down, 3 up, exact frames) in one scene,
library menu first, copied menu second: identical, every press moved the selection, same order
(Resolution > Screen Mode > Display Output > Frame Rate > VSync > Slider > Reset > Back; then back up).
One EventSystem. The copy has `AutoSpatialNavigation` like the library menu. Earlier failures came from
sending one CLI command per press: the Editor only ticks between commands, so selection lagged. Keyboard presses
through a virtual keyboard were flaky on BOTH menus (library menu too), so that is the harness, not the copy.
Tools: `check-tools/*.cs.txt` (rename to .cs inside a Lab project to run).

## Must-haves in Play
| Item | Result | Evidence |
|---|---|---|
| One-menu warning | PASS. Fixed: it named both menus `TabButtons`; now names the menu roots (`MenuCopyInstance` and `BaseSettingsMenu`) | `TabController.cs` MenuName; console |
| Mouse/Controller headers | PASS, nothing to build: Fill Rows already adds them (`[Header Mouse]`, `[Header Controller]`). They are on the Gameplay tab (sensitivity), not Controls (Controls holds the rebinding panel only) | stills/check-copy-gameplay-tab.png |
| Row padding / spacing | PASS, even on Display tab | stills/check-copy-display-tab.png |
| Navigation | PASS (above) | |
| Nothing points at library assets | **By design NOT met**: a plain menu copy still points its four Row slots at the library Row prefabs (BaseUi*Setting.prefab) until "Copy a Row type" is used. DefaultFont is from the ugui package, fine. No library script GUIDs other than normal component references | dependency list |
| Registry right-click | DONE: `Assets/Settings/Make a copy of this Registry` (`Editor/Copy/Window/RegistryCopyMenuItem.cs`, 25 lines). Opens the window with the Preloaded Assets sentence | stills/check-registry-copy-window.png |

## Other findings
- Copy window for Registry works from the new entry (menu ok=True). Setting window still: builder's copy-window-setting.png.
- Lab scene was not saved with my test objects; scratch folder `Assets/_Check18` deleted.
- Not run: the full Settings test suite after my small `TabController` change (message text only); compile 0 errors in 7000.0.0a16. 6.7 not rebuilt.
- Lint: `lint_gm.sh --since 5f32b6b3 --module Settings`: first run 1 error (Copy folder had 9 scripts); moved my file to `Copy/Window`; second run 0 errors, 0 warnings.

## Readability: PASS
New code: one 25-line file with a summary comment and plain names; one 10-line helper with a why-comment.

## Stills
check-copy-display-tab, check-copy-gameplay-tab, check-copy-controls-tab, check-both-menus-on, check-registry-copy-window (in stills/). Controls tab is correctly just the rebinding placeholder.
