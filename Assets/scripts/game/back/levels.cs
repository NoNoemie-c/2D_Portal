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
                ).Do(x => Tile.LastID = 0)
                .Map(s => 
                    new level(s.Item1.name, 
                        "{" + 
                            s.Item2[0][1..^1].Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'))
                                .Map(x => x
                                    .Take(1)
                                    .Concat(x.Skip(2).SkipLast(2))
                                    .Append("0(" + (Tile.LastID ++).ToString() + "){1110(0)}")
                                    .Append(x.Last())
                                .Aggregate((a, b) => $"{a};{b}"))
                        + "};{" +
                            s.Item2[1][1..^1].Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'))
                                .Map(x => 
                                    x.Take(2).Concat(
                                    x.Skip(2).Select(x => 
                                        x.Split(',', StringSplitOptions.RemoveEmptyEntries, ('{', '}'))
                                            .Map(x =>
                                                x.Take(1).Concat(
                                                x.Skip(1).Select(x =>
                                                    $"{x[..1]}({Tile.LastID ++}){x[1..]}"))
                                                .Aggregate((a, b) => $"{a},{b}"))))
                                    .Aggregate((a, b) => $"{a};{b}")
                                )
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
}