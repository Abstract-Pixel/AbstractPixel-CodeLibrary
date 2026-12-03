using UnityEngine;

namespace Samples
{
    public class FindGood : MonoBehaviour
    {
        [SerializeField]
        private Camera found;

        // FindFirstObjectByType is banned here, so the camera is set in the inspector.
        private void Start()
        {
            string note = "GameObject.Find is not used";
        }
    }
}
