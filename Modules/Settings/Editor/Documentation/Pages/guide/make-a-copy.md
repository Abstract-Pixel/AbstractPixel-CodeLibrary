# Make a copy <!-- level 1 -->

<!-- layout new -->

Copy a Setting, a Row type, the menu or a whole Registry, and change the copy. The library's originals stay as they are.

## Where to find it

The **Make a copy** window opens from:

- the **Copy the menu** and **Copy a Row type** buttons on card "5. Your own look" of the [Settings Page](settings-page.md#the-settings-page);
- the **Copy…** button of an opened Setting on the Settings Page;
- a Registry in the Project window: right-click it, then **Settings > Make a copy of this Registry**.

## For a Setting: two choices

- **Change how it looks:** the same Setting with the same saved value. You only restyle the copy, and the menu starts using it.
- **Make a new Setting from this one:** a separate Setting with its own saved value. The old one stays.

Pick the name and folder, then press **Make copy**.

## By hand

Without the Settings setup, open `Packages/Abstract Pixel Library/Modules/Settings/Runtime/Prefabs` in the Project window (or `LocalPackages/AbstractPixelLibrary/...` if the library is a local package). Copy the Row prefabs in `IndividualPrefabs` and `BaseSettingsMenu` into your folder: select and press Ctrl+D for a plain copy, or right-click > **Create > Prefab Variant** so library fixes keep flowing in.

<!-- action ping "Packages/com.abstractpixel.library/Modules/Settings/Runtime/Prefabs/BaseSettingsMenu.prefab" "Show the library menu prefab" -->

On your menu copy, drag your Row copies into the Row slots, then press **Fill Rows** on each tab.
