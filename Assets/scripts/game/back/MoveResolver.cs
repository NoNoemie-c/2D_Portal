using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using sfx;

namespace portalBan
{
    // most of these classes should be ref structs for stackallocation (instead of classes, use function injection, and instantiate 1 of each type, then copy each as needed)
    public static class MoveResolver
    {
        #region dependency
        public abstract class Dependency
        {
            public Movement move;
            public Dependency next => Clone().Do(x => x.move = x.move.next);
            public List<Wrapper<Dependency>> conditions;
            public bool implied = false;

            public abstract bool isValid();
            public abstract Dependency Clone();
            public abstract Dependency Clone(Func<Wrapper<Dependency>, Wrapper<Dependency>> f);
            public abstract Dependency Clone(Action<Dependency> a);
            public abstract bool isFinishedValid();

            public void putIn(List<List<Movement>> l, int depth) 
            {
                if (!isFinishedValid())
                    return;

                while (l.Count <= depth)
                    l.Add(new List<Movement>());

                if (this is not OrDependency)
                    l[depth].Add(move);

                if (!implied)
                    conditions.ForEach(w => w.content.putIn(l, depth + (this is OrDependency? 0 : 1)));
            }

            public static Dependency operator -(Dependency d) =>
                d.Clone().Do(x => x.move = -x.move);
        }

        public sealed class AndDependency : Dependency
        {
            public AndDependency(in Movement move, List<Wrapper<Dependency>> conditions) =>
                (this.move, this.conditions) = (move, new List<Wrapper<Dependency>>(conditions.Contains(null)? 
                    throw new NullReferenceException("tried to put a null in andDependency constuctor") : conditions));
            public AndDependency(in Movement move) =>
                (this.move, this.conditions) = (move, new List<Wrapper<Dependency>>());

            public override bool isValid() =>
                conditions.All(x => x is null? throw new NullReferenceException("conds == nul ? wtf") : x.content.isValid());

            public override Dependency Clone(Func<Wrapper<Dependency>, Wrapper<Dependency>> f) => 
                new AndDependency(move, conditions.Select(x => 
                    f(new Wrapper<Dependency>(x.content.Clone(f)))).ToList());
            public override Dependency Clone(Action<Dependency> a) 
            {
                var d = Clone();
                a(d);
                return d;
            }
            public override Dependency Clone() => 
                new AndDependency(move, conditions.Select(x =>
                    new Wrapper<Dependency>(x.content.Clone())).ToList());

            public override bool isFinishedValid() =>
                conditions.All(x => x.content.isFinishedValid());

            public override string ToString() 
            {
                string s = $"{move} and:{{";

                s += conditions.Select(x => $"{x.content}, ").Aggregate();

                if (conditions.Count > 0)
                    s = s[..^2];

                return s + $"}} {isValid()}";
            }
        }

        public sealed class OrDependency : Dependency
        {
            public OrDependency(List<Wrapper<Dependency>> conditions) =>
                (this.move, this.conditions) = (Movement.zero, new List<Wrapper<Dependency>>(conditions.Contains(null)? 
                    throw new NullReferenceException("tried to put a null in orDependency constuctor") : conditions));
            
            public override bool isValid() =>
                conditions.Any(x => x.content.isValid());

            public override Dependency Clone(Func<Wrapper<Dependency>, Wrapper<Dependency>> f) => 
                new OrDependency(conditions.Select(x => 
                    f(new Wrapper<Dependency>(x.content.Clone(f)))).ToList());
            public override Dependency Clone(Action<Dependency> a) 
            {
                var d = Clone();
                a(d);
                return d;
            }
            public override Dependency Clone() => 
                new OrDependency(conditions.Select(x =>
                    new Wrapper<Dependency>(x.content.Clone())).ToList());

            public override bool isFinishedValid() =>
                conditions.Count == 0 || conditions.Any(x => x.content.isFinishedValid());

