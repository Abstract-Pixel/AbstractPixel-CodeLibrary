using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.GameManagement.Tests
{
    /// <summary>Ticket 11b-C F03: only the BroAudio script needs BroAudio. Every other assembly compiles without the package.</summary>
    public class BroAudioAssemblyTests
    {
        private const string ModulePath = "Packages/com.abstractpixel.library/Modules/GameManagement/";
        private const string BroAudioDefine = "ABSTRACTPIXEL_BROAUDIO";

        [System.Serializable]
        private class AsmdefFile
        {
            public string[] defineConstraints;
        }

        private static string Read(string _path)
        {
            return File.ReadAllText(FileUtil.GetPhysicalPath(ModulePath + _path));
        }

        [TestCase("Runtime/AbstractPixel.GameManagement.asmdef")]
        [TestCase("Runtime/Debugger/AbstractPixel.GameManagement.Debugger.asmdef")]
        [TestCase("Editor/AbstractPixel.GameManagement.Editor.asmdef")]
        [TestCase("Tests/AbstractPixel.GameManagement.Tests.asmdef")]
        public void F03_AnAssemblyThatDoesNotUseBroAudioHasNoBroAudioDefineConstraint(string _asmdef)
        {
            string text = Read(_asmdef);

            StringAssert.DoesNotContain(BroAudioDefine, text);
        }

        [Test]
        public void F03_TheRuntimeAssemblyDoesNotReferenceBroAudio()
        {
            string text = Read("Runtime/AbstractPixel.GameManagement.asmdef");

            StringAssert.DoesNotContain("\"BroAudio\"", text);
        }

        [Test]
        public void F03_TheBroAudioAssemblyExistsWithItsVersionDefine()
        {
            string text = Read("Runtime/Audio/BroAudio/AbstractPixel.GameManagement.BroAudio.asmdef");

            StringAssert.Contains("com.ami.broaudio", text);
            StringAssert.Contains(BroAudioDefine, text);
            StringAssert.Contains("\"BroAudio\"", text);
        }

        [Test]
        public void F03_TheBroAudioAssemblyIsSkippedWithoutThePackageSoNoErrorBlocksTheProject()
        {
            string text = Read("Runtime/Audio/BroAudio/AbstractPixel.GameManagement.BroAudio.asmdef");

            AsmdefFile asmdef = JsonUtility.FromJson<AsmdefFile>(text);

            CollectionAssert.AreEqual(new string[] { BroAudioDefine }, asmdef.defineConstraints);
        }

        [Test]
        public void F03_TheTriggerFileHasNoCompilerErrorBranch()
        {
            string text = Read("Runtime/Audio/BroAudio/GameStateAudioTrigger.cs");

            StringAssert.DoesNotContain("#error", text);
        }

        [Test]
        public void F03_TheTriggerIsNotInTheMainRuntimeAssembly()
        {
            Assert.IsFalse(File.Exists(FileUtil.GetPhysicalPath(ModulePath + "Runtime/Audio/GameStateAudioTrigger.cs")));
        }
    }
}
