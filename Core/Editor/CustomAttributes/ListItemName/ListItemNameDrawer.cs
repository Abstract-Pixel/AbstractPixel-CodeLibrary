using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Core.Editor
{
    /// <summary>
    /// Draws each item of a [ListItemName] list with its number and name ("[2] Medium") instead of "Element 1".
    /// Unity calls a list field's drawer once per item, so this only swaps the label and draws the item as usual.
    /// </summary>
    [CustomPropertyDrawer(typeof(ListItemNameAttribute))]
    public class ListItemNameDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            GUIContent itemLabel = new GUIContent(ItemLabel(property), label.tooltip);
            EditorGUI.PropertyField(position, property, itemLabel, true);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        private string ItemLabel(SerializedProperty property)
        {
            int index = ListItemLabel.IndexFromPath(property.propertyPath);
            if (index < 0)
            {
                return property.displayName;
            }
            ListItemNameAttribute names = (ListItemNameAttribute)attribute;
            SerializedProperty namesList = property.serializedObject.FindProperty(ListItemLabel.NamesPath(property.propertyPath, names.NamesField));
            string name = null;
            if (namesList != null && namesList.isArray && index < namesList.arraySize)
            {
                name = namesList.GetArrayElementAtIndex(index).stringValue;
            }
            return ListItemLabel.Text(index, name);
        }
    }
}
