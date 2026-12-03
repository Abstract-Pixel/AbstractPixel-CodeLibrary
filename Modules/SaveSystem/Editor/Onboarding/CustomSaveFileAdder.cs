using System.Collections.Generic;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>Adds the developer's own save file to the list, after checking that its name works.</summary>
    internal static class CustomSaveFileAdder
    {
        /// <summary>Adds a row for the name. Returns why it could not (nothing is added then), or an empty text when it did.</summary>
        internal static string TryAdd(List<SaveFileDefinition> rows, string name, SaveLocation location)
        {
            string trimmed = (name ?? string.Empty).Trim();
            if (trimmed.Length == 0)
            {
                return "Type a name for the save file first, for example Ghost Runs.";
            }
            if (SaveFileDefinition.ClassNameFor(trimmed).Trim('_').Length == 0)
            {
                return "The name needs at least one letter or digit, because it becomes a class name.";
            }

            SaveFileDefinition row = SaveFileDefinition.CreateForList(trimmed, location);
            List<SaveFileDefinition> withNewRow = new List<SaveFileDefinition>(rows);
            withNewRow.Add(row);
            List<SaveFileClash> clashes = SaveFileClash.FindAll(withNewRow);
            if (clashes.Count > 0)
            {
                return "A save file like this already exists. " + clashes[0].Describe();
            }
            rows.Add(row);
            return string.Empty;
        }
    }
}
