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

## Handover
Rows 8-15 (new engine blocks: try-it runner, step-through, file-format live preview, find-it-in header/tints, word cards + Console links, history fit, open-time) not started. Engine ready; Save pages exist under `Modules/SaveSystem/Editor/Documentation/Pages/`. Row 9-13 pages to touch: guide/save-data, guide/file-format, guide/migration. Reopen Editor with `unity open .`; refresh with `unity command editor invoke_menu "Assets/Refresh"` then `wait_compile.sh`. EditorProbe window type name is the short name (`SaveSystemDocsWindow`).
Row 17 (orchestrator, for batch 3): the guide images inside the docs pages (`Modules/*/Editor/Documentation/Images/*.png`, including the 4 Save images copied from the old HTML docs) look blurry. Retake them sharp with `EditorProbe.ScaleUp` (2x; see TRAPS.md), update marks if positions move, and check them in a page still. Not started.
