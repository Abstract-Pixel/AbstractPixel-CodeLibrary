using System.Collections.Generic;
using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    /// <summary>
    /// Project Settings > Abstract Pixel > Save System: the config, its save files, autosave and file format, the
    /// problems with fix buttons, and the save tools. The page rebuilds after Undo, a project change and every fix.
    /// </summary>
    internal static class SaveSettingsProvider
    {
        internal const string PagePath = "Project/Abstract Pixel/Save System";
        
        const string StyleSheetPath = "Packages/com.abstractpixel.library/Modules/SaveSystem/Editor/Settings/SaveSettingsPage.uss";

        static ScrollView page;
        static bool rebuildQueued;
        static SerializedObject configData;
        static int sectionNumber;

        [SettingsProvider]
        internal static SettingsProvider Create()
        {
            SettingsProvider provider = new SettingsProvider(PagePath, SettingsScope.Project);
            provider.label = "Save System";
            provider.keywords = new HashSet<string> { "save", "save system", "autosave", "save file", "format", "config", "Preloaded Assets", "problems" };
            provider.activateHandler = (searchContext, root) => Activate(root);
            provider.deactivateHandler = Deactivate;
            return provider;
        }

        static void Activate(VisualElement root)
        {
            page = new ScrollView(ScrollViewMode.Vertical);
            page.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            page.AddToClassList("save-page");
            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(StyleSheetPath);
            if (sheet != null)
            {
                page.styleSheets.Add(sheet);
            }
            else
            {
                SaveLog.Error($"[SaveSystem] The settings page style sheet is missing at '{StyleSheetPath}'. Reinstall the library.");
            }
            root.Add(page);
            Undo.undoRedoPerformed += QueueRebuild;
            EditorApplication.projectChanged += QueueRebuild;
            Rebuild();
        }

        static void Deactivate()
        {
            Undo.undoRedoPerformed -= QueueRebuild;
            EditorApplication.projectChanged -= QueueRebuild;
            configData?.Dispose();
            configData = null;
            page = null;
            rebuildQueued = false;
        }

        // Delayed, so an element is never destroyed while it is still handling its own click.
        internal static void QueueRebuild()
        {
            if (rebuildQueued || page == null)
            {
                return;
            }
            rebuildQueued = true;
            EditorApplication.delayCall += Rebuild;
        }

        static void Rebuild()
        {
            rebuildQueued = false;
            if (page == null)
            {
                return;
            }
            Vector2 scroll = page.scrollOffset;
            page.Clear();
            configData?.Dispose();
            configData = null;

            page.Add(ModuleHeader.Build("Save System", SaveSystemBranding.Accent, new FloppyDiskIcon(SaveSystemBranding.Accent, 22)));
            SaveSystemConfigSO config = SaveSystemConfigFinder.FindInProject();
            sectionNumber = 0;
            BuildProblems(config);
            if (config != null)
            {
                configData = new SerializedObject(config);
                BuildConfigCard(config);
                BuildSaveFilesCard(config);
                BuildFieldCard("Autosave", AutosaveFields);
                BuildFieldCard("Save file format", FormatFields);
                BuildFieldCard("Game profiles", ProfileFields);
                page.Add(new SaveSettingsToolsCard());
                SaveAssetWhenEdited(config);
            }
            page.schedule.Execute(() => page.scrollOffset = scroll);
        }

        // A change made through a bound field records Undo by itself; this also writes the asset to disk.
        static void SaveAssetWhenEdited(SaveSystemConfigSO config)
        {
            page.TrackSerializedObjectValue(configData, changed => AssetDatabase.SaveAssetIfDirty(config));
        }

        static void BuildProblems(SaveSystemConfigSO config)
        {
            List<string> configPaths = SaveSystemConfigFinder.FindAllPaths();
            bool preloaded = config != null && IsPreloaded(config);
            List<ConfigProblemKind> configProblems = ConfigProblemFinder.Find(configPaths, preloaded);
            IReadOnlyList<SetupProblem> setupProblems = SetupCheck.Problems;
            if (configProblems.Count == 0 && setupProblems.Count == 0)
            {
                return;
            }

            VisualElement card = Card("Problems", out VisualElement header);
            if (config == null)
            {
                header.Add(EditorUI.Button("Set up Save System", "Opens the save setup window", SaveOnboardingWindow.Open));
            }
            header.Add(EditorUI.Button("Check again", "Checks the setup again", () =>
            {
                SetupCheck.Forget();
                QueueRebuild();
            }));
            foreach (ConfigProblemKind kind in configProblems)
            {
                card.Add(ProblemRow(ConfigProblemFixes.WhatIsWrong(kind), ConfigProblemFixes.FixButtonText(kind), () =>
                {
                    ConfigProblemFixes.Fix(kind);
                    QueueRebuild();
                }));
            }
            foreach (SetupProblem problem in setupProblems)
            {
                card.Add(SetupProblemRow(problem));
            }
        }

        static bool IsPreloaded(SaveSystemConfigSO config)
        {
            foreach (Object item in PlayerSettings.GetPreloadedAssets())
            {
                if (item == config)
                {
                    return true;
                }
            }
            return false;
        }

        static VisualElement SetupProblemRow(SetupProblem problem)
        {
            HelpBox box = new HelpBox(problem.WhatIsWrong + " " + problem.HowToFix, HelpBoxMessageType.Warning);
            box.AddToClassList("save-problem");
            if (problem.Target != null)
            {
                Object target = problem.Target;
                box.Add(EditorUI.Button("Ping", "Selects the thing the problem is about", () => EditorGUIUtility.PingObject(target)));
            }
            return box;
        }

        static VisualElement ProblemRow(string message, string fixText, System.Action fix)
        {
            HelpBox box = EditorUI.HelpBoxWithButton(message, HelpBoxMessageType.Warning, fixText, fixText, fix);
            box.AddToClassList("save-problem");
            return box;
        }

        static void BuildConfigCard(SaveSystemConfigSO config)
        {
            VisualElement card = NumberedCard("Config", out VisualElement header);
            ObjectField field = new ObjectField("Save System config");
            field.objectType = typeof(SaveSystemConfigSO);
            field.allowSceneObjects = false;
            field.SetValueWithoutNotify(config);
            field.SetEnabled(false);
            field.tooltip = AssetDatabase.GetAssetPath(config);
            card.Add(field);
            Label path = new Label(AssetDatabase.GetAssetPath(config));
            path.AddToClassList("save-hint");
            card.Add(path);
            card.Add(EditorUI.Button("Run setup again", "Opens the save setup window to go through the steps again", SaveOnboardingWindow.Open));
        }

        static void BuildSaveFilesCard(SaveSystemConfigSO config)
        {
            VisualElement card = NumberedCard("Save files", out VisualElement header);
            SerializedProperty list = configData.FindProperty("saveFileList");
            list.isExpanded = true;
            card.Add(HeaderListView.Create(configData, list, "Save File List", rows => SaveFileListControls.ResetNewRows(configData, rows)));
            VisualElement updateArea = SaveFileListControls.BuildUpdateArea(configData, config);
            card.Add(updateArea);
            card.Add(SaveFileListControls.BuildRemovedArea(configData, config, updateArea));
        }

        static void AutosaveFields(VisualElement card)
        {
            AddProperty(card, "SaveOnQuit", "Save on quit");
            AddProperty(card, "SaveOnFocusLoss", "Save on focus loss");
            AddProperty(card, "SaveOnSceneUnload", "Save on scene unload");
            AddProperty(card, "AutosaveIntervalMinutes", "Autosave minutes");
        }

        static void FormatFields(VisualElement card)
        {
            AddProperty(card, "PrimaryFileExtension", "File type");
            AddProperty(card, "EditorFileFormat", "In the Editor");
            AddProperty(card, "BuildFileFormat", "In a build");
        }

        static void ProfileFields(VisualElement card)
        {
            AddProperty(card, "StartupPolicy", "Startup");
            AddProperty(card, "DefaultGameProfileName", "Default profile name");
            AddProperty(card, "GameProfileGuidLength", "Folder name length");
            AddProperty(card, "UseDebugPath", "Save inside the project");
        }

        static void AddProperty(VisualElement card, string propertyName, string label)
        {
            card.Add(ConfigFieldFactory.Create(configData, propertyName, label));
        }

        static void BuildFieldCard(string title, System.Action<VisualElement> addFields)
        {
            VisualElement card = NumberedCard(title, out VisualElement header);
            addFields(card);
        }

        // Sections are numbered in the order they are built, so the numbers never need editing when one is added.
        static VisualElement NumberedCard(string title, out VisualElement header)
        {
            sectionNumber++;
            return Card(sectionNumber + "  " + title, out header);
        }

        static VisualElement Card(string title, out VisualElement header)
        {
            header = EditorUI.Row();
            header.AddToClassList("save-section-header");
            Label label = new Label(title);
            label.AddToClassList("save-section-title");
            header.Add(label);
            page.Add(header);
            VisualElement card = new VisualElement();
            card.AddToClassList("save-card");
            page.Add(card);
            return card;
        }
    }
}