            public override string ToString() 
            {
                string s = $"{move} or:{{";

                s += conditions.Select(x => $"{x.content}, ").Aggregate();

                if (conditions.Count > 0)
                    s = s[..^2];

                return s + $"}} {isValid()}";
            }
        }

        public sealed class InvalidMove : Dependency
        {
            public InvalidMove() =>
                move = Movement.zero;

            public override Dependency Clone(Func<Wrapper<Dependency>, Wrapper<Dependency>> f) => 
                this;
            public override Dependency Clone(Action<Dependency> f) => 
                this;
            public override Dependency Clone() => 
                this;

            public override bool isValid() =>
                false;

            public override bool isFinishedValid() =>
                false;

            public override string ToString() => 
                " ! ";
        }
        #endregion dependency
        
        private static BinaryTree<possibility> possibilities;
        private static bool[] current;
        private static Movement[] anims;
        private static TileStack[,] grid;
        private static Dictionary<(int, Movement), bool> outcomes;

        private struct possibility 
        {
            public TileStack[,] tempGrid;
            public List<Wrapper<Dependency>> moves;
            public List<Wrapper<Dependency>> rootMoves;

            public Wrapper<Dependency> validator;

            public List<Sfx> soundQueue;

            private List<Movement> anims;

            public List<Vector3Int> ToRemove;

            #region utility
            private void moveT(in Movement m, bool anim = false) 
            {
                setT(m.end.next.pos.V2(), getT(m.start.pos).rotate(m.rotation));

                Debug.Log($"{(anim? "anim" : "tempMove")} : {m}");
                ToRemove.Add(m.start.pos);

                if (anim)
                    anims.Add(m);
            }
            
            private readonly void setT(in Vector2Int pos, in Tile t) => 
                tempGrid[pos.x, pos.y].stack.Lower().Add(tempGrid[pos.x, pos.y].stack.FirstAvailableIndex(), t);

            private readonly void removeT(in Vector3Int pos) =>
                tempGrid[pos.x, pos.y].stack.Remove(pos.z);

            private void UpdateRemoves()
            {
                foreach (var rem in ToRemove)
                    removeT(rem);
                foreach (var pos in ToRemove.Distinct())
                    tempGrid[pos.x, pos.y].stack.Lower();
                ToRemove.Clear();
            }
                
            private ref TileStack getTList(in Vector2Int pos) => 
                ref tempGrid[pos.x, pos.y];
            private Tile getT(Vector3Int pos) => 
                tempGrid[pos.x, pos.y].stack[pos.z];
                
            private List<Movement> GetAll(Portal p) 
            {
                var result = new List<Movement>();

                foreach (int x in ..tempGrid.GetLength(0))
                    foreach (int y in ..tempGrid.GetLength(1))
                        foreach (var t in tempGrid[x, y].stack.Where(T => T.Value.hasPortal(p))) 
                            foreach (Vector2Int v in t.Value.getDirOf(p))
                                result.Add(Movement.Simple((x, y, t.Key).v(), v));
                                
                return result;
            }

            IEnumerable<Wrapper<Dependency>> getAllLeaves(Wrapper<Dependency> x) =>
                x.content.conditions.Count == 0?
                    new Wrapper<Dependency>[]{x} :
                    x.content.conditions.SelectMany( getAllLeaves );

