# Troubleshooting <!-- level 0 -->

<!-- layout new -->

Find what you see, then the fix.

## Setup messages

- **"found no Settings Registry"** (Fill Rows, or Set up scene): the project has no Registry yet. Run **Tools > External Project Tools > Settings > Set Up Settings**.
- **"none is in Preloaded Assets"**: you have more than one Registry. Put the one the game uses in **Project Settings > Player > Preloaded Assets**.
- **Console error from `Get` naming the Registry:** the Setting class is not in the Registry. Add it with **Add Setting** on the Settings Page.
- **Nothing is saved:** set up the Save System first: **Tools > External Project Tools > Save System > Create Config**.

## The menu

- **A Row is missing:** its Setting is not Enabled, is not in the Registry, or the Row was not made yet. Press **Fill Rows**. A Row whose Setting cannot be found is hidden, not shown empty.
- **The menu cannot be used with a keyboard or gamepad:** press **Fix navigation** on the Settings Page.

## Sound

- **Master volume is stored but nothing is heard:** BroAudio is not installed, or no sound plays through BroAudio or the listed Audio Mixer Groups. The volume Settings send their value to BroAudio and to any Audio Mixer Groups listed on the Setting. They never change `AudioListener.volume`, so it stays at 1.
- To hear a change, play a sound through BroAudio, or list your Audio Mixer Group on the Setting. To check in code, read `SettingsActions.Get<MasterVolumeSetting>().CurrentValue`.

## Picture

- **The Graphics Preset reads a different entry after a restart:** it is worked out from the other graphics Settings on load. One of them does not match the entry's table values. See [Graphics Preset](picture-settings.md#graphics-preset).
- **A Setting needs a package that is missing:** the Console names the package once. Install it, or turn the Setting off on the Settings Page.
