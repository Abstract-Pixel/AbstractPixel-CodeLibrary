# 18 Make a copy: menu, Row types, Settings and the Registry

Type: implement      Blocked by: 19
Tier: medium. Models: builder claude-sonnet-5-5, high; checker claude-sonnet-5-5, high; hand-off claude-haiku-5-5, high
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP · orchestrator 40000 · fix reserve 80000
Estimate: about 20% of a 5-hour window.
Why high effort: a wrong copy can share a Save Key and overwrite a player's saved value.

## Why
The owner wants to restyle the whole menu or one Row type, and to make a new Setting from an existing one, without
hand-copying prefabs and fixing references. Copies, not prefab variants: the library never changes the game's copies.

## What you will see
From a Setting's ⋯ menu, from card 5 ("Copy the menu", "Copy a Row type") and from a Registry's right-click menu, a
small "Make a copy" window opens. It asks one thing, with two big choices and one plain sentence each:
"Change how it looks" (same Setting, same saved value; you only restyle the copy, and the menu starts using it) and
"Make a new Setting from this one" (a separate Setting with its own saved value; the old one stays). Only the choices
that make sense for the thing are shown (a menu or Row copy is always "Change how it looks"). Name and folder are
filled in and can be changed. "Make copy" makes it; the menu's Row slots point at copied Rows; a new Setting gets a new
name and a new Save Key and lands under the original in the list.

## Defaults and side effects
- Copies are real copies (not variants). `confirmed by owner`
- Only two choices; no "for another game" choice. `confirmed by owner`
- A new Setting's Save Key is the old one plus a short suffix, checked to be unique in the Registry. `assumed`
- Copying a Row type for a new look also puts the copy into the menu copy's Row slot for that type. `assumed`
- Copying the Registry is "Change how it looks" only in name: it makes a second Registry and warns that Preloaded
  Assets still points at the first. `assumed`
- Undo for every change; copies go into the folder shown, never into the library package. `assumed`

## Preconditions
- 19 `done`. Library `main`. The Game Copy from 09 exists in the test project.

## Reuse (do not write again)
- 09's Create Settings copy code (copies assets and fixes references between them).
- The polymorphic drawer's clipboard (`PolymorphicDrawerEditor.cs`) for copying one Setting's data.
- 08b's ⋯ menu and opened Setting; 08a's list.

## Read first (the builder reads only these)
- The Reuse files; `AC/SETTINGS-PAGE-STYLE.md` "Not prototyped" (copy window text, word for word); `AC/DESIGN.md` 11.1.

## Rules that bite
- Owner's three priorities: beginner-readable names; easy to use; stable.
- The window's words are the owner's approved words; keep them plain. Test the words on the stranger later (ticket 12).
- Two Settings must never share a Save Key: the copy refuses and says why, and the page shows a problem if it happens.
- Undo and dirty on every asset change; one type per file; about 400 lines at most.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Copy window: two choices with the approved sentences; name and folder filled in | LOOK | still |
| 2 | Copy the menu: new prefab in the chosen folder, Row slots point at the game's Rows, opens and works in Play | PLAY | still + Play log |
| 3 | Copy a Row type: new prefab, menu copy's slot updated, Fill Rows uses it | TEST + PLAY | test; still |
| 4 | New Setting from FOV: own name and Save Key; changing it in Play does not change FOV's saved value | TEST + PLAY | test; save file diff |
| 5 | Copy the Registry: second asset, Preloaded Assets warning shown | TEST | test name |
| 6 | Duplicate Save Key is impossible from the window and flagged on the page if made by hand | TEST | test name |
| 7 | Code quality: beginner-readable names, zero new warnings, no file over 400 lines | REVIEW | checker table |

Angles: Rally's Registry; copying twice (names stay unique); Undo after each copy.

## Stale if
LIB/Modules/Settings/Editor LIB/Core/Editor/CustomAttributes

## From ticket NN
