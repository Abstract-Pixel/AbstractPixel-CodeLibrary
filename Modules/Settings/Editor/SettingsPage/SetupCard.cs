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
            VisualElement section = PageParts.Section("1. Setup", "The game's Registry: the list of every Setting this game offers.", SettingsDocTopics.SETTINGS_SETUP, out VisualElement card);
            card.Add(RegistryField(registry));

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
                string keyProblem = SaveKeyCheck.PageProblem(registry);
                if (keyProblem != null)
                {
                    card.Add(PageParts.StatusLine(false, keyProblem));
                }
            }
            else
            {
                card.Add(PageParts.Hint("No Registry yet? The Settings setup window copies the starting Registry, the menu and its Rows into a folder you pick."));
            }

            VisualElement buttons = PageParts.ButtonLine();
            if (registry == null)
            {
                Button setup = PageParts.LeftButton("Open Settings setup", SettingsOnboardingWindow.Open);
                setup.tooltip = "Opens the Settings setup window: it copies the starting Registry, the menu and its Rows into a folder you pick.";
                buttons.Add(setup);
                card.Add(buttons);
                return section;
            }
            buttons.Add(PageParts.LeftButton("Select the Registry", () => Selection.activeObject = registry));
            AddUltraLine(card, buttons, registry);
            buttons.Add(PageParts.LeftButton("Run Settings setup again", SettingsOnboardingWindow.Open));
            card.Add(buttons);
            return section;
        }

        private static ObjectField RegistryField(SettingsRegistry registry)
        {
            ObjectField registryField = new ObjectField("Game Registry");
            registryField.objectType = typeof(SettingsRegistry);
            registryField.allowSceneObjects = false;
            registryField.value = registry;
            registryField.tooltip = "The Registry this game uses: the one in Preloaded Assets, otherwise the only one in Assets.";
            registryField.SetEnabled(false);
            return registryField;
        }

        // Add Ultra shows only while Ultra is missing: after the setup added it, the button would do nothing (stranger round 3, D06).
        private static void AddUltraLine(VisualElement card, VisualElement buttons, SettingsRegistry registry)
        {
            if (UltraQualityLevel.IsSetUp(registry))
            {
                card.Add(PageParts.StatusLine(true, "Ultra is set up: the quality level and its Graphics Preset tier."));
                return;
            }
            Button ultra = PageParts.LeftButton("Add Ultra", () => ShowUltraResult(UltraQualityLevel.AddWhereMissing(registry)));
            ultra.tooltip = "Adds an Ultra Unity quality level (copied from the highest) and an Ultra Graphics Preset tier, if missing.";
            buttons.Add(ultra);
        }

        private static void ShowUltraResult(string result)
        {
            Debug.Log("[Settings] " + (result ?? "Ultra was already in the quality levels and the Graphics Preset."));
            // The button gives way to the "Ultra is set up" line.
            SettingsPageProvider.QueueRebuild();
        }
    }
}
