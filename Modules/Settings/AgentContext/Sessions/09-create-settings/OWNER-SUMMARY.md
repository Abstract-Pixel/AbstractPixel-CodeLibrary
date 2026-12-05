# 09 owner summary: Create Settings

## The short story
Create Settings now makes a working Settings menu in a game that has none: a Settings Menu prefab, its Registry, and the
rows, all in one folder. If a Settings menu already exists anywhere in the project, it finds it and copies nothing.
Game management's setup uses the same menu, so there is only ever one. The menu fits a 1280x800 screen under any Canvas,
and its long tabs scroll. Checker B4 passed the ticket. Keyboard tab switching (B5) is not fixed here; it moved to ticket 17.

## What you can do now
- In a game, open Project Settings > Abstract Pixel > Settings and press Create Settings. Pick a folder. You get a Game Copy
  of the menu, its Registry and four rows.
- Press "Fill Rows" on each tab, or use "Fill Rows on every tab" on card 5 ("Your own look"). Card 5's Settings Menu field
  shows the Game Copy's menu and accepts another menu you drag in.
- Add a Setting in code, then Fill Rows: its row appears on the right tab. Int sliders step in whole numbers.
- Delete a Setting's class: the page shows "Missing script" with Remove. Remove works with Undo (Ctrl+Z).
- Game management's setup: on the Settings card, pick "Use your existing Settings menu" to use the one already in the
  project, or "Use my own" to pick a prefab. It copies nothing either way.
- A Create Settings press on a project that already has a menu says so and copies nothing. It still adds Ultra if it is
  missing.

## Surprises
- Create Settings and game management's setup reuse a Game Copy from any folder in Assets, not only the one you picked.
- Game management's setup never adds Ultra; Create Settings does (the Ultra quality level and its tier).
- The library's Settings menu had Rally's own rows and was broken in a fresh project (4 import errors). It is repaired and
  its tabs start empty. Four unused old prefabs are deleted.
- The menu now scrolls: a scroll bar appears on a long tab and hides when the tab fits. Selecting a row scrolls it into view.
- Upscaler and FPS Counter rows showed the placeholder text "Screen Space Ambient Occlusion" in every game made with the
  template. They have their names now. A Game Copy made before the fix keeps the old names; make a new copy to get them.
- Old Game Copies do not update when the library changes. They are copies, not variants.
- A nested list fix in Core changes how `AutoSpatialNavigation` moves through a list inside a list. Check Rally's menus
  if they use that combination.
- Dragging the menu prefab to the scene root and then under a Canvas gives it zero size. Drop it straight onto the Canvas.

## Owner items
1. Keyboard tab switching (B5) is not fixed. Keyboard arrows cannot get into a menu's list, and moving to another tab
   switches back to Display. Ticket 17 owns it.
2. Optional: in GmStrangerTest, open `Assets/CheckerScripts/IntCheck.unity` if it is still there, Play, and drag the
   Difficulty slider with your own mouse. Expect whole numbers 1 to 10. Checks used Input System events for this.
3. Windows Security (PickerHost) window: it has been open on the desktop since checker A's first session. Please look at
   it and close it if it is not needed. Checkers did not touch it.
4. Watch the clip: `videos/create_settings_menu_display_tab_keyboard_and_wheel.mp4` (640x400, 44 seconds, 117 KB). It shows
   the Display tab walked with arrow keys and the mouse wheel. The copied Graphics rows are not in it.

## Still open for you
- Findings not fixed yet (small): game management's "All set" page says no menu needs work, but the new menu's tabs are
  empty until Fill Rows. Create Settings' "already set up" dialog does not name Fill Rows. The "Use my own" path shows a
  "Nothing new is copied" line when it should not. Escape does nothing in a "Use my own" menu until its Back Action is set.
  Details in HANDOFF.md, "Not done / not verified".
- Copy the menu and Copy a Row type are greyed out. Ticket 18 owns them.
- The library's 09 notes, prompts and metas are not committed; this hand-off commits only its own files.
