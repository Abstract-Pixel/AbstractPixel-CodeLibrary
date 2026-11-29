# Progress, 11b-C (builder 1)

- [x] 0 Preflight (repo_status read; library on main 5c3b607, Lab on learn fab1b7f)
- [x] 1 Tests first: F03 asmdef tests, see them fail (8 of 8 failed) ctx 143k
- [x] 2 Just enough code: new assembly `AbstractPixel.GameManagement.BroAudio`, constraint removed from the 4 old asmdefs
- [x] 3 The rest: InternalsVisibleTo, the one clear error without the package (#error in the trigger file, whole body under #if)
- [x] 4 Suite 369/369, Lab compile fresh, lint 0 errors 0 warnings (all uncommitted, library main working tree)
- [x] 5 One check done (CHECKS.md c1-c12); volume row not possible as written, replaced by a Play trigger check ctx 199k
- [x] 6 Nothing broke
- [x] 7 Committed 811be3c (gmr), be4e0eb (main merge), failure-list row commit; BUILD-NOTES and CHECKS written; reported BUILT

Plan: new folder `Runtime/Audio/BroAudio/` (asmdef + `GameStateAudioTrigger.cs`, moved with git mv and its .meta so the script GUID stays).
`ILoopHandle` and `StateLoopBook` stay in the main assembly (no BroAudio use); the new assembly sees them through InternalsVisibleTo.

## Fix builder (bug B1, option 1)
- [x] F0 Preflight (repo_status read; library main d0bc502, Lab learn fab1b7f)
- [x] F1 Tests first: constraint test + warning-helper tests, see them fail
- [x] F2 Code: constraint back in the BroAudio asmdef, #error branch deleted, Editor-only warning for scenes
- [x] F3 Suite, compile, lint
- [x] F4 Scratch project batch compile (Assembly-CSharp.dll) + scene warning check
- [x] F5 Commit on gmr via worktree, merge into main, CHECKS rows, B1 FIXED, report
ctx ~170k at the end of F4; fix builder reported BUILT
