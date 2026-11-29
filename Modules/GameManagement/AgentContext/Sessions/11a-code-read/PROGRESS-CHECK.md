# 11a checker progress (part A)

Passes: 3. Why: the ticket is read-only, so a UI pass has nothing to look at. The risk is a wrong claim in a table.

- [x] 1 State, compile, tests: library at `0b8f87a`, Lab Editor ready, no code changed, 293 of 293 module tests passed.
- [x] 2 Pass 1, reproduce the five highest rows with real machine code (scratch EditMode tests, deleted afterwards): F01, F02, F04, F05 reproduced; F03 confirmed by reading the asmdef (needs removing the package to run).
- [x] 3 Pass 2, F01's scene order: read Rally's scenes and the scene loader. Result in F30 and CHECKS c4.
- [x] 4 Pass 3, thin areas and sample of other rows: 8 more citations, Undo grep over all Editor writes, null-state journal records, workflow groups against ticket 11c2.
- [x] 5 Missed scenarios added: F30, W70, W71.
- Part B (code review and close) has nothing to review: no code changed. It only reruns the close checks and closes the ticket.
