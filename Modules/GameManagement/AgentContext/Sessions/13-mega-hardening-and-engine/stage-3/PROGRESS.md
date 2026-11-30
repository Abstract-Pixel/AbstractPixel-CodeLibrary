START-READ: 138688

# Stage 3 progress (builder 1)

## Guard tools (tools/)
- `DocsStill.cs.txt`: copy to a .cs outside Assets. Entries `Show(topic,w,h)` (closes and reopens the Scene docs window, so history is clean), `Search(text)`, `Grab(path)`, `Close()`. Works by reflection, so it compiles before and after the move.
- `stills.sh <before|after>`: needs env `DOCSSTILL_CS`; writes six stills to `stills/<name>/`. Run from Git Bash.
- `pixdiff.ps1 A B`: prints IDENTICAL or the number and box of different pixels. Always use it (PNG bytes can differ with equal pixels).
- Taken twice before any move: pixel-identical, so the capture is deterministic.

## Done
- BEFORE stills (home, get-started, change-scene, find-a-problem, SceneActions, search-preload) at 760x900: `stills/before/`.

## Handover

Builder 1 stopped at 258665 tokens, clean and committed (library main 5fe8a96, not pushed).

## Done in batch 1 (12a, all code and the pixel guard)
- Commit 5fe8a96 `13-3a`. Engine now has `Services/` (DocsModule, DocsModuleSettings, DocsTopics, DocsPageCache, DocsContents, DocsGlossary, DocsSource, DocsSearch) and `Reflection/` (DocsDeclarations, DocsMember, DocsMemberReader, DocsMemberTables, DocsTypeHeader, DocsTypeIndex, DocsDecisions, DocsLocate), plus `Model/DocsAssetWatcher.cs` (Version counter bumped when any .md changes; topic list, search index and type index rebuild on it, so `FileFor` no longer rescans).
- `IDocsHost` has a new member `DocsModule Module`. Scene side: `SceneDocsModule` (settings and the one `DocsModule` instance), thin `SceneDocsTopics`, `SceneDocsPageCache`, `SceneGlossary`, `SceneDocsContents`, `SceneDocsLocate`. Host, Diagram, Window and tests call engine types directly for the rest. `SceneDocsMembers.cs` deleted (Grep showed no references).
- Engine tests: `Tests/DocsEngineServicesTests.cs` (8). Boundary test green (Scene words were only in comments; reworded).
- 12b cleanup already done by this design: per-module settings exist (paths, log prefix, directive names, search categories); `SearchNamespaces` NOT yet; log prefix is passed by the Scene (`SceneDocsModule.LogPrefix`) so the engine PageCache has no Scene word.
- Gates run: Scene docs tests 31/31, engine tests 39/39, Lab compile clean, six stills pixel identical (CHECKS.md).

