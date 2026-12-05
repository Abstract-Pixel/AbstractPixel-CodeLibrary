using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 4: Fill Rows puts one Row per Setting into each tab panel of the menu. The button does every tab at once.</summary>
    internal sealed class SettingsFillRowsPage : SettingsOnboardingPage
    {
        protected override string Heading
        {
            get { return "The menu and Fill Rows"; }
        }

        protected override string Intro
        {
            get { return "Each tab of the menu (Graphics, Audio, Controls...) shows one Row per Setting of its Category. Fill Rows adds the Rows for you."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            Label result = new Label();
            result.AddToClassList("settings-ob-note");
            Button fill = new Button(() => result.text = FillEveryTab(context.Result.Copy));
            fill.text = "Fill Rows on every tab now";
            fill.tooltip = "Adds the missing Rows to every tab panel of your Settings Menu prefab. Rows already there stay.";
            body.Add(fill);
            body.Add(result);
            body.Add(Note("Later, after you add a Setting to the Registry, press Fill Rows on that tab panel's Inspector."));
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Fills the tabs of:", false);
            PreviewLine(preview, context.Result.Copy.MenuPath, true);
        }

        private static string FillEveryTab(GameCopy copy)
        {
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(copy.RegistryPath);
            if (registry == null)
            {
                return "No Registry at " + copy.RegistryPath + ". Run this setup again to make one.";
            }
            int added = RowFiller.FillEveryTabOfPrefab(copy.MenuPath, registry);
            if (added < 0)
            {
                return copy.MenuPath + " has no Settings Menu Rows, so it is not a Settings Menu. Run this setup again.";
            }
            return "Added " + added + " Row(s). Open the menu prefab to see them.";
        }
    }
}
