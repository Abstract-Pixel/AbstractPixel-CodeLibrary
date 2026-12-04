# 08b owner summary: the opened Setting, Add Setting and the Preset table

## The short story
In Project Settings > Abstract Pixel > Settings, a row's arrow now opens that Setting right under the row. Inside are
boxed sections: What the player sees and Value open, and Saving, When it can be changed and In scenes closed. Slider
Settings have a range control with a violet marker for the Default. There is a "+ Add Setting" button above the list
that offers only the Setting types the game does not have yet. Remove asks first, and Undo brings a Setting back. The
Graphics Preset opens a table with one row per Setting and one column per quality tier. The debug actions moved into
each row's ⋯ menu. The checks passed. Three things are left for you: a real-mouse run, a look at the clip, and a Rally
build walk.

## What you can do now
- Click a row's arrow to open its Setting under the row. Only one is open at a time.
- Drag the violet marker on a slider's bar to set its Default. It cannot leave the range. Ctrl+Z puts it back.
- Open Graphics Preset and edit one cell in a tier. Play, then choose that tier: the value applies.
- Click "+ Add Setting" above the list, pick a type, and it is added. Click ⋯ on a row, then "Remove Setting...",
  and it asks first. Ctrl+Z brings it back.
- Use ⋯ on a row for: Apply now, Save to the settings file, Set current value to Default, Wipe its saved value.
- In the All tab, search "camera" and the picker lists Camera Shake once per Category it can go into.

## Surprises
- Reset to Default replaces the whole Setting with a fresh copy from its script. Only its in-game tick is kept.
- Save Key cannot be renamed on the page. The box shows a warning and the steps to rename it.
- Dragging the FOV marker gives decimals, such as "Default 88.429". Nothing rounds to a step.
- Slider defaults for volume and Render Scale show the stored number (for example 1), not 100 %. Ticket 07c will fix that.
- The All tab lists each Setting type once and opens to its Categories. Search entries say "into Display" and so on.
  Nobody asked for this; it was the choice I made for the repeated entries.
- Removing the last Setting in a Category keeps the empty Category heading.
- Saving the Lab's Settings file in a still script rewrote it in a new format. The values are the same.
- Saving Rally's Settings file from the page drops old fields (IsActive, and two more) that earlier tickets removed from the
  code. No live value is lost. You will see it in Rally's first diff.

## Owner items
These were not done with your real mouse or were left for you. Nothing here blocks tickets 07c or 09.

1. Real mouse, Add / Remove / Undo. Open the Rally project in the Unity Editor. Do not start a game build.
   Edit > Project Settings > Abstract Pixel > Settings. Click "+ Add Setting", pick one type, and check it is added.
   Click ⋯ on that row, choose Remove Setting..., and check the dialog asks first. Press Ctrl+Z after each step.
   Blocker: a Windows Security (firewall) prompt for `Builds/SettingsDogfood/rallyshift.exe` has been open since
   2026-12-03 17:01. It dims the whole screen and takes every click. Answering it changes a security setting, so I did not.
   Please answer it yourself first.
2. The clip and stills. Look at `videos/add-remove-setting.mp4` (480p, 10 seconds) and the four stills in `stills/`
   (card2-top-760, opened-setting-760, more-menu-760, opened-preset-760). The clip shows add and remove. The Remove
   dialog itself is not in it, because a Windows dialog pauses Unity.
3. Rally build walk. The renames in the library need one build walk in Rally. Steps: PIPELINE.md, "The Rally build walk".
   It is listed in `Wayfinder/tickets/13-hardening-fixes.md` under "Carried from 08b".
4. Still open from 08a: the tick box and drag handle with your real mouse. Steps are in
   `Sessions/08a-settings-page-list/OWNER-SUMMARY.md`.

## Still open for you
- Rally's Settings file is modified: old fields dropped on save, and runtime values from play. Test edits were
  reverted; the rest is as I found it. Keep or revert as you like.
- Rally's main menu scene and other owner files show as modified from earlier work. Not part of 08b.
- Lab's LabSettingsRegistry.asset was rewritten (values unchanged). It is uncommitted; yours to keep or revert.
