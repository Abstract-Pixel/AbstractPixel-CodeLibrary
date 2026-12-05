using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Adds the Fill Rows button under a tab panel's fields.</summary>
    [CustomEditor(typeof(TabPanel))]
    internal class TabPanelInspector : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            EditorGUILayout.Space();
            TabPanel panel = (TabPanel)target;
            if (GUILayout.Button(new GUIContent("Fill Rows", "Makes one Row per Enabled Setting of this tab's Category, using the menu's Row slots. Rows already here are kept.")))
            {
                FillRows(panel);
            }
        }

        private static void FillRows(TabPanel panel)
        {
            SettingsMenuRows rows = panel.GetComponentInParent<SettingsMenuRows>(true);
            if (rows == null)
            {
                Debug.LogError($"[Settings] Fill Rows on '{panel.name}' found no Settings Menu Rows above it. Add one to the menu's root and set its Row slots.", panel);
                return;
            }
            SettingsRegistry registry = SettingsRegistryLookup.Find();
            if (registry == null)
            {
                Debug.LogError("[Settings] Fill Rows found no Settings Registry. Run Tools > External Project Tools > Settings > Set Up Settings first.", panel);
                return;
            }
            if (panel.Category == SettingCategory.None)
            {
                Debug.LogWarning($"[Settings] '{panel.name}' has no Category, so Fill Rows added nothing. Pick its Category above.", panel);
                return;
            }
            if (panel.Category == SettingCategory.Controls)
            {
                Debug.Log($"[Settings] '{panel.name}' is the Controls tab, so Fill Rows leaves it empty. Put your rebinding UI under its Controls Content object.", panel);
                return;
            }
            int added = RowFiller.Fill(panel, registry, rows);
            MarkChanged(panel);
            Debug.Log($"[Settings] Fill Rows added {added} Row(s) to '{panel.name}' ({panel.Category}).", panel);
        }

        private static void MarkChanged(TabPanel panel)
        {
            EditorUtility.SetDirty(panel.gameObject);
            if (panel.gameObject.scene.IsValid())
            {
                EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
            }
        }
    }
}
