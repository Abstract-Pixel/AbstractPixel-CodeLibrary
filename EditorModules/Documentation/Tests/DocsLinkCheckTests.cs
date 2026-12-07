using System;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;

namespace AbstractPixel.EditorModules.Documentation.Tests
{
    /// <summary>Every link on every module's docs pages opens a page. Modules are found by their static DocsModule fields beside their docs host.</summary>
    public class DocsLinkCheckTests
    {
        [Test]
        public void EveryLinkInEveryModulesDocsOpensAPage()
        {
            List<string> dead = new List<string>();
            foreach (DocsModule module in AllModules())
            {
                dead.AddRange(DocsLinkCheck.DeadLinks(module));
            }
            CollectionAssert.IsEmpty(dead);
        }

        private static List<DocsModule> AllModules()
        {
            List<DocsModule> modules = new List<DocsModule>();
            // Every module with docs has a host, and its DocsModule sits in the same assembly.
            HashSet<Assembly> assemblies = new HashSet<Assembly>();
            foreach (Type host in TypeCache.GetTypesDerivedFrom<DocsHostBase>())
            {
                assemblies.Add(host.Assembly);
            }
            foreach (Assembly assembly in assemblies)
            {
                foreach (Type type in assembly.GetTypes())
                {
                    foreach (FieldInfo field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
                    {
                        if (field.FieldType != typeof(DocsModule))
                        {
                            continue;
                        }
                        DocsModule module = (DocsModule)field.GetValue(null);
                        if (module != null && !modules.Contains(module))
                        {
                            modules.Add(module);
                        }
                    }
                }
            }
            Assert.IsNotEmpty(modules, "No docs module was found, so no link was checked.");
            return modules;
        }
    }
}
