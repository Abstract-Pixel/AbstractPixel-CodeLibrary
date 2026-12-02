using System;
using System.Collections.Generic;
using UnityEditor;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// Makes a link inside a Console message open a docs page. A module writes <c>docs:key:target</c> as the href of an
    /// "a" tag in its message and registers an opener for its key; a click in the Console calls that opener with the target.
    /// </summary>
    [InitializeOnLoad]
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class DocsConsoleLinks
    {
        public const string Prefix = "docs:";

        private static readonly Dictionary<string, Action<string>> Openers = new Dictionary<string, Action<string>>();

        static DocsConsoleLinks()
        {
            EditorGUI.hyperLinkClicked += OnLinkClicked;
        }

        /// <summary>Sets what a click does for links of this key. The opener gets everything after "docs:key:".</summary>
        public static void Register(string _key, Action<string> _opener)
        {
            Openers[_key] = _opener;
        }

        /// <summary>Splits "docs:key:target" into its key and target; false for any other link.</summary>
        public static bool TryParse(string _href, out string _key, out string _target)
        {
            _key = null;
            _target = null;
            bool isDocsLink = _href != null && _href.StartsWith(Prefix, StringComparison.Ordinal);
            if (!isDocsLink)
            {
                return false;
            }
            string rest = _href.Substring(Prefix.Length);
            int colon = rest.IndexOf(':');
            if (colon < 0)
            {
                return false;
            }
            _key = rest.Substring(0, colon);
            _target = rest.Substring(colon + 1);
            return true;
        }

        private static void OnLinkClicked(EditorWindow _window, HyperLinkClickedEventArgs _clicked)
        {
            string href;
            if (!_clicked.hyperLinkData.TryGetValue("href", out href))
            {
                return;
            }
            string key;
            string target;
            Action<string> opener;
            if (TryParse(href, out key, out target) && Openers.TryGetValue(key, out opener))
            {
                opener(target);
            }
        }
    }
}
