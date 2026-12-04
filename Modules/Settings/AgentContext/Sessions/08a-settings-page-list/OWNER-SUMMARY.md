# 08a Settings page: owner summary

## The short story
Project Settings now has an Abstract Pixel > Settings page. It starts with a Setup box that says whether the game
has a Settings file and which one is used. Under it is the list of every Setting, grouped by tab, with a search box.
You can search, switch tabs, untick a Setting, and drag rows into a new order. Undo works for each of these.
The last three boxes (for later tickets) are shown but greyed out with the words "Comes in a later ticket".
The checks passed. The one thing left is for you to try the tick box and the drag handle with your real mouse.

## What you can do now
- Search "fov" in the Settings list and only Field of View stays, with "1 match" shown.
- Switch tabs; each tab shows its count, such as "Graphics (9)".
- Drag a row by its ≡ handle. Its number changes and its place in the game's menu changes too. Ctrl+Z puts it back.
- Untick a row. It fades, and that Setting is left out of the game. Ctrl+Z ticks it again.
- Read the Setup box: it says if there is no Settings file, or if there are two and which one is used.

## Surprises
- Saving the Settings file in Rally also removes some old fields that earlier tickets had already taken out of the
  code (67 lines). No live values are lost, but you will see it in Rally's first diff.
- In the All tab, the numbers start again at 1 for each Category. This matches "place in its Category", but it can look
  broken. Not asked for.
- Card 1 says "Saved with the save system (v2)." even though that was not in the ticket's first version (it came from an
  approved still).
- The page reads game management's style sheet by its file path. The ticket said to share it through Core instead.
  It works, but it is a shortcut to fix later.

## Owner item: try the tick box and drag handle with your real mouse
This was not done with your real mouse in the checks. The checks used Unity's own mouse and key events instead.
1. Open the Rally project in the Unity Editor. Do not start a game build. Keep the Editor in front.
2. Menu bar: Edit > Project Settings. In the list on the left, open Abstract Pixel, then click Settings.
3. Click the Display tab.
4. Drag: put the mouse on the ≡ handle at the left of row 1. Hold the left button, move down onto row 2, and let go.
   Expected: the two numbers swap at once and the rows change places. Then press Ctrl+Z. Expected: row 1 goes back.
5. Tick box: click the tick box at the left of row 2 once. Expected: row 2 fades at once. Then press Ctrl+Z.
   Expected: row 2 is ticked and solid again.
6. Optional: hover over a greyed button in the bottom card. Expected: "Comes in a later ticket." appears.
7. If an Editor pop-up asks a question, answer it yourself. If the numbers or the fade do not update at once,
   tell the builder session; that is the one thing this check is for.

## Still open for you
- Keep or revert any change to Rally's Settings file as you like. The checks put it back to how it was.
- Rally's main menu scene shows as modified and unsaved from earlier work. It is not part of 08a; leave it to you.
