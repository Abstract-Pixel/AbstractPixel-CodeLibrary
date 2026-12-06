# 17 controller navigation: progress (builder batch 1)

Start commit 0a538115. Start size about 60k (not read at step 0; first reading 139k after the B5 code).

- [x] Restore GmStrangerTest from the 09c backup (Editor closed first) ctx 139k
- [x] B5 keyboard leaves non-Display tabs + arrows start a selection + keyboard selects on open (TEST pass; PLAY partial) ctx 190k
- [x] Right from Back jumps to Audio (09c) (batch 2)
- [x] Owner: scroll bar always visible (batch 2)
- [x] Owner: Row background hover/selected/pressed (batch 2)
- [ ] Row 1 keyboard reach
- [ ] Row 2 virtual gamepad
- [ ] Row 3 sliders/dropdowns
- [ ] Row 4 Rally on spatial (checker)
- [ ] Row 5 Rally build walk (checker)
- [x] Row 6 card 3 + Fix navigation (batch 7)
- [x] Row 7 AutoVerticalNavigation to Deprecated (batch 3; tests not run)
- [x] Row 8 split AutoSpatialNavigation (batch 3; lint on old names open)

## Handover
- Done: B5 fix, arrow keys start a selection, keyboard selects on open (code + tests). Commit below.
- Next: real-key PLAY walk of B5 (GmStrangerTest RollABall, Settings, click Graphics, Down). Then Right-from-Back (09c), rows 1-3, 6, 8 (split AutoSpatialNavigation, 1190 lines), then 4-5 (Rally).
- Open: queued Input System events do not drive UI while the Editor lacks focus; use real input with Game view focus.
- GmStrangerTest library clone is detached at 0a538115 with this batch's files copied in (uncommitted there, on purpose for testing).

## Handover (batch 2)
- Done: Right from Back (marker `StayInLineOnLeftRight`), Permanent scroll bar, Row background on four Row prefabs. Notes: BUILD-NOTES-batch2.md.
- Next: checker PLAY/LOOK of these three (real keys, virtual pad, mouse, clip); then rows 1-3, 6, 8, then 4-5 (Rally).
- Not done: row 4+ (no room: weekly usage high). ctx not measured (get_usage not loaded).

## Handover (batch 3)
- Done: rows 7 and 8 (code only, compile clean in GmStrangerTest). Notes: BUILD-NOTES-batch3.md.
- Blocked: EditMode tests, because GmStrangerTest shows a save dialog for MenuUnderCanvas (discard refused by permission check).
- Next: clear that dialog, run Core + Settings EditMode tests; row 6 (card 3 + Fix navigation); then rows 1-5 PLAY.
- GmStrangerTest clone has these files copied in (uncommitted there, on purpose).

## Handover (batch 4)
- Done: Core (15) and Settings (160) EditMode tests pass after rows 7-8. Notes: BUILD-NOTES-batch4.md.
- Next: row 6 (card 3 + Fix navigation), then rows 1-5 PLAY/BUILD.
- Test commands: `unity command test run --mode editor --filter AbstractPixel.Core.Tests.Editor --filter-type Assembly` and `--filter AbstractPixel.Settings.Tests`.

## Handover (batch 5)
- Done: row 4 (keys + pad in Editor), row 5 (dev build + pad in player). Notes: BUILD-NOTES-batch5.md.
- Open: findings 1 and 2 (East on open dropdown leaves Settings; shoulder tab at the ends), then row 6 (card 3 + Fix navigation), rows 1-3 Lab PLAY.
- Rally clone has uncommitted Core copies; undo with `git -C LocalPackages/AbstractPixelLibrary checkout -- Core` and `git clean -fd Core` there.

## Handover (batch 6)
- Done: findings 1 and 2 fixed and checked in Rally Play; 17d confirmed (Main Menu only), owner fix written in BUILD-NOTES-batch6.md.
- Open: row 6 (card 3 + Fix navigation), Lab rows 1-3, a Rally dev build of today's fixes if the checker wants one.
- Rally clone has uncommitted copies of Core navigation (batch 5), Settings runtime and today's fixes.

## Handover (batch 7)
- Done: row 6. Card 3 lists menus, Fix navigation adds AutoSpatialNavigation with Undo, Show selects, Look in prefabs scans prefabs. Notes: BUILD-NOTES-batch7.md. Stills in stills/card3-*.png.
- Open: Lab rows 1-3 PLAY, a Rally dev build of the fixes if the checker wants one.
