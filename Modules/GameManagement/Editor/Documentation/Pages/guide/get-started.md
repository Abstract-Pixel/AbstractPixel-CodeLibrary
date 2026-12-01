# Get started <!-- level 0 -->

<!-- layout new -->

First setup: you need a Unity project with the Input System package. By the end of this page the game has a state, and one script asks for it.

Four words come first. A **state** is one situation of the game, such as Play or Pause. A **request** asks the game to open or close a state. A **requester** is the part that sends a request. A **reactor** is the part that responds when a state opens, for example a menu. [Concepts](concepts.md) explains all four.

## Four levels of use <!-- level 0 -->

Use only as much as you need. Each level adds to the one before it.

| Level | What you do | Code |
|---|---|---|
| 0 no code | Run the setup window, then add components to scene objects. | none |
| 1 daily code | Ask for a state from your own script. | a few calls |
| 2 choices | Edit a state asset: delay, parents, effects, input maps. | none |
| 3 full control | Listen to `GameStates.Changed` and write your own [requesters](requesters.md) and [reactors](reactors.md). | yes |

## Run the setup <!-- level 0 -->

The [setup window](set-up-a-game.md#the-setup-window) makes the settings asset, the state list, your states and their menus. It is safe to run twice.

1. Open Tools > External Project Tools > Game Management > Set Up Game Management.
2. Go through the pages and press **Set up** on Ready.

> [!TIP]
> The All set page, and a Game Management page in Project Settings with no problems listed.

## Ask for a state from a script <!-- level 1 -->

There is no start-up call. The first `GameStates` call builds the machine from your settings. This script from sample 01 asks for Play when the scene starts. The script needs `using AbstractPixel.GameManagement;` at the top.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameSceneFlow.cs
[SerializeField] private StateSO play;
// ...
private void Start()
{
    GameStates.Request(play, name);
}
```

1. Make a script with this code and add it to any object in the first scene.
2. Drag the Play state asset (the setup window made it) into the script's **Play** field.
3. Press Play in Unity. Open the Game State Debugger to see the row.

Here `name` is the name of the object the script sits on. It shows in the journal as the asker.

<details><summary>Show the result</summary>

- **Console:** nothing is logged. A request that works is silent.
- **Game State Debugger:** a row for Play with the event Entered, then Applied once its delay has passed.
- **Refused:** the row says Refused and gives the reason. [Troubleshooting](troubleshooting.md) lists the common ones.
- **Entered, Applied, Left, Refused:** [What happens to a state](concepts.md#what-happens-to-a-state) explains these four words.

</details>

## No code, after the setup <!-- level 0 -->

1. Add a Scene Start Requester to an object in your first scene and pick Play.
2. Add a State Menu to a menu object and pick the state it belongs to.
3. Press Play. The menu shows while that state is on top.

To open a state when the player wins or loses, see [Trigger a state from your game rules](requesters.md#trigger-a-state-from-your-game-rules-win-lose-bonus). For calls, see the [Daily API](../api/daily-api.md).

## Next steps

- Learn the words on [Concepts](concepts.md).
- Open sample 01 for a working game with five menus. It is in Packages/Abstract Pixel Library/Modules/GameManagement/Samples/01 Minimal Game. Open the scene Minimal Game.
- If a button does nothing, go to [Troubleshooting](troubleshooting.md).
