# 08a bug list

All four are small (one file each). Checker A found them at its wrap point and did not fix them, to leave room for the hand-over.

## B1 Card 1 has no save system line - FIXED (checker B, fe5532c0)
- Where: `Editor/SettingsPage/SetupCard.cs` (after the status lines).
- Steps: Rally, Project Settings > Abstract Pixel > Settings, card 1.
- Expected (approved-760.png, SETTINGS-PAGE-STYLE "Page order" 1): a second green line "Saved with the save system (v2)."
- Actual: only "Settings start by themselves (the Registry is in Preloaded Assets)."
- Note: Settings saves only through save system v2 (`SettingsSaveAdapter`), so the line is a fixed fact when a Registry exists.
- Rerun: row 1 (one still at 760).

## B2 At 480 px the "Needs in a scene" column vanishes - FIXED (checker B, fe5532c0)
- Where: `Editor/SettingsPage/SettingsPage.uss`, `.settings-col-needs` has `min-width: 0` while name, kind and Default keep their widths.
- Steps: Project Settings window 700 px wide (page 480).
- Expected (GM UI-STYLE "Long names" rule 1): no column pushed off; text cut with "…" and a tooltip.
- Actual: the column shrinks to a stray "." in the header and every row (stills/checker-a/rally-480.png).
- Rerun: row 1 at 480, row 3.

## B3 At 480 px the tab counts are cut and have no tooltip - FIXED (checker B, fe5532c0)
- Where: `Editor/SettingsPage/List/CategoryTabBar.cs` (no `tab.tooltip`); the squeeze itself is the joined bar at 480.
- Expected: counts readable ("Graphics (9)") or, when cut, the full text on hover (GM rule 2).
- Actual: "Graphic…", "Display …", "Gamepl…", "Control…", no tooltip (rally-480.png).
- Fix: tooltip = tab text (one line). Whether the bar should also shrink padding or wrap at 480 is a look choice: keep it one bar unless the owner says otherwise.
- Rerun: row 2 at 480.

## B4 Default column stays narrow at wide widths - FIXED (checker B, fe5532c0)
- Where: `SettingsPage.uss`, `.settings-col-default { width: 70px }`.
- Actual: at 1200 "1920 × 1…" and "Exclusiv…" are cut while "Needs in a scene" has hundreds of free pixels (rally-1200.png).
- Expected (GM UI-STYLE long names, table widths): a value column as wide as its longest content before the wide column grows.
- Rerun: row 1 at 760 and 1200.

## Found and fixed by checker B
- B5 Tab and "All" counts included a missing Setting (class deleted, loads as null) that has no row. Fixed in `SettingsSearch.cs`, test `MissingSettingNotCounted` (failed first). fe5532c0.
- B6 `.settings-tab:last-child` gave "Unknown pseudo class" on every import and did nothing (UI Toolkit has no `:last-child`). Now a `settings-tab-last` class set in `CategoryTabBar.cs`. fe5532c0.
- B7 A drag, tick or Undo did not redraw the page while Unity was not the active app: `EditorApplication.delayCall` never runs then (proven with a one-line probe in Rally). The page now redraws through its own UI Toolkit scheduler, which does run. Rally replay: every step redrew within 1 s with Unity in the background. 0295d36c.
All FIXED. No open bug.
