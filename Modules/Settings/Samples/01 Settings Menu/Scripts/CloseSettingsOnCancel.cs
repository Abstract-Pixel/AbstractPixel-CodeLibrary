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
