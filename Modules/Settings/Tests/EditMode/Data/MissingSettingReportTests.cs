using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace AbstractPixel.Settings.Tests
{
    // A menu Row asks for its Setting every time the menu builds; the Console must say it once.
    internal class MissingSettingReportTests
    {
        private SettingsRegistry registry;

        [SetUp]
        public void SetUp()
        {
            registry = ScriptableObject.CreateInstance<SettingsRegistry>();
            registry.name = "TestRegistry";
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(registry);
        }

        [Test]
        public void ReportedOnlyOnce()
        {
            SettingsCatalog catalog = SettingsCatalog.Build(registry);
            LogAssert.Expect(LogType.Error, new Regex("TestOtherToggleSetting"));

            catalog.Find(typeof(TestOtherToggleSetting));
            catalog.Find(typeof(TestOtherToggleSetting));
            catalog.Find(typeof(TestOtherToggleSetting));

            LogAssert.NoUnexpectedReceived();
        }
    }
}
