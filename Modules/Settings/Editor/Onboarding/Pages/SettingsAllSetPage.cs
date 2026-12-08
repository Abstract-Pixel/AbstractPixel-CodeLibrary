using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Step 9: what was made, which packages are still missing, and the EventSystem warning every scene needs.</summary>
    internal sealed class SettingsAllSetPage : SettingsOnboardingPage
    {
        public override string NextText
        {
            get { return "Finish"; }
        }

        protected override string Heading
        {
            get { return "All set"; }
        }

        protected override string Intro
        {
            get { return "Your Settings are ready. You can edit them later in Project Settings > Abstract Pixel > Settings."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            body.Add(OnboardingTick.Create(string.Empty));
            GameCopy copy = context.Result.Copy;
            body.Add(Subheading("What was set up"));
            body.Add(Line(context.EnabledCount + " Settings are on, each with a Row in your menu."));
            body.Add(Line("Registry: " + copy.RegistryPath));
            body.Add(Line("Menu: " + copy.MenuPath));
            VisualElement selects = ButtonRow();
            selects.Add(SelectButton("Select the Registry", copy.RegistryPath));
            selects.Add(SelectButton("Select the menu", copy.MenuPath));
            body.Add(selects);
            body.Add(Line("Rebinding: the menu's Controls tab is left empty. Put your rebinding UI under its \"Controls Content\" object."));
            AddPackageWarnings(body, context);
            body.Add(Warning("Make sure your scene has an EventSystem, or the Settings menu gets no mouse, keyboard or controller input. Unity only adds one when you make a Canvas from the GameObject > UI menu."));
            VisualElement buttons = ButtonRow();
            buttons.Add(ActionButton("Open the Settings Page", "Opens Project Settings at the Settings page", () => SettingsService.OpenProjectSettings(SettingsPageProvider.PAGE_PATH)));
            buttons.Add(ActionButton("See every Setting", "Opens the Settings catalog in the documentation", () => SettingsDocs.Open(SettingsDocTopics.CATALOG)));
            buttons.Add(ActionButton("Make it yours", "Opens the page about writing your own Setting", () => SettingsDocs.Open(SettingsDocTopics.MAKE_YOUR_OWN_SETTING)));
            body.Add(buttons);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Settings is set up.", false);
        }

        // The same warnings the picker showed, listed again under one heading, with an Install button where Unity can do it.
        private static void AddPackageWarnings(VisualElement body, SettingsOnboardingContext context)
        {
            foreach (SettingsPackage package in SettingsPicker.MissingPackages(context.Choices, SettingsPackages.IsInstalled))
            {
                body.Add(Subheading(SettingsPackages.Heading(package)));
                body.Add(Warning(SettingsPackages.Warning(package)));
                if (package == SettingsPackage.Cinemachine)
                {
                    SettingsPackage needed = package;
                    body.Add(ActionButton("Install Cinemachine", "Adds " + SettingsPackages.PackageId(needed) + " with the Package Manager", () => Client.Add(SettingsPackages.PackageId(needed))));
                }
            }
        }
    }
}
