# Saving complex data with ISavable <!-- level 3 -->

<!-- layout new -->

When `[Save]` fields aren't enough, move the data yourself with `ISavable<TData>`.

## `ISavable<TData>`

Implement `ISavable<TData>` when the saved shape differs from the live fields.
Implement it when the data needs a copy or a conversion on the way in and out.
Implement it when the fields hold things JSON can't store.
A class uses `[Save]` fields or `ISavable`, never both.

**Inventory.cs**: capturing and restoring its own data.

```cs
public class Inventory : ISavable<InventoryData>
{
    public List<string> Items { get; private set; }

    public Inventory()
    {
        Items = new List<string> { "Wooden Sword" };
        SaveActions.Register(this, "player-inventory");
    }

    public InventoryData CaptureData()
    {
        return new InventoryData { Items = new List<string>(Items) };
    }

    public void RestoreData(InventoryData loadedData)
    {
        Items = new List<string>(loadedData.Items);
    }
}
```

**InventoryData.cs**: the plain shape that goes in the save file.

```cs
[Serializable]
public class InventoryData
{
    public List<string> Items = new List<string>();
}
```

`CaptureData` hands the save system a copy, so later changes to `Items` never reach data that was already captured.
`RestoreData` puts the saved items back.
Register on the last line, since saved data may arrive inside that call.

<details><summary>Show the result</summary>

The Saved Objects window lists "player-inventory" under the `GameProfile` file.
The file on disk holds `InventoryData`'s shape, not `Inventory`'s:

```json
"player-inventory": { "Items": ["Wooden Sword", "Potion"] }
```

</details>

## Inventory, Inventory 2, Inventory 3

A plain class or `ISavable` object with no custom [save ID](../api/SavableBridge.md#save-id) uses its class name.
A second live instance of the same class gets "Inventory 2", then "Inventory 3", in the order they register.

**Three inventories, three save IDs**

```cs
Inventory player = new Inventory();   // save ID "Inventory"
Inventory ally = new Inventory();     // save ID "Inventory 2"
Inventory vendor = new Inventory();   // save ID "Inventory 3"
```

The Saved Objects window shows all three as separate cards: Inventory, Inventory 2 and Inventory 3, each with its own Items.
If the order these register in can change between runs, the numbers would swap data between them.

> [!WARNING]
> **Give each one a custom save ID when registration order isn't fixed:** `SaveActions.Register(this, $"inventory-{owner.name}")`.

<details><summary>If it goes wrong</summary>

- **Two instances swap data after a code change.** Their registration order changed, so the numbering changed with it. Give each a custom save ID.
- **"can't register... another object already uses save ID" in the Console.** Two live objects already share an explicit save ID. Make the custom ID unique per instance.

</details>
