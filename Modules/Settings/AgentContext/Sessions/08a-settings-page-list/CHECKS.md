# 08a checks (checker A)

Commit checked: library b0c70141 (code bc68c0f2). Rally library clone at bc68c0f2. Stills in `stills/checker-a/`.

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | LOOK | FAIL | bc68c0f2 | rally-480/760/1200.png: order, cards, accent and style match approved-760, but card 1 has no "Saved with the save system (v2)" line (B1) and at 480 the last column shrinks to a stray "." (B2) | LIB/Modules/Settings/Editor LIB/Core/Editor/UI |
| 2 | LOOK | FAIL | bc68c0f2 | rally-760/1200.png pass (one joined bar, "All (31)" accent-filled, counts). rally-480.png: four tabs cut to "Graphic…", counts hidden, no tooltip (B3) | LIB/Modules/Settings/Editor |
| 3 | LOOK | PASS | bc68c0f2 | rally-760-rows-zoom.png: tick, arrow, ≡, badge, joined box, separators, ⋯ inside with left edge, 2 px gaps, light fill | LIB/Modules/Settings/Editor |
| 4 | TEST + PLAY | PASS | bc68c0f2 | SettingsSearchTests (7). Rally and Lab: "fov" typed key by key (Unity key events) leaves 1 row, "1 match for "fov"", search box keeps focus; Backspace x3 clears it. rally-760-search-fov.png | LIB/Modules/Settings/Editor |
| 5 | TEST + PLAY | PASS | bc68c0f2 | SettingsListOrderTests (4). Rally and Lab: mouse down/drag/up (Unity mouse events) on row 1's ≡ onto row 2: drop target marked, Undo "Move Setting", badges 1:Screen Mode Type 2:Screen Resolution after redraw; Undo puts it back. Rally saved diff: one `rid` line moved; Unity also drops old fields `IsActive`, `isDefaultValuesPreGenerated`, post-exposure fields (removed by tickets 02 and 05, not 08a) | LIB/Modules/Settings/Editor |
| 6 | PLAY | PASS | bc68c0f2 | Rally and Lab: mouse click on row 2's tick box: row fades at once (rally-760-untick-zoom.png), Undo "Leave Setting out of game"; Rally saved diff = only ScreenModeSetting `IsEnabled: 1 -> 0`; Undo back to 1, saved diff empty | LIB/Modules/Settings/Editor |
| 6b | OWNER | OWNER | bc68c0f2 | Real OS mouse for tick and drag (see CHECK-REPORT walk) | LIB/Modules/Settings/Editor |
| 7 | TEST | PASS | bc68c0f2 | SetupStatusTests (5): none, preloaded, one not preloaded, two none preloaded, two one preloaded | LIB/Modules/Settings/Editor |
| 8 | LOOK | PASS | bc68c0f2 | rally-760-lower.png: cards 3-5 titles and controls as approved-lower-cards-760, every control greyed. Card 3 says "Comes in a later ticket" as text; cards 4-5 say it on hover (disabled button answers Unity's tooltip event with it) | LIB/Modules/Settings/Editor |
| 9 | REVIEW | UNVERIFIED | bc68c0f2 | checker B | LIB/Modules/Settings |
| 6.7 | BUILD (compile) | UNVERIFIED | bc68c0f2 | builder says clean in GmStrangerTest; checker A ran out of room, checker B to run it | LIB/Modules/Settings |

Suite (Lab, Unity 7): EditMode 88/88, PlayMode 6/6. Lint since 0d314723: 21 files, 0 errors, 0 warnings. Compile fresh: Lab (Settings, Settings.Editor), Rally (Settings.Editor).
