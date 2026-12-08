# Settings

The game's options (graphics, audio, controls, gameplay). One **Registry** lists every Setting, a settings menu shows
them as Rows, and values are saved for you. Words used here are in [GLOSSARY.md](GLOSSARY.md).

You do not put a manager in any scene. Settings start by themselves before the first scene.

**Documentation:** open it from **Tools > External Project Tools > Settings > Open Settings Documentation**. Pages:
[Start here](Editor/Documentation/Pages/guide/start-here.md),
[Daily API](Editor/Documentation/Pages/guide/daily-api.md),
[Make your own Setting](Editor/Documentation/Pages/guide/make-your-own-setting.md),
[Appliers](Editor/Documentation/Pages/guide/appliers.md),
[Picture Settings](Editor/Documentation/Pages/guide/picture-settings.md),
[Upscaler](Editor/Documentation/Pages/guide/upscaler.md),
[Settings Page and Settings setup](Editor/Documentation/Pages/guide/settings-page.md),
[Menu without game management](Editor/Documentation/Pages/guide/menu-without-game-management.md),
[Moving the menu to game management](Editor/Documentation/Pages/guide/menu-with-game-management.md),
[Make a copy](Editor/Documentation/Pages/guide/make-a-copy.md),
[Troubleshooting](Editor/Documentation/Pages/guide/troubleshooting.md).
**Sample:** [01 Settings Menu](Samples/01%20Settings%20Menu/README.md).

## 1. What to install

- **Required:** Universal Render Pipeline (URP), Input System, and the library's **Save System** (Settings are saved
  with it). Set the save system up first: see [its README](../SaveSystem/README.md), section "Quick start"
  (**Tools > External Project Tools > Save System > Set Up Save System**).
- **Optional, Cinemachine:** without it, FOV works on a plain Camera, but the camera sensitivity, camera inversion and
  Camera Shake Settings do nothing.
- **Optional, BroAudio:** without it, the volume Settings do nothing. Install it from the **Asset Store** (it lands in
  `Assets/`) or as a **package** (Package Manager, name `com.ami.broaudio`). For an `Assets/` copy the library adds the
  scripting define `ABSTRACTPIXEL_BROAUDIO` to Project Settings by itself (a one-time recompile); you do nothing.
- A Setting that needs a missing package does nothing and writes one message in the Console that names the package.

## 2. Set up (nine steps)

1. Open **Tools > External Project Tools > Settings > Set Up Settings**. Press Next on step 1 ("Pick the folder"), and
   pick a folder inside Assets. This makes your **Game Copy**: the Registry, the settings menu prefab, one Row prefab
   per Row type (slider, dropdown, toggle) and the description panel. It puts the Registry in Player Settings >
   Preloaded Assets, and adds an Ultra quality level if there is none. The same window opens by itself once per Editor
   session while the project has no Game Copy.
   Steps 2 and 6 below are also done by the setup: "Which Settings do you want?" lets you tick your Settings and builds one Row for each.
2. Open **Project Settings > Abstract Pixel > Settings** (the Settings Page). Tick off the Settings your game does not
   want. Add your own with **Add Setting** (section 6).
3. Click a Setting on the page to change its Default and limits.
4. Fill the Preset table (the Graphics presets) on the same page.
5. Put the menu prefab from your Game Copy under your Canvas (section 3 shows how to open and close it).
6. Select the menu in the scene or the prefab, pick a tab, and press **Fill Rows**. Repeat for each tab. Fill Rows
   makes one Row per Enabled Setting of that tab.
7. If you want, restyle the Row prefabs in your Game Copy. To make your own copy of the menu or a Row, use card "5. Your own look" on the
   Settings Page (section 8).
8. Add what Settings need in each scene (next part).
9. Press Play.

Brightness, motion blur, anti-aliasing, Camera Shake and UI Scale need nothing in the scene.

### Scenes: what the Settings need

A few Settings need a component in the scene: **FOV Setting Applier** on the camera, **Terrain Setting Applier** on
terrains, and camera sensitivity Appliers on Cinemachine cameras that look around. You can add them by hand, or let the
Editor do it:

- On the Settings Page, card "4. Scenes": tick **Set up scenes on save** (saving a scene then adds what is missing and
  says so in the Console), or press **Set up this scene now**.
- The same tick is in the toolbar next to Play, in a **Settings** drop-down.
- Not in the toolbar? Right-click the toolbar and turn on Settings.

### Fix navigation

Card "3. Menus with keyboard and controller" on the Settings Page lists your Settings menus. If one cannot be used with a
keyboard or gamepad, or uses the retired navigation, press **Fix navigation**.

### Settings Page, in short

