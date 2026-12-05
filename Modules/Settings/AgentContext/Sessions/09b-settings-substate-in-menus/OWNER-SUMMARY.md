# 09b owner summary: Settings inside the Main Menu and Pause

## The short story
Settings now opens as a layer over the Main Menu or over the Pause menu, and closes back to the menu you came from.
You can go in and out with the keyboard, the mouse, or a controller. When a menu is covered by Settings, its selected
button is remembered and selected again when Settings closes. Game management's setup builds this Settings menu through
Settings' own Create Settings, so it copies nothing. Checker B passed the ticket.

## What you can do now
- Main Menu > Settings > Back (or Esc, or controller B): you return to the Main Menu with the Settings button selected.
- Pause > Settings > Back (or Esc, or controller B): you return to Pause, and Pause stays active underneath.
- Game management's onboarding with "include a Settings screen" wires both menus for you.
- A menu you made yourself ("Use my own") gets a Back Requester. Point its Back button's On Click at Back Requester >
  Back once, and Back works.

## Surprises
- Every covered menu now remembers its selected button, not only Settings. Before this, a keyboard player started with no
  selection on those menus.
- Pressing pause while already inside Settings over the Main Menu does nothing and writes a line to the journal.
- Adding a Pause action no longer fails when the project uses project-wide input actions (an old bug, fixed on this path).
- With a keyboard, Settings still opens with nothing selected; the first arrow press selects the first tab. With a
  controller, the first row is selected. This is the same rule the Settings module uses, and it is ticket 17's to decide.

## Owner items
1. Watch the clip: `videos/09b-settings-in-and-out-keys.mp4` (480p, 29 seconds). It shows keys only. The controller path
   was checked in the logs, not on the clip.
2. Decide whether a keyboard player should land on the first row when Settings opens. It is ticket 17's question.
3. The Windows Security (PickerHost) window has been open on the desktop since checking began. Please close it if it is
   not needed. Checkers did not touch it.

## Still open for you
- "All set" on game management's page still lists the Pause key step even after setup filled it in (ticket 13).
- "All set" says no menu needs work while the copied Settings tabs are empty until Fill Rows (ticket 13; 09d decides).
- Main Menu and Pause still open with nothing selected for a keyboard player (ticket 17).
- Details: HANDOFF.md, "Not done / not verified".
