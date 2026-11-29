# VERIFY-1, 11b-B (checker parts A and B)

VERDICT: PASS

## Passes (6, see PROGRESS-CHECK.md)
1. Player with keys: Sample 01 Play, real queued keys, Pause and Settings sequence, 0 warnings (part A, k1-keys); repeated after part B's N1 change, three runs (b-keys).
2. Developer, first time: onboarding refusal text and window path read in source; the by-eye box and the Add Pause press are NOT POSSIBLE UNATTENDED (k6, k7).
3. Developer with data: settings page at 480, 760 and 1200, two-asset clash box (k4, k5).
4. Breaking things in real Play: no-action requesters (k2), a state with only a deleted action (k3).
5. Second project: Rally 6.3 compile at the final runtime code (b-rally), owner files byte-equal.
6. Code review of all runtime and editor changes since 2a80261, then the F11, F16, F17 and F20 tests run against the old code (9 fail, all pass on the real code).

## Found and fixed
- N1 (one line): the toggle requester left an input-update handler behind when its action was deleted. Fixed in 577ca71 (gmr), merged b240f24.
- Cleaned the Lab's `ProjectSettings.asset` of a dead preload line that the test runs added.

## Still open
- No bug list entries; notes N2 to N7 in BUG-LIST.md (N4 and N5 for 11h).
- NOT POSSIBLE UNATTENDED: mouse press of a stale Problems fix and Undo, the Add Pause button, the F19 error box by eye, dragging a state on a 100-state page (all go to 11h). Physical gamepad checks go to 11h too.
