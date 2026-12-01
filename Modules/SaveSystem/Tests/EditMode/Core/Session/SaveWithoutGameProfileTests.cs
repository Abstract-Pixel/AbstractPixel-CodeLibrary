using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    // A3 fix round: a developer who skips the one config step (Startup Policy) must get a clear answer, not silence.
    public class SaveWithoutGameProfileTests : SaveSystemSessionFixture
    {
        readonly List<Type> savedFiles = new List<Type>();

        void RecordSave(Type saveFileClass) => savedFiles.Add(saveFileClass);

        [TearDown]
        public void Unsubscribe()
        {
            SaveEventBus.OnSaveCompleted -= RecordSave;
        }

        [Test]
        public void ANewConfig_StartsWithAutoSetUp_SoTheFirstSaveWorks()
        {
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();

            Assert.AreEqual(SaveStartupPolicy.AutoSetUp, config.StartupPolicy);
        }

        [Test]
        public void SaveAll_WithGameProfileDataAndNoGameProfileOpen_LogsOneErrorThatNamesTheSettingAndWhereItIs()
        {
            SaveActions.Register(new PlayerHealth(), "player-health");
            SaveLogAssert.Expect(LogType.Error, new Regex("SaveAll.*no game profile is open.*Startup Policy.*Auto Set Up.*Tools > External Project Tools > Save System"));

            SaveActions.SaveAll();
        }

        [Test]
        public void SaveAll_WithOnlyGlobalData_LogsNothing_EvenWithNoGameProfileOpen()
        {
            SaveActions.Register(new VolumeSetting(), "volume");

            SaveActions.SaveAll();

            Assert.IsTrue(storage.Exists("Global/Settings"), "Global data needs no game profile.");
        }

        [Test]
        public void SaveOneGameProfileFile_WithNoGameProfileOpen_LogsOneError_AndDoesNotSayItSaved()
        {
            SaveEventBus.OnSaveCompleted += RecordSave;
            SaveActions.Register(new PlayerHealth(), "player-health");
            SaveLogAssert.Expect(LogType.Error, new Regex("Save.*Game.*no game profile is open.*Startup Policy"));

            SaveActions.Save<TestGameFile>();

            CollectionAssert.IsEmpty(savedFiles, "Nothing was written, so no save-completed event.");
        }

        [Test]
        public void TheAutomaticSaves_StayQuiet_WithNoGameProfileOpen()
        {
            SaveActions.Register(new PlayerHealth(), "player-health");

            SaveActions.Session.SaveAll();
        }
    }
}
