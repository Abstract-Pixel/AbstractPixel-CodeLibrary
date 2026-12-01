# Concepts <!-- level 0 -->

<!-- layout new -->

Words: the words of Game Management, in plain language. The [glossary](../reference/glossary.md) has the short version of each. "Active" means in the state stack (the list of open states). "Top" means the one state in control. The list of states is the state list for people and the state catalog in the Console. "Effects" are the four things a state controls.

## Who decides what

Your game decides when: health is zero, so ask for Game Over. The system decides if it is allowed (rank and parents). You ask with one call. To open a state when the player wins or loses, see [Trigger a state from your game rules](requesters.md#trigger-a-state-from-your-game-rules-win-lose-bonus).

## State <!-- level 0 -->

A state is one named situation of the game, such as Main Menu, Play, Pause or Game Over. Each state is an asset.

A state controls four effects while it is the top state (the one state in control): time, the cursor, the HUD and the input maps. Each effect can follow the parent.

## State catalog <!-- level 0 -->

The state catalog is the one ordered list of every state. The editor shows it as the state list. It lives in the Game Management settings asset.

A request for a state that is not in the list is refused. The setup window fills the list for you.

## Rank <!-- level 0 -->

Rank is a main state's place in the state catalog (a main state has no parents: see Sub-states below). The rule is simple: higher in the list wins.

```text
Game Win    <- highest rank
Game Over
Pause
Play
Main Menu   <- lowest rank
```

Settings is not in the list because it is a sub-state, and a sub-state has no rank (see below).

With Game Over active, a request for Play is turned down for now, because Game Over ranks higher. It is kept as a pending request: it waits and runs when Game Over leaves. Every other refusal is dropped and changes nothing.

> [!NOTE]
> Rank is why an end screen can never be covered by Pause or Play.

## Sub-states and parents <!-- level 0 -->

A sub-state opens over one of its parents and returns to it when it closes. Settings opens over Pause, and closing it shows Pause again.

- **Parent:** a state a sub-state may open over. A sub-state can have several.
- **Suspended:** a parent under an open sub-state. It is still active, but not in control. Some pages say "covered", which means the same.
- **No rank:** a sub-state has no rank. It opens over any parent, wherever it sits in the list.

A state with no parents is a main state. To make a sub-state, tick **Is sub-state** and add at least one parent.

## What happens to a state <!-- level 0 -->

The state machine is the part that checks each request and runs the effects. Every step it takes is a journal row in the Game State Debugger. A state goes through these steps:

1. **Requested:** something asked to open the state.
2. **Refused:** the machine said no, and the row gives the reason. The refusal rules are under Rank above.
3. **Entered:** the machine said yes and the state is now active.
4. **Applied:** the state's delay (in seconds) has passed and its effects are now in force. With no delay this follows at once.
5. **Left:** the state was closed.

A state asked to open is also called "opened", and closing it is "leaving" it. Only the journal uses the word Entered.

## Effects

The top state's effects are the ones in force. Time can slow down or stop smoothly. The cursor can show or hide. The HUD can show or hide. Input maps can be turned On or Off. A map a state does not list is left as it was. Pause, Game Over and Game Win set time to 0 by default, so pause stops time with no code.

## Requesters and reactors

A [requester](requesters.md) is a scene script that asks for a state to open or close, for example on a key press. A [reactor](reactors.md) is a scene script that responds to state changes, for example a menu.

Both sit in the scene. The state machine sits between them, so a requester never knows which reactors exist.
