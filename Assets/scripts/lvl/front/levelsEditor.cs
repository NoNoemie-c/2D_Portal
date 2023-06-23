using UnityEditor;
using UnityEngine;
using UnityEditor.SceneManagement; // reverse remove last abc
using System.Threading.Tasks;
using System;
using lvl;
using portalBan;

[CustomEditor(typeof(levels))]
public sealed class LevelsEditor : Editor 
{
    private levels comp;
    private static bool[] showTxt;

    public void OnEnable()
    {
        comp = (levels)target;
        comp.Levels ??= new();

        showTxt = new bool[comp.Levels.Count];

        maps.Setup();
        levels.Setup();
    }

    public override void OnInspectorGUI()
    {
        if (showTxt.Length != comp.Levels.Count)
            showTxt = new bool[comp.Levels.Count];
            
        for (int i = 0; i < comp.Levels.Count; i++)
        {
            level lvl = comp.Levels[i];

            EditorGUILayout.BeginHorizontal();

            lvl.name = EditorGUILayout.TextField("Name", lvl.name);

            if (GUILayout.Button("Play"))
            {
                var s = EditorSceneManager.OpenScene("Assets/Scenes/game.unity");
                Array.Find(s.GetRootGameObjects(), x => x.name == "grid").GetComponent<gameSetuper>().sample = lvl.lvl;
                EditorApplication.EnterPlaymode();
            }
             
            else if (GUILayout.Button("Edit"))
            {
                var s = EditorSceneManager.OpenScene("Assets/Scenes/level editor.unity");
                Array.Find(s.GetRootGameObjects(), x => x.name == "editor").GetComponent<lvlEditor>().sample = lvl.lvl;
                EditorApplication.EnterPlaymode();
            }
 
            EditorGUILayout.EndHorizontal();

            showTxt[i] = EditorGUILayout.Foldout(showTxt[i], "lvl");
    
            if (showTxt[i])
                lvl.lvl = EditorGUILayout.TextArea(lvl.lvl);
        }

        EditorGUILayout.Space();

        GUILayout.Label("Overworld");
        comp.overworld = EditorGUILayout.TextArea(comp.overworld);

        if (GUILayout.Button("New"))
        {
            var s = EditorSceneManager.OpenScene("Assets/Scenes/level editor.unity");
            Array.Find(s.GetRootGameObjects(), x => x.name == "editor").GetComponent<lvlEditor>().sample = null;
            EditorApplication.EnterPlaymode();
        }

        EditorUtility.SetDirty(comp);
    }
}