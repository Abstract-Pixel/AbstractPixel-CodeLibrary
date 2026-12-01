# Build notes: ticket 14 stage 5 part 1

START-READ: 108765 tokens

## Built
- Answered the Lab's save dialog (Don't Save); full module run in the Lab: 573 of 573, before and after the edits.
- Warnings: `NoAutoStaticsCleanup` (guard `UNITY_6000_7_OR_NEWER`) on every GameManagement type with static fields and on the docs engine; CS0108 fixed; CS0618 in the sample test fixed. Lab: 0 UAL, 0 CS0108, 0 CS0618 in GameManagement. 6.7: same, 573 tests, 562 pass (11 environment failures, see CHECKS row 12).
- Housekeeping: README ("Documentation", "Known limits of the daily API"), GLOSSARY (Watchdog, Debugger overlay, Learn more), library CHANGELOG, DOCUMENTATION-PLAN section 8, map decision line.

## Commits
See the commit list in the report (library main, task ID 14-5a, not pushed).

## My one check
CHECKS.md rows 1 to 16. Rows 13 to 16 are UNVERIFIED (reasons there).

## Known gaps
- UAC0009: Unity 7 no longer defines `DEVELOPMENT_BUILD`, so the watchdog and driver checks guarded by it are Editor-only on 7 (7 places). Needs a development player check before the guard is changed (`DEBUG` is the likely replacement).
- Rally 6.3 compile and tests, the 11 SceneManagement comparison, five stills on 6.7, "without BroAudio" rerun: UNVERIFIED.
- Row 14 on the map stays `open`: the code review (stage 5 item 2) and the final hand-off are not done.

## Decisions made without you
- Guard is `UNITY_6000_7_OR_NEWER`, not `UNITY_7000_0_OR_NEWER` (the 6.7 compile shows the same warnings and the attribute exists in 6.7's Unity.Scripting.dll).
- All static types got `NoAutoStaticsCleanup`, not a new reset: each already resets itself or holds only names or Editor wiring.
- CS0618/CS0414 outside GameManagement (SaveSystem) left; UAC1015 left (saved data); UAC1002 and UAC1009 are not in GameManagement.
- Added `testables` to GmBreakTest's manifest so the 6.7 run finds the tests. Map row 14 not set to done (see above).
- Moving the `NoAutoStaticsCleanup` block above each type's `///` comment: a block between the comment and the type broke `EveryPublicTypeHasAComment`.

## Asset-Store-ready table (for the hand-off writer)
| Must-have | Status | Evidence |
|---|---|---|
| 1 Time cannot soft-lock | ready | watchdog (ticket 10), tests 573/573. Gap: dev-build check on Unity 7 (UAC0009) |
| 2 Every Rally flow matches | ready with a named gap | parity runs (11g); Rally 6.3 compile of this stage UNVERIFIED |
| 3 Setup problems show with fixes | ready | Problems list, Find a problem page |
| 4 New game from the onboarding window | ready | onboarding window, stranger runs (ticket 13) |
| 5 Stable on 6.3, 6.7, 7 | ready with a named gap | 7: 573/573; 6.7: compile clean, 562/573 (environment); 6.3: UNVERIFIED this stage |

## Not built
Extra samples and tick-along pages, the eight decision pages, side-by-side effect compare, journal export, `StateAudioVolumeController` move.

## Out of scope
Asset Store packaging, demo art, translations, old Input Manager, non-BroAudio audio, the Settings menu.

## Open rows (all go to the owner sheet `Sessions/13-mega-hardening-and-engine/OWNER-WALK.md`)
- Stage 3 rows 10, 11 (docked window, Preferences button): NOT POSSIBLE UNATTENDED, section F.
- Stage 2 rows 4, 5 (debugger, requesters, reactors, get-started pages, 480 and 1200 px stills): UNVERIFIED, stage 4.
- B1 (history text over the breadcrumb at 760 px): open, owner decides (shared engine).
- This stage's rows 13 to 16: UNVERIFIED.

## API-CHECK finding (developer note, also in the README)
`Request` and `Leave` return void, so a refusal cannot be seen in code (no event on refusal); there is no leave-top call.

## Repo and editor state
Library `main` has the changes below until the commit. Not committed on purpose: `ORCH-STATE.md` (the orchestrator's) and the Unity `.meta` files for docs. Lab: owner's `Assets/GameManagementUIPrototype` untouched. Editors: Lab, Rally and GmStrangerTest open and unchanged by me; the 6.7 batch Editor has exited.

## Traps found
- `-nographics` batch runs fail every test that opens an Editor window.
- A project outside the Lab needs `testables` before `-assemblyNames` finds package tests (else 0 tests, result "Passed").
- Put an attribute block above the `///` comment, never between the comment and the type.
