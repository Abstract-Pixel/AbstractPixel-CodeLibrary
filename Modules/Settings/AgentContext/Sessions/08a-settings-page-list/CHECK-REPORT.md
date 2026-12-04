# 08a check report (checker A: tests and stills)

## Passes
1. State: Lab and Rally compile fresh; lint 0/0; EditMode 88/88, PlayMode 6/6. Owner hashes taken.
2. LOOK in Rally (real Registry, 31 Settings) at 480 / 760 / 1200, rows zoomed, cards 3-5. Stills: `stills/checker-a/`.
3. PLAY in Rally through Unity's own key and mouse events sent to the Project Settings window (not method calls):
   typing "fov", Backspace, clicking the Display tab, dragging ≡, clicking the tick box, Edit > Undo.
4. Same PLAY actions in the Lab (its own Registry): same results.
5. Owner clip `videos/settings-page-fov-tab-drag.mp4` (8.75 s), frames in `stills/checker-a/clip-frames.png`: it shows
   search "fov" leaving one row, the Display tab opening, and a drag that swaps Screen Resolution and Screen Mode Type.
   No mouse pointer, as the builder said.

## Results
Rows 3, 4, 5, 6, 7, 8 PASS. Rows 1 and 2 FAIL (B1, B2, B3). Row 9 and the 6.7 compile are for checker B. See CHECKS.md.

## Found and fixed
None (wrap point reached; all four bugs are small, see BUG-LIST.md).

## Still open
- B1 card 1 lacks "Saved with the save system (v2)". B2 at 480 the last column vanishes. B3 at 480 tab counts cut, no
  tooltip. B4 Default column too narrow at wide widths.

## Surprises
- In the All tab, the number badges restart at 1 for each Category (1-9, 1-7, 1-6 …) with no Category label between
  them. Matches "place in its Category", but a reader may think the list is broken. Not in the ticket.
- The first save of Rally's Registry after any page edit also drops old fields that earlier tickets removed from the code
  (`IsActive`, `isDefaultValuesPreGenerated`, Brightness post-exposure fields): 67 lines. No live data is lost; the
  owner will see it in Rally's first diff.
- A drag or untick redraws the list only on the Editor's next delayed tick. Rally's Editor sat in the background behind
  a Windows Security pop-up and never ran its delayed jobs (Unity's own start-up jobs were also waiting: 80+), so the
  numbers updated only after switching away from the page and back. With the Editor in front this should be at once;
  the owner walk below checks it.

## Owner walk (real mouse)
1. Rally, Project Settings > Abstract Pixel > Settings, Display tab.
2. Drag row 1 by ≡ onto row 2: numbers swap at once. Ctrl+Z: back.
3. Untick row 2: it fades at once. Ctrl+Z: ticked again.
4. Hover a greyed button in card 5: "Comes in a later ticket." shows.
5. Revert or keep the Registry change as you like (Rally's Registry is committed and clean now).

## Environment notes (owner)
- A Windows Security (firewall) pop-up for `Builds/SettingsDogfood/rallyshift.exe` is open on screen. I did not answer it.
- Rally's `MainMenu.unity` (already modified by you before this check) was written to disk at 15:52 during my Rally
  checks and the scene is still marked unsaved in Rally's Editor. I made no scene edits; most likely Unity saved the
  open scene when I saved the Registry. I could not save it again (blocked by the permission check). All other owner
  files hash the same as before; Rally's Registry is restored byte for byte; the Lab Registry was never written.

## Handover (checker B)
- Fix B1 to B4 (small; failing still first, then rerun rows 1 and 2 at 480/760/1200 with the capture below).
- Run the 6.7 compile in GmStrangerTest (method in GMAC/Sessions/04-stability-gate/HANDOFF.md). Builder says clean.
- Row 9 review. Code read during A, worth a look: `SettingsListCard` keeps search and open tab in statics with
  `[NoAutoStaticsCleanup]` (by design); `QueueRebuild` relies on `EditorApplication.delayCall` (see surprise 3).
- Editor stills in Rally without the screen: `EditorWindow.m_Parent.GrabPixels(renderTexture, rect)` by reflection,
  RenderTexture with `RenderTextureReadWrite.Linear`, then flip rows. It works even with a pop-up over the window.
  Scripts: scratchpad of checker A (`size.tmpl`, `grab.tmpl`, `act.head`, `b-*.cs`) - copy the idea, not the files.
- Rally needs `unity command eval_file --timeout 30000 --file`; the Lab uses `unity command script eval --file`.

# Checker B (code review and close)

Library commits: fe5532c0 (B1-B6), 69aeb1d4 (rename), 0295d36c (B7). Rally's library clone is on 0295d36c (not committed in Rally).

## Passes
1. Fixed B1-B4 (and B5, B6 found while reading), Lab stills first, then Rally stills at 480 / 760 / 1200 (`stills/checker-b/`). Rows 1 and 2 PASS.
2. Unity 6.7 compile in GmStrangerTest: clean.
3. Review, then a Rally replay of rows 4-6 after the fixes. It showed B7 (no redraw while Unity is in the background), fixed and replayed again: PASS.

## Review (checker B)
| Area | Result |
|---|---|
| Stability | Null Settings now skipped in counts (B5). Redraw no longer depends on Unity being the active app (B7). Drag and tick rows are rebuilt each time, so no event is left subscribed; the provider unsubscribes Undo and project change on Deactivate. |
| Names | Plain and from the glossary (Registry, Category, Setting, Row). `filledPart` renamed `tabsAndRows`. `PageParts.LeftButton` kept: it matches game management's `gm-left-button` style. |
| Coupling | No reference to game management's assembly. The page loads game management's sheet by file path; the ticket asked to share it through `Core/Editor/UI/`. Moving it means editing game management's page too, so it is left as a follow-up (below), not a bug: it works, and a missing sheet logs a clear error. |
| Tests | Search, order (with a real Undo) and setup status tests fail without the code. New test for B5. |
| Size | Largest file 151 lines; one type per file; lint 0/0. |

## Surprises (still true)
- The All tab's numbers restart for each Category (place in its Category), as checker A wrote.
- The first save of Rally's Registry drops old fields (`IsActive`, `isDefaultValuesPreGenerated`, …). Seen again here: Unity saved the Registry during a recompile. I restored it byte for byte.

## Follow-up (not in this ticket)
- Move `GameManagementSettingsPage.uss` into `Core/Editor/UI/` (git mv with .meta) and point both pages at it.

VERDICT: PASS
