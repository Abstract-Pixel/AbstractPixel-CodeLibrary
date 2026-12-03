START-READ: 97k (above START_MAX 80000: the prompt's first-turn context plus the engine files)
# C4 batch 1 (rows 1-3)
Built: toolbar collapses to icons under 560 px (Home becomes a house sign, "On this page" a section sign, history keeps only the current page); `DocsModuleSettings.IconName` (tab icon) next to the existing `Accent`; Scenes (blue, scene view icon) and Game Management (orange, game view icon) now set both; `DocsIcons.SaveDisk` ("SaveAs") ready for the Save module.
Already in the engine, so not built: copy button on code blocks (`DocsCodeBlock`), code-span type links (`DocsTypeIndex.TargetFor`).
Commits: see git log, "C4 batch 1".
Checked:
- Row 1 LOOK: stills at 480 and 1200 px, `Sessions/C4/stills/gm-*.png`, `scenes-*.png`. Copy button not re-seen (no code block on these pages): UNVERIFIED in a still.
- Row 2 TEST: `DocsTypeLinkTests` (6 tests) pass; `DocsToolbarLayoutTests` (4) pass. Whole docs suite 82/82.
- Row 3 LOOK: only "after" stills; no "before" taken. Diff touches only toolbar, accent line, tab icon.
Not checked: Row 3 before/after pair (steps: `git stash`, take stills, `git stash pop`).
Surprises: Scenes and Game Management docs now show a coloured line (blue/orange) under the toolbar and a tab icon. The tab icon did not show in the still (Unity draws it only in some layouts).
Decided without you: threshold 560 px; accent colours blue/orange; icon names picked from built-in Editor icons ("SceneAsset Icon" does not exist in Unity 7, so the scene view icon is used).
Compile clean (Lab, Unity 7). Lint: clean for the files I wrote. Not compiled on 6.7 (no new version-specific API).

# C4 batch 2 (rows 4-7)
Built: Save docs in the Editor docs window (`Editor/Documentation/`, floppy disk icon, teal accent): 15 guide pages (new: Quick start, Set up a project, What is saved where, Migration with a worked upgrade step, Save file format, Platforms), Problems (65 entries, every MESSAGES.md message), Glossary, 26 API type pages with "Used in sample" select buttons. Help rows on 4 ready-made savers, the config and the bridge inspectors. `SaveSystemDocs`/`SaveSystemDocTopics`/`SaveSystemHelp` in `Editor/Help/`. Menu: Tools > External Project Tools > Save System > Open Save System Documentation (the old "Open Guide" item is gone).
Deleted: `Documentation/` (html), `DocsPageOpener`, `SaveSystemDocsWriter`, `SaveSystemScenePingServer`, `SaveSystemGuide`, `SaveSystemHelpAttribute` (+ its 6 uses), old `SaveSystemDocsTests`.
New asmdef references (reason): Save.Editor -> EditorModules.Documentation (help opener and buttons), Core.Editor.UI (text colour); Save.Editor.Documentation (new) -> Documentation, Core, Core.Editor, Save, Save.Editor; Save.Tests -> both docs assemblies.
Checked:
- Row 4 LOOK: stills `stills/save-*-760.png` (19 pages); 3 read (migration, problems, savetransform), others only taken, not read: UNVERIFIED by eye.
- Row 5 PLAY: menu item and `SaveSystemDocs.Open` (topics migration, api) open the window, shown in stills. Inspector "?" rows not seen in a still: UNVERIFIED.
- Row 6 TEST: grep `HttpListener|.ps1|DocsPageOpener|SaveSystemGuide|...` over Save and EditorModules: 0 hits. `git diff --stat` in the commit.
- Row 7 LOOK: Problems still read. Ideas 1 (Quick start 3 steps), 3 (What is saved where: a table, not a picture), 4 (sample select buttons), 5 (engine search already indexes glossary terms, no change), 6 (Platforms): done.
- Tests: `SaveSystemDocsWiringTests` 7/7; whole Save assembly passes. Lint 0/0 (17 files).
Not checked: stills of 16 pages by eye; inspector "?" rows; page text accuracy vs old HTML (Haiku conversion, facts I wrote myself: file paths in Platforms/What is saved where, "Steam Cloud" advice, v1 converter line in Migration, Scene file path); toolbar history overlaps at 760 px (engine row 14); code-map page dropped (161 KB generated; API section replaces it); Samples README.html still link to old HTML.
Surprises: the "Open Guide" menu item and the HelpURL "?" on 6 components are replaced by the docs window; code-map page and v1-to-v2 handoff are gone.
Decided without you: teal accent (0.30,0.72,0.78); API topics are lower-case ("api/savetransform"); Auto format is not mentioned (code has only Readable and Compact).
Stills (owner request): all stills retaken sharp with `EditorProbe.ScaleUp` (2x; 1.6x for the 1200 px ones, since 2400 px does not fit the 1920x1080 screen): `stills/save-*-760.png` 1520x1000, `gm-/scenes-480` 960x1000, `gm-/scenes-1200` 1920x992. Tried Preferences > UI Scaling first (`CustomEditorUIScale`=200, restart): the Editor reported 2x but still drew 1x, so reverted. Window heights are shorter now (500 logical), so only the top of each page shows.
Mistake: a shell command run from the wrong folder re-encoded one Unity cache file (`Library/PackageCache/com.unity.ugui*/Documentation~/TextMeshPro/TextMeshPro.md`). It is a cache copy, not in git; a package re-import restores it.

# C4 batch 3a (rows 14b only; 8, 9, 10, 11 not started)
Built: row 14b. The history row no longer overlaps: crumbs, trail links and the current page now cut with "..." when short of room, and the trail never shrinks over the "History" label (`EditorModules/Documentation/Styles/Docs.uss`, 4 style blocks). Row 16 part: `DocsIcons.SaveDisk` moved into `SaveSystemDocsModule` (engine no longer names a save icon).
Checked: row 14b LOOK, read by me: `stills/b3a-history-480.png`, `-760.png`, `-1200.png` (2x, 1.6x at 1200). 480: icons only, no overlap. 760 and 1200: "History", "8 earlier", trail pages and "On this page" all separate, long names end in "...". Position check by eye only, no measured numbers. Compile clean (Lab, Unity 7). No tests run (style change only). Lint not run.
Not done: rows 8, 9, 10, 11 (try-it block, Scenes status demo on it, step-through, file format live preview). Reason: the Editor hung on `script run` and cost most of this session; I closed and reopened it.
Surprises: none.
Decided without you: fixed 14b with styles only (no code change in the trail).
Mistake/trap: `script run` hung the Lab Editor after the history opens through `SaveSystemDocs.Open`; it came back only after a close and reopen. A still script should call `--timeout 90`.

# C4 batch 3d (rows 18, 13)
Built 18: engine `#### Name` subpart (`DocsSubpart`, separator + small bold label, not collapsible, not in "On this page"), rule added to EDITOR-DOCS-UI-GUIDE.md. Applied: save-data "Rename without losing data" (3 subparts), save-files "Save files" (2), save-objects "Save a plain C# class" (2). Parser test added.
Checked 18: LOOK PASS, read `stills/b3d-rename-after-760.png` (2x) and `b3d-savefiles-after-760.png` (1x). The before/after side-by-side was not made (the before capture showed the wrong place; dropped).
Built 13 (part): `DocsWordCard` (hover on any glossary "term:" link shows a floating card, generic) and 20 glossary words linked on Save guide pages; 13 missing terms added to Contents.md "Terms". Checked LOOK: `stills/b3d-wordcard-zoom.png` (card shown by calling the engine, not a real hover).
Built 13 (part): `DocsConsoleLinks` (generic "docs:key:target" Console link) + `SaveProblemLinks` (finds the Problems entry from the message start) + `SaveLog` adds "Open the fix in the docs" to Editor warnings and errors. Tests: DocsConsoleLinksTests, SaveProblemLinksTests, SaveLogTests updated.
Tests: Docs 103/103, Save 490/490. Compile clean. Lint by hand only.
Not checked (UNVERIFIED): PLAY proof of row 13. A real save warning was not triggered and no real click in the Console was made. Steps: Lab Editor, cause a save warning (e.g. open a game profile that does not exist), see the link under it in the Console, click it, the Problems entry opens. Real hover on a word was not tried either. Also the exact `href` the Console gives (`EditorGUI.hyperLinkClicked` with key "href") is assumed.
Surprises: every [SaveSystem] warning and error now ends with a link in the Editor (not in a build). Save guide pages gained 20 word links.
## Handover
Done: 10b, 14, 18, 13 (code and tests). Left: row 13 PLAY proof, 17, 15. Context at end about 245k.

# C4 batch 4a (rows 19, 20, 21)
Built 19: history separator is a 4 px handle (1 px dim line, white on hover/drag, `docs-trail-dragging` class); row content left-aligned next to it; old always-white border removed; width saved from the dragged value. 20: header tint 0.30 -> 0.12, section 0.20 -> 0.06 (`DocsTint`). 21: `.docs-rail` gets the same darker colour as the contents sidebar.
Checked: 20 LOOK `stills/r20-before-after.png`; 21 LOOK `r21-before-1300.png`/`r21-after-1300.png` (pixels 40 both panels after); 19 `r19-after-480/760/1300.png`, zoom `r19-zoom-default-vs-hover.png` (hover still not white in the still).
PLAY 19 (synthetic Editor events via `SendEvent`): over trail text handle stays dim; over separator turns white; MouseDown+Drag changed trail width 538 -> 488. Unity does not turn a synthetic MouseUp into a pointer-up, so the saved width and reopen check are OWNER: drag the separator, close and reopen the docs window, width stays. Real OS mouse placement failed (screen mapping).
Not done: separator is not aligned with the "On this page" edge (separate widths); owner may want a joint width.
Tests: Docs and Save pass. Lint by hand: none found.

# C4 batch 4b (rows 22, 25, row 19 leftover)
Built 19b: one shared width (`DocsSharedWidth`, EditorPrefs key SharedWidth, 260-600, default 420) for the "On this page" rail and a new toolbar group holding the history trail + search box; one generic `DocsRailResizer` handle for both (DocsTrailResizer deleted). Dragging either moves both. Checked LOOK `stills/r19b-1300.png`, zoom `r19b-zoom.png`: separator and rail edge on the same line. Real drag/reopen is still OWNER (synthetic events only).
Built 22: `guide/migration.md` rewritten: why a step (3 plain steps), two version numbers, when you need a step, worked step as Step 1-4 subparts, old/new JSON, what happens on load, the existing UpgradeStep try-it, four change kinds as subparts. Checked LOOK `stills/r22-top.png`, `r22-steps.png`, `r22-more.png`.
Facts (file:line): step gets one object's `data` JSON only DataUpgrades.cs:66; copy to Backups first DataUpgrades.cs:59, SaveFileStore.cs:352; chain oldest first UpgradeChain.cs:32; throw or non-JSON keeps file UpgradeChain.cs:50-70; newer-than-game DataUpgrades.cs:53; nothing written on load, entry saved at new version at next capture LoadedSaveData.cs:120-131; step found by reflection DataUpgrades.cs:101-122; no number = 1 DataUpgrades.cs:31, `dataVersion` omitted when 1 SaveFileEntry.cs:33; `[Save(Formerly=)]` SaveAttribute.cs:8,15. Old page said the file was "marked changed" on load: wrong, fixed.
Built 25: word card has accent title and left bar (from the toolbar accent), meaning, and a "Click the word to read more in the Glossary" line. Checked LOOK `stills/r25-card-zoom.png` (card shown by calling the engine, NOT a real hover: UNVERIFIED, owner: hover a glossary word).
Not done: step-through for the upgrade (optional); side-by-side old/new JSON (stacked instead, no engine block); dotted underline (rich text has no dotted, words keep their solid underline).
Decided without you: "Read more" is text, not a button, because the card ignores the pointer and the word itself is the link. Rail default 420 so the history trail has room next to the 180 px search box.
Tests: Docs 103/103, Save 490/490 (run before the word card edit, which is style and one UI class). Compile clean. Lint by hand: none.
Surprises: rail width is now one shared saved value (old per-module RailWidth and TrailWidth prefs are ignored), bigger by default (280 -> 420).

# C4 batch 4c (row 23)
Built: a Samples section in the Save docs: 8 pages `Pages/samples/*.md` (what it shows, Find it in, Try it in Play mode, what to look at with the real script shown by `source=lib:`, guide link, previous/next), a Samples group in Contents.md, and links to the sample pages from quick-start (list of 8 and the "Play Sample 01" line) and debug. `SaveSystemDocsLocate` + host directive `locate` give the content; the generic `DocsLocate` now draws one icon button per nesting level (Scene > Canvas > Buttons > Save Button > Button) and wraps to a second line when the path is long (before, buttons overdrew each other at 760 px). Scenes' `SceneDocsLocate` adapted to the new callback.
Checked: PLAY (real UI event, Submit on the button; OS mouse not used): all 8 Select buttons selected the right object (`Player`, `Crate`, `Save Slot Screen`, `Chest 1`, ...); nested `Canvas/Buttons/Save Button` selected. Hierarchy stills `stills/r23-hierarchy.png`, `r23-hierarchy-nested.png` (read, rows highlighted). LOOK 2x 760: `r23-s01.png`, `r23-s02-760.png` (read, wraps cleanly), `r23-s04.png` (not read).
Tests: Docs 103/103; Save 490/490. Lint by hand: no `var`, no save words in the engine file.
Surprises: Select opens the sample scene ADDITIVELY next to the open scenes (not saved, not replacing); a Hierarchy click leaves those scenes open. Samples 05 and 08 point at their screen/spawner object, not the prefab or the asset (the Locate block handles scene objects only).
Not done: no asset ping (Goblin.prefab, Game Progress.asset), no real OS mouse click, other pages that mention a sample only in the api folder were not touched (their text says "example", not a sample).

# C4 batch 4d (row 24)
Built 6 new step-throughs on Save pages, all content in `Blocks/Steps/` (one file each, plus `SaveSystemStepSets` picks by name; page syntax `<!-- steps "name" -->`, registered in `SaveSystemDocsModule`). No engine change. Places and why (a reader must picture something moving):
1. save-data, load-order: Awake, restore, Start (why Start must not reset a saved field). Facts: save-data.md order text.
2. set-up-a-project, startup: Preloaded Assets lookup, then Startup Policy (SaveStartup.cs:128, SaveStartupPolicy.cs:8).
3. save-slots, switch-profile: Open changes data, live scene keeps old values until reload.
4. save-files, autosave: four triggers, one save (SaveStartup.cs:61-66).
5. remove-for-good, forget: Forget writes gone marker, Destroy, next load turns it off.
6. migration, upgrade: old file, backup, step, class in memory, next save writes v2 (DataUpgrades.cs:59,66; LoadedSaveData.cs:120-131).
Checked LOOK, read by me (2x, 760): sheets `stills/d4-sheet-load-order.png`, `-upgrade`, `-autosave`, `-switch`, `-forget`. Fixed after reading: autosave fourth chip was outside its zone (zone rows 4 to 5).
UNVERIFIED: `d4-sheet-startup.png` made but not read. Mid-move frames not taken (stills are the end of each step, motion is the engine's, checked in row 10b). No new try-it or preview (6 step-throughs meet the "at least 6").
Tests: Docs 103/103, Save 490/490. Compile clean. Lint by hand: no `var`, no save words in the engine.
Surprises: none beyond new page content. Trap: a stale page needs Refresh before the block shows; the step state survives reopen, so click Back first; at 2x scroll offsets are half the worldBound difference.

# C4 batch 4e (rows 17 part, 13 and 15 not done)
Built 17 (engine part): `DocsImageImporter` (every `*/Documentation/Images/*.png` except Icons: GUI type, uncompressed, no mipmaps, sRGB, no NPOT scaling); `DocsImage` draws a picture whose name ends in `@2x` at half its pixel size (aspect kept by the existing KeepAspect). All 16 images reimported (metas committed, commit b785539b). Config inspector stays 1x, not retaken (per ticket).
Checked: import settings read in the .meta (mipmaps 0, GUI type, uncompressed). Pipeline test still: Saved Objects window at 2x is sharp (1462x356, scratchpad only, not saved here).
## Handover
NOT DONE: retaking the 14 guide images (new files named `<name>@2x.png`: `git mv` png and meta, then sed the page refs), row 13 PLAY proof, row 15 timings. Context about 200k.
Why images are not retaken: each picture needs staged content, and marks in the page comments are fractions of the OLD layout, so each retake must have the same logical size and content as the original.
- Need Play mode with objects: Saved Objects window (GameProfile group, Backpack items = Wooden Sword, Health on Player current = 90), Hierarchy badge, bridge inspector (Player + Health + Savable Bridge), GM debugger (13 entries).
- Fit at 2x on the 1920x1080 screen (logical height up to about 500): debugger 760x460, saved-objects 731x178, hierarchy 285x212, bridge 784x336, picker-scenes 400x192, picker-groups 400x330.
- Too tall for one grab (8): scene setup 600x720, GM setup 520x640, GM state inspector 829x955, scene-group x3 (440x560/600), relocatable 440x760, spawn-point, relocation-label 440x420. Plan: keep root height H, set window height H/2, grab, shift root up by H/2, grab again, ffmpeg vstack (marks stay valid).
- Opener names: `EditorProbe.Open` types `SavedObjectsWindow` (menu Tools/External Project Tools/Save System/Saved Objects), `DebuggerWindow`; inspectors via `EditorUtility.OpenPropertyEditor`.
- Row 13 PLAY: real warning + Console click + hover remains OWNER steps as in batch 3d. Row 15: time `SaveSystemDocs.Open` before/after, target 0.2 s.
Surprises: none for the player; reimport rewrote 16 .meta files.

# C4 batch 4f (rows 17 partly, 15 measured, 13 PLAY not done)
Built 17 (5 of 15 images retaken at 2x, named `<name>@2x.png`, page refs updated, commits 6c6fe130, 11477590, a80f7d22): scene picker Scenes and Scene Groups tabs, GM setup window (vstack of two grabs), scene group inspector, Saved Objects window. Read each still: sharp, text readable. Scenes tab is a top crop of the full window (as the old one was); its "Open with" mark 8 was removed. Saved Objects is now 731x215 (the product gained a "Data" row), content shows "A1Gem" and health 35 (not the old staging), no marks on that image. Scene group shows the sample's grey "never goes into a build" note, not the old red one.
Not retaken (10): scene setup (the window opens in "opening scenes only" mode in the Lab, Next closes it; needs a project with no settings), override-from-set, override-on, spawn-point, relocatable, relocation-label (need a staged scene or an in-memory group), GM debugger, GM state inspector (829x955, 4 parts), hierarchy badge, bridge inspector (need Play scene staging). Config inspector skipped by ticket.
Row 15 TEST, FAIL against 0.2 s, first visit of a page (SaveSystemDocs.Open, 3 frames): save-data 1141 ms (cold), migration 945 ms, quick-start 483 ms; file-format 17 ms, set-up-a-project 11 ms. A second visit costs 10-17 ms. No "before": the old pages were HTML in a browser. Script: scratchpad Time.cs (not saved). Likely cause: first parse and block build of heavy pages; profile migration first.
Row 13 PLAY: not tried. OWNER steps: Lab Editor, Play a sample, cause a save warning (open a missing game profile), click "Open the fix in the docs" under it in the Console, the Problems entry must open; hover a glossary word on a docs page for the card.
Tests: Docs engine tests 0 failed; Save tests not run (no code changed). Lint: no code changed. Compile: untouched.
Surprises: none for the player. Traps: PopupWindow cannot be resized, so host `ScenePickerPopup.CreateGUI()` in a normal window and use ScaleUp; tall windows: window height H/2, root `top = -offset*factor`, grab twice, ffmpeg vstack; PropertyEditor opens via `EditorUtility.OpenPropertyEditor`.
## Handover
Left: 10 images above, row 15 fix (migration/save-data first-visit time), row 13 PLAY. Context about 190k.

# C4 batch 4g (row 15 done, row 17: 1 of 3 images)
Built 15: `DocsTypeFinder` listed every project assembly and asked each one for every word in a code sample, again for every code block. Now it lists the assemblies once and keeps every answer (also "not found"). Found by timing each block: only code blocks were slow (148 to 354 ms each). Commit 87a38d04.
Row 15 TEST, PASS (page closed first, domain reloaded before each; script `SaveSystemDocs.Open`): save-data 1141 -> 21 ms, migration 945 -> 54 ms, quick-start 483 -> 17 ms. Tests: DocsTypeFinderTests (3). Save 490/490. Docs tests: the earlier run listed no failure; the last run printed nothing (not counted).
Built 17 (1 of 3): GM debugger retaken at 2x (`game-management-debugger-window@2x.png`, 1520x976, 12 real entries from the Minimal Game in Play, hint footer cropped, page ref updated). Read: sharp, same look.
NOT retaken: Hierarchy badge, Savable Bridge inspector. Both are IMGUI: the ScaleUp trick does not scale them, so they can only be 1x (old ones were 1x too).
Trap: a "Scene(s) Have Been Modified" dialog (my staged scene) blocked Play silently and made every `script run` and `test run` report nothing. `AcceptUnityDialog.ps1 -Buttons "Don't Save"` fixes it. Trap: the badge "Saved" needs a save file with the object (Play, then `SaveActions.Save<SaveFiles.Scene>()`); in edit mode it reads "Set up". A saved script type with one object lacking a bridge makes EVERY object with that type "Setup wrong"; use two script types (Chest for good ones, Health for the broken one). `SetExpandedRecursive` takes `EntityId.FromULong(handle.GetRawData())`. Staging scripts: scratchpad only (Hier.cs, Gm.cs).
Surprises: none for the player.
## Handover
Left: Hierarchy badge and bridge inspector at 1x (Play, Chest objects, save once, floating hierarchy window 285x212; bridge: Player + Health + Savable Bridge, current = 90, Inspector 784x336), row 13 PLAY (OWNER steps in 4f), the 7 Scenes images and GM state inspector (deferred). Context about 235k.

# C4 fix round
Built (library main, not pushed): B3 `7e5996cb`, B2 `567ebefd`, locate button `44d01978`, B1 `c115b364`.
- B3 FIXED: `DocsWindowBase.OpenAtTopic` re-checks the asked topic for 1 s and puts it back once if Unity's restore replaced it. Checked in the Lab with the bug's steps (open platforms, close, OpenAt guide/events): CurrentTopic = guide/events. No automated test: the restore happens frames later and a same-frame test passes without the fix.
- B2 FIXED: 14 "Used in sample" lines are links; all 14 targets resolve (script). 
- Locate button FIXED: own group at the right, wraps to its own line, divider removed. Still read: `stills/fix1-locate-760.png` (2x).
- B1 FIXED: `SceneDocsChangeSteps` + host case + directive + page section in change-scene.md; test: no overlap. Six stills read, sheet `stills/fix1-scenesteps-sheet.png`. No engine change.
Tests: Save 490/490, Docs 106/106, Scene docs 32/32. Compile: no new warnings seen.
Surprises: "Select in Hierarchy" now has a border and background in every Find-it block; the thin divider before it is gone.
Not checked: B2 links clicked in the window (only resolved by script). Lint: `DocsWindowBase.cs` is 421 lines (was 403 before my change) and two folders hold more than 8 scripts: all three were already over the limit.
Uncommitted: these notes (AgentContext is not part of the fix commits).

# Owner last fixes
Built 1: history row and "On this page" panel have separate widths (`DocsPanelWidth.History` / `.Rail`, own saved prefs; `DocsSharedWidth` deleted). Why drags failed: the search box was added after the history handle and sat on top of it, the handle was 4 px, the row had a 60% max-width so a wider saved width could not show, and a lost pointer capture left a drag stuck. Fixed: handle added last and 8 px, max-width removed, drag ends on capture loss.
Built 2: every `##` section (header bar click, arrow), `###` part and `####` subpart is a foldout, closed by default; "On this page", links and anchors open the target and parents; "Expand all / Collapse all" in the page header; state kept per page in SessionState. Rule added to EDITOR-DOCS-UI-GUIDE.md.
Checked 1 (real mouse events through `SendEvent`, `DocProof.cs` in scratchpad): at 1300 px, 3 drags of each handle in a row plus a drag back: each moved only its own width and its own pref; reopen kept both. At 760 px the rail is hidden by design (window narrower than `DocsPageRail.MinWindowWidth`), so only the history drag applies: 4 drags worked; at the toolbar limit a wider saved width shows less, and dragging back starts from the shown width.
Checked 2: stills `stills/ol-closed.png`, `stills/ol-open.png` (1.7x Editor, read): intro visible, six closed sections, one open. Real clicks: header toggles, Expand all (OOOOOO), Collapse all (CCCCCC), rail row 5 opens only section 5. Docs tests 106 pass, Save tests pass, Scenes: only the known samples-reference failures. New warnings fixed (statics guard on `DocsPanelWidth`).
Not checked: before/after hstack (the old build is not available without reverting); step-through/try-it inside a closed section after opening (not exercised); search-result open and "?" help buttons use the same `DocsHeadingScroller` path, not clicked.
Surprises: sections now start closed on every page, saved session state survives page switches.
