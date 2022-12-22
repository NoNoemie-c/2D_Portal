using System.Collections.Generic;
using System.Text;
using System;
using System.Linq;
using UnityEngine;

namespace portalBan
{
    public struct Floor
    {
        public Level level;
        public Dictionary<int, Area> areas;

        private static Floor? _new;
        public static Floor New => 
            _new ?? (_new = new Floor(Level.New, new Dictionary<int, Area>())).Value;

        public Floor(Level level, Dictionary<int, Area> areas)
        {
            if (areas is null)
                throw new ArgumentNullException("tried to make a floor with null areas dict");

            this.areas = areas;
            this.level = level;
        }
        public Floor(string s)
        {
            try
            {
                string[] str = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
                level = new Level(str[0][1..^1]);

                areas = new Dictionary<int, Area>();
                if (str.Length == 1)
                    return;
                    
                foreach (string S in str.Skip(1).Select(x => x[1..^1]))
                    areas.Add(areas.FirstAvailableIndex(0), new Area(S));
            } 
            catch (Exception e)
            {
                throw new Exception($"{e}\n ocurred during parsing (to Floor) of {s}");
            }
        }

        public override string ToString() 
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("{");
            level.Compile(sb);
            sb.Append("}");
            foreach (Area area in areas.Values)
            {
                sb.Append(";{");
                area.Compile(sb);
                sb.Append("}");
            }

            return sb.ToString();
        }

        public void Compile(StringBuilder sb) 
        {
            sb.Append("{");
            level.Compile(sb);
            sb.Append("}");
            foreach (Area area in areas.Values)
            {
                sb.Append(";{");
                area.Compile(sb);
                sb.Append("}");
            }
        }

        public static bool operator ==(Floor a, Floor b) =>
            a.level == b.level && a.areas.SequenceEqual(b.areas);

        public static bool operator !=(Floor a, Floor b) =>
            a.level != b.level || !a.areas.SequenceEqual(b.areas);
    }
}
