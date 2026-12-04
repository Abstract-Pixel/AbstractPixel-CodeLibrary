# 08b builder batch 1 progress
Start commit: b76ea9b0. Start size 105k (above START_MAX 80k: system tools 21k, MCP tools 17k, skills list 8k loaded before any read).
- [x] 1 Opened Setting full width, joined to row (LOOK) ctx 195k
- [x] 2 Five boxed foldouts (LOOK) ctx 195k
- [x] 3 Range control (TEST + PLAY in Rally, drag sent through UI Toolkit events) ctx 216k
- [x] 4 Value foldout per kind (LOOK) ctx 195k
- [x] 5 Saving foldout Save Key hint + warning (TEST) ctx 195k
Rows 6-10: next builder.

# 08b builder batch 2 progress
Start commit: 5fdfd8ef. Start size 105k (same fixed tool and skill load as batch 1).
- [x] 6 `+` picker: only missing types, searchable, open Category (TEST pass; PLAY/still not taken) ctx 150k
- [x] 7 Preset table (TEST pass on its rules; PLAY in Rally not done) ctx 170k
- [x] 8 Debug actions in the ⋯ menu, drawer deleted (built; still not taken) ctx 170k
- [x] 9 Polymorphic drawer untouched (nothing to run beyond Settings tests) ctx 170k
- [ ] 10 Code quality: lint 0 errors; checker B's table
- [x] 11 Add Setting above the list + separator, Remove asks first, Undo (TEST pass on Undo; stills not taken) ctx 170k
- [ ] 12 Owner stills and clip: NOT taken (see Handover)
- [ ] Batch 1 leftovers: real-mouse drag, Unity 6.7 compile: NOT done

## Handover (stopped at ctx 215k, WRAP_AT 250k)
Done and committed: 88b9808c (rows 6, 7, 8, 11 code + tests). Settings EditMode 113/113, Lab compile clean, lint 0 errors.
Next, in this order:
1. Stills. Still script: PageStill.cs.txt in this folder (`unity command script run --file <copy> --entry PageStill.Open|Show|Scroll|Grab`).
   Blocker found: the Lab's Project Settings window sits at screen (0,26) on monitor 1 and `position` does not move it;
   Rally's Editor (Project Settings open) and a Windows Firewall prompt for Rally's SettingsDogfood build (another
   session's) sit on top, so ReadScreenPixel grabs Rally. Lab main window is on monitor 2 (x 1913). Fix: close Rally's
   Project Settings window or dock the Lab's Project Settings into the Lab main window, then Grab with offset 1913.
   I did not touch the Firewall prompt (the input tool forbids Windows Security windows).
2. Stills 760: card 2 top (Add Setting + separator), opened Graphics Preset (Preset table), the ⋯ menu.
3. Rally PLAY: add one Setting, remove it (dialog), Ctrl+Z; Preset table: edit one cell, Play, pick that tier, value applies.
4. Owner clip (480p, < 2 MB) of add then remove, after the stills look right.
5. Batch 1 leftovers: real-mouse FOV drag (os_input.ps1), Unity 6.7 compile in GmStrangerTest.
Uncommitted: this notes folder only (committed with the notes commit).

# 08b builder part 3 progress
Start commit: 5e9e2d15. Start size 111k (fixed tool/skill load ~60k plus notes reads).
- [x] Stills 760 in Rally: card2-top, opened-preset, opened-setting, more-menu ctx 150k
- [x] 7 PLAY Rally: Preset cell edited with real keys, Play, Low tier gives Render Scale 0.6 (found + fixed thin cells) ctx 170k
- [x] 6/11 PLAY Rally: Add Setting (found + fixed: picker added nothing), Remove dialog, Ctrl+Z ctx 190k
- [x] 12 Clip videos/add-remove-setting.mp4 (68 KB, 480p) ctx 190k
- [x] 3 PLAY Rally real-mouse FOV drag + Ctrl+Z; 6.7 compile clean in GmStrangerTest ctx 211k
- [x] 9 untouched; 10 lint 0 errors, Settings EditMode 113/113 (review is checker B's)
