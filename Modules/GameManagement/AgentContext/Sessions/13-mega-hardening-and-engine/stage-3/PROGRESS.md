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
