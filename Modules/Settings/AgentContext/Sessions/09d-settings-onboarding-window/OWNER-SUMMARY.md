# 09d owner summary: Settings setup in its own window

## The short story
Settings setup now has its own window, "Set Up Settings", under Tools > External Project Tools > Settings. It looks and
moves like the Save System and game management windows. The Settings Page still edits Settings. When there is no Registry
yet, it shows one "Open Settings setup" button that opens the window. Both setup orders (Settings first, or game management
first) still give you one Settings copy. Checker B passed the ticket.

## What you can do now
- Tools > External Project Tools > Settings > Set Up Settings: six pages (folder, Registry and Game Copy, Ultra quality
  level, the menu and Fill Rows, where the menu goes, and "All set").
- Settings Page with no Registry: "Open Settings setup" opens the window.
- Settings Page with a Registry: edit as before, plus "Run Settings setup again".
- If game management is set up first, the window says Settings is already set up and copies nothing new.

## Surprises
- The default folder is `Assets/Settings`. In Unity's URP template that folder already holds the render pipeline assets,
  so the Settings files sit next to them.
- The Ultra page adds Ultra as soon as it is shown. There is no button.
- A second Fill Rows press adds nothing and says so.
- The window opens by itself on first import, once per session while there is no Game Copy (same rule as Save and game
  management).
- Game management's own copy starts with empty tabs. The window's page 4 fills them.

## Owner items
1. Lab Editor: a "Scene(s) Have Been Modified: Settings Lab" box is open. It holds unsaved scene edits that are yours. Press
   Save (or decide) yourself; the checkers did not touch it. The Lab was not compiled or tested by 09d for this reason.
2. Watch the clip: `videos/09d-settings-setup-clean-to-play.mp4` (480p, 35 seconds). It was recorded before two small
   fixes: the side rail text and the last page text. The clip shows the old text. Re-record it if you want the current look.
3. Windows Security (PickerHost) window: it is still on the desktop from checking. Please close it if it is not needed.

## Still open for you
- "All set" still lists the Pause key step after setup filled it in (ticket 13).
- Whether "All set" still says no menu needs work while copied Settings tabs are empty until Fill Rows (ticket 13 confirms).
- Main Menu and Pause still open with nothing selected for a keyboard player (ticket 17).
- Details: HANDOFF.md, "Not done / not verified".
