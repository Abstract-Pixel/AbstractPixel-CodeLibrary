# 07b build notes (builder parts 1 and 2)

## Built
- Upscaler Quality Setting, upscaler-for-card rule, Graphics Preset sets both (part 1: 4744c223), B1 fix (2d59d6a9).
- Registry template: Upscaler Quality row (greyed while Upscaler is Off) and anti-aliasing per preset (38413a96).
- Tabs scroll: shown tab becomes the shared ScrollRect's content (`TabPanel`), `ScrollSelectionIntoView` follows the
  pad/keyboard selection, shared math moved to `ScrollRectReveal` (376849ee, lint fix 56aa19b8).
- Rally (uncommitted): Graphics tab Upscaling group, scroll area + bar, registry row and AA table, runner steps
  `mouseScroll` and `mouseDrag` (Input System wheel and drag on the probe mouse).

## Final preset table (3 presets in the registry)
| Preset | Upscaler Quality | Software AA | MSAA |
|---|---|---|---|
| Low | Performance (50%) | FXAA | off |
| Medium | Quality (67%) | SMAA Medium | off |
| High | Native (100%) | SMAA High | off |
Upscaler: the card rule (Rally 6.3 on NVIDIA: FSR 1).

## Checked
- PLAY Rally pause menu, pad: Low/Medium/High set all rows as the table: `stills/s07b_check_grid.jpg`, `videos/rally_pause_graphics_preset.mp4`.
- PLAY: Upscaler Off -> pad skips Upscaler Quality and Render Scale (cannot be picked); picking FSR 1 / STP turns them on; preset shows Custom after a hand change: `videos/rally_pause_graphics_upscaler.mp4`.
- PLAY: Graphics tab scrolls by wheel, by dragging the bar and by pad down to Motion Blur: `stills/s07b_scroll_grid.jpg`, `videos/rally_pause_settings_scroll.mp4`.
- Compile clean Lab (Unity 7) and Rally (6.3). Lint 0 errors. Tests: not rerun (no logic changed after part 1's 72/72).

## Not checked
- UNVERIFIED: image sharpness at each render scale (clips are 480p).
- UNVERIFIED: GmStrangerTest 6.7 DLSS row. NEEDS BUILD: B1 in a Rally dev player.
- BLOCKED: library template prefabs (rows are missing nested prefabs outside Rally; see PROGRESS Handover 2).
- Owner clip 3 (GmStrangerTest scroll): waits for the placeholder prefabs.

## Surprises
- TAA ghosts the menu text (doubled letters) because the menu is drawn through the game camera. So High uses SMAA High, not TAA.
- With 3 presets, the top preset is Native and Medium is Quality (ticket table assumed 4).
- A tab that is shorter than the area now sits at the area's top (Display tab moves up about 28 px).
- Wrap-around: pressing down on the last row jumps to the top row and the list scrolls back up.

## Decided without you
- Render Scale stays visible under the Upscaling group: both rows show the same truth, and hiding it would hide Custom.
- Pause-menu clips came from Unity Editor Play (runner recorder), not a dev player.

## Repo state
Library: committed. Rally uncommitted: `SettingsMenu.prefab`, `SettingsRegistry.asset` (also holds older uncommitted
rows not from this ticket), `AgentScripts/Probes/Runner/*` (4 files), `AgentScripts/README.md`, submodule pointer at 56aa19b8.
