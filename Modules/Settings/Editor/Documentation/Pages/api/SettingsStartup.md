# SettingsStartup (startup)

<!-- layout new -->

Starts the Settings Manager before any scene's `Awake`, loads the saved values, and saves when a save is due. This is why `SettingsActions` works from any `Awake`.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.SettingsStartup -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Core/SettingsStartup.cs" "Select the script" -->

## When you use it

Read this to understand the order of startup.

## Main parts

- **Startup order**: make the Settings Manager, read the Registry, load, apply, then raise Loaded.

## Related

- [SettingsActions](SettingsActions.md)
- [Saving](Saving.md)

<!-- members AbstractPixel.Settings.SettingsStartup -->
