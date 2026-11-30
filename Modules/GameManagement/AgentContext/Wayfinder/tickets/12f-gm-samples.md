# 12f Game Management samples with tick-along pages

> **2026-11-30: CUT.** Not run. See ticket 14 for why.

Type: implement      Blocked by: 12e
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 250000 ≤ BUILDER_CAP · checker 220000 ≤ CHECKER_CAP · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Five new graphics-free samples with a flow test each, plus the page format for all six.

## Read first

- `../../PIPELINE.md`, `../../DOCS-QUALITY-BAR.md`, `12e-gm-docs-types` hand-off, the library `CLAUDE.md` (samples layout), the Scene
  System samples and their pages (`Pages/samples/`, `SceneDocsTimeline*.cs`) as the reference.
- `Samples/01 Minimal Game` (the pattern: Editor-only assembly, scenes, scripts, PlayMode flow test, its 11-line `README.html`).

## Must-haves

1. **Five new samples**, each graphics-free, in `Modules/GameManagement/Samples/` as Editor-only assemblies (the `UNITY_EDITOR`
   constraint, `autoReferenced: false`). They are never copied into a project's `Assets` and never go into a build.
   - `02 Sub-states with two parents` (one Settings sub-state over Main Menu and Pause)
   - `03 Pause and Back by input` (an Input Toggle Requester and a Back Requester, with key and gamepad bindings)
   - `04 Delay and time ease` (a state with an execution delay and a time ease)
   - `05 Debugger and the watchdog` (the overlay and window, and a button that sets time to 0 on purpose so the watchdog warns)
   - `06 A custom input source` (a small script that returns the live `InputActionAsset`)
2. **A PlayMode flow test for each**, driving every feature through the inputs it offers (key, gamepad button, UI button), checking what
   the player sees after each step. Sample 01's flow test is the model. Real input is marked in `CHECKS.md`.
3. **Each sample has a page** in `Pages/samples/NN.md` (Sample 01's `README.html` becomes `samples/01.md`): what it shows, "The lines that
   matter" (code blocks with `source=` fences that the test checks), "Next steps", and "Try it" steps.
4. **Tick-along.** A Game Management timeline source subscribes to `GameStates.Changed` in the Editor only, so the "Try it" steps tick
   in the docs window while the reader presses Play and does the step (the engine's `done-when` and timeline pieces, from 12b).
   An `open-sample` action opens the sample scene from the page.
5. Samples follow the module's rules: no game names, graphics-free, plain words, tests first for logic.

## Done and verified

- Each sample opens from its page, plays with real input, and its steps tick as the states change (a Play mode run for each, with a still).
- Flow tests pass in the Lab (foreground). Module and Scene docs tests are green. Clean compile in the Lab and in Rally.
- No sample files appear in a build or in `Assets`. A page for each sample passes the quality tests.
- The checker plays two samples as a stranger from the page alone and lists any step that did not tick or was unclear.

## Stale if

Modules/GameManagement/Samples Modules/GameManagement/Editor Modules/GameManagement/Runtime EditorModules/Documentation
