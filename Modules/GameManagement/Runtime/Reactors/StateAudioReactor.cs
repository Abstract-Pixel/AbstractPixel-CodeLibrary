using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Plays an AudioSource while its state is active and stops it when the state leaves.</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/State Audio")]
    public class StateAudioReactor : MonoBehaviour
    {
        [SerializeField] private StateSO state;
        [SerializeField] private AudioSource source;
        [Tooltip("Start on enter (before the delay) instead of when the state's effects apply.")]
        [SerializeField] private bool playOnEnter;

        private StateWatch watch;

        private void Awake()
        {
            CreateWatch();
        }

        private void OnEnable()
        {
            // A script reload without a domain reload keeps the component but loses this plain C# object.
            if (watch == null)
            {
                CreateWatch();
            }
            watch.Bind();
        }

        private void OnDisable()
        {
            if (watch != null)
            {
                watch.Unbind();
            }
        }

        private void CreateWatch()
        {
            watch = new StateWatch(state, this);
            watch.Entered += HandleEntered;
            watch.Applied += HandleApplied;
            watch.Left += Stop;
        }

        private void HandleEntered()
        {
            if (playOnEnter)
            {
                Play();
            }
        }

        private void HandleApplied()
        {
            if (!playOnEnter)
            {
                Play();
            }
        }

        private void Play()
        {
            if (source != null && !source.isPlaying)
            {
                source.Play();
            }
        }

        private void Stop()
        {
            if (source != null)
            {
                source.Stop();
            }
        }
    }
}
