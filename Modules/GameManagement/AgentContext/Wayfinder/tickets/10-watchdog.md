# 10 Play-mode watchdog and the setup-toggle move

Type: implement      Blocked by: 09 (done)
Risk: medium
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 160000 ≤ BUILDER_CAP · checker 150000 ≤ CHECKER_CAP · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. Roughly one new runtime class with a pure rule, a Debugger card toggle and two small Preferences pages.

## Read first

- `../../PIPELINE.md`, `../../DECISIONS.md` (rounds 3 item 7 and "2026-11-29"), `../../DESIGN.md` "Play-mode watchdog".
- Code: `Runtime/Machine/GameStateMachine.cs` (Top, Stack, IsInDelay, AppliedEffects, Changed, Applied),
  `Runtime/Machine/Effects/StateEffectResolver.cs` and `GameEffects.cs`, `Runtime/Unity/Driver/GameStateDriver.cs`,
  `Runtime/Unity/Sink/UnityEffectSink.cs` and `TimeScaleEase.cs`, `Runtime/State/GameCursorController.cs`, `GameHud.cs`.
- Editor: `Editor/Settings/GameManagementSettingsProvider.cs` (the Debugger card, `AddSetupWindowControls`),
  `Editor/Onboarding/Window/OnboardingAutoOpen.cs`, `Editor/Onboarding/Window/Pages/OnboardingWelcomePage.cs`,
  `Modules/SceneManagement/Editor/OpenWithGroup/SceneOpeningPreferencesProvider.cs` (the model for a Preferences page),
  `Modules/SceneManagement/Editor/Settings/SceneSystemOnboardingWindow.cs` (the Scene System's own turned-off value).

## What the watchdog is

A warn-only observer. It compares what the game is doing with what the top state wants, and it prints a warning when
they differ for too long. It changes nothing: no state, no effect, no time scale. It exists because the worst bug in
the old system was time stuck at 0, and a developer needs to be told when that happens (must-have 1 in PLAN-OVERVIEW).

### Rules

| Rule | Warns when | Stays silent during |
|---|---|---|
| A: effects differ | A state is on top, and the real time scale, cursor, HUD or enabled input maps differ from what the stack wants, for longer than the grace period | an ease running, an execution delay, a scene change, any effect the state leaves as "keep" (null) |
| B: stuck at zero | No state is active, time scale is 0, and it stays so past the grace period | a scene change in progress, and the grace period after the last scene or machine event |

### Decided (owner and planner, 2026-11-29; do not ask)

- Grace period: 3 seconds of unscaled realtime. Time scale counts as equal within 0.01.
- All four effects are watched. The cursor is compared with what `GameCursorController` would write for the current
  device, so a gamepad hiding the cursor is not a mismatch. Maps are compared by identity.
- One warning per episode. The watchdog warns again only after the game matched the wanted effects once.
- A script that sets time on purpose (hit-stop, slow motion) warns once after the grace period. There is no per-script
  opt-out. One setting turns the watchdog off.
- Runs in the Editor and in Development Builds. It is compiled out of Release builds, and costs nothing there.
- Scene change window: from the first scene load or unload event until the frame after `activeSceneChanged`. Every
  scene event and every machine step restarts the grace timer. The watchdog must not reference the Scene System
  assembly.
- Message: starts with `[Game management]`, then what differs (state, effect, observed value against wanted value),
  where it was seen (the top state asset, pinged by the log call), and how to fix it (find the script that writes the
  value, or leave it to the state). Plain words, one message.
- The rule itself is a plain C# class with no Unity types, fed values each frame, so tests need no Play mode. A thin
  Unity part reads the real values.
- The machine's own `AppliedEffects` is not the thing compared. The real world is.

## Must-haves

1. Watchdog rules A and B as above, in `Runtime/Watchdog/` (one type per file), driven from `GameStateDriver.Step`.
2. It never writes anything. A test fails if it calls the sink or the machine.
3. Silent during an ease, a delay and a scene change. Warns once per episode and re-arms after a match.
4. A setting "Warn when effects differ" on `GameManagementSettings`, default on, shown in the Debugger card of the
   Project Settings page. Old settings assets that lack the field read as on.
5. Domain reload off: statics reset, so a second Play session warns again. A script reload leaves the driver with a
   null watchdog: it rebuilds or skips quietly and throws nothing (`Tests/Reactors/ReactorCodeReloadTests` is the model;
   a component with a plain C# field made in `Awake` must rebuild it in `OnEnable`). A static that holds only names takes
   `[NoAutoStaticsCleanup]` behind `#if UNITY_7000_0_OR_NEWER`.
6. Preferences: a new page `Preferences/Abstract Pixel/Game Management` (SettingsScope.User, built like the Scene
   System's `Preferences/Abstract Pixel/Scenes`) holds "Show the setup window in a new project". The value stays where it
   is (`EditorUserSettings`, per project). The toggle is removed from the Project Settings card (the "Set up states..."
   button stays). The setup window's welcome page checkbox "Don't show again" stays in sync with it, both ways.
7. The Scene System gets the same toggle on `Preferences/Abstract Pixel/Scenes` for its own setup-window value, if that
   value is not already on a Preferences page. Its storage stays as it is.

## Done and verified

- Tests first, seen failing. For the rule: each rule's warning, silence during ease, delay, scene change and a
  `KeepLast` and a `SetToOne` no-state setting; one warning per episode; re-arm; tolerance edge (0.0099 and 0.0101);
  grace edge; no write. For the toggle: reads and writes the stored value; a Project Settings card without the toggle;
  welcome page and Preferences stay in sync; an old asset reads watchdog on.
- Play mode in the Lab, Sample 01, real input (keys and gamepad through `EditorProbe` `Key` and `Pad`): Pause, Resume,
  Back, Settings and Play again give no warning.
- Each problem caused on purpose gives exactly one warning with the right start and wording: (a) a script sets time to 0
  while Play is on top; (b) a script shows the cursor while Play hides it; (c) a script turns off a map the state wants;
  (d) no state active and time left at 0. Read each message: does it say what, where and how to fix it?
- Two Play sessions in a row with domain reload off: the second behaves like the first. A script recompile during Play
  throws nothing.
- Preferences: open the page from Edit > Preferences with the real menu, flip the toggle, close and reopen Unity's
  window, then open the setup window: the checkbox matches. Same for the Scene System page.
- Rally flows are checked in tickets 11f and 11g, not here.
- Module tests pass, clean compile in the Lab and in Rally (6.3).

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/SceneManagement/Editor/OpenWithGroup Modules/SceneManagement/Editor/Settings

## From ticket 09 (S3)

- A script reload with domain reload off keeps a component but loses its plain C# fields, so `OnEnable` can find them
  null. `StateMenuReactor` and `StateAudioReactor` threw there until S3 made them rebuild the watch in `OnEnable` and
  tolerate it in `OnDisable`. Any watchdog component with a plain C# field made in `Awake` must do the same.
- A static that only holds type names or other data that is still right after a reload takes `[NoAutoStaticsCleanup]`
  behind `#if UNITY_7000_0_OR_NEWER` (see `RequesterLabel`); otherwise the Unity 7 analyzer prints UAL0010.
