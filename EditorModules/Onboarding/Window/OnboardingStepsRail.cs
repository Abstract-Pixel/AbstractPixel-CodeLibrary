using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Onboarding
{
    /// <summary>
    /// The panel on the left of an onboarding window: every step with a tick once it is finished (or was finished in an earlier
    /// run), the current step in bold, and under them a live preview of what the current step changes. It is darker than the
    /// page, like the side panels of the docs window.
    /// </summary>
    internal sealed class OnboardingStepsRail : VisualElement
    {
        private const float DefaultWidth = 168;
        private const float LowestWidth = 140;
        private const float HighestWidth = 420;
        private const string WidthKey = "AbstractPixel.Onboarding.RailWidth";

        private readonly ScrollView scroll;
        private VisualElement chainHost;
        private static readonly Color PanelColor = new Color(0f, 0f, 0f, 0.22f);
        private static readonly Color TickColor = new Color(0.30f, 0.75f, 0.40f);
        private static readonly Color MutedText = new Color(0.82f, 0.82f, 0.82f, 0.62f);

        /// <summary>The box the page fills with its preview.</summary>
        internal VisualElement PreviewHost { get; private set; }

        internal OnboardingStepsRail(OnboardingSteps _steps, Color? _accent)
        {
            name = "stepsRail";
            style.flexShrink = 0;
            style.backgroundColor = PanelColor;
            style.paddingTop = 12;
            style.paddingBottom = 10;
            style.paddingLeft = 10;
            style.paddingRight = 10;

            scroll = new ScrollView(ScrollViewMode.Vertical);
            scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            Add(scroll);
            SetWidth(UnityEditor.EditorPrefs.GetFloat(WidthKey, DefaultWidth));

            Label heading = new Label("STEPS");
            heading.style.fontSize = 10;
            heading.style.color = MutedText;
            heading.style.marginBottom = 6;
            scroll.Add(heading);

            int number = 1;
            foreach (OnboardingPage page in _steps.All)
            {
                scroll.Add(StepRow(page, number, _steps, _accent));
                number++;
            }

            Label previewHeading = new Label("WHAT THIS STEP CHANGES");
            previewHeading.style.fontSize = 10;
            previewHeading.style.color = MutedText;
            previewHeading.style.marginTop = 16;
            previewHeading.style.marginBottom = 4;
            previewHeading.style.whiteSpace = WhiteSpace.Normal;
            scroll.Add(previewHeading);

            PreviewHost = new VisualElement();
            PreviewHost.name = "stepsPreview";
            scroll.Add(PreviewHost);
        }

        /// <summary>
        /// Shows the chained setups above the steps: a numbered marker per setup, a tick when it is done, joined by a line.
        /// Calling it again replaces what an earlier call showed, so a setup finished in the meantime gets its tick.
        /// </summary>
        internal void ShowChain(System.Collections.Generic.List<OnboardingChainLink> _links, Color? _accent)
        {
            if (chainHost == null)
            {
                chainHost = new VisualElement();
                chainHost.name = "stepsChain";
                scroll.Insert(0, chainHost);
            }
            chainHost.Clear();
            Label heading = new Label("SETUPS");
            heading.style.fontSize = 10;
            heading.style.color = MutedText;
            heading.style.marginBottom = 6;
            chainHost.Add(heading);
            for (int index = 0; index < _links.Count; index++)
            {
                OnboardingChainLink link = _links[index];
                VisualElement row = StepRow(link.Name, index + 1, link.IsDone, false, _accent);
                row.style.marginBottom = 0;
                chainHost.Add(row);
                if (index < _links.Count - 1)
                {
                    VisualElement joint = new VisualElement();
                    joint.name = "chainLine";
                    joint.style.width = 2;
                    joint.style.height = 8;
                    joint.style.marginLeft = 8;
                    joint.style.backgroundColor = link.IsDone ? TickColor : new Color(1f, 1f, 1f, 0.25f);
                    chainHost.Add(joint);
                }
            }
            VisualElement gap = new VisualElement();
            gap.style.height = 12;
            chainHost.Add(gap);
        }

        /// <summary>Sets the panel's width within its limits and remembers it for every setup window.</summary>
        internal void SetWidth(float _width)
        {
            float width = Mathf.Clamp(_width, LowestWidth, HighestWidth);
            style.width = width;
            // Without a fixed width the labels inside a scroll view never wrap and long text is cut off.
            scroll.contentContainer.style.width = width - 20;
            UnityEditor.EditorPrefs.SetFloat(WidthKey, width);
        }

        /// <summary>A thin bar on the panel's right edge: dragging it resizes the panel.</summary>
        internal VisualElement CreateResizeHandle()
        {
            VisualElement handle = new VisualElement();
            handle.name = "stepsRailResize";
            handle.style.width = 2;
            handle.style.flexShrink = 0;
            handle.style.backgroundColor = new Color(1f, 1f, 1f, 0.06f);
            handle.tooltip = "Drag to resize the steps list.";
            bool dragging = false;
            handle.RegisterCallback<PointerEnterEvent>(_enter => handle.style.backgroundColor = new Color(1f, 1f, 1f, 0.28f));
            handle.RegisterCallback<PointerLeaveEvent>(_leave =>
            {
                if (!dragging)
                {
                    handle.style.backgroundColor = new Color(1f, 1f, 1f, 0.06f);
                }
            });
            handle.RegisterCallback<PointerDownEvent>(_down =>
            {
                dragging = true;
                handle.style.backgroundColor = Color.white;
                handle.CapturePointer(_down.pointerId);
            });
            handle.RegisterCallback<PointerMoveEvent>(_move =>
            {
                if (dragging)
                {
                    SetWidth(resolvedStyle.width + _move.deltaPosition.x);
                }
            });
            handle.RegisterCallback<PointerUpEvent>(_up =>
            {
                dragging = false;
                handle.style.backgroundColor = new Color(1f, 1f, 1f, 0.06f);
                handle.ReleasePointer(_up.pointerId);
            });
            return handle;
        }

        private static VisualElement StepRow(OnboardingPage _page, int _number, OnboardingSteps _steps, Color? _accent)
        {
            return StepRow(_page.Title, _number, _steps.IsTicked(_page), _steps.Current == _page, _accent);
        }

        private static VisualElement StepRow(string _title, int _number, bool isTicked, bool isCurrent, Color? _accent)
        {

            VisualElement row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.FlexStart;
            row.style.marginBottom = 5;

            Label marker = new Label(isTicked ? "\u2713" : _number.ToString());
            marker.style.width = 18;
            marker.style.height = 18;
            marker.style.flexShrink = 0;
            marker.style.marginRight = 6;
            marker.style.fontSize = 10;
            marker.style.unityFontStyleAndWeight = FontStyle.Bold;
            marker.style.unityTextAlign = TextAnchor.MiddleCenter;
            marker.style.borderTopLeftRadius = 9;
            marker.style.borderTopRightRadius = 9;
            marker.style.borderBottomLeftRadius = 9;
            marker.style.borderBottomRightRadius = 9;
            marker.style.backgroundColor = isTicked ? TickColor : new Color(1f, 1f, 1f, 0.10f);
            marker.style.color = isTicked ? Color.black : MutedText;
            if (isCurrent && !isTicked && _accent.HasValue)
            {
                marker.style.backgroundColor = _accent.Value;
                marker.style.color = Color.white;
            }
            row.Add(marker);

            Label title = new Label(_title);
            title.style.flexGrow = 1;
            title.style.flexShrink = 1;
            title.style.minWidth = 0;
            title.style.whiteSpace = WhiteSpace.Normal;
            title.style.unityFontStyleAndWeight = isCurrent ? FontStyle.Bold : FontStyle.Normal;
            title.style.color = isCurrent || isTicked ? Color.white : MutedText;
            row.Add(title);
            return row;
        }
    }
}
