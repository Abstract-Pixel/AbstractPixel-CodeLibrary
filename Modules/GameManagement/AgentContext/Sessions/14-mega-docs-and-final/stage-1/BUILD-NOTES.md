# Build notes: ticket 14 stage 1 (docs wiring)

START-READ: 157k (the big reads were the Scene docs template and the engine files; no hand-off was long)

## Built
- Four Help classes in `Editor/Help`: `GameManagementDocs` (Open, Handler, menu path), `GameManagementDocTopics` (ids, `ApiPage`, `ForProblem`),
  `GameManagementHelp` (Button, LearnMore, HelpRow, TitleBarButton, thin wrapper on the engine's `DocsHelpButtons`), `ProblemHeadings`.
- Docs assembly `AbstractPixel.GameManagement.Editor.Documentation` in `Editor/Documentation`: module settings, host, window with the menu
  `Tools/External Project Tools/Game Management/Open Game Management Documentation`, registration. All built on the ticket 13 engine; no helper copied.
- Rewired every "?" and "Learn more" to topic ids: settings page title and five cards, problem rows (`ForProblem(kind)`), both onboarding buttons,
  the state inspector (a help row at the top) and the Preferences title bar. `GameManagementSettingsProvider.OpenReadMe` is deleted.
- Pages: Home, Contents (with Terms), glossary, `reference/find-a-problem` in full (11 kinds, message words copied from the code),
  stubs for the 7 guide pages (including the separate `guide/requesters` and `guide/reactors`) and `api/daily-api`. Stub headings are the anchors the code uses.
- Tests (15, in `Tests/Documentation`): topic constants, every problem kind, contents, terms, links and anchors, parse; quality rules 1, 2, 3, 9, 10, 11;
  a seeded bad page that must fail the rules. Word lists live in `DocsQualityRules.cs`.

## Commits
See the DIFF line of the report. One commit: `14-1: ...` on library main, by path. Not pushed.

## My one check
Compile clean in the Lab. 15 new tests pass. All 567 module EditMode tests pass. All 31 Scene docs tests pass (the guard is green).
The menu item opened the window (title "Game Management documentation") and `GameManagementDocs.Open` opened a topic, run through `script eval`.

## Known gaps
- Real clicks on five "?" and "Learn more" buttons with stills, docked and reload checks, and 480/760/1200 px: UNVERIFIED (see CHECKS.md). Context ran out first.
- Rally 6.3 compile of the new code: UNVERIFIED.
- Rule 9 and 10 conventions (bold phrase without a final full stop is a UI label; message in backticks after "The message.") must be kept by stage 2 and 3 page writers.
- The state inspector gets one help row on top. The Foldout sections ("Software Effects", "Advanced") have no own "?" yet.

## Decisions made without you
- Wrote the code before the tests (the engine pattern was clear and the tests are over pages and wiring). The seeded bad page shows the quality tests can fail.
- The tests live in the existing `AbstractPixel.GameManagement.Tests` assembly (its asmdef now references the docs assemblies) so `internal` problem kinds are reachable.
- `StateProblemKind` is internal, so `ForProblem` is internal and the heading text lives in `ProblemHeadings`; a test fails if a new kind has no section.
- Both onboarding "Learn more" buttons point at `guide/set-up-a-game` sections; the Preferences "?" points at the `Preferences` heading there.
- The `api/` section is opened through `api/daily-api` and `ApiPage(typeName)`; stage 3 writes the pages.

## Repo and editor state
Library `main`, new files and changes committed by path (see commit). Lab Editor open (opened with `unity open .`), left in front. Rally untouched.
Lab untracked/deleted prototype files are the owner's and untouched. Library `ORCH-STATE*.md` changes are the orchestrator's, not mine.

## Traps found
- A background Lab does not recompile edits on its own: `unity command script recompile`, then `wait_compile.sh`.
- Python text mode rewrote CRLF to LF in edited files; convert back with sed before committing (done).
- The shell tool refuses heredocs with odd apostrophes; write script files with the Write tool.
