# UI Scale <!-- level 1 -->

<!-- layout new -->

A slider for how big menus and the HUD are on screen.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/DisplaySettings/UIScale/UIScaleSetting.cs" "Select UIScaleSetting.cs" -->

## What the player sees and what it changes

A slider from 80% to 130%. It changes the reference resolution of every screen-space Canvas Scaler, in every loaded scene and on canvases made later.

- World Space canvases are skipped.
- Put an **Ignore UI Scale** component on a canvas (or a parent) that must keep its size.
- It only changes canvases whose Canvas Scaler uses **Scale With Screen Size**.

## Use it when, leave it out when

- **Use it when** players read text on small screens, or sit far from a TV.
- **Leave it out when** your UI is pixel art that must stay at whole-pixel sizes.

## Default and options

Stored from 0.8 to 1.3, shown as 80 to 130. Default 1.0 (100%).

## Scene setup

None.

## Rules

None.

## What it needs

Canvas Scalers set to Scale With Screen Size.

## Steam Deck

The 7-inch, 1280 x 800 screen makes small text hard to read. Test at 110% to 130%.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<UIScaleSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [UIScaleSetting](../api/UIScaleSetting.md)
- [Settings catalog](catalog.md)
