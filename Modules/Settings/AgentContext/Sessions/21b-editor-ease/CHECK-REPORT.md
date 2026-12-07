# 21b checker report (Sonnet high, 2026-12-07)

Lab Editor (Unity 7), real mouse and keyboard, stills in `check-stills/`. State: library main 3e997066; lint `--since ed17fa8f --module Settings`: 0 errors; Settings EditMode suite: 257 passed, 0 failed.
The Lab's own dirty files (registry, scene, quality settings) were dirty before I started. I undid every change I made.

## Rows
| Item | Result | Evidence |
|---|---|---|
| 1 Preset "−" clears, Undo brings it back | PASS | Render Scale Low cell: `check-stills/preset-after-minus.png` (cell shows "+"), Ctrl+Z: `preset-after-undo.png` (0.5 is back). |
| 5 "[1] Low" names on option lists | PASS | One base class (`OptionsSetting.OptionValues`) carries the attribute, so every multi-field list gets it. Builder's `stills/names-a.png` shows it; `options-open.png` is the plain name list, which stays "Element N" on purpose. |
| 2 "Add its Row to your menus" | PASS | Real click: Console `Fill Rows on every tab added 27 Row(s)`, button then disappears (`fill-success.png`). Run on a throwaway copy of the base menu, deleted after. With no menu picked it logs a clear red error naming the fix. |
| 2 Menus card "Fill Rows on every tab" | PASS | Real click: `added 0 Row(s)` (nothing missing), `menus-card.png`. |
| 2 Wizard Next fills Rows | CODE ONLY | `SettingsFillRowsPage.Leave` fills when the button was not pressed and blocks Next with a red error if it cannot. Not run: the wizard makes menu copies in the project. Same `RowFiller` call as the button above. |
| 3 Toolbar entry greys out when set up | PASS (logic), menu pixels not captured | `MissingInOpenScene` 1 -> 0 after the page's "Set up this scene now"; the dropdown opens by real click (it stays clickable) and its native menu cannot be captured. Scene reverted without saving. |
| 4 Current value row | PASS | Edit mode: box and Edit tick both greyed, clicking Edit does nothing (`current-edit-mode.png`). Play mode: ticked Edit, typed 100, running FOV 90 -> 100; typed 90 back. |
| 7 [Serializable] missing | CODE + TEST | `SettingsListEdit.Add` names the attribute and the fix before writing; AddSettingTests pass. Not clicked: the picker list is a native popup. |
| D03 Camera Shake without Cinemachine | CODE ONLY | One warning once per Play (`MissingPackageReport`, reset on start). Lab and GmStrangerTest both have Cinemachine, so the missing case was not run. |
| D06 "Add Ultra" gone once Ultra exists | CODE ONLY | `UltraQualityLevel.IsSetUp` + `SetupCard.AddUltraLine`. Lab has no Ultra (button shows, correct). Pressing it would change the Lab's quality settings. |
| D08 Reset wording | PASS | Game view still `menu-play.png`: "Reset this tab"; docs (saving-and-updates) tell how to reset all. |
| 9 Labels readable over bright sky | PASS | `menu-play.png`: title, tab names, Reset and Description read clearly. |
| 10 TMP Essentials check and import | PASS on 6.7 | GmStrangerTest (6000.7.0b11) on library 3e997066: Resources folder removed -> `AreMissing()` true -> `Import()` -> false, folder back. Wizard box and button not clicked (wizard makes copies); the button calls this same `Import()`. Import logs one NullReferenceException from Unity's own TMP texture postprocessor (`TMP_Settings.warningsDisabled`), not from our code. Project restored: TextMesh Pro folder from backup (git clean), library back on 747b78a7. |
| 8 Scene-system start-up log quiet | not re-run | Builder's test; scene module 229 pass claimed. |
| 6 Slider drag smooth | OWNER | Feel. |

## Surprises (plain)
- Clearing the first filled cell of a Preset row makes the row jump to the bottom of the table (rows sort by their first filled tier). Undo puts it back. Harmless, but a user may think the row vanished.
- The Menus card lists a menu found in the scene, but its Fill Rows works on the menu in card 5 ("Your own look"). If card 5 has no menu, the click logs an error even though card 3 shows a menu. The error text names the fix.
- The menu's dark panel covers the whole screen behind the menu (builder noted).
- "Add its Row to your menus" stays when the fill fails (by design, so it can be pressed again).

## Bugs
None open. Small things I changed: none (I tried a fix for the TMP import error in `RelocationLabelIds.cs`, the error came from Unity's TMP code instead, so I reverted it).

## Review (code read)
Readable and small: `CurrentValueRow` (comments say why, one idea per method), `ListItemLabel` (pure, tested), `PresetTableRows.RemoveMapping` (shared by cell and row removal), `SettingsToolbar`, `SetupCard.AddUltraLine`. No `var`, no one-line `if`. Coupling is low: Core gained the attribute, Settings only uses it. Nits left alone: `SettingsFillRowsPage.Leave` tests `RowsFilled` twice (clear enough).

## Notes for the owner
During the run I clicked a few times on the wrong screen because the Editor window moved between screens: 3 clicks landed on a YouTube page that was open on the other screen (the video may have paused or played). Nothing else was touched.

VERDICT: PASS (code-only rows listed above are not run by hand)
