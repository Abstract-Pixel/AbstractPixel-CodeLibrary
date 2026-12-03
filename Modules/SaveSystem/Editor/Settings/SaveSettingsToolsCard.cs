using AbstractPixel.Core.Editor.UI;
using UnityEditor;
using UnityEngine.UIElements;

namespace AbstractPixel.SaveSystem.Editor
{
    /// <summary>The settings page's Tools card: save and load everything while playing, open the save folders, delete every save file.</summary>
    internal sealed class SaveSettingsToolsCard : VisualElement
    {
        internal SaveSettingsToolsCard()
        {
            Label title = new Label("Tools");
            title.AddToClassList("save-section-title");
            title.style.marginTop = 14;
            title.style.marginBottom = 5;
            Add(title);

            VisualElement card = new VisualElement();
            card.AddToClassList("save-card");
            VisualElement buttons = new VisualElement();
            buttons.AddToClassList("save-tools");
            AddPlayButton(buttons, "Save All", "Saves every registered object. Works while the game runs.", SaveSystemToolsMenu.SaveAll);
            AddPlayButton(buttons, "Load All", "Reads every save file again and restores every registered object. Works while the game runs.", SaveSystemToolsMenu.LoadAll);
            buttons.Add(EditorUI.Button("Open release folder", "Shows the folder the game saves to", SaveSystemToolsMenu.OpenReleaseFolder));
            buttons.Add(EditorUI.Button("Open debug folder", "Shows the folder saves go to when saving inside the project", SaveSystemToolsMenu.OpenDebugFolder));
            buttons.Add(EditorUI.Button("Delete all save files", "Deletes every save file in both folders, after you confirm", SaveSystemToolsMenu.DeleteAllSaveFiles));
            card.Add(buttons);
            Add(card);
        }

        static void AddPlayButton(VisualElement parent, string text, string tooltip, System.Action clicked)
        {
            Button button = EditorUI.Button(text, tooltip, clicked);
            button.SetEnabled(EditorApplication.isPlaying);
            parent.Add(button);
        }
    }
}
