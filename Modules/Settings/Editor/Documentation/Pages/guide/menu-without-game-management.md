# Menu without game management <!-- level 0 -->

<!-- layout new -->

The library has no open and close script. If you do not use game management, you open and close the menu yourself. It is about ten lines.

## The shape of the menu

The menu prefab has an always-on root with one child, **Content**. Content holds everything you see: tabs, Rows, the description panel, and the Back and Reset To Defaults buttons.

Showing or hiding the menu means turning Content on or off. Content has gamepad navigation, so the first Row is selected when it turns on. Keep this shape if you restyle the menu.

## Open and close with the Settings Menu Opener

A menu made by the Settings setup already has the Settings Menu Opener on it, and the setup pages "Where the menu goes" and "How players move in the menu" set it up. By hand it takes four moves (skip move 2 when your menu came from the setup):

1. Put the menu prefab from your Game Copy under your Canvas.
2. On the menu, add the **Settings Menu Opener** component (**Add Component > Abstract Pixel > Settings > Settings Menu Opener**). It finds Content and the Back button by itself.
3. Drag your own "Settings" button into **Open Button**.
4. Press Play.
   <!-- action play-stop -->

> [!TIP]
> The menu starts closed. Your Settings button opens it with its first Row selected. The Back button, Escape and gamepad B close it and give focus back to your button. Values save by themselves, so closing needs no save call.

> [!NOTE]
> **Open button while the menu is open:** the Opener's **Open Button While Open** choice is Hide Button by default. Pick Nothing to leave it, or Hide Object to hide something you choose (for example the Canvas that holds the button). The object must not contain the menu's Opener.

> [!NOTE]
> The manual way still works: switch Content off, then give your button an **On Click** entry (Content, **GameObject > SetActive**, box ticked) and the Back button one with the box empty. The Opener does the same and adds the Escape and focus handling for you.

## Escape or gamepad B to close by hand

Only needed if you do not use the Opener. This part is your code. It also puts the focus back on your button.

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
