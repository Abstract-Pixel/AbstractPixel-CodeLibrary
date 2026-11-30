using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Documentation
{
    /// <summary>
    /// The "locate" directive for the scene documentation: the engine draws the toolbar, this says what the buttons do.
    /// Every click marks the docs as the one opening scenes, so the sample follower does not react to it.
    /// </summary>
    public static class SceneDocsLocate
    {
        public static VisualElement Render(string _scenePath, string _objectPath, string _component)
        {
            return DocsLocate.Render(
                _scenePath,
                _objectPath,
                _component,
                () => SceneDocsActions.SelectAsset(_scenePath, true),
                () => RunFromDocs(() => SceneDocsActions.SelectInScene(_scenePath, _objectPath)),
                RunFromDocs);
        }

        private static void RunFromDocs(System.Action _action)
        {
            SceneDocsSampleFollower.IsDocsOpeningScenes = true;
            try
            {
                _action();
            }
            finally
            {
                SceneDocsSampleFollower.IsDocsOpeningScenes = false;
            }
        }
    }
}
