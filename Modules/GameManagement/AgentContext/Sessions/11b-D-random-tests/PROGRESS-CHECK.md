# 11b-D checker part A, progress

Pass list (why this many): the ticket changes only test code, no UI and no runtime code, so three passes cover it.
1. State, compile, tests (rows still valid by the stale-check are not rerun; d6, d10, d11 were the open ones).
2. Break proof and seeds: break each of the five rules in the real machine, add 3 seeds of the checker's own.
3. Other engine and sample: Rally 6.3 compile with the owner's files hashed, Sample 01 PlayMode flow test.

- [x] Pass 1 state: Lab `main` dc433dd at start; owner files unchanged; stale rows d1 to d9 listed. ctx 111k
- [x] Rally compile (d10): clone moved to gmr a165d69 (`main` does not compile in Rally, old SaveSystem test error). PASS. ctx 135k
- [x] Pass 2 breaks (d6): (b), (c), (e) caught; (d) NOT caught: bug found (d13). ctx 150k
- [x] Fix d13: tests first (4), then `RefusedRequestDidNothingElse` and a per-step check. A kept request that is refused after an accepted one needed an allowance. Break (d) now caught. ctx 170k
- [x] 3 checker seeds (d12). 419 of 419 tests. ctx 175k
- [x] Pass 3 Sample 01 PlayMode (d11): 1 of 1 pass with the Lab in front. ctx 180k
- [x] Lint (d14): 0 warnings; `RandomStepKind` split out of `RandomStep.cs`. ctx 184k
- [x] Commit: gmr 121cde1, main merge 1653eee. Rally clone left on 121cde1, Rally compile rerun at 121cde1 PASS, owner hashes equal.

Not done in part A (part B): code review for judgement calls, close checks (push, map row).

## Part B
- [x] State: Lab `main` 4d7c478 at start; stale-check: d1 to d14 all VALID, not rerun. ctx 134k
- [x] Code review: no big finding; one nit fixed (44d1684 on gmr, merged 696a173). ctx 140k
- [x] Close: recompile, 419 of 419, lint 0 warnings, console groundTruth clean (d15, d16, d17). ctx 150k
- [x] Map rows 11b, 11b-C, 11b-D set to done (11b-C was still `open` in the map although its VERIFY is PASS).
