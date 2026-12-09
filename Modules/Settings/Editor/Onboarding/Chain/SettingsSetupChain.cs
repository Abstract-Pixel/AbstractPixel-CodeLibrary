using System.Collections.Generic;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// The rules for the chain of setups: Settings, then the Save System (always), then Game Management (only when the
    /// developer said Yes to it). Apart from the window so the order can be tested.
    /// </summary>
    internal static class SettingsSetupChain
    {
        /// <summary>The first required setup that is not done yet, in chain order. None when all are done.</summary>
        internal static RequiredSetup NextMissing(bool _wantsGameManagement, bool _saveSystemDone, bool _gameManagementDone)
        {
            if (!_saveSystemDone)
            {
                return RequiredSetup.SaveSystem;
            }
            if (_wantsGameManagement && !_gameManagementDone)
            {
                return RequiredSetup.GameManagement;
            }
            return RequiredSetup.None;
        }

        /// <summary>The rows of the steps list, in order. Settings is ticked only once everything after it is done too.</summary>
        internal static List<OnboardingChainLink> Links(bool _wantsGameManagement, bool _saveSystemDone, bool _gameManagementDone, bool _settingsFinished)
        {
            List<OnboardingChainLink> links = new List<OnboardingChainLink>();
            links.Add(new OnboardingChainLink("Settings", _settingsFinished));
            links.Add(new OnboardingChainLink("Save System", _saveSystemDone));
            if (_wantsGameManagement)
            {
                links.Add(new OnboardingChainLink("Game Management", _gameManagementDone));
            }
            return links;
        }

        /// <summary>Joins a folder and a file name with exactly one slash, whatever slashes the folder ends with.</summary>
        internal static string JoinPath(string _folder, string _name)
        {
            string folder = _folder.Replace('\\', '/').TrimEnd('/');
            return folder + "/" + _name;
        }
    }
}
