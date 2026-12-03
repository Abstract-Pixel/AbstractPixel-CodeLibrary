using System;

namespace Samples
{
    [Serializable]
    public class AccessGood
    {
        [UnityEngine.SerializeField]
        private int count;

        static AccessGood()
        {
        }

        public void Tick()
        {
            count++;
        }
    }
}
