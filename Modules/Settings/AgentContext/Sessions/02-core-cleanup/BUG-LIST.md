# 02 Core cleanup: bug list
## BUG-01 Rows can't be reached after choosing "Custom" in the preset dropdown (OPEN, small, seen once)
- Where: Rally Settings, Graphics tab, Graphics Preset dropdown (gamepad).
- Steps: open Settings, Graphics tab, South on the preset row, DpadDown once (High -> Custom), South. Then DpadDown 8 times.
- Expected: selection moves down to Motion Blur. Actual: selection stayed on the preset row; motion blur unchanged
  (stills/s02_walk_change_w_preset.png, w_blur.png). Choosing Low the same way, DpadDown worked.
- Unknown whether it is older than this ticket. Rerun: R11 step 2.
