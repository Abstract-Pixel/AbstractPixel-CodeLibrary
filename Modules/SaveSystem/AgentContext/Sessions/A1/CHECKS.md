START-READ: not measured (read order: CHECKER, ticket, PIPELINE, BUILD-NOTES, PROGRESS)
Checked commit: 460da81 (+ docs-only 2b7cb82); checker fix 6db9e1a. Suite after fix: EditMode 419/419, PlayMode 34/34, sample tests 13/13.

| Row | Kind | Result | Commit | Evidence | Stale if |
|---|---|---|---|---|---|
| 1 | TEST | PASS | 460da81 | WriteOnceTests.SaveAll_WithOneChangedFile_... (suite green). Real Play: no write happened without a change | Storage/**, SaveSession.cs |
| 2 | TEST | PASS | 460da81 | WriteOnceTests (3). Real Play of sample 01: DebugSaveFiles/GameProfiles/32690a/*.json kept their old time stamp (13:28) after a Play at about 13:45 | same |
| 3 | TEST | PASS | 460da81 | SwapFailureTests (2). Runtime has 1 Thread.Sleep (DiskStorageService.cs:220), reached only with a non-empty delay list; list is empty on Web. Web build itself: NEEDS BUILD | same |
| 4 | TEST | PASS | 460da81 | SaveFileAddressTests (6). grep: TryGetKey, HasUsableScene, AddressOf have no hits | same |
| 5 | TEST | PASS | 6db9e1a | SaveFileFormatTests (5) + SaveFileAccessTests.FromConfig_WithCompactFileFormat_WritesCompactFiles (new, seen failing first). Real Editor files are indented (DebugSaveFiles/.../GameProfile.json). Release build compact: NEEDS BUILD | Serialization/** |
| 6 | PLAY | OWNER | - | Sample 01 Play x2 here: saved health 65 and "Wooden Sword, A1Gem" came back (check/p1-start.png). Real clicks could not be made: runtime simulate_pointer and Windows mouse clicks did not press the sample's IMGUI buttons. Sample 03 not played. Steps on the walk sheet below | - |
| 7 | TEST | PASS (builder numbers) | 24374cd | BUILD-NOTES: 83.43 ms before, 56.12 ms after. Explicit test, I did not re-run it | Storage/** |

Lint (`--since b403885 --module SaveSystem`): 3 old findings for A3 (SaveSystemTests.cs 418 lines, Runtime/Core 18 scripts, Tests/EditMode/Core 18 scripts). Nothing new.
Compile: clean (AbstractPixel.SaveSystem.dll newer than sources, console 0 errors).
asmdef diff b403885..HEAD: none. New `using` of other module namespaces: none seen.

## Walk sheet (OWNER, row 6)
1. Open sample "Save A Field", press Play. Health should read 65 and the backpack "Wooden Sword, A1Gem" (left by the builder's run).
2. Click "Take 10 damage", click "Find an item", click "Save", press Stop, press Play: health 55 and the new item are back.
3. Open "Save Slots And Continue", Play, make a slot, save, Stop, Play, Continue: the slot is back.
4. Look in DebugSaveFiles/: files are indented. Save again with no change: file times do not move.
