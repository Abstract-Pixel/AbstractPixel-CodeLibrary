# 12c Game Management docs: wiring, Learn more, quality tests

> **2026-11-30: folded into mega ticket 14.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 12b
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 220000 ≤ BUILDER_CAP · checker 180000 ≤ CHECKER_CAP · orchestrator 50000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Mirrors the Scene docs' 17 small files (asmdef, host, topics, registration, help classes) plus quality tests.

## Read first

- `../../PIPELINE.md`, `../../DOCS-QUALITY-BAR.md`, `../../DECISIONS.md` ("2026-11-29"), `12b-docs-engine-shell` hand-off.
- The Scene docs as the template: `Modules/SceneManagement/Editor/Documentation/*`, `Help/*`, `Pages/Contents.md`, `Pages/Home.md`,
  `Pages/reference/find-a-problem.md`.
- `Editor/Problems/StateProblem.cs`, `StateProblemBox.cs`, `Editor/Settings/GameManagementSettingsProvider.cs` (`OpenReadMe`),
  `Editor/Onboarding/Window/Pages/OnboardingAllSetPage.cs` and `OnboardingPathsPage.cs`.
- `../../Sessions/11c2-developer-checks/MESSAGES.md` (every Console, Problems and inspector text).

## Must-haves

1. A docs assembly `AbstractPixel.GameManagement.Editor.Documentation` in `Modules/GameManagement/Editor/Documentation/`,
   built like the Scene's: its own asmdef (Editor platform only), `[InitializeOnLoad]` registration, a window class derived
   from the engine base, a host derived from the engine host base, pages under `Pages/`.
2. `GameManagementDocs.Open(topicId)` in the Editor assembly (like `SceneSystemDocs`), with a `Handler` that the docs assembly
   sets at load. `GameManagementDocTopics` holds the topic id constants. `GameManagementHelp` has Button, LearnMore, HelpRow
   and TitleBarButton.
3. Menu `Tools/External Project Tools/Game Management/Open Game Management Documentation`.
4. **Rewire every "?" and "Learn more"** to topic ids and delete `GameManagementSettingsProvider.OpenReadMe`: the settings page
   "?" buttons, every problem's Learn more (`StateProblemBox`; a `ForProblem(kind)` map to `reference/find-a-problem#...`), the
   two onboarding buttons, the inspector sections, and the Preferences page title bar button (ticket 10). Each opens the
   page for its reader moment (DOCS-QUALITY-BAR 4).
5. **Home, Contents (tree and `## Terms` map) and the glossary page** (from `GLOSSARY.md`). **`reference/find-a-problem.md`
   in full**: one section per problem kind, each with what it means, where you see it and the fix, in the words of
   MESSAGES.md. The other pages are written in 12d and 12e. Until then a stub page says what it will hold.
6. **Tests** (write first):
   - every topic constant resolves to a page or heading;
   - every problem kind, settings card and onboarding page has a Learn more topic that resolves (the check from 12b, for Game
     Management);
   - the quality bar rules 1, 2, 3 (sentence length, banned words, internal words, old words), 9 (every quoted label exists in
     the UI source), 10 (every quoted message exists in a source string) and 11 (every code block matches its script);
   - every link and anchor resolves.
   The rule lists (banned words, internal words, old words) live in one test helper and are easy to extend.
7. The Scene docs are untouched.

## Done and verified

- The menu opens the window. Each "?" and "Learn more" in the settings page, inspector, drawer, onboarding, problem rows and
  Preferences opens the right page (opened by real clicks, five different places, with stills read).
- Tests green. The quality tests fail on a seeded bad page (add one fixture page for the tests only, not in `Pages/`).
- The window works docked, after a script reload, and at 480, 760 and 1200 px.
- Clean compile in the Lab and in Rally (6.3). Module tests and Scene docs tests are green.

## Stale if

Modules/GameManagement/Editor Modules/GameManagement/Tests EditorModules/Documentation

## From ticket 05

- The settings page's "?" buttons and every problem's "Learn more" open the module README. Point them at doc topics
  (`GameManagementSettingsProvider.OpenReadMe` is the one place they go through).
