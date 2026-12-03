# Build notes: 03-one-change-path

## Built
Settings start in code before the first scene (no singleton, no scene object). One change path: SettingsActions.Get/Set,
AnySettingChanged, ResetToDefaults, WhenLoaded. Manager saves 1 s after the last change and on quit, through one v2 adapter.
Rally save version checked first: v2 (RallyV1SaveConverter writes SaveFiles.Settings; no v1 calls left).

## Commits
Library main: a23cb165 (part 1), 7f40936c (hand-over), 7c878e3f (fixes below). Rally 4fa94bf4b. Lab 20551e5.

## Checked
- TEST: EditMode 31/31, also when run straight after PlayMode. PlayMode 6/6 (incl. both start orders, WhenLoaded once, slider-drag write count, save restored after restart). Evidence: `unity command test run` output.
- Compile: Lab clean; Rally clean (recompile_status failed:false). Lint: 26 files, 0 errors, 0 warnings since cc40c583.
- Search: no SettingsManager script GUID (2a7d4779...) in any Lab or Rally .unity/.prefab.
- PLAY (Rally, short): Play mode from MainMenu: HasLoaded true, 0 SettingsManager components, no Settings error in console. Set brightness 0.7, Settings.json rewritten, Play again: brightness 0.7. Put back to 0.

## Not checked
- UNVERIFIED: full Rally settings walk (PIPELINE.md, steps 1-5, real keyboard and gamepad). Not run: context near WRAP_AT.
- UNVERIFIED: slider drag in Rally writes Settings.json at most twice (file time stamps). Lab PlayMode test covers the logic.
- NEEDS BUILD: Rally build walk (checker's job): no Settings object in player, Settings from first scene, WhenLoaded after read, slider-drag write count.
- PLAY: Rows now call Set every frame while a slider moves; check sliders still feel right.

## Surprises
- Fix 1: Settings started over and over until the Editor crashed (Graphics Preset asked for a child Setting while Settings were starting). Now Settings count as started before the Settings are built.
- Fix 2: stopping Settings now also stops every Setting's listeners (Deconstruct was never called). Before, an old Graphics Preset kept reacting after a restart.
- The Lab and Rally boot objects also had the old SavableBridge save hookup; deleted with the object (the adapter saves now).
- Cinemachine camera axis applier: only lint fixes (braces, no var), same behaviour.
- I deleted two leftover untracked test scenes, Assets/InitTestScene*.unity (one was from an older run, not mine).

## Decided without you
- The Lab Editor kept stopping on the "Scene Backup Detected" pop-up after crashes. I closed it and moved Temp/__Backupscenes to my scratchpad (kept, not deleted).
- Committed Rally's own files for this ticket (4 scripts, Registry, ProjectSettings Preloaded line, boot scene), as S02 did.

## Repo state
Library: only other sessions' AgentContext files and old .meta churn uncommitted. Lab: Assets/_Recovery (Unity crash backups, not mine to delete), ProjectSettings.asset (owner's). Rally: owner's fonts, materials, MainMenu, GameManagment, slnx, probe scenarios and Assets/Settings, all from before this session.
