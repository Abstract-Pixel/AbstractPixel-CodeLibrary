using AbstractPixel.Core.Editor;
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
            Button fill = new Button(() => result.text = FillEveryTab(context));
            fill.text = "Fill Rows on every tab now";
            fill.tooltip = "Adds the missing Rows to every tab panel of your Settings Menu prefab. Rows already there stay.";
            body.Add(fill);
            body.Add(result);
            AddTextMeshProCheck(body);
            body.Add(Note("Next also fills the Rows, so you can skip the button. Later, after you add a Setting, press Fill Rows on that tab panel's Inspector or on the Settings Page."));
        }

        // Next fills the Rows when the button was not pressed (stranger round 3: people pressed Next and got an empty menu).
        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            if (context.RowsFilled)
            {
                return true;
            }
            string message = FillEveryTab(context);
            if (context.RowsFilled)
            {
                return true;
            }
            UnityEngine.Debug.LogError("[Settings] Setup could not fill the menu's Rows: " + message);
            return false;
        }

        // The menu is TextMesh Pro text: without its essentials the menu shows no words and the Console says nothing.
        private static void AddTextMeshProCheck(VisualElement body)
        {
            if (!TextMeshProEssentials.AreMissing())
            {
                return;
            }
            HelpBox missing = new HelpBox("TextMesh Pro Essentials are not in this project, so the menu will show no text. Import them now.", HelpBoxMessageType.Warning);
            Button import = new Button(() =>
            {
                TextMeshProEssentials.Import();
                missing.text = "TextMesh Pro Essentials imported. The menu text shows once Unity finishes importing.";
                missing.messageType = HelpBoxMessageType.Info;
            });
            import.text = "Import TextMesh Pro Essentials";
            import.tooltip = "Adds the TextMesh Pro Essentials (font, shaders, TMP Settings) to Assets/TextMesh Pro.";
            missing.Add(import);
            body.Add(missing);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Fills the tabs of:", false);
            PreviewPath(preview, context.Result.Copy.MenuPath);
        }

        private static string FillEveryTab(SettingsOnboardingContext context)
        {
            GameCopy copy = context.Result.Copy;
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
            context.RowsFilled = true;
            if (added == 0)
            {
                return "Every tab already has its Rows. Nothing was added.";
            }
            return "Added " + added + " Row(s). Open the menu prefab to see them.";
        }
    }
}
