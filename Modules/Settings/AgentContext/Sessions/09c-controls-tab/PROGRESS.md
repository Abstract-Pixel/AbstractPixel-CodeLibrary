# 09c Controls tab - builder progress

1. Controls tab button after Gameplay, panel in the shared scroll view, same tab code - DONE (prefab via editor script)
2. Empty "Controls Content - put your rebinding UI here" + placeholder line, no Rows, no InputRebinding reference - DONE (TEST)
3. Game Copy has the tab; Fill Rows (every tab and the inspector button) leaves Controls empty, no warning - DONE (TEST)
4. Keyboard/controller PLAY - for the checker
5. 1280x800 still - DONE (stills/controls-1280x800.png); 1920x1080 - for the checker
6. README + Create Settings summary (last page) line - DONE
7. Clip - for the checker

ctx: get_usage not read (tool not loaded); well under WRAP_AT by tool-call count (~45 calls).

## Handover
Done: rows 1, 2, 3, 5 (1280x800), 6. Next: checker does row 4 (real keys + pad: reach Controls tab, selection stays on its
button, Back works), row 5 at 1920x1080, row 7 clip. Open findings: none. Uncommitted: nothing of this ticket.
