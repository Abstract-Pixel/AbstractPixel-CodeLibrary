# 04-settings-volume handoff

## Result

Ticket 04 (Settings Volume: brightness, motion blur and anti-aliasing with no per-level setup) is done. Verdict: PASS.
Verified library commit: 10e807ff (code); library main HEAD 883a2d90 adds reports and clips only. Rally pointer at 10e807ff.
Wayfinder map row 04 set to done (uncommitted).

## What you can do now

OWNER-SUMMARY.md: not recorded (no file in the session folder). Plain-words facts from BUILD-NOTES.md and CHECK-REPORT.md:
- One hidden global Settings Volume now carries the brightness, motion blur and software anti-aliasing settings.
  Scenes need no per-level setup.
- Brightness shows each level's own exposure plus the player's offset. Level 10's tunnel stays darker than the road.
- Motion blur "off" turns the blur off in every scene.
- Software anti-aliasing applies to every camera when it renders.
- The old Brightness and Motion Blur appliers, the overlay and the profile lists are deleted. Rally's 13 scenes
  (main menu and 12 levels) no longer carry them.
- In the Editor, URP asset values that Settings changes during Play are put back when Play ends.

## Surprises

- Level exposure is read every frame, not only on scene load. Rally fades a death-screen Volume (exposure 0) and a
  win Volume (exposure -1); reading once would hide those fades. Source: BUILD-NOTES.md.
- While hardware MSAA is on, software anti-aliasing stays unavailable (existing rule). The last software choice stays
  on the cameras. Source: BUILD-NOTES.md, CHECK-REPORT.md.
- A local Volume enabled only after its scene loaded gets no brightness twin. Rally has no such Volume. Source: BUG-LIST.md (B2).
- The dev player build rewrote 4 owner TMP font assets. They were restored from backup (all 13 owner files match).
  Source: BUILD-WALK.md.

## Verification

Verdict: PASS (CHECK-REPORT.md, Part C). Verified commit 10e807ff.

Rows in CHECKS.md: 20 total.
- PASS: 17 (compile Lab and Rally, lint 0/0, EditMode 37/37, PlayMode 6/6, offset levels 5 and 2, tunnel with camera
  inside, motion blur at speed, no missing scripts in touched scenes, AA on every camera, URP assets unchanged,
  Rally settings walk, tunnel twin follows its Volume, tests after fix, Rally build walk levels 3/5/10, Unity 6.7
  compile, lint close).
- OWNER done: 3 (owner clips, listed below).
- UNVERIFIED: 0. NEEDS BUILD: 0. OWNER open: 0.

Owner clips (all in `Sessions/04-settings-volume/videos/`):
- `level5_brightness_pause_menu.mp4` (188 KB): brightness low, high, middle in the pause menu, level 5.
- `level9_motion_blur_pause_menu.mp4` (150 KB): motion blur set in the pause menu, level 9.
- `level10_tunnel_brightness_pause_menu.mp4` (86 KB): brightness in the tunnel, level 10.
- `level3_high_brightness_death_and_win.mp4` (361 KB): high brightness through a death and a win, level 3.

Not clean: the 3 runtime "missing script" warnings have an unidentified source (see Not done). The Unity 6.7 compile used
a throwaway project with Addressables left out (see Traps).

## What changed

