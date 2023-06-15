using System;
using System.Collections.Generic;
using System.Linq;
using Codice.CM.SEIDInfo;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

namespace portalBan 
{
public static class Solver
{
    public static void SolveInto(this (TileStack[,] grid, UnderTile[,] under, Dictionary<int, PortalType> portals) level, List<List<IEnumerable<Movement>>> output)
    {
        if (output is null)
            throw new ArgumentNullException(nameof(output));

        var states = new List<TileStack[,]>();

        _solve(level, output);

        void _solve((TileStack[,] grid, UnderTile[,] under, Dictionary<int, PortalType> portals) level, List<List<IEnumerable<Movement>>> output)
        {
            foreach (Vector2Int v in Coords.Dirs)
            {
                var m = level.grid.GetAllPlayers().Select(x => Movement.Simple(new Move(x, v)));
                if (MoveResolver.Try(m, out _, ref level.grid, out _))
                {
                    states.Add(level.grid);
                    //output.Add(m);
                    level.SolveInto(output);
                }
            }
        }
    }
}
} 