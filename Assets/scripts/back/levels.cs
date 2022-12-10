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
                (
                    x, 
                    x.lvl.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray()
                ).Map(s => 
                    new level(s.Item1.name, 
                        "{" + 
                            s.Item2[0][1..^1].Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'))
                                .Map(x => x.Take(1)
                                    .Append((Area.LastID ++).ToString())
                                    .Concat(x.Skip(1).SkipLast(1))
                                    .Append("0{1110(0)}")
                                    .Append(x.Last())
                                .Aggregate((a, b) => $"{a};{b}"))
                        + "};" +
                            s.Item2[1]
                    )))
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

        if (!string.IsNullOrEmpty(overworld))
            overworld = new level("", overworld).asMap().ToString();
    } 
}