            private List<Wrapper<Dependency>> Enter(in Face face, Movement M) 
            {
                var D = new List<Wrapper<Dependency>>();
                var exits = new List<Movement>();
                var next = default(Wrapper<Dependency>);
                var other = new possibility
                {
                    tempGrid = tempGrid.clone(),
                    ToRemove = new(),
                    soundQueue = new(soundQueue)
                }; // note : slide only covers 1 stacks

                soundQueue.Add(Sfx.Eat);
                            
                foreach (Movement m in GetAll(Main.portals[face.CurrentPortal.type].Enter()))
                {
                    var d = new Wrapper<Dependency>(new AndDependency(M.start & m.end));
                    D.Add(d);

                    if (!getT(m.end.pos).faces[-m.end.dir].IsPushable)
                        continue;
                    
                    exits.Add(m);
                    other.soundQueue.Add(Sfx.Slide);
                }
                
                other.rootMoves = rootMoves.Select( slide ).PrintAll(s => $"other.roootmoves {s}").ToList();// this : m, other : slide (m.start, -m.end)
                Wrapper<Dependency> slide(Wrapper<Dependency> x) =>
                    x.content.move == M? 
                        next = new(new OrDependency(
                            exits.Select(y => new Wrapper<Dependency>(new AndDependency(
                                M.start & new Move(y.end.pos, (0, 0).v()), 
                                new List<Wrapper<Dependency>>{new(new AndDependency(Movement.Simple(-y.end)))}))).ToList())) : 
                        new Wrapper<Dependency>(x.content.Clone( slide ));
                other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).PrintAll(s => $"other.moves {s}").ToList();// moves are the valid() leaves of rootMoves
                other.validator = next;
                
                ExpandTree(ref this, ref other); // slide
                    
                return D;
            }

            private List<Wrapper<Dependency>> Eat(in Face face, Movement M) 
            {
                var D = new List<Wrapper<Dependency>>();
                var exits = new List<Movement>();
                var next = default(Wrapper<Dependency>);
                var other = new possibility
                {
                    tempGrid = tempGrid.clone(),
                    ToRemove = new(),
                    soundQueue = new(soundQueue)
                }; // note : slide only covers 1 stacks

                soundQueue.Add(Sfx.Eat);
                            
                foreach (Movement m in GetAll(Main.portals[face.CurrentPortal.type].Enter()))
                {
                    var d = new Wrapper<Dependency>(new AndDependency((-M.start.next) & m.end));
                    D.Add(d);

                    if (!getT(m.end.pos).faces[-m.end.dir].IsPushable)
                        continue;
                    
                    exits.Add(m);
                    other.soundQueue.Add(Sfx.Slide);
                }
                
                other.rootMoves = rootMoves.Select( slide ).PrintAll(s => $"other.roootmoves {s}").ToList();// this : m, other : slide (m.start, -m.end)
                Wrapper<Dependency> slide(Wrapper<Dependency> x) =>
                    x.content.move == M? 
                        new (x.content.Clone(z => {z.conditions.Add(next = new(new OrDependency(
                            exits.Select(y => new Wrapper<Dependency>(new AndDependency(
                                (-M.start.next) & new Move(y.end.pos, (0, 0).v()), 
                                new List<Wrapper<Dependency>>{new(new AndDependency(Movement.Simple(-y.end)))}))).ToList())));})) : 
                        new Wrapper<Dependency>(x.content.Clone( slide ));
                other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).PrintAll(s => $"other.moves {s}").ToList();// moves are the valid() leaves of rootMoves
                other.validator = next;
                
                ExpandTree(ref this, ref other); // slide
                    
                return D;
            }
            #endregion utility

