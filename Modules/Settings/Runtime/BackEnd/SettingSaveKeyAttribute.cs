using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Keeps players' saved values after a Setting class is renamed: put the old class name here.
    /// The value is read from the old name and saved under the new class name from then on.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
    public sealed class SettingSaveKeyAttribute : Attribute
    {
        public string OldSaveKey { get; }

        public SettingSaveKeyAttribute(string oldSaveKey)
        {
            OldSaveKey = oldSaveKey;
        }
    }
}
