# Review: ticket 14, stage 5 item 2 (narrowed)

Range: `4c5fc9d..HEAD` on library main, code only (Modules/GameManagement Runtime, Editor, Tests; EditorModules/Documentation). Done by hand (114 files, mostly doc comments and attributes); the `code-review` skill was not run, to save plan budget.

## Findings

| # | File:line | What | Status |
|---|---|---|---|
| 1 | Tests/Documentation/GameManagementDocsWiringTests.cs (EveryLinkAndAnchorResolves) | `TextOf(topic)` can return null for a page deleted a moment ago (the coverage test already guards for this). `Regex.Replace(null, ...)` would throw a NullReferenceException/ArgumentNullException instead of a clear failure. Now reports the topic as broken. | FIXED (test code, compiled, 8 wiring tests pass) |
| 2 | Runtime/Debugger/DebuggerOverlay.cs:9-12, Runtime/Machine/GameStates.cs:8-9, Runtime/Machine/Effects/InputReferenceCheck.cs:9-10, Runtime/Machine/InputRules/InputMapRuleResolver.cs:9-10, Runtime/Requesters/KeyPresses/BackPressLedger.cs:7-8, Editor/Help/GameManagementDocs.cs:3-9 (and likely the other files that got `[NoAutoStaticsCleanup]`) | The `#if ... [NoAutoStaticsCleanup] #endif` block sits ABOVE the `/// <summary>`. C# wants the doc comment above the attributes, so on 6.7/7 the summary is no longer attached to the class (IDE hover loses it; CS1587 if doc generation is turned on). Harmless at runtime. `GameManagementHelp.cs` has the right order. | OPEN: mechanical swap across more than 10 files (over the one-file fix limit) |
| 3 | EditorModules/Documentation/Rendering/MarkdownParser.cs (606 lines) and the Rendering folder (35 scripts) | lint --since flags the 400-line and 8-script rules. Ticket 14 changed one line in each (a namespace/using tweak), so `--since` picks them up; the debt is older. | OPEN (carried: needs a split ticket) |
| 4 | Library CLAUDE.md "Version guards" vs the code | CLAUDE.md and PIPELINE.md still say `NoAutoStaticsCleanup` goes behind `UNITY_7000_0_OR_NEWER`; ticket 14 moved every one to `UNITY_6000_7_OR_NEWER`. The code is the newer decision (needed for 6.7). Not verified on a real 6.7 editor in this run. | OPEN (owner: update the two docs; confirm 6.7 compile) |

No correctness bug found in the new docs classes (GameManagementDocsModule, Host, Window, Registration, ApiTypes, ApiPageWriter, Help, DocTopics, ProblemHeadings), the removed `OpenReadMe` (no references left), or the renamed `panel` to `listPanel` in StateInputMapsPanel.

Notes (no change): `GameManagementApiPageWriter.WriteMissing` never creates the `api/` folder (it exists today). `DocTopics.ApiPage` lowercases while page files keep their case; the tests accept this.

## Numbers

- lint --since 4c5fc9d (Runtime, Editor, Tests, EditorModules/Documentation): 100 files, 2 errors (finding 3), 0 warnings. Ticket 14's own files: clean.
- Full module EditMode tests in the Lab (Unity 7 alpha): 573 passed, 0 failed. (One error line in the console is the expected one from `StateWatchTests.F23`, which throws on purpose.)
- Rally (6.3) and 6.7 compiles were not run here.

## Not reviewed

- All code older than `4c5fc9d` (tickets 10 to 13): carried item for the owner.
- Docs page text, Scene docs content, `.meta` files, images.
- `code-review` skill run (by hand instead).
