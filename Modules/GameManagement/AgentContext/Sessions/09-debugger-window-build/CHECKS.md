# S3 checks (builder, one pass)

| Id | Check | Result | Commit | Unity | Input | Stale if | Evidence |
|---|---|---|---|---|---|---|---|
| b1 | Module test assembly | PASS | 95076b5 | 7.0 | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests | 252/252 |
| b2 | Sample 01 PlayMode flow test | PASS | 95076b5 | 7.0 | code call | Modules/GameManagement/Runtime Modules/GameManagement/Samples | 1/1 |
| b3 | Clean compile Lab and Rally | PASS | 95076b5 | 7.0 | none | Modules/GameManagement/Runtime Modules/GameManagement/Editor | Lab 0 errors; Rally 0 errors (6000.3) |
| b4 | Window empty journal says "No transitions yet." | PASS | 95076b5 | 7.0 | none | Modules/GameManagement/Editor | read from the tree and a still |
| b5 | Window live in Play: rows, footer per row, filter Refused alone, Oldest first, long requester name cut with tooltip | PASS | 95076b5 | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Runtime | stills read in the builder's scratchpad (not kept) |
| b6 | Requester column readable, same label in the overlay | PASS | 95076b5 | 7.0 | code call | Modules/GameManagement/Editor Modules/GameManagement/Runtime/Debugger | window and overlay stills read |
| b7 | Toggle hint line and footer Requester/Reason lines | PASS | 95076b5 | 7.0 | code call | Modules/GameManagement/Editor | window still read |
| b8 | Window opens in Rally (Edit mode) | PASS | 95076b5 | 6000.3 | code call | Modules/GameManagement/Editor | no console errors |
| b9 | Dockable; across recompile; domain reload off; 480 and 1200 px; gamepad; Rally Play; Rally module tests | UNVERIFIED | - | - | - | - | verifier's list / not run (see BUILD-NOTES) |
