# 09c check report (checker A, 2026-12-05)

All in GmStrangerTest (Unity 6000.7.0b4), library clone at 235ff464 plus my fix. The Lab Editor was left alone.
Rally not checked (this session's brief: GmStrangerTest only). Rows and evidence: CHECKS.md.

## State
- Settings EditMode: 159/159 before my fix, 160/160 after (new `ControlsTabTests.PadSelectionStaysOnTab`).
- Lint (since 0ffeba97): 6 files, 0 errors, 0 warnings. Compile clean.

## How it was tested
- GmStrangerTest's game showed game management's plain placeholder Settings screen, and its old Settings copy
  (`Assets/GameSettings`) was made before this ticket. So I backed up the project, deleted that copy and ran
  `CreateSettings.Make("Assets/GameSettings")` + Fill Rows (every tab) with the new code, then wired the menu as game
  management's Settings screen (`OnboardingMenuPrefab.WireSettingsScreen`, the same call onboarding uses) and put it in
  `RollABall.unity` in place of the placeholder. Its Back Requester's Back Action was set to `UI/Cancel` (the field's
  tooltip asks the developer for this; onboarding leaves it empty, so Esc did nothing before).
- Keys and mouse: real OS input through the guarded helper (refuses unless GmStrangerTest's Unity is under the point or
  in front). Controller: no pad connected, so a virtual Gamepad ("CheckerPad") pressed for 6 frames, as in 09b.

## Rows
1. LOOK + PLAY: PASS. Five tab buttons, Controls last, its panel in the shared scroll view; switching by mouse, keys and
   pad goes through the same tab code as the other tabs.
2. TEST + LOOK: PASS. Content object `Controls Content - put your rebinding UI here` (VerticalLayoutGroup) with the
   line "Your rebinding controls go here."; no Rows, no Reset to Defaults, no InputRebinding reference.
3. TEST + PLAY: PASS. Fresh copy has the Controls tab; Fill Rows added 32 Rows to the other tabs, none to Controls,
   and logged no warning.
4. PLAY: PASS after fix (below).
   - Mouse: click Controls -> panel shown, nothing selected (same as every tab with a mouse). Back button click ->
     Main Menu with the Settings Button selected.
   - Keys: Enter on Settings opens it (nothing selected, known F-C). Right/Down from a tab button bounce back to
     Display: the known keyboard bug B5 (ticket 17). Controls behaves exactly like Graphics here: not worse.
     Esc on Controls -> Main Menu with the Settings Button selected; reopening shows Display.
   - Pad: South opens Settings on the first Row, Up to Display tab, Left -> Controls tab shown, selection stays on
     `ControlsTabButton` (after fix), Down -> Back button, East -> Main Menu with the Settings Button selected.
5. LOOK: PASS. 1280x800 and 1920x1080: five tabs fit in one row, placeholder line under them, no overlap.
6. LOOK: PASS. README's last paragraph; Create Settings summary (the window's last page text) ends with
   "Rebinding: the menu's Controls tab is left empty. Put your rebinding UI under its "Controls Content" object."
   Seen from a real `CreateSettings.Make` run; I did not walk the window to its last page.
7. Clip: DONE. `videos/09c-controls-tab-and-back.mp4` (854x480, 46 KB, about 30 s, frames from Unity's Game view
   capture, pad input): Main Menu > Settings (Display) > Controls (placeholder, tab highlighted) > Display > Back to
   Main Menu. Frames checked on `videos/09c-clip-contact-sheet.png`.

## Found and fixed
- Pad lost the selection on the Controls tab. Every tab panel has `AutoSelectUIOnEnable` with an empty
  "Selectable To Select": on a pad it clears the selection when the panel turns on, then
  `TabPanel.SetFirstElementSelected` picks the first Row. The empty Controls panel has no Row, so the selection stayed
  empty (D-pad then did nothing). Fix: the Controls panel's `AutoSelectUIOnEnable` now selects `ControlsTabButton`
  (one field in `BaseSettingsMenu.prefab`). When a game drops rebinding UI in, `SetFirstElementSelected` still runs
  after it and picks the first rebinding control, like the other tabs. Test first: `PadSelectionStaysOnTab` failed,
  then passed.

## Surprises
- An existing game copy does not get the Controls tab: Create Settings finds the copy already made and copies nothing
  (by design). A game set up before this ticket has to add the tab by hand or remake its copy. Not written anywhere
  for the user yet.
- Pad: Right on the Back button while on the empty Controls tab jumps to the Audio tab (Unity's automatic navigation
  of the Back button finds the tab row, because no Row sits to its right). On Display the same press goes to the first
  Row. Comes from the Back button's existing navigation, not this ticket; for ticket 17 (keyboard and pad navigation).
- Not this ticket: game management onboarding leaves the Settings screen's Back Action empty, so Esc / pad East do
  not go back until the developer fills it.

## Still open
None from this ticket.

## Handover for checker B
- Review: 235ff464 (builder) and my fix commit (prefab field + test).
- GmStrangerTest is in the test state: new `Assets/GameSettings` (copy from the fixed prefab, Back Action UI/Cancel),
  `RollABall.unity` shows it instead of game management's placeholder, Preloaded Assets points at the new Registry,
  Game view at Full HD. Backup before me: `ActiveProjects/GmStrangerTest-09c-backup` (Assets/GameSettings,
  Assets/GameManagement, Assets/Settings, Assets/Scenes/RollABall.unity, ProjectSettings/*.asset,
  Packages/manifest.json + lock). Restore at close with the Editor closed: delete `Assets/GameSettings`, copy the
  backup's folders back.
- Not checked: Rally (the prefab is runtime, so Rally's copy is unchanged until it remakes it).

VERDICT (checker A): rows 1-7 PASS (row 4 after fix), no open bug. Close and map row are checker B's.
