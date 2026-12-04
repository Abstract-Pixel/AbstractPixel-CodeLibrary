using System;
using System.Globalization;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One range control: a box for the lowest value, a bar, and a box for the highest value. The Default is a marker
    /// on the bar, labelled "Default 70"; dragging it sets the Default and it never leaves the range.
    /// The rules live in <see cref="RangeWithDefault"/>; this element only draws them and reports changes.
    /// </summary>
    internal class RangeWithDefaultField : VisualElement
    {
        /// <summary>Every change, also each step of a drag.</summary>
        public event Action<RangeWithDefault> Changed;

        /// <summary>A drag ended or a box was confirmed: a good moment to refresh the rest of the page.</summary>
        public event Action ChangeFinished;

        private readonly FloatField lowestBox = new FloatField();
        private readonly FloatField highestBox = new FloatField();
        private readonly VisualElement bar = new VisualElement();
        private readonly VisualElement marker = new VisualElement();
        private readonly Label markerLabel = new Label();
        private readonly Label movedHint = new Label();
        private RangeWithDefault range;
        private bool isDragging;

        /// <summary>Turns a stored Default into the words the marker shows. Null shows the stored number.</summary>
        public Func<float, string> DefaultText { get; set; }

        public RangeWithDefault Range
        {
            get
            {
                return range;
            }
        }

        public RangeWithDefaultField(RangeWithDefault startRange)
        {
            range = startRange;
            AddToClassList("settings-range-field");
            VisualElement line = new VisualElement();
            line.AddToClassList("settings-range");
            line.Add(NumberBox(lowestBox, "Lowest value the player can pick.", range.Lowest, SetLowest));
            line.Add(Bar());
            line.Add(NumberBox(highestBox, "Highest value the player can pick.", range.Highest, SetHighest));
            Add(line);
            movedHint.AddToClassList("gm-hint");
            Add(movedHint);
            ShowRange();
        }

        private FloatField NumberBox(FloatField box, string tooltipText, float startValue, Action<float> setValue)
        {
            box.AddToClassList("settings-range-box");
            box.tooltip = tooltipText;
            box.isDelayed = true;
            box.formatString = range.IsWholeNumbers ? "0" : "0.###";
            box.SetValueWithoutNotify(startValue);
            box.RegisterValueChangedCallback(_change =>
            {
                setValue(_change.newValue);
                ChangeFinished?.Invoke();
            });
            return box;
        }

        private VisualElement Bar()
        {
            bar.AddToClassList("settings-range-bar");
            bar.tooltip = "Drag the violet marker to set the Default. It stays between the lowest and highest values.";
            VisualElement track = new VisualElement();
            track.AddToClassList("settings-range-track");
            track.pickingMode = PickingMode.Ignore;
            bar.Add(track);
            marker.AddToClassList("settings-range-marker");
            marker.pickingMode = PickingMode.Ignore;
            bar.Add(marker);
            markerLabel.AddToClassList("settings-range-label");
            markerLabel.pickingMode = PickingMode.Ignore;
            bar.Add(markerLabel);
            bar.RegisterCallback<PointerDownEvent>(StartDrag);
            bar.RegisterCallback<PointerMoveEvent>(Drag);
            bar.RegisterCallback<PointerUpEvent>(EndDrag);
            bar.RegisterCallback<PointerCaptureOutEvent>(_lost => FinishDrag());
            bar.RegisterCallback<GeometryChangedEvent>(_resized => ShowRange());
            return bar;
        }

        private void StartDrag(PointerDownEvent pointerDown)
        {
            if (pointerDown.button != 0)
            {
                return;
            }
            isDragging = true;
            bar.CapturePointer(pointerDown.pointerId);
            SetDefaultAt(pointerDown.localPosition.x);
            pointerDown.StopPropagation();
        }

        private void Drag(PointerMoveEvent pointerMove)
        {
            if (!isDragging || !bar.HasPointerCapture(pointerMove.pointerId))
            {
                return;
            }
            SetDefaultAt(pointerMove.localPosition.x);
        }

        private void EndDrag(PointerUpEvent pointerUp)
        {
            if (bar.HasPointerCapture(pointerUp.pointerId))
            {
                bar.ReleasePointer(pointerUp.pointerId);
            }
            FinishDrag();
        }

        private void FinishDrag()
        {
            if (!isDragging)
            {
                return;
            }
            isDragging = false;
            ChangeFinished?.Invoke();
        }

        private void SetDefaultAt(float barX)
        {
            float width = bar.resolvedStyle.width;
            float share = width > 0f ? barX / width : 0f;
            Apply(range.DefaultAtShare(share));
        }

        private void SetLowest(float lowest)
        {
            Apply(range.WithLowest(lowest));
        }

        private void SetHighest(float highest)
        {
            Apply(range.WithHighest(highest));
        }

        private void Apply(RangeWithDefault changed)
        {
            range = changed;
            ShowRange();
            Changed?.Invoke(range);
        }

        private void ShowRange()
        {
            lowestBox.SetValueWithoutNotify(range.Lowest);
            highestBox.SetValueWithoutNotify(range.Highest);
            Length place = Length.Percent(range.DefaultShare * 100f);
            marker.style.left = place;
            markerLabel.style.left = place;
            markerLabel.text = "Default " + DefaultWords(range.Default);
            bool isMoved = range.DefaultWasMoved;
            movedHint.text = isMoved ? "The Default moved to " + DefaultWords(range.Default) + " to stay inside the range." : "";
            movedHint.style.display = isMoved ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ShowDefaultAgain()
        {
            ShowRange();
        }

        private string DefaultWords(float value)
        {
            return DefaultText != null ? DefaultText(value) : NumberText(value);
        }

        private string NumberText(float value)
        {
            string format = range.IsWholeNumbers ? "0" : "0.###";
            return value.ToString(format, CultureInfo.InvariantCulture);
        }
    }
}
