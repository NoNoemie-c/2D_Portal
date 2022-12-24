using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;
using System;
using System.Linq;

namespace portalBan 
{
    public struct Level
    {
        public TileStack[,] objs;
        public UnderTile[,] under;

        private static Level? _new;
        public static Level New
        {
            get => 
                _new ?? (_new = new Level( 
                    Enumerable.Range(0, 20 * 20).Select(a => new TileStack(new Dictionary<int, Tile>())).ToArray2D(20), 
                    Enumerable.Range(0, 20 * 20).Select(a => new UnderTile(new Portal(0))).ToArray2D(20)
                )).Value;
        }
    
        public Level(in ReadOnlySpan<char> s) 
        {
            if (s.Length == 0)
                throw new ArgumentNullException("s was empty lol wat");

            var Objs = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}'));
            int w = int.Parse(s[Objs[0]]), h = int.Parse(s[Objs[1]]);
            objs = new TileStack[w, h];
            under = new UnderTile[w, h];

            Objs = Objs[2..];
            for (int i = 0; i < Objs.Length; i += 1) 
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
        public Level(TileStack[,] objs, UnderTile[,] under) =>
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

        public TileStack[,] GetObjs(Area area)
        {
            TileStack[,] result = new TileStack[area.Max.x - area.Min.x, area.Max.y - area.Min.y];

            for (int x = 0; x < area.Max.x - area.Min.x; x++)
                for (int y = 0; y < area.Max.y - area.Min.y; y++)
                    result[x, y] = new(objs[x + area.Min.x, y + area.Min.y]);

            return result;
        }

        public UnderTile[,] GetUnder(Area area)
        {
            UnderTile[,] result = new UnderTile[area.Max.x - area.Min.x, area.Max.y - area.Min.y];

            for (int x = 0; x < area.Max.x - area.Min.x; x++)
                for (int y = 0; y < area.Max.y - area.Min.y; y++)
                    result[x, y] = under[x + area.Min.x, y + area.Min.y];

            return result;
        }

        public static void resize(ref TileStack[,] grid, ref UnderTile[,] underGrid, int minX = -1, int minY = -1, int maxX = -1, int maxY = -1) 
        {
            int sx = 0, sy = 0, ex = grid.GetLength(0), ey = grid.GetLength(1);

            bool check(TileStack l) =>
                l.stack.Count == 0;

            for (int x = 0; x < ex; x ++)
                if (x == minX || !Array.TrueForAll(grid.GetColumn(x), t => check(t))) 
                {
                    sx = x;
                    break;
                }
            for (int y = 0; y < ey; y ++)
                if (y == minY || !Array.TrueForAll(grid.GetRow(y), t => check(t))) 
                {
                    sy = y;
                    break;
                }
            for (int x = ex - 1; x >= 0; x --)
                if (x == maxX || !Array.TrueForAll(grid.GetColumn(x), t => check(t))) 
                {
                    ex = x + 1;
                    break;
                }
            for (int y = ey - 1; y >= 0; y --)
                if (y == maxY || !Array.TrueForAll(grid.GetRow(y), t => check(t))) 
                {
                    ey = y + 1;
                    break;
                }

            TileStack[,] newGrid = new TileStack[ex - sx, ey - sy];
            UnderTile[,] newUnderGrid = new UnderTile[ex - sx, ey - sy];
            for (int x = 0; x < newGrid.GetLength(0); x++)
                for (int y = 0; y < newGrid.GetLength(1); y++) 
                {
                    newGrid[x, y] = new TileStack(grid[x + sx, y + sy]);
                    newUnderGrid[x, y] = underGrid[x + sx, y + sy];
                }

            grid = newGrid;
            underGrid = newUnderGrid;
        }

        public Level Resize(Area area) 
        {
            resize(ref objs, ref under, area.Min.x, area.Min.y, area.Max.x, area.Max.y);
            return this;
        }
        public Level Resize() 
        {
            resize(ref objs, ref under);
            return this;
        }

        public static bool operator ==(Level a, Level b) =>
            a.objs.GetLength(0) == b.objs.GetLength(0) && a.objs.GetLength(1) == b.objs.GetLength(1) &&
                a.under.GetAllIndices().All(v => a.under[v.x, v.y] == b.under[v.x, v.y]) &&
                a.objs.GetAllIndices().All(v => a.objs[v.x, v.y].stack.SequenceEqual(b.objs[v.x, v.y].stack));

        public static bool operator !=(Level a, Level b) =>
            a.objs.GetLength(0) != b.objs.GetLength(0) || a.objs.GetLength(1) != b.objs.GetLength(1) ||
                a.under.GetAllIndices().Any(v => a.under[v.x, v.y] != b.under[v.x, v.y]) ||
                a.objs.GetAllIndices().Any(v => !a.objs[v.x, v.y].stack.SequenceEqual(b.objs[v.x, v.y].stack));
    }
}
