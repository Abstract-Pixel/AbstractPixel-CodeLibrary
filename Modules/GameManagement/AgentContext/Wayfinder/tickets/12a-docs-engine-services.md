# 12a Docs engine: move the generic services out of the Scene docs

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 11h (hardening is finished, so the Game Management API no longer moves)
Risk: big (touches the Scene System, which works today)
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 260000 ≤ BUILDER_CAP · checker 300000 ≤ CHECKER_CAP (2 sessions) · orchestrator 70000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Moving about 1,500 lines with `git mv`, re-pointing callers, and updating about 750 lines of Scene docs tests.

## Why

Three modules will use one docs engine (`EditorModules/Documentation`, about 4,140 lines). Today the engine renders pages, but
about 2,000 lines of generic helpers and the window shell still sit inside the Scene docs. Game Management docs need them.
The owner's rule (DECISIONS.md, 2026-11-29): **the Scene docs must not change.** They must look and work the same after this
ticket. This ticket is a pure move.

## Read first

- `../../PIPELINE.md`, `../../DECISIONS.md` ("2026-11-29"), `EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md`,
  `DOCUMENTATION-PLAN.md` (library root).
- `EditorModules/Documentation` (asmdef `AbstractPixel.EditorModules.Documentation`, `Rendering/IDocsHost.cs`, `Tests/DocsEngineBoundaryTests.cs`).
- `Modules/SceneManagement/Editor/Documentation/Content/*` and `Window/*`, `Modules/SceneManagement/Editor/Help/*`,
  `Modules/SceneManagement/Tests/Documentation/*` (about 31 tests).

## Must-haves

1. Move these from `Modules/SceneManagement/Editor/Documentation/Content` into the engine, with `git mv` and their `.meta`
   files, so GUIDs survive. The engine must not reference any module.

   | Item | What changes besides the move |
   |---|---|
   | `SceneDocsPageCache` | takes the file lookup as a parameter instead of calling `SceneDocsTopics` and `SceneDocsDirectives` |
   | `SceneDocsSearch` | the categories (`types/`, `samples`) become per-module settings |
   | `SceneGlossary` (the GLOSSARY.md parser) | none |
   | `SceneDocsContents` | takes the Contents path |
   | `SceneDocsTopics` (generic part: `FileFor`, `TopicFor`, `AllPagePaths`) | the `samples/` and `adr/` prefixes stay in the Scene module |
   | `SceneDocsDeclarations`, `SceneDocsMemberReader`, `SceneDocsMemberTables`, `SceneDocsMember`, `SceneDocsTypeHeader`, `SceneDocsTypeIndex` | none (generic reflection plus `///` reading) |
   | `SceneDocsSource` | `Files()` takes the source folders as a parameter (today it hard-codes SceneManagement and SceneTransitionSystem) |
   | `SceneDocsLocate`, `SceneDocsReference` | the path becomes a parameter |

2. Scene keeps thin classes that pass its own values to the moved code, so its call sites barely change. Names the Scene
   settings and "?" buttons use stay the same.
3. The Scene docs look and behave exactly as before. Guard: (a) all Scene docs tests pass, with no test weakened (renaming a
   moved type in a test is fine); (b) before and after stills of six pages at 760 px through `EditorProbe` `Grab`: `Home`,
   `guide/get-started`, `guide/change-scene`, `reference/find-a-problem`, `types/SceneActions` and a search result for "preload",
   compared by eye and by pixel difference; (c) the "?" and "Learn more" buttons open the right page from five Scene places.
4. Engine tests moved with the code (or new ones where the code had none): page cache freshness, search index, glossary
   parsing, contents parsing, topic id split, `///` member reading.
5. The boundary test (`DocsEngineBoundaryTests`) stays green. It checks type names only today. Extending it to strings is ticket 12b.
6. Saved data and editor state survive: no saved window layout loses its window, and no EditorPrefs key changes name.

## Done and verified

- Scene docs tests green (31) and the engine tests green. The full library test run is not worse than the baseline from
  ticket 11e.
- The before and after stills match. Any difference is explained, and an unexplained one is a bug.
- Compile is clean in the Lab (Unity 7) and in Rally (6.3). Engine and Scene docs assemblies still do not reference a
  Game Management type.

## Stale if

EditorModules/Documentation Modules/SceneManagement/Editor/Documentation Modules/SceneManagement/Editor/Help Modules/SceneManagement/Tests/Documentation
