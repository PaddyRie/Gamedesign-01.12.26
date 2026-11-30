using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
public class CreatorTools : EditorWindow
{
    private static string projectName = "PROJECT_NAME";
    [MenuItem("Assets/CreatorTools/Create Default Folders")]
    private static void SetUpFolders()
    {
        CreatorTools window = ScriptableObject.CreateInstance<CreatorTools>();
        window.position = new Rect(Screen.width / 2, Screen.height / 2, 400, 150);
        window.ShowPopup();
    }
    private static void CreateAllFolders()
    {
        List<string> folders = new List<string>
        {
           "Animations",
           "Audio",
           "Editor",
           "Materials",
           "Meshes",
           "Prefabs",
           "Scripts",
           "Shaders",
           "Textures",
           "Scenes",
           "UI"
        };

        foreach (string folder in folders)
        {
            if (!Directory.Exists("Assets/" + folder))
            {
                Directory.CreateDirectory("Assets/" + projectName + "/" + folder);
            }
        }

        List<string> uiFolders = new List<string>
        {
           "Sprites",
           "Fonts"
        };

        foreach (string subfolder in uiFolders)
        {
            if (!Directory.Exists("Assets/" + projectName + "/UI/" + subfolder))
            {
                Directory.CreateDirectory("Assets/" + projectName + "/UI/" + subfolder);
            }
        }
        AssetDatabase.Refresh();
    }
    void OnGUI()
    {
        EditorGUILayout.LabelField("Insert the Project name used as the root folder");
        projectName = EditorGUILayout.TextField("Project Name: ", projectName);
        this.Repaint();
        GUILayout.Space(70);
        if (GUILayout.Button("Generate!"))
        {
            CreateAllFolders();
            this.Close();
        }
    }


    [MenuItem("Assets/CreatorTools/Create Default Scene Structure")]
    private static void SetUpScene()
    {
        Dictionary<string, string[]> scenceStructure = new Dictionary<string, string[]>();

        scenceStructure.Add("--- Lighting ---", new string[] { "MainLight", "Probes", "Volume" });
        scenceStructure.Add("--- Manager ---", new string[] { "GameManager", "InputManager"});
        scenceStructure.Add("--- Environment ---", new string[] { "--- Static ---", "--- Dynamic ---" });
        scenceStructure.Add("--- Colletibles ---", new string[] { });
        scenceStructure.Add("--- Interactibles ---", new string[] { "Switches", "Trigger"});

        foreach (var sceneNode in scenceStructure) 
        {
            GameObject newGameObject = new GameObject(sceneNode.Key);

            foreach (var scene in sceneNode.Value) 
            {
                GameObject newChildGameObject = new GameObject(scene);
                newChildGameObject.transform.SetParent(newGameObject.transform, false);
            }
        }
    }


}