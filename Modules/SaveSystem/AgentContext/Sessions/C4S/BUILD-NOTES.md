# C4S setup notes (combined docs + onboarding stranger)
## Built
- GmStrangerTest (C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest) on new branch `save-docs-stranger` (from owner's `save-system` a828ec6, nothing committed).
- Save setup removed: Assets/SaveSystem, Assets/Settings/SaveSystem (config), preloaded-asset line in ProjectSettings.asset; LevelController.cs, Coin.cs, scenes/RollABall.unity taken from `master` (no [Save], no SavableBridge). Saved files deleted from %USERPROFILE%\AppData\LocalLow\DefaultCompany\GmStrangerTest\SaveFiles (backup: saved-files-backup/).
- Old notes moved to C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest-old-notes (REPORT, SAVE-NOTES, SAVE-CHECKS, FINDINGS-SO-FAR, BUG-LIST, RELEASE-CHECKS, SAMPLES-CHECKS (was untracked), WARNINGS). Stills/samples and Discarded_ShortcutAttempt remain in the project.
- Library clone in GmStrangerTest/LocalPackages/AbstractPixelLibrary moved from 679833ad to a9abbe4e (detached). It had 121 Unity-made .meta/log churn files: listed in library-clone-churn-before.txt, copied to C:\Users\avig7\Desktop\AllUnity\ActiveProjects\GmStrangerTest-lib-churn-backup, then discarded.
- Editor open on RollABall scene, compile 0 errors/0 warnings, Console empty. Save onboarding window open (it opened by itself; no "TurnedOff" flag existed in UserSettings, nothing cleared). I closed the Scene system onboarding window.
- Docs stills: GmStrangerTest/Stills/save-docs/ (164 PNGs, 53 pages, 2x, `<page>-<n>.png` in scroll order). Empty Stills/stranger/ for the stranger's own stills.
- AC/Wayfinder/STRANGER-PROMPT-DOCS.md and READER-PROMPT-DOCS.md written (reports go to this folder).
## Owner state (OWNER-STATE.txt)
git status + file hashes of changed files recorded before any change; ProjectSettings.asset copy in ProjectSettings.asset.owner-copy.
## Restore (row 6, after the fix round)
1. Close the GmStrangerTest Editor. 2. `git checkout save-system` (the branch carries the owner's uncommitted changes: re-check with hashes in OWNER-STATE.txt; ProjectSettings.asset needs the owner copy back). 3. Move notes back from GmStrangerTest-old-notes. 4. Library clone back to 679833ad. 5. Delete Stills/stranger if unwanted.
## Not checked
- Stills 2x were spot-checked on 2 pages (migration, set-up-a-project). Editor needs focus: `focus_unity_project.ps1` before any script call (it went "unreachable" in the background).
## Decided without you
- Stills step = 400px scroll with 80px overlap, max 16 per page.

# Fix round
One docs commit on library main: 7b06d82f (C4S). Tests: SaveSystem filter 515 of 525 pass; the 10 failures are LibrarySamplesReferenceOnlyTheLibraryTests on the SaveSystem sample scenes (they use URP scripts); I changed no sample, not from this round. Docs pages not re-looked at in the window (text-only edits).
## Items (blocked, slowed, top 10)
- D03 BLOCKED (input tool limit): not a docs fault, no fix.
- D01* wizard/Create Config: fixed, 7b06d82f (set-up-a-project.md line 9). Steps 2-5 of the wizard not explained: OWNER-WALK.
- D04* bridge on script-added components: fixed, 7b06d82f (save-data.md: add SavableBridge yourself). Not checked in code.
- D05* AutoSetUp creates Game Profile 1: fixed, 7b06d82f; matches SaveStartup.cs:125-138 (TryGetLastOpened else CreateNew).
- D06* empty ISavable example: fixed with a comment, 7b06d82f (api/SaveFiles.md).
- Stranger docs notes (SaveActions Forget link, `using` lines, ToString format, `Coins` hint): `using` lines added on migration page, 7b06d82f; rest to OWNER-WALK.
- Top 1 (PlayerData tied to saved object): fixed, 7b06d82f (migration.md step 1 example with ISavable<PlayerData>).
- Top 2 (failed step, live file): fixed in api/UpgradeStep.md; matches DataUpgrades.cs:51 message ("isn't saved over") and :73.
- Top 3 ([Save] fields in step list): fixed, migration.md; matches DataVersionAttribute.cs:6.
- Top 4 (backup path): fixed, migration.md, debug.md; matches DataUpgrades.cs:59.
- Top 5 (dataVersion key): fixed, migration.md. Real-file example not added: OWNER-WALK.
- Top 6 (Savable Bridge re-add advice): fixed, save-objects.md.
- Top 7 (config path): fixed, api/SaveSystemConfigSO.md; matches SaveSystemConfigSO.cs:8-10, SaveSystemConfigMessages.cs:7-8.
- Top 8 (built-in rename): fixed, save-files.md; matches SaveFileDefinition.cs:86 (only GameProfile locked).
- Top 9 (ReadText order): fixed, whole-files.md; matches SaveStorage.cs:28.
- Top 10 (PlayerData names differ): not fixed, OWNER-WALK. Also not fixed: Migration "Try it" default lesson.
## Row 6 restore (GmStrangerTest)
Done: stranger work copied to C4S/stranger-work/, then removed; Editor closed; branch save-system (a828ec68); Coin/LevelController/scene/Assets/SaveSystem restored from the branch; old notes back; ProjectSettings.asset from owner copy. Hashes of the 6 changed files and ProjectSettings/Packages file match OWNER-STATE.txt. NOT done: the library clone is still at a9abbe4e (owner state: 679833ad) because going back needs discarding ~81 Unity-made .meta/log changes in it, and that force-checkout was denied. Owner decides.
