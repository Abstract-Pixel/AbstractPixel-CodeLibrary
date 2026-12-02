using AbstractPixel.SaveSystem.Editor;
using UnityEditor;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>Sets the handler that SaveSystemDocs.Open calls, so save system Editor code can open this window.</summary>
    [InitializeOnLoad]
    public static class SaveSystemDocsRegistration
    {
        static SaveSystemDocsRegistration()
        {
            SaveSystemDocs.Handler = _topicId => SaveSystemDocsWindow.OpenAt(_topicId);
        }
    }
}
