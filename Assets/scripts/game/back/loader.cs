using System.Collections.Generic;
using System.Text;
using UnityEngine;
using System;

namespace portalBan
{
    public static class loader
    {
        public static string save() 
        {
            //resize(ref grid, ref underGrid);

            return Main.map.ToString();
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
    }
}