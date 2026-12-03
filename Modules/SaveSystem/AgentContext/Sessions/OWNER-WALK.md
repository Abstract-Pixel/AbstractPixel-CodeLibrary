# Owner walk: mega C (docs, settings page, onboarding)

Everything below is built and pushed on library main. These are the things only you can judge, or that no agent
could prove with real input. Each one takes a minute or two.

## 1. Save docs look (Tools > External Project Tools > Save System > Documentation)
1. **Header tint.** Open any guide page. The title bar should be only lightly tinted green, like Unity's own bars. A checker measured it: page (45,45,45), title bar (49,62,64). Is it gentle enough?
2. **Side panels.** At about 1300 px wide, the left panel and the right "On this page" panel should both be darker than the middle.
3. **History line.** Hover the history trail: no resize cursor. Hover the thin line to its left: it turns white. Drag it, close the window, reopen: the width stays. A checker did this with Editor events, not your real mouse.
4. **Try-it.** On "Save data", the lesson tabs and the Good way / Common mistake tabs are each one joined row. Each lesson shows its code, and the JSON is colored.
5. **Animations.** There are 7 step-throughs now: what happens when you press Save, load order, startup, switching profiles, autosave, forget, and upgrade on load. Plus one on the Scenes docs (a scene change). Step through two or three. Do they teach clearly?
6. **Temp file folder.** The press-Save animation shows `progress.json.tmp` in the **same** folder as the save, not a separate temp folder. That is what the real code does (`DiskStorageService.cs` line 79). If you want a separate folder, that would be a code change, not a docs change.
7. **Upgrading page.** Open "Migration: keep old saves". It now starts with *why* (old files keep old names; Unity can't guess a rename), then numbered steps with old and new JSON. Is it clear now?
8. **Samples.** Open the new Samples section. There are 8 pages, each with "Find it in" and a Select button that highlights the object in the Hierarchy.

## 2. Things no agent could test with real input
1. **Console link.** Play a sample and cause a save warning (for example, open a game profile that doesn't exist). Under the warning in the Console, click "Open the fix in the docs". The right Problems entry should open.
2. **Word cards.** Hover a glossary word on a guide page. A card with the word and its meaning should appear.
3. **Onboarding auto-open.** In a fresh project the save onboarding should open once by itself on first import. This was tested by rule, not in a real fresh project. The stranger run below tried it in GmStrangerTest.

## 3. Guide images still at normal size (sharp import, but not retaken at 2x)
These need a staged scene to retake, so I skipped them to save usage: the Hierarchy badge, the Savable Bridge inspector, 6 Scenes images (scene setup, override from set, override on, spawn point, relocatable, relocation label) and the Game Management state inspector. They import sharp now, but they are not 2x. All other guide images are retaken at 2x.

## 4. Settings page and onboarding
1. **Project Settings > Abstract Pixel > Save System.** Check the look against the approved prototype stills, at narrow and wide widths.
2. **Tools > External Project Tools > Save System > Set Up Save System.** Five steps, with a ticking steps list on the left and a live preview. Step 2 adds your own save file type.
3. **Game Management setup window.** It now runs on the shared onboarding framework. It should look and work exactly as before.
4. The settings page and onboarding had **no separate checker** (weekly budget). The stranger run exercised them.

## 5. Not done in mega C (next week)
- A full checker pass on the settings page and onboarding.
- The deferred guide images above.

---

# Earlier owner walk (mega A, kept)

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

## 6. From the stranger and reader (not fixed)
- Save wizard steps 2-5 are not explained in the docs; no keyboard/CLI way to advance (stranger D01).
- Home page almost empty; one line on upgrades. Quick start repeats itself ("Three steps" and "Your first saved value").
- Reader top 10 #10: three different "PlayerData" classes on Migration, DataVersionAttribute and UpgradeStep pages; use one worked class.
- Migration "Try it" opens on [Save] field, which upgrades nothing.
- Real GameProfile file example with a dataVersion key; `Forget` link on SaveActions; Newtonsoft `using` and ToString format on UpgradeStep and DataVersion samples.
- Problems page: messages without the [SaveSystem] prefix, internal names (SavePathGenerator, SaveJson), "No such save file" entry missing, "which step is first" unclear.
- Debug page says no button changes data, then lists Delete All Save Files.
- Test tool cannot press uGUI/IMGUI (D03): the stranger never ran save/load/versions. A stranger rerun needs a working input path.

