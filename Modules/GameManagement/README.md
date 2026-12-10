# Game management

Controls which named situation the game is in (main menu, play, pause, game over, game win) and what each one does to
time, cursor, HUD and input maps. Words: [GLOSSARY.md](GLOSSARY.md). Design and decisions:
[AgentContext/README.md](AgentContext/README.md). A working example: `Samples/01 Minimal Game/`.

Needs the Input System, and the menus need Unity UI and TextMeshPro (see "Packages your project needs" in the library's `README.md`; import the TMP Essential Resources once, or menu text does not show). `GameStateAudioTrigger` also needs the BroAudio package; without it the rest of the module works (see Troubleshooting). Play logs one `[BroAudio] Initialize failed` line when BroAudio is installed but unused: that line comes from the BroAudio package, so remove the package if you do not use it.

## Daily use

From code: `GameStates.Request(state)`, `GameStates.Leave(state)`, `GameStates.IsActive(state)`, `GameStates.Top` and
the `GameStates.Changed` event.

All of these are in the namespace `AbstractPixel.GameManagement` (`using AbstractPixel.GameManagement;`). There is no start-up call: the first
`GameStates` call builds the machine from the project's settings. Smallest flow:

```csharp
using AbstractPixel.GameManagement;
using UnityEngine;

public class Flow : MonoBehaviour
{
    [SerializeField] private StateSO play;
    [SerializeField] private StateSO pause;

    private void OnEnable() { GameStates.Changed += OnChanged; }
    private void OnDisable() { GameStates.Changed -= OnChanged; }
    private void Start() { GameStates.Request(play); }
    public void Pause() { GameStates.Request(pause); }   // GameStates.Top is now pause
    public void Resume() { GameStates.Leave(pause); }

    private void OnChanged(TransitionRecord record)
    {
        // record.State is the state; record.Kind is Entered, Applied or Left.
        Debug.Log(record.State.name + " " + record.Kind);
    }
}
```

`Request`, `Leave` and `LeaveTop` return a `StateCallResult` (Applied, Ignored, Refused, Waiting or Queued, with the journal reason) that you may ignore. A refused request (a higher state is active, or the state is not in the catalog) shows in the debugger journal,
and in the Console when the cause is a setup mistake. `Changed` fires `Entered` when the state joins the stack and `Applied` once its delay has passed
and its effects are on. Leaving a state fires `Left` for it, and `Applied` again for the state that is on top afterwards.

From a scene, add components:

| Component | What it is for |
|---|---|
| `SceneStartRequester` | Enters a state when the scene starts (Play in a level) |
| `StateButtonRequester` | UnityEvent buttons: Enter, Leave or Toggle a dragged state |
| `InputToggleRequester`, `BackRequester` | Pause and Back from input actions |
| `EventRequester`, `PollRequester`, `NextStateRequester` | Requests from events, from a condition you write, or after a state leaves |
| `StateMenuReactor`, `HudToggleReactor`, `StateAudioReactor`, `GameStateAudioTrigger` | Menus, HUD and sounds that follow the states |

## Setup

- One `GameManagementSettings` asset per project: the state catalog, what time does with no active state, and the input
  source. The Editor keeps it in Preloaded Assets.
- One `StateSO` asset per state: delay, leave on scene change, parents (a state with parents is a sub-state) and
  effects (time with ease, cursor, HUD, input maps). Each effect can follow the parent.
- The catalog's order is the rank: a state higher in the list outranks a lower one, and a request for a lower state is refused while a higher one is active. The Setup window makes the order Game Win, Game Over, Settings, Pause, Play, Main Menu, so an end screen cannot be covered by Pause or Play.
- A state's **Input maps** group chooses which input maps are On, Off or left alone while that state is active (Game Management never changes a map the state did not list). It does not open the state: the **Open and close** group on the same state does that (see "The pause key").

`GameCursorController` is the only writer of the cursor. It hides it while a gamepad is in use.

### Setup window

`Tools > External Project Tools > Game Management > Set Up Game Management` opens by itself once per Editor session while
the project has no settings of its own (never in batch mode, Play mode or tests; "Don't show again" is per project).

- It makes the settings, the state list, the states you tick (Play always) and, for each, either a copy of the library's menu
  (`Runtime/MenuPrefabs`, with a State Menu Reactor, wired buttons and gamepad selection) or, for "Use my own", a reactor
  on your prefab. Nothing existing is written over: a taken name gets a new one and the Ready page says so.
- A settings asset inside a package (a sample's) is not the project's: the Settings page shows it read-only with a warning
  and **Create settings**, and nothing writes into it.
- Run it again from the Settings page ("Set up states...") to add a menu you skipped; the menus you have are locked.
- Copied menus: Restart and Main Menu leave the end state first (Game Over and Game Win outrank Play and Main Menu).
  Buttons that need your scenes (Restart from Pause, Next Scene) are removed. A key to open Pause (Input Toggle Requester)
  and a Back key (Back Requester) are yours to add.

### The pause key

The Setup window cannot choose your key. Do this once, with no object in your scene:

1. In the Project window, open your Input Actions asset (**Window > Input System > Input Actions** edits it). Make an action named Pause bound to Escape and press **Save Asset**. An asset that was written by hand and never saved in that editor has no actions to drag.
2. Select the asset in the Project window and open its arrow: each action shows as a small asset under it (Pause).
3. Select your Pause state, open the **Open and close** group, and add Pause to **Toggle input actions** (the **+** button), and add Back to **Leave State input actions**.

Pressing the key opens Pause from Play, and pressing it again leaves Pause. The same rank rules apply as for any request, so Pause is refused over Game Over. The key works in every state, even a state that turns other action maps off. Without the setting, you can still add an **Input Toggle Requester** to a scene object (its Action field and a state): if both use the same key, one press sends one request.

### Which key does what when states are stacked

- A state can have several **Toggle input actions** (for example Esc and a gamepad Start button) and a **Leave State input actions** list (for example Back and gamepad B). Both are in the **Open and close** group of the state.
- A **Toggle** press opens the state when it is not active, and leaves it only while it is **on top**. If the state is active but another state is above it, the press does nothing, and the Console says why in one line. Example: a Play key while Pause is open does nothing, so it never takes Play away from under Pause.
- A **Leave State input actions** press only closes the state while it is on top. It never opens the state.
- One press goes one step: if Pause and Settings both list Back, one Back press closes Settings, not Pause as well. If one action is listed on two states, each state is judged on the stack as it was when the key was pressed.
- This is the same for a State Button set to Toggle, an Input Toggle Requester and the state's own list.
- Why the state holds the keys: Pause needs Esc, Start and Back, and three components that do the same job are harder to find than one list on the state.

## In-game debugger

A read-only panel, top right: the state stack, the effects in force, the last refusal and the newest journal lines.
It never takes input or the cursor, and works at time scale 0. It starts closed.

- Editor: F8 (change it in Edit > Shortcuts).
- Any build, and the Editor: set **Show or hide debugger** in the Debugger card. Input maps a state switches off do not silence it.
- Builds: Development Builds hold it. A release build holds its code and UI assets only with **Include the debugger in release builds** on.
- A state's colour follows its place in the state list. The first six differ.

## Game State Debugger window

Editor only. **Tools > External Project Tools > Game Management > Game State Debugger** opens a dockable window that follows
the running game's journal live (empty outside Play: "No transitions yet.").

- List: index, time, event, state, requester, reason. Index 1 is the newest record and keeps its number while you filter or sort.
- Toolbar: pick any mix of Entered, Applied, Refused and Left (Refused alone shows only refusals); Newest first or Oldest first.
- Footer (drag the bar above it to resize): what the selected row changed, only the effects that changed, and the stack before and after.
- Click a State to select its asset. Click a Requester to select the object that asked, when you pass it
  (`GameStates.Request(state, name, this)`; the requester components do). A requester that is destroyed, not an object, or in an
  unloaded scene is greyed, and its tooltip says why. The journal holds the object weakly and only in the Editor.

## Documentation

In the Editor: **Tools > External Project Tools > Game Management > Open Game Management Documentation**. Every "?" and "Learn more" button
opens the matching page. The window has seven guide pages (get started, concepts, set up a game, requesters, reactors, debugger,
troubleshooting), a page for each public type under API, and **Write Missing API Pages** (same menu) writes a page for a new type.
A test fails when a public type has no page.

## Known limits of the daily API

- `GameStates.Request` and `GameStates.Leave` return `void`. Game code cannot see in code that a request was refused: a refusal raises no
  `Changed` event. Read the Console line that starts with `[Game management]` or the Game State Debugger journal instead.
- `Leave` needs the state. There is no call that leaves whatever is on top. A Back key reads `GameStates.Top` first.
- The Play-mode watchdog in `GameStateDriver` is compiled where Unity defines `UNITY_ASSERTIONS`: the Editor, Development Builds on Unity 6.3,
  and builds whose managed code variant is Checked or Debug on Unity 6.7 and later (which replaced `DEVELOPMENT_BUILD`).

## How Rally Shift uses it

State assets are in `Assets/[1]Project/ProjectServices/GameManagment/States/`, with a persistent setup in
`GameManagment.prefab` and Rally's request adapters for pause, game over and win. The flows are in
[AgentContext/FLOWS.md](AgentContext/FLOWS.md) (written against the old system) and the recordings in
[AgentContext/Parity/README.md](AgentContext/Parity/README.md).

## Tests

`Tests/AbstractPixel.GameManagement.Tests` is the EditMode assembly. The sample has its own PlayMode flow test.

## Troubleshooting

- **A scene shows "Missing Script" where a `GameStateAudioTrigger` was.** The BroAudio package (`com.ami.broaudio`,
  https://github.com/man572142/Bro_Audio) is not installed. Only `GameStateAudioTrigger` needs it: it lives in its own
  assembly, `AbstractPixel.GameManagement.BroAudio`, which Unity skips without the package. Install BroAudio and the
  component comes back. The Editor logs one warning that names the package when such a scene opens.
- **A button or menu does nothing and the Console shows a line starting `[Game management]`.** Each of these lines names the object and the
  fix. They appear for: a state that is not in the state catalog, a requester or State Menu with no state, a State Menu with no content,
  an Input Toggle Requester with no action, and settings missing from Preloaded Assets. A state's inspector lists the same mistakes under
  **Problems** (also: input map rules with no input asset, a state that stops time with no key to leave it, and a state list slot left
  empty after a state asset was deleted).
