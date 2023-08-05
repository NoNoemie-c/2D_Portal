using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;
using Unity.PerformanceTesting;

namespace portalBan
{
    public class Map
    {
        private List<char[]> _floors;

        public Area Root;

        public int currentId = -1;
        public static int encodingVersion = 9;

        public Floor? currentFloor { get; private set; }
        public Floor? underFloor { get; private set; }

        public int FloorCount => _floors.Count;

        public Map(in ReadOnlySpan<char> s) // string* => better perf
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was empty lol wat");

            var S = s.Split();
            try
            {
                Root = new Area(s[S[0]][1..^1]);
            } 
            catch (Exception e)
            {
                throw new Exception($"{e}\n ocurred during parsing (to Area) of {S[0]}");
            }
           
            _floors = new();
            foreach (var r in S.Skip(1))
            {
                var str = s[r];
                _floors.Add((str.EndsWith("}}")? str[1..^1] : str).ToArray());
            }
        }
        public Map()
        {
            _floors = new List<char[]>();
            Root = new Area("", (0, 0).v(), (20, 20).v(), false, new Tile(new Face(true, true, true, false, Portal.New), true), 
            new Dictionary<int, PortalType>{{1, new PortalType(1, "D28C3EFF".ToColor(), 2, 0, 0)}, {2, new PortalType(2, "5186D0FF".ToColor(), 1, 0, 0)}});
        }

        private Floor setCurrent(in Floor current, in Floor? under)
        {
            currentFloor = current;
            underFloor = under;

            return current;
        }

        public Floor Next() 
        {   
            currentId += (currentId == _floors.Count - 1)? -1 : 1;

            return setCurrent(new Floor(_floors[currentId]), currentFloor);
        }

        public Floor Prev() 
        {   
            currentId += (currentId == 0)? 0 : -1;

            return setCurrent(new Floor(_floors[currentId]), currentId == 0? null : new Floor(_floors[currentId - 1]));
        }

        public Floor Add(in Floor floor) 
        {
            _floors.Add(floor.ToString().ToCharArray());

            return floor;
        }
        public Floor Add(in Level level, Dictionary<int, Area> areas) 
        {
            Floor floor = new Floor(level, areas);

            _floors.Add(floor.ToString().ToCharArray());

            return floor;
        }
        public Floor Add(in ReadOnlySpan<char> floor) 
        {
            _floors.Add(floor.ToArray());

            return new Floor(floor);
        }

        public Floor Get(int i) => 
            new Floor(_floors[i]);

        public void Update(in ReadOnlySpan<char> s) 
        {
            _floors[currentId] = s.ToArray();

            currentFloor = new Floor(s);
        }
        public void Update(in Floor f) 
        {
            _floors[currentId] = f.ToString().ToCharArray();

            currentFloor = f;
        }

        public void UpdateArea(int i, string s) 
        {
            if (currentId == 0)
                Root = new Area(s);
            else
            {   
                underFloor = new Floor(_floors[currentId - 1]).Do(x => x.areas[i] = new Area(s));
                _floors[currentId - 1] = underFloor.ToString().ToCharArray();
            }
        }
        public void UpdateArea(int i, in Area a) 
        {
            if (currentId == 0)
                Root = a;
            else
            {   
                var f = new Floor(_floors[currentId - 1]);
                var areas = f.areas;
                areas[i] = a;
                _floors[currentId - 1] = (underFloor = new Floor(f.level, areas)).ToString().ToCharArray();
            }
        }

        public void Remove() => 
            _floors.RemoveAt(currentId --);

        public override string ToString() 
        {
            var sb = new StringBuilder();

            sb.Append("{");
            Root.Compile(sb);
            sb.Append("}");

            foreach (char[] floor in _floors) {
                sb.Append(";{");
                sb.Append(floor);
                sb.Append("}");
            }

            return sb.ToString();
        }

        public Area ResizeRoot()
        {
            var objs = Get(0).level.objs;
            int sx = 0, sy = 0, ex = objs.GetLength(0), ey = objs.GetLength(1);

            bool check(TileStack l) =>
                l.stack.Count == 0;

            for (int x = 0; x < ex; x ++)
                if (!Array.TrueForAll(objs.GetColumn(x), check )) 
                {
                    sx = x;
                    break;
                }
            for (int y = 0; y < ey; y ++)
                if (!Array.TrueForAll(objs.GetRow(y), check )) 
                {
                    sy = y;
                    break;
                }
            for (int x = ex - 1; x >= 0; x --)
                if (!Array.TrueForAll(objs.GetColumn(x), check )) 
                {
                    ex = x + 1;
                    break;
                }
            for (int y = ey - 1; y >= 0; y --)
                if (!Array.TrueForAll(objs.GetRow(y), check )) 
                {
                    ey = y + 1;
                    break;
                }

            return Root = new 
            (
                Root.name, 
                (sx, sy).v(),
                (ex, ey).v(),
                Root.completed,
                Root.reward,
                Root.portals
            );
        }
    }
}
