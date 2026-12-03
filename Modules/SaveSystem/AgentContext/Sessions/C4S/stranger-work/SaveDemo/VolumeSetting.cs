using AbstractPixel.SaveSystem;
using UnityEngine;

namespace RollABall
{
    /// <summary>Master volume. Saved in the Settings file, which every game profile shares.</summary>
    public class VolumeSetting : MonoBehaviour, ISaveIn<SaveFiles.Settings>, IOnRestored
    {
        [Save] private float volume = 0.8f;

        public float Volume => volume;

        public void SetVolume(float newVolume)
        {
            volume = Mathf.Clamp01(newVolume);
            ApplyVolume();
        }

        public void OnRestored()
        {
            ApplyVolume();
        }

        private void ApplyVolume()
        {
            AudioListener.volume = volume;
        }
    }
}
