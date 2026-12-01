# A2 checker progress
START-READ: ~100k (system prompt and tools were ~50k)
Passes: 1 state and diff review (b9366f0..f1797e3, save module), 2 rows 1-7, 3 surprises, 4 bugs.
Pass 1 done: ctx 134k. Repo: only orchestrator files modified; `Save A Field.unity` clean (no churn to revert). HEAD 3c6a709 is docs only on top of f1797e3.
Pass 2-4 done: ctx 134k (all reading, no Unity run: orchestrator already ran lint 0 and 438/438 and the brief says do not repeat).
