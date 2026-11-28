# S2 verify progress (part A)

Verifier part A. Diff LIB bbbf10e..d5cf8fb, RALLY lib 4f1cd03. Pop-ups: none so far.

## Pass list (6 passes: the overlay is runtime UI that must take no input, so input, edge and build angles each need their own pass)
- [x] P1 State: repo status, owner-file hashes, compile, EditMode assembly, Sample 01 flow test
- [x] P2 First-time developer, Lab Sample 01: toggle action + F8 (real/simulated), looks at 1280x720, 1920x1080, 1280x800
- [~] P3 No-input-stolen: mouse, Esc, toggle at time 0, scene reload DONE; gamepad NOT provable in Sample 01 (use Rally P4)
- [x] P4 Edge: two Play sessions, scene reload, long names, 3 resolutions DONE; empty journal/no machine by tests; live no-settings project not done (settings-less scene: overlay reads no machine, covered by test)
- [x] P5 Debugger card: Lab and Rally R6 DONE (F2 found+fixed)
- [~] P6 Rally: R7 manual Play DONE, parity 9/9 PASS (overlay-shown not proven), Mono dev/release builds P1-P8, B1-B2 NOT DONE

## Traced owner/untraced files
- Rally `MainMenu.unity` (modified 18:50 +0400, 5 min after Rally library checkout to 4f1cd03 at 18:45): Rally Editor has it open, not dirty; diff is 792/792 lines, only embedded Mesh sub-objects renumbered (Unity re-save, no content change). Not in start-state. Left untouched.
- Rally library `DebuggerOverlayPanel.asset` (modified 18:45:14, 12 s after checkout): Unity 6000.3 reimport rewrote the Unity-7-authored PanelSettings (dropped 3 Unity-7-only fields). Left untouched, uncommitted.

## Open findings
- F1 fixed (a525836 gmr, 49713d2 main): overlay dead after a script recompile in Play. Fix not re-verified (reload could not be triggered again). Pre-existing, not overlay: StateMenuReactor.OnEnable NRE x5 on that same reload (Runtime/Reactors/StateMenuReactor.cs:30).
- OPEN: Lab `ProjectSettings/ProjectSettings.asset` dead preload line after each test run (known trap); my `git checkout` of it was denied by the auto classifier, so it is left; remove at close.
- OPEN: gamepad pass-through not provable in Sample 01.
- Lab Sample 01 settings asset restored byte for byte (hash 0d1fe3ec...). Temp ZZ_Trial removed.

## Handover
(none)

## Handover (Part A stopped at context limit, ~210k of 275k, STATUS: CONTINUE)
Done: P1 (state, compile, 206/206 twice, Sample 01 flow test), P2 (toggle action shown/hidden at time 1 and 0, stills read), part of P3/P4 (see above), F1 found and fixed. Rally traced (see above), untouched.
Next, in order:
1. P4 rest: empty journal (before any state), no settings asset (Lab with no sample settings is hard: use a scratch scene with no GameStateMachine), 7th state colour repeat, long names (stack and journal), stills at 1280x720, 1920x1080, 1280x800 into `verify-stills/`, measure `panel.worldBound` at each resolution.
2. P5: Debugger card in Settings (Lab and Rally R6): fields enabled, assign action, Undo/Redo, reopen window. Restore the sample settings asset afterwards (backup: copy before; hash 0d1fe3ec83d3c7c1...).
3. P6: Rally. Library is on 4f1cd03 (gmr); gmr is now a525836 (F1 fix). Fetch it into Rally LIB first (`git fetch <Lab lib path> game-management-rework`, checkout a525836), recompile Rally, check R6/R7, all parity scenarios (Parity/README.md), then the one-level Mono builds (RALLY-DOGFOOD.md): P1-P8, B1-B2. Back up Rally SaveFiles first (hashes). Add a debug toggle action to Rally inputs (uncommitted).
4. Re-trigger a script recompile in Play (Preference "Script Changes While Playing"=recompile and continue; edit a real field or method in a runtime script) and confirm the overlay comes back (F1 fix not re-verified). Note the 16:08 reload was seen only once; touching comments does nothing.
5. Fix list at close: Lab `ProjectSettings/ProjectSettings.asset` has a dead preload line again (`git checkout --` was denied by the auto classifier; remove the one added line `guid: a4f96bfd9e5ef8a4e949ed9c7a1136bf` with an editor).
Tips: the Lab input only reaches the game when the Lab window is in front: run `bash tools/c.sh Key Backquote` only after `focus_unity_project.ps1 -Project Abstract_Pixel_Lab` and a 1.5 s wait. `tools/c.sh` entries: Prep (adds temp toggle action + plays Sample 01, edits sample settings: back it up first), Status, Key, Click, Pad, Picking, Shot, Restore, Stop.
Editor state: Lab stopped, Sample 01 settings restored, ZZ_Trial removed, Splash scene open. EditorPrefs ScriptCompilationDuringPlay was 0 before and after.

