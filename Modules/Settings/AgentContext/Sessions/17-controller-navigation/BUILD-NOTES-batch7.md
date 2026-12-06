# 17 batch 7: row 6, Settings Page card 3 and Fix navigation

## What you can do now
- Open Project Settings > Abstract Pixel > Settings. Card 3 lists every Settings menu (a `TabController`) in the open scenes.
- A menu with `AutoSpatialNavigation` gets a green line. A menu without it, or with only the retired `AutoVerticalNavigation`, gets a warning box with **Fix navigation** and **Show**.
- **Fix navigation** adds `AutoSpatialNavigation` on the menu object with Undo, marks the scene or prefab changed, and never removes anything.
- **Show** selects the menu and pings it.
- **Look in prefabs** loads every prefab under Assets once and lists the menus in them (it can take a moment in a big project, so it runs only on a click).

## How it works
- `Editor/SettingsPage/Menus/MenuNavigationCheck.cs` reads a menu's navigation (own object, parents, children) and adds the missing script.
- `SettingsMenuFinder.cs` finds the menus. `MenusCard.cs` draws the card. `LaterCards.cs` no longer holds card 3.
- The scene search uses the `UNITY_6000_7_OR_NEWER` guard for `FindObjectsByType`, because Unity 7 marks the sort-mode version obsolete.

## Checks
- TEST: 7 new EditMode tests (`MenuNavigationCheckTests`): no script, spatial on a parent, spatial on a child, older script only, Fix keeps the older script, Fix twice adds one, Fix undone. Settings EditMode 168/168 in the Lab (Unity 7). Compile clean. Lint 0 errors.
- Unity 6.7 (GmStrangerTest, clone synced to 076a48a1): compile clean, Settings EditMode 168/168. The clone's old uncommitted churn (672 meta/asset/image paths) is in `git stash` there: "pre-sync batch7 2026-12-06".
- LOOK (Lab Editor window, real window pixels): `stills/card3-wide.png`, `card3-narrow.png` (page forced to 520 wide), `card3-after-fix.png`. I looked at all three: boxes wrap, buttons stay inside, green lines read well.
- PLAY (real page, pressed through the page's own buttons): Show selected the menu; Fix added `AutoSpatialNavigation`; Undo removed it again.
- Test menus I made for the stills were removed; the scene was not saved (Don't Save on the scene prompt).

## Not done or not checked
- Prefab scan ("Look in prefabs") was not pressed in a still; it uses the same code path as the scene menus.
- I pressed the buttons by sending a keyboard-submit event to them, not a mouse click.
