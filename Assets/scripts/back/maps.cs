using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class maps : ScriptableObject, ISerializationCallbackReceiver 
{
    public List<level> Maps;
    public Nullable<level> temp;
    public static maps instance;

    public void OnBeforeSerialize() {}
    public void OnAfterDeserialize() 
    {
        /*
        instance = this; 
        
        List<level> newLevels = new List<level>();

        foreach (level level in Story)
        {
            string[] s = level.lvl.Split(';');

            if (s[0] == level.name)
                newLevels.Add(level);
            else
                newLevels.Add(new level(level.name, $"{level.name};(0,0);0,0;{{{s[0]};{s[1]};{s[3..].Aggregate((a, b) => $"{a};{b}")}}};{{}};{{{s[2]}}}"));
        }

        Story = new List<level>(newLevels);
        */
    } 
}