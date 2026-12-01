using AbstractPixel.GameManagement.Editor;
using UnityEditor;

namespace AbstractPixel.GameManagement.Documentation
{
    /// <summary>Sets the handler that GameManagementDocs.Open calls, so Game Management Editor code can open this window.</summary>
    [InitializeOnLoad]
    public static class GameManagementDocsRegistration
    {
        static GameManagementDocsRegistration()
        {
            GameManagementDocs.Handler = _topicId => GameManagementDocsWindow.OpenAt(_topicId);
        }
    }
}
