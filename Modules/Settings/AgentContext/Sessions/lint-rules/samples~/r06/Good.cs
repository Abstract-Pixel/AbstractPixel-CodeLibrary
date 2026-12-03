namespace Samples
{
    internal static class DeepGood
    {
        internal static int Count(int[] values)
        {
            int total = 0;
            foreach (int value in values)
            {
                if (value > 0)
                {
                    for (int i = 0; i < value; i++)
                    {
                        total++;
                    }
                }
                else
                {
                    total--;
                }
            }
            return total;
        }
    }
}
