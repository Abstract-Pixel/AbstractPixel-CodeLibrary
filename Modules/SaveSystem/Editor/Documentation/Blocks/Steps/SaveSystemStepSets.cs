using System.Collections.Generic;
using AbstractPixel.EditorModules.Documentation;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Documentation
{
    /// <summary>Picks a save step-through by the name a page gives: <c>&lt;!-- steps "load-order" --&gt;</c>.</summary>
    public static class SaveSystemStepSets
    {
        public static VisualElement Create(string _name)
        {
            IReadOnlyList<DocsStageZone> zones;
            IReadOnlyList<DocsStepThroughStep> steps;
            switch (_name)
            {
                case "load-order":
                    zones = SaveStepsLoadOrder.Zones();
                    steps = SaveStepsLoadOrder.All();
                    break;
                case "startup":
                    zones = SaveStepsStartup.Zones();
                    steps = SaveStepsStartup.All();
                    break;
                case "switch-profile":
                    zones = SaveStepsSwitchProfile.Zones();
                    steps = SaveStepsSwitchProfile.All();
                    break;
                case "autosave":
                    zones = SaveStepsAutosave.Zones();
                    steps = SaveStepsAutosave.All();
                    break;
                case "forget":
                    zones = SaveStepsForget.Zones();
                    steps = SaveStepsForget.All();
                    break;
                case "upgrade":
                    zones = SaveStepsUpgrade.Zones();
                    steps = SaveStepsUpgrade.All();
                    break;
                default:
                    return null;
            }
            return DocsStepThroughBlock.Create(steps, zones);
        }
    }
}
