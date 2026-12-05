# 09d handoff: Settings onboarding in its own window

## Result
Ticket 09d is done. Checker B gave VERDICT PASS (CHECK-REPORT.md, last part). Settings setup now runs in its own window,
"Set Up Settings", on the same base as the Save and game management windows. The Settings Page keeps editing Settings and
shows one "Open Settings setup" button when there is no Registry. Both onboarding orders still end with one Settings copy.
Map row 09d says done. The Lab Editor was blocked by an owner "save scene?" box, so every check ran in GmStrangerTest
(Unity 6000.7.0b4, Unity 6.7 beta).

## What you can do now
See OWNER-SUMMARY.md, section "What you can do now".

## Surprises
- Default folder is `Assets/Settings`. In the URP template that folder already holds the render pipeline assets, so the
  Settings files land next to `PC_RPAsset` and similar. Ticket 09 asked for a new folder each time.
- The Ultra page adds Ultra as soon as it is shown. There is no button for it.
- Run again on the Ultra page adds Ultra if it is missing.
- A second Fill Rows press now says "Every tab already has its Rows. Nothing was added."
- Settings Page card 1 gains "Run Settings setup again" when a Registry exists.
- The window opens by itself on first import, once per session while there is no Game Copy (same rule as Save and
  game management). The scene system's setup window also opens by itself in this project.
- Game management's own copy has empty tabs until Fill Rows. The window's page 4 fills them.

## Verification
- Verdict: PASS (checker B, 2026-12-05). Verified code at library commit c77699c8. Report and verdict recorded in
  commit ddd28a54 (report files only, no code change after c77699c8).
- Counts: PASS 6 (rows 1 to 6), UNVERIFIED 0, NEEDS BUILD 0, OWNER 1 (row 7: clip exists, owner to watch).
- Tests: Settings EditMode 154/154 with game management's copy in the project (checker B). Before the B3 fix it was 146/152
  in that state. Clean project: 152/152 (checker A).
- Compile: GmStrangerTest 6000.7.0b4 0 errors after c77699c8 (checker B). Lint: Settings 25 files, 0 errors, 0 warnings.
- Real input: checker A used real clicks and keys through gi-helper.ps1.txt (refuses unless GmStrangerTest owned the
  window). Windows Security (PickerHost) layer was never touched; windows were moved to the second screen.
- Stills: `stills/ca-r*` (checker A) and `stills/cb-*` (checker B, after the B1 and B2 fixes).
- Clip: `videos/09d-settings-setup-clean-to-play.mp4` (480p, 35 s). It is from before the B1 and B2 fixes: it shows the
  old rail and the old last-page text. Not re-recorded.

## What changed
- Settings: `Editor/Onboarding/SettingsOnboardingWindow` on the shared `OnboardingWindowBase`, six pages in
  `Editor/Onboarding/Pages`, menu Tools > External Project Tools > Settings > Set Up Settings. Auto-open rule in
  `SettingsOnboardingAutoOpen`. `CreateSettings.Make(folder)`, `CreateSettingsResult`, `Summary(result, rowsFilled)`.
  `RowFiller.FillEveryTabOfPrefab` is shared by the window and the Settings Page.
- The old "ask for folder and make" dialog (`AskForFolderAndMake`) is removed.
- `GameCopyMaker.SearchFolders` (default WHOLE_PROJECT). The three test classes narrow it to their temp folders.
- Settings README.md and GLOSSARY.md name the window and its menu item. No in-editor docs page exists for Settings.
- Developer effect: Settings.Editor may reference EditorModules.Onboarding (asmdef allowlist). Own small UXML/USS with
  class prefix `settings-ob-`, copied in shape from Save's shell.

## Repo and editor state
- Library (LocalPackages/AbstractPixelLibrary): branch main. Code commits 4ab1fc7e, a373c31a, 35dc93af, 4b011fd8,
  c77699c8, ddd28a54. Hand-off commit adds HANDOFF.md, OWNER-SUMMARY.md, Wayfinder/map.md, Wayfinder/RUN-LOG.tsv (hash in
  the report). Not pushed.
  Uncommitted, not 09d's: GameManagement Samples `Minimal Game.unity`, `06-upscaler-fps-reset/PROMPT-checker.md`, and
  untracked metas and files from SaveSystem C2 to C4 and GameManagement Tools.
