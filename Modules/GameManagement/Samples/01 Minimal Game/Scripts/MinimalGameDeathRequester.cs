using UnityEngine;

namespace AbstractPixel.GameManagement.Samples
{
    /// <summary>Sample 01: asks for the state picked in the inspector (for example Game Over) when the health reaches zero.</summary>
    public class MinimalGameDeathRequester : StateRequesterBase
    {
        [SerializeField] private MinimalGameHealth health;

        private void OnEnable()
        {
            health.Died += Fire;
        }

        private void OnDisable()
        {
            health.Died -= Fire;
        }
    }
}
