using AbstractPixel.SaveSystem;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RollABall
{
    /// <summary>Temporary test panel: two game profiles, a Save button and a volume slider.</summary>
    [RequireComponent(typeof(GameProgress))]
    [RequireComponent(typeof(VolumeSetting))]
    public class DemoSavePanel : MonoBehaviour
    {
        private GameProgress progress;
        private VolumeSetting volumeSetting;

        private void Awake()
        {
            progress = GetComponent<GameProgress>();
            volumeSetting = GetComponent<VolumeSetting>();
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10, 10, 260, 400));
            GUILayout.Label("Score " + progress.Score + "   Level " + progress.Level);
            GUILayout.Label("Game profiles");
            DrawProfileButton(1);
            DrawProfileButton(2);
            if (GUILayout.Button("Save"))
            {
                SaveActions.SaveAll();
            }
            GUILayout.Label("Volume " + Mathf.RoundToInt(volumeSetting.Volume * 100f) + "%");
            float newVolume = GUILayout.HorizontalSlider(volumeSetting.Volume, 0f, 1f);
            if (newVolume != volumeSetting.Volume)
            {
                volumeSetting.SetVolume(newVolume);
            }
            GUILayout.EndArea();
        }

        private void DrawProfileButton(int profileNumber)
        {
            GameProfile profile = SaveActions.GameProfiles.Get(profileNumber);
            if (profile == null)
            {
                if (GUILayout.Button("New profile " + profileNumber))
                {
                    SaveActions.GameProfiles.CreateNew().Open();
                    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                }
                return;
            }
            if (GUILayout.Button("Open profile " + profileNumber + " (" + profile.DisplayName + ")"))
            {
                profile.Open();
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}
