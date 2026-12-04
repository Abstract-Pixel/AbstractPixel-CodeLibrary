# 07c check report (checker A, stopped at WRAP_AT)

## Passes done
1. State: HEAD was 86c0c757 (orchestrator added "Owner correction (2026-12-05)" to the ticket after the builder). I did
   the correction: 861650c9 reverts d82993b6 + 5d77ac1c (Ultra step out of game management setup; Add Ultra button
   stays). Lab compile 0 errors; lint 0; EditMode 124/124; PlayMode 6/6.
2. Rally: library clone fetched from the Lab and checked out at 861650c9 (detached). 6.3 compile clean. Add Ultra on the
   Settings Page: level, URP asset copy, Registry tier; Undo/Redo; second press says "already there".
3. Rally editor stills (760): Setup card, Quality page with Ultra, Master Volume opened, Graphics Preset table.
4. Rally Play: level 2, pause > Settings > Graphics, Graphics Preset > Ultra with the virtual gamepad; stills; live
   asserts on the URP asset.

## Found and fixed
- Owner correction (861650c9). Nothing else fixed.

## Still open
- B1 (BUG-LIST): Ultra shadows equal High (Shadow Quality High rewrites the Ultra asset's 4096 to 2048).
- B2 (BUG-LIST): Rally menu asks for 4 Settings its Registry lacks (older Rally data, not 07c).
- Row 6 owner clip: not recorded.
- 6.7 compile at 861650c9: not run (d82993b6 was clean; 861650c9 only deletes files and one asmdef reference).

## How input was given (read this before redoing a PLAY row)
- A **Windows Firewall prompt** for `ProjectRallyShift/Builds/SettingsDogfood/dev/rallyshift.exe` is open and dims the
  whole screen. My OS click (os_input.ps1) on Add Ultra did nothing. The checker prompt says never touch Windows
  Security boxes, so I left it. The owner must answer it (Private networks only) before any os_input run.
- So: Settings Page button = Unity's own MouseDown/MouseUp sent to the Project Settings window at the button
  (probes/CheckStill.cs.txt, ClickButton). Play rows = Rally's scenario runner with its virtual gamepad
  (probes/c07c_ultra.json), the Rally settings walk's method.

## Surprises (plain)
- Add Ultra also makes a new URP asset file next to the highest level's ("PC_RPAsset Ultra.asset"). Undo does not
  delete it (Unity cannot undo asset creation); the level and tier do undo.
- With Ultra added, High's Upscaler Quality becomes "Quality" (Ultra takes "Native"). Builder noted it.
- The preset is now saved by name ("Ultra"); a build from before 07c reads that save as missing (downgrade only).
- Render Scale in Rally: the page shows Default "1" and the in-game slider shows "1%" for 1.1, because Rally's Registry
  has display range 0..1.5. The library template has 10..150 (page shows 100, slider 110%). Rally data; the owner can
  set Rally's Display Min/Max to 10/150 on the opened Render Scale Setting.

## For checker B
- Rally is left WITH Ultra (the ticket wants Rally to get it): QualitySettings.asset, SettingsRegistry.asset and
  "PC_RPAsset Ultra.asset(.meta)" are uncommitted Rally changes. Pre-Ultra copies: the checker A scratchpad
  `rally-backup/` (may be cleared); otherwise Undo in Rally's editor, or `git diff` the Ultra block out.
- Rally library clone: 861650c9 detached. Rally `.slnx` rewritten by Unity (churn). Owner files unchanged (hashed).
- GmStrangerTest still has the builder's onboarding run in it (Ultra level, S06SettingsRegistry Ultra tier,
  "PC_RPAsset Ultra.asset") and its library at d82993b6. Ticket 09 needs a fresh project: restore those files from the
  builder's backups (BUILD-NOTES-batch2.md "Not checked") before 09's PLAY row.
