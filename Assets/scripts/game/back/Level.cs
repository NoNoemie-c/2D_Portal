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
        public Dictionary<int, Tile>[,] objs;
        public UnderTile[,] under;

        public static Level New
        {
            get => 
                new Level( 
                    Enumerable.Range(0, 20 * 20).Select(a => new Dictionary<int, Tile>()).ToArray2D(20), 
                    Enumerable.Range(0, 20 * 20).Select(a => new UnderTile(new Portal(0))).ToArray2D(20)
                );
        }
    
        public Level(string s) 
        {
            if (string.IsNullOrEmpty(s))
                throw new ArgumentNullException("s was empty lol wat");

            string[] Objs = s.Split(';', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
            int w = int.Parse(Objs[0]), h = int.Parse(Objs[1]);
            objs = new Dictionary<int, Tile>[w, h];
            under = new UnderTile[w, h];

            Objs = Objs[2..];
            for (int i = 0; i < Objs.Length; i += 1) 
            {
                int x = Mathf.FloorToInt((float) i / objs.GetLength(1)), y = i % objs.GetLength(1);

                if (x >= objs.GetLength(0) || y >= objs.GetLength(1))
                    break;

                objs[x, y] = new Dictionary<int, Tile>();
                string[] tiles = Objs[i].Split(',', StringSplitOptions.RemoveEmptyEntries, ('{', '}')).ToArray();
                
                under[x, y] = new UnderTile(tiles[0]);

                foreach (string tile in tiles.Skip(1))
                    objs[x, y].Add(objs[x, y].FirstAvailableIndex(), new Tile(tile));
            }
        }
        public Level(Dictionary<int, Tile>[,] objs, UnderTile[,] under) =>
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
                    foreach (KeyValuePair<int, Tile> pair in objs[x, y]) 
                    {
                        pair.Value.Compile(sb);
                        sb.Append(",");
                    }
                    sb.Remove(sb.Length-1, 1); // optimize for lvl size
                    sb.Append(";");
                }
            sb.Remove(sb.Length-1, 0); // optimize for lvl size
        }

        public Dictionary<int, Tile>[,] GetObjs(Area area)
        {
            Dictionary<int, Tile>[,] result = new Dictionary<int, Tile>[area.Max.x - area.Min.x, area.Max.y - area.Min.y];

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

        public static void resize(ref Dictionary<int, Tile>[,] grid, ref UnderTile[,] underGrid, int minX = -1, int minY = -1, int maxX = -1, int maxY = -1) 
        {
            int sx = 0, sy = 0, ex = grid.GetLength(0), ey = grid.GetLength(1);

            bool check(Dictionary<int, Tile> l) 
            {
                if (l == null)
                    l = new Dictionary<int, Tile>();

                return l.Count == 0;
            }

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

            Dictionary<int, Tile>[,] newGrid = new Dictionary<int, Tile>[ex - sx, ey - sy];
            UnderTile[,] newUnderGrid = new UnderTile[ex - sx, ey - sy];
            for (int x = 0; x < newGrid.GetLength(0); x++)
                for (int y = 0; y < newGrid.GetLength(1); y++) 
                {
                    newGrid[x, y] = new Dictionary<int, Tile>(grid[x + sx, y + sy]);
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
                a.objs.GetAllIndices().All(v => a.objs[v.x, v.y].SequenceEqual(b.objs[v.x, v.y]));

        public static bool operator !=(Level a, Level b) =>
            a.objs.GetLength(0) != b.objs.GetLength(0) || a.objs.GetLength(1) != b.objs.GetLength(1) ||
                a.under.GetAllIndices().Any(v => a.under[v.x, v.y] != b.under[v.x, v.y]) ||
                a.objs.GetAllIndices().Any(v => !a.objs[v.x, v.y].SequenceEqual(b.objs[v.x, v.y]));
    }
}
