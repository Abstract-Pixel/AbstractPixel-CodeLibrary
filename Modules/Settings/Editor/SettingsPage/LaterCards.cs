using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// Cards 3 and 4. They show what is coming so the page already has its final shape; every control is greyed with
    /// "Comes in a later ticket" until the ticket that wires it lands.
    /// </summary>
    internal static class LaterCards
    {
        internal static VisualElement MenusCard()
        {
            VisualElement section = PageParts.Section("3. Menus with keyboard and controller", "Checks that every Settings menu can be used without a mouse.", out VisualElement card);
            card.Add(PageParts.Hint("Comes in a later ticket: one line per menu that moves with arrows, D-pad and stick, and a Fix navigation button for menus that don't."));
            card.Add(PageParts.Hint("The Settings setup and Fill Rows add navigation for you. This only catches menus made by hand."));
            return section;
        }

        internal static VisualElement ScenesCard()
        {
            VisualElement section = PageParts.Section("4. Scenes", "Adds what Settings need in a scene, such as the FOV Applier on the camera.", out VisualElement card);
            Toggle setUpOnSave = new Toggle("Set up scenes on save");
            setUpOnSave.value = false;
            setUpOnSave.tooltip = "Comes in a later ticket.";
            setUpOnSave.SetEnabled(false);
            card.Add(setUpOnSave);
            card.Add(PageParts.Hint("When on, saving a scene adds what Settings need there (for example the FOV Applier on the camera) and says what it added in the Console. Also in the toolbar, next to Play."));
            VisualElement buttons = PageParts.ButtonLine();
            buttons.Add(PageParts.LaterButton("Set up this scene now"));
            card.Add(buttons);
            return section;
        }
    }
}
