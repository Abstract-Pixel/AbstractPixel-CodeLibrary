using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityEngine.UIElements;
public static class F1Probe
{
    public static string Run()
    {
        var t = System.AppDomain.CurrentDomain.GetAssemblies().SelectMany(a => { try { return a.GetTypes(); } catch { return new System.Type[0]; } }).First(x => x.Name == "DebuggerOverlay");
        var comps = Resources.FindObjectsOfTypeAll(t);
        var inst = t.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static).GetValue(null);
        string s = "play=" + UnityEditor.EditorApplication.isPlaying + " comps=" + comps.Length + " instanceNull=" + (inst == null);
        foreach (var c in comps)
        {
            var view = t.GetField("view", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(c);
            var go = ((Component)c).gameObject;
            s += " [viewNull=" + (view == null) + " active=" + go.activeInHierarchy + " enabled=" + ((Behaviour)c).enabled + " frame=" + Time.frameCount + "]";
        }
        var docs = Resources.FindObjectsOfTypeAll<UIDocument>().Where(d => d.name == "[Game State Debugger Overlay]").ToArray();
        s += " docs=" + docs.Length;
        return s;
    }
}
