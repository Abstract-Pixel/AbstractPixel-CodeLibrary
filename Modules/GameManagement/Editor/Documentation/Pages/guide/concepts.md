# Concepts <!-- level 0 -->

<!-- layout new -->

First setup: the words of Game Management, in plain language. The [glossary](../reference/glossary.md) has the short version of each.

## State <!-- level 0 -->

A state is one named situation of the game, such as Main Menu, Play, Pause or Game Over. Each state is an asset.

A state controls four effects while it is on top: time, the cursor, the HUD and the input maps. Each effect can follow the parent.

## State catalog <!-- level 0 -->

The state catalog is the one ordered list of every state. It lives in the Game Management settings asset, in the state list.

A request for a state that is not in the list is refused. The setup window fills the list for you.

## Rank <!-- level 0 -->

Rank is a main state's place in the state catalog. The rule is simple: higher in the list wins.

```text
Game Win    <- highest rank
Game Over
Settings
Pause
Play
Main Menu   <- lowest rank
```

With Game Over active, a request for Play is refused, because Game Over ranks higher. The refusal is kept and runs again when Game Over leaves.

> [!NOTE]
> Rank is why an end screen can never be covered by Pause or Play.

## Sub-states and parents <!-- level 0 -->

A sub-state opens over one of its parents and returns to it when it closes. Settings opens over Pause, and closing it shows Pause again.

- **Parent:** a state a sub-state may open over. A sub-state can have several.
- **Suspended:** a parent under an open sub-state. It is still active, but not in control.
- **No rank:** a sub-state has no rank. It opens over any parent, wherever it sits in the list.

A state with no parents is a main state.

## Effects

The top state's effects are the ones in force. Time can be scaled with an ease, the cursor shown or hidden, the HUD shown or hidden, and input maps turned On or Off. A map a state does not list is left as it was.

## Requesters and reactors

A [requester](requesters.md) is a scene script that asks for a state to be entered or left, for example on a key press. A [reactor](reactors.md) is a scene script that responds to state changes, for example a menu.

Both sit in the scene. The state machine sits between them, so a requester never knows which reactors exist.
