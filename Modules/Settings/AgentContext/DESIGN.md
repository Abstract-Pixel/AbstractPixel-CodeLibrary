# Settings module: target design

What the module looks like after the plan. Every line follows an owner answer in [DECISIONS.md](DECISIONS.md)
(Q numbers in brackets). Problems it fixes are in [ANALYSIS.md](ANALYSIS.md). Words follow the [glossary](../GLOSSARY.md).
Tickets build this; they do not re-decide it.

## 1. Shape (unchanged)

Registry asset (plain-class Settings, by Category) → Settings Manager (load, restore, apply, save) → Rows (uGUI) and
Appliers (scene objects). Runtime UI stays uGUI; editor tools use UI Toolkit. One change: the Settings Manager is no
longer an object in a scene; it starts itself in code (section 4).

## 2. A Setting

```csharp
// A Setting that only game code reads: no apply code at all. (Q19)
public class RunTimerSetting : BoolSetting
{
    public RunTimerSetting()
    {
        DefaultValue = true;
    }
}

// A Setting that changes Unity: one override.
public class VSyncSetting : OptionsSetting<int>
{
    public VSyncSetting()
    {
        SetOptions(new int[] { 0, 1 }, new string[] { "Off", "On" });
        DefaultValue = 0;
    }

    protected override void Apply()
    {
        QualitySettings.vSyncCount = SelectedOption;
    }
}
```

- **Optional overrides only** (Q19): `Apply()`, `ApplyInstantly()` (on load; defaults to `Apply`), `OnLoaded()`,
  `OnAvailabilityChanged(bool)`. The base class lists them in one commented block so a reader sees every hook in one place.
- **Defaults in the constructor.** No code re-writes inspector values on validate; the `isDefaultValuesPreGenerated`
  machinery is deleted. A Setting whose options come from the hardware (resolution, monitor) builds them at runtime.
- **One non-generic face**, `ISettingBackend`, with `Metadata`, `SaveKey`, `Category`, `IsEnabled`, `IsAvailable` (Q11),
  `BoxedValue` and `TrySetFromBoxed(object)`. The seven type switches go; the Preset, description panel and save code
  talk to this face.
- **Save Key** = the class name, unless `[SettingSaveKey("OldName")]` keeps an old name after a rename.
- **Resolution** saves `width x height`, not a list position.
- `StringOptionsSetting` is removed; `OptionsSetting<TOption>` (renamed from `BaseOptionsSetting`, `[MovedFrom]`) covers it.
- Settings keep **no lists of scene objects** (Q3).

## 3. Daily API: `SettingsActions` (Q8, Q18)

| Call | What it does |
|---|---|
| `Get<TSetting>()` | The Setting; read `.CurrentValue`. Logs an error naming the Registry when missing. |
| `Set<TSetting>(value)` | Set, apply, re-check Dependency Rules, update Rows, ask the manager to save. Rows use this same call. |
| `setting.Changed` | One Setting's value changed. |
| `AnySettingChanged` | Any Setting changed (gives the Setting). |
| `ResetToDefaults(category)` / `ResetToDefaults()` | One Category or all; applies and saves. |
| `WhenLoaded(callback)` | Runs now if Loaded, else once when Loaded (sticky). `OnSettingsLoaded` and `HasLoaded` stay. |

Removed: `GetValue<TSetting, TValue>`, `SetValue`, `ApplySetting` (replaced by `Get` and `Set`).

## 4. Start and saving (Q9, Q23, Q27 to Q30)

