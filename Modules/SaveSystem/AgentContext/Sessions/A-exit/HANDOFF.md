# Mega A handoff (save back end: A1 to A4 and exit check)
## Result
Mega A is closed. Exit rows AX1 to AX6 all PASS. Library main c615a790 is the verified state after the one fix. Save EditMode 469/469 after the fix. PlayMode 34/34 and samples 13/13 were run before the fix (bcec9462). Lint 0 on 257 files.
## What you can do now
- Save a field with `[Save]` and `SaveActions.SaveAll()`. The README Quick start is 8 lines.
- Each changed file is written once. A save with nothing changed writes nothing.
- The save config has "Save file format": Auto, Always readable, Always compact.
- The save config lives in Preloaded Assets (`Assets/Settings/SaveSystem/SaveSystemConfig.asset`), not Resources.
- Old files load. A class marked `[DataVersion(n)]` with an `UpgradeStep` upgrades on load, and the original is copied to `Backups/` first.
- Preferences > Abstract Pixel > Save System has two Hierarchy label switches.
## Surprises
- Auto writes indented files in a development player. Compact only in release builds or with Always compact. The exit row said "compact"; the product follows the A1 rule.
- A failed data upgrade step resets only that one object. The rest of the file loads. Owner confirmed.
- Data upgrade backups are named `Backups/before-<Class>-v1-to-v2/`. Library format upgrades use `before-v<old>-to-v<new>/`.
- A file from a newer build loads, but saving it is refused for that session.
- SaveAll no longer fires OnSaveCompleted for a file with nothing new to save.
- Play and test runs re-save the sample 01 and 03 scenes. Each time the churn was reverted.
## Verification
- Exit rows (final): AX1 PASS, AX2 PASS, AX3 PASS (code drove the buttons), AX4 PASS (dev player, CoreCLR, scratch scene), AX5 PASS, AX6 PASS (after fix c615a790).
- Counts across the exit check: PASS 6, UNVERIFIED 0, NEEDS BUILD 0, OWNER 3 (stage rows A1 row 6, A2 row 7, A3 row 7).
- Verified commit: library c615a790. AX1 PlayMode and sample runs were on bcec9462, not rerun after the fix.
## What changed
- Code (library, SaveSystem): one write path with one address module (A1); migration chain, `UpgradeStep`, backups (A2); smaller API, error messages that name the file and the fix (A3); config through Preloaded Assets and Hierarchy label switches (A4).
- Shared file, one fix: `SceneManagement/Editor/Settings/SceneSystemSettingsAssets.cs` got `[NoAutoStaticsCleanup]` behind `UNITY_6000_7_OR_NEWER` (3 lines).
- Public renames: `SaveFiles.GameProfile` to `GameProfileData`; "slot" to "game profile"; `GameProfile.Number` to `ProfileNumber`. No file on disk was renamed. Saved JSON keys are unchanged.
- Developer effect: the `SaveFileReference` string constructor is internal. Use `To<TFile>()`.
- Lab: the config moved to `Assets/Settings/SaveSystem` with the same GUID.
## Repo and editor state
- Lab: branch `learn`, HEAD fa26695 (points the library at bcec9462). The library pointer change to c615a790 is uncommitted (` M LocalPackages/AbstractPixelLibrary`).
- Library: branch `main`, HEAD c615a790. A push of c615a790 is not recorded.
- Lab uncommitted, the owner's own, left alone: `Assets/GameManagementUIPrototype/` (deletions), `Assets/GameManagement/` (+ .meta), `Assets/Settings/DefaultVolumeProfile.asset`, and four files in `ProjectSettings/`.
- Library uncommitted, someone else's, left alone: `Modules/GameManagement/AgentContext/Tools/TRAPS.md`.
## Decided without you
- Exit BUG-1 (statics warning in SceneSystemSettingsAssets.cs): orchestrator fixed it, 3 lines, inside SMALL_BUG.
- A2 failed data step resets one object, not the file. Owner confirmed.
- A3 novice renames and the Auto Set Up default for new configs. Owner confirmed "profile" and the renames.
- A4: the builder removed the Create Config menu; the checker restored it.
- Wait-at-70% was lifted for mega A only (owner). Mega B goes back to the 70% rule.
## Not done / not verified
- OWNER, real mouse (A1 walk 1-4): sample "Save A Field": Take 10 damage, Find an item, Save; Stop, Play; health 55 and the new item return. Then "Save Slots And Continue": make a slot, save, Stop, Play, Continue.
- OWNER (A2 row 7, optional): sample 01, Take 10 damage, Save, Reload scene; value returns.
- OWNER (A3 row 7): sample 02 "Buttons With No Code", Save All with the mouse, stop, replay; crate, lamp, coin keep state.
- AX4 release build: never launched (by rule). Steps: a release build later, then check the save file is compact.
- AX2 Unity 6.7 compile: run before fix c615a790, not rerun after. Run it again in mega B.
- Unity 7 warning count before mega A: not measured.
- Warnings left on purpose: UAC1001/UAC1015 on JSON save data classes (a fix could change saved data); CS0618 in SavableBridgeSceneBuildGuard.cs, SamplesBuildGuard.cs, and two sample test files.
- Scene module's other editor files still warn (not touched by mega A): follow-up.
## Traps found
- A "Scene(s) Have Been Modified" dialog blocks test runs. Press Don't Save unless the task changed the scene.
- An empty Hierarchy window made 3 tests fail. Reopening it fixed them.
- Samples cannot go into a build (SamplesBuildGuard). Use a scratch scene for build checks, then delete it.
- Auto format is indented in dev builds, so test compact output with Always compact.
- A build rewrites ProjectSettings.asset. Check it after any build.
## Next session
- Next ticket per TICKETS.md: mega B (B1 Rally on v2 calls, B2 converter, B3 dev build, B4 merge rework branches). All are approved "no".
- The owner must say go on BRIEF.md before B1 starts.
- Before any Rally Play or player run: back up `%USERPROFILE%\AppData\LocalLow\Abstract Pixel Studios\RallyShift\SaveFiles` with hashes. Never overwrite a backup. Compare after. Recipe: `RALLY-DOGFOOD.md`.
- Mega B: wait for the 5-hour reset at 70%. Never change child session effort or model.
- Do first: get the owner's go. The Lab pointer is already committed (library 6ad44d93).
- Do not redo: A1 to A4 checks have passed. Rerun only if code changes.
