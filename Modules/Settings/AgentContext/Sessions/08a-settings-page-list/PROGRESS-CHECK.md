# 08a checker A progress

Start: library main b0c70141 (code = bc68c0f2). Rally library clone at bc68c0f2. Both Editors ready.

## Passes
1. State: owner hashes, compile, lint, whole suite (Lab).
2. LOOK in Rally (real Registry, 31+ Settings): page at 480 / 760 / 1200, tabs, rows zoomed, cards 3-5 (rows 1, 2, 3, 8). Long names at 480.
3. PLAY in Rally through UI Toolkit events: search "fov" (row 4), drag by the handle + Undo + git diff (row 5), tick box + Undo + fade (row 6).
4. PLAY in the Lab (its own Registry): same three actions once (second Registry angle).
5. 6.7 compile in GmStrangerTest.
6. Owner clip frames.
7. Surprises, then CHECK-REPORT.md.

## Log
- Pass 1: lint 21 files 0/0 (since 0d314723). Lab compile fresh (Settings + Settings.Editor). EditMode 88/88, PlayMode 6/6.
- Pass 2: LOOK done (rows 1, 2 FAIL on B1-B3; 3, 8 PASS).
- Pass 3: Rally PLAY done (4, 5, 6 PASS).
- Pass 4: Lab PLAY done (same). ctx 223k.
- Pass 6: clip checked. ctx ~240k: wrap point, passes 5 (6.7 compile) and the B1-B4 fixes go to checker B.

## Handover
See CHECK-REPORT.md "Handover (checker B)".

# Checker B
- B1-B6 fixed, rows 1-2 stills in Rally. ctx ~150k.
- 6.7 compile clean. Review done; Rally replay found B7, fixed and replayed. ctx 217k.
- Close: map 08a done, report VERDICT PASS.
