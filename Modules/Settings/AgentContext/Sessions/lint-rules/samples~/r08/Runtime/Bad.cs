using UnityEngine;

namespace Samples
{
    public class FindBad : MonoBehaviour
    {
        private void Start()
        {
            Camera found = FindFirstObjectByType<Camera>();
            GameObject player = GameObject.Find("Player");
        }
    }
}
