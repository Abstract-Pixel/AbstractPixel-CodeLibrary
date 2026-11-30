# API check (11c2 must-haves 1 and 2, batch C2)

Method: wrote the smallest flow from the README alone in `GmBreakTest` (`Assets/ApiCheck/ApiCheckFlow.cs`): Request on Start, Request Pause,
read Top, Leave Pause, listen to Changed. Ran it in Play (Unity 6.7.0b4). It works: Play Entered/Applied, Pause Entered/Applied, Top = Pause,
Pause Left, Play Applied.

## Where the README was not enough (fixed in the README, commit 13-1bC2)
1. No namespace. `StateSO` and `TransitionRecord` gave CS0246 until `using AbstractPixel.GameManagement;` was added. Now stated.
2. "Start" is unclear: nothing says there is no init call. Now stated (the first `GameStates` call builds the machine).
3. `TransitionRecord` (`State`, `Kind`) and the meaning of Entered / Applied / Left were not explained. Now explained, with the extra `Applied`
   for the state below after a Leave.
4. No code sample at all. A 20-line sample is now in "Daily use".

## Awkward, not changed (bigger; for the orchestrator)
- `Request` and `Leave` return void, so game code cannot tell whether a request was refused without listening to Changed (a refusal raises no
  event) or reading the debugger journal. A `bool` result or a `Refused` event would help. Changing the signature touches every requester.
- `Leave` needs the state. There is no "leave whatever is on top". Games with a Back key must know which state is on top (`GameStates.Top`).
- `Debug.Log(GameStates.Top)` prints `Pause (AbstractPixel.GameManagement.StateSO)`: Unity's own ScriptableObject text, nothing to fix.
- Game code in `Assembly-CSharp` reaches the module with no asmdef reference: good.
