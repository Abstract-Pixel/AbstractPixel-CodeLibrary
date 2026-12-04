using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Card 1 "Setup": which Registry the game uses and whether it starts by itself.</summary>
    internal static class SetupCard
    {
        internal static VisualElement Create(SettingsRegistry registry)
        {
            VisualElement section = PageParts.Section("1. Setup", "The game's Registry: the list of every Setting this game offers.", out VisualElement card);
            ObjectField registryField = new ObjectField("Game Registry");
            registryField.objectType = typeof(SettingsRegistry);
            registryField.allowSceneObjects = false;
            registryField.value = registry;
            registryField.tooltip = "The Registry this game uses: the one in Preloaded Assets, otherwise the only one in Assets.";
            registryField.SetEnabled(false);
            card.Add(registryField);

            SettingsRegistry preloadedRegistry = SettingsRegistryLookup.FindPreloaded();
            string preloadedRegistryPath = preloadedRegistry == null ? null : AssetDatabase.GetAssetPath(preloadedRegistry);
            foreach (SetupStatusLine line in SetupStatus.Describe(preloadedRegistryPath, SettingsRegistryLookup.RegistryPathsInAssets()))
            {
                card.Add(PageParts.StatusLine(line.IsFine, line.Text));
            }
            // Always true once a Registry exists: Settings save only through save system v2 (SettingsSaveAdapter).
            if (registry != null)
            {
                card.Add(PageParts.StatusLine(true, "Saved with the save system (v2)."));
            }
            else
            {
                card.Add(PageParts.Hint("No Registry yet? Create Settings copies the starting Registry, the menu and its Rows into a folder you pick."));
            }

            VisualElement buttons = PageParts.ButtonLine();
            Button create = PageParts.LeftButton("Create Settings", CreateSettings.AskForFolderAndMake);
            create.tooltip = "Copies the starting Registry, the menu, its Rows and the description panel into a folder you pick, and adds an Ultra quality level if missing.";
            // Also on when a Game Copy exists (maybe made by game management's onboarding): the press then says so.
            create.SetEnabled(registry == null || GameCopyMaker.FindAnywhere() != null);
            buttons.Add(create);
            Button select = PageParts.LeftButton("Select the Registry", () => Selection.activeObject = registry);
            select.SetEnabled(registry != null);
            buttons.Add(select);
            Button ultra = PageParts.LeftButton("Add Ultra", () => ShowUltraResult(UltraQualityLevel.AddWhereMissing(registry)));
            ultra.tooltip = "Adds an Ultra Unity quality level (copied from the highest) and an Ultra Graphics Preset tier, if missing.";
            buttons.Add(ultra);
            card.Add(buttons);
            return section;
        }

        private static void ShowUltraResult(string result)
        {
            Debug.Log("[Settings] " + (result ?? "Ultra was already in the quality levels and the Graphics Preset."));
        }
    }
}
