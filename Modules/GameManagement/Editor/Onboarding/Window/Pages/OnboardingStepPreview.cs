using System.Collections.Generic;
using UnityEngine.UIElements;
using AbstractPixel.EditorModules.Onboarding;

namespace AbstractPixel.GameManagement.Editor
{
    /// <summary>
    /// The words of the "What this step changes" box for every page of the setup window. They come from the choices alone, so the box
    /// always says what pressing Set up will make, and says plainly when a page makes nothing.
    /// </summary>
    internal static class OnboardingStepPreview
    {
        private const int MAX_LISTED_PATHS = 6;

        internal static void Welcome(VisualElement _preview)
        {
            OnboardingPreview.Text(_preview, "Nothing changes on this page.");
            OnboardingPreview.Text(_preview, "Your choices are made when you press Set up on the Ready page.");
        }

        internal static void Folder(VisualElement _preview, OnboardingContext _context)
        {
            string folder = string.IsNullOrEmpty(_context.Folder) ? OnboardingChoices.CleanFolder(_context.Choices.SettingsFolder) : _context.Folder;
            OnboardingPreview.Text(_preview, "Makes in the folder");
            OnboardingPreview.Folder(_preview, folder + "/");
            OnboardingPreview.Text(_preview, "these files:");
            OnboardingPreview.Files(_preview, "GameManagementSettings.asset", "GameStateCatalog.asset", OnboardingMenuInfo.StateFolderName + "/");
            if (CopiesAnyMenu(_context.Choices))
            {
                OnboardingPreview.Files(_preview, OnboardingMenuInfo.MenuFolderName + "/");
            }
        }

        internal static void Menus(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, OnboardingPlan.StatesLine(_context.Choices, _context.PlayExists));
        }

        internal static void Paths(VisualElement _preview, OnboardingContext _context)
        {
            List<string> lines = OnboardingPlan.MenuLines(_context.Choices);
            if (lines.Count == 0)
            {
                OnboardingPreview.Text(_preview, "No menu is made or changed.");
                return;
            }
            foreach (string line in lines)
            {
                OnboardingPreview.Text(_preview, line);
            }
        }

        internal static void Input(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, OnboardingPlan.InputLine(_context.Choices));
        }

        internal static void Ready(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "Set up makes:");
            foreach (string line in OnboardingPlan.ReadyLines(_context.Choices, _context.PlayExists))
            {
                OnboardingPreview.Text(_preview, line);
            }
        }

        internal static void AllSet(VisualElement _preview, OnboardingContext _context)
        {
            OnboardingResult result = _context.Result;
            if (result == null)
            {
                OnboardingPreview.Text(_preview, "Nothing was made yet.");
                return;
            }
            OnboardingPreview.Text(_preview, "Made " + result.CreatedPaths.Count + (result.CreatedPaths.Count == 1 ? " asset or folder:" : " assets and folders:"));
            int shown = 0;
            foreach (string path in result.CreatedPaths)
            {
                if (shown == MAX_LISTED_PATHS)
                {
                    OnboardingPreview.Text(_preview, "and " + (result.CreatedPaths.Count - MAX_LISTED_PATHS) + " more");
                    break;
                }
                OnboardingPreview.File(_preview, LeafName(path));
                shown++;
            }
            if (result.ToDo.Count > 0)
            {
                OnboardingPreview.Text(_preview, result.ToDo.Count + " thing" + (result.ToDo.Count == 1 ? "" : "s") + " left for you to do by hand.");
            }
        }

        // The last part of the path, with a slash when it is a folder, so the list is short and the icon matches.
        private static string LeafName(string _path)
        {
            string leaf = System.IO.Path.GetFileName(_path.TrimEnd('/'));
            return UnityEditor.AssetDatabase.IsValidFolder(_path) ? leaf + "/" : leaf;
        }

        private static bool CopiesAnyMenu(OnboardingChoices _choices)
        {
            return _choices.NewMenus().Exists(_menu => !_menu.UseOwnMenu) || _choices.MakesSettingsMenu;
        }
    }
}
