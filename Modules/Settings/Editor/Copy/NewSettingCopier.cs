using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// "Make a new Setting from this one". A Setting's Save Key is its class name, so a new Save Key needs a new class:
    /// this writes a tiny script that inherits from the original, then (after Unity compiles it) adds an instance under
    /// the original in the Registry with the original's data.
    /// </summary>
    internal static class NewSettingCopier
    {
        internal static string ScriptText(Type source, string newName)
        {
            string text = "using UnityEngine;\n";
            if (string.IsNullOrEmpty(source.Namespace) == false)
            {
                text += "using " + source.Namespace + ";\n";
            }
            text += "\n/// <summary>A copy of " + source.Name + " with its own Save Key (" + newName + "). Change what you need.</summary>\n";
            text += "[System.Serializable]\n";
            text += "public class " + newName + " : " + source.Name + "\n{\n}\n";
            return text;
        }

        /// <summary>False, with the reason in plain words, when the name cannot be a new Setting's class name.</summary>
        internal static bool NameProblem(string name, out string why)
        {
            if (Regex.IsMatch(name ?? "", "^[A-Za-z_][A-Za-z0-9_]*$") == false)
            {
                why = "The name can only use letters, numbers and _, and cannot start with a number. It becomes the class name and the Save Key.";
                return false;
            }
            Type used = TypeCache.GetTypesDerivedFrom<ISettingBackend>().FirstOrDefault(type => type.Name == name);
            if (used != null)
            {
                why = "A Setting named '" + name + "' already exists. Two Settings with one Save Key would overwrite each other's saved value. Pick another name.";
                return false;
            }
            why = null;
            return true;
        }

        /// <summary>Writes the script into the folder and returns its path. Unity compiles it next.</summary>
        internal static string WriteScript(Type source, string folder, string newName)
        {
            if (NameProblem(newName, out string why) == false)
            {
                throw new InvalidOperationException(why);
            }
            if (Directory.Exists(folder) == false)
            {
                throw new InvalidOperationException("The folder '" + folder + "' does not exist. Pick a folder inside Assets.");
            }
            string path = folder.TrimEnd('/') + "/" + newName + ".cs";
            File.WriteAllText(path, ScriptText(source, newName));
            AssetDatabase.ImportAsset(path);
            return path;
        }

        /// <summary>Adds a new Setting of <paramref name="newType"/> under the Setting saved as <paramref name="sourceSaveKey"/>, with its data.</summary>
        internal static ISettingBackend AddCopy(SettingsRegistry registry, string sourceSaveKey, Type newType)
        {
            foreach (SettingsCategoryGroup group in registry.AllSettingsList)
            {
                for (int index = 0; index < group.Settings.Count; index++)
                {
                    ISettingBackend original = group.Settings[index];
                    if (original != null && original.SaveKey == sourceSaveKey)
                    {
                        return Insert(registry, group, index, newType);
                    }
                }
            }
            throw new InvalidOperationException("The Registry has no Setting saved as '" + sourceSaveKey + "' to copy.");
        }

        private static ISettingBackend Insert(SettingsRegistry registry, SettingsCategoryGroup group, int index, Type newType)
        {
            ISettingBackend added = (ISettingBackend)Activator.CreateInstance(newType, true);
            if (SaveKeyCheck.CanAdd(registry, added, out string why) == false)
            {
                throw new InvalidOperationException(why);
            }
            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(group.Settings[index]), added);
            Undo.RecordObject(registry, "Make a new Setting");
            group.Settings.List.Insert(index + 1, added);
            EditorUtility.SetDirty(registry);
            return added;
        }
    }
}
