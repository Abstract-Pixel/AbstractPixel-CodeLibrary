using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.GameManagement
{
    /// <summary>Requests its state when the scene starts, for example Play in a level or MainMenu in the menu scene.</summary>
    /// <remarks>
    /// - Off by default, it asks once. On, it asks again at every scene change: use it on a component that stays across scenes (a boot prefab), so every level starts in its state.
    /// - A request refused only because a higher state is still active (Start over Play while the scene loads) waits and runs when that state leaves.
    /// </remarks>
    [AddComponentMenu("Abstract Pixel/Game Management/Scene Start Requester")]
    public class SceneStartRequester : StateRequesterBase
    {
        [Tooltip("Off: ask once, when this scene starts. On: ask again at every scene change. Use it on an object that stays across scenes, such as a boot prefab.")]
        [SerializeField] private bool fireOnEverySceneChange;

        /// <summary>Off: asks once when the scene starts. On: asks again after every scene change.</summary>
        public bool FireOnEverySceneChange
        {
            get { return fireOnEverySceneChange; }
            set { fireOnEverySceneChange = value; }
        }

        private void OnEnable()
        {
            SceneManager.activeSceneChanged += HandleActiveSceneChanged;
        }

        private void OnDisable()
        {
            SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
        }

        private void Start()
        {
            FireAtStart();
        }

        internal void FireAtStart()
        {
            Fire();
        }

        internal void FireOnSceneChange()
        {
            if (fireOnEverySceneChange)
            {
                Fire();
            }
        }

        private void HandleActiveSceneChanged(Scene _previous, Scene _next)
        {
            if (fireOnEverySceneChange)
            {
                StartCoroutine(FireAfterTheMachineLeftItsStates());
            }
        }

        // The driver's scene-change leave and this handler run in an order Unity does not promise. Asking at once could find the state
        // still active (nothing to do), and the leave that follows would then drop it. One frame later the leave has surely run.
        private IEnumerator FireAfterTheMachineLeftItsStates()
        {
            yield return null;
            FireOnSceneChange();
        }
    }
}
