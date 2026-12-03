# C3 batch 2 build notes (rows 4, 5, 7)
START-READ: 95k. Stopped at 258k (past WRAP_AT 250k): handover below.

## Built
- Save onboarding: `Editor/Onboarding/` (window, context, auto-open, 5 pages on one UXML shell + USS). Steps: Create config, Save files (add your own), Autosave, Readable files, All set. Menu: Tools/External Project Tools/Save System/Set Up Save System; "Run setup again" button on the settings page Config card; "Set up Save System" button in Problems when no config.
- Shared framework: `OnboardingStepsRail` (steps list, ticks, live preview), `UseStepsRail` on the window base, `Title` and `BuildPreview` on pages. Off by default: Game Management unchanged.
- Logic with tests: `SaveConfigFolderCheck`, `CustomSaveFileAdder` (8 tests). `ConfigFieldFactory` shared by the page and onboarding.
- New asmdef reference: SaveSystem.Editor -> EditorModules.Onboarding (the shared window).

## Checked
- TEST: SaveSystem EditMode 503/503 (tests written with the code, not seen failing first). Compile clean. Lint 0 (14 files).
- Row 4 LOOK PASS: stills/ob-s1 (step 1), ob-s2 (2), ob-s3 (3), ob-s4 (4), ob-s5 (5), ob-sheet; run-again view ticks steps. Real mouse clicks (Create config, Next, toggle). Config made in Preloaded Assets (State: DebugDataBase SaveSystemConfig).
- Row 5 PLAY PASS: typed "Ghost Runs" (value set, not key events), real click Add save file: GameSaveFiles.cs got `GhostRuns`, compiled, window came back on step 2 listing it. stills/ob-s2b, ob-sheet.
- Row 7 LOOK partly: rail, ticks, live preview on every page (stills). Sizes: stills/ob-l480, ob-l760, ob-l1200, ob-sizes (read 480 and 1200).

## Not checked
- Game Management unchanged (row 7): UNVERIFIED. Steps: run C2's `Sessions/C2/OnboardingStillAfter.cs.txt` pages (index 0 and last) and hstack with `Sessions/C2/stills/after-*.png`.
- "Run setup again" click on the settings page: UNVERIFIED (button added; same Open call as the menu).
- Finish click, Back, and Undo on the onboarding fields: UNVERIFIED. 480 footer is below the screen at 2x (window taller than the screen); footer seen at 760.
- Row 6 onboarding header: floppy + accent shown (ob-s1); GM-style docs header unchanged.
- 6.3 / 6.7 compile not run (no new version-only APIs).

## Surprises
- Step 1 makes the config on "Create config" (not at the end) because step 2 edits it and compiles. A run again then starts at step 2.
- "Step N of M" counts only shown pages (Step 1 of 4 on a run again) while the rail lists 5: framework behaviour kept.
- Back is off on step 2. A "Do not open this setup by itself again" switch is on step 1.
- Auto-open: once per session while the project has no config (never in batch, Play or tests).

## Decided without you
- Save pages use one shared UXML shell and own `save-ob-*` styles (the GM styles are not shared).

## Handover
- Next: the two UNVERIFIED rows above, row 6 onboarding header check, then Lab state check (ProjectSettings Preloaded list, Assets/SaveSystem/GameSaveFiles.cs, config hash 371a5cda).
- Lab was restored after my run: config, GameSaveFiles.cs and Preloaded list match the backup (scratchpad backup/hashes.txt).
- Probe: scratchpad ObProbe.cs (Hide/Open/Click/Grab/Unhide). Pitfall: pass `--args` as a JSON array and use `pwd -W` paths for Grab.
