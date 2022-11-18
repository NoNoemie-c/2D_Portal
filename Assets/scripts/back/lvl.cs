using UnityEngine;
using System;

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

    public static bool operator ==(level l, level r) =>
        l.name == r.name && l.lvl == r.lvl;

    public static bool operator !=(level l, level r) =>
        l.name != r.name || l.lvl != r.lvl;

    public override bool Equals(object obj) => 
        obj is level && (level) obj == this;

    public override int GetHashCode() => 
        name.GetHashCode();
}