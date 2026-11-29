using UnityEngine;

namespace AbstractPixel.GameManagement
{
    /// <summary>Shows or hides a HUD object as the states' HUD effect asks (<see cref="GameHud"/>).</summary>
    [AddComponentMenu("Abstract Pixel/Game Management/HUD Toggle")]
    public class HudToggleReactor : MonoBehaviour
    {
        [SerializeField] private GameObject hud;

        private void Awake()
        {
            if (hud == gameObject)
            {
                Debug.LogWarning($"[Game management] The HUD Toggle on '{name}' uses its own object as the HUD, so hiding the HUD would switch the toggle itself off for good. Put the HUD on a child object and assign that child. The HUD toggle does nothing until you do.", this);
            }
        }

        private void OnEnable()
        {
            GameHud.VisibilityChanged += Apply;
            Apply(GameHud.IsVisible);
        }

        private void OnDisable()
        {
            GameHud.VisibilityChanged -= Apply;
        }

        private void Apply(bool _isVisible)
        {
            if (hud != null && hud != gameObject)
            {
                hud.SetActive(_isVisible);
            }
        }
    }
}
