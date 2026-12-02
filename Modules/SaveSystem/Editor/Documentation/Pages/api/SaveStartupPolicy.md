# SaveStartupPolicy <!-- level 2 -->

<!-- layout new -->

An enum. Decides whether the save system opens a [game profile](../api/GameProfile.md#game-profile) on its own before the first scene, or waits for your game profile list screen to call `OpenGameProfile`.

<!-- type-header AbstractPixel.SaveSystem.SaveStartupPolicy -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/Config/SaveStartupPolicy.cs" "Select the script" -->

Part of [Game profiles and save slots](../guide/save-slots.md).

## In the Inspector

Set by the save system config's **Startup Policy** field. See `SaveSystemConfigSO`.

## Values

### Manual

The save system doesn't load or save anything on its own.
Your game profile list screen calls `OpenGameProfile` or `NewGame` when the player chooses.

### AutoSetUp

Opens the most recently used game profile before the first scene, making one if none exists.

See also: `SaveSystemConfigSO`, [Game profiles and save slots](../guide/save-slots.md).

<!-- members AbstractPixel.SaveSystem.SaveStartupPolicy -->
