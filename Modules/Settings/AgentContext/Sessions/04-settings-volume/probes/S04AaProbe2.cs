using AbstractPixel.Settings;
using UnityEngine;
using UnityEngine.Rendering.Universal;
public static class S04AaProbe2
{
    public static string Run(int hardware, int software)
    {
        SettingsActions.Set<HardwareAntiAliasingSetting>(hardware);
        SettingsActions.Set<SoftwareAntiAliasingSetting>(software);
        string cams = "";
        foreach (Camera cam in Camera.allCameras)
        {
            if (cam.TryGetComponent(out UniversalAdditionalCameraData data)) cams += $" {cam.name}:{data.antialiasing}";
        }
        return $"sw avail={SettingsActions.Get<SoftwareAntiAliasingSetting>().IsAvailable} cameras:{cams}";
    }
}
