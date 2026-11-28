using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Finds what a journal row's State and Requester links select, and says why when they cannot.</summary>
    internal static class NavigationTargets
    {
        public static NavigationTarget ForState(TransitionRecord _record)
        {
            if (_record.State == null)
            {
                return NavigationTarget.Cannot("This record has no state: the request named none, or its asset was deleted.");
            }
            return NavigationTarget.To(_record.State);
        }

        public static NavigationTarget ForRequester(TransitionRecord _record)
        {
            string name = _record.Requester;
            if (string.IsNullOrEmpty(name) && !_record.HadRequesterObject)
            {
                return NavigationTarget.Cannot("No requester was recorded for this request.");
            }
            if (!_record.HadRequesterObject)
            {
                return NavigationTarget.Cannot($"'{name}' is not an object in a scene (it is a plain name), so there is nothing to select.");
            }

            Object requester = _record.RequesterObject;
            if (requester == null)
            {
                return NavigationTarget.Cannot($"'{name}' was destroyed after it asked, so it cannot be selected.");
            }
            if (!IsInLoadedScene(requester))
            {
                return NavigationTarget.Cannot($"'{name}' is in a scene that is no longer loaded, so it cannot be selected.");
            }
            return NavigationTarget.To(requester);
        }

        /// <summary>True for an asset, or for a scene object whose scene is loaded.</summary>
        public static bool IsInLoadedScene(Object _object)
        {
            if (_object == null)
            {
                return false;
            }
            if (EditorUtility.IsPersistent(_object))
            {
                return true;
            }

            Component component = _object as Component;
            GameObject gameObject = component != null ? component.gameObject : _object as GameObject;
            if (gameObject == null)
            {
                return true;
            }
            Scene scene = gameObject.scene;
            return scene.IsValid() && scene.isLoaded;
        }
    }
}
