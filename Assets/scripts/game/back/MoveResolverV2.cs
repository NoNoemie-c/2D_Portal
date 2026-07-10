/* using UnityEngine;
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
    // most of these classes should be ref structs for stackallocation (instead of classes, use function injection, and instantiate 1 of each type, then copy each as needed)
    public static class MoveResolverV2
    {
        private static TileStack[,] grid, nextGrid;
        private static bool[,] conflict;
        static Dictionary<Portal, List<Move>> exits;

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

        static IEnumerable<Movement> transform(Movement M) {
            Dictionary<Movement, bool> seen = new();

            IEnumerable<Movement> iter(Movement m) {
                if (seen.ContainsKey(m))
                    return new List<Movement>() {M};
                else {
                    seen.Add(m, true);
                    return getTList(m.end.next.pos.V2()).AllFacesInDir(m).SelectMany(
                        f => f.Value.CurrentPortal == default ? meta.Single(m) :
                            exits[f.Value.CurrentPortal].Select(e => new Movement(m.start, e)) 
                    ).SelectMany(iter);
                }
            }

            return iter(M);
        }

        private static Dictionary<Movement, bool> Try(IEnumerable<Movement> moves)
        {
            if(moves.IsEmpty()) return new ();

            var can = moves.SelectMany(transform);
            Dictionary<Movement, bool> dict = new(can.Select(x => KeyValuePair.Create(x, true)));

            conflict = grid.Select(_ => false);
            nextGrid = grid.clone();
            can.Foreach(x => can.Foreach(y =>
            { if (x.flat != y.flat && x.end.pos == y.end.pos) conflict[x.end.pos.x, x.end.pos.y] = true; }));
            can = can.Where(x =>
            {
                bool b = canEnter(x) && !conflict[x.end.pos.x, x.end.pos.y];
                if (!b) dict[x] = false;
                return b;
            }).ToList();

            var nextMoves = new List<Movement>();
            Dictionary<Movement, IEnumerable<Movement>> alternative = new();
            Dictionary<Movement, bool> d;
            Movement prev;
            void consider(IEnumerable<Movement> m) {
                if (prev == Movement.zero)
                    nextMoves.AddRange(m);
                else 
                    alternative.Add(prev, m);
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

            grid = nextGrid.clone();
            do
            {
                d = Try(nextMoves);
                nextMoves = nextMoves.SelectMany(x =>
                    d[x] ? meta.Single(x) : alternative.ContainsKey(x) ? alternative[x] : meta.Empty<Movement>()).ToList();
            }
            while (d.All(x => x.Value));

            foreach (var p in dict) {
                dict[p] = dict[p] && next[p].All(x => d[x]);
            }

            return dict;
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
            MoveResolverV2.grid = grid;
            findPortals();
            nextGrid = grid.clone();
            var moves = grid.Enum().SelectMany(vt => vt.Item2.isPlayer? meta.Single(Movement.Simple(vt.Item1, dir)) : meta.Empty<Movement>());

            var d = Try(moves);

            return d.Where(x => x.Value).Select(x => x.Key);
        }
    }
} */