using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Builds the input source the settings ask for. A custom source is given in code to <see cref="GameStateDriver.UseInputSource"/>.</summary>
    public static class InputSourceFactory
    {
        /// <summary>The project's input asset for states set to Project default: the project-wide actions or the chosen asset. Null for None.</summary>
        public static UnityEngine.InputSystem.InputActionAsset ProjectAssetOf(GameManagementSettings _settings)
        {
            if (_settings == null)
            {
                return null;
            }
            switch (_settings.InputSource)
            {
                case InputSourceKind.ProjectWideActions:
                    return UnityEngine.InputSystem.InputSystem.actions;
                case InputSourceKind.ChosenAsset:
                    return _settings.InputActions;
                default:
                    return null;
            }
        }

        /// <summary>Builds the input source the settings ask for. It returns null for None.</summary>
        public static IInputSource FromSettings(GameManagementSettings _settings)
        {
            if (_settings == null)
            {
                return null;
            }
            switch (_settings.InputSource)
            {
                case InputSourceKind.ProjectWideActions:
                    return InputActionAssetSource.ProjectWide();
                case InputSourceKind.ChosenAsset:
                    if (_settings.InputActions == null)
                    {
                        Debug.LogWarning($"[Game management] '{_settings.name}' uses a chosen input asset, but none is assigned. Assign one in its Input Actions field, or set the input source to None.");
                        return null;
                    }
                    return new InputActionAssetSource(_settings.InputActions);
                default:
                    return null;
            }
        }
    }
}
