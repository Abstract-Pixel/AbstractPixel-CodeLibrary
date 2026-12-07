# Lighting Quality <!-- level 1 -->

<!-- layout new -->

A dropdown for how many extra lights (not the sun) can light one object.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/GraphicsSetting/LightingSetting/LightingQualitySetting.cs" "Select LightingQualitySetting.cs" -->

## What the player sees and what it changes

Low, Medium, High or Ultra. It sets the URP asset's per-object limit for additional lights. It writes into the URP asset Unity uses right now. In the Editor, the URP Asset Guard puts the asset back when Play mode ends.

## Use it when, leave it out when

- **Use it when** your scenes have many point or spot lights close together.
- **Leave it out when** your game is lit mostly by one sun or by baked light: players would see no change.

## Default and options

Low 2, Medium 4 (Default), High 8, Ultra 8. High and Ultra are the same, because 8 is URP's limit. Change the values on the Settings Page.

## Scene setup

None.

## Rules

None.

## What it needs

URP.

## Steam Deck

Low or Medium.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<LightingQualitySetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Graphics Preset](graphics-preset.md)
- [Settings catalog](catalog.md)
