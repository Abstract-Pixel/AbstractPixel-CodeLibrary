using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class S04Missing
{
    public static string Run()
    {
        StringBuilder report = new StringBuilder();
        string[] scenes = { "Assets/[1]Project/GameplaySystems/GameCore/Stages/Stage3/Levels/Level 9/level 9.unity" };
        foreach (string guid in AssetDatabase.FindAssets("t:Scene", new[] { "Assets/[1]Project" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            int count = 0; string names = "";
            foreach (GameObject root in scene.GetRootGameObjects())
                foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
                {
                    int n = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                    if (n > 0) { count += n; if (names.Length < 200) names += t.name + ";"; }
                }
            if (count > 0) report.AppendLine(path + " missing=" + count + " " + names);
            EditorSceneManager.CloseScene(scene, true);
        }
        return report.Length == 0 ? "none" : report.ToString();
    }
}
