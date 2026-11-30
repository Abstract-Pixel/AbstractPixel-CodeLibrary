using System.Globalization;
using AbstractPixel.GameManagement.Debugging;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>Fills one list row from a journal row, and answers clicks on its State and Requester links.</summary>
    internal static class JournalRowView
    {
        private const string LinkOffClass = "gm-j-link-off";
        private const string NoName = "—";

        public static VisualElement Make(VisualTreeAsset _template)
        {
            VisualElement row = _template.Instantiate();
            row.Q<Label>("state").RegisterCallback<ClickEvent>(OnStateClicked);
            row.Q<Label>("requester").RegisterCallback<ClickEvent>(OnRequesterClicked);
            return row;
        }

        public static void Bind(VisualElement _element, JournalRow _row)
        {
            TransitionRecord record = _row.Record;
            _element.Q<Label>("index").text = _row.Number.ToString(CultureInfo.InvariantCulture);
            _element.Q<Label>("time").text = record.Time.ToString("0.000", CultureInfo.InvariantCulture);
            BindEvent(_element, record.Kind);

            Label state = _element.Q<Label>("state");
            state.text = record.State != null ? record.State.name : NoName;
            state.userData = _row;
            BindLink(state, NavigationTargets.ForState(record), state.text);

            RequesterLabel label = RequesterLabel.From(record);
            Label requester = _element.Q<Label>("requester");
            requester.text = label.Name.Length == 0 ? NoName : label.Name;
            requester.userData = _row;
            BindLink(requester, NavigationTargets.ForRequester(record), label.Full.Length == 0 ? NoName : label.Full);
            _element.Q<Label>("origin").text = label.Origin;

            Label reason = _element.Q<Label>("reason");
            reason.text = record.Reason ?? string.Empty;
            reason.tooltip = reason.text;
            // An empty Reason would still take its own line in the narrow layout.
            reason.style.display = reason.text.Length == 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private static void BindEvent(VisualElement _element, TransitionKind _kind)
        {
            Label icon = _element.Q<Label>("eventIcon");
            icon.ClearClassList();
            icon.AddToClassList("gm-event-icon");
            icon.AddToClassList("gm-event-" + _kind.ToString().ToLowerInvariant());
            icon.text = IconOf(_kind);
            _element.Q<Label>("eventName").text = _kind.ToString();
        }

        private static string IconOf(TransitionKind _kind)
        {
            switch (_kind)
            {
                case TransitionKind.Entered:
                    return "▶";
                case TransitionKind.Applied:
                    return "◆";
                case TransitionKind.Left:
                    return "◀";
                default:
                    return "!";
            }
        }

        // A link that cannot go anywhere is greyed and says why on hover; one that can shows the full name there.
        private static void BindLink(Label _label, NavigationTarget _target, string _fullName)
        {
            _label.EnableInClassList(LinkOffClass, !_target.CanGo);
            _label.tooltip = _target.CanGo ? _fullName : _target.WhyNot;
        }

        private static void OnStateClicked(ClickEvent _event)
        {
            JournalRow row = ((Label)_event.currentTarget).userData as JournalRow;
            if (row != null)
            {
                Select(NavigationTargets.ForState(row.Record));
            }
        }

        private static void OnRequesterClicked(ClickEvent _event)
        {
            JournalRow row = ((Label)_event.currentTarget).userData as JournalRow;
            if (row != null)
            {
                Select(NavigationTargets.ForRequester(row.Record));
            }
        }

        private static void Select(NavigationTarget _target)
        {
            if (!_target.CanGo)
            {
                return;
            }
            Selection.activeObject = _target.Target;
            EditorGUIUtility.PingObject(_target.Target);
        }
    }
}
