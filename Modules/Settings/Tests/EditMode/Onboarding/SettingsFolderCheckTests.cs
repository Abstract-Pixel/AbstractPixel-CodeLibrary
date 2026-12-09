using AbstractPixel.Settings.Editor;
using NUnit.Framework;

namespace AbstractPixel.Settings.Tests
{
    internal class SettingsFolderCheckTests
    {
        [TestCase("Assets/ProjectServices/Settings", "Assets/ProjectServices/Settings")]
        [TestCase("Assets/ProjectServices/Settings/", "Assets/ProjectServices/Settings")]
        [TestCase("  Assets/ProjectServices/Settings  ", "Assets/ProjectServices/Settings")]
        [TestCase("Assets\\ProjectServices\\Settings\\", "Assets/ProjectServices/Settings")]
        [TestCase("Assets//ProjectServices///Settings", "Assets/ProjectServices/Settings")]
        [TestCase("Assets/", "Assets")]
        [TestCase("", "")]
        [TestCase(null, "")]
        public void Normalize_KeepsEverySlashBetweenFolders(string _typed, string _expected)
        {
            Assert.AreEqual(_expected, SettingsFolderCheck.Normalize(_typed));
        }

        [TestCase("Assets/ProjectServices/Settings", "Settings Registry.asset", "Assets/ProjectServices/Settings/Settings Registry.asset")]
        [TestCase("Assets/ProjectServices/Settings/", "Settings Registry.asset", "Assets/ProjectServices/Settings/Settings Registry.asset")]
        [TestCase("Assets\\Settings\\", "A.asset", "Assets/Settings/A.asset")]
        public void Join_AlwaysOneSlash(string _folder, string _name, string _expected)
        {
            Assert.AreEqual(_expected, SettingsFolderCheck.Join(_folder, _name));
        }

        [TestCase("Assets/ProjectServices/Settings", true)]
        [TestCase("Assets", true)]
        [TestCase("ProjectServices/Settings", false)]
        [TestCase("Assets/../Other", false)]
        public void WhatIsWrong_OnlyAcceptsFoldersInsideAssets(string _folder, bool _isFine)
        {
            Assert.AreEqual(_isFine, SettingsFolderCheck.WhatIsWrong(_folder).Length == 0);
        }
    }
}
