using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan
{
    public struct Area
    {
        public Dictionary<int, PortalType> portals;
        public Vector2Int Min, Max;
        public string name;
        public int completed, total;
        public Tile reward;

        private static Area? _new;
        public static Area New => 
            _new ?? (_new = new Area("", (0, 0).v(), (20, 20).v(), 0,
                new Tile(new Face(true, true, true, false, new Portal(0)), false), 
                new Dictionary<int, PortalType>{{1, new PortalType(1, "D28C3EFF".ToColor(), 2, 0, 0)}, {2, new PortalType(2, "5186D0FF".ToColor(), 1, 0, 0)}}
            )).Value;
    
        public Area(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was empty lol wat");

            var ranges = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'));
            name = s[ranges[0]][1..^1].ToString();

            var s1 = s[ranges[1]];
            var sub = s1.Split(',');
            completed = int.Parse(s1[sub[0]]);
            total = int.Parse(s1[sub[1]]);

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

            foreach (var str in s5.Split(',', StringSplitOptions.RemoveEmptyEntries)) 
            {
                PortalType p = new PortalType(s5[str]);
                portals.Add(p.id, p);
            }
        }
        public Area(string name, Vector2Int Min, Vector2Int Max, int total, Tile reward, Dictionary<int, PortalType> portals) =>
            (this.name, this.Min, this.Max, this.completed, this.total, this.reward, this.portals) = (name, Min, Max, 0, total, reward, new(portals));

        public void Compile(StringBuilder sb)  
        {
            sb.Append("{");
            sb.Append(name);
            sb.Append("};");
            sb.Append(completed);
            sb.Append(",");
            sb.Append(total);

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
                sb.Append(",");
            }
            sb.Append("}");
        }

        public static bool operator ==(Area l, Area r) =>
            l.name == r.name;

        public static bool operator !=(Area l, Area r) =>
            l.name != r.name;
    }
}
