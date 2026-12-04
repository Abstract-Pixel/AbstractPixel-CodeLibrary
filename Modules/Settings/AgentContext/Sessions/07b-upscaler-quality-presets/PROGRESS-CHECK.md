# 07b checker progress

Start commit 04cfac76 (library main). Rally submodule at 56aa19b8 (only the template asset differs from 04cfac76).

Passes (one per angle the checker prompt names):
- [x] State: Lab compile clean, lint 0/0, EditMode 72/72 — ctx 120k
- [x] PlayMode Lab: 0/6 FAILED (UpscalerSetting not in LabSettingsRegistry error from PresetUpscaling). Fixed 189d0b76, now 6/6; EditMode 72/72, lint clean — ctx 189k
- [x] Three clips watched (frames): each shows what its name says (Graphics tab only for scroll) — ctx 189k
- [x] GmStrangerTest 6.7: DLSS picked (RTX 5070 Ti). Found BroAudio extra errors, fixed f26b9950 — ctx 215k
- [x] Rally Play: Graphics tab rows PASS (B07b-2 small reveal finding) — ctx 229k
- [x] Rally Play: scroll every tab: Controls does not scroll, B07b-1 OPEN — ctx 236k
- [ ] Review (code, second priority)
- [ ] Close (blocked by B07b-1)

## Handover
Stopped at ctx ~240k (WRAP_AT 250k). Verdict FAIL: B07b-1 (Controls tab no scroll) must be fixed by a builder, then a
re-check of must-have 8 in every tab (`scenarios/c07b_check.json` runs all tabs in Rally, ~140 s; build grids with
the crop in this file's history or just read `Recordings/Probes/c07b_check_controls_*.png`).
Left for the next checker: B07b-2 (small), the code review (TabPanel, ScrollRectReveal, ScrollSelectionIntoView,
UpscalerQualitySetting, PresetUpscaling, GraphicsPresetSetting AnySettingChanged unsubscribe), B1 NEEDS BUILD,
map row 07b close with the OWNER deferral of MH7/8 template prefabs and clip 3 to tickets 18/09.
Before the next Rally Play: back up the owner's font assets and skybox materials, restore after.

## Checker B
- [x] Rally re-check B07b-1, B07b-2 (pad first, then mouse), every tab — ctx 190k
- [x] B07b-3: not reproduced (navigation dump plus Play), closed — ctx 205k
- [x] Review, B07b-4 fixed, lint once, tests 72/72 and 6/6 — ctx 225k
- [x] Close: map row 07b done with the deferral note
