# 02 Core cleanup: bug list
## BUG-01 Rows can't be reached after choosing "Custom" in the preset dropdown (NOT A BUG, no code change)
- Where: Rally Settings, Graphics tab, Graphics Preset dropdown (gamepad).
- Steps: open Settings, Graphics tab, South on the preset row, DpadDown once (High -> Custom), South. Then DpadDown 8 times.
- Expected: selection moves down to Motion Blur. Actual: selection stayed on the preset row; motion blur unchanged
  (stills/s02_walk_change_w_preset.png, w_blur.png). Choosing Low the same way, DpadDown worked.
- Unknown whether it is older than this ticket. Rerun: R11 step 2.
- Fix builder: rerun with a still after each DpadDown (stills/bug01_nine_downs.png). Order: Render Scale, Lighting,
  Shadow, Texture, Terrain, Hardware AA, Motion Blur, Preset, Render Scale. Software AA is skipped because its
  dependency rule makes it unavailable (not interactable) while Hardware AA is 4x, so 9 rows are 8 stops and the 8th
  DpadDown wraps to the preset row. "Custom" plays no part. Same before the ticket (base 7d607eb6: IsActive drove
  interactable the same way). The walk's press count was off by one.
- Side note, not fixed: the unavailable Software AA dropdown does not look greyed out, so a player can't see why it is
  skipped. Worth a UI ticket.
- Checker B recheck (2026-12-03): CLOSED, not a bug. Code agrees: an unavailable Setting's UI sets
  `interactable = false` (`AbstractSettingUI.UpdateUIInteractableState` -> `DropdownSettingUI`), and Unity's
  navigation skips non-interactable Selectables. `stills/bug01_nine_downs.png` shows the highlight never on Software AA.
  The "not greyed out" side note stays a UI follow-up (ticket 17 controller navigation / Settings Page style).
