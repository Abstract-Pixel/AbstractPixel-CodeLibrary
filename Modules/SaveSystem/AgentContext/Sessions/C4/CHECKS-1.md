# C4 checks, checker 1 (Opus low)

START-READ: about 60k. Library HEAD at start 7faf43ae. Probe: scratchpad `Chk.cs` (opens a docs window at 2x, scrolls a block into view, sends Editor mouse events with `EditorWindow.SendEvent`, grabs). Not saved here.
Dialog pressed: "Scene(s) Have Been Modified" (Minimal Game, left by the builder's staging) -> Don't Save.

## State
| Check | Result | Evidence |
|---|---|---|
| Docs EditMode tests | PASS 106/106 | `unity command test run --mode editor --filter AbstractPixel.EditorModules.Documentation.Tests.Editor --filter-type Assembly` |
| Save EditMode tests | PASS 490/490 | same with `AbstractPixel.SaveSystem.Tests` |
| Row 16 grep | PASS | `grep -rln "Save\b\|SaveSystem" EditorModules/Documentation --include=*.cs --include=*.uss` outside Tests: no hits |
| Row 16 non-save reuse | FAIL -> BUGS.md B1 | No Scenes or GM page uses the try-it or step-through block (grep `DocsTryIt\|DocsStepThrough` outside SaveSystem: engine only). The Scenes status demo uses `DocsChipPanel`. |
| Code quality (engine files touched) | PASS with note | No `var` in engine or Save docs code. `MarkdownParser.cs` is 610 lines, but it was 606 before C4 (old). `DocsWindowBase.cs` 403 (400 before C4). |

## Area 1: try-it (rows 8, 8b, 9)
| Row | Result | Evidence |
|---|---|---|
| 8 | PASS (PLAY, Editor events) | save-data page at 760 px 2x. Real clicks on lesson tab, way tab and Run for all 6: `stills/k1-sheet-a.png`, `k1-sheet-b.png`, `k1-sheet-c.png`, `k1-tryit-3-run.png`. Each Run gave the right result: kept 70 / lost (100) / saved Ann / could not read Vector3 key / upgraded to v2 / not upgraded. |
| 8b | PASS | Lesson and way tabs are one joined row each, chosen tab lit; code shown above Run per way, C# coloured; JSON coloured (keys, strings, numbers, brackets). Note: long code lines scroll sideways at 760 (comment cut), fine. |
| 9 | PASS | `stills/k1-scene-status-pair.png` (builder's before vs mine): same chips, same status box. |

## Area 2: step-throughs (rows 10, 10b, 24) - PARTLY
| Row | Result | Evidence |
|---|---|---|
| 10 / 10b at 760 | PASS | "What is saved where", 7 steps, 6 frames per step every 120 ms after a real Next click: `stills/k2-save-760-sheet.png`, `k2-save-760.gif`. Mid-move: the .tmp chip slides from memory into the save folder, the old file slides to Backups; nothing overlaps. Live data stays in memory the whole time. Story matches `Runtime/Storage/DiskStorageService.cs`: temp file is `path + ".tmp"` in the SAME folder (line 79), flushed (247), then `File.Replace(temp, path, backup)` (213). The ticket's "separate temp folder" was not the real code; the page is right to follow the code. |
| 10 at 1200 | NOT DONE | for checker 2 |
| 24 (6 step-throughs on load-order, startup, switch-profile, autosave, forget, upgrade) | NOT DONE | for checker 2 |

## Area 3: history row (rows 14, 14b, 19) - PARTLY
| Row | Result | Evidence |
|---|---|---|
| 14 "N earlier" | FAIL -> FIXED (63285af9) | Before: the button read "4 ear..." at 760 AND 1200 (`stills/k3-hist-bars.png`, `k3-hist-1200-bar.png`). Fix: `.docs-trail-more { flex-shrink: 0; }` in Docs.uss. After: "2 earlier" in full at 760 and 1200, page name cuts with "..." instead (`k3-fix-bars.png`, `k3-fix-1200-zoom.png`). At 480 the toolbar collapses and the history hides (by design). |
| 14b no overlap | PASS at 480/760/1200 | same stills |
| 19 hover/drag/reopen, separator colour, edge line-up | NOT DONE | for checker 2 |

## Areas 4 and 5 - NOT DONE
Rows 12, 20, 21 (header, tints, panels) and 13, 25 (word card hover, Console link click): for checker 2.

## Surprises
None new from what I checked.

## ctx
after area 1: 165k; after area 3: about 215k. Stopped before WRAP_AT.

## Handover
Left for checker 2: row 10 at 1200; row 24 frame sheets (6 step-throughs, `<!-- steps "name" -->` on save-data, set-up-a-project, save-slots, save-files, remove-for-good, migration); row 19 real hover/drag/reopen; rows 12, 20, 21, 13, 25; BUGS.md B1. Trap: a click below the window edge does nothing (scroll the button into view first).
