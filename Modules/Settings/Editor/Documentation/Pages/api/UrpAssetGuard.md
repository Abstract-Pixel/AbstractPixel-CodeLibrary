# UrpAssetGuard

<!-- layout new -->

Keeps your URP asset unchanged in the Editor: graphics Settings change it during Play mode, and the guard puts the old values back when Play stops.

> [!NOTE]
> Internal: read this to understand how Settings work. Game code does not call it.

<!-- type-header AbstractPixel.Settings.UrpAssetPlayModeGuard -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/UrpAssetGuard/UrpAssetPlayModeGuard.cs" "Select the script" -->

## When you use it

Read this to understand why your URP asset shows no changes after testing.

## Main parts

- **When Play stops**: the saved URP values go back.

## Related

- [Picture Settings guide](../guide/picture-settings.md)

<!-- members AbstractPixel.Settings.UrpAssetPlayModeGuard -->
