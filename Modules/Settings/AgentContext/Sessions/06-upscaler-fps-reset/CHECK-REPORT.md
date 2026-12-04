# 06 check report (checker 1, part done, CONTINUE)

## Passes
State, lint, Lab compile, Lab EditMode 57/57 and PlayMode 6/6, Rally compile at 94847f8a, Rally PLAY part 1
(FPS counter, row labels). Not reached: Upscaler/Reset in Rally PLAY, stills at render scale 0.5, build walk, UI Scale
clip. See CHECKS.md.

## Found and fixed
1. FPS overlay static gave a new Settings warning on Unity 6.7+/7 (UAL0010/UAL0013). Added the guarded
   `NoAutoStaticsCleanup` attribute, as the other Settings statics have. Library 94847f8a.
2. Rally menu: the new Upscaler and FPS Counter rows were both labelled "Screen Space Ambient Occlusion" (copied row,
   text not changed). A player saw two SSAO rows and no Upscaler or FPS row. Labels now "Upscaler" and "FPS Counter"
   (2 lines in Rally `SettingsMenu.prefab`, uncommitted like the rest of tickets 05/06 Rally work).
3. Rally Registry: Upscaler and FPS Counter had an empty name and description, so the Description panel showed nothing.
   Filled both (Rally `SettingsRegistry.asset`, uncommitted).

## Still open
- BUG-LIST B1 (probe runs rewrite the Rally Editor settings save), B2 (Render Scale shows "1%").
- Not from 06: `BaseSettingsMenu.prefab` import error (4 missing nested prefab guids) is already in a1568240.
- Not from 06: ticket 05's `CanvasScalerSizes.cs` 2 CS0618 warnings on Unity 7 / 6.7.

## FSR 2/3/4 on NVIDIA (GmStrangerTest, 6.7b4)
Why: Unity's own upscaler classes decide it. `FSR2IUpscaler` sets `isSupportedOnDevice` from
`AMDUnityPlugin.IsLoaded()` and `AMD.GraphicsDevice.CreateGraphicsDevice()`; FSR3/4 log "not available on this device"
the same way (core package `Runtime/Upscaling/FSR/`). On this NVIDIA card the AMD plugin gives no device, so URP lists
FSR 2/3/4 (they are registered) but they return no context and do nothing.
Not a small fix: URP keeps the upscaler objects in an `internal` field (`UniversalRenderPipeline.upscaling`), and
`availableUpscalerIds` has no support flag. Hiding them needs reflection on URP internals or a call into the AMD
module (a new optional dependency). Owner choice:
- A. Hide upscalers that cannot run on this device (needs one of the two ways above; next ticket).
- B. Keep them listed (today); a player on NVIDIA picks FSR 2/3/4 and sees no change.

## Surprises
- Rally rows: Upscaler is row 2 on Graphics (after Graphics Preset); FPS Counter is the last Display row (after VSync).
- FPS counter draws over the Settings menu too (43 FPS shown top-right while Settings is open).
- Builder's `s06_walk.json` had a wrong scene path and off-by-one row navigation; it changed Game Brightness, not UI Scale.

## Handover (next checker)
- Rally library clone is on 94847f8a. Rally fixes above are on disk, uncommitted.
- Scenarios: `scenarios/c06_rows.json` (pass its full path to `run_scenario.sh`). Fix before rerun: Graphics tab
  needs 2 DpadDown to reach Upscaler; East from Settings returns to the pause menu, but Start there did not resume
  (still `game_fsr1` shows PAUSED): resume with South on Resume.
- Left: Upscaler Off/FSR 1/STP in Rally Play with URP asset read-back and stills at render scale 0.5; render scale
  unavailable while Off (B2); Reset on Display tab; build walk; UI Scale clip (OWNER-REQUESTS item 2); B1 first, so
  runs stop writing the Editor save.

# Checker B (CONTINUE at WRAP_AT, ctx 250k)

