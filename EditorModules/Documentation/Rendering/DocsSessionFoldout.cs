using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>A foldout that stays open for the rest of the editor session once opened. (New layout only.)</summary>
    public static class DocsSessionFoldout
    {
        public static Foldout Create(string _title, string _pagePath, string _keyPrefix)
        {
            string key = _keyPrefix + "-foldout:" + _pagePath + "#" + _title;
            Foldout foldout = new Foldout();
            foldout.text = _title;
            foldout.value = SessionState.GetBool(key, false);
            foldout.RegisterValueChangedCallback(_change => SessionState.SetBool(key, _change.newValue));
            foldout.AddToClassList("docs-foldout");
            foldout.AddToClassList("docs-fold");
            return foldout;
        }
    }
}
