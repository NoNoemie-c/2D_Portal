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

        public static Area New => 
            new Area("", (0, 0).v(), (19, 19).v(), 0, 
                new Dictionary<int, PortalType>{{1, new PortalType(1, "FF6400FF".ToColor(), 2, 0, 0)}, {2, new PortalType(2, "325AFFFF".ToColor(), 1, 0, 0)}}
            );
    
        public Area(string s) 
        {
            if (s is null || s == "")
                throw new ArgumentNullException("s was empty lol wat");

            string[] S = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
            name = S[0][1..(S[0].Length-1)];

            string[] sub = S[1].Split(",");
            completed = int.Parse(sub[0]);
            total = int.Parse(sub[1]);

            string[] Objs = S[2].Split(',');
            Min = new Vector2Int(int.Parse(Objs[0]), int.Parse(Objs[1]));
            Objs = S[3].Split(',');
            Max = new Vector2Int(int.Parse(Objs[0]), int.Parse(Objs[1]));

            portals = new Dictionary<int, PortalType>();
            if (S[4].Length == 2)
                return;

            foreach (string str in S[4].Skip(1).SkipLast(1).Aggregate().Split(",", StringSplitOptions.RemoveEmptyEntries)) 
            {
                PortalType p = new PortalType(str);
                portals.Add(p.id, p);
            }
        }
        public Area(string name, Vector2Int Min, Vector2Int Max, int total, Dictionary<int, PortalType> portals) =>
            (this.name, this.Min, this.Max, this.completed, this.total, this.portals) = (name, Min, Max, 0, total, new(portals));

        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();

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
            sb.Append(";{");
            foreach (var p in portals.Values) 
            {
                sb.Append(p);
                sb.Append(",");
            }
            sb.Append("}");

            return sb.ToString();
        }

        public static bool operator ==(Area l, Area r) =>
            l.name == r.name;

        public static bool operator !=(Area l, Area r) =>
            l.name != r.name;

        public override bool Equals(object obj) =>
            base.Equals(obj);

        public override int GetHashCode() => 
            base.GetHashCode();
    }
}
