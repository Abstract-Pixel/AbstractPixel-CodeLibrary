using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class CloseSettingsOnCancel : MonoBehaviour
{
    [SerializeField] private GameObject content;      // the menu's Content
    [SerializeField] private GameObject openButton;   // your "Settings" button

    private bool menuWasOpen;

    private void Start()
    {
        // A controller player has nothing to press until something is selected.
        EventSystem.current.SetSelectedGameObject(openButton);
    }

    private void Update()
    {
        bool menuIsOpen = content.activeSelf;
        if (menuIsOpen != menuWasOpen)
        {
            menuWasOpen = menuIsOpen;
            ShowOpenButtonOnlyWhileMenuIsClosed(menuIsOpen);
        }

        if (menuIsOpen == false)
        {
            return;
        }

        bool escape = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        bool gamepadB = Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame;
        if (escape || gamepadB)
        {
            content.SetActive(false);
        }
    }

    private void ShowOpenButtonOnlyWhileMenuIsClosed(bool _menuIsOpen)
    {
        openButton.SetActive(_menuIsOpen == false);
        if (_menuIsOpen == false)
        {
            EventSystem.current.SetSelectedGameObject(openButton);
        }
    }
}
