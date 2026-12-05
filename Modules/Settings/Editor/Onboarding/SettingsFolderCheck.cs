namespace AbstractPixel.Settings.Editor
{
    /// <summary>Which folders the Settings setup accepts. Apart from the page so the rule can be tested without the window.</summary>
    internal static class SettingsFolderCheck
    {
        /// <summary>Empty when the folder is fine, otherwise what is wrong and the fix.</summary>
        internal static string WhatIsWrong(string folder)
        {
            bool insideAssets = folder == "Assets" || folder.StartsWith("Assets/");
            if (!insideAssets || folder.Contains(".."))
            {
                return "Pick a folder inside Assets, for example Assets/Settings.";
            }
            return string.Empty;
        }
    }
}
