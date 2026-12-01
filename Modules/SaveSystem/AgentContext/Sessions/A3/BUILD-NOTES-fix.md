START-READ: 109k (get_usage self, after the first reads; the system part is about 62k of it)

# A3 fix round (builder, Sonnet high), notes

Built: BUG-1 renames, BUG-2, BUG-3, BUG-4. BUG-5 not touched (out of scope). One commit `A3: fix round: ...` (hash: git log -1).
Not pushed.

## Done per bug
- BUG-1: `SaveFiles.GameProfile` -> `SaveFiles.GameProfileData`; `GameProfile.SlotNumber` -> `ProfileNumber`; `GameProfileList.Get(profileNumber)`; `MonoSaveActions.OpenSlot` -> `OpenGameProfile` (no scene calls it by name, so no old method kept); sample 03 `OpenSlot/DeleteSlot` -> `OpenGameProfile/DeleteGameProfile`. Docs, README, GLOSSARY (term "Slot number" -> "Game profile number"), glossary-data.js, sample READMEs updated.
- BUG-2: `SaveFileReference(string)` is internal; only `To<TFile>()` is public. Test in `PublicApiShapeTests.RemovedMembers_AreGone`.
- BUG-3: new config default `AutoSetUp`. One error when game code saves with no game profile open (`NoGameProfileOpenError`, tests `SaveWithoutGameProfileTests`). Automatic saves (autosave, quit, focus loss, scene unload) stay quiet.
- BUG-4: removed 2 + 4 stray objects from samples 03 and 08 (deletions only). `SavableBridgeAdderTests` now makes its Chest/Lamp objects with `HideFlags.DontSave`, so they can never be written into a scene file.
- Ticket text fixed: `SaveStorage` is 5 methods (A3-api-trim.md).

## Checked
- Compile: clean (Lab, console 0 errors); Settings assembly compiled fresh. TEST.
- Lint: `lint_gm.sh --module SaveSystem --all` 0 errors (SaveSession.cs was 407 lines, so the SaveAll check moved to a new small file).
- EditMode save assembly: 452 of 452 pass (file in the scratchpad: edit-tests3.txt). New tests: OldNamesStillLoadTests (3), SaveWithoutGameProfileTests (5), one line added to RemovedMembers_AreGone.
- LOOK/PLAY: samples 02, 03, 08 opened in the Lab, console empty (0 errors, 0 warnings).

## Not checked
- PlayMode save tests and the sample tests: not run (renames compile; MonoSaveActionsTests.OpenGameProfile_* are PlayMode). Steps: `unity command test run --mode playmode --filter AbstractPixel.SaveSystem.PlayModeTests --filter-type Assembly --async-tests true`.
- Rally (Unity 6.3) compile: not run. Nothing new needs a version guard.
- Row 7 stays OWNER (Save All button).

## Decided without you
- Old saves and assets: `SaveFileDefinition` and `SaveFileReference` map the old class name `SaveFiles+GameProfile` to the new one when read (Lab config asset and any scene keep the old text on disk; not edited). No `[MovedFrom]`: `SaveFiles.GameProfileData` is an empty marker class that Unity never serializes.
- `GameProfileManifest.SlotNumber` (internal, saved JSON key) keeps its name, so saved files do not change. File name on disk is still "GameProfile" (it comes from the config row, not the class).
- Sample class names (`SaveSlotScreen`, folder "Save Slots And Continue") kept: renaming them breaks the scene's script links.
- Tests start with `StartupPolicy.Manual` in `SaveSystemTestKit.CreateConfig`, so they keep opening their own game profiles.
- Error for no open game profile: no Console click target (settings menu path is in the text).

## Surprises
- A new config now opens or creates a game profile at startup by itself (AutoSetUp). The Lab config keeps its saved value.
- `Save<TFile>()` on a game-profile file with none open now writes nothing and raises no "saved" event (before, it said saved).
- `SaveActions.Session` is used by the automatic saves instead of `SaveActions.SaveAll()`.

## Warnings left (rule 6)
UAL0010/UAL0013 (statics need `[NoAutoStaticsCleanup]`) in SaveStartup, GameProfileList, SaveActions: this is BUG-5 (8 files, 6.7-only attribute, needs a Rally 6.3 compile). Not changed.

## Repo state
Library: only SaveSystem files staged by path, plus these notes. Lab untouched. Not pushed. Unrelated edits of other sessions (OWNER-SUMMARY, OWNER-WALK, ORCH-STATE, RUN-LOG) not staged.
- Owner's call (relayed 2026-12-01, "be as specific with naming as possible"): `GameProfile.Number` is `GameProfile.ProfileNumber`, and `GameProfileList.Get(profileNumber)`, `OpenGameProfile(int profileNumber)`. My new helper names are also specific: `NoGameProfileOpenError.LogNoGameProfileOpen(whatWasAsked)` and `LogIfSaveAllHasGameProfileDataButNoneIsOpen`. Saved JSON keys did not change.
