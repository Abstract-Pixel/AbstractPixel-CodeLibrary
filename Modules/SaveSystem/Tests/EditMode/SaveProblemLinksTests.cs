using AbstractPixel.SaveSystem.Editor;
using NUnit.Framework;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>Finding a Problems page entry from the start of a Console message.</summary>
    public class SaveProblemLinksTests
    {
        private const string Page =
            "### Save file class not found\n\n" +
            "**The message.** `[SaveSystem] The save file 'X' points at the class 'Y', which can't be found, so its events aren't raised.`\n\n" +
            "### Two rows with the same name\n\n" +
            "**The message.** `[SaveSystem] Two save file rows share the name 'Ghosts'.`\n";

        [Test]
        public void ASavedMessageFindsItsEntryWhateverValuesItHolds()
        {
            string slug = SaveProblemLinks.FindEntrySlug("[SaveSystem] The save file 'Ghosts' points at the class 'A.B', which can't", Page);
            Assert.AreEqual("save-file-class-not-found", slug);
        }

        [Test]
        public void AMessageNobodyWroteDownFindsNoEntry()
        {
            Assert.IsNull(SaveProblemLinks.FindEntrySlug("[SaveSystem] Something else entirely happened here.", Page));
        }
    }
}
