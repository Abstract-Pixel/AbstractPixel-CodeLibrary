using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// The action chips every module can use: select or ping an asset, enter or leave Play, open a script. A module
    /// handles its own kinds first and asks this class for the rest. Every action is read-only: none changes settings,
    /// Build Settings or assets.
    /// </summary>
    public static class DocsActions
    {
        /// <summary>The label a chip shows: the last argument.</summary>
        public static string LabelOf(DocsDirective _directive)
        {
            return _directive.Argument(_directive.Arguments.Count - 1);
        }

        /// <summary>The icon of a kind. Any kind the engine does not know shows the select arrow.</summary>
        public static string IconOf(string _kind)
        {
            switch (_kind)
            {
                case "ping": return DocsIcons.GlyphPing;
                case "play": return DocsIcons.GlyphPlay;
                case "stop": return DocsIcons.GlyphStop;
                default: return DocsIcons.GlyphSelect;
            }
        }

        /// <summary>The tooltip of a generic kind, or null for a kind the module must explain itself.</summary>
        public static string TooltipOf(DocsDirective _directive)
        {
            switch (_directive.Argument(0))
            {
                case "select": return "Selects " + _directive.Argument(1) + " in the Project window.";
                case "ping": return "Shows " + _directive.Argument(1) + " in the Project window.";
                case "play": return "Enters Play mode.";
                case "stop": return "Leaves Play mode.";
                default: return null;
            }
        }

        /// <summary>Runs a generic action and says what it did. Returns false for a kind the engine does not know.</summary>
        public static bool TryRun(DocsDirective _directive, out string _result)
        {
            _result = null;
            switch (_directive.Argument(0))
            {
                case "select":
                    _result = SelectAsset(_directive.Argument(1), false);
                    break;
                case "ping":
                    _result = SelectAsset(_directive.Argument(1), true);
                    break;
                case "play":
                    _result = SetPlay(true);
                    break;
                case "stop":
                    _result = SetPlay(false);
                    break;
            }
            return _result != null;
        }

        public static string SelectAsset(string _assetPath, bool _pingOnly)
        {
            Object asset = AssetDatabase.LoadMainAssetAtPath(_assetPath);
            if (asset == null)
            {
                return "missing asset " + _assetPath;
            }
            if (!_pingOnly)
            {
                Selection.activeObject = asset;
            }
            EditorGUIUtility.PingObject(asset);
            return (_pingOnly ? "pinged " : "selected ") + _assetPath;
        }

        public static string SetPlay(bool _play)
        {
            if (_play && !EditorApplication.isPlaying)
            {
                EditorApplication.EnterPlaymode();
                return "entering Play";
            }
            if (!_play && EditorApplication.isPlaying)
            {
                EditorApplication.ExitPlaymode();
                return "leaving Play";
            }
            return "Play already " + (_play ? "on" : "off");
        }

        /// <summary>The script asset at a path, or null when there is none.</summary>
        public static MonoScript ScriptAt(string _assetPath)
        {
            if (string.IsNullOrEmpty(_assetPath))
            {
                return null;
            }
            return AssetDatabase.LoadAssetAtPath<MonoScript>(_assetPath);
        }

        /// <summary>Opens a script in the external script editor set in Preferences; does nothing when it is missing.</summary>
        public static void OpenScript(string _assetPath)
        {
            MonoScript script = ScriptAt(_assetPath);
            if (script == null)
            {
                return;
            }
            AssetDatabase.OpenAsset(script);
        }
    }
}
