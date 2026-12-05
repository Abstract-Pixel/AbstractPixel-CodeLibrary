# 09c owner summary: an empty Controls tab, ready for rebinding UI

## The short story
The Settings menu has a Controls tab after Gameplay. It is empty on purpose: a named spot, "Controls Content - put your
rebinding UI here", holds a one-line placeholder that you can delete. Create Settings and Game Copy include the tab. Fill
Rows leaves it empty. Keyboard and controller reach it, and the selection stays on the tab button. Checker A passed all seven rows.

## What you can do now
- Open Settings: the tabs are Display, Graphics, Audio, Gameplay, Controls.
- Drop your rebinding UI under "Controls Content" in the Settings menu prefab, then delete the placeholder line.
- Create Settings and Game Copy give you the tab already. Fill Rows does not add anything to it.

## Surprises
- The Controls tab has no Reset To Defaults button, because there is nothing to reset yet.
- An existing game copy does not get the Controls tab. Create Settings reuses the copy it finds. Add the tab by hand, or
  remake the copy.
- On a gamepad, pressing Right on the Back button while on the empty Controls tab jumps to the Audio tab. Ticket 17 handles it.
- On the keyboard, Right or Down from a tab button can return to Display. This is an old bug (B5) that ticket 17 fixes.
  Controls behaves like Graphics here.

## Owner items
1. Watch the clip: `videos/09c-controls-tab-and-back.mp4` (854x480, about 30 seconds). It shows Main Menu, Settings,
   Controls, Display, then Back. Contact sheet: `videos/09c-clip-contact-sheet.png`.
2. Lab Editor: a "Save Settings Lab scene?" box is open. The scene has unsaved edits that are yours. Press Save, or
   decide yourself. Nothing for 09c depends on it; do not discard the edits.
3. Game copies made before this ticket: add the Controls tab by hand, or remake the copy.

## Still open for you
- GmStrangerTest, the test project, is still set up for checks (its own Settings copy and a changed RollABall scene).
  The next session restores it before game work. Details in HANDOFF.md, "Traps found".
- Details: HANDOFF.md, "Not done / not verified".
