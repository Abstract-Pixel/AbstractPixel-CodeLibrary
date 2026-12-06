using AbstractPixel.Settings;

public class DailyApiExample : UnityEngine.MonoBehaviour
{
    private void Awake()
    {
        // 1. Read. Before it is Loaded, a Setting holds its Default.
        float volume = SettingsActions.Get<MasterVolumeSetting>().CurrentValue;

        // 2. Write: applies, updates Rows, saves about a second later.
        SettingsActions.Set<MasterVolumeSetting>(0.5f);

        // 3. React to one Setting's changes.
        SettingsActions.Get<MasterVolumeSetting>().OnValueChanged += newValue => UnityEngine.Debug.Log(newValue);

        // 4. Run when the saved values are read (now, if already read).
        SettingsActions.WhenLoaded(() => UnityEngine.Debug.Log("Settings ready"));
    }

    public void ResetAudio()
    {
        // 5. Back to Defaults: one Category, or all with no argument.
        SettingsActions.ResetToDefaults(SettingCategory.Audio);
    }
}
