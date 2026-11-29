# 11b-C BroAudio package: the module works without it (stage C, F03)

Type: implement (stage 3 of mega ticket 11b)      Blocked by: 11b-B-input-settings
Risk: big (builds and packages: the assemblies every project compiles)
Models: builder claude-sonnet-5-5 high · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (owner's rule, 2026-11-29: Sonnet on high; LIMITS.md default for builders is medium)
Budgets (tokens): builder 200000 ≤ BUILDER_CAP · checker 200000 ≤ CHECKER_CAP (1 session) · orchestrator 60000 ≤ ORCHESTRATOR_CAP · fix reserve 100000 (FIX_RESERVE)
Estimate basis: planner guess, no history: 1 row, but the check needs a second Unity project without BroAudio, and the volume check needs a Play session, so the base is larger.

## Why BroAudio stays

BroAudio is the sound package the volume-by-state feature uses: `GameStateAudioTrigger` changes the audio volume when a state opens or closes. It stays installed in the Lab and in Rally. This stage only stops the rest of the module from depending on it.

## Read first

- `../../PIPELINE.md` ("The owner's files", "Commands").
- `../../Sessions/11b-B-input-settings/HANDOFF.md` ("Traps found").
- `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md`: row F03 (high). Low rows F24 and F25 stay `OPEN`.
- `../../Sessions/11a-code-read/VERIFY-1.md`: F03 was read, not run.
- Asmdefs: `Runtime/AbstractPixel.GameManagement.asmdef` (`defineConstraints: ABSTRACTPIXEL_BROAUDIO`, about line 16); `Runtime/Debugger/AbstractPixel.GameManagement.Debugger.asmdef` (about 15); `Tests/AbstractPixel.GameManagement.Tests.asmdef`; and the Editor asmdef that references the runtime. Find every other asmdef with the constraint by grep.
- Code: `Runtime/Audio/GameStateAudioTrigger.cs` (the only BroAudio user).
- The library's CLAUDE.md, "Optional packages": without the package, the module still compiles and gives one clear error that names the package.

## Rows and must-haves

1. **F03 (high), without BroAudio the whole module does not compile.** Assumed: `GameStateAudioTrigger.cs` moves to its own assembly, `AbstractPixel.GameManagement.BroAudio`, with `versionDefines` for BroAudio. The `ABSTRACTPIXEL_BROAUDIO` define constraint is removed from every other assembly that has it. The builder lists each one in the hand-off. Without BroAudio, everything else compiles, and the one BroAudio file gives one clear error that names the package.
2. BroAudio stays installed in the Lab and in Rally. Nothing is removed from either. The volume-by-state feature keeps working (check below).
3. The test without BroAudio runs in a scratch project, not in the Lab or Rally. Assumed (owner confirms at go): create `C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmNoBroAudioTest`, a new Unity project with no BroAudio package, that references the library at the tested commit. It is outside every repo and is not committed.
4. Regression test `F03_...` (EditMode): the runtime assembly has no `defineConstraints` with `ABSTRACTPIXEL_BROAUDIO`, and the BroAudio assembly exists with its version define. A test on the asmdef text is acceptable.
5. The row is fixed with its test seen failing first. Test names start with `F03_`.
6. F24 and F25 (low) stay `OPEN`. F24 is a build step; F25 is overlay setup. The hand-off says which ticket sees each one, and the 11b hand-off lists them for the owner.
7. Release builds: the debugger's build rule is unchanged (its `DEVELOPMENT_BUILD` check stays where it is). Never launch a release build.

## Checks (builder once; the verifier repeats them thoroughly)

- Scratch project: the compile gives exactly the expected error, and it names BroAudio. The console lines go into `CHECKS.md`.
- Lab and Rally compile clean with BroAudio present, with no new warning in GameManagement.
- Volume feature (regression): in Lab Play with BroAudio present, open and close Pause. Read the volume value the trigger sets before and after each change and record both in `CHECKS.md`. Sound itself is not checked unattended.
- Module EditMode tests in the Lab pass, or every failure is `KNOWN`. Lint clean on the changed files. The asmdef files are checked by eye.

## Done and verified

- Row F03 reads `FIXED <commit>`. The verifier re-runs the asmdef test against the parent commit and sees it fail.
- The scratch project check, the Lab and Rally compiles, and the volume regression check above.
- The hand-off `Sessions/11b-C-broaudio-package/HANDOFF.md` has: the scratch project's path; every asmdef changed; the F24 and F25 notes.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Tests
