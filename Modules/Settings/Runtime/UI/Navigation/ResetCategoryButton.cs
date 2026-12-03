using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Put on a Button inside a settings tab: clicking it puts every Setting of that tab's Category back to its
    /// Default, applies and saves.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class ResetCategoryButton : MonoBehaviour
    {
        [Tooltip("The Category whose Settings go back to their Defaults.")]
        [SerializeField]
        private SettingCategory category;

        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(ResetCategory);
        }

        private void OnDestroy()
        {
            GetComponent<Button>().onClick.RemoveListener(ResetCategory);
        }

        private void ResetCategory()
        {
            SettingsActions.ResetToDefaults(category);
        }
    }
}
