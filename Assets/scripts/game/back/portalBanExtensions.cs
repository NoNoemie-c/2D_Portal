
using System;
using System.Collections.Generic;
using UnityEngine;

namespace portalBan
{
    public static class portalBanExtensions
    {
        public static TileStack[,] clone(this TileStack[,] list) 
        {
            if (list is null)
                throw new ArgumentNullException("list", "tried to clone a null grid");

            int w = list.GetLength(0), h = list.GetLength(1);

            var clone = new TileStack[w, h];

            foreach (int i in ..w)
                foreach (int j in ..h)
                    clone[i, j] = new(list[i, j]);

            return clone;
        }

        public static List<Vector3Int> GetAllPlayers(this TileStack[,] grid) 
        {
            if (grid is null)
                throw new ArgumentNullException(nameof(grid));

            var result = new List<Vector3Int>();

            int w = grid.GetLength(0), h = grid.GetLength(1);

            foreach (int x in ..w)
                foreach (int y in ..h)
                    foreach (var z in ..grid[x, y].stack.Count)
                        if (grid[x, y].stack[z].isPlayer)
                            result.Add((x, y, z).v());

            return result;
        }
    }
}