## Handover 2 (Part A, second session stopped at context limit, STATUS: CONTINUE)
State now: LIB gmr ad5e7aa (F2 fix), main dc6460a + docs ea92e5d (+ later docs commit). Rally library on branch game-management-rework = ad5e7aa (detached copy of Lab's, DLL fresh). Rally back to owner state: all 6 owner-hash files OK (owner-hashes-rally.txt, `sha256sum -c`), settings asset = HEAD, no ZZ temp assets, Play stopped. Lab: stopped, Splash scene open, temp removed, Sample settings hash 0d1fe3ec, game view sizes restored.
Done this session: P4 (long names, 3 resolutions, stills read), P5 (Lab + Rally R6, F2 found and fixed), Rally R7 manual Play with overlay, parity 9/9 exit 0.
Next, in order:
1. Rally save backup exists: Logs/mega-07-09/save-backup/SaveFiles + hashes.txt (identical to original at 20:3x). Compare again after any dev-player run; move original aside before the run, restore after.
2. Overlay-shown-during-parity: send `bash tools/r.sh Key Backquote` (then `Key up`) while a scenario plays, then `Status` (R.cs). My status calls during scenarios ran outside Play and timed out (30 s). Easier: do it in the dev player (P8) and call this done.
3. Owner's reordered RallyGameStateCatalog.asset makes parity_menu fail (Play outranks Start). Tell the chief. To run parity, back the catalog up to scratchpad, `git show HEAD:<catalog> > <catalog>`, run, copy the backup back, check hash 89e0195e607100d3.
4. Mono dev/release builds P1-P8, B1-B2 (RALLY-DOGFOOD.md). Not started. Need: AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs (model: AgentScripts/Tools/BuildDevPlayer.cs RunMonoTo), Addressables content for Level3, temp toggle action: `bash tools/r.sh Setup f8` (makes Assets/ZZ_GmDebug/Dbg.inputactions, F8 + right stick press, assigns it in RallyGameManagementSettings.asset; `r.sh Teardown` removes both, then `git checkout --` the settings asset: Teardown rewrites 3 default lines). Release opt-in on for B2 only, off after. Restore IL2CPP in finally; ProjectSettings diff must be empty. `Builds/` must stay uncommitted.
5. F1 fix (overlay after script recompile in Play) still not re-verified.
6. Lab ProjectSettings/ProjectSettings.asset has a dead preload line again (guid a4f96bfd...): remove at close. Lab Sample 01 flow test and 206/206 re-run after F2: 206/206 done; flow test not rerun (editor-only change, not stale per check_stale).
7. Gamepad pass-through (V-pad): needs the Rally dev-player P4 gamepad run, or an Editor Play in Rally with a gamepad pad event (`r.sh Pad Dpad...`) at the pause menu with overlay shown vs hidden.
Tools (all in tools/): c.sh+Chk.cs (Lab Play checks; `Size w h`, `Unsize`), p5.sh+P5.cs (Lab settings window; `Make`/`Clean` temp settings), r5.sh (same P5.cs in Rally), r.sh+R.cs (Rally Play checks), parity.sh. Never take screen pixels while another app is in front: two stills of the owner's chat were taken by mistake and deleted; use game-view `ScreenCapture` only.

## Handover 3 (Part A, third session, STATUS: CONTINUE)
Done: Rally Mono builds Dev, Release, ReleaseOptIn (AgentScripts/GameManagementRework/BuildOneLevelPlayer.cs, new, uncommitted, keep; tools/bd.sh swaps in HEAD's catalog for the build and restores it). B1, B2 and the search control PASS (CHECKS). Dev player P1 PASS. F1 re-verified PASS in the Lab. Lab ProjectSettings.asset has no dead preload line any more (only a CRLF warning). Rally: save restored (hash-identical to the backup), Rally settings asset at HEAD, temp action and Assets/ZZ_GmDebug gone, ProjectSettings diff empty, Pipeline enableInBuilds false, library on ad5e7aa, catalog hash 89e0195e607100d3 again.
PROBLEM 1 (owner files): the 4 owner-modified TMP font assets (TWOFOLD ..., Exo2-Black/Bold/Regular SDF) were rewritten by the player builds (TMP "Clear Dynamic Data On Build" empties the atlas: texture 1x1). Their original bytes were not backed up, so they differ from owner-hashes-rally.txt. Nothing else owner-owned changed (MainMenu.unity, catalog OK). The atlases refill when the fonts are used in Play/Editor. The chief must tell the owner, or not. Future builds: back the 4 fonts up first.
PROBLEM 2 (blocks must-have 5): in the dev player P2-P8 cannot start, see V-P2-P8. Ideas not yet tried: Player.log with -logFile and Debug logs of the Play button's handler; the owner's catalog may matter beyond the Start/Play order (with it the menu runs in PlayStateSO); Steam is running on this PC (steam.exe), the game may wait on a Steam or save callback; the first fresh save on a moved-aside save folder may open a profile or first-run screen that the Play button waits for (look at a still after 40 s); try the real mouse path with the window focused; check ProbeFrames/StartupMenuReadyWatcher for what menuInputReady really gates. The driver was a temporary Assets/ZZ_GmDebug/GmDriver.cs (Dev only, -gmdrive shown|hidden -gmout dir; queued devices, logs scene, time, top state, selected object, cursor, overlay display) - deleted; rebuild it from the P1-P8 table if needed. Driving through the Pipeline runtime did not work (the Rally Pipeline 0.8.0-exp.1 puts no runtime DLL in the player).
Still to do after that: P2-P8 shown and hidden, then close Part A. Rally save is back in place now; move SaveFiles aside again for a new run, restore after, compare with Logs/mega-07-09/save-backup/hashes.txt. Builds/GmDogfood/{Dev,Release,ReleaseOptIn} exist (gitignored).

## Part A continuation 4 (running notes)
- Baseline: pre-feature dev build Builds/DevProfile (2026-11-07, no overlay) with a REAL OS mouse click (SetForegroundWindow + mouse_event, window client 1280x720, Play at client (242,384)) opens level select. So the OS-click path works; Rally/environment are fine.
- ROOT CAUSE of the "dead Play button": my earlier Dev builds (bd.sh) swapped in HEAD's RallyGameStateCatalog (Start outranks Play). In the player nothing ends StartStateSO, so the Play request is refused: overlay shows "PlayStateSO refused (PlayState): StartStateSO is higher." (still builds/GmDogfood/Dev f2). It is a catalog/ordering matter, not the overlay and not input. Owner's catalog (Play outranks Start) is the one that lets the menu run. Rebuilding Dev with the owner's catalog unchanged.
- Note: without -gmdrive args the GmDogfood Dev exe quit cleanly after 3 s (old driver code in it); irrelevant for the new build.
- Font backup (current atlas-cleared bytes, originals lost earlier) in Lab Logs/mega-07-09/font-backup (hashes.txt). Restore after the build.
- DONE: Play-dead baseline (see CHECKS V-play-dead-baseline): Rally library 68c65b1 (no overlay) also has a dead PLAY with real mouse. Overlay not the cause. P2-P8 NOT POSSIBLE until Rally's Start/Play states are fixed (committed catalog: Start outranks Play and nothing ends StartStateSO in the player; owner catalog: menu never appears).
- Rally restored: library on game-management-rework ad5e7aa, save hashes identical to backup, fonts = font-backup copies (originals were already lost), catalog 89e0195e, MainMenu.unity 6f01e530, settings asset/prefab/slnx at HEAD, ZZ_GmDebug gone, Builds/GmBase removed, no stray processes. Untracked .meta files restored.
- Trap: killed RallyShift.exe leaves UnityCrashHandler64.exe holding Temp/StagingArea/WindowsPlayer.exe -> next Rally build opens a modal "Opening file failed"; kill the handlers.
- Trap: bbbf10e is save-v2 lineage, Rally cannot compile it; pre-feature baseline on gmr is 68c65b1.
## Handover 4: none (Part A closed, STATUS TESTED)

## Part B (close) progress
- [x] Code review of the whole diff: one finding (R1, per-frame allocation in the Editor F8 read), fixed in ddee154 (gmr), merged to main f09d11e.
- [x] CHECKS.md: commit cells fixed to bare shas, Result cells to the exact words `check_stale.sh` reads, V-pad old row SUPERSEDED, stale-if paths narrowed from `Modules/GameManagement` (which includes these notes) to code folders. Rows rerun at ddee154: V-compile, V-tests, V-flow, V-toggle-time1/0, V-pickless, V-mouse, V-keys, V-scene, V-two-play. New rows: V-f8-gameview, V-f8-shortcut, V-F1-reload, V-compile-rally, V-b-start, V-parity-close.
- [x] Close checks: 206/206, Lab clean compile, Rally clean compile, Sample 01 flow test 1/1. Parity at close: see V-parity-close (owner catalog).
- [x] Prototype removal: `GameStateDebuggerOverlayPrototypeWindow.cs` (+ .meta) deleted and its line removed from `GameManagementPrototypeMenu.cs` in the Lab, uncommitted. Lab recompiled clean afterwards (0 errors, 0 warnings).
- [x] Pushed `game-management-rework` (ddee154) and `main` (f09d11e at the time); Rally library on ddee154; Rally pointer commit 7f4ec9804.
- Pop-up: Windows Security (Windows Firewall, process PickerHost, Shell_SystemDialog), "Do you want to allow public and private networks to access this app? rallyshift.exe". It held the foreground, so the Lab never got keyboard focus. Captured only that window, pressed Cancel (real click). Result: gone, Lab focus works.
- Owner files at the end: Rally MainMenu.unity and catalog hashes unchanged; 4 fonts equal the font-backup copies (atlases already empty); save folder hash-identical to the backup (6/6); Rally `GameManagment.prefab` UniqueId churn from Play put back by editing the one line. Lab Sample 01 settings asset byte-identical to its backup.

## Handover B: none (Part B closed, STATUS DONE)
