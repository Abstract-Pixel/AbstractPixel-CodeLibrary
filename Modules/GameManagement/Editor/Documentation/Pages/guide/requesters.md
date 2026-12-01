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
| Poll Requester | Your own check should ask | Its state, each time your check becomes true. Game Over when health is zero, for example. |
| Next State Requester | One state should follow another | Choose the state to watch and the state to open when it closes. Main Menu after Game Over closes. |

## Trigger a state from your game rules (win, lose, bonus) <!-- level 1 -->

The machine never decides when the player wins or loses. Your game decides that, in its own code, a Poll Requester, an Event Requester or a UnityEvent. Then it asks with `GameStates.Request(state, requester)`. The machine only decides whether the ask is allowed (rank rules and parents) and runs the effects.

The simplest way: derive from `StateRequesterBase`, hook your own game event to its `Fire()` call, and pick the state in the inspector (for example Game Over). `Fire()` is the call to hook your events to. This sample script asks when the health reaches zero.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameDeathRequester.cs
private void OnEnable()
{
    health.Died += Fire;
}
// ...
```

For a check that you would rather poll each frame, derive from Poll Requester and write `IsMet`.

Pick the way that fits your game:

- **Derive from StateRequesterBase:** your game event calls `Fire()`. This is the simplest way for win and lose.
- **Poll Requester:** a check that becomes true, such as health at zero. The only code is `IsMet`.
- **Event Requester:** an event or animation calls its `Raise`, for example the last enemy dies.
- **GameStates.Request in your code:** your code knows the moment, for example a timer ends.
- **State Button Requester:** a button asks, for example Quit.

If a higher state is active, such as Game Over while you ask for a bonus, the ask is refused. It waits only when a higher state is the reason, and runs when that state leaves. The journal row gives the reason.

The rule itself (health, score, timer) stays in your game. It is never in the library.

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

## Poll Requester

It is an abstract component. Derive from it and write `IsMet`. The request goes out once each time your check changes to true.

<details><summary>If it goes wrong</summary>

- **Nothing happens when I press the key:** the component has no action, or its state is not on top. See [Troubleshooting](troubleshooting.md).
- **The request is refused:** a higher state is active. Open the Game State Debugger to read the reason.
- **No state is assigned:** the Console names the object and the field to fill.

</details>

A requester that passes itself to `GameStates.Request` lets the debugger select it from a journal row. The [Daily API](../api/daily-api.md) shows how.
