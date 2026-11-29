using System.IO;
using AbstractPixel.GameManagement.Editor;
using NUnit.Framework;
using UnityEditor;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-C F03: a scene that holds the BroAudio trigger gets one clear warning when the package is missing.</summary>
    public class MissingBroAudioCheckTests
    {
        private const string TriggerMetaPath = "Packages/com.abstractpixel.library/Modules/GameManagement/Runtime/Audio/BroAudio/GameStateAudioTrigger.cs.meta";

        [Test]
        public void F03_ASceneThatReferencesTheTriggerScriptNeedsBroAudio()
        {
            string sceneText = "MonoBehaviour:\n  m_Script: {fileID: 11500000, guid: " + MissingBroAudioCheck.TriggerScriptGuid + ", type: 3}\n";

            Assert.IsTrue(MissingBroAudioCheck.SceneTextUsesTrigger(sceneText));
        }

        [Test]
        public void F03_ASceneWithoutTheTriggerScriptDoesNotNeedBroAudio()
        {
            string sceneText = "MonoBehaviour:\n  m_Script: {fileID: 11500000, guid: 0123456789abcdef0123456789abcdef, type: 3}\n";

            Assert.IsFalse(MissingBroAudioCheck.SceneTextUsesTrigger(sceneText));
        }

        [Test]
        public void F03_TheTriggerGuidInTheCheckMatchesTheTriggerScriptMeta()
        {
            string metaText = File.ReadAllText(FileUtil.GetPhysicalPath(TriggerMetaPath));

            StringAssert.Contains("guid: " + MissingBroAudioCheck.TriggerScriptGuid, metaText);
        }

        [Test]
        public void F03_TheWarningNamesThePackageAndTheScene()
        {
            string message = MissingBroAudioCheck.BuildMessage("Assets/Scenes/Level1.unity");

            StringAssert.Contains("com.ami.broaudio", message);
            StringAssert.Contains("Assets/Scenes/Level1.unity", message);
        }
    }
}
