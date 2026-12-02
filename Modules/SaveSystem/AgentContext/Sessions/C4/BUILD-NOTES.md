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

## Handover
Rows 4-7 (Save pages) and 8-15 (new blocks): engine is ready. For the Save module set `settings.IconName = DocsIcons.SaveDisk` and a floppy accent in its DocsModule (shape: `GameManagementDocsModule.cs`). Row 14 (history fit) builds on `DocsTrail.cs`; the collapsed rule is in `DocsToolbarLayout.cs`. Editor was closed at start: reopen with `unity open .`, then `focus_unity_project.ps1` before tests (an unfocused Editor does not recompile).
