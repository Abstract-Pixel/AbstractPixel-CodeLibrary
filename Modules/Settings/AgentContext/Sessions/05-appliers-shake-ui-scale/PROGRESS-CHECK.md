# 05 checker A progress

Passes: state, code read (surprises), Rally settings walk, Unity 6.7 compile, Rally build walk (+ ticket rows), report.

- State: PASS. Library main 1f3f905b; code commit 51165620; later commits are notes/clips only. Rally library clone on 51165620 (same code). Lint since 1746cc06: 30 files, 0 errors, 0 warnings. Lab compile FRESH, Rally compile FRESH. Lab EditMode 49/49, PlayMode 6/6. Owner hashes taken (Rally 15 modified files, Lab 3) and Rally .asset/.mat files backed up to my scratchpad; Lab hashes match after tests. ctx 175k
- Code read (surprises): done, see CHECK-REPORT.md. ctx 180k
- Rally settings walk: NOT STARTED
- Unity 6.7 compile: NOT STARTED
- Rally build walk: NOT STARTED

Trap hit: the Lab test run opened "Scene(s) Have Been Modified" (library Sample 01 scene, in memory only). Save, Don't Save and Cancel clicks did not close it; the dialog came back every time. Fixed by killing the Lab Editor and `unity open .`. Nothing lost on disk. The test run left `Assets/InitTestScene*.unity` in the Lab: delete it before close.

## Handover

Reason: context. I started at about 150k because the Editor dialog cost many calls; WRAP_AT 250k leaves no room for a build.
Next checker (part A continued), in this order:
1. Rally settings walk (PIPELINE.md). Ticket 04's way: `04-settings-volume/check-b/S04Checks.cs.txt` plus virtual-gamepad scenarios; Settings changes through the menu, read values back with `SettingsActions.Get`. Add UI Scale and Camera Shake to step 2 and 3.
2. Unity 6.7 compile (`GMAC/Sessions/04-stability-gate/HANDOFF.md`).
3. Rally build walk with level 2 added to the build's scene list (copy `04-settings-volume/check-c/BuildSettingsDogfood04C.cs.txt`, swap levels 5/10 for `Stage1/Levels/Level 2/level 2.unity`). Ticket rows: FOV and sensitivity on the car camera, Camera Shake 0% and 100% at the finish gate, UI Scale 80% and 130% at 1280x800 (stills). Back up fonts (my copies: scratchpad, but redo yours) and the owner save first; Steam closed.
4. Then CHECK-REPORT.md "still open" and STATUS TESTED.

## Checker B (2026-12-04)
- B1: tried test-first; fix works but breaks lint (banned API), so it is bigger than SMALL_BUG. Reverted; options written in BUG-LIST.md. Still OPEN.
- Lab tests during the try: 50/50 EditMode, 6/6 PlayMode. After revert the code is back on 51165620's state.
- Stopped before the settings walk, 6.7 compile and build walk: any B1 fix touches Settings Runtime and makes them stale (Stale if), so they should run after the B1 decision.
- B1 FIXED: EditMode 50/50, PlayMode 6/6, lint 0, lint rule tests PASS.
