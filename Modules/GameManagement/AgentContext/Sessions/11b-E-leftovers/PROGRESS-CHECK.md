# PROGRESS-CHECK 11b-E (checker part A)

Library main 447c3ed (code last changed d91e04a; 447c3ed is notes only). Context is tight (130k at start, wrap at 250k), so passes are few and each one covers several rows.

## Pass list (why this many)
1. State, compile, lint, full EditMode suite, owner hashes (section 1). Rows 1 to 5, 8, 10, 11, 12, 16 to 18 get a real look in passes 2 to 4.
2. Developer, editor UI by eye: Inspector folder split (row 1), Problems box (row 6), sub-state note (row 7), Debugger Reason column at 480/760/1200 (row 9). Own stills.
3. Player, real keys in Sample 01 Play: Esc 6 cycles (row 14), F8 overlay first show (row 16), copied Start menu arrows (row 15), cursor after second Play (row 12), F27 hooks (row 5).
4. PlayMode tests with the Lab in front (rows 13, 19), failed build cleanup (row 17), scratch project without BroAudio (row 10), Rally clone and owner files (rows 2, 20).
Rows with a weak Input in CHECKS (code call, test only) that a person does by hand: 1, 6, 7, 8 (logic only), 11 (throwing reactor not in a real scene). They are redone in pass 2 or 3 where possible.

## Log
(ctx 130k at start)
- Pass 1 done: HEAD main 447c3ed (code last changed d91e04a). Lab compile 0 errors (DLL holds the 04a8d7e attribute, so the file-time STALE message was a merge-time effect). 442 of 442 EditMode tests, lint `--since 944cf12` 0 findings (`--all` only the 2 old errors, 2 old warnings). Rally owner hashes equal, porcelain equal, clone on 04a8d7e.  ctx 195k
- Pass 3 done (real keys, appFocused=True each run): Esc 6 cycles x 3 runs 18 of 18; F8 overlay first show; copied Start menu 4 of 4; Play twice with domain reload off (cursor and hooks the same both times).  ctx 162k
  - Trap seen: a focus loop that pulls the main window during the run drops the keys (cycles 3 to 6 of an earlier run showed appFocused=False). Not a product bug.
- Pass 4 done: PlayMode tests (F30 two, F28 one, F12 three) green; flow test failed once after my keyboard runs (see BUG-LIST B1), green after a script reload. Scratch project without BroAudio: exit 0, 0 `error CS`. Rally compile fresh.  ctx 200k
- Pass 2 done (own stills in `stills/chk-*`): row 6 box at 760, row 7 note at 760 and 480 plus Undo, row 9 at 760 and 480.
- Row 11 Play check done by script in Sample 01 Play: a throwing Entered handler on `StateWatch.Bind` logs one clear message, Bind returns, the other handler runs.  ctx 210k

## Part B (review and close), library main 84f1206
- Code review of the whole 944cf12..main diff (Runtime, Core, Editor, tests): no finding that needs a fix. Notes: `NextStateRequesterEditor` finds the two private fields by string name (same habit as `OnboardingMenuPrefab`; they are private so `nameof` is not available to the editor assembly); `DebuggerPreloadCleanup` runs at Editor load and only touches debugger assets. Weak test: `F26_CursorControllerClearsItsStaticsAtSubsystemRegistration` only checks the method exists, the second F26 test checks the effect.  ctx 160k
- B1 recheck PASS (keys then flow test). Full EditMode 442/442, Core 8/8, PlayMode 3+3, compile clean, lint 0.  ctx 190k
- Rally: clone on 04a8d7e, owner hashes and porcelain equal to backup.
- Pushed `main` (84f1206) and `game-management-rework` (1741864). Lab pointer commit 814a17b (pointer only).
- ProjectSettings.asset in the Lab still has two preload lines (Input System actions asset, and a test-churn line that changes per test run). Left alone as before (owner file mix); safe to clean when the owner closes the Editor.
