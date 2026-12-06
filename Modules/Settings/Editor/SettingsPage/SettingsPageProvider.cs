using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The Project Settings &gt; Abstract Pixel &gt; Settings page. It rebuilds after every change, Undo and project change.</summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    internal static class SettingsPageProvider
    {
        internal const string PAGE_PATH = "Project/Abstract Pixel/Settings";
        // Game management's sheet is loaded by path: Settings code never references game management's assembly.
        private const string BASE_SHEET_PATH = "Packages/com.abstractpixel.library/Modules/GameManagement/Editor/Settings/GameManagementSettingsPage.uss";
        private const string FOLDOUT_SHEET_PATH = "Packages/com.abstractpixel.library/Modules/GameManagement/Editor/Inspector/StateInspector.uss";
        private const string SETTINGS_SHEET_PATH = "Packages/com.abstractpixel.library/Modules/Settings/Editor/SettingsPage/SettingsPage.uss";

        private static ScrollView page;
        private static bool isRebuildQueued;

        [SettingsProvider]
        public static SettingsProvider Create()
        {
            SettingsProvider provider = new SettingsProvider(PAGE_PATH, SettingsScope.Project);
            provider.label = "Settings";
            provider.keywords = new HashSet<string> { "settings", "registry", "category", "field of view", "graphics", "audio", "controls" };
            provider.activateHandler = (_search, _root) => Activate(_root);
            provider.deactivateHandler = Deactivate;
            return provider;
        }

        private static void Activate(VisualElement root)
        {
            page = new ScrollView(ScrollViewMode.Vertical);
            page.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            page.AddToClassList("gm-page");
            page.AddToClassList("settings-page");
            AddSheet(BASE_SHEET_PATH);
            AddSheet(FOLDOUT_SHEET_PATH);
            AddSheet(SETTINGS_SHEET_PATH);
            root.Add(page);
            Undo.undoRedoPerformed += QueueRebuild;
            EditorApplication.projectChanged += QueueRebuild;
            Rebuild();
        }

        private static void Deactivate()
        {
            Undo.undoRedoPerformed -= QueueRebuild;
            EditorApplication.projectChanged -= QueueRebuild;
            page = null;
            isRebuildQueued = false;
        }

        private static void AddSheet(string path)
        {
            StyleSheet sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
            if (sheet == null)
            {
                Debug.LogError("[Settings] The Settings Page style sheet is missing at " + path + ". Reimport the library.");
                return;
            }
            page.styleSheets.Add(sheet);
        }

        // Delayed, so an element is never destroyed while it is still handling its own click or drop.
        // The page's own scheduler, not EditorApplication.delayCall: delayCall never runs while the Editor is not the
        // active app, so a drag or Undo left old numbers on screen until the developer clicked back into Unity.
        internal static void QueueRebuild()
        {
            if (isRebuildQueued || page == null)
            {
                return;
            }
            isRebuildQueued = true;
            page.schedule.Execute(Rebuild);
        }

        private static void Rebuild()
        {
            isRebuildQueued = false;
            if (page == null)
            {
                return;
            }
            float scrollTop = page.scrollOffset.y;
            page.Clear();
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            page.Add(Title());
            page.Add(SetupCard.Create(registry));
            page.Add(new SettingsListCard(registry, QueueRebuild).Create());
            page.Add(MenusCard.Create(QueueRebuild));
            page.Add(SceneSetupCard.Create(registry, QueueRebuild));
            page.Add(OwnLookCard.Create());
            page.schedule.Execute(() => page.scrollOffset = new Vector2(0, scrollTop));
        }

        private static VisualElement Title()
        {
            VisualElement title = PageParts.Row("gm-page-title");
            title.Add(new Label("Settings"));
            title.Add(PageParts.HelpButton("The Settings Page: set up the game's Settings, find them, order them and switch them off.", SettingsDocTopics.START_HERE));
            return title;
        }
    }
}
