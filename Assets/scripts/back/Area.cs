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
        public int ID;
        public static int LastID;

        public static Area New => 
            new Area("", (0, 0).v(), (19, 19).v(), 0, 
                new Tile(new Face(true, true, true, false, new Portal(0)), false), 
                new Dictionary<int, PortalType>{{1, new PortalType(1, "D28C3EFF".ToColor(), 2, 0, 0)}, {2, new PortalType(2, "5186D0FF".ToColor(), 1, 0, 0)}}
            );
    
        public Area(string s) 
        {
            if (string.IsNullOrEmpty(s))
                throw new ArgumentNullException("s was empty lol wat");

            string[] S = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
            name = S[0][1..^1];

            ID = int.Parse(S[1]);

            string[] sub = S[2].Split(",");
            completed = int.Parse(sub[0]);
            total = int.Parse(sub[1]);

            string[] Objs = S[3].Split(',');
            Min = new Vector2Int(int.Parse(Objs[0]), int.Parse(Objs[1]));
            Objs = S[4].Split(',');
            Max = new Vector2Int(int.Parse(Objs[0]), int.Parse(Objs[1]));

            reward = new Tile(S[5]);

            portals = new Dictionary<int, PortalType>();
            if (S[6].Length == 2)
                return;

            foreach (string str in S[6][1..^1].Split(",", StringSplitOptions.RemoveEmptyEntries)) 
            {
                PortalType p = new PortalType(str);
                portals.Add(p.id, p);
            }
        }
        public Area(string name, Vector2Int Min, Vector2Int Max, int total, Tile reward, Dictionary<int, PortalType> portals) =>
            (this.name, this.Min, this.Max, this.completed, this.total, this.reward, this.portals, this.ID) = (name, Min, Max, 0, total, reward, new(portals), LastID ++);

        public void Compile(StringBuilder sb)  
        {
            sb.Append("{");
            sb.Append(name);
            sb.Append("};");
            sb.Append(ID);
            sb.Append(";");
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
