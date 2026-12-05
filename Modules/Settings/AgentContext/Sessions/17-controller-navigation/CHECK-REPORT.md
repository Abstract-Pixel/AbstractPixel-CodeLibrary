# 17 controller navigation: check report (checker A, batches 1-2 only)

VERDICT (these parts): BLOCKED for the real-input parts; LOOK parts PASS. No verdict for the ticket (checker A).

## State
- Library main ebbc31d7 (builder batch 2). GmStrangerTest (Unity 6.7.0b4) library clone has every file of 17a59a67 and
  ebbc31d7 byte-for-byte (checked with cmp). Compile clean.
- GmStrangerTest's own Settings copy (`Assets/GameSettings`) was made before batch 2, as plain copies, so it had no
  Row Background and no permanent scroll bar. I refreshed it from the library the way a new Create Settings does
  (Row prefabs and menu overwritten with the library versions, GUIDs kept, `GameCopyMenu.PointAtCopies`, then
  `RowFiller.FillEveryTabOfPrefab`: 32 Rows). Old copy backed up at `ActiveProjects/GmStrangerTest-17-backup/`.
- RollABall's Settings screen is game management's own placeholder (`Assets/GameManagement/Menus/Settings Menu.prefab`),
  not the Settings menu. Test scene: `Assets/Checker17/MenuUnderCanvas.unity` (Game Copy menu under a default
  1920x1080 Canvas, EventSystem with InputSystemUIInputModule).
- Lint once (`--since 0a538115`): Settings paths 0 errors. Core paths 34 errors, all in files batch 1 touched but from
  older code (long methods and long names in `AutoSpatialNavigation.cs`, `InputDeviceTracker.cs`,
  `AutoSelectUIOnEnable.cs`; folder of 18 scripts) plus one misfire on the partial class
  `AutoSpatialNavigation.Keyboard.cs`. Row 8 (split) is where these get fixed. Tests not rerun (builder: Core 14/14,
  Settings 160/160; nothing of mine changed code).

## Why real input is blocked
1. Two "Windows Security" windows (process PickerHost) sit on the desktop. One holds the front spot: the guarded
   focus helper refuses ("window in front is process 16576").
2. A real click on the Game view brings GmStrangerTest to the front, but Unity still reports
   `Application.isFocused = false`. With the project's Input System setting (background behaviour
   ResetAndDisableNonBackgroundDevices), Unity then drops every key and click: no Input System event arrives
   (checked with an `InputSystem.onEvent` hook). Cursor moves arrive, clicks and keys do not.
3. I restarted the GmStrangerTest Editor through the unity CLI. Same result.
4. Next I tried Unity's own events (queued keyboard, mouse and a virtual gamepad, `Drive.cs.txt`), with the
   background behaviour set to IgnoreFocus in memory for the test. Still no event is processed, even with a manual
   `InputSystem.Update()`. Log: `stills/ca-input-attempt-log.txt`. The settings are back to the project's values
   (the settings object has no asset file, so nothing on disk changed).

Rule: never touch Windows Security boxes, so I left them. The owner (or the next checker, once the boxes are gone)
must close them, then the walk below runs in about 15 minutes.

## Rows (from PROMPT-checker.md)
| # | Part | Result | Evidence |
|---|---|---|---|
| 1 | B5: keyboard stays on Graphics/Audio/Gameplay/Controls and walks their Rows; arrows start a selection; menus select on open | UNVERIFIED (blocked). Seen without input: the menu opens with the first Row selected; switching tab (button `onClick`) selects that tab's first Row (Display, Graphics, Audio), and on the empty Controls tab the Controls tab button stays selected | `stills/scroll-*.png`, state lines in this report's run |
| 2 | Right/Left from Back stays in line | UNVERIFIED (blocked) | - |
| 3 | Scroll bar visible, short and long tab, 1280x800 and 1920x1080 | PASS for short tabs: the bar shows on Display, Graphics, Audio and the empty Controls tab at both sizes. No tab is longer than the view in a fresh copy (Graphics nearly fills it at 1280x800), so the "long tab" case (bar handle moving) was not seen | `stills/scroll-{Display,Graphics,Audio,Controls}-{1280,1920}.png` |
| 4 | Row background: hover, selected, pressed by mouse, keys, pad | PARTIAL. LOOK: selected (first Row) and hover (scripted pointer-enter on Lighting Quality) both light the whole Row, alpha 0.14 vs 0.04 normal. Pressed: not seen (needs a real pointer press). Real input: blocked | `stills/row-selected-and-hover-1280.png` |
| 5 | Owner clip (mouse hover and click, keys walking two tabs, scroll bar moving) | NOT DONE (blocked; also needs a long tab) | - |

## Found (none fixed: nothing small and proven)
- Look, not a bug: the hover and selected band (white at 0.14) is hard to see over the bright part of the sky
  (rows 5-8 of Graphics). The owner may want a stronger default; it is one colour on `SettingRowBackground`.
- The scroll bar's handle fills the whole track when the tab fits, so it reads as a plain white bar. Expected Unity
  behaviour; noted for the owner's styling.
- Test project: GmStrangerTest's RollABall never shows the Settings menu (its Settings screen is the game
  management placeholder). Stranger-flow walks need the test scene above or a wired Settings screen.

## Handover for the next checker A run (then checker B)
1. Close the two Windows Security windows first (owner), or check they are gone:
   `Get-Process PickerHost`.
2. GmStrangerTest, open `Assets/Checker17/MenuUnderCanvas.unity`, Game view 1280x800 (`size1280.cs` pattern in
   `Drive.cs.txt`'s folder, or pick it in the Game view), Play. Check `Application.isFocused` is true after a click.
3. Real input with a guarded helper (refuses unless GmStrangerTest is in front / under the click). Game view to
   screen: x = 2398 + gx * 0.546, y = 132 + gy * 0.546 with the Editor layout of 2026-12-05 (Game view docked at
   2212,87; check with an eval of the GameView position).
4. Rows 1, 2, 4 (mouse, keys, then `Drive.cs.txt` for the virtual pad) and the clip. For a long tab, add a few Rows
   to Graphics in the scene copy (the 09 checker did the same) so the scroll bar handle moves.
5. Then checker B: code review of 17a59a67 and ebbc31d7.
