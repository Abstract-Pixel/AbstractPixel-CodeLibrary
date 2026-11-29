# 11b-A verify (checker parts A and B)

Library code on `game-management-rework` 11724bc (merged into `main` d43be6a), Lab Unity 7.0.0a16, Rally 6.3. Part A tested 9c883cb; part B reviewed and closed.

## Passes
1. State, compile, full suite, lint: HEAD matched, DLL content equal to d115631 (merge only moved file times), 329 of 329, lint 0 findings, console clean.
2. Failing first again (t1, t2): F01 F02 F04 F05 F07 F08 F13 tests all fail when their fix is undone, pass when put back. F04's first test is proven only by the builder's Editor hang.
3. Player, Sample 01 with real keys (c1): Esc, Backspace, Esc; stack, time and cursor right at each step; no `[Game management]` message.
4. Developer breaks things (c2): driver destroyed in Play, then Game Over: new driver, delay ends. Also seen in Play: a refused Play request waits while Game Over is up and enters when Game Over is left (F01).
5. Real script reload in Play while Paused (c3): one message, empty stack, no error.
6. Real scene change (c6): found the bug below, fixed, rechecked.
7. Part B, refusal text and self-content reactor on screen (c10): seen, see CHECKS.
8. Part B, Rally compile (c9) on `game-management-rework` 11724bc: clean. `main` does not compile in Rally (Save System), so the clone stays on the branch.
9. Part B, one real-key pass in Sample 01 after the review edit (c11): Esc, Backspace, Esc, Esc all right.

## Found and fixed
- F30 lost the state when the requester's own state is flagged to leave on scene change and the requester was created before the driver (a boot prefab). The requester asked first and found the state still active, then the driver's scene-change leave removed it: empty stack, nobody asks again. Every Sample 01 state is flagged this way. Rally's Play is not flagged, so Rally levels are not hit. Fix `988dc5f`: with the option on, the requester asks one frame after the scene change. Failing first seen in Play (stack empty), then Play returns after each scene change. No EditMode test, because coroutines do not run there. Builder's claim "works whatever the order" was true only for refused requests.

## Still open
- F12 trigger wiring needs BroAudio playing: NOT POSSIBLE UNATTENDED beyond the loop-book tests.
- BUG-LIST.md has no open code bugs; five notes are written there.
- Low rows F22, F23, F26 stay OPEN as the ticket says.

## Part B: code review (judgement calls; lint covers the rest)
Read: `GameStateMachine`, `PendingRequests`, `HandlerGuard`, `RefusalText`, `GameStateDriver`, `GameStateReloadRecovery`, `SceneStartRequester`, `UnityEffectSink`, `StateLoopBook`, `GameStateAudioTrigger` diff, both reactors, and the tests for F09, F15, F30.
- Fixed (small): `StateLoopBook`, `ILoopHandle`, `GameStateReloadRecovery` made `internal`; "pending request" added to `GLOSSARY.md` and used in the machine's remark (the code says `PendingRequests`).
- Tests that would pass without the code: none found among the ones read. F15 and F09 and F30 (option) assertions fail if the fix is removed. The F30 ordering fix has no test (see BUG-LIST.md notes), Play-proven only.
- Seen and left: `HandlerGuard` keeps the handlers it logged until the next run (a destroyed object's handler stays referenced a little longer); `PendingRequests` keeps the requester object of a waiting request, which may be destroyed by then (the journal copes with a destroyed object). Both are small, bounded and harmless.
- Null and destroyed objects: driver destroyed (F07), requester destroyed while pending, reactor content null or itself: all handled. Unsubscribed events: `SceneStartRequester` and the driver unsubscribe in `OnDisable`.
- Depth: `GameStates` stays the small daily API; the new pieces (`PendingRequests`, `HandlerGuard`, `RefusalText`, `GameStateReloadRecovery`) are internal behind it.

## Part B: close
- Full tests 329 of 329 at 11724bc, compile clean in the Lab and in Rally (on the branch), lint 0 findings.
- Failed close check: Rally owner fonts changed (CHECKS c13). Not code, not fixable by me. Told in BUG-LIST.md.
- Not possible unattended: F12 trigger wiring with BroAudio playing (loop rules tested through `StateLoopBook`), Settings opened from Pause by a real click.
- Low rows F22, F23, F26 stay OPEN as the ticket says. F30 for Rally (c5) is ticket 11f's.

VERDICT: PASS
