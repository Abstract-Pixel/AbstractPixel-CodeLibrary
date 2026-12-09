# 26: owner walk 3 fixes (2026-12-09)

Items 66-71 in `OWNER-WALK-NOTES.md` ("Owner walk 3"). Owner stills: `26-stills/`.
Rules as ticket 25: Unity-only stills, 6.3 and 6.7 compile, zero new warnings, commit by path, no push.
Keep the tab-switch fix: panels are hidden with a CanvasGroup, never SetActive.

## PASS / FAIL table (updated after each item)

| # | Item | Result | Proof |
|---|---|---|---|
| 66 | Settings menu responsive | **PASS** for the menu layout; stray box not reproduced (see log) | `26-stills/66-after-<size>-<tab>.png`: 5 tabs at 1280x800, 1920x1080, 1280x720, 2560x1080, 1587x440 (Game view, Play mode, wipe copy). Before: `66-before-1587x440-graphics.png` |
| 67 | Setup picker table look | TODO | |
| 68 | All set page boxes | TODO | |
| 69 | Missing slash | TODO | |
| 70 | GM undo recheck | TODO | |
| 71 | GM "What this step changes" | TODO | |

## Log

### 66 Settings menu responsive
- Cause: header, scroll list, description and Back were placed with percent anchors of the screen height. The header (title 50 + tab row 82 = 133 canvas units) got 15% of the height, so in a short window the tab row grew down over the list (the "Quality" overlap) and the list ended right on Back.
- Fix in `BaseSettingsMenu.prefab` (YAML edited by `AgentScripts/E26/yaml_rect.py`, so no 6.7 re-serialisation churn): the header hangs from the top (40 units margin, fixed 133 high); Back sits on the bottom edge (40 units margin, 250x70); the scroll list and the description panel stretch between them (16 units gap each side). Left and right stay at 4% / 46% / 52% / 96% of the width. Canvas Scaler stays 1920x1080 match 0.5. `Back Button` is still a direct child of `Content` (`SettingsMenuOpener` needs that).
- New copies made by the setup get the fix. Copies made earlier (for example `SettingsStrangerTest/Assets/ProjectServicesSettings/Settings Menu.prefab`) keep the old anchors: delete the copy and run the setup again.
- Stray box: the owner's still comes from `Settings Lab.unity`, which has gray 3D props (Chest, Lamp, EmptyPrefab from the Save System lab) around the camera. The box sits on the ground, not in the menu, and nothing in the menu prefab draws a 35 px box. Not reproduced in the wipe copy (no props there). NOT proven in the Lab scene itself (the Lab Editor is off limits for this ticket).
- Not proven: the Lab's own `Settings Lab.unity` instance (it has 141 property overrides on rows).
