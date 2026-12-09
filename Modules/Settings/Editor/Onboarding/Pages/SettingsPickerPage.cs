using System.Collections.Generic;
using System;
using AbstractPixel.Core.Editor;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Step 3: pick the Settings the game wants, by Category. Next writes the choice into the Registry and builds the
    /// menu's Rows for exactly those Settings, so nobody ends with a menu that has no Rows.
    /// </summary>
    internal sealed class SettingsPickerPage : SettingsOnboardingPage
    {
        private static readonly SettingCategory[] CATEGORIES =
        {
            SettingCategory.Display,
            SettingCategory.Graphics,
            SettingCategory.Audio,
            SettingCategory.Gameplay,
            SettingCategory.Controls
        };

        // The box above the Settings list that names the packages the ticked Settings need. It is redrawn on every tick.
        private VisualElement packageWarnings;

        protected override string Heading
        {
            get { return "Which Settings do you want?"; }
        }

        protected override string Intro
        {
            get { return "Tick the Settings your game needs. Next adds exactly those to your Registry and builds a menu Row for each. You can change the list later on the Settings Page."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(context.Result.Copy.RegistryPath);
            if (registry == null)
            {
                body.Add(Warning("No Registry at " + context.Result.Copy.RegistryPath + ". Go back to step 1 and run it again."));
                context.CanContinue = false;
                return;
            }
            if (context.Choices == null)
            {
                context.Choices = SettingsPicker.Choices(registry);
            }
            packageWarnings = new VisualElement();
            body.Add(packageWarnings);
            int number = 1;
            foreach (SettingCategory category in CATEGORIES)
            {
                number = AddCategory(body, context, category, number);
            }
            ShowPackageWarnings(packageWarnings, context);
            AddTextMeshProCheck(body);
            VisualElement problem = new VisualElement();
            problem.name = "pickerProblem";
            problem.style.display = DisplayStyle.None;
            body.Add(problem);
        }

        // Next writes the choice into the Registry and builds the Rows. A problem stays on this page and says what to do.
        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            VisualElement problem = root.Q<VisualElement>("pickerProblem");
            try
            {
                SettingsRegistry registry = AssetDatabase.LoadAssetAtPath<SettingsRegistry>(context.Result.Copy.RegistryPath);
                context.EnabledCount = SettingsPicker.Apply(registry, context.Choices);
                int added = RowFiller.FillEveryTabOfPrefab(context.Result.Copy.MenuPath, registry, true);
                if (added < 0)
                {
                    throw new InvalidOperationException(context.Result.Copy.MenuPath + " has no Settings Menu Rows, so it is not a Settings Menu. Go back to step 1 and run it again.");
                }
                AssetDatabase.SaveAssets();
                return true;
            }
            catch (Exception exception)
            {
                ShowProblem(problem, "Setup could not build the menu's Rows: " + exception.Message);
                return false;
            }
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Registry and menu Rows for:", false);
            if (context.Choices == null)
            {
                return;
            }
            foreach (SettingCategory category in CATEGORIES)
            {
                if (SettingsPicker.CountIn(context.Choices, category) == 0)
                {
                    continue;
                }
                int ticked = SettingsPicker.TickedIn(context.Choices, category);
                PreviewLine(preview, category + ": " + ticked + " Settings", false);
            }
        }

        private int AddCategory(VisualElement body, SettingsOnboardingContext context, SettingCategory category, int number)
        {
            int total = SettingsPicker.CountIn(context.Choices, category);
            if (total == 0)
            {
                return number;
            }
            // One folded box per Category, closed at first, so 80 Settings stay easy to scan.
            Foldout section = new Foldout();
            section.value = false;
            body.Add(section);
            List<Toggle> ticks = new List<Toggle>();
            Action showCount = () => section.text = category + " (" + SettingsPicker.TickedIn(context.Choices, category) + " of " + total + " picked)";
            Action changed = () =>
            {
                showCount();
                ShowPackageWarnings(packageWarnings, context);
                context.Changed?.Invoke();
            };
            showCount();
            VisualElement bulk = ButtonRow();
            bulk.Add(BulkButton("All", true, category, ticks));
            bulk.Add(BulkButton("None", false, category, ticks));
            section.Add(bulk);
            foreach (SettingChoice choice in context.Choices)
            {
                if (choice.Category != category)
                {
                    continue;
                }
                VisualElement row = ChoiceRow(choice, number, changed);
                ticks.Add(row.Q<Toggle>());
                section.Add(row);
                number++;
            }
            return number;
        }

        // Sets every Setting of one Category on or off. The ticks follow through their change events, which also update the count.
        private static Button BulkButton(string text, bool isOn, SettingCategory category, List<Toggle> ticks)
        {
            Button button = new Button(() =>
            {
                foreach (Toggle tick in ticks)
                {
                    tick.value = isOn;
                }
            });
            button.text = text;
            button.tooltip = "Tick or untick every " + category + " Setting.";
            return button;
        }

        private static VisualElement ChoiceRow(SettingChoice choice, int number, Action changed)
        {
            VisualElement row = ButtonRow();
            row.style.flexWrap = Wrap.NoWrap;
            row.style.alignItems = Align.Center;
            Toggle tick = new Toggle(number + ". " + choice.DisplayName);
            tick.value = choice.IsOn;
            tick.RegisterValueChangedCallback(change =>
            {
                choice.IsOn = change.newValue;
                changed();
            });
            row.Add(tick);
            SettingsPackage package = choice.Package;
            if (package != SettingsPackage.None && !SettingsPackages.IsInstalled(package))
            {
                Image warning = new Image();
                warning.image = EditorGUIUtility.IconContent("console.warnicon.sml").image;
                warning.tooltip = SettingsPackages.Warning(package);
                row.Add(warning);
            }
            return row;
        }

        // One box per missing package that a ticked Setting needs, so the developer decides here, not at the first Play.
        private static void ShowPackageWarnings(VisualElement host, SettingsOnboardingContext context)
        {
            host.Clear();
            foreach (SettingsPackage package in SettingsPicker.MissingPackages(context.Choices, SettingsPackages.IsInstalled))
            {
                string question = package == SettingsPackage.BroAudio ? " Keep them that way, or untick the volume Settings." : string.Empty;
                host.Add(Warning(SettingsPackages.Warning(package) + question));
                host.Add(PackageButton(package));
            }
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

        private static void ShowProblem(VisualElement problem, string text)
        {
            if (problem == null)
            {
                UnityEngine.Debug.LogError("[Settings] " + text);
                return;
            }
            problem.Clear();
            problem.Add(Warning(text));
            problem.style.display = DisplayStyle.Flex;
        }
    }
}
