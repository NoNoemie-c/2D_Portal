using UnityEditor;
using UnityEngine;
using lvl;
using System.Collections.Generic;
using portalBan;
using UnityEngine.SceneManagement;


//[CustomEditor(typeof(levels))]
public sealed class LevelsEditor : Editor 
{
    private levels comp;
    private static bool showTxt = false;

    public void OnEnable()
    {
        comp = (levels)target;
        comp.Levels ??= new();
    }

    public override void OnInspectorGUI()
    {
        for (int i = 0; i < comp.Levels.Count; i++)
        {
            level lvl = comp.Levels[i];

            EditorGUILayout.BeginHorizontal();

            lvl.name = EditorGUILayout.TextField("Name", lvl.name);

            if (GUILayout.Button("Play"))
            {
                maps.instance.temp = lvl;
                SceneManager.LoadScene("game");
            }
             
            else if (GUILayout.Button("Edit"))
            {
                maps.instance.temp = lvl;
                SceneManager.LoadScene("level editor");
            }
 
            EditorGUILayout.EndHorizontal();

            showTxt = EditorGUILayout.Foldout(showTxt, "lvl");
    
            if (showTxt)
                lvl.lvl = EditorGUILayout.TextArea(lvl.lvl);
        }

        EditorGUILayout.Space();

        comp.overworld = EditorGUILayout.TextArea(comp.overworld, "Overworld");

        EditorUtility.SetDirty(comp);
    }
}