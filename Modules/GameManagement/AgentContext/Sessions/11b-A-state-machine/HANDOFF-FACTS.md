# 11b-A facts for the hand-off session

## F01 mechanism and reason
Chosen: the machine keeps a refused request and tries it again (F01 option one, kept in the machine, not in `SceneStartRequester`).
- A request refused because a higher main state is active is stored in `PendingRequests` with that state as its blocker. One request per requester: a newer refused request from the same requester replaces the older one.
- After every step the machine asks which kept requests have a blocker that is no longer active, and queues them as normal Request steps. A request that is refused again for the same or a new blocker is stored again. Success removes it.
- Why here and not in `SceneStartRequester`: the cause is generic (a refused request is forgotten). Any requester, a button or a rule, gets the fix, and it works whatever the order of the scene change and the requester's `Start()`. Rally's levels 2 to 4 get it with no scene change. Cost: one small class and one extra check per step.
- Refusals for delay, catalog, parents and null are not kept: waiting does not fix them.

## Exact Rally change for F30 (ticket 11f, not made here)
In Rally's `Assets/[1]Project/ProjectServices/GameManagment/GameManagment.prefab`, the `SceneStartRequester` that requests Play (state guid `1b00d8c8287fcd648b3602824dd362b8`, `kind: 0`, about line 94) gets one new line below `gate: {fileID: 0}`:

```yaml
  fireOnEverySceneChange: 1
```

Or tick "Fire On Every Scene Change" on that component. The boot prefab stays across scenes, so it asks for Play at every scene change, and levels 5 to 13 end in Play. With F01's kept request, a Play request that comes while Start is still up waits for Start to leave. Rally's Editor writes `fireOnEverySceneChange: 0` into this prefab when it saves it, so 11f must set it to 1 on purpose and commit the prefab.

## F09 decision
The stack is not restored. After a script reload during Play the old driver notices it lost its machine (`GameStateDriver.LostItsMachine`, a serialized flag that survives the reload), runs `GameStateReloadRecovery` (applies what an empty stack wants, logs one warning that the stack was lost and how to continue) and becomes the single driver, or goes away if a reactor already made a new one. With No State Time Scale = Keep Last, time stays as it was and the message says so. A full restore is a new ticket if the owner wants it.

## Low rows still OPEN (not fixed here)
F22 (spam, for the owner), F23 (area 1), F26 (area 4, a note for ticket 11e).

## Other
- Existing module tests pass with no change of meaning. Two debugger tests compare the new refusal text through `RefusalText.NeedsParentOnTop`.
- The verifier should run F04 tests against the parent commit with `unity command test cancel` ready: on the parent they never end.
