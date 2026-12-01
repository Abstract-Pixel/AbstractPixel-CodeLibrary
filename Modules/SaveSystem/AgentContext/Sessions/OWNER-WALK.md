# Owner walk sheet: save system hardening run

Things only you can check, collected stage by stage. Each one says what to do and what you should see.

## A1: write each changed file once (sample 01 and sample 03, real clicks)
Why it's here: no agent could press the samples' on-screen (IMGUI) buttons. Neither the Pipeline pointer command nor
real Windows mouse clicks reached them. Sample 01 was played twice by calling its methods, and the values came back.
1. Open sample "Save A Field", press Play. Health reads 65, backpack "Wooden Sword, A1Gem" (left by an agent's run).
2. Click "Take 10 damage", "Find an item", "Save". Stop, Play: health 55 and the new item are back.
3. Open "Save Slots And Continue", Play, make a slot, save. Stop, Play, Continue: the slot is back.
4. In `DebugSaveFiles/` the files are indented. Save again with no change: the file times do not move.
