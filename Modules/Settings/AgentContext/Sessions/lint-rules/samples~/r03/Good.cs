using System;
using UnityEngine;

namespace Samples
{
    [Serializable]
    public class PlainDataGood : IComparable
    {
        public int Value;

        public int CompareTo(object other)
        {
            return 0;
        }
    }
}
