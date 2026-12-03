namespace AbstractPixel.Settings
{
    /// <summary>Lets the Settings Manager tell a Setting its Category, without game code being able to change it.</summary>
    internal interface ICategoryAssignable
    {
        void AssignCategory(SettingCategory category);
    }
}
