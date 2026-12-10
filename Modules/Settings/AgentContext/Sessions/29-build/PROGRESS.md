# 29 build progress

Start: ctx 115k (the system prompt, memory and tool lists are ~70k before any read).
Test project: GmStrangerTest (6000.7.0f1); library clone synced from the Lab with `AgentScripts/E28/sync.sh <path under library>`.
Still helper (Lab, never committed): `AgentScripts/E29/Still29.cs` + `s29.sh <Method> '<json args>'`.
- `OldSceneSetup [page]` opens the old setup at page 0..8 (first-time flow, though the project is set up).
- `OpenMenu [menu path]`, `Press [window type, button text]`, `Close [window type]`.
- Still: `Grab2x [type, width, height, "x"]` then `Save [type, out.png]` (lays out at w x h, saves 2w x 2h). Height <= 500.
- Compile: an Editor in the background does not refresh by itself. Run a `script run` that calls
  `AssetDatabase.Refresh(ForceSynchronousImport)` + `CompilationPipeline.RequestScriptCompilation()`, then poll
  `editor status`, and check `Library/ScriptAssemblies/AbstractPixel.SceneManagement*.dll` times are newer than the edit.

| Row | State | ctx |
|---|---|---|
| 1 Before stills | done: `tickets/29-stills/before-setup-p0/p4/p8.png`, `before-docs-home.png`, `compare-save-setup.png`, `compare-save-docs-home.png` | 165k |
| 2 Accent colour | done: `Editor/Branding/SceneSystemBranding.cs` (#F0705A dark theme, #C4442E light theme) | 210k |
| 3 Docs: accent, title, level badge | done: docs accent, title "Scene System documentation", Home `<!-- level 0 -->`. After still: see below | 215k |
| 4 Setup window on the shared onboarding base | done (builder 2): compiles clean in GmStrangerTest, no CS warnings; old view deleted | 235k |
| 5 After stills | setup: after-setup-welcome / p4 (Scene Sets) / allset .png. Light theme NOT done | 236k |
| 6 Tests: onboarding + scene docs | | |
| 7 Commit, fast-forward clones | | |

## Handover (stopped at the context limit, 250k)

### Row 4 plan: port the scene setup to `OnboardingWindowBase<TContext>` (like `SaveOnboardingWindow`)
The old window (`Editor/Settings/SceneSystemOnboardingWindow.cs`, 141 lines) hosts `SceneSystemSetupView` (769 lines, 9 pages
by an enum, its own logo, pill and footer). Keep the step logic; move the shell to the shared base.
1. New folder `Editor/Onboarding/` (the Settings folder is far over 8 scripts): `SceneOnboardingWindow` (ModuleName
   "Scene System", PageFolder, UseStepsRail true, CreatePillAccent/CreateWindowAccent = `SceneSystemBranding.Accent`,
   CreateWelcome = the old Welcome line, CreateOpenOnce from the old `IsTurnedOff` keys so "Don't show again" keeps
   working), `SceneOnboardingContext : OnboardingContextBase` (holds `SceneSystemSetupChoices`, the migration plan,
   created settings, setup error; RunAgain = settings asset exists).
2. `Editor/Onboarding/Pages/`: one UXML shell + uss copied from Save's (`SaveOnboardingPage.uxml`/`SaveOnboarding.uss`,
   renamed `scene-ob-*`), a `SceneOnboardingPage` base like `SaveOnboardingPage` (Heading, Intro, BuildBody), and one
   page per step: Folder, NewScenes, LaunchScene, LoadingScene, SceneSets, OpeningScenes, Ready, AllSet. Move each
   `ShowX` body from the old view into its page; `RefreshFooter`'s per-page rule becomes `context.CanContinue` +
   `context.Changed()`; a choice-card click re-wires the page (the old `Show()`). Ready's `Leave` runs
   `SceneSystemSetup.Run` and returns false on error (shows it). Opening Scenes is the only page shown on a run again
   (`ShownOnRunAgain`). AllSet: tick, `ScenePickerToolbarHint.Centered()`, buttons "Open the settings page" + "Read
   the guide", like `SaveAllSetPage`. BuildPreview per page from the old Ready lines (`SceneSystemSetup.LaunchSceneLine` etc.).
3. Terminology block + "Learn more" (`SceneSystemTerms.WordsPerStep`, `SceneSystemDocTopics.Setup*`) go at the top of
   each body, as now.
4. Settings page (`SceneSystemSettingsProvider.cs:322`) embeds the old view when there is no settings asset: replace with
   a button that opens the new window (Save's settings page does the same). Then delete `SceneSystemSetupView.cs` and the
   old window; keep `MenuPath` and the `IsTurnedOff`/`TurnedOffChanged` API (the Preferences page uses it: grep first).
5. Lab `AgentScripts/E28/Toolbar28.cs` reflects into the old view; it is a helper, update or drop it.
6. LOOK: 2x stills of Welcome, a choice page and All set next to `compare-save-setup.png`; dark and light theme once.
   Tests: `AbstractPixel.EditorModules.Onboarding.Tests.Editor`, `AbstractPixel.EditorModules.Documentation.Tests.Editor`,
   `SceneManagement.Editor.Tests` (`AgentScripts/E28/asm2.sh`).

## Handover 2 (builder 2, stopped near 250k)

Done and committed ("29: scene setup on the shared onboarding base"):
- `Editor/Onboarding/`: `SceneSystemOnboardingWindow` (kept the old public name and MenuPath; now `OnboardingWindowBase`), `SceneOnboardingContext`,
  `SceneSystemOnboardingAutoOpen` (`OpenOnce`, key prefix keeps the old "TurnedOff" key). `Pages/`: shell uxml+uss copied from Save
  (`scene-ob-*`), `SceneOnboardingPage` base (Heading, Intro, Topic, NewWords, Problem, NextTextFor, Redraw/AnswerChanged),
  one page per step + `SceneSetDraftCard`. Run again shows Opening Scenes + All set.
- Settings page: the embedded setup is now a "Get started" button; the page redraws on `projectChanged` once the asset exists.
- `SceneSystemSetupView.cs` deleted. Asmdefs: Editor, Documentation.Editor and Editor.Tests reference `AbstractPixel.EditorModules.Onboarding`.
- Test added: `SetupWindowPreferenceTests.TheOldWindowsTurnedOffValueStillCounts`. get-started.md "Run it" text updated.

Next (not done):
1. Look at `tickets/29-stills/after-setup-allset.png` (taken, not looked at) and `after-setup-welcome.png`; fix plain faults.
2. Light theme: one still (dark/light). Choice cards still use the shared blue selection (EditorUI.ChoiceCard), not the accent.
3. Docs image `Images/scene-system-setup.png` + its marks in get-started.md show the OLD window: retake at Scene Sets (`s29.sh NewSceneSetup '[4]'`).
4. Run tests (`AgentScripts/E28/asm2.sh GmStrangerTest editor <out> AbstractPixel.EditorModules.Onboarding.Tests.Editor AbstractPixel.EditorModules.Documentation.Tests.Editor AbstractPixel.SceneManagement.Editor.Tests`) and the lint.
5. Play through once for real: first run in a project with no settings (Set up makes the asset), and Finish.
6. Fast-forward both clones (GmStrangerTest clone has the files copied, uncommitted; SettingsStrangerTest not touched).
Lab helpers (never committed): `AgentScripts/E29/Compile29.cs`, `Still29.NewSceneSetup(page)` (-1 = welcome). `AgentScripts/E28/Toolbar28.cs` still reflects into the deleted view (Lab-only, not compiled by the Lab project).
