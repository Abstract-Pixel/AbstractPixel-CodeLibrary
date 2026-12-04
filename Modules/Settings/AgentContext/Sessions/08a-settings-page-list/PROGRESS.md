# 08a builder batch 1 progress
Start commit 0d314723. Start size 144k (above START_MAX 80k: builder rules, style file, prototype source 375 lines, GM provider/rows).
1. Page, card 1, card 2 order and style - done (LOOK, Rally stills) ctx 215k
2. Joined tab bar with counts - done (LOOK) ctx 215k
3. Rows - done (LOOK) ctx 215k
4. Search - done (TEST + PLAY in Rally: "fov" leaves 1 row) ctx 220k
5. Drag reorder - TEST done; Rally diff via the page's order code (not a hand drag) ctx 230k

# Batch 2 (rows 6-9 + leftovers)
Start commit 5f6075b9. Start size not read at start (first get_usage at the end: 181k).
6. Tick box toggles Enabled, Undo, 50% fade - done (PLAY via the page's Toggle in Lab; fixed: fade was late) ctx 181k
7. No Registry / two Registries - done (TEST: SetupStatusTests 5) ctx 181k
8. Cards 3-5 greyed with "later ticket" - done (LOOK stills/lower-cards-lab.png) ctx 181k
9. Code quality - for checker B. Lint 0, no new warnings, biggest file 151 lines.
Leftovers: handle drag through pointer events + Undo - done; 6.7 compile (GmStrangerTest) clean; owner clip in videos/.