## Passes
- B1 fixed first (Rally `ProbeSaveIsolation.cs` cleared the old folder; details in BUG-LIST).
- Pass 2 done: Upscaler lists Off, FSR 1, STP. Each one read back from the URP asset in Play (runner
  `componentValue` on `GraphicsSettings.currentRenderPipeline.*`): FSR 1 = FSR, MSAA kept; STP = STP, MSAA 1;
  back to Off = Auto, scale 1.0, MSAA back on. Stills at render scale about 0.52 show each image change.
  Render Scale is skipped by gamepad navigation while Off. Reset to Defaults on Display puts the FPS Counter and
  Frame Rate back. Lab EditMode 58/58, PlayMode 6/6, Rally compile fresh at 5cd592a3.

## Found and fixed
4. B3: Render Scale kept the URP asset's own value while Off (Settings outlive a Play with domain reload off).
   `BaseSetting.Initialize` now starts every Setting available. Library 5cd592a3, test first.
5. B1: probe save isolation (Rally AgentScripts, uncommitted).

## Still open
- B2 (Render Scale text "1%"): real, older than 06, needs code plus 3 Registry assets. Not small.
- My mistake: one run wrote the owner's Rally Editor save; values restored, bytes not (BUG-LIST).

## Surprises
- Render Scale row does not look greyed while Off in Rally's menu; only navigation skips it.
- Picking an Upscaler or moving Render Scale turns Graphics Preset to Custom.
- The "R to reset to stable ground" hint draws over the pause/Settings menu (Rally HUD, not 06).
- A throwaway save starts as a copy of the Editor save, so it is not a first launch (90 FPS, render scale 1.1).

## Handover (next checker)
- Left: pass 3 (Rally build walk + URP read-back in the player, FPS vs frame count over 5 s, Reset survives a
  restart), pass 4 (UI Scale clip, OWNER-REQUESTS item 2), pass 6 (review + close). Pass 5 stays OWNER.
- Rally library clone is on 5cd592a3 (B3 fix). Rally uncommitted: B1 fix in `AgentScripts/Probes/Tools/ProbeSaveIsolation.cs`
  and `AgentScripts/README.md`, plus the earlier menu and Registry fixes.
- Scenarios in `scenarios/`: c06_up, c06_off, c06_fsr1, c06_stp, c06_reset (all `useThrowawaySave: true`).
  Never run one without it: the runner then turns the throwaway save off on purpose and the real save is written.
- Menu navigation: the Upscaler row is 2 DpadDown after RightShoulder on the first Settings visit only; later
  visits differ, and while Off DpadDown skips Render Scale. Do the whole check in one visit.
- `afterRun: keep` does not keep Play with a throwaway save (the runner stops it). Read values inside the run with
  `componentValue` (static members work).
- Review notes so far: B3 shows Registry Settings carry non-saved state between Plays; other non-saved fields
  (`UpscalerSetting.savedIdWaiting`, `listIsFinal`) are worth the same look in pass 6.

# Checker C (CONTINUE at WRAP_AT, ctx ~230k)

## Passes
- Pass 3 Rally build walk: BUILD-WALK.md. In the player: Upscaler Off / FSR 1 / STP each read back from the URP asset,
  MSAA forced off by STP and back with Off, Render Scale unavailable while Off; FPS counter 90 vs my count 89.7;
  Reset to Defaults (real click) on Display put every Display value back and survived a restart; FSR 1, render
  scale, master volume back after the game's own Quit. No `[Settings]` error or warning, no Steam write.

## Found
6. B4 (OPEN, not small): STP in a player build throws `NullReferenceException` in `STP.Execute` every frame.
   Unity strips STP's shaders when no URP asset in the build picks STP, and the Upscaler still offers it. Fix plan
   and the owner's choice in BUG-LIST.md.

## Review notes for pass 6 (read, not acted on)
- `UpscalerSetting.listIsFinal` and `savedIdWaiting` are not reset in `OnInitialize`. With domain reload off they
  live on to the next Play: a Play stopped before the first frame on 6.7 leaves `savedIdWaiting` set, and the next
  Play's `ValueForSave` would save that old id. Low risk; 2-line fix (reset both at the start of `OnInitialize`).
