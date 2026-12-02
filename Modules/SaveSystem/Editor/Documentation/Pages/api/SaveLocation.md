# SaveLocation <!-- level 2 -->

<!-- layout new -->

An enum. One of the three places saved data can live: Global, [Game Profile](../api/GameProfile.md#game-profile) or Scene.

<!-- type-header AbstractPixel.SaveSystem.SaveLocation -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Config/SaveLocation.cs" "Select the script" -->

Part of [What is saved where](../guide/what-is-saved-where.md).

## In code

Picking a save location for a module's save file:

```cs
[SaveFileDefaults("Ghost Runs", SaveLocation.GameProfile)]
public sealed class GhostRunsSaveFile : ISaveFile
{
}
```

See [Save locations](../guide/what-is-saved-where.md#the-three-save-locations) for what each value holds.

## Values

### Save location

There are never more than three save locations, and developers can't add their own.

### Global

Belongs to the player's machine, shared by every game profile.
Settings and input bindings live here.
Global is only ever a save location, never the name of a save file.

### Game profile

Belongs to one playthrough. The default save location.
See `GameProfile` for what one playthrough holds.

### Scene

Belongs to one scene within one game profile, such as which chests in the Forest scene are open.
It is always nested inside a game profile, never on its own.
Not to be confused with a Unity scene asset, which is a different thing with the same name.

See also: [Save locations](../guide/what-is-saved-where.md#the-three-save-locations), `SaveFileDefaultsAttribute`.

<!-- members AbstractPixel.SaveSystem.SaveLocation -->
