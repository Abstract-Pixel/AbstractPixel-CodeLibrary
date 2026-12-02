# Ticket C4: save docs in the in-Editor docs engine

Tier: big. Models: builder Sonnet medium, with a Haiku helper for converting page text; checker Sonnet high. Batches: engine items and wiring (rows 1-3), then pages (rows 4-6).
Estimate: 6 weekly points.

## Why
The save docs are static HTML opened in a web browser through a local server and PowerShell scripts that write to the
registry. Every other module uses the in-Editor docs window. Moving them deletes that machinery and gives one docs home.

## What you will see
Help buttons and the Save System menu open the save docs inside the Editor's docs window, with the save accent colour and
floppy disk icon. Pages are the old HTML content rewritten for v2 (setup with Preloaded Assets, migration with a worked
upgrade step, save file format, platforms), laid out like the Game Management and Scenes docs. Every script or type name
links to its type page. Code samples have a copy button. On a narrow window the docs toolbar collapses to icons.

## Defaults and side effects
- Deleted: `Documentation/` (38 html, 3 ps1), `Editor/Core/DocsPageOpener.cs`, `SaveSystemDocsWriter.cs`, `SaveSystemScenePingServer.cs`, their tests. confirmed by owner
- Engine changes for every module: (a) toolbar collapses to icons on narrow windows, (b) per-module accent colour and icon, (e) copy button on code samples. confirmed by owner
- Every type name in any module's docs becomes a link when the engine can resolve it (the engine does this, not each page). assumed
- The planner's docs ideas 1, 3, 4, 5, 6 (BRIEF.md "Docs ideas") are part of this ticket. confirmed by owner
- No separate "Common problems" page: the Problems page covers every message in A3's `MESSAGES.md` (message, cause, fix). confirmed by owner

## Preconditions
- None beyond mega B closed; this stage runs while C1 waits for the owner.

## Reuse
- `EditorModules/Documentation` (DocsModule, contents, glossary, search, topics, reflection for API pages), `GameManagement/Editor/Documentation/GameManagementDocsModule.cs` as the shape to copy.
- The HTML pages' text as the starting content (owner: reuse it, do not redesign the content from scratch).
- `SaveSystemHelpAttribute` (point its targets at engine pages).

## Read first
- `EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md`, `GameManagement/AgentContext/DOCS-QUALITY-BAR.md`.

## Rules that bite
- PIPELINE.md "Save rules" 1, 2. Docs follow DOCS-QUALITY-BAR.md and the glossary words.
- Scenes and Game Management docs must look the same apart from (a), (b), (e): paired stills.
- Docs tests for the engine logic (link resolution, toolbar collapse rule); pages are LOOK.

## Must-have rows
| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 1 | Engine (a), (b), (e): toolbar at 480 px readable with icons; accent and icon per module; copy button copies the sample | LOOK | stills at 480 and 1200 px |
| 2 | Type-name links resolve to type pages; an unresolvable name stays plain text with no error | TEST | test names |
| 3 | Scenes and Game Management docs paired stills unchanged apart from (a), (b), (e) | LOOK | paired stills |
| 4 | Save docs pages exist for every old HTML page topic plus migration, Preloaded setup, file format, platforms; each read in the window | LOOK | one still per page at 760 px |
| 5 | Help buttons and menu open the right engine page | PLAY | stills |
| 7 | Docs ideas 1, 3, 4, 5, 6 done; the Problems page lists every MESSAGES.md message with cause and fix | LOOK | one still each at 760 px |
| 6 | The deleted files are gone and nothing references them; no registry or socket code left (grep `HttpListener`, `.ps1`) | TEST | grep, `git diff --stat` |

## Stale if
`EditorModules/Documentation/**`, `Modules/SaveSystem/Editor/Documentation/**`

## Added 2026-12-02 (owner-approved look, see DECISIONS.md "Docs and onboarding look")

Look reference: `Lab Assets/SaveDocsLookPrototype/` (open Tools/Prototype/Save Docs Look). Build these into the shared
docs engine with its real formatting; never copy the prototype's styles. Engine logic (try-it runner, history fit rule,
link from a Console message to a Problems entry) gets EditMode tests; looks are LOOK rows.

| Id | Row | Verify by | Evidence expected |
|---|---|---|---|
| 8 | Try-it engine block: three save lessons, good and mistake versions, real run on a `Temp/` folder, result, log, file | PLAY | stills of each lesson after Run at 760 px |
| 9 | Scenes status demo runs on the engine block and looks the same | LOOK | paired stills |
| 10 | Animated step-through on the "press Save" page matches the approved order; nothing overlaps mid-move at 760 and 1200 px | LOOK | stills per step plus a position check |
| 11 | File format page with the live preview (four formats, Development build switch, size, Auto's reason) | LOOK | stills per format |
| 12 | "Find it in" with more contrast on Save how-to steps; page header with tinted background; tinted section headings | LOOK | stills at 760 px |
| 13 | Word cards on Save glossary words; Console save warnings link to their Problems entry | PLAY | stills, a real warning clicked |
| 14 | History row fits as many pages as there is room for; white separator drags and is remembered | LOOK | stills at 480 and 1200 px |
| 14b | History row bug (owner still `Sessions/C4/owner-history-overlap.png`): the "History" label and the trail "Save System documentation › Migration: keep old" draw on top of each other next to "On this page". Fixed in the engine: label, trail and "On this page" never overlap at 480, 760 and 1200 px; trail cuts with "…" when short of room | LOOK | stills at 480, 760, 1200 px, 2x |
| 16 | Generic engine (owner, 2026-12-02): every new block (try-it runner, step-through, live preview host, word cards, page header and section tints, "Find it in", history fit, Console-to-Problems link) lives in `EditorModules/Documentation` and knows nothing about saving; the Save module only gives content and data. A second module could use each block with no engine change. Grep shows no `Save`, `SaveSystem` or save type name in `EditorModules/Documentation/**` outside tests; one non-save page (Scenes or Game Management) uses at least the step-through or try-it block | TEST | grep output, the reuse still |
| 17 | Sharp guide images (owner, 2026-12-02): the screenshots inside docs pages (`Modules/*/Editor/Documentation/Images/*.png`, Save, Scenes, Game Management) look blurry. Found causes: taken at 1x (for example 784x672), imported with compression, mipmaps and bilinear filter. Fix in the engine, generic: one import rule for every module's `Documentation/Images` (no compression, no mipmaps, Editor GUI type), images retaken at 2x with EditorProbe and drawn at half size so they stay the same size on the page. Text in each image readable when zoomed | LOOK | before/after still of one image per module at 760 px |
| 15 | Page open time measured before and after; under 0.2 s | TEST | the timings |

Check stills: 2x preferred. The owner's quality complaint is about the guide images inside the docs (row 17).

Game Management header and "Find it in" only if the forecast leaves room (extras).
