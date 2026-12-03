using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The hidden helper object Settings makes in code and keeps across scenes, for the work that needs a frame or
    /// a quit message. Game code never adds it: SettingsStartup does.
    /// </summary>
    [AddComponentMenu("")]
    internal sealed class SettingsRunner : MonoBehaviour
    {
        internal static SettingsRunner Create()
        {
            GameObject runnerObject = new GameObject("Settings Runner");
            runnerObject.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(runnerObject);
            return runnerObject.AddComponent<SettingsRunner>();
        }

        private void Update()
        {
            SettingsStartup.SaveIfDue(Time.realtimeSinceStartupAsDouble);
        }

        // Runs before Application.quitting, where the save system stops; so the last change is still written.
        private void OnApplicationQuit()
        {
            SettingsStartup.SaveIfUnsaved();
        }
    }
}
