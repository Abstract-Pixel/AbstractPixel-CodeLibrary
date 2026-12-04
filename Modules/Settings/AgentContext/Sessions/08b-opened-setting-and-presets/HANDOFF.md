# 08b handoff: The opened Setting, Add Setting and the Preset table

## Result
Ticket 08b is done. Map row 08b says done; checker B gave VERDICT PASS (CHECK-REPORT.md); close commit 91ee68cf.
In Project Settings > Abstract Pixel > Settings, a row's arrow opens its Setting under the row: boxed foldouts, a
range control with a violet Default marker, a Saving box, Reset to Default, Copy (greyed) and Open the script. The
`+` Add Setting button lists only missing Setting types, and Remove asks first. Graphics Preset opens a Preset table
(rows = Settings, columns = tiers). The debug actions sit in each row's ⋯ menu. Three owner items and one Rally build
walk are still open (see "Not done / not verified"). Tickets 07c and 09 are unblocked.

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Reset to Default replaces the whole Setting with a fresh copy from its script. Only its in-game tick is kept. Undo works.
- The Save Key cannot be renamed on the page. The box shows a warning and the exact rename steps (Save Key is the class name).
- Dragging the FOV marker gives decimals ("Default 88.429"). There is no Step field, so nothing rounds to a step.
- Slider defaults for volume and Render Scale show the stored 0..2 or 1, not the player's 100 %. Carried to ticket 07c.
- On the All tab each Setting type is listed once and opens to its five Categories. Search entries say "into Display"
  and similar. Nobody asked for this layout; it was the choice for B2.
- Removing the last Setting in a Category keeps the empty Category group.
- Test Setting classes (assemblies ending in ".Tests") never appear in the picker.
- A Preset table cell for a list Setting stores the option's place number (IntValue), as the game already reads it.
- Public names shortened for lint: ApplySettingLogicInstantly -> ApplyLogicInstantly; Save / Load / RemoveFromDataTransferObject
  -> SaveToSaveData / LoadFromSaveData / RemoveFromSaveData. Grep at build time found no Rally or GmStrangerTest use.
- The Lab's LabSettingsRegistry.asset was rewritten by a still script's SaveAssets (old fields dropped, long lines
  unwrapped). Values are the same. It is the owner's uncommitted file.
- From 08a, still true: saving Rally's Registry from the page drops old fields (IsActive, isDefaultValuesPreGenerated,
  editorDebugToolbar). Checked: no live value lost.

## Verification
- Verdict: PASS (checker B, CHECK-REPORT.md). Verified code commit: 7d6fe6e2 (last code change). Later commits 91ee68cf
  (close notes) and 3964dafc (stills) changed no code. Checker A ran at a4084146 and 86b4f034 before that.
- Counts (CHECKS.md): PASS 17, FIXED 4, NOT A BUG 1 (orchestrator-seen rows), UNVERIFIED 0, NEEDS BUILD 1, OWNER 2.
  The OWNER count is row 12 (clip and stills, owner to look) and 08a row 6b, carried from 08a.
- Tests: Settings EditMode 114/114 and PlayMode 6/6 (checker B). Lint: 0 errors, one old WARN (BaseSetting has 22
  public members).
- Compile: Lab (Unity 7) 0 errors. Rally (6.3) 0 errors at 7d6fe6e2. GmStrangerTest (6.7) 0 errors at 7d6fe6e2.
- Bugs: checker A found hidden fields, the Default mismatch, the Category numbers, the card 1 hint (fixed a4084146).
  B1 list fields squashed (fixed a5de5faa), B2 picker duplicates (fixed a5de5faa), B3 test type in the picker (fixed
  7d6fe6e2). No open bug.
- Real-mouse checks: the FOV marker drag and Ctrl+Z passed with the real mouse (rally-fov-realmouse-760.png). Add,
  Remove and Undo were checked with Unity's keys and clicks in Rally, not with the owner's real mouse. Not a pass for that.

## What changed
- Code, in `Modules/Settings/Editor/SettingsPage/`: `Opened/` (ValueFoldout, RangeWithDefault field, SavingText, the
  Preset table with PresetTableView and PresetCellField); `List/Add/` (AddSettingPicker, AddSettingItem,
  AddSettingChoices); `List/Row/SettingMoreMenu`; `SettingsListEdit` (add and remove with Undo). The page loads
  game management's `StateInspector.uss` by path. `SettingDebugToolbarDrawer` and `SettingDebugToolbarAttribute` deleted.
- Core/Editor: not changed (the polymorphic drawer is untouched; checker A row 9).
- Library commits, in order: fec5e49f (batch 1 code), 88b9808c (batch 2 code), 86b4f034 (part 3 fixes), a4084146 (checker A),
  a5de5faa (checker B fixes), 7d6fe6e2 (B3), 91ee68cf (close), 3964dafc (stills). The debug drawer deletion landed in
  481b7087, another session's commit (see Traps).
- Developer effect: every edit goes through SerializedObject or Undo and marks the asset dirty. Add, Remove and the
  row order use Undo. Preset cells write the Registry's values. Setting ⋯ menu: Apply now, Save to the settings file,
  Set current value to Default, Wipe its saved value, Remove Setting.
- Tests added: AddSettingTests (7), PresetTableRowsTests (4), RangeWithDefaultTests (9), SavingTextTests (5). Some old test
  names shortened to meet lint (ResolutionSaveTests, SaveKeyTests, SettingsChangePathTests, ShippedSaveTests).