Library (AbstractPixelLibrary, Modules/Settings):
- New Runtime/PictureVolume/: `SettingsVolume` (hidden global Volume, priority 10000, made by the Settings Manager in
  Play only), `LevelExposure` and `ExposureSource` (Unity's global blend by priority and weight), `SceneVolumes`,
  `LocalVolumeOffsets` (a twin Volume on each local Volume with exposure).
- New Runtime/UrpAssetGuard/: Editor-only record of URP asset values at Play start, restored on exit.
- Brightness and Motion Blur write only to the Settings Volume. Software AA applies in `beginCameraRendering` to every
  Game camera in Play.
- Deleted: BrightnessSettingApplier, MotionBlurSettingApplier, SettingsOverlayVolume, SoftwareAntiAliasingApplier,
  all profile and camera lists.
- Commits: 9d739ec8, 59b9d4f6, 389d1a57, 10e807ff (code); the rest are checks and notes.

Rally (ProjectRallyShift):
- c09edb663: the two applier components removed from 13 scenes. Grep: no old applier GUID left in Rally Assets.
- b6b60aba6: library pointer at 10e807ff.
- Developer effect: use `SettingsActions.Get` and `SettingsActions.Set`. Brightness and motion blur go through the Settings Volume.

## Repo and editor state

- Library `main`: HEAD 883a2d90 (pushed; contains origin/main). Uncommitted:
  - `Modules/Settings/AgentContext/WORKFLOW-INBOX.md`: two orchestrator lines dated 2026-12-03 (owner decisions), not written by this ticket.
  - `Modules/Settings/AgentContext/Wayfinder/map.md`: row 04 open to done.
  - Untracked .meta files in other tickets' sessions (GameManagement, SaveSystem C2). Not this ticket.
- Rally `main`: HEAD b6b60aba6 (pointer commit). Uncommitted, not from this ticket (BUILD-NOTES: MainMenu.unity is
  older mesh churn, "not mine"; fonts, materials and GameManagment also "not mine"): MainMenu.unity, Exo2 and TWOFOLD SDF
  assets, skybox materials, BroAudio and UniStorm files, `GameManagment.prefab`, `RallyGameManagementSettings.asset`,
  `ProjectRallyShift.slnx`. Untracked: AgentScripts probes, `Assets/Settings/`, `DebugSaveFiles/`, `BuildOneLevelPlayer.cs`.
  Reason beyond that: not recorded.
- Lab (Abstract_Pixel_Lab): `ProjectSettings/ProjectSettings.asset`, `QualitySettings.asset` modified, `Assets/_Recovery/`
  untracked, library submodule pointer modified. Reason: not recorded in this ticket's files.
- Dev player: `Rally Builds/SettingsDogfood/Dev`, built from 10e807ff with levels 5 and 10 in that build's scene list only.

## Decided without you

- Kept two old `Debug.LogError` lines in SettingsManager (lint flags them). SettingsLog kept, not a shared Core call
  (checker B). SaveLog and SettingsLog are two "always print an error" copies; a shared call may come later.
- B1 (gamepad on the Graphics top row) closed as not a bug: selection wraps. B2 (twins did not follow) fixed in 10e807ff.
- Build walk levels 5 and 10 added to the dev player only, not to Rally's build settings.

## Not done / not verified

- None open. No UNVERIFIED, NEEDS BUILD or OWNER rows. No rows appended to the hardening list.
- Carried note (from the orchestrator, not a row): the per-frame exposure read allocates a Volume array and a list each
  frame (small GC on Steam Deck). Pool it in hardening (CHECK-REPORT.md, Part B). Hardening ticket: 13-hardening-fixes.md.
  No hardening list file was found in the session folder, so this is recorded here only.
- The 3 runtime "missing script" warnings (level 9 Play) have no identified source. Exact steps to resolve: run level 9 in
  the Rally Editor, read the warning's object name in the Console, and find which prefab or scene holds that object.

## Traps found

- Unity 6.7: Addressables 2.7.6 does not compile on 6.7. Leave it out of 6.7 checks (ticket 07 owns that).
- Rally build walk: loading level 5 from a player without it in the build falls back to the main menu ("not in the build").
- Dev player build rewrites Rally's TMP font assets. Back them up first and restore after.
- Owner save: move aside before any Play or player run. Steam must be closed (Steam Cloud uploads otherwise).
- BroAudio "Invalid target player" errors in Player.log: audio plugin, not this ticket.

## Next session

- Next ticket per map.md (TICKETS.md not found in the feature-run folder): 05-appliers-shake-ui-scale.md (implement,
  blocked by 04, now unblocked, milestone M2). Read `Wayfinder/tickets/05-appliers-shake-ui-scale.md` first.
- Ticket 05 touches the appliers that 04 deleted (Camera Shake and UI Scale). Do not recreate
  `BrightnessSettingApplier`, `MotionBlurSettingApplier` or `SoftwareAntiAliasingApplier`.
- Do not redo: the build walk (levels 3, 5, 10), the owner clips, the URP asset guard check, the Unity 6.7 compile,
  the Rally settings walk.
- Half set up: the dev player at `Rally Builds/SettingsDogfood/Dev` (built from 10e807ff). Rebuild only if the 04 Stale-if
  paths change.
- Pending from this ticket: pool the per-frame exposure read (see Not done above).
