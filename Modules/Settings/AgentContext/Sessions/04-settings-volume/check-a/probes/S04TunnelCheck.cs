using AbstractPixel.Settings;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Checker probe (ticket 04): puts the car inside level 10's tunnel, then reads what the camera shows.
public static class S04TunnelCheck
{
    public static string Place()
    {
        Volume tunnel = null;
        foreach (Volume volume in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (volume.name == "TunnelVolume" && volume.priority < 10000f) tunnel = volume;
        }
        if (tunnel == null) return "no TunnelVolume";
        Collider area = tunnel.GetComponent<Collider>();
        CarController car = Object.FindAnyObjectByType<CarController>();
        Bounds bounds = area.bounds;
        Vector3 along = bounds.size.x > bounds.size.z ? Vector3.right : Vector3.forward;
        Vector3 spot = bounds.center;
        if (Physics.Raycast(bounds.center + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 40f, ~0, QueryTriggerInteraction.Ignore)) spot = hit.point + Vector3.up * 1.2f;
        Rigidbody body = car.GetComponent<Rigidbody>();
        Quaternion rotation = Quaternion.LookRotation(along, Vector3.up);
        car.transform.SetPositionAndRotation(spot, rotation);
        body.position = spot;
        body.rotation = rotation;
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        return $"tunnel bounds {bounds.center} size {bounds.size}; car at {spot}";
    }

    public static string Read(float brightness, string stillPath)
    {
        SettingsActions.Set<BrightnessSetting>(brightness);
        Camera camera = Camera.main;
        Volume tunnel = null;
        foreach (Volume volume in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (volume.name == "TunnelVolume" && volume.priority < 10000f) tunnel = volume;
        }
        Vector3 eye = camera.transform.position;
        bool inside = tunnel.GetComponent<Collider>().ClosestPoint(eye) == eye;
        VolumeStack stack = VolumeManager.instance.CreateStack();
        VolumeManager.instance.Update(stack, camera.transform, camera.GetUniversalAdditionalCameraData().volumeLayerMask);
        float shown = stack.GetComponent<ColorAdjustments>().postExposure.value;
        VolumeManager.instance.DestroyStack(stack);
        if (string.IsNullOrEmpty(stillPath) == false) ScreenCapture.CaptureScreenshot(stillPath);
        return $"brightness {brightness}: camera inside tunnel={inside} at {camera.transform.position}; camera shows exposure {shown:0.00}";
    }

    // Freezes the game once the camera is inside the tunnel's collider; returns "inside" or "outside".
    public static string FreezeWhenInside()
    {
        Camera camera = Camera.main;
        foreach (Volume volume in Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
        {
            if (volume.name != "TunnelVolume" || volume.priority >= 10000f) continue;
            Vector3 eye = camera.transform.position;
            Collider area = volume.GetComponent<Collider>();
            if (area.ClosestPoint(eye) == eye)
            {
                Time.timeScale = 0f;
                return "inside at " + eye + " collider " + area.GetType().Name;
            }
            return "outside, distance " + Vector3.Distance(area.ClosestPoint(eye), eye).ToString("0") + " collider " + area.GetType().Name;
        }
        return "no tunnel";
    }
}
