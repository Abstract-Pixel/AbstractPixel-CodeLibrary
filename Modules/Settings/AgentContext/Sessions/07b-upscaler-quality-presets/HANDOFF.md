# 07b handoff

## Result
Done and checked. Verdict PASS (checker B, CHECK-REPORT.md). Map row 07b is done. Two parts are still open for the
owner: the template-prefab rows and the GmStrangerTest scroll clip (moved to tickets 18 and 09), and the B1 BroAudio
check in a Rally dev build (NEEDS BUILD). Rally's 07b changes are not committed yet.

## What you can do now
- Graphics tab has an Upscaling group: Upscaler, then Upscaler Quality (greyed out while Upscaler is Off), then Render Scale.
- Graphics Presets Low, Medium, High set the upscaler, the quality word and the anti-aliasing together.
- Hand changes to those rows show Custom.
- Every settings tab scrolls by wheel, bar and controller, and the selected row scrolls into view.
- On an NVIDIA card with DLSS installed, the game picks DLSS. Rally (6.3) picks FSR 1.
- Saved master volume is meant to reach BroAudio after a restart (B1). Not yet checked in a dev build.
Full plain-words summary: OWNER-SUMMARY.md.

## Surprises
- Three presets, not four. The ticket asked for Low, Medium, High and Ultra. Ultra was dropped without the owner: no
  Ultra preset exists. Medium uses Quality (67%), not Balanced. High uses Native (100%).
- High uses SMAA High, not TAA: TAA ghosted the menu text (doubled letters).
- Render Scale stays visible under the Upscaling group (both rows show the same truth; hiding it would hide Custom).
- The Controls tab height was fixed in Rally's prefab (Content Size Fitter unconstrained, height 620), not in code.
- A tab shorter than the scroll area now sits at its top (Display moves up about 28 px).
- Pressing Down on the last row wraps to the top row and the list scrolls back up.
- Pause-menu clips were recorded from Unity Editor Play, not from a dev player.
- BroAudio now starts early only when its SoundManager prefab exists (a project with BroAudio but no prefab got five
  extra Initialize-failed errors per Play).
- Runner gained `mouseScroll` and `mouseDrag` steps (AgentScripts/Probes/Runner).
- Ticket 07's older bugs (Field of View shows 64% for 70, Reset to Defaults text over Horizontal Sensitivity, Low then
  VSync switching Low to Medium) were not fixed here. Only Reset over Sensitivity is recorded as still present.

## Verification
- PASS 13, UNVERIFIED 1, NEEDS BUILD 1, OWNER 2 (of 17 rows in CHECKS.md).
- Verdict: PASS (checker B). Last 07b code commit: d64939d2 (on library main; all 07b commits are ancestors of HEAD).
- Compile: Lab (Unity 7) and Rally (6.3) clean. Lint 0 errors (13 files). EditMode 72/72. PlayMode 6/6 (Lab).
- Play checks in Rally: Graphics presets, Upscaler greying, hand change to Custom, scroll in every tab (wheel, bar, pad),
  pad reveal of the whole row. GmStrangerTest 6.7 DLSS picked on the RTX 5070 Ti.
- BUILD-NOTES.md listed "GmStrangerTest 6.7 DLSS row" as UNVERIFIED. That is superseded by CHECKS.md (PASS).
- Counts: PASS 13, UNVERIFIED 1 (image sharpness), NEEDS BUILD 1 (B1), OWNER 2 (template prefabs MH7/8; owner clip 3).

