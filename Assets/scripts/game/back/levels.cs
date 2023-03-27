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
    public void OnValidate() // new map encoding + correction : id -> removed and all areas' reward : id -> {some mark of from level}
    {
        Levels = Levels
            .Select(x => x.version == Map.encodingVersion? 
                x : 
                (
                    x,
                    x.lvl.AsSpan().Split()
                ).Map(x => 
                    new level(x.Item1.name, 
                        "{" +
                            x.Item1.lvl[x.Item2[0]][1..^1]
                                .Map(x => 
                                    x.AsSpan().Split().Select((r, i) =>
                                        i == 4? 
                                            x[r][0] + "1" + x[r][x[r].AsSpan().IndexOf('{')..] : 
                                            x[r]
                                    ).Aggregate(";"))
                        + "};{" +
                            x.Item1.lvl[x.Item2[1]][1..^1]
                                .Map(x => 
                                    x.AsSpan().Split().Select((r, i) =>
                                        i < 2?
                                            x[r] :
                                            x[r].AsSpan().Split(',', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).Select((r1, i1) =>
                                                (i1 == 0?
                                                    x[r][r1] :
                                                    x[r][r1][0] + "0" + x[r][r1][x[r][r1].AsSpan().IndexOf('{')..]).Print()
                                            ).Aggregate(",")
                                    ).Aggregate(";"))
                        + "}"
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
    } 

    public static void Setup()
    {
        instance ??= Resources.Load<levels>("levels");
    }
}