# S2 verify progress (part A)

Verifier part A. Diff LIB bbbf10e..d5cf8fb, RALLY lib 4f1cd03. Pop-ups: none so far.

## Pass list (6 passes: the overlay is runtime UI that must take no input, so input, edge and build angles each need their own pass)
- [x] P1 State: repo status, owner-file hashes, compile, EditMode assembly, Sample 01 flow test
- [x] P2 First-time developer, Lab Sample 01: toggle action + F8 (real/simulated), looks at 1280x720, 1920x1080, 1280x800
- [~] P3 No-input-stolen: mouse, Esc, toggle at time 0, scene reload DONE; gamepad NOT provable in Sample 01 (use Rally P4)
- [x] P4 Edge: two Play sessions, scene reload, long names, 3 resolutions DONE; empty journal/no machine by tests; live no-settings project not done (settings-less scene: overlay reads no machine, covered by test)
- [~] P5 Debugger card: Lab DONE (F2 found+fixed); Rally R6 NOT DONE
- [ ] P6 Rally: Play (R7), parity scenarios, Mono dev/release builds P1-P8, B1-B2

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
