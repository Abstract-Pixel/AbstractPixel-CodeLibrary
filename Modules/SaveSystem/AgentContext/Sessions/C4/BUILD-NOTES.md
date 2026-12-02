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

## Handover
Done: row 14b and the SaveDisk move. Next: rows 8, 9, 10, 11 (then 12, 13, 14, 17, 15 for batch 3b). Nothing built yet for them. Start with row 8: a generic try-it block in `EditorModules/Documentation/Rendering` (no save words), fed by the Save module with three lessons. Row 11: the code has only Readable and Compact formats, so show those two (plus Development build switch) and log that "Auto" does not exist.
Still taking: `/tmp`-style helper scripts live in the session scratchpad, not saved. Stills recipe: `EditorProbe.ScaleUp <SaveSystemDocsWindow> <w> 500 2`, wait 4 s, `Grab`, `Unscale`; open pages first with a one-off script calling `SaveSystemDocs.Open("guide/<page>")`.

Row 17 (orchestrator, for batch 3): the guide images inside the docs pages (`Modules/*/Editor/Documentation/Images/*.png`, including the 4 Save images copied from the old HTML docs) look blurry. Retake them sharp with `EditorProbe.ScaleUp` (2x; see TRAPS.md), update marks if positions move, and check them in a page still. Not started.

# C4 batch 3a part 2 (rows 8-11)
Kept the previous builder's uncommitted work. One bug fixed: SaveSystemSaveSteps.cs had real line breaks inside strings (did not compile); now `\n`. Step 2-4 temp file label split over two lines so it is not cut off.
Row 8 PASS (LOOK/PLAY): stills/b3a2-tryit-l0-v1, l1-v1, l2-v0 read; l0-v0, l1-v0, l2-v1 taken, not read. Real files in Temp/.
Row 9 PASS: stills/b3a2-scene-status-before-760 and after-760 read, identical.
Row 10 PASS at 760 (steps 1, 4, 5, 6) and 1200 (steps 4, 6); overlap rule is the 3 engine tests. A mid-move still could not be caught (edit-time repaint), UNVERIFIED.
Row 11 PASS: b3a2-format-0/1/2 (+ -2-build) 760; two formats and two settings; old Auto reads Compact in a build.
Decided: "Development build switch" is "Running in a build" because the build setting covers dev and release alike.
Tests: docs 90/90, Save all pass. Lint script gave no output for these paths; checked by hand (no var, small files, no save words in engine).
## Handover
Next: batch 3b rows 12, 13, 14, 17, 15. Stills helper lives only in the session scratchpad; Editor window must sit on DISPLAY1 (x=1920) or a game covers it. Reset window scale after stills.

# C4 batch 3b (rows 8b, 12 done; 14, 10b, 18 not started)
Built: DocsTabRow (generic joined tabs) used by try-it lessons and Good way/Common mistake; try-it shows each lesson's C# above Run (lesson takes goodCode/mistakeCode); DocsJsonHighlighter plus DocsCodeBlock.CreateFromText and ```json fences colored on every page; DocsTint colors page header and level-2 headings with the module accent (engine, no save words). Commits: ac27b651 (8b), a7075693 (12).
Checked: 8b LOOK PASS, stills/b3b-tryit-l0-good, l1-good, l2-mistake read at 2x (others taken, not read); 12 LOOK PASS, stills/b3b-header-760 read. Tests: docs 96/96 (3 new JSON tests), Save 486 passed. Lint by hand: no var, no save words in engine files.
Surprises: lesson picker for the Scenes status demo and file preview stay as chips (only try-it uses tabs). ISavable sample code uses the real ISavable<TData> CaptureData/RestoreData.
Decided without you: row 12 tint is code, from Settings.Accent, so a module with no accent keeps the plain look.
Trap: new stills need the docs window moved to DISPLAY1 (Window.position x=1920 after ScaleUp) or Grab captures the Claude app; after code changes close and reopen the window (cached page); ScrollTo runs before layout, call it twice.
## Handover
Done: 8b, 12. Next: row 14 (history row fits as many pages as room allows, white separator drags and is remembered; see Window/DocsHistory.cs, DocsTrail.cs, DocsRailResizer.cs for a drag to copy), row 10b (read SaveDisk write order first and quote lines here; rework SaveSystemSaveSteps.cs: live data stays, a COPY travels, temp file in a separate temp folder, moved and renamed onto the real file, old file kept as backup), row 18 (generic subpart heading plus code caption in the engine, split Rename without losing data, add rule to EDITOR-DOCS-UI-GUIDE.md). Then batch 3c rows 13, 17, 15. Uncommitted: nothing of mine (Wayfinder notes and owner pngs belong to the orchestrator).

# C4 batch 3c (rows 10b, 14)
Real write order (`Modules/SaveSystem/Runtime/Storage/DiskStorageService.cs`): line 79 `temporaryPath = path + ".tmp"` (same folder, not a separate one), 90-92 old leftover .tmp deleted, 94 `WriteAndFlush(temporaryPath, text)`, 96 `SwapIn(temporaryPath, path, backupPath)`; SwapIn 211-217: `File.Replace(temporaryPath, path, backupPath)` when the file exists (old file goes to backup), else `File.Move`. The live data is never touched.
Built 10b (58e9a52d): generic `DocsStageZone` frames (labeled "In memory", "Save folder", "Backups folder") in the step-through engine; 7 steps: live data stays, a copy appears, slides to progress.json.tmp, write finished, old file slides to Backups, temp file rises and is renamed progress.json, Saved event. Tests: 2 new Save tests (no overlap at rest or mid-move; live data present each step).
Built 14: `DocsTrailFit` (rule: as many newest pages as fit, current always, rest behind "N earlier"), `DocsTrailResizer` (drag handle on the now white line left of the history row, width in EditorPrefs `AbstractPixel.Docs.TrailWidth`), trail re-fits on resize. 4 new engine tests. Docs 97/97, Save 488/488.
Checked: 10b LOOK PASS, read `stills/b3c-steps-760-sheet.png` (12 frames incl. mid-move, 2x, 760 px) and `-s2-f3.png`. 1200 px not shot. 14 LOOK PASS, read `stills/b3c-history-compare.png` (480, 760, 1200 stacked): no overlap, long names cut with "...".
Not checked: the real mouse drag and that the width survives a reload (code copies DocsRailResizer; UNVERIFIED, steps: drag the white line, close and reopen the window). History default width 560 px, so a wide window shows the same 2 pages until dragged. Lint by hand: no var, files small, no save words in engine.
Surprises: temp file is shown beside the real file in the SAME folder, not a separate temp folder: that is what the code does (owner asked for a separate one). The history separator line is now white and draggable.
Decided without you: shown truth over the owner's picture (see above); page-width estimate 6 px per character.
Trap: the Editor does not recompile package edits while unfocused; run a script calling `AssetDatabase.Refresh` + `CompilationPipeline.RequestScriptCompilation`. A stale `EditorApplication.update` from an old script run keeps spamming until a domain reload.
## Handover
Done: 10b, 14. Left: 18, 13, 17, 15 (not started). Context at end about 240k.
