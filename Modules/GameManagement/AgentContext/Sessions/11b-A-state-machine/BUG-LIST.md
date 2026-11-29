# 11b-A bug list

No open code bugs. Part A found one small bug and fixed it. Part B found only small review points and fixed them (VERIFY-1.md).

Notes that are not bugs, for the owner and later tickets:
- **Rally font files changed (owner files).** `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Bold SDF.asset` and `Exo2-Regular SDF.asset` in Rally have new content: Unity rewrote the TextMeshPro atlas data when Rally's Editor reloaded after the library clone moved to 11724bc. No byte copy of the old content existed. Owner: decide if you want the old content back (it was already different from the committed one). Later tickets: take a byte copy of these fonts before moving Rally's library clone.
- A request refused with no requester name and no requester object shares one pending slot with every other nameless request (`PendingRequests.SameRequester`). Passing a requester name avoids it. Low.
- After a script reload during Pause, with No State Time Scale on Keep Last, time stays 0 and the watchdog warns. The reload message already says so. Owner decision (F09).
- The F30 scene-order fix (a requester asks one frame after a scene change) has no automatic test, because coroutines do not run in the EditMode tests. It was proven in Play (c6). A PlayMode test would need its own test assembly: for ticket 11d or 11g to pick up.
- The debugger window cuts long refusal text with "..." in the Reason column. Looked at in c10; for tickets 11e and 11h.
