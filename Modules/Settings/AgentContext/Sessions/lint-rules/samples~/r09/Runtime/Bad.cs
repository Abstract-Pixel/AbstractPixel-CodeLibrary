using UnityEngine;

namespace Samples
{
    public class LogBad : MonoBehaviour
    {
        private void Start()
        {
            try
            {
                Debug.Log("started");
            }
            catch (System.Exception)
            {
            }
        }
    }
}
