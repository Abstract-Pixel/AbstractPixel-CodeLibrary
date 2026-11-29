# 11b-A State machine: scene start, refusals, loops, destroyed objects, reload (stage A)

Type: implement (stage 1 of mega ticket 11b)      Blocked by: 11a
Risk: big (game logic: the state machine's queue, the scene-change rule, the driver and reload)
Models: builder claude-sonnet-5-5 high · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (owner's rule, 2026-11-29: Sonnet on high; LIMITS.md default for builders is medium)
Budgets (tokens): builder 300000 ≤ BUILDER_CAP · checker 400000 ≤ CHECKER_CAP (2 sessions, CHECKER_MAX_SESSIONS) · orchestrator 120000 ≤ ORCHESTRATOR_CAP · fix reserve 100000 (FIX_RESERVE)
Estimate basis: planner guess, no history: 12 rows at about 15000 each (about 180000), plus the Lab and Rally compiles and three Play checks. The four old parts for these rows had builder caps adding up to 900000, so this 300000 cap is the main risk (see the mega ticket, "Risks").

## Read first

- `../../PIPELINE.md` (commands, lint, the owner's files, unattended limits).
- `../../Sessions/11a-code-read/HANDOFF.md` ("Traps found").
- `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md`: rows F01, F02, F04, F05, F07, F08, F09, F12, F13, F14, F15, F30. Read each row's Steps, Location, Expected and Actual.
- `../../Sessions/11a-code-read/VERIFY-1.md`: F01's scene order is not proven for levels 2 to 4 (ticket 11f proves it); whether Unity resets `Time.timeScale` and the cursor on Stop is not established.
- `../../DECISIONS.md`, "Rally's Start and Play order". Do not change Rally in this stage.
- Code: `Runtime/Machine/GameStateMachine.cs` (`Enqueue` loop, `CloseFrom`, `Enter`, `Record`, `ApplyEffects`, refusal messages about lines 172 to 205, `RunLeaveOnSceneChange`); `Runtime/Unity/Sink/UnityEffectSink.cs`; `Runtime/Unity/Sink/GameHud.cs`; `Runtime/Requesters/SceneStartRequester.cs`; `Runtime/Requesters/Shared/NextStateRule.cs`; `Runtime/Unity/Driver/GameStateDriver.cs` (`Ensure`, `CreateMachine`, `Tick`, `Step`, `UseInputSource` near lines 23 and 40); `Runtime/Machine/GameStates.cs` (`machine`, `Use`, `Machine`); `Runtime/Reactors/StateMenuReactor.cs` (`Awake`, hide); `Runtime/Reactors/HudToggleReactor.cs`; `Runtime/Audio/GameStateAudioTrigger.cs` (read only; stage C moves it).
- Rigs to reuse: `Tests/Machine/MachineTestRig.cs`, `Tests/Machine/FakeGameClock.cs`, `Tests/Machine/RecordingEffectSink.cs`. Pure C#; the EditMode tests need no Editor.
- Owner's `../../Tools/TRAPS.md` (Editor and reload) and `../../Tools/EditorProbe.cs` (queued keys).

## Rows and must-haves

1. **F02 (high), a throwing `Changed` handler on Left.** Expected: every state closes, effects follow the new top, the exception is logged once, the machine keeps working. Test `F02_...`: a handler throws on Left; open Pause, open Settings, leave Pause; assert the stack, the effects and the queue.
2. **F05 (high), a throwing effect sink step.** Assumed: when one step throws, log it once, run the remaining steps, and set `lastApplied` to null, so the next request sends every effect again. Test `F05_...`: a HUD subscriber throws during apply; the next request with the same effects applies the HUD.
3. **F12 (medium), a looping sound is lost under a sub-state.** Assumed: a state that started a loop owns it. A sub-state's `Entered` or `Left` never stops another state's loop, and the covered state's loop resumes when it is on top again. Test `F12_...`: a looping activation sound on Pause; open Settings over it; Back; the loop plays again.
4. **F01 (high), a menu state leaves on a scene change and nothing asks for Play again.** Cause: a refused request is forgotten, and a scene change has no step that enters the new scene's start state. The fix goes in the module. Assumed: a request refused because a higher state is active is kept (one pending request per requester) and tried again when that state leaves. The builder picks the mechanism (F01 gives two options) and writes the choice and its reason in the hand-off. Test `F01_...`: Start is active (higher); a level's `SceneStartRequester` fires and is refused; leave Start on the scene change; assert Play is entered. Play check: the Sample 01 flow is unchanged (the Lab has no Start state, so the unit test and the generic cure are the check).
5. **F30 (high), Rally levels 5 to 13 never request Play.** Assumed: `SceneStartRequester` gets one option, "fire on every scene change", default off, so existing projects behave as now. Rally's boot prefab turns it on. That Rally change belongs to ticket 11f: this stage writes the exact change into its hand-off and does not make it. Test `F30_...`: with the option on, the requester fires on each scene change; with it off, it fires once, as today.
6. **F04 (high), a `Changed` handler that answers a refusal with another Request loops forever.** Fix: a named constant bounds the steps one `Enqueue` runs. Past the bound the machine stops, logs one error that names the loop, and clears the queue. The bound covers every record kind, including the `NextStateRule` A-to-B and B-to-A chain. Test `F04_...`: the handler from the row; the call returns; the error is logged.
7. **F14 (medium), refusal messages say what, not where or how to fix.** Each refusal names the place to fix it, for example "add it to the state list in Project Settings > Abstract Pixel > Game Management". The empty-name case and the null-catalog case print the right text. Test `F14_...`: each refusal text contains the place and the fix.
8. **F07 (high), the hidden driver destroyed mid-play is never made again.** Assumed: the facade (`GameStates`) checks for a live driver on each use. A missing driver is made again and attached to the same machine, so `Tick`, the delay end and the scene-change leave continue. If no driver can be made, the Request logs one error that names the missing object and how to restore it. Test `F07_...` (EditMode): destroy the driver object, call `GameStates.Request` with an execution delay, tick the fake clock; the delay ends.
9. **F15 (medium), a reactor whose content is its own object hides itself for good.** Assumed: the reactor never switches off its own object. If content or hud is set to the same object, `Awake` logs one warning that names the object and says the content must be a child, and does nothing to hide it. Test `F15_...`: content set to self; after `Awake` the object is still active and the warning is logged once.
10. **F08 (high), `GameStates.Use(machine)` is not driven.** Assumed: a machine given to `Use` gets the same driver behaviour as the built one (tick, leave on scene change, watchdog). An older driver stops driving the old machine. Test `F08_...`: a custom machine with a delay and a scene change; both end as they would for the built machine.
11. **F09 (high), a script reload during Play loses the stack, while time, cursor, HUD and maps stay as they were.** Assumed (owner confirms at go): the stack is not restored. The world is set to what an empty stack wants, and one message says the stack was lost and how to continue. A full restore is a new ticket if the owner wants it. The builder finds a way to see that a reload happened (the old driver's machine is null after reload, per F09). Test: an EditMode test of the reset path with a fake "lost" machine. Play check (real reload, not key input): edit a script during Play so Unity recompiles; the message appears and the world is empty-stack.
12. **F13 (medium), `UseInputSource` before the machine exists does nothing and says nothing.** Assumed: the source is kept and given to the machine when it is built. Test `F13_...`: call `UseInputSource` first, then request a state; the given source is used.
13. Each row is fixed with its test seen failing first. Test names start with the row Id.
14. Existing module tests pass with no change of meaning.
15. Low rows stay `OPEN` and are not fixed here: F22 (spam; the hand-off lists it for the owner), F23 (area 1), F26 (area 4; a note for ticket 11e).

## Play checks (builder, once each; the verifier repeats them)

- Sample 01 in the Lab Play mode, with keys: Pause opens, Settings opens from Pause, Back closes it. No `[Game management]` message in the normal flow. Record in `CHECKS.md` with the input column "keys (queued through EditorProbe)".
- Row 8: in Play, destroy the `[Game State Driver]` object from a test script, then request Game Over; the delay ends and Play continues. Input column: "code call".
- Row 11: the real script reload described in the row. Input column: "not key input".

## Done and verified

- Rows F01, F02, F04, F05, F07, F08, F09, F12, F13, F14, F15, F30 read `FIXED <commit>` in FAILURE-SCENARIOS.md.
- The verifier re-runs the F01, F02, F04, F05, F07, F08 and F13 tests against the parent commit and sees each one fail. It repeats the Play checks above.
- Module EditMode tests in the Lab pass, or every failure is `KNOWN` in `check_known_failures.sh`. Lint clean on the changed files (`lint_gm.sh --since <parent commit>`).
- Clean compile in the Lab (Unity 7) and in Rally (Unity 6.3), because runtime code changed.
- The hand-off `Sessions/11b-A-state-machine/HANDOFF.md` has: the F01 mechanism and its reason; the exact Rally change for F30 (for 11f); the F09 decision; the low rows still `OPEN`.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests
