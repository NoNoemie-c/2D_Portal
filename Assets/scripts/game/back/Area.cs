using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan
{
    public readonly struct Area
    {
        public readonly Dictionary<int, PortalType> portals;
        public readonly Vector2Int Min, Max;
        public readonly string name;
        public readonly bool completed;
        public readonly Tile reward;

        private static Area? _new;
        public static Area New => 
            _new ?? (_new = new Area("", (0, 0).v(), (20, 20).v(), false,
                new Tile(new Face(true, true, true, false, Portal.New), false, true), 
                new Dictionary<int, PortalType>{{1, new PortalType(1, "D28C3EFF".ToColor(), 2, 0, 0)}, {2, new PortalType(2, "5186D0FF".ToColor(), 1, 0, 0)}}
            )).Value;
    
        public Area(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was empty lol wat");

            Span<Range> ranges = stackalloc Range[6];
            s.Split(ref ranges);
            name = s[ranges[0]][1..^1].ToString();

            completed = s[ranges[1]][0].b();

            var s2 = s[ranges[2]];
            var Objs = s2.Split(',');
            Min = new Vector2Int(int.Parse(s2[Objs[0]]), int.Parse(s2[Objs[1]]));

            var s3 = s[ranges[3]];
            Objs = s3.Split(',');
            Max = new Vector2Int(int.Parse(s3[Objs[0]]), int.Parse(s3[Objs[1]]));

            reward = new Tile(s[ranges[4]]);

            var s5 = s[ranges[5]][1..^1];
            portals = new Dictionary<int, PortalType>();
            if (s5.Length == 0)
                return;

            if (s5[0] == '(')
                foreach (var str in s5.Split(',', StringSplitOptions.RemoveEmptyEntries)) 
                {
                    PortalType p = new PortalType(s5[str]);
                    portals.Add(p.id, p);
                } 
            else
                foreach (var str in s5.Split(';', StringSplitOptions.RemoveEmptyEntries)) 
                {
                    PortalType p = new PortalType(s5[str]);
                    portals.Add(p.id, p);
                }
        }
        public Area(string name, in Vector2Int Min, in Vector2Int Max, bool completed, in Tile reward, Dictionary<int, PortalType> portals) =>
            (this.name, this.Min, this.Max, this.completed, this.reward, this.portals) = (name, Min, Max, completed, reward, new(portals));

        public void Compile(StringBuilder sb)  
        {
            sb.Append("{");
            sb.Append(name);
            sb.Append("};");
            sb.Append(completed? "1" : "0");

            sb.Append(";");
            sb.Append(Min.x);
            sb.Append(",");
            sb.Append(Min.y);
            sb.Append(";");
            sb.Append(Max.x);
            sb.Append(",");
            sb.Append(Max.y);
            sb.Append(";");
            reward.Compile(sb);
            sb.Append(";{");
            foreach (var p in portals.Values) 
            {
                p.Compile(sb);
                sb.Append(";");
            }
            if (portals.Count > 0)
                sb.Remove(sb.Length - 1, 1);
            sb.Append("}");
        }

        public static bool operator ==(in Area l, in Area r) =>
            l.name == r.name;

        public static bool operator !=(in Area l, in Area r) =>
            l.name != r.name;
    }
}
