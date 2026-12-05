using AbstractPixel.Core.UI;
using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Shows a menu while its state is active: on enter or once effects apply, as chosen; hides it when the state leaves, and while a sub-state (Settings over Pause) is on top.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/State Menu")]
    public class StateMenuReactor : MonoBehaviour
    {
        [SerializeField] private StateSO state;
        [SerializeField] private GameObject content;
        [SerializeField] private MenuRevealTiming reveal = MenuRevealTiming.OnConfigurationsApplied;
        [Tooltip("Hide this menu while another state is on top of its state, and show it again when that state leaves.")]
        [SerializeField] private bool hideWhileCovered = true;

        private StateWatch watch;
        // Back from Settings lands on the Settings button, not on the first button.
        private readonly SelectionMemory coveredSelection = new SelectionMemory();

        private void Awake()
        {
            CreateWatch();
            // The (object) cast picks the Log(type, message, context) overload, not Log(type, tag, message).
            if (content == null)
            {
                Debug.unityLogger.Log(LogType.Warning, (object)RefusalText.MenuHasNoContent(name), this);
                return;
            }
            if (content == gameObject)
            {
                Debug.unityLogger.Log(LogType.Warning, (object)$"[Game management] The State Menu on '{name}' uses its own object as the content, so hiding it would switch the menu itself off for good. Put the menu content on a child object and assign that child as the content. The menu stays as it is.", this);
                return;
            }
            Hide();
        }

        private void OnEnable()
        {
            // A script reload without a domain reload keeps the component but loses this plain C# object.
            if (watch == null)
            {
                CreateWatch();
            }
            watch.Bind();
        }

        private void OnDisable()
        {
            if (watch != null)
            {
                watch.Unbind();
            }
        }

        private void CreateWatch()
        {
            watch = new StateWatch(state, this);
            watch.Entered += HandleEntered;
            watch.Applied += HandleApplied;
            watch.Left += Hide;
            watch.Covered += HandleCovered;
            watch.Uncovered += HandleUncovered;
        }

        private void HandleEntered()
        {
            if (reveal == MenuRevealTiming.OnStateRegistered)
            {
                Show();
            }
        }

        private void HandleApplied()
        {
            Show();
        }

        private void HandleCovered()
        {
            if (hideWhileCovered)
            {
                coveredSelection.RememberSelection(content);
                Hide();
            }
        }

        private void HandleUncovered()
        {
            if (hideWhileCovered)
            {
                Show();
                coveredSelection.RestoreSelection();
            }
        }

        private void Show()
        {
            if (content != null && content != gameObject)
            {
                content.SetActive(true);
            }
        }

        private void Hide()
        {
            if (content != null && content != gameObject)
            {
                content.SetActive(false);
            }
        }
    }
}