Left: search box, the Categories and their Settings. Click a Setting to see its fields on the right. A Setting with
a problem (not in Preloaded Assets, a Row pointing at a missing Setting) shows it in place. A range Setting (slider)
has Min and Max (what is stored) and Display Min and Max (the number the player sees). Without a Registry, the page shows
one button, **Open Settings setup**.

## 3. Show the menu without game management

The library has no open/close script. If you do not use game management, you open and close the menu yourself. It is
about ten lines.

**The shape of the menu.** The menu prefab has an always-on root with one child, **Content**, that holds everything
you see (tabs, Rows, description panel, Back and Reset To Defaults buttons). Showing or hiding the menu means turning
**Content** on or off. Content has gamepad navigation, so the first Row is selected when it turns on. Keep this shape
if you restyle the menu.

**No code for open and close:**

1. Put the menu prefab from your Game Copy under your Canvas. Select its child **Content** and switch it off.
2. On your own "Settings" button, add an **On Click** entry: drag Content in, pick **GameObject > SetActive**, tick the box.
3. On the menu's **Back Button**, add an **On Click** entry: drag Content in, pick **GameObject > SetActive**, leave the
   box empty.

Values save by themselves, so closing needs no save call.

**Escape or gamepad B to close, and focus back on the button.** This is your code. This is the smallest version:

```csharp
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CloseSettingsOnCancel : MonoBehaviour
{
    [SerializeField] private GameObject content;      // the menu's Content
    [SerializeField] private GameObject openButton;   // your "Settings" button

    private void Update()
    {
        if (content.activeSelf == false)
        {
            return;
        }

        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool gamepadB = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        if (escape || gamepadB)
        {
            content.SetActive(false);
            EventSystem.current.SetSelectedGameObject(openButton);
        }
    }
}
```

Put it on any active object, and fill the two fields.

**Without Create Settings (by hand).** In the Project window open `Packages/Abstract Pixel Library/Modules/Settings/Runtime/Prefabs`
(or `LocalPackages/AbstractPixelLibrary/...` if the library is a local package). Copy the Row prefabs in
`IndividualPrefabs` and `BaseSettingsMenu` into your folder: select, press Ctrl+D (a plain copy), or right-click >
**Create > Prefab Variant** (library fixes keep flowing in). On your menu copy, drag your Row copies into the Row slots,
then press Fill Rows on each tab.

## 4. Moving that menu to game management later

1. Make sure the menu is a **prefab inside Assets** (drag it from the scene into the Project window if needed).
2. Open game management's setup window, go to the Settings screen step, choose "Use my own" and pick the prefab.
   It adds a **State Menu Reactor** that shows the first child (Content).
3. Remove your own open and close: the SetActive entries in On Click and the Escape/B script.
4. Point the button that opened Settings at a **State Button Requester** for the Settings state.
5. Add a **Back Requester** for the Settings state to the menu, and point the Back button's On Click at `BackRequester.Back`.
6. Check the State Menu Reactor's Content is the **Content** object. Press Play: the button opens Settings, Back and
   Escape leave it, and the gamepad lands on the first Row.

## 5. Daily use: five calls

```csharp
using AbstractPixel.Settings;

public class Example : UnityEngine.MonoBehaviour
{
    private void Awake()
    {
        // 1. Read. Before load it holds the Default.
        float volume = SettingsActions.Get<MasterVolumeSetting>().CurrentValue;

        // 2. Write: applies, updates Rows, saves about a second later.
        SettingsActions.Set<MasterVolumeSetting>(0.5f);

        // 3. React to one Setting's changes.
        SettingsActions.Get<MasterVolumeSetting>().OnValueChanged += newValue => UnityEngine.Debug.Log(newValue);

        // 4. Run when the saved values are read (now, if already read).
        SettingsActions.WhenLoaded(() => UnityEngine.Debug.Log("Settings ready"));
    }

    public void ResetAudio()
    {
        // 5. Back to Defaults: one Category, or all with no argument.
        SettingsActions.ResetToDefaults(SettingCategory.Audio);
    }
}
```

**Where volume goes:** the volume Settings send their value to BroAudio (`BroAudio.SetVolume`) and to any Audio Mixer
Groups listed on the Setting. They never change `AudioListener.volume`, so it stays at 1. To hear a change, play a sound
through BroAudio, or list your Audio Mixer Group on the Setting (its exposed parameter is set in decibels). To check in
code, read `SettingsActions.Get<MasterVolumeSetting>().CurrentValue`.

**Graphics Preset:** its value is the position in the Preset table (`Low`, `Medium`, `High`, `Ultra`, then `Custom` as the
last entry), not a Unity quality level. `Custom` changes nothing by itself. A named entry sets the quality level you
gave it in the table and pushes that row's values to the other graphics Settings. The preset is not stored as typed:
after a load it shows the entry whose values match the other Settings, or `Custom` if none does. A number outside the
table falls back to the Default. To test it, change one of the other graphics Settings and watch the preset follow.

