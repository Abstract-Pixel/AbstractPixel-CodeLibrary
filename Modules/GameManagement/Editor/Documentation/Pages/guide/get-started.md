# Get started <!-- level 0 -->

<!-- layout new -->

First setup: you need a Unity project with the Input System package. By the end of this page the game has a state, and one script asks for it.

## Four levels of use <!-- level 0 -->

Use only as much as you need. Each level adds to the one before it.

| Level | What you do | Code |
|---|---|---|
| 0 no code | Run the setup window, then add components to scene objects. | none |
| 1 daily code | Ask for a state from your own script. | a few calls |
| 2 choices | Edit a state asset: delay, parents, effects, input maps. | none |
| 3 full control | Listen to `GameStates.Changed` and write your own requesters and reactors. | yes |

## Run the setup <!-- level 0 -->

The [setup window](set-up-a-game.md#the-setup-window) makes the settings asset, the state list, your states and their menus. It is safe to run twice.

1. Open Tools > External Project Tools > Game Management > Set Up Game Management.
2. Go through the pages and press **Set up** on Ready.

> [!TIP]
> The All set page, and a Game Management page in Project Settings with no problems listed.

## Ask for a state from a script <!-- level 1 -->

There is no start-up call. The first `GameStates` call builds the machine from your settings. This script from sample 01 asks for Play when the scene starts.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameSceneFlow.cs
[SerializeField] private StateSO play;
// ...
private void Start()
{
    GameStates.Request(play, name);
}
```

<details><summary>Show the result</summary>

- **Console:** nothing is logged. A request that works is silent.
- **Game State Debugger:** a row for Play with the event Entered, then Applied once its delay has passed.
- **Refused:** the row says Refused and gives the reason. [Troubleshooting](troubleshooting.md) lists the common ones.

</details>

## Three ways in <!-- level 0 -->

- **No code:** add a [requester](requesters.md) such as a State Button Requester to a button, and a [reactor](reactors.md) such as a State Menu to a menu.
- **Daily code:** call `GameStates.Request`, `GameStates.Leave` and `GameStates.IsActive`. See the [Daily API](../api/daily-api.md).
- **Your own components:** listen to `GameStates.Changed`. Every reactor in the library does exactly this.

## Next steps

- Learn the words on [Concepts](concepts.md).
- Open sample 01 for a working game with five menus.
- If a button does nothing, go to [Troubleshooting](troubleshooting.md).
