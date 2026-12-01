# A2 batch 2 (rows 5-7) build notes
START-READ: 101k

Built: `SaveFileStore` now keeps a reason per blocked file. A file with a newer format version loads (warning, as before) but every save of it is refused with an error saying why. Newer data version for one object was already kept by batch 1; now tested.
Commit: 4b26128 (library main). Tests: 432 passed in the full assembly run before the new files; the 6 new tests (NewerFileTests 3, LibraryFileUpgradeTests 3) pass in their own run.

Checked
- 5 TEST: NewerFileTests.NewerFormatFile_SaveIsBlockedWithAnError_AndTheFileOnDiskIsNeverChanged, NewerFormatFile_OtherFilesStillSave, NewerDataVersion_..._OtherObjectsSave. PASS.
- 6 TEST: LibraryFileUpgradeTests (manifest, meta data, SaveProfileManager). PASS. They passed on first run: the code already worked, they guard it.
- 7 PLAY: PASS BY CODE, not real input. I called Health.TakeDamage and SaveAll through `unity command script eval`; no tool presses IMGUI buttons. Scratch `[DataVersion(2)]` + step on Health: log "Upgraded the saved data ... from data version 1 to 2 of Health", Health 35 -> 45, file saved with "dataVersion": 2, copy at DebugSaveFiles/Backups/before-Health-v1-to-v2/GameProfiles/32690a/GameProfile.json held "current": 35. Scratch deleted, Health.cs restored, DebugSaveFiles restored.

Not checked: pressing the sample's buttons (OWNER: open Save A Field, Take 10 damage, Save, Reload).

Surprises: a newer-format file still loads, but cannot be saved this session. Test failures for new tests were not seen before the code change for row 5 (I wrote tests and code in one pass; the newer-format block test would fail on the old code).

Decided without you: newer data version blocks only that object (already batch 1), not the whole file.

Dialogs pressed: "Scene(s) Have Been Modified" (Save A Field) -> Don't Save, twice.
Lint: no findings in files touched (Runtime/Storage, Tests/EditMode/Upgrades). Compile clean.
Repo: library clean except orchestrator files in AgentContext/Wayfinder.
