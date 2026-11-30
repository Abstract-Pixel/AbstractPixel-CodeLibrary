# 12b Docs engine: window shell, host split and cleanups

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 12a
Risk: big (touches the Scene System)
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 260000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP (2 sessions) · orchestrator 70000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. A 693-line window split, a host split, and about seven cleanups with tests.

## Why

12a moved the generic services. The window itself (toolbar, tree, search box, split view, history, scroll restore, the "?"
`ShowButton`) is still the Scene's. Game Management needs the same window under its own name. Same rule as 12a: the Scene
docs must look and work the same afterwards.

## Read first

- `../../PIPELINE.md`, `../../DECISIONS.md` ("2026-11-29"), `../12a-docs-engine-services` hand-off, `EDITOR-DOCS-UI-GUIDE.md`.
- `Modules/SceneManagement/Editor/Documentation/Window/SceneDocumentationWindow.cs` (693 lines), `Content/SceneDocsHost.cs` (325),
  `Content/SceneDocsActions.cs` (338), `Content/SceneDocsDirectives.cs`, `Help/SceneSystemDocs.cs`, `SceneSystemHelp.cs`,
  `Content/SceneDocsTimeline*.cs`, `EditorModules/Documentation/Rendering/IDocsHost.cs`.

## Must-haves

1. **A window base class in the engine** that holds the toolbar, tree, search, split view, history and scroll restore.
   `SceneDocumentationWindow` keeps its class name and namespace (a saved Editor layout finds a window by type name) and
   derives from the base. Scene-only parts stay in it: the topic constants, the timeline hooks, the host construction, the title.
2. **A host base class** with the generic 60% of `SceneDocsHost` (links, terms, tooltips, images, source paths, action chips).
   The directive switch, the Scene namespace search and the Scene settings paths stay in `SceneDocsHost`.
3. **Generic actions** (select, ping, open script, play, stop) move to the engine. Open-sample, select-in-scene, open-picker and
   open-settings stay in the Scene docs.
4. **Directives:** the core set (`level`, `action`, `done-when`, `marks`, `layout`, `type-header`, `members`, `locate`,
   `decision`, `adr-list`) is known by the engine. A module adds its own.
5. **Help bases:** the generic form of `SceneSystemDocs` (open by topic id through a handler), `SceneSystemHelp` (Button, LearnMore,
   HelpRow, TabBarButton, TitleBarButton) and `SceneDocsHelpEditor` live in the engine. Scene derives or calls them.
6. **Timeline:** the row, view and "done when" pattern is in the engine. The Scene event source (`SceneEventBus`) stays in the Scene.
   Game Management adds its own source in 12f.
7. **Cleanups** (decision 2026-11-29), each with a test:
   - Remove every Scene word from the engine: the log prefix "[Scene documentation]", the key `AbstractPixel.SceneDocs.RailWidth`
     (the Scene passes the same key, so the saved width survives), the foldout key `scene-docs-foldout:`, the tooltip "scene
     system reports", the `docs-timeline` and `.docs-status-demo` USS rules (they move to a Scene stylesheet loaded by the Scene
     host and apply the same way). Extend the boundary test to search strings.
   - Per-module settings: window title, prefs key prefix, log prefix, accent (the default accent equals today's colour).
   - `DocsTypeColours.SearchNamespaces` becomes per host, not one shared mutable list.
   - The search index refreshes when pages change. `FileFor` stops rescanning the Pages folder on every call.
   - Delete `SceneDocsMembers.cs` (it has no references; confirm with Grep first).
   - Fix `EDITOR-DOCS-UI-GUIDE.md` (ladder pill labels "No Code / Basic Code / Choices / Full Control" with no numbers; the
     inline `element.style` rule against what `DocsHelpButtons` does) and `DOCUMENTATION-PLAN.md` (it lists `Rendering/`,
     `Styles/` and `Window/` under the Scene module; they are in `EditorModules/Documentation`).
   - A new check for the Scene: every problem kind and every settings card has a "Learn more" topic that resolves.
8. **No visual change to the Scene docs.** The Scene docs get no new renderer rule (no pill change, no layout change).

## Done and verified

- Same guard as 12a: all Scene docs tests green, six before and after stills at 760 px (add the Scene Documentation window's
  toolbar, tree and search box, and a Play-mode timeline run on a Scene sample), "?" and "Learn more" opened from five places.
- A saved layout test: open the Scene Documentation window, dock it, reload scripts, and it is still docked and still opens.
- Engine tests cover the new base classes. Boundary test over strings passes. The engine has no Scene or Game Management reference.
- Clean compile in the Lab and Rally. Full library tests are not worse than the 11e baseline.

## Stale if

EditorModules/Documentation Modules/SceneManagement/Editor/Documentation Modules/SceneManagement/Editor/Help Modules/SceneManagement/Tests/Documentation
