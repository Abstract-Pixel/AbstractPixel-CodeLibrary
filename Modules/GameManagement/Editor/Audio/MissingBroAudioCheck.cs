using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// Without the BroAudio package the Game State Audio Trigger is not compiled, so a scene that holds it shows a Missing Script.
    /// This logs one warning that names the package when such a scene opens. It reads the scene file only when the package is missing.
    /// </summary>
    [InitializeOnLoad]
    internal static class MissingBroAudioCheck
    {
        // The script GUID of Runtime/Audio/BroAudio/GameStateAudioTrigger.cs; a test compares it with the .meta file.
        internal const string TriggerScriptGuid = "08acffe4a3e75b1419ca8bb0374999e0";

        private const string TriggerTypeName = "AbstractPixel.GameManagement.GameStateAudioTrigger, AbstractPixel.GameManagement.BroAudio";

        static MissingBroAudioCheck()
        {
            if (IsBroAudioAssemblyLoaded())
            {
                return;
            }

            EditorSceneManager.sceneOpened += HandleSceneOpened;
        }

        internal static bool SceneTextUsesTrigger(string _sceneText)
        {
            return _sceneText.Contains("guid: " + TriggerScriptGuid);
        }

        internal static string BuildMessage(string _scenePath)
        {
            return "Scene '" + _scenePath + "' holds a Game State Audio Trigger, but the BroAudio package (com.ami.broaudio) is not installed, "
                + "so the component shows as Missing Script. Install BroAudio from https://github.com/man572142/Bro_Audio to bring it back. "
                + "The rest of Game Management works without it.";
        }

        private static bool IsBroAudioAssemblyLoaded()
        {
            return Type.GetType(TriggerTypeName) != null;
        }

        private static void HandleSceneOpened(Scene _scene, OpenSceneMode _mode)
        {
            if (string.IsNullOrEmpty(_scene.path))
            {
                return;
            }

            string physicalPath = FileUtil.GetPhysicalPath(_scene.path);
            if (!File.Exists(physicalPath))
            {
                return;
            }

            if (SceneTextUsesTrigger(File.ReadAllText(physicalPath)))
            {
                Debug.LogWarning(BuildMessage(_scene.path));
            }
        }
    }
}
