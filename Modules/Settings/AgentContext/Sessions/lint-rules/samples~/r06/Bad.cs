namespace Samples
{
    internal static class DeepBad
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
                        if (i % 2 == 0)
                        {
                            total++;
                        }
                    }
                }
            }
            return total;
        }
    }
}