            private bool MoveTo(Wrapper<Dependency> dep, out Wrapper<Dependency> output)
            {
                Movement m = dep.content.move;
                output = new Wrapper<Dependency>(dep.content);

                if (!tempGrid.validId(m.end.next.pos.V2()))
                    goto invalid;

                Debug.Log($"MoveTo on {m}");

                if (m.end.dir == (0, 0).v())
                {
                    if (getTList(m.end.pos.V2()).stack.Count == 0)
                        // under exit, so try pulling thru portal
                        goto pullThenTrue;

                    // blocked under exit
                    goto invalid;
                }

                Tile startTile = getT(m.start.pos);
                var nextTiles = getTList(m.end.next.pos.V2());
                Dictionary<int, Face> f = nextTiles.AllFacesInDir(m);

                if (nextTiles.stack.Count == 0)
                    // pull
                    goto pullThenTrue;
                
                if (f.All(f0 => f0.Value.IsPushable || f0.Value.IsEnterable))
                {
                    // push
                    for (int i = 0; i < nextTiles.stack.Count; i++)
                    {
                        if (nextTiles.stack[i].faces[-m.end.dir].IsPushable)
                            output.content.conditions.Add(
                                new(new AndDependency(Movement.Simple(m.end.next.pos.Do(v => v.z = i), m.end.dir))));

                        soundQueue.Add(Sfx.Push);
                    }
                        
                    // pull
                    goto pullThenTrue;
                }

                // total failure -> blocked
                goto invalid;

                invalid:
                    output.content.conditions.Add(new(new InvalidMove()));

                    Debug.Log($"MoveTo failed : {output}");

                    soundQueue.Add(Sfx.Blocked);

                    return false;

                pullThenTrue:
                    if (tempGrid.validId(m.start.prev.pos.V2()))
                        foreach (int i in getTList(m.start.prev.pos.V2()).stack.Where(t3 => t3.Value.faces[m.start.dir].IsPullable).Select(x => x.Key)) // check portal too !!
                        {
                            rootMoves.Add(new(new AndDependency(
                                    Movement.Simple(m.prev.start.pos.Do(v => v.z = i), m.start.prev.dir), 
                                    new List<Wrapper<Dependency>> { output }
                                ).Do(x => x.implied = true)));

                            soundQueue.Add(Sfx.Pull);
                        }

                    Debug.Log($"MoveTo worked : {output}");

                    if (getT(m.start.pos).isPlayer)
                        soundQueue.Add(Sfx.Move); 

                    return true;
            }

            private Wrapper<Dependency> checkForPortal(Wrapper<Dependency> dep) // doesn't properly work when multiple protal at once (i have no idea whta this comment refers to lol)
            { 
                if (dep.content is OrDependency)
                {
                    dep.content.conditions = dep.content.conditions.Select( checkForPortal ).ToList();
                    return dep;
                }

                var output = new OrDependency(new List<Wrapper<Dependency>>());

                Movement m = dep.content.move;

                if (m.start.dir == Vector2Int.zero || m.end.dir == Vector2Int.zero)
                    return dep;

                TileStack nextTiles = getTList(m.end.next.pos.V2());
                Dictionary<int, Face> nextFaces = nextTiles.AllFacesInDir(m);

                Tile tile = getT(m.start.pos);
                Face face = tile.faces[m.start.dir];

                // remote enter / eat

                if (nextFaces.Values.Any(F => F.CurrentPortal.canBeSimpleEntered()) || (face.CurrentPortal.canBeSimpleEntered() && nextTiles.stack.Values.All(t3 => t3.faces[-m.end.dir].IsPushable || t3.faces[-m.end.dir].IsPullable)))  // eat / enter
                {
                    possibility other = new();
                    var next = default(Wrapper<Dependency>);
                    other.tempGrid = tempGrid.clone();
                    other.ToRemove = new();
                    other.moves = new List<Wrapper<Dependency>>();
                    other.rootMoves = rootMoves.Select( pushThru ).ToList();
                    Wrapper<Dependency> pushThru(Wrapper<Dependency> x) => 
                        x == dep? 
                            next = new Wrapper<Dependency>(x.content.Clone(x => {
                                x.move = Movement.Simple(x.move.start);
                                x.conditions = new List<Wrapper<Dependency>>{new(new AndDependency(Movement.Simple(x.move.start.next)))}; })) : 
                            new Wrapper<Dependency>(x.content.Clone( pushThru )); // this : m, other : coupled m (Movement.Simple(m.start))
                    other.moves = other.rootMoves.Where(x => x.content.isValid()).SelectMany( getAllLeaves ).ToList();// moves are the valid() leaves of rootMoves
                    other.validator = next;
                    other.soundQueue = new(soundQueue) { Sfx.BlockedPortal };

                    ExpandTree(ref this, ref other); // complete portal failure
                } 
        
                // hard enter / eat in the failure branch

                // enter
                foreach (Face F in nextFaces.Values) 
                {
                    if (F.CurrentPortal.canBeSimpleEntered()) 
                    {
                        Debug.Log($"Entering {m}");

                        var D = Enter(getT(m.start.next.pos).faces[-m.start.dir], m);
                
                        if (D.Count != 0) 
                            output.conditions = D;
                    }
                }
                if (output.conditions.Count > 0) 
                {
                    Debug.Log(dep.content + " enter to " + output);
                    dep.content = output;
                    return dep; // for now, cant eat and enter simultaneously actually, shut up its fine as it is
                }

                // tree : any exits else any slides else pushthru

                // eat
                // smh reset output for both enter and eat at once
                if (face.CurrentPortal.canBeSimpleEntered() && nextTiles.stack.Count > 0) 
                {
                    if (!nextTiles.stack.Values.All(t3 => t3.faces[-m.end.dir].IsPushable || t3.faces[-m.end.dir].IsPullable)) 
                        return dep;

                    Debug.Log($"Eating into {m}");
                    
                    output.conditions.AddRange(Eat(face, m));
                }
                if (output.conditions.Count > 0) 
                {
                    Debug.Log(dep.content + " eat to " + output);
                    var w = new Wrapper<Dependency>(output);
                    dep.content.conditions.Add(w);
                    return w;
                }

                return dep;
            }

