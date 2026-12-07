# 22 API reference pages: build notes

## Built
- An "API" section in the Settings docs Contents, after Guide: `Pages/api/api-overview.md` groups 28 pages into Daily, Built-in Settings, Making your own, Menu and UI, Editor tools, Good to know (internal).
- One page per important type or topic: job, "When you use it", "Main parts" (one line each), a short example, "Related" links, and the engine's type header and live members tables. Internal pages carry a "read to understand, don't call" note.
- Examples compile: each is a script in `Tests/EditMode/Documentation/ApiExamples/<group>/` (17 scripts).
- Coverage test `Tests/EditMode/Documentation/SettingsApiCoverageTests.cs` (7 checks): important types still exist, each has a page, members directives name real types, Contents API links exist and list every page once, every link on an API page resolves (heading too), every page example is also in ApiExamples, and the check notices a missing page.
- Owner fix: the glossary word card was drawn under the page. `EditorModules/Documentation/Rendering/DocsWordCard.cs` brings it to the front on show, and `Styles/Docs.uss` gives it the solid window colour (was the help-box colour).

- Owner fix 2 (commit 7fe7ffe4): code blocks treat a name followed by "(" or "<...>(" as a method (`Set<T>()` was white). The method colour is now a clear yellow #E8C95A on the dark skin (#DCDCAA looked almost like the white members). Test `EditorModules/Documentation/Tests/DocsCodeHighlighterTests.cs` (6 cases); stills `code-before.png` / `code-after.png`. Pixel check: `Set` and `Get` had no yellow before, (232,201,90) after; `CurrentValue` stays plain.

## Not done in this session (handed back)
- Onboarding window violet accent; history row 900 px drag check; sample-link check plus a dead-link page check for every module; search box growing with the history row; the guide-page rework with interactive blocks; the buyer-view Contents/Home/Quick start restructure.

## Checked
- TEST: coverage tests 7/7 pass, SettingsDocTopicTests pass (Lab Editor, Unity 7).
- Compile: test and docs DLLs newer than sources, no new warnings (one UAC0005 fixed before the last compile).
- Lint: `lint_gm.sh --since 23d6d4be --module Settings`: 0 errors, 0 warnings.
- LOOK: `api-overview.png`, `api-settingsactions.png` (this folder).
- LOOK, real mouse hover on "Settings Volume": `tooltip-before.png` (card under the page text), `tooltip-after.png` (solid card on top).

## Not checked
- UNVERIFIED: light Editor theme for the card (uses Unity's own window colour variable, so it should follow the theme).
- UNVERIFIED: Rally (Unity 6.3) compile of the examples; they use only public API that exists there.
- The before still came from a Settings docs window in another open Editor (old engine code), same page and same hover; the after still is from the Lab.

## Surprises
- The "see-through" tooltip was really a layering fault: the card was added once, then the page rebuilt on top of it. Colour alone would not have fixed it.
- Six example classes are `public static` (lint bans plain public classes with no base).

## Decided without you
- Kept the list of important types in the test (not every public type: the module has ~100, many tiny). Small types sit on their owner's page (TabData, TabButton, TabPanel on TabController; the five volumes on Volume Settings).
- "Changed event" and "Back handling" are topic pages with no type.

## Repo state
- Committed by path only. Another session (22b catalog) had its own files staged in the same library checkout; they were left alone.
