# Volume Settings <!-- level 1 -->

<!-- layout new -->

Five sliders: Master, Music, SFX, UI and Ambience Volume.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Implementations/AudioSettings/AudioVolumeSetting.cs" "Select AudioVolumeSetting.cs" -->

## What the player sees and what it changes

Each is a slider from 0% to 100%.

- With BroAudio, each sets one BroAudio type: Master sets All, the others set Music, SFX, UI and Ambience. A change fades over one second. A value read from the save applies at once, so the game never starts loud.
- It also sets a parameter on each Unity Audio Mixer Group you list on the Setting, converted to decibels.

## Use it when, leave it out when

- **Use Master and Music** in almost every game.
- **Use SFX, UI and Ambience** only when your game has that kind of sound on its own channel. A game with no ambience sound leaves Ambience out.

## Default and options

Stored from 0 to 1. Default 1 (full volume, 0 dB).

## Scene setup

None.

## Unity Audio Mixer

For each Volume Setting on the Settings Page:

1. In your Audio Mixer, expose the group's Volume parameter and name it (for example `Music`).
2. Type that name in **Exposed Parameter Name**.
3. Add the Mixer Group to **Target Mixer Groups**.

> [!WARNING]
> In the Template Registry the five use the parameter names `Master`, `Music`, `SFX`, `UI` and `Ambience`. Your Audio Mixer must expose parameters with exactly these names. If one is missing, the slider does nothing to that mixer and the Console shows one warning that names the parameter and the mixer.

## Rules

None.

## What it needs

BroAudio is optional. Without it the Settings still set the Mixer Groups, and the Console says once that BroAudio is missing.

## Steam Deck

Nothing special.

## Add or remove it

Press **+ Add Setting** on the Settings Page, or call `SettingsRegistryEditing.Add<MasterVolumeSetting>` or `SettingsRegistryEditing.Add<MusicVolumeSetting>` or `SettingsRegistryEditing.Add<SFXVolumeSetting>` or `SettingsRegistryEditing.Add<UIVolumeSetting>` or `SettingsRegistryEditing.Add<AmbienceVolumeSetting>` from an Editor script. To leave it out, untick it on the Settings Page. To remove it, use its **⋯** menu. Saved values stay in the save file either way. Steps: [Add or remove a Setting](add-and-remove.md).

## Related

- [Volume Settings API](../api/AudioVolumeSetting.md)
- [Settings catalog](catalog.md)
