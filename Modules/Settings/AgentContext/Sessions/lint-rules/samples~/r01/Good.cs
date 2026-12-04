using System;

namespace Samples
{
    [Serializable]
    public class AccessGood : ITicker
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

        // C# allows no access word on an explicit interface member.
        int ITicker.Count
        {
            get
            {
                return count;
            }
        }
    }
}
