# 07c builder batch 1 notes
## Built
- Slider Default on the Settings Page row and on the opened Setting marker shows the menu number (`SliderDisplayText`): Render Scale/volumes show 100, not 1.
- `UltraTier` (Runtime) builds Ultra from High. Per Setting: Shadow/Lighting/Terrain max(High,2)=High; Texture 0 (Full); Hardware AA max(High,4x MSAA); Software AA SMAA High; Render Scale max(High,1.0); Motion Blur and any other mapping keep High's value. Upscaler Quality is not a mapping: `UpscalerQualityModes.ForPresetLevel` gives Ultra Native (4 tiers: Low Performance, Medium Balanced, High Quality, Ultra Native).
- AA choice: SMAA High + MSAA 4x. TAA is the sharpest, but it smears the menu over the moving game (menu ghosting), so it was left out.
- `GraphicsPresetUltra.Add` puts Ultra before Custom (Custom index +1). `GraphicsPresetSetting` gets `CustomTierIndex`, `ReplaceTiers`, internal `PresetCount`.
- `UltraQualityLevel.AddWhereMissing(registry)` (Editor, and an "Add Ultra" button on the Settings Page Setup card): adds the "Ultra" Unity quality level copied from the highest one (shadow res, cascades, pixel lights, aniso, LOD bias raised, full textures), with Undo. It also makes its own URP asset copy "<name> Ultra.asset" (shadowmaps 4096, MSAA 4x, shadow distance >=150, render scale >=1) and adds the preset tier. It returns one line for onboarding (row 4).
## Commits
- library 8ef13cfa (base fd5d283c)
## Checked
- TEST: Settings EditMode 120/120 pass, new: UltraTierTests (4), SliderDisplayTextTests (2). Compile clean on Lab (Unity 7a16). Lint 0 errors.
## Not checked
- UNVERIFIED Rally PLAY row 1: update Rally's library pointer to 8ef13cfa, open Rally, Settings Page > Setup > Add Ultra, check Project Settings > Quality shows Ultra (row 3) and the Registry preset lists Low/Meduim/High/Ultra/Custom; Play, Graphics tab, choose Ultra: no errors, rows show Ultra values; still of Graphics tab (row 2 LOOK).
- UNVERIFIED the slider Default display in the Page (LOOK): open Rally Settings Page, Render Scale row Default should read 100.
- UNVERIFIED 6.3/6.7 compile (only Lab 7a compiled). No new APIs used beyond SerializedObject/AssetDatabase.
- Asset copy (URP asset) has no Undo: Unity can't undo asset creation; the quality level and Registry change are undoable.
## Surprises
- With 4 tiers, High now gets Upscaler Quality "Quality" (was Native with 3 tiers), because Ultra takes Native.
- Save risk for row 5: an old save holding Custom (index 3) loads as Ultra once Ultra is inserted at 3. Must be handled in the row 5 builder.
- Setup card has a new "Add Ultra" button; result is logged to the Console.
## Decided without you
- Picker fix: no code change. Rally's committed SettingsRegistry.asset has no UpscalerQualitySetting row (33 types listed, checked), so offering it is correct. 07b may have added it only to the library template.
- Ultra values are fixed per known Setting type; unknown game Settings copy High.
## Repo state
- Library: AgentContext session folder files uncommitted (these notes); unrelated pre-existing changes (Minimal Game.unity, 06 PROMPT-checker.md, RUN-LOG.tsv, C2 metas) left alone, not mine.
