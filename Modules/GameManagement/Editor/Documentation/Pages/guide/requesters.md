# Requesters <!-- level 0 -->

<!-- layout new -->

Adding a state: a requester is a scene script that asks for a state to be entered or left. Add one to an object in your scene. The state must be in the state list first.

Every component below is in Add Component > Abstract Pixel > Game Management.

| Component | When you add it | What it asks for, and what the player sees |
|---|---|---|
| Scene Start Requester | A scene should open in a state | Its state, once when the scene starts. The player sees Play in a level, or Main Menu in the menu scene. |
| State Button Requester | A button should change state | Enter, Leave or Toggle, picked on the button. The menu or level changes on click. |
| Input Toggle Requester | A key should open and close a state | Its state, when the action is pressed. Pause opens on the key and closes on the next press. |
| Back Requester | A Back key should close a state | To leave its state, only while it is on top. Settings closes back to Pause. |
| Event Requester | An event or animation should ask | Its state, when a UnityEvent or an animation event calls Raise. The player sees whatever the state does. |
| Poll Requester (needs a small script) | Your own check should ask | Its state, each time your check becomes true. Game Over when health is zero, for example. |
| Next State Requester | One state should follow another | The state it opens when the state it watches closes. Main Menu after Game Over closes. |

## Trigger a state from your game rules (win, lose, bonus) <!-- level 1 -->

Your game decides when the player wins or loses, for example when health is zero. The state machine decides if the ask is allowed (rank rules and parents) and runs the effects. The machine never decides when. The rule itself (health, score, timer) stays in your game. It is never in the library.

```text
(1) your game event
      |
(2) Fire()
      |
(3) rules check
      |-- ok --> (4a) the state opens
      '-- no --> (4b) Refused + reason
```

1. **Your game event:** health reaches zero, a timer ends, the last enemy dies.
2. **Fire():** the call your script makes to send the request. It is the same as `GameStates.Request`, with the state picked in the inspector.
3. **Rules check:** the machine checks rank and parents.
4. **Result:** the state opens, or the ask is turned down and the journal row says Refused and why. 

## Which way do I ask?

The default: when you have code, derive from `StateRequesterBase`, hook your own game event to `Fire()`, and pick the state in the inspector (for example Game Over). When you only have a check, use a Poll Requester. The [get started](get-started.md) page uses the same default.

| Your game moment is... | Use |
|---|---|
| a script of mine knows it (health is zero, timer ended) | Derive from `StateRequesterBase` and call `Fire()` (default). |
| a script of mine, and the state is not picked in the inspector | `GameStates.Request(state, askerName)` from your code. |
| a check that becomes true | Derive from Poll Requester and write `IsMet`. |
| a UnityEvent or an animation | Event Requester, its `Raise`. |
| a button | State Button Requester. |
| a key | The state's Open and close group, or an Input Toggle Requester (see below). |
| one state should follow another | Next State Requester. |

This sample script asks when the health reaches zero.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameDeathRequester.cs
private void OnEnable()
{
    health.Died += Fire;
}
// ...
```

If a higher state is active, the ask is turned down for now and kept (a pending request). It runs when the higher state leaves. For example, Game Over is active and something asks for Play: Play waits until Game Over closes. The journal row gives the reason. A refusal for any other reason is dropped.

In this guide, "requester" always means the component. The text you pass with a request is the asker name.

## Which one for a key?

There are two ways to bind a key such as Pause, and you need only one. The **Open and close** group on the state asset is the default: the setup window leaves it empty, and the key you put there opens and closes the state with no component. An Input Toggle Requester on a scene object does the same job from the scene. Use it when the key must work only in one scene.

## Scene Start Requester

It asks once when its scene starts. Tick Fire on every scene change to ask again at each scene change. Use that on an object that stays across scenes, such as a boot prefab.

The waiting rule below applies to every requester: a request refused only because a higher state is active waits. It runs again when that state leaves.

## State Button Requester

Drag it into a UnityEvent such as a button's On Click, then pick Enter, Leave or Toggle. The state is the argument of the event.

## Input Toggle Requester and Back Requester

Both need an input action in their Action field. Drag an action, for example Pause, from your Input Actions asset.

- **Toggle:** a press opens the state when it is not active. It leaves it only while it is on top.
- **Back:** a press closes the state only while it is on top, and never opens it.
- **One press, one step:** if Pause and Settings both list Back, one press closes Settings only.

## Event Requester, Back Requester and Next State Requester

- **Event Requester:** fill in its State, then drag it into a UnityEvent or an animation event and pick Raise.
- **Back Requester:** fill in its State and its Back Action (see above).
- **Next State Requester:** fill in the state to watch and the state to open. For Main Menu after Game Over: watch Game Over, open Main Menu.

## Poll Requester

It is an abstract component. Derive from it and write `IsMet`. The request goes out once each time your check changes to true.

<details><summary>If it goes wrong</summary>

- **Nothing happens when I press the key:** the component has no action, or its state is not on top. See [Troubleshooting](troubleshooting.md).
- **The request is refused:** a higher state is active. Open the Game State Debugger to read the reason.
- **No state is assigned:** the Console names the object and the field to fill.

</details>

A requester that passes itself to `GameStates.Request` lets the debugger select it from a journal row. The [Daily API](../api/daily-api.md) shows how.
