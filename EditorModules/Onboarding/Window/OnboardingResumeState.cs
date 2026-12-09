using System;
using UnityEditor;
using UnityEngine;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// Where a setup window was and what the developer had chosen, kept in the Editor session so a script reload does not send
    /// the window back to its first page. A setup that writes scripts (the Save System one) reloads the scripts in the middle
    /// of a run, and every window would otherwise start again from the beginning.
    /// </summary>
    [Serializable]
    public sealed class OnboardingResumeState
    {
        /// <summary>The page's place in the window's full list of pages, from 0.</summary>
        public int PageIndex;

        /// <summary>True while the welcome screen was showing.</summary>
        public bool ShowingWelcome;

        /// <summary>The module's own choices, as the module wrote them in SaveChoices. Empty when it has none.</summary>
        public string Choices = string.Empty;

        private const string KEY_PREFIX = "AbstractPixel.Onboarding.Resume.";

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }

        /// <summary>The state from text written by <see cref="ToJson"/>, or null when the text is empty or not a saved state.</summary>
        public static OnboardingResumeState FromJson(string _json)
        {
            if (string.IsNullOrEmpty(_json))
            {
                return null;
            }
            try
            {
                return JsonUtility.FromJson<OnboardingResumeState>(_json);
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        public static void Save(string _windowKey, OnboardingResumeState _state)
        {
            SessionState.SetString(KEY_PREFIX + _windowKey, _state.ToJson());
        }

        public static OnboardingResumeState Load(string _windowKey)
        {
            return FromJson(SessionState.GetString(KEY_PREFIX + _windowKey, string.Empty));
        }

        public static void Clear(string _windowKey)
        {
            SessionState.EraseString(KEY_PREFIX + _windowKey);
        }
    }
}
