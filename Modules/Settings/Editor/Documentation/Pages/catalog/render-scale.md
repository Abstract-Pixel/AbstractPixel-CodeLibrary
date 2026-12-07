# Render Scale <!-- level 1 -->

<!-- layout new -->

A slider for how big the 3D picture is drawn compared to the screen. Below 100% is faster and softer.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/RenderScaleSetting.cs" "Select RenderScaleSetting.cs" -->

## What the player sees and what it changes

A slider from 10% to 150%. It sets the URP asset's Render Scale. It writes into the URP asset Unity uses right now. In the Editor, the URP Asset Guard puts the asset back when Play mode ends. Menus are not affected.

## Use it when, leave it out when

- **Use it when** you have the [Upscaler](upscaler.md): Upscaler Quality moves this slider.
- **Leave it out when** your game is 2D, or you don't offer an Upscaler.

## Default and options

Stored from 0.1 to 1.5, shown as 10 to 150. Default 1.0 (100%).

## Scene setup

None.

## Rules

The Template Registry gives it the **Upscaler On** rule. While the Upscaler is Off it is greyed out and the game renders at full size, but the player's value is kept for later.

## What it needs

URP.

## Steam Deck

Lower it, with an Upscaler on, when the game can't hold its frame rate.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<RenderScaleSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [RenderScaleSetting](../api/RenderScaleSetting.md)
- [Upscaler](upscaler.md)
- [Settings catalog](catalog.md)
