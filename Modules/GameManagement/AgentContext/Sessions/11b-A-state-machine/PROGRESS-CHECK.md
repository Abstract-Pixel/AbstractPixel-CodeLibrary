# 11b-A progress (checker part A)

Library HEAD f4aa0af (builder's last commit, docs only after 625073f; code identical to d115631, checked with `git diff d115631 HEAD`).
Stale-check at start: t1 t2 (audio files changed), c1 c2 c3 (step-kind file touched) stale; t3 to t6, c4 valid; c5 open (11f).
Rows with a weak Input to redo as real use: c2 (a code call destroys the driver: that is what a developer's script would do, so it stays a code call, done in Play with the real driver); F01 and F30 had only unit tests, so they get a Play pass with a real scene change.

## Pass list (7 passes; 12 rows touch the queue, the driver, a real reload, a real scene change and several reactors, so each risk gets its own angle)

| # | Angle | Why |
|---|---|---|
| 1 | State, compile, full suite, lint | must-have 14, 15 |
| 2 | Failing-first again (t1, t2): undo each fix on its own, see its test fail, put it back | F01 F02 F04 F05 F07 F08 F13 |
| 3 | Player: Sample 01 with real keys, fast and spammed keys, no `[Game management]` message | c1 |
| 4 | Developer breaks things in Play: driver destroyed (also during a delay), custom machine with `Use` | c2, F07, F08, F13 |
| 5 | Real script reload during Play (Pause, ease running, twice in a row) | c3, F09 |
| 6 | Real scene change in Play: Start-over-Play kept request, F30 option on and off, same state flagged to leave | F01, F30 |
| 7 | Reactors and refusal text on screen in Play: self-content, null catalog, not-in-catalog, loop | F14, F15, F04 |

Then the part A close: BUG-LIST.md, VERIFY-1.md.

## Log
- Pass 1 done: HEAD f4aa0af, DLL content equal to d115631 (merge only moved file times, so the stale warning is the known trap), suite 329 of 329, lint `--since f48c739` 0 findings, console clean. ctx 90k (estimate, usage tool read below).
- Pass 2 done: undo-the-fix run, 14 targeted failures, restored, 329 of 329. ctx 190k
- Pass 3 done (c1), pass 4 done (c2, plus F01 kept request seen), pass 5 done (c3). ctx 190k
- Pass 6 done: found F30 order bug (c6), fixed 988dc5f, merged main 9c883cb, 329 of 329, lint 0. ctx 197k
- Pass 7 and Rally compile not run: context. Part B takes c9 and c10. ctx 200k

## Part B (checker, second session)
Pass list: 1 code review (judgement calls only), 2 Rally compile (c9), 3 refusal text and reactor warning on screen (c10), 4 one real-key pass after my edit (c11), 5 close.
- Review done. ctx 160k. Fixed (small, commit 11724bc on `game-management-rework`, merged to `main` d43be6a; glossary line cee8034 on `main`): `StateLoopBook`, `ILoopHandle`, `GameStateReloadRecovery` were `public` but only the module and its tests use them (the tests see internals), so they are `internal`; the machine's remark and the glossary now say "pending request" (the code's class is `PendingRequests`).
- c9: Rally must stay on `game-management-rework`. `main` fails to compile there (Save System types). Clone now on 11724bc. ctx 196k.
- c10, c11 done in the Lab. ctx 214k.
- Rally owner files before and after (sha256, first 8 characters):
  - TWOFOLD uncomplete DeSigN SDF.asset: 4d2ac569 then f7dd14db (changed)
  - Exo2-Bold SDF.asset: 0ca24a0f then b102574a (changed)
  - Exo2-Regular SDF.asset: 66aa3a2d then 8cea19d0 (changed)
  - `GameManagment.prefab`: dfdd6ff4 before; Unity rewrote it, I put it back, dfdd6ff4 after.
  - Exo2-Black, `MainMenu.unity`, `RallyGameStateCatalog.asset`, the slnx: equal.
  The font change happened at 22:09 when Rally's Editor reloaded after I moved the library clone. No byte copy existed, so I could not restore them.
