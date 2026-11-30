using System.Collections.Generic;
using AbstractPixel.GameManagement;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

// SCRATCH (13-2, builder 3). Moves the Pause setup of Rally's manager prefab into the states' own
// "Toggle input actions" and "Leave State input actions", and removes the requesters. Undo with git checkout of the touched assets.
public static class ScratchOwnToggle13
{
    private const string PrefabPath = "Assets/[1]Project/ProjectServices/GameManagment/GameManagment.prefab";

    public static string Apply()
    {
        string report = "";
        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        List<Component> toRemove = new List<Component>();
        foreach (InputToggleRequester requester in root.GetComponentsInChildren<InputToggleRequester>(true))
        {
            SerializedObject so = new SerializedObject(requester);
            StateSO state = (StateSO)so.FindProperty("state").objectReferenceValue;
            Object action = so.FindProperty("action").objectReferenceValue;
            AddTo(state, "ToggleActions", action);
            toRemove.Add(requester);
            report += "toggle " + state.name + " <- " + action.name + "\n";
        }
        foreach (MonoBehaviour custom in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (custom == null || custom.GetType().Name != "RallyPauseRequest")
            {
                continue;
            }
            SerializedObject so = new SerializedObject(custom);
            StateSO state = (StateSO)so.FindProperty("state").objectReferenceValue;
            Object action = so.FindProperty("action").objectReferenceValue;
            AddTo(state, "ToggleActions", action);
            toRemove.Add(custom);
            report += "rallyPause " + state.name + " <- " + action.name + "\n";
        }
        foreach (BackRequester back in root.GetComponentsInChildren<BackRequester>(true))
        {
            SerializedObject so = new SerializedObject(back);
            StateSO state = (StateSO)so.FindProperty("state").objectReferenceValue;
            Object action = so.FindProperty("backAction").objectReferenceValue;
            AddTo(state, "LeaveActions", action);
            toRemove.Add(back);
            report += "leave " + state.name + " <- " + action.name + "\n";
        }
        foreach (Component component in toRemove)
        {
            Object.DestroyImmediate(component, true);
        }
        PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
        PrefabUtility.UnloadPrefabContents(root);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        return report + "removed " + toRemove.Count;
    }

    private static void AddTo(StateSO _state, string _field, Object _action)
    {
        SerializedObject so = new SerializedObject(_state);
        SerializedProperty list = so.FindProperty(_field);
        int index = list.arraySize;
        list.arraySize = index + 1;
        list.GetArrayElementAtIndex(index).objectReferenceValue = _action;
        so.ApplyModifiedProperties();
        EditorUtility.SetDirty(_state);
    }

    public static string Count()
    {
        return "toggleRequesters=" + Object.FindObjectsByType<InputToggleRequester>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length
            + " backRequesters=" + Object.FindObjectsByType<BackRequester>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length;
    }
}
