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
