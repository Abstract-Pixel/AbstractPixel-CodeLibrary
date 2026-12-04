# 09 builder notes (batch 1: rows 1-4 + Ultra)

Built: Create Settings (folder picker, Game Copy: Registry, menu, 4 Rows, description panel; slots point at copies;
Registry into Preloaded Assets; second press finds the copy; Ultra added if missing, named on the last dialog).
Int slider Row (IntSettingUISlider + prefab). Toggle Row prefab. Library menu repaired to Root > Content.
Fill Rows (TabPanel inspector button, RowFiller). Hook ISettingsScreenMaker (Core.Editor) + SettingsScreenMaker +
game management onboarding uses it (else placeholder as before). One-time builder kept as LibraryMenuBuilder.cs.txt.

Commits: see git log (09: ...).

Checked:
- TEST pass: RowFillerTests 4/4, GameCopyMakerTests 4/4, Settings EditMode 138/138, GM EditMode 581/581.
- Lint --module Settings: 0 errors.

Not checked (UNVERIFIED): every PLAY and LOOK row; Ultra PLAY in GmStrangerTest; Rally compile. Steps in PROGRESS.md Handover.

Surprises:
- The library's BaseSettingsMenu pointed at Rally's own Row prefabs (missing everywhere else). Repaired: all old Rows and
  sub-headings removed (tabs start empty; Fill Rows fills them), tab buttons and description panel now library copies,
  a Gameplay tab added (the Template Registry has Gameplay Settings), a Back Button added, tab input actions cleared.
- TabController no longer throws when its tab input actions are empty (they pointed at an asset outside the library).
- A Row added by script no longer throws in OnValidate.
- TabPanel has a new Category field; the library menu sets it per tab.
- GM test CopiedMenus_HaveEveryButtonDoingSomething: a button with an Abstract Pixel script on it now counts as doing
  something (the Settings menu's tab and Reset buttons wire themselves at run time).
- Create Settings button is greyed out once a Registry exists.

Decided without you:
- Rebuild the menu by a one-time script instead of shipping a menu-building tool (smaller daily API).
- Game Copy layout: <folder>/Settings Registry.asset, Settings Menu.prefab, Rows/<5 prefabs>.
- asmdef-allowlist: Settings.Editor may reference Core.Editor (for the hook and PreloadedAssetsList).
- Game management's Settings screen lands in onboarding's menu folder (the hook gets that folder).

Repo state: see git status in the last report; Lab changes (QualitySettings etc.) were there before this ticket.
