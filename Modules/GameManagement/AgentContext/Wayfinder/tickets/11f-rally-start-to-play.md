# 11f Rally in a dev player: Start leaves, Play enters

> **2026-11-30: folded into mega ticket 13.** This file is a detail source only. Read only the parts that ticket names; its trims win over this file.

Type: implement      Blocked by: 11e
Risk: big (touches a second project, builds, the owner's files)
Models: builder claude-sonnet-5-5 medium · checker claude-sonnet-5-5 high · hand-off claude-haiku-5-5 high (defaults)
Budgets (tokens): builder 290000 ≤ BUILDER_CAP · checker 350000 ≤ CHECKER_CAP (2 sessions) · orchestrator 80000 ≤ ORCHESTRATOR_CAP · fix reserve FIX_RESERVE
Estimate basis: planner guess, no history. The heaviest ticket: a Mono dev player build, root-cause work, and eight flows by real input.

## Read first

- `../../PIPELINE.md`, `../../DECISIONS.md` ("Rally's Start and Play order"), `../../FLOWS.md` row 7,
  `../../Sessions/11a-code-read/FAILURE-SCENARIOS.md` (F01), `../../Sessions/11b-fixes-and-random-tests/HANDOFF.md`.
- `../mega-07-09/RALLY-DOGFOOD.md` (dev player build, safety, save backup, the P1 to P8 flows). Still in force.
- `../../Sessions/08-debugger-overlay-build/HANDOFF.md` "Not done" and `../../Sessions/09-debugger-window-build/HANDOFF.md`.

## The problem, in plain words

Rally's committed catalog ranks Start above Play, which is the old priority order. Start leaves when the active scene
changes, and the old system asked for Play again one frame later. In a Rally player today nothing asks again, so Play is
refused ("PlayStateSO refused (PlayState): StartStateSO is higher."). The owner's reorder (Play above Start) hid that and
left the menu without input. The owner's rule: make Rally work the way it worked before, in whatever way avoids the
conflict, and make it work that way for most projects.

## Must-haves

1. **Reproduce** the refusal in a Mono dev player built from the committed catalog (the recipe is in RALLY-DOGFOOD.md:
   `BuildOneLevelPlayer.cs`, Mono backend, restore IL2CPP in a `finally`, the Pipeline runtime on for the dev build only).
   Save a byte-for-byte copy of the owner's uncommitted `RallyGameStateCatalog.asset` first, with its hash.
2. **Root cause** in `FAILURE-SCENARIOS.md` row F01 and ticket 11b's hand-off. Check where Rally's Play request is
   made and when, against when Start leaves.
3. **Fix where the cause is.** If ticket 11b fixed it in the module, prove it in the player. If it is Rally's setup,
   change Rally data the least possible (for example a Next State Requester from Start to Play, or a Play request that
   runs after the scene change), restore the committed catalog order if that is what works, commit only Rally's own
   assets on Rally's branch, never the four font assets, and list every Rally file you touched. Never copy library files
   into Rally.
4. **Flows P1 to P8** from RALLY-DOGFOOD.md in the dev player, with real queued keyboard and gamepad events, with the
   debugger overlay shown and then hidden. P4 (Pause, Settings, Back, Resume) runs once by keyboard and once by gamepad.
   Also the gamepad Submit comparison with the overlay shown against hidden.
5. **Editor checks R1 to R8** from RALLY-DOGFOOD.md on the commit Rally is left on, including R8 (the debugger window with
   a real Rally journal, click to a Rally state and a requester).
6. **The watchdog stays silent** in every normal Rally flow, including the loading screens. A warning during normal play
   is a bug (long async loads with no scene event are the risk: report any).
7. Player log: no exceptions or new errors. Allocation by the overlay while shown is not worse than hidden.
8. Safety, as the recipe says: close the player after every run; Steam closed; never `-allowSteamWrites`; back up the real
   save to the scratchpad and to `Logs\` with hashes, restore, compare; back up the four font assets before any build and
   restore them; never launch a release build. Afterwards backend is IL2CPP, `enableInBuilds` off, `git diff` of
   `ProjectSettings/` empty.

## Done and verified

- A player log excerpt and stills from inside the player (`ScreenCapture`), each read. Every flow PASSES. The refusal
  from the problem statement does not appear.
- The owner's uncommitted files: the four fonts and the submodule pointer are unchanged (hashes). The catalog is either
  unchanged or replaced by the committed order, with the saved copy named in the hand-off.
- Rally's library clone is on the tested commit, its DLL newer than the source, and the feature was opened the way a user
  would.

## Stale if

Modules/GameManagement/Runtime Modules/GameManagement/Editor Modules/GameManagement/Samples

## From ticket 08 (S2)

- Rally dev player flows P2 to P8, the gamepad Submit comparison and the parity scenarios with the owner's own catalog could
  not run unattended. HEAD's catalog passed parity 9/9 at `ad5e7aa`.
- Release build start was checked only by simulation. Never run the real Release exe.
- Four owner font assets in Rally lost their atlases to earlier player builds (S2 handoff, Traps found): back them up, and
  tell the owner in the hand-off if they changed again.

## From ticket 09 (S3)

- Rally Play with the window (R8: real journal, click to a Rally state and requester) and the parity scenarios after S3's
  runtime changes could not run for the same reason. Run R8 here and parity in ticket 11g.

## From ticket 10 (watchdog)

- Rally Play with the watchdog on: not run. Rally's catalog has Start outranking Play (owner's uncommitted file). Check
  that Rally's Pause, Resume, Settings, Back and Play again give no `[Game management]` warning, and that a real Rally
  level scene reload gives none either.

## From ticket 11a (code read)

- UNVERIFIED b10: Rally scene order for F01 (does a level's Play request fire before the active scene change). Needs a
  Rally run here. Data read in 11a: levels 5 to 13 have no `SceneStartRequester` (F30), so check levels 2 to 4 and 5 to 13
  separately.

## From ticket 11b-A (stage A)

- UNVERIFIED c5: F30 in Rally. Set `fireOnEverySceneChange: 1` on Rally's `SceneStartRequester` that requests Play (state
  guid `1b00d8c8287fcd648b3602824dd362b8`) in `Assets/[1]Project/ProjectServices/GameManagment/GameManagment.prefab`, or tick
  "Fire On Every Scene Change" on that component, then commit the prefab. Rally's Editor rewrites the value to 0 when it saves
  the prefab, so check it after every save. Then run Rally levels 5 to 13 in Play and confirm Play is entered.
- Before moving Rally's library clone again: take a byte copy of `TWOFOLD uncomplete DeSigN SDF.asset`, `Exo2-Bold SDF.asset`
  and `Exo2-Regular SDF.asset`. Unity rewrote them on 11b-A's clone move (CHECKS c13 FAIL, no copy existed, cannot be restored).
