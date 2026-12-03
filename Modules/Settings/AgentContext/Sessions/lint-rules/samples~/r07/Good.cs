using System.Collections.Generic;

namespace Samples
{
    internal static class ParamsGood
    {
        internal static int Add(Dictionary<int, string> map, int b, int c, int d)
        {
            return map.Count + b + c + d;
        }
    }
}
