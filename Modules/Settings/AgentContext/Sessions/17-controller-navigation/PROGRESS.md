# 17 controller navigation: progress (builder batch 1)

Start commit 0a538115. Start size about 60k (not read at step 0; first reading 139k after the B5 code).

- [x] Restore GmStrangerTest from the 09c backup (Editor closed first) ctx 139k
- [x] B5 keyboard leaves non-Display tabs + arrows start a selection + keyboard selects on open (TEST pass; PLAY partial) ctx 190k
- [ ] Right from Back jumps to Audio (09c)
- [ ] Row 1 keyboard reach
- [ ] Row 2 virtual gamepad
- [ ] Row 3 sliders/dropdowns
- [ ] Row 4 Rally on spatial (checker)
- [ ] Row 5 Rally build walk (checker)
- [ ] Row 6 card 3 + Fix navigation
- [ ] Row 7 AutoVerticalNavigation to Deprecated
- [ ] Row 8 split AutoSpatialNavigation

## Handover
- Done: B5 fix, arrow keys start a selection, keyboard selects on open (code + tests). Commit below.
- Next: real-key PLAY walk of B5 (GmStrangerTest RollABall, Settings, click Graphics, Down). Then Right-from-Back (09c), rows 1-3, 6, 8 (split AutoSpatialNavigation, 1190 lines), then 4-5 (Rally).
- Open: queued Input System events do not drive UI while the Editor lacks focus; use real input with Game view focus.
- GmStrangerTest library clone is detached at 0a538115 with this batch's files copied in (uncommitted there, on purpose for testing).
