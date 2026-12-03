# 06 build notes (builder, part 1 - CONTINUE)
Built: UpscalerSetting (+UpscalerChoices, UrpUpscaler with 6.3 and 6.7 paths), DependencyRule_UpscalerOn, DependencyRule_NoTemporalUpscaler,
FpsCounterSetting (+FpsCounterMode, FrameRateCounter, FpsCounterText, FpsCounterOverlay), ResetCategoryButton, SettingsLog.Info.
Template Registry lists the Upscaler, the FPS counter and both rules.
Commits: a0544b28, cc11b14c (base a1568240).
Checked: compile Lab clean (no new warning) · TEST UpscalerChoicesTests, FrameRateCounterTests pass; Settings EditMode 57/57 · lint 0 errors.
Not checked: UNVERIFIED rows 4-5 not built; Rally compile; Unity 6.7 compile; all PLAY/LOOK/BUILD rows; owner videos.
Unity 7 finding: upscalingFilter exists but is Obsolete; the 6.7 API is on the pipeline instance. Lab has no DLSS package.
Surprises:
- MSAA no longer resets the player's choice to Disabled when a rule turns it off; URP's MSAA goes to off, the choice comes back after.
- Render Scale, while unavailable, sets URP render scale to 1.0 and keeps the player's value.
- "Off" on 6.7 picks URP's unity.auto (bilinear or point), on 6.3 the Auto filter.
- A saved upscaler this machine cannot use logs one info line and falls back to Off.
Decided without you: a dedicated DependencyRule_UpscalerOn instead of configuring the generic int rule (no fragile list index).
FPS counter corner uses Unity's TextAnchor (four corners); text size in pixels at 1080p; both on the Setting in the Registry.
Repo state: Lab library main cc11b14c, my files all committed; other sessions' untracked .meta files untouched.
