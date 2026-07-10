using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using sfx;
using Mono.Cecil.Cil;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using UnityEditor.Experimental.GraphView;
using Codice.ThemeImages;

// reward editor & level preview & opti

namespace portalBan
{
    public static class MoveResolverV2
    {
        private static TileStack[,] grid, nextGrid;
        private static bool[,] conflict;
        static Dictionary<Portal, List<Move>> exits;
        static Stack<Movement[]> possibilties; 

        #region utility
        static void moveT(in Movement m, bool anim = false)
        {
            addT(m.end.next.pos.V2(), getT(m.start.pos).rotate(m.rotation));
            removeT(m.start.pos);

            Debug.Log($"{(anim ? "anim" : "tempMove")} : {m}");
        }

        static void addT(in Vector2Int pos, in Tile t) =>
            nextGrid[pos.x, pos.y].stack.Lower().Add(grid[pos.x, pos.y].stack.FirstAvailableIndex(), t);

        static void removeT(in Vector3Int pos) =>
            nextGrid[pos.x, pos.y].stack.Remove(pos.z);

        static ref TileStack getTList(in Vector2Int pos) =>
            ref grid[pos.x, pos.y];
        static Tile getT(Vector3Int pos) =>
            grid[pos.x, pos.y].stack[pos.z];
        
        static bool canEnter(Movement M) =>
            getTList(M.end.pos.V2()).AllFacesInDir(M).All(f => f.Value.IsEnterable || f.Value.IsPushable || f.Value.CurrentPortal != default);
        #endregion utility

        Dictionary<Movement, bool> seen; // transform the movement list into ones that take the portals into account
        static IEnumerable<Movement> transform(IEnumerable<Movement> M) {
            seen.Clear();

            IEnumerable<Movement> iter(Movement m) {
                if (seen.ContainsKey(m))
                    return new List<Movement>() {M}; //loop (right now does pushthru, later we might want aleph0-portals)
                else {
                    seen.Add(m, true);
                    return getTList(m.end.next.pos.V2()).AllFacesInDir(m).SelectMany(
                        f => f.Value.CurrentPortal == default ? meta.Single(m) :
                            exits[f.Value.CurrentPortal].Select(e => new Movement(m.start, e)) 
                    ).SelectMany(iter);
                }
            }

            return M.SelectMany(iter);
        }

        private static IEnumerable<(bool, Movement)> Try(IEnumerable<Movement> moves)
        {
            if (moves.IsEmpty()) return Enumerable<(bool, Movement)>.Empty();

            var can = transform(moves);
            var dict = can.Select(x => (true, x));

            grid.SelectInto(_ => false, conflict);
            grid.CloneInto(nextGrid);
            // could be faster by having can be an enum array and writing wether 1 movement passes ,   or 0
            can.Foreach(x => can.Foreach(y =>
            { if (x.flat != y.flat && x.end.pos == y.end.pos) conflict[x.end.pos.x, x.end.pos.y] = true; }));
            can = can.Where(x =>
            {
                bool b = canEnter(x) && !conflict[x.end.pos.x, x.end.pos.y];
                if (!b) dict[x] = false;
                return b;
            }).ToList();

            var nextMoves = new List<Movement>();
            Dictionary<Movement, bool> d;
            void consider(IEnumerable<Movement> m) {
                nextMoves.AddRange(m);
                alternative.Push(prev, m);
            }

            can.Foreach(M => moveT(M));
            prev = Movement.zero;
            can.Foreach(M => moveT(-M)); // backtrack
            can.Foreach(M =>
            {
                if (getT(M.start.pos).faces[M.start.dir].CurrentPortal.IsPortal())
                    ;//eat
                consider(getTList(M.end.next.pos.V2()).AllFacesInDir(M).SelectMany(face => face.Value.IsPushable ? meta.Single(M.next) : meta.Empty<Movement>()));
                if (getTList(M.end.pos.V2()).AllFacesInDir(-M).All(face => face.Value.IsPushable))
                    consider(new List<Movement>() { new(M.start, -M.end) });
                nextMoves.AddRange(getTList(M.prev.start.pos.V2()).AllFacesInDir(M.prev).SelectMany(face => face.Value.IsPullable? meta.Single(M.prev) : meta.Empty<Movement>())); // pas prev, calculer

                moveT(M);
            });

            nextGrid.CloneInto(Grid);
            do
            {
                d = Try(nextMoves);
                nextMoves = nextMoves.SelectMany(x =>
                    d[x] ? meta.Single(x) : alternative.ContainsKey(x) ? alternative[x] : meta.Empty<Movement>()).ToList();
            }
            while (d.All(x => x.Value));

            return dict.Select((b, p) => b && next[p].All(x => d[x]));
        }

        static void findPortals() {
            foreach (int x in ..grid.GetLength(0))
                foreach (int y in ..grid.GetLength(1))
                    foreach (var t in grid[x, y].stack)
                        foreach (Vector2Int v in Coords.Dirs) {
                            var p = t.Value.faces[v].CurrentPortal;
                            if (p.IsPortal())
                                if (exits.ContainsKey(p))
                                    exits.Add(p, new List<Move>(){new ((x, y, t.Key).v(), v)});
                                else
                                    exits[p].Add(new((x, y, t.Key).v(), v));
                        }
        }
    
        public static IEnumerable<Movement> Execute(Vector2Int dir, TileStack[,] grid) {
            seen = new ();
            MoveResolverV3.grid = grid;
            findPortals();
            grid.CloneInto(nextGrid);
            var moves = grid.Enum().Where(vt => vt.Item2.isPlayer).Select(vt => Movement.Simple(vt.Item1, dir));

            var d = Try(moves);

            return d.Where(x => x.Item1).Select(x => x.Item2);
        }
    }
}