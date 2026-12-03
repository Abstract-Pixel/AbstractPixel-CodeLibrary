using System.Text;
using AbstractPixel.Settings;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public static class S04VolumeProbe
{
    // args: brightness, motion blur (0..1, or -1 to leave), still path ("" for none)
    public static string Run(float brightness, float motionBlur, int antiAliasing, string stillPath)
    {
        Time.timeScale = 0f;
        SettingsActions.Set<BrightnessSetting>(brightness);
        if (antiAliasing >= 0) SettingsActions.Set<SoftwareAntiAliasingSetting>(antiAliasing);
        if (motionBlur >= 0f)
        {
            SettingsActions.Set<MotionBlurSetting>(motionBlur);
        }
        StringBuilder report = new StringBuilder();
        foreach (Volume volume in Resources.FindObjectsOfTypeAll<Volume>())
        {
            if (volume.gameObject.scene.IsValid() == false && volume.name != "Settings Volume") continue;
            float exposure = float.NaN;
            bool has = volume.sharedProfile != null && volume.sharedProfile.TryGet(out ColorAdjustments ca) && ca.postExposure.overrideState && (exposure = ca.postExposure.value) == exposure;
            string blur = "";
            if (volume.sharedProfile != null && volume.sharedProfile.TryGet(out MotionBlur mb)) blur = $" blur active={mb.active} int={(mb.intensity.overrideState ? mb.intensity.value.ToString("0.00") : "-")}";
            report.AppendLine($"{volume.name} global={volume.isGlobal} enabled={volume.isActiveAndEnabled} prio={volume.priority} w={volume.weight} exp={(has ? exposure.ToString("0.00") : "-")}{blur}");
            if (!volume.isGlobal && volume.isActiveAndEnabled && volume.TryGetComponent(out Collider col))
            {
                VolumeStack stack = VolumeManager.instance.CreateStack();
                GameObject probe = new GameObject("probe");
                probe.transform.position = col.bounds.center;
                VolumeManager.instance.Update(stack, probe.transform, ~0);
                report.AppendLine($"   inside it the camera would show exposure {stack.GetComponent<ColorAdjustments>().postExposure.value:0.00}");
                Object.Destroy(probe);
                VolumeManager.instance.DestroyStack(stack);
            }
        }
        VolumeStack main = VolumeManager.instance.stack;
        report.AppendLine($"MAIN STACK exposure {main.GetComponent<ColorAdjustments>().postExposure.value:0.00} blur {main.GetComponent<MotionBlur>().intensity.value:0.00} active={main.GetComponent<MotionBlur>().IsActive()}");
        foreach (Camera cam in Camera.allCameras)
        {
            if (cam.TryGetComponent(out UniversalAdditionalCameraData data)) report.AppendLine($"camera {cam.name} AA={data.antialiasing}");
        }
        if (!string.IsNullOrEmpty(stillPath)) ScreenCapture.CaptureScreenshot(stillPath);
        return report.ToString();
    }
}
