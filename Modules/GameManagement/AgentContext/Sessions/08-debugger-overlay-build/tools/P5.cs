using System.Linq;
using System.Text;
using AbstractPixel.GameManagement;
using AbstractPixel.GameManagement.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using UnityEditor.UIElements;

public static class P5
{
    public static string Wins() { return string.Join(",", Resources.FindObjectsOfTypeAll<EditorWindow>().Select(w => w.GetType().Name)); }
    public static string Make()
    {
        if (!AssetDatabase.IsValidFolder("Assets/ZZ_Trial")) AssetDatabase.CreateFolder("Assets", "ZZ_Trial");
        GameManagementSettings s = ScriptableObject.CreateInstance<GameManagementSettings>();
        AssetDatabase.CreateAsset(s, "Assets/ZZ_Trial/Temp Settings.asset");
        AssetDatabase.SaveAssets();
        return "made; find=" + AssetDatabase.GetAssetPath(GameManagementSettingsAssets.Find());
    }
    public static string Clean() { AssetDatabase.DeleteAsset("Assets/ZZ_Trial"); return "cleaned"; }
    public static string ActionByProperty()
    {
        InputActionReference r = AssetDatabase.FindAssets("t:InputActionAsset").SelectMany(g => AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(g)).OfType<InputActionReference>()).FirstOrDefault();
        SerializedObject data = new SerializedObject(GameManagementSettingsAssets.Find());
        data.FindProperty("DebuggerToggleAction").objectReferenceValue = r;
        data.ApplyModifiedProperties();
        return "set " + (r == null ? "none found" : r.name) + " " + Look2();
    }
    public static string Shot()
    {
        EditorWindow w = Win();
        w.Focus();
        UnityEngine.Color[] px = UnityEditorInternal.InternalEditorUtility.ReadScreenPixel(w.position.position, (int)w.position.width, (int)w.position.height);
        Texture2D t = new Texture2D((int)w.position.width, (int)w.position.height);
        t.SetPixels(px);
        System.IO.File.WriteAllBytes(System.IO.Path.Combine(Application.dataPath, "../Temp/p5.png"), t.EncodeToPNG());
        return "shot " + w.position;
    }
    public static string Refresh() { AssetDatabase.Refresh(); return "refreshed"; }
    public static string Measure(string width)
    {
        EditorWindow w = Win();
        Rect r = w.position;
        r.width = float.Parse(width);
        w.position = r;
        StringBuilder sb = new StringBuilder("w=" + width);
        foreach (VisualElement e in w.rootVisualElement.Query<VisualElement>().ToList())
        {
            string text = e is Label l ? l.text : null;
            if (e is BaseField<int> || e is BaseField<bool> || e is ObjectField)
            {
                if (e.parent != null && e.parent.parent != null)
                {
                    Label lab = e.Q<Label>(null, "unity-base-field__label");
                    VisualElement input = e.Q(null, "unity-base-field__input");
                    if (lab != null && input != null && (lab.text.Contains("Journal") || lab.text.Contains("Show or hide") || lab.text.Contains("release")))
                    {
                        sb.Append(" | '" + lab.text + "' label.x=" + lab.worldBound.x + " input.x=" + input.worldBound.x + " input.right=" + input.worldBound.xMax + " field.right=" + e.worldBound.xMax);
                    }
                }
            }
        }
        return sb.ToString();
    }
    public static string Open()
    {
        SettingsService.OpenProjectSettings("Project/Abstract Pixel/Game Management");
        return "opened";
    }

    static EditorWindow Win()
    {
        return Resources.FindObjectsOfTypeAll<EditorWindow>().First(w => w.GetType().Name == "ProjectSettingsWindow");
    }

    public static string Look()
    {
        EditorWindow w = Win();
        StringBuilder sb = new StringBuilder("win=" + w.position.size);
        foreach (Toggle t in w.rootVisualElement.Query<Toggle>().ToList())
        {
            if (t.label != null && t.label.Contains("debugger"))
            {
                sb.Append(" | toggle '" + t.label + "' enabled=" + t.enabledInHierarchy + " value=" + t.value + " tip=" + t.tooltip);
            }
        }
        foreach (PropertyField f in w.rootVisualElement.Query<PropertyField>().ToList())
        {
            if (f.label == "Journal size" || f.label == "Show or hide debugger")
            {
                sb.Append(" | field '" + f.label + "' enabled=" + f.enabledInHierarchy + " tip=" + f.tooltip);
            }
        }
        foreach (ObjectField o in w.rootVisualElement.Query<ObjectField>().ToList())
        {
            if (o.label == "Show or hide debugger")
            {
                sb.Append(" | objectfield shows " + (o.value == null ? "none" : o.value.name));
            }
        }
        return sb.ToString();
    }

    public static string Release(string on)
    {
        EditorWindow w = Win();
        Toggle t = w.rootVisualElement.Query<Toggle>().ToList().First(x => x.label != null && x.label.Contains("release builds"));
        t.value = on == "1";
        GameManagementSettings s = GameManagementSettingsAssets.Find();
        return "ui value=" + t.value + " asset=" + s.IncludeDebuggerInReleaseBuilds + " dirty=" + EditorUtility.IsDirty(s);
    }

    public static string Journal(string n)
    {
        EditorWindow w = Win();
        PropertyField f = w.rootVisualElement.Query<PropertyField>().ToList().First(x => x.label == "Journal size");
        IntegerField i = f.Q<IntegerField>();
        i.value = int.Parse(n);
        return "ui=" + i.value + " asset=" + GameManagementSettingsAssets.Find().JournalSize;
    }

    public static string Action(string pick)
    {
        EditorWindow w = Win();
        VisualElement f = w.rootVisualElement;
        UnityEditor.UIElements.ObjectField o = f.Q<UnityEditor.UIElements.ObjectField>();
        if (o == null) { return "no ObjectField; children=" + string.Join(",", f.Query<VisualElement>().ToList().Select(e => e.GetType().Name)); }
        InputActionReference r = null;
        if (pick == "1")
        {
            r = AssetDatabase.FindAssets("t:InputActionAsset").SelectMany(g => AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(g)).OfType<InputActionReference>()).FirstOrDefault();
        }
        o.value = r;
        return "ui=" + (o.value == null ? "none" : o.value.name) + " asset=" + (GameManagementSettingsAssets.Find().DebuggerToggleAction == null ? "none" : GameManagementSettingsAssets.Find().DebuggerToggleAction.name);
    }

    public static string Undo() { UnityEditor.Undo.PerformUndo(); return Look2(); }
    public static string Redo() { UnityEditor.Undo.PerformRedo(); return Look2(); }

    static string Look2()
    {
        GameManagementSettings s = GameManagementSettingsAssets.Find();
        return "asset release=" + s.IncludeDebuggerInReleaseBuilds + " journal=" + s.JournalSize + " action=" + (s.DebuggerToggleAction == null ? "none" : s.DebuggerToggleAction.name);
    }

    public static string State() { return Look2(); }
    public static string Close() { Win().Close(); return "closed"; }
}