**Start (no singleton).** The scene-object singleton caused race conditions ("Settings not initialized", "Settings not
loaded yet"). The Settings Manager now starts itself, like save v2 and the scene system:

- Plain code runs before the first scene loads: it finds the game's Registry, builds every Setting, applies Defaults
  and reads the save. No Settings Manager in any scene, so nothing can ask "too early".
- The Registry is found through **Preloaded Assets** (Player Settings), like the scene system and game management. In
  the Editor, Play finds it by type. Create Settings adds it; the Settings Page warns when it is missing.
- A hidden helper object, made in code and kept across scenes, does the per-frame work: the save delay, the FPS
  counter, the Settings Volume, scene-load hooks.
- Unity does not promise whether save or Settings starts first, so Settings makes sure the save system has started.
  A test covers the order. Statics reset on every Play (domain reload off).
- **Loaded:** with save v2 (the Lab), Settings are Loaded before the first scene. With save v1 (Rally), which reads
  files over several frames, Settings exist at once with Defaults and become Loaded a few frames later; `WhenLoaded`
  covers that gap until Rally moves to save v2.
- Rally: the Settings Manager leaves `ManagerBootScene`; Rally's Registry goes into Rally's Preloaded Assets.

**Saving.**

- Only the Settings Manager saves: about 1 second after the last change, and on quit. Rows never save.
- **One save adapter file** holds every save-system call. `#if ABSTRACTPIXEL_SAVE_V2` picks v2's API; otherwise v1's.
  On library `main` the package version becomes 2.0.0 and a versionDefine on `com.abstractpixel.library` sets the
  symbol. Rally's branch stays 1.x, so it compiles the v1 half. Same Settings code on both branches.
- Old saves keep loading: same file, same keys (class names), plus `[SettingSaveKey]` for renames.

## 5. Picture Settings: the Settings Volume (Q4)

- The Settings Manager creates one hidden global Volume (DontDestroyOnLoad, highest priority) with a profile built in code.
- **Brightness Offset:** on each scene load the manager reads the exposure the level was designed with and writes
  level exposure + offset. Local volumes (Rally level 10's tunnel) get the offset added to their own exposure.
- **Motion blur** (and any future on/off picture Setting): a plain override in the Settings Volume; "off" is an
  explicit override, so it wins everywhere.
- Deleted: `BrightnessSettingApplier`, `MotionBlurSettingApplier`, `SettingsOverlayVolume`, the profile lists.
  Rally's 27 per-level components are removed.
- **Software anti-aliasing** applies to every camera automatically when the camera renders; its Applier is deleted.

## 6. Appliers (Q3, Q13)

```csharp
[RequireComponent(typeof(CinemachineCamera))]
public class FOVSettingApplier : SettingApplier<FOVSetting>
{
    protected override void Apply(FOVSetting _setting)
    {
        GetComponent<CinemachineCamera>().Lens.FieldOfView = _setting.CurrentValue;
    }
}
```

- `SettingApplier<TSetting>` does bind, unbind, wait-for-Loaded and re-apply on change. A kind writes only `Apply`.
- Kinds that stay: FOV (Camera or Cinemachine), camera sensitivity and inversion (Cinemachine axis), Terrain.
- **Zero-setup Settings (no Applier at all):** Camera Shake multiplies every Cinemachine Impulse Listener's designed
  Gain (Q25); UI Scale divides every screen-space Canvas Scaler's reference resolution, skips World Space, and honours
  an `IgnoreUIScale` component (Q26). The manager reaches objects on scene load, on change and when they appear later.

## 7. New Settings (Q5, Q6, Q17)

- **Upscaler** (Graphics): lists only what this Unity version and the installed packages support. 6.3 to 6.6: Off,
  FSR 1, STP through `upscalingFilter`. 6.7 and later (`#if UNITY_6000_7_OR_NEWER`): adds DLSS 4 and FSR 2/3/4 through
  `UniversalRenderPipeline.SetUpscaler` and `availableUpscalerIds`. Render scale is unavailable when no upscaler is on
  (a Dependency Rule). MSAA is forced off while a temporal upscaler runs.
- **Reset to Defaults:** a button on each tab of the plain menu.
- **FPS counter** (Display): Off / FPS / FPS and frame time; drawn by the manager on its own overlay; real frames over
  the last 0.5 s of unscaled time; corner and size on the Settings Page.
- **Camera Shake** and **UI Scale**: section 6.

## 8. Optional packages (Q12)

The core assembly needs only URP, Core and SaveSystem. Cinemachine parts (FOV on Cinemachine, camera axis, Camera
Shake) and BroAudio parts (volume Settings) switch on through versionDefines. Without a package the module compiles,
and a Setting that needs it reports one clear error naming the package. Use game management ticket 11b-C's method if
it has closed by then.

## 9. Editor tools (Q10, Q14, Q15, Q16)

- **Settings Page** (Project Settings > Abstract Pixel > Settings), in game management's look (`AbstractPixel.Core.Editor.UI`):
  Categories and Settings on the left with search; one Setting's fields on the right; "Add Setting" lists only types
  not yet in the Registry for the chosen Category; problems shown in place (missing type, duplicate, Registry not in
  Preloaded Assets, a Row pointing at a missing Setting).
- **Preset table** on the same page: rows are Settings, columns are tiers, cells use each Setting's own control, a
  header row picks Unity's quality level.
- **Create Settings** (a button on the page when the project has no Registry): copies the Template Registry, then the
  plain menu, Rows (slider for float and int, dropdown, toggle) and description panel into a folder the developer picks
  (the Game Copy, section 11), and adds the Registry to Preloaded Assets.
- **Fill Rows** (a button on each tab of the menu, in the inspector): makes one Row per Enabled Setting of that
  Category, using the Row prefabs set on the menu copy (one slot per Row type; Create Settings fills the slots with
  the Game Copy's Rows).
- **Game management hook:** a small editor interface in `Core.Editor` ("a module that can make a Settings screen").
  Settings implements it with Create Settings; game management's onboarding step 4 calls it when an implementation
  exists, else copies its placeholder as today. Neither module references the other.
- Look prototyped first and approved by the owner (ticket 01).

## 10. Setup after the plan (the target workflow)

1. Project Settings > Abstract Pixel > Settings > **Create Settings**; pick a folder.
2. Tick off (disable) Settings the game does not want; add custom ones with **Add Setting**.
3. Set Defaults and limits on the page.
4. Fill the Preset table.
5. Drop the Game Copy menu prefab where the game opens Settings. With game management, its onboarding does this and
   the opening and closing; without it, the game opens and closes the menu its own way (section 11).
6. Press **Fill Rows** on each tab.
7. Restyle the Game Copy's Row prefabs if wanted.
8. Put a FOV Applier on the camera; a Terrain Applier on terrains; sensitivity Appliers on Cinemachine cameras that look around.
9. Press Play.

Brightness, motion blur, anti-aliasing, Camera Shake and UI Scale need no step, and no Settings Manager goes in a
scene. Nine steps, under the 12-step goal.

## 11. The menu with and without game management (Q16, Q37, Q40)

The library adds **no open/close script** for the menu (Q37). Game management's menu states already open, close,
focus and navigate menus. A game that chooses not to use game management opens and closes the menu its own way.

### 11.1 The Game Copy: copies of the Rows and of the menu

Create Settings copies these into a folder the developer picks (Q16), so the game owns and restyles them:

- **One Row prefab per Row type:** slider (float and int), dropdown, toggle. Plus the description panel.
- **The whole settings menu prefab**, with its Row slots pointing at the copied Rows.

They are plain copies: a library update never changes how the game's menu looks. Doing it by hand instead (no
Create Settings, or a second style later):

1. In the Project window, open the library's prefab folder (`Modules/Settings/Runtime/Prefabs/`).
2. Each Row prefab: select it and press Ctrl+D for a plain copy, or right-click > Create > Prefab Variant if the game
   wants library fixes to flow into its Rows (its own style stays as overrides). Move the copy into the game's folder.
3. The menu prefab: copy it the same way.
4. On the menu copy, drag the game's Row copies into the Row slots, so Fill Rows uses them.
5. Press Fill Rows on each tab.

**Shape rule for the menu prefab** (it makes the hand-over in 11.3 work with no rework): the root object stays switched
on and holds one child, **Content**, which holds everything visible (tabs, Rows, description panel, Back and Reset
buttons). Showing or hiding the menu means switching Content on or off. Content carries the library's gamepad
navigation (`AutoSpatialNavigation` from Core), so the first Row is selected when Content turns on.

### 11.2 Standalone: a game without game management

1. Create Settings (or the hand-made copies above).
2. Put the menu copy in the scene, under the game's Canvas, with Content switched off.
3. Opening: the game's own "Settings" button calls `GameObject.SetActive(true)` on Content from its On Click list
   (no code), or the game's own script does it.
4. Closing: the menu's Back button calls `GameObject.SetActive(false)` on Content the same way.
5. Escape or gamepad B to close, and putting focus back on the button that opened the menu, are the game's own code
   (a few lines). The docs show the smallest version; the stranger test measures how much a game had to write (Q39).

Values save by themselves, so closing the menu needs no save call.

### 11.3 Handing an existing menu over to game management later

A game that started standalone moves its menu over like this. Game management's onboarding window already supports
"use my own Settings menu".

1. The menu must be a **prefab inside Assets**. A menu that lives only in a scene: drag it into the Project window first.
2. Onboarding window, the Settings screen step: choose "use my own menu" and pick the menu prefab. Onboarding makes
   the Settings state and adds a **State Menu Reactor** to the prefab root, showing its **first child** (Content, by
   the shape rule above).
3. Remove the game's own opening and closing: the SetActive entries in On Click lists and the Escape or B code.
4. The button that opened Settings: point its On Click at a **State Button Requester** that enters the Settings state
   (onboarding's to-do list says this too).
5. The menu: add a **Back Requester** set to the Settings state and point the Back button's On Click at
   `BackRequester.Back`. Onboarding does this for its own copy, not for "your own menu" (gap 1 below).
6. Check the State Menu Reactor's Content is the Content object. Press Play: Settings opens from its button, Back and
   Escape leave the state, the gamepad lands on the first Row.

Without the onboarding window the steps are the same, plus making the Settings state in the catalog by hand.

### 11.4 Gaps in game management today (flagged, not built)

1. **No Back Requester for an own Settings menu.** Onboarding wires Back only on its library copy. Smallest fix: when
   "use my own menu" is chosen for Settings, also add a Back Requester for the Settings state and wire a child button
   named "Back Button" if there is one (about 10 lines in game management's onboarding builder). Waits for the owner.
2. **Prefabs only.** The own-menu field does not take scene objects. Docs only: make a prefab first (11.3 step 1).
3. **First child is Content.** A menu with another shape hides the wrong part. Docs only: the shape rule in 11.1;
   onboarding's to-do already says to check Content.
4. **The game's own open/close code is not detected.** Docs only: 11.3 step 3.

## 12. Docs (Q24, Q38)

- **README first, before hardening** (Q38): the daily-API ladder, the nine setup steps, the standalone path (11.2) and
  the hand-over path (11.3). It is the front door: the stranger test reads only the README and the public API.
- **Docs pages and the sample after hardening**, so they describe the fixed version.

Pages in the docs engine's format (Markdown pages plus a contents tree) under `Modules/Settings/Editor/Documentation/Pages/`:
Start here, Daily API, Make your own Setting, Appliers, Picture Settings, Upscaler, Settings Page, Troubleshooting.
The in-Editor window hookup waits for game management tickets 12a and 12b. One sample in `Modules/Settings/Samples/`
(editor-only assembly, library rule) shows the standalone menu of section 11.2.

## 13. Size

Rough target: the runtime shrinks by about a quarter (the six lists, seven type switches, two appliers, the overlay
class and the default-generation code go), while it gains the Settings Volume, the save adapter, five new Settings and
the zero-setup handlers. The editor side grows by the Settings Page and Create Settings, and the debug toolbar drawer
is folded into the page.
