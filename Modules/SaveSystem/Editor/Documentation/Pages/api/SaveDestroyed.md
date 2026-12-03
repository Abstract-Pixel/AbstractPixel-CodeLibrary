# SaveDestroyed <!-- level 1 -->

<!-- layout new -->

A component. Forgets this GameObject, then destroys it, so a pickup or a broken object stays gone after a reload.

<!-- type-header AbstractPixel.SaveSystem.SaveDestroyed -->

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Runtime/PublicAPI/SaveDestroyed.cs" "Select the script" -->

Used in [Sample 02: Buttons with no code](../samples/buttons-with-no-code.md).

<!-- action select "Packages/com.abstractpixel.library/Modules/SaveSystem/Samples/02 Buttons With No Code/Buttons With No Code.unity" "Select the sample scene" -->

Part of [Save objects](../guide/save-objects.md).

## In code

Picking up a coin for good:

```cs
void OnTriggerEnter(Collider other)
{
    GetComponent<SaveDestroyed>().DestroyAndForget();
}
```

Call `DestroyAndForget()`. It forgets this GameObject's saved data, then destroys it.
It is equivalent to `SaveActions.Forget(gameObject)` followed by `Destroy(gameObject)`, in that order.

> [!WARNING]
> Call DestroyAndForget, never Destroy directly. Forget must run first, while the [Savable Bridge](../api/SavableBridge.md#savable-bridge) still has this object's entry. Destroy's own teardown unregisters it before a later, separate Forget call could find it.

### Gone marker

Forgetting a scene object writes a **gone marker**. It is a note, filed under this object's [save ID](../api/SavableBridge.md#save-id), that it was removed during play.
It belongs to one [game profile](../api/GameProfile.md#game-profile) like any other data.
It makes the object turn itself off the next time its scene loads.

## If it goes wrong

<details><summary>Show fixes</summary>

- **The object comes back after a reload.** Something called `Destroy(gameObject)` directly instead of `DestroyAndForget()`. See [Forgetting saved data for good](../guide/save-objects.md).

</details>

See also: `SaveTransform`, `SaveActions`, [Forgetting saved data for good](../guide/save-objects.md).

<!-- members AbstractPixel.SaveSystem.SaveDestroyed -->