            public bool Try(out Sfx[] sounds) 
            {
                anims = new();

                sounds = new Sfx[0];
                var This = this;
                moves = moves.Where(move => // filter players moving one after the other
                {
                    Wrapper<Dependency> w = This.moves.Find(x => x.content.move.start.pos.V2() == move.content.move.end.next.pos.V2());

                    if (w is not null)
                    {
                        move.content.conditions.Add(w);
                        //This.moveT(move.content.move);

                        return false;
                    }

                    return true;
                }).PrintAll(s => $"trying: [{s}]").ToList();
                
                List<Wrapper<Dependency>> newMoves = new(moves);

                while (moves.Count > 0) 
                {
                    // create the list
                    IEnumerable<Wrapper<Dependency>> unOr(Wrapper<Dependency> w) =>
                        w.content is OrDependency? 
                            w.content.conditions.SelectMany( unOr ) : 
                            new Wrapper<Dependency>[]{w};
                            
                    moves = newMoves.Select( checkForPortal ).ToList();
                    while (!moves.SequenceEqual(newMoves)) // if stackOverflow => epsilon
                    {
                        newMoves = new(moves);
                        moves = moves.Select( checkForPortal ).ToList();
                    } 
                    moves = moves.SelectMany( unOr ).ToList();

                    newMoves.Clear();
                    for (int i = 0; i < moves.Count; i++) 
                    {
                        if (MoveTo(moves[i], out Wrapper<Dependency> M) && M.content.isValid())
                            newMoves.AddRange((M.content is OrDependency)? M.content.conditions.SelectMany(x => x.content.conditions) : M.content.conditions);    
                    
                        if (M.content is OrDependency) 
                        {
                            moves.RemoveAt(i);
                            moves.AddRange(M.content.conditions);
                        } 
                        else
                            moves[i] = M;
                    }

                    // destroy invalid newMoves
                    List<int> toRemove = new List<int>();
                    for (int i = 0; i < newMoves.Count; i++) 
                    {
                        if (toRemove.Contains(i))
                            continue;

                        if (newMoves[i].content.isValid())
                            for (int j = 0; j < newMoves.Count; j++) 
                            {
                                if (i == j || toRemove.Contains(j))
                                    continue;

                                if (newMoves[i].content.move.end.next.pos == newMoves[j].content.move.end.next.pos && newMoves[i].content.move.end.pos != newMoves[j].content.move.end.pos) 
                                {
                                    toRemove.Add(j);
                                    toRemove = toRemove.AppendSingle(i).ToList();
                                }
                            }
                        else
                            toRemove.Add(i);
                    }
                    foreach (int i in toRemove)
                        newMoves.RemoveAt(i);

                    // apply to the tempGrid
                    foreach (Wrapper<Dependency> move in moves)
                        if (move.content.isValid())
                            moveT(move.content.move);
                    UpdateRemoves();

                    // cycle detection
                    var seen = new List<Dependency>();
                    var results = new List<List<Dependency>>();
                    void checkCycle(Dependency D) 
                    {
                        if (seen.Contains(D)) 
                        {
                            results.Add(seen.SkipWhile(d => D == d).ToList());
                            return;
                        }

                        if (D is InvalidMove)
                            return;

                        seen.Add(D);
                        
                        foreach (Wrapper<Dependency> d in D.conditions)
                            checkCycle(d.content);

                        seen.Remove(D);
                    }

                    foreach (Wrapper<Dependency> d in rootMoves)
                        checkCycle(d.content);

                    foreach (Wrapper<Dependency> d in moves.Where(x => results.Any(X => X.Contains(x.content)))) // d.content.move = epsilon / infinity
                        moves.Remove(d); // infinite shenanigans !!!!!!!! 

                    if (moves.Count > 0)
                        moves.PrintAll(s => $"moves remaining: [{s}]");
                }

                tempGrid = grid.clone();
                
                var Out = new List<List<Movement>>();
                foreach (Wrapper<Dependency> w in rootMoves.Where(x => x.content.isFinishedValid()))
                    w.content.putIn(Out, 0);

                Out.Reverse();

                Debug.Log("endOfTry");

                foreach (Movement move in Out.SelectMany(x => x).Distinct())
                    moveT(move, true);
                UpdateRemoves();

                grid = tempGrid;
                sounds = soundQueue.ToArray();
                MoveResolver.anims = anims.ToArray();

                return validator.content.isValid(); // ok, so acshually, so eatin wall says NullRefExcpt here
            }
        }

        private static void ExpandTree(ref possibility a, ref possibility b) 
        {
            possibilities[current].Add(a, b);
            current.PrintAll(x => x? "1" : "0", s => $"current when expanding: [{s}]");
            possibilities.GetLeavesId()
                .PrintAll(x => x.Select(y => y? "1" : "0").Aggregate(), s => $"tree: [{s}]");
            current = current.Append(false).ToArray(); //hhhhmmmmmmmmmmmmmmmmmmmmmmmm
            current.PrintAll(x => x? "1" : "0", s => $"current now: [{s}]");
        }

        public static bool Try(List<Movement> m, out Movement[] Anims, ref TileStack[,] newGrid, out Sfx[] sounds) 
        {
            Anims = null;

            var M = m.Select(x => new Wrapper<Dependency>(new AndDependency(x))).ToList();
            var moves = new List<Wrapper<Dependency>>(M);
            possibilities = new BinaryTree<possibility>(new possibility
            {
                tempGrid = newGrid.clone(),
                ToRemove = new(),
                moves = moves,
                rootMoves = new (M),
                validator = new (new OrDependency(moves)),
                soundQueue = new ()
            });

            current = new bool[0];

            TileStack[,] nGrid = newGrid.clone();

            Sfx[] soundsCopy;

            bool Do() 
            {
                grid = nGrid;
                anims = new Movement[0];

                current.PrintAll(y => y? "1" : "0", s => $"current before: [{s}]");

                if (possibilities[current].content.Try(out soundsCopy))
                    return true;

                current.PrintAll(y => y? "1" : "0", s => $"current after: [{s}]");
                var ids = possibilities.GetLeavesId()
                    .PrintAll(x => x.Select(y => y? "1" : "0").Aggregate(), s => $"tree: [{s}]");

                if (ids.Count() != 0 && !current.SequenceEqual(ids.Last()) && current.Length < 20) 
                {
                    current = possibilities.NextLeafIndex(current).ToArray();
                    return Do();
                }

                return false;
            }
            
            bool b = Do();

            possibilities.Dispose();
            possibilities = null;
            sounds = soundsCopy;

            Anims = anims;
            newGrid = grid;

            return b;
        }
    }
}