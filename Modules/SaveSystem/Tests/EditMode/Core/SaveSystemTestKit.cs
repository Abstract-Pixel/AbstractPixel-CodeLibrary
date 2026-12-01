using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace AbstractPixel.SaveSystem.Tests
{
    /// <summary>Shared pieces for tests that run the whole save system on memory storage.</summary>
    internal static class SaveSystemTestKit
    {
        public const string SettingsFile = "Settings";   // Global, the built-in SaveFiles.Settings row
        public const string GameFile = "Game";           // GameProfile
        public const string ChestsFile = "Position";     // Scene, stored as "Chests"

        /// <summary>A config with one save file in each save location. Global uses the built-in Settings row.</summary>
        public static SaveSystemConfigSO CreateConfig()
        {
            SaveSystemConfigSO config = ScriptableObject.CreateInstance<SaveSystemConfigSO>();
            SetField(config, "<GameProfileGuidLength>k__BackingField", 6);
            // Tests open their own game profiles, so they start Manual. A new config defaults to AutoSetUp.
            SetField(config, "<StartupPolicy>k__BackingField", SaveStartupPolicy.Manual);
            SaveFileDefinition chestsRow = SaveFileDefinition.ForClass(typeof(TestChestsFile), ChestsFile, SaveLocation.Scene);
            chestsRow.StorageName = "Chests";
            config.ReplaceSaveFileList(new List<SaveFileDefinition>
            {
                SaveFileDefinition.CreateBuiltIn(BuiltInSaveFile.Settings),
                SaveFileDefinition.ForClass(typeof(TestGameFile), GameFile, SaveLocation.GameProfile),
                chestsRow,
            });
            return config;
        }

        public static void SetField(object target, string fieldName, object value)
        {
            FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            field.SetValue(target, value);
        }
    }

}
