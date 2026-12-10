# 28 build progress

Start: context 119k (system prompt + tool lists, BUILDER/VERIFY, tickets 27+28). Library base ab6a278d. Test project: GmStrangerTest (6000.7.0f1, its Editor is open, auto-tick on).

| # | Row | State | ctx |
|---|---|---|---|
| 1 | 6.7 project ready | done: both clones were at ab6a278d | 125k |
| 2 | List warnings (Scene, Transitions, Save) | done: 0 from these modules after a clean compile (7 UAC0009 are Game Management) | 180k |
| 3 | Fix warnings for real | nothing to fix | |
| 4 | 6.3 still compiles | no code changed yet; sample YAML edit only | |
| 5 | Adopt 6.7 APIs | found 1: toolbar picker guard (see Handover) | |
| 6 | Save samples URP parts | done, 192/193 guard tests (11th is test-project churn, restored) | 221k |
| 5b | Toolbar picker button on 6.7 (builder 2) | done: 3 guards -> UNITY_6000_7_OR_NEWER, wording, 2 empty Unity 7 placeholders deleted. LOOK setup Done page: button shows (`tickets/28-stills/setup-done-6-7.png`). Scene System page: needs a set-up project, rechecked after step 9 setup | 150k |
| 7 | Tests + samples in Play | EditMode done (below); PlayMode sample tests + samples with real input NOT STARTED | 225k |
| 8 | Lint / code quality | n/a so far (no C# changed) | |

## Handover 2 (builder 2 stopped at ~215k, STOP_AT 250k)

Done by builder 2: toolbar row 5b, committed `f8526991`; both clones fast-forwarded to it (detached HEAD, `git fetch <Lab library> main && git merge --ff-only FETCH_HEAD`).
Tests (row 7), GmStrangerTest 6000.7.0f1, library at f8526991 content, EditMode:
- SceneManagement.Tests.Editor 229/229, Relocation.Tests.Editor 73/73, SceneScreens.Tests.Editor 4/4, Documentation.Tests.Editor 32/32, SceneTransitions.Tests.Editor 11/11, SaveSystem.Tests 503/503 (asm2.sh).
- SceneManagement.Editor.Tests 569/570 (first run, asm.sh): FAIL `SceneLifecycleTests.PlaceScenesOf_NewScenesGoToAddressables_MakesTheSceneAddressableNotInBuild`, message not captured (the rerun was cut off by a "Scene(s) Have Been Modified" dialog for the Settings Menu sample, answered Don't Save). UNVERIFIED cause: rerun this one test alone and read its message; not on ticket 27's known list.
- Samples.Shared.Tests 187/190: the 3 known from ticket 27 (`Sample04StartUpRuleTests` 1, `Sample10LaunchSceneTests` 2: this project has no scene system settings). Samples in Play with keyboard + gamepad: NOT STARTED.

Next, in order:
1. Row 7 samples in Play: real input means Input System devices (`InputSystem.AddDevice<Keyboard/Gamepad>` + `QueueStateEvent`), NOT OS input (orchestrator rule for this run).
   Sample test assemblies under `Samples/NN .../Tests` and `SaveSystem.Samples.Tests` are PlayMode (EditMode run said "no EditMode tests matched"): run them with
   `bash AgentScripts/E28/asm2.sh GmStrangerTest play <out> <assemblies>` (asm2 counts results; asm.sh cannot read list results).
2. Step 9 BUILD, scripts ready in GmStrangerTest (uncommitted there, compile clean on 6.7, not yet run):
   - `Assets/Ticket28/Ticket28Start.cs` (start scene: logs `[T28] start scene loaded: launches=N`, saves N+1 with `[Save]` fields, still, `SceneActions.ChangeTo(second)`, still mid-fade),
     `Ticket28Second.cs` (logs, waits for the change to finish, still, `Application.Quit`), `Ticket28Still.cs` (`ScreenCapture.CaptureScreenshot` next to the .exe).
   - `Assets/Ticket28/Editor/Ticket28Build.cs`: `Ticket28Build.Setup()` runs the scene system's own setup into `Assets/Ticket28/SceneSystem` (only if no settings asset),
     makes the two scenes + scene groups, wires the second group, gives the bridge its id, sets the start scene group. `Ticket28Build.Build()` = Development OFF,
     Windows x64, `Builds/T28/GmStrangerTest.exe`, writes every non-Log build message word for word to `Builds/T28/build-report.txt`.
   - Run: `unity command --project-path <GmStrangerTest> --result-only --timeout 600 script eval` or a `script run` wrapper calling `Ticket28Build.Setup` then `Build`
     (they are in Assembly-CSharp-Editor; `script run` cannot see it directly, use reflection: `System.Type.GetType("Ticket28Build, Assembly-CSharp-Editor")`).
   - Then launch the exe twice (no input needed, it quits by itself), read `%USERPROFILE%/AppData/LocalLow/<company>/GmStrangerTest/Player.log` each time:
     launch 2 must log `launches=1 note='saved on launch 1'`. Back up the existing save folder first (earlier release checks kept coin saves there) and restore it after.
   - Check `Builds/T28/GmStrangerTest_Data/Managed`: no `*Samples*` or `*.Editor*` DLLs. Library commit in the build: `f8526991` (includes `efb3f569`).
   - After setup, LOOK the Scene System page again: the "Scene picker  [Show the scene picker in the toolbar]" row (it only shows on a set-up project).
3. Decided without you (builder 2): the scene system is set up in GmStrangerTest itself (the ticket asks for the test scene in that project's Assets).
   Its ProjectSettings were already dirty from the 6.7 upgrade, so a revert would not be clean; leave it and say so in the notes.
4. Unity dialog tip: `AcceptUnityDialog.ps1` (UI Automation Invoke) did not press "Reload" on 6.7; `AgentScripts/E28/PressDialogButton.ps1 -Title <part> -Button <name>`
   sends the button a BM_CLICK window message (no OS input) and worked.

Uncommitted (mine): GmStrangerTest `Assets/Ticket28/` (build test, not library), Lab `AgentScripts/E28/{Toolbar28.cs,asm2.sh,PressDialogButton.ps1}` (Lab never commits these).
Helpers (Lab, not library): `AgentScripts/E28/Warn28.cs` (clean compile + console dump), `clean_samples.py`, `sync.sh` (copy Lab library files into the GmStrangerTest clone), `Toolbar28.cs` (opens setup Done page / Scene System page), `asm2.sh`, `PressDialogButton.ps1`.
