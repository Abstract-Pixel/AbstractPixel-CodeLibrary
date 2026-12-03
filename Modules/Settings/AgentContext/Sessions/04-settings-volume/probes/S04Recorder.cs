using System.Collections;
using System.IO;
using UnityEngine;

public static class S04Recorder
{
    // folder "" stops the recorder; otherwise starts writing small JPG frames every 0.1 s of real time.
    public static string Run(string folder)
    {
        GameObject existing = GameObject.Find("S04Recorder");
        if (existing != null) Object.Destroy(existing);
        if (string.IsNullOrEmpty(folder)) return "stopped";
        Directory.CreateDirectory(folder);
        GameObject host = new GameObject("S04Recorder");
        Object.DontDestroyOnLoad(host);
        host.AddComponent<S04RecorderBehaviour>().folder = folder;
        return "recording";
    }

    public static string Still(string path)
    {
        ScreenCapture.CaptureScreenshot(path);
        return path;
    }
}

public class S04RecorderBehaviour : MonoBehaviour
{
    public string folder;
    int index;

    IEnumerator Start()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();
            Texture2D full = ScreenCapture.CaptureScreenshotAsTexture();
            RenderTexture small = RenderTexture.GetTemporary(640, 400);
            Graphics.Blit(full, small);
            RenderTexture.active = small;
            Texture2D frame = new Texture2D(640, 400, TextureFormat.RGB24, false);
            frame.ReadPixels(new Rect(0, 0, 640, 400), 0, 0);
            RenderTexture.active = null;
            RenderTexture.ReleaseTemporary(small);
            File.WriteAllBytes(Path.Combine(folder, $"f{index++:0000}.jpg"), frame.EncodeToJPG(70));
            Destroy(full);
            Destroy(frame);
            yield return new WaitForSecondsRealtime(0.1f);
        }
    }
}
