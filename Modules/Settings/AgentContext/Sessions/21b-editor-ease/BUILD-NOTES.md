# 21b build notes

Built: every 21b row. Items 1, 5 (earlier builder), 2, 3, 4, 7, 8, 9, 10, stranger D03, D06, D08; item 6 is OWNER.
Commits (library main): 0c0e93e9 9024206f c87e7d8d 7d9e63ad 7a422409 d0a4cd88 bb149f6b 7951f363 50b3f29f f70ab787 bdc6b611 26b2787d 30260b8f.

Checked:
- 2 Fill Rows: LOOK stills/fillrows-add-a.png, fillrows-menus-a.png; real mouse click on both buttons gave the right Console line.
- 3 Toolbar: compile only; the menu entry is IMGUI (GenericMenu), not captured.
- 4 Current value: LOOK stills/current-edit-a.png (locked); PLAY probe: unlock + type 90, running FOVSetting read 90.
- 7 [Serializable]: TEST AddSettingTests 8/8; all Settings EditMode tests 257 pass.
- 8 Scene log: TEST StartUpRuleTests; scene module 229 pass.
- 9 Menu panel: LOOK Play stills menu-backdrop-a.png (with) vs -b.png (without).
- 10 TMP: compile only (Unity 7 ships TMP resources, so the box never shows in the Lab).
- D06 Add Ultra: LOOK stills/ultra-setup-a.png (missing branch).

Not checked:
- UNVERIFIED: Fill Rows success path from the new buttons (Lab has no menu copy). Steps: run the Settings setup in a test project, + Add Setting, press "Add its Row to your menus", see Rows added.
- NEEDS 6.3/6.7: TMP import button. Steps: in Rally (6.3) or a 6.7 project without TMP Essentials, open the Settings setup, reach "The menu and Fill Rows", press Import.
- UNVERIFIED: "Ultra is set up" line (pressing Add Ultra would change the Lab's quality settings).
- OWNER: item 6 slider drag feel.
- 6.3 compile of the moved TextMeshProEssentials (uses TMP_PackageResourceImporter, guarded off on Unity 7).

Surprises:
- The menu's dark panel (55% black) covers the whole screen behind the menu, not just the Rows.
- TextMeshProEssentials moved from Game Management into Core/Editor (shared); Core.Editor now references Unity.TextMeshPro(.Editor).
- The two sample Settings (RunTimer, MyVSync) had no [System.Serializable]; they have it now, since + Add Setting refuses classes without it.
- Unity 7 rewrote the menu prefab's font to its built-in copy on save; I put the old font back by hand (6.3 doesn't have the new one).
- The Lab scene's menu shows no Rows on its Display tab (seen in Play stills; not from this work).

Decided without you:
- Item 3: the toolbar's "Set up this scene now" entry greys out ("This scene is set up"), not the whole button, because the button also opens the Settings Page and the on-save switch.
- Item 4: Current value is editable only in Play mode (outside Play the game owns it, so an edit would do nothing lasting).
- D08: Reset stays per tab and is renamed "Reset this tab"; docs say to call SettingsActions.ResetToDefaults() for all.
- D03: the missing-package message is now a once-per-Play warning instead of an error.

Repo state: my paths are all committed. Uncommitted, not mine (were dirty before I started): GameManagement map.md, Minimal Game.unity, SaveSystem TICKETS.md, Settings 06/13 session notes, IndividualPrefabs BaseUiDropDownSetting/BaseUiSliderSetting.prefab.
Lint: Settings 0 errors. SceneManagement lint shows 57 old errors (naming rules that module never followed), none on my lines.
