# 02 Core cleanup: build notes (builders, parts 1 and 2)

## Built
Rows 1-11. Part 1: one face, optional hooks, constructor defaults, Save Keys, resolution "w x h", catalog bugs, IsAvailable,
OptionsSetting, typo folders. Part 2: Rally's Registry moved to Rally (`Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset`,
GUID bb1fb79c kept, bytes identical); library `Modules/Settings/SettingsRegistryTemplate.asset` (new GUID, library Settings only,
no mixer groups); Lab `Assets/SaveSystemLab/Settings/LabSettingsRegistry.asset` used by `Settings Lab.unity`; Rally `RunTimerSetting` = constructor.
Two load bugs found in Rally Play and fixed: (1) Manager built its list in Awake, early callers got null, save never restored;
(2) after the lazy fix, Graphics Preset's Initialize asked the Manager again and the list was rebuilt forever (Editor froze).

## Commits
Library main: 7d607eb6, d4a8ca82 (Registry out, template in), 46f3cd96 (list on first use), ad74ddce (store before start). Not pushed.
Rally main 045ea3011 (Registry + RunTimerSetting). Rally's library clone is checked out at ad74ddce (pointer not committed: owner's).
Lab acf881f (Lab Registry + Settings Lab scene).

## Checked
- TEST: 18/18 EditMode pass in the Lab (new: ManagerFindsASettingBeforeItsAwakeRuns). Lint clean since 7d607eb6.
- BUILD: Lab and Rally compile clean (Assembly-CSharp newer than RunTimerSetting.cs).
- PLAY (Rally, from ManagerBootScene, real shipped save copy): all 31 Settings in the v1 SettingsProfile.json come back unchanged
  (incl. CarVolume, RunTimer, ControllerVibration, AdaptiveTriggers); second Play mode keeps them; no [Settings] error in console;
  Registry loads from its new Rally path. Save files restored byte for byte after; owner files hash-equal.

## Not checked
- UNVERIFIED: the full Rally settings walk through the menu by keyboard/gamepad (change values, levels 2 and 9, delete save).
  Steps: PIPELINE "The Rally settings walk".
- UNVERIFIED: no red run for the two load-bug fixes (the Rally console NullReference and the freeze were the red).
- UNVERIFIED: no test for the rebuild loop (needs a Setting that looks up another while starting). PlayMode tests not run.
- NEEDS BUILD: Rally build walk (checker).
- Resolution still saves as index 0 in Settings.json until the value changes (only written on change).

## Surprises
- Everything in part 1's list, plus: Settings are now started the first time anything asks the Manager, not in Awake.
- Lab's `SettingsTestScene` has no Settings Manager; the Lab copy is used by `Settings Lab.unity` instead.
- The template's audio Settings have empty mixer group lists (Rally's mixers aren't in the library).
- Rally console shows a save-system error: Achievements v1->v2 has no upgrade step (not Settings; already there).

## Decided without you
- Template keeps only AbstractPixel.Settings types (Rumble's two left out: Rumble is a separate module).
- Lab files committed in the Lab (not library files); Rally's submodule pointer left uncommitted (owner's file).
- Rally Editor restarted twice with `unity close --force`; "Recovering Scene Backups" answered No (Play-mode only).

## Repo state
Library main ad74ddce + this notes commit; RUN-LOG.tsv (orchestrator's) and SaveSystem .meta files untracked as before.
Rally: owner files unchanged; ` m LocalPackages/AbstractPixelLibrary` (now ad74ddce); 62 Unity-made untracked .meta files in
Rally's library clone moved to scratchpad `rally-untracked-backup` (git tracks them in the new commit).
