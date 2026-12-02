using System;
using System.Collections.Generic;
using System.Reflection;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>Finds a type a page names, wherever the project declares it.</summary>
    #if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
    #endif
    public static class DocsTypeFinder
    {
        // Code samples name hundreds of words. Asking every assembly for each one took over a second on the first
        // page visit, so the assemblies are listed once and every answer (also "not found") is kept.
        private static List<Assembly> projectAssemblies;
        private static readonly Dictionary<string, Type> answers = new Dictionary<string, Type>();

        /// <summary>The type with this full name in any loaded assembly, or null.</summary>
        public static Type FindType(string _fullName)
        {
            Type type;
            if (answers.TryGetValue(_fullName, out type))
            {
                return type;
            }
            foreach (Assembly assembly in ProjectAssemblies())
            {
                type = assembly.GetType(_fullName, false);
                if (type != null)
                {
                    break;
                }
            }
            answers[_fullName] = type;
            return type;
        }

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset()
        {
            projectAssemblies = null;
            answers.Clear();
        }

        // The project's own assemblies, as Unity lists them (AppDomain can list assemblies already unloaded).
        private static List<Assembly> ProjectAssemblies()
        {
            if (projectAssemblies != null)
            {
                return projectAssemblies;
            }
            projectAssemblies = new List<Assembly>();
            foreach (UnityEditor.Compilation.Assembly listed in UnityEditor.Compilation.CompilationPipeline.GetAssemblies())
            {
                Assembly loaded = Load(listed.name);
                if (loaded != null)
                {
                    projectAssemblies.Add(loaded);
                }
            }
            return projectAssemblies;
        }

        private static Assembly Load(string _name)
        {
            try
            {
                return Assembly.Load(_name);
            }
            catch (Exception)
            {
                // An assembly that is listed but not built yet has no types to find.
                return null;
            }
        }
    }
}
