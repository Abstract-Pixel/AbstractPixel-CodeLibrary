using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using AbstractPixel.GameManagement;
using AbstractPixel.GameManagement.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;

public static class R
{
    const string Temp = "Assets/ZZ_GmDebug";

    public static string Setup(string keys)
    {
        if (!AssetDatabase.IsValidFolder(Temp)) AssetDatabase.CreateFolder("Assets", "ZZ_GmDebug");
        string bindings = "{\"path\":\"<Keyboard>/backquote\",\"action\":\"Toggle\",\"id\":\"33333333-3333-3333-3333-333333333333\"},{\"path\":\"<Gamepad>/rightStickPress\",\"action\":\"Toggle\",\"id\":\"44444444-4444-4444-4444-444444444444\"}";
        if (keys == "f8") bindings = "{\"path\":\"<Keyboard>/f8\",\"action\":\"Toggle\",\"id\":\"33333333-3333-3333-3333-333333333333\"},{\"path\":\"<Gamepad>/rightStickPress\",\"action\":\"Toggle\",\"id\":\"44444444-4444-4444-4444-444444444444\"}";
        File.WriteAllText(Temp + "/Dbg.inputactions", "{\"name\":\"Dbg\",\"maps\":[{\"name\":\"Debug\",\"actions\":[{\"name\":\"Toggle\",\"type\":\"Button\",\"id\":\"11111111-1111-1111-1111-111111111111\"}],\"bindings\":[" + bindings + "]}],\"controlSchemes\":[]}");
        AssetDatabase.ImportAsset(Temp + "/Dbg.inputactions");
        InputActionReference action = AssetDatabase.LoadAllAssetsAtPath(Temp + "/Dbg.inputactions").OfType<InputActionReference>().First();
        GameManagementSettings s = GameManagementSettingsAssets.Find();
        s.DebuggerToggleAction = action;
        EditorUtility.SetDirty(s);
        AssetDatabase.SaveAssetIfDirty(s);
        return "toggle=" + action.name + " settings=" + AssetDatabase.GetAssetPath(s);
    }

    public static string Teardown()
    {
        GameManagementSettings s = GameManagementSettingsAssets.Find();
        s.DebuggerToggleAction = null;
        s.IncludeDebuggerInReleaseBuilds = false;
        EditorUtility.SetDirty(s);
        AssetDatabase.SaveAssetIfDirty(s);
        AssetDatabase.DeleteAsset(Temp);
        return "torn down";
    }

    public static string Play() { EditorApplication.isPlaying = true; return "playing"; }
    public static string Stop() { EditorApplication.isPlaying = false; return "stopping"; }

    static T Dev<T>() where T : InputDevice
    {
        T d = InputSystem.devices.OfType<T>().FirstOrDefault();
        return d != null ? d : InputSystem.AddDevice<T>();
    }

    public static string Key(string key)
    {
        Keyboard kb = Dev<Keyboard>();
        if (key == "up") InputSystem.QueueStateEvent(kb, new KeyboardState());
        else InputSystem.QueueStateEvent(kb, new KeyboardState((Key)Enum.Parse(typeof(Key), key)));
        return "key " + key;
    }

    public static string Pad(string button)
    {
        Gamepad pad = Dev<Gamepad>();
        GamepadState state = new GamepadState();
        if (button != "up") state = state.WithButton((GamepadButton)Enum.Parse(typeof(GamepadButton), button));
        InputSystem.QueueStateEvent(pad, state);
        return "pad " + button;
    }

    public static string Status()
    {
        StringBuilder sb = new StringBuilder("time=" + Time.timeScale + " scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        sb.Append(" top=" + (GameStates.HasMachine && GameStates.Top != null ? GameStates.Top.name : "none"));
        UIDocument[] docs = Resources.FindObjectsOfTypeAll<UIDocument>().Where(d => d.name == "[Game State Debugger Overlay]").ToArray();
        sb.Append(" overlays=" + docs.Length);
        foreach (UIDocument d in docs)
        {
            VisualElement root = d.rootVisualElement.Q(null, "gm-game-top");
            VisualElement panel = d.rootVisualElement.Q(null, "gm-overlay");
            sb.Append(" display=" + root.resolvedStyle.display + " panel=" + panel.worldBound);
            if (root.resolvedStyle.display != DisplayStyle.None)
            {
                sb.Append(" text=" + string.Join("|", panel.Query<Label>().ToList().Select(l => l.text)));
            }
        }
        return sb.ToString();
    }

    public static string Shot(string path)
    {
        ScreenCapture.CaptureScreenshot(path);
        EditorApplication.QueuePlayerLoopUpdate();
        return "shot " + path;
    }
}
