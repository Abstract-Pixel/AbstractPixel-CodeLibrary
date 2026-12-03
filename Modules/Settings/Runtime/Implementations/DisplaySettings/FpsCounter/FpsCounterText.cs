namespace AbstractPixel.Settings
{
    /// <summary>Writes "60 FPS" or "60 FPS  16.7 ms" into a reused buffer, so the counter allocates nothing.</summary>
    internal static class FpsCounterText
    {
        internal const int BUFFER_LENGTH = 32;

        internal static int Write(char[] buffer, float framesPerSecond, float frameMilliseconds, bool withFrameTime)
        {
            int length = WriteWhole(buffer, 0, (int)(framesPerSecond + 0.5f));
            length = WriteWord(buffer, length, " FPS");
            if (withFrameTime == false)
            {
                return length;
            }

            int tenths = (int)(frameMilliseconds * 10f + 0.5f);
            length = WriteWord(buffer, length, "  ");
            length = WriteWhole(buffer, length, tenths / 10);
            buffer[length++] = '.';
            buffer[length++] = (char)('0' + tenths % 10);
            return WriteWord(buffer, length, " ms");
        }

        private static int WriteWhole(char[] buffer, int start, int number)
        {
            int digits = 1;
            for (int rest = number / 10; rest > 0; rest /= 10)
            {
                digits++;
            }
            for (int i = digits - 1; i >= 0; i--)
            {
                buffer[start + i] = (char)('0' + number % 10);
                number /= 10;
            }
            return start + digits;
        }

        private static int WriteWord(char[] buffer, int start, string word)
        {
            word.CopyTo(0, buffer, start, word.Length);
            return start + word.Length;
        }
    }
}
