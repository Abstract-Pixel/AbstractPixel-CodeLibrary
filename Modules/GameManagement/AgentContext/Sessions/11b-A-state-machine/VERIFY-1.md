# 11b-A verify, part A (checker)

Library `main` 9c883cb (builder's code d115631 plus my one fix 988dc5f). Lab Unity 7.0.0a16. No verdict here: part B reviews the code and closes.

## Passes
1. State, compile, full suite, lint: HEAD matched, DLL content equal to d115631 (merge only moved file times), 329 of 329, lint 0 findings, console clean.
2. Failing first again (t1, t2): F01 F02 F04 F05 F07 F08 F13 tests all fail when their fix is undone, pass when put back. F04's first test is proven only by the builder's Editor hang.
3. Player, Sample 01 with real keys (c1): Esc, Backspace, Esc; stack, time and cursor right at each step; no `[Game management]` message.
4. Developer breaks things (c2): driver destroyed in Play, then Game Over: new driver, delay ends. Also seen in Play: a refused Play request waits while Game Over is up and enters when Game Over is left (F01).
5. Real script reload in Play while Paused (c3): one message, empty stack, no error.
6. Real scene change (c6): found the bug below, fixed, rechecked.
Not done: pass 7 (refusal text and self-content reactors on screen, c10) and the Rally compile (c9). Both go to part B.

## Found and fixed
- F30 lost the state when the requester's own state is flagged to leave on scene change and the requester was created before the driver (a boot prefab). The requester asked first and found the state still active, then the driver's scene-change leave removed it: empty stack, nobody asks again. Every Sample 01 state is flagged this way. Rally's Play is not flagged, so Rally levels are not hit. Fix `988dc5f`: with the option on, the requester asks one frame after the scene change. Failing first seen in Play (stack empty), then Play returns after each scene change. No EditMode test, because coroutines do not run there. Builder's claim "works whatever the order" was true only for refused requests.

## Still open
- Rally compile of 9c883cb and owner-file hashes in Rally (c9, c4 stale): part B.
- Refusal text and reactor warnings on screen (c10): part B.
- F12 trigger wiring needs BroAudio playing: NOT POSSIBLE UNATTENDED beyond the loop-book tests.
- BUG-LIST.md has no open entries; two notes are written there.
- Low rows F22, F23, F26 stay OPEN as the ticket says.
