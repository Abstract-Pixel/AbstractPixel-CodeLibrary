# Check report: 03-one-change-path, part A (2026-12-03)

## Passes
1. State: library main 4ea99b67 (code 7c878e3f), Rally clone on 7c878e3f, both Editors ready. Owner hashes taken before and after: unchanged (Lab and Rally).
2. Compile Lab and Rally clean, lint clean, EditMode 31/31, PlayMode 6/6.
3. Rally settings walk steps 1 to 5 with the virtual gamepad (CHECKS.md rows rally-walk-*), plus the slider drag write count: one write for a 3 s drag.
4. Search: no SettingsManager in any Lab or Rally scene or prefab.

## Found and fixed
None needed.

## Surprises and notes (no bug list entry)
- Deleting only `Global/Settings.json` does not give Defaults in Rally: the save system loads `Backups/Global/Settings.json` and warns once. This is the save system's own recovery, not this ticket. The walk's step 5 must move the backup aside too.
- Right after the Graphics Preset dropdown closes, d-pad down did nothing for about 1 s; after a 2 s pause it worked. Not sure if new; the Display dropdown did not show it.
- Motion Blur 0 turns the overlay off, so a level's own blur (Level 7: 0.5) still shows. Looks older than this ticket; owner may want 0 to mean "no blur".
- Render Scale label shows "2%" for 1.5 and "1%" for 1.1. Same in the 2026-11-22 still, so older than this ticket.
- Unrelated console errors in every Rally Play: Achievements save at format 1 with no upgrade step; Steam closed.

## Still open
- Rally build walk (BUILD row): not run. Context reached the wrap point.

## Handover
Next checker: do only the Rally build walk (PIPELINE.md "The Rally build walk", plus the ticket's build rows: no Settings Manager object in the player, Settings from the first scene, WhenLoaded after read, slider drag writes at most twice). Back up Rally fonts and materials first (TRAPS.md). The real save is at its pre-check state; a copy is in `Lab/Logs/settings-03/save-backup` with `hashes.txt`. Scenarios used here are in `check-a/scenarios` (copy into Rally's `AgentScripts/Probes/Scenarios` to rerun; remove after). Then part B (review, close).

# Part B (2026-12-03)

## Rally build walk
PASS. Details in BUILD-WALK.md: no Settings Manager object in the player, Settings loaded in the first scene, a 4 s
slider-style run of Set calls wrote the file once, a change right before quit was saved, every value back after
relaunch, Player.log clean. Owner save and owner asset files restored with matching hashes.

## Review (section 5)
- Names match the glossary (Setting, Registry, Defaults, Loaded, Row).
- No duplication: the start copies SaveStartup's pattern; all save calls sit in SettingsSaveAdapter.
- Interface depth: SettingsActions has the small daily calls (Get, Set, WhenLoaded, ResetToDefaults); the rest is internal.
- Events: ForgetListeners clears OnSettingsLoaded, AnySettingChanged and WhenLoaded callbacks at Play start; Stop unregisters the save adapter and destroys the runner.
- Small note, no change: if one WhenLoaded callback throws, later ones in the same list do not run (plain multicast delegate). Same as any C# event; not worth code now.

## Close
Every row PASS; no open bug; stale check clean (code unchanged since 7c878e3f).

VERDICT: PASS
