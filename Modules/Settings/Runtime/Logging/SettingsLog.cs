using UnityEngine;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Settings errors the developer must always see. GameLogger only prints scripts that opted in, which would hide
    /// these, so they go straight to Unity's logger, the way the save system's SaveLog does.
    /// </summary>
    internal static class SettingsLog
    {
        [HideInCallstack]
        internal static void Error(string message)
        {
            Debug.unityLogger.Log(LogType.Error, (object)message);
        }
    }
}
