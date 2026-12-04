# 07c builder batch 1 progress
Start size: not read at start (first get_usage at 166k after the work). Biggest reads: GraphicsPresetSetting.cs, Settings registry template, test run output.
- 08b fix: slider Defaults show display number: DONE (8ef13cfa)
- 08b fix: picker offers only missing types: NO CHANGE NEEDED (Rally Registry has no UpscalerQualitySetting)
- Row 1 Ultra tier: code + TEST DONE; Rally PLAY not done
- Row 2 Ultra value per Setting: TEST DONE; LOOK still not done
- Row 3 Add Ultra action: code DONE; Rally run not done; ctx 166k
# batch 2 (start 9876fa1f, start size not read; first get_usage 151k)
- Row 5 old Custom save loads as Custom + hand change sets Custom: DONE (35047aff, b0dedf2f); ctx 151k
- Row 4 onboarding adds Ultra: DONE in code (5d77ac1c, d82993b6); run on GmStrangerTest 6.7 by script, real clicks UNVERIFIED; ctx 190k
- Picker check on Rally working copy: NO CHANGE (no Upscaler rows in working copy either)
- Rally Add Ultra + Play Graphics tab, slider Default still, owner clip: BLOCKED (no Unity input access, card timed out); ctx 195k
