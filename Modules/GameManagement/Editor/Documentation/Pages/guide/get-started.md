# Get started <!-- level 0 -->

<!-- layout new -->

First setup: you need a Unity project with the Input System package. By the end of this page the game has a state, and one component or script asks for it.

Four words come first. A **state** is one situation of the game, such as Play or Pause. A **request** asks the game to open or close a state. A **requester** is the part that sends a request. A **reactor** is the part that responds when a state opens, for example a menu. [Concepts](concepts.md) explains all four.

## Four levels of use <!-- level 0 -->

Use only as much as you need. Each level adds to the one before it.

| Level | What you do | Code |
|---|---|---|
| 0 no code | Run the setup window, then add components to scene objects. | none |
| 1 daily code | Ask for a state from your own script. | a few calls |
| 2 choices | Edit a state asset: delay, parents, effects, input maps. | none |
| 3 full control | Listen to `GameStates.Changed` and write your own [reactors](reactors.md). | yes |

## Run the setup <!-- level 0 -->

The [setup window](set-up-a-game.md#the-setup-window) makes the settings asset, the state list, your states and their menus. It is safe to run twice.

1. Open the setup window with the button below.
   <!-- action menu "Tools/External Project Tools/Game Management/Set Up Game Management" "Set Up Game Management" -->
2. Go through the pages and press **Set up** on Ready. The window always makes a Play state. It sits in the States folder next to your settings asset. To find it later, search `t:StateSO Play` in the Project window.

> [!NOTE]
> The window cannot choose your pause key. After the setup, open the Pause state and add your key under Open and close, or use an [Input Toggle Requester](requesters.md#which-one-for-a-key). Without it, pressing Esc does nothing and the Console stays quiet.

> [!TIP]
> You are done when the All set page shows what was made, and the Game Management page in Project Settings lists no problems.

## Open your first state <!-- level 0 -->

Do one of the two ways below, not both. Both ask for Play, so both together give two rows.

### No code

1. Add a Scene Start Requester to an object in your first scene and pick Play.
2. Add each menu to the scene. A menu copied by the window already has a State Menu: check its state. For your own menu, add a State Menu and pick its state.
3. Press Play. The menu shows while that state is on top.

### From a script <!-- level 1 -->

There is no start-up call. The first `GameStates` call builds the machine from your settings. This script asks for Play when the scene starts. The file name must equal the class name, so save it as `MinimalGameSceneFlow.cs`. Type `using AbstractPixel.GameManagement;` as its first line, then paste this class.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameSceneFlow.cs
using UnityEngine;
public class MinimalGameSceneFlow : MonoBehaviour
{
    [SerializeField] private StateSO play;
    private void Start()
    {
        GameStates.Request(play, name);
    }
}
```

1. Add the script to any object in the first scene.
2. Drag the Play state asset into the script's **Play** field.
3. Press Play. Open Tools > External Project Tools > Game Management > Game State Debugger to see the row.

Here `name` is the name of the object the script sits on. It shows in the journal as the asker name.

<details><summary>Show the result</summary>

- **Console:** nothing is logged. A request that works is silent.
- **Game State Debugger:** a row for Play with the event Entered, then Applied once its delay has passed.
- **Refused:** the row says Refused and gives the reason. [Troubleshooting](troubleshooting.md) lists the common ones.
- **Entered, Applied, Left, Refused:** [What happens to a state](concepts.md#what-happens-to-a-state) explains these four words.

</details>

## Win and lose screens

Your game decides when the player wins or loses. It tells the system with a requester script that calls `Fire()`, a Poll Requester, an Event Requester or a call to `GameStates.Request`. [Trigger a state from your game rules](requesters.md#trigger-a-state-from-your-game-rules-win-lose-bonus) has the one table that says which to use. To add a Win state the window did not make, see [adding a state](set-up-a-game.md#what-to-do-after-the-setup). For calls, see the [Daily API](../api/daily-api.md).

## Next steps

- Learn the words on [Concepts](concepts.md).
- Open sample 01 for a working game with five menus. It is in Packages/Abstract Pixel Library/Modules/GameManagement/Samples/01 Minimal Game. Open the scene Minimal Game.
- If a button does nothing, go to [Troubleshooting](troubleshooting.md).
