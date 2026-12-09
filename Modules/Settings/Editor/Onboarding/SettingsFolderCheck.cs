namespace AbstractPixel.Settings.Editor
{
    /// <summary>Which folders the Settings setup accepts. Apart from the page so the rule can be tested without the window.</summary>
    internal static class SettingsFolderCheck
    {
        /// <summary>
        /// The folder as the setup uses it: no spaces around it, "/" for every slash, no doubled slashes and none at the end.
        /// Every folder the setup reads from a text field goes through here, so the path it shows and the path it makes agree.
        /// </summary>
        internal static string Normalize(string folder)
        {
            string text = (folder ?? string.Empty).Trim().Replace('\\', '/');
            while (text.Contains("//"))
            {
                text = text.Replace("//", "/");
            }
            return text.TrimEnd('/');
        }

        /// <summary>A folder and a file or folder name joined with exactly one slash, whatever slashes the folder ends with.</summary>
        internal static string Join(string folder, string name)
        {
            return Normalize(folder) + "/" + name;
        }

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
