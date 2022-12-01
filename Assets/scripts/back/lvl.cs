using UnityEngine;
using System;
using portalBan;
using System.Linq;

[Serializable]
public struct level 
{
    public string name;
    [TextArea(0, 100)] public string lvl;

    public level(string name, string lvl) 
    {
        this.name = name;
        this.lvl = lvl;
    }

    public Map asMap() => 
        new Map(lvl);
        
    public (Area area, Level level) asLvl()
    {
        string[] str = lvl.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
         
        return (new Area(str[0][1..(str[0].Length - 1)]), new Level(str[1][1..(str[0].Length - 1)]));
    }

    public static bool operator ==(level l, level r) =>
        l.name == r.name && l.lvl == r.lvl;

    public static bool operator !=(level l, level r) =>
        l.name != r.name || l.lvl != r.lvl;
}