- Lab (Abstract_Pixel_Lab): branch main, HEAD 542b5d3. Modified: `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset`,
  `ProjectSettings/ProjectSettings.asset`, library pointer. Untracked: `Assets/_Recovery/` and its meta. Not recorded
  whether these are 09d's. The Settings Lab scene has unsaved edits behind the "save scene?" box; they are the owner's.
  The builder walked the flow into `Assets/__09dProbe` and says it restored the Lab, but its Editor was blocked afterwards,
  so the restore was not confirmed in the Lab.
- Rally (ProjectRallyShift): branch main, HEAD b6b60aba6, 40 changed paths, none recorded as 09d's. Library pointer not
  moved by 09d. Rally not checked (Editor-only change).
- GmStrangerTest: restored from `ActiveProjects/GmStrangerTest-09d-backup` by checker B. Manifest back to its earlier hash.
  Editor closed and reopened by CLI.
- Lab Editor: still open with the "Scene(s) Have Been Modified: Settings Lab" box. Owner to choose Save (keeps the scene
  edits). Do not discard.

## Decided without you
- Auto-open rule copied from Save and game management (once per session while no Game Copy).
- Rail text is styled in code (`PreviewLine`, `PreviewPath`), because the window owns the rail and the page USS never reaches it.
- `SearchFolders` defaults to the whole project, and tests narrow it (checker B). Keeps the real search unchanged.
- Game management texts still say "Create Settings" (its first step's button name); left alone.
- Duplicated helpers (`Note`, `PreviewLine`, `PreviewPath`, `ButtonRow`) in Save and Settings pages are left as they are.
  Checker B noted they could move to the shared page base later (not a fail).

## Not done / not verified
- Row 7 clip (OWNER): clip is stale (old rail, old last-page text). Steps: re-record in a clean GmStrangerTest project
  (Play to the finished menu) if the owner wants the current look; otherwise watch the existing clip knowing it predates B1
  and B2. Ticket 16 (owner walk) is the carrier.
- F-A (small): "All set" still lists "Pause key: add your Pause action to Toggle input actions" after setup filled it. Not
  fixed by 09d. Carried to ticket 13. Steps: GM Onboarding Window, "All set", `OnboardingPlan.ToDoItems`/`StillYoursSteps`.
- F-B: "All set" says no menu needs work while copied Settings tabs are empty until Fill Rows. 09d's B1 fix changed the
  last page text, and page 4 fills Rows, but it is not recorded that F-B is closed for the game management path. Carried to
  ticket 13 to confirm.
- F-C and F-D (keyboard opens Settings and Main Menu/Pause with nothing selected): ticket 17 decision, unchanged.
- Lab project not compiled or tested by 09d: the Editor was blocked. The Lab state is not confirmed after the builder's walk.
- Not checked: the Lab's own Settings tests (same reason).

## Traps found
- The Lab "save scene?" box blocks the Lab Editor. Restarting it through the CLI drops the unsaved scene edits. Ask the owner.
- Real clicks reach Play only after the Game view gains focus; click another Editor panel first.
- The Windows Security (PickerHost) layer covers the main screen. Never focus or type into it; move windows to the second screen.
- Never use Windows screen capture. Stills come from the Unity Editor (Game view).
- Stage library files by path only: many unrelated changes are in the repo.
- A Settings folder under `Assets/` can collide with URP assets already there (`Assets/Settings`).

## Next session
- Next per Wayfinder/map.md: 09c (empty Controls tab, fully set up) and 17 (keyboard and controller navigation, starts with
  the B5 keyboard tab bug in tickets/17-controller-navigation.md). Both are open and can run now, one at a time, because
  they share the Editors. 19 waits on 17. 18, 10, 11, 12, 13, 14, 15, 16 are open after that.
- Run `bash LocalPackages/AbstractPixelLibrary/Modules/Settings/AgentContext/Tools/next_ticket.sh --all` from the Lab root.
- Do not redo: the window's six pages, Create Settings reuse, the auto-open rule, B1 to B3 fixes, the README.
- Carry into later work: F-A and F-B (ticket 13); F-C and F-D (ticket 17).
- Nothing half set up: GmStrangerTest is clean and closed. No scratch scene is left in any project. The Lab Editor box is
  still waiting for the owner.
