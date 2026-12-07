# Camera Shake <!-- level 1 -->

<!-- layout new -->

A slider for how much the camera shakes on crashes and hits. 0% turns shake off.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GameplaySettings/CameraShake/CameraShakeSetting.cs" "Select CameraShakeSetting.cs" -->

## What the player sees and what it changes

A slider from 0% to 100%. It multiplies the Gain of every Cinemachine Impulse Listener by that amount, keeping each listener's own designed Gain. It reaches listeners on scene load and when a Cinemachine camera turns on.

## Use it when, leave it out when

- **Use it when** your game shakes the camera with Cinemachine Impulses. Some players get motion sick and need it off.
- **Leave it out when** your game has no camera shake, or shakes the camera without Cinemachine Impulses.

## Default and options

Stored from 0 to 1. Default 1 (shake as designed).

## Scene setup

None.

## Rules

None.

## What it needs

Cinemachine 3. Without it the Setting keeps its value but changes nothing, and the Console says so once.

## Steam Deck

Nothing special.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<CameraShakeSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Settings catalog](catalog.md)
