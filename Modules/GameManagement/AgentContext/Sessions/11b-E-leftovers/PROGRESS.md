# PROGRESS 11b-E

## Batch 1 (rows 1 to 5) done: 721ebb1, 801bfbd, fbac523, 9179f17, 1fefd8c.

## Batch 2 (rows 6 to 10) done
- [x] 0 Preflight  ctx 62k
- [x] Row 6 F22 (62aa6f1)  ctx 170k
- [x] Row 7 F29 (3c2cd08)
- [x] Row 8 PendingRequests (424893a)
- [x] Row 9 Reason wraps (512cf4c)  ctx 205k
- [x] Row 10 Settings test asmdef (9cc3812, main only)
- [x] Checks: 432/432, Lab and Rally compile, lint, scratch project, owner hashes
- [x] CHECKS.md, BUILD-NOTES.md  ctx ~235k

## Next (batch 3, rows 11 to 15)
Start at row 11. Library is on main 9cc3812 (merge 9877488); Rally clone is on 512cf4c (gmr tip). Code commits go on `game-management-rework` through a new `git worktree add` (TRAPS), copying only the files you changed. Batch 3 needs the Lab in front.

## Batch 3 (rows 11 to 15), builder session 3
- [x] 0 Preflight (repo_status read; library main 9cc3812, Rally clone 512cf4c)  ctx ~95k
- [x] Row 11 F23 StateWatch Sync guard + test (red then green; uncommitted)  ctx 188k
- [~] Row 12 F26: code + 2 tests written (red seen); Play twice still to do (uncommitted)
- [x] Row 13 F30: Tests/PlayMode asmdef + SceneStartOrderingPlayTests; red with fix removed ((False) case failed), green with fix; runtime file restored (no diff)  ctx ~215k
- [ ] Row 14 Esc 6 cycles x3 runs (NOT DONE, see Handover)
- [ ] Row 15 r4-copy-menu rerun (NOT DONE)
- [x] Also: F27 Play twice, domain reload off: PASS
- [x] CHECKS.md, BUILD-NOTES.md, commit 634ac67, 104daae, 4495a04 on gmr; merged main b64c625  ctx ~250k

(ctx ~245k) Wrap-up point near. Play script: Tools/PlayChecks11bE.cs.txt (PlayTwice, EscCycles, CopyMenuKeys; CopyMenuKeys is a first draft and was not run).

## Handover (batch 3, builder 3, stopped at the wrap-up point)
Done: rows 11, 12, 13 and the F27 Play twice check, all committed and merged (main b64c625, 435 of 435, Lab compile clean, lint clean).
Next: row 14 (Esc, 6 cycles x 3 runs) and row 15 (copied Start menu arrow keys). Both need real queued keys with Unity in the foreground.
Open finding: in 5 runs of `PlayChecks11bE.EscCycles` Unity was never the foreground app (`Application.isFocused` False). In the one run where Esc opened Pause, the second Esc did not close it 6 of 6 times; that may only be the focus. Reproduce: copy `Tools/PlayChecks11bE.cs.txt` to a `.cs` outside Assets, keep the Lab in front by hand or with a tight focus loop, `unity command script run --file <copy> --entry PlayChecks11bE.EscCycles --args '[6]'`, read lines starting `PC11E` with `unity command console get`. Do not treat "FAIL" as the old Esc bug until the log says `appFocused=True`. If it still fails with focus, look at `BackPressLedger` and the deferred toggle.
Row 15: `CopyMenuKeys` in the script is a draft (it requests MainMenu; it does not build the copied menu with `OnboardingMenuPrefab.Wire` on a copy of `StartMenu.prefab` in a temporary scene, as stage B row 4 did). Finish that first.
Uncommitted: `Tools/PlayChecks11bE.cs.txt`, `Tools/TRAPS.md` (three new lines), session folder files (docs, for the orchestrator). Library `main` also has the orchestrator's ORCH-STATE.md change, not mine.
Editor state: Lab in Edit mode, compiled. A background focus loop (shell task) may still be running: stop it.

## Batch 3b (rows 14 and 15), builder session 4
- [x] 0 Preflight; old focus loops (two shell loops) stopped  ctx ~95k
- [x] Focus: cause found. `KeepInFront` in the script pulled the Editor main window forward every 20 frames and took the keyboard from the floating Game window. Fixed (acts only when another program is in front).
- [x] Row 14 Esc 6 cycles x 3 runs: 18 of 18 OK, appFocused=True  ctx 169k
- [x] Row 15 copied Start menu keys: 4 of 4 OK, appFocused=True
- [x] CHECKS.md (e14, e15 PASS), BUILD-NOTES.md, TRAPS.md; committed on library main (docs only)

