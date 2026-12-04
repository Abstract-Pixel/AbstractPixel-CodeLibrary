using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>Points a copied menu at the game's own Row copies and description panel copy.</summary>
    internal static class GameCopyMenu
    {
        internal static void PointAtCopies(string menuPath, GameCopyRows rows)
        {
            GameObject root = PrefabUtility.LoadPrefabContents(menuPath);
            try
            {
                SetRowSlots(root.GetComponent<SettingsMenuRows>(), rows);
                SwapDescriptionPanel(root, rows.DescriptionPanel);
                PrefabUtility.SaveAsPrefabAsset(root, menuPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void SetRowSlots(SettingsMenuRows slots, GameCopyRows rows)
        {
            SerializedObject data = new SerializedObject(slots);
            data.FindProperty("floatSliderRow").objectReferenceValue = Load<FloatSettingUISlider>(rows.FloatSlider);
            data.FindProperty("intSliderRow").objectReferenceValue = Load<IntSettingUISlider>(rows.IntSlider);
            data.FindProperty("dropdownRow").objectReferenceValue = Load<DropdownSettingUI>(rows.Dropdown);
            data.FindProperty("toggleRow").objectReferenceValue = Load<BoolSettingUI>(rows.Toggle);
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        // The library menu holds a plain description panel; the copy holds an instance of the game's panel prefab instead.
        private static void SwapDescriptionPanel(GameObject root, string panelPath)
        {
            SettingDescriptionPanel old = root.GetComponentInChildren<SettingDescriptionPanel>(true);
            if (old == null)
            {
                return;
            }
            Transform parent = old.transform.parent;
            GameObject made = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(panelPath), parent);
            CopyPlace((RectTransform)old.transform, (RectTransform)made.transform);
            made.name = old.name;
            made.transform.SetSiblingIndex(old.transform.GetSiblingIndex());
            Object.DestroyImmediate(old.gameObject);
        }

        private static void CopyPlace(RectTransform from, RectTransform to)
        {
            to.anchorMin = from.anchorMin;
            to.anchorMax = from.anchorMax;
            to.pivot = from.pivot;
            to.anchoredPosition = from.anchoredPosition;
            to.sizeDelta = from.sizeDelta;
        }

        private static T Load<T>(string path) where T : Component
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponent<T>();
        }
    }
}
