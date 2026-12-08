# Troubleshooting <!-- level 0 -->

<!-- layout new -->

Find what you see, then the fix.

## Setup messages

- **"found no Settings Registry"** (Fill Rows, or Set up scene): the project has no Registry yet. Run **Tools > External Project Tools > Settings > Set Up Settings**.
- **"none is in Preloaded Assets"**: you have more than one Registry. Put the one the game uses in **Project Settings > Player > Preloaded Assets**.
- **Console error from `Get` naming the Registry:** the Setting class is not in the Registry. Add it with **Add Setting** on the Settings Page.
- **Nothing is saved:** set up the Save System first: **Tools > External Project Tools > Save System > Set Up Save System**.

## The menu

- **The menu shows no text at all:** TextMesh Pro Essentials are not in the project (Unity 6.3 and 6.7; Unity 7 has them built in). The Settings setup's menu step offers **Import TextMesh Pro Essentials**. Or use Project Settings > TextMesh Pro.
- **A Row is missing:** its Setting is not Enabled, is not in the Registry, or the Row was not made yet. Press **Fill Rows**. A Row whose Setting cannot be found is hidden, not shown empty.
- **The menu cannot be used with a keyboard or gamepad:** press **Fix navigation** on the Settings Page.

## Unity messages that are not Settings

- **"Mismatched state in DefaultScenario, was Starting but expected Idle"** (from `Unity.PlayMode.Editor.DefaultScenario`): this comes from the Play Mode scenario code in the Unity 6.7 beta, not from Settings. It is harmless: Play still works. Whether it still appears in Unity 6.7 beta 12 and later has not been checked.

## Sound

- **Master volume is stored but nothing is heard:** BroAudio is not installed, or no sound plays through BroAudio or the listed Audio Mixer Groups. The volume Settings send their value to BroAudio and to any Audio Mixer Groups listed on the Setting. They never change `AudioListener.volume`, so it stays at 1.
- **Every volume slider moves the same sound:** a Registry made before December 2026 gives every Volume Setting the mixer parameter `Master`. Give each its own **Exposed Parameter Name** on the Settings Page (new ones use `Master`, `Music`, `SFX`, `UI`, `Ambience`): see [Volume Settings](../catalog/volumes.md#unity-audio-mixer).
- To hear a change, play a sound through BroAudio, or list your Audio Mixer Group on the Setting. To check in code, read `SettingsActions.Get<MasterVolumeSetting>().CurrentValue`.

## Camera

- **The Field of View slider moves but the camera doesn't change:** the camera has no FOV Setting Applier. Add one, or press **Set up this scene now** on the Settings Page: see [Field of View](../catalog/fov.md).
- **Camera speed or invert changes nothing:** the Cinemachine camera has no Cinemachine Camera Axis Applier, or Cinemachine is not installed: see [Camera speed and invert](../catalog/camera-look.md).

## Picture

- **The Graphics Preset reads a different entry after a restart:** it is worked out from the other graphics Settings on load. One of them does not match the entry's table values. See [Graphics Preset](picture-settings.md#graphics-preset).
- **A Setting needs a package that is missing:** the Console names the package once. Install it, or turn the Setting off on the Settings Page.
