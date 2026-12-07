# Camera sensitivity and inversion <!-- level 1 -->

<!-- layout new -->

Six Settings for turning a Cinemachine camera: mouse speed, controller speed, and which way each axis turns.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GameplaySettings/CameraSensitivity/BaseCameraSensitivitySetting.cs" "Select BaseCameraSensitivitySetting.cs" -->
<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GameplaySettings/CameraSensitivity/BaseCameraInversionSetting.cs" "Select BaseCameraInversionSetting.cs" -->

## What the player sees and what it changes

- **Mouse X and Mouse Y Sensitivity**, **Controller X and Controller Y Sensitivity:** sliders. They set the gain of a Cinemachine Input Axis Controller's horizontal and vertical axis.
- The mouse pair applies while the player last used mouse and keyboard, the controller pair while they last used a gamepad. The menu shows each pair under a Mouse or Controller header.

## Use it when, leave it out when

- **Use them when** the player turns a camera with the mouse or a stick.
- **Leave them out when** your game has a fixed or follow camera the player never turns, or doesn't use Cinemachine.

## Invert the camera

**Invert Horizontal** and **Invert Vertical** are on/off. Default: off.

Each has two fields in the Registry: **Invert Mouse By Default** (off) and **Invert Gamepad By Default** (on). They say which way your input already turns the camera, so "off" means the direction players expect.

## Default and options

Sensitivity is stored from 0.1 to 5, shown from 1 to 10. Default 1.

## Scene setup

Add **Cinemachine Camera Axis Applier** to each GameObject with a Cinemachine Input Axis Controller the player looks around with.

## Rules

None.

## What it needs

Cinemachine 3 and the Input System. Without Cinemachine the Applier doesn't exist and the Settings change nothing.

## Steam Deck

The Steam Deck counts as a gamepad, so the controller pair applies.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<MouseXSensitivitySetting>` or `SettingsRegistryEditing.Add<MouseYSensitivitySetting>` or `SettingsRegistryEditing.Add<GamepadXSensitivitySetting>` or `SettingsRegistryEditing.Add<GamepadYSensitivitySetting>` or `SettingsRegistryEditing.Add<HorizontalCameraInversionSetting>` or `SettingsRegistryEditing.Add<VerticalCameraInversionSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Appliers](../guide/appliers.md)
- [Settings catalog](catalog.md)
