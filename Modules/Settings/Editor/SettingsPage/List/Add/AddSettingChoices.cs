using System;
using System.Collections.Generic;
using UnityEditor;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The Setting types the Add Setting picker offers: every concrete Setting class the game does not have yet.
    /// A game holds each Setting type once, because the type is its Save Key.
    /// </summary>
    internal static class AddSettingChoices
    {
        internal static List<Type> ForRegistry(SettingsRegistry registry)
        {
            return Missing(registry, GameSettingTypes());
        }

        // Test Settings live in test assemblies (".Tests", "PlayModeTests"); a game never wants them in its picker.
        private static List<Type> GameSettingTypes()
        {
            List<Type> types = new List<Type>();
            foreach (Type type in TypeCache.GetTypesDerivedFrom<ISettingBackend>())
            {
                bool isTestType = type.Assembly.GetName().Name.EndsWith("Tests");
                if (!type.IsAbstract && !type.IsGenericTypeDefinition && !isTestType)
                {
                    types.Add(type);
                }
            }
            return types;
        }

        internal static List<Type> Missing(SettingsRegistry registry, IEnumerable<Type> candidates)
        {
            HashSet<Type> inGame = TypesInGame(registry);
            List<Type> choices = new List<Type>();
            foreach (Type candidate in candidates)
            {
                if (!inGame.Contains(candidate))
                {
                    choices.Add(candidate);
                }
            }
            choices.Sort((first, second) => string.CompareOrdinal(first.Name, second.Name));
            return choices;
        }

        private static HashSet<Type> TypesInGame(SettingsRegistry registry)
        {
            HashSet<Type> inGame = new HashSet<Type>();
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                for (int index = 0; index < group.Settings.Count; index++)
                {
                    if (group.Settings[index] != null)
                    {
                        inGame.Add(group.Settings[index].GetType());
                    }
                }
            }
            return inGame;
        }
    }
}
