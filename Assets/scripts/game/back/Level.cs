using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public readonly struct Level
    {
        public readonly TileStack[,] objs;
        public readonly UnderTile[,] under;

        private static Level? _new;
        public static Level New 
        {
            get 
            {
                if (_new is not null)
                    return _new.Value;

                var ie = Enumerable.Range(0, 20 * 20).Select(a => new TileStack(new Dictionary<int, Tile>()));

                var objs = ie.ToArray2D(20);
                var under = ie.Select(a => new UnderTile(Portal.New)).ToArray2D(20);

                var l =  new Level(ref objs, ref under);

                _new = l; 
                return l;
            }
        }
    
        public Level(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was empty lol wat");

            var Objs = s.Split();
            int w = int.Parse(s[Objs[0]]), h = int.Parse(s[Objs[1]]);
            objs = new TileStack[w, h];
            under = new UnderTile[w, h];

            Objs.RemoveRange(0, 2);
            for (int i = 0; i < Objs.Count; i += 1) 
            {
                int x = Mathf.FloorToInt((float) i / objs.GetLength(1)), y = i % objs.GetLength(1);

                if (x >= objs.GetLength(0) || y >= objs.GetLength(1))
                    break;

                objs[x, y] = new TileStack(new Dictionary<int, Tile>());
                var sI = s[Objs[i]];
                var tiles = sI.Split(',', StringSplitOptions.RemoveEmptyEntries, ('{', '}'));
                
                under[x, y] = new UnderTile(sI[tiles[0]]);

                foreach (var tile in tiles.Skip(1))
                    objs[x, y].stack.Add(objs[x, y].stack.FirstAvailableIndex(), new Tile(sI[tile]));
            }
        }
        public Level(ref TileStack[,] objs, ref UnderTile[,] under) =>
            (this.objs, this.under) = (objs.clone(), under);

        public void Compile(StringBuilder sb)  
        {
            if (objs is null)
                return;

            sb.Append(objs.GetLength(0));
            sb.Append(";");
            sb.Append(objs.GetLength(1));
            sb.Append(";");
            for (int x = 0; x < objs.GetLength(0); x ++)
                for (int y = 0; y < objs.GetLength(1); y ++) 
                {
                    under[x, y].Compile(sb);
                    sb.Append(",");
                    foreach (KeyValuePair<int, Tile> pair in objs[x, y].stack) 
                    {
                        pair.Value.Compile(sb);
                        sb.Append(",");
                    }
                    sb.Remove(sb.Length-1, 1); // optimize for lvl size
                    sb.Append(";");
                }
            sb.Remove(sb.Length-1, 0); // optimize for lvl size
        }

        public TileStack[,] GetObjs(in Area area)
        {
            TileStack[,] result = new TileStack[area.Max.x - area.Min.x, area.Max.y - area.Min.y];

            for (int x = 0; x < area.Max.x - area.Min.x; x++)
                for (int y = 0; y < area.Max.y - area.Min.y; y++)
                    result[x, y] = new(objs[x + area.Min.x, y + area.Min.y]);

            return result;
        }

        public UnderTile[,] GetUnder(in Area area)
        {
            UnderTile[,] result = new UnderTile[area.Max.x - area.Min.x, area.Max.y - area.Min.y];

            for (int x = 0; x < area.Max.x - area.Min.x; x++)
                for (int y = 0; y < area.Max.y - area.Min.y; y++)
                    result[x, y] = under[x + area.Min.x, y + area.Min.y];

            return result;
        }

        private Level _resize(int minX = -1, int minY = -1, int maxX = -1, int maxY = -1) 
        {
            int sx = 0, sy = 0, ex = objs.GetLength(0), ey = objs.GetLength(1);

            bool check(TileStack l) =>
                l.stack.Count == 0;

            for (int x = 0; x < ex; x ++)
                if (x == minX || !Array.TrueForAll(objs.GetColumn(x), t => check(t))) 
                {
                    sx = x;
                    break;
                }
            for (int y = 0; y < ey; y ++)
                if (y == minY || !Array.TrueForAll(objs.GetRow(y), t => check(t))) 
                {
                    sy = y;
                    break;
                }
            for (int x = ex - 1; x >= 0; x --)
                if (x == maxX || !Array.TrueForAll(objs.GetColumn(x), t => check(t))) 
                {
                    ex = x + 1;
                    break;
                }
            for (int y = ey - 1; y >= 0; y --)
                if (y == maxY || !Array.TrueForAll(objs.GetRow(y), t => check(t))) 
                {
                    ey = y + 1;
                    break;
                }

            TileStack[,] newGrid = new TileStack[ex - sx, ey - sy];
            UnderTile[,] newUnderGrid = new UnderTile[ex - sx, ey - sy];
            for (int x = 0; x < newGrid.GetLength(0); x++)
                for (int y = 0; y < newGrid.GetLength(1); y++) 
                {
                    newGrid[x, y] = new TileStack(objs[x + sx, y + sy]);
                    newUnderGrid[x, y] = under[x + sx, y + sy];
                }

            return new Level(ref newGrid, ref newUnderGrid);
        }

        public Level Resize(in Area area) => 
            _resize(area.Min.x, area.Min.y, area.Max.x, area.Max.y);
        public Level Resize() => 
            _resize();

        public static bool operator ==(in Level a, in Level b) =>
            a.objs.GetLength(0) == b.objs.GetLength(0) && a.objs.GetLength(1) == b.objs.GetLength(1) &&
                a.under.ToIEnumerable().SequenceEqual(b.under.ToIEnumerable()) &&
                a.objs.ToIEnumerable().SequenceEqual(b.objs.ToIEnumerable());

        public static bool operator !=(Level a, Level b) =>
            a.objs.GetLength(0) != b.objs.GetLength(0) || a.objs.GetLength(1) != b.objs.GetLength(1) ||
                !a.under.ToIEnumerable().SequenceEqual(b.under.ToIEnumerable()) ||
                !a.objs.ToIEnumerable().SequenceEqual(b.objs.ToIEnumerable());
    }
}
