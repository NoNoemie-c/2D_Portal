using System.Collections.Generic;
using System.Text;
using System;
using System.Linq;
using UnityEngine;

namespace portalBan
{
    public readonly struct Floor
    {
        public readonly Level level;
        public readonly Dictionary<int, Area> areas;

        private static Floor? _new;
        public static Floor New => 
            _new ?? (_new = new Floor(Level.New, new Dictionary<int, Area>())).Value;

        public Floor(in Level level, Dictionary<int, Area> areas)
        {
            if (areas is null)
                throw new ArgumentNullException("tried to make a floor with null areas dict");

            this.areas = areas;
            this.level = level;
        }
        public Floor(in ReadOnlySpan<char> s)
        {
            try
            {
                var ranges = s.Split();
                level = new Level(s[ranges[0]][1..^1]);

                areas = new Dictionary<int, Area>();
                if (ranges.Length == 1)
                    return;
                    
                foreach (var S in ranges.Skip(1))
                    areas.Add(areas.FirstAvailableIndex(0), new Area(s[S][1..^1]));
            } 
            catch (Exception e)
            {
                throw new Exception($"{e}\n ocurred during parsing (to Floor) of {s.ToString()}");
            }
        }

        public List<Area> GetSubAreas(in Area area)
        {
            var floor = level.GetUnder(area);
            var results = new List<Area>();

            foreach (var x in ..floor.GetLength(0))
                foreach (var y in ..floor.GetLength(1))
                    if (floor[x, y].lvlId > 0)
                        results.Add(areas[floor[x, y].lvlId]);

            return results;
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

        public static bool operator ==(in Floor a, in Floor b) =>
            a.level == b.level && a.areas.SequenceEqual(b.areas);

        public static bool operator !=(in Floor a, in Floor b) =>
            a.level != b.level || !a.areas.SequenceEqual(b.areas);
    }
}
