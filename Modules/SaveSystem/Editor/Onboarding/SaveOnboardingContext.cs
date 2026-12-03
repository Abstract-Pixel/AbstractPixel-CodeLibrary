using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>What every page of the save setup window shares: the config (once it exists) and the folder it goes in. Public only because the public window names it.</summary>
    public class SaveOnboardingContext : OnboardingContextBase
    {
        internal string Folder;
        internal SaveSystemConfigSO Config;
        private SerializedObject data;

        /// <summary>The config as editable data, so fields on a page record Undo. Made on first use.</summary>
        internal SerializedObject Data
        {
            get
            {
                if (data == null && Config != null)
                {
                    data = new SerializedObject(Config);
                }
                return data;
            }
        }
    }
}
