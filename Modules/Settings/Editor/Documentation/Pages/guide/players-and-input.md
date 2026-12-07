# Keyboard, controller and Steam Deck <!-- level 1 -->

<!-- layout new -->

The menu works with mouse, keyboard and controller out of the box. This page says what players get and what you check.

## What players get

- **Mouse:** click tabs and Rows, drag sliders.
- **Keyboard and controller:** arrows or the stick move between Rows, left and right change a value. A slider speeds up while the key or stick is held.
- **Tabs:** the controller's shoulder buttons (LB and RB) switch tabs and select the new tab's first Row.
- **Opening the menu** selects the first Row, so a controller player can start at once.
- **Back:** the Back button closes the menu. Escape and the controller's B button close it too, with game management or with the small script in [Menu without game management](menu-without-game-management.md#escape-or-gamepad-b-to-close).

## Rows for one device

Mouse sensitivity means nothing to a controller player. The camera sensitivity Rows show under a **Mouse** or **Controller** header, and a **Device Family Visibility Toggler** shows a Row or a button hint only for the device the player last used. See [DeviceFamilyVisibilityToggler](../api/DeviceFamilyVisibilityToggler.md).

## Check your menu

On the Settings Page, card "3. Menus with keyboard and controller" lists your Settings menus. A menu that can't be used with a keyboard or controller shows **Fix navigation**: press it.

> [!TIP]
> In Play mode, put the mouse away and use only the arrow keys, Enter and Escape: you reach every Row, change it and leave the menu.

## Steam Deck

- The screen is 1280 x 800 and 7 inches. Make your Canvas Scaler use **Scale With Screen Size**, and test with [UI Scale](../catalog/ui-scale.md) at 110% to 130% so text stays readable.
- The Steam Deck counts as a controller: the controller camera Rows apply.
- Good starting values: Graphics Preset Low or Medium, an [Upscaler](../catalog/upscaler.md) on, and a 40 FPS [Frame Rate Limit](../catalog/frame-rate.md).

## Related

- [Back handling](../api/BackHandling.md)
- [TabController and TabPanel](../api/TabController.md)
