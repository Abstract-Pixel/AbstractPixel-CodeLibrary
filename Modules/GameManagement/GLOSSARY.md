# Game management

The words of the game state system. New names come from this list.

## Language

**State**:
One named situation of the game, such as Main Menu, Play, Pause or Game Over. It is an asset.

**State catalog**:
The ordered list of every state. The editor shows it as the state list. Higher in the list wins.
_Avoid_: priority number

**Rank**:
A main state's place in the state catalog. Sub-states have no rank: they open over any parent, whatever their place.
_Avoid_: priority

**State machine**:
The part that checks each request, opens and closes states and runs their effects. Each thing it does is a step, and each step is a journal row in the debugger.

**Entered, Applied, Left, Refused**:
The journal events of a state. Entered: the request was allowed and the state is active. Applied: its delay passed and its effects are in force. Left: it closed. Refused: the machine said no, and the row gives the reason.

**Top state**:
The state currently in control. Its effects apply.
_Avoid_: highest state, current state

**Sub-state**:
A state that opens over one of its parents and returns to it on close.

**Parent**:
A state that a sub-state may open over. A sub-state may have several.

**Suspended**:
A parent under an open sub-state: still active, not in control. The docs also say "covered".
_Avoid_: evicted

**Effect**:
Something a state controls: time scale, cursor, HUD or input maps.
_Avoid_: configuration

**Input map rule**:
One row in a state's input group: one map of the state's input asset and a choice, On or Off. A map with no rule is left as it was (Game Management never changes a map a state did not list).
_Avoid_: input mask, map filter

**Open and close** (group):
The first input group on a state: the actions that open or toggle it and the actions that only close it (Leave State input actions). It never switches input maps.

**Input maps** (group):
The second input group on a state: the input asset (Project-wide actions or Chosen asset, as the Input card says) and each map as Leave, On or Off. It never opens or closes the state.

**Legacy input list**:
The old `InputMaps` list on a state: one action per map to turn on, every other map of the project's input source off. It still works for states that have no input map rules.
_Avoid_: old list, input list

**Request / Leave**:
Asking the state machine to enter or to exit a state. Each call returns a result (Applied, Ignored, Refused, Waiting or Queued) that game code may ignore. **LeaveTop** closes the state on top.
_Avoid_: register, activate, unregister, deactivate

**Refusal**:
A request the state machine turned down, with a reason.

**Pending request**:
A refusal because a higher main state is active. The machine keeps it, one per requester, and asks again when that state leaves. Other refusals (sub-state, delay, catalog) are not kept.
_Avoid_: kept request, queued request

**Requester**:
A scene script that asks for a state to be entered or left when something happens, such as a key press or a button.
_Avoid_: condition, trigger

**Reactor**:
A scene script that responds to state changes, such as a menu, audio or HUD.

**Transition journal**:
The recorded list of transitions that the debugger reads.

**Problem**:
A setup mistake the validator found, together with its fixes.

**Watchdog**:
The Play-mode check that warns when a state and the game disagree (time stuck at zero, cursor, HUD or input maps not matching the top state). It waits a 3 second grace period and warns once per episode.

**Debugger overlay**:
The small on-screen panel that shows the top state and the last transitions while the game runs. It never takes input.

**Learn more**:
The help link that opens the matching page of the Game Management documentation window.