- `FpsCounterOverlay`: static reset, no allocation per frame (`SetCharArray`), `Deconstruct` removes it. TMP label
  has no font set, so it uses TMP Settings' default font (fine in Rally; a game without TMP Settings shows nothing).
- `ResetCategoryButton`: subscribes in Awake, unsubscribes in OnDestroy. Fine.

## Handover (next checker)
- Left: B4 fix (library, test first where it can be: a pure check of "offer STP only when its resources exist"),
  then rebuild and rerun only the STP row in the player (script `scenarios/checker-c/BuildSettingsDogfood06C.cs.txt`;
  back up Rally fonts and the owner save first, my backup: Lab `Logs/mega-07-09/save-backup/s06chkC-20261204-093037`).
  Pass 4 (UI Scale clip, OWNER-REQUESTS item 2). Pass 6 (review with the notes above, then close). Pass 5 stays OWNER.
- Driving the player: `unity command --runtime-path <Builds/SettingsDogfood/Dev folder> eval|eval_file|simulate_pointer`.
  eval has no reference to the Settings, URP or TMP assemblies: use reflection (find types through
  `AppDomain.CurrentDomain.GetAssemblies()`). `--runtime RallyShift` fails (it also finds the crash handler).
  Keyboard `simulate_key` did not move menu focus; mouse clicks work. Main menu at 1280x800: Settings (240, 300),
  Quit icon at 1920x1080 (205, 272), y from the bottom; the dev console can cover the Quit icon.

# Checker D (last part, 2026-12-04)

## Passes
- B4 fixed (test first) and the STP row rerun in a rebuilt Rally dev player: PASS (BUILD-WALK.md, last section).
- Pass 4: owner clip `videos/level2_ui_scale_100_80_130_100.mp4` (dev player, level 2, 100 > 80 > 130 > 100%).
- Pass 6: lint once, review, Lab EditMode 59/59 and PlayMode 6/6, Lab and Rally compile clean, owner files 17/17 and
  owner save 20/20 restored and matching. Pass 5 stays OWNER.

## Found and fixed
7. B4: Upscaler offered STP in builds without STP's shaders (errors every frame). Now hidden there; a saved STP falls
   back to Off with one log line. Library 1c1d9162, 9256226d (the 6.3 path call, caught by the Rally compile).
8. Review note from checker C: `UpscalerSetting` kept `listIsFinal` and `savedIdWaiting` between Plays (domain
   reload off). Reset at the start of `OnInitialize`, and the first-frame listener is removed before it is added again.
   No test: it needs two Plays with domain reload off; checked by reading and by the tests still passing. d40ffdb8.
9. Lint: 7 test names over 25 characters and a public test class, renamed / made internal. d40ffdb8.

## Review (pass 6)
- Names match the glossary words (Upscaler, Setting, Registry, Reset to Defaults). No duplicate of an existing tool.
- `UrpUpscaler.StpCanRun` uses reflection on one internal Unity type, with a safe answer (offer STP) if Unity renames
  it. Small and commented; the only way, since Unity has no public lookup by type.
- `FpsCounterOverlay`: static reset, no allocation per frame, removed in `Deconstruct`. Its TMP label has no font set,
  so a game with no TMP Settings default font shows no text (fine in Rally and the Lab).
- `ResetCategoryButton`: subscribes in Awake, unsubscribes in OnDestroy.
- `UpscalerChoicesTests` would fail without the code (the STP test failed first).

## Still open (moved, not from 06)
- B2 Render Scale "1%" and the old BaseSetting.cs lint ERRORs: in ticket 07 "From ticket 06".
- Owner choices: FSR 2/3/4 on NVIDIA (A hide / B keep); does Rally want STP (then one Rally URP asset must pick STP).

## Surprises
- UI Scale 130% pushes Rally's "R to reset to stable ground" banner partly off the bottom of the screen. The banner
  seems anchored to the screen centre; anchoring it to the bottom in Rally would keep it on screen. Rally layout.
- A Rally build no longer offers STP (none of its URP assets picks STP): the Upscaler shows Off and FSR 1 only. The Editor still lists STP, since it always has the shaders.

VERDICT: PASS

