using System.Collections.Generic;
using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    public class SaveOnboardingChoicesTests
    {
        [Test]
        public void TheDefaultFolderIsAccepted()
        {
            Assert.AreEqual(string.Empty, SaveConfigFolderCheck.WhatIsWrong("Assets/Settings/SaveSystem"));
        }

        [Test]
        public void AFolderOutsideAssetsIsRefused()
        {
            StringAssert.Contains("inside the Assets folder", SaveConfigFolderCheck.WhatIsWrong("Packages/Mine"));
            StringAssert.Contains("inside the Assets folder", SaveConfigFolderCheck.WhatIsWrong(""));
        }

        [Test]
        public void AResourcesFolderIsRefused()
        {
            StringAssert.Contains("Resources", SaveConfigFolderCheck.WhatIsWrong("Assets/Resources/Save"));
        }

        [Test]
        public void ABackslashFolderIsCleanedToForwardSlashes()
        {
            Assert.AreEqual("Assets/Settings/Save", SaveConfigFolderCheck.Clean(" Assets\\Settings\\Save/ "));
        }

        [Test]
        public void ACustomSaveFileIsAddedAsAGameSaveFile()
        {
            List<SaveFileDefinition> rows = new List<SaveFileDefinition> { SaveFileDefinition.CreateBuiltIn(BuiltInSaveFile.GameProfile) };

            string problem = CustomSaveFileAdder.TryAdd(rows, "Ghost Runs", SaveLocation.GameProfile);

            Assert.AreEqual(string.Empty, problem);
            Assert.AreEqual(2, rows.Count);
            Assert.IsTrue(rows[1].IsGameSaveFile);
            Assert.AreEqual("Ghost Runs", rows[1].Name);
        }

        [Test]
        public void AnEmptyNameIsRefusedAndNothingIsAdded()
        {
            List<SaveFileDefinition> rows = new List<SaveFileDefinition>();

            string problem = CustomSaveFileAdder.TryAdd(rows, "  ", SaveLocation.GameProfile);

            StringAssert.Contains("name", problem);
            Assert.AreEqual(0, rows.Count);
        }

        [Test]
        public void ANameThatClashesWithAnExistingRowIsRefused()
        {
            List<SaveFileDefinition> rows = new List<SaveFileDefinition> { SaveFileDefinition.CreateForList("Ghosts", SaveLocation.GameProfile) };

            string problem = CustomSaveFileAdder.TryAdd(rows, "ghosts", SaveLocation.GameProfile);

            StringAssert.Contains("already", problem);
            Assert.AreEqual(1, rows.Count);
        }

        [Test]
        public void ANameWithNoLettersOrDigitsIsRefused()
        {
            List<SaveFileDefinition> rows = new List<SaveFileDefinition>();

            Assert.AreNotEqual(string.Empty, CustomSaveFileAdder.TryAdd(rows, "!!!", SaveLocation.GameProfile));
            Assert.AreEqual(0, rows.Count);
        }
    }
}
