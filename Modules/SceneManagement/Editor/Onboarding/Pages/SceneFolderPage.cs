using System;
using System.IO;
using AbstractPixel.Core.Editor.UI;
using AbstractPixel.EditorModules.Onboarding;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace AbstractPixel.SceneManagement.Editor
{
    /// <summary>Step 1: the folder for the scene system's settings. Next stays off while the folder can't be used. A run again skips it.</summary>
    internal sealed class SceneFolderPage : SceneOnboardingPage
    {
        public override bool ShownOnRunAgain
        {
            get { return false; }
        }

        protected override string Heading
        {
            get { return "Settings Folder"; }
        }

        protected override string Intro
        {
            get { return "Where to keep the scene system's settings."; }
        }

        protected override string Topic
        {
            get { return SceneSystemDocTopics.SetupFolder; }
        }

        protected override string Problem(SceneOnboardingContext _context)
        {
            return SceneSystemSetup.FolderProblemInProject(_context.Choices.Folder);
        }

        protected override void BuildBody(VisualElement _body, SceneOnboardingContext _context)
        {
            VisualElement row = EditorUI.Row();
            TextField folder = new TextField();
            folder.value = _context.Choices.Folder;
            folder.tooltip = "Any folder inside Assets/. You can move the settings later; the scene system finds them by type.";
            folder.style.flexGrow = 1;
            folder.style.marginLeft = 0;
            row.Add(folder);
            row.Add(EditorUI.Button("Browse…", "Pick a folder inside this project's Assets folder.", () =>
            {
                string picked = EditorUtility.OpenFolderPanel("Settings folder", Application.dataPath, string.Empty);
                if (!string.IsNullOrEmpty(picked))
                {
                    folder.value = ToProjectPath(picked);
                }
            }));
            _body.Add(row);

            VisualElement status = new VisualElement();
            status.style.marginTop = 4;
            _body.Add(status);
            ShowFolderStatus(status, _context);
            folder.RegisterValueChangedCallback(_change =>
            {
                _context.Choices.Folder = _change.newValue;
                ShowFolderStatus(status, _context);
                AnswerChanged();
            });
        }

        private void ShowFolderStatus(VisualElement _status, SceneOnboardingContext _context)
        {
            _status.Clear();
            string problem = Problem(_context);
            if (string.IsNullOrEmpty(problem))
            {
                _status.Add(EditorUI.StatusRow(EditorUI.Green, "Looks good.", string.Empty));
                return;
            }
            _status.Add(EditorUI.StatusRow(EditorUI.Red, problem, string.Empty));
        }

        public override void BuildPreview(VisualElement _preview, SceneOnboardingContext _context)
        {
            OnboardingPreview.Text(_preview, "Keeps the settings in:");
            OnboardingPreview.Folder(_preview, SceneSystemSetup.NormalizeFolder(_context.Choices.Folder));
        }

        // "C:/Project/Assets/SceneSystem" becomes "Assets/SceneSystem"; a folder outside the project stays as it is, so
        // the check under the field says why it can't be used.
        private static string ToProjectPath(string _absolutePath)
        {
            string projectRoot = Path.GetDirectoryName(Application.dataPath).Replace('\\', '/');
            string normalized = _absolutePath.Replace('\\', '/');
            if (normalized.StartsWith(projectRoot + "/", StringComparison.OrdinalIgnoreCase))
            {
                return normalized.Substring(projectRoot.Length + 1);
            }
            return normalized;
        }
    }
}
