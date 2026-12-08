using System;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// Puts a Setting under a small subheading in its tab (for example "Anti-aliasing" in the Graphics tab). Fill Rows adds
    /// the subheading above the first Row that names it. Turn subheadings off with Show Subheadings on the Settings Registry.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class SettingSubheadingAttribute : Attribute
    {
        public string Text { get; }

        public SettingSubheadingAttribute(string text)
        {
            Text = text;
        }
    }
}
