using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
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
            body.Add(BuildWhatWasSetUp(context));
            body.Add(BuildNeedsBox(context));
            VisualElement buttons = ButtonRow();
            buttons.style.marginTop = 10;
            buttons.Add(ActionButton("Open the Settings Page", "Opens Project Settings at the Settings page", () => SettingsService.OpenProjectSettings(SettingsPageProvider.PAGE_PATH)));
            buttons.Add(ActionButton("See every Setting", "Opens the Settings catalog in the documentation", () => SettingsDocs.Open(SettingsDocTopics.CATALOG)));
            buttons.Add(ActionButton("Make it yours", "Opens the page about writing your own Setting", () => SettingsDocs.Open(SettingsDocTopics.MAKE_YOUR_OWN_SETTING)));
            body.Add(buttons);
        }

        // "What was set up": how many Settings, the two files as path chips with a Select button, and the rebinding hint.
        private static VisualElement BuildWhatWasSetUp(SettingsOnboardingContext context)
        {
            GameCopy copy = context.Result.Copy;
            VisualElement box = OnboardingBox.Create("What was set up");
            box.Add(Line(context.EnabledCount + " Settings are on, each with a Row in your menu."));
            box.Add(OnboardingPathRow.Create("Registry", copy.RegistryPath, () => SelectAsset(copy.RegistryPath)));
            box.Add(OnboardingPathRow.Create("Menu", copy.MenuPath, () => SelectAsset(copy.MenuPath)));
            box.Add(Line("Rebinding: the menu's Controls tab is left empty. Put your rebinding UI under its \"Controls Content\" object."));
            return box;
        }

        // A numbered list of what the developer still has to look at: one block per missing package, then the EventSystem.
        private static VisualElement BuildNeedsBox(SettingsOnboardingContext context)
        {
            List<SettingsPackage> missing = SettingsPicker.MissingPackages(context.Choices, SettingsPackages.IsInstalled);
            VisualElement box = OnboardingBox.Create(missing.Count > 0 ? "These Settings need a package" : "Before you press Play");
            int number = 1;
            foreach (SettingsPackage package in missing)
            {
                VisualElement words;
                box.Add(OnboardingNumberedBlock.Create(number, SettingsPackages.ShortName(package), out words));
                words.Add(Warning(SettingsPackages.Warning(package)));
                words.Add(PackageButton(package));
                box.Add(OnboardingBox.Separator());
                number++;
            }
            VisualElement eventWords;
            box.Add(OnboardingNumberedBlock.Create(number, "EventSystem", out eventWords));
            eventWords.Add(Warning("Make sure your scene has an EventSystem, or the Settings menu gets no mouse, keyboard or controller input. Unity only adds one when you make a Canvas from the GameObject > UI menu."));
            return box;
        }

        private static void SelectAsset(string assetPath)
        {
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
            EditorGUIUtility.PingObject(Selection.activeObject);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Settings is set up.", false);
        }
    }
}
