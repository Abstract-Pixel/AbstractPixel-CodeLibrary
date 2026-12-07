# Anti-aliasing <!-- level 1 -->

<!-- layout new -->

Two Settings that smooth jagged edges. Hardware Anti-aliasing uses MSAA. Software Anti-aliasing uses FXAA, SMAA or TAA on each camera.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/AntiAliasingOptions/HardwareAntiAliasingSetting.cs" "Select HardwareAntiAliasingSetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/AntiAliasingOptions/SoftwareAntiAliasingSetting.cs" "Select SoftwareAntiAliasingSetting.cs" -->

## Use it when, leave it out when

- **Use it when** your game is 3D. Offer both if you want, or only Software for a simpler menu.
- **Leave it out when** your game is pixel art or 2D sprites: smoothing blurs them.

## Hardware Anti-aliasing (MSAA)

- Options: Disabled, 2x, 4x, 8x. Default: Disabled.
- It sets the URP asset's MSAA sample count. It writes into the URP asset Unity uses right now. In the Editor, the URP Asset Guard puts the asset back when Play mode ends.
- Rule: the Template Registry gives it **No Temporal Upscaler**. While STP, FSR 2 to 4 or DLSS runs, MSAA is off and greyed out. The player's choice comes back when the rule allows it.

## Software Anti-aliasing

- Options: Disabled, FXAA, SMAA (Low, Medium, High), TAA (Low, Medium, High). Default: Disabled.
- Every game camera gets the choice as it renders, so scenes and camera prefabs need no setup. Scene view and preview cameras are never changed.
- TAA's sharpening grows with its level: 0.25, 0.6, then 1.0.

## Scene setup

None. Cameras need URP's camera data, which every URP camera has.

## What it needs

URP.

## Steam Deck

FXAA is the cheapest. Avoid 8x MSAA.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<HardwareAntiAliasingSetting>` or `SettingsRegistryEditing.Add<SoftwareAntiAliasingSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Upscaler](upscaler.md)
- [Dependency Rules](../api/DependencyRules.md)
- [Settings catalog](catalog.md)