These work from any `Awake`. **More:** `SettingsActions.AnySettingChanged` (any Setting; gives the Setting),
`SettingsActions.HasLoaded`, `SettingsActions.OnSettingsLoaded`. Both Get and Set find the Setting by class, so the
Registry must list it; if not, the Console error names the Registry.

## 6. Make your own Setting

```csharp
using AbstractPixel.Settings;

public class RunTimerSetting : BoolSetting
{
    public RunTimerSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "Run timer", Description = "Show the timer while you play." };
        DefaultValue = true;
    }
}
```

A Setting that only your code reads needs no more. Base classes: `BoolSetting` (toggle), `FloatSliderSetting` and
`IntSliderSetting` (slider; set `MinValue`/`MaxValue`), `OptionsSetting<TOption>` (dropdown; call `SetOptions` with the
values and the texts). One that changes Unity overrides `Apply()`:

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class MyVSyncSetting : OptionsSetting<int>
{
    public MyVSyncSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "VSync", Description = "Wait for the screen." };
        SetOptions(new int[] { 0, 1 }, new string[] { "Off", "On" });
        DefaultValue = 0;
    }

    protected override void Apply()
    {
        QualitySettings.vSyncCount = SelectedOption;
    }
}
```

Then on the Settings Page press **Add Setting** (a plain pop-up list: click an entry, or use the arrow keys and Enter),
pick your class and a Category, and press **Fill Rows** on that tab. From an Editor script or a test, do the same with
`SettingsRegistryEditing.Add<RunTimerSetting>(registry, SettingCategory.Gameplay);` (namespace `AbstractPixel.Settings.Editor`;
it records Undo and returns false with a Console message if nothing was added).
The saved name is the class name. If you rename the class, add `[SettingSaveKey("OldName")]` so old saves still load.

Other hooks you may override (all optional): `ApplyInstantly()` (for a saved value; same as Apply by default),
`OnLoaded()`, `OnAvailabilityChanged(bool)`.

### Your own Applier

An Applier puts a Setting onto a scene object. You write only `Apply`:

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class HudScaleApplier : SettingApplier<HudScaleSetting>
{
    protected override void Apply(HudScaleSetting setting)
    {
        transform.localScale = Vector3.one * setting.CurrentValue;
    }
}

public class HudScaleSetting : FloatSliderSetting
{
    public HudScaleSetting()
    {
        Metadata = new SettingMetadata { DisplayName = "HUD size", Description = "Size of the HUD." };
        MinValue = 0.5f;
        MaxValue = 1.5f;
        DefaultValue = 1f;
    }
}
```

Add the Applier to the object. It waits for load, applies once, and applies again on every change.

## 7. When something is wrong

- **"found no Settings Registry"** (Fill Rows, or Set up scene): the project has no Registry yet. Run **Tools > External
  Project Tools > Settings > Set Up Settings**.
- **"none is in Preloaded Assets"**: you have more than one Registry. Put the one the game uses in
  **Project Settings > Player > Preloaded Assets**.
- **Console error from `Get` naming the Registry:** the Setting class is not in the Registry. Add it with **Add Setting** on the Settings Page.
- A Row is missing: its Setting is not Enabled, is not in the Registry, or the Row was not made yet. Press **Fill Rows**.
  A Row whose Setting cannot be found is hidden, not shown empty.
- Master volume is stored but nothing is heard: BroAudio is not installed (see section 1), or no sound plays
  through BroAudio or the listed Mixer Groups. `AudioListener.volume` is not used.
- The Graphics Preset reads a different entry after a restart: it is worked out from the other graphics Settings on
  load (see section 5). One of them, often Render Scale while an Upscaler is on, does not match the entry's table values.
- Nothing is saved: set up the Save System first (section 1).

## 8. Make a copy

The **Make a copy** window opens from the **Copy the menu** and **Copy a Row type** buttons on card "5. Your own look", from the **Copy…** button of an opened
Setting on the Settings Page, and from a Registry in the Project window (right-click > **Settings > Make a copy of this
Registry**). For a Setting it has two choices:

- **Change how it looks:** same Setting, same saved value. You only restyle the copy, and the menu starts using it.
- **Make a new Setting from this one:** a separate Setting with its own saved value. The old one stays.

Pick the name and folder, then press **Make copy**.

The menu has an empty **Controls** tab for rebinding. Put your rebinding UI under its "Controls Content - put your
rebinding UI here" object. Fill Rows leaves this tab alone.
