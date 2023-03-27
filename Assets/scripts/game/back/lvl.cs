using UnityEngine;
using System;
using portalBan;
using System.Linq;

[Serializable]
public struct level 
{
    public string name;
    public int version;
    [TextArea(0, 100)] 
    public string lvl;

    public level(string name, string lvl) 
    {
        this.name = name;
        this.lvl = lvl;
        version = Map.encodingVersion;
    }

    public Map asMap() {
        if (version != Map.encodingVersion)
            throw new FormatException($"deprecated format for '{name}'");

        return new Map(lvl);
    }
        
    public (Area area, Level level) asLvl()
    {
        if (version != Map.encodingVersion)
            throw new FormatException($"deprecated format for '{name}'");

        var str = lvl.AsSpan();
        var ranges = str.Split();

        try 
        {
            return (new Area(str[ranges[0]][1..^1]), new Level(str[ranges[1]][1..^1]));
        }
        catch (Exception e) 
        {
            throw new Exception($"{e}\n ocurred during parsing (to Area, Level) of {str[ranges[0]].ToString()}, {str[ranges[1]].ToString()}");
        }
    }

    public static bool operator ==(in level l, in level r) =>
        l.name == r.name && l.lvl == r.lvl;

    public static bool operator !=(in level l, in level r) =>
        l.name != r.name || l.lvl != r.lvl;

    public override string ToString() =>
        $"name: {name}, lvl: {lvl}";
}