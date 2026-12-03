using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// The save system config's inspector. Update save file classes shows while the list has changes that aren't
    /// applied: a game row added, renamed or removed, or a default row removed. Pressing it writes GameSaveFiles.cs
    /// and keeps removed default rows out; Bring back removed rows puts them back.
    /// </summary>
    [CustomEditor(typeof(SaveSystemConfigSO))]
    public class SaveSystemConfigEditor : UnityEditor.Editor
    {
        const string StyleSheetPath = "Packages/com.abstractpixel.library/Modules/SaveSystem/Editor/Config/SaveSystemConfigEditor.uss";

        public static StyleSheet LoadStyleSheet()
        {
            return AssetDatabase.LoadAssetAtPath<StyleSheet>(StyleSheetPath);
        }

        public override VisualElement CreateInspectorGUI()
        {
            SaveSystemConfigSO config = (SaveSystemConfigSO)target;

            VisualElement root = new VisualElement();
            root.styleSheets.Add(LoadStyleSheet());
            root.Add(SaveSystemHelp.HelpRow("The save system's settings: save file list, autosave, file format and backups.", SaveSystemDocTopics.SetUpAProject));

            SerializedProperty property = serializedObject.GetIterator();
            property.NextVisible(true);
            while (property.NextVisible(false))
            {
                bool isSaveFileList = property.name == "saveFileList";
                if (!isSaveFileList)
                {
                    root.Add(new PropertyField(property.Copy()));
                }
            }

            root.Add(new HelpBox("The save file list. Each row is one save file. GameProfile, Scene, Settings, Input and Achievements are built in: their classes ship with the library, such as SaveFiles.Settings. Press Update save file classes to write a class for each row you add into GameSaveFiles.cs, so game code writes SaveActions.Save<GameSaveFiles.Ghosts>(). Library modules add their own rows. You can remove any row but GameProfile; press Update save file classes to keep it removed.", HelpBoxMessageType.Info));

            SerializedProperty listProperty = serializedObject.FindProperty("saveFileList");
            // The list is what people come here for, so it starts open.
            listProperty.isExpanded = true;
            PropertyField listField = new PropertyField(listProperty, "Save File List");
            root.Add(listField);
            SaveFileListControls.HookNewRowReset(serializedObject, listField);

            VisualElement updateArea = SaveFileListControls.BuildUpdateArea(serializedObject, config);
            root.Add(updateArea);

            VisualElement removedArea = SaveFileListControls.BuildRemovedArea(serializedObject, config, updateArea);
            root.Add(removedArea);

            return root;
        }
    }
}
