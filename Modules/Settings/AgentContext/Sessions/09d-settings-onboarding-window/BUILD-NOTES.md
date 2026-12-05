# 09d builder notes (batch 1)
## Built
- `SettingsOnboardingWindow` on the shared `OnboardingWindowBase` with steps rail and welcome; menu
  Tools > External Project Tools > Settings > Set Up Settings. Six pages in `Editor/Onboarding/Pages`.
- `CreateSettings.Make(folder)` + `CreateSettingsResult` + `Summary`: one path for window and old button; the dialog path
  (AskForFolderAndMake) is gone. `RowFiller.FillEveryTabOfPrefab` shared by card 5 and the Fill Rows page.
- Settings Page card 1: no Registry -> one button "Open Settings setup"; with one -> Select, Add Ultra, Run setup again.
- `SettingsOnboardingAutoOpen` (same rule as Save/GM: once per session while no Game Copy). README.md (new), GLOSSARY.
## Checked
- TEST: Settings EditMode 152/152 (CreateSettingsSummaryTests, SettingsOnboardingTests new; SetupStatusTests wording
  updated on purpose) - run before the lint fixes.
- LOOK: stills/0-welcome, 1..6 page + rail: whole flow walked in the Lab into Assets/__09dProbe, Finish closes.
  Lab restored after (probe folder, Ultra level, PC_RPAsset Ultra, Preloaded Assets).
- Lint Settings 0 errors; GameManagement no new errors.
## Not checked
- UNVERIFIED compile after lint fixes (renames, SetupCard split, SettingsFolderCheck, own button helpers). Editor blocked
  by "Scene(s) Have Been Modified: Settings Lab" modal; closing it was refused by the permission check. Steps: dismiss
  it (owner's scene edits - do not discard), recompile, run Settings tests.
- LOOK row 3 card 1 still. Fill Rows button on page 4 not pressed in the walk. PLAY rows 4 and 7: checker.
## Surprises
- Settings had no README and no in-editor docs page; I wrote a short README. No docs page made.
- Card 1 gains "Run Settings setup again". Messages that said "Press Create Settings" now name the setup window.
- Run again: the Ultra step adds Ultra if missing when shown (as ticket 09's found-copy path did).
## Decided without you
- Allowlist: Settings.Editor may reference EditorModules.Onboarding (the ticket needs the base). Dropped Core.Editor.UI.
- Own small UXML/USS copied from Save's shell (class prefix settings-ob-), as GM and Save each have their own.
- Game management texts still say "Create Settings" (its first step's button name); left alone.
## Repo state
See commit; unrelated changes left: GM Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, SaveSystem C2 metas (not mine).