## Remaining (for builder 2)
1. 12a guard (c): prove "?" and "Learn more" open the right page from five Scene places (a script calling `SceneSystemDocs.Open` or the real buttons; `SceneDocsHelpTests` covers only that topics resolve). Record in CHECKS.md.
2. Gates not yet run: Game Management module tests (`--filter AbstractPixel.GameManagement.Tests`, Play stopped, Lab focused, `--timeout 500`), Rally compile not needed (editor-only code). Revert `Minimal Game.unity` and `Pause.asset` churn before commits. Lint `--since 3396038` shows 4 old findings only (see CHECKS.md row 5).
3. 12b item 1: window base class in the engine (toolbar, tree, search, split view, history, scroll restore) from `SceneDocumentationWindow.cs` (693 lines, lint limit 400). Keep class name and namespace `AbstractPixel.SceneManagement.Documentation.SceneDocumentationWindow` (saved layouts). Scene keeps topic constants, timeline hooks, host construction, title. Window uses `DocsSearch.Result` and `SceneDocsModule.Instance.Search` now.
4. 12b item 2: host base class with the generic 60% of `SceneDocsHost` (links, terms, tooltips, images, source paths, action chips). 3: generic actions (select, ping, open script, play, stop) from `SceneDocsActions` into the engine; open-sample, select-in-scene, open-picker, open-settings stay. 4: core directives known by the engine (level, action, done-when, marks, layout, type-header, members, locate, decision, adr-list); a module adds its own (today `SceneDocsDirectives.Known` is the full list passed in settings). 5: help bases (`SceneSystemDocs` generic form, `SceneSystemHelp` Button/LearnMore/HelpRow/TabBarButton/TitleBarButton, `SceneDocsHelpEditor`).
5. 12b cleanups left: per-module settings title, prefs key prefix, accent (default accent equals today's colour); Scene words out of engine strings (the key `AbstractPixel.SceneDocs.RailWidth` passed by the Scene, foldout key `scene-docs-foldout:`, tooltip "scene system reports") and extend the boundary test to strings; `DocsTypeColours.SearchNamespaces` per host (today `SceneDocsHost` calls it in an `InitializeOnLoadMethod`).
6. SKIP: 12b item 6, USS rule move, `EDITOR-DOCS-UI-GUIDE.md` fixes.
7. After every step rerun the guard: `DOCSSTILL_CS=<Windows path of a .cs copy of tools/DocsStill.cs.txt> bash tools/stills.sh after2` then `tools/pixdiff.ps1` against `stills/before` (all six must say IDENTICAL), Scene docs tests 31, engine tests, saved layout check (window docked, reload scripts, still opens) is a 12b done-check.

## Traps hit
- Long bash heredocs with backslashes lose them (`'\'` became `'\'`): use the Write or Edit tool for C# files.
- `unity command console get` prints huge JSON; filter with `grep -o 'error CS[0-9]*: [^"]*'` and run `console clear` first.

## Inventory result (owner rule 2026-11-30, see INVENTORY.md)
Move only what the engine lacks. Already in the engine: 12a (done), DocsHelpButtons (help bases item 5 mostly), DocsHistory/DocsTrail/DocsPageRail/DocsRailResizer (window helpers), log prefix, search refresh, FileFor. Still to build from the Remaining list: the window SHELL only (reuse the four helper classes), generic host part (implements `IDocsHost`), generic actions out of `SceneDocsActions`, core directive names, `SceneSystemDocs` handler base and `SceneDocsHelpEditor` base (leave `SceneSystemHelp` thin as is), three Scene-word strings (RailWidth key in DocsRailResizer, foldout key in DocsNewLayout:146, tooltip in DocsStepList:43), `SearchNamespaces` per host, title/prefs prefix/accent added to the existing `DocsModuleSettings`.

## Batch 2 (builder 2) - done

Library main commits (not pushed): 42d1e58, d7de977, c71dde5, 5f382e9, 52516de (all start `13-3b:`).

Done:
- 12a guard (c): "?" from five Scene places and "Learn more": PASS (CHECKS rows 6, 7).
- Game Management module tests: 552 of 552 PASS (Lab focused, `--timeout 590`; a first run at 500 s timed out because the Editor was not in front, so run it with a focus loop).
- 12b item 1 window base: `Window/DocsWindowBase.cs` (400 lines) + `Window/Panes/` (DocsToolbar, DocsContentsTree, DocsSearchResults, DocsPagerCards, DocsHeadingScroller). `SceneDocumentationWindow` keeps its name, namespace and serialized fields (`history`, `scrollY`, `sidebarHidden`, now in the base class); saved layout check PASS.
- 12b item 2 host base: `Rendering/Host/DocsHostBase.cs`, `DocsActionChips.cs`. `SceneDocsHost` is about 110 lines: scene action kinds, decision paths, sample folder, timeline, your-project, code-map, diagram, scene-status-demo, locate.
- 12b item 3 generic actions: `Rendering/Host/DocsActions.cs` (label, icon, tooltip, select, ping, play, stop, open script). `SceneDocsActions` keeps open-sample, select-in-scene, open-settings, open-preferences, open-picker, highlight.
- 12b item 4 core directives: `Rendering/DocsCoreDirectives.cs`; `DocsModuleSettings.KnownDirectives` starts with them; `SceneDocsDirectives.Known` = core + timeline, your-project, code-map, diagram, scene-status-demo.
- 12b item 5 help bases: `Window/DocsHelpOpener.cs` (SceneSystemDocs uses it), `Window/DocsHelpEditor.cs` (SceneDocsHelpEditor derives; the 8 help editors untouched). `SceneSystemHelp` left thin as the inventory said.
- Cleanups: `DocsModuleSettings` got Title, PrefsKeyPrefix, ViewKeyPrefix, Accent (null = engine look; a 2 px line under the toolbar when set), ReporterName, TypeNamespaces. Old Scene keys kept through the Scene settings (rail width `AbstractPixel.SceneDocs.RailWidth`, `scene-docs-split`, `scene-docs-tree`, `scene-docs-foldout:`). `DocsTypeColours` is now an instance per module (owned by `DocsTypeIndex.Colours`), so there is no shared namespace list. The log line in `DocsCodeBlock`, the step tooltip and the foldout key no longer say "Scene". The boundary test now also scans engine string literals (allow-list: DocsLocate and DocsIcons, which name Unity's own scene things).
- `DocsNewLayout.cs` split into DocsNewLayout, DocsFlow, DocsSessionFoldout (lint: 3 types in one file).

Not done / notes:
- Skipped on purpose: 12b item 6, USS rule move, EDITOR-DOCS-UI-GUIDE fixes.
- The timeline and `SceneDocsTimelineView` stay in the Scene (item 6 skipped).
- Closing and reopening the whole Editor with the saved layout was not tried, only dock + script reload.
- Folder-count lint stays at 3 old findings (Rendering 35, Content 16, HelpEditors 9).
- The test runs changed the Lab's `ProjectSettings/GraphicsSettings.asset` and `MultiplayerManager.asset`. I did not touch or commit them.
- Trap: a compile while Windows was short on memory crashed the Lab Editor ("GC heap initialization failed"); `editor_recover.sh <Lab path>` run from the Rally folder relaunched it in 1 minute.
- Trap: `unity command test run` needs the Lab in front for the whole run; keep a `focus_unity_project.ps1` loop going.
- Trap: a Bash heredoc with three single quotes inside fails with "unexpected EOF"; write the Python or C# with the Write tool.
