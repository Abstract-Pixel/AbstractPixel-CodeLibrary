using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Step 8: the setups Settings needs (Save System always, Game Management if the developer said Yes), as a chain of
    /// numbered circles. Settings cannot finish before they are done. Next opens the first missing one; when all are done
    /// Next goes on to the last page. "Do not show again" never skips this page.
    /// </summary>
    internal sealed class SettingsRequiredSetupsPage : SettingsOnboardingPage
    {
        private const int CHECK_EVERY_MILLISECONDS = 500;

        private sealed class ChainRow
        {
            internal VisualElement Root;
            internal Label Circle;
            internal Button Open;
            internal Func<bool> IsDone;
        }

        protected override string Heading
        {
            get { return "Finish the other setups"; }
        }

        protected override string Intro
        {
            get { return "Your players' Settings are saved by the Save System, so it must be set up before you are done."; }
        }

        protected override void BuildBody(VisualElement body, SettingsOnboardingContext context)
        {
            VisualElement status = new VisualElement();
            body.Add(status);
            Show(status, context);
        }

        public override void BuildPreview(VisualElement preview, SettingsOnboardingContext context)
        {
            PreviewLine(preview, "Save System: " + (SettingsNeighbours.SaveSystemIsSetUp() ? "set up" : "not set up yet"), false);
            if (context.Menu.GameManagementOpensMenu)
            {
                PreviewLine(preview, "Game Management: " + (SettingsNeighbours.GameManagementIsSetUp() ? "set up" : "not set up yet"), false);
            }
        }

        /// <summary>Next opens the first missing setup and stays here. Once nothing is missing it goes on.</summary>
        public override bool Leave(VisualElement root, SettingsOnboardingContext context)
        {
            RequiredSetup next = SettingsSetupChain.NextMissing(context.Menu.GameManagementOpensMenu, SettingsNeighbours.SaveSystemIsSetUp(), SettingsNeighbours.GameManagementIsSetUp());
            if (next == RequiredSetup.SaveSystem)
            {
                SettingsNeighbours.OpenSaveSystemSetup();
                return false;
            }
            if (next == RequiredSetup.GameManagement)
            {
                SettingsNeighbours.OpenGameManagementSetup();
                return false;
            }
            return true;
        }

        // Built once and only restyled on each check, so a circle fades to green instead of being rebuilt.
        private static void Show(VisualElement status, SettingsOnboardingContext context)
        {
            List<ChainRow> rows = new List<ChainRow>();
            bool wantsGameManagement = context.Menu.GameManagementOpensMenu;
            status.Add(Line("To make sure Settings works, set these up."));
            rows.Add(AddRow(status, "Settings", null, () => true, false));
            rows.Add(AddRow(status, "Save System", SettingsNeighbours.OpenSaveSystemSetup, SettingsNeighbours.SaveSystemIsSetUp, !wantsGameManagement));
            if (wantsGameManagement)
            {
                rows.Add(AddRow(status, "Game Management", SettingsNeighbours.OpenGameManagementSetup, SettingsNeighbours.GameManagementIsSetUp, true));
            }
            Restyle(rows, null);
            status.schedule.Execute(() => Restyle(rows, context)).Every(CHECK_EVERY_MILLISECONDS);
        }

        private static ChainRow AddRow(VisualElement host, string name, Action open, Func<bool> isDone, bool isLast)
        {
            ChainRow row = new ChainRow();
            row.IsDone = isDone;
            row.Root = new VisualElement();
            row.Root.AddToClassList("settings-chain-row");
            VisualElement rail = new VisualElement();
            rail.AddToClassList("settings-chain-rail");
            row.Circle = new Label();
            row.Circle.AddToClassList("settings-chain-circle");
            rail.Add(row.Circle);
            if (!isLast)
            {
                VisualElement line = new VisualElement();
                line.AddToClassList("settings-chain-line");
                rail.Add(line);
            }
            VisualElement body = new VisualElement();
            body.AddToClassList("settings-chain-body");
            Label title = new Label(name);
            title.AddToClassList("settings-chain-name");
            body.Add(title);
            if (open != null)
            {
                row.Open = new Button(open);
                row.Open.text = "Set up " + name;
                body.Add(row.Open);
            }
            row.Root.Add(rail);
            row.Root.Add(body);
            host.Add(row.Root);
            return row;
        }

        // Done rows go green with a tick and grey out their button. The first undone row is highlighted as the next one.
        private static void Restyle(List<ChainRow> rows, SettingsOnboardingContext _context)
        {
            bool nextFound = false;
            bool anyChanged = false;
            for (int index = 0; index < rows.Count; index++)
            {
                ChainRow row = rows[index];
                bool done = row.IsDone();
                bool isNext = !done && !nextFound;
                nextFound = nextFound || isNext;
                anyChanged = anyChanged || row.Root.ClassListContains("settings-chain-done") != done;
                row.Root.EnableInClassList("settings-chain-done", done);
                row.Root.EnableInClassList("settings-chain-next", isNext);
                row.Circle.text = done ? "✓" : (index + 1).ToString();
                if (row.Open != null)
                {
                    row.Open.SetEnabled(!done);
                }
            }
            // A setup finished since the last check: the steps list and its preview show it too.
            if (anyChanged && _context != null)
            {
                _context.Changed?.Invoke();
            }
        }
    }
}
