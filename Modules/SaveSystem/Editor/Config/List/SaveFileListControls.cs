using System.Collections.Generic;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>
    /// The save file list's extra controls, shared by the config's inspector and the Project Settings page: a clean new
    /// row, the "Update save file classes" button while the list has unapplied changes, and the removed rows with a way
    /// to bring them back.
    /// </summary>
    internal static class SaveFileListControls
    {
        // The list's array insert (the same one its own "+" button uses) duplicates the previous element's
        // values, including BuiltIn/ClassFullName/StorageName - so a new row silently clashes with, and is
        // mistaken for, whatever row it was inserted after, and never counts as a game save file needing a
        // class. the ListView isn't ready the instant this method runs, so this polls briefly for it.
        internal static void HookNewRowReset(SerializedObject serializedObject, VisualElement listField)
        {
            IVisualElementScheduledItem findListView = null;
            findListView = listField.schedule.Execute(() =>
            {
                ListView listView = listField.Q<ListView>();
                if (listView == null)
                {
                    return;
                }
                listView.itemsAdded += indices => ResetNewRows(serializedObject, indices);
                findListView.Pause();
            }).Every(50);
        }

        static void ResetNewRows(SerializedObject serializedObject, IEnumerable<int> indices)
        {
            SerializedProperty list = serializedObject.FindProperty("saveFileList");
            foreach (int index in indices)
            {
                if (index < 0 || index >= list.arraySize)
                {
                    continue;
                }
                SerializedProperty row = list.GetArrayElementAtIndex(index);
                row.FindPropertyRelative(nameof(SaveFileDefinition.Name)).stringValue = string.Empty;
                row.FindPropertyRelative(nameof(SaveFileDefinition.Location)).intValue = (int)SaveLocation.GameProfile;
                row.FindPropertyRelative(nameof(SaveFileDefinition.Backup)).boolValue = true;
                row.FindPropertyRelative(nameof(SaveFileDefinition.StorageName)).stringValue = string.Empty;
                row.FindPropertyRelative(nameof(SaveFileDefinition.ClassFullName)).stringValue = string.Empty;
                row.FindPropertyRelative(nameof(SaveFileDefinition.ClassAssemblyName)).stringValue = string.Empty;
                row.FindPropertyRelative(nameof(SaveFileDefinition.BuiltIn)).intValue = (int)BuiltInSaveFile.None;
                row.FindPropertyRelative(nameof(SaveFileDefinition.AddedBy)).stringValue = string.Empty;
            }
            serializedObject.ApplyModifiedProperties();
        }

        internal static VisualElement BuildUpdateArea(SerializedObject serializedObject, SaveSystemConfigSO config)
        {
            VisualElement area = new VisualElement();

            Label waitingLabel = new Label("The save file list has changes that aren't applied yet.");
            waitingLabel.AddToClassList("save-file-list__waiting");
            area.Add(waitingLabel);

            Button updateButton = new Button(() => WriteNow(serializedObject, config, area)) { text = "Update save file classes" };
            updateButton.AddToClassList("save-file-list__actions");
            area.Add(updateButton);

            RefreshUpdateArea(serializedObject, config, area);
            // TrackSerializedObjectValue works for most changes, but a plain interval is correct whatever the list's
            // own buttons do internally, the same defensive polling SavedObjectCard uses.
            area.schedule.Execute(() => RefreshUpdateArea(serializedObject, config, area)).Every(200);
            return area;
        }

        // The button and its line disappear together once GameSaveFiles.cs matches the list.
        static void RefreshUpdateArea(SerializedObject serializedObject, SaveSystemConfigSO config, VisualElement area)
        {
            // A row just added or removed through the list's own buttons is still only on the SerializedObject
            // side until this runs, so config.SaveFileList (the actual object) would otherwise read stale data.
            serializedObject.ApplyModifiedProperties();
            // Remembering the default rows on show makes taking one out later count as removing it, on any config.
            if (SaveFileListSync.RememberDefaults(config.SaveFileList, config.EditableKnownDefaultSaveFiles))
            {
                EditorUtility.SetDirty(config);
            }
            bool isOutOfDate = SaveFileListStatus.IsOutOfDate(config);
            area.style.display = isOutOfDate ? DisplayStyle.Flex : DisplayStyle.None;
            // Disabled, not hidden, while a clash blocks the write: the row above already says why.
            area.Q<Button>().SetEnabled(SaveFileClash.FindAll(config.SaveFileList).Count == 0);
        }

        static void WriteNow(SerializedObject serializedObject, SaveSystemConfigSO config, VisualElement area)
        {
            SaveFilesCodeWriter.WriteFile(config);
            serializedObject.Update();
            RefreshUpdateArea(serializedObject, config, area);
        }

        // Lists the default rows the owner removed, with a way to put them all back.
        internal static VisualElement BuildRemovedArea(SerializedObject serializedObject, SaveSystemConfigSO config, VisualElement updateArea)
        {
            VisualElement area = new VisualElement();

            Label removedLabel = new Label();
            removedLabel.AddToClassList("save-file-list__waiting");
            area.Add(removedLabel);

            Button bringBackButton = new Button(() =>
            {
                Undo.RecordObject(config, "Bring back removed save file rows");
                SaveFileListSync.BringBackRemovedRows(config.EditableSaveFileList, config.EditableRemovedDefaultSaveFiles, SaveFileListSync.FindModuleSaveFileClasses());
                WriteNow(serializedObject, config, updateArea);
                RefreshRemovedArea(config, area);
            }) { text = "Bring back removed rows" };
            bringBackButton.AddToClassList("save-file-list__actions");
            area.Add(bringBackButton);

            RefreshRemovedArea(config, area);
            area.schedule.Execute(() => RefreshRemovedArea(config, area)).Every(200);
            return area;
        }

        static void RefreshRemovedArea(SaveSystemConfigSO config, VisualElement area)
        {
            IReadOnlyList<string> removed = config.RemovedDefaultSaveFiles;
            area.style.display = removed.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
            if (removed.Count > 0)
            {
                List<string> names = SaveFileListSync.NamesOfRemoved(new List<string>(removed), SaveFileListSync.FindModuleSaveFileClasses());
                area.Q<Label>().text = $"Removed default rows: {string.Join(", ", names)}.";
            }
        }
    }
}
