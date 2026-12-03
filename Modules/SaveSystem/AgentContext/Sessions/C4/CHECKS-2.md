# C4 checks, checker 2 (Opus low)

START-READ: about 100k (over START_MAX 80k: the session opened with a large system prompt). Library HEAD at start 63285af9; my commit 406cdc0f.
Probe: scratchpad `Chk.cs` (checker 1's probe plus `Walk`, `Pref`, `CloseIt`, `Topics`, `OpenOnly`, `Refresh`). Real input = `EditorWindow.SendEvent` MouseMove/MouseDown/MouseDrag/MouseUp. Not saved here.
No Unity dialogs pressed. Stills: 2x at 760 (window 760x520 points), 1.6x at 1200 and 1300.
Trap: right after the docs window is closed, the first OpenAt shows the last page read, not the topic asked for (bug B3). Call Show twice when taking stills.

## Area 1: pages and wording (rows 4-7, 11, 22)
Read as a new developer: every guide page I needed (save-data, migration, set-up-a-project, save-slots, remove-for-good, save-files, what-is-saved-where, file-format, platforms), Glossary, the top of Problems.

| Row | Result | Evidence |
|---|---|---|
| 22 upgrading page | PASS after fix | Why first (numbered 1-3), two version numbers, when you need a step, Step 1-4 subparts, old/new JSON (stacked, not side by side), four change kinds as subparts, UpgradeStep try-it, upgrade step-through. Missing: WHY the old name is text. Fixed in 406cdc0f (one bullet: the old field no longer exists in code, text is the only way to name it) and the confusing "does not write the old name 'to replace it'" bullet reworded. Still `stills/c2-r20-21-1200.png` shows the new bullets. |
| 4-7, 11 wording | PASS after fix | What is saved where had wrong example paths: fixed in 406cdc0f (see facts 14). Other pages read clean. |

Facts checked against the code (15; 1 wrong, fixed):
1. dataVersion left out of the file at 1 (migration:26) - `Runtime/Data/SaveFileEntry.cs:33` DefaultValueHandling.Ignore. OK
2. Backup in `Backups/before-PlayerData-v1-to-v2/` (migration:111) - `Runtime/Upgrades/DataUpgrades.cs:59`, `Runtime/Storage/SavePathGenerator.cs:74`. OK
3. An existing before-upgrade copy is never replaced (migration:28) - `Runtime/Storage/SaveFileStore.cs:334`. OK
4. `FromDataVersion`, `Upgrade(string json)` (migration:81,90) - `Runtime/Upgrades/UpgradeStep.cs:12,15`. OK
5. A file newer than the game is not saved over (migration:117) - `DataUpgrades.cs:52-55`. OK
6. A failing step leaves the file, names file, class, version (migration:120) - `DataUpgrades.cs:65-71`. OK
7. SaveAll writes only a changed file (save-data:90) - `Runtime/Core/LoadedSaveData.cs:121-131`. OK
8. Restore between Awake and Start (save-data:35-46) - `Runtime/SavedObjects/SavableBridge.cs:17` (order -10000), `:188-192` (registers in Start). OK
9. OnRestored exception logged, data kept (save-data:172) - `LoadedSaveData.cs:317`. OK
10. Autosave boxes off by default (save-files:96-97) - `Runtime/Config/SaveSystemConfigSO.cs:51-60`. OK
11. Editor format Readable, build Compact (file-format:20-21) - `SaveSystemConfigSO.cs:30,34`. OK
12. Create Config menu path and `Assets/Settings/SaveSystem` (set-up-a-project:9,14) - `Editor/Config/SaveSystemConfigCreator.cs:10`, `Editor/Config/SaveSystemConfigFinder.cs:11`. OK
13. `SaveFiles/` and `DebugSaveFiles/` (platforms:11-12) - `Runtime/Storage/DiskStorageService.cs:21-22`. OK
14. What is saved where paths - WRONG: said `GameProfiles/1/...` and `Scenes/Forest.json` and "Backups next to them". Code: profile folder is the game profile ID (6 characters, real disk `DebugSaveFiles/GameProfiles/32690a/`), scene file is `Scenes/<scene>/<file>`, one top-level `Backups/` (`SavePathGenerator.cs:30-42,65`). Fixed 406cdc0f. Its ISaveIn link also pointed at Save objects; now Choose where data goes.
15. Default profile name "Game Profile" + number, folder ID length 6 (save-files:93-94) - `SaveSystemConfigSO.cs:18,21`. OK

## Area 2: step-throughs (rows 10 at 1200, 24)
Each walked with real Next clicks from step 1; a frame 90 ms after each click (mid-move) and one at rest. Sheets read by me.

| Row | Result | Evidence |
|---|---|---|
| 10 at 1200 | PASS | `stills/c2-r10-sheet-1200.png` (7 steps, mid-move: .tmp slides memory to save folder, old file slides to Backups; nothing overlaps; live data stays). |
| 24 load-order (save-data) | FAIL -> FIXED (406cdc0f) | Start() chip sat below the "Your script" frame (zones 3 rows, chip on row 4). Zones now 4 rows. After: `stills/c2-r24-sheet-load-order.png`. Story matches SavableBridge (fact 8). |
| 24 startup (set-up-a-project) | PASS | `c2-r24-sheet-startup.png`. Config slides Player Settings -> Save system, profile opens, first scene. Matches `Runtime/Core/SaveStartup.cs:30` (BeforeSceneLoad). |
| 24 switch-profile (save-slots) | PASS | `c2-r24-sheet-switch-profile.png`. Scene keeps old coins until reload; matches the page warning. |
| 24 autosave (save-files) | PASS | `c2-r24-sheet-autosave.png`. Four triggers, focus lost -> Save -> progress.json. |
| 24 forget (remove-for-good) | FAIL -> FIXED (406cdc0f) | Mid-move the destroyed coin slid from Running game through the "gone: true" chip into Next load (overlap, and it told the wrong story: the reloaded coin is a new one from the scene file). Now a new chip fades in under Next load. After: `c2-r24-sheet-forget.png`. |
| 24 upgrade (migration) | PASS | `c2-r24-sheet-upgrade.png`. Backup first, step reshapes, PlayerData in memory, next save writes v2; matches fact 2 and `LoadedSaveData.cs:130`. |
Script check: every Save step set's chips sit inside a zone (only load-order failed). Frames: `stills/c2-frames/b`, `c2-frames/c`.

## Area 3: history and look (rows 19, 12, 20, 21)
| Row | Result | Evidence |
|---|---|---|
| 19 hover trail | PASS (PLAY, Editor events) | MouseDown + MouseDrag on the trail page name (1650 -> 1450): shared width pref unchanged (unset, default 420). |
| 19 separator white on hover | PASS | `stills/c2-r19-zoom-default-vs-hover.png`: dim line, white after MouseMove onto it. |
| 19 drag | PASS | Drag on the separator 1408 -> 1248: width 420 -> 580, trail handle and rail handle moved together. |
| 19 close and reopen | PASS | After Close and reopen: width 580 kept, handles at the same x (`c2-r19-reopened.png`). |
| 19 line-up | PASS | Toolbar separator centre 1408.0, rail edge 1408-1417.6 at 1.6x: within 1 px in the zoom. |
| 20 gentle header tint | PASS (OWNER for taste) | `stills/c2-r20-owner-vs-now.png` (owner still on top). Pixels at 1200: page (45,45,45), title bar (49,62,64), section heading (47,53,54): low tint, headings lighter. |
| 21 side panels darker | PASS | At 1300: left (40,40,40), page (45,45,45), right rail (40,40,40). At 1200 the rail folds into the "On this page" button (no right panel): `c2-r20-21-1200.png`. |
| 12 Find it in contrast | PASS (look) | `stills/c2-r23-sample01-760.png`: icon + bold names, separators dim. |

## Area 4: samples and subparts (rows 23, 18)
| Row | Result | Evidence |
|---|---|---|
| 23 sample page | PASS (look) | `stills/c2-r23-sample01-760.png`. Note: at 760 "Select in Hierarchy" wraps under the path as plain bold text, with an empty "|" after Health. Owner taste. |
| 23 links from pages that mention samples | FAIL -> BUGS.md B2 | 14 API pages say "Used in sample NN ..." as plain text, no link to the sample page. |
| 23 select click | not redone | Builder batch 4c clicked all 8 Select buttons. |
| 18 rename subparts | PASS | `stills/c2-r18-rename-760.png`: "Renaming a field", "Renaming a class" (third, "Moving from ISavable to [Save]", found by the probe: 3 `docs-subpart`). Rule in `EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md:131-133`. |

## Area 5: guide images (row 17)
| Check | Result | Evidence |
|---|---|---|
| Import settings, all 18 docs images | PASS | Every `Documentation/Images/*.png.meta`: textureType 2 (GUI), enableMipMap 0, sRGBTexture 1, default platform textureCompression 0 (Standalone shows 1 but `overridden: 0`, so the default is used). Rule: `EditorModules/Documentation/Services/DocsImageImporter.cs`. |
| Zoom crop of a retaken @2x image; deferred 1x images not washed out or squished | NOT DONE | for checker 3 |

## Not done (for checker 3)
- Row 13: real Console warning clicked -> Problems entry. Row 25: real hover on a glossary word. Try once with SendEvent, else OWNER steps.
- Row 15: rerun page-open timing once.
- Row 17: one zoom crop of a @2x image; look at the deferred 1x images.
- Code quality row: my fixes are content lines only. The engine and Save docs code was not reviewed by me.
- Console after my compile: not read (wait_compile said FRESH).

## Surprises
- Help-button path (row 5): with the docs window closed, opening a topic shows the last page read instead. B3.
- Every section heading repeats the page's level badge ("Basic Code", "Choices"), see `c2-r23-sample01-760.png`. Owner taste.

## ctx
after area 1: 145k; after areas 3-5: about 200k; after area 2 and B3: 241k. Stopped at WRAP_AT.
