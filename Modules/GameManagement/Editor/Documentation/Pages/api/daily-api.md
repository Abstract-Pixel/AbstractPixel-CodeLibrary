# Daily API <!-- level 1 -->

<!-- layout new -->

Looking up a call: five members of `GameStates` are all most games need. You need the settings asset and at least one state. [Get started](../guide/get-started.md) sets both up.

| You want to | Use |
|---|---|
| Open a state | `Request` |
| Close a state | `Leave` |
| Ask if a state is active | `IsActive` |
| Read the state on top | `Top` |
| React to every step | `Changed` |

The first call builds the machine from your settings, so there is no start-up call. The short lines in the text are for you to copy. Each code block is real code from a sample or from the library, where it is used. The word "requester" always means the component. The text you pass is the asker name.

## Request

`GameStates.Request(state, askerName)` asks to open a state. The second argument is the asker name, a short text that shows in the journal. Pass `name` from a MonoBehaviour, or your class name. It is not the requester component and not the requester object below. It only asks: if the rules refuse, nothing opens and the journal row says Refused with the reason. To react to a refusal, subscribe to `Changed` below. Your own lines look like `GameStates.Request(gameOver, name);` and `if (GameStates.IsActive(pause))`.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Scripts/MinimalGameSceneFlow.cs
GameStates.Request(play, name);
```

## Leave

`GameStates.Leave(state, askerName)` asks to close a state, for example `GameStates.Leave(pause, name);`. Like `Request`, it can be refused, and the journal says why.

```cs source=lib:Modules/GameManagement/Runtime/Requesters/KeyPresses/StateToggleInput.cs
GameStates.Leave(_press.State, "Leave State input actions on " + _press.State.name, null);
```

## IsActive

`GameStates.IsActive(state)` is true when the state is active, even when another state is on top of it.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Tests/MinimalGameFlowTests.cs
Assert.IsFalse(GameStates.IsActive(gameOver), "the scene change left Game Over, which is marked to leave");
```

## Top

`GameStates.Top` is the state on top, or null when no state is active. Check for null before you use it.

```cs source=lib:Modules/GameManagement/Samples/01 Minimal Game/Tests/MinimalGameFlowStep.cs
step.TopState = GameStates.Top != null ? GameStates.Top.name : "none";
```

## Changed

`GameStates.Changed` is raised after every step of the machine, refusals included. It gives a `TransitionRecord` with the Kind, State, Requester and Reason. Subscribe in `OnEnable` and unsubscribe in `OnDisable`.

```cs source=lib:Modules/GameManagement/Runtime/Audio/BroAudio/GameStateAudioTrigger.cs
GameStates.Changed += HandleGameStatesChanged;
GameStates.Changed -= HandleGameStatesChanged;
```

## The optional requester object

`Request(state, askerName, askerObject)` and `Leave` take a third argument: any `UnityEngine.Object`. The debugger window uses it to select the object that asked.

The journal holds it weakly, and only in the Editor. A player build never stores it. The requester components pass themselves.

```cs source=lib:Modules/GameManagement/Runtime/Requesters/Shared/NextStateRule.cs
GameStates.Request(goTo, requester, requesterObject);
```

## More

[GameStates](GameStates.md) lists every member, including `Use` and `Machine`. [GameStateMachine](GameStateMachine.md) is the machine behind it. [Find a problem](../reference/find-a-problem.md) explains a refusal.
