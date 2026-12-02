# Forgetting saved data for good <!-- level 1 -->

<!-- layout new -->

A coin that was picked up should stay picked up.
Destroy alone isn't enough.

## Why a plain Destroy isn't enough

The coin is a GameObject placed in the scene.
Every time the scene loads, Unity creates it fresh from the scene file, with its collider and its sprite intact.
Plain `Destroy` only removes it from the running game.
It leaves no trace the save system can find on the next load, so the coin comes back.

A coin that was picked up needs a note that says so.
That note is the [gone marker](../api/SaveDestroyed.md#gone-marker), written by [Forget](../api/SaveActions.md#forget).

## Forget it, then destroy it

With a line of code, call `SaveActions.Forget` before `Destroy`.
[Forget](term:forget) needs the [Savable Bridge](../api/SavableBridge.md#savable-bridge) still on the GameObject, so it has to run first.

**Coin.cs**: forgetting before destroying.

```cs
void OnPickedUp()
{
    SaveActions.Forget(gameObject);
    Destroy(gameObject);
}
```

With no code, add the [SaveDestroyed](../api/SaveDestroyed.md) component and call its `DestroyAndForget` from a UnityEvent, such as a button's On Click.

> [!WARNING]
> **Always forget before you destroy.** Destroy's own teardown unregisters the object first, so a separate, later Forget call can no longer find its entry.

Step through what the save file and the next load see:

<!-- steps "forget" -->

## What the save file keeps

Forgetting a scene object doesn't remove its entry.
It replaces it with a [gone marker](term:gone-marker), so the save system remembers the object should stay off.

<details><summary>Show the result</summary>

```json
"9b1c44d0-.../a7e2f310-...": {
  "name": "Assets/Scenes/Level.unity/Coin (3)/Coin",
  "gone": true
}
```

Next time the scene loads, the coin's [Savable Bridge](../api/SavableBridge.md#savable-bridge) reads the gone marker and turns the GameObject off before any other script's `Start` runs.

</details>

A plain class or a [spawned copy](term:spawned-copy) works differently.
Forget removes its entry outright, since nothing will create that object again on its own.
A gone marker belongs to one [game profile](../api/GameProfile.md#game-profile), so a new game has the coin again.

<details><summary>If it goes wrong</summary>

- **A picked-up coin comes back after a reload.** Something called `Destroy` without `Forget` first. Use `SaveActions.Forget(gameObject)` or `SaveDestroyed.DestroyAndForget`.
- **Forget logs an error and changes nothing.** No game profile is open. Forgetting `GameProfile` or Scene data needs one.

</details>
