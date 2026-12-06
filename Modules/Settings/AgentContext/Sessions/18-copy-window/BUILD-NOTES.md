# Build notes, ticket 18 copy window (part 1 of 2)

## Built
- Copies of the menu, a Row type (slot of a menu copy updated) and the Registry, as real copies in a chosen folder.
- A second copy with the same name gets a new name; nothing is overwritten.
- Save Key check (duplicates, can-add). Make a copy window; card 5 buttons open it.

## Commits
- 64bcde4a (library main)

## Checked
- TEST: 12 new EditMode tests, Settings assembly 200/200 on Unity 7. Lint 0 errors.
- LOOK: copy-window.png (Row type). Words are the approved ones.

## Not checked
- PLAY of a copied menu and Fill Rows with a copied Row; row 4 (new Setting) not built; 6.7 not run; page flag.

## Surprises
- A new Save Key needs a new class (Save Key = class name), so "new Setting" generates a small script and adds it after compile.
- Copy of a menu that nests the game's panel: delete copies first in tests, or Unity logs a missing nested prefab.

## Decided without you
- Menu copy becomes the menu card 5 uses. Asset copies cannot use Undo; the Console line names the path.

## Repo state
- Library main 64bcde4a plus these notes. Not pushed. See PROGRESS.md Handover.
