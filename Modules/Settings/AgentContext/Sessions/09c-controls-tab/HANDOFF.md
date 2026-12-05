# 09c handoff: empty Controls tab in the Settings menu

## Result
Ticket 09c is done. Checker A gave rows 1 to 7 PASS at library commit 8a9b1f96 (row 4 passed after one fix, in the same
commit). The Settings menu now has a Controls tab after Gameplay, with its own panel, a named empty spot for a game's
rebinding UI, and a placeholder line. Create Settings and Game Copy include it; Fill Rows leaves it empty. Map row 09c
says done. Checks ran in GmStrangerTest (Unity 6000.7.0b4, Unity 6.7 beta). The Lab Editor was not used for this ticket.

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- The Controls tab has no Reset To Defaults (nothing to reset).
- Fill Rows also skips Controls when the Registry has Settings in the Controls Category.
- An existing game copy does not get the Controls tab. Create Settings finds the copy already made and copies nothing.
  A game set up before this ticket must add the tab by hand or remake its copy. Not written anywhere for the user yet.
- Pad: Right on the Back button while on the empty Controls tab jumps to the Audio tab (Back's automatic navigation finds
  the tab row). Same press on Display goes to the first Row. Not caused by this ticket; ticket 17.
- Keyboard: Right or Down from a tab button on Controls goes back to Display. This is bug B5 (ticket 17). Controls
  behaves like Graphics here: not worse.

## Verification
- Verdict: PASS, rows 1 to 7 (checker A, 2026-12-05). Verified code at library commit 8a9b1f96 (builder 235ff464, fix in 8a9b1f96).
- Counts: PASS 6 (rows 1 to 6), UNVERIFIED 0, NEEDS BUILD 0, OWNER 1 (row 7: clip exists, owner to watch).
- Tests: Settings EditMode 160/160 after the fix (159/159 before; new ControlsTabTests, RowFiller and GameCopyMaker tests).
- Lint: Settings 6 files, 0 errors, 0 warnings. Compile clean.
- Real input: keys and mouse through gi-helper, which refuses unless GmStrangerTest owns the window. Pad: no pad connected,
  so a virtual gamepad ("CheckerPad") pressed for 6 frames, as in 09b.
- Stills: stills/controls-1280x800.png (builder), stills/ca-r4-*.png, stills/ca-r5-1280x800-controls-mouse.png,
  stills/ca-r5-1920x1080-controls-pad.png (checker). Clip: videos/09c-controls-tab-and-back.mp4.

