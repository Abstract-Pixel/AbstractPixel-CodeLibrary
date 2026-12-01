# Stage 6 build notes: Request / Leave result and LeaveTop (14-6)

## Built
- `StateCallResult` (struct) and `StateCallOutcome` (enum), each in its own file in `Runtime/Machine/Steps/`.
- `GameStateMachine.Request`, `Leave` and new `LeaveTop`, and the static `GameStates.Request`, `Leave`, `LeaveTop`, return a `StateCallResult`.
- Outcome: Applied, Ignored (already active / not active / no settings), Refused (reason = journal text), Waiting (refused only because a higher state is active; reason = same journal text), Queued (called while a step runs; answer only in the journal).
- `TransitionRecord.Create` took over record building from `GameStateMachine.Record` (file limit 400 lines). Same fields, same Editor-only requester object.
- Docs: daily-api, StateCallResult api page (+ Contents, OwnerNames), README, GLOSSARY, CHANGELOG.
- Tests: `Tests/Machine/MachineCallResultTests.cs` (8 tests).

## Decision
The result is a small new struct, not `TransitionKind`: no journal kind means "waiting" or "queued", and a call can end with no journal row (ignored). The machine returns the answer of the first step of the call; retried waiting requests behind it never change it. No rule, order, journal row or effect changed.
LeaveTop is `Leave(Top, ...)`. With nothing active, `Top` is null and Leave ignores it with no journal row and no log.

## Caller check
- Every caller in Runtime (`StateRequestRules`, `NextStateRule`, `StateToggleInput`) and the Minimal Game sample ignores the value: compiles unchanged.
- No method group or UnityEvent binding points at `GameStates.Request/Leave`. `StateButtonRequester.Leave(StateSO)` is its own void method and stays void.
- Rally Assets (grep only): no use of `GameStates.Request`, `.Leave(` or the machine calls. No new language feature or `var`.

## My one check
EditMode GameManagement tests 581/581 pass. Scene docs tests pass. Lab compile: no errors. lint_gm --since 6cb45d0: clean.

## Known gaps
- Rally compile UNVERIFIED: its library copy is a submodule pointer, and using the change needs a pointer move (a Rally file change).
- No Play-mode check: this only reports; no new input or UI.

## Repo and editor state
Library main, committed by path (14-6). Not pushed. Unrelated dirty files (ORCH-STATE.md, .meta files) left alone.

## Traps found
- Docs rule 10 quotes log text word for word: do not split a log string when adding a variable.
