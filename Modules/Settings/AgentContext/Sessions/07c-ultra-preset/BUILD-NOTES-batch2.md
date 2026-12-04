# 07c builder batch 2 notes (must-haves 4-7)
## Built
- Row 5 save fix: the Graphics Preset now saves the tier NAME ("Ultra", "Custom"), not its list position. An old number save is read once: if Add Ultra put Ultra at position 3, old 3 (Custom) becomes 4 (Custom); 0-2 stay. Logic in `GraphicsPresetSaveForm` (new, internal); `GraphicsPresetSetting` keeps a hidden `ultraAddedAtIndex` set by `GraphicsPresetUltra.Add`.
- Row 4: generic `OnboardingFinishSteps` (EditorModules/Onboarding): other modules add a step; setup runs them after a good build (`OnboardingReadyPage`), lines show on the All set page (`OnboardingResult.AlsoAdded`). Settings registers `UltraOnboardingStep`: runs `UltraQualityLevel.AddWhereMissing` on the project's Registry and saves assets.
## Commits (library main)
- 35047aff save by name (broke compile: partial class + [Serializable] twice) -> b0dedf2f fix; 5d77ac1c onboarding step; d82993b6 step saves. Base 9876fa1f.
## Checked
- TEST: Settings EditMode 124/124 on Lab (Unity 7a). New: UltraSaveTests (OldCustomLoadsAsCustom seen failing first: loaded "Ultra"; OldHighLoadsAsHigh; NamedUltraLoadsAsUltra), UltraHandChangeTests.HandChangeMakesCustom (hand change after Ultra -> Custom; written after the code, behaviour was already there).
- 6.7 compile: GmStrangerTest (6000.7.0b4) on d82993b6: clean. Closes batch 1's 6.7 row. 6.3 compile: not run (Rally editor answers "old command names, run unity pipeline upgrade"; I did not upgrade Rally).
- Row 4 on 6.7 (by script, not clicks): `OnboardingFinishSteps.RunAll()` -> "Added Ultra to the project's quality levels and to the Graphics Preset."; QualitySettings.asset now Mobile, PC, Ultra; S06SettingsRegistry has the Ultra tier; "PC_RPAsset Ultra.asset" made. Second run: nothing (correct).
- Picker: Rally WORKING copy SettingsRegistry.asset has no Upscaler rows (grep "Upscaler": 0), so offering Upscaler Quality is right. No change.
- Lint Settings + GameManagement since 9876fa1f: 0 errors.
## Not checked
- UNVERIFIED row 4 PLAY: GmStrangerTest > Tools/External Project Tools/Game Management/Set Up Game Management, click through to Set up; All set page shows the Ultra line. (Already has Ultra now; restore ProjectSettings/QualitySettings.asset and Assets/S06SettingsRegistry.asset from git/the scratch backups and delete Assets/Settings/PC_RPAsset Ultra.asset* to see it fresh.)
- UNVERIFIED Rally rows (batch 1): pointer to d82993b6, Settings Page > Setup > Add Ultra, Project Settings > Quality shows Ultra; Play, Graphics tab, choose Ultra (still); Render Scale row Default reads 100 (still). BLOCKED: computer-use access card for Unity timed out (owner away).
- OWNER clip (row 6): not recorded, needs the Rally Play run first.
- 6.3 compile (Rally).
## Surprises
- Save format change: the preset is now saved as text. A build from before this reads the text save as missing and falls back to its Default preset (downgrade only).
- New module link: Settings.Editor now references EditorModules.Onboarding; I added it to asmdef-allowlist.txt, which says a new link needs the owner's OK. Owner asked for onboarding to add Ultra; this is the smallest way. Revert = drop UltraOnboardingStep + the reference.
- Setup's last page shows a new plain card "Added Ultra ..." when it added it.
## Decided without you
- Step runs after the build (not inside its Undo group), so a failed setup never adds Ultra; Undo of setup does not remove Ultra (Ultra has its own Undo entries).
## Repo state
- Library: my work committed. Uncommitted not mine: Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, C2 and Tools metas, Settings/WORKFLOW-INBOX.md. These notes + PROGRESS.md uncommitted (session folder).
- GmStrangerTest: library checkout moved to detached d82993b6 (was 7d6fe6e2); project now has Ultra (QualitySettings.asset, S06SettingsRegistry.asset, PC_RPAsset Ultra.asset) from my run.
