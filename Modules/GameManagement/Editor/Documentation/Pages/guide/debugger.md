# Debugger <!-- level 0 -->

<!-- layout new -->

Something broke: three tools show what the state machine did. The overlay shows it in the game, the window shows the full journal, and the watchdog warns in the Console.

## The overlay

A read-only panel in the top right corner. It shows the state stack, the effects in force, the last refusal and the newest journal lines. It starts closed.

- **Show and hide:** press F8 in the Editor. You can change the key in Edit > Shortcuts. In any build, use **Show or hide debugger** in the Debugger card.
- **Never takes input:** it takes no input and no cursor, and it works at time scale 0. Input maps a state switches off do not silence it.
- **Builds:** a Development Build holds it. A release build holds it only with **Include the debugger in release builds** on.
- **Colours:** a state's colour follows its place in the state list. The first six differ.
- **Long names:** one line, cut with "...". The overlay has no hover.

## The window

Tools > External Project Tools > Game Management > Game State Debugger opens a dockable window. It follows the running game's journal live. Outside Play it says "No transitions yet."

![The Game State Debugger window](../../Images/game-management-debugger-window@2x.png)
<!-- marks 1@0.07,0.08 "Outcome filter: pick which events to show"; 2@0.8,0.08 "Sort: Newest first or Oldest first"; 3@0.02,0.26 "Row number: 1 is the newest record in the full journal"; 4@0.42,0.26 "Requester: click to select the object that asked. Greyed here, because the requesters are names, not objects"; 5@0.7,0.26 "Reason: why a request was refused"; 6@0.5,0.73 "Footer: what the selected row changed, with the stacks before and after" -->

- **List:** one row per record, with index, time, event, state, requester and reason.
- **Outcome filter:** pick any mix of Entered, Applied, Refused and Left. Refused alone shows refusals only.
- **Sort:** Newest first or Oldest first.
- **Row number:** index 1 is the most recent record in the full journal. It does not change when you filter or sort.
- **Footer:** shows only the effects the row changed, and the stack before and after. Drag the bar above it to resize it.
- **Click a state:** selects its asset.
- **Click a requester:** selects the object that asked. It is greyed out, with the reason in its tooltip, when the object is destroyed, is not an object, or is in an unloaded scene.
- **Long names:** one line, cut with "...". The full text shows on hover and in the footer.

The journal holds the requester object weakly, and only in the Editor. A player build never stores it.

## The watchdog

The watchdog checks the running game against the top state. It has two rules.

1. **Effects differ:** a state is on top, but the game's real time, cursor, HUD or input differs from what the state wants.
2. **Stuck at zero:** no state is active, and time stays at 0.

Each rule waits a 3 second grace before it warns, so a short change does not trigger it. The warning appears once in the Console and pings the state asset.

<details><summary>What the messages say</summary>

- The first part reads `Time looks stuck for more than 3 s:` or `The game differs from state` followed by the state name and `for more than 3 s:`.
- The middle lists the differences, for example `time scale is 0 but the state wants 1`.
- The end says how to fix it: find the script that writes the value, or let the state own it.

</details>

<details><summary>Turn it off</summary>

Clear **Warn when effects differ** in the Debugger card of Project Settings > Abstract Pixel > Game Management. The overlay and the window keep working.

</details>

<details><summary>If it goes wrong</summary>

- **The window is empty:** the game is not in Play, or no request was made yet.
- **The overlay does not open:** the Console says its assets were not found. See [Troubleshooting](troubleshooting.md).

</details>