- Review only: B1 decision; `UltraTier` hard-codes option indexes (SMAA_HIGH = 4, MSAA_4X = 2, HIGHEST_OF_THREE = 2)
  that match the library's option lists, not a game's edited lists; `SetupCard` "Add Ultra" result goes only to the
  Console (no line on the page).
- Row 6 clip: copy probes/c07c_ultra.json, setResolution 854x480, put recordStart before the first preset change and
  recordStop at the end, step Low > Meduim > High > Ultra (South, DpadUp/Down, South) with 2 s waits, then scroll the
  rows. Output lands in Rally `Recordings/Probes/`; check size under 2 MB, copy to videos/.

---

# Checker B: re-check of the bug round (B1) and close

Library main 4307bc20 (code 52f1f35b, from b1f13151). Rally and GmStrangerTest library clones at 52f1f35b.

## Passes done
1. State: both Editors ready; lint 0/0 (12 files); Lab EditMode 130/130, PlayMode 6/6; Rally files hashed before and after
   (unchanged; my scenario file removed again, copy in probes/).
2. Rally Play, level 2, pause > Settings > Graphics with the virtual gamepad: Ultra, then High from the same dropdown.
   16 live reads, all pass (CHECKS.md "B1 / 2"). Stills read: every driven row says Ultra, then High.
3. Old save: a pre-Ultra save holding 2 loads High for Graphics Preset, Lighting, Shadow and Terrain on a copy of Rally's
   real (Ultra-upgraded) Registry.
4. 6.7: GmStrangerTest compiled 52f1f35b with 0 errors (Editor.log after the commit). The UrpUpscaler errors in
   Editor-prev.log are from 2026-12-04 02:58, older code.
5. Review (below).

## Review of the bug round (b1f13151..HEAD)
- Names follow the glossary and read plainly (`UltraOptions.AddTo`, `PickUltraOptions`, `HasUltraOption`, `LowToUltra`).
- No duplication: the Ultra values live once, in each Setting's own option list; `UltraOptions.AddTo` copies from a fresh
  Setting, and `UltraPipelineAsset` now uses the same 250 m (comment says why).
- Old data is safe: Ultra is appended at the end, so saved option numbers keep their meaning (test + Rally check above).
  Add Ultra records Undo before it changes the Registry and marks it dirty only when something changed.
- Null and empty lists: a missing Setting in a Registry falls to `default` in the switch; no events added.
- Tests: `OldHighSaveStillHigh` would fail if Ultra were inserted before High; `OldUltraTierMovesUp` checks a non-target
  mapping stays put. None would pass without the code.
- Note 1 (no bug today): the Ultra tier points Shadow, Lighting and Terrain at option 3 even when a game edited that
  list to a length other than 3 (then `AddTo` skips it). With 2 options nothing applies (HasSelectedOption guards it);
  with 5, option 3 is whatever the game put there. Same family as checker A's note on hard-coded indexes. Fit for ticket
  09 (Create Settings) or hardening.
- Note 2: Lighting's Ultra equals High (8 lights per object is URP's limit). Honest and written in BUILD-NOTES-bugs.md;
  the player sees "Ultra" with no visible change for that one row.

## Found and fixed
- Nothing new to fix. B1 verified fixed.

## Still open
- B2 (Rally data, older than 07c, owner decides): Rally's menu asks for 4 Settings its Registry lacks. Not a 07c bug.
- NEEDS BUILD: Rally build walk not run in this re-check (steps in CHECKS.md "build-walk").
- OWNER: watch videos/graphics_preset_low_to_ultra.mp4.

## Surprises
- Picking Ultra also turns on 4096 additional-light shadow maps, 250 m shadows and bigger terrain distances (Terrain
  base map 4000, 200 mesh trees). Heavier on the GPU than High; written in BUILD-NOTES-bugs.md.
- The library template Registry keeps 3 options per Setting; a game gets the Ultra option when it presses Add Ultra.

VERDICT: PASS