## Batch 4 (rows 16 to 20), builder session 5
- [x] 0 Preflight (lib main ae0228c, Rally clone 512cf4c, Lab compiled)  ctx ~95k
- [x] Row 16 F28 lazy build + Row 18 F25 DebuggerSettingsLink (uncommitted yet): 4 EditMode tests green, PlayMode F28 test green, real F8 in Sample 01 Play: start builtView=False, F8 -> built+shown, F8 -> hidden, F8 -> shown (appFocused=True)  ctx 183k
- [ ] Row 17 F24, [ ] Row 18 player-build check, [ ] Row 19 F12, [ ] Row 20 Rally
- [x] Row 17 F24: DebuggerPreloadCleanup (post step + watcher when the build is over + cleanup on Editor load). 3 EditMode tests green. Real failed build (temp preprocessor threw after our pre step): assets still in Preloaded Assets right after the build (1), 0 a moment later; ProjectSettings.asset hash unchanged. Cancelled build by hand: UNVERIFIED (needs a click on the build progress bar; same code path).
- [x] Commits on gmr ab642c4 (row 17), 29c4414 (rows 16+18), merged main b0008f7. Worktree removed. Temp files removed. Addressables/PC_RPAsset churn from my build attempt reverted.
- [ ] Row 18 batch player build check (not done), Row 19, Row 20

## Handover (batch 4, builder 5, stopped at the wrap-up point, ctx ~240k)
Done: rows 16, 17 and the logic part of row 18 (commits ab642c4, 29c4414, merged main b0008f7; 442 of 442 tests; lint 0). Owner Rally files backed up (`ActiveProjects/_gm-backups/rally-11bE`, hashes equal to the older manifest). CHECKS.md has rows e16 to e20.
Next, in this order:
1. Row 19 (F12): no BroAudio sound exists in the Lab, so a real handle cannot start. Plan: a small internal seam in `GameStateAudioTrigger` (a field `Func<StateSO, IEnumerable<ILoopHandle>>` that PlayActivationSounds uses when set), a new PlayMode assembly `AbstractPixel.GameManagement.BroAudioPlayModeTests` with the same define constraint and version define as `Runtime/Audio/BroAudio` (so the scratch project without BroAudio still compiles), `InternalsVisibleTo` from the BroAudio assembly. Test: real `GameStates` machine, Pause then Settings (sub-state) then Back; fake loop handle for Pause: stopped when Settings opens, started again when Settings closes (the real `Left` path). Record "real BroAudio sound: UNVERIFIED, no SoundID in the Lab".
2. Row 20: fetch library `main` into Rally's clone from the Lab's library git dir (`git fetch <Lab>/.git/modules/LocalPackages/AbstractPixelLibrary main game-management-rework`; Rally's clone origin is GitHub and nothing is pushed). Move the clone's untracked `.meta` files that `main` tracks aside, check out `main`, recompile Rally (`focus_unity_project.ps1`, then `wait_compile.sh rally`), read the CS1503 in the SaveSystem sample test, fix only that test on library `main` (it is not on gmr), commit, recheck Rally compiles, leave the clone on that tested commit. Rally owner files must hash equal to `_gm-backups/rally-11bE/manifest.sha256` afterwards.
3. Row 18 player-build check (optional, long): one Windows development build of the Lab; revert `Assets/Settings/PC_RPAsset.asset` and delete new `Assets/AddressableAssetsData/{link.xml,ProfileDataSourceSettings.asset}` (+ metas) after it. A dialog "Enable Build Report" (Addressables) can block commands: press Cancel with `AcceptUnityDialog.ps1 -Buttons Cancel -RealClick`.
Open finding: the Lab's `ProjectSettings.asset` hash changed after the full suite (two added preload lines vs HEAD: `052faaac...` is `Assets/InputSystem_Actions`, `490600ef...` has no asset = the known dead preload line from test runs). Left in place: I cannot tell it from the owner's own edit.
Uncommitted: `Tools/PlayChecks11bE.cs.txt` (new entry `DebuggerFirstShow`), session folder files (docs, for the orchestrator).
Editor state: Lab in Edit mode, compiled, console has the usual expected test errors. Rally untouched (clone still on 512cf4c).

## Batch 4b (rows 19, 20, 18 player build), builder session 6
- [x] 0 Preflight (lib main f1d0d4f, Rally clone 512cf4c)
- [x] Row 19 F12: seam + 3 PlayMode tests, red proof, commit 04a8d7e on gmr, merged main 1ebd128  ctx ~150k
- [x] Row 20: sample tests fixed (d91e04a on main); Rally on main cannot compile (18 errors, all Rally's own save v1 code); clone left on gmr tip 04a8d7e, compiles clean; owner hashes equal  ctx ~175k
- [x] Row 18 player build: dev build OK, player ran, churn reverted; 442 of 442; lint 0; CHECKS e18, e-projectsettings; ctx ~209k
- [x] BUILD-NOTES.md, CHECKS.md written
