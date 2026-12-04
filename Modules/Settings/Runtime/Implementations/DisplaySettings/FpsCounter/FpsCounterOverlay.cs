using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbstractPixel.Settings
{
    /// <summary>
    /// The FPS counter's own overlay canvas, made in code and kept across scenes. Drawn above every game canvas.
    /// </summary>
    [AddComponentMenu("")]
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    internal sealed class FpsCounterOverlay : MonoBehaviour
    {
        private const int DRAW_ABOVE_EVERYTHING = 32760;
        private const float EDGE_MARGIN = 16f;

        private static FpsCounterOverlay current;

        private readonly FrameRateCounter counter = new FrameRateCounter();
        private readonly char[] textBuffer = new char[FpsCounterText.BUFFER_LENGTH];
        private TextMeshProUGUI label;
        private bool withFrameTime;

        internal static void Show(FpsCounterMode mode, TextAnchor corner, float textSize)
        {
            if (mode == FpsCounterMode.Off)
            {
                Remove();
                return;
            }
            if (current == null)
            {
                current = Create();
            }
            current.withFrameTime = mode == FpsCounterMode.FramesAndFrameTime;
            current.PlaceIn(corner, textSize);
        }

        internal static void Remove()
        {
            if (current != null)
            {
                DestroyImmediate(current.gameObject);
                current = null;
            }
        }

        // Domain reload off: a counter from the last Play must not be remembered in the next one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ForgetLastPlay()
        {
            current = null;
        }

        private static FpsCounterOverlay Create()
        {
            GameObject overlayObject = new GameObject("FPS Counter", typeof(Canvas), typeof(CanvasScaler), typeof(IgnoreUIScale));
            overlayObject.hideFlags = HideFlags.HideAndDontSave;
            DontDestroyOnLoad(overlayObject);

            Canvas canvas = overlayObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = DRAW_ABOVE_EVERYTHING;

            CanvasScaler scaler = overlayObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 1f;

            FpsCounterOverlay overlay = overlayObject.AddComponent<FpsCounterOverlay>();
            overlay.label = CreateLabel(overlayObject.transform);
            return overlay;
        }

        private static TextMeshProUGUI CreateLabel(Transform canvas)
        {
            GameObject labelObject = new GameObject("Counter Text", typeof(RectTransform));
            labelObject.transform.SetParent(canvas, false);
            TextMeshProUGUI label = labelObject.AddComponent<TextMeshProUGUI>();
            label.raycastTarget = false;
            label.color = Color.white;
            label.outlineWidth = 0.2f;
            label.outlineColor = Color.black;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.SetText("");
            return label;
        }

        private void PlaceIn(TextAnchor corner, float textSize)
        {
            Vector2 cornerPoint = CornerPoint(corner);
            RectTransform rect = label.rectTransform;
            rect.anchorMin = cornerPoint;
            rect.anchorMax = cornerPoint;
            rect.pivot = cornerPoint;
            rect.sizeDelta = new Vector2(600f, textSize * 1.5f);
            rect.anchoredPosition = new Vector2(cornerPoint.x < 0.5f ? EDGE_MARGIN : -EDGE_MARGIN, cornerPoint.y < 0.5f ? EDGE_MARGIN : -EDGE_MARGIN);
            label.fontSize = textSize;
            label.alignment = cornerPoint.x < 0.5f ? TextAlignmentOptions.Left : TextAlignmentOptions.Right;
        }

        private static Vector2 CornerPoint(TextAnchor corner)
        {
            switch (corner)
            {
                case TextAnchor.UpperLeft:
                    return new Vector2(0f, 1f);
                case TextAnchor.LowerLeft:
                    return new Vector2(0f, 0f);
                case TextAnchor.LowerRight:
                    return new Vector2(1f, 0f);
                default:
                    return new Vector2(1f, 1f);
            }
        }

        private void Update()
        {
            if (counter.AddFrame(Time.unscaledDeltaTime) == false)
            {
                return;
            }
            int length = FpsCounterText.Write(textBuffer, counter.FramesPerSecond, counter.FrameMilliseconds, withFrameTime);
            label.SetCharArray(textBuffer, 0, length);
        }
    }
}
