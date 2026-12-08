using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.EditorModules.Documentation
{
    /// <summary>
    /// A flow: a numbered list with no done-when, drawn as numbered circles. An item with a nested numbered list is a
    /// phase: a box that opens and closes, closed by default, titled "1  Cover the old level", its steps 1.1, 1.2...
    /// (New layout only.)
    /// </summary>
    public static class DocsFlow
    {
        public static bool Applies(DocsBlock _block)
        {
            if (!_block.Ordered)
            {
                return false;
            }
            foreach (DocsListItem item in _block.Items)
            {
                if (!string.IsNullOrEmpty(item.DoneWhen))
                {
                    return false;
                }
            }
            return true;
        }

        public static VisualElement Create(DocsBlock _block, DocsRenderContext _context)
        {
            VisualElement flow = new VisualElement();
            flow.AddToClassList("docs-flow");
            int number = 1;
            int phaseNumber = 0;
            foreach (DocsListItem item in _block.Items)
            {
                bool isPhase = item.NestedList != null && item.NestedList.Ordered;
                if (!isPhase)
                {
                    flow.Add(Step(number.ToString(), StepContent(item, _context)));
                    number++;
                    continue;
                }
                phaseNumber++;
                string title = DocsInline.ToPlainText(item.Text);
                Foldout phase = DocsSessionFoldout.Create(phaseNumber + "   " + title, _context.Page.Path + "#phase", _context.Settings.ViewKeyPrefix);
                phase.RemoveFromClassList("docs-fold");
                phase.AddToClassList("docs-flow-phase");
                phase.AddToClassList("docs-inner-box");
                int stepNumber = 1;
                foreach (DocsListItem step in item.NestedList.Items)
                {
                    phase.Add(Step(phaseNumber + "." + stepNumber, StepContent(step, _context)));
                    stepNumber++;
                }
                flow.Add(phase);
            }
            return flow;
        }

        // The step's text. A step with an action under it (a menu row, say) keeps it under the text, inside the step.
        private static VisualElement StepContent(DocsListItem _item, DocsRenderContext _context)
        {
            VisualElement text = DocsText.Create(_item.Text, null, _context);
            if (_item.Directives.Count == 0)
            {
                return text;
            }
            VisualElement column = new VisualElement();
            column.Add(text);
            foreach (DocsDirective directive in _item.Directives)
            {
                VisualElement drawn = _context.Host.RenderDirective(directive, _context);
                if (drawn != null)
                {
                    column.Add(drawn);
                }
            }
            return column;
        }

        private static VisualElement Step(string _number, VisualElement _content)
        {
            VisualElement row = new VisualElement();
            row.AddToClassList("docs-flow-step");
            Label circle = new Label(_number);
            circle.AddToClassList("docs-flow-number");
            row.Add(circle);
            _content.AddToClassList("docs-flow-text");
            row.Add(_content);
            return row;
        }
    }
}
