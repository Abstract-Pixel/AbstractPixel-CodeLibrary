# 09d builder progress (batch 1)
start e09a88d3
- row 1 window on OnboardingWindowBase: done, LOOK stills/0..6 (ctx not read: get_usage not loaded)
- row 2 pages call CreateSettings.Make / RowFiller / UltraQualityLevel: done, TEST 152/152 before lint fixes; walk in Lab via eval
- row 3 Settings Page "Open Settings setup": built, LOOK not taken (Editor blocked)
- rows 4, 7: checker
- row 5 auto-open like Save/GM: done, TEST SettingsOnboardingTests
- row 6 README + glossary: done; no in-editor docs page exists for Settings

## Handover
Done: rows 1, 2, 5, 6 built and checked once; row 3 built.
Next: checker. First recompile (lint fixes after the last compile were not compiled: Editor blocked by a
"Scene(s) Have Been Modified: Settings Lab" pop-up I was not allowed to close). Then run Settings EditMode tests, take a
still of the Settings Page card 1 with no Registry (row 3), then rows 4 and 7.
Uncommitted: nothing of mine.

### Update (after orchestrator asked me to answer the pop-up)
Still blocked. Tried to press Save (keeps the Settings Lab scene edits): UIAutomation click and a mouse click were both
refused by the permission check; the computer-use access card for Unity got no answer. Restarting the Editor with the
CLI would hit the same pop-up or drop the unsaved scene edits, so I did not.
Lint fixes are already in 4ab1fc7e (committed lint-clean); only compile + tests after them are missing.
