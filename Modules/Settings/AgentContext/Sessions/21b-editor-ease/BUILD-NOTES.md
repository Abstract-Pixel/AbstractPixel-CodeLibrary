# 21b build notes (part 1 of several)

Built
- Preset table: a set cell has a small "−" on its right edge; it removes that tier's value (Undo, asset saved through
  the table's Save) and the cell goes back to "+". Tooltip: "Remove this value: the preset leaves this Setting as it is."
  The row "×" now uses the same PresetTableRows.RemoveMapping helper.
- Option lists: new Core attribute [ListItemName("<names field>")] + ListItemLabel + IMGUI drawer. Put on
  OptionsSetting.OptionValues, so every list Setting (Shadow, Lighting, Terrain, Texture, AA…) labels items
  "[1] Low". No data change. Preset tiers already show their TierName (Unity uses the first string field).

Commits: 0c0e93e9, 9024206f (library main, not pushed).

Checked
- Item 1: TEST PresetCellClearTests 2/2; LOOK stills/preset-a.png (minus shows in every set cell).
- Item 5: TEST ListItemLabelTests 9/9; LOOK stills/names-a.png (Shadow Quality: [1] Low, [2] Medium, [3] High).
- Compile clean in the Lab Editor (Unity 7); lint 0 errors.

Not checked
- UNVERIFIED: clicking "−" with a real mouse and the after-clear still (no real-mouse pass this session).
- UNVERIFIED: 6.3 compile in Rally (no new API used; plain IMGUI/UITK).
- Items 2, 3, 4, 6–10 and round-3 D03, D06, D08: not started (see PROGRESS.md Handover).

Surprises
- [ListItemName] on OptionValues means a custom drawer for an option's own data type would no longer be used for
  list items (none exists today).

Decided without you
- Item 5 drawer is IMGUI-only (inside UITK it shows in an IMGUI container): the safe way to reuse Unity's own
  item drawing without the PropertyField-in-drawer loop.

Repo state: library main at 9024206f; my paths all committed. Other changes in the tree are not mine.
