# Menu without game management <!-- level 0 -->

<!-- layout new -->

The library has no open and close script. If you do not use game management, you open and close the menu yourself. It is about ten lines.

## The shape of the menu

The menu prefab has an always-on root with one child, **Content**. Content holds everything you see: tabs, Rows, the description panel, and the Back and Reset To Defaults buttons.

Showing or hiding the menu means turning Content on or off. Content has gamepad navigation, so the first Row is selected when it turns on. Keep this shape if you restyle the menu.

## Open and close with no code

1. Put the menu prefab from your Game Copy under your Canvas. Select its child **Content** and switch it off.
2. On your own "Settings" button, add an **On Click** entry: drag Content in, pick **GameObject > SetActive**, tick the box.
3. On the menu's **Back Button**, add an **On Click** entry: drag Content in, pick **GameObject > SetActive**, leave the box empty.

Values save by themselves, so closing needs no save call.

<!-- action play "Press Play" -->

> [!TIP]
> Your Settings button opens the menu with its first Row selected, and the Back button closes it.

## Escape or gamepad B to close

This part is your code. It also puts the focus back on your button.

<!-- action select "Packages/com.abstractpixel.library/Modules/Settings/Samples/01 Settings Menu/Scripts/CloseSettingsOnCancel.cs" "Select CloseSettingsOnCancel.cs" -->

```csharp
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CloseSettingsOnCancel : MonoBehaviour
{
    [SerializeField] private GameObject content;      // the menu's Content
    [SerializeField] private GameObject openButton;   // your "Settings" button

    private void Update()
    {
        if (content.activeSelf == false)
        {
            return;
        }

        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool gamepadB = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        if (escape || gamepadB)
        {
            content.SetActive(false);
            EventSystem.current.SetSelectedGameObject(openButton);
        }
    }
}
```

Put it on any active object and fill the two fields.

> [!NOTE]
> The [sample](../samples/settings-menu.md) does exactly this.
