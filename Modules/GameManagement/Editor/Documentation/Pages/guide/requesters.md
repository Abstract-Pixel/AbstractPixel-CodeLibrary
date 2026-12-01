# Requesters <!-- level 0 -->

<!-- layout new -->

Adding a state: a requester is a scene script that asks for a state to be entered or left. Add one to an object in your scene. The state must be in the state list first.

Every component below is in Add Component > Abstract Pixel > Game Management.

| Component | When you add it | What it asks for | What the player sees |
|---|---|---|---|
| Scene Start Requester | A scene should open in a state | Its state, once when the scene starts | Play in a level, or Main Menu in the menu scene |
| State Button Requester | A button should change state | Enter, Leave or Toggle, picked on the button | The menu or level changes on click |
| Input Toggle Requester | A key should open and close a state | Its state, when the action is pressed | Pause opens on the key and closes on the next press |
| Back Requester | A Back key should close a state | To leave its state, only while it is on top | Settings closes back to Pause |
| Event Requester | An event or animation should ask | Its state, when you call Raise | Whatever the state does |
| Poll Requester | Your own check should ask | Its state, each time your check becomes true | Game Over when health is zero, for example |
| Next State Requester | One state should follow another | Its go-to state, when the first one leaves | Main Menu after Game Over closes |

## Scene Start Requester

Off by default, it asks once. With its fire-on-every-scene-change option on, it asks again at every scene change. Use that on an object that stays across scenes, such as a boot prefab.

A request refused only because a higher state is still active waits. It runs again when that state leaves.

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
