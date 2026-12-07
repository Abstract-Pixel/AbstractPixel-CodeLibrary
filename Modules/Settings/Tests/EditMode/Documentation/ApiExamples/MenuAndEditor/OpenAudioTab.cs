// The code example of the API page TabController.md, copied here so it must compile (SettingsApiCoverageTests checks they match).
using AbstractPixel.Settings;
using UnityEngine;

namespace AbstractPixel.Settings.Tests.ApiExamples
{
    public class OpenAudioTab : MonoBehaviour
    {
        [SerializeField] private TabPanel audioPanel;

        public void ShowAudio()
        {
            audioPanel.ShowPanel();
        }
    }
}
