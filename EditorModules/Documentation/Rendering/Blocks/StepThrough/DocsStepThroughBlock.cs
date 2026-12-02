using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// An animated step-through: chips stand on a small stage and slide, fade, fill and dim from step to step, with Back
    /// and Next under it. Moves are USS transitions on <c>left</c> and <c>top</c>, so Back replays them in reverse. The
    /// module gives only the steps; <see cref="DocsStepThroughLayout"/> can prove they never overlap.
    /// </summary>
    public static class DocsStepThroughBlock
    {
        public const string BackButtonClass = "docs-stage-back";
        public const string NextButtonClass = "docs-stage-next";
        public const string ChipClass = "docs-stage-chip";

        public static VisualElement Create(IReadOnlyList<DocsStepThroughStep> _steps, IReadOnlyList<DocsStageZone> _zones = null)
        {
            VisualElement block = new VisualElement();
            block.AddToClassList("docs-stage-block");

            Vector2 size = DocsStepThroughLayout.StageSize(_steps, _zones);
            VisualElement stage = new VisualElement();
            stage.AddToClassList("docs-stage");
            int columns = Mathf.RoundToInt(size.x / DocsStepThroughLayout.CellWidth);
            stage.style.height = size.y;
            block.Add(stage);
            if (_zones != null)
            {
                foreach (DocsStageZone zone in _zones)
                {
                    stage.Add(CreateZone(zone, columns));
                }
            }

            Dictionary<string, VisualElement> chips = new Dictionary<string, VisualElement>();
            foreach (DocsStepThroughStep step in _steps)
            {
                foreach (DocsStagePlace place in step.Places)
                {
                    if (!chips.ContainsKey(place.ChipId))
                    {
                        chips[place.ChipId] = CreateChip(stage, place, columns);
                    }
                }
            }

            Label title = new Label();
            title.AddToClassList("docs-stage-title");
            block.Add(title);
            Label text = new Label();
            text.AddToClassList("docs-text");
            block.Add(text);

            VisualElement controls = new VisualElement();
            controls.AddToClassList("docs-stage-controls");
            Button back = new Button();
            back.text = "Back";
            back.AddToClassList(BackButtonClass);
            Label counter = new Label();
            counter.AddToClassList("docs-stage-counter");
            Button next = new Button();
            next.text = "Next";
            next.AddToClassList(NextButtonClass);
            controls.Add(back);
            controls.Add(counter);
            controls.Add(next);
            block.Add(controls);

            int current = 0;
            System.Action show = () =>
            {
                Apply(_steps[current], chips, columns);
                title.text = _steps[current].Title;
                text.text = _steps[current].Text;
                counter.text = "Step " + (current + 1) + " of " + _steps.Count;
                back.SetEnabled(current > 0);
                next.SetEnabled(current < _steps.Count - 1);
            };
            back.clicked += () =>
            {
                current--;
                show();
            };
            next.clicked += () =>
            {
                current++;
                show();
            };
            if (_steps.Count > 0)
            {
                show();
            }
            return block;
        }

        private static VisualElement CreateChip(VisualElement _stage, DocsStagePlace _firstPlace, int _columns)
        {
            VisualElement chip = new VisualElement();
            chip.AddToClassList(ChipClass);
            chip.style.width = new Length(DocsStepThroughLayout.ChipWidthShare * 100f / _columns, LengthUnit.Percent);
            chip.style.height = DocsStepThroughLayout.ChipHeight;
            Rect start = DocsStepThroughLayout.RectOfCell(_firstPlace.Column, _firstPlace.Row);
            chip.style.left = LeftOf(_firstPlace.Column, _columns);
            chip.style.top = start.y;
            chip.style.opacity = 0f;
            VisualElement fill = new VisualElement();
            fill.AddToClassList("docs-stage-fill");
            fill.style.width = new Length(0f, LengthUnit.Percent);
            chip.Add(fill);
            Label label = new Label();
            label.AddToClassList("docs-stage-chip-label");
            chip.Add(label);
            _stage.Add(chip);
            return chip;
        }

        private static VisualElement CreateZone(DocsStageZone _zone, int _columns)
        {
            VisualElement frame = new VisualElement();
            frame.AddToClassList("docs-stage-zone");
            frame.style.left = LeftOf(_zone.Column, _columns);
            frame.style.marginLeft = -8f;
            frame.style.width = new Length(_zone.ColumnSpan * 100f / _columns - 1f, LengthUnit.Percent);
            frame.style.top = _zone.Row * DocsStepThroughLayout.CellHeight;
            frame.style.height = _zone.RowSpan * DocsStepThroughLayout.CellHeight - 4f;
            Label label = new Label(_zone.Label);
            label.AddToClassList("docs-stage-zone-label");
            frame.Add(label);
            return frame;
        }

        private static Length LeftOf(int _column, int _columns)
        {
            return new Length(_column * 100f / _columns, LengthUnit.Percent);
        }

        private static void Apply(DocsStepThroughStep _step, Dictionary<string, VisualElement> _chips, int _columns)
        {
            HashSet<string> placed = new HashSet<string>();
            foreach (DocsStagePlace place in _step.Places)
            {
                placed.Add(place.ChipId);
                VisualElement chip = _chips[place.ChipId];
                Rect rect = DocsStepThroughLayout.RectOfCell(place.Column, place.Row);
                chip.style.left = LeftOf(place.Column, _columns);
                chip.style.top = rect.y;
                chip.style.opacity = 1f;
                chip.EnableInClassList("docs-stage-chip-grey", place.IsGrey);
                chip.EnableInClassList("docs-stage-chip-lit", place.IsLit);
                chip.Q<Label>().text = place.Label;
                VisualElement fill = chip.Q(className: "docs-stage-fill");
                fill.style.width = new Length(Mathf.Max(0f, place.Fill) * 100f, LengthUnit.Percent);
                fill.style.display = place.Fill < 0f ? DisplayStyle.None : DisplayStyle.Flex;
            }
            foreach (KeyValuePair<string, VisualElement> pair in _chips)
            {
                if (!placed.Contains(pair.Key))
                {
                    pair.Value.style.opacity = 0f;
                }
            }
        }
    }
}
