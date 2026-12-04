using UnityEditor;
using UnityEditor.UIElements;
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

            if (registry == null)
            {
                card.Add(PageParts.StatusLine(false, "No Registry yet. Create Settings makes one for this game."));
            }
            else if (IsPreloaded(registry))
            {
                card.Add(PageParts.StatusLine(true, "Settings start by themselves (the Registry is in Preloaded Assets)."));
            }
            else
            {
                card.Add(PageParts.StatusLine(false, "The Registry is not in Preloaded Assets, so a build won't find it. Add it in Project Settings > Player."));
            }
            card.Add(PageParts.Hint("No Registry yet? Create Settings copies the starting Registry, the menu and its Rows into a folder you pick."));

            VisualElement buttons = PageParts.ButtonLine();
            buttons.Add(PageParts.LaterButton("Create Settings"));
            Button select = PageParts.LeftButton("Select the Registry", () => Selection.activeObject = registry);
            select.SetEnabled(registry != null);
            buttons.Add(select);
            card.Add(buttons);
            return section;
        }

        private static bool IsPreloaded(SettingsRegistry registry)
        {
            foreach (UnityEngine.Object preloaded in PlayerSettings.GetPreloadedAssets())
            {
                if (preloaded == registry)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
