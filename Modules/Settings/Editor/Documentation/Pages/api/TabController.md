# TabController and TabPanel

<!-- layout new -->

Switches the menu's tabs: one `TabButton` and one `TabPanel` per Category. It also links gamepad navigation between the tab buttons and the Rows.

<!-- type-header AbstractPixel.Settings.TabController -->

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Runtime/UI/Navigation/TabController.cs" "Select the script" -->

## When you use it

It is already on the menu prefab. Call it only if your own code must open a tab.

## Main parts

- `OnTabSelected(tab, moveIntoPanel)`: shows that tab's panel. With `moveIntoPanel` the first Row gets selected.
- `TabPanel.ShowPanel / HidePanel`: show or hide one panel of Rows.
- `TabPanel.SetFirstElementSelected()`: select the panel's first Row, for gamepads.

## Example

```csharp
using AbstractPixel.Settings;
using UnityEngine;

public class OpenAudioTab : MonoBehaviour
{
    [SerializeField] private TabPanel audioPanel;

    public void ShowAudio()
    {
        audioPanel.ShowPanel();
    }
}
```

## Related

- [DeviceFamilyVisibilityToggler](DeviceFamilyVisibilityToggler.md)
- [Back handling](BackHandling.md)

<!-- members AbstractPixel.Settings.TabController -->

<!-- members AbstractPixel.Settings.TabController+TabData -->

<!-- members AbstractPixel.Settings.TabButton -->

<!-- members AbstractPixel.Settings.TabPanel -->
