using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using portalBan;

public sealed class levels : ScriptableObject
{
    public List<level> Levels;
    public static levels instance;
    [TextArea(1, 1000)] public string overworld;
    public void OnValidate() 
    {
        Levels = Levels
            /*.Select(x => x.version == Map.encodingVersion? 
                x : 
                (
                    x,
                    x.lvl.AsSpan().Split()
                ).Map(x => 
                    new level(x.Item1.name, 
                        "{" +
                            x.Item1.lvl[x.Item2[0]][1..^1]
                                .Map(x => 
                                    (x, x.AsSpan().Split())
                                ).Map(x =>
                                    x.Item1[x.Item2[0]] +
                                    ";0;" +
                                    x.Item1[x.Item2[2].Start..]
                                )
                        + "};" +
                            x.Item1.lvl[x.Item2[1]]
                )))*/
                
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