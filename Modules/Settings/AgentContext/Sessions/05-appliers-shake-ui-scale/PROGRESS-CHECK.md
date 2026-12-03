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
- ctx 144k after B1
- Unity 6.7 compile: PASS on 828e11dd. 6000.7.0b4 batch compile, throwaway project in my scratchpad (copy of ticket 04's u67 with `git archive HEAD` as Lib). AbstractPixel.Settings, .Editor, .Tests, .PlayModeTests built, 0 Settings warnings. The only errors: 9 lines, all NavMeshAgent in SceneManagement RelocatableHold (AI module not in the throwaway project, same as ticket 04). ctx ~165k

## Handover (checker B, 2026-12-04)
Reason: context (~165k; the two Rally walks would pass WRAP_AT 250k).
Done: B1 fixed (828e11dd), lint 0, Lab EditMode 50/50 + PlayMode 6/6, 6.7 compile PASS.
Next checker, in this order:
1. Move Rally's library clone to library main 828e11dd (it is on 51165620) and do a clean Rally compile.
2. Rally settings walk (see the Handover above, step 1), with UI Scale and Camera Shake in steps 2 and 3. Also rerun the UI Scale rows (B1 touched them): 80% and 130% still at 1280x800, menu and HUD.
3. Rally build walk (Handover above, step 3) with the ticket rows. Back up fonts, materials and the owner save first; Steam closed.
4. Section 5 review, then close: CHECK-REPORT.md verdict, push, map.

## Checker C (2026-12-04)
- Rally library clone fast-forwarded to 62395b93 (code = 828e11dd). Rally compile FRESH, 0 console errors.
- UI Scale rerun (after B1): PASS. 80% and 130% at 1280x800, main menu, Settings, in-level Settings (stills/checker-c). 130% runs off the left edge (OWNER, known). The builder's s05_menu_1280 fails its 130% half on navigation only (focus stays on Settings after Back); c05_menu_1280_130 covers it.
- Rally settings walk: PASS (scenarios/checker-c). Real gamepad: every tab opens; FOV, brightness, UI Scale, master volume, Camera Shake changed and saved (save file read back). New Play session in level 2 and level 9: values back, Impulse Listener Gain 0.8 = Camera Shake 80% in both. Settings save deleted: defaults (FOV 70, UI 100%, shake 100%), no Settings error. Only console error everywhere: Steamworks init (Steam closed on purpose). Resolution and graphics preset left to the build walk (they do nothing real in the Editor).
- Seen, not this ticket: Render Scale row shows "1%" for a saved 1.1.
- ctx 165k
- Rally build walk: PASS (BUILD-WALK.md). Camera Shake camera movement in the build left to the owner (Gain proven). Owner files and save restored, hashes match.
- Review (section 5): done, CHECK-REPORT.md. Lint 0/0 on 31 files. ctx ~235k
