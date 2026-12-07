# Upscaler and Upscaler Quality <!-- level 1 -->

<!-- layout new -->

Two Settings that work together. The Upscaler picks how the picture is scaled up. Upscaler Quality picks how small it is drawn first.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/Upscaler/UpscalerSetting.cs" "Select UpscalerSetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/Upscaler/UpscalerQualitySetting.cs" "Select UpscalerQualitySetting.cs" -->

## What the player sees and what it changes

- **Upscaler:** a dropdown. Off is always first.
  - Unity 6.3 to 6.6: Off, FSR 1 and STP. It sets the URP asset's Upscaling Filter.
  - Unity 6.7 and later: every upscaler URP has registered, such as STP, FSR 1, and DLSS 4 or FSR 2 to 4 when their packages are installed. It calls URP's `SetUpscaler`.
- An upscaler this machine can't run is not listed. A saved one that can't run here falls back to Off.

## Use it when, leave it out when

- **Use it when** your game is 3D and must run on weaker PCs or the Steam Deck.
- **Leave it out when** your game is 2D or always runs fast at full size. Then also leave out Upscaler Quality and Render Scale.

## Default and options

- Default: Off. On the very first start, the game picks the upscaler that suits the player's graphics card (through the [Graphics Preset](graphics-preset.md) when you have one). A saved choice, even Off, is always kept.
- The save holds the upscaler's id (for example `amd.fsr1`), not a list position.

## Upscaler Quality

A dropdown that names the [Render Scale](render-scale.md):

| Mode | Render Scale |
|---|---|
| Native | 1.0 |
| Quality | 0.67 |
| Balanced | 0.58 |
| Performance | 0.5 |
| Ultra Performance | 0.33 |
| Custom | whatever the player set by hand |

- Picking a mode moves Render Scale. Moving Render Scale shows the matching mode, or Custom.
- Default: Native. Render Scale is what gets saved; this Setting only names it.

## Scene setup

None.

## Rules

- In the Template Registry, Upscaler Quality and Render Scale have the **Upscaler On** [Dependency Rule](term:dependency-rule): they are greyed out while the Upscaler is Off.
- MSAA has the **No Temporal Upscaler** rule: it is off while STP, FSR 2 to 4 or DLSS runs. See [Anti-aliasing](anti-aliasing.md).

## What it needs

URP. DLSS and FSR 2 to 4 need Unity 6.7 or later and their packages. On Unity 6.7 and later the Settings module keeps the STP shaders in every build whose Registry has the Upscaler Setting. On Unity 6.3, Unity removes the STP shaders when no URP asset in the build picks STP, and STP then leaves the list.

## Steam Deck

The Steam Deck has an AMD graphics chip, so the first start picks FSR. Balanced or Performance suits its 1280x800 screen.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<UpscalerSetting>` or `SettingsRegistryEditing.Add<UpscalerQualitySetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Upscaler guide](../guide/upscaler.md)
- [UpscalerSetting](../api/UpscalerSetting.md)
- [Render Scale](render-scale.md)
- [Settings catalog](catalog.md)
