# 18 make a copy: owner summary

## The short story
You can now copy a Settings menu, a Setting, a Row type and the Registry from the editor. The menu copy works like the library menu in the checks. Two items are open: a copied menu still uses the library's Row look until you copy the Row type, and a real controller walk is still needed.

## What you can do now
- Copy a Setting: "Make a new Setting from this one" (the Setting's "Copy…" button).
- Copy a Row look: "Change how it looks".
- Copy the Registry: right-click `Assets/Settings` and choose "Make a copy of this Registry".
- When two Settings menus are open, the warning names them clearly.

## Surprises
- A plain menu copy keeps the library Row look until you copy the Row type.
- Mouse and Controller headers are on the Gameplay tab, not the Controls tab.

## Owner items
1. Decide: should a plain menu copy copy its Row look straight away, or keep pointing at the library?
2. Test a copied menu with a real controller in Play (keys and pad).
3. Decide whether Duplicate Save Key needs a visible flag on the page.

## Still open
- Real controller walk of a copied menu (carried to ticket 13).
- 6.7 test run on the latest commits.
- Details: HANDOFF.md, "Not done / not verified".
