# 09 bug round (builder B, 2026-12-05)

## Built
- B2: `Runtime/Prefabs/BaseSettingsMenu.prefab`. Root Canvas Scaler: Scale With Screen Size, 1920x1080, match 0.5.
  Header, All Setting Pannels and Description Pannel now stretch by anchors (Header x 0.04-0.46 y 0.80-0.95; panels
  x 0.04-0.46 y 0.17-0.78; description x 0.52-0.96 y 0.17-0.78), offsets 0. The four tab panels stretch across their
  parent (top anchored, width fill; Content Size Fitter horizontal now Unconstrained, vertical still Preferred), so
  Reset to Defaults is a full-width bar, not a squeezed column. Back stays bottom-left (40,40), under the panels.
- B3: `Editor/SettingsPage/List/SettingsListCard.cs`: a null Setting now shows a "Missing script" row with Remove
  (uses `SettingsListEdit.Remove`, Undo works). Hidden while searching (it has no name to match).
  Test `SettingsListOrderTests.RemoveMissingScriptUndoes`.

## Checked
- B2 LOOK: stills `stills/b2-1280x800.png`, `stills/b2-1920x1080.png` (Lab Editor, Edit mode, prefab in a scene, canvas
  set to the camera for the capture only, scene reloaded unsaved). Whole menu on screen, no overlap, both sizes.
- B3 TEST: Settings EditMode 144/144 passed (new test included). Renamed the test afterwards for lint (name only).

## Not checked
- B3 LOOK UNVERIFIED: the row on the real Settings Page with a deleted class. Steps: add a game Setting class, add it
  on the page, delete the class, reopen the page: expect "Missing script" + Remove; click Remove, then Ctrl+Z.
- B2 PLAY at 1280x800 with Rows filled (Fill Rows): long tabs grow down past y 0.17 and could reach Back. No scroll
  view in the prefab today. Not checked.
- The Game Copy in GmStrangerTest is an older copy: it keeps the old layout until copied again.

## Surprises
- Tab panels were zero width before (Rows likely set their own width); now they fill the column.

## Decided without you
- Match 0.5 (between width and height) so 16:10 and 16:9 both fit.

## Repo state
Committed by path. Uncommitted, not mine: Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, many untracked .meta.
