# 09c Controls tab - build notes

## Built
- `BaseSettingsMenu.prefab`: new `ControlsTabButton` (copy of Gameplay's, text "Controls") after Gameplay, and
  `ControlsSettingsPanel` (copy of Gameplay's panel, Category Controls, Reset To Defaults removed) in
  "All Setting Pannels" (ScrollRect + Scrollbar). Added as the 5th entry of `TabController.allTabsList`.
- Panel holds `Controls Content - put your rebinding UI here` (VerticalLayoutGroup) with `Placeholder - delete me`
  (TMP line "Your rebinding controls go here.", no raycast).
- `RowFiller.Fill` returns 0 for a Controls panel; `TabPanelInspector` Fill Rows logs one plain line instead.
- `CreateSettings.Summary` (shown on the setup window's last page) and README: one line on where rebinding UI goes.

## Commits
See STATUS diff range. Built and tested in GmStrangerTest's library clone, then fast-forwarded into the library repo.

## Checked
- TEST: Settings EditMode 159/159 pass (new: ControlsTabTests x3, RowFillerTests.ControlsTabStaysEmpty,
  GameCopyMakerTests.CopyHasEmptyControlsTab). Seen failing first (no Controls panel).
- LOOK: stills/controls-1280x800.png (Play mode, Controls tab clicked, 5 tabs fit, placeholder shown).
- Lint: Settings 0 errors; GameManagement no scripts changed.

## Not checked
- PLAY row 4 (real keys/pad), 1920x1080 still, clip row 7: checker.

## Surprises
- No Reset To Defaults on the Controls tab (nothing to reset; and with a pad the empty panel selects nothing, so
  selection stays on the tab button).
- Fill Rows also skips Controls when the Registry has Settings in the Controls Category.

## Decided without you
- Placeholder text "Your rebinding controls go here."; content object has a VerticalLayoutGroup so dropped UI stacks.
- GmStrangerTest: added `"testables": ["com.abstractpixel.library"]` to its manifest so library tests run there.
- GmStrangerTest Editor was stuck on a "save scenes? RollABall" box and computer-use access timed out: I killed and
  reopened that Editor (same as Don't Save).

## Repo state
Library: only this ticket's paths committed; older unrelated churn left alone.
