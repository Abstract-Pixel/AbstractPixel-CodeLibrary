# Troubleshooting <!-- level 0 -->

<!-- layout new -->

Use this page when something breaks in the Console or in Play mode: find the symptom, read the Console line, apply the fix. Each Console line below starts with `[Game management]`. In the lines, NAME stands for a name from your project: an object, a state, an asset or a settings location. The text after each line says which. Setup mistakes shown in the state list or the state inspector are on [Find a problem](../reference/find-a-problem.md).

## Nothing happens

### Nothing happens and the Console is quiet

A request that works is silent. A refusal shows only in the journal, and a request your code never sent leaves no row. This covers "Pause key does nothing", "Game Over screen does not appear" and "Menu stays after I leave the state".

1. Open the Game State Debugger (Tools > External Project Tools > Game Management > Game State Debugger).
2. A row says Refused: go to [Find a problem](../reference/find-a-problem.md) and read the reason.
3. No row: nothing asked. Check that your check runs, the state is filled in, and the component is enabled. For a key, see [which one for a key](requesters.md#which-one-for-a-key).

### A state request is ignored

- **Settings missing:** the settings asset is not in Preloaded Assets, or the project has none.

**The message.** `[Game management] No Game Management settings were found, so every state request is ignored. In a build this usually means the settings asset is not in Player Settings > Preloaded Assets: open NAME and press Fix now, or press Create settings if the project has none.`

NAME is Project Settings > Abstract Pixel > Game Management.

- **State not in the list:** the request names a state that is not in the state list (the state catalog).

**The message.** `[Game management] 'NAME' asked for NAME, but NAME is not in the state catalog. Add it to the state list in NAME.`

In order, the NAMEs are: the object that asked, the state it asked for, the state again, and Project Settings > Abstract Pixel > Game Management. You did not add the state to the state list. Fix: add it there.

- **No state on the requester:** you did not fill the State field. Fix: drag a state in.

**The message.** `[Game management] 'NAME' has no state assigned, so its request was ignored. Assign a state in its State field. For a State Button Requester, the state is the argument of the On Click event that calls it.`


### A key does nothing

**The message.** `[Game management] 'NAME' has no input action, so it never sends a request. Assign one in its Action field: drag an action (for example Pause) from your Input Actions asset in the Project window. See the README, NAME.`

NAME is the section The pause key in the module README, which is not in this documentation. **Cause:** the requester has no action. **Fix:** drag an action in, or use the state's Open and close group: [which one for a key](requesters.md#which-one-for-a-key).

**The message.** `[Game management] 'NAME' has no input action: its Back Action points at an action that was deleted. Assign an action in its Back Action field.`

**Cause:** the action was deleted from the Input Actions asset. **Fix:** pick an action again.

**The message.** `[Game management] 'NAME' did nothing: NAME is active, but NAME is on top of it. Close NAME first, then this key works on NAME.`

**Cause:** the state is active but covered by a sub-state. **Fix:** close the sub-state first.


### A menu or HUD does not show

**The message.** `[Game management] The State Menu on 'NAME' has no content assigned, so it can never show a menu. Drag the menu's object (a child of this one) into its Content field.`

**The message.** `[Game management] 'NAME' (NAME) has no state assigned, so it never reacts. Assign a state in its State field.`

**The message.** `[Game management] The State Menu on 'NAME' uses its own object as the content, so hiding it would switch the menu itself off for good. Put the menu content on a child object and assign that child as the content. The menu stays as it is.`

**The message.** `[Game management] The HUD Toggle on 'NAME' uses its own object as the HUD, so hiding the HUD would switch the toggle itself off for good. Put the HUD on a child object and assign that child. The HUD toggle does nothing until you do.`


## A request is refused

### The journal says Refused

A refused request changes nothing. One rule has an extra step: a request refused because a higher state is active is pending. It waits and runs when that state leaves. Every other refusal is dropped. The row in the [debugger](debugger.md) journal says Refused and gives one of these reasons. Each one names the fix.

- **A higher state is active:** the rank rule. The state higher in the state list wins. This is the pending refusal.

**The message.** `NAME is higher. Leave NAME first, or move NAME above it in the state list in NAME.`

NAME at the end is Project Settings > Abstract Pixel > Game Management.

- **A sub-state needs its parent on top:** a sub-state opens only over one of its parents.

**The message.** `NAME needs NAME on top. Enter NAME first, or change the Parents list on the NAME asset.`

**The message.** `NAME is a sub-state, but its Parents list has no state assigned. Open the NAME asset and assign its parent under Parents.`

- **The top state is in its execution delay:** a state waits a few seconds, for example for a fade, before its effects apply. Wait for it, or lower the delay on the state asset.

**The message.** `NAME is in its execution delay. Wait for it to end, call SkipDelay, or lower its Execution Delay on the state asset.`

`SkipDelay` is a method of the [state machine](../api/GameStateMachine.md): it ends the wait at once.

- **No state list in the settings:** the settings asset has no state list yet. Fix: assign one.

**The message.** `the Game Management settings have no state list. Assign a state catalog in NAME.`


## Input

### States leave input alone

**The message.** `[Game management] The input source is 'Project Wide Actions', but none are set. Assign them in Project Settings > Input System Package, or pick another input source.`

**The message.** `[Game management] 'NAME' uses a chosen input asset, but none is assigned. Assign one in its Input Actions field, or set the input source to None.`


## Time stays at zero

### The game is frozen

Pause, Game Over and Game Win set time to 0 on purpose. If time stays at 0 for more than 3 seconds, the [watchdog](debugger.md#the-watchdog) warns. Find the script that sets `Time.timeScale` and make it restore time, or leave the state with a key.


## The machine stopped

<details><summary>Errors inside the machine</summary>

**The message.** `[Game management] Stopped after NAME steps in one call (step limit). The last step was 'NAME'. A Changed handler or a Next State rule keeps asking again, for example by answering a refusal with another Request. Fix that handler. The NAME waiting steps were dropped.`

**The message.** `[Game management] A NAME handler (NAME.NAME) threw an exception. The machine and the other handlers carried on. Fix that handler.`

The line ends with the exception text.

**The message.** `[Game management] The step 'NAME' threw an exception inside the machine. The machine carried on with the next step. Please report it.`

**The message.** `[Game management] The hidden '[Game State Driver]' object is missing and could not be made again, so delays, scene-change leaves and time easing do not run. Do not destroy that object. To restore it, leave Play mode and start again.`

**The message.** `[Game management] A script reload during Play happened, so the state stack was lost and no state is active. The cursor, HUD and input maps are set to what 'no state' wants. NAME Request a state again to continue, for example by restarting the scene or pressing the key that starts play.`

</details>

## The debugger

### The overlay stays closed

**The message.** `[Game management] The in-game debugger's UI assets were not found, so it stays closed. In a player build they are included only in a Development build, or in a release build when 'Include debugger in release builds' is on in the game management settings. In the Editor, reimport the Abstract Pixel Library package.`


## BroAudio

### Missing Script where a Game State Audio Trigger was

The BroAudio package is not installed. Only Game State Audio Trigger needs it. Install BroAudio and the component comes back. The Editor logs one warning that names the package when such a scene opens.

