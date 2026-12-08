using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// On a subheading label that Fill Rows made: hides the label when Show Subheadings is off on the Settings Registry.
    /// </summary>
    public class SettingsSubheading : MonoBehaviour
    {
        private void Awake()
        {
            SettingsRegistry registry = SettingsRegistrySource.Find();
            if (registry != null && registry.ShowSubheadings == false)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
