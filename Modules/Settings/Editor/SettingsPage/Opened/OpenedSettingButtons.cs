using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>The buttons under an opened Setting's foldouts: Reset to Default, Copy… and Open the script.</summary>
    internal static class OpenedSettingButtons
    {
        internal static VisualElement Create(SerializedProperty setting, ISettingBackend backend, Action registryChanged)
        {
            VisualElement buttons = PageParts.ButtonLine();
            Button reset = PageParts.LeftButton("Reset to Default", () => ResetToScript(setting, backend, registryChanged));
            reset.tooltip = "Puts every field of this Setting back to what its script sets. Its in-game tick stays. Undo works.";
            buttons.Add(reset);
            Button copy = PageParts.LeftButton("Copy…", () => OpenCopyWindow(setting, backend));
            copy.tooltip = "Opens the Make a copy window: change how this Setting looks, or make a new Setting from it.";
            buttons.Add(copy);
            Button openScript = PageParts.LeftButton("Open the script", () => OpenScript(backend.GetType()));
            openScript.tooltip = "Opens this Setting's script in your code editor.";
            buttons.Add(openScript);
            return buttons;
        }

        private static void OpenCopyWindow(SerializedProperty setting, ISettingBackend backend)
        {
            CopyRequest request = new CopyRequest();
            request.Kind = CopyKind.Setting;
            request.RegistryPath = AssetDatabase.GetAssetPath(setting.serializedObject.targetObject);
            request.SettingSaveKey = backend.SaveKey;
            request.SourcePath = request.RegistryPath;
            GameObject menu = OwnLookCard.CurrentMenu();
            request.MenuPath = menu != null ? AssetDatabase.GetAssetPath(menu) : null;
            MakeCopyWindow.Open(request);
        }

        private static void ResetToScript(SerializedProperty setting, ISettingBackend backend, Action registryChanged)
        {
            object fresh;
            try
            {
                fresh = Activator.CreateInstance(backend.GetType(), true);
            }
            catch (Exception problem)
            {
                Debug.LogError("[Settings] Reset to Default could not make a new " + backend.GetType().Name + ": " + problem.Message + ". Give the class a constructor with no parameters.");
                return;
            }
            bool wasEnabled = backend.IsEnabled;
            setting.managedReferenceValue = fresh;
            SettingProperties.Field(setting, "IsEnabled").boolValue = wasEnabled;
            Undo.SetCurrentGroupName("Reset Setting to Default");
            setting.serializedObject.ApplyModifiedProperties();
            registryChanged();
        }

        private static void OpenScript(Type settingType)
        {
            string[] found = AssetDatabase.FindAssets(settingType.Name + " t:MonoScript");
            for (int index = 0; index < found.Length; index++)
            {
                MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(AssetDatabase.GUIDToAssetPath(found[index]));
                if (script != null && script.name == settingType.Name)
                {
                    AssetDatabase.OpenAsset(script);
                    return;
                }
            }
            Debug.LogError("[Settings] No script file named " + settingType.Name + ".cs was found. Name the file after the class so the page can open it.");
        }
    }
}
