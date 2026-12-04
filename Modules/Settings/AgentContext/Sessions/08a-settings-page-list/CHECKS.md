# 08a checks (checker A)

Commit checked: library b0c70141 (code bc68c0f2). Rally library clone at bc68c0f2. Stills in `stills/checker-a/`.

| Id | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | LOOK | PASS | 0295d36c | checker-b/rally-480/760/1200.png: card 1 now has "Saved with the save system (v2)." (B1); at 480 all four columns stay, cut with "…" and a tooltip (B2); "Exclusive Fullscreen" fits at 760 and 1200 (B4) | LIB/Modules/Settings/Editor LIB/Core/Editor/UI |
| 2 | LOOK | PASS | 0295d36c | checker-b/rally-480.png: tabs cut at 480; Unity tooltip event on each tab returns its full text ("Graphics (9)" …) (B3); 760/1200 unchanged, one joined bar, "All (31)" accent-filled | LIB/Modules/Settings/Editor |
| 3 | LOOK | PASS | bc68c0f2 | rally-760-rows-zoom.png: tick, arrow, ≡, badge, joined box, separators, ⋯ inside with left edge, 2 px gaps, light fill | LIB/Modules/Settings/Editor |
| 4 | TEST + PLAY | PASS | bc68c0f2 | SettingsSearchTests (7). Rally and Lab: "fov" typed key by key (Unity key events) leaves 1 row, "1 match for "fov"", search box keeps focus; Backspace x3 clears it. rally-760-search-fov.png | LIB/Modules/Settings/Editor |
| 5 | TEST + PLAY | PASS | bc68c0f2 | SettingsListOrderTests (4). Rally and Lab: mouse down/drag/up (Unity mouse events) on row 1's ≡ onto row 2: drop target marked, Undo "Move Setting", badges 1:Screen Mode Type 2:Screen Resolution after redraw; Undo puts it back. Rally saved diff: one `rid` line moved; Unity also drops old fields `IsActive`, `isDefaultValuesPreGenerated`, post-exposure fields (removed by tickets 02 and 05, not 08a) | LIB/Modules/Settings/Editor |
| 6 | PLAY | PASS | bc68c0f2 | Rally and Lab: mouse click on row 2's tick box: row fades at once (rally-760-untick-zoom.png), Undo "Leave Setting out of game"; Rally saved diff = only ScreenModeSetting `IsEnabled: 1 -> 0`; Undo back to 1, saved diff empty | LIB/Modules/Settings/Editor |
| 6b | OWNER | OWNER | bc68c0f2 | Real OS mouse for tick and drag (see CHECK-REPORT walk) | LIB/Modules/Settings/Editor |
| 7 | TEST | PASS | bc68c0f2 | SetupStatusTests (5): none, preloaded, one not preloaded, two none preloaded, two one preloaded | LIB/Modules/Settings/Editor |
| 8 | LOOK | PASS | bc68c0f2 | rally-760-lower.png: cards 3-5 titles and controls as approved-lower-cards-760, every control greyed. Card 3 says "Comes in a later ticket" as text; cards 4-5 say it on hover (disabled button answers Unity's tooltip event with it) | LIB/Modules/Settings/Editor |
| 9 | REVIEW | PASS | 0295d36c | CHECK-REPORT.md "Review (checker B)": names, coupling, null, events; lint 0/0; largest file 151 lines; no new warnings (the :last-child one fixed) | LIB/Modules/Settings |
| 6.7 | BUILD (compile) | PASS | fe5532c0 | GmStrangerTest (6000.7.0b4) with library at fe5532c0: Settings.Editor.dll fresh, 0 errors, no compile warnings (only a video-import note and "FSR4 not available on this device"); clone put back to f26b9950. 0295d36c changes one call inside a method, no new API | LIB/Modules/Settings |

Suite (Lab, Unity 7): EditMode 88/88, PlayMode 6/6. Lint since 0d314723: 21 files, 0 errors, 0 warnings. Compile fresh: Lab (Settings, Settings.Editor), Rally (Settings.Editor).

Checker B (library 0295d36c): rows 4, 5, 6 replayed in Rally after the fixes through Unity key and mouse events (search "fov" 1 row, Display tab, drag swaps rows 1-2, Undo, tick fades row 2, Undo), each redraw within 1 s with Unity in the background. Rally Registry restored byte for byte. EditMode 89/89 (Lab). PlayMode not rerun: the command returned no output twice; checker B changed Editor code only. Lint 21 files 0/0.
