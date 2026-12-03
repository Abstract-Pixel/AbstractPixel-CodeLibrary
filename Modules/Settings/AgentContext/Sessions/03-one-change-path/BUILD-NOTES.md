# Build notes: 03-one-change-path (partial, CONTINUE)

Rally save version: v2, confirmed in Rally code (RallyV1SaveConverter, SaveFiles.Settings). Built v2 only.

## Built
Settings start in code (SettingsStartup, BeforeSceneLoad), no singleton. SettingsManager is a plain internal class.
SettingsActions: Get, Set, AnySettingChanged, ResetToDefaults, WhenLoaded. SettingsSaveAdapter holds every save call.
SettingsSaveDelay + hidden SettingsRunner save 1 s after the last change and on quit.

## Checked
- TEST: EditMode 31/31 (SettingsChangePathTests, SettingsSaveDelayTests, WhenLoadedTests). Lab compile clean.
## Not checked
- UNVERIFIED: PlayMode tests (Editor closed during run), Rally compile, Rally walks, scene object removal. See PROGRESS.md Handover.

## Surprises
- Save ID: Settings are now saved under the Registry's new "Save ID" field (default "Settings"). Rally's Registry is set
  to the old ID so players keep their Settings. Lab Settings saved before this change are not read (dev data only).
- Save system: new SaveStartup.EnsureStarted and InternalsVisibleTo("AbstractPixel.Settings"), so Settings can start it first.
- BaseSetting.SetValue is now internal (one change path). Set<T> takes object and converts whole numbers to float.
- Settings Runner object (hidden, kept across scenes) exists in every Play.
- SettingsActions.Get(Type) added: Rally and appliers look Settings up by a runtime type.

## Decided without you
- Editor finds the Registry: Preloaded Assets first, else the only Registry under Assets (package template ignored).
- A Settings restart inside one Play keeps WhenLoaded callbacks; only a new Play forgets them.
