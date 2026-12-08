using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Opens and closes the Settings menu with no code. Add it to the Settings Menu prefab and drag in your own
    /// "Settings" button. The menu starts closed. Your button opens it and selects the first Row. The Back button,
    /// Escape, gamepad B (Circle) and the Start / Menu button close it and give focus back to your button.
    /// </summary>
    [AddComponentMenu("Abstract Pixel/Settings/Settings Menu Opener")]
    public class SettingsMenuOpener : MonoBehaviour
    {
        private const string CONTENT_NAME = "Content";
        private const string BACK_BUTTON_PATH = "Content/Back Button";

        [Tooltip("Your own button that opens the menu. It gets focus again when the menu closes.")]
        [SerializeField] private Button openButton;
        [Tooltip("The menu's Back button. Found for you when the component is added.")]
        [SerializeField] private Button backButton;
        [Tooltip("The part of the menu that is shown and hidden. Found for you when the component is added.")]
        [SerializeField] private GameObject content;
        [Tooltip("Hides the menu when the scene starts.")]
        [SerializeField] private bool startClosed = true;
        [Tooltip("Escape, gamepad B (Circle) and the Start / Menu button close the menu. Turn this off to close it only with Back.")]
        [SerializeField] private bool closeOnCancel = true;
        [Tooltip("Escape closes the menu. The setup window's input choice sets this.")]
        [SerializeField] private bool cancelWithKeyboard = true;
        [Tooltip("Gamepad B (Circle) and the Start / Menu button close the menu. The setup window's input choice sets this.")]
        [SerializeField] private bool cancelWithGamepad = true;
        [Tooltip("Mouse clicks work on the menu. Off turns the menu's click detection off, so only keyboard and controller work. The setup window's input choice sets this.")]
        [SerializeField] private bool mouseWorks = true;
        [Tooltip("What happens to your open button while the menu is showing. Hide Button is the default. Hide Object hides the object you choose below, for example the Canvas that holds the button.")]
        [SerializeField] private OpenButtonWhileOpen openButtonWhileOpen = OpenButtonWhileOpen.HideButton;
        [Tooltip("Used when the choice above is Hide Object. It must not contain this Opener, or the menu could not close.")]
        [SerializeField] private GameObject objectToHide;
        [Tooltip("Optional: an extra action that also closes the menu, for example your Input Actions' UI/Cancel.")]
        [SerializeField] private InputActionReference extraCancelAction;

        public bool IsOpen => content != null && content.activeSelf;

        private void Reset()
        {
            Transform contentTransform = transform.Find(CONTENT_NAME);
            if (contentTransform != null)
            {
                content = contentTransform.gameObject;
            }
            Transform back = transform.Find(BACK_BUTTON_PATH);
            if (back != null)
            {
                backButton = back.GetComponent<Button>();
            }
        }

        private void Awake()
        {
            if (!mouseWorks)
            {
                foreach (GraphicRaycaster raycaster in GetComponentsInChildren<GraphicRaycaster>(true))
                {
                    raycaster.enabled = false;
                }
            }
            if (openButton != null)
            {
                openButton.onClick.AddListener(Open);
            }
            if (backButton != null)
            {
                backButton.onClick.AddListener(Close);
            }
            if (startClosed && content != null)
            {
                content.SetActive(false);
            }
            bool startsOpen = content != null && content.activeSelf;
            if (startsOpen)
            {
                SetOpenButtonShown(false);
            }
        }

        private void Start()
        {
            // A keyboard or controller player has nothing to press until something is selected.
            if (openButton != null && EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
            {
                EventSystem.current.SetSelectedGameObject(openButton.gameObject);
            }
        }

        private void OnDestroy()
        {
            if (openButton != null)
            {
                openButton.onClick.RemoveListener(Open);
            }
            if (backButton != null)
            {
                backButton.onClick.RemoveListener(Close);
            }
        }

        private void Update()
        {
            if (closeOnCancel && IsOpen && CancelWasPressed())
            {
                Close();
            }
        }

        /// <summary>Shows the menu and selects its first Row, so a keyboard or controller player can move at once.</summary>
        public void Open()
        {
            if (content == null)
            {
                // Thrown, not logged: library Runtime code has no Debug.Log, and a throw reaches the Console as an error too.
                throw new System.InvalidOperationException("[Settings] The Settings Menu Opener on " + name + " has no Content to show. Drag the menu's Content object into its Content field.");
            }
            content.SetActive(true);
            SetOpenButtonShown(false);
            StartCoroutine(SelectFirstRowNextFrame());
        }

        /// <summary>Hides the menu and gives focus back to your open button.</summary>
        public void Close()
        {
            if (content == null)
            {
                return;
            }
            content.SetActive(false);
            SetOpenButtonShown(true);
            Select(openButton != null ? openButton.gameObject : null);
        }

        // Shows or hides what the "while open" choice names. A missing object does nothing.
        private void SetOpenButtonShown(bool _shown)
        {
            GameObject target = null;
            if (openButtonWhileOpen == OpenButtonWhileOpen.HideButton && openButton != null)
            {
                target = openButton.gameObject;
            }
            else if (openButtonWhileOpen == OpenButtonWhileOpen.HideObject)
            {
                target = objectToHide;
            }
            if (target != null && target != gameObject)
            {
                target.SetActive(_shown);
            }
        }

        // The menu builds its layout and navigation when it is switched on, so the first Row is picked one frame later.
        private IEnumerator SelectFirstRowNextFrame()
        {
            yield return null;
            Select(FirstRow());
        }

        private GameObject FirstRow()
        {
            foreach (Selectable selectable in content.GetComponentsInChildren<Selectable>(false))
            {
                bool isBack = backButton != null && selectable.gameObject == backButton.gameObject;
                if (selectable.IsInteractable() && !isBack && selectable.GetComponent<Scrollbar>() == null)
                {
                    return selectable.gameObject;
                }
            }
            return backButton != null ? backButton.gameObject : null;
        }

        private static void Select(GameObject _target)
        {
            if (EventSystem.current != null)
            {
                EventSystem.current.SetSelectedGameObject(_target);
            }
        }

        private bool CancelWasPressed()
        {
            Keyboard keyboard = Keyboard.current;
            if (cancelWithKeyboard && keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                return true;
            }
            Gamepad gamepad = Gamepad.current;
            if (cancelWithGamepad && gamepad != null && (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame))
            {
                return true;
            }
            return extraCancelAction != null && extraCancelAction.action != null && extraCancelAction.action.WasPressedThisFrame();
        }
    }
}
