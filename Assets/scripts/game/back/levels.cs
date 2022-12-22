using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using portalBan;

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
            .Select(x => x.version == Map.encodingVersion? 
                x : 
                x)
                
            // auto compression
            .Select(x => x.asLvl())
            .Select(x => 
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("{");
                x.area.Compile(sb);
                sb.Append("};{");
                x.level.Compile(sb);
                sb.Append("}");

                return new level(x.area.name, sb.ToString());
            })
            
            .ToList();
    } 
}