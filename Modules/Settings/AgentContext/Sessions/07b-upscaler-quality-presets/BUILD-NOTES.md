# 07b build notes (part 1 of 2 — CONTINUE)

## Built
- Upscaler Quality Setting (Native/Quality/Balanced/Performance/Ultra Performance/Custom) tied to Render Scale.
- Upscaler picked for the graphics card (NVIDIA DLSS, AMD newest FSR, else STP / FSR 1).
- Graphics Preset sets Upscaler + Upscaler Quality; hand change of either makes the preset Custom.
- B1: volume Settings create BroAudio's SoundManager first if it is missing (Play only).

## Commits
4744c223, 2d59d6a9 (library main, not pushed)

## Checked
- TEST: Settings EditMode 72/72 incl. UpscalerForCardTests (7) and UpscalerQualityModesTests (4). Tests were written
  first; they failed to compile until the classes existed.
- Compile: Lab (Unity 7 a16) clean. Lint: 0 errors since aae825d9.

## Not checked
- UNVERIFIED: every PLAY row, both owner clips, 6.7 DLSS row, B1 in Rally dev player. See PROGRESS.md Handover.

## Final preset table (code part)
Low Performance · Medium Balanced · High Quality · Ultra Native. Anti-aliasing per tier is still registry data (next builder).

## Surprises
- First start with no saved Upscaler now turns the Upscaler ON (best for the card), where before it was Off.
- Graphics Preset change now overrides a player's own Upscaler pick (ticket says kept until the next preset change: matches).
- Volume Settings now start BroAudio's SoundManager early in Play if no one else has.

## Decided without you
- Preset level table counts from both ends, so a project with 3 or 6 presets still gets sensible modes.
- Quality mode scales: DLSS/FSR standard (0.67/0.58/0.5/0.33).
- Renamed four old GraphicsPresetSetting methods and split two long ones: the lint fails a touched file otherwise.

## Repo state
Library: only my two commits; other dirty paths (GM sample scene, 06 PROMPT-checker, RUN-LOG, C2 metas,
WORKFLOW-INBOX) were dirty before I started and are not mine.