## Repo and editor state
- Library (`LocalPackages/AbstractPixelLibrary`): branch main, HEAD fd5d283c (another session's 07c note), in sync with
  origin/main at fetch. All 08b commits are pushed. About 596 entries are uncommitted, none from 08b: other sessions'
  .meta files, `Samples/01 Minimal Game/Scenes/Minimal Game.unity`, `06-upscaler-fps-reset/PROMPT-checker.md`,
  `Wayfinder/RUN-LOG.tsv`. 08b's folder has untracked .meta files (Unity-generated, left uncommitted). This hand-off
  commit adds only this folder's HANDOFF.md and OWNER-SUMMARY.md.
- Hardening list (`Wayfinder/tickets/13-hardening-fixes.md`): this hand-off appended one section, uncommitted (see below).
- Lab (`Abstract_Pixel_Lab`): branch main, HEAD 542b5d3. Modified: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`
  (rewritten by 08b's still script; values same; owner's file, not committed); `ProjectSettings/ProjectSettings.asset`
  (not 08b); the library pointer (not recorded why). Untracked `Assets/_Recovery/` (not 08b).
- Rally (`ProjectRallyShift`): branch main, HEAD b6b60aba6. Its library clone (`LocalPackages/AbstractPixelLibrary`) is
  detached at 7d6fe6e2; Rally commits only the pointer, so it is not committed. Rally's
  `Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset` is modified: old fields dropped on save and Play-mode
  CurrentValues. Test edits were reverted; the rest was left as found. `SettingsMenu.prefab` and
  `RallyGameManagementSettings.asset` are also modified, and `Assets/Settings/` is untracked. Not recorded whose these are.
- Editor pop-up: a Windows Security (firewall) prompt for `Builds/SettingsDogfood/rallyshift.exe`, open since 2026-12-03
  17:01. It dims the whole screen and takes real clicks. Nobody answered it: it changes a system security setting.

## Decided without you
- Opened Setting shows its kind's own fields (checker A fix). Row Default now shows the stored number, so it matches the marker.
- Range has whole numbers or not. No Step field (the Setting classes have none).
- Save Key is shown with a warning, not edited.
- Picker uses Unity's AdvancedDropdown and TypeCache, because Settings.Editor may not reference Core.Editor (asmdef allowlist).
- B2: each type once on the All tab, then its Category. A home Category per type would need a change in about 30 classes.
- Add Setting sits above the list with a purple separator (grey was the other option; purple fits the outlines).
- Reset to Default replaces the Setting with a fresh copy (builder's choice). The owner may want it to keep the metadata.
- Removing a Setting asks first: Remove / Keep. Undo brings it back.
- Did not answer the Windows firewall prompt. Moved Rally's Project Settings window to monitor 2 for the stills.

## Not done / not verified
- NEEDS BUILD, Rally build walk (CHECKS row rally-walks). The runtime change is renames only; Rally compiles clean.
  Steps: PIPELINE.md, "The Rally build walk". Carried: appended to `Wayfinder/tickets/13-hardening-fixes.md`.
- OWNER, row 12: owner clip `videos/add-remove-setting.mp4` (480p, 68 KB, made from Unity's own grabs) and stills
  `stills/card2-top-760.png`, `opened-setting-760.png`, `more-menu-760.png`, `opened-preset-760.png`. The Remove dialog is not in
  the clip (a Windows dialog pauses Unity). Steps: OWNER-SUMMARY.md, "Owner items".
- OWNER, real mouse: Add, Remove and Undo in Rally. Blocked by the firewall prompt. Steps: OWNER-SUMMARY.md.
- OWNER, carried from 08a row 6b: the tick box and drag handle with the real mouse. Steps: 08a OWNER-SUMMARY.md.
- Not taken: stills at 480 and 1200 for the batch 2 parts (Add, Preset table, ⋯ menu). The rows name 760 only.
- Not checked: choosing a tier through Rally's in-game settings menu. The builder used the public call. Steps: Play,
  Settings, Graphics Preset Low.
- The picker popup was never seen in a still (the firewall dim layer covered it). The text file `b2-b3-picker-tree-all-tab.txt`
  is its item tree, read from Rally.

## Traps found
- The firewall prompt for Rally's dev build dims the screen and takes every real click. Real-mouse checks are blocked until
  the owner answers it.
- Unity's popups and Windows menus pause Unity, so Unity cannot grab them. Stills of the picker and the Remove dialog are missing.
- A still script's SaveAssets rewrote the Lab's registry file in a new format. Do not call SaveAssets in still scripts.
- The debug drawer deletion landed in another session's commit 481b7087, because the builder had staged it with git rm before
  that session committed. Stage by path.
- EditorApplication.delayCall does not run while the Editor is in the background (08a trap). The page uses its own scheduler.
- The library has about 596 unrelated changes. Stage by path only.
- Do not launch a Rally player with Steam open (Steam Cloud took test saves before).

## Next session
- Next tickets per map.md (both open, both blocked by 08b, which is now done): 07c, Ultra Graphics Preset (listed first), then
  09, Create Settings, Game Copy, Fill Rows and the game management hook.
- 07c first: the ticket's "From ticket 08b" section lists two items to fix first. Slider values should show as the player sees
  them (Render Scale 100 %, not 1; volumes too), on the row and in the opened Setting. The picker offers "Upscaler Quality
  Setting" to Rally, which already has it since 07b; check the picker against the shown Registry.
- 09 carries from 08b: a real-mouse Add / Remove / Undo owner row, and a null Setting in the list is skipped with no row and
  no warning (pre-existing from 08a).
- Do not redo: the opened Setting, the range control, Saving, the picker, the Preset table and the ⋯ menu (08b code). 09 reuses them.
- Half set up: nothing. The owner items above wait for the owner; they do not block 07c or 09.
- RUN-LOG.tsv has only the wait line for 08b. The close is recorded on map.md.
