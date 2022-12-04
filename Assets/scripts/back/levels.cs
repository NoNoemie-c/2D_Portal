using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public sealed class levels : ScriptableObject, ISerializationCallbackReceiver 
{
    public List<level> Levels;
    public List<level> Story;
    public static levels instance;
    [TextArea(1, 1000)] public string overworld;

    public void OnBeforeSerialize() {}
    public void OnAfterDeserialize() 
    {
        Story = Story
            .Select(x => (
                x, 
                x.lvl.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray()))
           .Select(s => 
                s.Item2.Length == 2?
                    s.Item1 : 
                    new level(s.Item1.name, 
                        "{" +
                            "{" + s.Item2[0] + "};" + 
                            "0,0;" + 
                            "0,0;" +
                            $"{s.Item2[^3][1..^2].Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray()[0]},{s.Item2[^3][1..^2].Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray()[1]};" + 
                            s.Item2[^1] + 
                        "};" +
                            s.Item2[^3]
                    )).ToList();
    } 
}