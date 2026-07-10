using UnityEngine;
using System.Collections.Generic;
using System.Linq;

// reward editor & level preview & opti

namespace portalBan
{
    public static class Extensions
    {
        public static IEnumerable<(Vector3Int, Tile)> Enum(this TileStack[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
                for (int j = 0; j < matrix.GetLength(1); j++)
                    foreach (var t in matrix[i, j].stack)
                        yield return ((i, j, t.Key).v(), t.Value);
        }

        public static void CloneInto(this TileStack[,] a, TileStack[,] b) {
            for (int i = 0; i < matrix.GetLength(0); i++)
                for (int j = 0; j < matrix.GetLength(1); j++)
                    if (a[i, j] != b[i, j])
                        b[i, j] = new TileStack(a[i, j]);
        }
    }
}