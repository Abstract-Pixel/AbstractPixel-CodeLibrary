using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// What the Settings setup keeps through a script reload (Unity reloads scripts while the Save System setup writes its
    /// files). Turned into text by the window and back again; the pages then carry on where they were.
    /// </summary>
    [Serializable]
    internal sealed class SettingsResumeChoices
    {
        public bool GameManagementOpensMenu;
        public bool Keyboard;
        public bool Controller;
        public bool Mouse;
        public bool SetUpScenesOnSave;
        public int EnabledCount;
        public List<string> SwitchedOff = new List<string>();

        internal static string Write(SettingsOnboardingContext _context)
        {
            SettingsResumeChoices saved = new SettingsResumeChoices();
            saved.GameManagementOpensMenu = _context.Menu.GameManagementOpensMenu;
            saved.Keyboard = _context.Menu.Keyboard;
            saved.Controller = _context.Menu.Controller;
            saved.Mouse = _context.Menu.Mouse;
            saved.SetUpScenesOnSave = _context.SetUpScenesOnSave;
            saved.EnabledCount = _context.EnabledCount;
            if (_context.Choices != null)
            {
                foreach (SettingChoice choice in _context.Choices)
                {
                    if (!choice.IsOn)
                    {
                        saved.SwitchedOff.Add(choice.DisplayName);
                    }
                }
            }
            return JsonUtility.ToJson(saved);
        }

        /// <summary>Puts the text back into the context. Empty or broken text changes nothing.</summary>
        internal static void Read(string _text, SettingsOnboardingContext _context, Func<List<SettingChoice>> _buildChoices)
        {
            if (string.IsNullOrEmpty(_text))
            {
                return;
            }
            SettingsResumeChoices saved = JsonUtility.FromJson<SettingsResumeChoices>(_text);
            if (saved == null)
            {
                return;
            }
            _context.Menu.GameManagementOpensMenu = saved.GameManagementOpensMenu;
            _context.Menu.Keyboard = saved.Keyboard;
            _context.Menu.Controller = saved.Controller;
            _context.Menu.Mouse = saved.Mouse;
            _context.SetUpScenesOnSave = saved.SetUpScenesOnSave;
            _context.EnabledCount = saved.EnabledCount;
            List<SettingChoice> choices = _buildChoices();
            if (choices == null)
            {
                return;
            }
            foreach (SettingChoice choice in choices)
            {
                choice.IsOn = !saved.SwitchedOff.Contains(choice.DisplayName);
            }
            _context.Choices = choices;
        }
    }
}
