# 11b-A bug list

No open entries from checker part A. The one bug found was small and fixed (see VERIFY-1.md, "Found and fixed").

Notes that are not bugs, for part B and the owner:
- A request refused with no requester name and no requester object shares one kept slot with every other nameless request (`PendingRequests.SameRequester`). Code that calls `GameStates.Request(state)` twice for two different higher-blocked states keeps only the newer one. Low; passing a requester name avoids it.
- After a script reload during Pause, with No State Time Scale on Keep Last, time stays 0 and the watchdog warns that time is stuck. The reload message already says this. Owner decision (F09), not a bug.
