# Progress check, 11b-B checker part A

## Section 1: state, compile, tests (done)
- Library `main` HEAD df54de1 = builder's last commit. Only the orchestrator's `ORCH-STATE.md` and this session folder are uncommitted.
- Owner files `Assets/GameManagement/` hashes (first 12 of sha256) match the builder's: GameStateCatalog.asset 5f3f6632ee0a, .meta 1398cc7c93fc, States.meta 176847bec687, New State.asset 33ae691ccc53, .meta eb18e3b2a76f. Lab: owner prototype deletions, `ProjectSettings.asset`, pointer all unchanged in kind.
- Compile: after a forced recompile, Runtime, Editor and Tests DLLs are newer than every source. No Runtime change between 7950a01 (Rally's compiled commit) and df54de1.
- Suite: 361 of 361 passed (Lab, Unity 7.0.0a16).
- Weak-input rows (code call / none) to redo with real input: r1-F06 and r2-F10 (OnEnable never runs in EditMode), r9-F20-play (never looked at), r6-F17-editor (UNVERIFIED), r5-F16 (button not pressed), r8-F19 (message not seen), r10-F21-editor (counts read, no gestures).

## Section 2: pass list (why 5: the ticket has runtime input rows, saved-settings rows and Editor UI rows; each takes a different angle)
1. Player, keys: Sample 01 Play, real queued keys. Esc Pause, Settings from Pause, Esc/Backspace Back. Watch the console for any warning (F10, F11, F20, F06 in the real flow).
2. Developer, first-time: onboarding window with no Pause state (F19 refusal text by eye) and the "Add Pause" fix (F16).
3. Developer, returning with data: settings page and Problems list at 480 / 760 / 1200, a stale fix and Undo (F17), two settings assets (F18), 100 states (F21).
4. Breaking things: an input map with a deleted action reference in a real Play run (F06), a requester with no action (F10), spam of Esc.
5. Second project: Rally compile at the current commit (6.3), owner files byte-compared.

## Log
(ctx lines below)

- Pass 1 DONE (Sample 01, Play, Game view focused, real queued keyboard events held 40 frames, one script drives the whole sequence and logs the stack): stack read after each step: Play>Pause>Settings; Backspace -> Play>Pause; Esc -> Play (timeScale 1); Esc -> Play>Pause; Settings requested by code -> Play>Pause>Settings; Backspace -> Play>Pause; Esc -> Play. Console after the run: 0 errors, 0 warnings (watchdog is on whenever the driver gets settings, as Sample 01 does). So F10 (both requesters enabled in a real scene, no warning), F11 flow, F20-play and the normal flow all hold. ctx 165k
- Trap for TRAPS.md: `script run` often times out when one script call holds a key and another reads right after; run the whole key sequence in ONE script (EditorApplication.update steps) and log with Debug.Log, then read the console. A queued key needs the Game view focused (`GameView.Focus()`) and held 40+ frames, or the InputSystem setting PointersAndKeyboardsRespectGameViewFocus drops it.
- Pass 3 DONE: settings page stills 480/760/1200 read (k4), two-asset clash still read (k5). ctx 205k
- Pass 4 DONE: F10 in real Play (k2), F06 in real Play (k3). ctx 215k
- Pass 2 (partial): F19 text read in source (k6); mouse parts NOT POSSIBLE UNATTENDED.
- Pass 5 DONE: Rally compile 0 errors, owner hashes equal (k8). ctx 218k
- Part A ends at about 220k, below the 250k wrap-up point.

## Part B (2026-11-30)
- Review done (runtime and editor diff since 2a80261): one small finding (N1) fixed; notes N2 and N4 to N7 in BUG-LIST.md.
- Old-code proof: F11, F16, F17, F20 tests fail on the pre-fix lines (9 of 361), pass on the real code. 361 of 361 at b240f24.
- Lint: only the old Inspector folder (stage E). Rally 6.3 compile clean at 577ca71, owner files equal, prefab restored.
- Real keys again after N1: 3 runs, see N5. ctx 240k at close.
