# 08b check report (checker A)

## Passes
1. State: lint 0 errors; Settings EditMode 113/113; Lab compile 0 errors after my fixes.
2. Orchestrator-seen issues: all five looked at (see CHECKS.md, rows orch-*).
3. Stills in Rally at 760 after my fixes: All tab, FOV opened, Master Volume opened.
4. From 08a: Registry fields that drop on save checked (nothing live lost). Row 6b NOT done.

## Found and fixed (commit a4084146, plus the header commit with these notes)
- **Opened Setting hid fields.** It showed only name, description, range/Default, Save Key and rules. A slider's
  Display Min/Max, an audio Setting's mixer groups and navigation step, Motion Blur's thresholds, the FPS counter's
  corner and size, camera inversion defaults and a list's Option Values could no longer be edited. `ValueFoldout`
  now lists every other visible field of the Setting under the Value foldout. Seen in Rally (FOV, Master Volume).
- **Row Default disagreed with the marker** (FOV 64 vs 70). The row used the menu's display number, the opened
  Setting edits the stored one. The row now shows the stored number. Side effect: volume rows show 1 (stored 0..2),
  not the player's 100.
- **Render Scale 1 vs 100**: not a bug; Rally's display range is 0..1.5, the Lab's 10..150. Both now show 1.
- **All-tab numbers restart per Category**: kept (they match the menu), and a small purple Category title now sits
  between groups on the All tab and in search results.
- **Card 1 "No Registry yet?" hint** shows only when there is no Registry.
- **Picker duplicates**: entries on the All tab now say "(into Display)" etc. One entry per type needs a choice (B2).
- **"DisplayConfiguration" header** above the slider's display range renamed "Number the player sees in the menu"
  (`FloatSliderSetting.cs`, a Header attribute only; no saved data changes). Lab compile clean; not seen in Rally.

## Still open
- B1 list fields squashed inside the opened Setting (BUG-LIST.md). Row 4 FAIL until fixed.
- B2 picker: one entry per type, needs a choice.

## Handover for checker B
- Not done by me: 08a row 6b (real-mouse tick box and ≡ drag in Rally, steps in Sessions/08a-settings-page-list/
  OWNER-SUMMARY.md); 6.7 compile at the new commit; a picker still with the new labels; Rally PLAY of adding and
  removing after my changes (code path unchanged, only the item name).
- Rally's library copy is at a4084146 (detached), compiled. Move it to the notes commit for the header rename.
- Rally's Registry has uncommitted diff (old fields dropped plus Play-mode CurrentValues); I left it as I found it.
- Still script: PageStill.cs.txt (Scroll now skips lists). Rally: `unity command run_script --file <copy>
  --entry PageStill.Grab --args '["<out.png>",0]'`; the window sits at x 0 on monitor 1. A white dialog (likely the
  Firewall prompt for Rally's dev build) pokes into the right edge of the grab; I did not touch it.
- Owner's own files: not hashed this session (I changed no Lab or Rally file outside the library).

# Checker B (code review and close)

## Passes
1. Fixed B1 and B2 (a5de5faa); found and fixed B3 (7d6fe6e2). Lab compile clean, Settings EditMode 114/114,
   PlayMode 6/6, lint 0 errors (1 old WARN: BaseSetting has 22 public members).
2. Rally (6.3) at 7d6fe6e2: compile 0 errors; stills of Master Volume's mixer-group list and Screen Mode's Option
   Values at 760 (both full height); picker tree read back (All tab: 5 types, each once; test type gone).
3. 6.7: GmStrangerTest's library copy moved to 7d6fe6e2, 0 errors.
4. Render Scale Default: 1 is right. It is the stored value (1 = full resolution); Rally's menu range is 0..1.5,
   and the row and the marker now agree.
5. Real mouse: blocked. A Windows Firewall prompt ("Windows Security", PickerHost, open since 2026-12-03 17:01) dims
   the whole screen and takes every click. Answering it changes a system security setting, so I left it for the
   owner. 08a row 6b and a real-mouse Add / Remove / Undo run stay OWNER rows (also noted in ticket 09).

## Review (row 10)
| Area | Result |
|---|---|
| Stability: events | Row and button handlers live on elements the page rebuilds; the page's Undo and projectChanged hooks are removed on close. OK |
| Stability: null and missing types | Preset table names a missing script. The list skips a null Setting with no row and no warning: pre-existing from 08a, noted in ticket 09 |
| Undo and dirty | Every edit goes through SerializedObject or Undo (range, Default, Options, preset cells, add, remove, order) |
| Names | Plain and from the glossary (Setting, Category, Default, Save Key, Preset table). Nit: `SettingMoreMenu.EditSavedFile` passes "Saved"/"Wiped" as a mode string; a bool would read better |
| Duplication | Reuses game management's panel look and Core's dropdown; no second copy found |
| Interface depth | Everything is `internal`; `RangeWithDefaultField` has a small face (lowest, highest, default, whole numbers) |
| Tests that pass without the code | None seen; the new picker test failed before the fix |
| Size | Largest files 211 (PresetTableView) and 200 (ValueFoldout) lines; lint clean |

## Not done
- The Rally settings walk and build walk: NEEDS BUILD (runtime changes are renames only; Rally compiles clean).
- Owner items: 08a row 6b, a real-mouse Add / Remove / Undo, the Firewall prompt itself.

## Stills per fix (owner request; Rally Editor at 760 px, taken from inside Unity, each checked by me)
All in `stills/fixes/`. My first set showed the 6.7 project's setup window instead of the page; I minimized it and
took them again.
| File | Fix | What I checked in it |
|---|---|---|
| a1-opened-setting-shows-kind-fields.png | Opened Setting shows its kind's own fields (A) | Master Volume: display range, Target Mixer Groups, Navigation Step all editable |
| a2-row-default-matches-marker.png | Row Default matches the marker (A) | Field Of View row says 70; marker says "Default 70" |
| a3-category-titles-on-all-tab.png | Category titles on mixed lists (A) | All tab: purple Graphics / Display / Audio titles between groups |
| a4-card1-hint-only-without-registry.png | Card 1 hint only without a Registry (A) | Registry set, two green lines, no "No Registry yet?" hint |
| a5-slider-header-plain-words.png | Slider display range header in plain words (A) | Game Brightness: "Number the player sees in the menu" above Display Min / Max |
| b1-list-fields-full-height.png | List fields full height (B1, mine) | Screen Mode: Option Values shows all 3 items and the + / - buttons |
| b2-b3-picker-tree-all-tab.txt | Picker: each type once (B2, mine; replaces A's labels) and no test type (B3, mine) | Text, not a still: 5 types each once, no Test Toggle Setting |

No picker still: the picker is a popup window, and the Windows Firewall prompt's dim layer still sits over the whole
screen (checked again after the stills), so neither a real click nor a scripted open could show it. The text file is the
picker's own item tree, read from Rally.

VERDICT: PASS