## What changed
- Code (library): Upscaler Quality Setting (UpscalerQualitySetting, UpscalerQualityModes), UpscalerForCard rule
  (NVIDIA DLSS > FSR 1 > STP; AMD FSR 4..1 > STP; other STP > FSR 1; else Off), PresetUpscaling (Apply and Matches),
  GraphicsPresetSetting sets upscaler and quality, anti-aliasing per preset, TabPanel (the shown tab becomes the shared
  ScrollRect's content), ScrollSelectionIntoView, ScrollRectReveal (shared math), AudioVolumeSetting/BroAudio start fix.
- Assets (library): registry template gets the Upscaler Quality row (greyed while Upscaler is Off) and AA per preset.
- Assets (Rally, uncommitted): SettingsMenu.prefab (Upscaling group, scroll area and bar, Controls height), SettingsRegistry.asset
  (07b rows plus older uncommitted rows not from 07b).
- Developer-facing: a Graphics Preset lookup is now quiet when the Registry has no Upscaler row (Lab Registry has none).
  Tests added: UpscalerForCardTests, UpscalerQualityModesTests.

## Repo and editor state
- Library (`LocalPackages/AbstractPixelLibrary`): branch main, HEAD 0d314723 at hand-off time (other sessions committed
  after 07b). Uncommitted, not from this hand-off: many paths (about 520 entries) belonging to other sessions.
  This hand-off commits only OWNER-SUMMARY.md and HANDOFF.md in the 07b session folder. The ticket 13 edit (see below)
  and the ticket note are uncommitted.
- Rally (`ProjectRallyShift`): branch main, HEAD b6b60aba6. 07b uncommitted paths: `Assets/[1]Project/ProjectServices/Settings/SettingsMenu.prefab`,
  `Assets/[1]Project/ProjectServices/Settings/SettingsRegistry.asset`, `AgentScripts/Probes/Runner/` (InputStepExecutor,
  ScenarioStepDescriber, ScenarioValidator, VirtualInputDevices), `AgentScripts/README.md`, and the library submodule pointer
  (`LocalPackages/AbstractPixelLibrary`, to be moved to a commit containing 07b).
- Rally also has uncommitted paths not part of 07b's work: owner font assets (Exo2 Black/Bold/Regular SDF, TWOFOLD), two skybox
  materials, MainMenu.unity, GameManagment.prefab and others. The checker's Play runs changed the fonts and skyboxes (owner
  files already modified before; no backup was taken in checker A; backups were taken in checker B, none changed after).
  Not recorded whether the other paths changed by 07b. Leave them to the owner.
- Steam closed during checks.

## Decided without you
- Three presets (Low, Medium, High), not four. Ultra dropped. Owner asked for Ultra in must-have 6: see OWNER-SUMMARY decision 1.
- Medium = Quality, High = Native, Low = Performance.
- High uses SMAA High, not TAA (menu ghosting).
- Render Scale stays visible under the Upscaling group.
- Pause-menu clips came from Editor Play, not a dev player.

## Not done / not verified
- UNVERIFIED: image sharpness at each render scale. Reason: clips are 480p. Where carried: CHECKS.md, ticket 13 list.
  Steps: play Rally at Native, Quality, Performance at 1080p; compare a fixed frame.
- NEEDS BUILD: B1 BroAudio volume after restart. Reason: only checkable in a Rally dev player. Where carried: ticket 13 list.
  Steps: build a Rally dev player; set Master Volume 0.5; quit; launch fresh; check BroAudio mixer Master reads -6 dB.
- OWNER: Upscaling group and scroll bars in the library template prefabs (BaseSettingsMenu, GraphicSettingsPanel). Reason:
  rows are nested prefabs only in Rally; outside Rally they load as Missing Prefab (commit 4a901173). Deferred to tickets 18/09.
- OWNER: GmStrangerTest scroll clip (owner clip 3). Deferred to tickets 18/09.
- Owner judgments: doubled-text ghost in the live game; Ultra preset; image sharpness.
- Older from 07 (not fixed): FOV 64% for 70; Reset to Defaults over Horizontal Sensitivity; Low plus VSync change switches Low to Medium.
- Lab Registry has no Upscaler rows; left alone.

## Traps found
- TAA ghosts menu text: the menu draws through the game camera. Do not use TAA on the High preset.
- The library template rows are nested prefabs that exist only in Rally (see OWNER above). Do not add rows there until tickets 18/09 supply placeholders.
- A probe mouse resting over the list makes pad selection jump as the list scrolls. Run pad steps before mouse steps.
- One long run: a bar drag after five wheel notches did not move any tab; two focused runs could not repeat it. Runner timing suspected.
- UpscalerQualitySetting asks SettingsActions.Get for Render Scale: a Registry with Upscaler Quality but no Render Scale logs an error.
- Rally Play rewrites the owner's font and skybox assets. Back them up before Play and restore after.
- Builder note: UseBestForCard on first start uses the placeholder upscaler list before the list is final. Not recorded as checked.

## Hardening list
- Ticket 13 (`Wayfinder/tickets/13-hardening-fixes.md`) has a new section "Carried from 07b" with the UNVERIFIED and NEEDS BUILD rows.
  That edit is not committed (outside the two-file commit).
- WORKFLOW-INBOX.md: no 07b lines were recorded in the session files. None added.

## Next session
- Next ticket per map.md: 08a "Settings Page: setup card and the Settings list" (open, M4). Ticket header says blocked by 07, which is done.
- Start by committing Rally's 07b paths (SettingsMenu.prefab, SettingsRegistry.asset, AgentScripts/Probes/Runner, README) and the
  submodule pointer, but only after the owner has looked at the ghost and decided Ultra. Commit only 07b's paths.
- Do not redo: the vendor rule, the upscaler quality modes, the preset table, the tab scroll, or the Controls height fix.
- Half set up: none of 07b's template-prefab work (waits on 18/09).
