# C3 batch 1 build notes (rows 1, 2, 3, 6, 8)
START-READ: 98k (above START_MAX 80k: the session started with the memory files and system prompt)

## Built
- Project Settings > Abstract Pixel > Save System (`Editor/Settings/SaveSettingsProvider.cs`): header, Problems, Config, Save files, Autosave, Save file format, Game profiles, Tools.
- Problems logic: `ConfigProblemFinder` (tested), `ConfigProblemFixes` (words + fix per problem), plus the existing SetupCheck problems with Ping.
- Shared: `Core/Editor/UI/ModuleHeader.cs` (accent strip, tint, icon, title). Save: `FloppyDiskIcon` (drawn in code), `SaveSystemBranding.Accent` (page and docs use it).
- Moved the save file list controls out of the config inspector into `SaveFileListControls` so the page and the inspector share them (no copy).
- Docs: "Config fields" now points at the page, new image `save-system-settings-page@2x.png` (old config-inspector image renamed with git mv).

## Checked
- TEST: ConfigProblemFinderTests 5/5; whole SaveSystem EditMode 495/495. Written with the finder in the same step (not seen failing first).
- Row 1 LOOK: stills/c3-l480, l760, l1200 (read 480 and 1200). No approved C1 settings-page still exists in the repo; I matched the Game Management cards. PASS with that limit.
- Row 2 LOOK: stills/c3-pair-np, -res, -none, -two (before above, after below). Fix buttons clicked with real mouse events. PASS.
- Row 3 PLAY: stills/c3-pair-undo; toggle by mouse, asset file 0 -> 1 on disk, Edit > Undo -> 0 again. PASS.
- Row 6 LOOK: page header has icon + accent (stills). Docs use the same accent via SaveSystemBranding; docs tab icon is the built-in save icon (unchanged). Onboarding header comes in batch 2.
- Row 8 LOOK: stills/c3-docs760 (section at 760 px, image sharp at 2x).
- Compile clean, 0 errors.

## Not checked
- Run setup again button: needs the onboarding (batch 2).
- Page does not refresh when Preloaded Assets are edited in Player Settings; it refreshes on Check again, Undo, any project change.
- Unity 6.3 / 6.7 compile (no new version-only APIs; Painter2D and generateVisualContent are in 6.0+).

## Surprises
- Tools > Create Config stays (runtime messages and many docs pages name it). The page offers a second way.
- `SaveSettingsToolsCard` repeats the Tools menu actions (Save All, Load All, folders, delete). The menu items stay.
- SetupProblemsWindow kept: the Play guard still opens it before play.
- "Keep this one, trash the rest" moves the other configs to the trash after a confirm dialog.

## Decided without you
- Page layout copies the Game Management cards because no C1 settings still exists.
- Config card is read-only (the config is found, not picked).

## Repo state
- Committed on library main by path. Not mine and untouched: C4 stills, ORCH-STATE.md, RUN-LOG.tsv, DocsWindowTests.cs, C2 .meta files.
- Lab churn reverted: ProjectSettings.asset (Preloaded list restored), SaveSystemConfig.asset.

# Owner polish (2026-12-03)
Built: welcome screen in the shared Onboarding framework (opt-in `CreateWelcome`; Save uses it, Game Management does not); pill takes a module icon and colour (Save: floppy, Save green); window opens 820 x 640; footer count matches the rail ("Step 2 of 5", read from the window); numbered sections 1-5 on the settings page; generic `Core/Editor/UI/HeaderListView` (header with arrow, count, + and -; row numbers) used by the settings page and the config inspector.
Checked: LOOK stills/polish/welcome-v2.png and settings.png (read both). TEST: SaveSystem 503, Onboarding 8, Docs 106 pass. Footer text read as "Step 2 of 5" by script (no still: the footer fell off screen at 2x).
Not checked: Undo/dirty on the new list by real input (no still); Game Management onboarding has no EditMode tests, it only compiles unchanged; lint script found no files (ran `--since HEAD`); Unity 6.7 compile. Row number sits mid-row, not top-aligned.
Owner changes during the run: no big floppy on the welcome, pill green, narrower window.
