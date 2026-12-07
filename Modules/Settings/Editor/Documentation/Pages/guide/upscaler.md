# Upscaler <!-- level 1 -->

<!-- layout new -->

The Upscaler Setting picks the URP upscaler. The Upscaler Quality Setting picks how much the picture is scaled.

## Choose an upscaler

- Off is always first in the list.
- Unity 6.3 to 6.6: the three filters the URP asset's Upscaling Filter offers.
- Unity 6.7 and later: the upscalers URP registered, such as STP, FSR 1, and DLSS 4 or FSR 2 to 4 when their packages are installed.
- The choice is saved by id, so a list that differs per machine still reads back right.
- A Graphics Preset picks the upscaler that suits the player's graphics card (DLSS on NVIDIA, FSR on AMD, otherwise STP).

STP, FSR 2 to 4 and DLSS need MSAA off. On Unity 6.7 and later the Settings module keeps the STP shaders in the build. On Unity 6.3, Unity removes them when no URP asset in the build picks STP, so STP is not offered there.

## Quality modes

The Upscaler Quality Setting offers Native, Quality, Balanced, Performance, Ultra Performance and Custom. Each mode is a fixed Render Scale:

- Native 1.0, Quality 0.67, Balanced 0.58, Performance 0.5, Ultra Performance 0.33.
- Picking a mode moves the Render Scale Setting to that scale.
- Moving Render Scale by hand shows the mode that matches it, or Custom.
- A Graphics Preset picks a mode by its place: the lowest gets Performance, the highest Native, and the ones between get Balanced, then Quality.

## Greyed out while Off

Give Upscaler Quality the **Upscaler On** [Dependency Rule](term:dependency-rule). It is then not [available](term:available) (greyed out) while the Upscaler is Off.
