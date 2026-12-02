# Game profiles and save slots <!-- level 2 -->

<!-- layout new -->

A [game profile](../api/GameProfile.md#game-profile) is one playthrough. You hold a [GameProfile](../api/GameProfile.md) and call its methods; you never type its ID.

## List the game profiles

```cs
foreach (GameProfile profile in SaveActions.GameProfiles.All)
{
    Debug.Log($"{profile.ProfileNumber} {profile.DisplayName} {profile.LastSaved}");
}
```

`SaveActions.GameProfiles` is never null. With no save system config it's an empty list, and its methods log one clear error instead of throwing.

## Create a new one

```cs
GameProfile created = SaveActions.GameProfiles.CreateNew();
```

The new [game profile](term:game-profile) gets the lowest free [number](../api/GameProfile.md#game-profile-number) and a name like "Game Profile 3". `CreateNew` doesn't open it; call `Open()` next if the player should start playing right away.

## Open one

```cs
GameProfile slot = SaveActions.GameProfiles.Get(2);
slot.Open();
SceneManager.LoadScene(SceneManager.GetActiveScene().name);
```

Watch what a scene shows after Open:

<!-- steps "switch-profile" -->

> [!WARNING]
> **Reload your scenes after opening another game profile.** An object that stays alive across the switch keeps showing the old game profile's values until its scene reloads.

## Continue: open the most recent

```cs
GameProfile lastOpened = SaveActions.GameProfiles.LastOpened;
if (lastOpened != null)
{
    lastOpened.Open();
}
```

`LastOpened` is null on a first launch, so a Continue button should hide or grey out when it is. `SaveActions.GameProfiles.Count` does the same for a Load button when there are no saves at all.

## Rename a slot

```cs
slot.Rename("Hard mode");
```

Renaming changes `DisplayName` only. The number stays the same, so nothing else about the [game profile](../api/GameProfile.md#game-profile) moves.

## Delete a slot

```cs
slot.Delete();
```

Delete removes the [game profile](../api/GameProfile.md#game-profile)'s save files and backups. Deleting slot 2 leaves slot 3 as slot 3; the next new game profile still takes the lowest free number.

## Profile details

Each save updates the open profile's last saved time, last scene and playtime. Put your own fields, such as difficulty, in `profile.Custom`; they're written on the next save and survive a list refresh.

<details><summary>If it goes wrong</summary>

- **Old values stay on screen after opening another game profile:** The scene wasn't reloaded. Reload your scenes after `Open()`.
- **No game profile opens at startup:** The config's Startup Policy is `Manual`. Set it to `AutoSetUp`, or open one from your own main menu. Saving with none open logs an error that names this setting.

</details>

Designers can wire the same actions with no code through [MonoSaveActions](../api/MonoSaveActions.md)'s Open Slot, New Game and On Game Profile Opened.
