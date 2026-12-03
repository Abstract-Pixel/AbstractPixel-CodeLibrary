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
| 17 | Sharp guide images (owner, 2026-12-02): the screenshots inside docs pages (`Modules/*/Editor/Documentation/Images/*.png`, Save, Scenes, Game Management) look blurry. Found causes: taken at 1x (for example 784x672), imported with compression, mipmaps and bilinear filter. Fix in the engine, generic: one import rule for every module's `Documentation/Images` (no compression, no mipmaps, Editor GUI type), images retaken at 2x with EditorProbe and drawn at half size so they stay the same size on the page. Text in each image readable when zoomed. Do this LAST, after every page change, and retake every guide image (owner 2026-12-03). Owner also saw images washed out (check sRGB / color space on import and in drawing) and squished (keep the aspect ratio when drawn). Do NOT retake the config inspector image: the config moves to a Project Settings page in C2, which retakes it; still fix the generic import and drawing so it is not washed out or squished | LOOK | before/after still of one image per module at 760 px |
| 8b | Try-it look (owner, 2026-12-02, still `Sessions/C4/owner-tryit.png` if saved): (a) the lesson picker ("[Save] field", "ISavable", "UpgradeStep") is ONE long row of joined tab buttons with thin separators, the chosen tab clearly lit; "Good way / Common mistake" uses the same tab control. (b) The chosen lesson's CODE is shown above Run (good way and mistake each have their own code), colored like the page's other C# code blocks. (c) The written JSON file is colored too (keys, strings, numbers, brackets): one generic JSON coloring in the engine's code block, used by every JSON block on every page. Generic tab control in the engine | LOOK | stills at 760 px, each lesson, both ways, 2x |
| 10b | Step-through tells the real story (owner: "super bare bones"; "looks as if the live data is going away"). Check the real write order in the save code first (SaveDisk / file writer) and show exactly that: the live data stays in place in memory and a COPY travels; the copy is written to a temp file in a separate temp folder; the temp file is then moved and renamed onto the real save file in the real save folder (old file kept as backup when Backup is on). Each step labels the folder names. Motion is smooth and readable (things slide, fade in, highlight), not just boxes appearing. Nothing overlaps mid-move at 760 and 1200 px | LOOK | stills per step and mid-move, 2x; the code lines the order was taken from |
| 18 | Labeled subparts, global rule (owner): a section that explains several related kinds of thing gets split into labeled subparts with a separator and a small heading each, never several bare code blocks in a row. Engine: a generic subpart heading/separator (and an optional code block caption) any module can use. Apply on every Save page; the example is "Rename without losing data": fields, classes, and moving from `[Save]` to `ISavable` become three labeled subparts. Add the rule to `EditorModules/Documentation/EDITOR-DOCS-UI-GUIDE.md` | LOOK | stills of the rename section and two other split sections at 760 px; list of sections split |
| 19 | History row resize fixed (owner 2026-12-03, still `Sessions/C4/owner-history-resize-broken.png`: "completely broken"): the drag zone is only the thin separator (a few px), not the whole row, so hovering the trail never starts a resize; the separator is grey/dim by default and turns white only on hover and drag, exactly like the side panel separators; it lines up with the panel edge below it; spacing between "History", "N earlier", the trail and the search box is even. Real mouse check: hover the trail (no resize cursor), drag the separator, reopen the window (width kept) | PLAY | real-mouse stills or event log, 2x stills at 480/760/1200 |
| 20 | Gentle header tint (owner, still `Sessions/C4/owner-header-tint-too-strong.png`: "too much", "feels very custom"): the page title bar is only slightly tinted, like Unity's own tinted header bars (low-alpha green/teal over the normal panel color, roughly 8-15 percent), the accent strip on the left stays; section headings even lighter. Generic, from the module accent | LOOK | before/after pair (ffmpeg hstack) at 760 px |
| 21 | Side panels darker, middle is the focus (owner): the left panel gets the same darker background as the right "On this page" panel, so the middle page reads as the main area. Engine-wide | LOOK | still at 1200 px |
| 22 | Upgrading / data versions page rewritten (owner: "extremely confusing": why a function, why the old name written as a string to rename). Explain the why first in plain words (the old file still has the old shape and names; Unity cannot guess a rename; the step tells it once, then the file is saved in the new shape), then numbered steps, one small code block each, the old JSON and the new JSON side by side (colored), labeled subparts per kind of change (rename a field, split a field, change a type, remove a field). Reuse the UpgradeStep try-it and add a step-through of an old file being upgraded on load if it helps. Every claim matches the real code (quote file:line in BUILD-NOTES) | LOOK | stills of the page at 760 px, the facts list |
| 23 | Samples pages (owner: "we have so many samples and there is nothing about the samples"; data class pages mention samples that have no page): a Samples section with one page per sample in `Modules/SaveSystem/Samples` (8 today): what it shows, how to open it, what to try in Play, what to look at in the code. Uses the generic "Find it in" block (Scenes look, DECISIONS "Docs and onboarding look": icon + bold name buttons for the nested path, e.g. Scene > GameObject > Component, and a select button that highlights the object in the Hierarchy / pings the asset). Every page that mentions a sample links to its sample page. Generic engine block, Save content only | PLAY | stills of two sample pages, a real click on select highlighting the Hierarchy |
| 24 | More interactive and animated docs where they help (owner: "only very few instances"; 2026-12-03: "add interactive documentation wherever it makes sense, they are really powerful teaching tools"): go through every Save page and add try-it, step-through or preview blocks wherever a reader would learn faster by doing or watching, at least 6 new uses of the engine's existing blocks (try-it, step-through, preview) on Save pages where a reader has to picture something moving (for example load order before Start, switching game profiles, autosave/save-on-quit triggers, the upgrade on load from row 22). List the places chosen and why; no decoration for its own sake | LOOK | ffmpeg frame sheet per new animation, stills of each new try-it |
| 25 | Word card tooltips styled (owner: tooltip that shows the word's name and its definition with styling): hovering a glossary word shows a card with the word as a bold accent title, its one-line meaning, and "Read more" to the Glossary entry; glossary words in text get a subtle dotted underline. Real hover check | PLAY | zoomed still of a real hover, 2x |
| 15 | Page open time measured before and after; under 0.2 s | TEST | the timings |

Check stills: 2x preferred. The owner's quality complaint is about the guide images inside the docs (row 17).

Game Management header and "Find it in" only if the forecast leaves room (extras).
