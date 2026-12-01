# Owner walk sheet: save system hardening run

Things only you can check, collected stage by stage. Each one says what to do and what you should see.

## A1: write each changed file once (sample 01 and sample 03, real clicks)
Why it's here: no agent could press the samples' on-screen (IMGUI) buttons. Neither the Pipeline pointer command nor
real Windows mouse clicks reached them. Sample 01 was played twice by calling its methods, and the values came back.
1. Open sample "Save A Field", press Play. Health reads 65, backpack "Wooden Sword, A1Gem" (left by an agent's run).
2. Click "Take 10 damage", "Find an item", "Save". Stop, Play: health 55 and the new item are back.
3. Open "Save Slots And Continue", Play, make a slot, save. Stop, Play, Continue: the slot is back.
4. In `DebugSaveFiles/` the files are indented. Save again with no change: the file times do not move.

## A2 (upgrade chain)
1. DONE (owner, 2026-12-01: most stable and easy): a failed data upgrade step resets only that one saved object; the rest of the file loads.
2. DONE (decided with item 1): data-upgrade backups go in `Backups/before-<Class>-v1-to-v2/`; library format upgrades keep `before-v<old>-to-v<new>/`.
3. PLAY (optional, real clicks): open sample 01 "Save A Field", press Take 10 damage, Save, then Reload scene; the value must come back. The builder only drove this by code.

## A3 (API cleanup)
1. PLAY: in sample 02 "Buttons With No Code", press Save All with the mouse in Play mode, then stop and replay; the crate, lamp and coin keep their state.
2. DONE (owner, 2026-12-01: "profile" over "slot"): the novice-read renames (SaveFiles.GameProfile -> GameProfileData, slot -> game profile) and the Auto Set Up default for new configs.
3. DONE: the Unity 7 statics warnings were fixed in the A4 fix round (61 to 0). Left on purpose: warnings on JSON save data classes (a fix could change saved data) and one obsolete Unity interface in SavableBridgeSceneBuildGuard.cs.
