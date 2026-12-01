using System;
using System.Collections.Generic;
using System.Reflection;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>
    /// The public API the docs must cover: every public type of the Runtime assemblies, plus a short list of Editor types
    /// that game code or the developer reaches. Small enums and small data types sit on the page of the type that owns them
    /// (the table in <see cref="OwnerNames"/>), so a page can hold several types. The coverage test and the page writer both read this.
    /// </summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class GameManagementApiTypes
    {
        private const string RuntimeNamespace = "AbstractPixel.GameManagement";

        private static readonly string[] RuntimeAssemblies =
        {
            "AbstractPixel.GameManagement", "AbstractPixel.GameManagement.Debugger", "AbstractPixel.GameManagement.BroAudio"
        };

        /// <summary>The public Editor types in scope (no API-REVIEW.md exists, so this list is the decision). The rest of the Editor code is internal plumbing.</summary>
        private static readonly string[] EditorTypeNames =
        {
            "AbstractPixel.GameManagement.Editor.DebuggerWindow",
            "AbstractPixel.GameManagement.Editor.OnboardingWindow",
            "AbstractPixel.GameManagement.Editor.GameManagementSettingsAssets",
            "AbstractPixel.GameManagement.Editor.GameManagementPreferencesProvider",
            "AbstractPixel.GameManagement.Editor.GameManagementDocs"
        };

        /// <summary>Small type name to the name of the type whose page holds it. Every other public type has its own page.</summary>
        private static readonly Dictionary<string, string> OwnerNames = new Dictionary<string, string>
        {
            { "GameCursorMode", "GameEffects" },
            { "StateEffectSource", "StateEffectResolver" },
            { "InputAssetChoice", "InputMapRule" },
            { "InputMapSwitch", "InputMapRule" },
            { "TransitionKind", "TransitionRecord" },
            { "StateCallOutcome", "StateCallResult" },
            { "NoStateTimeScale", "GameManagementSettings" },
            { "StateRequestKind", "StateRequesterBase" },
            { "MenuRevealTiming", "StateMenuReactor" },
            { "InputSourceKind", "InputSourceFactory" },
            { "WatchdogRuleKind", "WatchdogRule" },
            { "WatchdogWarning", "GameWatchdog" },
            { "WatchdogFrame", "GameWatchdog" },
            { "WatchdogReading", "GameWatchdog" },
            { "StateAudioEntry", "GameStateAudioTrigger" },
            { "NextStateRule", "NextStateRequester" },
            { "PollBecameTrueCheck", "PollRequester" }
        };

        public static List<Type> RuntimeTypes()
        {
            List<Type> found = new List<Type>();
            foreach (string assemblyName in RuntimeAssemblies)
            {
                AddPublicTypes(found, assemblyName);
            }
            found.Sort((_a, _b) => string.CompareOrdinal(_a.FullName, _b.FullName));
            return found;
        }

        public static List<Type> EditorTypes()
        {
            List<Type> found = new List<Type>();
            Assembly editor = Assembly.Load("AbstractPixel.GameManagement.Editor");
            foreach (string name in EditorTypeNames)
            {
                found.Add(editor.GetType(name, true));
            }
            return found;
        }

        public static List<Type> AllTypes()
        {
            List<Type> all = RuntimeTypes();
            all.AddRange(EditorTypes());
            return all;
        }

        /// <summary>The type whose page holds this type (the type itself when it has its own page).</summary>
        public static Type OwnerOf(Type _type)
        {
            string ownerName;
            if (!OwnerNames.TryGetValue(_type.Name, out ownerName))
            {
                return _type;
            }
            return _type.Assembly.GetType(_type.Namespace + "." + ownerName, true);
        }

        /// <summary>The page path under Pages/, without ".md", for a type: "api/GameStateMachine".</summary>
        public static string PagePathOf(Type _type)
        {
            return "api/" + OwnerOf(_type).Name;
        }

        /// <summary>Kind word for a page: "static class", "class", "abstract class", "struct", "enum" or "interface".</summary>
        public static string KindOf(Type _type)
        {
            if (_type.IsEnum)
            {
                return "enum";
            }
            if (_type.IsInterface)
            {
                return "interface";
            }
            if (_type.IsValueType)
            {
                return "struct";
            }
            if (_type.IsAbstract && _type.IsSealed)
            {
                return "static class";
            }
            return _type.IsAbstract ? "abstract class" : "class";
        }

        private static void AddPublicTypes(List<Type> _found, string _assemblyName)
        {
            Assembly assembly;
            try
            {
                assembly = Assembly.Load(_assemblyName);
            }
            catch (System.IO.FileNotFoundException)
            {
                return;
            }
            foreach (Type type in assembly.GetExportedTypes())
            {
                bool isOurs = type.Namespace != null && type.Namespace.StartsWith(RuntimeNamespace);
                bool isGenerated = type.Name.Contains("<") || type.IsNested;
                if (isOurs && !isGenerated)
                {
                    _found.Add(type);
                }
            }
        }
    }
}