## What changed
- Library prefab `Runtime/Prefabs/BaseSettingsMenu.prefab`: `ControlsTabButton` (copy of Gameplay's, text "Controls") and
  `ControlsSettingsPanel` (copy of Gameplay's panel, Reset To Defaults removed) in the shared scroll view. Added as the 5th
  entry of `TabController.allTabsList`. The Controls panel's `AutoSelectUIOnEnable` selects `ControlsTabButton` (checker fix).
- Content object `Controls Content - put your rebinding UI here` (VerticalLayoutGroup), with `Placeholder - delete me`
  (TMP line "Your rebinding controls go here.", no raycast). No Rows, no InputRebinding reference, no asmdef change.
- Editor: `RowFiller.Fill` returns 0 for a Controls panel; `TabPanelInspector` Fill Rows logs one plain line instead.
  `CreateSettings.Summary` (last page) and README: one line on where rebinding UI goes.
- Developer effect: put rebinding UI under "Controls Content"; the placeholder can be deleted. Tab code is the same as the others.

## Repo and editor state
- Library (LocalPackages/AbstractPixelLibrary): branch main, HEAD 8a9b1f96 (checker fix, on top of 235ff464). Not pushed.
  Uncommitted, not 09c's: `Modules/GameManagement/Samples/01 Minimal Game/Scenes/Minimal Game.unity`,
  `Modules/Settings/AgentContext/Sessions/06-upscaler-fps-reset/PROMPT-checker.md`, untracked metas and files from SaveSystem
  C2 to C4 and GameManagement Tools. Left alone.
  Uncommitted, 09c's (hand-off commit): `Wayfinder/map.md` and `Wayfinder/RUN-LOG.tsv`.
- Lab (Abstract_Pixel_Lab): branch main, HEAD 542b5d3. Modified: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`,
  `ProjectSettings/ProjectSettings.asset`, library pointer `LocalPackages/AbstractPixelLibrary`. Untracked: `Assets/_Recovery/`
  and its meta. Not recorded whether any of these are 09c's (no 09c file touches them). Lab Editor: blocked by a
  "save Settings Lab scene?" box, left for the owner (reported by the orchestrator; no 09c file records it).
- Rally (ProjectRallyShift): branch main, HEAD b6b60aba6. Not checked by 09c (this brief was GmStrangerTest only).
  Uncommitted paths not recorded for this ticket.
- GmStrangerTest: NOT restored. It is in the test state (see Traps). Editor was killed and reopened by the builder, then
  left open by the checker.

## Decided without you
- Placeholder text "Your rebinding controls go here."; content object has a VerticalLayoutGroup so dropped UI stacks.
- Builder: killed and reopened GmStrangerTest's Editor (stuck on a "save RollABall" box), same as Don't Save.
- Builder: added `"testables": ["com.abstractpixel.library"]` to GmStrangerTest's manifest so library tests run there.
- Checker: backed up GmStrangerTest, replaced its old Settings copy with a fresh one made by CreateSettings.Make and Fill Rows,
  put the menu in RollABall.unity in place of game management's placeholder Settings screen (OnboardingMenuPrefab.WireSettingsScreen),
  and set its Back Action to UI/Cancel (the field's tooltip asks for this; onboarding leaves it empty).
- Checker: Controls panel selects its own tab button on a pad, rather than an empty Row (test PadSelectionStaysOnTab first, then fix).

## Not done / not verified
- Row 7 clip (OWNER): `videos/09c-controls-tab-and-back.mp4` (854x480, 46 KB, about 30 s; Main Menu > Settings > Controls >
  Display > Back). Steps: owner watches it; contact sheet at `videos/09c-clip-contact-sheet.png`. Carried in OWNER-SUMMARY.md.
- Not verified: the Lab project's own tests and compile for this ticket (the Lab Editor was blocked; no 09c run in the Lab).
- Not verified: Create Settings last page opened as a window (the summary text was seen from a real CreateSettings.Make run).
- Not in the library docs yet: existing game copies do not get the Controls tab (see Surprises). Steps: add the tab by hand
  or remake the copy; no doc says so.

## Traps found
- GmStrangerTest is in the test state. Before the next game-facing ticket, with its Editor closed: delete `Assets/GameSettings`,
  then copy back the backup's folders: Assets/GameManagement, Assets/Settings, Assets/Scenes/RollABall.unity,
  ProjectSettings/*.asset, Packages/manifest.json and lock. Backup:
  `ActiveProjects/GmStrangerTest-09c-backup`. Otherwise the next run sees the new Settings copy and the game's Settings screen.
- Create Settings never updates an existing copy. Remake the copy or add the tab by hand.
- Game management onboarding leaves the Settings screen's Back Action empty, so Esc and pad East do nothing until the developer fills it.
- Real clicks reach Play only after the Game view gains focus; click another Editor panel first.
- The Windows Security (PickerHost) layer covers the main screen. Never focus or type into it.
- Never use Windows screen capture. Stills come from the Unity Editor (Game view).
- Stage library files by path only: many unrelated changes are in the repo.

## Next session
- Next per Wayfinder/map.md: ticket 17 (keyboard and controller navigation that sets itself up), starting with the B5 keyboard
  tab bug in tickets/17-controller-navigation.md. Then 19 (waits on 17), then 18, 10, 11, 12, 13, 14, 15, 16. Run
  `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh --all` from the Lab root.
- Carry into 17: 09c's pad finding (Right from the Back button on an empty tab jumps to Audio); 09c's Controls tab is the
  keyboard baseline (not worse than Graphics). Also 09d's F-C and F-D (keyboard opens Settings and Main Menu/Pause with
  nothing selected).
- Do not redo: the prefab, the Controls panel and its tests, the pad selection fix, the README and summary line, stills, the clip.
- Half set up: GmStrangerTest's test state (restore first, see Traps). The Lab save box waits for the owner; do not discard
  the Settings Lab scene edits behind it. 17 and 19 share the Editors: run one at a time.
