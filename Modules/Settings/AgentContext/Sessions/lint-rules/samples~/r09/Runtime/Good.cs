using UnityEngine;

namespace Samples
{
    public class LogGood : MonoBehaviour
    {
        private void Start()
        {
            try
            {
                enabled = true;
            }
            catch (System.Exception exception)
            {
                enabled = false;
            }
        }
    }
}
