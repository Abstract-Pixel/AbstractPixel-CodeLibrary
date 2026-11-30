# Stage 3 bug list (checker 13-3c)

## B1. The docs window jumps to the last page chosen in the contents tree after it opens cold (OLD bug, not stage 3)
- Seen: every "?" or "Learn more" button, and the menu item, opens the right page when the docs window is already open. When the window is closed, it shows the right page for about a second, then turns to the last page the reader chose in the contents tree (here Change scene, later Preload).
- Cause: `DocsContentsTree` builds the tree with a `viewDataKey`. Unity restores the saved selection after the first layout and fires `selectionChanged`. `OnSelection` then calls `open(entry.Topic)`, and `DocsWindowBase.OpenFromTree` navigates (it only skips the page already open). The old `SceneDocumentationWindow` had the same tree code (`OnTreeSelection`), so it is the same before stage 3. This is read from the code and from the builder's old stills; I did not run the old library cold.
- Evidence: probe with the window closed first: all 5 places jumped to `guide/change-scene` within 5 s; with the window open: all 5 stayed. The builder's "before" stills (old commit) show Change scene for every topic too.
- Suggested fix (about 20 lines plus a test): in `DocsContentsTree`, open a page only for a selection the reader made (set a flag on pointer-down, submit and key events of the tree, and ignore `selectionChanged` while it is off), or do not persist the selection (keep only the open folders). Test: build a window with a saved selection, `OpenAtTopic(x)`, wait for layout, expect `CurrentTopic == x`. The owner said the Scene docs do not change, so this needs the owner's yes.

## B2. Rendering folder has 35 scripts (limit 8), grew from 32 in stage 3
- Lint error `folder has 35 scripts`. Stage 3 added `DocsFlow`, `DocsSessionFoldout` (split of `DocsNewLayout`) and `DocsCoreDirectives` there, and put the new host files in `Rendering/Host`.
- Suggested fix: split `Rendering` into named folders (blocks, inline, code, diagrams and so on) with `git mv` of each `.cs` and `.meta`. Old problem and more than 150 lines of moves, so not done. Same for Scene `Content` (16) and `HelpEditors` (9).

## B3. Builder guard tools were invalid (fixed by the checker)
- `tools/pixdiff.ps1` always printed IDENTICAL (typed parameter and case-insensitive variable names). Fixed and given a self-test.
- `tools/stills.sh` could not show six different pages because of B1. The guard that works is the UI-tree dump compared between the old and the new library (CHECKS C1b). The dump probe is scratch and not committed. To repeat: open the window, `OpenAt` the topic twice with 4 s between, write every element's kind, classes, text, `worldBound` and resolved colours to a text file, then diff.
